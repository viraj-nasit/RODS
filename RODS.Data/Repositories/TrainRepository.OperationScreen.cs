using System.Data;
using Microsoft.EntityFrameworkCore;
using TSB.RODS.Data.Models;

namespace TSB.RODS.Data.Repositories;

public partial class TrainRepository
{
    public async Task<int> SaveTrainOperationScreenAsync(TrainOperationVm input, string user, CancellationToken ct)
    {
        if (input.Tso is < 0 or > 999 || input.EquipmentRestriction is < 0 or > 999 ||
            input.Pso is < 0 or > 999 || input.Dgs is < 0 or > 999)
            throw new ArgumentException("train_operation_speed_invalid");
        if (input.SignalInd is not (null or 0 or 1) || input.MiscInd is not (null or 0 or 1) ||
            input.EventRecorderInd is not (null or 0 or 1) || input.RecorderWorkInd is not (null or 0 or 1) ||
            input.RecorderDownloadedInd is not (null or 0 or 1) || input.CommunicationRecordedInd is not (null or 0 or 1) ||
            input.WhistleSoundedInd is not (null or 0 or 1)) throw new ArgumentException("train_operation_indicator_invalid");

        await _db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            _db.ChangeTracker.Clear();
            await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var train = await _db.TRAIN.Include(t => t.TRAIN_OPERATION)
                .SingleOrDefaultAsync(t => t.OCC_ID == input.OccId && t.TRAIN_SEQ == input.TrainSeq, ct)
                ?? throw new KeyNotFoundException("Train not found.");
            var previous = train.TRAIN_OPERATION;
            await ValidateTrainLookup<MAIN_TRACK_AUTHORIZATION_L>(input.MainTrackAuthorizationId, previous?.MAIN_TRACK_AUTHORIZATION_ID, "MAIN_TRACK_AUTHORIZATION_ID", ct);
            await ValidateTrainLookup<MOVEMENT_CONTROL_TYPE_L>(input.MovementControlTypeId, previous?.MOVEMENT_CONTROL_TYPE_ID, "MOVEMENT_CONTROL_TYPE_ID", ct);
            await ValidateTrainLookup<STATION_L>(input.CrewOriginId, previous?.CREW_ORIGIN_ID, "STATION_ID", ct);
            await ValidateTrainLookup<STATION_L>(input.CrewDestinationId, previous?.CREW_DESTINATION_ID, "STATION_ID", ct);
            train.TRAIN_OPERATION ??= new TRAIN_OPERATION { OCC_ID = train.OCC_ID, OCC_NO = train.OCC_NO, TRAIN_SEQ = train.TRAIN_SEQ };
            var operation = train.TRAIN_OPERATION;
            // Assign only Operation-screen fields. The four main Train fields must survive this save.
            operation.TSO = input.Tso;
            operation.EQUIPMENT_RESTRICTION = input.EquipmentRestriction;
            operation.PSO = input.Pso;
            operation.DGS = input.Dgs;
            operation.SIGNAL_IND = input.SignalInd;
            operation.MISC_IND = input.MiscInd;
            operation.MAIN_TRACK_AUTHORIZATION_ID = input.MainTrackAuthorizationId;
            operation.MOVEMENT_CONTROL_TYPE_ID = input.MovementControlTypeId;
            operation.EVENT_RECORDER_IND = input.EventRecorderInd;
            operation.RECORDER_WORK_IND = input.RecorderWorkInd;
            operation.RECORDER_DOWNLOADED_IND = input.RecorderDownloadedInd;
            operation.COMMUNICATION_RECORDED_IND = input.CommunicationRecordedInd;
            operation.WHISTLE_SOUNDED_IND = input.WhistleSoundedInd;
            operation.CREW_ORIGIN_ID = input.CrewOriginId;
            operation.CREW_DESTINATION_ID = input.CrewDestinationId;
            var now = DateTime.Now;
            train.LAST_UPDATE_USER = operation.LAST_UPDATE_USER = user;
            train.LAST_UPDATE_DT = operation.LAST_UPDATE_DT = now;
            await _db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        });
        return input.TrainSeq;
    }
}
