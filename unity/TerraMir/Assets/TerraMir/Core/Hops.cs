// Hopscotch chalk (step U103), the prototype's hops: the squares a child chalks on the cell where it plays hopscotch
// (hopDraw), turned a quarter at a time by the cell's hash, eight at most, the oldest going first; the first ones go into
// the chronicle (hop1) and are told, later ones are told now and then near the camera. updateHops: the chalk shows up while
// a child hops on it (k toward 1 at .8 a second), the rain washes it off in ten seconds, chalk older than 200 s fades in
// forty, and a decoration or a building on its cell rubs it out at once (v540 has no snow to cover it). Look gives what
// hopM draws.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Hops
    {
        public const int MAX = 8;
        public const string CHRON = "hop1";   // «Дети впервые расчертили мелом классики»
        public const string TOAST = "Дети чертят мелом классики";

        public sealed class Hop { public int C; public double A, K, Age; }

        public readonly List<Hop> List = new List<Hop>();
        public int N;                          // hopN: how many were chalked
        public Func<string, bool> ChronOnce;
        public Func<int, bool> NearCam;
        public Func<double, bool> Rain;        // weather.cur==='rain'&&weather.k>over
        public event Action<string, float> Toast;
        readonly LandShape land; readonly Lands lands; readonly Random rnd;

        public Hops(LandShape land, Lands lands, int seed = 103) { this.land = land; this.lands = lands; rnd = new Random(seed); }

        public Hop Find(int c) => List.Find(q => q.C == c);

        // hopDraw(c)
        public Hop Draw(int c)
        {
            if (List.Count >= MAX) List.RemoveAt(0);
            int i = c % land.W, j = c / land.W;
            var d = new Hop { C = c, A = Math.Floor(TerraMath.Hash(i + 2, j + 7) * 4 + .5) * Math.PI / 2 };
            List.Add(d); N++;
            bool first = ChronOnce != null && ChronOnce(CHRON);
            if (first || NearCam != null && NearCam(c) && rnd.NextDouble() < .3) Toast?.Invoke(TOAST, 3f);
            return d;
        }

        // updateHops(dt): used(c) tells whether a child hops there now
        public void Update(double dt, Func<int, bool> used)
        {
            bool wash = Rain != null && Rain(.3);
            for (int q = List.Count - 1; q >= 0; q--)
            {
                var d = List[q];
                d.Age += dt;
                d.K = used != null && used(d.C) ? Math.Min(1, d.K + dt * .8) : d.K - dt * (wash ? 1 / 10.0 : d.Age > 200 ? 1 / 40.0 : 0);
                if (land.Obj[d.C] != 0 || land.Bld[d.C] != 0) d.K -= dt;
                if (d.K <= 0 && d.Age > 2) List.RemoveAt(q);
            }
        }

        // what hopM draws: the cell's middle (warped) just above the ground, turned a, grey-white as bright as .85 k
        public bool Look(Hop d, out double x, out double y, out double z, out double b)
        {
            x = y = z = b = 0;
            if (d.K <= .01 || lands.Hidden(d.C)) return false;
            int i = d.C % land.W, j = d.C / land.W;
            x = i + .5 + TerraMath.Wdx(i + .5, j + .5); y = land.StandY(i + .5, j + .5) + .014; z = j + .5 + TerraMath.Wdz(i + .5, j + .5);
            b = .85 * Math.Min(1, d.K);
            return true;
        }
    }
}
