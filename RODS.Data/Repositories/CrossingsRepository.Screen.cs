using Microsoft.EntityFrameworkCore;
using TSB.RODS.Data.Models;

namespace TSB.RODS.Data.Repositories;

public partial class CrossingsRepository
{
    private static void RequireCrossing(OCCURRENCE occurrence)
    {
        if (occurrence.OCC_TYPE_ID is not (1 or 3 or 4) || occurrence.ACC_INC_TYPE_ID != 15)
            throw new ArgumentException("crossing_not_applicable");
    }

    public async Task<CrossingScreenVm> GetCrossingScreenAsync(int occId, CancellationToken ct)
    {
        var occurrence = await _db.OCCURRENCE.AsNoTracking().Include(o => o.SUBD_NAME)
            .SingleAsync(o => o.OCC_ID == occId, ct);
        RequireCrossing(occurrence);
        var row = await _db.CROSSING.AsNoTracking().SingleOrDefaultAsync(c => c.OCC_ID == occId, ct);
        return new CrossingScreenVm
        {
            Crossing = row is null ? new CrossingVm { OccId = occId, OccNo = occurrence.OCC_NO } : _mapper.Map<CrossingVm>(row),
            OccurrenceSubdivisionId = occurrence.SUBD_NAME_ID,
            OccurrenceSubdivisionName = occurrence.SUBD_NAME?.DESC_ENG,
            OccurrenceSubdivisionNameFre = occurrence.SUBD_NAME?.DESC_FRE,
            OccurrenceMileage = occurrence.SUBD_MILEAGE,
        };
    }

    public async Task<CrossingLookupPageVm> FindCrossingsAsync(int occId, string mode, int? subdivisionId,
        bool allMileage, int page, int pageSize, CancellationToken ct)
    {
        if (mode is not ("occurrence" or "tc") || page < 1 || page > 1000000 || pageSize is not (10 or 20 or 25 or 50 or 100))
            throw new ArgumentException("crossing_invalid_search");
        var occurrence = await _db.OCCURRENCE.AsNoTracking().Include(o => o.SUBD_NAME).SingleAsync(o => o.OCC_ID == occId, ct);
        RequireCrossing(occurrence);
        if (!allMileage && !occurrence.SUBD_MILEAGE.HasValue) throw new ArgumentException("crossing_mileage_required");
        var query = _db.TC_LOCATION.AsNoTracking();
        if (mode == "occurrence")
        {
            if (string.IsNullOrWhiteSpace(occurrence.SUBD_NAME?.DESC_ENG)) throw new ArgumentException("crossing_subdivision_required");
            // Legacy matches the occurrence subdivision by English name; TC IDs are not reliable here.
            query = query.Where(c => c.TC_SUBD_NAME == occurrence.SUBD_NAME.DESC_ENG);
        }
        else
        {
            if (!subdivisionId.HasValue || !await _db.SUBD_NAME_L.AnyAsync(s => s.SUBD_NAME_ID == subdivisionId && s.STATUS == 0, ct))
                throw new ArgumentException("crossing_subdivision_required");
            query = query.Where(c => c.TC_SUBD_NAME_ID == subdivisionId);
        }
        if (!allMileage)
        {
            var mileage = occurrence.SUBD_MILEAGE!.Value;
            var lower = Math.Max(0, mileage - 5);
            var upper = mileage + 5;
            query = query.Where(c => c.SUBD_MILEAGE >= lower && c.SUBD_MILEAGE <= upper);
        }
        var total = await query.CountAsync(ct);
        var rows = await query.OrderBy(c => c.SUBD_MILEAGE).ThenBy(c => c.TC_XING_NO)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return new CrossingLookupPageVm { TotalCount = total, Items = _mapper.Map<List<TcLocationVm>>(rows) };
    }

    private async Task ValidateCrossingLookup<T>(int? id, int? previous, string key, CancellationToken ct) where T : class
    {
        if (id.HasValue && !await _db.Set<T>().AnyAsync(row => EF.Property<int>(row, key) == id.Value &&
            (EF.Property<int>(row, "STATUS") == 0 || previous == id), ct)) throw new ArgumentException("crossing_invalid_lookup");
    }

