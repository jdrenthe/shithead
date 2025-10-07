using Microsoft.JSInterop;
using Newtonsoft.Json;
using Shithead.Shared.Models;

namespace Shithead.Shared.Managers
{
    public static class UserStateManager
    {
        public static User User { get; private set; }
        public static Friends Friends { get; private set; }

        private static string UserKey = "Shithead_User";
        private static string FriendsKey = "Shithead_Friends";

        private static bool IsEndGameDataUpdated { get; set; }

        public static event Action OnChange;

        public static bool IsInitialized => User != null && Friends != null;
        public static bool IsDoneInitializing { get; private set; }

        private static void UserStateChanged() => OnChange?.Invoke();

        public static async Task InitializeUserStateManager(IJSRuntime JSRuntime)
        {
            if (IsInitialized) return;

            try
            {
                var userJson = await JSRuntime.InvokeAsync<string>("indexedDbService.getKeyValue", UserKey);
                if (string.IsNullOrEmpty(userJson))
                {
                    Console.WriteLine("Could not get user form indexedDb server");
                    return;
                }

                User? user = JsonConvert.DeserializeObject<User>(userJson);
                if (user == null) throw new Exception("Could not deserialize user");
                User = user;

                var friendsJson = await JSRuntime.InvokeAsync<string>("indexedDbService.getKeyValue", FriendsKey);
                if (string.IsNullOrEmpty(friendsJson)) Friends = new() { List = new List<User>() };
                else
                {
                    Friends? friends = JsonConvert.DeserializeObject<Friends>(friendsJson);
                    Friends = friends != null ? friends : throw new Exception("Could not deserialize friends");
                }

                IsEndGameDataUpdated = false;
            }
            catch (Exception ex) { throw new Exception(ex.Message); }    
            finally
            {
                IsDoneInitializing = true;
                UserStateChanged();
            }
        }

        public static async Task UpdateUser(IJSRuntime JSRuntime, User user)
        {
            try
            {
                var userJson = JsonConvert.SerializeObject(user);
                if (string.IsNullOrEmpty(userJson)) throw new Exception("Could not serialize user");

                await JSRuntime.InvokeVoidAsync("indexedDbService.storeKeyValue", UserKey, userJson);
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
            finally
            {
                User = user;

                await InitializeUserStateManager(JSRuntime);
                UserStateChanged();
            }
        }

        public static async Task UpdateFriends(IJSRuntime JSRuntime)
        {
            try
            {
                var friends = GameStateManager.GameState.Players.Where(p => p.Details.Id != User.Id)
                                                .Select(p => p.Details)
                                                .ToList();

                if (friends == null) return;
                if (Friends.List.Count > 0)
                    Friends.List.RemoveAll(fl => friends.Any(l => l.Id == fl.Id));

                Friends.List.AddRange(friends);

                var friendsJson = JsonConvert.SerializeObject(Friends);
                if (string.IsNullOrEmpty(friendsJson)) throw new Exception("Could not serialize friends");

                await JSRuntime.InvokeVoidAsync("indexedDbService.storeKeyValue", FriendsKey, friendsJson);
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
            finally 
            {
                GameStateManager.GameState.UpdateFriends = false;
                UserStateChanged();
            }
        }

        public static async Task UpdateUserEndGameData(IJSRuntime JSRuntime, Player player)
        {
            if (IsEndGameDataUpdated) return;
            IsEndGameDataUpdated = true;

            User.GamesPlayed++;
            User.TotalTimePlayed += (DateTime.UtcNow - GameStateManager.GameState.GameStartTime);

            if (!player.IsDone) User.GamesLost++;
            await UpdateUser(JSRuntime, User);
        }
    }
}
