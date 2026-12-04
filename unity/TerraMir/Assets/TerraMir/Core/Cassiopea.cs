// Upside-down jellyfish (Cassiopea) on the sandy floor of the atoll's lagoon (step U399), the prototype's updateCsp523 (CSP, cspFree,
// cspFar, cspSpot, cspSite, cspOk, cspSwim): each time the reef looks at the lagoon again (and kept while in the lagoon) the patch is
// looked for: lagoon points (4×4 per reef cell) .28–.8 deep with no coral within .2, .7 from the lagoon floor's other scenes (garden
// eels, goby, lionfish, moray, anemone, mantis shrimp, triggerfish, cleaner station, seahorses, giant clam, coral spawning; the dugong
// 1), 4 or more of 8 points .25 out free; fewest land points 1 round (each .5) and depth nearest .55 first. Up to six jellies (at
// least four; .14 apart within .42 of the patch, on a sunflower spiral) lie bell down with the arms up and pulse. Every 12–20 s (or on
// Swim()) one lifts off turning right side up (1.5 s), swims .2–.35 to a free spot of the patch with quick beats (3 s), turns over
// again and settles (2 s). Shown with the reef; it fades in and out. The chronicle and a message on the first swim seen near. Looks
// only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Cassiopea
    {
        public const string CHRON = "csp523";       // «В лагуне атолла медуза-кассиопея поднялась со дна, перевернулась и переплыла на новое место»
        public const string SEEN_T = "Медузы вверх ногами!";
        public const double SIZE = 2.6;             // CSP_S
        public const int NJ = 6;
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.cspHold)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Rest, Up, Swim, Down }
        public sealed class Jelly { public double X, Z, H, Hs, Ph, U, Lift, Flip, Sx, Sz, Tx, Tz, Sc; public Doing St; }

        // CSP
        public double K, X, Z, Dep, T = 8, MaxUp, MaxFlip, Tt;
        public int Sites, Last = -1, Swims, Lands;
        public bool Init, Said;
        public List<Jelly> J = new List<Jelly>();
        public readonly int[] Why = new int[5];     // CSP.why: points, free, deep enough, far from the others, free round
        List<int> seen;                             // CSP.ref
        // drawn while Shown: NJelly jellies, jelly k's bell at the three.js matrix BellM[k] and its arms at ArmM[k] (16 numbers each,
        // column by column)
        public bool Shown;
        public int NJelly;
        public readonly double[][] BellM = new double[NJ][], ArmM = new double[NJ][];
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark; readonly Parrotfish prf;
        readonly GardenEels gel; readonly GobyShrimp gby; readonly Lionfish lnf; readonly MorayEel mrn; readonly ClownFish amf; readonly MantisShrimp rkb;
        readonly Triggerfish spn; readonly CleanerStation chs; readonly Seahorses kon; readonly GiantClam trd; readonly CoralSpawning knr; readonly Dugong dgn;

        public Cassiopea(LandShape land, CoralReef reef, ReefShark shark, Parrotfish prf, GardenEels gel, GobyShrimp gby, Lionfish lnf, MorayEel mrn,
            ClownFish amf, MantisShrimp rkb, Triggerfish spn, CleanerStation chs, Seahorses kon, GiantClam trd, CoralSpawning knr, Dugong dgn, int seed = 523)
        {
            this.land = land; this.reef = reef; this.shark = shark; this.prf = prf; this.gel = gel; this.gby = gby; this.lnf = lnf; this.mrn = mrn;
            this.amf = amf; this.rkb = rkb; this.spn = spn; this.chs = chs; this.kon = kon; this.trd = trd; this.knr = knr; this.dgn = dgn;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NJ; k++) { BellM[k] = new double[16]; ArmM[k] = new double[16]; }
        }

        // compose(position, the quaternion of Euler (ex, ey, 0) in the order 'YXZ', (sx, sy, sz)) into e
        static void Compose(double[] e, double px, double py, double pz, double ex, double ey, double sx, double sy, double sz)
        {
            double c1 = Math.Cos(ex / 2), c2 = Math.Cos(ey / 2), c3 = Math.Cos(0 / 2.0), s1 = Math.Sin(ex / 2), s2 = Math.Sin(ey / 2), s3 = Math.Sin(0 / 2.0);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 - s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 + s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            e[0] = (1 - (yy + zz)) * sx; e[1] = (xy + wz) * sx; e[2] = (xz - wy) * sx; e[3] = 0;
            e[4] = (xy - wz) * sy; e[5] = (1 - (xx + zz)) * sy; e[6] = (yz + wx) * sy; e[7] = 0;
            e[8] = (xz + wy) * sz; e[9] = (yz - wx) * sz; e[10] = (1 - (xx + yy)) * sz; e[11] = 0;
            e[12] = px; e[13] = py; e[14] = pz; e[15] = 1;
        }

        // cspFree(x, z, r): in the lagoon, .22–.9 deep, no coral within r
        public bool Free(double x, double z, double r)
        {
            if (!shark.In(x, z)) return false;
            double dp = LandShape.WATER - land.SampleY(x, z);
            if (dp < .22 || dp > .9) return false;
            if (prf != null) foreach (var p in prf.C) if (TerraMath.JsHypot(p.X - x, p.Z - z) < r) return false;
            return true;
        }

        // cspFar(x, z): .7 from the lagoon floor's other scenes, 1 from the dugong
        public bool Far(double x, double z)
        {
            var P = new List<double[]>();
            if (gel != null && gel.Init) P.Add(new[] { gel.Cx, gel.Cz, .7 });
            if (gby != null && gby.Init) P.Add(new[] { gby.X, gby.Z, .7 });
            if (lnf != null && lnf.Init) P.Add(new[] { lnf.Cx, lnf.Cz, .7 });
            if (mrn != null && mrn.Init) P.Add(new[] { mrn.Rx, mrn.Rz, .7 });
            if (amf != null && amf.Init) P.Add(new[] { amf.X, amf.Z, .7 });
            if (rkb != null && rkb.Init) P.Add(new[] { rkb.X, rkb.Z, .7 });
            if (spn != null && spn.Init) P.Add(new[] { spn.X, spn.Z, .7 });
            if (chs != null && chs.Init) P.Add(new[] { chs.X, chs.Z, .7 });
            if (kon != null && kon.Init) P.Add(new[] { kon.X, kon.Z, .7 });
            if (trd != null && trd.Init) P.Add(new[] { trd.X, trd.Z, .7 });
            if (knr != null && knr.Init) P.Add(new[] { knr.X, knr.Z, .7 });
            if (dgn != null && dgn.Init) P.Add(new[] { dgn.Cx, dgn.Cz, 1.0 });
            foreach (var p in P) if (TerraMath.JsHypot(x - p[0], z - p[1]) < p[2]) return false;
            return true;
        }

        // cspSpot(x, z, skip): free (.12), within .42 of the patch, .14 from the other jellies and from where a swimming one is going
        bool Spot(double x, double z, int skip)
        {
            if (!Free(x, z, .12) || TerraMath.JsHypot(x - X, z - Z) > .42) return false;
            for (int i = 0; i < J.Count; i++)
            {
                var o = J[i];
                if (i != skip && TerraMath.JsHypot(o.X - x, o.Z - z) < .14 || i != skip && o.St != Doing.Rest && TerraMath.JsHypot(o.Tx - x, o.Tz - z) < .14) return false;
            }
            return true;
        }

        // cspSite()
        void Site()
        {
            Sites++;
            double bx = 0, bz = 0, bs = 1e9; bool found = false;
            Array.Clear(Why, 0, Why.Length);
            foreach (int c in reef.Cells)
                for (int sb = 0; sb < 16; sb++)
                {
                    int i = c % land.W, j = c / land.W;
                    double x = i + .125 + .25 * (sb % 4), z = j + .125 + .25 * (sb / 4);
                    Why[0]++;
                    if (!Free(x, z, .2)) continue;
                    Why[1]++;
                    double dp = LandShape.WATER - land.SampleY(x, z);
                    if (dp < .28 || dp > .8) continue;
                    Why[2]++;
                    if (!Far(x, z)) continue;
                    Why[3]++;
                    int fr = 0;
                    for (int q = 0; q < 8; q++) { double a = q * .785; if (Free(x + Math.Cos(a) * .25, z + Math.Sin(a) * .25, .12)) fr++; }
                    if (fr < 4) continue;
                    Why[4]++;
                    int ln = 0;
                    for (int q = 0; q < 8; q++) { double a = q * .785; if (!shark.In(x + Math.Cos(a), z + Math.Sin(a))) ln++; }
                    double sc = ln * .5 + Math.Abs(dp - .55) + .01 * TerraMath.Hash(x * 3.1, z * 1.7);
                    if (sc < bs) { bs = sc; bx = x; bz = z; found = true; }
                }
            J = new List<Jelly>();
            if (!found) { Init = false; return; }   // «Нет места для медуз»
            X = bx; Z = bz; Dep = LandShape.WATER - land.SampleY(bx, bz);
            for (int q = 0; q < 40 && J.Count < NJ; q++)
            {
                double a = q * 2.39996, r = .04 + .36 * Math.Sqrt((q + .5) / 40), jx = bx + Math.Cos(a) * r, jz = bz + Math.Sin(a) * r;
                if (!Spot(jx, jz, -1)) continue;
                J.Add(new Jelly { X = jx, Z = jz, H = TerraMath.Hash(jx * 7.3, jz * 5.1) * 6.283, Ph = (q * .37) % 1, St = Doing.Rest, Tx = jx, Tz = jz, Sc = .82 + .3 * ((q * .618) % 1) });
            }
            if (J.Count < 4) { J = new List<Jelly>(); Init = false; return; }   // «Мало места для медуз»
            T = 8 + Rand() * 6; Last = -1; Init = true;
        }

        public bool Ok() => Init && reef.Ok();   // cspOk

        // cspSwim() (G.cspSwim): false with no jellies («Нет медуз»), one already swimming («Одна уже плывёт») or nowhere to go
        // («Некуда плыть»)
        public bool Swim()
        {
            if (!Init) return false;
            foreach (var o in J) if (o.St != Doing.Rest) return false;
            for (int tries = 0; tries < 24; tries++)
            {
                int i = (int)Math.Floor(Rand() * J.Count);
                if (i == Last && J.Count > 1) continue;
                var o = J[i]; double a = Rand() * 6.283, L = .2 + Rand() * .15, tx = o.X + Math.Cos(a) * L, tz = o.Z + Math.Sin(a) * L;
                if (!Spot(tx, tz, i)) continue;
                o.St = Doing.Up; o.U = 0; o.Sx = o.X; o.Sz = o.Z; o.Tx = tx; o.Tz = tz; o.Hs = Math.Atan2(tz - o.Z, tx - o.X); Last = i; Swims++;
                return true;
            }
            return false;
        }

        static double Ss(double f) => f * f * (3 - 2 * f);

        // updateCsp523(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!ReferenceEquals(reef.Cells, seen))
            {
                seen = reef.Cells;
                if (reef.Cells.Count == 0) { Init = false; J = new List<Jelly>(); }
                else if (!Init || !shark.In(X, Z)) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; NJelly = 0; return; }
            double S = SIZE * K, LIFT = Math.Max(.05, Math.Min(.14, Dep - .1));
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if ((T -= d) <= 0) { T = 12 + Rand() * 8; Swim(); }
                foreach (var o in J)
                {
                    if (o.St == Doing.Rest) continue;
                    o.U += d;
                    if (o.St == Doing.Up)
                    {
                        double f = Math.Min(1, o.U / 1.5), e = Ss(f);
                        o.Lift = LIFT * e; o.Flip = Math.PI * e;
                        double dh = o.Hs - o.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); o.H += dh * Math.Min(1, d * 3);
                        if (f >= 1) { o.St = Doing.Swim; o.U = 0; }
                    }
                    else if (o.St == Doing.Swim)
                    {
                        double f = Math.Min(1, o.U / 3), e = Ss(f);
                        o.X = o.Sx + (o.Tx - o.Sx) * e; o.Z = o.Sz + (o.Tz - o.Sz) * e; o.Lift = LIFT + .025 * Math.Sin(Math.PI * f); o.Flip = Math.PI;
                        if (!Said && near) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        if (f >= 1) { o.St = Doing.Down; o.U = 0; o.X = o.Tx; o.Z = o.Tz; }
                    }
                    else
                    {
                        double f = Math.Min(1, o.U / 2);
                        o.Lift = LIFT * (1 - Ss(f)); o.Flip = Math.PI * (1 + Ss(Math.Min(1, f * 1.4)));
                        if (f >= 1) { o.St = Doing.Rest; o.Lift = 0; o.Flip = 0; Lands++; }
                    }
                    MaxUp = Math.Max(MaxUp, o.Lift); MaxFlip = Math.Max(MaxFlip, o.Flip);
                }
            }
            double mo = ReducedMotion ? 0 : 1; int n = 0;
            foreach (var o in J)
            {
                if (n >= NJ) break;
                double fy = land.SampleY(o.X, o.Z); bool sw = o.St != Doing.Rest;
                double p = mo * Math.Sin((Tt * (sw ? 2.4 : 1.1) + o.Ph) * 6.283), s = S * o.Sc;
                Compose(BellM[n], o.X, fy + o.Lift, o.Z, o.Flip, -o.H, s * (1 + .1 * p), s * (1 - .18 * p), s * (1 + .1 * p));
                Compose(ArmM[n], o.X, fy + o.Lift, o.Z, o.Flip, -o.H + .25 * mo * Math.Sin(Tt * .4 + o.Ph * 6), s * (1 - .05 * p), s * (1 + .1 * p), s * (1 - .05 * p));
                n++;
            }
            NJelly = n; Shown = true;
        }
    }
}
