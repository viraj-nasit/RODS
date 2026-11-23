using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;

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

        public async Task<List<PropertyDamageListVm>> GetPropertyDamagesAsync(int occId) =>
            await _db.PROPERTY_DAMAGE.AsNoTracking()
                .Where(row => row.OCC_ID == occId)
                .OrderBy(row => row.PROPERTY_DAMAGE_SEQ)
                .Select(row => new PropertyDamageListVm
                {
                    OccId = row.OCC_ID,
                    OccNo = row.OCC_NO,
                    PropertyDamageSeq = row.PROPERTY_DAMAGE_SEQ,
                    PropertyTypeId = row.PROPERTY_TYPE_ID,
                    DamageLevelId = row.DAMAGE_LEVEL_ID,
                    DamageQty = row.DAMAGE_QTY,
                    PropertyTypeEng = row.PROPERTY_TYPE == null ? null : row.PROPERTY_TYPE.DESC_ENG,
                    PropertyTypeFre = row.PROPERTY_TYPE == null ? null : row.PROPERTY_TYPE.DESC_FRE,
                    DamageLevelEng = row.DAMAGE_LEVEL == null ? null : row.DAMAGE_LEVEL.DESC_ENG,
                    DamageLevelFre = row.DAMAGE_LEVEL == null ? null : row.DAMAGE_LEVEL.DESC_FRE,
                })
                .ToListAsync();

        public async Task<bool> SaveSummaryAsync(int occId, SummaryUpdateVm update)
        {
            var occurrence = await _db.OCCURRENCE
                .Include(item => item.INVESTIGATION_TEAM)
                .FirstOrDefaultAsync(item => item.OCC_ID == occId);
            if (occurrence == null) return false;

            var user = Clip(update.LastUpdateUser, 10)?.ToUpperInvariant();
            var now = DateTime.Now;
            occurrence.CURRENT_SUMMARY = Clip(update.Summary, 4000);
            occurrence.RAILWAY_SUMMARY = Clip(update.RailwaySummary, 4000);
            occurrence.LAST_UPDATE_USER = string.IsNullOrEmpty(user) ? occurrence.LAST_UPDATE_USER : user;
            occurrence.LAST_UPDATE_DT = now;

            if (occurrence.INVESTIGATION_TEAM != null)
            {
                occurrence.INVESTIGATION_TEAM.IIC_NOTES = Clip(update.IicNotes, 2000);
                occurrence.INVESTIGATION_TEAM.DEPLOYED_IND = update.Deployed ? 1 : 0;
                occurrence.INVESTIGATION_TEAM.CLASS_1_NO_1 = Clip(update.Class1Number, 7);
                occurrence.INVESTIGATION_TEAM.CLASS_1_NO_2 = Clip(update.Class2Number, 7);
                occurrence.INVESTIGATION_TEAM.CLASS_1_NO_3 = Clip(update.Class3Number, 7);
                occurrence.INVESTIGATION_TEAM.LAST_UPDATE_USER = occurrence.LAST_UPDATE_USER;
                occurrence.INVESTIGATION_TEAM.LAST_UPDATE_DT = now;
            }

            await _db.SaveChangesAsync();
            return true;
        }

        private static string? Clip(string? value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            return value.Length <= maxLength ? value : value[..maxLength];
        }

        public async Task<PropertyTypeVm> GetPropertyTypeByIdAsync(int propId) => _mapper.Map<PropertyTypeVm>(await _db.PROPERTY_TYPE_L.FindAsync(propId));

        public async Task<DamageLevelVm> GetDamageLevelByIdAsync(int dmgLvlId) => _mapper.Map<DamageLevelVm>(await _db.DAMAGE_LEVEL_L.FindAsync(dmgLvlId));

        public async Task<bool> AddPropertyDamageAsync(PropertyDamageVm propDmg)
        {
            bool isSaved = false;

            if (propDmg.PropertyDamageSeq <= 0)
            {
                var latest = await _db.PROPERTY_DAMAGE
                    .Where(row => row.OCC_ID == propDmg.OccId)
                    .Select(row => (int?)row.PROPERTY_DAMAGE_SEQ)
                    .MaxAsync();
                propDmg.PropertyDamageSeq = (latest ?? 0) + 1;
            }
            if (string.IsNullOrWhiteSpace(propDmg.OccNo))
            {
                propDmg.OccNo = await _db.OCCURRENCE
                    .Where(row => row.OCC_ID == propDmg.OccId)
                    .Select(row => row.OCC_NO)
                    .FirstOrDefaultAsync() ?? "";
            }
            propDmg.LastUpdateUser = Clip(propDmg.LastUpdateUser, 10)?.ToUpperInvariant() ?? "";
            propDmg.LastUpdateDt = DateTime.Now;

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
                propDmg.OccNo = string.IsNullOrWhiteSpace(propDmg.OccNo) ? oldP.OCC_NO : propDmg.OccNo;
                propDmg.LastUpdateUser = Clip(propDmg.LastUpdateUser, 10)?.ToUpperInvariant() ?? oldP.LAST_UPDATE_USER;
                propDmg.LastUpdateDt = DateTime.Now;
                _db.Entry(oldP).CurrentValues.SetValues(_mapper.Map<PROPERTY_DAMAGE>(propDmg));

                isUpdated = await _db.SaveChangesAsync() != 0;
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
