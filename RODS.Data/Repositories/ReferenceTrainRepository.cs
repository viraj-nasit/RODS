using Microsoft.EntityFrameworkCore;
using TSB.RODS.Data;

namespace TSB.RODS.Data.Repositories
{
    public partial class TrainRepository
    {
        private RodsDbContext _db;

        #region Constructor
        public TrainRepository(RodsDbContext dbContext)
        {
            _db = dbContext;
        }
        #endregion

        #region train
        public async Task<TRAIN> GetTrain(int OCC_ID, int TRAIN_SEQ)
        {
            return await _db.TRAIN.FindAsync(OCC_ID, TRAIN_SEQ);
        }

        public async Task<IEnumerable<TRAIN>> GetTrains(int OCC_ID)
        {
            return await _db.TRAIN.Where(t => t.OCC_ID == OCC_ID).ToListAsync();
        }

        public bool UpdateTRAIN(TRAIN newTrain)
        {
            bool isUpdated = false;

            OCCURRENCE occ = _db.OCCURRENCE.Where(o => o.OCC_NO == newTrain.OCC_NO).Include(o => o.TRAIN).SingleOrDefault();

            if (occ != null)
            {
                //Update Occurrence
                _db.Entry(occ).CurrentValues.SetValues(occ);

                //Update child Train
                TRAIN oldTrain = occ.TRAIN.Where(ot => ot.OCC_ID == newTrain.OCC_ID && ot.TRAIN_SEQ == newTrain.TRAIN_SEQ).SingleOrDefault();

                if (oldTrain != null)
                {
                    _db.Entry(oldTrain).CurrentValues.SetValues(newTrain);
                }
                else
                {
                    occ.TRAIN.Add(newTrain);
                }

                isUpdated = _db.SaveChanges() > 0;

            }

            return isUpdated;
        }
        public async Task<bool> DeleteTRAIN(int OCC_ID, int TRAIN_SEQ)
        {
            bool isUpdated = false;

            //Lookup selected train for collection
            TRAIN oldTrain = await _db.TRAIN.Where(ot => ot.OCC_ID == OCC_ID && ot.TRAIN_SEQ == TRAIN_SEQ).SingleOrDefaultAsync();


            ON_TRAIN_INJURIES oToDelete = await _db.ON_TRAIN_INJURIES.FindAsync(OCC_ID, TRAIN_SEQ);
            if (oToDelete != null)
            {
                _db.ON_TRAIN_INJURIES.Remove(oToDelete);
            }

            //Remove train from collection
            if (oldTrain != null)
            {
                _db.TRAIN.Remove(oldTrain);
            }

            isUpdated = await _db.SaveChangesAsync() > 0;

            return isUpdated;
        }
        #endregion
        #region operation
        public async Task<TRAIN_OPERATION> GetTrainOperation(int OCC_ID, int TRAIN_SEQ)
        {
            return await _db.TRAIN_OPERATION.FindAsync(OCC_ID, TRAIN_SEQ);
        }

        public async Task<bool> UpdateTRAIN_OPERATION(TRAIN_OPERATION operation)
        {
            bool isUpdated = false;

            TRAIN currentTrain = await _db.TRAIN.Where(t => t.OCC_NO == operation.OCC_NO && t.TRAIN_SEQ == operation.TRAIN_SEQ).Include(o => o.TRAIN_OPERATION).SingleOrDefaultAsync();

            if (currentTrain != null)
            {

                // AR: Entity values cannot be empty, so we must test first
                // and then either insert or update existing values.
                if (currentTrain.TRAIN_OPERATION == null)
                {
                    // insert new values
                    currentTrain.TRAIN_OPERATION = operation;
                }
                else
                {
                    //overwrite existing values
                    _db.Entry(currentTrain.TRAIN_OPERATION).CurrentValues.SetValues(operation);
                }


                isUpdated = await _db.SaveChangesAsync() > 0;
            }

            return isUpdated;
        }
        #endregion
        #region signal
        public async Task<SIGNAL> GetTrainSignal(int OCC_ID, int TRAIN_SEQ)
        {
            return await _db.SIGNAL.FindAsync(OCC_ID, TRAIN_SEQ);
        }

