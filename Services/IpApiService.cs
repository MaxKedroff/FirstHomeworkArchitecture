
using System.Text.Json;

namespace FirstHomeworkArchitecture.Services
{
    public class IpApiService : IIpService
    {
        private readonly HttpClient _httpClient;

        public IpApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(string ip, string source)> GetPublicIpAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<JsonElement>("http://ip-api.com/json/");
            var ip = response.GetProperty("query").GetString()!;
            return (ip, "http://ip-api.com/json/");
        }
    }
}
