// The trout of the mountain brook (step U423), the prototype's updateFrt355 (FRT, frtSpots, frtLeap, frtSplash, frtPos): the falls
// of the brook (a run of samples each more than .02 lower than the one before, from its top Kt to its bottom Kb; kept when the drop
// is at least .3, at most ten) are laid out again with the brook. Every 2.5 to 7.5 s, while the Far land is open, the brook shown,
// the camera under 32, eve under .85 and no storm over .3, and fewer than two leaps are on, a trout leaps at a fall within 12 of the
// view (one picked at random among those without a leap): from the pool two samples below its bottom toward two samples above its
// top. It makes it only when the drop is at most .7, and then 55 in 100; a failed leap rises to .6 of the drop (at most .5) and
// slides back into the pool. Splash drops at both ends, a plop near the view; the chronicle once, the first time one makes it near
// the view. Looks and sound only: nothing is saved. Drawn: the leaping fish and the drops as three.js matrices. The bear of the
// brook (v368) later sends its own leaps up a fall through Leap(q, true) and reads Leaps, Pos and Splash.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Trout
    {
        public const string CHRON = "frt355";       // «В горном ручье форель прыгает вверх по перекатам»
        public const string SEEN_T = "Форель перепрыгнула водопадик на горном ручье";
        public const int FISH = 2, DROPS = 24;      // frtM, frtDrop
        public const int DROP_COL = 0xf2fbff;       // frtDrop (MeshBasicMaterial)

        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, StormK = () => 0;   // eve; weather.k while it storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double> Tone;   // tone(f, dur, vol, type, end f)
        public bool ReducedMotion;

        // a fall of the brook (FRT.sp): its bottom and top samples, the drop, the pool (A) and the ledge above (B)
        public sealed class Spot { public int Kb, Kt, A, B; public double Drop; }
        // a leap (FRT.L): its fall, whether it makes it, time, length, from A to B, height, heading; Brf is the bear's mark (v368)
        public sealed class Leap { public Spot Q; public bool Ok; public double U, Dur, Hgt, Yaw; public double[] A, B; public string Brf; }
        // a drop (FRT.dr)
        sealed class Drop { public double X, Y, Z, F, Vx, Vz, Vy, T; }

        // FRT
        public double T = 4;
        public int Key = -1, N, Oks, Fails;
        public List<double[]> Pref;
        public bool Said;
        public readonly List<Spot> Sp = new List<Spot>();
        public readonly List<Leap> Leaps = new List<Leap>();
        readonly List<Drop> dr = new List<Drop>();
        // drawn: NFish leaping fish at FishM, NDrop drops at DropM (frtM.count, frtDrop.count)
        public int NFish, NDrop;
        public readonly double[][] FishM = new double[FISH][], DropM = new double[DROPS][];
        readonly Lands lands; readonly Brook brook;

        public Trout(Lands lands, Brook brook, int seed = 355)
        {
            this.lands = lands; this.brook = brook;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < FISH; k++) FishM[k] = new double[16];
            for (int k = 0; k < DROPS; k++) DropM[k] = new double[16];
        }

        // frtSpots()
        public void Spots()
        {
            var P = brook.Pts; Sp.Clear(); Key = brook.Builds; Pref = P;
            if (P == null || P.Count < 12) return;
            int n = P.Count - 1;
            for (int k = 1; k < n - 1 && Sp.Count < 10; k++)
            {
                if (!(P[k][1] - P[k + 1][1] > .02)) continue;
                int j = k;
                while (j < n && P[j][1] - P[j + 1][1] > .02) j++;
                double drop = P[k][1] - P[j][1];
                if (drop >= .3 && j < n - 1 && !brook.Under(k) && !brook.Under(j)) Sp.Add(new Spot { Kb = j, Kt = k, Drop = drop, A = Math.Min(n, j + 2), B = Math.Max(0, k - 2) });
                k = j;
            }
        }

        // frtOk()
        bool Ok() => lands.LandOpen(5) && brook.Shown && CamDist() < 32 && Eve() < .85 && !(StormK() > .3);

        // frtLeap(q, ok): ok null leaves it to chance
        public void LeapAt(Spot q, bool? ok = null)
        {
            var P = brook.Pts; var A = P[q.A]; var B = P[q.B]; bool can = q.Drop <= .7;
            bool o = ok ?? (can && Rand() < .55);
            Leaps.Add(new Leap { Q = q, Ok = o, U = 0, Dur = o ? .55 + .25 * q.Drop : .5 + .2 * Math.Min(q.Drop, .8), A = (double[])A.Clone(), B = (double[])B.Clone(),
                Hgt = o ? .12 + .1 * q.Drop : Math.Min(.5, q.Drop * .6), Yaw = Math.Atan2(B[0] - A[0], B[2] - A[2]) });
            N++; Splash(A, 5);
        }

        // frtSplash(p, n)
        public void Splash(double[] p, int n)
        {
            if (!ReducedMotion)
                for (int k = 0; k < n && dr.Count < DROPS; k++)
                {
                    double a = Rand() * 6.283, r = .12 + Rand() * .2;
                    dr.Add(new Drop { X = p[0], Y = p[1] + .01, Z = p[2], F = p[1] - .01, Vx = Math.Sin(a) * r, Vz = Math.Cos(a) * r, Vy = .4 + Rand() * .35, T = 0 });
                }
            if (TerraMath.JsHypot(p[0] - CamX(), p[2] - CamZ()) < 10 && CamDist() < 30) { double f = 520 + Rand() * 260; Tone?.Invoke(f, .05, .011, "sine", f * .55); }
        }

        // frtPos(l): [x, y, z, e, pitch]
        public static double[] Pos(Leap l)
        {
            double e = Math.Min(1, l.U / l.Dur); var A = l.A; var B = l.B; double x, y, z, vy, ds;
            if (l.Ok)
            {
                x = A[0] + (B[0] - A[0]) * e; z = A[2] + (B[2] - A[2]) * e; y = A[1] + (B[1] - A[1]) * e + l.Hgt * 4 * e * (1 - e);
                vy = (B[1] - A[1]) + l.Hgt * 4 * (1 - 2 * e); ds = TerraMath.JsHypot(B[0] - A[0], B[2] - A[2]);
            }
            else
            {
                double g = .45 * Math.Sin(Math.PI * e);
                x = A[0] + (B[0] - A[0]) * g; z = A[2] + (B[2] - A[2]) * g; y = A[1] + l.Hgt * Math.Sin(Math.PI * e);
                vy = l.Hgt * Math.PI * Math.Cos(Math.PI * e); ds = .45 * Math.PI * Math.Cos(Math.PI * e) * TerraMath.JsHypot(B[0] - A[0], B[2] - A[2]);
            }
            return new[] { x, y, z, e, -Math.Atan2(vy, Math.Abs(ds) + .05) };
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0;
            e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }

        // Matrix4.compose(position, quaternion (qx, qy, qz, qw), scale)
        static void Compose(double[] e, double x, double y, double z, double qx, double qy, double qz, double qw, double sx, double sy, double sz)
        {
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(e, (1 - (yy + zz)) * sx, (xy + wz) * sx, (xz - wy) * sx, (xy - wz) * sy, (1 - (xx + zz)) * sy, (yz + wx) * sy, (xz + wy) * sz, (yz - wx) * sz, (1 - (xx + yy)) * sz, x, y, z);
        }

        // Object3D.updateMatrix with Euler (rx, ry, 0, 'YXZ') and scale sc
        static void PutYXZ(double[] e, double x, double y, double z, double rx, double ry, double sc)
        {
            double c1 = Math.Cos(rx / 2), c2 = Math.Cos(ry / 2), c3 = Math.Cos(0 / 2.0), s1 = Math.Sin(rx / 2), s2 = Math.Sin(ry / 2), s3 = Math.Sin(0 / 2.0);
            Compose(e, x, y, z, s1 * c2 * c3 + c1 * s2 * s3, c1 * s2 * c3 - s1 * c2 * s3, c1 * c2 * s3 - s1 * s2 * c3, c1 * c2 * c3 + s1 * s2 * s3, sc, sc, sc);
        }

        // updateFrt355(dt, t)
        public void Update(double dt, double t)
        {
            if (!brook.Shown || brook.Pts == null)
            {
                if (Leaps.Count > 0 || NFish > 0) { Leaps.Clear(); dr.Clear(); NFish = NDrop = 0; }
                Key = -1; Pref = null; return;
            }
            if (Key != brook.Builds || !ReferenceEquals(Pref, brook.Pts)) { Leaps.Clear(); Spots(); }
            if ((T -= dt) <= 0)
            {
                T = 2.5 + Rand() * 5;
                if (Ok() && Leaps.Count < 2 && Sp.Count > 0)
                {
                    var P = brook.Pts; double cx = CamX(), cz = CamZ();
                    var C = Sp.FindAll(q => { var p = P[q.A]; return TerraMath.JsHypot(p[0] - cx, p[2] - cz) < 12 && !Leaps.Exists(l => l.Q == q); });
                    if (C.Count > 0) LeapAt(C[(int)Math.Floor(Rand() * C.Count)]);
                }
            }
            double m = ReducedMotion ? 0 : 1;
            for (int k = Leaps.Count - 1; k >= 0; k--)
            {
                var l = Leaps[k];
                l.U += dt;
                if (l.U >= l.Dur)
                {
                    Leaps.RemoveAt(k);
                    if (l.Ok)
                    {
                        Oks++; Splash(l.B, 4);
                        bool near = TerraMath.JsHypot(l.B[0] - CamX(), l.B[2] - CamZ()) < 10 && CamDist() < 32;
                        if (near && !Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                    else { Fails++; Splash(l.A, 4); }
                }
            }
            int n = 0;
            foreach (var l in Leaps)
            {
                var p = Pos(l);
                PutYXZ(FishM[n++], p[0], p[1], p[2], p[4], l.Yaw + (m != 0 ? .3 * Math.Sin(t * 28 + l.Yaw * 7) : 0), 1.05);
            }
            NFish = n;
            for (int q = dr.Count - 1; q >= 0; q--)
            {
                var p = dr[q];
                p.T += dt; p.Vy -= 3 * dt; p.X += p.Vx * dt; p.Z += p.Vz * dt; p.Y += p.Vy * dt;
                if (p.T > .7 || p.Y < p.F) dr.RemoveAt(q);
            }
            int nd = 0;
            foreach (var p in dr) { double s = 1 - p.T / .8; Set(DropM[nd++], s, 0, 0, 0, s, 0, 0, 0, s, p.X, p.Y, p.Z); }
            NDrop = nd;
        }
    }
}
