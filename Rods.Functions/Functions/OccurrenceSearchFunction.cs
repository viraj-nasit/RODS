using System.Net;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;
using OccurrenceRepository = TSB.RODS.Data.Repositories.OccurrenceRepository;

namespace RODS.Functions.Functions;

public sealed class OccurrenceSearchFunction(
    OccurrenceRepository occurrences, SecurityRepository security, ILogger<OccurrenceSearchFunction> logger)
{
    [Function(nameof(SearchOccurrences))]
    [OpenApiOperation(operationId: nameof(SearchOccurrences), tags: ["Occurrences"])]
    [OpenApiRequestBody("application/json", typeof(OccurrenceSearch), Required = true)]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(OccurrenceSearchPageVm))]
    [OpenApiResponseWithoutBody(HttpStatusCode.ServiceUnavailable)]
    public Task<HttpResponseData> SearchOccurrences(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "Occurrence/Search/{userId}")] HttpRequestData req,
        string userId, CancellationToken cancellationToken) =>
        WithUser(req, userId, async user =>
        {
            var criteria = await req.ReadFromJsonAsync<OccurrenceSearch>(cancellationToken)
                ?? throw new ArgumentException("Search criteria are required. Use an empty object for an unfiltered search.");
            ValidateCriteria(criteria);
            var paging = ReadPaging(req);
            return await occurrences.SearchOccurrencesAsync(criteria, (RodsUserClass)user.RODSUserClass,
                paging.Page, paging.Size, paging.Sort, paging.Descending, paging.Language, cancellationToken);
        }, cancellationToken);

    [Function(nameof(OpenOccurrence))]
    [OpenApiOperation(operationId: nameof(OpenOccurrence), tags: ["Occurrences"])]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(OccurrenceVm))]
    [OpenApiResponseWithoutBody(HttpStatusCode.ServiceUnavailable)]
    public Task<HttpResponseData> OpenOccurrence(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Occurrence/Open/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken cancellationToken) =>
        WithUser(req, userId, async user =>
        {
            if (string.IsNullOrWhiteSpace(occNo) || occNo.Length > 20 || occNo.Contains('*'))
                throw new ArgumentException("A single occurrence number is required.");
            return await occurrences.GetOccurrenceAsync(occNo.Trim(), (RodsUserClass)user.RODSUserClass, cancellationToken);
        }, cancellationToken);

    [Function(nameof(GetOccurrenceLastUpdates))]
    [OpenApiOperation(operationId: nameof(GetOccurrenceLastUpdates), tags: ["Occurrences"])]
    [OpenApiParameter(name: "language", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(List<LastUpdateInfo>))]
    [OpenApiResponseWithoutBody(HttpStatusCode.ServiceUnavailable)]
    public Task<HttpResponseData> GetOccurrenceLastUpdates(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Occurrence/LastUpdate/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken cancellationToken) =>
        WithUser(req, userId, async user =>
        {
            if (string.IsNullOrWhiteSpace(occNo) || occNo.Length > 20 || occNo.Contains('*'))
                throw new ArgumentException("A single occurrence number is required.");
            var language = req.Query["language"] ?? "en";
            if (language is not ("en" or "fr"))
                throw new ArgumentException("Unsupported language.");
            return await occurrences.GetLastUpdateInfoAsync(occNo.Trim(), language, cancellationToken);
        }, cancellationToken);

    private async Task<HttpResponseData> WithUser(HttpRequestData req, string userId,
        Func<RodsCurrentUser, Task<object?>> action, CancellationToken cancellationToken)
    {
        try
        {
            return await WithUserCore(req, userId, action, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            logger.LogInformation("Occurrence request was canceled.");
            return req.CreateResponse(HttpStatusCode.ServiceUnavailable);
        }
    }

    private async Task<HttpResponseData> WithUserCore(HttpRequestData req, string userId,
        Func<RodsCurrentUser, Task<object?>> action, CancellationToken cancellationToken)
    {
        try
        {
            // Follow the existing user-id API convention; prefer the host-authenticated identity when available.
            var identity = req.Identities.FirstOrDefault(i => i.IsAuthenticated);
            var authenticatedUser = identity?.FindFirst("preferred_username")?.Value
                ?? identity?.FindFirst(ClaimTypes.Upn)?.Value
                ?? identity?.FindFirst(ClaimTypes.Email)?.Value
                ?? identity?.Name;
            if (identity is not null && string.IsNullOrWhiteSpace(authenticatedUser))
                throw new UnauthorizedAccessException();
            var user = await security.GetCurrentUser(authenticatedUser ?? userId, cancellationToken);
            if (user.RODSUserClass != (int)RodsUserClass.RODS_ADMIN && user.RODSUserClass != (int)RodsUserClass.RODS_USERS)
                return await JsonResponse(req, HttpStatusCode.Forbidden, new { error = "Occurrence access is not permitted." }, cancellationToken);
            var result = await action(user);
            return await JsonResponse(req, result is null ? HttpStatusCode.NotFound : HttpStatusCode.OK,
                result ?? new { error = "Occurrence was not found or is not accessible." }, cancellationToken);
        }
        catch (Exception ex) when (ex is ArgumentException or JsonException)
        {
            return await JsonResponse(req, HttpStatusCode.BadRequest, new { error = ex.Message }, cancellationToken);
        }
        catch (UnauthorizedAccessException)
        {
            return await JsonResponse(req, HttpStatusCode.Forbidden, new { error = "Occurrence access is not permitted." }, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Unable to retrieve occurrences.");
            return await JsonResponse(req, HttpStatusCode.InternalServerError,
                new { error = "Unable to retrieve occurrences." }, cancellationToken);
        }
    }

    private static async Task<HttpResponseData> JsonResponse(
        HttpRequestData req, HttpStatusCode status, object body, CancellationToken cancellationToken)
    {
        var response = req.CreateResponse(status);
        await response.WriteAsJsonAsync(body, cancellationToken);
        response.StatusCode = status;
        return response;
    }

    private static (int Page, int Size, string Sort, bool Descending, string Language) ReadPaging(HttpRequestData req)
    {
        if (!int.TryParse(req.Query["page"] ?? "1", out var page) || page < 1)
            throw new ArgumentException("Page must be a positive integer.");
        if (!int.TryParse(req.Query["pageSize"] ?? "25", out var size) || size < 1 || size > 100)
            throw new ArgumentException("Page size must be between 1 and 100.");
        if ((long)(page - 1) * size > int.MaxValue)
            throw new ArgumentException("Page offset exceeds the supported range.");
        var sort = req.Query["sortBy"] ?? "occDate";
        if (sort is not ("occNo" or "occDate" or "releasedDate" or "accIncType" or "occClass" or "province"))
            throw new ArgumentException("Unsupported sort column.");
        if (!bool.TryParse(req.Query["descending"] ?? "true", out var descending))
            throw new ArgumentException("Descending must be true or false.");
        var language = req.Query["language"] ?? "en";
        if (language is not ("en" or "fr")) throw new ArgumentException("Unsupported language.");
        return (page, size, sort, descending, language);
    }

    private static void ValidateCriteria(OccurrenceSearch criteria)
    {
        if (criteria.OCC_NO?.Length > 20)
            throw new ArgumentException("Occurrence number must not exceed 20 characters.");
        if (criteria.OCC_DT.HasValue && (criteria.DT_FROM.HasValue || criteria.DT_TO.HasValue))
            throw new ArgumentException("Use either a date or date-range boundaries.");
        foreach (var date in new[] { criteria.OCC_DT, criteria.DT_FROM, criteria.DT_TO })
            if (date.HasValue && date.Value.TimeOfDay != TimeSpan.Zero)
                throw new ArgumentException("Search dates must be date-only values.");
        if (criteria.DT_FROM.HasValue && criteria.DT_TO.HasValue && criteria.DT_FROM > criteria.DT_TO)
            throw new ArgumentException("From date cannot be later than To date.");
        if (criteria.SUBD_MILEAGE.HasValue &&
            (decimal.Round(criteria.SUBD_MILEAGE.Value, 2) != criteria.SUBD_MILEAGE ||
             criteria.SUBD_MILEAGE is < 0m or > 999.99m))
            throw new ArgumentException("Mileage must have at most two decimal places and fit 000.00.");
        foreach (var id in new[] { criteria.CLASS_ID, criteria.OCC_TYPE_ID, criteria.ACC_INC_TYPE_ID,
            criteria.SUBD_OWNER_ID, criteria.SUBD_NAME_ID, criteria.PROVINCE_ID, criteria.CITY_TOWN_ID })
            if (id.HasValue && id.Value <= 0) throw new ArgumentException("Lookup identifiers must be positive.");
    }
}
