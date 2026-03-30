using System.Collections.Generic;

namespace Football.Shared
{
    public class FootballPlayer
    {
        public string Name { get; set; }
        public string Team { get; set; }
        public int Goals { get; set; }
    }

    public static class FootballDataStore
    {
        public static List<FootballPlayer> Players { get; set; } = new List<FootballPlayer>();
    }
}
