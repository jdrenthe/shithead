using System.Text.Json.Serialization;

namespace Shithead.Shared.Models
{
    public class Card
    {
        public string Id { get; set; }
        public int Value { get; set; } // Represents the card value
        public Suit Suit { get; set; } // Represents the card suit

        [JsonIgnore]
        public string Symbol =>
            Suit == Suit.Clubs ? "♣" :
            Suit == Suit.Diamonds ? "♦" :
            Suit == Suit.Hearts ? "♥" :
            Suit == Suit.Spades ? "♠" : 
            Suit == Suit.Joker ? "✪" :
            throw new Exception("Symbol need a Suit");

        [JsonIgnore]
        public string StringValue =>
            Value == 0 ? "J" :
            Value == 11 ? "J" :
            Value == 12 ? "Q" :
            Value == 13 ? "K" :
            Value == 14 ? "A" :
            Value.ToString();

        [JsonConstructor]
        public Card() { }

        public Card(int value, Suit suit)
        {
            Id = Guid.NewGuid().ToString();
            Value = value;
            Suit = suit;
        }

        // Check if a card can be placed on top of another card based on the rules
        public bool CanBePlacedOn(Card otherCard, SevenState sevenState)
        {
            // When higher or lower is called 
            if (sevenState != SevenState.Unset && sevenState != SevenState.Null)
            {
                return
                    sevenState == SevenState.Higher && otherCard.Value >= 7 || otherCard.Value == 0 ? true :
                    sevenState == SevenState.Higher && otherCard.Value < 7 ? false :

                    sevenState == SevenState.Lower && otherCard.Value <= 7 || otherCard.Value == 8 ? true :
                    sevenState == SevenState.Lower && otherCard.Value > 7 ? false : 
                    
                    throw new Exception("When seven state is not unset or null a bool needs to be returned");
            }

            if (otherCard.Value == 2 || otherCard.Value == 8 || otherCard.Value == 0) return true;

            if (otherCard.Value == 7)
            {
                return
                    // Red seven on red card
                    (this.Suit == Suit.Hearts || this.Suit == Suit.Diamonds) &&
                    (otherCard.Suit == Suit.Hearts || otherCard.Suit == Suit.Diamonds) ? true :

                    // Black seven on black card
                    (this.Suit == Suit.Clubs || this.Suit == Suit.Spades) &&
                    (otherCard.Suit == Suit.Clubs || otherCard.Suit == Suit.Spades) ? true :false;
            }

            // Can be placed on lower or equal value cards
            if (this.Value <= otherCard.Value) return true;

            return false;
        }
    }
}
