using AutoMapper;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;

namespace TSB.RODS.Data.Repositories
{
    public class EnviroConditionRepository
    {
        private RodsDbContext _db;
        private readonly IMapper _mapper;

        #region Constructor
        public EnviroConditionRepository(RodsDbContext dbContext, IMapper mapper)
        {
            _db = dbContext;
            _mapper = mapper;
        }
        #endregion

        public async Task<EnviroConditionVm?> GetEnviroCondition(int OCC_ID)
        {
            return _mapper.Map<EnviroConditionVm>(await _db.ENVIRO_CONDITION.FindAsync(OCC_ID));
        }



        public async Task<bool> UpdateENVIRO_CONDITION(EnviroConditionVm ec)

        {
            ENVIRO_CONDITION? oldEc = await _db.ENVIRO_CONDITION.FindAsync(ec.OccId);
            ENVIRO_CONDITION? newEc = _mapper.Map<ENVIRO_CONDITION>(ec);
            if (oldEc != null)
            {
                _db.Entry(oldEc).CurrentValues.SetValues(newEc);
            }
            else
            {
                _db.ENVIRO_CONDITION.Add(newEc);
            }

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> DeleteENVIRO_CONDITION(int occId)
        {
            bool isSaved = false;

            {
                ENVIRO_CONDITION? ecToDelete = await _db.ENVIRO_CONDITION.FindAsync(occId);
                if (ecToDelete != null)
                {
                    _db.ENVIRO_CONDITION.Remove(ecToDelete);
                    isSaved = await _db.SaveChangesAsync() != 0;
                }
            }
            return isSaved;
        }

    }
}
