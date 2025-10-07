using Microsoft.AspNetCore.SignalR;
using Shithead.Shared.Models;

namespace Shithead.Server.Hubs
{
    public class GameHub : Hub
    {
        #region private

        private async Task CreateGroup(User user, string groupId)
        {
            var players = new List<Player>() { new(user) };
            var gameState = new GameState(players) { GroupId = groupId };

            DictionaryMaps.GamesMap[groupId] = gameState;

            await Groups.AddToGroupAsync(Context.ConnectionId, groupId);
            await SendGameStateToGroup(groupId, gameState);
        }

        private async Task SendGameStateToGroup(string groupId, GameState gameState) =>
            await Clients.Group(groupId).SendAsync("ReceiveGameState", gameState);

        private async Task SendGameStateToClient(string connectionId, GameState gameState) =>
            await Clients.Client(connectionId).SendAsync("ReceiveGameState", gameState);

        private async Task AddToGroup(string connectionId, string groupId)
        {
            if (!DictionaryMaps.GamesMap.TryGetValue(groupId, out _))
                throw new Exception($"The game width group id {groupId} does not exist");

            // Connection id is already in the map
            if (DictionaryMaps.ConnectionGroupMap.TryGetValue(connectionId, out _))
                return;

            DictionaryMaps.ConnectionGroupMap[connectionId] = groupId;
            await Groups.AddToGroupAsync(connectionId, groupId);
        }

        private async Task RemoveConnectionFromGroupMap(string connectionId)
        {
            // Removes connection id if connection is still in dictionary
            if (DictionaryMaps.ConnectionGroupMap.TryGetValue(connectionId, out _))
            {
                if (!DictionaryMaps.ConnectionGroupMap.TryRemove(connectionId, out var groupId))
                    throw new Exception($"Could not remove connection id from connection group map width connection id: {connectionId}");

                await Groups.RemoveFromGroupAsync(connectionId, groupId);
            }
        }

        #endregion private

        #region public

        public async Task GetGameState(User user, string groupId)
        {
            // The user is about to join the game
            if (!string.IsNullOrEmpty(groupId) &&
                DictionaryMaps.GamesMap.TryGetValue(groupId, out var gameState) &&
                DictionaryMaps.GamesMap[groupId].Players.Any(p => p.Details.Id != user.Id))
            {
                await SendGameStateToClient(Context.ConnectionId, gameState);
                return;
            }

            // The user is already part of the game
            var game = DictionaryMaps.GamesMap.FirstOrDefault(g => g.Value.Players.Any(p => p.Details.Id == user.Id));
            if (game.Key != null && game.Value != null)
            {
                await AddToGroup(Context.ConnectionId, groupId);
                await SendGameStateToClient(Context.ConnectionId, game.Value);

                return;
            }

            await CreateGroup(user, groupId);
        }

        public async Task JoinGame(string groupId, User user)
        {
            if (DictionaryMaps.GamesMap.TryGetValue(groupId, out var gameState))
            {
                if (!gameState.Players.Exists(p => p.Details.Id == user.Id))
                {
                    var player = new Player(user);

                    gameState.Players.Add(player);
                    gameState.UpdateFriends = true;

                    DictionaryMaps.GamesMap[groupId] = gameState;

                    await AddToGroup(Context.ConnectionId, groupId);
                    await SendGameStateToGroup(groupId, gameState);
                }
            }
        }

        public async Task StartGame(string groupId)
        {
            if (DictionaryMaps.GamesMap.TryGetValue(groupId, out var gameState))
            {
                // Deals initial cards
                gameState.DealInitialCards();

                // Remove base64 user images from gameState
                gameState.Players.ForEach(p => p.Details.Image = string.Empty);
                gameState.UpdateFriends = false;

                DictionaryMaps.GamesMap[groupId] = gameState;
                await SendGameStateToGroup(groupId, gameState);
            }
        }

        public async Task SwapCards(string groupId, string playerId, int handCardIndex, int faceUpCardIndex)
        {
            if (DictionaryMaps.GamesMap.TryGetValue(groupId, out var gameState))
            {
                gameState.SwapCards(playerId, handCardIndex, faceUpCardIndex);
                DictionaryMaps.GamesMap[groupId] = gameState;

                await SendGameStateToGroup(groupId, gameState);
            }
        }

        public async Task SetPlayerReady(string groupId, string playerId)
        {
            if (DictionaryMaps.GamesMap.TryGetValue(groupId, out var gameState))
            {
                gameState.SetPlayerReady(playerId);
                DictionaryMaps.GamesMap[groupId] = gameState;

                await SendGameStateToGroup(groupId, gameState);
            }
        }

        public async Task PlayCards(string groupId, string playerId, List<Card> cards)
        {
            if (DictionaryMaps.GamesMap.TryGetValue(groupId, out var gameState))
            {
                var player = gameState.Players.Find(p => p.Details.Id == playerId);
                if (player == null) throw new Exception("Player can not be null when playing cards");

                gameState.PlayCards(player, cards);
                DictionaryMaps.GamesMap[groupId] = gameState;

                await SendGameStateToGroup(groupId, gameState);
            }
        }

        public async Task DecideHigherOrLower(string groupId, string playerId, SevenState sevenState)
        {
            if (DictionaryMaps.GamesMap.TryGetValue(groupId, out var gameState))
            {
                var player = gameState.Players.Find(p => p.Details.Id == playerId);
                if (player == null)
                    throw new Exception("Player can not be null when deciding higher or lower cards");

                gameState.SetSevenState(sevenState);
                DictionaryMaps.GamesMap[groupId] = gameState;

                await SendGameStateToGroup(groupId, gameState);
            }
        }

        public async Task ResignGame(string groupId, string playerId)
        {
            if (DictionaryMaps.GamesMap.TryGetValue(groupId, out var gameState))
            {
                // Reset all cards for players that did not resign
                gameState.Players.ForEach(p =>
                {
                    if (p.Details.Id != playerId)
                    {
                        p.HandCards = new();
                        p.FaceUpCards = new();
                        p.FaceDownCards = new();
                    }
                });

                DictionaryMaps.GamesMap[groupId] = gameState;

                await SendGameStateToGroup(groupId, gameState);
            }
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            // TODO: Optionally perform other actions, like notifying other clients
            // await Clients.Group(groupId).SendAsync("PlayerDisconnected", connectionId);

            await RemoveConnectionFromGroupMap(Context.ConnectionId);

            // Call the base method to ensure SignalR cleans up resources
            await base.OnDisconnectedAsync(exception);
        }

        #endregion public
    }
}
