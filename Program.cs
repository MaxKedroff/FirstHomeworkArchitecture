using FirstHomeworkArchitecture.Services;
using System.Net.Http;
var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables();
var type = builder.Configuration["TYPE"]?.ToLower();

builder.Services.AddHttpClient("ip_client", client =>
{
    client.BaseAddress = type switch
    {
        "jsonip" => new Uri("https://jsonip.com/"),
        "ipapi" => new Uri("http://ip-api.com/"),
        _ => throw new InvalidOperationException("TYPE должен быть 'ipapi' или 'jsonip'")
    };
});

builder.Services.AddScoped<IIpService>(sp =>
{
    var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
    var httpClient = httpClientFactory.CreateClient("ip_client"); 

    return type switch
    {
        "jsonip" => new JsonIpService(httpClient),
        "ipapi" => new IpApiService(httpClient),
        _ => throw new InvalidOperationException("Некорректное значение TYPE")
    };
});

builder.Services.AddControllers();


var app = builder.Build();

app.UseAuthorization();
app.MapControllers();

app.Run();
