using System.Data;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using TSB.RODS.Data.Models;

namespace TSB.RODS.Data.Repositories;

public partial class TrainRepository
{
    public async Task<TrainScreenVm> GetTrainScreenAsync(int occId, string occNo, CancellationToken ct)
    {
        var rows = await _db.TRAIN.AsNoTracking().Where(t => t.OCC_ID == occId)
            .Include(t => t.TRAIN_OPERATION).OrderBy(t => t.TRAIN_SEQ).ToListAsync(ct);
        var rollingStockTrains = await _db.ROLLING_STOCK.Where(r => r.OCC_ID == occId)
            .Select(r => r.TRAIN_SEQ).Distinct().ToListAsync(ct);
        return new TrainScreenVm
        {
            OccId = occId, OccNo = occNo,
            Trains = rows.Select(t => new TrainScreenItemVm
            {
                Train = new TrainVm(t),
                Operation = t.TRAIN_OPERATION is null ? new TrainOperationVm { OccId = occId, OccNo = occNo, TrainSeq = t.TRAIN_SEQ }
                    : new TrainOperationVm(t.TRAIN_OPERATION),
                HasRollingStock = rollingStockTrains.Contains(t.TRAIN_SEQ)
            }).ToList()
        };
    }

    private async Task ValidateTrainLookup<T>(int? id, int? previous, string key, CancellationToken ct) where T : class
    {
        if (id.HasValue && !await _db.Set<T>().AnyAsync(row => EF.Property<int>(row, key) == id.Value &&
            (id == previous || EF.Property<int>(row, "STATUS") == 0), ct))
            throw new ArgumentException("train_invalid_lookup");
    }

