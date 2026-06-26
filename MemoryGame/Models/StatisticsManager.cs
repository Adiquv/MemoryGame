using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace MemoryGame.Models
{
    public class StatisticsManager
    {
        private const string FileName = "statistics.json";
        public List<GameSession> Sessions { get; private set; } = new List<GameSession>();

        public void Load()
        {
            if (File.Exists(FileName))
            {
                var json = File.ReadAllText(FileName);
                Sessions = JsonConvert.DeserializeObject<List<GameSession>>(json) ?? new List<GameSession>();
            }
        }

        public void Save()
        {
            var json = JsonConvert.SerializeObject(Sessions, Formatting.Indented);
            File.WriteAllText(FileName, json);
        }

        public void AddSession(GameSession session)
        {
            session.SessionNumber = Sessions.Count + 1;
            Sessions.Add(session);
            Save();
        }
    }
}