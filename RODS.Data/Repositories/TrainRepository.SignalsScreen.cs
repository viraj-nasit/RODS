using System.Data;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using TSB.RODS.Data.Models;

namespace TSB.RODS.Data.Repositories;

public partial class TrainRepository
{
    private bool? _signalNumberValuesAvailable;

    private async Task<bool> SignalNumberValuesAvailableAsync(CancellationToken ct)
    {
        if (_signalNumberValuesAvailable.HasValue) return _signalNumberValuesAvailable.Value;
        var count = await _db.Database.SqlQuery<int>($"""
            SELECT COUNT(*) AS [Value] FROM sys.columns
            WHERE object_id = OBJECT_ID(N'dbo.SIGNAL') AND name IN (N'SIGNAL_NO_VALUE', N'SIGNAL_NO_SOURCE')
            """).SingleAsync(ct);
        _signalNumberValuesAvailable = count == 2;
        return _signalNumberValuesAvailable.Value;
    }

    public async Task<TrainSignalsScreenVm> GetTrainSignalsScreenAsync(int occId, string occNo, CancellationToken ct)
    {
        var trains = await _db.TRAIN.AsNoTracking().Where(t => t.OCC_ID == occId)
            .Include(t => t.SIGNAL).Include(t => t.WAYSIDE_EQUIPMENT).AsSplitQuery().OrderBy(t => t.TRAIN_SEQ).ToListAsync(ct);
        var available = await SignalNumberValuesAvailableAsync(ct);
        var values = available ? await _db.Database.SqlQuery<SignalNumberStorageVm>($"""
            SELECT TRAIN_SEQ AS TrainSeq, SIGNAL_NO_VALUE AS [Value], SIGNAL_NO_SOURCE AS [Source]
            FROM dbo.SIGNAL WHERE OCC_ID = {occId}
            """).ToDictionaryAsync(v => v.TrainSeq, ct) : [];
        return new TrainSignalsScreenVm
        {
            OccId = occId, OccNo = occNo, RequiresDatabaseUpdate = !available,
            Trains = trains.Select(train =>
            {
                var signal = train.SIGNAL is null ? new SignalVm { OCC_ID = occId, OCC_NO = occNo, TRAIN_SEQ = train.TRAIN_SEQ } : new SignalVm(train.SIGNAL);
                if (values.TryGetValue(train.TRAIN_SEQ, out var stored) && stored.Value is not null &&
                    string.Equals(stored.Source, signal.SIGNAL_NO, StringComparison.Ordinal)) signal.SIGNAL_NO = stored.Value;
                return new TrainSignalsItemVm { Train = new TrainVm(train), Signal = signal,
                    Waysides = train.WAYSIDE_EQUIPMENT.OrderBy(w => w.WAYSIDE_EQUIPMENT_SEQ).Select(w => new WaysideEquipmentVm(w)).ToList() };
            }).ToList()
        };
    }

