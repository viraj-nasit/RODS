using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public class DGCargoVm
    {
        #region properties
        public int OCC_ID { get; set; }

        public int TRAIN_SEQ { get; set; }

        public int RS_INITIAL_SEQ { get; set; }

        public string OCC_NO { get; set; } = null!;

        public string RS_INITIAL_NO { get; set; } = null!;

        public int? NO_DG_PRODUCTS_INVOLVED { get; set; }

        public int? NO_DG_PRODUCTS_RELEASED { get; set; }

        public int? PRODUCT_TYPE_ID { get; set; }

        public string? QTY_CARRIED { get; set; }

        public int? SHIPPING_TYPE_ID { get; set; }

        public string? SHIPPER_NAME { get; set; }

        public string? CONSIGNEE_NAME { get; set; }

        public int? OFFLOAD_IND { get; set; }

        public int? DG_MOVEMENT_AUTHORITY_ID { get; set; }

        public int? SAFETY_MARKINGS_CORRECT_IND { get; set; }

        public int? TANK_SPEC_INIT_ID { get; set; }

        public int? TANK_SPEC_ID { get; set; }

        public string? TANK_SPECIFICATION { get; set; }

        public int? SILL_TYPE_ID { get; set; }

        public int? INSULATED_IND { get; set; }

        public int? DOC_COMPLETE_IND { get; set; }

        public int? NON_DG_CARGO_ID { get; set; }

        public int? RELEASE_LOCATION_ID { get; set; }

        public string? RATE_OF_RELEASE { get; set; }

        public int? POSITION_CLOSEST_OCCUPIED { get; set; }

        public int? RELEASE_TYPE_ID { get; set; }

        public int? TANK_DAMAGE_IND { get; set; }

        public int? TANK_LAST_TEST_YR { get; set; }

        public int? TANK_TEST_DUE_YR { get; set; }

        public int? VALVE_LAST_TEST_YR { get; set; }

        public int? VALVE_TEST_DUE_YR { get; set; }

        public int? LEAK_TYPE_ID { get; set; }

        public int? DISCOVERED_BY_ID { get; set; }

        public string? RATE_OF_LEAKAGE { get; set; }

        public string? LAST_UPDATE_USER { get; set; }

        public DateTime? LAST_UPDATE_DT { get; set; }

        #endregion
        public DGCargoVm()
        {

        }


        public DGCargoVm(DG_CARGO? db)
        {
            if (db == null) return;

            OCC_ID = db.OCC_ID;
            TRAIN_SEQ = db.TRAIN_SEQ;
            RS_INITIAL_SEQ = db.RS_INITIAL_SEQ;
            OCC_NO = db.OCC_NO;
            RS_INITIAL_NO = db.RS_INITIAL_NO;
            NO_DG_PRODUCTS_INVOLVED = db.NO_DG_PRODUCTS_INVOLVED;
            NO_DG_PRODUCTS_RELEASED = db.NO_DG_PRODUCTS_RELEASED;
            PRODUCT_TYPE_ID = db.PRODUCT_TYPE_ID;
            QTY_CARRIED = db.QTY_CARRIED;
            SHIPPING_TYPE_ID = db.SHIPPING_TYPE_ID;
            SHIPPER_NAME = db.SHIPPER_NAME;
            CONSIGNEE_NAME = db.CONSIGNEE_NAME;
            OFFLOAD_IND = db.OFFLOAD_IND;
            DG_MOVEMENT_AUTHORITY_ID = db.DG_MOVEMENT_AUTHORITY_ID;
            SAFETY_MARKINGS_CORRECT_IND = db.SAFETY_MARKINGS_CORRECT_IND;
            TANK_SPEC_INIT_ID = db.TANK_SPEC_INIT_ID;
            TANK_SPEC_ID = db.TANK_SPEC_ID;
            TANK_SPECIFICATION = db.TANK_SPECIFICATION;
            SILL_TYPE_ID = db.SILL_TYPE_ID;
            INSULATED_IND = db.INSULATED_IND;
            DOC_COMPLETE_IND = db.DOC_COMPLETE_IND;
            NON_DG_CARGO_ID = db.NON_DG_CARGO_ID;
            RELEASE_LOCATION_ID = db.RELEASE_LOCATION_ID;
            RATE_OF_RELEASE = db.RATE_OF_RELEASE;
            POSITION_CLOSEST_OCCUPIED = db.POSITION_CLOSEST_OCCUPIED;
            RELEASE_TYPE_ID = db.RELEASE_TYPE_ID;
            TANK_DAMAGE_IND = db.TANK_DAMAGE_IND;
            TANK_LAST_TEST_YR = db.TANK_LAST_TEST_YR;
            TANK_TEST_DUE_YR = db.TANK_TEST_DUE_YR;
            VALVE_LAST_TEST_YR = db.VALVE_LAST_TEST_YR;
            VALVE_TEST_DUE_YR = db.VALVE_TEST_DUE_YR;
            LEAK_TYPE_ID = db.LEAK_TYPE_ID;
            DISCOVERED_BY_ID = db.DISCOVERED_BY_ID;
            RATE_OF_LEAKAGE = db.RATE_OF_LEAKAGE;
            LAST_UPDATE_USER = db.LAST_UPDATE_USER;
            LAST_UPDATE_DT = db.LAST_UPDATE_DT;

        }

        public DG_CARGO ToEntity(DG_CARGO? db = null)
        {
            db = db ?? new DG_CARGO();

            db.OCC_ID = OCC_ID;
            db.TRAIN_SEQ = TRAIN_SEQ;
            db.RS_INITIAL_SEQ = RS_INITIAL_SEQ;
            db.OCC_NO = OCC_NO;
            db.RS_INITIAL_NO = RS_INITIAL_NO;
            db.NO_DG_PRODUCTS_INVOLVED = NO_DG_PRODUCTS_INVOLVED;
            db.NO_DG_PRODUCTS_RELEASED = NO_DG_PRODUCTS_RELEASED;
            db.PRODUCT_TYPE_ID = PRODUCT_TYPE_ID;
            db.QTY_CARRIED = QTY_CARRIED;
            db.SHIPPING_TYPE_ID = SHIPPING_TYPE_ID;
            db.SHIPPER_NAME = SHIPPER_NAME;
            db.CONSIGNEE_NAME = CONSIGNEE_NAME;
            db.OFFLOAD_IND = OFFLOAD_IND;
            db.DG_MOVEMENT_AUTHORITY_ID = DG_MOVEMENT_AUTHORITY_ID;
            db.SAFETY_MARKINGS_CORRECT_IND = SAFETY_MARKINGS_CORRECT_IND;
            db.TANK_SPEC_INIT_ID = TANK_SPEC_INIT_ID;
            db.TANK_SPEC_ID = TANK_SPEC_ID;
            db.TANK_SPECIFICATION = TANK_SPECIFICATION;
            db.SILL_TYPE_ID = SILL_TYPE_ID;
            db.INSULATED_IND = INSULATED_IND;
            db.DOC_COMPLETE_IND = DOC_COMPLETE_IND;
            db.NON_DG_CARGO_ID = NON_DG_CARGO_ID;
            db.RELEASE_LOCATION_ID = RELEASE_LOCATION_ID;
            db.RATE_OF_RELEASE = RATE_OF_RELEASE;
            db.POSITION_CLOSEST_OCCUPIED = POSITION_CLOSEST_OCCUPIED;
            db.RELEASE_TYPE_ID = RELEASE_TYPE_ID;
            db.TANK_DAMAGE_IND = TANK_DAMAGE_IND;
            db.TANK_LAST_TEST_YR = TANK_LAST_TEST_YR;
            db.TANK_TEST_DUE_YR = TANK_TEST_DUE_YR;
            db.VALVE_LAST_TEST_YR = VALVE_LAST_TEST_YR;
            db.VALVE_TEST_DUE_YR = VALVE_TEST_DUE_YR;
            db.LEAK_TYPE_ID = LEAK_TYPE_ID;
            db.DISCOVERED_BY_ID = DISCOVERED_BY_ID;
            db.RATE_OF_LEAKAGE = RATE_OF_LEAKAGE;
            db.LAST_UPDATE_USER = LAST_UPDATE_USER;
            db.LAST_UPDATE_DT = LAST_UPDATE_DT;

            return db;
        }

    }
}
