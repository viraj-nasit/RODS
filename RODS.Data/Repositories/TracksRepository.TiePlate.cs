using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using TSB.RODS.Data.Models;

namespace TSB.RODS.Data.Repositories;

public partial class TracksRepository
{
    private bool? _tiePlateValuesAvailable;

    private async Task<bool> TiePlateValuesAvailableAsync(CancellationToken ct)
    {
        // Cache only for this scoped repository so a Refresh sees a newly deployed script.
        if (_tiePlateValuesAvailable.HasValue) return _tiePlateValuesAvailable.Value;
        var count = await _db.Database.SqlQuery<int>($"""
            SELECT COUNT(*) AS [Value] FROM sys.columns
            WHERE object_id = OBJECT_ID(N'dbo.TIE_PLATE') AND name IN
            (N'TIE_PLATE_SIZE_VALUE', N'TIE_PLATE_SIZE_SOURCE', N'GUARD_RAIL_GAUGE_VALUE',
             N'GUARD_RAIL_GAUGE_SOURCE', N'RAIL_WT_VALUE', N'RAIL_WT_SOURCE',
             N'TURNOUT_NO_TEXT', N'TURNOUT_NO_SOURCE')
            """).SingleAsync(ct);
        _tiePlateValuesAvailable = count == 8;
        return _tiePlateValuesAvailable.Value;
    }

    public async Task<TIE_PLATE?> GetTiePlateRecordAsync(int occId, CancellationToken ct = default)
    {
        var query = _db.TIE_PLATE.AsNoTracking().Where(t => t.OCC_ID == occId);
        if (await TiePlateValuesAvailableAsync(ct)) return await query.SingleOrDefaultAsync(ct);
        // Project only existing columns. Selecting the mapped entity would still request
        // the absent columns, even when no Tieplates record exists for the occurrence.
        return await query.Select(t => new TIE_PLATE
        {
            OCC_ID = t.OCC_ID, OCC_NO = t.OCC_NO,
            TIE_PLATE_TYPE_ID = t.TIE_PLATE_TYPE_ID, TIE_PLATE_SIZE = t.TIE_PLATE_SIZE,
            TRACK_FASTENER_TYPE_ID = t.TRACK_FASTENER_TYPE_ID, NO_FASTENERS_PER_TIE = t.NO_FASTENERS_PER_TIE,
            TIE_MATERIAL_TYPE_ID = t.TIE_MATERIAL_TYPE_ID, TIE_SIZE_IN = t.TIE_SIZE_IN,
            NO_TIES_PER_100FT = t.NO_TIES_PER_100FT, TURNOUT_NO = t.TURNOUT_NO,
            TURNOUT_DIR_ID = t.TURNOUT_DIR_ID, RAIL_WT = t.RAIL_WT,
            TURNOUT_INSTALL_DT = t.TURNOUT_INSTALL_DT, TURNOUT_SWITCH_TYPE_ID = t.TURNOUT_SWITCH_TYPE_ID,
            SWITCH_POSITION_ID = t.SWITCH_POSITION_ID, SWITCH_DIR_ID = t.SWITCH_DIR_ID,
            FROG_TYPE_ID = t.FROG_TYPE_ID, GUARD_RAIL_GAUGE = t.GUARD_RAIL_GAUGE,
            LAST_UPDATE_USER = t.LAST_UPDATE_USER, LAST_UPDATE_DT = t.LAST_UPDATE_DT
        }).SingleOrDefaultAsync(ct);
    }

    public async Task<TiePlateScreenVm> GetTiePlateScreenAsync(int occId, string occNo, CancellationToken ct)
    {
        var row = await GetTiePlateRecordAsync(occId, ct);
        return new TiePlateScreenVm
        {
            TiePlate = row is null ? new TiePlateVm { OCC_ID = occId, OCC_NO = occNo } : new TiePlateVm(row),
            RequiresDatabaseUpdate = !await TiePlateValuesAvailableAsync(ct)
        };
    }

