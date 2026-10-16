using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;

namespace TSB.RODS.Data.Repositories
{
    public class InjuriesRepository
    {
        private RodsDbContext _db;
        private readonly IMapper _mapper;

        #region Constructor
        public InjuriesRepository(RodsDbContext dbContext, IMapper mapper)
        {
            _db = dbContext;
            _mapper = mapper;
        }
        #endregion

        public async Task<OffTrainInjuriesVm?> GetOffTrainInjuries(int OCC_ID)
        {
            return _mapper.Map<OffTrainInjuriesVm>(await _db.OFF_TRAIN_INJURIES.FindAsync(OCC_ID));
        }

        public async Task<OnTrainInjuriesVm?> GetOnTrainInjuries(int OCC_ID, int TRAIN_SEQ)
        {
            return _mapper.Map<OnTrainInjuriesVm>(await _db.ON_TRAIN_INJURIES.FindAsync(OCC_ID, TRAIN_SEQ));
        }

        public async Task<TotalInjuriesVm> GetTotalInjuries(int OCC_ID)
        {
            int totalFatal = 0;
            int totalSerious = 0;
            int totalMinor = 0;
            int totalEmployee = 0;
            int totalOther = 0;
            int totalPassenger = 0;
            int totalMotorPass = 0;
            int totalMotorist = 0;
            int totalPedestrian = 0;
            int totalTrespasser = 0;

            OFF_TRAIN_INJURIES? offTrainInjuries = await _db.OFF_TRAIN_INJURIES.Where(o => o.OCC_ID == OCC_ID).FirstOrDefaultAsync();

            if (offTrainInjuries != null)
            {
                // Off Train Fatal
                totalFatal += offTrainInjuries.OFF_FATAL_EMPLOYEE == null ? 0 : (int)offTrainInjuries.OFF_FATAL_EMPLOYEE;
                totalFatal += offTrainInjuries.OFF_FATAL_MOTOR_PASS == null ? 0 : (int)offTrainInjuries.OFF_FATAL_MOTOR_PASS;
                totalFatal += offTrainInjuries.OFF_FATAL_MOTORIST == null ? 0 : (int)offTrainInjuries.OFF_FATAL_MOTORIST;
                totalFatal += offTrainInjuries.OFF_FATAL_OTHER == null ? 0 : (int)offTrainInjuries.OFF_FATAL_OTHER;
                totalFatal += offTrainInjuries.OFF_FATAL_PASSENGER == null ? 0 : (int)offTrainInjuries.OFF_FATAL_PASSENGER;
                totalFatal += offTrainInjuries.OFF_FATAL_PEDESTRIAN == null ? 0 : (int)offTrainInjuries.OFF_FATAL_PEDESTRIAN;
                totalFatal += offTrainInjuries.OFF_FATAL_TRESPASSER == null ? 0 : (int)offTrainInjuries.OFF_FATAL_TRESPASSER;

                // Off Train Serious
                totalSerious += offTrainInjuries.OFF_SERIOUS_EMPLOYEE == null ? 0 : (int)offTrainInjuries.OFF_SERIOUS_EMPLOYEE;
                totalSerious += offTrainInjuries.OFF_SERIOUS_MOTOR_PASS == null ? 0 : (int)offTrainInjuries.OFF_SERIOUS_MOTOR_PASS;
                totalSerious += offTrainInjuries.OFF_SERIOUS_MOTORIST == null ? 0 : (int)offTrainInjuries.OFF_SERIOUS_MOTORIST;
                totalSerious += offTrainInjuries.OFF_SERIOUS_OTHER == null ? 0 : (int)offTrainInjuries.OFF_SERIOUS_OTHER;
                totalSerious += offTrainInjuries.OFF_SERIOUS_PASSENGER == null ? 0 : (int)offTrainInjuries.OFF_SERIOUS_PASSENGER;
                totalSerious += offTrainInjuries.OFF_SERIOUS_PEDESTRIAN == null ? 0 : (int)offTrainInjuries.OFF_SERIOUS_PEDESTRIAN;
                totalSerious += offTrainInjuries.OFF_SERIOUS_TRESPASSER == null ? 0 : (int)offTrainInjuries.OFF_SERIOUS_TRESPASSER;

                // Off Train Minor
                totalMinor += offTrainInjuries.OFF_MINOR_EMPLOYEE == null ? 0 : (int)offTrainInjuries.OFF_MINOR_EMPLOYEE;
                totalMinor += offTrainInjuries.OFF_MINOR_MOTOR_PASS == null ? 0 : (int)offTrainInjuries.OFF_MINOR_MOTOR_PASS;
                totalMinor += offTrainInjuries.OFF_MINOR_MOTORIST == null ? 0 : (int)offTrainInjuries.OFF_MINOR_MOTORIST;
                totalMinor += offTrainInjuries.OFF_MINOR_OTHER == null ? 0 : (int)offTrainInjuries.OFF_MINOR_OTHER;
                totalMinor += offTrainInjuries.OFF_MINOR_PASSENGER == null ? 0 : (int)offTrainInjuries.OFF_MINOR_PASSENGER;
                totalMinor += offTrainInjuries.OFF_MINOR_PEDESTRIAN == null ? 0 : (int)offTrainInjuries.OFF_MINOR_PEDESTRIAN;
                totalMinor += offTrainInjuries.OFF_MINOR_TRESPASSER == null ? 0 : (int)offTrainInjuries.OFF_MINOR_TRESPASSER;

                // Off Train Employee
                totalEmployee += offTrainInjuries.OFF_FATAL_EMPLOYEE == null ? 0 : (int)offTrainInjuries.OFF_FATAL_EMPLOYEE;
                totalEmployee += offTrainInjuries.OFF_SERIOUS_EMPLOYEE == null ? 0 : (int)offTrainInjuries.OFF_SERIOUS_EMPLOYEE;
                totalEmployee += offTrainInjuries.OFF_MINOR_EMPLOYEE == null ? 0 : (int)offTrainInjuries.OFF_MINOR_EMPLOYEE;

                // Off Train Motor Pass
                totalMotorPass += offTrainInjuries.OFF_FATAL_MOTOR_PASS == null ? 0 : (int)offTrainInjuries.OFF_FATAL_MOTOR_PASS;
                totalMotorPass += offTrainInjuries.OFF_SERIOUS_MOTOR_PASS == null ? 0 : (int)offTrainInjuries.OFF_SERIOUS_MOTOR_PASS;
                totalMotorPass += offTrainInjuries.OFF_MINOR_MOTOR_PASS == null ? 0 : (int)offTrainInjuries.OFF_MINOR_MOTOR_PASS;

                // Off Train Motorist
                totalMotorist += offTrainInjuries.OFF_FATAL_MOTORIST == null ? 0 : (int)offTrainInjuries.OFF_FATAL_MOTORIST;
                totalMotorist += offTrainInjuries.OFF_SERIOUS_MOTORIST == null ? 0 : (int)offTrainInjuries.OFF_SERIOUS_MOTORIST;
                totalMotorist += offTrainInjuries.OFF_MINOR_MOTORIST == null ? 0 : (int)offTrainInjuries.OFF_MINOR_MOTORIST;

                // Off Train Other
                totalOther += offTrainInjuries.OFF_FATAL_OTHER == null ? 0 : (int)offTrainInjuries.OFF_FATAL_OTHER;
                totalOther += offTrainInjuries.OFF_SERIOUS_OTHER == null ? 0 : (int)offTrainInjuries.OFF_SERIOUS_OTHER;
                totalOther += offTrainInjuries.OFF_MINOR_OTHER == null ? 0 : (int)offTrainInjuries.OFF_MINOR_OTHER;

                // Off Train Passenger
                totalPassenger += offTrainInjuries.OFF_FATAL_PASSENGER == null ? 0 : (int)offTrainInjuries.OFF_FATAL_PASSENGER;
                totalPassenger += offTrainInjuries.OFF_SERIOUS_PASSENGER == null ? 0 : (int)offTrainInjuries.OFF_SERIOUS_PASSENGER;
                totalPassenger += offTrainInjuries.OFF_MINOR_PASSENGER == null ? 0 : (int)offTrainInjuries.OFF_MINOR_PASSENGER;

                // Off Train Pedestrian
                totalPedestrian += offTrainInjuries.OFF_FATAL_PEDESTRIAN == null ? 0 : (int)offTrainInjuries.OFF_FATAL_PEDESTRIAN;
                totalPedestrian += offTrainInjuries.OFF_SERIOUS_PEDESTRIAN == null ? 0 : (int)offTrainInjuries.OFF_SERIOUS_PEDESTRIAN;
                totalPedestrian += offTrainInjuries.OFF_MINOR_PEDESTRIAN == null ? 0 : (int)offTrainInjuries.OFF_MINOR_PEDESTRIAN;

                // Off Train Trespasser
                totalTrespasser += offTrainInjuries.OFF_FATAL_TRESPASSER == null ? 0 : (int)offTrainInjuries.OFF_FATAL_TRESPASSER;
                totalTrespasser += offTrainInjuries.OFF_SERIOUS_TRESPASSER == null ? 0 : (int)offTrainInjuries.OFF_SERIOUS_TRESPASSER;
                totalTrespasser += offTrainInjuries.OFF_MINOR_TRESPASSER == null ? 0 : (int)offTrainInjuries.OFF_MINOR_TRESPASSER;
            }

            List<ON_TRAIN_INJURIES> onTrainInjuries = await _db.ON_TRAIN_INJURIES.Where(o => o.OCC_ID == OCC_ID).ToListAsync();

            foreach (ON_TRAIN_INJURIES onTrainInjury in onTrainInjuries)
            {
                // On Train Fatal
                totalFatal += onTrainInjury.ON_FATAL_EMPLOYEE == null ? 0 : (int)onTrainInjury.ON_FATAL_EMPLOYEE;
                totalFatal += onTrainInjury.ON_FATAL_OTHER == null ? 0 : (int)onTrainInjury.ON_FATAL_OTHER;
                totalFatal += onTrainInjury.ON_FATAL_PASSENGER == null ? 0 : (int)onTrainInjury.ON_FATAL_PASSENGER;

                // On Train Serious
                totalSerious += onTrainInjury.ON_SERIOUS_EMPLOYEE == null ? 0 : (int)onTrainInjury.ON_SERIOUS_EMPLOYEE;
                totalSerious += onTrainInjury.ON_SERIOUS_OTHER == null ? 0 : (int)onTrainInjury.ON_SERIOUS_OTHER;
                totalSerious += onTrainInjury.ON_SERIOUS_PASSENGER == null ? 0 : (int)onTrainInjury.ON_SERIOUS_PASSENGER;

                // On Train Minor
                totalMinor += onTrainInjury.ON_MINOR_EMPLOYEE == null ? 0 : (int)onTrainInjury.ON_MINOR_EMPLOYEE;
                totalMinor += onTrainInjury.ON_MINOR_OTHER == null ? 0 : (int)onTrainInjury.ON_MINOR_OTHER;
                totalMinor += onTrainInjury.ON_MINOR_PASSENGER == null ? 0 : (int)onTrainInjury.ON_MINOR_PASSENGER;

                // On Train Employee
                totalEmployee += onTrainInjury.ON_FATAL_EMPLOYEE == null ? 0 : (int)onTrainInjury.ON_FATAL_EMPLOYEE;
                totalEmployee += onTrainInjury.ON_SERIOUS_EMPLOYEE == null ? 0 : (int)onTrainInjury.ON_SERIOUS_EMPLOYEE;
                totalEmployee += onTrainInjury.ON_MINOR_EMPLOYEE == null ? 0 : (int)onTrainInjury.ON_MINOR_EMPLOYEE;

                // On Train Other
                totalOther += onTrainInjury.ON_FATAL_OTHER == null ? 0 : (int)onTrainInjury.ON_FATAL_OTHER;
                totalOther += onTrainInjury.ON_SERIOUS_OTHER == null ? 0 : (int)onTrainInjury.ON_SERIOUS_OTHER;
                totalOther += onTrainInjury.ON_MINOR_OTHER == null ? 0 : (int)onTrainInjury.ON_MINOR_OTHER;

                // On Train Passenger
                totalPassenger += onTrainInjury.ON_FATAL_PASSENGER == null ? 0 : (int)onTrainInjury.ON_FATAL_PASSENGER;
                totalPassenger += onTrainInjury.ON_SERIOUS_PASSENGER == null ? 0 : (int)onTrainInjury.ON_SERIOUS_PASSENGER;
                totalPassenger += onTrainInjury.ON_MINOR_PASSENGER == null ? 0 : (int)onTrainInjury.ON_MINOR_PASSENGER;
            }

            TotalInjuriesVm totalInjuries = new TotalInjuriesVm();
            totalInjuries.TotalFatal = totalFatal;
            totalInjuries.TotalSerious = totalSerious;
            totalInjuries.TotalMinor = totalMinor;
            totalInjuries.TotalEmployee = totalEmployee;
            totalInjuries.TotalMotorVehPass = totalMotorPass;
            totalInjuries.TotalMotorist = totalMotorist;
            totalInjuries.TotalOther = totalOther;
            totalInjuries.TotalPedestrian = totalPedestrian;
            totalInjuries.TotalPassenger = totalPassenger;
            totalInjuries.TotalTrespasser = totalTrespasser;
            return totalInjuries;
        }


