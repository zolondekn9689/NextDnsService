namespace NextDnsUpdater.Data.Models;

public class schedule
{
    public int deny_id { get; set; }
    public TimeOnly pause_start { get; set; }
    public TimeOnly pause_end { get; set; }
}