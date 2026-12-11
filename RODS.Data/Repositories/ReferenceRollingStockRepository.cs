using Microsoft.EntityFrameworkCore;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;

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

        public async Task<RollingStockSummaryVm> GetSummaryAsync(
            int occId, string occNo, int? trainSeq, CancellationToken ct)
        {
            var trains = await _db.TRAIN.AsNoTracking()
                .Where(train => train.OCC_ID == occId)
                .OrderBy(train => train.TRAIN_SEQ)
                .ToListAsync(ct);
            // Match shared Train selection: zero is an explicitly cleared selection.
            var selected = trainSeq == 0 ? null :
                trains.FirstOrDefault(train => train.TRAIN_SEQ == trainSeq)?.TRAIN_SEQ ?? trains.FirstOrDefault()?.TRAIN_SEQ;
            var records = selected.HasValue
                ? await _db.ROLLING_STOCK.AsNoTracking().Include(row => row.RS_TYPE)
                    .Where(row => row.OCC_ID == occId && row.TRAIN_SEQ == selected.Value)
                    .OrderBy(row => row.POSITION_IN_TRAIN).ThenBy(row => row.RS_INITIAL_SEQ)
                    .ToListAsync(ct)
                : new List<ROLLING_STOCK>();
            return new RollingStockSummaryVm
            {
                OccId = occId,
                OccNo = occNo,
                SelectedTrainSeq = selected,
                Trains = trains.Select(train => new TrainVm(train)).ToList(),
                RollingStocks = records.Select(row => new RollingStockSummaryRowVm(row)).ToList(),
                TotalInvolved = Utilities.RollingStockTotals.Count(records, Enumerations.Enums.RSIndicator.Total),
                TotalDerailed = Utilities.RollingStockTotals.Count(records, Enumerations.Enums.RSIndicator.TotalDerailed),
                TotalDgInvolved = Utilities.RollingStockTotals.Count(records, Enumerations.Enums.RSIndicator.DGCarsInvolved),
                TotalDgReleased = Utilities.RollingStockTotals.Count(records, Enumerations.Enums.RSIndicator.DGReleasedCars),
                HasInconsistentDgRelease = records.Any(row => row.DG_RELEASED_CAR_IND == 1 && row.DG_CAR_IND != 1)
            };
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

        public async Task<EquipmentScreenVm> GetEquipmentScreenAsync(
            int occId,
            string occNo,
            DateTime occurrenceDate,
            int? trainSeq,
            int? rsInitialSeq,
            CancellationToken cancellationToken)
        {
            var trains = await _db.TRAIN.AsNoTracking()
                .Where(train => train.OCC_ID == occId)
                .OrderBy(train => train.TRAIN_SEQ)
                .Select(train => new EquipmentTrainVm
                {
                    TrainSeq = train.TRAIN_SEQ,
                    TrainNoName = train.TRAIN_NO_NAME
                })
                .ToListAsync(cancellationToken);

            var selectedTrainSeq = trainSeq.HasValue
                ? trainSeq.Value == 0 ? null : trainSeq
                : trains.FirstOrDefault()?.TrainSeq;
            if (selectedTrainSeq.HasValue && trains.All(train => train.TrainSeq != selectedTrainSeq.Value))
                throw new ArgumentException("equipment_invalid_selection");

            var rollingStocks = selectedTrainSeq.HasValue
                ? await _db.ROLLING_STOCK.AsNoTracking()
                    .Where(stock => stock.OCC_ID == occId && stock.TRAIN_SEQ == selectedTrainSeq.Value)
                    .OrderBy(stock => stock.RS_INITIAL_SEQ)
                    .Select(stock => new EquipmentRollingStockVm
                    {
                        RsInitialSeq = stock.RS_INITIAL_SEQ,
                        RsInitialNo = stock.RS_INITIAL_NO
                    })
                    .ToListAsync(cancellationToken)
                : [];

            var selectedRsInitialSeq = rsInitialSeq.HasValue
                ? rsInitialSeq.Value == 0 ? null : rsInitialSeq
                : rollingStocks.FirstOrDefault()?.RsInitialSeq;
            if (selectedRsInitialSeq.HasValue &&
                rollingStocks.All(stock => stock.RsInitialSeq != selectedRsInitialSeq.Value))
                throw new ArgumentException("equipment_invalid_selection");

            EquipmentVm? equipment = null;
            if (selectedTrainSeq.HasValue && selectedRsInitialSeq.HasValue)
            {
                var row = await _db.EQUIPMENT.AsNoTracking().FirstOrDefaultAsync(
                    item => item.OCC_ID == occId &&
                        item.TRAIN_SEQ == selectedTrainSeq.Value &&
                        item.RS_INITIAL_SEQ == selectedRsInitialSeq.Value,
                    cancellationToken);
                equipment = row is null ? null : new EquipmentVm(row);
            }

            return new EquipmentScreenVm
            {
                OccId = occId,
                OccNo = occNo,
                OccurrenceDate = occurrenceDate,
                SelectedTrainSeq = selectedTrainSeq,
                SelectedRsInitialSeq = selectedRsInitialSeq,
                Trains = trains,
                RollingStocks = rollingStocks,
                Equipment = equipment
            };
        }

        public async Task SaveEquipmentScreenAsync(
            int occId,
            string occNo,
            DateTime occurrenceDate,
            EquipmentVm input,
            string auditUser,
            CancellationToken cancellationToken)
        {
            if (input.OCC_ID != occId ||
                !string.Equals(input.OCC_NO, occNo, StringComparison.OrdinalIgnoreCase) ||
                input.TRAIN_SEQ <= 0 ||
                input.RS_INITIAL_SEQ <= 0)
                throw new ArgumentException("equipment_invalid_selection");

            var stock = await _db.ROLLING_STOCK
                .Include(item => item.EQUIPMENT)
                .SingleOrDefaultAsync(item =>
                    item.OCC_ID == occId &&
                    item.TRAIN_SEQ == input.TRAIN_SEQ &&
                    item.RS_INITIAL_SEQ == input.RS_INITIAL_SEQ,
                    cancellationToken)
                ?? throw new KeyNotFoundException("Rolling stock not found.");

            if (input.TRUCK_HUNTING_IND is not (null or 0 or 1))
                throw new ArgumentException("equipment_invalid_value");

            if (input.AXLE_LUBE_DT is DateTime lubeDate &&
                (lubeDate.Date < new DateTime(1800, 1, 1) || lubeDate.Date > occurrenceDate.Date))
                throw new ArgumentException("equipment_invalid_date");

            await ValidateEquipmentLookup<STATION_L>(input.CAR_ORIGIN_ID, stock.EQUIPMENT?.CAR_ORIGIN_ID, "STATION_ID", cancellationToken);
            await ValidateEquipmentLookup<STATION_LAST_CERT_CAR_L>(input.STATION_LAST_CERT_CAR_ID, stock.EQUIPMENT?.STATION_LAST_CERT_CAR_ID, "STATION_LAST_CERT_CAR_ID", cancellationToken);
            await ValidateEquipmentLookup<SILL_TYPE_L>(input.SILL_TYPE_ID, stock.EQUIPMENT?.SILL_TYPE_ID, "SILL_TYPE_ID", cancellationToken);
            await ValidateEquipmentLookup<STATION_L>(input.BRAKE_STATION_LAST_TEST_ID, stock.EQUIPMENT?.BRAKE_STATION_LAST_TEST_ID, "STATION_ID", cancellationToken);
            await ValidateEquipmentLookup<BRAKE_TEST_TYPE_L>(input.BRAKE_TEST_TYPE_ID, stock.EQUIPMENT?.BRAKE_TEST_TYPE_ID, "BRAKE_TEST_TYPE_ID", cancellationToken);
            await ValidateEquipmentLookup<BRAKE_BEAM_TYPE_L>(input.BRAKE_BEAM_TYPE_ID, stock.EQUIPMENT?.BRAKE_BEAM_TYPE_ID, "BRAKE_BEAM_TYPE_ID", cancellationToken);
            await ValidateEquipmentLookup<HANDBRAKE_TYPE_L>(input.HANDBRAKE_TYPE_ID, stock.EQUIPMENT?.HANDBRAKE_TYPE_ID, "HANDBRAKE_TYPE_ID", cancellationToken);
            await ValidateEquipmentLookup<LOCATION_L>(input.BRAKE_LOCATION_ID, stock.EQUIPMENT?.BRAKE_LOCATION_ID, "LOCATION_ID", cancellationToken);
            await ValidateEquipmentLookup<DRAFT_GEAR_TYPE_L>(input.DRAFT_GEAR_TYPE_ID, stock.EQUIPMENT?.DRAFT_GEAR_TYPE_ID, "DRAFT_GEAR_TYPE_ID", cancellationToken);
            await ValidateEquipmentLookup<DRAFT_LOCATION_L>(input.DRAFT_LOCATION_ID, stock.EQUIPMENT?.DRAFT_LOCATION_ID, "DRAFT_LOCATION_ID", cancellationToken);
            await ValidateEquipmentLookup<COUPLER_TYPE_L>(input.COUPLER_TYPE_ID, stock.EQUIPMENT?.COUPLER_TYPE_ID, "COUPLER_TYPE_ID", cancellationToken);
            await ValidateEquipmentLookup<LOCATION_L>(input.TRUCK_LOCATION_ID, stock.EQUIPMENT?.TRUCK_LOCATION_ID, "LOCATION_ID", cancellationToken);
            await ValidateEquipmentLookup<JOURNAL_SIZE_L>(input.AXLE_JOURNAL_SIZE_ID, stock.EQUIPMENT?.AXLE_JOURNAL_SIZE_ID, "JOURNAL_SIZE_ID", cancellationToken);
            await ValidateEquipmentLookup<LOCATION_L>(input.AXLE_LOCATION_ID, stock.EQUIPMENT?.AXLE_LOCATION_ID, "LOCATION_ID", cancellationToken);
            await ValidateEquipmentLookup<WHEEL_DIAMETER_L>(input.WHEEL_DIAMETER_ID, stock.EQUIPMENT?.WHEEL_DIAMETER_ID, "WHEEL_DIAMETER_ID", cancellationToken);
            await ValidateEquipmentLookup<WHEEL_CLASS_L>(input.WHEEL_CLASS_ID, stock.EQUIPMENT?.WHEEL_CLASS_ID, "WHEEL_CLASS_ID", cancellationToken);
            await ValidateEquipmentLookup<WHEEL_TYPE_L>(input.WHEEL_TYPE_ID, stock.EQUIPMENT?.WHEEL_TYPE_ID, "WHEEL_TYPE_ID", cancellationToken);
            await ValidateEquipmentLookup<LOCATION_L>(input.WHEEL_LOCATION_ID, stock.EQUIPMENT?.WHEEL_LOCATION_ID, "LOCATION_ID", cancellationToken);

            var equipment = input.ToEntity(stock.EQUIPMENT);
            equipment.OCC_ID = occId;
            equipment.OCC_NO = occNo;
            equipment.TRAIN_SEQ = stock.TRAIN_SEQ;
            equipment.RS_INITIAL_SEQ = stock.RS_INITIAL_SEQ;
            equipment.RS_INITIAL_NO = stock.RS_INITIAL_NO;
            equipment.LAST_UPDATE_USER = auditUser;
            equipment.LAST_UPDATE_DT = DateTime.Now;
            if (stock.EQUIPMENT is null)
                _db.EQUIPMENT.Add(equipment);

            await _db.SaveChangesAsync(cancellationToken);
        }

        private async Task ValidateEquipmentLookup<T>(
            int? id,
            int? previous,
            string key,
            CancellationToken cancellationToken)
            where T : class
        {
            if (id.HasValue && !await _db.Set<T>().AnyAsync(row =>
                EF.Property<int>(row, key) == id.Value &&
                (id == previous || EF.Property<int>(row, "STATUS") == 0),
                cancellationToken))
                throw new ArgumentException("equipment_invalid_lookup");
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
