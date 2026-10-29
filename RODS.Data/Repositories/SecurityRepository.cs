using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace TSB.RODS.Data;

public sealed class SecurityRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly string _cassServiceBaseUrl;
    private readonly string? _rodsAdminGroup;
    private readonly string? _rodsUsersGroup;

    public SecurityRepository(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _cassServiceBaseUrl =
            (configuration["CassBaseUrl"] ?? configuration["CASS_SERVICE_BASE_URL"])
            ?.TrimEnd('/') ?? string.Empty;
        _rodsAdminGroup = EmptyToNull(configuration["AD_GROUPS_RODS_ADMIN"]);
        _rodsUsersGroup = EmptyToNull(configuration["AD_GROUPS_RODS_USERS"]);
    }

    public async Task<RodsCurrentUser> GetCurrentUser(
        string userId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        if (string.IsNullOrWhiteSpace(_cassServiceBaseUrl))
        {
            throw new InvalidOperationException(
                "CassBaseUrl must be configured to resolve RODS users.");
        }

        var individualUrl =
            $"{_cassServiceBaseUrl}/individuals/retrievebyid?userId={Uri.EscapeDataString(userId)}";
        var individual = await _httpClient.GetFromJsonAsync<CassIndividual>(
            individualUrl,
            JsonOptions,
            cancellationToken);

        if (individual is null)
        {
            return new RodsCurrentUser { UserID = userId };
        }

        var groups = await GetGroupMemberships(
            individual.IndividualID,
            cancellationToken);
        var userClass = ResolveUserClass(groups);

        return new RodsCurrentUser
        {
            UserID = individual.WindowsID ?? userId,
            UserFullName = individual.FullName ?? string.Empty,
            UserWindowsID = individual.WindowsID,
            CASSIndividualID = individual.IndividualID,
            RODSUserClass = (int)userClass,
            UserGroups = groups
        };
    }

    private async Task<HashSet<string>> GetGroupMemberships(
        int cassIndividualId,
        CancellationToken cancellationToken)
    {
        var configuredGroups = new[] { _rodsAdminGroup, _rodsUsersGroup }
            .Where(groupId => groupId is not null)
            .Cast<string>()
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (configuredGroups.Length == 0)
        {
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        var query = string.Join(
            "&",
            configuredGroups.Select(groupId =>
                $"groupIds={Uri.EscapeDataString(groupId)}"));
        var groupsUrl =
            $"{_cassServiceBaseUrl}/individuals/{cassIndividualId}/groups?{query}";
        var groups = await _httpClient.GetFromJsonAsync<List<string>>(
            groupsUrl,
            JsonOptions,
            cancellationToken);

        return new HashSet<string>(
            groups ?? [],
            StringComparer.OrdinalIgnoreCase);
    }

    private RodsUserClass ResolveUserClass(IReadOnlySet<string> groups)
    {
        if (_rodsAdminGroup is not null && groups.Contains(_rodsAdminGroup))
        {
            return RodsUserClass.RODS_ADMIN;
        }

        if (_rodsUsersGroup is not null && groups.Contains(_rodsUsersGroup))
        {
            return RodsUserClass.RODS_USERS;
        }

        if (_rodsAdminGroup is null && _rodsUsersGroup is null)
        {
            return RodsUserClass.RODS_USERS;
        }

        return RodsUserClass.NO_ACCESS;
    }

    private static string? EmptyToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private sealed class CassIndividual
    {
        public int IndividualID { get; set; }
        public string? WindowsID { get; set; }
        public string? FullName { get; set; }
    }
}
