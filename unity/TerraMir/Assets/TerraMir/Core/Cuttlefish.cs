// A cuttlefish in the atoll's lagoon (step U306), the prototype's updateKrt429 (KRT, krtTarget, krtStrike, krtCloud, krtInk): it
// lives in the coral reef's lagoon cells and hovers .12 a second to random lagoon spots at the floor + .15 (kept under the surface),
// resting 1–3 s at each; its fin skirt (8 flaps a side) ripples in a travelling wave. Its mantle and 5 back stripes change colour:
// a calm mottled brown; "passing clouds" every 15–25 s (2.5 s: dark bands run from the tail to the head three times); a strike (a
// reef fish within .45 of its head, then not for 10 s, or Strike()): .5 s, two tentacles shoot out, it flashes pale and that school
// scatters; ink (the reef shark, shown over half, within 1.4, then not for 6 s): 10 dark puffs spread and fade, it jets backwards
// .9 a second for 1.2 s and stays pale 2 s. Drawn 1.8 times true size. Shown with the reef fish (CoralReef.Ok); it fades in and
// out. The chronicle and a message on the first clouds seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Cuttlefish
    {
        public const string CHRON = "krt429";       // «В лагуне атолла каракатица переливается тёмными полосами»
        public const string SEEN_T = "Каракатица переливается полосами!";
        public const double SIZE = 1.8;             // KRT_S
        public const int NS = 5, NF = 16, NI = 20;  // krtS's, krtF's and krtI's counts
        // KRT_C (linear): the calm brown, the clouds' dark, the stripes' light, the flash
        public static readonly double[] BASE = Evening.Lin(0x8a6a4a), DARK = Evening.Lin(0x2a1a14), LIGHT = Evening.Lin(0xb89a78), PALE = Evening.Lin(0xece4da);
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.krtHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Hover, Strike, Jet }
        // an ink puff: where, how fast and how old
        public sealed class Puff { public double X, Y, Z, Vx, Vy, Vz, Age; }

        // KRT
        public double K, X, Z, H, Tx, Tz, W = 1, Y, T, Cn = 12, Cl, Cd = 4, Jcd, Pale, Ext, Tt;
        public Doing St;
        public int Strikes, ByFish, Inks, ByShark, Clouds;
        public bool Init, Said;
        public readonly List<Puff> Ink = new List<Puff>();
        List<int> seen;                             // KRT.ref: the lagoon list it was placed from
        // drawn while Shown: the mantle and the head at BodyAt [x, y, z, turn, 0, size] in BodyCol (linear); on it the stripes at
        // StripeAt [x, height, depth] (moved to x, .004, 0 and sized .022 by height by depth) in StripeCol; the fin flaps at FinAt
        // [x, z, turn about y, tilt about x] (moved to x, -.004, z); while TentShown the two tentacles moved to .12, 0, ∓.006 and
        // stretched Ext along x; NInk puffs at InkAt [x, y, z, size]
        public bool Shown, TentShown;
        public int NInk;
        public readonly double[] BodyAt = new double[6], BodyCol = new double[3];
        public readonly double[][] StripeAt = new double[NS][], StripeCol = new double[NS][], FinAt = new double[NF][], InkAt = new double[NI][];
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark;

        public Cuttlefish(LandShape land, CoralReef reef, ReefShark shark, int seed = 429)
        {
            this.land = land; this.reef = reef; this.shark = shark;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NS; k++) { StripeAt[k] = new double[3]; StripeCol[k] = new double[3]; }
            for (int k = 0; k < NF; k++) FinAt[k] = new double[4];
            for (int k = 0; k < NI; k++) InkAt[k] = new double[4];
        }

        // krtTarget(): a random lagoon spot to hover to
        void Target()
        {
            int c = reef.Pick(); if (c < 0) return;
            int w = land.W;
            Tx = c % w + .2 + .6 * Rand(); Tz = Math.Floor((double)c / w) + .2 + .6 * Rand();
        }

        // krtStrike()
        public bool Strike()
        {
            if (!Init || St != Doing.Hover) return false;
            St = Doing.Strike; T = .5; Cd = 10; Strikes++;
            return true;
        }

        // krtCloud()
        public bool Cloud()
        {
            if (!Init || Cl > 0) return false;
            Cl = 2.5; Cn = 15 + Rand() * 10; Clouds++;
            return true;
        }

        // krtInk()
        void InkOut()
        {
            St = Doing.Jet; T = 1.2; Jcd = 6; Pale = 3.2; Cl = 0; Inks++;
            for (int q = 0; q < 10; q++)
            {
                double a = Rand() * 6.283, py = Y + (Rand() - .5) * .04, vx = Math.Cos(a) * (.1 + Rand() * .15), vy = (Rand() - .3) * .06, vz = Math.Sin(a) * (.1 + Rand() * .15);
                Ink.Add(new Puff { X = X + Math.Cos(a) * .03, Y = py, Z = Z + Math.Sin(a) * .03, Vx = vx, Vy = vy, Vz = vz, Age = 0 });
            }
            while (Ink.Count > NI) Ink.RemoveAt(0);
        }

        // G.krtShark(): put the shark .7 from the cuttlefish, in the lagoon
        public bool SharkNear()
        {
            if (!shark.Init || !Init) return false;
            for (int q = 0; q < 16; q++)
            {
                double a = q / 16.0 * 6.283, x = X + Math.Cos(a) * .7, z = Z + Math.Sin(a) * .7;
                if (shark.In(x, z)) { shark.X = x; shark.Z = z; return true; }
            }
            return false;
        }

        // updateKrt429(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!ReferenceEquals(reef.Cells, seen))
            {
                seen = reef.Cells;
                if (seen.Count == 0) Init = false;
                else if (!Init || !shark.In(X, Z))
                {
                    int c = reef.Pick(), w = land.W;
                    X = c % w + .5; Z = Math.Floor((double)c / w) + .5; H = Rand() * 6.28; Target(); Init = true;
                }
            }
            bool on = Init && reef.Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = TentShown = false; NInk = 0; return; }
            double kk = K, m = ReducedMotion ? 0 : 1, S = SIZE * kk;
            if (!Hold)
            {
                double dd = d * m; Tt += dd; Cd = Math.Max(0, Cd - d); Jcd = Math.Max(0, Jcd - d); Pale = Math.Max(0, Pale - d); if (Cl > 0) Cl = Math.Max(0, Cl - d);
                if (Jcd <= 0 && St != Doing.Jet && shark.Init && shark.K > .5 && TerraMath.JsHypot(shark.X - X, shark.Z - Z) < 1.4) { ByShark++; InkOut(); }
                double c = Math.Cos(H), sn = Math.Sin(H);
                if (St == Doing.Strike) { if ((T -= d) <= 0) St = Doing.Hover; }
                else if (St == Doing.Jet)
                {
                    double v = .9 * dd * Math.Min(1, T / .5 + .2), nx = X - c * v, nz = Z - sn * v;
                    if (shark.In(nx, nz)) { X = nx; Z = nz; }
                    if ((T -= d) <= 0) { St = Doing.Hover; Target(); }
                }
                else
                {
                    if ((Cn -= d) <= 0) Cloud();
                    if (Cd <= 0)
                    {
                        double hx = X + c * .15 * SIZE, hz = Z + sn * .15 * SIZE;
                        foreach (var sc in reef.S)
                        {
                            bool hit = false;
                            foreach (var f in sc.F) if (TerraMath.JsHypot(f.X - hx, f.Z - hz) < .45) { hit = true; break; }
                            if (hit) { if (Strike()) { ByFish++; sc.Sc = 1; } break; }
                        }
                    }
                    if (St == Doing.Hover)
                    {
                        if (W > 0) W -= d;
                        else
                        {
                            double dx = Tx - X, dz = Tz - Z, L = TerraMath.JsHypot(dx, dz);
                            if (L < .08) { W = 1 + Rand() * 2; Target(); }
                            else
                            {
                                double v = Math.Min(L, .12 * dd), nx = X + dx / L * v, nz = Z + dz / L * v;
                                if (shark.In(nx, nz)) { X = nx; Z = nz; } else Target();
                                double dh = Math.Atan2(dz, dx) - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += dh * Math.Min(1, d * 2.5);
                            }
                        }
                    }
                }
                if (Cl > 0 && !Said && CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                }
                foreach (var p in Ink) { p.Age += dd; p.X += p.Vx * dd; p.Y += p.Vy * dd; p.Z += p.Vz * dd; p.Vx *= 1 - dd * .8; p.Vz *= 1 - dd * .8; }
                Ink.RemoveAll(p => !(p.Age < 3.5));
            }
            // the pose
            double fl = land.SampleY(X, Z), top = LandShape.WATER - .05 - .04 * S, y = Math.Max(fl + .06, Math.Min(top, fl + .15 + .02 * Math.Sin(Tt * .9))); Y = y;
            double ox = TerraMath.Wdx(X, Z), oz = TerraMath.Wdz(X, Z);
            BodyAt[0] = X + ox; BodyAt[1] = y; BodyAt[2] = Z + oz; BodyAt[3] = -H; BodyAt[4] = 0; BodyAt[5] = S;
            double u = St == Doing.Strike ? 1 - T / .5 : 0, flash = St == Doing.Strike ? Math.Sin(Math.PI * Math.Min(1, u * 1.4)) : 0, pale = Math.Min(1, Pale / 1.2), fp = Math.Max(flash, pale);
            for (int i = 0; i < 3; i++) BodyCol[i] = BASE[i] + (PALE[i] - BASE[i]) * fp;
            for (int q = 0; q < NS; q++)
            {
                double x = -.06 + q * .03, f = Math.Sqrt(Math.Max(.1, 1 - (x / .08) * (x / .08))), dark = .25 + .25 * Math.Sin(Tt * 1.3 + q * 1.7);
                if (Cl > 0) { double w = (2.5 - Cl) / 2.5 * 3 % 1 * 6 - 1; dark = Math.Max(dark, Math.Max(0, 1 - Math.Abs(w - q) * 1.2)); }
                var col = StripeCol[q];
                for (int i = 0; i < 3; i++) { double v = LIGHT[i] + (DARK[i] - LIGHT[i]) * dark; col[i] = v + (PALE[i] - v) * (fp * .8); }
                var o = StripeAt[q]; o[0] = x; o[1] = .062 * f; o[2] = .077 * f;
            }
            int n = 0; bool jet = St == Doing.Jet;
            for (int s = 0; s < 2; s++)
            {
                double sd = s == 0 ? 1 : -1;
                for (int q = 0; q < 8; q++)
                {
                    double x = -.07 + q * .019, f = Math.Sqrt(Math.Max(.05, 1 - (x / .085) * (x / .085))), wv = sd * (.25 + .45 * Math.Sin(Tt * (jet ? 16 : 8) - q * .9));
                    var o = FinAt[n++]; o[0] = x; o[1] = sd * .034 * f; o[2] = sd > 0 ? 0 : Math.PI; o[3] = wv * sd;
                }
            }
            Ext = St == Doing.Strike ? 2.6 * Math.Sin(Math.PI * u) : 0;
            TentShown = Ext > .05;
            n = 0;
            foreach (var p in Ink)
            {
                double g = p.Age / 3.5, sc = kk * (.5 + 2.2 * Math.Sqrt(g)) * (1 - g * g);
                var o = InkAt[n++]; o[0] = p.X + ox; o[1] = p.Y; o[2] = p.Z + oz; o[3] = sc;
            }
            NInk = n;
            Shown = true;
        }
    }
}
