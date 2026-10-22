using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public class ContributingCauseCodesVm
    {
        #region properties
        public int OCC_ID { get; set; }
        public int CAUSE_CODE_ID { get; set; }
        public string OCC_NO { get; set; } = null!;
        public string? LAST_UPDATE_USER { get; set; }
        public DateTime? LAST_UPDATE_DT { get; set; }

        #endregion
        public ContributingCauseCodesVm()
        {

        }


        public ContributingCauseCodesVm(CONTRIBUTING_CAUSE_CODES? cccDb)
        {
            if (cccDb == null) return;

            OCC_ID = cccDb.OCC_ID;
            CAUSE_CODE_ID = cccDb.CAUSE_CODE_ID;
            OCC_NO = cccDb.OCC_NO;
            LAST_UPDATE_USER = cccDb.LAST_UPDATE_USER;
            LAST_UPDATE_DT = cccDb.LAST_UPDATE_DT;


        }

        public CONTRIBUTING_CAUSE_CODES ToEntity(CONTRIBUTING_CAUSE_CODES? cccDb = null)
        {
            cccDb = cccDb ?? new CONTRIBUTING_CAUSE_CODES();

            cccDb.OCC_ID = OCC_ID;
            cccDb.CAUSE_CODE_ID = CAUSE_CODE_ID;
            cccDb.OCC_NO = OCC_NO;
            cccDb.LAST_UPDATE_USER = LAST_UPDATE_USER;
            cccDb.LAST_UPDATE_DT = LAST_UPDATE_DT;

            return cccDb;
        }

    }
}
