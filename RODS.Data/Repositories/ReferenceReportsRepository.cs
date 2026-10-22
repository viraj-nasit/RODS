using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TSB.RODS.Data.Core;
using static TSB.RODS.Data.Enumerations.Enums;

namespace TSB.RODS.Data.Repositories
{
    public class ReportsRepository
    {
        private readonly ILogger<ReportsRepository> _logger;
        private readonly IConfiguration _configuration;
        private RodsDbContext _db;
        public ReportsRepository(ILoggerFactory loggerFactory, IConfiguration configuration, RodsDbContext dbContext)
        {
            _logger = loggerFactory.CreateLogger<ReportsRepository>();
            _configuration = configuration;
            _db = dbContext;
        }

        public string GetReportPath(ReportType type)
        {
            var reportPath = _configuration.GetSection("SSRSReportPath").Value;
            string reportNameKey = "";
            switch (type)
            {
                case ReportType.DailyNotification:
                    reportNameKey = "ReportName_DailyNotification";
                    break;
                case ReportType.InternalOccurrence:
                    reportNameKey = "ReportName_InternalOccurrence";
                    break;
                case ReportType.PublicPreliminary:
                    reportNameKey = "ReportName_PublicPreliminary";
                    break;
            }
            var reportName = _configuration.GetSection(reportNameKey).Value;
            return reportPath + reportName;
        }

        public async Task<List<DailyNotifOccs>> GetDailyNotifOccurrences(DateTime? dateFrom, DateTime? dateTo, bool? includePreviouslyReported = false)
        {
            List<DailyNotifOccs> occs = new List<DailyNotifOccs>();


            {

                occs = await
                    (from occ in _db.OCCURRENCE
                     join cl in _db.CLASS_L on occ.CLASS_ID equals cl.CLASS_ID
                     join acc in _db.ACC_INC_TYPE_L on occ.ACC_INC_TYPE_ID equals acc.ACC_INC_TYPE_ID into accocc
                     from acc in accocc.DefaultIfEmpty()
                     where
                      occ.RELEASE_DT != null && //RELEASE_DT: The date the IIC Released the Occurrence
                         (includePreviouslyReported == true || occ.DAILY_RELEASED_DT == null) && //DAILY_RELEASED_DT: The date the user released the report
                         (dateFrom == null || !occ.RELEASE_DT.HasValue || occ.RELEASE_DT.Value.Date >= dateFrom) &&
                         (dateTo == null || !occ.RELEASE_DT.HasValue || occ.RELEASE_DT.Value.Date <= dateTo) &&
                         occ.CLASS.DESC_ENG != "6" //Exclude CLASS 6 investigations.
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

                     }).Distinct().OrderBy(x => x.ReleasedDate).Take(500).ToListAsync();
            }

            return occs;
        }

    }

}