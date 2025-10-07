using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Shithead.Shared.Models
{
    public class User
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "Enter a name.")]
        [StringLength(35, MinimumLength = 1, ErrorMessage = "Enter a valid name.")]
        [RegularExpression(@"^[a-zA-Z]*$", ErrorMessage = "Use only letters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Enter an image.")]
        public string Image
        {
            get => string.IsNullOrEmpty(_image) ? "/img/user-stock.jpeg" : _image;
            set => _image = value;
        }
        private string _image;

        [Required]
        [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree to the terms and conditions.")]
        public bool Conditions { get; set; }

        public int GamesPlayed { get; set; }

        public int GamesLost { get; set; }

        public TimeSpan TotalTimePlayed { get; set; }

        public DateTime Created { get; set; }

        public List<int> CardOrder { get; set; }

        public bool IsShitheadAI { get; set; }

        [JsonConstructor]
        public User() { }

        public User(string name, string image) 
        { 
            Id = Guid.NewGuid().ToString();
            Name = name;
            Image = image;
            Conditions = true;

            GamesPlayed = 0;
            GamesLost = 0;

            TotalTimePlayed = new TimeSpan();
            Created = DateTime.UtcNow;
            CardOrder = new List<int>() { 3, 4, 5, 6, 9, 11, 12, 13, 14, 10, 0, 8, 2, 7 };
        }

        public User(string name)
        {
            Id = Guid.NewGuid().ToString();
            Name = name;
            Image = string.Empty;

            GamesPlayed = 0;
            GamesLost = 0;

            TotalTimePlayed = new TimeSpan();
            Created = DateTime.UtcNow;
            CardOrder = new List<int>() { 3, 4, 5, 6, 9, 11, 12, 13, 14, 10, 0, 8, 2, 7 };

            IsShitheadAI = true;
        }
    }
}
