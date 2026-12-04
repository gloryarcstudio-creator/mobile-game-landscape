// A trumpetfish riding the parrotfish in the atoll's lagoon (step U409), the prototype's updateTrb533 (TRB, trbHost, trbStrike): no
// site of its own; it lies head down over the first parrotfish's back (.075 up, .02 aside, its heading matched) and is shown and
// faded with the parrotfish. When the parrotfish nears its next coral (.5) a small blue damselfish hovers at the coral's top; when
// the parrotfish starts biting that coral and the cooldown (8–14 s) is over, or on Strike(), the trumpetfish darts out 1.2 a second
// to the damselfish, snaps (.3 s; 60 % eaten, else it flees and fades) and slides back .4 a second to its ride spot. The chronicle
// and a message on the first strike near. Looks only.
using System;

namespace TerraMir.Core
{
    public sealed class Trumpetfish
    {
        public const string CHRON = "trb533";       // «В лагуне атолла рыба-труба пряталась над рыбой-попугаем, а потом бросилась из-за неё на маленькую рыбку»
        public const string SEEN_T = "Рыба-труба охотится из засады!";
        public const double SIZE = 1.8;             // TRB_S
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.trbHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Ride, Strike, Snap, Back }
        public enum Fate { Idle, Eaten, Flee }
        // the damselfish (TRB.prey): where it hovers, its clock, its fate, its life, its flight, its sway
        public sealed class Damsel { public double X, Y, Z, A, L = 1, Dx, Dy; public Fate St; public readonly double[] V = new double[2]; }

        // TRB
        public double K, X, Y, Z, H, Pitch = -.15, U, Cd = 6, MaxRide, MinWet = 9, Tt;
        public int Strikes, Eats, Misses;
        public bool On, Said;
        public Doing St = Doing.Ride;
        public Damsel Prey;
        // drawn while Shown: the body at BodyM, the tail fan at TailM and, with FishShown, the damselfish at FishM (the three.js
        // matrices, 16 numbers column by column)
        public bool Shown, FishShown;
        public readonly double[] BodyM = new double[16], TailM = new double[16], FishM = new double[16];
        readonly double[] m = new double[16], x4 = new double[16];
        readonly LandShape land; readonly Parrotfish prf;

        public Trumpetfish(LandShape land, Parrotfish prf, int seed = 533)
        {
            this.land = land; this.prf = prf;
            var r = new Random(seed); Rand = r.NextDouble;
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
        void TurnY(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, c, 0, -s, 0, 1, 0, s, 0, c, 0, 0, 0); Mul(m, x4); }

        // compose(position, the quaternion of Euler (0, ey, ez, 'YZX'), (s, s, s)) into e
        static void Compose(double[] e, double px, double py, double pz, double ey, double ez, double s)
        {
            double c1 = Math.Cos(0 / 2.0), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(0 / 2.0), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(e, (1 - (yy + zz)) * s, (xy + wz) * s, (xz - wy) * s, (xy - wz) * s, (1 - (xx + zz)) * s, (yz + wx) * s, (xz + wy) * s, (yz - wx) * s, (1 - (xx + yy)) * s, px, py, pz);
        }

        // trbHost(): the ride spot over the first parrotfish [x, y, z, heading]
        public double[] Host()
        {
            var f = prf.F[0]; double c = Math.Cos(f.H), s = Math.Sin(f.H), y = f.Ry != 0 ? f.Ry : f.Y;
            return new[] { f.X + TerraMath.Wdx(f.X, f.Z) - s * .02, Math.Min(LandShape.WATER - .05, y + .075), f.Z + TerraMath.Wdz(f.X, f.Z) + c * .02, f.H };
        }

        // the damselfish at coral c
        static Damsel At(Parrotfish.Coral c) => new Damsel { X = c.X + .03, Y = Math.Min(LandShape.WATER - .05, c.Top + .04), Z = c.Z - .03, A = 0, St = Fate.Idle, L = 1 };

        // trbStrike() (G.trbStrike): false with no trumpetfish («Нет рыбы-трубы») or when it is busy («Рыба-труба уже охотится»)
        public bool Strike()
        {
            if (!prf.Init || !On) return false;
            if (St != Doing.Ride) return false;
            var f = prf.F[0];
            if (Prey == null) Prey = At(prf.C[Math.Max(0, f.C)]);
            St = Doing.Strike; U = 0; Strikes++;
            return true;
        }

        void Hide() { Shown = false; FishShown = false; }

        void Turn(double h, double k, double d)
        {
            double dh = h - H;
            dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
            H += dh * Math.Min(1, d * k);
        }