    public async Task SaveTiePlateScreenAsync(TiePlateVm input, string user, CancellationToken ct)
    {
        var plateSize = input.TIE_PLATE_SIZE_VALUE ?? input.TIE_PLATE_SIZE;
        var guardGauge = input.GUARD_RAIL_GAUGE_VALUE ?? input.GUARD_RAIL_GAUGE;
        var railWeight = input.RAIL_WT_VALUE ?? input.RAIL_WT;
        var turnoutNumber = input.TURNOUT_NO_TEXT?.Trim() ?? input.TURNOUT_NO?.ToString(CultureInfo.InvariantCulture);
        if (input.TIE_PLATE_TYPE_ID is null || input.TRACK_FASTENER_TYPE_ID is null ||
            input.TIE_MATERIAL_TYPE_ID is null || input.NO_FASTENERS_PER_TIE is null ||
            input.NO_TIES_PER_100FT is null || string.IsNullOrWhiteSpace(turnoutNumber) ||
            railWeight is null || input.TURNOUT_SWITCH_TYPE_ID is null || input.SWITCH_DIR_ID is null ||
            input.FROG_TYPE_ID is null || input.TURNOUT_DIR_ID is null || input.TURNOUT_INSTALL_DT is null ||
            input.SWITCH_POSITION_ID is null || string.IsNullOrWhiteSpace(input.TIE_SIZE_IN))
            throw new ArgumentException("This field is required.");
        if (plateSize is < 0 or > 24 || input.NO_FASTENERS_PER_TIE is < 1 or > 12 ||
            input.NO_TIES_PER_100FT is < 1 or > 100 || railWeight is < 60 or > 160 || guardGauge is < 40 or > 70)
            throw new ArgumentException("Value is outside the permissible range.");
        if (!Regex.IsMatch(input.TIE_SIZE_IN, @"^\d{1,2}x\d{1,2}x\d{3}$"))
            throw new ArgumentException("Enter Tie Size in HHxWWxLLL format.");
        if (turnoutNumber.Length > 20) throw new ArgumentException("Turnout No. must not exceed 20 characters.");
        if (input.TURNOUT_INSTALL_DT.Value.Date < new DateTime(1800, 1, 1))
            throw new ArgumentException("Enter a valid date.");
        foreach (var measurement in new[] { plateSize, guardGauge, railWeight })
            if (measurement.HasValue && decimal.Round(measurement.Value, 8) != measurement.Value)
                throw new ArgumentException("Enter a valid numeric value.");

        // Legacy sets RadDatePicker.MaxDate to OCC_DT before loading SelectedDate.
        // Read the authoritative occurrence date so clients cannot bypass that limit.
        var occurrenceDate = await _db.OCCURRENCE
            .Where(o => o.OCC_ID == input.OCC_ID && o.OCC_NO == input.OCC_NO)
            .Select(o => (DateTime?)o.OCC_DT).SingleOrDefaultAsync(ct)
            ?? throw new KeyNotFoundException("Occurrence not found.");
        if (input.TURNOUT_INSTALL_DT.Value.Date > occurrenceDate.Date)
            throw new ArgumentException("tie_date_after_occurrence");

        if (!await TiePlateValuesAvailableAsync(ct)) throw new ArgumentException("tie_database_update_required");
        var row = await _db.TIE_PLATE.SingleOrDefaultAsync(t => t.OCC_ID == input.OCC_ID, ct);
        await ValidateLookup<TIE_PLATE_TYPE_L>(input.TIE_PLATE_TYPE_ID, row?.TIE_PLATE_TYPE_ID, "TIE_PLATE_TYPE_ID", ct);
        await ValidateLookup<TRACK_FASTENER_TYPE_L>(input.TRACK_FASTENER_TYPE_ID, row?.TRACK_FASTENER_TYPE_ID, "TRACK_FASTENER_TYPE_ID", ct);
        await ValidateLookup<TIE_MATERIAL_TYPE_L>(input.TIE_MATERIAL_TYPE_ID, row?.TIE_MATERIAL_TYPE_ID, "TIE_MATERIAL_TYPE_ID", ct);
        await ValidateLookup<TURNOUT_SWITCH_TYPE_L>(input.TURNOUT_SWITCH_TYPE_ID, row?.TURNOUT_SWITCH_TYPE_ID, "TURNOUT_SWITCH_TYPE_ID", ct);
        await ValidateLookup<SWITCH_DIR_L>(input.SWITCH_DIR_ID, row?.SWITCH_DIR_ID, "SWITCH_DIR_ID", ct);
        await ValidateLookup<FROG_TYPE_L>(input.FROG_TYPE_ID, row?.FROG_TYPE_ID, "FROG_TYPE_ID", ct);
        await ValidateLookup<TURNOUT_DIR_L>(input.TURNOUT_DIR_ID, row?.TURNOUT_DIR_ID, "TURNOUT_DIR_ID", ct);
        await ValidateLookup<SWITCH_POSITION_L>(input.SWITCH_POSITION_ID, row?.SWITCH_POSITION_ID, "SWITCH_POSITION_ID", ct);

        // Retain an existing Legacy value if the new value cannot be represented exactly.
        // ToEntity captures it in the source column so a later Legacy edit takes precedence.
        input.TIE_PLATE_SIZE = plateSize is null ? null : LegacyInteger(plateSize) ?? row?.TIE_PLATE_SIZE;
        input.GUARD_RAIL_GAUGE = guardGauge is null ? null : LegacyInteger(guardGauge) ?? row?.GUARD_RAIL_GAUGE;
        input.RAIL_WT = LegacyInteger(railWeight) ?? row?.RAIL_WT;
        input.TURNOUT_NO = int.TryParse(turnoutNumber, NumberStyles.None, CultureInfo.InvariantCulture, out var number)
            ? number : row?.TURNOUT_NO;
        input.TIE_PLATE_SIZE_VALUE = plateSize;
        input.GUARD_RAIL_GAUGE_VALUE = guardGauge;
        input.RAIL_WT_VALUE = railWeight;
        input.TURNOUT_NO_TEXT = turnoutNumber;
        var dimensions = input.TIE_SIZE_IN.Split('x');
        input.TIE_SIZE_IN = dimensions[0].PadLeft(2, '0') + dimensions[1].PadLeft(2, '0') + dimensions[2];
        input.TURNOUT_INSTALL_DT = input.TURNOUT_INSTALL_DT.Value.Date;
        input.LAST_UPDATE_USER = user;
        input.LAST_UPDATE_DT = DateTime.Now;
        var isNew = row is null;
        row = input.ToEntity(row);
        if (isNew) _db.TIE_PLATE.Add(row);
        // EF saves all attributes atomically in one entity update, like Track.
        await _db.SaveChangesAsync(ct);
    }

    private static int? LegacyInteger(decimal? value) => value.HasValue && decimal.Truncate(value.Value) == value.Value
        ? (int)value.Value : null;
}
