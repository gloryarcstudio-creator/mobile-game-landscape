// Step U700: how long things take in the campaign, all in one place. To have the lands open as soon as the boat is there, as before, make Trips
// empty; to have the first buildings take as long as any, make First empty.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Pace
    {
        // Glory's long timers (12-17): by the prototype's build time 3–4 → 10 min, 5 → 20 min, 6 → 30 min, 7 → 1 h, 10 → 2 h, 12 and more → 4 h
        public static int Build(double time) => time <= 4 ? 600 : time <= 5 ? 1200 : time <= 6 ? 1800 : time <= 7 ? 3600 : time <= 10 ? 7200 : 14400;

        // The first building of its kind, in seconds. A new player had nothing to do for twenty minutes after the first tap
        public static Dictionary<string, int> First = new Dictionary<string, int> { { "house", 60 }, { "lumber", 120 }, { "gather", 180 }, { "songcourt", 300 } };

        // The exploring of a shore, in minutes, in the order the lands open (Voyage.ORDER). Without it all eight lands were open after a quarter of an
        // hour's play. The shipyard's ship needs half the time of the hired boat
        public static int[] Trips = { 10, 30, 60, 120, 240, 240, 360, 480 };
        public static int Trip(int k, bool charter)
        {
            int n = Array.IndexOf(Voyage.ORDER, k); if (n < 0 || n >= Trips.Length) return 0;
            return Trips[n] * 60 / (charter ? 1 : 2);
        }

        // The work at the old places of the archipelago (Core/Mysteries, step U841), in seconds, in the order of its list
        public static int[] Mystery = { 600, 1800, 3600, 7200, 7200, 14400, 14400 };

        // The letters of the neighbours (Core/Neighbours, step U896), in seconds, in the order of its list: when the first one comes, how long the boat is away, how long they are quiet afterwards
        public static int[] LetterFirst = { 0, 1800, 7200 }, LetterTrip = { 7200, 10800, 14400 }; public static int LetterRest = 10800;

        // The player's own flower bed (Core/Ownbed, step U1238), in seconds: until it blooms, and how much sooner for each watering
        public static int Bed = 7200, BedWater = 900;

        // The player helps at a building site (Core/Wallcrew, step U1263), in seconds: each wall they nail together brings its end a twentieth of its time nearer, at least and at most so much, so many times for one building
        public static int HelpLeast = 15, HelpMost = 60, Helps = 3; public static int Help(int whole) => Math.Max(HelpLeast, Math.Min(HelpMost, whole / 20));

        // What a coin buys, in seconds: at a building site and of an expedition. The leisure places of a grown settlement bring some fifteen coins a
        // minute, so at the site's price eight hours at sea would cost three minutes of play
        public static int SiteCoin = 600, TripCoin = 30;
        public static int Coins(int seconds, int each) => Math.Max(1, (seconds + each - 1) / each);
    }
}
