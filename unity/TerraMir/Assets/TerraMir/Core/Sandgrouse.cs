// Sandgrouse at the warm spring (step U402), the prototype's updateRbk526 (RBK, rbkGround, rbkOk, rbkCome): every 25–40 s while
// they are away (or on Come()) six birds (sandy buff, males with a chestnut breast band) fly in from 7 away and 1.6 up, .15 s apart,
// to a ring .8–.9 round the drawn pool (the spring's cell centre moved by the ground warp); they walk .2 a second to the rim (.55
// out) and drink 5–8 s, dipping the bill. One male then wades to .22 out, crouches and rocks 4 s soaking his belly, and walks back
// out to .6. When all wait, they fly off together. The ground: the drawn ground at the unwarped place, inside .6 of the pool at
// least the pool's height plus .025; in the water .043 over the pool. Shown while land 7 is open, the spring set, the camera under
// 30 and the spring within 14 of the view; fades. The chronicle and a message when the male soaks with the view near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Sandgrouse
    {
        public const string CHRON = "rbk526";       // «У тёплого ключа самец рябка намочил перья на груди, чтобы отнести воду птенцам»
        public const string SEEN_T = "Рябки у тёплого ключа!";
        public const double SIZE = 1.4;             // RBK_S
        public const int NB = 6;
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.rbkHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Phase { Away, In, Out }
        public enum Doing { Fly, Walk, Drink, Wade, Soak, Out, Wait, Off, Gone }
        public sealed class Bird
        {
            public int Q; public bool Male, Soak, Counted;
            public double A, X, Y, Z, H, Pitch, Hd, U, Dur, Fl, Crouch;
            public Doing St; public double[] Fr, To, Rim;
        }

        // RBK
        public double K, T = 12, U, Ang, Cx, Cz, Cy, MaxIn, MinRim = 9, Tt;
        public int Visits, Soaks, Drinks;
        public bool Said;
        public Phase St = Phase.Away;
        public List<Bird> A = new List<Bird>();
        // drawn while Shown: NBird bodies at BodyM and their heads at HeadM, the NBand males' breast bands at BandM, the NWing wings at
        // WingM (the three.js matrices, 16 numbers column by column)
        public bool Shown;
        public int NBird, NBand, NWing;
        public readonly double[][] BodyM = new double[NB][], BandM = new double[NB][], HeadM = new double[NB][], WingM = new double[NB * 2][];
        readonly double[] m = new double[16], x4 = new double[16], body = new double[16];
        readonly LandShape land; readonly Lands lands; readonly WarmSpring tkl;

        public Sandgrouse(LandShape land, Lands lands, WarmSpring tkl, int seed = 526)
        {
            this.land = land; this.lands = lands; this.tkl = tkl;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NB; k++) { BodyM[k] = new double[16]; BandM[k] = new double[16]; HeadM[k] = new double[16]; }
            for (int k = 0; k < NB * 2; k++) WingM[k] = new double[16];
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
        void TurnZ(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, c, s, 0, -s, c, 0, 0, 0, 1, 0, 0, 0); Mul(m, x4); }

        // compose(position, the quaternion of Euler (ex, ey, ez, 'YZX'), (s, s, s)) into m
        void Compose(double px, double py, double pz, double ex, double ey, double ez, double s)
        {
            double c1 = Math.Cos(ex / 2), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(ex / 2), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(m, (1 - (yy + zz)) * s, (xy + wz) * s, (xz - wy) * s, (xy - wz) * s, (1 - (xx + zz)) * s, (yz + wx) * s, (xz + wy) * s, (yz - wx) * s, (1 - (xx + yy)) * s, px, py, pz);
        }

        // rbkGround(X, Z): the drawn ground at a drawn place; round the pool (r < .6) at least the pool's height plus .025
        public double Ground(double X, double Z)
        {
            double r = TerraMath.JsHypot(X - Cx, Z - Cz);
            TerraMath.Unwarp(X, Z, out double x, out double z);
            double g = land.StandY(x, z);
            return r < .6 ? Math.Max(g, Cy + .025) : g;
        }

        public bool Ok() => lands.LandOpen(7) && tkl.C != null && CamDist() < 30 && TerraMath.JsHypot(tkl.C[0] - CamX(), tkl.C[1] - CamZ()) < 14;   // rbkOk

        // rbkCome() (G.rbkCome): false with no spring («Нет тёплого ключа») or the birds already there («Рябки уже здесь»)
        public bool Come()
        {
            if (!lands.LandOpen(7) || tkl.C == null) return false;
            if (St != Phase.Away) return false;
            double x = tkl.C[0], z = tkl.C[1];
            Cx = x + TerraMath.Wdx(x, z); Cz = z + TerraMath.Wdz(x, z); Cy = land.StandY(x, z) + .005; Ang = Rand() * 6.283; St = Phase.In; U = 0; Visits++;
            int soak = (int)Math.Floor(Rand() * 3);
            A = new List<Bird>();
            for (int q = 0; q < NB; q++)
            {
                double a = Ang + (q - 2.5) * .55 + .12 * Math.Sin(q * 7.1), lr = .8 + .1 * ((q * .618) % 1), lx = Cx + Math.Cos(a) * lr, lz = Cz + Math.Sin(a) * lr, ly = Ground(lx, lz);
                double sx = lx + Math.Cos(Ang) * 7, sz = lz + Math.Sin(Ang) * 7;
                A.Add(new Bird { Q = q, Male = q % 2 == 0, Soak = q == soak * 2, A = a, Fr = new[] { sx, ly + 1.6, sz }, To = new[] { lx, ly, lz }, X = sx, Y = ly + 1.6, Z = sz,
                    H = Ang + Math.PI, St = Doing.Fly, U = -q * .15, Dur = 7.0 / 3, Fl = q });
            }
            return true;
        }

        void Hide() { Shown = false; NBird = NBand = NWing = 0; }

        // walk(A, tx, tz, sp) inside updateRbk526: true when there
        bool Walk(Bird o, double tx, double tz, double sp, double d)
        {
            double dx = tx - o.X, dz = tz - o.Z, L = TerraMath.JsHypot(dx, dz);
            if (L < .01) return true;
            double v = Math.Min(L, sp * d);
            o.X += dx / L * v; o.Z += dz / L * v; o.Y = Ground(o.X, o.Z); o.H = Math.Atan2(dz, dx); o.Fl += d * 12;
            return false;
        }

        // updateRbk526(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7) || tkl.C == null) { St = Phase.Away; A = new List<Bird>(); K = 0; Hide(); return; }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!Hold)
            {
                Tt += d;
                if (St == Phase.Away) { if ((T -= d) <= 0) { T = 25 + Rand() * 15; Come(); } }
                foreach (var o in A)
                {
                    if (o.St == Doing.Fly || o.St == Doing.Off)
                    {
                        o.U += d / o.Dur;
                        if (o.U < 0) continue;
                        bool fin = o.St == Doing.Fly;
                        double u = Math.Min(1, o.U), e = fin ? 1 - (1 - u) * (1 - u) : u * u, px = o.X, pz = o.Z;
                        o.X = o.Fr[0] + (o.To[0] - o.Fr[0]) * e; o.Z = o.Fr[2] + (o.To[2] - o.Fr[2]) * e;
                        o.Y = fin ? o.To[1] + (o.Fr[1] - o.To[1]) * Math.Pow(1 - u, 1.5) : o.Fr[1] + (o.To[1] - o.Fr[1]) * Math.Pow(u, 1.5);
                        if (TerraMath.JsHypot(o.X - px, o.Z - pz) > 1e-4) o.H = Math.Atan2(o.Z - pz, o.X - px);
                        o.Fl += d * 36; o.Pitch = fin && u > .8 ? .25 * (u - .8) / .2 : 0;
                        if (u >= 1)
                        {
                            if (fin)
                            {
                                o.St = Doing.Walk; o.Pitch = 0; double ra = Math.Atan2(o.Z - Cz, o.X - Cx);
                                o.Rim = new[] { Cx + Math.Cos(ra) * .55, Cz + Math.Sin(ra) * .55 };
                            }
                            else o.St = Doing.Gone;
                        }
                    }
                    else if (o.St == Doing.Walk)
                    {
                        if (Walk(o, o.Rim[0], o.Rim[1], .2, d)) { o.St = Doing.Drink; o.U = 0; o.Dur = 5 + Rand() * 3; o.H = Math.Atan2(Cz - o.Z, Cx - o.X); }
                    }
                    else if (o.St == Doing.Drink)
                    {
                        o.U += d; double c = o.U % 1.5;
                        o.Hd = c < 1 ? Math.Min(1, c / .25) : Math.Max(0, 1 - (c - 1) / .2);
                        if (c < d) Drinks++;
                        if (o.U >= o.Dur) { o.Hd = 0; if (o.Soak) { o.St = Doing.Wade; o.U = 0; } else o.St = Doing.Wait; }
                    }
                    else if (o.St == Doing.Wade)
                    {
                        double a = Math.Atan2(o.Z - Cz, o.X - Cx);
                        if (Walk(o, Cx + Math.Cos(a) * .22, Cz + Math.Sin(a) * .22, .15, d)) { o.St = Doing.Soak; o.U = 0; }
                        if (TerraMath.JsHypot(o.X - Cx, o.Z - Cz) < .44) o.Y = Cy + .043;
                    }
                    else if (o.St == Doing.Soak)
                    {
                        o.U += d; o.Y = Cy + .043;
                        o.Crouch = Math.Min(1, o.U / .5) * (o.U > 3.5 ? Math.Max(0, (4 - o.U) / .5) : 1);
                        o.H += .6 * Math.Sin(Tt * 5) * d;
                        MaxIn = Math.Max(MaxIn, .44 - TerraMath.JsHypot(o.X - Cx, o.Z - Cz));
                        if (o.U > .8 && !o.Counted)
                        {
                            o.Counted = true; Soaks++;
                            if (!Said && CamDist() < 24 && TerraMath.JsHypot(tkl.C[0] - CamX(), tkl.C[1] - CamZ()) < 10)
                            {
                                Said = true;
                                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                            }
                        }
                        if (o.U >= 4) { o.St = Doing.Out; o.Crouch = 0; }
                    }
                    else if (o.St == Doing.Out)
                    {
                        double a = Math.Atan2(o.Z - Cz, o.X - Cx);
                        if (TerraMath.JsHypot(o.X - Cx, o.Z - Cz) < .44) o.Y = Cy + .043;
                        if (Walk(o, Cx + Math.Cos(a) * .6, Cz + Math.Sin(a) * .6, .15, d)) o.St = Doing.Wait;
                    }
                    if (o.St == Doing.Walk || o.St == Doing.Drink) MinRim = Math.Min(MinRim, TerraMath.JsHypot(o.X - Cx, o.Z - Cz));
                }
                if (St == Phase.In && A.Count > 0 && A.TrueForAll(o => o.St == Doing.Wait))
                {
                    St = Phase.Out; double da = Ang + 2.2 + Rand() * 1.8;
                    for (int k = 0; k < A.Count; k++)
                    {
                        var f = A[k];
                        f.St = Doing.Off; f.U = -k * .08; f.Dur = 7.0 / 3; f.Fr = new[] { f.X, f.Y, f.Z };
                        f.To = new[] { f.X + Math.Cos(da) * 7, f.Y + 1.8, f.Z + Math.Sin(da) * 7 };
                    }
                }
                if (St == Phase.Out && A.TrueForAll(o => o.St == Doing.Gone)) { St = Phase.Away; A = new List<Bird>(); T = 25 + Rand() * 15; }
            }
            if (!(K > 0) || A.Count == 0) { Hide(); return; }
            double S = SIZE * K;
            int n = 0, nc = 0, nw = 0;
            foreach (var o in A)
            {
                if (o.St == Doing.Gone || (o.St == Doing.Fly || o.St == Doing.Off) && o.U < 0) continue;
                bool fly = o.St == Doing.Fly || o.St == Doing.Off;
                double walkB = o.St == Doing.Walk || o.St == Doing.Wade || o.St == Doing.Out ? .005 * Math.Abs(Math.Sin(o.Fl)) : 0;
                Compose(o.X, o.Y + (.028 - .016 * o.Crouch) * S + walkB, o.Z, 0, -o.H, o.Pitch + .1 * o.Crouch * Math.Sin(Tt * 6), S);
                Array.Copy(m, body, 16); Array.Copy(m, BodyM[n], 16);
                if (o.Male) Array.Copy(m, BandM[nc++], 16);
                Move(.045, .022, 0); TurnZ(-1.25 * o.Hd); Array.Copy(m, HeadM[n], 16);
                if (fly)
                {
                    double ph = .85 * Math.Sin(o.Fl);
                    Array.Copy(body, m, 16); Move(0, .02, .025); TurnX(-ph); Array.Copy(m, WingM[nw++], 16);
                    Array.Copy(body, m, 16); Move(0, .02, -.025); TurnX(Math.PI + ph); Array.Copy(m, WingM[nw++], 16);
                }
                n++;
            }
            NBird = n; NBand = nc; NWing = nw; Shown = true;
        }
    }
}
