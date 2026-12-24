// Mudskippers at the atoll's waterline (step U371), the prototype's updateMdk494 (MDK, mdkWet, mdkSite, mdkOk, mdkHop, mdkPick,
// mdkScare): every 8 s until found, the place is looked for: atoll points (cell middles and quarters) on free shore ground (as the
// glowing surf's) standing .015–.2 over the water, with water (.03 under) within .45 one way or another; 2.5 from the fiddler
// crabs, the ghost crabs and the hatchlings, 2 from the glowing surf, the sea krait, the coconut crab's palm and crevice, the
// tropicbirds' nest and the flying foxes' palm; the wet patch is the .1 grid within .5 on such ground (at least 8 points) and the
// water spots the .1 grid within .8 standing .04–.25 under the water (at least 5); more wet points first. Five mudskippers (olive
// brown with pale spots, big eyes on top, fin legs) sit and skip (.35 s hops to wet points .1–.25 away) every 2–5 s; the two males
// raise a blue sail fin and leap .1 high twice (a display) every 6–10 s. Every 12–18 s (or on Scare()) they all skip into the
// water (.4 s), stay under 3–4 s and skip back out. Shown while land 8 is open, the view under 30 and the place within 14 of it;
// it fades in and out. The chronicle and a message on the first display seen near. Looks only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Mudskippers
    {
        public const string CHRON = "mdk494";       // «На мокром песке у края атолла сидели илистые прыгуны — рыбки, которые ходят по суше на плавниках; самцы подняли синие плавники-паруса и подпрыгивали, красуясь друг перед другом»
        public const string SEEN_T = "Илистые прыгуны красуются на песке";
        public const double SIZE = 2.2;             // MDK_S
        public const int N = 5, PH3 = 100;          // MDK_N; the southern lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.mdkHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Out, In, Back }
        public enum FDoing { Sit, Hop, Under, Show }
        public sealed class Fish
        {
            public int Q; public FDoing St; public double X, Z, Y, H, T, Dt, U, Up = .06, Fin, Jn, Dur; public double[] Fr, To; public bool GoUnder, Going;
        }

        // MDK
        public double K, Chk, X, Z, T = 12, MaxOff, MaxGap, Tt;
        public int Sites, Hops, Displays, Dives, Emerges;
        public bool Init, Said;
        public Doing St;
        public List<double[]> P = new List<double[]>(), Wt = new List<double[]>();
        public List<Fish> F = new List<Fish>();
        public readonly int[] Why = new int[7];     // MDK.why: points, wet, water near, off the other scenes, patch; the most wet points, water spots
        // drawn while Shown: NFish mudskippers at FishAt [x, y, z, turn about y, about z, size] (Euler YZX); NFin sail fins on fish
        // FinOf[k], squashed FinY[k] in y
        public bool Shown;
        public int NFish, NFin;
        public readonly double[][] FishAt = new double[N][];
        public readonly int[] FinOf = new int[2];
        public readonly double[] FinY = new double[2];
        readonly LandShape land; readonly Lands lands; readonly FiddlerCrabs skr; readonly GhostCrabs ghc; readonly Hatchlings htc; readonly GlowingSurf lum;
        readonly SeaKrait plh; readonly CoconutCrab kkr; readonly Tropicbirds ftn; readonly FlyingFoxes fbt;

        public Mudskippers(LandShape land, Lands lands, FiddlerCrabs skr, GhostCrabs ghc, Hatchlings htc, GlowingSurf lum, SeaKrait plh, CoconutCrab kkr, Tropicbirds ftn,
            FlyingFoxes fbt, int seed = 494)
        {
            this.land = land; this.lands = lands; this.skr = skr; this.ghc = ghc; this.htc = htc; this.lum = lum; this.plh = plh; this.kkr = kkr; this.ftn = ftn; this.fbt = fbt;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) FishAt[k] = new double[6];
        }

        // mdkWet(x, z)
        public bool Wet(double x, double z)
        {
            if (!lum.Shore(x, z)) return false;
            double y = land.Underfoot(x, z);
            return y >= LandShape.WATER + .015 && y <= LandShape.WATER + .2;
        }

        static readonly double[][] OFF = { new[] { .5, .5 }, new[] { .25, .25 }, new[] { .75, .25 }, new[] { .25, .75 }, new[] { .75, .75 } };

        // mdkSite()
        public bool Site()
        {
            Sites++;
            double bs = 1e9; double[] best = null; List<double[]> bP = null, bW = null;
            Array.Clear(Why, 0, Why.Length);
            double W0 = LandShape.WATER;
            var Pp = new List<double[]>();
            if (skr.Init) Pp.Add(new[] { skr.X, skr.Z, 2.5 });
            if (ghc.Init) Pp.Add(new[] { ghc.X, ghc.Z, 2.5 });
            if (htc.Init) Pp.Add(new[] { htc.X, htc.Z, 2.5 });
            if (lum.Init) Pp.Add(new[] { lum.Ex, lum.Ez, 2 });
            if (plh.Init) Pp.Add(new[] { plh.X, plh.Z, 2 });
            if (kkr.Init) { Pp.Add(new[] { kkr.P[0], kkr.P[1], 2 }); Pp.Add(new[] { kkr.B[0], kkr.B[1], 2 }); }
            if (ftn.Init) Pp.Add(new[] { ftn.X, ftn.Z, 2 });
            if (fbt.Init) Pp.Add(new[] { fbt.C.X, fbt.C.Z, 2 });
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 8) continue;
                    foreach (var o in OFF)
                    {
                        double x = i + o[0], z = j + o[1];
                        Why[0]++;
                        if (!Wet(x, z)) continue;
                        Why[1]++;
                        bool wa = false;
                        for (int q = 0; q < 8 && !wa; q++) { double a = q * .785; if (land.Underfoot(x + Math.Cos(a) * .45, z + Math.Sin(a) * .45) < W0 - .03) wa = true; }
                        if (!wa) continue;
                        Why[2]++;
                        if (Pp.Any(p => TerraMath.JsHypot(x - p[0], z - p[1]) < p[2])) continue;
                        Why[3]++;
                        var Pw = new List<double[]>(); var Ww = new List<double[]>();
                        for (int b = -8; b <= 8; b++)
                            for (int a = -8; a <= 8; a++)
                            {
                                double px = x + a * .1, pz = z + b * .1, dd = TerraMath.JsHypot(a, b) * .1;
                                if (dd <= .5 && Wet(px, pz)) Pw.Add(new[] { px, pz });
                                else if (dd <= .8) { double y = land.Underfoot(px, pz); if (y < W0 - .04 && y > W0 - .25) Ww.Add(new[] { px, pz }); }
                            }
                        Why[5] = Math.Max(Why[5], Pw.Count); Why[6] = Math.Max(Why[6], Ww.Count);
                        if (Pw.Count < 8 || Ww.Count < 5) continue;
                        Why[4]++;
                        double sc = -Pw.Count + .01 * TerraMath.Hash(x * 1.9, z * 2.3);
                        if (sc < bs) { bs = sc; best = new[] { x, z }; bP = Pw; bW = Ww; }
                    }
                }
            if (best == null) { Init = false; return false; }   // «Нет мокрого песка для илистых прыгунов»
            X = best[0]; Z = best[1]; P = bP; Wt = bW; F = new List<Fish>();
            for (int q = 0; q < 60 && F.Count < N; q++)
            {
                var p = P[(int)Math.Floor(TerraMath.Hash(q * 2.1, X) * P.Count) % P.Count];
                if (F.Any(f => TerraMath.JsHypot(f.X - p[0], f.Z - p[1]) < .1)) continue;
                F.Add(new Fish { Q = F.Count, X = p[0], Z = p[1], H = TerraMath.Hash(q, 1.3) * 6.283, St = FDoing.Sit, T = 1 + TerraMath.Hash(q, 2.2) * 3, Dt = 6 + TerraMath.Hash(q, 3.3) * 4 });
            }
            if (F.Count < N) { Init = false; return false; }   // «Мало места для илистых прыгунов»
            foreach (var f in F) f.Y = land.Underfoot(f.X, f.Z);
            St = Doing.Out; T = 12; Init = true;
            return true;
        }

        public bool Ok() => Init && lands.LandOpen(8) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // mdkOk

        // mdkHop(F, to, dur, up)
        static void Hop(Fish f, double[] to, double dur, double up)
        {
            f.St = FDoing.Hop; f.U = 0; f.Fr = new[] { f.X, f.Y, f.Z }; f.To = to; f.Dur = dur; f.Up = up; f.H = Math.Atan2(to[2] - f.Z, to[0] - f.X);
        }

        // mdkPick(F, r0, r1): a random wet point r0–r1 from the fish that no other fish is on or hopping to (within .09), or null
        double[] Pick(Fish f, double r0, double r1)
        {
            var C = P.Where(p =>
            {
                double dd = TerraMath.JsHypot(p[0] - f.X, p[1] - f.Z);
                return dd >= r0 && dd <= r1 && !F.Any(g => g != f && TerraMath.JsHypot((g.To != null ? g.To[0] : g.X) - p[0], (g.To != null ? g.To[2] : g.Z) - p[1]) < .09);
            }).ToList();
            return C.Count > 0 ? C[(int)Math.Floor(Rand() * C.Count)] : null;
        }

        // mdkScare() (G.mdkScare): false with no mudskippers («Нет илистых прыгунов») or with them already in the water («Прыгуны уже в
        // воде»)
        public bool Scare()
        {
            if (!Init || St != Doing.Out) return false;
            St = Doing.In; T = 3 + Rand(); Dives++;
            foreach (var f in F)
            {
                var w = Wt[0]; double wd = 1e9;
                foreach (var p in Wt) { double dd = TerraMath.JsHypot(p[0] - f.X, p[1] - f.Z) + .05 * Rand(); if (dd < wd) { wd = dd; w = p; } }
                f.Fin = 0; f.Jn = 0; Hop(f, new[] { w[0], LandShape.WATER - .06, w[1] }, .4, .05); f.GoUnder = true; f.Going = true;
            }
            return true;
        }

        void Hide() { Shown = false; NFish = NFin = 0; }

        // updateMdk494(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(8)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if (St == Doing.Out) { if ((T -= d) <= 0) Scare(); }
                else if (St == Doing.In)
                {
                    if (F.All(f => f.St == FDoing.Under) && (T -= d) <= 0)
                    {
                        St = Doing.Back;
                        foreach (var f in F)
                        {
                            var p = Pick(f, 0, .6) ?? P[f.Q % P.Count];
                            f.GoUnder = false; f.Going = true; Hop(f, new[] { p[0], land.Underfoot(p[0], p[1]), p[1] }, .45, .06);
                        }
                        Emerges++;
                    }
                }
                else if (St == Doing.Back) { if (F.All(f => f.St == FDoing.Sit)) { St = Doing.Out; T = 12 + Rand() * 6; } }
                foreach (var f in F)
                {
                    if (f.St == FDoing.Hop)
                    {
                        f.U = Math.Min(1, f.U + d / f.Dur); double g = f.U;
                        f.X = f.Fr[0] + (f.To[0] - f.Fr[0]) * g; f.Z = f.Fr[2] + (f.To[2] - f.Fr[2]) * g; f.Y = f.Fr[1] + (f.To[1] - f.Fr[1]) * g + f.Up * 4 * g * (1 - g);
                        if (g >= 1)
                        {
                            f.X = f.To[0]; f.Z = f.To[2]; f.Y = f.To[1]; f.To = null;
                            if (f.Going && f.GoUnder) f.St = FDoing.Under; else { f.St = FDoing.Sit; f.T = 2 + Rand() * 3; Hops++; }
                            f.Going = false; f.GoUnder = false;
                        }
                    }
                    else if (f.St == FDoing.Sit && St == Doing.Out)
                    {
                        f.Y = land.Underfoot(f.X, f.Z);
                        if (f.Q < 2 && (f.Dt -= d) <= 0) { f.Dt = 6 + Rand() * 4; f.St = FDoing.Show; f.U = 0; f.Jn = 0; Displays++; }
                        else if ((f.T -= d) <= 0) { var p = Pick(f, .1, .25); if (p != null) Hop(f, new[] { p[0], land.Underfoot(p[0], p[1]), p[1] }, .35, .05); else f.T = 1; }
                    }
                    else if (f.St == FDoing.Show)
                    {
                        f.U += d; f.Fin = Math.Min(1, f.U / .3); double gy = land.Underfoot(f.X, f.Z);
                        if (f.U > .4 && f.U < 1.6) { double g = ((f.U - .4) % .6) / .6; f.Y = gy + .1 * 4 * g * (1 - g); } else f.Y = gy;
                        if (f.U >= 2)
                        {
                            f.St = FDoing.Sit; f.Fin = 0; f.T = 1 + Rand() * 2;
                            if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                    }
                    if (f.St == FDoing.Sit || f.St == FDoing.Show) MaxGap = Math.Max(MaxGap, Math.Abs(f.Y - (f.St == FDoing.Sit ? land.Underfoot(f.X, f.Z) : f.Y)));
                    MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(f.X - X, f.Z - Z));
                }
            }
            Shown = true;
            int n = 0, nd = 0; double tt = Tt;
            foreach (var f in F)
            {
                double bob = f.St == FDoing.Sit ? .004 * Math.Sin(tt * 5 + f.Q) : 0, yy = f.Y + .015 * S + bob * S;
                var o = FishAt[n]; o[0] = f.X; o[1] = yy; o[2] = f.Z; o[3] = -f.H; o[4] = f.St == FDoing.Hop ? .25 : .08; o[5] = S;
                if (f.Fin > 0 && nd < 2) { FinOf[nd] = n; FinY[nd] = f.Fin; nd++; }
                n++;
            }
            NFish = n; NFin = nd;
        }
    }
}
