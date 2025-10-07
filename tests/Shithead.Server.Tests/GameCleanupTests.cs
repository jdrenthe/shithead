using Microsoft.VisualStudio.TestTools.UnitTesting;
using Shithead.Shared.Models;
using Shithead.Shared.Services;

namespace Shithead.Server.Tests
{
    [TestClass]
    public class GameCleanupTests
    {
        private readonly IGameCleanupService _gameCleanupService;

        public GameCleanupTests()
        {
            _gameCleanupService = new GameCleanupService();
        }

        [TestInitialize]
        public void TestInitialize()
        {
            // Clear the dictionary before each test
            DictionaryMaps.GamesMap.Clear();
        }

        [TestMethod]
        public async Task CleanupInactiveGames_ShouldRemoveInactiveGames()
        {
            // Arrange
            string activeGameId = "activeGame";
            string inactiveGameId = "inactiveGame";

            var activeGame = new GameState { LastActivity = DateTime.UtcNow };
            var inactiveGame = new GameState { LastActivity = DateTime.UtcNow - TimeSpans.inactivityThreshold - TimeSpan.FromMinutes(1) };

            // Add test games to the dictionary
            DictionaryMaps.GamesMap[activeGameId] = activeGame;
            DictionaryMaps.GamesMap[inactiveGameId] = inactiveGame;

            // Act
            await _gameCleanupService.CleanupInactiveGames(CancellationToken.None);

            // Assert
            Assert.IsTrue(DictionaryMaps.GamesMap.ContainsKey(activeGameId), "Active game should not be removed.");
            Assert.IsFalse(DictionaryMaps.GamesMap.ContainsKey(inactiveGameId), "Inactive game should be removed.");
        }

        [TestMethod]
        public async Task CleanupInactiveGames_ShouldNotRemoveActiveGames()
        {
            // Arrange
            string activeGameId = "activeGame";
            var activeGame = new GameState { LastActivity = DateTime.UtcNow };

            // Add only an active game
            DictionaryMaps.GamesMap[activeGameId] = activeGame;

            // Act
            await _gameCleanupService.CleanupInactiveGames(CancellationToken.None);

            // Assert
            Assert.IsTrue(DictionaryMaps.GamesMap.ContainsKey(activeGameId), "Active game should not be removed.");
        }

        [TestMethod]
        public async Task CleanupInactiveGames_ShouldHandleEmptyGamesDictionary()
        {
            // Act
            await _gameCleanupService.CleanupInactiveGames(CancellationToken.None);

            // Assert
            Assert.AreEqual(0, DictionaryMaps.GamesMap.Count, "No games should be present in an empty dictionary.");
        }

        [TestMethod]
        public async Task CleanupInactiveGames_ShouldRespectCancellationToken()
        {
            // Arrange
            string inactiveGameId = "inactiveGame";
            var inactiveGame = new GameState { LastActivity = DateTime.UtcNow - TimeSpans.inactivityThreshold - TimeSpan.FromMinutes(1) };
            DictionaryMaps.GamesMap[inactiveGameId] = inactiveGame;

            using (var cts = new CancellationTokenSource())
            {
                cts.Cancel(); // Cancel before cleanup starts

                // Act
                await _gameCleanupService.CleanupInactiveGames(cts.Token);

                // Assert
                Assert.IsTrue(DictionaryMaps.GamesMap.ContainsKey(inactiveGameId), "Game should not be removed due to cancellation.");
            }
        }
    }
}
