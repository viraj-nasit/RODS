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
        private readonly OccurrenceRepository _occurrenceRepository;

        public NotificationDetailsRepository(ILoggerFactory loggerFactory, RodsDbContext dbContext, IMapper mapper, OccurrenceRepository occurrenceRepository)
        {
            _db = dbContext;
            _logger = loggerFactory.CreateLogger<NotificationDetailsRepository>();
            _mapper = mapper;
            _occurrenceRepository = occurrenceRepository;
        }

        public async Task<InvestigationTeamVm> GetInvestgationTeamByOccIdAsync(int occId) => _mapper.Map<InvestigationTeamVm>(await _db.INVESTIGATION_TEAM.FindAsync(occId));

        public async Task<List<InvestTeamOtheRPTVm>> GetInvestTeamOtherRPTByOccIdAsync(int occId) => _mapper.Map<List<InvestTeamOtheRPTVm>>(await _db.INVEST_TEAM_OTHER_RPT.Where(it => it.OCC_ID == occId).ToListAsync());

        public async Task<bool> UpdateNotifDetailsAsync(OccurrenceVm occurrence)
        {
            bool isSaved = false;

            var _occurrence = await _db.OCCURRENCE
                                    .Include(o => o.INVESTIGATION_TEAM)
                                    .ThenInclude(i => i.INVEST_TEAM_OTHER_RPT)
                                    .FirstAsync(o => o.OCC_ID == occurrence.OccId);
            _occurrence = _mapper.Map<OCCURRENCE>(occurrence);

            //Delete existing rows
            if (await _db.INVEST_TEAM_OTHER_RPT.AnyAsync(o => o.OCC_ID == _occurrence.OCC_ID))
            {
                var _others = await _db.INVEST_TEAM_OTHER_RPT.Where(o => o.OCC_ID == _occurrence.OCC_ID).ToListAsync();
                _db.INVEST_TEAM_OTHER_RPT.RemoveRange(_others);
            }

            //Replace with new checked values if any
            if (_occurrence.INVESTIGATION_TEAM?.INVEST_TEAM_OTHER_RPT.Count != 0)
            {
                await _db.INVEST_TEAM_OTHER_RPT.AddRangeAsync(_mapper.Map<List<INVEST_TEAM_OTHER_RPT>>(occurrence.InvestigationTeam.InvestTeamOtherRpt));
                isSaved = await _db.SaveChangesAsync() != 0;
            }
            else
            {
                //If none of the checkboxes were checked, resume the Update process...
                isSaved = true;
            }

            if (isSaved)
                _occurrenceRepository.UpdateOCCURRENCE(_occurrence);

            return isSaved;
        }
    }
}
