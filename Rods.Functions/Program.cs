//using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.OpenApi.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using TSB.RODS.Data;
//using Microsoft.Identity.Web;

JsonSerializerSettings jss = new JsonSerializerSettings
{
    ContractResolver = new DefaultContractResolver()
};


var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults(worker => worker.UseNewtonsoftJson(jss))
    .ConfigureOpenApi()
    .ConfigureServices(services =>
    {
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();
        services.AddHttpClient<SecurityRepository>();
        services.AddDbContext<RodsDbContext>(
            o => o.UseSqlServer(Environment.GetEnvironmentVariable("RODSDB_CONNECTION_STRING"),
            builder =>
            {
                builder.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
            }));

        #region Repositories
        services.AddScoped<LookupsRepository>();
        #endregion

    })
    .Build();

host.Run();
