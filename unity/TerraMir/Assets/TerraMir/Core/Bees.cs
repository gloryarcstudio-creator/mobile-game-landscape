// The bees at the beehives (step U167), the prototype's updateBees in summer: in the daytime (the evening short of .55, no rain
// heavier than .4) four bees fly from each beehive out of the fog (decoration 30, 48 bees at most): each to a flower, blossom,
// flower arch, barrel planter, orchard, fruit tree or bush within 3 of its hive and back, in a gentle arc and weaving a little,
// or, with nothing to fly to, in small circles round the hive; each faces the way it flies. Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Bees
    {
        public const int N = 48, HIVE = 30, PER = 4;   // BEE_N, the beehive's decor, bees to a hive in summer (gfxFast: 3)
        public Func<double> Eve;                 // eve
        public Func<double> RainK;               // weather.k while it rains, else 0
        public int Shown;                        // beeMesh.count
        public readonly double[][] At = new double[N][];   // this frame's bees: where (x, y, z), the turn about y
        public readonly List<int> Hives = new List<int>();               // hiveCells
        public readonly List<List<int>> Flowers = new List<List<int>>(); // beeFl: what each hive's bees fly to
        readonly LandShape land; readonly Lands lands;
        readonly List<int> all = new List<int>(), now = new List<int>();   // every beehive; those out of the fog this frame
        int ver = int.MinValue; bool stale;

        public Bees(LandShape land, Lands lands)
        {
            this.land = land; this.lands = lands;
            for (int k = 0; k < N; k++) At[k] = new double[4];
        }

        // refreshObjects' hiveCells (the beehives out of the fog, in cell order) and beeFl for each: again whenever the objects
        // change or a land comes out of the fog (the prototype redoes them in refreshObjects, which both run)
        void Refresh()
        {
            if (land.ObjVersion != ver) { ver = land.ObjVersion; stale = true; all.Clear(); for (int c = 0; c < land.N; c++) if (land.Obj[c] == HIVE) all.Add(c); }
            now.Clear(); foreach (int c in all) if (!lands.Hidden(c)) now.Add(c);
            if (!stale && now.Count == Hives.Count)
            {
                bool same = true;
                for (int k = 0; k < now.Count && same; k++) same = now[k] == Hives[k];
                if (same) return;
            }
            stale = false; Hives.Clear(); Hives.AddRange(now); Flowers.Clear();
            foreach (int c0 in Hives)
            {
                int i = c0 % land.W, j = c0 / land.W; var L = new List<int>();
                for (int y = j - 3; y <= j + 3; y++)
                    for (int x = i - 3; x <= i + 3; x++)
                    {
                        if (!land.Inb(x, y)) continue;
                        int c = land.Idx(x, y), k = land.Obj[c];
                        if (k == 10 || k == 16 || k == 24 || k == 31 || k == Flora.T_ORCHARD || k == Flora.T_FRUIT || k == Flora.T_BUSH) L.Add(c);
                    }
                Flowers.Add(L);
            }
        }

        // a bee's place at time tt: to flower f and back (f < 0: round the hive)
        void Pos(double tt, int f, double hx, double hy, double hz, double sp, double ph, int e, out double x, out double y, out double z)
        {
            if (f >= 0)
            {
                int fi = f % land.W, fj = f / land.W, k = land.Obj[f];
                double fy = land.CurY[f] + (k == Flora.T_ORCHARD || k == Flora.T_FRUIT ? .6 : k == 16 ? .62 : k == Flora.T_BUSH ? .32 : k == 31 ? .46 : .2), u = .5 - .5 * Math.Cos(tt * sp + ph);
                x = hx + (fi + .5 - hx) * u + Math.Sin(tt * 5.3 + ph) * .07;
                y = hy + (fy - hy) * u + Math.Sin(u * Math.PI) * .35 + Math.Sin(tt * 7 + ph) * .03;
                z = hz + (fj + .5 - hz) * u + Math.Cos(tt * 4.7 + ph) * .07;
                return;
            }
            double a = tt * (.9 + e * .2) + ph, r = .3 + .12 * Math.Sin(tt * .7 + e);
            x = hx + Math.Cos(a) * r; y = hy + .12 + Math.Sin(tt * 2 + e) * .08; z = hz + Math.Sin(a) * r;
        }

        // updateBees(dt, t): summer here; the lists follow the objects (refreshObjects)
        public void Update(double t)
        {
            Refresh();
            bool on = (Eve != null ? Eve() : 0) < .55 && !((RainK != null ? RainK() : 0) > .4) && Hives.Count > 0;
            if (!on) { Shown = 0; return; }
            int n = 0;
            for (int q = 0; q < Hives.Count && n < N; q++)
            {
                int c0 = Hives[q], i = c0 % land.W, j = c0 / land.W;
                double hx = i + .5, hz = j + .5, hy = land.CurY[c0] + .32;
                var L = Flowers[q];
                for (int e = 0; e < PER && n < N; e++)
                {
                    double ph = q * 2.1 + e * 1.7, sp = .42 + e * .11;
                    int f = L.Count > 0 ? L[(e * 3 + q) % L.Count] : -1;
                    Pos(t, f, hx, hy, hz, sp, ph, e, out double x, out double y, out double z);
                    Pos(t + .05, f, hx, hy, hz, sp, ph, e, out double x2, out double y2, out double z2);
                    var A = At[n++];
                    A[0] = x + TerraMath.Wdx(x, z); A[1] = y; A[2] = z + TerraMath.Wdz(x, z); A[3] = Math.Atan2(x2 - x, z2 - z);
                }
            }
            Shown = n;
        }
    }
}
