using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.OpenApi.Models;
using TSB.RODS.Data;

namespace RODS.Functions;

public sealed class TSBUserFunction
{
    private readonly SecurityRepository _securityRepository;

    public TSBUserFunction(SecurityRepository securityRepository)
    {
        _securityRepository = securityRepository;
    }

    [Function(nameof(GetCurrentUser))]
    [OpenApiOperation(operationId: nameof(GetCurrentUser))]
    [OpenApiParameter(
        name: "userId",
        In = ParameterLocation.Path,
        Required = true,
        Type = typeof(string))]
    [OpenApiResponseWithBody(
        statusCode: HttpStatusCode.OK,
        contentType: "application/json",
        bodyType: typeof(RodsCurrentUser))]
    public Task<RodsCurrentUser> GetCurrentUser(
        [HttpTrigger(
            AuthorizationLevel.Anonymous,
            "get",
            Route = "Security/GetCurrentUser/{userId}")]
        HttpRequestData request,
        string userId,
        CancellationToken cancellationToken)
    {
        return _securityRepository.GetCurrentUser(userId, cancellationToken);
    }
}

