using System.Data;
using Microsoft.EntityFrameworkCore;
using TSB.RODS.Data.Models;

namespace TSB.RODS.Data.Repositories;

public partial class TracksRepository
{
    public async Task<TrackScreenVm> GetTrackScreenAsync(int occId, string occNo, CancellationToken ct)
    {
        var track = await _db.TRACK.AsNoTracking().SingleOrDefaultAsync(t => t.OCC_ID == occId, ct);
        var inspections = await _db.TRACK_INSPECT.AsNoTracking().Where(i => i.OCC_ID == occId)
            .OrderByDescending(i => i.TRACK_INSPECT_DT).ThenByDescending(i => i.TRACK_INSPECT_SEQ).ToListAsync(ct);
        return new TrackScreenVm
        {
            Track = track is null ? new TrackVm { OCC_ID = occId, OCC_NO = occNo } : new TrackVm(track),
            Inspections = inspections.Select(i => new TrackInspectVm(i)).ToList()
        };
    }

    private async Task ValidateLookup<T>(int? id, int? previous, string key, CancellationToken ct) where T : class
    {
        if (id.HasValue && !await _db.Set<T>().AnyAsync(row => EF.Property<int>(row, key) == id.Value &&
            (id == previous || EF.Property<int>(row, "STATUS") == 0), ct))
            throw new ArgumentException("Select an available lookup value.");
    }

    private async Task<TRACK> ApplyTrackAsync(TrackVm input, string user, CancellationToken ct)
    {
        if ((input.TRACK_NO_NAME?.Length ?? 0) > 20 || input.NO_TRACKS_INVOLVED is < 0 or > 99 ||
            input.TRACK_INSPECT_IND is not (null or 0 or 1)) throw new ArgumentException("Invalid track details.");
        var track = await _db.TRACK.SingleOrDefaultAsync(t => t.OCC_ID == input.OCC_ID, ct);
        await ValidateLookup<TRACK_TYPE_L>(input.TRACK_TYPE_ID, track?.TRACK_TYPE_ID, "TRACK_TYPE_ID", ct);
        await ValidateLookup<TRACK_OWNER_L>(input.TRACK_OWNER_ID, track?.TRACK_OWNER_ID, "TRACK_OWNER_ID", ct);
        await ValidateLookup<YARD_TYPE_L>(input.YARD_TYPE_ID, track?.YARD_TYPE_ID, "YARD_TYPE_ID", ct);
        await ValidateLookup<YARD_OWNER_L>(input.YARD_OWNER_ID, track?.YARD_OWNER_ID, "YARD_OWNER_ID", ct);
        await ValidateLookup<YARD_NAME_L>(input.YARD_NAME_ID, track?.YARD_NAME_ID, "YARD_NAME_ID", ct);
        if (track is null)
        {
            track = new TRACK { OCC_ID = input.OCC_ID, OCC_NO = input.OCC_NO };
            _db.TRACK.Add(track);
        }
        track.TRACK_NO_NAME = input.TRACK_NO_NAME;
        track.NO_TRACKS_INVOLVED = input.NO_TRACKS_INVOLVED;
        track.TRACK_TYPE_ID = input.TRACK_TYPE_ID;
        track.TRACK_OWNER_ID = input.TRACK_OWNER_ID;
        track.YARD_TYPE_ID = input.YARD_TYPE_ID;
        track.YARD_OWNER_ID = input.YARD_OWNER_ID;
        track.YARD_NAME_ID = input.YARD_NAME_ID;
        track.TRACK_INSPECT_IND = input.TRACK_INSPECT_IND;
        // Preserve fields not exposed on Legacy's Track screen, including SPUR_MILEAGE.
        track.LAST_UPDATE_USER = user;
        track.LAST_UPDATE_DT = DateTime.Now;
        return track;
    }

    public async Task SaveTrackScreenAsync(TrackVm input, string user, CancellationToken ct)
    {
        await ApplyTrackAsync(input, user, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task SaveTrackInspectionAsync(TrackInspectionSaveVm input, int sequence, string user, CancellationToken ct)
    {
        if (input.Track.TRACK_INSPECT_IND != 1) throw new ArgumentException("The track must be marked Inspected.");
        if (input.Inspection.TRACK_INSPECT_DT is DateTime date &&
            (date.Date < new DateTime(1800, 1, 1) || date.Date > DateTime.Today))
            throw new ArgumentException("Inspection date must be between 1800 and today.");
        await _db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            // A retry must reload entities rather than reuse state from a rolled-back attempt.
            _db.ChangeTracker.Clear();
            await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var track = await ApplyTrackAsync(input.Track, user, ct);
            TRACK_INSPECT inspection;
            if (sequence == 0)
            {
                var maximum = await _db.TRACK_INSPECT.Where(i => i.OCC_ID == track.OCC_ID)
                    .MaxAsync(i => (int?)i.TRACK_INSPECT_SEQ, ct) ?? 0;
                inspection = new TRACK_INSPECT { OCC_ID = track.OCC_ID, OCC_NO = track.OCC_NO,
                    TRACK_INSPECT_SEQ = maximum + 1, OCC = track };
                _db.TRACK_INSPECT.Add(inspection);
            }
            else inspection = await _db.TRACK_INSPECT.SingleOrDefaultAsync(i => i.OCC_ID == track.OCC_ID &&
                i.TRACK_INSPECT_SEQ == sequence, ct) ?? throw new KeyNotFoundException("Inspection not found.");
            await ValidateLookup<TRACK_INSPECT_TYPE_L>(input.Inspection.TRACK_INSPECT_TYPE_ID,
                inspection.TRACK_INSPECT_TYPE_ID, "TRACK_INSPECT_TYPE_ID", ct);
            inspection.TRACK_INSPECT_TYPE_ID = input.Inspection.TRACK_INSPECT_TYPE_ID;
            inspection.TRACK_INSPECT_DT = input.Inspection.TRACK_INSPECT_DT?.Date;
            inspection.LAST_UPDATE_USER = user;
            inspection.LAST_UPDATE_DT = DateTime.Now;
            await _db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        });
    }

    public async Task DeleteTrackInspectionAsync(TrackVm input, int sequence, string user, CancellationToken ct)
    {
        if (input.TRACK_INSPECT_IND != 1) throw new ArgumentException("The track must be marked Inspected.");
        await _db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            _db.ChangeTracker.Clear();
            await using var transaction = await _db.Database.BeginTransactionAsync(ct);
            await ApplyTrackAsync(input, user, ct);
            var inspection = await _db.TRACK_INSPECT.SingleOrDefaultAsync(i => i.OCC_ID == input.OCC_ID &&
                i.TRACK_INSPECT_SEQ == sequence, ct) ?? throw new KeyNotFoundException("Inspection not found.");
            _db.TRACK_INSPECT.Remove(inspection);
            // Legacy leaves TRACK_INSPECT_IND unchanged, including after deleting the last record.
            await _db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        });
    }
}
