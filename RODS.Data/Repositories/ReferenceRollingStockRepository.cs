using Microsoft.EntityFrameworkCore;
using TSB.RODS.Data;

namespace TSB.RODS.Data.Repositories
{
    public class RollingStockRepository
    {
        private RodsDbContext _db;

        #region Constructor
        public RollingStockRepository(RodsDbContext dbContext)
        {
            _db = dbContext;
        }
        #endregion

        #region rollin stock
        public async Task<IEnumerable<ROLLING_STOCK>> GetRollingStocks(int OCC_ID, int TRAIN_SEQ)
        {
            return await _db.ROLLING_STOCK.Where(w => w.OCC_ID == OCC_ID && w.TRAIN_SEQ == TRAIN_SEQ).ToListAsync();
        }
        public async Task<ROLLING_STOCK> GetRollingStock(int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ)
        {
            return await _db.ROLLING_STOCK.FindAsync(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ);
        }

        public async Task<bool> InsertROLLING_STOCK(ROLLING_STOCK rs)
        {
            TRAIN currentTrain = await _db.TRAIN.Where(t => t.OCC_ID == rs.OCC_ID && t.TRAIN_SEQ == rs.TRAIN_SEQ).Include(o => o.ROLLING_STOCK).SingleOrDefaultAsync();


            if (currentTrain.ROLLING_STOCK.Count() > 0)
            {
                rs.RS_INITIAL_SEQ = currentTrain.ROLLING_STOCK.Max(seq => seq.RS_INITIAL_SEQ) + 1;
            }
            else
            {
                rs.RS_INITIAL_SEQ = 1;
            }

            await _db.ROLLING_STOCK.AddAsync(rs);

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateROLLING_STOCK(ROLLING_STOCK rs)
        {

            ROLLING_STOCK oldW = await _db.ROLLING_STOCK.FindAsync(rs.OCC_ID, rs.TRAIN_SEQ, rs.RS_INITIAL_SEQ);
            _db.Entry(oldW).CurrentValues.SetValues(rs);

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> DeleteROLLING_STOCK(int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ)
        {
            bool isDeleted = false;

            ROLLING_STOCK? rsToDelete = await _db.ROLLING_STOCK.Where(rs => rs.OCC_ID == OCC_ID && rs.TRAIN_SEQ == TRAIN_SEQ && rs.RS_INITIAL_SEQ == RS_INITIAL_SEQ)
                .Include(r => r.EQUIPMENT)
                .Include(r => r.DG_CARGO)
                .Include(r => r.RS_EVACUATION)
                .Include(r => r.EMERGENCY_EQUIPMENT)
                .Include(r => r.CRASHWORTHINESS)
                .FirstOrDefaultAsync();

            if (rsToDelete != null)
            {
                //EQUIPMENT
                if (rsToDelete.EQUIPMENT != null)
                    _db.EQUIPMENT.Remove(rsToDelete.EQUIPMENT);

                //DG_CARGO
                if (rsToDelete.DG_CARGO != null)
                    _db.DG_CARGO.Remove(rsToDelete.DG_CARGO);

                //RS_EVACUATION
                if (rsToDelete.RS_EVACUATION != null)
                    rsToDelete.RS_EVACUATION.Clear();

                //EMERGENCY_EQUIPMENT
                if (rsToDelete.EMERGENCY_EQUIPMENT != null)
                    rsToDelete.EMERGENCY_EQUIPMENT.Clear();

                //CRASHWORTHINESS
                if (rsToDelete.CRASHWORTHINESS != null)
                    _db.CRASHWORTHINESS.Remove(rsToDelete.CRASHWORTHINESS);

                _db.ROLLING_STOCK.Remove(rsToDelete);

                isDeleted = await _db.SaveChangesAsync() != 0;
            }

            return isDeleted;
        }
        #endregion

        #region evacuation
        public async Task<IEnumerable<RS_EVACUATION>> GetEvacuations(int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ)
        {
            return await _db.RS_EVACUATION.Where(w => w.OCC_ID == OCC_ID && w.TRAIN_SEQ == TRAIN_SEQ && w.RS_INITIAL_SEQ == RS_INITIAL_SEQ).ToListAsync();
        }
        public async Task<RS_EVACUATION?> GetEvacuation(int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ, int RS_EVACUATION_SEQ)
        {
            return await _db.RS_EVACUATION.FindAsync(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ, RS_EVACUATION_SEQ);
        }

        public async Task<bool> InsertRS_EVACUATION(RS_EVACUATION e)
        {
            ROLLING_STOCK currentRS = await _db.ROLLING_STOCK.Where(rs => rs.OCC_ID == e.OCC_ID && rs.TRAIN_SEQ == e.TRAIN_SEQ && rs.RS_INITIAL_SEQ == e.RS_INITIAL_SEQ).Include(rs => rs.RS_EVACUATION).FirstAsync();

            if (currentRS.RS_EVACUATION.Count() > 0)
            {
                e.RS_EVACUATION_SEQ = currentRS.RS_EVACUATION.Max(seq => seq.RS_EVACUATION_SEQ) + 1;
            }
            else
            {
                e.RS_EVACUATION_SEQ = 1;
            }

            await _db.RS_EVACUATION.AddAsync(e);

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateRS_EVACUATION(RS_EVACUATION rs)
        {

            RS_EVACUATION? oldW = await _db.RS_EVACUATION.FindAsync(rs.OCC_ID, rs.TRAIN_SEQ, rs.RS_INITIAL_SEQ, rs.RS_EVACUATION_SEQ);
            if (oldW != null)
            {
                _db.Entry(oldW).CurrentValues.SetValues(rs);

                return await _db.SaveChangesAsync() != 0;
            }
            return false;
        }

        public async Task<bool> DeleteRS_EVACUATION(int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ, int RS_EVACUATION_SEQ)
        {
            bool isDeleted = false;

            RS_EVACUATION? oldPd = await _db.RS_EVACUATION.FindAsync(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ, RS_EVACUATION_SEQ);
            if (oldPd != null)
            {
                _db.RS_EVACUATION.Remove(oldPd);
                isDeleted = await _db.SaveChangesAsync() != 0;
            }

            return isDeleted;
        }
        #endregion


        #region emergency equipment
        public async Task<IEnumerable<EMERGENCY_EQUIPMENT>> GetEmergencyEquipments(int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ)
        {
            return await _db.EMERGENCY_EQUIPMENT.Where(w => w.OCC_ID == OCC_ID && w.TRAIN_SEQ == TRAIN_SEQ && w.RS_INITIAL_SEQ == RS_INITIAL_SEQ).ToListAsync();
        }
        public async Task<EMERGENCY_EQUIPMENT?> GetEmergencyEquipmentByOccIdAsync(int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ, int EMERGENCY_EQUIPMENT_SEQ)
        {
            return await _db.EMERGENCY_EQUIPMENT.FindAsync(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ, EMERGENCY_EQUIPMENT_SEQ);
        }

        public async Task<bool> InsertEMERGENCY_EQUIPMENT(EMERGENCY_EQUIPMENT e)
        {
            ROLLING_STOCK currentRS = await _db.ROLLING_STOCK.Where(rs => rs.OCC_ID == e.OCC_ID && rs.TRAIN_SEQ == e.TRAIN_SEQ && rs.RS_INITIAL_SEQ == e.RS_INITIAL_SEQ).Include(rs => rs.EMERGENCY_EQUIPMENT).FirstAsync();

            if (currentRS.EMERGENCY_EQUIPMENT.Count() > 0)
            {
                e.EMERGENCY_EQUIPMENT_SEQ = currentRS.EMERGENCY_EQUIPMENT.Max(seq => seq.EMERGENCY_EQUIPMENT_SEQ) + 1;
            }
            else
            {
                e.EMERGENCY_EQUIPMENT_SEQ = 1;
            }

            await _db.EMERGENCY_EQUIPMENT.AddAsync(e);

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateEMERGENCY_EQUIPMENT(EMERGENCY_EQUIPMENT rs)
        {

            EMERGENCY_EQUIPMENT? oldW = await _db.EMERGENCY_EQUIPMENT.FindAsync(rs.OCC_ID, rs.TRAIN_SEQ, rs.RS_INITIAL_SEQ, rs.EMERGENCY_EQUIPMENT_SEQ);
            if (oldW != null)
            {
                _db.Entry(oldW).CurrentValues.SetValues(rs);

                return await _db.SaveChangesAsync() != 0;
            }
            return false;
        }

        public async Task<bool> DeleteEMERGENCY_EQUIPMENT(int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ, int EMERGENCY_EQUIPMENT_SEQ)
        {
            bool isDeleted = false;

            EMERGENCY_EQUIPMENT? oldPd = await _db.EMERGENCY_EQUIPMENT.FindAsync(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ, EMERGENCY_EQUIPMENT_SEQ);
            if (oldPd != null)
            {
                _db.EMERGENCY_EQUIPMENT.Remove(oldPd);
                isDeleted = await _db.SaveChangesAsync() != 0;
            }

            return isDeleted;
        }
        #endregion

        #region crashworthiness

        public async Task<CRASHWORTHINESS?> GetCRASHWORTHINESS(int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ)
        {
            return await _db.CRASHWORTHINESS.FindAsync(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ);
        }


        public async Task<bool> UpdateCRASHWORTHINESS(CRASHWORTHINESS c)
        {
            CRASHWORTHINESS? oldC = await _db.CRASHWORTHINESS.FindAsync(c.OCC_ID, c.TRAIN_SEQ, c.RS_INITIAL_SEQ);
            if (oldC != null)
            {
                _db.Entry(oldC).CurrentValues.SetValues(c);
            }
            else
            {
                _db.CRASHWORTHINESS.Add(c);
            }

            return await _db.SaveChangesAsync() != 0;
        }

        #endregion

        #region equipment

        public async Task<EQUIPMENT?> GetEQUIPMENT(int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ)
        {
            return await _db.EQUIPMENT.FindAsync(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ);
        }


        public async Task<bool> UpdateEQUIPMENT(EQUIPMENT eq)
        {
            EQUIPMENT? oldEq = await _db.EQUIPMENT.FindAsync(eq.OCC_ID, eq.TRAIN_SEQ, eq.RS_INITIAL_SEQ);
            if (oldEq != null)
            {
                _db.Entry(oldEq).CurrentValues.SetValues(eq);
            }
            else
            {
                _db.EQUIPMENT.Add(eq);
            }

            return await _db.SaveChangesAsync() != 0;
        }

        #endregion

        #region DGCargo

        public async Task<DG_CARGO?> GetDG_CARGO(int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ)
        {
            return await _db.DG_CARGO.FindAsync(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ);
        }


        public async Task<bool> UpdateDG_CARGO(DG_CARGO dG_CARGO)
        {
            bool isUpdated = false;


            DG_CARGO? oldDGC = await _db.DG_CARGO.FindAsync(dG_CARGO.OCC_ID, dG_CARGO.TRAIN_SEQ, dG_CARGO.RS_INITIAL_SEQ);
            if (oldDGC != null)
            {
                _db.Entry(oldDGC).CurrentValues.SetValues(dG_CARGO);
            }
            else
            {
                _db.DG_CARGO.Add(dG_CARGO);
            }

            isUpdated = await _db.SaveChangesAsync() != 0;

            return isUpdated;
        }

        #endregion

    }
}
