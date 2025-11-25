
using System.Text.Json;

namespace FirstHomeworkArchitecture.Services
{
    public class JsonIpService : IIpService
    {
        private readonly HttpClient _httpClient;

        public JsonIpService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(string ip, string source)> GetPublicIpAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<JsonElement>("https://jsonip.com/");
            var ip = response.GetProperty("ip").GetString()!;
            return (ip, "https://jsonip.com/");
        }
    }
}
