using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using TSB.RODS.Data.OpenAPIs.CASS;
using System.DirectoryServices.AccountManagement;
using TSB.RODS.Data.Enumerations;

namespace TSB.RODS.Data.Core
{
    public class TSBUser
    {
        private const string RODS_USER_GROUP = "TSB\\RODS_USERS";
        private const string RODS_ADMIN_GROUP = "TSB\\RODS_ADMIN";
        private const string TIIMSADMGRP = "TSB\\TIIMSADMGRP";

        private UserPrincipal _currentUser;
        private string _userID;
        private IEnumerable<IndividualInvestigation>? _userInvestigationList;
        private ILogger _logger;

        private RODSUserClassEnum _rodsUserClass;
        private IMemoryCache _memoryCache;


        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }

        /// <summary>
        /// UserID10Character is the "ORACLE_USER_ID" equivalent of the Windows ID.
        /// Is it still relevant? Do the other modal apps use this field?
        /// </summary>
        public string UserID10Character
        {
            get
            {
                string formattedUserID = "";

                if (_userID != null)
                {
                    if (formattedUserID.ToUpper().StartsWith("TSB\\")) formattedUserID = _userID.Remove(0, 4);
                    if (formattedUserID.Length > 10) formattedUserID = formattedUserID.Substring(0, 10);
                }

                return formattedUserID.ToUpper();
            }

        }


        public UserPrincipal CurrentUser
        {
            get { return _currentUser; }
            set { _currentUser = value; }
        }

        public enum RODSUserClassEnum
        {
            RODS_ADMIN,
            RODS_USERS,
            NO_ACCESS
        };

        public RODSUserClassEnum RODSUserClass
        {
            get { return _rodsUserClass; }
            set { _rodsUserClass = value; }
        }

        public IEnumerable<IndividualInvestigation> UserInvestigationList
        {
            get
            {
                if (_userInvestigationList == null)
                {
                    _userInvestigationList = new List<IndividualInvestigation>();
                }
                return _userInvestigationList;
            }
            set
            {
                _userInvestigationList = value;
            }
        }

        /// <summary>
        /// Default Constructor of the TSBUser class. Gets the current WindowsPrincipal, assigns a role based
        /// on AD group, and load all investigations associated with the WindowsPrincipal.
        /// </summary>
        public TSBUser(bool useImpersonation, string? impersonationUserID)
        {
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////
            //Marc Sirois 2014/12/24: UNCOMMENT THIS TO Temporarily hard-code the user, since the Current Principal doesn't go through when using IIS Express.
            //In order to replicate production, you need use "Local IIS" with the proper authentication settings:
            /*
             * Anonymous Authentication:    Disabled
             * ASP .NET Impersonation:      Disabled
             * Basic Authentication:        Disabled
             * Digest Authentication:       Disabled
             * Forms Authentication:        Disabled
             * Windows Authentication:      Enabled
             * 
             */
            if (useImpersonation && impersonationUserID != null)
            {
                _currentUser = UserPrincipal.FindByIdentity(new PrincipalContext(ContextType.Domain, "TSB"), impersonationUserID);
            }
            else
            {
                System.Security.Principal.WindowsPrincipal currentPrincipal = Thread.CurrentPrincipal as System.Security.Principal.WindowsPrincipal;
                _userID = currentPrincipal.Identity.Name;
                _currentUser = _currentUser ?? UserPrincipal.FindByIdentity(new PrincipalContext(ContextType.Domain, "TSB"), _userID);
            }


            if (Authorize("Admin"))
            {
                _rodsUserClass = RODSUserClassEnum.RODS_ADMIN;
                LoadInvestigatorSecurityDataAsync();
            }
            else if (Authorize("Application_Access"))
            {
                _rodsUserClass = RODSUserClassEnum.RODS_USERS;
                //Load all Occ's that the user is a member of. Used to determine access privileges.
                LoadInvestigatorSecurityDataAsync();
            }
            else
            {
                _rodsUserClass = RODSUserClassEnum.NO_ACCESS;
            }

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////
        }

        /// <summary>
        /// Default Constructor of the TSBUser class. This one needs to remain empty to prevent any logic from running when not necessary.
        /// </summary>
        public TSBUser()
        {

        }

