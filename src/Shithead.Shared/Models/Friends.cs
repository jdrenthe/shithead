using System.Text.Json.Serialization;

namespace Shithead.Shared.Models
{
    public class Friends
    {
        public List<User> List { get; set; }

        [JsonConstructor]
        public Friends() { }
    }
}
