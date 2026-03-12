using JobsApi.Application;
using JobsApi.Config;
using Microsoft.Extensions.Options;

namespace JobsApi.Infrastructure;

public sealed class AutomationBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly AutomationOptions _options;
    private readonly ILogger<AutomationBackgroundService> _logger;

    public AutomationBackgroundService(
        IServiceProvider serviceProvider,
        IOptions<AutomationOptions> options,
        ILogger<AutomationBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.AutoApplyEnabled)
        {
            _logger.LogInformation("Auto apply desabilitado. Background service não executará.");
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _serviceProvider.CreateScope();
            var automationService = scope.ServiceProvider.GetRequiredService<IJobsAutomationService>();

            try
            {
                var result = await automationService.RunAsync(false, null, stoppingToken);
                _logger.LogInformation("Rodada automática concluída: {Applied} aplicações no modo {Mode}", result.Applied, result.Mode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado durante automação.");
            }

            await Task.Delay(TimeSpan.FromMinutes(_options.IntervalMinutes), stoppingToken);
        }
    }
}