    public async Task SaveCrossingScreenAsync(CrossingVm input, string user, CancellationToken ct)
    {
        if (input.NoTracks is < 1 or > 10) throw new ArgumentException("crossing_tracks_range");
        if (input.XingRoadSpeed is < 0 or > 999 || input.NoXingTrainsDaily is < 0 or > 999 ||
            input.NoXingVehicleDaily is < 0 or > 9999 || input.NoXingSwitchMovementsDaily is < 0 or > 9999 ||
            input.XingAngle is < 0 or > 180 || input.XingGradientPct is < 0 or > 99) throw new ArgumentException("crossing_out_of_range");
        if (input.AntiWhistlingInd is not (null or 0 or 1) || input.SidewalkCrossingInd is not (null or 0 or 1) ||
            input.FlagmanInPositionInd is not (null or 0 or 1)) throw new ArgumentException("crossing_invalid_lookup");

        await _db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            _db.ChangeTracker.Clear();
            await using var transaction = await _db.Database.BeginTransactionAsync(ct);
            var occurrence = await _db.OCCURRENCE.SingleAsync(o => o.OCC_ID == input.OccId, ct);
            RequireCrossing(occurrence);
            var row = await _db.CROSSING.SingleOrDefaultAsync(c => c.OCC_ID == input.OccId, ct);
            await ValidateCrossingLookup<XING_TYPE_L>(input.XingTypeId, row?.XING_TYPE_ID, "XING_TYPE_ID", ct);
            await ValidateCrossingLookup<XING_IMPACT_TYPE_L>(input.XingImpactTypeId, row?.XING_IMPACT_TYPE_ID, "XING_IMPACT_TYPE_ID", ct);
            await ValidateCrossingLookup<XING_LOCATION_L>(input.XingLocationId, row?.XING_LOCATION_ID, "XING_LOCATION_ID", ct);
            await ValidateCrossingLookup<HWY_SIGN_TYPE_L>(input.HwySignTypeId, row?.HWY_SIGN_TYPE_ID, "HWY_SIGN_TYPE_ID", ct);
            await ValidateCrossingLookup<XING_SIGHTLINE_L>(input.XingSightlineId, row?.XING_SIGHTLINE_ID, "XING_SIGHTLINE_ID", ct);
            await ValidateCrossingLookup<XING_ROAD_APPROACH_L>(input.XingRoadApproachId, row?.XING_ROAD_APPROACH_ID, "XING_ROAD_APPROACH_ID", ct);

            // Lookup fields are snapshots. Preserve historical values when unchanged,
            // and resolve any changed selection from the existing TC reference table.
            var changedLocation = input.XingTcNo != row?.XING_TC_NO || input.Street != row?.STREET ||
                input.XingSubdName != row?.XING_SUBD_NAME || input.XingSubdMileage != row?.XING_SUBD_MILEAGE ||
                input.XingSpurName != row?.XING_SPUR_NAME || input.XingSpurMileage != row?.XING_SPUR_MILEAGE;
            if (changedLocation)
            {
                var location = await _db.TC_LOCATION.AsNoTracking().SingleOrDefaultAsync(c => c.TC_XING_NO == input.XingTcNo, ct)
                    ?? throw new ArgumentException("crossing_invalid_location");
                input.Street = location.STREET_NAME;
                input.XingSubdName = location.TC_SUBD_NAME;
                input.XingSubdMileage = location.SUBD_MILEAGE;
                input.XingSpurName = location.SPUR_NAME;
                input.XingSpurMileage = location.SPUR_MILEAGE;
            }
            if (input.XingTcNo?.Length > 6 || input.Street?.Length > 35 || input.XingSubdName?.Length > 40 || input.XingSpurName?.Length > 35 ||
                input.XingSubdMileage is < 0 or > 999.99m || input.XingSpurMileage is < 0 or > 999.99m ||
                (input.XingSubdMileage.HasValue && decimal.Round(input.XingSubdMileage.Value, 2) != input.XingSubdMileage) ||
                (input.XingSpurMileage.HasValue && decimal.Round(input.XingSpurMileage.Value, 2) != input.XingSpurMileage))
                throw new ArgumentException("crossing_invalid_location");

            var privateOrFarm = input.XingTypeId is 3 or 4;
            if (!privateOrFarm)
            {
                if (!string.IsNullOrWhiteSpace(input.XingSubdName))
                {
                    var subdivisions = await _db.SUBD_NAME_L.Where(s => s.STATUS == 0 && s.DESC_ENG == input.XingSubdName.Trim())
                        .OrderBy(s => s.SUBD_NAME_ID).ToListAsync(ct);
                    if (subdivisions.Count > 1 && input.XingSubdMileage.HasValue)
                        subdivisions = subdivisions.Where(s => s.SUBD_START_MILE < input.XingSubdMileage && s.SUBD_END_MILE > input.XingSubdMileage).ToList();
                    if (subdivisions.Count > 1 && occurrence.SUBD_OWNER_ID > 0)
                        subdivisions = subdivisions.Where(s => s.SUBD_OWNER_ID == occurrence.SUBD_OWNER_ID).ToList();
                    var subdivision = subdivisions.FirstOrDefault();
                    if (subdivision is not null && subdivision.SUBD_OWNER_ID != 0)
                    {
                        occurrence.SUBD_NAME_ID = subdivision.SUBD_NAME_ID;
                        occurrence.SUBD_OWNER_ID = subdivision.SUBD_OWNER_ID;
                    }
                }
                occurrence.SUBD_MILEAGE = input.XingSubdMileage;
            }
            input.OccNo = occurrence.OCC_NO;
            input.LastUpdateUser = user;
            input.LastUpdateDt = DateTime.Now;
            var values = _mapper.Map<CROSSING>(input);
            if (row is null) _db.CROSSING.Add(values);
            else _db.Entry(row).CurrentValues.SetValues(values);
            await _db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        });
    }
}
