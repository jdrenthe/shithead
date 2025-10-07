namespace Shithead.Shared.Models
{
    public static class TimeSpans
    {
        public static readonly TimeSpan cleanupInterval = TimeSpan.FromMinutes(30);
        public static readonly TimeSpan inactivityThreshold = TimeSpan.FromHours(1);
    }
}
