using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public sealed class CreateOccurrenceRequestVm
    {
        public DateTime OccDate { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
        public string? RegionOccDisplay { get; set; }
        public string? RegionRespDisplay { get; set; }
        public string? ClassDisplay { get; set; }
        public string? TimeZoneDisplay { get; set; }
        public string? WorkspaceUrl { get; set; }
        public string? LastUsedWmmOccNo { get; set; }

        public string LastUpdatedUser { get; set; }

        public int ModalOccId { get; set; }
         
     

        public OCCURRENCE ToEntity()
        {
            return new OCCURRENCE
            {
                OCC_DT = this.OccDate,
                OCC_YEAR = this.OccDate.Year,
                OCC_TIME = Convert.ToInt32(this.OccDate.Hour.ToString("D2") + this.OccDate.Minute.ToString("D2")),
                OCC_TYPE_ID = 1, 
                WS_URL = this.WorkspaceUrl,
                LAST_UPDATE_DT = this.LastUpdatedDate ?? DateTime.Now,
                LAST_UPDATE_USER = string.IsNullOrEmpty(this.LastUpdatedUser) ? "RODS" : this.LastUpdatedUser,
                ENTRY_DT = DateTime.Now
            };
        } 
    }
}


