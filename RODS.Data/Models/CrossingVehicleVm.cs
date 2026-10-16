using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TSB.RODS.Data.Models
{
    public class CrossingVehicleVm
    {
        public int OccId { get; set; }

        [StringLength(8)]
        [Unicode(false)]
        public string OccNo { get; set; } = null!;

        public int? NoVehiclesInvolved { get; set; }

        public int? DriverActionId { get; set; }

        public int? NoOccupants { get; set; }

        public int? DriverAge { get; set; }

        public int? GenderId { get; set; }

        public int? VehicleTypeId { get; set; }

        public int? VehicleAbandonedInd { get; set; }

        public int? VehicleDirectionId { get; set; }

        public int? RoadConditionId { get; set; }

        public int? VehicleCarryingDgInd { get; set; }

        public int? ProductTypeId { get; set; }

        public int? VehicleReleasedDgInd { get; set; }

        public int? DriverVisibilityObstructInd { get; set; }

        public int? DriverVisibilityTypeId { get; set; }

        public int? SkidMarksInd { get; set; }

        public int? SeatBeltsInd { get; set; }

        public int? RadioTapeOnInd { get; set; }

        public int? HeatAcOnInd { get; set; }

        public int? WindowsClosedInd { get; set; }

        [StringLength(10)]
        [Unicode(false)]
        public string? LastUpdateUser { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? LastUpdateDt { get; set; }
    }
}
