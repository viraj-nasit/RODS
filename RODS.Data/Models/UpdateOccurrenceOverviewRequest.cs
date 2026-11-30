namespace TSB.RODS.Data.Models;

/// <summary>Editable fields on the occurrence overview.</summary>
public sealed record UpdateOccurrenceOverviewRequest
{
    public required int OccTypeId { get; init; }
    public required int? AccIncTypeId { get; init; }
    public required int? SubdOwnerId { get; init; }
    public required int? SubdNameId { get; init; }
    public required decimal? SubdMileage { get; init; }
    public required int? ActivityTypeId { get; init; }
    public required int? CollisionTypeId { get; init; }
    public required int? NoTrainInvolved { get; init; }
    public required string? SpurName { get; init; }
    public required decimal? SpurMileage { get; init; }
    public required int? ProvinceId { get; init; }
    public required int? PlaceId { get; init; }
    public required int? CityTownId { get; init; }
    public required int? PrimeRwyCauseCodeId { get; init; }
    public ContributingCauseChange? ContributingCauseChange { get; init; }
    public required int? FraReportableInd { get; init; }
    public required int? CollisionRiskInd { get; init; }
    public required int? AfterDerailInd { get; init; }
    public required int? FireInd { get; init; }
    public required int? ExplosionInd { get; init; }
    public required int? EvacuationInd { get; init; }
    public required int? FuelLostInd { get; init; }
    public required int? InjuriesInd { get; init; }
    public required int? DgReleasedNotFromDgCarsInd { get; init; }
    public required int? RunawayRollingStockInd { get; init; }
    public required int? WlDerailInd { get; init; }
    public required int? WlSecurementInd { get; init; }
    public required int? WlSwitchingWithoutAirInd { get; init; }
    public required int? WlLossOfControlInd { get; init; }
    public required int? TotRsInvolved { get; init; }
    public required int? DgCarsInvolvedInd { get; init; }
    public required int? TotDgCarsInvolved { get; init; }
    public required int? DgReleasedCarInd { get; init; }
    public required int? TotDgReleasedCar { get; init; }
    public required int? DerailedRsInd { get; init; }
    public required int? TotDerailedRs { get; init; }
}

/// <summary>A contributing cause to add, remove, or replace while saving the overview.</summary>
public sealed record ContributingCauseChange
{
    public int? AddCauseCodeId { get; init; }
    public int? RemoveCauseCodeId { get; init; }
}

/// <summary>Occurrence types editable by the IIC or regional manager after closeout.</summary>
public sealed record UpdateClosedOccurrenceTypesRequest
{
    public required int OccTypeId { get; init; }
    public required int? AccIncTypeId { get; init; }
}
