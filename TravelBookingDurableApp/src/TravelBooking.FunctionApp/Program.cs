using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices(services =>
    {
        // Add Application Insights telemetry
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();

        // Add logging configuration
        services.Configure<LoggerFilterOptions>(options =>
        {
            // Remove default Application Insights rule
            var toRemove = options.Rules.FirstOrDefault(rule =>
                rule.ProviderName == "Microsoft.Extensions.Logging.ApplicationInsights.ApplicationInsightsLoggerProvider");
            
            if (toRemove != null)
            {
                options.Rules.Remove(toRemove);
            }
        });

        // Register services for dependency injection (SOLID: Dependency Inversion Principle)
        // Add any custom services here if needed
        // Example: services.AddScoped<IPaymentService, PaymentService>();
    })
    .Build();

host.Run();
