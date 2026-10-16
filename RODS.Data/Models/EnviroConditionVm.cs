namespace TSB.RODS.Data.Models
{
    public class EnviroConditionVm
    {
        public int OccId { get; set; }

        public string OccNo { get; set; } = null!;

        public int? WeatherSourceId { get; set; }

        public int? Temperature { get; set; }

        public int? WindId { get; set; }

        public int? SkyConditionId { get; set; }

        public int? LightConditionId { get; set; }

        public int? TrainVisibilityObstructInd { get; set; }

        public int? TrainVisibilityTypeId { get; set; }

        public int? VisibilityFt { get; set; }

        public int? PrecipitationTypeId { get; set; }

        public int? PrecipitationIntensityId { get; set; }

        public int? GroundConditionTypeId { get; set; }

        public int? AdjacentLandTypeId { get; set; }

        public int? TopographyId { get; set; }

        public string? LastUpdateUser { get; set; }

        public DateTime? LastUpdateDt { get; set; }


    }
}