        /// <summary>
        /// Call the CASS RIA Service to retrieve all the Occurences that the current user is assigned to.
        /// </summary>
        public async System.Threading.Tasks.Task LoadInvestigatorSecurityDataAsync()
        {
            #region Load data from CASS

            try
            {
                CassServiceClient client = new(new HttpClient());
                _userInvestigationList = await client.RetrieveIndividualInvestigationsAsync("RODS", int.Parse(UserID10Character), false, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(nameof(LoadInvestigatorSecurityDataAsync), ex.Message, ex.StackTrace);
            }

            #endregion


        }

        /// <summary>
        /// Role Scope of Active Directory
        /// </summary>
        /// <param name="businessFunctionName"></param>
        /// <returns></returns>
        public bool Authorize(string businessFunctionName)
        {
            bool authorize = false;

            List<BusinessFunction> businessMap = GetBusinessFunctionList();

            List<BusinessFunction> functionQuery =
                (from function in businessMap
                 where function.BusinessFunctionName == businessFunctionName &&
                 function.InvestigationRoleScope == Enums.ROLESCOPE_AD
                 select function).ToList();

            foreach (BusinessFunction function in functionQuery)
            {
                GroupPrincipal gp = GroupPrincipal.FindByIdentity(new PrincipalContext(ContextType.Domain, "TSB"), function.InvestigationRoleName);
                if (gp != null)
                {
                    if (_currentUser.IsMemberOf(gp))
                    {
                        authorize = true;
                        break;
                    }
                }
            }

            return authorize;
        }

        /// <summary>
        /// Specify the function name (ex: "MISSING_MANDATORY") for a specific Occurrence
        /// </summary>
        /// <param name="businessFunctionName"></param>
        /// <param name="occNo"></param>
        /// <returns></returns>
        public bool Authorize(string businessFunctionName, string occNo)
        {
            bool authorize = false;
            List<BusinessFunction> businessMap = GetBusinessFunctionList();

            //Retrieve the Role(s) required to perform the specified Business Function, from the caced Business function table
            List<BusinessFunction> requiredRoles =
                (from function in businessMap
                 where function.BusinessFunctionName == businessFunctionName &&
                 function.InvestigationRoleScope == Enums.ROLESCOPE_OCC
                 select function).ToList();

            //If one of the Required Roles is "Investigation Team Member", the user can have any role in the specified Occurrence
            if (requiredRoles.Count(t => t.InvestigationRoleName == Enums.ROLE_TEAM_MEMBER) > 0)
            {
                authorize = IsTeamMemberForOcc(occNo);
            }
            else
            {
                //If the role is NOT "Investigation Team Member", check to see if the user has the role required for that Occurrence
                foreach (BusinessFunction role in requiredRoles)
                {
                    if (HasInvestigationRole(role.InvestigationRoleName, occNo))
                    {
                        authorize = true;
                        break;
                    }
                }
            }

            return authorize;
        }

        /// <summary>
        /// Returns whether the current user is a team member (any role) for the specified Occurence Number
        /// </summary>
        /// <param name="occNo"></param>
        /// <returns></returns>
        public bool IsTeamMemberForOcc(string occNo)
        {
            return UserInvestigationList.Count(t => t.OccNo.ToUpper() == occNo.ToUpper()) > 0;
        }

        /// <summary>
        /// Returns whether the current user is a team member for the specified Occurence Number and for the specified Role
        /// </summary>
        /// <param name="roleEng"></param>
        /// <param name="occNo"></param>
        /// <returns></returns>
        public bool HasInvestigationRole(string roleEng, string occNo)
        {
            return UserInvestigationList.Count(t => t.OccNo.ToUpper() == occNo.ToUpper() && t.TeamRoleName.ToUpper() == roleEng.ToUpper()) > 0;
        }

        /// <summary>
        /// Static method called from Application_Start
        /// </summary>
        private async System.Threading.Tasks.Task LoadBusinessFunctionMapAsync()
        {
            if (_memoryCache.Get("BusinessFunctionMap") is not IEnumerable<BusinessFunction> businessMap)
            {
                businessMap = new List<BusinessFunction>();

                CassServiceClient client = new(new HttpClient());

                businessMap = await client.RetrieveModalBusinessFunctionsAsync("RODS");


                var cacheExpirationOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpiration = DateTime.Now.AddHours(1),
                    SlidingExpiration = TimeSpan.FromMinutes(30),
                    Priority = CacheItemPriority.Normal
                };

                _memoryCache.Set("BusinessFunctionMap", businessMap, cacheExpirationOptions);
            }

        }

        private List<BusinessFunction> GetBusinessFunctionList()
        {
            List<BusinessFunction> businessMap;

            //MS 2012-06-22: Added protection in case the cache wasn't loaded on Application_Startup
            //AR 2024-01-12: Rewritten for .NET 8 Caching.

            if (_memoryCache.TryGetValue("BusinessFunctionMap", out var _businessMap))
            {
                businessMap = (List<BusinessFunction>)_businessMap;
            }
            else
            {
                LoadBusinessFunctionMapAsync();
                businessMap = _memoryCache.Get<List<BusinessFunction>>("BusinessFunctionMap");
            }

            return businessMap;
        }

        public void RefreshBusinessFunctionCache()
        {
            if (_memoryCache.Get("BusinessFunctionMap") is List<BusinessFunction> businessMap)
            {
                //cache["BusinessFunctionMap"] = null;
                _memoryCache.Remove("BusinessFunctionMap");
            }

            LoadBusinessFunctionMapAsync();
        }

        public static async Task<IEnumerable<OccurrenceTeamMember>> GetAllTeamMembersForOccAsync(int occID)
        {

            IEnumerable<OccurrenceTeamMember> teamMemberList = new List<OccurrenceTeamMember>();

            CassServiceClient client = new(new HttpClient());
            teamMemberList = await client.RetrieveOccurrenceMembersAsync("RODS", occID, null, null);

            return teamMemberList;
        }

        public static async Task<IEnumerable<Individual>> GetReportTakenByUsersAsync()
        {
            IEnumerable<Individual> users = new List<Individual>();

            CassServiceClient client = new(new HttpClient());
            users = await client.RetrieveIndividualsAsync(null, null, 1);

            return users;
        }

        public static async Task<Individual> GetUserByIndividualIDAsync(int cassID)
        {
            Individual user = new Individual();

            CassServiceClient client = new(new HttpClient());
            user = await client.RetrieveIndividualByIdAsync(cassID.ToString());

            return user;
        }

        public static bool UpdateOccurrenceTeamMember(OccurrenceTeamMember teamMember, int occId, ILogger _logger)
        {
            bool success;
            try
            {
                CassServiceClient client = new(new HttpClient());
                client.UpdateOccurrenceMemberAsync("RODS",
                        occId,
                        teamMember.IndividualID.ToString(),
                        teamMember.TeamRoleID,
                        teamMember);
                success = true;

            }
            catch (Exception ex)
            {
                _logger.LogError($"TSBUser.UpdateOccurrenceTeamMember({teamMember.Individual.FullName}, {occId})", ex.Message, ex.StackTrace);
                success = false;
            }

            return success;

        }

    }

}
