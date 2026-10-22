using Microsoft.Extensions.Logging;
using TSB.RODS.Data.OpenAPIs.CASS;
using TSB.RODS.Data.Core;

namespace TSB.RODS.Data.Repositories
{
    public class TSBUserRepository
    {
        private TSBUser? _TSBUser;

        public bool Authorise(string businessFunctionName) => _TSBUser.Authorize(businessFunctionName);

        public bool Authorise(string businessFunctionName, string occNo) => _TSBUser.Authorize(businessFunctionName, occNo);

        public void LoadInvestigatorSecurityData() => _TSBUser.LoadInvestigatorSecurityDataAsync();

        public bool IsTeamMemberForOcc(string occNo) => _TSBUser.IsTeamMemberForOcc(occNo);

        public bool HasInvestigationRole(string roleEng, string occNo) => _TSBUser.HasInvestigationRole(roleEng, occNo);

        public void RefreshBusinessFunctionCache() => _TSBUser.RefreshBusinessFunctionCache();

        public async Task<IEnumerable<OccurrenceTeamMember>> GetAllTeamMembersForOccAsync(int occID) => await TSBUser.GetAllTeamMembersForOccAsync(occID);

        public bool UpdateOccurrenceTeamMember(OccurrenceTeamMember teamMember, int occId, ILogger logger) => TSBUser.UpdateOccurrenceTeamMember(teamMember, occId, logger);

        public async Task<IEnumerable<Individual>> GetReportTakenByUsersAsync() => await TSBUser.GetReportTakenByUsersAsync();

        public async Task<Individual> GetUserByIndividualIDAsync(int cassID) => await TSBUser.GetUserByIndividualIDAsync(cassID);

        public TSBUserRepository(TSBUser tSBUser)
        {
            _TSBUser = tSBUser;
        }

        public TSBUserRepository()
        {

        }

    }
}
