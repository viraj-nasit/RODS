using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TSB.RODS.Data
{
    public class ReportRepository : IRodsRepository
    {
        private RodsDbContext _db;

        #region Constructor
        public ReportRepository(RodsDbContext dbContext)
        {
            _db = dbContext;
        }

        public void Dispose()
        {
            _db.Dispose();
        }
        #endregion

        public IQueryable<DailyNotifOccs> GetDailyNotifOccurrences(DateTime? dateFrom, DateTime? dateTo, bool? includePreviouslyReported = false)
        {
            IQueryable<DailyNotifOccs>? occs;

            occs =
                    (from occ in _db.OCCURRENCE
                     join cl in _db.CLASS_L on occ.CLASS_ID equals cl.CLASS_ID
                     join acc in _db.ACC_INC_TYPE_L on occ.ACC_INC_TYPE_ID equals acc.ACC_INC_TYPE_ID into accocc
                     from acc in accocc.DefaultIfEmpty()
                     where
                      occ.RELEASE_DT != null && //RELEASE_DT: The date the IIC Released the Occurrence
                         (includePreviouslyReported == true || occ.DAILY_RELEASED_DT == null) && //DAILY_RELEASED_DT: The date the user released the report
                         (dateFrom == null || occ.RELEASE_DT.Value.Date >= dateFrom) &&
                         (dateTo == null || occ.RELEASE_DT.Value.Date <= dateTo) &&
                         (occ.CLASS.DESC_ENG != "6") //Exclude CLASS 6 investigations.
                     select new DailyNotifOccs
                     {
                         OccNo = occ.OCC_NO,
                         ClassDisplay = cl.DESC_ENG,
                         AccIncTypeEng = acc.DESC_ENG,
                         AccIncTypeFre = acc.DESC_FRE,
                         OccDate = occ.OCC_DT,
                         ReleasedDate = occ.RELEASE_DT,
                         EntryDate = occ.ENTRY_DT,

                         DailyReleasedDate = occ.DAILY_RELEASED_DT,
                         DailyReleasedBy = occ.DAILY_RELEASED_BY,

                     }).Distinct().OrderBy(x => x.ReleasedDate).Take(500);

            return occs;
        }

    }
}
