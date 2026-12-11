using Microsoft.Extensions.Logging;
using NextDnsUpdater.Data;
using NextDnsUpdater.Services;

namespace NextDnsUpdater;

public class DnsUpdater(NextDnsService service, DenylistRepository repo, ILogger<DnsUpdater> logger)
{
    public async Task Update()
    {
        logger.LogInformation("DNS update started.");

        var denyListBook = await repo.GetAllAsync();
        
        
        var profiles = await service.GetProfilesAsync();
        var blacklist = await service.GetBlacklistAsync(profiles[0].id);
        var denyList = await service.GetDenylistAsync(profiles[0].id);

        
        
        
        // Update behavior will use the NextDNS service when it is implemented.
        logger.LogInformation("DNS update finished.");
    }
}
