using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System.Net;
using TSB.RODS.Data.Models;
using TSB.RODS.Data.Repositories;
using TSB.RODS.Data.Utilities;

namespace RODS.Functions.Functions
{
    public class MissingMandatoryFunction
    {
        private readonly ILogger<MissingMandatoryFunction> _logger;
        private readonly MissingMandatoryRepository _missingMandatoryRepository;
        private readonly Localization _localization;

        public MissingMandatoryFunction(ILogger<MissingMandatoryFunction> logger, MissingMandatoryRepository missingMandatoryRepository, Localization localization)
        {
            _logger = logger;
            _missingMandatoryRepository = missingMandatoryRepository;
            _localization = localization;
        }

        [Function(nameof(GetMissingMandatories))]
        [OpenApiOperation(operationId: nameof(GetMissingMandatories), tags: ["MissingMandatory"])]
        [OpenApiParameter(name: "occId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Path, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<MissingMandatoryVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<List<MissingMandatoryVm>> GetMissingMandatories([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "missingmandatory/{occId:int}/{lang:alpha?}")] HttpRequestData req, int occId, string lang = "en")
        {
            _localization.SetUserLanguage(lang);
            return await _missingMandatoryRepository.GetMissingMandatorys(occId, lang);
        }
    }
}
