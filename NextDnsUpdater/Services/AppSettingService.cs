using System.Text.Json;

namespace NextDnsUpdater.Services;

public class AppSettingService
{
    public string? GetApiKey()
    {
        var settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        using var settings = JsonDocument.Parse(File.ReadAllText(settingsPath));
        return settings.RootElement.GetProperty("NextDns").GetProperty("ApiKey").GetString();
    }
}