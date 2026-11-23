using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;

namespace TSB.RODS.Data.Repositories
{
    public class NotificationDetailsRepository
    {
        private RodsDbContext _db;
        private readonly ILogger<NotificationDetailsRepository> _logger;
        private readonly IMapper _mapper;

        public NotificationDetailsRepository(ILoggerFactory loggerFactory, RodsDbContext dbContext, IMapper mapper)
        {
            _db = dbContext;
            _logger = loggerFactory.CreateLogger<NotificationDetailsRepository>();
            _mapper = mapper;
        }

        public async Task<InvestigationTeamVm> GetInvestgationTeamByOccIdAsync(int occId) =>
            _mapper.Map<InvestigationTeamVm>(await _db.INVESTIGATION_TEAM.AsNoTracking()
                .Include(i => i.INVEST_TEAM_OTHER_RPT).FirstOrDefaultAsync(i => i.OCC_ID == occId));

        public async Task<List<InvestTeamOtheRPTVm>> GetInvestTeamOtherRPTByOccIdAsync(int occId) => _mapper.Map<List<InvestTeamOtheRPTVm>>(await _db.INVEST_TEAM_OTHER_RPT.Where(it => it.OCC_ID == occId).ToListAsync());

        public async Task<bool> UpdateNotifDetailsAsync(OccurrenceVm occurrence)
        {
            var entity = await _db.OCCURRENCE.Include(o => o.INVESTIGATION_TEAM)
                .ThenInclude(i => i.INVEST_TEAM_OTHER_RPT).FirstAsync(o => o.OCC_ID == occurrence.OccId);
            var input = occurrence.InvestigationTeam ?? throw new ArgumentException("Notification details are required.");
            var team = entity.INVESTIGATION_TEAM
                ?? throw new ArgumentException("The occurrence has no investigation team.");
            if (input.ReportedById is null or <= 0 || input.ReportingCoId is null or <= 0 ||
                input.ReportTakenByCassIndId is null or <= 0 || input.ReportedDt is null || input.ReportedTime is null)
                throw new ArgumentException("All mandatory notification fields must be completed.");
            if (input.ReportedDt.Value.Date < entity.OCC_DT.Date || input.ReportedDt.Value.Date > DateTime.Today)
                throw new ArgumentException("Notification date must be between the occurrence date and today.");
            if (input.ReportedTime is < 0 or > 2359 || input.ReportedTime.Value % 100 > 59)
                throw new ArgumentException("Notification time must be a valid 24-hour time.");

            // Retain historical inactive selections, but only allow active values to be newly selected.
            if (!await _db.REPORTED_BY_L.AnyAsync(r => r.REPORTED_BY_ID == input.ReportedById &&
                    (r.STATUS == 0 || r.REPORTED_BY_ID == team.REPORTED_BY_ID)) ||
                !await _db.REPORTING_CO_L.AnyAsync(r => r.REPORTING_CO_ID == input.ReportingCoId &&
                    (r.STATUS == 0 || r.REPORTING_CO_ID == team.REPORTING_CO_ID)) ||
                (input.AgencyNotifiedId.HasValue && !await _db.AGENCY_NOTIFIED_L.AnyAsync(r =>
                    r.AGENCY_NOTIFIED_ID == input.AgencyNotifiedId &&
                    (r.STATUS == 0 || r.AGENCY_NOTIFIED_ID == team.AGENCY_NOTIFIED_ID))))
                throw new ArgumentException("A selected notification lookup is invalid or inactive.");

            var selected = (input.InvestTeamOtherRpt ?? []).Select(r => r.OtherReportsReceivedId).ToHashSet();
            var previous = team.INVEST_TEAM_OTHER_RPT.Select(r => r.OTHER_REPORTS_RECEIVED_ID).ToArray();
            var allowed = await _db.OTHER_REPORTS_RECEIVED_L.Where(r => r.STATUS == 0 || previous.Contains(r.OTHER_REPORTS_RECEIVED_ID))
                .Select(r => r.OTHER_REPORTS_RECEIVED_ID).ToListAsync();
            if (selected.Except(allowed).Any()) throw new ArgumentException("An Other Reports Received selection is invalid or inactive.");

            team.REPORTED_BY_ID = input.ReportedById;
            team.REPORTING_CO_ID = input.ReportingCoId;
            team.REPORTED_DT = input.ReportedDt.Value.Date;
            team.REPORTED_TIME = input.ReportedTime;
            team.REPORT_TAKEN_BY_CASS_IND_ID = input.ReportTakenByCassIndId;
            team.REPORT_TAKEN_BY_CASS_WINDOWS_ID = input.ReportTakenByCassWindowsId;
            team.AGENCY_NOTIFIED_ID = input.AgencyNotifiedId;
            team.LAST_UPDATE_USER = input.LastUpdateUser;
            team.LAST_UPDATE_DT = DateTime.Now;
            foreach (var row in team.INVEST_TEAM_OTHER_RPT.Where(r => !selected.Contains(r.OTHER_REPORTS_RECEIVED_ID)).ToList())
                _db.INVEST_TEAM_OTHER_RPT.Remove(row);
            foreach (var id in selected.Except(previous))
                team.INVEST_TEAM_OTHER_RPT.Add(new INVEST_TEAM_OTHER_RPT
                {
                    OCC_ID = entity.OCC_ID, OCC_NO = entity.OCC_NO, OTHER_REPORTS_RECEIVED_ID = id,
                    LAST_UPDATE_USER = input.LastUpdateUser, LAST_UPDATE_DT = team.LAST_UPDATE_DT
                });
            // EF saves all notification fields and report selections in a single transaction.
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
