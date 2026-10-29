using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System.Net;
using TSB.RODS.Data;
using TSB.RODS.Data.Core;
using TSB.RODS.Data.Repositories;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static TSB.RODS.Data.Enumerations.Enums;

namespace RODS.Functions.Functions
{
    public class ReportsFunction
    {
        private readonly ILogger<ReportsFunction> _logger;
        private readonly ReportsRepository _reportsRepository;

        public ReportsFunction(ILogger<ReportsFunction> logger, ReportsRepository reportsRepository)
        {
            _logger = logger;
            _reportsRepository = reportsRepository;
        }


        [Function(nameof(GetReportPath2))]
        [OpenApiOperation(operationId: nameof(GetReportPath2), tags: ["Reports"])]
        [OpenApiParameter(name: "reportType", In = ParameterLocation.Query, Required = true, Type = typeof(ReportType))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public string GetReportPath2([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "reports/GetReportPath")] HttpRequestData req)
        {
            var reportTypeValue = req.Query["reportType"];
            if (!Enum.TryParse<ReportType>(reportTypeValue, true, out var reportType))
            {
                throw new ArgumentException("reportType is required. Use DailyNotification, InternalOccurrence, or PublicPreliminary.");
            }

            return _reportsRepository.GetReportPath(reportType);
        }

        [Function(nameof(GetDailyNotifOccurrences))]
        [OpenApiOperation(operationId: nameof(GetDailyNotifOccurrences), tags: ["Reports"])]
        [OpenApiParameter(name: "dateFrom", In = ParameterLocation.Query, Required = false, Type = typeof(DateTime))]
        [OpenApiParameter(name: "dateTo", In = ParameterLocation.Query, Required = false, Type = typeof(DateTime))]
        [OpenApiParameter(name: "includePreviouslyReported", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<DailyNotifOccs>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<List<DailyNotifOccs>> GetDailyNotifOccurrences([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "reports/GetDailyNotifOccurrences")] HttpRequestData req)
        {
            DateTime? dateFrom = DateTime.TryParse(req.Query["dateFrom"], out var from) ? from : null;
            DateTime? dateTo = DateTime.TryParse(req.Query["dateTo"], out var to) ? to : null;
            var includePreviouslyReported = bool.TryParse(req.Query["includePreviouslyReported"], out var include) && include;

            return await _reportsRepository.GetDailyNotifOccurrences(dateFrom, dateTo, includePreviouslyReported);
        }
    }

}
