using Microsoft.Extensions.Hosting;
using Shithead.Shared.Models;

namespace Shithead.Shared.Services
{
    public class GameCleanupService : BackgroundService, IGameCleanupService
    {
        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                await Task.Delay(TimeSpans.cleanupInterval, cancellationToken);
                await CleanupInactiveGames(cancellationToken);
            }
        }

        public Task CleanupInactiveGames(CancellationToken cancellationToken)
        {
            // Check if games map is empty
            if (DictionaryMaps.GamesMap.IsEmpty)
                return Task.CompletedTask;

            foreach (var game in DictionaryMaps.GamesMap)
            {
                // Check for cancellation
                if (cancellationToken.IsCancellationRequested)
                    break;

                if (DictionaryMaps.GamesMap.TryGetValue(game.Key, out var gameState) &&
                    DateTime.UtcNow - gameState.LastActivity > TimeSpans.inactivityThreshold)
                {
                    DictionaryMaps.GamesMap.TryRemove(game.Key, out _);
                    Console.WriteLine($"Removed inactive game: {game.Key}");
                }
            }

            return Task.CompletedTask;
        }
    }
}