    public async Task<int> SaveTrainScreenAsync(TrainScreenItemVm input, string user, CancellationToken ct)
    {
        var train = input.Train ?? throw new ArgumentException("train_name_required");
        var operation = input.Operation ?? throw new ArgumentException("train_invalid_operation");
        train.TRAIN_NO_NAME = train.TRAIN_NO_NAME?.Trim().ToUpperInvariant() ?? "";
        if (train.TRAIN_NO_NAME.Length == 0) throw new ArgumentException("train_name_required");
        if (train.TRAIN_NO_NAME.Length > 30) throw new ArgumentException("train_name_too_long");
        train.LEAD_LOCOMOTIVE_NO = string.IsNullOrWhiteSpace(train.LEAD_LOCOMOTIVE_NO) ? null : train.LEAD_LOCOMOTIVE_NO.ToUpperInvariant();
        if (train.LEAD_LOCOMOTIVE_NO is not null && !Regex.IsMatch(train.LEAD_LOCOMOTIVE_NO, @"\A[A-Z]{2,4} [0-9]{1,6}\z"))
            throw new ArgumentException("train_lead_invalid");
        if (train.TRAIN_LENGTH_FT is < 0 or > 99999 || train.TRAIN_TONNAGE is < 0 or > 99999)
            throw new ArgumentException("train_range_99999");
        if (train.NO_CARS is < 0 or > 999 || train.NO_LOADED_CARS is < 0 or > 999 || train.NO_EMPTY_CARS is < 0 or > 999 ||
            train.NO_DG_CARS is < 0 or > 999 || train.DERAIL_1ST_POSITION is < 0 or > 999 ||
            operation.MaxSubdSpeed is < 0 or > 999 || operation.ApproxTrainSpeed is < 0 or > 999)
            throw new ArgumentException("train_range_999");
        if (train.NO_LOCOMOTIVES is < 0 or > 99)
            throw new ArgumentException("train_range_99");
        if (train.CABOOSE_PRESENT_IND is not (null or 0 or 1)) throw new ArgumentException("train_invalid_caboose");

        var savedSequence = 0;
        await _db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            _db.ChangeTracker.Clear();
            await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            TRAIN row;
            if (train.TRAIN_SEQ == 0)
            {
                var maximum = await _db.TRAIN.Where(t => t.OCC_ID == train.OCC_ID).MaxAsync(t => (int?)t.TRAIN_SEQ, ct) ?? 0;
                savedSequence = checked(maximum + 1);
                row = new TRAIN { OCC_ID = train.OCC_ID, OCC_NO = train.OCC_NO, TRAIN_SEQ = savedSequence };
            }
            else
            {
                row = await _db.TRAIN.Include(t => t.TRAIN_OPERATION)
                    .SingleOrDefaultAsync(t => t.OCC_ID == train.OCC_ID && t.TRAIN_SEQ == train.TRAIN_SEQ, ct)
                    ?? throw new KeyNotFoundException("Train not found.");
                savedSequence = row.TRAIN_SEQ;
            }
            await ValidateTrainLookup<TRAIN_TYPE_L>(train.TRAIN_TYPE_ID, row.TRAIN_TYPE_ID, "TRAIN_TYPE_ID", ct);
            await ValidateTrainLookup<TRAIN_OPERATOR_L>(train.TRAIN_OPERATOR_ID, row.TRAIN_OPERATOR_ID, "TRAIN_OPERATOR_ID", ct);
            await ValidateTrainLookup<DIRECTION_L>(train.TIMETABLE_DIR_ID, row.TIMETABLE_DIR_ID, "DIRECTION_ID", ct);
            await ValidateTrainLookup<DITCHLIGHT_L>(train.DITCHLIGHT_ID, row.DITCHLIGHT_ID, "DITCHLIGHT_ID", ct);
            await ValidateTrainLookup<HEADLIGHT_L>(train.HEADLIGHT_ID, row.HEADLIGHT_ID, "HEADLIGHT_ID", ct);
            await ValidateTrainLookup<TIBS_L>(train.TIBS_ID, row.TIBS_ID, "TIBS_ID", ct);
            await ValidateTrainLookup<SBU_TYPE_L>(train.SBU_TYPE_ID, row.SBU_TYPE_ID, "SBU_TYPE_ID", ct);
            await ValidateTrainLookup<STATION_L>(train.TRAIN_ORIGIN_ID, row.TRAIN_ORIGIN_ID, "STATION_ID", ct);
            await ValidateTrainLookup<STATION_L>(train.TRAIN_DESTINATION_ID, row.TRAIN_DESTINATION_ID, "STATION_ID", ct);
            await ValidateTrainLookup<MOTIVE_POWER_CONTROL_L>(operation.MotivePowerControlId, row.TRAIN_OPERATION?.MOTIVE_POWER_CONTROL_ID, "MOTIVE_POWER_CONTROL_ID", ct);
            await ValidateTrainLookup<TRAIN_CONTROL_L>(operation.TrainControlId, row.TRAIN_OPERATION?.TRAIN_CONTROL_ID, "TRAIN_CONTROL_ID", ct);

            var isNew = train.TRAIN_SEQ == 0;
            var now = DateTime.Now;
            // Reuse the Train DTO while assigning sequence and audit values on the server.
            var values = new TrainVm(train.ToEntity()) { TRAIN_SEQ = savedSequence, LAST_UPDATE_USER = user, LAST_UPDATE_DT = now };
            values.ToEntity(row);
            if (isNew) _db.TRAIN.Add(row);
            if (row.TRAIN_OPERATION is not null || operation.MaxSubdSpeed.HasValue || operation.ApproxTrainSpeed.HasValue ||
                operation.MotivePowerControlId.HasValue || operation.TrainControlId.HasValue)
            {
                row.TRAIN_OPERATION ??= new TRAIN_OPERATION { OCC_ID = row.OCC_ID, OCC_NO = row.OCC_NO, TRAIN_SEQ = row.TRAIN_SEQ };
                // Other Operation-screen attributes must survive edits on the Train screen.
                row.TRAIN_OPERATION.MAX_SUBD_SPEED = operation.MaxSubdSpeed;
                row.TRAIN_OPERATION.APPROX_TRAIN_SPEED = operation.ApproxTrainSpeed;
                row.TRAIN_OPERATION.MOTIVE_POWER_CONTROL_ID = operation.MotivePowerControlId;
                row.TRAIN_OPERATION.TRAIN_CONTROL_ID = operation.TrainControlId;
                row.TRAIN_OPERATION.LAST_UPDATE_USER = user;
                row.TRAIN_OPERATION.LAST_UPDATE_DT = now;
            }
            await _db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        });
        return savedSequence;
    }

    public async Task DeleteTrainScreenAsync(int occId, int sequence, CancellationToken ct)
    {
        await _db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            _db.ChangeTracker.Clear();
            await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var row = await _db.TRAIN.Include(t => t.TRAIN_OPERATION).Include(t => t.ON_TRAIN_INJURIES)
                .SingleOrDefaultAsync(t => t.OCC_ID == occId && t.TRAIN_SEQ == sequence, ct)
                ?? throw new KeyNotFoundException("Train not found.");
            if (await _db.ROLLING_STOCK.AnyAsync(r => r.OCC_ID == occId && r.TRAIN_SEQ == sequence, ct))
                throw new ArgumentException("train_remove_rolling_stock");
            if (await _db.TRAIN_CREW.AnyAsync(c => c.OCC_ID == occId && c.TRAIN_SEQ == sequence, ct) ||
                await _db.SIGNAL.AnyAsync(s => s.OCC_ID == occId && s.TRAIN_SEQ == sequence, ct) ||
                await _db.WAYSIDE_EQUIPMENT.AnyAsync(w => w.OCC_ID == occId && w.TRAIN_SEQ == sequence, ct))
                throw new ArgumentException("train_remove_dependencies");
            if (row.TRAIN_OPERATION is not null) _db.TRAIN_OPERATION.Remove(row.TRAIN_OPERATION);
            if (row.ON_TRAIN_INJURIES is not null) _db.ON_TRAIN_INJURIES.Remove(row.ON_TRAIN_INJURIES);
            _db.TRAIN.Remove(row);
            await _db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        });
    }
}
