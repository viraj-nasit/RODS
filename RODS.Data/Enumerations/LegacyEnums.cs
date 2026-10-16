using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TSB.RODS.Data.Enumerations
{
    public class Enums
    {

        public enum LookupStatusFilter
        {
            ActiveOnly,
            InactiveOnly,
            All
        }

        public enum LookupTables
        {
            SubdivisionOwner = 1,
            SubdivisionName = 2,
            Station = 3,
            YardOwner = 4,
            TrackOwner = 5,
            RailManufacturer = 6,
            TrainOperator = 7,
            ComponentManufacturer = 8,
            LabName = 9,
            ProductNameUN = 10,
            PartName = 11,
            ReportedBy = 12,
            ReportingCompany = 13,
            TownCity = 14,
            MethodTrainControl = 15,
            RollingStockType = 16,
            VehicleType = 17,
            Province = 18,
            YardName = 19
        }

        public enum Language
        {
            English = 0,
            French = 1
        }

        public enum WebPages
        {
            MyOccurrences = 1,
            Occurrence = 2,
            Summary = 3,
            NotificationDetails = 4,
            TeamRoles = 5,
            Track = 6,
            Rail = 7,
            Tieplates = 8,
            Geometry = 9,
            Train = 10,
            Operation = 11,
            Crew = 12,
            Signals = 13,
            RollingStock = 14,
            Equipment = 15,
            DGCargo = 16,
            Crashworthiness = 17,
            RSSummary = 18,
            Injuries = 19,
            Components = 20,
            EnvironmentalConditions = 21,
            AreaEvacuation = 22,
            IndMedical = 23,
            Crossing = 24,
            AWD = 25,
            CrossingVehicle = 26,
            Trespasser = 27,
            Reports = 28,
            Administration = 29
        }

        public enum CrossingType
        {
            PublicAutomated = 1,
            PublicPassive = 2,
            Private = 3,
            Farm = 4,
        }

        public enum OccurrenceState
        {
            Close,
            IIC
        }

        public enum RSIndicator
        {
            DGCarsInvolved,
            DGReleasedCars,
            TotalDerailed,
            Total
        }

        #region Business Function Mapping Section

        public const string FUNCTION_OCC_READ = "Read";
        public const string FUNCTION_OCC_WRITE = "Write";
        public const string FUNCTION_OCC_MISSING_MAND = "Missing_Mandatory";
        public const string FUNCTION_OCC_CLOSEOUT = "Close_out";

        public const string FUNCTION_AD_ADMIN = "Admin";
        public const string FUNCTION_AD_REPORTS = "Reports";
        public const string FUNCTION_AD_APPLICATION_ACCESS = "Application_Access";

        public const string ROLE_TEAM_MEMBER = "Investigation Team Member";

        public const string ROLESCOPE_AD = "AD";
        public const string ROLESCOPE_OCC = "OCC";

        #endregion


        public enum ReportType
        {
            DailyNotification = 1,
            InternalOccurrence = 2,
            PublicPreliminary = 3
        }
    }

}
