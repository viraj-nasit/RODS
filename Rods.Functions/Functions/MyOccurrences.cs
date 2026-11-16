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

        [Function(nameof(GetMyOccurrencesPage))]
        [OpenApiOperation(operationId: nameof(GetMyOccurrencesPage), tags: ["My Occurences"])]
        [OpenApiParameter(name: "userId", In = ParameterLocation.Path, Required = true, Type = typeof(int), Description = "CASS individual ID.")]
        [OpenApiParameter(name: "isAdmin", In = ParameterLocation.Path, Required = false, Type = typeof(bool))]
        [OpenApiParameter(name: "page", In = ParameterLocation.Query, Required = false, Type = typeof(int), Description = "One-based page number; defaults to 1.")]
        [OpenApiParameter(name: "pageSize", In = ParameterLocation.Query, Required = false, Type = typeof(int), Description = "Page size from 1 to 100; defaults to 10.")]
        [OpenApiParameter(name: "sortBy", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "occNo, type, occDate or releasedDate; defaults to occDate.")]
        [OpenApiParameter(name: "sortDirection", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "ascending or descending; defaults to descending.")]
        [OpenApiParameter(name: "language", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "en or fr; defaults to en.")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(MyOccurrencesPage))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.BadRequest, contentType: "text/plain", bodyType: typeof(string))]
        public async Task<HttpResponseData> GetMyOccurrencesPage(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Occurrence/GetMyOccurrencesPaged/{userId:int}/{isAdmin:bool?}")] HttpRequestData req,
            int userId, bool isAdmin = false, CancellationToken cancellationToken = default)
        {
            var pageText = req.Query["page"];
            var pageSizeText = req.Query["pageSize"];
            var sortBy = req.Query["sortBy"] ?? "occDate";
            var sortDirection = req.Query["sortDirection"] ?? "descending";
            var language = req.Query["language"] ?? "en";
            var page = 1;
            var pageSize = 10;

            if (userId <= 0 ||
                (pageText != null && (!int.TryParse(pageText, out page) || page < 1)) ||
                (pageSizeText != null && (!int.TryParse(pageSizeText, out pageSize) || pageSize < 1 || pageSize > 100)) ||
                (long)(page - 1) * pageSize > int.MaxValue ||
                sortBy is not ("occNo" or "type" or "occDate" or "releasedDate") ||
                sortDirection is not ("ascending" or "descending") ||
                language is not ("en" or "fr"))
            {
                var invalid = req.CreateResponse(HttpStatusCode.BadRequest);
                invalid.Headers.Add("Content-Type", "text/plain; charset=utf-8");
                await invalid.WriteStringAsync("Invalid paging, sorting, language, or user ID.");
                return invalid;
            }

            var result = await _occurrenceRepository.GetMyOccurrencesPage(
                userId, isAdmin, page, pageSize, sortBy,
                sortDirection == "descending", language == "fr", cancellationToken);
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(result, cancellationToken);
            return response;
        }
    }
}
