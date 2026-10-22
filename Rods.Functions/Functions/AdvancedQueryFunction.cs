using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System.Net;
using TSB.RODS.Data.Repositories;

namespace RODS.Functions.Functions
{
    public class AdvancedQueryFunction
    {
        private readonly ILogger<AdvancedQueryFunction> _logger;
        private readonly AdvancedQueryRepository _advancedQueryRepository;

        public AdvancedQueryFunction(ILogger<AdvancedQueryFunction> logger, AdvancedQueryRepository advancedQueryRepository)
        {
            _logger = logger;
            _advancedQueryRepository = advancedQueryRepository;
        }

        [Function(nameof(GetReportPath))]
        [OpenApiOperation(operationId: nameof(GetReportPath), tags: ["AdvancedQuery"])]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public string GetReportPath([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "advancedQuery/GetReportPath")] HttpRequestData req, string unNo)
        {
            return _advancedQueryRepository.GetReportPath();
        }
    }

}
