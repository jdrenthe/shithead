using System.Text.Json.Serialization;

namespace Shithead.Shared.Models
{
    public class GameState
    {
        public string GroupId { get; set; }
        public List<Player> Players { get; set; }
        public Deck Deck { get; set; }
        public List<Card> Pile { get; set; }
        public List<Card> Trash { get; set; }
        public int CurrentPlayerIndex { get; set; }
        public DateTime GameStartTime { get; set; }
        public bool IsClockwise { get; set; }
        public SevenState SevenState { get; set; }
        public bool UpdateFriends { get; set; }
        public DateTime LastActivity { get; set; }

        [JsonIgnore]
        public bool IsThereTrash => Trash != null && Trash.Count > 0;

        [JsonIgnore]
        public bool AreAllPlayersReady => Players.All(p => p.IsReady);

        [JsonIgnore]
        public bool IsGameOver => Players?.Count(p => !p.IsDone) <= 1 && IsGameStarted;

        [JsonIgnore]
        public bool IsGameStarted => Players != null ?
            !Players.All(p => p.HandCards.Count() == 0 && p.FaceDownCards.Count() == 0 && p.FaceUpCards.Count() == 0) : false;

        public enum Move
        {
            next,
            previous
        }

        [JsonConstructor]
        public GameState() { }

        public GameState(List<Player>? players = null)
        {
            Players = players == null ? new List<Player>() : players;
            Deck = new Deck();
            Deck.InitializeDeck();

            Pile = new List<Card>();
            CurrentPlayerIndex = 0;

            Trash = new List<Card>();
            SevenState = SevenState.Null;
        }

        #region private

        private void MoveCurrentPlayerIndex(Move move)
        {
            // Determine to move to next or to previous
            bool isClockwise = move == Move.next ? IsClockwise : !IsClockwise;

            do
            {
                // Move to the next player based on the game direction
                CurrentPlayerIndex = (CurrentPlayerIndex + (isClockwise ? 1 : -1) + Players.Count) % Players.Count;
            } while (Players[CurrentPlayerIndex].IsDone);
        }

        private void CanCurrentPlayerPlay()
        {
            if (Pile.Count == 0) return;

            var card = Pile.LastOrDefault(card => card.Value != 8 && card.Value != 0);
            if (card == null) return;

            // Check if current player can play any of there hand cards or face up cards
            var currentPlayer = Players[CurrentPlayerIndex];
            if (currentPlayer.HandCards.Count > 0 &&
                currentPlayer.HandCards.Any(c => card.CanBePlacedOn(c, SevenState))) return;
            else if (currentPlayer.HandCards.Count == 0 &&
                     currentPlayer.FaceUpCards.Count > 0 &&
                     currentPlayer.FaceUpCards.Any(c => card.CanBePlacedOn(c, SevenState))) return;

            // Current player is fooled
            Players[CurrentPlayerIndex].HandCards.AddRange(Pile);
            Pile.Clear();

            // Move back to previous player
            MoveCurrentPlayerIndex(Move.previous);
        }

        private void AddFacedDownCardToHandCard()
        {
            // The current player only has face down cards left
            if (Players[CurrentPlayerIndex].FaceUpCards.Count < 1 &&
                Players[CurrentPlayerIndex].HandCards.Count < 1 &&
                Players[CurrentPlayerIndex].FaceDownCards.Count > 0)
            {
                Players[CurrentPlayerIndex].HandCards.Add(Players[CurrentPlayerIndex].FaceDownCards[0]);
                Players[CurrentPlayerIndex].FaceDownCards.RemoveAt(0);
            }
        }

        private void InitializeCurrentPlayer()
        {
            // Find the player with the lowest card
            var firstPlayer = GetPlayerWithLowestCard(Players);

            // Set the current player index to the first player
            CurrentPlayerIndex = Players.IndexOf(firstPlayer);

            if (Players.Count > 2) DetermineDirection();
        }

        private static Player GetPlayerWithLowestCard(List<Player> players)
        {
            // Custom order
            int[] customOrder = { 3, 4, 5, 6, 9, 10, 11, 12, 13, 14 };

            // Find the player with the lowest card
            return players.OrderBy(p =>
                p.HandCards.Select(card => Array.IndexOf(customOrder, card.Value))
                           .Where(index => index != -1)  // Exclude cards not in custom order
                           .DefaultIfEmpty(int.MaxValue)  // If no valid card, treat as high value
                           .Min())
                .ThenBy(p => p.HandCards.Min(c => c.Suit))
                .First();
        }

        private void DetermineDirection()
        {
            if (Players.Count < 3) throw new Exception("Game direction can't be determined");

            // Find the next two neighboring players
            int leftNeighborIndex = (CurrentPlayerIndex - 1 + Players.Count) % Players.Count;
            int rightNeighborIndex = (CurrentPlayerIndex + 1) % Players.Count;

            // Determine the second player
            var leftNeighbor = Players[leftNeighborIndex];
            var rightNeighbor = Players[rightNeighborIndex];

            var secondPlayer = GetPlayerWithLowestCard([leftNeighbor, rightNeighbor]);
            IsClockwise = secondPlayer.Details.Id == rightNeighbor.Details.Id;
        }

