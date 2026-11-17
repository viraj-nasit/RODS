using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.Extensions.OpenApi;
using Microsoft.Azure.Functions.Worker.Extensions.OpenApi.Functions;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Abstractions;
using Microsoft.EntityFrameworkCore;
using TSB.RODS.Data;
using TSB.RODS.Data.Core;
using TSB.RODS.Data.OpenAPIs.CASS;
using TSB.RODS.Data.OpenAPIs.TimeReporting;
using TSB.RODS.Data.OpenAPIs.WMM;
using TSB.RODS.Data.Repositories;
using TSB.RODS.Data.Utilities;

var builder = FunctionsApplication.CreateBuilder(args);

// Configure OpenAPI and telemetry.
builder.Services.AddSingleton<IOpenApiHttpTriggerContext, OpenApiHttpTriggerContext>();
builder.Services.AddSingleton<IOpenApiTriggerFunction, OpenApiTriggerFunction>();
builder.Services.AddApplicationInsightsTelemetryWorkerService();
builder.Services.ConfigureFunctionsApplicationInsights();

// Register outbound HTTP clients.
builder.Services.AddHttpClient();
builder.Services.AddHttpClient<SecurityRepository>();
builder.Services.AddHttpClient<ICassServiceClient, CassServiceClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["CassBaseUrl"]
        ?? throw new InvalidOperationException("CassBaseUrl must be configured."));
});
builder.Services.AddTransient(provider =>
    (CassServiceClient)provider.GetRequiredService<ICassServiceClient>());
builder.Services.AddHttpClient<IWMMServiceClient, WMMServiceClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["WmmBaseUrl"]
        ?? throw new InvalidOperationException("WmmBaseUrl must be configured."));
});
builder.Services.AddHttpClient<ITimeReportingServiceClient, TimeReportingServiceClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["TimeReportingBaseUrl"]
        ?? throw new InvalidOperationException("TimeReportingBaseUrl must be configured."));
});

// Configure database access.
var sqlConnection = builder.Configuration.GetConnectionString("RODSAzureDB");
if (string.IsNullOrWhiteSpace(sqlConnection))
{
    throw new InvalidOperationException("Connection string 'RODSAzureDB' must be configured.");
}

builder.Services.AddDbContext<RodsDbContext>(options =>
    options.UseSqlServer(sqlConnection,
        sqlOptions => sqlOptions.EnableRetryOnFailure(3, TimeSpan.FromSeconds(5), null)));

// Register application services and repositories.
builder.Services.AddAutoMapper(_ => { }, typeof(AutoMapperProfile).Assembly);
builder.Services.AddScoped<TSB.RODS.Data.LookupsRepository>();
builder.Services.AddScoped<TSBUser>();
builder.Services.AddScoped<TSB.RODS.Data.Repositories.LookupsRepository>();
builder.Services.AddScoped<TSBUserRepository>();
builder.Services.AddScoped<TSB.RODS.Data.Repositories.OccurrenceRepository>();
builder.Services.AddScoped<BaseRepository>();
builder.Services.AddScoped<TSB.RODS.Data.Repositories.AdministrationRepository>();
builder.Services.AddScoped<AdvancedQueryRepository>();
builder.Services.AddScoped<CassRepository>();
builder.Services.AddScoped<ComponentsRepository>();
builder.Services.AddScoped<CrossingsRepository>();
builder.Services.AddScoped<EnviroConditionRepository>();
builder.Services.AddScoped<InjuriesRepository>();
builder.Services.AddScoped<MedicalIndividualRepository>();
builder.Services.AddScoped<MissingMandatoryRepository>();
builder.Services.AddScoped<NotificationDetailsRepository>();
builder.Services.AddScoped<OccEvacuationRepository>();
builder.Services.AddScoped<ReportsRepository>();
builder.Services.AddScoped<RollingStockRepository>();
builder.Services.AddScoped<SubdivisionRepository>();
builder.Services.AddScoped<SummaryRepository>();
builder.Services.AddScoped<TracksRepository>();
builder.Services.AddScoped<TrainRepository>();
builder.Services.AddScoped<TrespasserRepository>();
builder.Services.AddScoped<Localization>();

await builder.Build().RunAsync();
