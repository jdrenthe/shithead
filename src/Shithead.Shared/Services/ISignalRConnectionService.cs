namespace Shithead.Shared.Services
{
    public interface ISignalRConnectionService
    {
        Task InitializeAsync(string uri);
        Task SendAsync(string methodName, params object[] args);
        Task DisposeAsync();
    }
}
