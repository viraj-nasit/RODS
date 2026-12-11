using static TSB.RODS.Data.Enumerations.Enums;

namespace TSB.RODS.Data.Utilities;

public static class RollingStockTotals
{
    // Shared with occurrence mandatory validation; unknown indicators never count as Yes.
    public static int Count(IEnumerable<ROLLING_STOCK> records, RSIndicator indicator) => indicator switch
    {
        RSIndicator.Total => records.Count(),
        RSIndicator.TotalDerailed => records.Count(row => row.DERAILED_RS_IND == 1),
        RSIndicator.DGCarsInvolved => records.Count(row => row.DG_CAR_IND == 1),
        RSIndicator.DGReleasedCars => records.Count(row => row.DG_RELEASED_CAR_IND == 1),
        _ => 0
    };
}
