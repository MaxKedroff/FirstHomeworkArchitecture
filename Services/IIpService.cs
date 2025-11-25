namespace FirstHomeworkArchitecture.Services
{
    public interface IIpService
    {
        Task<(string ip, string source)> GetPublicIpAsync();
    }
}
