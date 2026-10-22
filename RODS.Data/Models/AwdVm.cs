using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace TSB.RODS.Data.Models
{
    public class AwdVm
    {
        public int OccId { get; set; }

        [StringLength(8)]
        [Unicode(false)]
        public string OccNo { get; set; } = null!;

        public int? AwdTypeId { get; set; }

        public int? AwdWorkInd { get; set; }

        public int? AwdAlignmentInd { get; set; }

        public int? AwdTimeOkInd { get; set; }

        public int? AwdFeatureId { get; set; }

        public int? AwdDesignSpeed { get; set; }

        public DateTime? AwdTestDt { get; set; }

        [StringLength(10)]
        [Unicode(false)]
        public string? LastUpdateUser { get; set; }

        public DateTime? LastUpdateDt { get; set; }
    }
}
