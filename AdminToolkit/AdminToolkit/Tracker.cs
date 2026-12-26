using System;
using System.Collections.Generic;

namespace AdminToolkit
{
    public static class Tracker
    {
        public static Dictionary<string, DateTime> PlayerJoinTimes = new Dictionary<string, DateTime>();

        // Kills made by each player in the current round
        public static Dictionary<string, int> Kills = new Dictionary<string, int>();
    }
}