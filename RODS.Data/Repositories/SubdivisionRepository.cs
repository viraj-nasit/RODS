using TSB.RODS.Data;
using TSB.RODS.Data.Models;
using static TSB.RODS.Data.Enumerations.Enums;

namespace TSB.RODS.Data.Repositories
{
    public class SubdivisionRepository
    {
        private RodsDbContext _db;
        private LookupsRepository _lookupsRepository;

        public SubdivisionRepository(RodsDbContext db, LookupsRepository lookupsRepository)
        {
            _db = db;
            _lookupsRepository = lookupsRepository;
        }

        public async Task<List<SubdNameVm>> GetSubdNameByOwnerAsync(int? subdOwnerId, LookupStatusFilter filter, string lang = "en")
        {
            IEnumerable<SubdNameVm> result = null;

            var list = await _lookupsRepository.GetSubdNameAsync(lang, filter);

            if (subdOwnerId.HasValue)
                result = list.Where(s => s.SubdOwnerId == subdOwnerId);

            return lang.ToLower() == "fr" ? result.OrderBy(l => l.DescFre).ToList() : result.OrderBy(l => l.DescEng).ToList();
        }

        public bool InsertSubdNameL(SUBD_NAME_L sUBD_NAME_L)
        {
            _db.SUBD_NAME_L.Add(sUBD_NAME_L);
            return _db.SaveChanges() > 0;
        }
    }
}
