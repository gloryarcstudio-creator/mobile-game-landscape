// Seahorses in a seagrass tuft in the atoll's lagoon (step U335), the prototype's updateKon458 (KON, konFree, konSite, konOk,
// konDance, konBirth): each time the reef looks at the lagoon again (and kept while in the lagoon) the place is looked for: lagoon
// points (4×4 per reef cell) .45–.85 deep, no coral within .25, away from the lagoon's other scenes (as the cleaner station), .8
// from the station and 1.2 from the dugong, with 3 or more of 8 points .3 out free; fewest land points 1.2 round and depth nearest
// .6 first. Their own seagrass tuft (14 blades .2–.38 high that sway). Two seahorses (the male orange, the female pale; the dorsal
// fin flutters) hold blades with their tails. Every 15–25 s (or on Dance()) they brighten, swim together, circle face to face
// rising .08 with their tails close for 6 s and go back; after every second dance (or on Birth()) the male pumps and lets out 8
// fry that drift up and fade. Shown with the reef; it fades in and out. The chronicle and a message on the first dance seen near.
// Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Seahorses
    {
        public const string CHRON = "kon458";       // «В лагуне атолла пара морских коньков танцевала, сцепившись хвостами, и меняла цвет»
        public const string SEEN_T = "Морские коньки танцуют";
        public const double SIZE = 1.8;             // KON_S
        public const int NG = 14, NY = 8;           // blades; fry kept
        public static readonly int[] BASE = { 0xd8902a, 0xc8b088 }, HI = { 0xffcc30, 0xfff0b0 };   // the male's and the female's colours, dull and bright
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.konHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Hold, Meet, Dance, Back, Birth }
        public sealed class Blade { public double X, Z, Y, H, Ry, Ph; }
        public sealed class Horse { public int B; public double X, Y, Z, H, Pump; public bool Male; }
        public sealed class Fry { public double X, Y, Z, Vx, Vy, Vz, L = 5; }

        // KON
        public double K, X, Z, Dep, T = 12, U, Glow, MinY = 9, MaxY = -9, Tt, LastP;
        public int Sites, Dances, Births, FryN;
        public bool Init, Said;
        public Doing St;
        public List<Blade> G = new List<Blade>();
        public List<Horse> Hs = new List<Horse>();
        public List<Fry> Young = new List<Fry>();
        public readonly int[] Why = new int[5];     // KON.why: points, free, deep enough, far from the others, free round
        List<int> seen;                             // KON.ref
        // drawn while Shown: each blade at BladeAt[g] [x, y, z, turn about y, about z, size x, y, z] (Euler XYZ); each seahorse at
        // HorseAt[q] [x, y, z, turn about y, 0, tilt about z, size] (Euler YXZ) in HorseCol[q] (linear), its fin moved (-.024, .058,
        // 0) on it and turned FinY[q] about y; NFry fry at FryAt [x, y, z, size] (stretched 1.6 in y)
        public bool Shown;
        public int NFry;
        public readonly double[][] BladeAt = new double[NG][], HorseAt = { new double[7], new double[7] }, HorseCol = { new double[3], new double[3] }, FryAt = new double[NY][];
        public readonly double[] FinY = new double[2];
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark; readonly Dugong dgn; readonly Parrotfish prf; readonly CleanerStation chs;

        public Seahorses(LandShape land, CoralReef reef, ReefShark shark, Dugong dgn, Parrotfish prf, CleanerStation chs, int seed = 458)
        {
            this.land = land; this.reef = reef; this.shark = shark; this.dgn = dgn; this.prf = prf; this.chs = chs;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NG; k++) BladeAt[k] = new double[8];
            for (int k = 0; k < NY; k++) FryAt[k] = new double[4];
        }

        // konFree(x, z, r): in the lagoon, .2–1 of water, r from the corals
        public bool Free(double x, double z, double r)
        {
            if (!shark.In(x, z)) return false;
            double dp = LandShape.WATER - land.SampleY(x, z);
            if (dp < .2 || dp > 1) return false;
            foreach (var p in prf.C) if (TerraMath.JsHypot(p.X - x, p.Z - z) < r) return false;
            return true;
        }

        // konSite()
        void Site()
        {
            Sites++;
            double[] best = null; double bs = 1e9;
            Array.Clear(Why, 0, Why.Length);
            foreach (int c in reef.Cells)
                for (int sb = 0; sb < 16; sb++)
                {
                    int i = c % land.W, j = c / land.W;
                    double x = i + .125 + .25 * (sb % 4), z = j + .125 + .25 * (sb / 4);
                    Why[0]++;
                    if (!Free(x, z, .25)) continue;
                    Why[1]++;
                    double dp = LandShape.WATER - land.SampleY(x, z);
                    if (dp < .45 || dp > .85) continue;
                    Why[2]++;
                    if (!chs.Far(x, z) || chs.Init && TerraMath.JsHypot(x - chs.X, z - chs.Z) < .8 || dgn.Init && TerraMath.JsHypot(x - dgn.Cx, z - dgn.Cz) < 1.2) continue;
                    Why[3]++;
                    int fr = 0;
                    for (int q = 0; q < 8; q++) { double a = q * .785; if (Free(x + Math.Cos(a) * .3, z + Math.Sin(a) * .3, .2)) fr++; }
                    if (fr < 3) continue;
                    Why[4]++;
                    int ln = 0;
                    for (int q = 0; q < 8; q++) { double a = q * .785; if (!shark.In(x + Math.Cos(a) * 1.2, z + Math.Sin(a) * 1.2)) ln++; }
                    double sc = ln + Math.Abs(dp - .6) + .01 * TerraMath.Hash(x * 2.9, z * 1.3);
                    if (sc < bs) { bs = sc; best = new[] { x, z }; }
                }
            if (best == null) { Init = false; return; }   // «Нет места для морских коньков»
            X = best[0]; Z = best[1]; Dep = LandShape.WATER - land.SampleY(X, Z);
            G = new List<Blade>();
            for (int q = 0; q < NG; q++)
            {
                double a = q * 2.39996, r = .03 + .11 * Math.Sqrt((q + .5) / 14), gx = X + Math.Cos(a) * r, gz = Z + Math.Sin(a) * r;
                G.Add(new Blade { X = gx, Z = gz, Y = land.SampleY(gx, gz) - .01, H = .2 + .18 * ((q * .618) % 1), Ry = TerraMath.Hash(gx * 5, gz * 3) * 3.14, Ph = q * .9 });
            }
            Hs = new List<Horse>();
            for (int q = 0; q < 2; q++)
            {
                int bi = q != 0 ? 9 : 4; var b = G[bi];
                Hs.Add(new Horse { B = bi, X = b.X + .03, Y = b.Y + .15 + .2 * b.H, Z = b.Z, H = q != 0 ? 2.5 : .5, Male = q == 0 });
            }
            St = Doing.Hold; T = 12 + Rand() * 8; Glow = 0; Young = new List<Fry>(); Init = true;
        }

        public bool Ok() => Init && reef.Ok();   // konOk

        // konDance() (G.konDance): false when there are no seahorses or they are not holding on
        public bool Dance()
        {
            if (!Init) return false;                // «Нет коньков»
            if (St != Doing.Hold) return false;     // «Уже танцуют»
            St = Doing.Meet; U = 0; Dances++;
            return true;
        }

        // konBirth() (G.konBirth)
        public bool Birth()
        {
            if (!Init) return false;                // «Нет коньков»
            if (St != Doing.Hold) return false;     // «Заняты»
            St = Doing.Birth; U = 0; Births++;
            return true;
        }

        double Sway(Blade g) => .12 * Math.Sin(Tt * 1.3 + g.Ph);

        // the step of o toward (tx, ty, tz) at sp; true when there
        static bool Move(Horse o, double tx, double ty, double tz, double sp, double d)
        {
            double dx = tx - o.X, dy = ty - o.Y, dz = tz - o.Z, L = TerraMath.JsHypot(dx, dy, dz);
            if (L < .004) return true;
            double v = Math.Min(L, sp * d); o.X += dx / L * v; o.Y += dy / L * v; o.Z += dz / L * v;
            if (TerraMath.JsHypot(dx, dz) > .003) { double dh = Math.Atan2(dz, dx) - o.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); o.H += dh * Math.Min(1, d * 4); }
            return false;
        }

        // where o holds on: by its blade, swaying with it
        double[] Home(Horse o)
        {
            var g = G[o.B]; double sw = Sway(g), hy = g.Y + .15 + .2 * g.H;
            return new[] { g.X + .03 + Math.Sin(sw) * g.H * .5, hy, g.Z };
        }

        // updateKon458(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!ReferenceEquals(reef.Cells, seen))
            {
                seen = reef.Cells;
                if (reef.Cells.Count == 0) Init = false; else if (!Init || !shark.In(X, Z)) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; NFry = 0; return; }
            double S = SIZE * K, cy = land.SampleY(X, Z);
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            Horse Mh = Hs[0], Fh = Hs[1];
            if (!Hold)
            {
                Tt += d;
                if (St == Doing.Hold)
                {
                    Glow = Math.Max(0, Glow - d * .3);
                    foreach (var o in Hs) { var p = Home(o); Move(o, p[0], p[1], p[2], .05, d); }
                    if ((T -= d) <= 0) { T = 15 + Rand() * 10; if (Dances > 0 && Dances % 2 == 0 && Births < Dances / 2.0) Birth(); else Dance(); }
                }
                else if (St == Doing.Meet)
                {
                    U += d; Glow = Math.Min(1, Glow + d);
                    double my = cy + .17;
                    bool r0 = Move(Mh, X + .035, my, Z, .06, d), r1 = Move(Fh, X - .035, my, Z, .06, d);
                    if (r0 && r1 || U > 5) { St = Doing.Dance; U = 0; }
                }
                else if (St == Doing.Dance)
                {
                    U += d;
                    double a = U * .9, rise = .08 * Math.Sin(Math.Min(1, U / 6) * Math.PI), yy = cy + .17 + rise;
                    Mh.X = X + Math.Cos(a) * .035; Mh.Z = Z + Math.Sin(a) * .035; Mh.Y = yy; Mh.H = a + Math.PI;
                    Fh.X = X - Math.Cos(a) * .035; Fh.Z = Z - Math.Sin(a) * .035; Fh.Y = yy; Fh.H = a;
                    if (U >= 6)
                    {
                        St = Doing.Back; U = 0;
                        if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                }
                else if (St == Doing.Back)
                {
                    U += d; bool done = true;
                    foreach (var o in Hs) { var p = Home(o); if (!Move(o, p[0], p[1], p[2], .07, d)) done = false; }
                    if (done || U > 6) St = Doing.Hold;
                }
                else
                {
                    U += d; var p = Home(Mh); Move(Mh, p[0], p[1], p[2], .05, d);
                    Mh.Pump = Math.Max(0, Math.Sin(U * 5)); Glow = Math.Min(.6, Glow + d);
                    if (Mh.Pump > .85 && Young.Count < NY && U < 3.2 && LastP < U - .4)
                    {
                        LastP = U;
                        for (int q = 0; q < 3 && Young.Count < NY; q++)
                        {
                            double a = Rand() * 6.283;
                            var f = new Fry { X = Mh.X + .01, Y = Mh.Y - .02, Z = Mh.Z, Vx = Math.Cos(a) * .03 };
                            f.Vy = .03 + Rand() * .02; f.Vz = Math.Sin(a) * .03;
                            Young.Add(f); FryN++;
                        }
                    }
                    if (U >= 4) { St = Doing.Hold; Mh.Pump = 0; LastP = 0; }
                }
                foreach (var f in Young) { f.L -= d; f.X += f.Vx * d; f.Y = Math.Min(LandShape.WATER - .03, f.Y + f.Vy * d); f.Z += f.Vz * d; }
                Young.RemoveAll(f => !(f.L > 0));
                foreach (var o in Hs) { MinY = Math.Min(MinY, o.Y - land.SampleY(o.X, o.Z)); MaxY = Math.Max(MaxY, o.Y - LandShape.WATER); }
            }
            Shown = true;
            for (int k = 0; k < G.Count && k < NG; k++)
            {
                var g = G[k]; var o = BladeAt[k];
                o[0] = g.X; o[1] = g.Y; o[2] = g.Z; o[3] = g.Ry; o[4] = Sway(g); o[5] = K; o[6] = g.H * K; o[7] = K;
            }
            for (int q = 0; q < 2; q++)
            {
                var h = Hs[q]; var o = HorseAt[q];
                double bob = .004 * Math.Sin(Tt * 2 + q), s = S * (h.Male ? 1 : .92);
                o[0] = h.X; o[1] = h.Y + bob - .06 * S; o[2] = h.Z; o[3] = -h.H; o[4] = 0; o[5] = .1 * h.Pump; o[6] = s;
                var c0 = Evening.Lin(BASE[q]); var c1 = Evening.Lin(HI[q]);
                for (int c = 0; c < 3; c++) HorseCol[q][c] = c0[c] + (c1[c] - c0[c]) * Glow;
                FinY[q] = .6 * Math.Sin(Tt * 30 + q);
            }
            int n = 0;
            foreach (var f in Young)
            {
                if (n >= NY) break;
                double sz = K * Math.Min(1, f.L); var o = FryAt[n++];
                o[0] = f.X; o[1] = f.Y; o[2] = f.Z; o[3] = sz;
            }
            NFry = n;
        }
    }
}
