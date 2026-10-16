using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Threading.Tasks;
using TSB.RODS.CassService;

namespace TSB.RODS.Data.src.Core
{
    public class TSBUser
    {
        private const string RODS_USER_GROUP = "TSB\\RODS_USERS";
        private const string RODS_ADMIN_GROUP = "TSB\\RODS_ADMIN";
        private const string TIIMSADMGRP = "TSB\\TIIMSADMGRP";

        private UserPrincipal _currentUser;

        private string _userID;
        private List<TSBUserInvestigation> _userInvestigationList;

        private ILogger? _logger;

        private RODSUserClassEnum _rodsUserClass;

        private static readonly IMemoryCache Cache = new MemoryCache(new MemoryCacheOptions());
        

        public string UserID
        {
            get { return _userID; }
            set { this._userID = value; }
        }

        /// <summary>
        /// UserID10Character is the "ORACLE_USER_ID" equivalent of the Windows ID.
        /// </summary>
        public string UserID10Character
        {
            get
            {
                string formattedUserID = _userID;

                if (formattedUserID.ToUpper().StartsWith("TSB\\")) formattedUserID = _userID.Remove(0, 4);

                if (formattedUserID.Length > 10) formattedUserID = formattedUserID.Substring(0, 10);

                return formattedUserID.ToUpper();
            }

        }

        public UserPrincipal CurrentUser
        {
            get { return _currentUser; }
            set { this._currentUser = value; }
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
            set { this._rodsUserClass = value; }
        }

        public List<TSBUserInvestigation> UserInvestigationList
        {
            get
            {
                if (_userInvestigationList == null)
                {
                    _userInvestigationList = new List<TSBUserInvestigation>();
                }
                return this._userInvestigationList;
            }
            set
            {
                this._userInvestigationList = value;
            }
        }

        /// <summary>
        /// Default Constructor of the TSBUser class. Gets the current WindowsPrincipal, assigns a role based
        /// on AD group, and load all investigations associated with the WindowsPrincipal.
        /// </summary>
        public TSBUser()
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

            System.Security.Principal.WindowsPrincipal currentPrincipal = System.Threading.Thread.CurrentPrincipal as System.Security.Principal.WindowsPrincipal;

            //COMMENT THIS if you use impersonation
            _userID = currentPrincipal.Identity.Name;
            _currentUser = _currentUser ?? UserPrincipal.FindByIdentity(new PrincipalContext(ContextType.Domain, "TSB"), _userID);

            //UNCOMMENT THIS to force impersonation
            //_userID = "TSB\\GivinsT";
            //_currentUser = UserPrincipal.FindByIdentity(new PrincipalContext(ContextType.Domain, "TSB"), _userID);

            if (Authorize("Admin"))
            {
                _rodsUserClass = RODSUserClassEnum.RODS_ADMIN;
                LoadInvestigatorSecurityData(null);
            }
            else if (Authorize("Application_Access"))
            {
                _rodsUserClass = RODSUserClassEnum.RODS_USERS;
                //Load all Occ's that the user is a member of. Used to determine access privileges.
                LoadInvestigatorSecurityData(null);
            }
            else
            {
                _rodsUserClass = RODSUserClassEnum.NO_ACCESS;
            }
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////
        }


        /// <summary>
        /// Call the CASS RIA Service to retrieve all the Occurences that the current user is assigned to.
        /// </summary>
        public void LoadInvestigatorSecurityData(OCCURRENCE currentOccurrence)
        {
            #region Load data from CASS

            try
            {
                CassServiceClient client = new CassServiceClient();

                Task<TSBUserInvestigation[]> tSBUserInvestigations = client.New_GetTSBInvestigationUserSecurityDataAsync(UserID10Character, EnumsModalApplication.RODS, false);
                
                _userInvestigationList = tSBUserInvestigations.Result.ToList() ;

            }
            catch (Exception e)
            {
                _logger?.LogError(e, "TSBUser.LoadInvestigatorSecurityData(OccNo: {OccNo})", currentOccurrence?.OCC_NO ?? "null");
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

            //MS 2012-06-22: Added protection in case the cache wasn't loaded on Application_Startup
            if (!Cache.TryGetValue("BusinessFunctionMap", out List<BusinessFunction>? businessMap))
            {
                LoadBusinessFunctionMap();
                Cache.TryGetValue("BusinessFunctionMap", out businessMap);
            }

            businessMap ??= new List<BusinessFunction>();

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
            

            //MS 2012-06-22: Added protection in case the cache wasn't loaded on Application_Startup
            if (!Cache.TryGetValue("BusinessFunctionMap", out List<BusinessFunction>? businessMap))
            {
                LoadBusinessFunctionMap();
                Cache.TryGetValue("BusinessFunctionMap", out businessMap);
            }

            businessMap ??= new List<BusinessFunction>();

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
            return UserInvestigationList.Count(t => t.OccNo.ToUpper() == occNo.ToUpper() && t.Role.ToUpper() == roleEng.ToUpper()) > 0;
        }

        //public bool HasInvestigationRole(string roleEng)
        //{
        //    return CurrentTeamMembersList.Count(t => t.FirstName.ToUpper() == _currentUser.GivenName.ToUpper() &&
        //        t.LastName.ToUpper() == _currentUser.Surname.ToUpper() &&
        //        t.RoleEng.ToUpper() == roleEng.ToUpper()) > 0;
        //}

        /// <summary>
        /// Static method called from Application_Start
        /// </summary>
        public static void LoadBusinessFunctionMap()
        {
            

            if (!Cache.TryGetValue("BusinessFunctionMap", out List<BusinessFunction>? businessMap))
            {
                CassServiceClient client = new CassServiceClient();

                businessMap = client.GetBusinessFunctionMapAsync(EnumsModalApplication.RODS)
                    .GetAwaiter()
                    .GetResult()
                    .ToList();
                client.Close();

                Cache.Set("BusinessFunctionMap", businessMap, TimeSpan.FromMinutes(360));
            }

        }

        public static void RefreshBusinessFunctionCache()
        {
            Cache.Remove("BusinessFunctionMap");

            LoadBusinessFunctionMap();
        }

        public static List<OccurrenceTeamMember> GetAllTeamMembersForOcc(int occID)
        {

            using (CassServiceClient client = new CassServiceClient())
            {
                return client.New_GetOccurrenceTeamMembersAsync(occID, EnumsModalApplication.RODS)
                    .GetAwaiter()
                    .GetResult()
                    .ToList();
            }
        }

        public static List<User> GetReportTakenByUsers()
        {
            using (CassServiceClient client = new CassServiceClient())
            {
                return client.GetRodsReportTakenByUsersAsync()
                    .GetAwaiter()
                    .GetResult()
                    .ToList();
            }
        }

        public static User GetUserByIndividualID(int cassID)
        {
            CassServiceClient client = new CassServiceClient();
            return client.GetUserByIndividualIDAsync(cassID).GetAwaiter().GetResult();
        }

        public static bool UpdateOccurrenceTeamMember(OccurrenceTeamMember teamMember, OCCURRENCE currentOccurrence)
        {
            bool success;
            try
            {
                using (CassServiceClient client = new CassServiceClient())
                {
                    client.UpdateOccurrenceTeamMemberRecordAsync(teamMember).GetAwaiter().GetResult();
                    success = true;
                };

            }
            catch (Exception ex)
            {
                Trace.TraceError(
                    "TSBUser.UpdateOccurrenceTeamMember({0}, {1}): {2}",
                    teamMember.FullName,
                    currentOccurrence.OCC_NO,
                    ex);
                success = false;
            }

            return success;

        }

    }

}
