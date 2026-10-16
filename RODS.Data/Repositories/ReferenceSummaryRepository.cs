using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;
using static TSB.RODS.Data.Enumerations.Enums;

namespace TSB.RODS.Data.Repositories
{
    public class SummaryRepository
    {
        private RodsDbContext _db;
        private readonly ILogger<SummaryRepository> _logger;
        private readonly IMapper _mapper;

        public SummaryRepository(ILoggerFactory loggerFactory, RodsDbContext dbContext, IMapper mapper)
        {
            _db = dbContext;
            _logger = loggerFactory.CreateLogger<SummaryRepository>();
            _mapper = mapper;
        }

        public async Task<PropertyDamageVm> GetPropertyDamageAsync(int occId, int propDmgSeq) =>
            _mapper.Map<PropertyDamageVm>(await _db.PROPERTY_DAMAGE.FindAsync(occId, propDmgSeq));

        public async Task<PropertyTypeVm> GetPropertyTypeByIdAsync(int propId) => _mapper.Map<PropertyTypeVm>(await _db.PROPERTY_TYPE_L.FindAsync(propId));

        public async Task<DamageLevelVm> GetDamageLevelByIdAsync(int dmgLvlId) => _mapper.Map<DamageLevelVm>(await _db.DAMAGE_LEVEL_L.FindAsync(dmgLvlId));

        public async Task<bool> AddPropertyDamageAsync(PropertyDamageVm propDmg)
        {
            bool isSaved = false;

            PROPERTY_DAMAGE _propDmg = _mapper.Map<PROPERTY_DAMAGE>(propDmg);

            await _db.PROPERTY_DAMAGE.AddAsync(_propDmg);

            isSaved = await _db.SaveChangesAsync() != 0;

            return isSaved;
        }
        public async Task<bool> UpdatePropertyDamageAsync(PropertyDamageVm propDmg)
        {
            bool isUpdated = false;

            PROPERTY_DAMAGE oldP = await _db.PROPERTY_DAMAGE.FindAsync(propDmg.OccId, propDmg.PropertyDamageSeq);
            if (oldP != null)
            {
                _db.Entry(oldP).CurrentValues.SetValues(_mapper.Map<PROPERTY_DAMAGE>(propDmg));

                isUpdated = _db.SaveChanges() != 0;
            }

            return isUpdated;
        }

        public async Task<bool> DeletePropertyDamageAsync(int occId, int propDmgSeq)
        {
            bool isDeleted = false;

            PROPERTY_DAMAGE oldP = await _db.PROPERTY_DAMAGE.FindAsync(occId, propDmgSeq);

            if (oldP != null)
            {
                _db.PROPERTY_DAMAGE.Remove(oldP);
                isDeleted = await _db.SaveChangesAsync() != 0;
            }

            return isDeleted;
        }
    }
}
