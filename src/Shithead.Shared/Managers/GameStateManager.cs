using Shithead.Shared.Models;

namespace Shithead.Shared.Managers
{
    public static class GameStateManager
    {
        public static GameState GameState { get; private set; }

        public static event Action OnChange;

        public static bool IsInitialized => GameState != null;

        private static readonly string Stock = "/img/user-stock.jpeg";

        public static bool OpenHand
        {
            get => _openHand;
            set
            {
                _openHand = value;
                _hand = !value;
                _trash = !value;
            }
        }
        private static bool _openHand;

        public static bool Hand
        {
            get
            {
                if (!_openHand && !_hand && !_trash)
                    _hand = true;

                return _hand;
            }
            set
            {
                _openHand = !value;
                _hand = value;
                _trash = !value;
            }
        }
        private static bool _hand;

        public static bool Trash
        {
            get => _trash;
            set
            {
                _openHand = !value;
                _hand = !value;
                _trash = value;
            }
        }
        private static bool _trash;

        public static Player CurrentPlayer
        {
            get
            {
                return GameState.Players[GameState.CurrentPlayerIndex];
            }
        }

        public static string GameUrl
        {
            get
            {
                return IsInitialized ? $"game/{GameState.GroupId}" :
                    throw new InvalidOperationException("Can not get game url when the game is not initialized");
            }
        }

        public static Player ClientInstance { get; private set; }

        private static void SetClientInstance()
        {
            //TODO: Some how when there is now try catch the loading component will not go away, figure out way this is.
            try
            {
                if (!IsInitialized || !UserStateManager.IsInitialized)
                    throw new InvalidOperationException("Can not get client instance when game or user is not initialized");

                var player = GameState.GetPlayer(UserStateManager.User.Id);
                if (player != null) ClientInstance = player;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
        }

        public static void UpdateGameState(GameState gameState)
        {
            GameState = gameState;

            SetClientInstance();
            NotifyStateChanged();
        }

        private static void NotifyStateChanged() => OnChange?.Invoke();

        public static string GetPlayerImage(string playerId)
        {
            if (!IsInitialized || !UserStateManager.IsInitialized) return Stock;
            if (UserStateManager.User.Id == playerId) return UserStateManager.User.Image;

            var player = GameState.GetPlayer(playerId);
            if (!GameState.IsGameStarted && player != null) return player.Details.Image;

            var friend = UserStateManager.Friends.List.FirstOrDefault(p => p.Id == playerId);
            return friend != null ? friend.Image : Stock;
        }

        public static List<Card> SelectedCards { get; set; } = new();

        public static void ToggleSelectedCard(Card card)
        {
            // TODO: Make check if card is from hand or faced up

            // Prevents selecting a card when swapping 
            if (!IsInitialized && !GameState.AreAllPlayersReady) return;

            // Add card if selected cards are empty or if the card is not yet selected
            if (SelectedCards.Count < 1 ||
                SelectedCards.All(c => c.Value == card.Value && c.Suit != card.Suit))
                SelectedCards.Add(card);

            // Removes card from selected cards
            else if (SelectedCards.Any(c => c.Value == card.Value && c.Suit == card.Suit))
                SelectedCards.RemoveAll(c => c.Value == card.Value && c.Suit == card.Suit);

            // A card with a different value is selected
            else if (SelectedCards.All(c => c.Value != card.Value))
            {
                SelectedCards.Clear();
                SelectedCards.Add(card);
            }

            NotifyStateChanged();
        }
    }
}
