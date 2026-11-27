using Microsoft.EntityFrameworkCore;
using TSB.RODS.Data.Models;

namespace TSB.RODS.Data.Repositories;

public partial class TracksRepository
{
    private bool? _geometryValuesAvailable;

    private async Task<bool> GeometryValuesAvailableAsync(CancellationToken ct)
    {
        if (_geometryValuesAvailable.HasValue) return _geometryValuesAvailable.Value;
        var count = await _db.Database.SqlQuery<int>($"""
            SELECT COUNT(*) AS [Value] FROM sys.columns
            WHERE object_id = OBJECT_ID(N'dbo.TRACK_GEOMETRY') AND name IN
            (N'CURVATURE_DEGREE_VALUE', N'CURVATURE_DEGREE_SOURCE', N'TRACK_GRADE_PCT_VALUE',
             N'TRACK_GRADE_PCT_SOURCE', N'CRIB_DEPTH_VALUE', N'CRIB_DEPTH_SOURCE',
             N'SHOULDER_WIDTH_VALUE', N'SHOULDER_WIDTH_SOURCE', N'GRADATION_SIZE_VALUE', N'GRADATION_SIZE_SOURCE')
            """).SingleAsync(ct);
        _geometryValuesAvailable = count == 10;
        return _geometryValuesAvailable.Value;
    }

    public async Task<TRACK_GEOMETRY?> GetGeometryRecordAsync(int occId, CancellationToken ct = default)
    {
        var query = _db.TRACK_GEOMETRY.AsNoTracking().Where(g => g.OCC_ID == occId);
        if (await GeometryValuesAvailableAsync(ct)) return await query.SingleOrDefaultAsync(ct);
        // Do not select additive columns before the separately deployed script is applied.
        return await query.Select(g => new TRACK_GEOMETRY
        {
            OCC_ID = g.OCC_ID, OCC_NO = g.OCC_NO, CURVATURE_ID = g.CURVATURE_ID,
            CURVATURE_DEGREE = g.CURVATURE_DEGREE, CURVATURE_DIR_ID = g.CURVATURE_DIR_ID,
            TRACK_GRADIENT_ID = g.TRACK_GRADIENT_ID, TRACK_GRADE_PCT = g.TRACK_GRADE_PCT,
            BALLAST_TYPE_ID = g.BALLAST_TYPE_ID, CRIB_DEPTH = g.CRIB_DEPTH,
            SHOULDER_WIDTH = g.SHOULDER_WIDTH, GRADATION_SIZE = g.GRADATION_SIZE,
            SUBGRADE_TYPE_ID = g.SUBGRADE_TYPE_ID, STRUCTURE_TYPE_ID = g.STRUCTURE_TYPE_ID,
            LAST_UPDATE_USER = g.LAST_UPDATE_USER, LAST_UPDATE_DT = g.LAST_UPDATE_DT
        }).SingleOrDefaultAsync(ct);
    }

    public async Task<GeometryScreenVm> GetGeometryScreenAsync(int occId, string occNo, CancellationToken ct)
    {
        var row = await GetGeometryRecordAsync(occId, ct);
        return new GeometryScreenVm
        {
            Geometry = row is null ? new TrackGeometryVm { OCC_ID = occId, OCC_NO = occNo } : new TrackGeometryVm(row),
            RequiresDatabaseUpdate = !await GeometryValuesAvailableAsync(ct)
        };
    }

    public async Task SaveGeometryScreenAsync(TrackGeometryVm input, string user, CancellationToken ct)
    {
        var degree = input.CURVATURE_DEGREE_VALUE ?? input.CURVATURE_DEGREE;
        var grade = input.TRACK_GRADE_PCT_VALUE ?? input.TRACK_GRADE_PCT;
        var crib = input.CRIB_DEPTH_VALUE ?? input.CRIB_DEPTH;
        var shoulder = input.SHOULDER_WIDTH_VALUE ?? input.SHOULDER_WIDTH;
        var gradation = input.GRADATION_SIZE_VALUE ?? input.GRADATION_SIZE;
        foreach (var value in new[] { degree, grade, crib, shoulder, gradation })
        {
            if (value is < 0 or > 99) throw new ArgumentException("geometry_out_of_range");
            if (value.HasValue && decimal.Round(value.Value, 2) != value.Value)
                throw new ArgumentException("geometry_invalid_number");
        }
        if (!await GeometryValuesAvailableAsync(ct)) throw new ArgumentException("geometry_database_update_required");
        var row = await _db.TRACK_GEOMETRY.SingleOrDefaultAsync(g => g.OCC_ID == input.OCC_ID, ct);
        // A direction applies only to Curved (2), including on direct API requests.
        if (input.CURVATURE_ID != 2) input.CURVATURE_DIR_ID = null;
        await ValidateLookup<CURVATURE_L>(input.CURVATURE_ID, row?.CURVATURE_ID, "CURVATURE_ID", ct);
        await ValidateLookup<CURVATURE_DIR_L>(input.CURVATURE_DIR_ID, row?.CURVATURE_DIR_ID, "CURVATURE_DIR_ID", ct);
        await ValidateLookup<TRACK_GRADIENT_L>(input.TRACK_GRADIENT_ID, row?.TRACK_GRADIENT_ID, "TRACK_GRADIENT_ID", ct);
        await ValidateLookup<BALLAST_TYPE_L>(input.BALLAST_TYPE_ID, row?.BALLAST_TYPE_ID, "BALLAST_TYPE_ID", ct);
        await ValidateLookup<SUBGRADE_TYPE_L>(input.SUBGRADE_TYPE_ID, row?.SUBGRADE_TYPE_ID, "SUBGRADE_TYPE_ID", ct);
        await ValidateLookup<STRUCTURE_TYPE_L>(input.STRUCTURE_TYPE_ID, row?.STRUCTURE_TYPE_ID, "STRUCTURE_TYPE_ID", ct);
        // Preserve a previous Legacy value when the new decimal cannot be represented exactly.
        input.CURVATURE_DEGREE = degree is null ? null : LegacyInteger(degree) ?? row?.CURVATURE_DEGREE;
        input.TRACK_GRADE_PCT = grade is null ? null : decimal.Round(grade.Value, 1) == grade.Value ? grade : row?.TRACK_GRADE_PCT;
        input.CRIB_DEPTH = crib is null ? null : LegacyInteger(crib) ?? row?.CRIB_DEPTH;
        input.SHOULDER_WIDTH = shoulder is null ? null : LegacyInteger(shoulder) ?? row?.SHOULDER_WIDTH;
        input.GRADATION_SIZE = gradation is null ? null : LegacyInteger(gradation) ?? row?.GRADATION_SIZE;
        input.CURVATURE_DEGREE_VALUE = degree;
        input.TRACK_GRADE_PCT_VALUE = grade;
        input.CRIB_DEPTH_VALUE = crib;
        input.SHOULDER_WIDTH_VALUE = shoulder;
        input.GRADATION_SIZE_VALUE = gradation;
        input.LAST_UPDATE_USER = user;
        input.LAST_UPDATE_DT = DateTime.Now;
        var isNew = row is null;
        row = input.ToEntity(row);
        if (isNew) _db.TRACK_GEOMETRY.Add(row);
        await _db.SaveChangesAsync(ct);
    }
}
