using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class RodsDbContext : DbContext
{
    public RodsDbContext()
    {
    }

    public RodsDbContext(DbContextOptions<RodsDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ACC_INC_TYPE_L> ACC_INC_TYPE_L { get; set; }

    public virtual DbSet<ACM_COND_MODIFIER> ACM_COND_MODIFIER { get; set; }

    public virtual DbSet<ACM_CONTROL> ACM_CONTROL { get; set; }

    public virtual DbSet<ACM_SAFETY_ISSUE> ACM_SAFETY_ISSUE { get; set; }

    public virtual DbSet<ACM_SAFETY_SIGNIFICANT_EVENT> ACM_SAFETY_SIGNIFICANT_EVENT { get; set; }

    public virtual DbSet<ACM_UNSAFE_ACT> ACM_UNSAFE_ACT { get; set; }

    public virtual DbSet<ACM_UNSAFE_COND> ACM_UNSAFE_COND { get; set; }

    public virtual DbSet<ACTION_AGENT_TYPE_L> ACTION_AGENT_TYPE_L { get; set; }

    public virtual DbSet<ACTIVITY_TYPE_L> ACTIVITY_TYPE_L { get; set; }

    public virtual DbSet<ADJ_LAND_TYPE_L> ADJ_LAND_TYPE_L { get; set; }

    public virtual DbSet<AGENCY_NOTIFIED_L> AGENCY_NOTIFIED_L { get; set; }

    public virtual DbSet<ASSESSMENT_L> ASSESSMENT_L { get; set; }

    public virtual DbSet<ATIP_COLUMN_LOG> ATIP_COLUMN_LOG { get; set; }

    public virtual DbSet<ATIP_VERSION_LOG> ATIP_VERSION_LOG { get; set; }

    public virtual DbSet<AUDIT_RODS> AUDIT_RODS { get; set; }

    public virtual DbSet<AWD> AWD { get; set; }

    public virtual DbSet<AWD_FEATURE_L> AWD_FEATURE_L { get; set; }

    public virtual DbSet<AWD_TYPE_L> AWD_TYPE_L { get; set; }

    public virtual DbSet<BALLAST_TYPE_L> BALLAST_TYPE_L { get; set; }

    public virtual DbSet<BRAKE_BEAM_TYPE_L> BRAKE_BEAM_TYPE_L { get; set; }

    public virtual DbSet<BRAKE_TEST_TYPE_L> BRAKE_TEST_TYPE_L { get; set; }

    public virtual DbSet<BULK_IMPORT> BULK_IMPORT { get; set; }

    public virtual DbSet<CAR_LOAD_STATUS_L> CAR_LOAD_STATUS_L { get; set; }

    public virtual DbSet<CAUSE_CODE_L> CAUSE_CODE_L { get; set; }

    public virtual DbSet<CAUSE_CODE_L_BAK_FRA_CODE_NEW> CAUSE_CODE_L_BAK_FRA_CODE_NEW { get; set; }

    public virtual DbSet<CAUSE_CODE_L_MARCH27> CAUSE_CODE_L_MARCH27 { get; set; }

    public virtual DbSet<CITY_TOWN_L> CITY_TOWN_L { get; set; }

    public virtual DbSet<CLASS_L> CLASS_L { get; set; }

    public virtual DbSet<COLLISION_TYPE_L> COLLISION_TYPE_L { get; set; }

    public virtual DbSet<COMPONENT> COMPONENT { get; set; }

    public virtual DbSet<COMPONENT_MANUFACTURER_L> COMPONENT_MANUFACTURER_L { get; set; }

    public virtual DbSet<CONDITION_MODIFIER_XRF> CONDITION_MODIFIER_XRF { get; set; }

    public virtual DbSet<COND_ACT_C> COND_ACT_C { get; set; }

    public virtual DbSet<CONSTRUCTION_MATERIAL_L> CONSTRUCTION_MATERIAL_L { get; set; }

    public virtual DbSet<CONTRIBUTING_CAUSE_CODES> CONTRIBUTING_CAUSE_CODES { get; set; }

    public virtual DbSet<COUPLER_TYPE_L> COUPLER_TYPE_L { get; set; }

    public virtual DbSet<CRASHWORTHINESS> CRASHWORTHINESS { get; set; }

    public virtual DbSet<CREW_TYPE_L> CREW_TYPE_L { get; set; }

    public virtual DbSet<CROSSING> CROSSING { get; set; }

    public virtual DbSet<CROSSING_VEHICLE> CROSSING_VEHICLE { get; set; }

    public virtual DbSet<CURVATURE_DIR_L> CURVATURE_DIR_L { get; set; }

    public virtual DbSet<CURVATURE_L> CURVATURE_L { get; set; }

    public virtual DbSet<DAMAGE_LEVEL_L> DAMAGE_LEVEL_L { get; set; }

    public virtual DbSet<DAMAGE_LOCATION_L> DAMAGE_LOCATION_L { get; set; }

    public virtual DbSet<DEFENCE_ANALYSIS_L> DEFENCE_ANALYSIS_L { get; set; }

    public virtual DbSet<DEFENCE_ANALYSIS_LEVEL_L> DEFENCE_ANALYSIS_LEVEL_L { get; set; }

    public virtual DbSet<DG_CARGO> DG_CARGO { get; set; }

    public virtual DbSet<DG_COND_C> DG_COND_C { get; set; }

    public virtual DbSet<DG_MOVEMENT_AUTHORITY_L> DG_MOVEMENT_AUTHORITY_L { get; set; }

    public virtual DbSet<DG_RELEASE_LOCATION_L> DG_RELEASE_LOCATION_L { get; set; }

    public virtual DbSet<DIRECTION_L> DIRECTION_L { get; set; }

    public virtual DbSet<DISCOVERED_BY_L> DISCOVERED_BY_L { get; set; }

    public virtual DbSet<DITCHLIGHT_L> DITCHLIGHT_L { get; set; }

    public virtual DbSet<DI_ACTION_AGENT> DI_ACTION_AGENT { get; set; }

    public virtual DbSet<DI_DEFENCE_ANALYSIS> DI_DEFENCE_ANALYSIS { get; set; }

    public virtual DbSet<DI_DEFICIENCY_IDENT> DI_DEFICIENCY_IDENT { get; set; }

    public virtual DbSet<DI_DRAFT_COMMUNICATION> DI_DRAFT_COMMUNICATION { get; set; }

    public virtual DbSet<DI_REFERENCE> DI_REFERENCE { get; set; }

    public virtual DbSet<DI_RISK_ASSESS> DI_RISK_ASSESS { get; set; }

    public virtual DbSet<DI_RISK_CONTROL> DI_RISK_CONTROL { get; set; }

    public virtual DbSet<DI_SC> DI_SC { get; set; }

    public virtual DbSet<DI_SC_ASSESSMENT> DI_SC_ASSESSMENT { get; set; }

    public virtual DbSet<DI_SC_ASSESSMENT_TEXT> DI_SC_ASSESSMENT_TEXT { get; set; }

    public virtual DbSet<DI_SC_ISSUED> DI_SC_ISSUED { get; set; }

    public virtual DbSet<DI_SC_RESPONSE_RECEIVED> DI_SC_RESPONSE_RECEIVED { get; set; }

    public virtual DbSet<DI_SC_TRACKING> DI_SC_TRACKING { get; set; }

    public virtual DbSet<DI_SC_TYPE_L> DI_SC_TYPE_L { get; set; }

    public virtual DbSet<DI_SUPPORTING_INFO> DI_SUPPORTING_INFO { get; set; }

    public virtual DbSet<DI_TRACKING_L> DI_TRACKING_L { get; set; }

    public virtual DbSet<DI_TRACKING_TRANS> DI_TRACKING_TRANS { get; set; }

    public virtual DbSet<DRAFT_GEAR_TYPE_L> DRAFT_GEAR_TYPE_L { get; set; }

    public virtual DbSet<DRAFT_LOCATION_L> DRAFT_LOCATION_L { get; set; }

    public virtual DbSet<DRIVER_ACTION_L> DRIVER_ACTION_L { get; set; }

    public virtual DbSet<DRIVER_VISIBILITY_TYPE_L> DRIVER_VISIBILITY_TYPE_L { get; set; }

    public virtual DbSet<DUTY_CALL_L> DUTY_CALL_L { get; set; }

    public virtual DbSet<EASE_OF_EGRESS_L> EASE_OF_EGRESS_L { get; set; }

    public virtual DbSet<EGRESS_DIFFICULT_L> EGRESS_DIFFICULT_L { get; set; }

    public virtual DbSet<EGRESS_ROUTE_TYPE_L> EGRESS_ROUTE_TYPE_L { get; set; }

    public virtual DbSet<EMERGENCY_EQUIPMENT> EMERGENCY_EQUIPMENT { get; set; }

    public virtual DbSet<EMERGENCY_EQUIPMENT_L> EMERGENCY_EQUIPMENT_L { get; set; }

    public virtual DbSet<ENTRY_POINT_L> ENTRY_POINT_L { get; set; }

    public virtual DbSet<ENVIRO_CONDITION> ENVIRO_CONDITION { get; set; }

    public virtual DbSet<EQUIPMENT> EQUIPMENT { get; set; }

    public virtual DbSet<ERROR_PERFORMANCE_XRF> ERROR_PERFORMANCE_XRF { get; set; }

    public virtual DbSet<ERROR_TYPE_L> ERROR_TYPE_L { get; set; }

    public virtual DbSet<EVACUATION_AGENCY> EVACUATION_AGENCY { get; set; }

    public virtual DbSet<EVAC_AGENCY_L> EVAC_AGENCY_L { get; set; }

    public virtual DbSet<EXTENT_UC_L> EXTENT_UC_L { get; set; }

    public virtual DbSet<FAILURE_CLASS_L> FAILURE_CLASS_L { get; set; }

    public virtual DbSet<FAILURE_CLASS_MODE_XRF> FAILURE_CLASS_MODE_XRF { get; set; }

    public virtual DbSet<FAILURE_MODE_L> FAILURE_MODE_L { get; set; }

    public virtual DbSet<FENCE_CONDITION_L> FENCE_CONDITION_L { get; set; }

    public virtual DbSet<FORE_TRIGGER_ERROR> FORE_TRIGGER_ERROR { get; set; }

    public virtual DbSet<FROG_TYPE_L> FROG_TYPE_L { get; set; }

    public virtual DbSet<FUEL_LOST_TYPE_L> FUEL_LOST_TYPE_L { get; set; }

    public virtual DbSet<GENDER_L> GENDER_L { get; set; }

    public virtual DbSet<GROUND_CONDITION_TYPE_L> GROUND_CONDITION_TYPE_L { get; set; }

    public virtual DbSet<GXTrigger> GXTrigger { get; set; }

    public virtual DbSet<GX_TRIGGER_ERROR> GX_TRIGGER_ERROR { get; set; }

    public virtual DbSet<HANDBRAKE_TYPE_L> HANDBRAKE_TYPE_L { get; set; }

    public virtual DbSet<HEADLIGHT_L> HEADLIGHT_L { get; set; }

    public virtual DbSet<HWY_SIGN_TYPE_L> HWY_SIGN_TYPE_L { get; set; }

    public virtual DbSet<INDIVIDUAL_ROLE_L> INDIVIDUAL_ROLE_L { get; set; }

    public virtual DbSet<INTENTIONALITY_ERROR_XRF> INTENTIONALITY_ERROR_XRF { get; set; }

    public virtual DbSet<INTENTIONALITY_L> INTENTIONALITY_L { get; set; }

    public virtual DbSet<INVESTIGATION_TEAM> INVESTIGATION_TEAM { get; set; }

    public virtual DbSet<INVEST_TEAM_OTHER_RPT> INVEST_TEAM_OTHER_RPT { get; set; }

    public virtual DbSet<JOURNAL_SIZE_L> JOURNAL_SIZE_L { get; set; }

    public virtual DbSet<LAB_NAME_L> LAB_NAME_L { get; set; }

    public virtual DbSet<LANGUAGE_L> LANGUAGE_L { get; set; }

    public virtual DbSet<LIGHT_CONDITION_L> LIGHT_CONDITION_L { get; set; }

    public virtual DbSet<LOCATION_L> LOCATION_L { get; set; }

    public virtual DbSet<MAIN_TRACK_AUTHORIZATION_L> MAIN_TRACK_AUTHORIZATION_L { get; set; }

    public virtual DbSet<MEDICAL_CONDITION_L> MEDICAL_CONDITION_L { get; set; }

    public virtual DbSet<MEDICAL_INDIVIDUAL> MEDICAL_INDIVIDUAL { get; set; }

    public virtual DbSet<METALLURGY_L> METALLURGY_L { get; set; }

    public virtual DbSet<MODIFIER_L> MODIFIER_L { get; set; }

    public virtual DbSet<MOTIVE_POWER_CONTROL_L> MOTIVE_POWER_CONTROL_L { get; set; }

    public virtual DbSet<MOVEMENT_CONTROL_TYPE_L> MOVEMENT_CONTROL_TYPE_L { get; set; }

    public virtual DbSet<NON_DG_CARGO_L> NON_DG_CARGO_L { get; set; }

    public virtual DbSet<OCCURRENCE> OCCURRENCE { get; set; }

    public virtual DbSet<OCC_EVACUATION> OCC_EVACUATION { get; set; }

    public virtual DbSet<OCC_TYPE_L> OCC_TYPE_L { get; set; }

    public virtual DbSet<OFF_TRAIN_INJURIES> OFF_TRAIN_INJURIES { get; set; }

    public virtual DbSet<ON_TRAIN_INJURIES> ON_TRAIN_INJURIES { get; set; }

    public virtual DbSet<OTHER_REPORTS_RECEIVED_L> OTHER_REPORTS_RECEIVED_L { get; set; }

    public virtual DbSet<PART_NAME_L> PART_NAME_L { get; set; }

    public virtual DbSet<PERFORMANCE_FAILURE_XRF> PERFORMANCE_FAILURE_XRF { get; set; }

    public virtual DbSet<PERFORMANCE_LEVEL_L> PERFORMANCE_LEVEL_L { get; set; }

    public virtual DbSet<PERSON_L> PERSON_L { get; set; }

    public virtual DbSet<PRECIPITATION_INTENSITY_L> PRECIPITATION_INTENSITY_L { get; set; }

    public virtual DbSet<PRECIPITATION_TYPE_L> PRECIPITATION_TYPE_L { get; set; }

    public virtual DbSet<PROBABILITY_L> PROBABILITY_L { get; set; }

    public virtual DbSet<PRODUCT_TYPE_L> PRODUCT_TYPE_L { get; set; }

    public virtual DbSet<PROPERTY_DAMAGE> PROPERTY_DAMAGE { get; set; }

    public virtual DbSet<PROPERTY_TYPE_L> PROPERTY_TYPE_L { get; set; }

    public virtual DbSet<PROVINCE_L> PROVINCE_L { get; set; }

    public virtual DbSet<PUBLIC_INTEREST_L> PUBLIC_INTEREST_L { get; set; }

    public virtual DbSet<RAIL> RAIL { get; set; }

    public virtual DbSet<RAIL_INSTALLED_L> RAIL_INSTALLED_L { get; set; }

    public virtual DbSet<RAIL_MANUFACTURER_L> RAIL_MANUFACTURER_L { get; set; }

    public virtual DbSet<RAIL_TYPE_L> RAIL_TYPE_L { get; set; }

    public virtual DbSet<RECOGNITION_UC_L> RECOGNITION_UC_L { get; set; }

    public virtual DbSet<RECOMMEND_STATUS_L> RECOMMEND_STATUS_L { get; set; }

    public virtual DbSet<REGION_L> REGION_L { get; set; }

    public virtual DbSet<RELEASE_TYPE_L> RELEASE_TYPE_L { get; set; }

    public virtual DbSet<REMEDIAL_ACTION_L> REMEDIAL_ACTION_L { get; set; }

    public virtual DbSet<REPORTED_BY_L> REPORTED_BY_L { get; set; }

    public virtual DbSet<REPORTING_CO_L> REPORTING_CO_L { get; set; }

    public virtual DbSet<RISK_CONTROL_L> RISK_CONTROL_L { get; set; }

    public virtual DbSet<RISK_CONTROL_LEVEL_L> RISK_CONTROL_LEVEL_L { get; set; }

    public virtual DbSet<RISK_LEVEL_L> RISK_LEVEL_L { get; set; }

    public virtual DbSet<ROAD_CONDITION_L> ROAD_CONDITION_L { get; set; }

    public virtual DbSet<ROLLING_STOCK> ROLLING_STOCK { get; set; }

    public virtual DbSet<RS_EVACUATION> RS_EVACUATION { get; set; }

    public virtual DbSet<RS_TYPE_L> RS_TYPE_L { get; set; }

    public virtual DbSet<SAFETY_ISSUE_L> SAFETY_ISSUE_L { get; set; }

    public virtual DbSet<SAFETY_SIGNIFICANT_EVENT_L> SAFETY_SIGNIFICANT_EVENT_L { get; set; }

    public virtual DbSet<SBU_TYPE_L> SBU_TYPE_L { get; set; }

    public virtual DbSet<SC_ACCEPT_SD_L> SC_ACCEPT_SD_L { get; set; }

    public virtual DbSet<SC_TRACKING_L> SC_TRACKING_L { get; set; }

    public virtual DbSet<SEVERITY_L> SEVERITY_L { get; set; }

    public virtual DbSet<SHIPPING_TYPE_L> SHIPPING_TYPE_L { get; set; }

    public virtual DbSet<SIGNAL> SIGNAL { get; set; }

    public virtual DbSet<SIGNAL_APPLICATION_L> SIGNAL_APPLICATION_L { get; set; }

    public virtual DbSet<SIGNAL_TYPE_L> SIGNAL_TYPE_L { get; set; }

    public virtual DbSet<SIGN_CONDITION_L> SIGN_CONDITION_L { get; set; }

    public virtual DbSet<SILL_TYPE_L> SILL_TYPE_L { get; set; }

    public virtual DbSet<SKY_CONDITION_L> SKY_CONDITION_L { get; set; }

    public virtual DbSet<STATION_L> STATION_L { get; set; }

    public virtual DbSet<STATION_LAST_CERT_CAR_L> STATION_LAST_CERT_CAR_L { get; set; }

    public virtual DbSet<STATS_CATEGORY_L> STATS_CATEGORY_L { get; set; }

    public virtual DbSet<STATUS_L> STATUS_L { get; set; }

    public virtual DbSet<STRUCTURE_TYPE_L> STRUCTURE_TYPE_L { get; set; }

    public virtual DbSet<SUBD_NAME_L> SUBD_NAME_L { get; set; }

    public virtual DbSet<SUBD_OWNER_L> SUBD_OWNER_L { get; set; }

    public virtual DbSet<SUBGRADE_TYPE_L> SUBGRADE_TYPE_L { get; set; }

    public virtual DbSet<SWITCH_DIR_L> SWITCH_DIR_L { get; set; }

    public virtual DbSet<SWITCH_POSITION_L> SWITCH_POSITION_L { get; set; }

    public virtual DbSet<TANK_SPEC_INIT_L> TANK_SPEC_INIT_L { get; set; }

    public virtual DbSet<TANK_SPEC_L> TANK_SPEC_L { get; set; }

    public virtual DbSet<TC_LOCATION> TC_LOCATION { get; set; }

    public virtual DbSet<TC_LOCATION_UPLOAD> TC_LOCATION_UPLOAD { get; set; }

    public virtual DbSet<TC_LOCATION_UPLOAD2> TC_LOCATION_UPLOAD2 { get; set; }

    public virtual DbSet<TIBS_L> TIBS_L { get; set; }

    public virtual DbSet<TIE_MATERIAL_TYPE_L> TIE_MATERIAL_TYPE_L { get; set; }

    public virtual DbSet<TIE_PLATE> TIE_PLATE { get; set; }

    public virtual DbSet<TIE_PLATE_TYPE_L> TIE_PLATE_TYPE_L { get; set; }

    public virtual DbSet<TIIMS_UPDATE_FLAGS> TIIMS_UPDATE_FLAGS { get; set; }

    public virtual DbSet<TIMEZONE_L> TIMEZONE_L { get; set; }

    public virtual DbSet<TOPOGRAPHY_L> TOPOGRAPHY_L { get; set; }

    public virtual DbSet<TOTAL_INJURIES> TOTAL_INJURIES { get; set; }

    public virtual DbSet<TRACK> TRACK { get; set; }

    public virtual DbSet<TRACK_FASTENER_TYPE_L> TRACK_FASTENER_TYPE_L { get; set; }

    public virtual DbSet<TRACK_GEOMETRY> TRACK_GEOMETRY { get; set; }

    public virtual DbSet<TRACK_GRADIENT_L> TRACK_GRADIENT_L { get; set; }

    public virtual DbSet<TRACK_INSPECT> TRACK_INSPECT { get; set; }

    public virtual DbSet<TRACK_INSPECT_TYPE_L> TRACK_INSPECT_TYPE_L { get; set; }

    public virtual DbSet<TRACK_OWNER_L> TRACK_OWNER_L { get; set; }

    public virtual DbSet<TRACK_TYPE_L> TRACK_TYPE_L { get; set; }

    public virtual DbSet<TRAIN> TRAIN { get; set; }

    public virtual DbSet<TRAIN_CONTROL_L> TRAIN_CONTROL_L { get; set; }

    public virtual DbSet<TRAIN_CREW> TRAIN_CREW { get; set; }

    public virtual DbSet<TRAIN_OPERATION> TRAIN_OPERATION { get; set; }

    public virtual DbSet<TRAIN_OPERATOR_L> TRAIN_OPERATOR_L { get; set; }

    public virtual DbSet<TRAIN_TYPE_L> TRAIN_TYPE_L { get; set; }

    public virtual DbSet<TRAIN_VISIBILITY_TYPE_L> TRAIN_VISIBILITY_TYPE_L { get; set; }

    public virtual DbSet<TRESPASSER> TRESPASSER { get; set; }

    public virtual DbSet<TRESPASSER_LIST> TRESPASSER_LIST { get; set; }

    public virtual DbSet<TURNOUT_DIR_L> TURNOUT_DIR_L { get; set; }

    public virtual DbSet<TURNOUT_SWITCH_TYPE_L> TURNOUT_SWITCH_TYPE_L { get; set; }

    public virtual DbSet<UNSAFE_ACTS_L> UNSAFE_ACTS_L { get; set; }

    public virtual DbSet<UNSAFE_CONDITIONS_L> UNSAFE_CONDITIONS_L { get; set; }

    public virtual DbSet<UPDATE_CAUSES> UPDATE_CAUSES { get; set; }

    public virtual DbSet<VEHICLE_TYPE_L> VEHICLE_TYPE_L { get; set; }

    public virtual DbSet<WAYSIDE_EQUIPMENT> WAYSIDE_EQUIPMENT { get; set; }

    public virtual DbSet<WAYSIDE_INSTALL_TYPE_L> WAYSIDE_INSTALL_TYPE_L { get; set; }

    public virtual DbSet<WEATHER_SOURCE_L> WEATHER_SOURCE_L { get; set; }

    public virtual DbSet<WHEEL_CLASS_L> WHEEL_CLASS_L { get; set; }

    public virtual DbSet<WHEEL_DIAMETER_L> WHEEL_DIAMETER_L { get; set; }

    public virtual DbSet<WHEEL_TYPE_L> WHEEL_TYPE_L { get; set; }

    public virtual DbSet<WIND_L> WIND_L { get; set; }

    public virtual DbSet<XING_IMPACT_TYPE_L> XING_IMPACT_TYPE_L { get; set; }

    public virtual DbSet<XING_LOCATION_L> XING_LOCATION_L { get; set; }

    public virtual DbSet<XING_ROAD_APPROACH_L> XING_ROAD_APPROACH_L { get; set; }

    public virtual DbSet<XING_SIGHTLINE_L> XING_SIGHTLINE_L { get; set; }

    public virtual DbSet<XING_TYPE_L> XING_TYPE_L { get; set; }

    public virtual DbSet<YARD_NAME_L> YARD_NAME_L { get; set; }

    public virtual DbSet<YARD_OWNER_L> YARD_OWNER_L { get; set; }

    public virtual DbSet<YARD_TYPE_L> YARD_TYPE_L { get; set; }

    public virtual DbSet<vw_RODS_ADV_Query_v2> vw_RODS_ADV_Query_v2 { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("<actual-connection-string---removed>");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ACC_INC_TYPE_L>(entity =>
        {
            entity.Property(e => e.ACC_INC_TYPE_ID).ValueGeneratedNever();

            entity.HasOne(d => d.STATS_CATEGORY).WithMany(p => p.ACC_INC_TYPE_L)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_1");
        });

        modelBuilder.Entity<ACM_COND_MODIFIER>(entity =>
        {
            entity.HasOne(d => d.MODIFIER).WithMany(p => p.ACM_COND_MODIFIER)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_7");

            entity.HasOne(d => d.ACM_UNSAFE_COND).WithMany(p => p.ACM_COND_MODIFIER)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_8");
        });

        modelBuilder.Entity<ACM_CONTROL>(entity =>
        {
            entity.HasOne(d => d.OCC).WithMany(p => p.ACM_CONTROL)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_13");
        });

        modelBuilder.Entity<ACM_SAFETY_ISSUE>(entity =>
        {
            entity.HasOne(d => d.SI).WithMany(p => p.ACM_SAFETY_ISSUE).HasConstraintName("fc_cstr_15");

            entity.HasOne(d => d.ACM_CONTROL).WithOne(p => p.ACM_SAFETY_ISSUE).HasConstraintName("fc_cstr_16");
        });

        modelBuilder.Entity<ACM_SAFETY_SIGNIFICANT_EVENT>(entity =>
        {
            entity.HasOne(d => d.SSE).WithMany(p => p.ACM_SAFETY_SIGNIFICANT_EVENT).HasConstraintName("fc_cstr_19");

            entity.HasOne(d => d.ACM_CONTROL).WithOne(p => p.ACM_SAFETY_SIGNIFICANT_EVENT).HasConstraintName("fc_cstr_18");
        });

        modelBuilder.Entity<ACM_UNSAFE_ACT>(entity =>
        {
            entity.HasOne(d => d.ERROR_TYPE).WithMany(p => p.ACM_UNSAFE_ACT).HasConstraintName("fc_cstr_25");

            entity.HasOne(d => d.FAILURE_CLASS).WithMany(p => p.ACM_UNSAFE_ACT).HasConstraintName("fc_cstr_26");

            entity.HasOne(d => d.FAILURE_MODE).WithMany(p => p.ACM_UNSAFE_ACT).HasConstraintName("fc_cstr_24");

            entity.HasOne(d => d.INTENT).WithMany(p => p.ACM_UNSAFE_ACT).HasConstraintName("fc_cstr_23");

            entity.HasOne(d => d.PERFORMANCE_LEVEL).WithMany(p => p.ACM_UNSAFE_ACT).HasConstraintName("fc_cstr_27");

            entity.HasOne(d => d.PERSON).WithMany(p => p.ACM_UNSAFE_ACT).HasConstraintName("fc_cstr_22");

            entity.HasOne(d => d.UA1).WithMany(p => p.ACM_UNSAFE_ACTUA1).HasConstraintName("fc_cstr_21");

            entity.HasOne(d => d.UA2).WithMany(p => p.ACM_UNSAFE_ACTUA2).HasConstraintName("fc_cstr_28");

            entity.HasOne(d => d.ACM_CONTROL).WithOne(p => p.ACM_UNSAFE_ACT).HasConstraintName("fc_cstr_29");
        });

        modelBuilder.Entity<ACM_UNSAFE_COND>(entity =>
        {
            entity.HasOne(d => d.SI).WithMany(p => p.ACM_UNSAFE_COND).HasConstraintName("fc_cstr_36");

            entity.HasOne(d => d.SSE).WithMany(p => p.ACM_UNSAFE_COND).HasConstraintName("fc_cstr_37");

            entity.HasOne(d => d.UC1).WithMany(p => p.ACM_UNSAFE_CONDUC1).HasConstraintName("fc_cstr_31");

            entity.HasOne(d => d.UC2).WithMany(p => p.ACM_UNSAFE_CONDUC2).HasConstraintName("fc_cstr_32");

            entity.HasOne(d => d.UC3).WithMany(p => p.ACM_UNSAFE_CONDUC3).HasConstraintName("fc_cstr_33");

            entity.HasOne(d => d.UC4).WithMany(p => p.ACM_UNSAFE_CONDUC4).HasConstraintName("fc_cstr_34");

            entity.HasOne(d => d.ACM_CONTROL).WithOne(p => p.ACM_UNSAFE_COND).HasConstraintName("fc_cstr_35");
        });

        modelBuilder.Entity<ACTION_AGENT_TYPE_L>(entity =>
        {
            entity.Property(e => e.ACTION_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<ACTIVITY_TYPE_L>(entity =>
        {
            entity.Property(e => e.ACTIVITY_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<ADJ_LAND_TYPE_L>(entity =>
        {
            entity.Property(e => e.ADJ_LAND_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<AGENCY_NOTIFIED_L>(entity =>
        {
            entity.Property(e => e.AGENCY_NOTIFIED_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<ASSESSMENT_L>(entity =>
        {
            entity.Property(e => e.ASSESSMENT_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<AWD>(entity =>
        {
            entity.Property(e => e.OCC_ID).ValueGeneratedNever();

            entity.HasOne(d => d.AWD_FEATURE).WithMany(p => p.AWD).HasConstraintName("fc_cstr_61");

            entity.HasOne(d => d.AWD_TYPE).WithMany(p => p.AWD).HasConstraintName("fc_cstr_62");

            entity.HasOne(d => d.OCC).WithOne(p => p.AWD)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_63");
        });

        modelBuilder.Entity<AWD_FEATURE_L>(entity =>
        {
            entity.Property(e => e.AWD_FEATURE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<AWD_TYPE_L>(entity =>
        {
            entity.Property(e => e.AWD_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<BALLAST_TYPE_L>(entity =>
        {
            entity.Property(e => e.BALLAST_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<BRAKE_BEAM_TYPE_L>(entity =>
        {
            entity.Property(e => e.BRAKE_BEAM_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<BRAKE_TEST_TYPE_L>(entity =>
        {
            entity.Property(e => e.BRAKE_TEST_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<CAR_LOAD_STATUS_L>(entity =>
        {
            entity.Property(e => e.CAR_LOAD_STATUS_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<CAUSE_CODE_L>(entity =>
        {
            entity.Property(e => e.CAUSE_CODE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<CAUSE_CODE_L_BAK_FRA_CODE_NEW>(entity =>
        {
            entity.Property(e => e.CAUSE_CODE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<CAUSE_CODE_L_MARCH27>(entity =>
        {
            entity.Property(e => e.CAUSE_CODE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<CITY_TOWN_L>(entity =>
        {
            entity.Property(e => e.CITY_TOWN_ID).ValueGeneratedNever();

            entity.HasOne(d => d.PROVINCE).WithMany(p => p.CITY_TOWN_L)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_98");
        });

        modelBuilder.Entity<CLASS_L>(entity =>
        {
            entity.Property(e => e.CLASS_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<COLLISION_TYPE_L>(entity =>
        {
            entity.Property(e => e.COLLISION_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<COMPONENT>(entity =>
        {
            entity.HasOne(d => d.LAB_NAME).WithMany(p => p.COMPONENT).HasConstraintName("fc_cstr_111");

            entity.HasOne(d => d.PART_NAME).WithMany(p => p.COMPONENT).HasConstraintName("fc_cstr_112");

            entity.HasOne(d => d.ROLLING_STOCK).WithMany(p => p.COMPONENT).HasConstraintName("fc_cstr_113");
        });

        modelBuilder.Entity<COMPONENT_MANUFACTURER_L>(entity =>
        {
            entity.Property(e => e.COMPONENT_MANUFACTURER_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<CONDITION_MODIFIER_XRF>(entity =>
        {
            entity.HasOne(d => d.CONDITION_TYPE).WithMany(p => p.CONDITION_MODIFIER_XRF)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_122");

            entity.HasOne(d => d.MODIFIER).WithMany(p => p.CONDITION_MODIFIER_XRF)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_123");
        });

        modelBuilder.Entity<CONSTRUCTION_MATERIAL_L>(entity =>
        {
            entity.Property(e => e.CONSTRUCTION_MATERIAL_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<CONTRIBUTING_CAUSE_CODES>(entity =>
        {
            entity.HasOne(d => d.CAUSE_CODE).WithMany(p => p.CONTRIBUTING_CAUSE_CODES)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CSTR_CAUSE_CODE_L");

            entity.HasOne(d => d.OCC).WithMany(p => p.CONTRIBUTING_CAUSE_CODES)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CSTR_CONTRIBUTING_CAUSE_CODES_OCC_ID");
        });

        modelBuilder.Entity<COUPLER_TYPE_L>(entity =>
        {
            entity.Property(e => e.COUPLER_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<CRASHWORTHINESS>(entity =>
        {
            entity.HasOne(d => d.CONSTRUCTION_MATERIAL).WithMany(p => p.CRASHWORTHINESS).HasConstraintName("fc_cstr_133");

            entity.HasOne(d => d.DAMAGE_LOCATION).WithMany(p => p.CRASHWORTHINESS).HasConstraintName("fc_cstr_134");

            entity.HasOne(d => d.ROLLING_STOCK).WithOne(p => p.CRASHWORTHINESS)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_135");
        });

        modelBuilder.Entity<CREW_TYPE_L>(entity =>
        {
            entity.Property(e => e.CREW_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<CROSSING>(entity =>
        {
            entity.Property(e => e.OCC_ID).ValueGeneratedNever();

            entity.HasOne(d => d.HWY_SIGN_TYPE).WithMany(p => p.CROSSING).HasConstraintName("fc_cstr_146");

            entity.HasOne(d => d.OCC).WithOne(p => p.CROSSING)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_152");

            entity.HasOne(d => d.XING_IMPACT_TYPE).WithMany(p => p.CROSSING).HasConstraintName("fc_cstr_147");

            entity.HasOne(d => d.XING_LOCATION).WithMany(p => p.CROSSING).HasConstraintName("fc_cstr_148");

            entity.HasOne(d => d.XING_ROAD_APPROACH).WithMany(p => p.CROSSING).HasConstraintName("fc_cstr_149");

            entity.HasOne(d => d.XING_SIGHTLINE).WithMany(p => p.CROSSING).HasConstraintName("fc_cstr_150");

            entity.HasOne(d => d.XING_TYPE).WithMany(p => p.CROSSING).HasConstraintName("fc_cstr_151");
        });

        modelBuilder.Entity<CROSSING_VEHICLE>(entity =>
        {
            entity.Property(e => e.OCC_ID).ValueGeneratedNever();

            entity.HasOne(d => d.DRIVER_ACTION).WithMany(p => p.CROSSING_VEHICLE).HasConstraintName("fc_cstr_156");

            entity.HasOne(d => d.DRIVER_VISIBILITY_TYPE).WithMany(p => p.CROSSING_VEHICLE).HasConstraintName("fc_cstr_157");

            entity.HasOne(d => d.GENDER).WithMany(p => p.CROSSING_VEHICLE).HasConstraintName("fc_cstr_158");

            entity.HasOne(d => d.OCC).WithOne(p => p.CROSSING_VEHICLE)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_162");

            entity.HasOne(d => d.PRODUCT_TYPE).WithMany(p => p.CROSSING_VEHICLE).HasConstraintName("fc_cstr_159");

            entity.HasOne(d => d.ROAD_CONDITION).WithMany(p => p.CROSSING_VEHICLE).HasConstraintName("fc_cstr_160");

            entity.HasOne(d => d.VEHICLE_DIRECTION).WithMany(p => p.CROSSING_VEHICLE).HasConstraintName("fc_cstr_163");

            entity.HasOne(d => d.VEHICLE_TYPE).WithMany(p => p.CROSSING_VEHICLE).HasConstraintName("fc_cstr_161");
        });

        modelBuilder.Entity<CURVATURE_DIR_L>(entity =>
        {
            entity.Property(e => e.CURVATURE_DIR_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<CURVATURE_L>(entity =>
        {
            entity.Property(e => e.CURVATURE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<DAMAGE_LEVEL_L>(entity =>
        {
            entity.Property(e => e.DAMAGE_LEVEL_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<DAMAGE_LOCATION_L>(entity =>
        {
            entity.Property(e => e.DAMAGE_LOCATION_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<DEFENCE_ANALYSIS_L>(entity =>
        {
            entity.HasOne(d => d.LEVEL).WithMany(p => p.DEFENCE_ANALYSIS_L)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_183");
        });

        modelBuilder.Entity<DEFENCE_ANALYSIS_LEVEL_L>(entity =>
        {
            entity.Property(e => e.LEVEL_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<DG_CARGO>(entity =>
        {
            entity.HasOne(d => d.DG_MOVEMENT_AUTHORITY).WithMany(p => p.DG_CARGO).HasConstraintName("fc_cstr_189");

            entity.HasOne(d => d.DISCOVERED_BY).WithMany(p => p.DG_CARGO).HasConstraintName("fc_cstr_193");

            entity.HasOne(d => d.LEAK_TYPE).WithMany(p => p.DG_CARGOLEAK_TYPE).HasConstraintName("fc_cstr_191");

            entity.HasOne(d => d.NON_DG_CARGO).WithMany(p => p.DG_CARGO).HasConstraintName("fc_cstr_194");

            entity.HasOne(d => d.PRODUCT_TYPE).WithMany(p => p.DG_CARGO).HasConstraintName("fc_cstr_195");

            entity.HasOne(d => d.RELEASE_LOCATION).WithMany(p => p.DG_CARGO).HasConstraintName("fc_cstr_192");

            entity.HasOne(d => d.RELEASE_TYPE).WithMany(p => p.DG_CARGORELEASE_TYPE).HasConstraintName("fc_cstr_196");

            entity.HasOne(d => d.SHIPPING_TYPE).WithMany(p => p.DG_CARGO).HasConstraintName("fc_cstr_197");

            entity.HasOne(d => d.SILL_TYPE).WithMany(p => p.DG_CARGO).HasConstraintName("fc_cstr_198");

            entity.HasOne(d => d.TANK_SPEC).WithMany(p => p.DG_CARGO).HasConstraintName("fc_cstr_199");

            entity.HasOne(d => d.TANK_SPEC_INIT).WithMany(p => p.DG_CARGO).HasConstraintName("fc_cstr_200");

            entity.HasOne(d => d.ROLLING_STOCK).WithOne(p => p.DG_CARGO)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_190");
        });

        modelBuilder.Entity<DG_MOVEMENT_AUTHORITY_L>(entity =>
        {
            entity.Property(e => e.DG_MOVEMENT_AUTHORITY_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<DG_RELEASE_LOCATION_L>(entity =>
        {
            entity.Property(e => e.DG_RELEASE_LOCATION_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<DIRECTION_L>(entity =>
        {
            entity.Property(e => e.DIRECTION_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<DISCOVERED_BY_L>(entity =>
        {
            entity.Property(e => e.DISCOVERED_BY_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<DITCHLIGHT_L>(entity =>
        {
            entity.Property(e => e.DITCHLIGHT_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<DI_ACTION_AGENT>(entity =>
        {
            entity.HasOne(d => d.ACTION_TYPE).WithMany(p => p.DI_ACTION_AGENT).HasConstraintName("fc_cstr_228");

            entity.HasOne(d => d.DI).WithMany(p => p.DI_ACTION_AGENT).HasConstraintName("fc_cstr_227");
        });

        modelBuilder.Entity<DI_DEFENCE_ANALYSIS>(entity =>
        {
            entity.HasOne(d => d.DI).WithMany(p => p.DI_DEFENCE_ANALYSIS).HasConstraintName("fc_cstr_233");

            entity.HasOne(d => d.DEFENCE_ANALYSIS_L).WithMany(p => p.DI_DEFENCE_ANALYSIS)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_234");
        });

        modelBuilder.Entity<DI_DEFICIENCY_IDENT>(entity =>
        {
            entity.Property(e => e.DI_ID).ValueGeneratedNever();

            entity.HasOne(d => d.DI_TRACKING_STATUS).WithMany(p => p.DI_DEFICIENCY_IDENT).HasConstraintName("fc_cstr_238");

            entity.HasOne(d => d.SUBMITTED_BY).WithMany(p => p.DI_DEFICIENCY_IDENT).HasConstraintName("fc_cstr_236");

            entity.HasOne(d => d.ACM_UNSAFE_COND).WithMany(p => p.DI_DEFICIENCY_IDENT)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fc_cstr_237");
        });

        modelBuilder.Entity<DI_DRAFT_COMMUNICATION>(entity =>
        {
            entity.Property(e => e.DI_ID).ValueGeneratedNever();

            entity.HasOne(d => d.DI).WithOne(p => p.DI_DRAFT_COMMUNICATION).HasConstraintName("fc_cstr_241");
        });

        modelBuilder.Entity<DI_REFERENCE>(entity =>
        {
            entity.HasOne(d => d.DI).WithMany(p => p.DI_REFERENCE).HasConstraintName("fc_cstr_245");
        });

        modelBuilder.Entity<DI_RISK_ASSESS>(entity =>
        {
            entity.HasOne(d => d.EXTENT_UC).WithMany(p => p.DI_RISK_ASSESS).HasConstraintName("fc_cstr_253");

            entity.HasOne(d => d.PROBABILITY).WithMany(p => p.DI_RISK_ASSESS).HasConstraintName("fc_cstr_250");

            entity.HasOne(d => d.PUBLIC_INTEREST).WithMany(p => p.DI_RISK_ASSESS).HasConstraintName("fc_cstr_251");

            entity.HasOne(d => d.RECOGNITION_UC).WithMany(p => p.DI_RISK_ASSESS).HasConstraintName("fc_cstr_252");

            entity.HasOne(d => d.REMEDIAL_ACTION).WithMany(p => p.DI_RISK_ASSESS).HasConstraintName("fc_cstr_254");

            entity.HasOne(d => d.SEVERITY).WithMany(p => p.DI_RISK_ASSESS).HasConstraintName("fc_cstr_249");

            entity.HasOne(d => d.ACM_UNSAFE_COND).WithMany(p => p.DI_RISK_ASSESS)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_255");

            entity.HasOne(d => d.RISK_LEVEL_L).WithMany(p => p.DI_RISK_ASSESS).HasConstraintName("fc_cstr_256");
        });

        modelBuilder.Entity<DI_RISK_CONTROL>(entity =>
        {
            entity.HasOne(d => d.DI).WithMany(p => p.DI_RISK_CONTROL).HasConstraintName("fc_cstr_261");

            entity.HasOne(d => d.RISK_CONTROL_L).WithMany(p => p.DI_RISK_CONTROL)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_262");
        });

        modelBuilder.Entity<DI_SC>(entity =>
        {
            entity.HasOne(d => d.DI).WithMany(p => p.DI_SC)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_264");

            entity.HasOne(d => d.SC_ACCEPT_SD).WithMany(p => p.DI_SC).HasConstraintName("fc_cstr_266");

            entity.HasOne(d => d.SC_TYPE).WithMany(p => p.DI_SC).HasConstraintName("fc_cstr_265");
        });

        modelBuilder.Entity<DI_SC_ASSESSMENT>(entity =>
        {
            entity.HasOne(d => d.ASSESSMENT).WithMany(p => p.DI_SC_ASSESSMENT).HasConstraintName("fc_cstr_270");

            entity.HasOne(d => d.RECOMMEND_STATUS).WithMany(p => p.DI_SC_ASSESSMENT).HasConstraintName("fc_cstr_272");

            entity.HasOne(d => d.DI_SC).WithMany(p => p.DI_SC_ASSESSMENT).HasConstraintName("fc_cstr_271");
        });

        modelBuilder.Entity<DI_SC_ASSESSMENT_TEXT>(entity =>
        {
            entity.HasOne(d => d.DI_SC_ASSESSMENT).WithOne(p => p.DI_SC_ASSESSMENT_TEXT).HasConstraintName("fc_cstr_276");
        });

        modelBuilder.Entity<DI_SC_ISSUED>(entity =>
        {
            entity.HasOne(d => d.DI_SC).WithOne(p => p.DI_SC_ISSUED).HasConstraintName("fc_cstr_281");
        });

        modelBuilder.Entity<DI_SC_RESPONSE_RECEIVED>(entity =>
        {
            entity.HasOne(d => d.DI_SC).WithOne(p => p.DI_SC_RESPONSE_RECEIVED).HasConstraintName("fc_cstr_285");
        });

        modelBuilder.Entity<DI_SC_TRACKING>(entity =>
        {
            entity.HasOne(d => d.SC_TRACKING).WithMany(p => p.DI_SC_TRACKING)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_289");

            entity.HasOne(d => d.DI_SC).WithMany(p => p.DI_SC_TRACKING).HasConstraintName("fc_cstr_290");
        });

        modelBuilder.Entity<DI_SC_TYPE_L>(entity =>
        {
            entity.Property(e => e.SC_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<DI_SUPPORTING_INFO>(entity =>
        {
            entity.Property(e => e.DI_ID).ValueGeneratedNever();

            entity.HasOne(d => d.DI).WithOne(p => p.DI_SUPPORTING_INFO).HasConstraintName("fc_cstr_297");
        });

        modelBuilder.Entity<DI_TRACKING_L>(entity =>
        {
            entity.Property(e => e.DI_TRACKING_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<DI_TRACKING_TRANS>(entity =>
        {
            entity.HasOne(d => d.DI).WithMany(p => p.DI_TRACKING_TRANS).HasConstraintName("fc_cstr_303");

            entity.HasOne(d => d.DI_TRACKING).WithMany(p => p.DI_TRACKING_TRANS)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_304");
        });

        modelBuilder.Entity<DRAFT_GEAR_TYPE_L>(entity =>
        {
            entity.Property(e => e.DRAFT_GEAR_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<DRAFT_LOCATION_L>(entity =>
        {
            entity.Property(e => e.DRAFT_LOCATION_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<DRIVER_ACTION_L>(entity =>
        {
            entity.Property(e => e.DRIVER_ACTION_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<DRIVER_VISIBILITY_TYPE_L>(entity =>
        {
            entity.Property(e => e.DRIVER_VISIBILITY_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<DUTY_CALL_L>(entity =>
        {
            entity.Property(e => e.DUTY_CALL_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<EASE_OF_EGRESS_L>(entity =>
        {
            entity.Property(e => e.EASE_OF_EGRESS_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<EGRESS_DIFFICULT_L>(entity =>
        {
            entity.Property(e => e.EGRESS_DIFFICULT_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<EGRESS_ROUTE_TYPE_L>(entity =>
        {
            entity.Property(e => e.EGRESS_ROUTE_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<EMERGENCY_EQUIPMENT>(entity =>
        {
            entity.HasOne(d => d.EMERGENCY_EQUIPMENTNavigation).WithMany(p => p.EMERGENCY_EQUIPMENT).HasConstraintName("fc_cstr_340");

            entity.HasOne(d => d.ROLLING_STOCK).WithMany(p => p.EMERGENCY_EQUIPMENT)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_341");
        });

        modelBuilder.Entity<EMERGENCY_EQUIPMENT_L>(entity =>
        {
            entity.Property(e => e.EMERGENCY_EQUIPMENT_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<ENTRY_POINT_L>(entity =>
        {
            entity.Property(e => e.ENTRY_POINT_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<ENVIRO_CONDITION>(entity =>
        {
            entity.Property(e => e.OCC_ID).ValueGeneratedNever();

            entity.HasOne(d => d.ADJACENT_LAND_TYPE).WithMany(p => p.ENVIRO_CONDITION).HasConstraintName("fc_cstr_358");

            entity.HasOne(d => d.GROUND_CONDITION_TYPE).WithMany(p => p.ENVIRO_CONDITION).HasConstraintName("fc_cstr_357");

            entity.HasOne(d => d.LIGHT_CONDITION).WithMany(p => p.ENVIRO_CONDITION).HasConstraintName("fc_cstr_360");

            entity.HasOne(d => d.OCC).WithOne(p => p.ENVIRO_CONDITION)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_359");

            entity.HasOne(d => d.PRECIPITATION_INTENSITY).WithMany(p => p.ENVIRO_CONDITION).HasConstraintName("fc_cstr_361");

            entity.HasOne(d => d.PRECIPITATION_TYPE).WithMany(p => p.ENVIRO_CONDITION).HasConstraintName("fc_cstr_362");

            entity.HasOne(d => d.SKY_CONDITION).WithMany(p => p.ENVIRO_CONDITION).HasConstraintName("fc_cstr_363");

            entity.HasOne(d => d.TOPOGRAPHY).WithMany(p => p.ENVIRO_CONDITION).HasConstraintName("fc_cstr_364");

            entity.HasOne(d => d.TRAIN_VISIBILITY_TYPE).WithMany(p => p.ENVIRO_CONDITION).HasConstraintName("fc_cstr_365");

            entity.HasOne(d => d.WEATHER_SOURCE).WithMany(p => p.ENVIRO_CONDITION).HasConstraintName("fc_cstr_366");

            entity.HasOne(d => d.WIND).WithMany(p => p.ENVIRO_CONDITION).HasConstraintName("fc_cstr_367");
        });

        modelBuilder.Entity<EQUIPMENT>(entity =>
        {
            entity.HasOne(d => d.AXLE_JOURNAL_SIZE).WithMany(p => p.EQUIPMENT).HasConstraintName("fc_cstr_376");

            entity.HasOne(d => d.AXLE_LOCATION).WithMany(p => p.EQUIPMENTAXLE_LOCATION).HasConstraintName("fc_cstr_377");

            entity.HasOne(d => d.BRAKE_BEAM_TYPE).WithMany(p => p.EQUIPMENT).HasConstraintName("fc_cstr_371");

            entity.HasOne(d => d.BRAKE_LOCATION).WithMany(p => p.EQUIPMENTBRAKE_LOCATION).HasConstraintName("fc_cstr_381");

            entity.HasOne(d => d.BRAKE_STATION_LAST_TEST).WithMany(p => p.EQUIPMENTBRAKE_STATION_LAST_TEST).HasConstraintName("fc_cstr_380");

            entity.HasOne(d => d.BRAKE_TEST_TYPE).WithMany(p => p.EQUIPMENT).HasConstraintName("fc_cstr_382");

            entity.HasOne(d => d.CAR_ORIGIN).WithMany(p => p.EQUIPMENTCAR_ORIGIN).HasConstraintName("fc_cstr_379");

            entity.HasOne(d => d.COUPLER_TYPE).WithMany(p => p.EQUIPMENT).HasConstraintName("fc_cstr_383");

            entity.HasOne(d => d.DRAFT_GEAR_TYPE).WithMany(p => p.EQUIPMENT).HasConstraintName("fc_cstr_384");

            entity.HasOne(d => d.DRAFT_LOCATION).WithMany(p => p.EQUIPMENT).HasConstraintName("fc_cstr_385");

            entity.HasOne(d => d.HANDBRAKE_TYPE).WithMany(p => p.EQUIPMENT).HasConstraintName("fc_cstr_386");

            entity.HasOne(d => d.SILL_TYPE).WithMany(p => p.EQUIPMENT).HasConstraintName("fc_cstr_387");

            entity.HasOne(d => d.STATION_LAST_CERT_CAR).WithMany(p => p.EQUIPMENT).HasConstraintName("fc_cstr_388");

            entity.HasOne(d => d.TRUCK_LOCATION).WithMany(p => p.EQUIPMENTTRUCK_LOCATION).HasConstraintName("fc_cstr_375");

            entity.HasOne(d => d.WHEEL_CLASS).WithMany(p => p.EQUIPMENT).HasConstraintName("fc_cstr_389");

            entity.HasOne(d => d.WHEEL_DIAMETER).WithMany(p => p.EQUIPMENT).HasConstraintName("fc_cstr_372");

            entity.HasOne(d => d.WHEEL_LOCATION).WithMany(p => p.EQUIPMENTWHEEL_LOCATION).HasConstraintName("fc_cstr_378");

            entity.HasOne(d => d.WHEEL_TYPE).WithMany(p => p.EQUIPMENT).HasConstraintName("fc_cstr_373");

            entity.HasOne(d => d.ROLLING_STOCK).WithOne(p => p.EQUIPMENT)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_374");
        });

        modelBuilder.Entity<ERROR_PERFORMANCE_XRF>(entity =>
        {
            entity.HasOne(d => d.ERROR_TYPE).WithMany(p => p.ERROR_PERFORMANCE_XRF)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_397");

            entity.HasOne(d => d.PERFORMANCE_LEVEL).WithMany(p => p.ERROR_PERFORMANCE_XRF)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_396");
        });

        modelBuilder.Entity<ERROR_TYPE_L>(entity =>
        {
            entity.Property(e => e.ERROR_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<EVACUATION_AGENCY>(entity =>
        {
            entity.HasOne(d => d.AGENCY_INVOLVED).WithMany(p => p.EVACUATION_AGENCY)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_401");

            entity.HasOne(d => d.OCC).WithMany(p => p.EVACUATION_AGENCY)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_400");
        });

        modelBuilder.Entity<EVAC_AGENCY_L>(entity =>
        {
            entity.Property(e => e.EVAC_AGENCY_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<EXTENT_UC_L>(entity =>
        {
            entity.Property(e => e.EXTENT_UC_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<FAILURE_CLASS_L>(entity =>
        {
            entity.Property(e => e.FAILURE_CLASS_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<FAILURE_CLASS_MODE_XRF>(entity =>
        {
            entity.HasOne(d => d.FAILURE_CLASS).WithMany(p => p.FAILURE_CLASS_MODE_XRF)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_415");

            entity.HasOne(d => d.FAILURE_MODE).WithMany(p => p.FAILURE_CLASS_MODE_XRF)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_414");
        });

        modelBuilder.Entity<FAILURE_MODE_L>(entity =>
        {
            entity.Property(e => e.FAILURE_MODE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<FENCE_CONDITION_L>(entity =>
        {
            entity.Property(e => e.FENCE_CONDITION_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<FROG_TYPE_L>(entity =>
        {
            entity.Property(e => e.FROG_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<FUEL_LOST_TYPE_L>(entity =>
        {
            entity.Property(e => e.FUEL_LOST_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<GENDER_L>(entity =>
        {
            entity.Property(e => e.GENDER_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<GROUND_CONDITION_TYPE_L>(entity =>
        {
            entity.Property(e => e.GROUND_CONDITION_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<HANDBRAKE_TYPE_L>(entity =>
        {
            entity.Property(e => e.HANDBRAKE_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<HEADLIGHT_L>(entity =>
        {
            entity.Property(e => e.HEADLIGHT_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<HWY_SIGN_TYPE_L>(entity =>
        {
            entity.Property(e => e.HWY_SIGN_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<INDIVIDUAL_ROLE_L>(entity =>
        {
            entity.Property(e => e.INDIVIDUAL_ROLE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<INTENTIONALITY_ERROR_XRF>(entity =>
        {
            entity.HasOne(d => d.ERROR_TYPE).WithMany(p => p.INTENTIONALITY_ERROR_XRF)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_454");

            entity.HasOne(d => d.INTENTIONALITY).WithMany(p => p.INTENTIONALITY_ERROR_XRF)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_455");
        });

        modelBuilder.Entity<INTENTIONALITY_L>(entity =>
        {
            entity.Property(e => e.INTENT_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<INVESTIGATION_TEAM>(entity =>
        {
            entity.Property(e => e.OCC_ID).ValueGeneratedNever();

            entity.HasOne(d => d.AGENCY_NOTIFIED).WithMany(p => p.INVESTIGATION_TEAM).HasConstraintName("fc_cstr_458");

            entity.HasOne(d => d.OCC).WithOne(p => p.INVESTIGATION_TEAM)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_463");

            entity.HasOne(d => d.OTHER_REPORTS_RECEIVED).WithMany(p => p.INVESTIGATION_TEAM).HasConstraintName("fc_cstr_459");

            entity.HasOne(d => d.REGION).WithMany(p => p.INVESTIGATION_TEAM)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_462");

            entity.HasOne(d => d.REPORTED_BY).WithMany(p => p.INVESTIGATION_TEAM).HasConstraintName("fc_cstr_460");

            entity.HasOne(d => d.REPORTING_CO).WithMany(p => p.INVESTIGATION_TEAM).HasConstraintName("fc_cstr_461");
        });

        modelBuilder.Entity<INVEST_TEAM_OTHER_RPT>(entity =>
        {
            entity.HasOne(d => d.OCC).WithMany(p => p.INVEST_TEAM_OTHER_RPT)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_477");
        });

        modelBuilder.Entity<JOURNAL_SIZE_L>(entity =>
        {
            entity.Property(e => e.JOURNAL_SIZE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<LAB_NAME_L>(entity =>
        {
            entity.Property(e => e.LAB_NAME_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<LANGUAGE_L>(entity =>
        {
            entity.Property(e => e.LANGUAGE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<LIGHT_CONDITION_L>(entity =>
        {
            entity.Property(e => e.LIGHT_CONDITION_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<LOCATION_L>(entity =>
        {
            entity.Property(e => e.LOCATION_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<MAIN_TRACK_AUTHORIZATION_L>(entity =>
        {
            entity.Property(e => e.MAIN_TRACK_AUTHORIZATION_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<MEDICAL_CONDITION_L>(entity =>
        {
            entity.Property(e => e.MEDICAL_CONDITION_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<MEDICAL_INDIVIDUAL>(entity =>
        {
            entity.HasOne(d => d.INDIVIDUAL_ROLE).WithMany(p => p.MEDICAL_INDIVIDUAL).HasConstraintName("fc_cstr_509");

            entity.HasOne(d => d.LANGUAGE).WithMany(p => p.MEDICAL_INDIVIDUAL).HasConstraintName("fc_cstr_510");

            entity.HasOne(d => d.MEDICAL_CONDITION).WithMany(p => p.MEDICAL_INDIVIDUAL).HasConstraintName("fc_cstr_511");

            entity.HasOne(d => d.OCC).WithMany(p => p.MEDICAL_INDIVIDUAL)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_512");
        });

        modelBuilder.Entity<METALLURGY_L>(entity =>
        {
            entity.Property(e => e.METALLURGY_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<MODIFIER_L>(entity =>
        {
            entity.Property(e => e.MODIFIER_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<MOTIVE_POWER_CONTROL_L>(entity =>
        {
            entity.Property(e => e.MOTIVE_POWER_CONTROL_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<MOVEMENT_CONTROL_TYPE_L>(entity =>
        {
            entity.Property(e => e.MOVEMENT_CONTROL_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<NON_DG_CARGO_L>(entity =>
        {
            entity.Property(e => e.NON_DG_CARGO_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<OCCURRENCE>(entity =>
        {
            entity.Property(e => e.OCC_ID).ValueGeneratedNever();
            entity.Property(e => e.ENTRY_DT).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.ACC_INC_TYPE).WithMany(p => p.OCCURRENCE).HasConstraintName("fc_cstr_534");

            entity.HasOne(d => d.ACTIVITY_TYPE).WithMany(p => p.OCCURRENCE).HasConstraintName("fc_cstr_540");

            entity.HasOne(d => d.CITY_TOWN).WithMany(p => p.OCCURRENCE).HasConstraintName("fc_cstr_541");

            entity.HasOne(d => d.CLASS).WithMany(p => p.OCCURRENCE)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_542");

            entity.HasOne(d => d.COLLISION_TYPE).WithMany(p => p.OCCURRENCE).HasConstraintName("fc_cstr_543");

            entity.HasOne(d => d.OCC_TYPE).WithMany(p => p.OCCURRENCE)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_544");

            entity.HasOne(d => d.PLACE).WithMany(p => p.OCCURRENCE).HasConstraintName("fc_cstr_536");

            entity.HasOne(d => d.PRIME_RWY_CAUSE_CODE).WithMany(p => p.OCCURRENCE).HasConstraintName("fc_cstr_538");

            entity.HasOne(d => d.PROVINCE).WithMany(p => p.OCCURRENCE).HasConstraintName("fc_cstr_545");

            entity.HasOne(d => d.REGION_OCC).WithMany(p => p.OCCURRENCE).HasConstraintName("fc_cstr_537");

            entity.HasOne(d => d.SUBD_NAME).WithMany(p => p.OCCURRENCE).HasConstraintName("fc_cstr_546");

            entity.HasOne(d => d.SUBD_OWNER).WithMany(p => p.OCCURRENCE).HasConstraintName("fc_cstr_547");

            entity.HasOne(d => d.TIMEZONE).WithMany(p => p.OCCURRENCE).HasConstraintName("fc_cstr_535");
        });

        modelBuilder.Entity<OCC_EVACUATION>(entity =>
        {
            entity.Property(e => e.OCC_ID).ValueGeneratedNever();

            entity.HasOne(d => d.EVAC_INITIATED_BY).WithMany(p => p.OCC_EVACUATIONEVAC_INITIATED_BY).HasConstraintName("fc_cstr_556");

            entity.HasOne(d => d.INITIAL_AGENCY).WithMany(p => p.OCC_EVACUATIONINITIAL_AGENCY).HasConstraintName("fc_cstr_557");

            entity.HasOne(d => d.OCC).WithOne(p => p.OCC_EVACUATION)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_555");
        });

        modelBuilder.Entity<OCC_TYPE_L>(entity =>
        {
            entity.Property(e => e.OCC_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<OFF_TRAIN_INJURIES>(entity =>
        {
            entity.Property(e => e.OCC_ID).ValueGeneratedNever();

            entity.HasOne(d => d.OCC).WithOne(p => p.OFF_TRAIN_INJURIES)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_565");
        });

        modelBuilder.Entity<ON_TRAIN_INJURIES>(entity =>
        {
            entity.HasOne(d => d.TRAIN).WithOne(p => p.ON_TRAIN_INJURIES)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_569");
        });

        modelBuilder.Entity<OTHER_REPORTS_RECEIVED_L>(entity =>
        {
            entity.Property(e => e.OTHER_REPORTS_RECEIVED_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<PART_NAME_L>(entity =>
        {
            entity.Property(e => e.PART_NAME_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<PERFORMANCE_FAILURE_XRF>(entity =>
        {
            entity.HasOne(d => d.FAILURE_CLASS).WithMany(p => p.PERFORMANCE_FAILURE_XRF)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_583");

            entity.HasOne(d => d.PERFORMANCE_LEVEL).WithMany(p => p.PERFORMANCE_FAILURE_XRF)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_582");
        });

        modelBuilder.Entity<PERFORMANCE_LEVEL_L>(entity =>
        {
            entity.Property(e => e.PERFORMANCE_LEVEL_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<PERSON_L>(entity =>
        {
            entity.Property(e => e.PERSON_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<PRECIPITATION_INTENSITY_L>(entity =>
        {
            entity.Property(e => e.PRECIPITATION_INTENSITY_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<PRECIPITATION_TYPE_L>(entity =>
        {
            entity.Property(e => e.PRECIPITATION_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<PROBABILITY_L>(entity =>
        {
            entity.Property(e => e.PROBABILITY_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<PRODUCT_TYPE_L>(entity =>
        {
            entity.Property(e => e.PRODUCT_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<PROPERTY_DAMAGE>(entity =>
        {
            entity.HasOne(d => d.DAMAGE_LEVEL).WithMany(p => p.PROPERTY_DAMAGE).HasConstraintName("fc_cstr_602");

            entity.HasOne(d => d.OCC).WithMany(p => p.PROPERTY_DAMAGE)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_604");

            entity.HasOne(d => d.PROPERTY_TYPE).WithMany(p => p.PROPERTY_DAMAGE).HasConstraintName("fc_cstr_603");
        });

        modelBuilder.Entity<PROPERTY_TYPE_L>(entity =>
        {
            entity.Property(e => e.PROPERTY_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<PROVINCE_L>(entity =>
        {
            entity.Property(e => e.PROVINCE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<PUBLIC_INTEREST_L>(entity =>
        {
            entity.Property(e => e.PUBLIC_INTEREST_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<RAIL>(entity =>
        {
            entity.Property(e => e.OCC_ID).ValueGeneratedNever();

            entity.HasOne(d => d.METALLURGY).WithMany(p => p.RAIL).HasConstraintName("fc_cstr_620");

            entity.HasOne(d => d.OCC).WithOne(p => p.RAIL)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_624");

            entity.HasOne(d => d.RAIL_INSTALLED).WithMany(p => p.RAIL).HasConstraintName("fc_cstr_621");

            entity.HasOne(d => d.RAIL_MANUFACTURER).WithMany(p => p.RAIL).HasConstraintName("fc_cstr_622");

            entity.HasOne(d => d.RAIL_TYPE).WithMany(p => p.RAIL).HasConstraintName("fc_cstr_623");
        });

        modelBuilder.Entity<RAIL_INSTALLED_L>(entity =>
        {
            entity.Property(e => e.RAIL_INSTALLED_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<RAIL_MANUFACTURER_L>(entity =>
        {
            entity.Property(e => e.RAIL_MANUFACTURER_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<RAIL_TYPE_L>(entity =>
        {
            entity.Property(e => e.RAIL_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<RECOGNITION_UC_L>(entity =>
        {
            entity.Property(e => e.RECOGNITION_UC_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<RECOMMEND_STATUS_L>(entity =>
        {
            entity.Property(e => e.RECOMMEND_STATUS_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<REGION_L>(entity =>
        {
            entity.Property(e => e.REGION_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<RELEASE_TYPE_L>(entity =>
        {
            entity.Property(e => e.RELEASE_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<REMEDIAL_ACTION_L>(entity =>
        {
            entity.Property(e => e.REMEDIAL_ACTION_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<REPORTED_BY_L>(entity =>
        {
            entity.Property(e => e.REPORTED_BY_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<REPORTING_CO_L>(entity =>
        {
            entity.Property(e => e.REPORTING_CO_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<RISK_CONTROL_L>(entity =>
        {
            entity.HasOne(d => d.LEVEL).WithMany(p => p.RISK_CONTROL_L)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_670");
        });

        modelBuilder.Entity<RISK_CONTROL_LEVEL_L>(entity =>
        {
            entity.Property(e => e.LEVEL_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<ROAD_CONDITION_L>(entity =>
        {
            entity.Property(e => e.ROAD_CONDITION_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<ROLLING_STOCK>(entity =>
        {
            entity.HasOne(d => d.CAR_LOAD_STATUS).WithMany(p => p.ROLLING_STOCK).HasConstraintName("fc_cstr_683");

            entity.HasOne(d => d.FUEL_LOST_TYPE).WithMany(p => p.ROLLING_STOCK).HasConstraintName("fc_cstr_684");

            entity.HasOne(d => d.RS_TYPE).WithMany(p => p.ROLLING_STOCK).HasConstraintName("fc_cstr_685");

            entity.HasOne(d => d.TRAIN).WithMany(p => p.ROLLING_STOCK)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_686");
        });

        modelBuilder.Entity<RS_EVACUATION>(entity =>
        {
            entity.HasOne(d => d.EASE_OF_EGRESS).WithMany(p => p.RS_EVACUATION).HasConstraintName("fc_cstr_698");

            entity.HasOne(d => d.EGRESS_DIFFICULT).WithMany(p => p.RS_EVACUATION).HasConstraintName("fc_cstr_695");

            entity.HasOne(d => d.EGRESS_ROUTE_TYPE).WithMany(p => p.RS_EVACUATION).HasConstraintName("fc_cstr_696");

            entity.HasOne(d => d.ROLLING_STOCK).WithMany(p => p.RS_EVACUATION)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_697");
        });

        modelBuilder.Entity<RS_TYPE_L>(entity =>
        {
            entity.Property(e => e.RS_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<SAFETY_ISSUE_L>(entity =>
        {
            entity.Property(e => e.SI_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<SAFETY_SIGNIFICANT_EVENT_L>(entity =>
        {
            entity.Property(e => e.SSE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<SBU_TYPE_L>(entity =>
        {
            entity.Property(e => e.SBU_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<SC_ACCEPT_SD_L>(entity =>
        {
            entity.Property(e => e.SC_ACCEPT_SD_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<SC_TRACKING_L>(entity =>
        {
            entity.Property(e => e.SC_TRACKING_ID).ValueGeneratedNever();

            entity.HasOne(d => d.STATUS_TRIGGER).WithMany(p => p.SC_TRACKING_L).HasConstraintName("fc_cstr_721");
        });

        modelBuilder.Entity<SEVERITY_L>(entity =>
        {
            entity.Property(e => e.SEVERITY_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<SHIPPING_TYPE_L>(entity =>
        {
            entity.Property(e => e.SHIPPING_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<SIGNAL>(entity =>
        {
            entity.HasOne(d => d.SIGNAL_APPLICATION).WithMany(p => p.SIGNAL).HasConstraintName("fc_cstr_730");

            entity.HasOne(d => d.SIGNAL_TYPE).WithMany(p => p.SIGNAL).HasConstraintName("fc_cstr_731");

            entity.HasOne(d => d.TRAIN).WithOne(p => p.SIGNAL)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_732");
        });

        modelBuilder.Entity<SIGNAL_APPLICATION_L>(entity =>
        {
            entity.Property(e => e.SIGNAL_APPLICATION_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<SIGNAL_TYPE_L>(entity =>
        {
            entity.Property(e => e.SIGNAL_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<SIGN_CONDITION_L>(entity =>
        {
            entity.Property(e => e.SIGN_CONDITION_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<SILL_TYPE_L>(entity =>
        {
            entity.Property(e => e.SILL_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<SKY_CONDITION_L>(entity =>
        {
            entity.Property(e => e.SKY_CONDITION_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<STATION_L>(entity =>
        {
            entity.Property(e => e.STATION_ID).ValueGeneratedNever();

            entity.HasOne(d => d.PROVINCE).WithMany(p => p.STATION_L).HasConstraintName("fc_cstr_757");
        });

        modelBuilder.Entity<STATION_LAST_CERT_CAR_L>(entity =>
        {
            entity.Property(e => e.STATION_LAST_CERT_CAR_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<STATS_CATEGORY_L>(entity =>
        {
            entity.Property(e => e.STATS_CATEGORY_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<STATUS_L>(entity =>
        {
            entity.Property(e => e.STATUS_TRIGGER_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<STRUCTURE_TYPE_L>(entity =>
        {
            entity.Property(e => e.STRUCTURE_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<SUBD_NAME_L>(entity =>
        {
            entity.Property(e => e.SUBD_NAME_ID).ValueGeneratedNever();

            entity.HasOne(d => d.SUBD_OWNER).WithMany(p => p.SUBD_NAME_L)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_776");
        });

        modelBuilder.Entity<SUBD_OWNER_L>(entity =>
        {
            entity.Property(e => e.SUBD_OWNER_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<SUBGRADE_TYPE_L>(entity =>
        {
            entity.Property(e => e.SUBGRADE_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<SWITCH_DIR_L>(entity =>
        {
            entity.Property(e => e.SWITCH_DIR_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<SWITCH_POSITION_L>(entity =>
        {
            entity.Property(e => e.SWITCH_POSITION_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<TANK_SPEC_INIT_L>(entity =>
        {
            entity.Property(e => e.TANK_SPEC_INIT_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<TANK_SPEC_L>(entity =>
        {
            entity.Property(e => e.TANK_SPEC_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<TIBS_L>(entity =>
        {
            entity.Property(e => e.TIBS_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<TIE_MATERIAL_TYPE_L>(entity =>
        {
            entity.Property(e => e.TIE_MATERIAL_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<TIE_PLATE>(entity =>
        {
            entity.Property(e => e.OCC_ID).ValueGeneratedNever();

            entity.HasOne(d => d.FROG_TYPE).WithMany(p => p.TIE_PLATE).HasConstraintName("fc_cstr_827");

            entity.HasOne(d => d.OCC).WithOne(p => p.TIE_PLATE)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_835");

            entity.HasOne(d => d.SWITCH_DIR).WithMany(p => p.TIE_PLATE).HasConstraintName("fc_cstr_828");

            entity.HasOne(d => d.SWITCH_POSITION).WithMany(p => p.TIE_PLATE).HasConstraintName("fc_cstr_829");

            entity.HasOne(d => d.TIE_MATERIAL_TYPE).WithMany(p => p.TIE_PLATE).HasConstraintName("fc_cstr_830");

            entity.HasOne(d => d.TIE_PLATE_TYPE).WithMany(p => p.TIE_PLATE).HasConstraintName("fc_cstr_831");

            entity.HasOne(d => d.TRACK_FASTENER_TYPE).WithMany(p => p.TIE_PLATE).HasConstraintName("fc_cstr_832");

            entity.HasOne(d => d.TURNOUT_DIR).WithMany(p => p.TIE_PLATE).HasConstraintName("fc_cstr_833");

            entity.HasOne(d => d.TURNOUT_SWITCH_TYPE).WithMany(p => p.TIE_PLATE).HasConstraintName("fc_cstr_834");
        });

        modelBuilder.Entity<TIE_PLATE_TYPE_L>(entity =>
        {
            entity.Property(e => e.TIE_PLATE_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<TIMEZONE_L>(entity =>
        {
            entity.Property(e => e.TIMEZONE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<TOPOGRAPHY_L>(entity =>
        {
            entity.Property(e => e.TOPOGRAPHY_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<TOTAL_INJURIES>(entity =>
        {
            entity.Property(e => e.OCC_ID).ValueGeneratedNever();

            entity.HasOne(d => d.OCC).WithOne(p => p.TOTAL_INJURIES)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_854");
        });

        modelBuilder.Entity<TRACK>(entity =>
        {
            entity.Property(e => e.OCC_ID).ValueGeneratedNever();

            entity.HasOne(d => d.OCC).WithOne(p => p.TRACK)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_863");

            entity.HasOne(d => d.TRACK_OWNER).WithMany(p => p.TRACK).HasConstraintName("fc_cstr_858");

            entity.HasOne(d => d.TRACK_TYPE).WithMany(p => p.TRACK).HasConstraintName("fc_cstr_859");

            entity.HasOne(d => d.YARD_NAME).WithMany(p => p.TRACK).HasConstraintName("fc_cstr_860");

            entity.HasOne(d => d.YARD_OWNER).WithMany(p => p.TRACK).HasConstraintName("fc_cstr_861");

            entity.HasOne(d => d.YARD_TYPE).WithMany(p => p.TRACK).HasConstraintName("fc_cstr_862");
        });

        modelBuilder.Entity<TRACK_FASTENER_TYPE_L>(entity =>
        {
            entity.Property(e => e.TRACK_FASTENER_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<TRACK_GEOMETRY>(entity =>
        {
            entity.Property(e => e.OCC_ID).ValueGeneratedNever();

            entity.HasOne(d => d.BALLAST_TYPE).WithMany(p => p.TRACK_GEOMETRY).HasConstraintName("fc_cstr_871");

            entity.HasOne(d => d.CURVATURE_DIR).WithMany(p => p.TRACK_GEOMETRY).HasConstraintName("fc_cstr_872");

            entity.HasOne(d => d.CURVATURE).WithMany(p => p.TRACK_GEOMETRY).HasConstraintName("fc_cstr_873");

            entity.HasOne(d => d.OCC).WithOne(p => p.TRACK_GEOMETRY)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_877");

            entity.HasOne(d => d.STRUCTURE_TYPE).WithMany(p => p.TRACK_GEOMETRY).HasConstraintName("fc_cstr_874");

            entity.HasOne(d => d.SUBGRADE_TYPE).WithMany(p => p.TRACK_GEOMETRY).HasConstraintName("fc_cstr_875");

            entity.HasOne(d => d.TRACK_GRADIENT).WithMany(p => p.TRACK_GEOMETRY).HasConstraintName("fc_cstr_876");
        });

        modelBuilder.Entity<TRACK_GRADIENT_L>(entity =>
        {
            entity.Property(e => e.TRACK_GRADIENT_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<TRACK_INSPECT>(entity =>
        {
            entity.HasOne(d => d.OCC).WithMany(p => p.TRACK_INSPECT)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_887");

            entity.HasOne(d => d.TRACK_INSPECT_TYPE).WithMany(p => p.TRACK_INSPECT).HasConstraintName("fc_cstr_886");
        });

        modelBuilder.Entity<TRACK_INSPECT_TYPE_L>(entity =>
        {
            entity.Property(e => e.TRACK_INSPECT_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<TRACK_OWNER_L>(entity =>
        {
            entity.Property(e => e.TRACK_OWNER_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<TRACK_TYPE_L>(entity =>
        {
            entity.Property(e => e.TRACK_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<TRAIN>(entity =>
        {
            entity.HasOne(d => d.DITCHLIGHT).WithMany(p => p.TRAIN).HasConstraintName("fc_cstr_905");

            entity.HasOne(d => d.HEADLIGHT).WithMany(p => p.TRAIN).HasConstraintName("fc_cstr_907");

            entity.HasOne(d => d.OCC).WithMany(p => p.TRAIN)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_912");

            entity.HasOne(d => d.SBU_TYPE).WithMany(p => p.TRAIN).HasConstraintName("fc_cstr_908");

            entity.HasOne(d => d.TIBS).WithMany(p => p.TRAIN).HasConstraintName("fc_cstr_909");

            entity.HasOne(d => d.TIMETABLE_DIR).WithMany(p => p.TRAIN).HasConstraintName("fc_cstr_913");

            entity.HasOne(d => d.TRAIN_DESTINATION).WithMany(p => p.TRAINTRAIN_DESTINATION).HasConstraintName("fc_cstr_906");

            entity.HasOne(d => d.TRAIN_OPERATOR).WithMany(p => p.TRAIN).HasConstraintName("fc_cstr_910");

            entity.HasOne(d => d.TRAIN_ORIGIN).WithMany(p => p.TRAINTRAIN_ORIGIN).HasConstraintName("fc_cstr_914");

            entity.HasOne(d => d.TRAIN_TYPE).WithMany(p => p.TRAIN).HasConstraintName("fc_cstr_911");
        });

        modelBuilder.Entity<TRAIN_CONTROL_L>(entity =>
        {
            entity.Property(e => e.TRAIN_CONTROL_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<TRAIN_CREW>(entity =>
        {
            entity.HasOne(d => d.CREW_TYPE).WithMany(p => p.TRAIN_CREW).HasConstraintName("fc_cstr_924");

            entity.HasOne(d => d.DUTY_CALL).WithMany(p => p.TRAIN_CREW).HasConstraintName("fc_cstr_925");

            entity.HasOne(d => d.TRAIN).WithMany(p => p.TRAIN_CREW)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_926");
        });

        modelBuilder.Entity<TRAIN_OPERATION>(entity =>
        {
            entity.HasOne(d => d.CREW_DESTINATION).WithMany(p => p.TRAIN_OPERATIONCREW_DESTINATION).HasConstraintName("fc_cstr_936");

            entity.HasOne(d => d.CREW_ORIGIN).WithMany(p => p.TRAIN_OPERATIONCREW_ORIGIN).HasConstraintName("fc_cstr_935");

            entity.HasOne(d => d.MAIN_TRACK_AUTHORIZATION).WithMany(p => p.TRAIN_OPERATION).HasConstraintName("fc_cstr_931");

            entity.HasOne(d => d.MOTIVE_POWER_CONTROL).WithMany(p => p.TRAIN_OPERATION).HasConstraintName("fc_cstr_937");

            entity.HasOne(d => d.MOVEMENT_CONTROL_TYPE).WithMany(p => p.TRAIN_OPERATION).HasConstraintName("fc_cstr_932");

            entity.HasOne(d => d.TRAIN_CONTROL).WithMany(p => p.TRAIN_OPERATION).HasConstraintName("fc_cstr_933");

            entity.HasOne(d => d.TRAIN).WithOne(p => p.TRAIN_OPERATION)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_934");
        });

        modelBuilder.Entity<TRAIN_OPERATOR_L>(entity =>
        {
            entity.Property(e => e.TRAIN_OPERATOR_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<TRAIN_TYPE_L>(entity =>
        {
            entity.Property(e => e.TRAIN_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<TRAIN_VISIBILITY_TYPE_L>(entity =>
        {
            entity.Property(e => e.TRAIN_VISIBILITY_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<TRESPASSER>(entity =>
        {
            entity.Property(e => e.OCC_ID).ValueGeneratedNever();

            entity.HasOne(d => d.ENTRY_POINT).WithMany(p => p.TRESPASSER).HasConstraintName("fc_cstr_953");

            entity.HasOne(d => d.FENCE_CONDITION).WithMany(p => p.TRESPASSER).HasConstraintName("fc_cstr_954");

            entity.HasOne(d => d.OCC).WithOne(p => p.TRESPASSER)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_957");

            entity.HasOne(d => d.SIGN_CONDITION).WithMany(p => p.TRESPASSER).HasConstraintName("fc_cstr_955");

            entity.HasOne(d => d.VEHICLE_TYPE).WithMany(p => p.TRESPASSER).HasConstraintName("fc_cstr_956");
        });

        modelBuilder.Entity<TRESPASSER_LIST>(entity =>
        {
            entity.HasOne(d => d.OCC).WithMany(p => p.TRESPASSER_LIST)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_962");

            entity.HasOne(d => d.TRESPASSER_GENDER).WithMany(p => p.TRESPASSER_LIST).HasConstraintName("fc_cstr_963");
        });

        modelBuilder.Entity<TURNOUT_DIR_L>(entity =>
        {
            entity.Property(e => e.TURNOUT_DIR_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<TURNOUT_SWITCH_TYPE_L>(entity =>
        {
            entity.Property(e => e.TURNOUT_SWITCH_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<UNSAFE_ACTS_L>(entity =>
        {
            entity.Property(e => e.UA_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<UNSAFE_CONDITIONS_L>(entity =>
        {
            entity.Property(e => e.UC_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<VEHICLE_TYPE_L>(entity =>
        {
            entity.Property(e => e.VEHICLE_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<WAYSIDE_EQUIPMENT>(entity =>
        {
            entity.HasOne(d => d.WAYSIDE_INSTALL_TYPE).WithMany(p => p.WAYSIDE_EQUIPMENT).HasConstraintName("fc_cstr_986");

            entity.HasOne(d => d.TRAIN).WithMany(p => p.WAYSIDE_EQUIPMENT)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fc_cstr_987");
        });

        modelBuilder.Entity<WAYSIDE_INSTALL_TYPE_L>(entity =>
        {
            entity.Property(e => e.WAYSIDE_INSTALL_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<WEATHER_SOURCE_L>(entity =>
        {
            entity.Property(e => e.WEATHER_SOURCE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<WHEEL_CLASS_L>(entity =>
        {
            entity.Property(e => e.WHEEL_CLASS_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<WHEEL_DIAMETER_L>(entity =>
        {
            entity.Property(e => e.WHEEL_DIAMETER_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<WHEEL_TYPE_L>(entity =>
        {
            entity.Property(e => e.WHEEL_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<WIND_L>(entity =>
        {
            entity.Property(e => e.WIND_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<XING_IMPACT_TYPE_L>(entity =>
        {
            entity.Property(e => e.XING_IMPACT_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<XING_LOCATION_L>(entity =>
        {
            entity.Property(e => e.XING_LOCATION_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<XING_ROAD_APPROACH_L>(entity =>
        {
            entity.Property(e => e.XING_ROAD_APPROACH_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<XING_SIGHTLINE_L>(entity =>
        {
            entity.Property(e => e.XING_SIGHTLINE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<XING_TYPE_L>(entity =>
        {
            entity.Property(e => e.XING_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<YARD_NAME_L>(entity =>
        {
            entity.Property(e => e.YARD_NAME_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<YARD_OWNER_L>(entity =>
        {
            entity.Property(e => e.YARD_OWNER_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<YARD_TYPE_L>(entity =>
        {
            entity.Property(e => e.YARD_TYPE_ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<vw_RODS_ADV_Query_v2>(entity =>
        {
            entity.ToView("vw_RODS_ADV_Query_v2");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
