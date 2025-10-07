using System.Text.Json.Serialization;

namespace Shithead.Shared.Models
{
    public class Player
    {
        public User Details { get; set; }

        public List<Card> HandCards { get; set; }  
        public List<Card> FaceUpCards { get; set; }
        public List<Card> FaceDownCards { get; set; }

        public bool IsReady { get; set; }

        [JsonIgnore]
        public bool IsDone => IsReady && HandCards?.Count == 0 && FaceUpCards?.Count == 0 && FaceDownCards?.Count == 0;

        [JsonConstructor]
        public Player() { }

        public Player(User user)
        {
            Details = user;

            HandCards = [];
            FaceUpCards = [];
            FaceDownCards = [];
        }
    }
}
