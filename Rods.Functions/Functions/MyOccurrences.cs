using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System.Net;
using TSB.RODS.Data;
using TSB.RODS.Data.Core;
using TSB.RODS.Data.Repositories;
using ReferenceOccurrenceRepository = TSB.RODS.Data.Repositories.OccurrenceRepository;

namespace RODS.Functions.Functions
{
    public class MyOccurrencesFunction
    {
        private readonly ILogger<MyOccurrencesFunction> _logger;
        private readonly ReferenceOccurrenceRepository _occurrenceRepository;

        public MyOccurrencesFunction(ILoggerFactory loggerFactory, ReferenceOccurrenceRepository occurrenceRepository)
        {
            _logger = loggerFactory.CreateLogger<MyOccurrencesFunction>();
            _occurrenceRepository = occurrenceRepository;
        }


        [Function(nameof(MyOccurrence))]

        [OpenApiOperation(operationId: nameof(MyOccurrence), tags: ["My Occurences"])]
        [OpenApiParameter(name: "userId", In = ParameterLocation.Path, Required = true, Type = typeof(string))]
        [OpenApiParameter(name: "isAdmin", In = ParameterLocation.Path, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<MyOccurrence>))]
        public async Task<IEnumerable<MyOccurrence>> MyOccurrence([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Occurrence/GetMyOccurrences/{userId}/{isAdmin:bool?}")] HttpRequestData req,
            string userId, bool isAdmin = false)
        {
            return await _occurrenceRepository.GetMyOccurrences(userId, isAdmin);
        }
    }
}
