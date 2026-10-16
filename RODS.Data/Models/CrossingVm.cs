using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TSB.RODS.Data.Models
{
    public class CrossingVm
    {
        public int OccId { get; set; }

        [StringLength(8)]
        [Unicode(false)]
        public string OccNo { get; set; } = null!;

        public int? NoTracks { get; set; }

        public int? XingImpactTypeId { get; set; }

        public int? XingTypeId { get; set; }

        public int? XingLocationId { get; set; }

        [StringLength(35)]
        [Unicode(false)]
        public string? Street { get; set; }

        [StringLength(40)]
        [Unicode(false)]
        public string? XingSubdName { get; set; }

        public decimal? XingSubdMileage { get; set; }

        [StringLength(35)]
        [Unicode(false)]
        public string? XingSpurName { get; set; }

        public decimal? XingSpurMileage { get; set; }

        [StringLength(6)]
        [Unicode(false)]
        public string? XingTcNo { get; set; }

        public int? HwySignTypeId { get; set; }

        public int? XingRoadSpeed { get; set; }

        public int? NoXingTrainsDaily { get; set; }

        public int? NoXingVehicleDaily { get; set; }

        public int? NoXingSwitchMovementsDaily { get; set; }

        public int? XingAngle { get; set; }

        public int? XingSightlineId { get; set; }

        public int? XingGradientPct { get; set; }

        public int? XingRoadApproachId { get; set; }

        public int? AntiWhistlingInd { get; set; }

        public int? SidewalkCrossingInd { get; set; }

        public int? FlagmanInPositionInd { get; set; }

        [StringLength(10)]
        [Unicode(false)]
        public string? LastUpdateUser { get; set; }

        public DateTime? LastUpdateDt { get; set; }
    }
}
