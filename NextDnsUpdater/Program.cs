using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NextDnsUpdater;
using NextDnsUpdater.Services;
using NextDnsUpdater.Data;

var services = new ServiceCollection();
services.AddLogging(logging =>
{
    logging.AddProvider(new DailyFileLoggerProvider());
    logging.AddConsole();
});
services.AddDbContext<DnsDbContext>(options =>
    options.UseSqlite(new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder
    { DataSource = Path.Combine(AppContext.BaseDirectory, "dns.db") }.ToString()));
services.AddScoped<DenylistRepository>();
services.AddScoped<AppSettingService>();
services.AddScoped<HttpClient>();
services.AddScoped(provider => new NextDnsService(
    provider.GetRequiredService<HttpClient>(),
    provider.GetRequiredService<AppSettingService>().GetApiKey() ?? "",
    provider.GetRequiredService<ILogger<NextDnsService>>()));
services.AddScoped<DnsUpdater>();


using var provider = services.BuildServiceProvider();
var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger("Application");
try
{
    logger.LogInformation("Application started.");
    using var scope = provider.CreateScope();
    await scope.ServiceProvider.GetRequiredService<DnsDbContext>().Database.EnsureCreatedAsync();
    var updater = scope.ServiceProvider.GetRequiredService<DnsUpdater>();
    await updater.Update();
    logger.LogInformation("Application finished.");
}
catch (Exception ex)
{
    logger.LogError(ex, "Application failed.");
    throw;
}
