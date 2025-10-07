using System.Text.Json.Serialization;

namespace Shithead.Shared.Models
{
    public class Deck
    {
        public List<Card> Cards { get; set; }

        [JsonIgnore]
        public int Count => Cards != null ? Cards.Count : 0;

        [JsonIgnore]
        private static readonly Random Rng = new();

        [JsonConstructor]
        public Deck() { }

        // Initialize the deck with the required cards
        public void InitializeDeck()
        {
            Cards = new();

            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                // The jokers are added later
                if (suit == Suit.Joker) continue;

                for (int i = 2; i <= 14; i++) // Values from 3 to 14
                    Cards.Add(new Card(i, suit ));
            }

            // Add Jokers (2 of them)
            Cards.Add(new Card(0, Suit.Joker));
            Cards.Add(new Card(0, Suit.Joker));

            // Remove two Tens
            var firstTen = Cards.FirstOrDefault(c => c.Value == 10 && c.Suit == Suit.Diamonds);
            if (firstTen != null) Cards.Remove(firstTen);

            var secondTen = Cards.FirstOrDefault(c => c.Value == 10 && c.Suit == Suit.Clubs);
            if (secondTen != null) Cards.Remove(secondTen);

            // Shuffle the deck
            Shuffle();
        }

        // Shuffle the deck of cards
        public void Shuffle() =>
            Cards = Cards.OrderBy(c => Rng.Next()).ToList();     

        // Draw a card from the deck
        public Card Draw()
        {
            if (Cards.Count == 0) throw new Exception("Can not draw a card if the deck does not have any cards");

            var card = Cards[0];
            Cards.RemoveAt(0);

            return card;
        }

        // Draw multiple cards from the deck
        public List<Card> Draw(int count)
        {
            var drawnCards = new List<Card>();
            for (int i = 0; i < count; i++)
                drawnCards.Add(Draw());
            
            return drawnCards;
        } 
    }
}
