// Puddles after the rain (step U83), the prototype's makePuddles, updatePuddles and pudAt: in hard rain (k > .5) up to
// eight puddles come on level ground (the cell and its eight neighbours at one height, no decoration, building, bridge
// or stairs, off the map's edge) on the paths or round the houses, three cells apart at least; they grow .07 a second
// while it rains and dry in 85 s once it stops, and go with the ground they lie on. Drawn flat, rippling in the rain.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Puddles
    {
        public const int PUD_N = 10;                     // drawn at most
        public const int COLOR = 0x6d9fb8;               // MeshLambertMaterial, opacity .72
        public const string CHRON = "pud1";              // «После дождя дети впервые прыгали по лужам»

        public sealed class Puddle { public int C; public double X, Z, S, Sx, Sz, R; }

        public readonly List<Puddle> List = new List<Puddle>();
        public Func<bool> RainNow;                       // rainNow(): it rains hard

        readonly LandShape land; readonly Lands lands; readonly Construction sites;
        readonly Random rnd;

        public Puddles(LandShape land, Lands lands, Construction sites, int seed = 103)
        {
            this.land = land; this.lands = lands; this.sites = sites; rnd = new Random(seed);
        }

        public bool Wet => RainNow != null && RainNow();

        // pudAt(c): how far the puddle there has grown, 0 when there is none
        public double At(int c) { foreach (var p in List) if (p.C == c) return p.S; return 0; }

        public Puddle Find(int c) { foreach (var p in List) if (p.C == c) return p; return null; }

        // pudCell(c) (decC, the seasonal piece by the hall, is not ported)
        public bool Cell(int c)
        {
            if (land.Heights[c] < 2 || land.Obj[c] != 0 || land.Bld[c] != 0 || lands.Hidden(c) || land.BridgeAt[c] != 0 || land.StairCell[c] != 0) return false;
            int i = c % land.W, j = c / land.W;
            if (i < 1 || j < 1 || i >= land.W - 1 || j >= land.H - 1) return false;
            for (int b = j - 1; b <= j + 1; b++)
                for (int a = i - 1; a <= i + 1; a++)
                    if (land.Heights[land.Idx(a, b)] != land.Heights[c]) return false;
            return true;
        }

        // makePuddles()
        public void Make()
        {
            var hs = sites.List.FindAll(b => b.T == "house" && b.Done && !lands.Hidden(land.Idx(b.I, b.J)));
            var L = new List<int>();
            for (int c = 0; c < land.N; c++)
            {
                if (!Cell(c)) continue;
                int i = c % land.W, j = c / land.W;
                if (land.Path[c] != 0 || hs.Exists(b => i >= b.I - 3 && i <= b.I + 4 && j >= b.J - 3 && j <= b.J + 4)) L.Add(c);
            }
            for (int k = L.Count - 1; k > 0; k--) { int q = (int)Math.Floor(rnd.NextDouble() * (k + 1)); int x = L[k]; L[k] = L[q]; L[q] = x; }
            foreach (int c in L)
            {
                if (List.Count >= 8) break;
                int i = c % land.W, j = c / land.W;
                if (List.Exists(p => Math.Abs(p.C % land.W - i) + Math.Abs(p.C / land.W - j) < 3)) continue;
                List.Add(new Puddle
                {
                    C = c, X = i + .5 + (TerraMath.Hash(i + 3, j) - .5) * .2, Z = j + .5 + (TerraMath.Hash(i, j + 3) - .5) * .2, S = 0,
                    Sx = .62 + TerraMath.Hash(i + 9, j) * .2, Sz = .5 + TerraMath.Hash(i, j + 9) * .2, R = TerraMath.Hash(i + 1, j + 1) * 3.14
                });
            }
        }

        // updatePuddles(dt, t): the growing and drying (20 s in winter: v540 keeps the seasons off)
        public void Update(double dt)
        {
            bool wet = Wet;
            if (wet && List.Count == 0) Make();
            for (int k = List.Count - 1; k >= 0; k--)
            {
                var p = List[k];
                if (land.Obj[p.C] != 0 || land.Bld[p.C] != 0 || land.Heights[p.C] < 2 || lands.Hidden(p.C)) { List.RemoveAt(k); continue; }
                p.S = wet ? Math.Min(1, p.S + dt * .07) : p.S - dt / 85;
                if (p.S <= 0 && !wet) List.RemoveAt(k);
            }
        }

        // how wide it is drawn, and its ripple in the rain
        public static double Grow(double s) => Math.Max(.001, Math.Min(1, s * 1.3));
        public static double Ripple(bool wet, double t, double r) => wet ? 1 + Math.Sin(t * 9 + r * 7) * .03 : 1;
    }
}
