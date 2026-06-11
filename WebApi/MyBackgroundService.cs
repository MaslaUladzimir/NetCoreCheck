using Microsoft.Extensions.Options;
using WebApi.Configuration;

namespace WebApi
{
    public class MyBackgroundService : BackgroundService
    {
        private readonly ILogger<MyBackgroundService> _logger;
        private readonly IOptionsMonitor<ConfigurableOptions> _options;

        public MyBackgroundService(
            ILogger<MyBackgroundService> logger,
            IOptionsMonitor<ConfigurableOptions> options,
            IOptions<SecretOptions> secretsOptions)
        {
            _logger = logger;
            _options = options;


            _logger.LogInformation("Secrets are: {0}, {1}", secretsOptions.Value?.ServiceApiKey, secretsOptions.Value?.ConnectionString);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Service starting. Config value: {Value}", _options.CurrentValue.CompanyName);

            // do your work here
            while (!stoppingToken.IsCancellationRequested)
            {
                await DoSomethingAsync(stoppingToken);
            }
        }

        private async Task DoSomethingAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Doing something...");
            _logger.LogInformation("In progress work. Config value: {Value}", _options.CurrentValue.CompanyName);
            await Task.Delay(10000, stoppingToken);
        }
    }
}
