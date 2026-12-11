namespace NextDnsUpdater.Models;

public class Profile
{
    // ValueKind = Object : "{"id":"b75947","fingerprint":"fp8e0432e7c273803f","role":"owner","name":"Julies"}"
    
    public string id { get; set; } = string.Empty;
    
    public string fingerprint { get; set; } = string.Empty;
    
    public string role { get; set; } = string.Empty;
    
    public string name { get; set; } = string.Empty;
}