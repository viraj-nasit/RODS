using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using TSB.RODS.Data.Repositories;

namespace RODS.Functions.Functions;

public class UtilityFunction
{
    private readonly BaseRepository _baseRepository;

    public UtilityFunction(BaseRepository baseRepository)
    {
        _baseRepository = baseRepository;
    }

    [Function("GetAppVersion")]
    [OpenApiOperation(operationId: "GetAppVersion")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(string))]
    public HttpResponseData GetAppVersion(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "GetAppVersion")] HttpRequestData request)
    {
        var response = request.CreateResponse(HttpStatusCode.OK);
        response.Headers.Add("Content-Type", "text/plain; charset=utf-8");
        response.WriteString(_baseRepository.GetAppVersion());
        return response;
    }
}