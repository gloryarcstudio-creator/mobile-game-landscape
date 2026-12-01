// Chimney smoke (step U71), the sources of the prototype's updateSmoke: every .3 s one of the finished houses and the
// bakery that are not under the clouds, picked at random, puffs smoke (2.2..3.1 s of life) from its chimney top: CHIMNEY
// by hkey as hkFill leaves it (evening.json chims), from the building's origin. Houses stand unturned as in the
// prototype; the stilt houses, which turn to the shore, are not ported. Core/Smoke lets the puffs rise and drift.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Chimneys
    {
        public const double EVERY = .3;
        public Smoke Smoke;
        public int Puffs;
        readonly Dictionary<string, double[]> chim = new Dictionary<string, double[]>();
        readonly List<double[]> src = new List<double[]>();
        readonly Construction sites; readonly LandShape land; readonly Lands lands; readonly Random rnd;
        double smokeT;                                   // smokeT: till the next puff

        public Chimneys(EveningSet set, Construction sites, LandShape land, Lands lands, int seed = 67)
        {
            this.sites = sites; this.land = land; this.lands = lands; rnd = new Random(seed);
            if (set?.chims != null) foreach (var w in set.chims) if (w?.v != null && w.v.Length >= 3) chim[w.k] = w.v;
        }

        public bool Has(string key) => chim.ContainsKey(key);

        // the chimney tops that smoke now
        public List<double[]> Sources()
        {
            src.Clear();
            foreach (var b in sites.List)
            {
                if (!b.Done || b.Ruin || b.Style == "stilt" || lands.Hidden(land.Idx(b.I, b.J))) continue;
                if (!chim.TryGetValue(Evening.Key(b), out var O)) continue;
                var m = Evening.Origin(land, b.I, b.J);
                src.Add(new[] { m[0] + O[0], m[1] + O[1], m[2] + O[2] });
            }
            return src;
        }

        // updateSmoke: a puff from one chimney every .3 s
        public void Update(double dt)
        {
            if ((smokeT -= dt) > 0) return;
            smokeT = EVERY;
            var s = Sources();
            if (s.Count == 0) return;
            var q = s[(int)Math.Floor(rnd.NextDouble() * s.Count)];
            Smoke?.At(q[0], q[1], q[2], 2.2 + rnd.NextDouble() * .9); Puffs++;
        }
    }
}