        public async Task<bool> UpdateOffTrainInjuries(OffTrainInjuriesVm offTrainInjuries)
        {
            OFF_TRAIN_INJURIES? oldInjury = await _db.OFF_TRAIN_INJURIES.FindAsync(offTrainInjuries.OccId);
            OFF_TRAIN_INJURIES? newInjury = _mapper.Map<OFF_TRAIN_INJURIES>(offTrainInjuries);

            if (oldInjury != null)
            {
                _db.Entry(oldInjury).CurrentValues.SetValues(newInjury);
            }
            else
            {
                _db.OFF_TRAIN_INJURIES.Add(newInjury);
            }

            bool updated = await _db.SaveChangesAsync() > 0;
            return updated;
        }

        public async Task<bool> UpdateOnTrainInjuries(OnTrainInjuriesVm onTrainInjuries)
        {
            ON_TRAIN_INJURIES? oldInjury = await _db.ON_TRAIN_INJURIES.FindAsync(onTrainInjuries.OccId, onTrainInjuries.TrainSeq);
            ON_TRAIN_INJURIES? newInjury = _mapper.Map<ON_TRAIN_INJURIES>(onTrainInjuries);

            if (oldInjury != null)
            {
                _db.Entry(oldInjury).CurrentValues.SetValues(newInjury);
            }
            else
            {
                _db.ON_TRAIN_INJURIES.Add(newInjury);
            }

            return await _db.SaveChangesAsync() > 0;
        }
    }
}
