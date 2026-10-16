using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public class EquipmentVm
    {
        #region properties

        public int OCC_ID { get; set; }

        public int TRAIN_SEQ { get; set; }

        public int RS_INITIAL_SEQ { get; set; }

        public string OCC_NO { get; set; } = null!;

        public string RS_INITIAL_NO { get; set; } = null!;

        public int? CAR_ORIGIN_ID { get; set; }

        public int? STATION_LAST_CERT_CAR_ID { get; set; }

        public int? SILL_TYPE_ID { get; set; }

        public int? BRAKE_STATION_LAST_TEST_ID { get; set; }

        public int? BRAKE_TEST_TYPE_ID { get; set; }

        public int? BRAKE_BEAM_TYPE_ID { get; set; }

        public int? HANDBRAKE_TYPE_ID { get; set; }

        public int? BRAKE_LOCATION_ID { get; set; }

        public int? DRAFT_GEAR_TYPE_ID { get; set; }

        public int? COUPLER_TYPE_ID { get; set; }

        public int? DRAFT_LOCATION_ID { get; set; }

        public int? TRUCK_HUNTING_IND { get; set; }

        public int? TRUCK_LOCATION_ID { get; set; }

        public int? AXLE_JOURNAL_SIZE_ID { get; set; }

        public DateTime? AXLE_LUBE_DT { get; set; }

        public int? AXLE_LOCATION_ID { get; set; }

        public int? WHEEL_TYPE_ID { get; set; }

        public int? WHEEL_DIAMETER_ID { get; set; }

        public int? WHEEL_CLASS_ID { get; set; }

        public int? WHEEL_LOCATION_ID { get; set; }

        public string? LAST_UPDATE_USER { get; set; }

        public DateTime? LAST_UPDATE_DT { get; set; }

        #endregion
        public EquipmentVm()
        {

        }


        public EquipmentVm(EQUIPMENT? db)
        {
            if (db == null) return;

            OCC_ID = db.OCC_ID;
            TRAIN_SEQ = db.TRAIN_SEQ;
            RS_INITIAL_SEQ = db.RS_INITIAL_SEQ;
            OCC_NO = db.OCC_NO;
            RS_INITIAL_NO = db.RS_INITIAL_NO;
            CAR_ORIGIN_ID = db.CAR_ORIGIN_ID;
            STATION_LAST_CERT_CAR_ID = db.STATION_LAST_CERT_CAR_ID;
            SILL_TYPE_ID = db.SILL_TYPE_ID;
            BRAKE_STATION_LAST_TEST_ID = db.BRAKE_STATION_LAST_TEST_ID;
            BRAKE_TEST_TYPE_ID = db.BRAKE_TEST_TYPE_ID;
            BRAKE_BEAM_TYPE_ID = db.BRAKE_BEAM_TYPE_ID;
            HANDBRAKE_TYPE_ID = db.HANDBRAKE_TYPE_ID;
            BRAKE_LOCATION_ID = db.BRAKE_LOCATION_ID;
            DRAFT_GEAR_TYPE_ID = db.DRAFT_GEAR_TYPE_ID;
            COUPLER_TYPE_ID = db.COUPLER_TYPE_ID;
            DRAFT_LOCATION_ID = db.DRAFT_LOCATION_ID;
            TRUCK_HUNTING_IND = db.TRUCK_HUNTING_IND;
            TRUCK_LOCATION_ID = db.TRUCK_LOCATION_ID;
            AXLE_JOURNAL_SIZE_ID = db.AXLE_JOURNAL_SIZE_ID;
            AXLE_LUBE_DT = db.AXLE_LUBE_DT;
            AXLE_LOCATION_ID = db.AXLE_LOCATION_ID;
            WHEEL_TYPE_ID = db.WHEEL_TYPE_ID;
            WHEEL_DIAMETER_ID = db.WHEEL_DIAMETER_ID;
            WHEEL_CLASS_ID = db.WHEEL_CLASS_ID;
            WHEEL_LOCATION_ID = db.WHEEL_LOCATION_ID;
            LAST_UPDATE_USER = db.LAST_UPDATE_USER;
            LAST_UPDATE_DT = db.LAST_UPDATE_DT;

        }

        public EQUIPMENT ToEntity(EQUIPMENT? db = null)
        {
            db = db ?? new EQUIPMENT();

            db.OCC_ID = OCC_ID;
            db.TRAIN_SEQ = TRAIN_SEQ;
            db.RS_INITIAL_SEQ = RS_INITIAL_SEQ;
            db.OCC_NO = OCC_NO;
            db.RS_INITIAL_NO = RS_INITIAL_NO;
            db.CAR_ORIGIN_ID = CAR_ORIGIN_ID;
            db.STATION_LAST_CERT_CAR_ID = STATION_LAST_CERT_CAR_ID;
            db.SILL_TYPE_ID = SILL_TYPE_ID;
            db.BRAKE_STATION_LAST_TEST_ID = BRAKE_STATION_LAST_TEST_ID;
            db.BRAKE_TEST_TYPE_ID = BRAKE_TEST_TYPE_ID;
            db.BRAKE_BEAM_TYPE_ID = BRAKE_BEAM_TYPE_ID;
            db.HANDBRAKE_TYPE_ID = HANDBRAKE_TYPE_ID;
            db.BRAKE_LOCATION_ID = BRAKE_LOCATION_ID;
            db.DRAFT_GEAR_TYPE_ID = DRAFT_GEAR_TYPE_ID;
            db.COUPLER_TYPE_ID = COUPLER_TYPE_ID;
            db.DRAFT_LOCATION_ID = DRAFT_LOCATION_ID;
            db.TRUCK_HUNTING_IND = TRUCK_HUNTING_IND;
            db.TRUCK_LOCATION_ID = TRUCK_LOCATION_ID;
            db.AXLE_JOURNAL_SIZE_ID = AXLE_JOURNAL_SIZE_ID;
            db.AXLE_LUBE_DT = AXLE_LUBE_DT;
            db.AXLE_LOCATION_ID = AXLE_LOCATION_ID;
            db.WHEEL_TYPE_ID = WHEEL_TYPE_ID;
            db.WHEEL_DIAMETER_ID = WHEEL_DIAMETER_ID;
            db.WHEEL_CLASS_ID = WHEEL_CLASS_ID;
            db.WHEEL_LOCATION_ID = WHEEL_LOCATION_ID;
            db.LAST_UPDATE_USER = LAST_UPDATE_USER;
            db.LAST_UPDATE_DT = LAST_UPDATE_DT;

            return db;
        }

    }
}
