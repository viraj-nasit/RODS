using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System.Net;
using TSB.RODS.Data.Models;
using TSB.RODS.Data.Repositories;

namespace RODS.Functions.Functions
{
    public class TracksFunction
    {
        private readonly ILogger<TracksFunction> _logger;
        private readonly TracksRepository _tracksRepository;

        public TracksFunction(ILoggerFactory loggerFactory, TracksRepository tracksRepository)
        {
            _logger = loggerFactory.CreateLogger<TracksFunction>();
            _tracksRepository = tracksRepository;
        }



        [Function(nameof(UpdateTRACK_GEOMETRY))]
        [OpenApiOperation(operationId: nameof(UpdateTRACK_GEOMETRY), tags: ["Tracks"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(TrackGeometryVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public bool UpdateTRACK_GEOMETRY([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "tracks/geometry")] HttpRequestData req,
        [FromBody] TrackGeometryVm tg)
        {
            return _tracksRepository.UpdateTRACK_GEOMETRY(tg.ToEntity());
        }

        [Function(nameof(UpdateRAIL))]
        [OpenApiOperation(operationId: nameof(UpdateRAIL), tags: ["Tracks"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(RailVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public bool UpdateRAIL([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "tracks/rail")] HttpRequestData req,
  [FromBody] RailVm rail)
        {
            return _tracksRepository.UpdateRAIL(rail.ToEntity());
        }

        [Function(nameof(UpdateTIE_PLATE))]
        [OpenApiOperation(operationId: nameof(UpdateTIE_PLATE), tags: ["Tracks"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(TiePlateVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public bool UpdateTIE_PLATE([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "tracks/tie-plate")] HttpRequestData req,
  [FromBody] TiePlateVm tp)
        {
            return _tracksRepository.UpdateTIE_PLATE(tp.ToEntity());
        }

        [Function(nameof(UpdateTRACK))]
        [OpenApiOperation(operationId: nameof(UpdateTRACK), tags: ["Tracks"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(TrackVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public bool UpdateTRACK([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "tracks/track")] HttpRequestData req,
[FromBody] TrackVm track)
        {
            return _tracksRepository.UpdateTRACK(track.ToEntity());
        }

        [Function(nameof(UpdateTRACK_INSPECT))]
        [OpenApiOperation(operationId: nameof(UpdateTRACK_INSPECT), tags: ["Tracks"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(TrackInspectVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public bool UpdateTRACK_INSPECT([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "tracks/track-inspect")] HttpRequestData req,
[FromBody] TrackInspectVm track)
        {
            return _tracksRepository.UpdateTRACK_INSPECT(track.ToEntity());
        }

        [Function(nameof(DeleteTRACK_INSPECT))]
        [OpenApiOperation(operationId: nameof(DeleteTRACK_INSPECT), tags: ["Tracks"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(TrackInspectVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public bool DeleteTRACK_INSPECT([HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "tracks/track-inspect")] HttpRequestData req,
[FromBody] TrackInspectVm track)
        {
            return _tracksRepository.DeleteTRACK_INSPECT(track.ToEntity());
        }


        [Function(nameof(GetTRACK_GEOMETRY))]
        [OpenApiOperation(operationId: nameof(GetTRACK_GEOMETRY), tags: ["Tracks"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(TrackGeometryVm))]
        public async Task<TrackGeometryVm> GetTRACK_GEOMETRY([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "tracks/geometry/{OCC_ID}")] HttpRequestData req,
      int OCC_ID)
        {
            return new TrackGeometryVm(await _tracksRepository.GetTRACK_GEOMETRY(OCC_ID));
        }
        [Function(nameof(GetRAIL))]
        [OpenApiOperation(operationId: nameof(GetRAIL), tags: ["Tracks"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(RailVm))]
        public RailVm GetRAIL([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "tracks/rail/{OCC_ID}")] HttpRequestData req,
      int OCC_ID)
        {
            return new RailVm(_tracksRepository.GetRAIL(OCC_ID));
        }

        [Function(nameof(GetTIE_PLATE))]
        [OpenApiOperation(operationId: nameof(GetTIE_PLATE), tags: ["Tracks"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(TiePlateVm))]
        public TiePlateVm GetTIE_PLATE([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "tracks/tie-plate/{OCC_ID}")] HttpRequestData req,
    int OCC_ID)
        {
            return new TiePlateVm(_tracksRepository.GetTIE_PLATE(OCC_ID));
        }

        [Function(nameof(GetTRACK))]
        [OpenApiOperation(operationId: nameof(GetTRACK), tags: ["Tracks"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(TrackVm))]
        public TrackVm GetTRACK([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "tracks/track/{OCC_ID}")] HttpRequestData req,
   int OCC_ID)
        {
            return new TrackVm(_tracksRepository.GetTRACK(OCC_ID));
        }

        [Function(nameof(GetTRACK_INSPECT))]
        [OpenApiOperation(operationId: nameof(GetTRACK_INSPECT), tags: ["Tracks"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRACK_INSPECT_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(TrackInspectVm))]
        public TrackInspectVm GetTRACK_INSPECT([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "tracks/track-inspect/{OCC_ID}/{TRACK_INSPECT_SEQ}")] HttpRequestData req,
   int OCC_ID, int TRACK_INSPECT_SEQ)
        {
            return new TrackInspectVm(_tracksRepository.GetTRACK_INSPECT(OCC_ID, TRACK_INSPECT_SEQ));
        }

    }
}
