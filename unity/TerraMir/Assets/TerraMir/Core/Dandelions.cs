// Dandelions on the meadow (step U609), the prototype's updateDandelion103: in the first third of the summer, with the camera nearer than 38, white
// clocks stand on fixed places of the free cells within 8 of the view (110 at most), lose their fluff to the wind each at its own moment and fade as
// bald stems by a third of the summer; the spring's yellow flowers come before that and are kept for the prototype's sake. Near the view (nearer than
// 34) the fluff flies off, steadily from a clock that is blowing and a little with each gust from the others, and drifts with the wind for 6..10 s.
// The first time goes in the chronicle, with a message. Looks only: nobody is called, no cell is taken.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Dandelions : ResidentScene
    {
        public const int N = 110;                      // DN_N, DS_N
        protected override string Hook => "dand103";
        public Func<int, int, bool> Rocky = (i, j) => false;   // bbnRock, agmRock: a rock of the baboons or the agamas stands on the cell
        public double Shown, Gust = 1;                 // dnK, dnGust
        public int Live, Made;                         // dnLive, dnSeedN
        sealed class Flower { public int I, J, C; public double X, Z, H, Ry; }
        public sealed class Fluff { public double A = 9, L = 1, X, Y, Z, Ph; }
        readonly List<Flower> flowers = new List<Flower>(); public int Flowers => flowers.Count;
        readonly Fluff[] fluff = new Fluff[N];
        public double Flying(Func<Fluff, double> of) { double a = 0; foreach (var p in fluff) a += of(p); return a; }
        readonly double[] at = new double[16]; double cx = -99, cz = -99; int next;           // dnCx, dnCz, dnSI
        public readonly Part Stem, Yellow, Clock, Seed;

        public Dandelions(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 103) : base(land, lands, sites, folk, seed)
        {
            X = Z = -1e3; for (int k = 0; k < N; k++) fluff[k] = new Fluff();
            Stem = NewPart("rs_dn_stem", N, false); Yellow = NewPart("rs_dn_yellow", N, false); Clock = NewPart("rs_dn_clock", N, false); Seed = NewPart("rs_dn_seed", N, false, 0xffffff, .9);
        }

        static double Clamp(double v) => Math.Max(0, Math.Min(1, v));
        bool Free(int c) => land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && !lands.Hidden(c) && land.Path[c] == 0 && land.Green(c) && (land.Acre == null || !land.Acre.Contains(c));   // freeGround58, off the paths

        void Scan()   // dnScan: ring by ring from the view
        {
            flowers.Clear(); int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            for (int r = 0; r <= 8 && flowers.Count < N; r++)
                for (int j = cj - r; j <= cj + r; j++)
                    for (int i = ci - r; i <= ci + r; i++)
                    {
                        if (Math.Max(Math.Abs(i - ci), Math.Abs(j - cj)) != r || !land.Inb(i, j) || flowers.Count >= N) continue;
                        int c = land.Idx(i, j); if (TerraMath.Hash(i * 3.7 + 11, j * 5.3 + 3) > .42 || !Free(c)) continue;
                        int n = TerraMath.Hash(i + 4.1, j + .7) < .5 ? 3 : 2;
                        for (int q = 0; q < n && flowers.Count < N; q++)
                            flowers.Add(new Flower { I = i, J = j, C = c, X = i + .15 + TerraMath.Hash(i * 1.3 + q, j * 2.9 + 7) * .7, Z = j + .15 + TerraMath.Hash(i * 2.1 + 5, j * 1.7 + q * 3) * .7, H = TerraMath.Hash(i * .9 + q * 7, j * 1.1 + 2), Ry = TerraMath.Hash(i + q, j + 9) * 6.283 });
                    }
        }

        void Blow(double x, double y, double z)   // dnSeed
        {
            var p = fluff[next = (next + 1) % N]; p.A = 0; p.L = 6 + Rand() * 4; p.X = x + (Rand() - .5) * .05; p.Y = y + (Rand() - .5) * .04; p.Z = z + (Rand() - .5) * .05; p.Ph = Rand() * 6.283; Made++;
        }

        public override void Update(double dt, double t)
        {
            foreach (var p in Parts) p.N = 0;
            double sp = 1 + Summer, u = sp < 1.4 ? sp : -1, wa = WindA(), ws = Wind; bool on = u > .24 && u < 1.34 && CamDist() < 38; Shown += ((on ? 1 : 0) - Shown) * Math.Min(1, dt * .8);
            if (Shown < .02) { if (!on) { flowers.Clear(); cx = -99; } }
            else
            {
                if (Math.Abs(CamX() - cx) > 1.5 || Math.Abs(CamZ() - cz) > 1.5) { Scan(); cx = CamX(); cz = CamZ(); }
                bool near = CamDist() < 34 && !Reduced, gust = (Gust -= dt) <= 0; if (gust) Gust = .6 + Rand() * 1.2;
                foreach (var d in flowers)
                {
                    if (!Free(d.C) || Rocky(d.I, d.J)) continue;
                    double g = Clamp((u - .25 - d.H * .05) / .06) * (1 - Clamp((u - 1.28 - d.H * .03) / .04)) * Shown; if (g < .02) continue;
                    double big = g * 1.5, p = Clamp((u - (.6 + d.H * .06)) / .06), left = 1 - Clamp((u - (.74 + d.H * .42)) / .025), sw = Reduced ? 0 : Math.Sin(t * 2.1 + d.H * 9) * .06 * (.4 + ws), tall = big * (.8 + .35 * p);
                    double x = d.X + TerraMath.Wdx(d.X, d.Z), y = land.StandY(d.X, d.Z), z = d.Z + TerraMath.Wdz(d.X, d.Z); M4.Xyz(x, y, z, sw * Math.Cos(wa), d.Ry, sw * Math.Sin(wa), 1, at);
                    M4.Scaled(at, big, tall, big, Stem.Next());
                    if (p < 1) { double w = big * (1 - p * .7); M4.Scaled(at, w, tall, w, Yellow.Next()); }
                    double full = p * left; if (full <= .03) continue;
                    double o = big * (.35 + .65 * full) * p; M4.Scaled(at, o, tall, o, Clock.Next());
                    if (near && p > .95 && (left < 1 && left > 0 && Rand() < dt * 3 || gust && Rand() < .12 * (.3 + ws))) Blow(x, y + .15 * tall, z);
                }
            }
            bool flying = false; foreach (var p in fluff) if (p.A < p.L) { flying = true; break; }
            double vx = Math.Sin(wa) * (.12 + ws * .45), vz = Math.Cos(wa) * (.12 + ws * .45); Live = 0;
            foreach (var p in fluff)
            {
                double sc = 0;
                if (p.A < p.L)
                {
                    Live++; p.A += dt; double e = p.A / p.L; p.X += dt * (vx + Math.Sin(t * 1.3 + p.Ph) * .06); p.Z += dt * (vz + Math.Cos(t * 1.1 + p.Ph) * .06); p.Y += dt * (.11 + Math.Sin(t * 1.7 + p.Ph) * .09 - e * .12);
                    sc = Math.Min(1, Math.Min(p.A * 3, (1 - e) * 4));
                }
                if (flying) M4.Xyz(p.X, p.Y, p.Z, Math.Sin(t + p.Ph) * .4, p.Ph + t * .5, 0, Math.Max(sc * 1.8, .0001), Seed.Next());
            }
            if (Live == 0) Seed.N = 0;
            if (Live > 6 && !Said) { Said = true; if (ChronOnce == null || ChronOnce("dand1")) Say("Ветер несёт пушинки одуванчиков"); }   // «Ветер впервые понёс над лугом пушинки одуванчиков»
        }
    }
}
