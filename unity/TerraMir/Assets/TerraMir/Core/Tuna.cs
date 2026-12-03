// A tuna boil off the atoll (step U351), the prototype's updateTun474 (TUN, tunSite, tunOk, tunSplash, tunBoil): each time the
// lagoon's cells change (and while there is none yet), the place is looked for: sea points on a .5 grid within 14 of the lagoon's
// middle that are open sea (as the tropicbirds'), 1 deep or more, 3–7 from the nearest atoll ground over the water (as the
// barracudas'), 3.5 from the spinner dolphins and the sunfish, 3 from the squid, the barracudas and the tropicbirds' dive point, with
// 8 points 1.3 out .8 deep or more; nearest 4.5 from the ground first. Calm 18–26 s (a small splash now and then), then a boil (or
// on Boil(), 6 s): its middle drifts 1.2 along a lane, 30 baitfish spray out of the water in short arcs, six tuna (dark blue
// backs, silver bellies, yellow finlets) circle it with their backs breaking the surface and each leaps clear once (.6 s, .35
// high); splash rings and drops. Shown with the reef, the view under 30 and the place within 14 of it; it fades in and out. The
// chronicle and a message on the first boil seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Tuna
    {
        public const string CHRON = "tun474";       // «У атолла море вдруг закипело: стая тунцов гнала мелкую рыбёшку, и она выпрыгивала из воды»
        public const string SEEN_T = "Тунцы гонят рыбёшку";
        public const double SIZE = 1.4;             // TUN_S
        public const int N = 6, NS = 30, NR = 12, ND = 40;   // TUN_N; baitfish, rings, drops
        public const int SPRAY = 0xf4fbff;          // the rings' (at .75, see-through) and drops' colour (unlit)
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.tunHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Calm, Boil }
        public sealed class Fish { public int Q; public double A, R, W, Lt, Lu = -1, X, Y, Z, H, P, Ph; }
        public sealed class Bait { public double T0, D, Ox, Oz, H; public bool S; }
        public sealed class Ring { public double X, Z, T; public bool Big; }
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz; }

        // TUN
        public double K, X, Z, Dep, Ml, La, T = 12, U, Cx, Cz, MaxOff, MinDep = 9, Tt;
        public int Sites, Boils, Leaps, Jumps, Splashes;
        public bool Init, Said;
        public Doing St;
        public List<Fish> F = new List<Fish>();
        public List<Bait> S = new List<Bait>();
        public List<Ring> R = new List<Ring>();
        public List<Drop> D = new List<Drop>();
        public readonly int[] Why = new int[6];     // TUN.why: points, sea, deep, by the ground, off the other scenes, ring
        // drawn while Shown: NFish tuna at FishAt [x, y, z, turn about y, about z, size] (Euler YZX); NBait baitfish at BaitAt (the
        // same); NRing splash rings at RingAt [x, y, z, size xz, size y]; NDrop drops at DropAt [x, y, z, size]
        public bool Shown;
        public int NFish, NBait, NRing, NDrop;
        public readonly double[][] FishAt = new double[N][], BaitAt = new double[NS][], RingAt = new double[NR][], DropAt = new double[ND][];
        List<int> seen;                             // TUN.ref
        readonly LandShape land; readonly CoralReef krl; readonly Tropicbirds ftn; readonly Barracudas brc; readonly SpinnerDolphins vrt; readonly Sunfish mol; readonly Squid sqd;

        public Tuna(LandShape land, CoralReef krl, Tropicbirds ftn, Barracudas brc, SpinnerDolphins vrt, Sunfish mol, Squid sqd, int seed = 474)
        {
            this.land = land; this.krl = krl; this.ftn = ftn; this.brc = brc; this.vrt = vrt; this.mol = mol; this.sqd = sqd;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) FishAt[k] = new double[6];
            for (int k = 0; k < NS; k++) BaitAt[k] = new double[6];
            for (int k = 0; k < NR; k++) RingAt[k] = new double[5];
            for (int k = 0; k < ND; k++) DropAt[k] = new double[4];
        }

        double Depth(double x, double z) => LandShape.WATER - land.SampleY(x, z);

        // tunSite()
        void Site()
        {
            Sites++;
            double bs = 1e9; double[] best = null;
            Array.Clear(Why, 0, Why.Length);
            var c0 = krl.Lc; var LD = brc.LandPts();
            var P = new List<double[]>();
            if (vrt.Init) P.Add(new[] { vrt.X, vrt.Z, 3.5 });
            if (mol.Init) P.Add(new[] { mol.X, mol.Z, 3.5 });
            if (sqd.Init) P.Add(new[] { sqd.X, sqd.Z, 3 });
            if (brc.Init) P.Add(new[] { brc.X, brc.Z, 3 });
            if (ftn.Init) P.Add(new[] { ftn.Sx, ftn.Sz, 3 });
            for (int b = -28; b <= 28; b++)
                for (int a = -28; a <= 28; a++)
                {
                    double x = c0[0] + a * .5, z = c0[1] + b * .5;
                    if (!land.Inb((int)Math.Floor(x), (int)Math.Floor(z))) continue;
                    Why[0]++;
                    if (!ftn.Sea(x, z)) continue;
                    Why[1]++;
                    double dp = Depth(x, z);
                    if (dp < 1) continue;
                    Why[2]++;
                    double ml = 99; foreach (var p in LD) ml = Math.Min(ml, TerraMath.JsHypot(p[0] - x, p[1] - z));
                    if (ml < 3 || ml > 7) continue;
                    Why[3]++;
                    bool crowd = false; foreach (var p in P) if (TerraMath.JsHypot(x - p[0], z - p[1]) < p[2]) { crowd = true; break; }
                    if (crowd) continue;
                    Why[4]++;
                    bool ok = true;
                    for (int q = 0; q < 8 && ok; q++)
                    {
                        double t = q * .785, px = x + Math.Cos(t) * 1.3, pz = z + Math.Sin(t) * 1.3;
                        if (!land.Inb((int)Math.Floor(px), (int)Math.Floor(pz)) || !ftn.Sea(px, pz) || Depth(px, pz) < .8) ok = false;
                    }
                    if (!ok) continue;
                    Why[5]++;
                    double sc = Math.Abs(ml - 4.5) + .01 * TerraMath.Hash(x * 2.7, z * 1.1);
                    if (sc < bs) { bs = sc; best = new[] { x, z, dp, ml }; }
                }
            if (best == null) { Init = false; return; }   // «Нет места для тунцов»
            X = best[0]; Z = best[1]; Dep = best[2]; Ml = best[3];
            La = TerraMath.Hash(X * .7, Z * .3) * 6.283; St = Doing.Calm; T = 12; R = new List<Ring>(); D = new List<Drop>(); Init = true;
        }

        public bool Ok() => Init && krl.Ok() && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // tunOk

        // tunSplash(x, z, big): a ring and drops (6 for a big one, 2 else)
        void Splash(double x, double z, bool big)
        {
            if (R.Count < NR) R.Add(new Ring { X = x, Z = z, T = 0, Big = big });
            for (int q = 0; q < (big ? 6 : 2) && D.Count < ND; q++)
            {
                double a = Rand() * 6.283, v = .2 + Rand() * .4;
                var p = new Drop { X = x, Y = LandShape.WATER + .01, Z = z, Vx = Math.Cos(a) * v };
                p.Vy = .6 + Rand() * (big ? .9 : .4); p.Vz = Math.Sin(a) * v;
                D.Add(p);
            }
            Splashes++;
        }

        // tunBoil() (G.tunBoil): false when there are no tuna or they are already boiling
        public bool Boil()
        {
            if (!Init) return false;                // «Нет тунцов»
            if (St != Doing.Calm) return false;     // «Тунцы уже здесь»
            St = Doing.Boil; U = 0; Boils++;
            F = new List<Fish>();
            for (int q = 0; q < N; q++)
                F.Add(new Fish { Q = q, A = q * 1.047, R = .4 + .4 * TerraMath.Hash(q * 1.3, Boils), W = (q % 2 != 0 ? 1 : -1) * (1.4 + .3 * TerraMath.Hash(q, Boils * 2.1)), Lt = .8 + q * .8 + Rand() * .4, Lu = -1, Ph = q * 1.7 });
            S = new List<Bait>();
            for (int q = 0; q < NS; q++)
            {
                var s = new Bait { T0 = .3 + Rand() * 5.2 };
                s.D = .35 + Rand() * .3; s.Ox = (Rand() - .5) * 1.4; s.Oz = (Rand() - .5) * 1.4; s.H = Rand() * 6.283;
                S.Add(s);
            }
            return true;
        }

        void Hide() { Shown = false; NFish = NBait = NRing = NDrop = 0; }

        // updateTun474(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!ReferenceEquals(krl.Cells, seen))
            {
                seen = krl.Cells;
                if (krl.Cells.Count == 0) Init = false; else if (!Init) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double Sz = SIZE * K, W0 = LandShape.WATER;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if (St == Doing.Calm)
                {
                    if ((T -= d) <= 0) { T = 18 + Rand() * 8; Boil(); }
                    else if (Rand() < d * .15) { double sx = X + (Rand() - .5) * 1.5, sz = Z + (Rand() - .5) * 1.5; Splash(sx, sz, false); }
                }
                else
                {
                    U += d;
                    double f = U / 6;
                    Cx = X + Math.Cos(La) * 1.2 * (f - .5); Cz = Z + Math.Sin(La) * 1.2 * (f - .5);
                    if (!Said && near && K > .5 && U > 1) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    foreach (var s in S)
                        if (U >= s.T0 && !s.S) { s.S = true; Jumps++; if (Rand() < .4) Splash(Cx + s.Ox * .5, Cz + s.Oz * .5, false); }
                    foreach (var g in F)
                    {
                        g.A += g.W / Math.Max(.3, g.R) * .35 * d;
                        double x = Cx + Math.Cos(g.A) * g.R, z = Cz + Math.Sin(g.A) * g.R;
                        g.H = g.A + (g.W > 0 ? 1.571 : -1.571);
                        if (g.Lu < 0 && U >= g.Lt) { g.Lu = 0; Splash(x, z, true); }
                        if (g.Lu >= 0 && g.Lu < 1)
                        {
                            g.Lu = Math.Min(1, g.Lu + d / .6);
                            double e = g.Lu;
                            g.Y = W0 - .03 + .35 * 4 * e * (1 - e); g.P = Math.Atan2(.35 * 4 * (1 - 2 * e), .8) * .8;
                            if (e >= 1) { Leaps++; Splash(x, z, true); g.Lu = 2; }
                        }
                        else { g.Y = W0 - .065 + .03 * Math.Sin(Tt * 5 + g.Ph); g.P = .15 * Math.Cos(Tt * 5 + g.Ph); }
                        g.X = x; g.Z = z;
                        MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(x - X, z - Z)); MinDep = Math.Min(MinDep, g.Y - land.SampleY(x, z));
                    }
                    if (U >= 6) { St = Doing.Calm; F = new List<Fish>(); S = new List<Bait>(); }
                }
                foreach (var r in R) r.T += d;
                R.RemoveAll(r => !(r.T < 1));
                foreach (var p in D) { p.Vy -= 3 * d; p.X += p.Vx * d; p.Y += p.Vy * d; p.Z += p.Vz * d; }
                D.RemoveAll(p => !(p.Y > W0 - .02));
            }
            Shown = true;
            int n = 0;
            foreach (var g in F) { var o = FishAt[n++]; o[0] = g.X; o[1] = g.Y; o[2] = g.Z; o[3] = -g.H; o[4] = g.P; o[5] = Sz; }
            NFish = n;
            n = 0;
            foreach (var s in S)
            {
                if (U < s.T0 || U > s.T0 + s.D) continue;
                double e = (U - s.T0) / s.D;
                var o = BaitAt[n++];
                o[0] = Cx + s.Ox * .5 + Math.Cos(s.H) * .15 * e; o[2] = Cz + s.Oz * .5 + Math.Sin(s.H) * .15 * e; o[1] = W0 + .12 * 4 * e * (1 - e);
                o[3] = -s.H; o[4] = Math.Atan2(.12 * 4 * (1 - 2 * e), .15); o[5] = K * 1.3;
            }
            NBait = n;
            n = 0;
            foreach (var r in R)
            {
                double sc = K * (r.Big ? .1 + .25 * r.T : .05 + .12 * r.T);
                var o = RingAt[n++];
                o[0] = r.X; o[1] = W0 + .01; o[2] = r.Z; o[3] = sc; o[4] = Math.Max(.05, 1 - r.T) * sc;
            }
            NRing = n;
            n = 0;
            foreach (var p in D) { var o = DropAt[n++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = K; }
            NDrop = n;
        }
    }
}