        public async Task<bool> UpdateSIGNALS(SIGNAL s)
        {
            bool isSaved = false;
            TRAIN currentTrain = await _db.TRAIN.Where(ot => ot.OCC_ID == s.OCC_ID && ot.TRAIN_SEQ == s.TRAIN_SEQ)
                    .Include(ot => ot.SIGNAL).SingleOrDefaultAsync();

            if (currentTrain != null)
            {

                // AR: Entity values cannot be empty, so we must test first
                // and then either insert or update existing values.
                if (currentTrain.SIGNAL == null)
                {
                    // insert new values
                    currentTrain.SIGNAL = s;
                }
                else
                {
                    //overwrite existing values
                    _db.Entry(currentTrain.SIGNAL).CurrentValues.SetValues(s);
                }

                isSaved = await _db.SaveChangesAsync() > 0;

            }

            return isSaved;
        }
        #endregion
        #region wayside equipment
        public async Task<IEnumerable<WAYSIDE_EQUIPMENT>> GetWaysideEquipments(int OCC_ID, int TRAIN_SEQ)
        {
            return await _db.WAYSIDE_EQUIPMENT.Where(w => w.OCC_ID == OCC_ID && w.TRAIN_SEQ == TRAIN_SEQ).ToListAsync();
        }
        public async Task<WAYSIDE_EQUIPMENT> GetWaysideEquipment(int OCC_ID, int TRAIN_SEQ, int WAYSIDE_EQUIPMENT_SEQ)
        {
            return await _db.WAYSIDE_EQUIPMENT.FindAsync(OCC_ID, TRAIN_SEQ, WAYSIDE_EQUIPMENT_SEQ);
        }

        public async Task<bool> InsertWAYSIDE_EQUIPMENT(WAYSIDE_EQUIPMENT w)
        {
            await _db.WAYSIDE_EQUIPMENT.AddAsync(w);

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateWAYSIDE_EQUIPMENT(WAYSIDE_EQUIPMENT w)
        {

            WAYSIDE_EQUIPMENT oldW = await _db.WAYSIDE_EQUIPMENT.FindAsync(w.OCC_ID, w.TRAIN_SEQ, w.WAYSIDE_EQUIPMENT_SEQ);
            _db.Entry(oldW).CurrentValues.SetValues(w);

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> DeleteWAYSIDE_EQUIPMENT(int OCC_ID, int TRAIN_SEQ, int WAYSIDE_EQUIPMENT_SEQ)
        {
            bool isSaved = false;

            WAYSIDE_EQUIPMENT oldW = await _db.WAYSIDE_EQUIPMENT.FindAsync(OCC_ID, TRAIN_SEQ, WAYSIDE_EQUIPMENT_SEQ);
            if (oldW != null)
            {
                _db.WAYSIDE_EQUIPMENT.Remove(oldW);
                isSaved = await _db.SaveChangesAsync() != 0;
            }

            return isSaved;
        }
        #endregion
        #region crew
        public async Task<IEnumerable<TRAIN_CREW>> GetCrewMembers(int OCC_ID, int TRAIN_SEQ)
        {
            return await _db.TRAIN_CREW.Where(w => w.OCC_ID == OCC_ID && w.TRAIN_SEQ == TRAIN_SEQ).ToListAsync();
        }

        public async Task<TRAIN_CREW?> GetCrewMember(int OCC_ID, int TRAIN_SEQ, int CREW_SEQ)
        {
            return await _db.TRAIN_CREW.FindAsync(OCC_ID, TRAIN_SEQ, CREW_SEQ);
        }

        public async Task<bool> UpdateTRAIN_CREW(TRAIN_CREW tc)
        {
            TRAIN_CREW? oldTc = await _db.TRAIN_CREW.FindAsync(tc.OCC_ID, tc.TRAIN_SEQ, tc.CREW_SEQ);
            if (oldTc != null)
            {
                _db.Entry(oldTc).CurrentValues.SetValues(tc);

                return await _db.SaveChangesAsync() != 0;
            }
            return false;
        }

        public async Task<bool> InsertTRAIN_CREW(TRAIN_CREW t)
        {
            TRAIN currentTrain = await _db.TRAIN.Include(train => train.TRAIN_CREW)
                .SingleAsync(train => train.OCC_ID == t.OCC_ID && train.TRAIN_SEQ == t.TRAIN_SEQ);

            if (currentTrain.TRAIN_CREW.Count() > 0)
            {
                t.CREW_SEQ = currentTrain.TRAIN_CREW.Max(seq => seq.CREW_SEQ) + 1;
            }
            else
            {
                t.CREW_SEQ = 1;
            }

            _db.TRAIN_CREW.Add(t);

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> DeleteTRAIN_CREW(int OCC_ID, int TRAIN_SEQ, int CREW_SEQ)
        {
            bool isSaved = false;

            TRAIN_CREW? oldTc = await _db.TRAIN_CREW.FindAsync(OCC_ID, TRAIN_SEQ, CREW_SEQ);
            if (oldTc != null)
            {
                _db.TRAIN_CREW.Remove(oldTc);
                isSaved = await _db.SaveChangesAsync() != 0;
            }

            return isSaved;
        }
        #endregion
    }
}
