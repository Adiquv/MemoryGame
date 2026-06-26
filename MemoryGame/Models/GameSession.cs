using System;

namespace MemoryGame.Models
{
    public class GameSession
    {
        public int SessionNumber { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public TimeSpan Duration => (EndTime ?? DateTime.Now) - StartTime;
        public int TotalCardOpens { get; set; }
        public bool IsEarlyTerminated { get; set; }
        public string GameMode { get; set; }
        public int CardCount { get; set; }
    }
}