        private bool ShouldClearPile(List<Card> cards)
        {
            // There needs to be a pile to clear it
            if (Pile.Count <= 0)
                return false;

            // If a 10 is placed and there are other cards on the pile, the pile should be cleared
            if (cards.All(c => c.Value == 10))
                return true;

            if (Pile.Count < 4)
                return false;

            // Gets most occurring cards.
            var listOfCards = Pile.GroupBy(c => c.Value)
                            .Select(group => group.ToList())
                            .ToList();

            // Remove all cards that are not 4 of a kind
            listOfCards.RemoveAll(lc => lc.Count < 4);

            // Check if four of a kind
            if (listOfCards.Count > 0)
            {
                foreach (var fourOfAKind in listOfCards)
                {
                    var index = Pile.IndexOf(fourOfAKind[0]);

                    int amountOfTruefourOfAKind = 1;

                    int loopCount = 1;
                    while (loopCount + index < Pile.Count)
                    {
                        // Next card in the list is the same as the first
                        if (Pile[index].Value == Pile[index + loopCount].Value)
                        {
                            amountOfTruefourOfAKind++;
                            loopCount++;

                            continue;
                        }

                        // Next card in the list is transparent
                        if (Pile[index + loopCount].Value == 8 || Pile[index + loopCount].Value == 0)
                        {
                            loopCount++;

                            continue;
                        }

                        // Next card in the list is not transparent or the same as the first card 
                        break;
                    }

                    if (amountOfTruefourOfAKind == 4) return true;
                }
            }

            return false;
        }

        #endregion private

        #region public

        // Deal initial cards to players
        public void DealInitialCards()
        {
            foreach (var player in Players)
            {
                player.HandCards.AddRange(Deck.Draw(3));
                player.FaceDownCards.AddRange(Deck.Draw(3));
                player.FaceUpCards.AddRange(Deck.Draw(3));
            }

            GameStartTime = DateTime.UtcNow;
        }

        public void SetPlayerReady(string playerId)
        {
            var player = GetPlayer(playerId);
            if (player != null) player.IsReady = true;

            if (Players.All(p => p.IsReady)) InitializeCurrentPlayer();
        }

        public void SwapCards(string playerId, int handCardIndex, int faceUpCardIndex)
        {
            var player = GetPlayer(playerId);
            var index = Players.IndexOf(player);

            // Swaps hand cards with faced up card
            var temp = Players[index].HandCards[handCardIndex];
            Players[index].HandCards[handCardIndex] = Players[index].FaceUpCards[faceUpCardIndex];
            Players[index].FaceUpCards[faceUpCardIndex] = temp;
        }

        // Proceed to the next player
        private void NextPlayer()
        {
            if (IsGameOver) return;

            MoveCurrentPlayerIndex(Move.next);

            AddFacedDownCardToHandCard();

            CanCurrentPlayerPlay();
        }

        // Play a card
        public void PlayCards(Player player, List<Card> cards)
        {
            if (player == null) throw new Exception("Player can not be null");
            if (cards == null || cards.Count < 1) throw new Exception("Played cards can not be null");

            var index = Players.IndexOf(player);

            if (Pile.Count == 0 || // Pile is empty so any card can be played
                Pile.All(c => c.Value == 8 || c.Value == 0) || // Pile only has transparent cards
                cards.All(c =>
                {
                    // Makes sure the played cards are compared to the first none transparent card
                    var card = Pile.LastOrDefault(card => card.Value != 8 && card.Value != 0);
                    if (card == null) card = Pile.Last();

                    return card.CanBePlacedOn(c, SevenState);
                })
                // If there is a red and black 7s played
                || cards.Any(c => c.Value == 7 && (c.Suit == Suit.Hearts || c.Suit == Suit.Diamonds)) &&
                   cards.Any(c => c.Value == 7 && (c.Suit == Suit.Spades || c.Suit == Suit.Clubs)))
            {
                foreach (var card in cards)
                {
                    Pile.Add(card);

                    if (Players[index].HandCards.Any(hc => hc.Id == card.Id))
                        Players[index].HandCards.RemoveAll(hc => hc.Id == card.Id);
                    else if (Players[index].FaceUpCards.Any(fuc => fuc.Id == card.Id))
                        Players[index].FaceUpCards.RemoveAll(fuc => fuc.Id == card.Id);
                    else throw new Exception("Card can not be removed from player hand- or faceUp cards");
                }

                // Draws new cards for the player if there is still a deck
                if (Deck.Count > 0 && Players[index].HandCards.Count < 3)
                    Players[index].HandCards.AddRange(Deck.Draw(3 - Players[index].HandCards.Count));

                AddFacedDownCardToHandCard();

                // If the Pile is cleared keep turn at current player
                if (ShouldClearPile(cards))
                {
                    Trash.AddRange(Pile);
                    Pile.Clear();

                    return;
                }

                // Return to the current player to show higher or lower dialog
                if (cards.All(c => c.Value == 7))
                {
                    SevenState = SevenState.Unset;
                    return;
                }

                // When a none 7 or transparent card is played set is higher back to null
                if (SevenState != SevenState.Null && cards.All(c => c.Value != 7 && c.Value != 8 && c.Value != 0))
                    SevenState = SevenState.Null;

                NextPlayer();
            }
            else throw new Exception("Cards can't be played");
        }

        public void SetSevenState(SevenState sevenState)
        {
            SevenState = sevenState;

            AddFacedDownCardToHandCard();
            NextPlayer();
        }

        public Player GetPlayer(string playerId)
        {
            var player = Players.FirstOrDefault(p => p.Details.Id == playerId);
            return player != null ? player : throw new NullReferenceException("Can not find player in game state");
        }

        #endregion public
    }
}
