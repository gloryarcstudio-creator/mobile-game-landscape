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

        public Func<List<double[]>> Others;              // step U987: the tops of the neighbours' chimneys, on the drawn map; null: none

        // the chimney tops that smoke now
        public List<double[]> Sources()
        {
            src.Clear();
            foreach (var b in sites.List)
            {
                if (!b.Done || b.Ruin || lands.Hidden(land.Idx(b.I, b.J))) continue;
                var O = Offset(b); if (O == null) continue;
                var m = Evening.Origin(land, b, out double ry, sites);   // a stilt house's chimney turns with it (step U101), and the shipyard's (step U920)
                double rc = Math.Cos(ry), rs = Math.Sin(ry);
                src.Add(new[] { m[0] + O[0] * rc + O[2] * rs, m[1] + O[1], m[2] + O[2] * rc - O[0] * rs });
            }
            if (Others != null) src.AddRange(Others()); return src;
        }

        // Step U723: with soft smoke a puff now and then from any roof looks like a stray cloud. So the chimneys nearest to where the player looks smoke steadily, by
        // turns, and not all of them: a stove burns for a while and rests for a while; in the evening all burn. Off: the page's way.
        public bool Steady; public Func<double> CamX, CamZ, Eve = () => 0;
        public const int AT_ONCE = 6; public const double EACH = .42, NEAR = 24, BURNS = 150;
        readonly List<double[]> burning = new List<double[]>(); int turn; double clock;
        public static bool Burns(int i, int j, double clock) => TerraMath.Hash(i * 3 + 1, j * 5 + (int)(clock / BURNS + TerraMath.Hash(j, i)) * 7) < .6;

        // the chimneys that smoke now, the nearest first
        public List<double[]> Burning()
        {
            burning.Clear(); double cx = CamX(), cz = CamZ(); bool all = Eve() > .3;
            foreach (var q in Sources()) if ((q[0] - cx) * (q[0] - cx) + (q[2] - cz) * (q[2] - cz) < NEAR * NEAR && (all || Burns((int)q[0], (int)q[2], clock))) burning.Add(q);
            burning.Sort((a, b) => ((a[0] - cx) * (a[0] - cx) + (a[2] - cz) * (a[2] - cz)).CompareTo((b[0] - cx) * (b[0] - cx) + (b[2] - cz) * (b[2] - cz)));
            if (burning.Count > AT_ONCE) burning.RemoveRange(AT_ONCE, burning.Count - AT_ONCE); return burning;
        }

        void Smoulder(double dt)
        {
            clock += dt; if ((smokeT -= dt) > 0) return; smokeT += EACH / AT_ONCE; if (smokeT < 0) smokeT = 0; if (turn == 0) Burning();
            if (turn < burning.Count) { var q = burning[turn]; Smoke?.At(q[0] + (rnd.NextDouble() - .5) * .05, q[1] + .02, q[2] + (rnd.NextDouble() - .5) * .05, 3 + rnd.NextDouble() * 1.2); Puffs++; } turn = (turn + 1) % AT_ONCE;
        }

        // updateSmoke: a puff from one chimney every .3 s
        public void Update(double dt)
        {
            if (Steady) { Smoulder(dt); return; }
            if ((smokeT -= dt) > 0) return;
            smokeT = EVERY;
            var s = Sources();
            if (s.Count == 0) return;
            var q = s[(int)Math.Floor(rnd.NextDouble() * s.Count)];
            Smoke?.At(q[0], q[1], q[2], 2.2 + rnd.NextDouble() * .9); Puffs++;
        }
    }
}
