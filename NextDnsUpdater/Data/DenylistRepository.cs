using Microsoft.EntityFrameworkCore;
using NextDnsUpdater.Data.Models;

namespace NextDnsUpdater.Data;

public class DenylistRepository(DnsDbContext dbContext)
{
    public async Task<IReadOnlyList<deny>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.denylist.AsNoTracking().Include(item => item.schedules).ToListAsync(cancellationToken);

    public async Task<deny> AddAsync(string domain, bool active = true, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(domain);
        var entry = new deny { id = domain.Trim(), active = active };
        dbContext.denylist.Add(entry);
        await dbContext.SaveChangesAsync(cancellationToken);
        return entry;
    }

    public async Task<bool> RemoveAsync(string domain, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(domain);
        var entry = await dbContext.denylist.SingleOrDefaultAsync(item => item.id == domain.Trim(), cancellationToken);
        if (entry is null)
            return false;
        dbContext.denylist.Remove(entry);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
