// The snails after the rain (step U166), the prototype's updateSnails in summer: once rain heavier than .35 has fallen, and
// while it rains and for 160 s after (not in the first 2 s after it stops), twelve snails creep out on free ground and paths
// round the finished houses (each 2 round a house's corner cell, in a shuffled order), each after its own short delay,
// slowly wandering on its own level, its shell swaying; then they fade and hide. The first time they are fully out goes
// into the chronicle. Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Snail
    {
        public int C;                            // the cell it came out on
        public double X, Z, A, Sp, Ph, K, D;
    }

    public sealed class Snails
    {
        public const int N = 12;                 // SNL
        public const string CHRON = "snail1";    // «После дождя к домам выползли улитки»
        public readonly List<Snail> List = new List<Snail>();
        public Func<double> Rand;                // Math.random
        public Func<bool> Raining;               // weather.cur === 'rain'
        public Func<double> RainK;               // weather.k while it rains, else 0
        public Func<string, bool> ChronOnce;
        public double Wet = 999, K;              // snlWet: how long since heavy rain; snlK: how far out they are
        public int Made;                         // snlN: times they came out
        public int Shown;                        // snlM.count
        // this frame's snails in draw order: where (x, y, z), the turn about y, the size, the length (the shell swaying)
        public readonly double[][] At = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;
        readonly List<int> L = new List<int>();

        public Snails(LandShape land, Lands lands, Construction sites, int seed = 166)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) At[k] = new double[6];
        }

        // freeGround58(c): open level ground
        public bool Free(int c) => land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && !lands.Hidden(c);

        // snailMake(): twelve cells round the finished houses, shuffled
        void Make()
        {
            List.Clear(); L.Clear();
            foreach (var b in sites.List)
            {
                if (b.T != "house" || !b.Done || b.Ruin) continue;
                for (int j = b.J - 2; j <= b.J + 3; j++)
                    for (int i = b.I - 2; i <= b.I + 3; i++)
                    {
                        if (!land.Inb(i, j)) continue;
                        int x = land.Idx(i, j);
                        if (Free(x) || land.Path[x] != 0 && land.Bld[x] == 0 && land.BridgeAt[x] == 0) L.Add(x);
                    }
            }
            for (int k = L.Count - 1; k > 0; k--) { int q = (int)Math.Floor(Rand() * (k + 1)); int v = L[k]; L[k] = L[q]; L[q] = v; }
            for (int k = 0; k < Math.Min(N, L.Count); k++)
            {
                int c = L[k];
                List.Add(new Snail { C = c, X = c % land.W + .2 + Rand() * .6, Z = c / land.W + .2 + Rand() * .6, A = Rand() * 6.283, Sp = .022 + Rand() * .014, Ph = Rand() * 6, K = 0, D = Rand() * 6 });
            }
        }

        // updateSnails(dt, t): summer here
        public void Update(double dt, double t)
        {
            bool raining = Raining != null && Raining();
            if (raining && (RainK != null ? RainK() : 0) > .35) Wet = 0; else Wet += dt;
            bool on = Wet < 160 && (raining || Wet > 2);
            K += ((on ? 1 : 0) - K) * Math.Min(1, dt * .4);
            if (on && List.Count == 0) { Make(); if (List.Count > 0) Made++; }
            if (!on && K < .02) { List.Clear(); Shown = 0; return; }
            int n = 0;
            foreach (var s in List)
            {
                if ((s.D -= dt) > 0) continue;
                s.K = Math.Min(1, s.K + dt * .5);
                s.A += Math.Sin(t * .25 + s.Ph) * .35 * dt;
                double x = s.X + Math.Sin(s.A) * s.Sp * dt, z = s.Z + Math.Cos(s.A) * s.Sp * dt;
                int c = Guide.CellAt(land, x, z);
                if (c < 0 || !(Free(c) || land.Path[c] != 0 && land.Bld[c] == 0) || land.Heights[c] != land.Heights[s.C]) s.A += Math.PI * .6;
                else { s.X = x; s.Z = z; }
                if (n >= N) continue;
                double g = s.K * K, cr = Math.Sin(t * 2 + s.Ph) * .06;
                var A = At[n++];
                A[0] = s.X + TerraMath.Wdx(s.X, s.Z); A[1] = land.StandY(s.X, s.Z); A[2] = s.Z + TerraMath.Wdz(s.X, s.Z);
                A[3] = s.A; A[4] = 2.3 * g; A[5] = 2.3 * g * (1 + cr);
            }
            Shown = n;
            if (n > 0 && K > .7) ChronOnce?.Invoke(CHRON);
        }
    }
}
