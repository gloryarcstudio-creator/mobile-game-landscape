// Chimney smoke (step U71), the sources of the prototype's updateSmoke: every .3 s one of the finished houses and the
// bakery that are not under the clouds, picked at random, puffs smoke (2.2..3.1 s of life) from its chimney top: CHIMNEY
// by hkey as hkFill leaves it (evening.json chims), from the building's origin. Houses stand unturned as in the
// prototype; a stilt house turns to the shore and its chimney with it (step U101). Core/Smoke lets the puffs rise and drift.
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

        // CHIMNEY[key]: the chimney top from the building's origin, or null (step U539)
        public double[] Offset(string key) => key != null && chim.TryGetValue(key, out var o) ? o : null;

        // of a building: its own model's (step U680: the island's houses; empty: it has none), else its kind's in the table; or null
        public Func<Building, double[]> Own;
        public double[] Offset(Building b) { var o = Own != null ? Own(b) : null; return o == null ? Offset(Evening.Key(b)) : o.Length < 3 ? null : o; }

        // the chimney tops that smoke now
        public List<double[]> Sources()
        {
            src.Clear();
            foreach (var b in sites.List)
            {
                if (!b.Done || b.Ruin || lands.Hidden(land.Idx(b.I, b.J))) continue;
                var O = Offset(b); if (O == null) continue;
                var m = Evening.Origin(land, b, out double ry);   // a stilt house's chimney turns with it (step U101)
                double rc = Math.Cos(ry), rs = Math.Sin(ry);
                src.Add(new[] { m[0] + O[0] * rc + O[2] * rs, m[1] + O[1], m[2] + O[2] * rc - O[0] * rs });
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
