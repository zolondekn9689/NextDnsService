namespace NextDnsUpdater.Data.Models;

public class deny
{
    public int record_id { get; set; }
    public string id { get; set; } = string.Empty;
    public bool active { get; set; }
    public List<schedule> schedules { get; set; } = new List<schedule>();
}