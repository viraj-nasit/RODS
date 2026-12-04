using Microsoft.EntityFrameworkCore;
using TSB.RODS.Data.Models;

namespace TSB.RODS.Data.Repositories;

public partial class CrossingsRepository
{
    public async Task<AwdScreenVm> GetAwdScreenAsync(int occId, CancellationToken ct)
    {
        var occurrence = await _db.OCCURRENCE.AsNoTracking().SingleAsync(o => o.OCC_ID == occId, ct);
        RequireCrossing(occurrence);
        var row = await _db.AWD.AsNoTracking().SingleOrDefaultAsync(a => a.OCC_ID == occId, ct);
        return new AwdScreenVm { OccDt = occurrence.OCC_DT,
            Awd = row is null ? new AwdVm { OccId = occId, OccNo = occurrence.OCC_NO } : _mapper.Map<AwdVm>(row) };
    }

    public async Task SaveAwdScreenAsync(AwdVm input, string user, CancellationToken ct)
    {
        if (input.AwdDesignSpeed is < 0 or > 999) throw new ArgumentException("awd_speed_invalid");
        if (input.AwdWorkInd is not (null or 0 or 1) || input.AwdAlignmentInd is not (null or 0 or 1) || input.AwdTimeOkInd is not (null or 0 or 1))
            throw new ArgumentException("awd_indicator_invalid");
        await _db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            _db.ChangeTracker.Clear();
            await using var transaction = await _db.Database.BeginTransactionAsync(ct);
            var occurrence = await _db.OCCURRENCE.AsNoTracking().SingleAsync(o => o.OCC_ID == input.OccId, ct);
            RequireCrossing(occurrence);
            var row = await _db.AWD.SingleOrDefaultAsync(a => a.OCC_ID == input.OccId, ct);
            if (!input.AwdTypeId.HasValue)
            {
                if (row?.AWD_TYPE_ID.HasValue == true)
                {
                    // Legacy clears all dependent fields when the selected type is cleared.
                    input.AwdWorkInd = input.AwdAlignmentInd = input.AwdTimeOkInd = input.AwdFeatureId = input.AwdDesignSpeed = null;
                    input.AwdTestDt = null;
                }
                else if ((input.AwdWorkInd.HasValue || input.AwdAlignmentInd.HasValue || input.AwdTimeOkInd.HasValue || input.AwdFeatureId.HasValue || input.AwdDesignSpeed.HasValue || input.AwdTestDt.HasValue) &&
                    (input.AwdWorkInd != row?.AWD_WORK_IND || input.AwdAlignmentInd != row?.AWD_ALIGNMENT_IND || input.AwdTimeOkInd != row?.AWD_TIME_OK_IND ||
                     input.AwdFeatureId != row?.AWD_FEATURE_ID || input.AwdDesignSpeed != row?.AWD_DESIGN_SPEED || input.AwdTestDt?.Date != row?.AWD_TEST_DT?.Date))
                    throw new ArgumentException("awd_type_before_details");
            }
            if (input.AwdTestDt.HasValue)
            {
                if (input.AwdTestDt.Value.Date < new DateTime(1800, 1, 1)) throw new ArgumentException("awd_invalid_date");
                if (input.AwdTestDt.Value.Date > occurrence.OCC_DT.Date) throw new ArgumentException("awd_date_after_occurrence");
                input.AwdTestDt = input.AwdTestDt.Value.Date;
            }
            await ValidateCrossingLookup<AWD_TYPE_L>(input.AwdTypeId, row?.AWD_TYPE_ID, "AWD_TYPE_ID", ct);
            await ValidateCrossingLookup<AWD_FEATURE_L>(input.AwdFeatureId, row?.AWD_FEATURE_ID, "AWD_FEATURE_ID", ct);
            input.OccNo = occurrence.OCC_NO;
            input.LastUpdateUser = user; input.LastUpdateDt = DateTime.Now;
            var values = _mapper.Map<AWD>(input);
            if (row is null) _db.AWD.Add(values); else _db.Entry(row).CurrentValues.SetValues(values);
            await _db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        });
    }
}
