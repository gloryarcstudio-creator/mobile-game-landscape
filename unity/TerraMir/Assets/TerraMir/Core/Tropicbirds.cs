// Tropicbirds over the coral atoll (step U331), the prototype's updateFtn454 (FTN, ftnGood, ftnSea, ftnSite, ftnOk, ftnDive,
// ftnFly, ftnSplash): every 8 s, until found or while the birds loop and the nest's ground went bad, the place is looked for:
// open ground of the atoll (no object) .06 over the sea with a tree or bush beside it (the nest sits .28 toward it, in its
// shade), 2 from the coconut crab's palm and crevice, 1.5 from the fiddler crabs and the flying foxes' palm, and a sea point
// (outside the lagoon, deeper than .6) 2–4.5 away and farther from the lagoon's middle; the score likes the sea 3 away and the
// nest 2.5 from the middle. Birds (white, a black eye stripe, a red bill, black wing bars, two long tail streamers): A sits on
// the nest beside a grey chick; B and C circle the atoll (3.2 round the lagoon's middle, 2.4 over the sea) and every 9–14 s
// court for 4 s (B glides .25 over C with its wings in a V, shrill calls). Every 18–28 s (or Dive()) B flies to the sea point,
// hovers .8 s, plunges with folded wings (a splash), .5 s under, rises with a fish, lands by the nest, feeds the chick 1.6 s (A
// steps aside) and rejoins the loop. Shown with the reef; it fades in and out. The chronicle and a message on the first feed
// seen near. Looks and sound.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Tropicbirds
    {
        public const string CHRON = "ftn454";       // «Над Коралловым атоллом летают фаэтоны с длинными хвостами; один нырнул в море за рыбой и принёс её птенцу в гнездо под кустом»
        public const string SEEN_T = "Фаэтон принёс рыбу птенцу";
        public const double SIZE = 1.8, LR = 3.2;   // FTN_S, FTN_LR
        public const int ND = 20, PH3 = 100;        // ftnD's count; the warm lands' first row
        public static readonly int SPLASH = 0xf4fbff;   // ftnD's colour (at .8)
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.ftnHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Loop, ToSea, Hover, Plunge, Under, Up, ToNest, Feed, Takeoff }
        public sealed class Bird { public double X, Y, Z, H, Pitch, Bank, Wing, Flap, Head; public bool Fly; }
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, L = .9; }

        // FTN
        public double K, Chk, X, Z, Ny, Sx, Sz, Nh, Cx = 61.5, Cz = 116, Ly, A, Dsp, Dt = 11, T = 22, U, Fish, Feed, Chick, MinUp = 9, MaxR, Tt;
        public int Sites, Dives, Feeds, Displays, Splashes;
        public bool Init, Said;
        public Doing St;
        public readonly List<Bird> B = new List<Bird>();   // A on the nest, B the diver, C its mate
        public List<Drop> Sp = new List<Drop>();
        // FTN.why from the last look: atoll cells, open, shaded, far, with a sea point
        public readonly int[] Why = new int[5];
        // drawn while Shown: NBird birds at BirdAt [x, y, z, turn about y, about x, about z, size, the tail's turn about z]: the tail
        // moved (-.085, .005, 0) on from the body; flying ones (Flying[k]) have two wings moved (.01, .02, 0) on, turned WingX[k]
        // [right, left] about x (folded: first turned ∓1.25 about y, right then left); the nest at NestAt [x, y, z, size]; the chick
        // at ChickAt [x, y, z, turn about y, size, about z]; while FishShown the fish at FishAt [x, y, z, turn about y, about z, size,
        // its wag about z]: moved (.14, .012, 0) and turned 1.4 about y before the wag; NDrop splash drops at DropAt [x, y, z, size]
        public bool Shown, FishShown;
        public int NBird, NDrop;
        public readonly bool[] Flying = new bool[3], Folded = new bool[3];
        public readonly double[][] BirdAt = new double[3][], WingX = new double[3][], DropAt = new double[ND][];
        public readonly double[] NestAt = new double[4], ChickAt = new double[6], FishAt = new double[7];
        readonly LandShape land; readonly Lands lands; readonly CoralReef krl; readonly ReefShark akl; readonly CoconutCrab kkr; readonly FiddlerCrabs skr; readonly FlyingFoxes fbt;

        static readonly int[][] NB4 = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };

        public Tropicbirds(LandShape land, Lands lands, CoralReef krl, ReefShark akl, CoconutCrab kkr, FiddlerCrabs skr, FlyingFoxes fbt, int seed = 454)
        {
            this.land = land; this.lands = lands; this.krl = krl; this.akl = akl; this.kkr = kkr; this.skr = skr; this.fbt = fbt;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < 3; q++) { BirdAt[q] = new double[8]; WingX[q] = new double[2]; }
            for (int q = 0; q < ND; q++) DropAt[q] = new double[4];
        }

        // ftnGood(x, z): lifeGround68(c, 8) with no object
        public bool Good(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            return !land.Thorny(c) && land.Region[c] == 8 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0
                && land.Obj[c] == 0 && !lands.Hidden(c);
        }

        // ftnSea(x, z): open sea, not the lagoon nor the atoll's land, deeper than .6
        public bool Sea(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j) || akl.In(x, z)) return false;
            int c = land.Idx(i, j);
            if (land.Region[c] == 8 && land.Heights[c] >= 2) return false;
            return LandShape.WATER - land.Below(x, z) > .6;
        }

        // ftnSite()
        public bool Site()
        {
            Sites++; Array.Clear(Why, 0, Why.Length);
            double[] best = null; int[] bestSh = null; double bs = 1e9;
            Cx = krl.Lc[0]; Cz = krl.Lc[1];
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 8) continue;
                    Why[0]++;
                    double x = i + .5, z = j + .5;
                    if (!Good(x, z) || land.Underfoot(x, z) < LandShape.WATER + .06) continue;
                    Why[1]++;
                    int[] sh = null;
                    foreach (var ab in NB4)
                    {
                        if (!land.Inb(i + ab[0], j + ab[1])) continue;
                        int o = land.Obj[land.Idx(i + ab[0], j + ab[1])];
                        if (o == Flora.T_TREE || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY) { sh = ab; break; }
                    }
                    if (sh == null) continue;
                    Why[2]++;
                    double nx = x + sh[0] * .28, nz = z + sh[1] * .28;
                    var P = new List<double[]>();
                    if (kkr.Init) { P.Add(new[] { kkr.P[0], kkr.P[1], 2 }); P.Add(new[] { kkr.B[0], kkr.B[1], 2 }); }
                    if (skr.Init) P.Add(new[] { skr.X, skr.Z, 1.5 });
                    if (fbt.Init) P.Add(new[] { fbt.C.X, fbt.C.Z, 1.5 });
                    bool nearOne = false;
                    foreach (var p in P) if (TerraMath.JsHypot(nx - p[0], nz - p[1]) < p[2]) { nearOne = true; break; }
                    if (nearOne) continue;
                    Why[3]++;
                    double dn = TerraMath.JsHypot(nx - Cx, nz - Cz);
                    double[] sp = null; double sq = 1e9;
                    for (int q = 0; q < 24; q++)
                    {
                        double a = q * .2618, r = 2 + 2.5 * ((q * .382) % 1), px = nx + Math.Cos(a) * r, pz = nz + Math.Sin(a) * r;
                        if (!Sea(px, pz) || TerraMath.JsHypot(px - Cx, pz - Cz) < dn + .5) continue;
                        double v = Math.Abs(r - 3);
                        if (v < sq) { sq = v; sp = new[] { px, pz }; }
                    }
                    if (sp == null) continue;
                    Why[4]++;
                    double sc = sq + .3 * Math.Abs(dn - 2.5) + .01 * TerraMath.Hash(i * 1.3, j * 2.7);
                    if (sc < bs) { bs = sc; best = new[] { nx, nz, sp[0], sp[1] }; bestSh = sh; }
                }
            if (best == null) { Init = false; return false; }
            X = best[0]; Z = best[1]; Ny = land.Underfoot(best[0], best[1]); Sx = best[2]; Sz = best[3]; Nh = Math.Atan2(-(double)bestSh[1], -(double)bestSh[0]);   // -0 as in the prototype
            Ly = LandShape.WATER + 2.4; St = Doing.Loop; T = 18 + Rand() * 10; Fish = 0; Feed = 0; Sp.Clear();
            B.Clear();
            B.Add(new Bird { X = X, Y = Ny + .02, Z = Z, H = Nh, Fly = false });
            B.Add(new Bird { Y = Ly + .25, Fly = true });
            B.Add(new Bird { Y = Ly, Fly = true });
            A = TerraMath.Hash(X, Z) * 6.283;
            for (int q = 1; q < 3; q++) { var b = B[q]; double a = A - (q - 1) * .14; b.X = Cx + Math.Cos(a) * LR; b.Z = Cz + Math.Sin(a) * LR; b.H = a + Math.PI / 2; }
            Init = true; return true;
        }

        public bool Ok() => Init && krl.Ok();   // ftnOk

        // ftnDive(): B goes fishing; false when there are no birds or it is out already
        public bool Dive()
        {
            if (!Init || St != Doing.Loop) return false;
            St = Doing.ToSea; U = 0; Dives++;
            return true;
        }

        // ftnFly(B, tx, ty, tz, sp, d): true when there (the frigate of step U393 flies with it too)
        public static bool Fly(Bird b, double tx, double ty, double tz, double sp, double d)
        {
            double dx = tx - b.X, dy = ty - b.Y, dz = tz - b.Z, L = TerraMath.JsHypot(dx, dy, dz);
            if (L < .02) return true;
            double v = Math.Min(L, sp * d); b.X += dx / L * v; b.Y += dy / L * v; b.Z += dz / L * v;
            double hd = TerraMath.JsHypot(dx, dz);
            if (hd > .01)
            {
                double dh = Math.Atan2(dz, dx) - b.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
                b.H += dh * Math.Min(1, d * 5); b.Bank += (Math.Max(-.5, Math.Min(.5, dh * 1.2)) - b.Bank) * Math.Min(1, d * 4);
            }
            b.Pitch += (Math.Atan2(dy, Math.Max(.05, hd)) * .6 - b.Pitch) * Math.Min(1, d * 5);
            return false;
        }

        // ftnSplash(x, z, n)
        void Splash(double x, double z, int n)
        {
            for (int q = 0; q < n; q++)
            {
                double a = Rand() * 6.283, r = .4 + Rand() * .5;
                var p = new Drop { X = x, Y = LandShape.WATER + .02, Z = z, Vx = Math.Cos(a) * r * .5 };
                p.Vy = .9 + Rand() * .7; p.Vz = Math.Sin(a) * r * .5;
                Sp.Add(p);
            }
            Splashes++;
        }

        // the loop's point for bird q (lp)
        double[] Lp(int q, double lift)
        {
            double a = A - (q - 1) * .14;
            return new[] { Cx + Math.Cos(a) * LR, Ly + lift + .08 * Math.Sin(Tt * .8 + q), Cz + Math.Sin(a) * LR };
        }

        void Blank() { Shown = FishShown = false; NBird = NDrop = 0; }

        // updateFtn454(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt), W = LandShape.WATER;
            if (!lands.LandOpen(8)) { if (Init) { Init = false; K = 0; } Blank(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || (St == Doing.Loop && !Good(X + Math.Cos(Nh) * .28, Z + Math.Sin(Nh) * .28))) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Blank(); return; }
            double kk = K, S = SIZE * kk;
            Bird a0 = B[0], b1 = B[1], c2 = B[2];
            bool near = CamDist() < 26 && TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 12;
            if (!Hold)
            {
                Tt += d; A += d * .9 / LR;
                if (Dsp > 0) { Dsp -= d; if (Dsp <= 0) Dt = 9 + Rand() * 5; }
                else if (St == Doing.Loop && (Dt -= d) <= 0)
                {
                    Dsp = 4; Displays++;
                    if (near) for (int q = 0; q < 3; q++) Tone?.Invoke(2300 - q * 90, .07, .008, "square", -500, q * .16);
                }
                bool show = Dsp > 0 && St == Doing.Loop;
                {
                    var p = Lp(2, 0); Fly(c2, p[0], p[1], p[2], 2.2, d); c2.Flap = .5 * Math.Sin(Tt * (show ? 5 : 8)); c2.Wing = 0;
                }
                if (St == Doing.Loop)
                {
                    var p = Lp(1, show ? .25 : .45);
                    if (show) { p[0] = c2.X; p[2] = c2.Z; }
                    Fly(b1, p[0], p[1], p[2], 2.2, d); b1.Flap = show ? 0 : .5 * Math.Sin(Tt * 8 + 1); b1.Wing = show ? .55 : 0;
                    if ((T -= d) <= 0) { T = 18 + Rand() * 10; Dive(); }
                }
                else if (St == Doing.ToSea)
                {
                    b1.Wing = 0; b1.Flap = .5 * Math.Sin(Tt * 9);
                    if (Fly(b1, Sx, W + 1.6, Sz, 1.6, d)) { St = Doing.Hover; U = 0; }
                }
                else if (St == Doing.Hover)
                {
                    U += d; b1.Flap = .7 * Math.Sin(Tt * 16); b1.Pitch = -.3;
                    if (U >= .8) { St = Doing.Plunge; U = 0; }
                }
                else if (St == Doing.Plunge)
                {
                    b1.Flap = 0; b1.Wing = -1; b1.Pitch += (-1.35 - b1.Pitch) * Math.Min(1, d * 8);
                    double py = b1.Y; b1.Y -= 3 * d;
                    if (py > W && b1.Y <= W) { Splash(b1.X, b1.Z, 14); if (near) Tone?.Invoke(180, .18, .02, "sine", -80, 0); }
                    if (b1.Y <= W - .18) { b1.Y = W - .18; St = Doing.Under; U = 0; }
                }
                else if (St == Doing.Under)
                {
                    U += d;
                    if (U >= .5) { St = Doing.Up; Fish = 1; Splash(b1.X, b1.Z, 5); }
                }
                else if (St == Doing.Up)
                {
                    b1.Wing = 0; b1.Flap = .7 * Math.Sin(Tt * 12);
                    if (Fly(b1, b1.X + Math.Cos(b1.H) * .3, W + .9, b1.Z + Math.Sin(b1.H) * .3, 1.2, d) || b1.Y > W + .85) St = Doing.ToNest;
                }
                else if (St == Doing.ToNest)
                {
                    b1.Flap = .5 * Math.Sin(Tt * 9);
                    double fx = X + Math.Cos(Nh + 1.2) * .24, fz = Z + Math.Sin(Nh + 1.2) * .24, D = TerraMath.JsHypot(fx - b1.X, fz - b1.Z);
                    if (Fly(b1, fx, D > 1.2 ? Ny + 1 : Ny + .06, fz, D > 1.2 ? 1.6 : .8, d)) { St = Doing.Feed; U = 0; b1.Pitch = 0; b1.Bank = 0; }
                }
                else if (St == Doing.Feed)
                {
                    U += d; b1.Flap = 0; b1.Wing = 0; b1.Pitch = 0; b1.Bank = 0;
                    double dh = Math.Atan2(Z - b1.Z, X - b1.X) - b1.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); b1.H += dh * Math.Min(1, d * 6); b1.Head = Math.Min(1, U * 2);
                    Chick = Math.Min(1, U * 2); Fish = Math.Max(0, 1 - Math.Max(0, U - .6));
                    if (U >= 1.6)
                    {
                        Fish = 0; Feeds++; St = Doing.Takeoff; U = 0; b1.Head = 0;
                        if (!Said && near && kk > .5)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                    }
                }
                else if (St == Doing.Takeoff)
                {
                    b1.Flap = .7 * Math.Sin(Tt * 12);
                    var p = Lp(1, .45);
                    if (Fly(b1, p[0], p[1], p[2], 1.8, d) || TerraMath.JsHypot(p[0] - b1.X, p[2] - b1.Z) < .3) St = Doing.Loop;
                }
                if (St != Doing.Feed) Chick = Math.Max(0, Chick - d * 2);
                double fs = St == Doing.Feed ? Math.Min(1, U * 2.5) : 0;
                a0.X = X + Math.Cos(Nh - 1.3) * .1 * fs; a0.Z = Z + Math.Sin(Nh - 1.3) * .1 * fs; a0.Y = Ny + .02; a0.H = Nh + .35 * Math.Sin(Tt * .3); a0.Head = 0;
                foreach (var p in Sp) { p.L -= d; p.X += p.Vx * d; p.Y += p.Vy * d; p.Z += p.Vz * d; p.Vy -= 3.2 * d; }
                Sp.RemoveAll(p => !(p.L > 0 && p.Y > W - .05));
                if (Sp.Count > ND) Sp.RemoveRange(0, Sp.Count - ND);
                foreach (var Q in new[] { b1, c2 })
                    if (St != Doing.Under || Q != b1)
                    {
                        if (St == Doing.Loop || Q == c2) MinUp = Math.Min(MinUp, Q.Y - W);
                        MaxR = Math.Max(MaxR, Q == c2 || St == Doing.Loop ? TerraMath.JsHypot(Q.X - Cx, Q.Z - Cz) : 0);
                    }
            }
            Shown = true;
            int nb = 0;
            foreach (var Q in B)
            {
                if (Q == b1 && St == Doing.Under) continue;
                bool fly = Q != a0 && !(Q == b1 && St == Doing.Feed);
                var o = BirdAt[nb];
                o[0] = Q.X; o[1] = Q.Y + (fly ? 0 : .045 * S); o[2] = Q.Z; o[3] = -Q.H; o[4] = fly ? -Q.Bank : 0; o[5] = fly ? Q.Pitch : -.08 * Q.Head; o[6] = S;
                o[7] = (fly ? .06 : .25) + .06 * Math.Sin(Tt * 3 + nb);
                Flying[nb] = fly; Folded[nb] = fly && Q.Wing < 0;
                if (fly)
                {
                    double fl = Q.Flap, wg = Q.Wing;
                    if (wg < 0) { WingX[nb][0] = 0; WingX[nb][1] = 0; } else { WingX[nb][0] = -fl + wg; WingX[nb][1] = fl - wg; }
                }
                nb++;
            }
            NBird = nb;
            NestAt[0] = X; NestAt[1] = Ny - .005; NestAt[2] = Z; NestAt[3] = S * .9;
            ChickAt[0] = X + Math.Cos(Nh + 1.2) * .11; ChickAt[1] = Ny; ChickAt[2] = Z + Math.Sin(Nh + 1.2) * .11; ChickAt[3] = -(Nh + 1.2 + Math.PI); ChickAt[4] = S; ChickAt[5] = .5 * Chick;
            FishShown = Fish > 0 && St != Doing.Under;
            if (FishShown)
            {
                double f = Math.Max(.05, Fish);
                FishAt[0] = b1.X; FishAt[1] = b1.Y + (St == Doing.Feed ? .045 * S : 0); FishAt[2] = b1.Z; FishAt[3] = -b1.H; FishAt[4] = St == Doing.Feed ? -.08 * b1.Head : b1.Pitch;
                FishAt[5] = S * f; FishAt[6] = .2 * Math.Sin(Tt * 18);
            }
            int n = 0;
            foreach (var p in Sp) { double f = kk * Math.Min(1, p.L * 1.5); var o = DropAt[n++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = f; }
            NDrop = n;
        }
    }
}
