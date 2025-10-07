using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;
using Shithead.Shared.Managers;
using Shithead.Shared.Models;

namespace Shithead.Shared.Services
{
    public class SignalRConnectionService : ISignalRConnectionService
    {
        private readonly NavigationManager? _navigationManager;
        public HubConnection? hubConnection;
        public bool isInitialized;

        private static readonly Lazy<SignalRConnectionService> _instance = new(() => new SignalRConnectionService());
        public static SignalRConnectionService Instance => _instance.Value;  

        private SignalRConnectionService() { }

        public async Task InitializeAsync(string uri)
        {
            if (isInitialized) return;

            hubConnection = new HubConnectionBuilder()
                .WithUrl(uri)
                .WithAutomaticReconnect()
                .WithKeepAliveInterval(TimeSpan.FromSeconds(15))
                .Build();

            hubConnection.Reconnecting += error =>
            {
                Console.WriteLine($"Reconnecting: {error?.Message}");
                return Task.CompletedTask;
            };

            hubConnection.Reconnected += async connectionId =>
            {
                Console.WriteLine($"Reconnected. Connection ID: {connectionId}");

                var groupid = GetGroupIdFromUrl();
                await SendAsync("GetGameState", UserStateManager.User, groupid);
            };

            hubConnection.Closed += error =>
            {
                Console.WriteLine($"Connection closed: {error?.Message}");
                return Task.CompletedTask;
            };

            // Update the game state when a new one is received
            hubConnection.On<GameState>("ReceiveGameState", (gameState) =>
                GameStateManager.UpdateGameState(gameState));

            await hubConnection.StartAsync();
            isInitialized = true;
        }

        public async Task SendAsync(string methodName, params object[] args)
        {
            if (hubConnection == null || hubConnection.State != HubConnectionState.Connected)
                throw new InvalidOperationException("Hub connection is not active.");

            if (args.Length == 1)
                await hubConnection.SendAsync(methodName, args[0]);

            else if (args.Length == 2)
                await hubConnection.SendAsync(methodName, args[0], args[1]);

            else if (args.Length == 3)
                await hubConnection.SendAsync(methodName, args[0], args[1], args[2]);

            else if (args.Length == 4)
                await hubConnection.SendAsync(methodName, args[0], args[1], args[2], args[3]);

            else throw new ArgumentException($"Unsupported number of arguments: {args.Length}");
        }

        public async Task DisposeAsync()
        {
            if (hubConnection == null) return;

            await hubConnection.StopAsync();
            await hubConnection.DisposeAsync();

            hubConnection = null;
            isInitialized = false;
        }

        private string GetGroupIdFromUrl()
        {
            // Get the current URL
            var uri = new Uri(_navigationManager.Uri);

            // Extract the group ID from the path segments (assuming /game/{groupid})
            var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var groupIdIndex = Array.IndexOf(segments, "game") + 1;

            // Return the group ID if it exists
            return groupIdIndex > 0 && groupIdIndex < segments.Length ?
                segments[groupIdIndex] : throw new NullReferenceException("Group id can not be null in the url");
        }
    }
}
