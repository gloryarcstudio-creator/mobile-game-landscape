// A spotted eagle ray gliding round the atoll's lagoon (step U407), the prototype's updateAet531 (AET, aetY, aetSite, aetOk, aetDig):
// each time the reef looks at the lagoon again (and the ray is unset or its centre is out of the lagoon) or the parrotfish's coral
// list changes, a lagoon cell centre is looked for whose loop of radius 2, 1.7, 1.4 or 1.1 (24 points) stays in the lagoon .3 or more
// deep, with at least 2 dig points (one of .6 in, .3 in or .3 out in 16 directions: sand free of corals within .15 (the jellyfish's),
// .3 from the lagoon floor's other scenes and .4 from the lobsters' corals) round it; the widest loop and the most dig points first.
// The ray glides .22 a second round the loop, banked into the turn, at .2 over the floor but .12 under the surface at least. Every
// 12–18 s (or on Dig()) it swims down to a dig point (.2 a second), noses into the sand 2.5 s (sand puffs rise) and swims back up to
// the loop. Shown with the reef; it fades in and out. The chronicle and a message on the first dig seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class EagleRay
    {
        public const string CHRON = "aet531";       // «В лагуне атолла пятнистый орляк опустился ко дну и стал рыть песок рылом, похожим на утиный клюв»
        public const string SEEN_T = "Орляк роется в песке!";
        public const double SIZE = 3;               // AET_S
        public const int NP = 16;                   // sand puffs at most
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.aetHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Loop, Down, Dig, Up }
        public sealed class Puff { public double X, Y, Z, Vx, Vy, Vz, L; }

        // AET
        public double K, Cx, Cz, R, T = 8, U, A, Dir = 1, X, Y, Z, H, Pitch, Roll, Fl, MinWet = 9, MinClr = 9, MaxOff, Tt;
        public int Sites, Digs, Puffs;
        public bool Init, Said;
        public Doing St = Doing.Loop;
        public List<double[]> Sd = new List<double[]>();
        public double[] S;                          // the dig point (AET.s)
        public List<Puff> P = new List<Puff>();
        public int[] Why;                           // AET.why: cells, loops, with dig points (null until searched)
        // drawn while Shown: the body at BodyM, the two wings at WingM, the sand puffs at SandM (the three.js matrices, 16 numbers
        // column by column)
        public bool Shown;
        public int NSand;
        public readonly double[] BodyM = new double[16];
        public readonly double[][] WingM = new double[2][], SandM = new double[NP][];
        readonly double[] m = new double[16], x4 = new double[16];
        object seen, cref;                          // AET.ref (the reef's cells), AET.cref (the parrotfish's corals)
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark; readonly Parrotfish prf; readonly Cassiopea csp; readonly SpinyLobsters lng;

        public EagleRay(LandShape land, CoralReef reef, ReefShark shark, Parrotfish prf, Cassiopea csp, SpinyLobsters lng, int seed = 531)
        {
            this.land = land; this.reef = reef; this.shark = shark; this.prf = prf; this.csp = csp; this.lng = lng;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 2; k++) WingM[k] = new double[16];
            for (int k = 0; k < NP; k++) SandM[k] = new double[16];
        }

        // three.js's Matrix4.multiply (a = a · b), column by column
        static void Mul(double[] a, double[] b)
        {
            var c = (double[])a.Clone();
            for (int j = 0; j < 4; j++)
                for (int r = 0; r < 4; r++)
                    a[j * 4 + r] = c[r] * b[j * 4] + c[4 + r] * b[j * 4 + 1] + c[8 + r] * b[j * 4 + 2] + c[12 + r] * b[j * 4 + 3];
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0; e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }
        void Move(double x, double y, double z) { Set(x4, 1, 0, 0, 0, 1, 0, 0, 0, 1, x, y, z); Mul(m, x4); }
        void TurnX(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, 1, 0, 0, 0, c, s, 0, -s, c, 0, 0, 0); Mul(m, x4); }
        void Mirror() { Set(x4, 1, 0, 0, 0, 1, 0, 0, 0, -1, 0, 0, 0); Mul(m, x4); }   // makeScale(1, 1, -1)

        // compose(position, the quaternion of Euler (ex, ey, ez, 'YZX'), (s, s, s)) into m
        void Compose(double px, double py, double pz, double ex, double ey, double ez, double s)
        {
            double c1 = Math.Cos(ex / 2), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(ex / 2), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(m, (1 - (yy + zz)) * s, (xy + wz) * s, (xz - wy) * s, (xy - wz) * s, (1 - (xx + zz)) * s, (yz + wx) * s, (xz + wy) * s, (yz - wx) * s, (1 - (xx + yy)) * s, px, py, pz);
        }

        // aetY(x, z): .2 over the floor, .12 under the surface at least
        public double Level(double x, double z) => Math.Min(LandShape.WATER - .12, land.SampleY(x, z) + .2);

        // the dig points' test (cf in aetSite)
        bool DigOk(double x, double z)
        {
            if (!csp.Free(x, z, .15) || !lng.Far(x, z, .3)) return false;
            if (lng.Init) foreach (var c in lng.C) if (TerraMath.JsHypot(c.X - x, c.Z - z) < .4) return false;
            return true;
        }

        static readonly double[] RADII = { 2, 1.7, 1.4, 1.1 };

        // aetSite(): false with no place («Нет места для орляка»)
        public bool Site()
        {
            Sites++;
            Why = new int[3];
            bool found = false; double bcx = 0, bcz = 0, br = 0, bs = 1e9; List<double[]> bsd = null;
            foreach (int c in reef.Cells)
            {
                Why[0]++;
                double cx = c % land.W + .5, cz = Math.Floor((double)c / land.W) + .5;
                foreach (var r in RADII)
                {
                    bool ok = true;
                    for (int q = 0; q < 24 && ok; q++)
                    {
                        double a = q * .2618, x = cx + Math.Cos(a) * r, z = cz + Math.Sin(a) * r;
                        if (!shark.In(x, z) || LandShape.WATER - land.SampleY(x, z) < .3) ok = false;
                    }
                    if (!ok) continue;
                    Why[1]++;
                    var sd = new List<double[]>();
                    for (int q = 0; q < 16; q++)
                    {
                        double a = q * .3927;
                        foreach (var rr in new[] { r - .6, r - .3, r + .3 })
                        {
                            double x = cx + Math.Cos(a) * rr, z = cz + Math.Sin(a) * rr;
                            if (rr > .3 && DigOk(x, z)) { sd.Add(new[] { x, z }); break; }
                        }
                    }
                    if (sd.Count < 2) continue;
                    Why[2]++;
                    double sc = -r * 4 - Math.Min(6, sd.Count) + TerraMath.Hash(cx * .7, cz * 1.9) * 2;
                    if (sc < bs) { bs = sc; found = true; bcx = cx; bcz = cz; br = r; bsd = sd; }
                    break;
                }
            }
            if (!found) { Init = false; return false; }
            Cx = bcx; Cz = bcz; R = br; Sd = bsd;
            A = TerraMath.Hash(bcx, bcz) * 6.283; Dir = 1; St = Doing.Loop; T = 8 + Rand() * 4;
            X = Cx + Math.Cos(A) * R; Z = Cz + Math.Sin(A) * R; Y = Level(X, Z); H = A + Math.PI / 2; P = new List<Puff>();
            Init = true;
            return true;
        }

        public bool Ok() => Init && reef.Ok();   // aetOk

        // aetDig() (G.aetDig): false with no ray («Нет орляка») or when it is busy («Орляк уже роется»)
        public bool Dig()
        {
            if (!Init) return false;
            if (St != Doing.Loop) return false;
            double[] s = null; double bd = 1e9;
            foreach (var p in Sd)
            {
                double dd = TerraMath.JsHypot(p[0] - X, p[1] - Z) + Rand() * .6;
                if (dd < bd) { bd = dd; s = p; }
            }
            S = s; St = Doing.Down; U = 0; Digs++;
            return true;
        }

        void Hide() { Shown = false; NSand = 0; }

        double Turn(double h, double k, double d)
        {
            double dh = h - H;
            dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
            H += dh * Math.Min(1, d * k);
            return dh;
        }

        bool Swim(double tx, double ty, double tz, double sp, double d)
        {
            double dx = tx - X, dy = ty - Y, dz = tz - Z, len = TerraMath.JsHypot(dx, dy, dz);
            if (len < .01) return true;
            double v = Math.Min(len, sp * d);
            X += dx / len * v; Y += dy / len * v; Z += dz / len * v;
            if (TerraMath.JsHypot(dx, dz) > .02) Turn(Math.Atan2(dz, dx), 2.5, d);
            return false;
        }

        void Kick()
        {
            double nx = X + Math.Cos(H) * .13, nz = Z + Math.Sin(H) * .13;
            for (int q = 0; q < 4; q++)
            {
                if (P.Count >= NP) P.RemoveAt(0);
                double a = Rand() * 6.283, v = .05 + Rand() * .07;
                var p = new Puff { X = nx, Y = land.SampleY(nx, nz) + .01, Z = nz, Vx = Math.Cos(a) * v, Vz = Math.Sin(a) * v };
                p.Vy = .08 + Rand() * .07; p.L = 1.5;
                P.Add(p);
            }
            Puffs++;
        }

        // updateAet531(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            var pc = prf != null ? prf.C : null;
            if (!ReferenceEquals(reef.Cells, seen) || !ReferenceEquals(pc, cref))
            {
                bool moved = !ReferenceEquals(reef.Cells, seen); seen = reef.Cells; cref = pc;
                if (reef.Cells.Count == 0) Init = false;
                else if (!Init || moved && !shark.In(Cx, Cz) || !moved) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double Sc = SIZE * K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                double roll = 0, pt = 0, fr = 1.6;
                if (St == Doing.Loop)
                {
                    if ((T -= d) <= 0) { T = 12 + Rand() * 6; Dig(); }
                    A += Dir * .22 / R * d;
                    double tx = Cx + Math.Cos(A) * R, tz = Cz + Math.Sin(A) * R;
                    Swim(tx, Level(tx, tz), tz, .3, d); Turn(A + Dir * Math.PI / 2, 3, d); roll = -.28 * Dir;
                    MaxOff = Math.Max(MaxOff, Math.Abs(TerraMath.JsHypot(X - Cx, Z - Cz) - R));
                }
                else if (St == Doing.Down)
                {
                    double sy = land.SampleY(S[0], S[1]) + .055, bx = S[0] - Math.Cos(H) * .1, bz = S[1] - Math.Sin(H) * .1;
                    if (Swim(bx, Math.Min(LandShape.WATER - .12, sy), bz, .2, d)) { St = Doing.Dig; U = 0; }
                    pt = -.12; fr = 2.2;
                }
                else if (St == Doing.Dig)
                {
                    U += d; Turn(Math.Atan2(S[1] - Z, S[0] - X), 3, d);
                    pt = -.45 * Math.Min(1, U / .5) * (U > 2 ? Math.Max(0, (2.5 - U) / .5) : 1); fr = .7;
                    if (Math.Floor((U - d) / .5) != Math.Floor(U / .5) && U < 2.2) Kick();
                    if (U >= 1 && !Said && near)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                    }
                    if (U >= 2.5)
                    {
                        St = Doing.Up; U = 0;
                        double best = 0, bd = 1e9;
                        for (int q = 0; q < 24; q++)
                        {
                            double a = q * .2618, dd = TerraMath.JsHypot(Cx + Math.Cos(a) * R - X, Cz + Math.Sin(a) * R - Z);
                            if (dd < bd) { bd = dd; best = a; }
                        }
                        A = best;
                    }
                }
                else
                {
                    double tx = Cx + Math.Cos(A) * R, tz = Cz + Math.Sin(A) * R;
                    if (Swim(tx, Level(tx, tz), tz, .2, d)) St = Doing.Loop;
                    pt = .1; fr = 2;
                }
                Roll += (roll - Roll) * Math.Min(1, d * 2); Pitch += (pt - Pitch) * Math.Min(1, d * 3); Fl += d * fr;
                MinWet = Math.Min(MinWet, LandShape.WATER - Y); MinClr = Math.Min(MinClr, Y - land.SampleY(X, Z));
                foreach (var p in P)
                {
                    p.L -= d; p.X += p.Vx * d; p.Z += p.Vz * d; p.Y += p.Vy * d; p.Vy -= d * .15; p.Vx *= 1 - d * 1.5; p.Vz *= 1 - d * 1.5;
                    double g = land.SampleY(p.X, p.Z) + .008;
                    if (p.Y < g) { p.Y = g; p.Vy = 0; }
                }
                P.RemoveAll(p => !(p.L > 0));
            }
            Compose(X, Y, Z, Roll, -H, Pitch, Sc); Array.Copy(m, BodyM, 16);
            double f = .42 * Math.Sin(Fl * Math.PI * 2 * .45) + .05;
            Move(0, 0, .012); TurnX(-f); Array.Copy(m, WingM[0], 16);
            Array.Copy(BodyM, m, 16); Move(0, 0, -.012); TurnX(f); Mirror(); Array.Copy(m, WingM[1], 16);
            int n = 0;
            foreach (var p in P)
            {
                double g = K * Math.Min(1, p.L / .6) * (1 + 1.2 * (1.5 - p.L));
                Set(SandM[n++], g, 0, 0, 0, g * .7, 0, 0, 0, g, p.X, p.Y, p.Z);
            }
            NSand = n; Shown = true;
        }
    }
}
