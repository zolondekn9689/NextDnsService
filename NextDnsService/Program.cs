using NextDnsService;
using NextDnsService.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHttpClient("NextDns", (services, client) =>
{
    var apiKey = services.GetRequiredService<IConfiguration>()["apiKey"];
    if (string.IsNullOrWhiteSpace(apiKey))
        throw new InvalidOperationException("The NextDNS apiKey configuration setting is required.");

    client.BaseAddress = new Uri("https://api.nextdns.io/");
    client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false })
.AddTypedClient<ProfileService>()
.AddTypedClient<AnalyticsService>()
.AddTypedClient<DomainListService>()
.AddTypedClient<BlocklistService>()
.AddTypedClient<ParentalControlService>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "NextDNS Service v1"));
    app.MapGet("/", () => Results.Redirect("/swagger/index.html")).ExcludeFromDescription();
}

app.MapControllers();
app.Run();
