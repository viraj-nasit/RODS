using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using TSB.RODS.Data.OpenAPIs.CASS;
using System.Net;
using TSB.RODS.Data.Models;
using TSB.RODS.Data.Repositories;
using static TSB.RODS.Data.Enumerations.Enums;

namespace RODS.Functions.Functions
{
    public class NotificationDetailsFunction
    {
        private readonly ILogger<NotificationDetailsFunction> _logger;
        private readonly NotificationDetailsRepository _notificationDetailsRepository;
        private readonly CassRepository _cassRepository;

        public NotificationDetailsFunction(ILogger<NotificationDetailsFunction> logger, NotificationDetailsRepository notificationDetailsRepository, CassRepository cassRepository)
        {
            _logger = logger;
            _notificationDetailsRepository = notificationDetailsRepository;
            _cassRepository = cassRepository;
        }

        [Function(nameof(GetInvestgationTeamByOccId))]
        [OpenApiOperation(operationId: nameof(GetInvestgationTeamByOccId), tags: ["NotificationDetails"])]
        [OpenApiParameter(name: "occId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(InvestigationTeamVm))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<InvestigationTeamVm> GetInvestgationTeamByOccId([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "notificationdetails/investgationTeam/{occId}")] HttpRequestData req, int occId)

        {
            return await _notificationDetailsRepository.GetInvestgationTeamByOccIdAsync(occId);
        }

        [Function(nameof(GetInvestTeamOtherRPTByOccId))]
        [OpenApiOperation(operationId: nameof(GetInvestTeamOtherRPTByOccId), tags: ["NotificationDetails"])]
        [OpenApiParameter(name: "occId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<InvestTeamOtheRPTVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<List<InvestTeamOtheRPTVm>> GetInvestTeamOtherRPTByOccId([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "notificationdetails/investTeamOtherRPT/{occId}")] HttpRequestData req, int occId)

        {
            return await _notificationDetailsRepository.GetInvestTeamOtherRPTByOccIdAsync(occId);
        }

        [Function(nameof(GetReportTakenByUsers))]
        [OpenApiOperation(operationId: nameof(GetReportTakenByUsers), tags: ["NotificationDetails"])]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<OtherReportsReceivedVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<Individual>> GetReportTakenByUsers([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "notificationdetails/GetReportTakenByUsers")] HttpRequestData req)

        {
            return await _cassRepository.GetReportTakenByUsersAsync();
        }

        [Function(nameof(UpdateNotificationDetailsAsync))]
        [OpenApiOperation(operationId: nameof(UpdateNotificationDetailsAsync), tags: ["NotificationDetails"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(OccurrenceVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateNotificationDetailsAsync([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "notificationdetails")] HttpRequestData req,
        [FromBody] OccurrenceVm occurrence)
        {
            return await _notificationDetailsRepository.UpdateNotifDetailsAsync(occurrence);
        }
    }
}
