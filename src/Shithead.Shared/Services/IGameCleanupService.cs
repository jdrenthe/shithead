namespace Shithead.Shared.Services
{
    public interface IGameCleanupService
    {
        Task CleanupInactiveGames(CancellationToken cancellationToken);
    }
}
