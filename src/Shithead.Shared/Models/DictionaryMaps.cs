using System.Collections.Concurrent;

namespace Shithead.Shared.Models
{
    public static class DictionaryMaps
    {
        public static ConcurrentDictionary<string, GameState> GamesMap { get; set; } = new();

        public static ConcurrentDictionary<string, string> ConnectionGroupMap { get; set; } = new();
    }
}