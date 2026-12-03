// A sailfish off the atoll (step U355), the prototype's updateSlf478 (SLF, slfSite, slfPath, slfOk, slfSplash, slfLeap): each time
// the lagoon's cells change (and while there is none yet), the place is looked for: sea points on a .5 grid within 15 of the
// lagoon's middle that are open sea (as the tropicbirds'), 1 deep or more, 3–7.5 from the nearest atoll ground over the water (as
// the barracudas'), 3.5 from the spinner dolphins and the sunfish, 4 from the tuna and the shearwaters, 3 from the squid, the
// barracudas and the tropicbirds' dive point, with 8 points 1.8 out .8 deep or more; nearest 5 from the ground first. The sailfish
// (dark blue back, silver belly, long bill, forked tail) swims a figure eight (1.6 by .9, turned along its lane) just under the
// surface, its tall blue sail (dark spots) up out of the water with little rings in its wake; every 6–9 s it folds the sail and
// cruises .08 deeper for 3–4 s; every 10–15 s (or on Leap()) it leaps clear (.9 s, .5 high, its head shaking) with splashes (rings,
// drops). Shown with the reef, the view under 30 and the place within 14 of it; it fades in and out. The chronicle and a message on
// the first leap seen near. Looks and sound.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Sailfish
    {
        public const string CHRON = "slf478";       // «У атолла над водой поднимался синий парус: это рыба-парусник кружила у самой поверхности, а потом выпрыгнула из моря, тряхнув длинным носом»
        public const string SEEN_T = "Парусник выпрыгнул из воды";
        public const double SIZE = 1.6;             // SLF_S
        public const int NR = 14, ND = 40;          // rings, drops
        public const int SPRAY = 0xf4fbff;          // the rings' (at .75, see-through) and drops' colour (unlit)
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.slfHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, slide, delay)

        public enum Doing { Sail, Fold, Leap }
        public sealed class Ring { public double X, Z, T; public bool Big; }
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz; }

        // SLF
        public double K, X, Z, Dep, Ml, La, Th, T = 7, Lt = 8, U, SailK = 1, Dy, X1, Y1, Z1, H, P, Rl, Wt, MaxOff, MinDep = 9, MaxSail, Tt;
        public int Sites, Leaps, Folds, Splashes;
        public bool Init, Said;
        public Doing St;
        public List<Ring> R = new List<Ring>();
        public List<Drop> D = new List<Drop>();
        public readonly int[] Why = new int[6];     // SLF.why: points, sea, deep, by the ground, off the other scenes, ring
        // drawn while Shown: the fish at BodyAt [x, y, z, turn about y, about z, about x, size] (Euler YZX); its sail on it, moved
        // (0, .02, 0) and its height times SailAt; NRing splash rings at RingAt [x, y, z, size xz, size y]; NDrop drops at DropAt
        // [x, y, z, size]
        public bool Shown;
        public int NRing, NDrop;
        public double SailAt;
        public readonly double[] BodyAt = new double[7];
        public readonly double[][] RingAt = new double[NR][], DropAt = new double[ND][];
        List<int> seen;                             // SLF.ref
        readonly LandShape land; readonly CoralReef krl; readonly Tropicbirds ftn; readonly Barracudas brc; readonly SpinnerDolphins vrt; readonly Sunfish mol; readonly Tuna tun; readonly Shearwaters brv; readonly Squid sqd;

        public Sailfish(LandShape land, CoralReef krl, Tropicbirds ftn, Barracudas brc, SpinnerDolphins vrt, Sunfish mol, Tuna tun, Shearwaters brv, Squid sqd, int seed = 478)
        {
            this.land = land; this.krl = krl; this.ftn = ftn; this.brc = brc; this.vrt = vrt; this.mol = mol; this.tun = tun; this.brv = brv; this.sqd = sqd;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NR; k++) RingAt[k] = new double[5];
            for (int k = 0; k < ND; k++) DropAt[k] = new double[4];
        }

        double Depth(double x, double z) => LandShape.WATER - land.SampleY(x, z);

        // slfSite()
        void Site()
        {
            Sites++;
            double bs = 1e9; double[] best = null;
            Array.Clear(Why, 0, Why.Length);
            var c0 = krl.Lc; var LD = brc.LandPts();
            var P = new List<double[]>();
            if (vrt.Init) P.Add(new[] { vrt.X, vrt.Z, 3.5 });
            if (mol.Init) P.Add(new[] { mol.X, mol.Z, 3.5 });
            if (tun.Init) P.Add(new[] { tun.X, tun.Z, 4 });
            if (brv.Init) P.Add(new[] { brv.X, brv.Z, 4 });
            if (sqd.Init) P.Add(new[] { sqd.X, sqd.Z, 3 });
            if (brc.Init) P.Add(new[] { brc.X, brc.Z, 3 });
            if (ftn.Init) P.Add(new[] { ftn.Sx, ftn.Sz, 3 });
            for (int b = -30; b <= 30; b++)
                for (int a = -30; a <= 30; a++)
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
                    if (ml < 3 || ml > 7.5) continue;
                    Why[3]++;
                    bool crowd = false; foreach (var p in P) if (TerraMath.JsHypot(x - p[0], z - p[1]) < p[2]) { crowd = true; break; }
                    if (crowd) continue;
                    Why[4]++;
                    bool ok = true;
                    for (int q = 0; q < 8 && ok; q++)
                    {
                        double t = q * .785, px = x + Math.Cos(t) * 1.8, pz = z + Math.Sin(t) * 1.8;
                        if (!land.Inb((int)Math.Floor(px), (int)Math.Floor(pz)) || !ftn.Sea(px, pz) || Depth(px, pz) < .8) ok = false;
                    }
                    if (!ok) continue;
                    Why[5]++;
                    double sc = Math.Abs(ml - 5) + .01 * TerraMath.Hash(x * 2.3, z * 1.7);
                    if (sc < bs) { bs = sc; best = new[] { x, z, dp, ml }; }
                }
            if (best == null) { Init = false; return; }   // «Нет места для парусника»
            X = best[0]; Z = best[1]; Dep = best[2]; Ml = best[3];
            La = TerraMath.Hash(X * .6, Z * .8) * 3.14; R = new List<Ring>(); D = new List<Drop>(); St = Doing.Sail; T = 7; Lt = 8; SailK = 1; Dy = 0;
            Init = true;
        }

        // slfPath(th): a point on the figure eight [x, z]
        public double[] Path(double th)
        {
            double c = Math.Cos(La), s = Math.Sin(La), a = Math.Sin(th) * 1.6, b = Math.Sin(2 * th) * .9 * .5;
            return new[] { X + a * c - b * s, Z + a * s + b * c };
        }

        public bool Ok() => Init && krl.Ok() && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // slfOk

        // slfSplash(x, z, big): a ring, and for a big one 7 drops
        void Splash(double x, double z, bool big)
        {
            if (R.Count < NR) R.Add(new Ring { X = x, Z = z, T = 0, Big = big });
            for (int q = 0; q < (big ? 7 : 0) && D.Count < ND; q++)
            {
                double a = Rand() * 6.283, v = .15 + Rand() * .35;
                var p = new Drop { X = x, Y = LandShape.WATER + .01, Z = z, Vx = Math.Cos(a) * v };
                p.Vy = .6 + Rand() * .9; p.Vz = Math.Sin(a) * v;
                D.Add(p);
            }
            if (big) Splashes++;
        }

        // slfLeap() (G.slfLeap): false when there is no sailfish or it is already leaping
        public bool Leap()
        {
            if (!Init) return false;                // «Нет парусника»
            if (St == Doing.Leap) return false;     // «Парусник уже в прыжке»
            St = Doing.Leap; U = 0; Splash(X1, Z1, true);
            return true;
        }

        void Hide() { Shown = false; NRing = NDrop = 0; }

        // updateSlf478(dt, t)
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
            double S = SIZE * K, W0 = LandShape.WATER;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d; double tt = Tt; Th += (St == Doing.Leap ? .5 : .28) * d;
                var p0 = Path(Th); var p1 = Path(Th + .02); double hd = Math.Atan2(p1[1] - p0[1], p1[0] - p0[0]);
                if (St == Doing.Sail)
                {
                    SailK = Math.Min(1, SailK + d * 2); Dy += (0 - Dy) * Math.Min(1, d * 3);
                    if ((T -= d) <= 0) { St = Doing.Fold; T = 3 + Rand(); Folds++; }
                }
                else if (St == Doing.Fold)
                {
                    SailK = Math.Max(.22, SailK - d * 2); Dy += (-.08 - Dy) * Math.Min(1, d * 3);
                    if ((T -= d) <= 0) { St = Doing.Sail; T = 6 + Rand() * 3; }
                }
                if (St != Doing.Leap && (Lt -= d) <= 0) { Lt = 10 + Rand() * 5; Leap(); }
                X1 = p0[0]; Z1 = p0[1]; H = hd;
                if (St == Doing.Leap)
                {
                    U = Math.Min(1, U + d / .9); double g = U;
                    Y1 = W0 - .04 + .5 * 4 * g * (1 - g); P = Math.Atan2(.5 * 4 * (1 - 2 * g), .9) * .9; Rl = .35 * Math.Sin(tt * 22) * Math.Sin(g * 3.14); SailK = .6;
                    if (g >= 1)
                    {
                        Leaps++; Splash(X1, Z1, true); St = Doing.Sail; T = 5 + Rand() * 3; P = 0; Rl = 0;
                        if (near) Tone?.Invoke(160, .1, .012, "sine", -60, 0);
                        if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                }
                else { Y1 = W0 - .045 + Dy + .008 * Math.Sin(tt * 2); P = .03 * Math.Sin(tt * 2); Rl = .06 * Math.Sin(tt * 1.3); }
                if (St == Doing.Sail && SailK > .8 && (Wt -= d) <= 0) { Wt = .3; Splash(X1 - Math.Cos(hd) * .25, Z1 - Math.Sin(hd) * .25, false); }
                MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(X1 - X, Z1 - Z)); MinDep = Math.Min(MinDep, Y1 - land.SampleY(X1, Z1));
                if (St != Doing.Leap) MaxSail = Math.Max(MaxSail, Y1 + .17 * SailK * S - W0);
                foreach (var r in R) r.T += d;
                R.RemoveAll(r => !(r.T < (r.Big ? 1 : .7)));
                foreach (var p in D) { p.Vy -= 3 * d; p.X += p.Vx * d; p.Y += p.Vy * d; p.Z += p.Vz * d; }
                D.RemoveAll(p => !(p.Y > W0 - .02));
            }
            Shown = true;
            BodyAt[0] = X1; BodyAt[1] = Y1; BodyAt[2] = Z1; BodyAt[3] = -H; BodyAt[4] = P; BodyAt[5] = Rl; BodyAt[6] = S;
            SailAt = SailK;
            int n = 0;
            foreach (var r in R)
            {
                double sc = K * (r.Big ? .1 + .25 * r.T : .04 + .1 * r.T);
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
