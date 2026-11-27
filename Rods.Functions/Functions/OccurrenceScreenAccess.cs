using System.Security.Claims;
using Microsoft.Azure.Functions.Worker.Http;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;
using TSB.RODS.Data.Repositories;
using OccurrenceRepository = TSB.RODS.Data.Repositories.OccurrenceRepository;

namespace RODS.Functions.Functions;

internal static class OccurrenceScreenAccess
{
    internal static async Task<(OccurrenceVm Occurrence, bool CanWrite, string AuditUser)> ResolveAsync(
        HttpRequestData req, string userId, string occNo, SecurityRepository security,
        OccurrenceRepository occurrences, CassRepository cass, CancellationToken ct)
    {
        var identity = req.Identities.FirstOrDefault(i => i.IsAuthenticated);
        var authenticatedUser = identity?.FindFirst("preferred_username")?.Value
            ?? identity?.FindFirst(ClaimTypes.Upn)?.Value ?? identity?.FindFirst(ClaimTypes.Email)?.Value ?? identity?.Name;
        if ((identity is not null && string.IsNullOrWhiteSpace(authenticatedUser)) ||
            string.IsNullOrWhiteSpace(authenticatedUser ?? userId)) throw new UnauthorizedAccessException();
        var user = await security.GetCurrentUser(authenticatedUser ?? userId, ct);
        var userClass = (RodsUserClass)user.RODSUserClass;
        if (userClass is not (RodsUserClass.RODS_ADMIN or RodsUserClass.RODS_USERS)) throw new UnauthorizedAccessException();
        if (string.IsNullOrWhiteSpace(occNo) || occNo.Length > 20) throw new ArgumentException("An occurrence number is required.");
        var occurrence = await occurrences.GetOccurrenceAsync(occNo, userClass, ct)
            ?? throw new KeyNotFoundException("Occurrence not found.");
        var canWrite = userClass == RodsUserClass.RODS_ADMIN;
        if (!canWrite && occurrence.CloseoutIicDt is null && user.CASSIndividualID.HasValue)
        {
            var roles = (await cass.GetBusinessFunctionsAsync()).Where(f =>
                string.Equals(f.BusinessFunctionName, "Write", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(f.InvestigationRoleScope, "OCC", StringComparison.OrdinalIgnoreCase)).ToList();
            var memberships = (await cass.GetIndividualInvestigationsAsync(user.CASSIndividualID.Value))
                .Where(i => string.Equals(i.OccNo, occurrence.OccNo, StringComparison.OrdinalIgnoreCase)).ToList();
            canWrite = roles.Any(r => memberships.Any(m => r.InvestigationRoleName == TSB.RODS.Data.Enums.ROLE_TEAM_MEMBER ||
                string.Equals(r.InvestigationRoleName, m.TeamRoleName, StringComparison.OrdinalIgnoreCase)));
        }
        var auditUser = user.UserID.Replace("TSB\\", "", StringComparison.OrdinalIgnoreCase).ToUpperInvariant();
        return (occurrence, canWrite, auditUser[..Math.Min(10, auditUser.Length)]);
    }
}
