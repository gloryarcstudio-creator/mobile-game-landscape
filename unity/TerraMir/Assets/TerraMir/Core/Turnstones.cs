// Ruddy turnstones on the atoll's waterline (step U372), the prototype's updateKms496 (KMS, kmsSite, kmsOk, kmsFree, kmsNext,
// kmsFlush): every 8 s until found, the place is looked for: atoll points (cell middles and quarters) on the mudskippers' wet sand
// with water (.03 under) within .45 one way or another; 3 from the mudskippers, 2.5 from the fiddler crabs, the ghost crabs and the
// hatchlings, 2 from the glowing surf, the sea krait, the coconut crab's palm and crevice, the tropicbirds' nest and the flying
// foxes' palm; the strip is the .1 grid within 1.2 on wet sand (at least 16 points), the water side the mean way to the .1 grid
// points within 1 under the water (at least 10); more strip points first. Five turnstones (chestnut and black backs, white bellies,
// orange legs) run (.5 a second) between strip points .15–.45 apart, peck, and flip one of six shells over (it turns and lies
// upside down 8–12 s). Every 15–22 s (or on Flush()) the flock takes off together (.6 s), swings a loop .7 across at W+.45 over the
// water (.9 out along the water side) and lands on strip points (.6 s). Shown while land 8 is open, the view under 30 and the place
// within 14 of it; it fades in and out. The chronicle and a message on the first flip seen near. Looks only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Turnstones
    {
        public const string CHRON = "kms496";       // «По мокрой кромке атолла бегали камнешарки — пёстрые кулички с оранжевыми лапками — и ловко переворачивали клювом ракушки, чтобы достать того, кто под ними прячется»
        public const string SEEN_T = "Камнешарки переворачивают ракушки!";
        public const double SIZE = 2;               // KMS_S
        public const int N = 5, NS = 6, PH3 = 100;  // KMS_N, KMS_NS; the southern lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.kmsHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Feed, Fly }
        public enum BDoing { Stand, Run, Flip, Peck, Fly }
        public sealed class Bird
        {
            public int Q, Sh = -1; public BDoing St; public double X, Z, Y, H, T, U, Dur, Wph, Pk, Lx, Lz, Ly; public double[] Fr, To;
        }
        public sealed class Shell { public double X, Z, R, Ft, U; public int Fl; }

        // KMS
        public double K, Chk, X, Z, T = 18, U, MaxOff, MaxGap, MinFly = 9, Tt;
        public int Sites, Flips, Pecks, Walks, Flushes, Landings;
        public bool Init, Said;
        public Doing St;
        public double[] Wd = { 1, 0 };
        public List<double[]> P = new List<double[]>();
        public List<Bird> B = new List<Bird>();
        public List<Shell> S = new List<Shell>();
        public readonly int[] Why = new int[5];     // KMS.why: points, wet with water near, off the other scenes, strip, water side
        // drawn while Shown: NBird turnstones at BirdAt [x, y, z, turn about y, about z, about x, size] (Euler YZX); NWing wings on
        // bird WingOf[k], moved (0, .065, WingZ[k]) and turned WingA[k] about x; NShell shells at ShellAt [x, y, z, turn about y, about x,
        // about z, size] (Euler YXZ)
        public bool Shown;
        public int NBird, NWing, NShell;
        public readonly double[][] BirdAt = new double[N][], ShellAt = new double[NS][];
        public readonly int[] WingOf = new int[2 * N];
        public readonly double[] WingZ = new double[2 * N], WingA = new double[2 * N];
        readonly LandShape land; readonly Lands lands; readonly Mudskippers mdk; readonly FiddlerCrabs skr; readonly GhostCrabs ghc; readonly Hatchlings htc;
        readonly GlowingSurf lum; readonly SeaKrait plh; readonly CoconutCrab kkr; readonly Tropicbirds ftn; readonly FlyingFoxes fbt;

        public Turnstones(LandShape land, Lands lands, Mudskippers mdk, FiddlerCrabs skr, GhostCrabs ghc, Hatchlings htc, GlowingSurf lum, SeaKrait plh, CoconutCrab kkr,
            Tropicbirds ftn, FlyingFoxes fbt, int seed = 496)
        {
            this.land = land; this.lands = lands; this.mdk = mdk; this.skr = skr; this.ghc = ghc; this.htc = htc; this.lum = lum; this.plh = plh; this.kkr = kkr; this.ftn = ftn; this.fbt = fbt;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) BirdAt[k] = new double[7];
            for (int k = 0; k < NS; k++) ShellAt[k] = new double[7];
        }

        static readonly double[][] OFF = { new[] { .5, .5 }, new[] { .25, .25 }, new[] { .75, .25 }, new[] { .25, .75 }, new[] { .75, .75 } };

        // kmsSite()
        public bool Site()
        {
            Sites++;
            double bs = 1e9; double[] best = null, bWd = null; List<double[]> bP = null;
            Array.Clear(Why, 0, Why.Length);
            double W0 = LandShape.WATER;
            var Pp = new List<double[]>();
            if (mdk.Init) Pp.Add(new[] { mdk.X, mdk.Z, 3 });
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
                        if (!mdk.Wet(x, z)) continue;
                        bool wa = false;
                        for (int q = 0; q < 8 && !wa; q++) { double a = q * .785; if (land.Underfoot(x + Math.Cos(a) * .45, z + Math.Sin(a) * .45) < W0 - .03) wa = true; }
                        if (!wa) continue;
                        Why[1]++;
                        if (Pp.Any(p => TerraMath.JsHypot(x - p[0], z - p[1]) < p[2])) continue;
                        Why[2]++;
                        var Pw = new List<double[]>(); double wx = 0, wz = 0; int wn = 0;
                        for (int b = -12; b <= 12; b++)
                            for (int a = -12; a <= 12; a++)
                            {
                                double px = x + a * .1, pz = z + b * .1, dd = TerraMath.JsHypot(a, b) * .1;
                                if (dd > 1.2) continue;
                                if (mdk.Wet(px, pz)) Pw.Add(new[] { px, pz });
                                else if (dd <= 1 && land.Underfoot(px, pz) < W0 - .03) { wx += a; wz += b; wn++; }
                            }
                        if (Pw.Count < 16) continue;
                        Why[3]++;
                        if (wn < 10) continue;
                        Why[4]++;
                        double sc = -Pw.Count + .01 * TerraMath.Hash(x * 1.7, z * 2.9);
                        if (sc < bs) { double L = TerraMath.JsHypot(wx, wz); if (L == 0) L = 1; bs = sc; best = new[] { x, z }; bP = Pw; bWd = new[] { wx / L, wz / L }; }
                    }
                }
            if (best == null) { Init = false; return false; }   // «Нет мокрой кромки для камнешарок»
            X = best[0]; Z = best[1]; P = bP; Wd = bWd; B = new List<Bird>(); S = new List<Shell>();
            for (int q = 0; q < 80 && S.Count < NS; q++)
            {
                var p = P[(int)Math.Floor(TerraMath.Hash(q * 1.7, Z) * P.Count) % P.Count];
                if (S.Any(s => TerraMath.JsHypot(s.X - p[0], s.Z - p[1]) < .2)) continue;
                S.Add(new Shell { X = p[0], Z = p[1], R = TerraMath.Hash(q, 4.4) * 6.283 });
            }
            for (int q = 0; q < 80 && B.Count < N; q++)
            {
                var p = P[(int)Math.Floor(TerraMath.Hash(q * 2.3, X) * P.Count) % P.Count];
                if (B.Any(b => TerraMath.JsHypot(b.X - p[0], b.Z - p[1]) < .12)) continue;
                B.Add(new Bird { Q = B.Count, X = p[0], Z = p[1], Y = land.Underfoot(p[0], p[1]), H = TerraMath.Hash(q, 5.1) * 6.283, St = BDoing.Stand, T = .5 + TerraMath.Hash(q, 6.2) * 2, Wph = q });
            }
            if (B.Count < N || S.Count < 3) { Init = false; return false; }   // «Мало места для камнешарок»
            St = Doing.Feed; T = 15 + Rand() * 7; Init = true;
            return true;
        }

        public bool Ok() => Init && lands.LandOpen(8) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // kmsOk

        // kmsFree(B, p): no other bird stands (or runs to) within .1 of p
        bool Free(Bird b, double[] p) => !B.Any(g => g != b && TerraMath.JsHypot((g.To != null ? g.To[0] : g.X) - p[0], (g.To != null ? g.To[1] : g.Z) - p[1]) < .1);

        // kmsNext(B): half the time to an unflipped shell .06–.7 away that no other bird is after, else to a free strip point .15–.45 away
        void Next(Bird b)
        {
            int sh = -1;
            for (int k = 0; k < S.Count; k++)
            {
                var s = S[k];
                if (s.Fl != 0 || B.Any(g => g != b && g.Sh == k)) continue;
                double dd = TerraMath.JsHypot(s.X - b.X, s.Z - b.Z);
                if (dd < .7 && dd > .06) { sh = k; break; }
            }
            if (sh >= 0 && Rand() < .5)
            {
                var s = S[sh]; double a = Math.Atan2(b.Z - s.Z, b.X - s.X);
                b.Sh = sh; b.To = new[] { s.X + Math.Cos(a) * .06, s.Z + Math.Sin(a) * .06 };
            }
            else
            {
                b.Sh = -1;
                var C = P.Where(p => { double dd = TerraMath.JsHypot(p[0] - b.X, p[1] - b.Z); return dd >= .15 && dd <= .45 && Free(b, p); }).ToList();
                if (C.Count == 0) { b.St = BDoing.Stand; b.T = .5; return; }
                b.To = C[(int)Math.Floor(Rand() * C.Count)];
            }
            b.St = BDoing.Run; b.Fr = new[] { b.X, b.Z }; b.U = 0; b.Dur = Math.Max(.15, TerraMath.JsHypot(b.To[0] - b.X, b.To[1] - b.Z) / .5); b.H = Math.Atan2(b.To[1] - b.Z, b.To[0] - b.X); Walks++;
        }

        // kmsFlush() (G.kmsFlush): false with no turnstones («Нет камнешарок») or with the flock already up («Камнешарки уже летят»)
        public bool Flush()
        {
            if (!Init || St != Doing.Feed) return false;
            St = Doing.Fly; U = 0; Flushes++;
            var used = new List<double[]>();
            foreach (var b in B)
            {
                b.Fr = new[] { b.X, b.Y, b.Z }; b.St = BDoing.Fly; b.Sh = -1; b.To = null;
                double[] p = null;
                for (int q = 0; q < 40; q++)
                {
                    var c = P[(int)Math.Floor(Rand() * P.Count)];
                    if (!used.Any(u => TerraMath.JsHypot(u[0] - c[0], u[1] - c[1]) < .12)) { p = c; break; }
                }
                if (p == null) p = P[b.Q % P.Count];
                used.Add(p); b.Lx = p[0]; b.Lz = p[1]; b.Ly = land.Underfoot(p[0], p[1]);
            }
            return true;
        }

        void Hide() { Shown = false; NBird = NWing = NShell = 0; }

        // updateKms496(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(8)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double Kk = K, Sz = SIZE * Kk, W0 = LandShape.WATER;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            double cx = X + Wd[0] * .9, cz = Z + Wd[1] * .9, a0 = Math.Atan2(Z - cz, X - cx);
            if (!Hold)
            {
                Tt += d;
                foreach (var sh in S)
                {
                    if (sh.U > 0) sh.U = Math.Min(1, sh.U + d / .6);
                    if (sh.Fl != 0 && sh.U >= 1 && (sh.Ft -= d) <= 0) { sh.Fl = 0; sh.U = 0; }
                }
                if (St == Doing.Feed) { if ((T -= d) <= 0) Flush(); }
                else
                {
                    U += d;
                    if (U >= 3.6)
                    {
                        St = Doing.Feed; T = 15 + Rand() * 7;
                        foreach (var b in B) { b.X = b.Lx; b.Z = b.Lz; b.Y = b.Ly; b.St = BDoing.Stand; b.T = .3 + Rand(); }
                        Landings++;
                    }
                }
                foreach (var b in B)
                {
                    if (b.Pk > 0) b.Pk = Math.Max(0, b.Pk - d);
                    if (b.St == BDoing.Fly)
                    {
                        double u = U, ea = Math.Min(1, u / .6), A = ea * ea * (3 - 2 * ea), lb = Math.Max(0, Math.Min(1, (u - 3) / .6)), Bq = lb * lb * (3 - 2 * lb), th = a0 + .25 * b.Q + 2.6 * u,
                            ccx = cx + Math.Cos(th) * .7, ccz = cz + Math.Sin(th) * .7, cy = W0 + .45 + .05 * Math.Sin(u * 3 + b.Q);
                        double x1 = b.Fr[0] + (ccx - b.Fr[0]) * A, z1 = b.Fr[2] + (ccz - b.Fr[2]) * A, y1 = b.Fr[1] + (cy - b.Fr[1]) * A, ox = b.X, oz = b.Z;
                        b.X = x1 + (b.Lx - x1) * Bq; b.Z = z1 + (b.Lz - z1) * Bq; b.Y = y1 + (b.Ly - y1) * Bq;
                        if (TerraMath.JsHypot(b.X - ox, b.Z - oz) > 1e-4) b.H = Math.Atan2(b.Z - oz, b.X - ox);
                        b.Wph += d * 24;
                        if (u > .6 && u < 3) MinFly = Math.Min(MinFly, b.Y - W0);
                    }
                    else if (b.St == BDoing.Run)
                    {
                        b.U = Math.Min(1, b.U + d / b.Dur); b.X = b.Fr[0] + (b.To[0] - b.Fr[0]) * b.U; b.Z = b.Fr[1] + (b.To[1] - b.Fr[1]) * b.U; b.Y = land.Underfoot(b.X, b.Z); b.Wph += d * 30;
                        if (b.U >= 1)
                        {
                            b.To = null;
                            if (b.Sh >= 0 && S[b.Sh].Fl == 0) { var sh = S[b.Sh]; b.H = Math.Atan2(sh.Z - b.Z, sh.X - b.X); b.St = BDoing.Flip; b.U = 0; }
                            else { b.St = BDoing.Peck; b.U = 0; b.Sh = -1; }
                        }
                    }
                    else if (b.St == BDoing.Flip)
                    {
                        b.U += d;
                        if (b.U >= .25 && b.Sh >= 0 && S[b.Sh].Fl == 0)
                        {
                            var sh = S[b.Sh]; sh.Fl = 1; sh.U = .001; sh.Ft = 8 + Rand() * 4; Flips++;
                            if (!Said && near && Kk > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                        b.Pk = b.U < .6 ? .15 : 0;
                        if (b.U >= .9) { b.St = BDoing.Peck; b.U = .2; b.Sh = -1; }
                    }
                    else if (b.St == BDoing.Peck)
                    {
                        if (b.U <= .2 && b.Pk == 0) { b.Pk = .3; Pecks++; }
                        b.U += d;
                        if (b.U >= .7) { b.St = BDoing.Stand; b.T = .2 + Rand() * .8; }
                    }
                    else if (b.St == BDoing.Stand) { b.Y = land.Underfoot(b.X, b.Z); if ((b.T -= d) <= 0) Next(b); }
                    if (b.St != BDoing.Fly) { MaxGap = Math.Max(MaxGap, Math.Abs(b.Y - land.Underfoot(b.X, b.Z))); MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(b.X - X, b.Z - Z)); }
                }
            }
            Shown = true;
            int n = 0, nw = 0;
            foreach (var b in B)
            {
                bool fl = b.St == BDoing.Fly;
                double pitch = b.Pk > 0 ? .55 * Math.Sin(Math.PI * (1 - b.Pk / .3)) : (b.St == BDoing.Run ? .05 * Math.Sin(b.Wph) : 0), hop = b.St == BDoing.Run ? .006 * Math.Abs(Math.Sin(b.Wph)) : 0;
                var o = BirdAt[n]; o[0] = b.X; o[1] = b.Y + hop; o[2] = b.Z; o[3] = -b.H; o[4] = fl ? .1 : -pitch; o[5] = 0; o[6] = Sz;
                if (fl)
                {
                    double ph = .3 + .7 * Math.Sin(b.Wph);
                    WingOf[nw] = n; WingZ[nw] = .016; WingA[nw] = -ph; nw++;
                    WingOf[nw] = n; WingZ[nw] = -.016; WingA[nw] = Math.PI + ph; nw++;
                }
                n++;
            }
            int ns = 0;
            foreach (var sh in S)
            {
                double e = sh.Fl != 0 ? sh.U : 0, rot = Math.PI * Math.Min(1, e), lift = .02 * Math.Sin(Math.PI * Math.Min(1, e));
                var o = ShellAt[ns++]; o[0] = sh.X; o[1] = land.Underfoot(sh.X, sh.Z) + lift * Kk + (sh.Fl != 0 && e >= 1 ? .012 * Sz / SIZE : 0); o[2] = sh.Z; o[3] = sh.R; o[4] = rot; o[5] = 0; o[6] = Sz;
            }
            NBird = n; NWing = nw; NShell = ns;
        }
    }
}
