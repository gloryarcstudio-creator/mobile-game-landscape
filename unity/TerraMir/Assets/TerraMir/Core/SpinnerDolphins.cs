// Spinner dolphins off the atoll (step U345), the prototype's updateVrt468 (VRT, vrtPos, vrtSite, vrtOk, vrtLeap, vrtSplash): each
// time the lagoon's cells change (and while there is none yet), the place is looked for: sea points on a .5 grid within 12 of the
// lagoon's middle that are open sea (as the tropicbirds'), .8 deep or more, 2.5–6 from the nearest atoll ground over the water (as
// the barracudas'), 3 from the barracudas and the squid, 2.5 from the seahorses, the clam, the sea krait's rocks and the
// tropicbirds' dive point, where the 12 points of a loop (an ellipse 1.5 by 1, turned 0, 45, 90 or 135 degrees) are all sea .6 deep
// or more; nearest 4 from the ground first. Four dolphins follow the loop (.45 a second, spaced), their fins cutting the surface,
// each rolling up to breathe every 2.5–4 s (its back over the water .6 s). Every 7–11 s (or on Leap()) one leaps: a 1.1 s arc .6
// high, spinning three turns about its body, then a splash ring and drops. Shown while the atoll is open, the view under 30 and the
// place within 14 of it; it fades in and out. The chronicle and a message on the first spin seen near. Looks and sound.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class SpinnerDolphins
    {
        public const string CHRON = "vrt468";       // «У атолла стайка дельфинов-вертунов играла в волнах, и один выпрыгнул и закрутился волчком в воздухе»
        public const string SEEN_T = "Дельфин-вертун крутится в прыжке";
        public const double SIZE = 1.3;             // VRT_S
        public const int N = 4, NR = 4, NP = 24;    // dolphins, splash rings, drops
        public const int SPRAY = 0xf4fbff;          // the rings' (at .8) and drops' colour
        static readonly double[] TURNS = { 0, .785, 1.571, 2.356 };
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.vrtHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Jump { public double T; public bool Sp, Up; }
        public sealed class Dolphin { public int Q; public double U, Off, Bt, B, X, Y, Z, H, Roll, P; public Jump L; }
        public sealed class Ring { public double X, Z, T; public bool Big; }
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz; }

        // VRT
        public double K, X, Z, Dep, Ml, Ry, Lt = 7, MaxY = -9, MinDep = 9, Tt;
        public int Sites, Leaps, Spins, Splashes, Breaths;
        public bool Init, Said;
        public List<Dolphin> D = new List<Dolphin>();
        public List<Ring> R = new List<Ring>();
        public List<Drop> P = new List<Drop>();
        public readonly int[] Why = new int[6];     // VRT.why: points, sea, deep, from the ground, off the other scenes, a loop
        // drawn while Shown: NBody dolphins at BodyAt [x, y, z, turn about x, about y, about z, size] (Euler YZX); NRing rings at
        // RingAt [x, y, z, size x, y, z]; NDrop drops at DropAt [x, y, z, size]
        public bool Shown;
        public int NBody, NRing, NDrop;
        public readonly double[][] BodyAt = new double[N][], RingAt = new double[NR][], DropAt = new double[NP][];
        List<int> seen;                             // VRT.ref
        readonly LandShape land; readonly Lands lands; readonly CoralReef krl; readonly Tropicbirds ftn; readonly Barracudas brc; readonly Squid sqd;
        readonly Seahorses kon; readonly GiantClam trd; readonly SeaKrait plh;

        public SpinnerDolphins(LandShape land, Lands lands, CoralReef krl, Tropicbirds ftn, Barracudas brc, Squid sqd, Seahorses kon, GiantClam trd, SeaKrait plh, int seed = 468)
        {
            this.land = land; this.lands = lands; this.krl = krl; this.ftn = ftn; this.brc = brc; this.sqd = sqd; this.kon = kon; this.trd = trd; this.plh = plh;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) BodyAt[k] = new double[7];
            for (int k = 0; k < NR; k++) RingAt[k] = new double[6];
            for (int k = 0; k < NP; k++) DropAt[k] = new double[4];
        }

        // vrtPos(u, ry, x, z): the loop's point at u
        public static double[] Pos(double u, double ry, double x, double z)
        {
            double c = Math.Cos(ry), s = Math.Sin(ry), a = 1.5 * Math.Cos(u), b = 1 * Math.Sin(u);
            return new[] { x + a * c - b * s, z + a * s + b * c };
        }

        bool In(double x, double z) => land.Inb((int)Math.Floor(x), (int)Math.Floor(z));

        // vrtSite()
        void Site()
        {
            Sites++;
            double bs = 1e9; double[] best = null;
            Array.Clear(Why, 0, Why.Length);
            var c0 = krl.Lc; var LD = brc.LandPts();
            var O = new List<double[]>();
            if (brc.Init) O.Add(new[] { brc.X, brc.Z, 3 });
            if (sqd.Init) O.Add(new[] { sqd.X, sqd.Z, 3 });
            if (kon.Init) O.Add(new[] { kon.X, kon.Z, 2.5 });
            if (trd.Init) O.Add(new[] { trd.X, trd.Z, 2.5 });
            if (plh.Init) O.Add(new[] { plh.X, plh.Z, 2.5 });
            if (ftn.Init) O.Add(new[] { ftn.Sx, ftn.Sz, 2.5 });
            for (int b = -24; b <= 24; b++)
                for (int a = -24; a <= 24; a++)
                {
                    double x = c0[0] + a * .5, z = c0[1] + b * .5;
                    if (!In(x, z)) continue;
                    Why[0]++;
                    if (!ftn.Sea(x, z)) continue;
                    Why[1]++;
                    double dp = LandShape.WATER - land.SampleY(x, z);
                    if (dp < .8) continue;
                    Why[2]++;
                    double ml = 99; foreach (var p in LD) ml = Math.Min(ml, TerraMath.JsHypot(p[0] - x, p[1] - z));
                    if (ml < 2.5 || ml > 6) continue;
                    Why[3]++;
                    bool crowd = false; foreach (var p in O) if (TerraMath.JsHypot(x - p[0], z - p[1]) < p[2]) { crowd = true; break; }
                    if (crowd) continue;
                    Why[4]++;
                    double got = -1;
                    foreach (double ry in TURNS)
                    {
                        bool ok = true;
                        for (int q = 0; q < 12 && ok; q++)
                        {
                            var p = Pos(q * .5236, ry, x, z);
                            if (!In(p[0], p[1]) || !ftn.Sea(p[0], p[1]) || LandShape.WATER - land.SampleY(p[0], p[1]) < .6) ok = false;
                        }
                        if (ok) { got = ry; break; }
                    }
                    if (got < 0) continue;
                    Why[5]++;
                    double sc = Math.Abs(ml - 4) + .01 * TerraMath.Hash(x * 2.3, z * 1.9);
                    if (sc < bs) { bs = sc; best = new[] { x, z, dp, ml, got }; }
                }
            if (best == null) { Init = false; return; }   // «Нет места для дельфинов»
            X = best[0]; Z = best[1]; Dep = best[2]; Ml = best[3]; Ry = best[4];
            D = new List<Dolphin>();
            for (int q = 0; q < N; q++) D.Add(new Dolphin { Q = q, U = q * .55 + (q > 1 ? .2 : 0), Off = q % 2 != 0 ? .12 : -.12, Bt = 1 + q * .9 });
            R = new List<Ring>(); P = new List<Drop>(); Lt = 7; Init = true;
        }

        public bool Ok() => lands.LandOpen(8) && Init && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // vrtOk

        // vrtLeap() (G.vrtLeap): false when there are no dolphins or none is free
        public bool Leap()
        {
            if (!Init) return false;                // «Нет дельфинов»
            var f = D.Find(g => g.L == null && g.B <= 0);
            if (f == null) return false;            // «Дельфины заняты»
            f.L = new Jump();
            return true;
        }

        // vrtSplash(x, z, big)
        void Splash(double x, double z, bool big)
        {
            if (R.Count < NR) R.Add(new Ring { X = x, Z = z, T = 0, Big = big });
            for (int q = 0; q < (big ? 10 : 4) && P.Count < NP; q++)
            {
                double a = Rand() * 6.283, v = .3 + Rand() * .5;
                var p = new Drop { X = x, Y = LandShape.WATER + .01, Z = z, Vx = Math.Cos(a) * v * .5 };
                p.Vy = .9 + Rand() * .8 * (big ? 1 : .5); p.Vz = Math.Sin(a) * v * .5;
                P.Add(p);
            }
            Splashes++;
        }

        // updateVrt468(dt, t)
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
            if (!(K > 0) || !Init) { Shown = false; NBody = NRing = NDrop = 0; return; }
            double S = SIZE * K, W0 = LandShape.WATER;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if ((Lt -= d) <= 0) { Lt = 7 + Rand() * 4; Leap(); }
                foreach (var f in D)
                {
                    f.U += .45 / 1.25 * d;
                    var p = Pos(f.U, Ry, X, Z); var p2 = Pos(f.U + .02, Ry, X, Z);
                    double h = Math.Atan2(p2[1] - p[1], p2[0] - p[0]), nx = -Math.Sin(h), nz = Math.Cos(h);
                    f.X = p[0] + nx * f.Off; f.Z = p[1] + nz * f.Off; f.H = h; f.Roll = 0;
                    if (f.L != null)
                    {
                        f.L.T += d; double s = Math.Min(1, f.L.T / 1.1);
                        f.Y = W0 - .05 + .6 * 4 * s * (1 - s); f.P = Math.Atan2(.6 * 4 * (1 - 2 * s), 1.25 * .45 * 1.1) * .7; f.Roll = s * 6.283 * 3;
                        if (!f.L.Sp && s > .5)
                        {
                            f.L.Sp = true; Spins++;
                            if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                        if (!f.L.Up) { f.L.Up = true; Splash(f.X, f.Z, false); }
                        if (s >= 1) { f.L = null; Leaps++; Splash(f.X, f.Z, true); if (near) Tone?.Invoke(180, .18, .03, "sine", -60, 0); f.B = 1.5; }
                    }
                    else
                    {
                        f.Bt -= d;
                        if (f.Bt <= 0 && f.B <= 0) { f.B = .6; f.Bt = 2.5 + Rand() * 1.5; Breaths++; }
                        if (f.B > 0) f.B = Math.Max(0, f.B - d);
                        bool up = f.B > 0 && f.B <= .6;
                        double w = up ? Math.Sin(Math.PI * (1 - f.B / .6)) : 0;
                        f.Y = W0 - .04 + .07 * w; f.P = .25 * Math.Cos(Math.PI * (1 - f.B / .6)) * (up ? 1 : 0);
                    }
                    MaxY = Math.Max(MaxY, f.Y - W0); MinDep = Math.Min(MinDep, f.Y - land.SampleY(f.X, f.Z));
                }
                foreach (var r in R) r.T += d;
                R.RemoveAll(r => !(r.T < 1));
                foreach (var p in P) { p.Vy -= 3 * d; p.X += p.Vx * d; p.Y += p.Vy * d; p.Z += p.Vz * d; }
                P.RemoveAll(p => !(p.Y > W0 - .02));
            }
            Shown = true;
            int n = 0;
            foreach (var f in D)
            {
                if (n >= N) break;
                var o = BodyAt[n++];
                o[0] = f.X; o[1] = f.Y; o[2] = f.Z; o[3] = f.Roll; o[4] = -f.H; o[5] = f.P; o[6] = S;
            }
            NBody = n; n = 0;
            foreach (var r in R)
            {
                if (n >= NR) break;
                double sc = K * (r.Big ? .12 + .3 * r.T : .08 + .18 * r.T); var o = RingAt[n++];
                o[0] = r.X; o[1] = W0 + .01; o[2] = r.Z; o[3] = sc; o[4] = Math.Max(.05, 1 - r.T) * sc; o[5] = sc;
            }
            NRing = n; n = 0;
            foreach (var p in P)
            {
                if (n >= NP) break;
                var o = DropAt[n++];
                o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = K;
            }
            NDrop = n;
        }
    }
}
