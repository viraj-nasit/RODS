using System.Data;
using Microsoft.EntityFrameworkCore;
using TSB.RODS.Data.Models;

namespace TSB.RODS.Data.Repositories;

public partial class ComponentsRepository
{
    public async Task<object> GetScreenAsync(int occId, CancellationToken ct)
    {
        var occurrence = await _db.OCCURRENCE.AsNoTracking().SingleAsync(o => o.OCC_ID == occId, ct);
        return new
        {
            OccId = occId, occurrence.OCC_NO, OccDt = occurrence.OCC_DT,
            Components = await GetComponents(occId),
            Trains = await _db.TRAIN.AsNoTracking().Where(t => t.OCC_ID == occId)
                .Select(t => new { TrainSeq = t.TRAIN_SEQ, TrainNoName = t.TRAIN_NO_NAME }).ToListAsync(ct),
            RollingStocks = await _db.ROLLING_STOCK.AsNoTracking().Where(r => r.OCC_ID == occId)
                .Select(r => new { TrainSeq = r.TRAIN_SEQ, RsInitialSeq = r.RS_INITIAL_SEQ, RsInitialNo = r.RS_INITIAL_NO }).ToListAsync(ct),
            Parts = await _db.PART_NAME_L.AsNoTracking().Select(l => new { Id = l.PART_NAME_ID, DescEng = l.DESC_ENG, DescFre = l.DESC_FRE, Status = l.STATUS }).ToListAsync(ct),
            Labs = await _db.LAB_NAME_L.AsNoTracking().Select(l => new { Id = l.LAB_NAME_ID, DescEng = l.DESC_ENG, DescFre = l.DESC_FRE, Status = l.STATUS }).ToListAsync(ct),
            Manufacturers = await _db.COMPONENT_MANUFACTURER_L.AsNoTracking().Select(l => new { Id = l.COMPONENT_MANUFACTURER_ID, DescEng = l.DESC_ENG, DescFre = l.DESC_FRE, Status = l.STATUS }).ToListAsync(ct)
        };
    }

    public async Task SaveScreenAsync(ComponentVm input, string user, CancellationToken ct)
    {
        if (input.ComponentSeq < 0 || input.SuspectedFailureInd is not (null or 0 or 1) || input.TestedInd is not (null or 0 or 1))
            throw new ArgumentException("components_invalid_value");
        await _db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            _db.ChangeTracker.Clear();
            await SaveScreenTransactionAsync(input, user, ct);
        });
    }

    private async Task SaveScreenTransactionAsync(ComponentVm input, string user, CancellationToken ct)
    {
        // Serialize sequence allocation with insertion; the key is occurrence + component sequence.
        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var occurrence = await _db.OCCURRENCE.SingleOrDefaultAsync(o => o.OCC_ID == input.OccId && o.OCC_NO == input.OccNo, ct)
            ?? throw new KeyNotFoundException();
        var existing = input.ComponentSeq == 0 ? null : await _db.COMPONENT.SingleOrDefaultAsync(c => c.OCC_ID == input.OccId && c.COMPONENT_SEQ == input.ComponentSeq, ct)
            ?? throw new KeyNotFoundException();
        var row = existing ?? new COMPONENT { OCC_ID = occurrence.OCC_ID, OCC_NO = occurrence.OCC_NO,
            COMPONENT_SEQ = (await _db.COMPONENT.Where(c => c.OCC_ID == input.OccId).MaxAsync(c => (int?)c.COMPONENT_SEQ, ct) ?? 0) + 1 };
        row.SUSPECTED_FAILURE_IND = input.SuspectedFailureInd;
        // Preserve an existing inconsistent Legacy combination when its parent is inactive.
        row.TESTED_IND = input.SuspectedFailureInd == 1 ? input.TestedInd : existing?.TESTED_IND;
        if (input.SuspectedFailureInd == 1)
        {
            if (input.PartNameId.HasValue && !await _db.PART_NAME_L.AnyAsync(l => l.PART_NAME_ID == input.PartNameId && (l.STATUS == 0 || existing != null && existing.PART_NAME_ID == l.PART_NAME_ID), ct))
                throw new ArgumentException("components_invalid_lookup");
            var manufacturer = string.IsNullOrWhiteSpace(input.Manufacturer) ? null : await _db.COMPONENT_MANUFACTURER_L.SingleOrDefaultAsync(l => l.DESC_ENG == input.Manufacturer && (l.STATUS == 0 || existing != null && existing.MANUFACTURER == l.DESC_ENG), ct);
            if (!string.IsNullOrWhiteSpace(input.Manufacturer) && manufacturer == null) throw new ArgumentException("components_invalid_lookup");
            if (input.PartModel?.Length > 40) throw new ArgumentException("components_invalid_value");
            if (input.TrainSeq.HasValue && !await _db.TRAIN.AnyAsync(t => t.OCC_ID == input.OccId && t.TRAIN_SEQ == input.TrainSeq, ct))
                throw new ArgumentException("components_invalid_relationship");
            var stock = input.RsInitialSeq.HasValue ? await _db.ROLLING_STOCK.SingleOrDefaultAsync(r => r.OCC_ID == input.OccId && r.TRAIN_SEQ == input.TrainSeq && r.RS_INITIAL_SEQ == input.RsInitialSeq, ct) : null;
            if (input.RsInitialSeq.HasValue && stock == null) throw new ArgumentException("components_invalid_relationship");
            foreach (var date in new[] { input.ManufacturedDt, input.LastOverhaulDt })
                if (date.HasValue && (date.Value.Date < new DateTime(1800, 1, 1) || date.Value.Date > occurrence.OCC_DT.Date))
                    throw new ArgumentException("components_failure_date_range");
            row.PART_NAME_ID = input.PartNameId; row.MANUFACTURER = manufacturer?.DESC_ENG;
            row.PART_MODEL = string.IsNullOrWhiteSpace(input.PartModel) ? null : input.PartModel.Trim();
            row.TRAIN_SEQ = input.TrainSeq; row.RS_INITIAL_SEQ = stock?.RS_INITIAL_SEQ; row.RS_INITIAL_NO = stock?.RS_INITIAL_NO;
            row.MANUFACTURED_DT = input.ManufacturedDt?.Date; row.LAST_OVERHAUL_DT = input.LastOverhaulDt?.Date;
            if (input.TestedInd == 1)
            {
                if (input.LabNameId.HasValue && !await _db.LAB_NAME_L.AnyAsync(l => l.LAB_NAME_ID == input.LabNameId && (l.STATUS == 0 || existing != null && existing.LAB_NAME_ID == l.LAB_NAME_ID), ct))
                    throw new ArgumentException("components_invalid_lookup");
                var project = input.ProjectNo?.Trim();
                if (project?.Length > 10) throw new ArgumentException("components_project_length");
                if (input.DateSent.HasValue && (input.DateSent.Value.Date < occurrence.OCC_DT.Date || input.DateSent.Value.Date > DateTime.Today))
                    throw new ArgumentException("components_sent_date_range");
                row.LAB_NAME_ID = input.LabNameId; row.PROJECT_NO = string.IsNullOrEmpty(project) ? null : project; row.DATE_SENT = input.DateSent?.Date;
            }
        }
        // Inactive details are never copied from the request or cleared from existing records.
        row.LAST_UPDATE_USER = user; row.LAST_UPDATE_DT = DateTime.Now;
        if (existing == null) _db.COMPONENT.Add(row);
        await _db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }
}
