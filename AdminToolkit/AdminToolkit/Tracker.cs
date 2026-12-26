using System;
using System.Collections.Generic;

namespace AdminToolkit
{
    public static class Tracker
    {
        public static Dictionary<string, DateTime> PlayerJoinTimes = new Dictionary<string, DateTime>();
    }
}