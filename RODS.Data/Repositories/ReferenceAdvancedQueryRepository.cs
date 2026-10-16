using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace TSB.RODS.Data.Repositories
{
    public class AdvancedQueryRepository
    {
        private readonly ILogger<AdvancedQueryRepository> _logger;
        private readonly IConfiguration _configuration;
        public AdvancedQueryRepository(ILoggerFactory loggerFactory, IConfiguration configuration)
        {
            _logger = loggerFactory.CreateLogger<AdvancedQueryRepository>();
            _configuration = configuration;
        }

        public string GetReportPath()
        {
            var reportPath = _configuration.GetSection("SSRSReportPath").Value;
            var reportName = _configuration.GetSection("ReportName_AdvancedQuery").Value;
            return reportPath + reportName;
        }
    }
}