        // updateTrb533(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            bool was = On; On = prf.Init && prf.K > 0; K = prf.Init ? prf.K : 0;
            if (On && !was && St == Doing.Ride) { var h0 = Host(); X = h0[0]; Y = h0[1]; Z = h0[2]; H = h0[3]; }
            if (!On)
            {
                Hide();
                if (!prf.Init) { Prey = null; St = Doing.Ride; }
                return;
            }
            double S = SIZE * K;
            var f = prf.F[0]; var Hs = Host();
            bool near = CamDist() < 24 && TerraMath.JsHypot(f.X - CamX(), f.Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d; Cd -= d;
                double pt = -.15;
                var c = f.C >= 0 ? prf.C[f.C] : null;
                if (Prey == null && c != null && f.St == Parrotfish.Doing.Swim && TerraMath.JsHypot(f.Tx - f.X, f.Tz - f.Z) < .5) Prey = At(c);
                if (St == Doing.Ride)
                {
                    X += (Hs[0] - X) * Math.Min(1, d * 12); Y += (Hs[1] - Y) * Math.Min(1, d * 12); Z += (Hs[2] - Z) * Math.Min(1, d * 12); Turn(Hs[3], 4, d);
                    MaxRide = Math.Max(MaxRide, TerraMath.JsHypot(X - Hs[0], Y - Hs[1], Z - Hs[2]));
                    if (Prey != null && Prey.St == Fate.Idle && f.St == Parrotfish.Doing.Bite && Cd <= 0) Strike();
                }
                else if (St == Doing.Strike)
                {
                    var p = Prey; double dx = p.X - X, dy = p.Y - Y, dz = p.Z - Z, L = TerraMath.JsHypot(dx, dy, dz);
                    Turn(Math.Atan2(dz, dx), 8, d); pt = Math.Atan2(dy, TerraMath.JsHypot(dx, dz)) * .8;
                    if (L <= .05 * S + .005)
                    {
                        St = Doing.Snap; U = 0;
                        if (Rand() < .6) { p.St = Fate.Eaten; Eats++; }
                        else { p.St = Fate.Flee; Misses++; double a = Rand() * 6.283; p.V[0] = Math.Cos(a) * .5; p.V[1] = Math.Sin(a) * .5; }
                        if (!Said && near)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                    }
                    else { double v = Math.Min(L - .05 * S, 1.2 * d); X += dx / L * v; Y += dy / L * v; Z += dz / L * v; }
                }
                else if (St == Doing.Snap)
                {
                    U += d;
                    if (U >= .3) { St = Doing.Back; U = 0; Cd = 8 + Rand() * 6; }
                }
                else
                {
                    double dx = Hs[0] - X, dy = Hs[1] - Y, dz = Hs[2] - Z, L = TerraMath.JsHypot(dx, dy, dz);
                    if (L < .02) St = Doing.Ride;
                    else { double v = Math.Min(L, .4 * d); X += dx / L * v; Y += dy / L * v; Z += dz / L * v; Turn(L > .08 ? Math.Atan2(dz, dx) : Hs[3], L > .08 ? 5 : 4, d); }
                }
                Pitch += (pt - Pitch) * Math.Min(1, d * 5); Y = Math.Min(LandShape.WATER - .05, Math.Max(land.SampleY(X, Z) + .04, Y)); MinWet = Math.Min(MinWet, LandShape.WATER - Y);
                var q = Prey;
                if (q != null)
                {
                    q.A += d;
                    if (q.St == Fate.Idle) { q.Dx = .015 * Math.Sin(q.A * 3); q.Dy = .008 * Math.Sin(q.A * 5); }
                    else if (q.St == Fate.Flee) { q.X += q.V[0] * d; q.Z += q.V[1] * d; q.L -= d * 1.2; }
                    else q.L -= d * 4;
                    if (q.L <= 0 || q.St == Fate.Idle && f.C >= 0 && TerraMath.JsHypot(prf.C[f.C].X - q.X + .03, prf.C[f.C].Z - q.Z - .03) > .1 && St == Doing.Ride) Prey = null;
                }
            }
            double sw = St == Doing.Strike ? .25 : .08;
            Compose(m, X, Y, Z, -H, Pitch, S); Array.Copy(m, BodyM, 16);
            Move(-.05, 0, 0); TurnY(sw * Math.Sin(Tt * (St == Doing.Strike ? 18 : 5))); Array.Copy(m, TailM, 16);
            var pr = Prey;
            if (pr != null)
            {
                double g = K * Math.Max(0, Math.Min(1, pr.L)) * 1.4;
                Compose(FishM, pr.X + pr.Dx, pr.Y + pr.Dy, pr.Z, pr.St == Fate.Flee ? -Math.Atan2(pr.V[1], pr.V[0]) : -pr.A * .3, 0, g);
                FishShown = true;
            }
            else FishShown = false;
            Shown = true;
        }
    }
}