    public async Task<int> SaveTrainSignalsScreenAsync(TrainSignalsSaveVm input, string user, CancellationToken ct)
    {
        var signal = input.Signal ?? throw new ArgumentException("signals_invalid_value");
        if (signal.SIGNAL_NO?.Length > 510) throw new ArgumentException("signals_number_length");
        if (signal.SIGNAL_WORK_IND is not (null or 0 or 1) || signal.SIGNAL_OBSTRUCT_IND is not (null or 0 or 1))
            throw new ArgumentException("train_operation_indicator_invalid");
        if (input.WaysideAction is not (null or "insert" or "update" or "delete") ||
            (input.WaysideAction is null) != (input.Wayside is null)) throw new ArgumentException("signals_invalid_value");
        var wayside = input.Wayside;
        if (wayside is not null && (wayside.OCC_ID != signal.OCC_ID || wayside.TRAIN_SEQ != signal.TRAIN_SEQ || wayside.OCC_NO != signal.OCC_NO))
            throw new ArgumentException("signals_invalid_value");
        if (wayside is not null && input.WaysideAction != "delete")
        {
            if (!wayside.WAYSIDE_INSTALL_TYPE_ID.HasValue) throw new ArgumentException("signals_installation_required");
            if (wayside.WAYSIDE_WORK_IND is not (null or 0 or 1) || wayside.WAYSIDE_LINKED_IND is not (null or 0 or 1))
                throw new ArgumentException("train_operation_indicator_invalid");
            if (wayside.WAYSIDE_SIGNAL_MILES is < 0 or > 999.99m ||
                (wayside.WAYSIDE_SIGNAL_MILES.HasValue && decimal.Round(wayside.WAYSIDE_SIGNAL_MILES.Value, 2) != wayside.WAYSIDE_SIGNAL_MILES.Value))
                throw new ArgumentException("signals_mileage_invalid");
            if (wayside.WAYSIDE_READINGS is < 0 or > 9999) throw new ArgumentException("signals_readings_invalid");
        }
        var available = await SignalNumberValuesAvailableAsync(ct);
        if (!available && signal.SIGNAL_NO?.Length > 10) throw new ArgumentException("signals_database_update_required");
        await _db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            _db.ChangeTracker.Clear();
            await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var train = await _db.TRAIN.Include(t => t.SIGNAL).SingleOrDefaultAsync(t => t.OCC_ID == signal.OCC_ID && t.TRAIN_SEQ == signal.TRAIN_SEQ, ct)
                ?? throw new KeyNotFoundException("Train not found.");
            var previous = train.SIGNAL;
            var previousNumber = previous?.SIGNAL_NO;
            if (available && previous is not null)
            {
                var stored = await _db.Database.SqlQuery<SignalNumberStorageVm>($"""
                    SELECT TRAIN_SEQ AS TrainSeq, SIGNAL_NO_VALUE AS [Value], SIGNAL_NO_SOURCE AS [Source]
                    FROM dbo.SIGNAL WHERE OCC_ID = {signal.OCC_ID} AND TRAIN_SEQ = {signal.TRAIN_SEQ}
                    """).SingleAsync(ct);
                if (stored.Value is not null && stored.Source == previousNumber) previousNumber = stored.Value;
            }
            // Permit the documented MP37.5 example and existing Legacy identifier separators.
            if (!string.IsNullOrEmpty(signal.SIGNAL_NO) && signal.SIGNAL_NO != previousNumber &&
                !Regex.IsMatch(signal.SIGNAL_NO, @"\A[A-Za-z0-9 .-]+\z")) throw new ArgumentException("signals_number_format");
            await ValidateTrainLookup<SIGNAL_TYPE_L>(signal.SIGNAL_TYPE_ID, previous?.SIGNAL_TYPE_ID, "SIGNAL_TYPE_ID", ct);
            await ValidateTrainLookup<SIGNAL_APPLICATION_L>(signal.SIGNAL_APPLICATION_ID, previous?.SIGNAL_APPLICATION_ID, "SIGNAL_APPLICATION_ID", ct);
            var now = DateTime.Now;
            train.SIGNAL ??= new SIGNAL { OCC_ID = train.OCC_ID, OCC_NO = train.OCC_NO, TRAIN_SEQ = train.TRAIN_SEQ };
            var target = train.SIGNAL;
            // Retain the previous Legacy identifier when the full value cannot fit its 10-character column.
            target.SIGNAL_NO = string.IsNullOrWhiteSpace(signal.SIGNAL_NO) ? null : signal.SIGNAL_NO.Length <= 10 ? signal.SIGNAL_NO : previous?.SIGNAL_NO;
            target.SIGNAL_TYPE_ID = signal.SIGNAL_TYPE_ID; target.SIGNAL_APPLICATION_ID = signal.SIGNAL_APPLICATION_ID;
            target.SIGNAL_WORK_IND = signal.SIGNAL_WORK_IND; target.SIGNAL_OBSTRUCT_IND = signal.SIGNAL_OBSTRUCT_IND;
            target.LAST_UPDATE_USER = user; target.LAST_UPDATE_DT = now;
            if (wayside is not null)
            {
                WAYSIDE_EQUIPMENT? old = null;
                if (input.WaysideAction != "insert") old = await _db.WAYSIDE_EQUIPMENT.SingleOrDefaultAsync(w =>
                    w.OCC_ID == train.OCC_ID && w.TRAIN_SEQ == train.TRAIN_SEQ && w.WAYSIDE_EQUIPMENT_SEQ == wayside.WAYSIDE_EQUIPMENT_SEQ, ct)
                    ?? throw new KeyNotFoundException("Wayside installation not found.");
                if (input.WaysideAction == "delete") _db.WAYSIDE_EQUIPMENT.Remove(old!);
                else
                {
                    await ValidateTrainLookup<WAYSIDE_INSTALL_TYPE_L>(wayside.WAYSIDE_INSTALL_TYPE_ID, old?.WAYSIDE_INSTALL_TYPE_ID, "WAYSIDE_INSTALL_TYPE_ID", ct);
                    var sequence = old?.WAYSIDE_EQUIPMENT_SEQ ?? ((await _db.WAYSIDE_EQUIPMENT.Where(w => w.OCC_ID == train.OCC_ID && w.TRAIN_SEQ == train.TRAIN_SEQ)
                        .MaxAsync(w => (int?)w.WAYSIDE_EQUIPMENT_SEQ, ct) ?? 0) + 1);
                    wayside.OCC_ID = train.OCC_ID; wayside.OCC_NO = train.OCC_NO; wayside.TRAIN_SEQ = train.TRAIN_SEQ;
                    wayside.WAYSIDE_EQUIPMENT_SEQ = sequence; wayside.LAST_UPDATE_USER = user; wayside.LAST_UPDATE_DT = now;
                    if (old is null) _db.WAYSIDE_EQUIPMENT.Add(wayside.ToEntity()); else wayside.ToEntity(old);
                }
            }
            await _db.SaveChangesAsync(ct);
            if (available)
            {
                var number = string.IsNullOrWhiteSpace(signal.SIGNAL_NO) ? null : signal.SIGNAL_NO;
                await _db.Database.ExecuteSqlInterpolatedAsync($"""
                    UPDATE dbo.SIGNAL SET SIGNAL_NO_VALUE = {number}, SIGNAL_NO_SOURCE = {target.SIGNAL_NO}
                    WHERE OCC_ID = {train.OCC_ID} AND TRAIN_SEQ = {train.TRAIN_SEQ}
                    """, ct);
            }
            await transaction.CommitAsync(ct);
        });
        return signal.TRAIN_SEQ;
    }
}
