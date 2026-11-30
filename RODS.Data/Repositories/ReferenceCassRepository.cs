using Microsoft.Extensions.Logging;
using TSB.RODS.Data.OpenAPIs.CASS;
using TSB.RODS.Data;

namespace TSB.RODS.Data.Repositories
{
    public class CassRepository
    {
        private readonly string APP_NAME = "rods";
        private readonly CassServiceClient _cassInstance;
        private readonly ILogger<CassRepository> _logger;

        public CassRepository(CassServiceClient cassInstance)
        {
            _cassInstance = cassInstance;
        }
        public async Task<IEnumerable<string>> CheckIndividualGroupMembershipsAsync(string userId, List<string> groupIds)
        {
            return await _cassInstance.CheckIndividualGroupMembershipsAsync(userId, groupIds);
        }

        public async Task<IEnumerable<IndividualInvestigation>> GetIndividualInvestigationsAsync(
            int individualId, bool? rmOnly = false, CancellationToken cancellationToken = default)
        {
            return await _cassInstance.RetrieveIndividualInvestigationsAsync(APP_NAME, individualId, false, rmOnly, cancellationToken);
        }

        public async Task<IEnumerable<BusinessFunction>> GetBusinessFunctionsAsync()
        {
            return await _cassInstance.RetrieveModalBusinessFunctionsAsync(APP_NAME);
        }

        public async Task<IEnumerable<OccurrenceTeamMember>> GetAllTeamMembersForOccAsync(int occID)
        {
            return await _cassInstance.RetrieveOccurrenceMembersAsync(APP_NAME, occID, null, null);
        }

        public async Task<IEnumerable<Individual>> GetReportTakenByUsersAsync()
        {
            return await _cassInstance.RetrieveIndividualsAsync(null, null, 1);
        }

        public async Task<Individual> GetUserByIndividualIDAsync(string userId)
        {
            return await _cassInstance.RetrieveIndividualByIdAsync(userId);
        }

        public async System.Threading.Tasks.Task UpdateOccurrenceTeamMemberAsync(OccurrenceTeamMember teamMember, OCCURRENCE currentOccurrence)
        {
            await _cassInstance.UpdateOccurrenceMemberAsync(
                        APP_NAME,
                        currentOccurrence.OCC_ID,
                        teamMember.IndividualID.ToString(),
                        teamMember.TeamRoleID,
                        teamMember);
        }
    }
}
