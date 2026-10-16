using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TSB.RODS.Data;
using static TSB.RODS.Data.Enums;

namespace TSB.RODS.Data
{
    public class LookupsRepository : IRodsRepository
    {
        private RodsDbContext _db;
                
        public LookupsRepository(RodsDbContext dbContextContext)
        {
            _db = dbContextContext;
        }

        public void Dispose()
        {
            _db.Dispose();
        }

        public IQueryable<ACC_INC_TYPE_L> GetACC_INC_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<ACC_INC_TYPE_L>? list;

            switch (filter)
            {
                case LookupStatusFilter.ActiveOnly:
                    list = _db.ACC_INC_TYPE_L.Where(s => s.STATUS == 0);
                    break;
                case LookupStatusFilter.InactiveOnly:
                    list = _db.ACC_INC_TYPE_L.Where(s => s.STATUS == 1);
                    break;
                default:
                    list = _db.ACC_INC_TYPE_L;
                    break;
            }


            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<ACTIVITY_TYPE_L> GetACTIVITY_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<ACTIVITY_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.ACTIVITY_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.ACTIVITY_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.ACTIVITY_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<ADJ_LAND_TYPE_L> GetADJ_LAND_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<ADJ_LAND_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.ADJ_LAND_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.ADJ_LAND_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.ADJ_LAND_TYPE_L;
                        break;
                }

            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<AGENCY_NOTIFIED_L> GetAGENCY_NOTIFIED_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<AGENCY_NOTIFIED_L>? list;


            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.AGENCY_NOTIFIED_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.AGENCY_NOTIFIED_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.AGENCY_NOTIFIED_L;
                        break;
                }

            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<AWD_FEATURE_L> GetAWD_FEATURE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<AWD_FEATURE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.AWD_FEATURE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.AWD_FEATURE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.AWD_FEATURE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<AWD_TYPE_L> GetAWD_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<AWD_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.AWD_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.AWD_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.AWD_TYPE_L;
                        break;
                }
                list = _db.AWD_TYPE_L;
            }
            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<BALLAST_TYPE_L> GetBALLAST_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<BALLAST_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.BALLAST_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.BALLAST_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.BALLAST_TYPE_L;
                        break;
                }

            }
            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<BRAKE_BEAM_TYPE_L> GetBRAKE_BEAM_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<BRAKE_BEAM_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.BRAKE_BEAM_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.BRAKE_BEAM_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.BRAKE_BEAM_TYPE_L;
                        break;
                }

            }
            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<BRAKE_TEST_TYPE_L> GetBRAKE_TEST_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<BRAKE_TEST_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.BRAKE_TEST_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.BRAKE_TEST_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.BRAKE_TEST_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<CAR_LOAD_STATUS_L> GetCAR_LOAD_STATUS_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<CAR_LOAD_STATUS_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.CAR_LOAD_STATUS_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.CAR_LOAD_STATUS_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.CAR_LOAD_STATUS_L;
                        break;
                }

            }
            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<CAUSE_CODE_L> GetCAUSE_CODE_L(int? parentCauseCode)
        {
            IQueryable<CAUSE_CODE_L>? list;

            {
                if (parentCauseCode.HasValue)
                    list = _db.CAUSE_CODE_L.Where(c => c.CAUSE_CODE_PARENT_ID == parentCauseCode);
                else
                    list = _db.CAUSE_CODE_L;
            }

            return list;
        }

        public IQueryable<CITY_TOWN_L> GetCITY_TOWN_L(
            LookupStatusFilter filter)
        {
            IQueryable<CITY_TOWN_L>? list = null;

            switch (filter)
            {
                case LookupStatusFilter.ActiveOnly:
                    list = _db.CITY_TOWN_L.Where(s => s.STATUS == 0);
                    break;
                case LookupStatusFilter.InactiveOnly:
                    list = _db.CITY_TOWN_L.Where(s => s.STATUS == 1);
                    break;
                default:
                    list = _db.CITY_TOWN_L;
                    break;
            }

            if (list != null)
                list = list.OrderBy(c => c.CITY_TOWN_NAME);

            return list;
        }

        public IQueryable<CLASS_L> GetCLASS_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<CLASS_L>? list = null;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.CLASS_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.CLASS_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.CLASS_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<COLLISION_TYPE_L> GetCOLLISION_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<COLLISION_TYPE_L>? list = null;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.COLLISION_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.COLLISION_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.COLLISION_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<COMPONENT_MANUFACTURER_L> GetCOMPONENT_MANUFACTURER_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<COMPONENT_MANUFACTURER_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.COMPONENT_MANUFACTURER_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.COMPONENT_MANUFACTURER_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.COMPONENT_MANUFACTURER_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<CONSTRUCTION_MATERIAL_L> GetCONSTRUCTION_MATERIAL_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<CONSTRUCTION_MATERIAL_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.CONSTRUCTION_MATERIAL_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.CONSTRUCTION_MATERIAL_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.CONSTRUCTION_MATERIAL_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<COUPLER_TYPE_L> GetCOUPLER_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<COUPLER_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.COUPLER_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.COUPLER_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.COUPLER_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<CREW_TYPE_L> GetCREW_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<CREW_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.CREW_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.CREW_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.CREW_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<CURVATURE_DIR_L> GetCURVATURE_DIR_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<CURVATURE_DIR_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.CURVATURE_DIR_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.CURVATURE_DIR_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.CURVATURE_DIR_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<CURVATURE_L> GetCURVATURE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<CURVATURE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.CURVATURE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.CURVATURE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.CURVATURE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<DAMAGE_LEVEL_L> GetDAMAGE_LEVEL_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<DAMAGE_LEVEL_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.DAMAGE_LEVEL_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.DAMAGE_LEVEL_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.DAMAGE_LEVEL_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<DAMAGE_LOCATION_L> GetDAMAGE_LOCATION_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<DAMAGE_LOCATION_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.DAMAGE_LOCATION_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.DAMAGE_LOCATION_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.DAMAGE_LOCATION_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<DG_MOVEMENT_AUTHORITY_L> GetDG_MOVEMENT_AUTHORITY_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<DG_MOVEMENT_AUTHORITY_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.DG_MOVEMENT_AUTHORITY_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.DG_MOVEMENT_AUTHORITY_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.DG_MOVEMENT_AUTHORITY_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<DG_RELEASE_LOCATION_L> GetDG_RELEASE_LOCATION_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<DG_RELEASE_LOCATION_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.DG_RELEASE_LOCATION_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.DG_RELEASE_LOCATION_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.DG_RELEASE_LOCATION_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<DIRECTION_L> GetDIRECTION_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<DIRECTION_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.DIRECTION_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.DIRECTION_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.DIRECTION_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<DISCOVERED_BY_L> GetDISCOVERED_BY_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<DISCOVERED_BY_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.DISCOVERED_BY_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.DISCOVERED_BY_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.DISCOVERED_BY_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<DITCHLIGHT_L> GetDITCHLIGHT_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<DITCHLIGHT_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.DITCHLIGHT_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.DITCHLIGHT_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.DITCHLIGHT_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<DRAFT_GEAR_TYPE_L> GetDRAFT_GEAR_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<DRAFT_GEAR_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.DRAFT_GEAR_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.DRAFT_GEAR_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.DRAFT_GEAR_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;

        }

        public IQueryable<DRAFT_LOCATION_L> GetDRAFT_LOCATION_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<DRAFT_LOCATION_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.DRAFT_LOCATION_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.DRAFT_LOCATION_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.DRAFT_LOCATION_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<DRIVER_ACTION_L> GetDRIVER_ACTION_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<DRIVER_ACTION_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.DRIVER_ACTION_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.DRIVER_ACTION_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.DRIVER_ACTION_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<DRIVER_VISIBILITY_TYPE_L> GetDRIVER_VISIBILITY_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<DRIVER_VISIBILITY_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.DRIVER_VISIBILITY_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.DRIVER_VISIBILITY_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.DRIVER_VISIBILITY_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<DUTY_CALL_L> GetDUTY_CALL_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<DUTY_CALL_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.DUTY_CALL_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.DUTY_CALL_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.DUTY_CALL_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<EASE_OF_EGRESS_L> GetEASE_OF_EGRESS_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<EASE_OF_EGRESS_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.EASE_OF_EGRESS_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.EASE_OF_EGRESS_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.EASE_OF_EGRESS_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<EGRESS_DIFFICULT_L> GetEGRESS_DIFFICULT_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<EGRESS_DIFFICULT_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.EGRESS_DIFFICULT_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.EGRESS_DIFFICULT_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.EGRESS_DIFFICULT_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<EGRESS_ROUTE_TYPE_L> GetEGRESS_ROUTE_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<EGRESS_ROUTE_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.EGRESS_ROUTE_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.EGRESS_ROUTE_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.EGRESS_ROUTE_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<EMERGENCY_EQUIPMENT_L> GetEMERGENCY_EQUIPMENT_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<EMERGENCY_EQUIPMENT_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.EMERGENCY_EQUIPMENT_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.EMERGENCY_EQUIPMENT_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.EMERGENCY_EQUIPMENT_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<EVAC_AGENCY_L> GetEVAC_AGENCY_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<EVAC_AGENCY_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.EVAC_AGENCY_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.EVAC_AGENCY_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.EVAC_AGENCY_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }


        public IQueryable<ENTRY_POINT_L> GetENTRY_POINT_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<ENTRY_POINT_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.ENTRY_POINT_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.ENTRY_POINT_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.ENTRY_POINT_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<FENCE_CONDITION_L> GetFENCE_CONDITION_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<FENCE_CONDITION_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.FENCE_CONDITION_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.FENCE_CONDITION_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.FENCE_CONDITION_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<FROG_TYPE_L> GetFROG_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<FROG_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.FROG_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.FROG_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.FROG_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<FUEL_LOST_TYPE_L> GetFUEL_LOST_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<FUEL_LOST_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.FUEL_LOST_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.FUEL_LOST_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.FUEL_LOST_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<GENDER_L> GetGENDER_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<GENDER_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.GENDER_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.GENDER_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.GENDER_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<GROUND_CONDITION_TYPE_L> GetGROUND_CONDITION_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<GROUND_CONDITION_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.GROUND_CONDITION_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.GROUND_CONDITION_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.GROUND_CONDITION_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<HANDBRAKE_TYPE_L> GetHANDBRAKE_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<HANDBRAKE_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.HANDBRAKE_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.HANDBRAKE_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.HANDBRAKE_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<HEADLIGHT_L> GetHEADLIGHT_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<HEADLIGHT_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.HEADLIGHT_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.HEADLIGHT_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.HEADLIGHT_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<HWY_SIGN_TYPE_L> GetHWY_SIGN_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<HWY_SIGN_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.HWY_SIGN_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.HWY_SIGN_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.HWY_SIGN_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<INDIVIDUAL_ROLE_L> GetINDIVIDUAL_ROLE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<INDIVIDUAL_ROLE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.INDIVIDUAL_ROLE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.INDIVIDUAL_ROLE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.INDIVIDUAL_ROLE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<JOURNAL_SIZE_L> GetJOURNAL_SIZE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<JOURNAL_SIZE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.JOURNAL_SIZE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.JOURNAL_SIZE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.JOURNAL_SIZE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<LAB_NAME_L> GetLAB_NAME_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<LAB_NAME_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.LAB_NAME_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.LAB_NAME_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.LAB_NAME_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<LANGUAGE_L> GetLANGUAGE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<LANGUAGE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.LANGUAGE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.LANGUAGE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.LANGUAGE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<LIGHT_CONDITION_L> GetLIGHT_CONDITION_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<LIGHT_CONDITION_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.LIGHT_CONDITION_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.LIGHT_CONDITION_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.LIGHT_CONDITION_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<LOCATION_L> GetLOCATION_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<LOCATION_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.LOCATION_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.LOCATION_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.LOCATION_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<MAIN_TRACK_AUTHORIZATION_L> GetMAIN_TRACK_AUTHORIZATION_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<MAIN_TRACK_AUTHORIZATION_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.MAIN_TRACK_AUTHORIZATION_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.MAIN_TRACK_AUTHORIZATION_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.MAIN_TRACK_AUTHORIZATION_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<MEDICAL_CONDITION_L> GetMEDICAL_CONDITION_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<MEDICAL_CONDITION_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.MEDICAL_CONDITION_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.MEDICAL_CONDITION_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.MEDICAL_CONDITION_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<METALLURGY_L> GetMETALLURGY_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<METALLURGY_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.METALLURGY_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.METALLURGY_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.METALLURGY_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<MOTIVE_POWER_CONTROL_L> GetMOTIVE_POWER_CONTROL_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<MOTIVE_POWER_CONTROL_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.MOTIVE_POWER_CONTROL_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.MOTIVE_POWER_CONTROL_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.MOTIVE_POWER_CONTROL_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<MOVEMENT_CONTROL_TYPE_L> GetMOVEMENT_CONTROL_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<MOVEMENT_CONTROL_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.MOVEMENT_CONTROL_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.MOVEMENT_CONTROL_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.MOVEMENT_CONTROL_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }


        public IQueryable<NON_DG_CARGO_L> GetNON_DG_CARGO_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<NON_DG_CARGO_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.NON_DG_CARGO_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.NON_DG_CARGO_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.NON_DG_CARGO_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<OCC_TYPE_L> GetOCC_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<OCC_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.OCC_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.OCC_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.OCC_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<OTHER_REPORTS_RECEIVED_L> GetOTHER_REPORTS_RECEIVED_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<OTHER_REPORTS_RECEIVED_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.OTHER_REPORTS_RECEIVED_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.OTHER_REPORTS_RECEIVED_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.OTHER_REPORTS_RECEIVED_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<PART_NAME_L> GetPART_NAME_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<PART_NAME_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.PART_NAME_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.PART_NAME_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.PART_NAME_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }
        public IQueryable<PRECIPITATION_INTENSITY_L> GetPRECIPITATION_INTENSITY_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<PRECIPITATION_INTENSITY_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.PRECIPITATION_INTENSITY_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.PRECIPITATION_INTENSITY_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.PRECIPITATION_INTENSITY_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<PRECIPITATION_TYPE_L> GetPRECIPITATION_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<PRECIPITATION_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.PRECIPITATION_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.PRECIPITATION_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.PRECIPITATION_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }
        public IQueryable<PRODUCT_TYPE_L> GetPRODUCT_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<PRODUCT_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.PRODUCT_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.PRODUCT_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.PRODUCT_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }
        public IQueryable<PROPERTY_TYPE_L> GetPROPERTY_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<PROPERTY_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.PROPERTY_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.PROPERTY_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.PROPERTY_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }
        public IQueryable<PROVINCE_L> GetPROVINCE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<PROVINCE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.PROVINCE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.PROVINCE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.PROVINCE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }
        public IQueryable<RAIL_INSTALLED_L> GetRAIL_INSTALLED_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<RAIL_INSTALLED_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.RAIL_INSTALLED_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.RAIL_INSTALLED_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.RAIL_INSTALLED_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }
        public IQueryable<RAIL_MANUFACTURER_L> GetRAIL_MANUFACTURER_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<RAIL_MANUFACTURER_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.RAIL_MANUFACTURER_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.RAIL_MANUFACTURER_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.RAIL_MANUFACTURER_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }
        public IQueryable<RAIL_TYPE_L> GetRAIL_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<RAIL_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.RAIL_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.RAIL_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.RAIL_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<REGION_L> GetREGION_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<REGION_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.REGION_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.REGION_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.REGION_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<RELEASE_TYPE_L> GetRELEASE_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<RELEASE_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.RELEASE_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.RELEASE_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.RELEASE_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<REPORTING_CO_L> GetREPORTING_CO_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<REPORTING_CO_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.REPORTING_CO_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.REPORTING_CO_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.REPORTING_CO_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<REPORTED_BY_L> GetREPORTED_BY_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<REPORTED_BY_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.REPORTED_BY_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.REPORTED_BY_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.REPORTED_BY_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<ROAD_CONDITION_L> GetROAD_CONDITION_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<ROAD_CONDITION_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.ROAD_CONDITION_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.ROAD_CONDITION_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.ROAD_CONDITION_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<RS_TYPE_L> GetRS_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<RS_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.RS_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.RS_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.RS_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<SBU_TYPE_L> GetSBU_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<SBU_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.SBU_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.SBU_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.SBU_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<SHIPPING_TYPE_L> GetSHIPPING_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<SHIPPING_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.SHIPPING_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.SHIPPING_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.SHIPPING_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<SIGN_CONDITION_L> GetSIGN_CONDITION_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<SIGN_CONDITION_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.SIGN_CONDITION_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.SIGN_CONDITION_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.SIGN_CONDITION_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }


        public IQueryable<SIGNAL_APPLICATION_L> GetSIGNAL_APPLICATION_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<SIGNAL_APPLICATION_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.SIGNAL_APPLICATION_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.SIGNAL_APPLICATION_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.SIGNAL_APPLICATION_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<SIGNAL_TYPE_L> GetSIGNAL_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<SIGNAL_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.SIGNAL_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.SIGNAL_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.SIGNAL_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<SILL_TYPE_L> GetSILL_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<SILL_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.SILL_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.SILL_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.SILL_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<SKY_CONDITION_L> GetSKY_CONDITION_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<SKY_CONDITION_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.SKY_CONDITION_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.SKY_CONDITION_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.SKY_CONDITION_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;

        }
        public IQueryable<STATION_L> GetSTATION_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<STATION_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.STATION_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.STATION_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.STATION_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<STATION_LAST_CERT_CAR_L> GetSTATION_LAST_CERT_CAR_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<STATION_LAST_CERT_CAR_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.STATION_LAST_CERT_CAR_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.STATION_LAST_CERT_CAR_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.STATION_LAST_CERT_CAR_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<STATS_CATEGORY_L> GetSTATS_CATEGORY_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<STATS_CATEGORY_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.STATS_CATEGORY_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.STATS_CATEGORY_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.STATS_CATEGORY_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<STRUCTURE_TYPE_L> GetSTRUCTURE_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<STRUCTURE_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.STRUCTURE_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.STRUCTURE_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.STRUCTURE_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<SUBD_NAME_L> GetSUBD_NAME_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<SUBD_NAME_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.SUBD_NAME_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.SUBD_NAME_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.SUBD_NAME_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<SUBD_OWNER_L> GetSUBD_OWNER_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<SUBD_OWNER_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.SUBD_OWNER_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.SUBD_OWNER_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.SUBD_OWNER_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<SUBGRADE_TYPE_L> GetSUBGRADE_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<SUBGRADE_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.SUBGRADE_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.SUBGRADE_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.SUBGRADE_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<SWITCH_DIR_L> GetSWITCH_DIR_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<SWITCH_DIR_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.SWITCH_DIR_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.SWITCH_DIR_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.SWITCH_DIR_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<SWITCH_POSITION_L> GetSWITCH_POSITION_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<SWITCH_POSITION_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.SWITCH_POSITION_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.SWITCH_POSITION_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.SWITCH_POSITION_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<TANK_SPEC_INIT_L> GetTANK_SPEC_INIT_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<TANK_SPEC_INIT_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.TANK_SPEC_INIT_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.TANK_SPEC_INIT_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.TANK_SPEC_INIT_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<TANK_SPEC_L> GetTANK_SPEC_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<TANK_SPEC_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.TANK_SPEC_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.TANK_SPEC_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.TANK_SPEC_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<TIBS_L> GetTIBS_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<TIBS_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.TIBS_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.TIBS_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.TIBS_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<TIE_MATERIAL_TYPE_L> GetTIE_MATERIAL_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<TIE_MATERIAL_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.TIE_MATERIAL_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.TIE_MATERIAL_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.TIE_MATERIAL_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<TIMEZONE_L> GetTIMEZONE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<TIMEZONE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.TIMEZONE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.TIMEZONE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.TIMEZONE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<TIE_PLATE_TYPE_L> GetTIE_PLATE_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<TIE_PLATE_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.TIE_PLATE_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.TIE_PLATE_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.TIE_PLATE_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<TOPOGRAPHY_L> GetTOPOGRAPHY_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<TOPOGRAPHY_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.TOPOGRAPHY_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.TOPOGRAPHY_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.TOPOGRAPHY_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<TRACK_FASTENER_TYPE_L> GetTRACK_FASTENER_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<TRACK_FASTENER_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.TRACK_FASTENER_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.TRACK_FASTENER_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.TRACK_FASTENER_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<TRACK_GRADIENT_L> GetTRACK_GRADIENT_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<TRACK_GRADIENT_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.TRACK_GRADIENT_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.TRACK_GRADIENT_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.TRACK_GRADIENT_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<TRACK_INSPECT_TYPE_L> GetTRACK_INSPECT_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<TRACK_INSPECT_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.TRACK_INSPECT_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.TRACK_INSPECT_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.TRACK_INSPECT_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<TRACK_OWNER_L> GetTRACK_OWNER_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<TRACK_OWNER_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.TRACK_OWNER_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.TRACK_OWNER_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.TRACK_OWNER_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<TRACK_TYPE_L> GetTRACK_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<TRACK_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.TRACK_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.TRACK_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.TRACK_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<TRAIN_CONTROL_L> GetTRAIN_CONTROL_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<TRAIN_CONTROL_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.TRAIN_CONTROL_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.TRAIN_CONTROL_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.TRAIN_CONTROL_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<TRAIN_OPERATOR_L> GetTRAIN_OPERATOR_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<TRAIN_OPERATOR_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.TRAIN_OPERATOR_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.TRAIN_OPERATOR_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.TRAIN_OPERATOR_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<TRAIN_TYPE_L> GetTRAIN_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<TRAIN_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.TRAIN_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.TRAIN_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.TRAIN_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<TRAIN_VISIBILITY_TYPE_L> GetTRAIN_VISIBILITY_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<TRAIN_VISIBILITY_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.TRAIN_VISIBILITY_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.TRAIN_VISIBILITY_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.TRAIN_VISIBILITY_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<TURNOUT_DIR_L> GetTURNOUT_DIR_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<TURNOUT_DIR_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.TURNOUT_DIR_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.TURNOUT_DIR_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.TURNOUT_DIR_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<TURNOUT_SWITCH_TYPE_L> GetTURNOUT_SWITCH_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<TURNOUT_SWITCH_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.TURNOUT_SWITCH_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.TURNOUT_SWITCH_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.TURNOUT_SWITCH_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<VEHICLE_TYPE_L> GetVEHICLE_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<VEHICLE_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.VEHICLE_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.VEHICLE_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.VEHICLE_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<WAYSIDE_INSTALL_TYPE_L> GetWAYSIDE_INSTALL_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<WAYSIDE_INSTALL_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.WAYSIDE_INSTALL_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.WAYSIDE_INSTALL_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.WAYSIDE_INSTALL_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<WEATHER_SOURCE_L> GetWEATHER_SOURCE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<WEATHER_SOURCE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.WEATHER_SOURCE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.WEATHER_SOURCE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.WEATHER_SOURCE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<WHEEL_CLASS_L> GetWHEEL_CLASS_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<WHEEL_CLASS_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.WHEEL_CLASS_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.WHEEL_CLASS_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.WHEEL_CLASS_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<WHEEL_DIAMETER_L> GetWHEEL_DIAMETER_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<WHEEL_DIAMETER_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.WHEEL_DIAMETER_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.WHEEL_DIAMETER_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.WHEEL_DIAMETER_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<WHEEL_TYPE_L> GetWHEEL_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<WHEEL_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.WHEEL_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.WHEEL_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.WHEEL_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<WIND_L> GetWIND_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<WIND_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.WIND_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.WIND_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.WIND_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<XING_IMPACT_TYPE_L> GetXING_IMPACT_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<XING_IMPACT_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.XING_IMPACT_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.XING_IMPACT_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.XING_IMPACT_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<XING_LOCATION_L> GetXING_LOCATION_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<XING_LOCATION_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.XING_LOCATION_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.XING_LOCATION_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.XING_LOCATION_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<XING_ROAD_APPROACH_L> GetXING_ROAD_APPROACH_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<XING_ROAD_APPROACH_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.XING_ROAD_APPROACH_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.XING_ROAD_APPROACH_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.XING_ROAD_APPROACH_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<YARD_TYPE_L> GetYARD_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<YARD_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.YARD_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.YARD_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.YARD_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }
        public IQueryable<XING_SIGHTLINE_L> GetXING_SIGHTLINE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<XING_SIGHTLINE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.XING_SIGHTLINE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.XING_SIGHTLINE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.XING_SIGHTLINE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<XING_TYPE_L> GetXING_TYPE_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<XING_TYPE_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.XING_TYPE_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.XING_TYPE_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.XING_TYPE_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<YARD_NAME_L> GetYARD_NAME_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<YARD_NAME_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.YARD_NAME_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.YARD_NAME_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.YARD_NAME_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

        public IQueryable<YARD_OWNER_L> GetYARD_OWNER_L(LookupStatusFilter filter, bool isThreadEng)
        {
            IQueryable<YARD_OWNER_L>? list;

            {
                switch (filter)
                {
                    case LookupStatusFilter.ActiveOnly:
                        list = _db.YARD_OWNER_L.Where(s => s.STATUS == 0);
                        break;
                    case LookupStatusFilter.InactiveOnly:
                        list = _db.YARD_OWNER_L.Where(s => s.STATUS == 1);
                        break;
                    default:
                        list = _db.YARD_OWNER_L;
                        break;
                }
            }

            if (list != null && list.Count() > 0) list = isThreadEng ? list.OrderBy(d => d.DESC_ENG) : list.OrderBy(d => d.DESC_FRE);

            return list;
        }

    }
}
