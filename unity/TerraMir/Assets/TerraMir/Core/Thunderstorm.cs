// The summer thunderstorm (step U542), the prototype's updateStorm76: when a summer rain starts, it becomes a storm with
// chance .55; while it pours (k over .55) the sky darkens (toward 0x56606e by .42, sky light −22 %, sun −30 %) and every 5 to
// 13 s a bolt strikes 5 to 21 cells from the view (on screen, in the map, not hidden; the sea first): 9 jagged strokes from
// 9 to 12 above the ground down to it, a 3-stroke branch from the fourth point, each with a wider glow; a soft flash at the
// top. Two or three flashes light the sky (toward 0xe6ecfa by .5) and the sky light (+70 %) and fall at 5 a second; thunder
// follows after .4 + d/16 s. The first bolt goes in the chronicle with a message. Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Thunderstorm
    {
        public const int SEG = 16;                    // STM_SEG
        public const string CHRON = "storm1";         // «Летом над долиной впервые прошла гроза»
        public const string SAY = "Летняя гроза: вдали сверкают молнии";
        public const int BOLT = 0xeaf2ff, GLOW = 0x8fa8ff, SPRITE = 0xdfe8ff, SKY = 0xe6ecfa, DARK = 0x56606e;

        public Func<double> Rand;                     // Math.random
        public Func<bool> Season;                     // summer (null: yes)
        public Func<string> Cur;                      // weather.cur
        public Func<double> K;                        // weather.k
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 35, CamPX = () => 0, CamPZ = () => 30;
        public Func<double, double, double, double[]> Project;   // a point to the screen
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double> Thunder;                // stmRumble(volume)
        public bool Reduced;                          // reducedMotion

        public double Sk, Fk, T = 3, Th, Vol, Hold;   // stmK, stmFk, stmT, stmTh, stmVol, stmHold
        public int N;                                 // stmN
        public bool Spell, Was;
        public readonly List<HeatFlicker> Queue = new List<HeatFlicker>();   // stmQ
        public readonly double[] At = new double[3];  // stmAt: the bolt's middle
        public int Count;                             // stmM.count
        public readonly double[][] M = new double[SEG][], G = new double[SEG][];   // three.js matrices: the strokes and their glows
        public bool Visible;                          // stmM.visible (k over .02)
        public double BoltOp, GlowOp, SprOp;          // stmMat, stmGlowMat, stmSpr opacities
        public double X, Y, Z, Sx = 1, Sy = 1;        // stmSpr: where and how big
        public double Dark, Flash;                    // how far the sky darkens (stmK) and lights (k)

        readonly LandShape land; readonly Lands lands;

        public Thunderstorm(LandShape land, Lands lands, int seed = 76)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < SEG; k++) { M[k] = new double[16]; G[k] = new double[16]; }
        }

        static void Norm(ref double x, ref double y, ref double z)
        {
            double l = Math.Sqrt(x * x + y * y + z * z), f = 1 / (l != 0 ? l : 1);
            x *= f; y *= f; z *= f;
        }

        static void Compose(double[] e, double x, double y, double z, double qx, double qy, double qz, double qw, double sx, double sy, double sz)
        {
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            e[0] = (1 - (yy + zz)) * sx; e[1] = (xy + wz) * sx; e[2] = (xz - wy) * sx; e[3] = 0;
            e[4] = (xy - wz) * sy; e[5] = (1 - (xx + zz)) * sy; e[6] = (yz + wx) * sy; e[7] = 0;
            e[8] = (xz + wy) * sz; e[9] = (yz - wx) * sz; e[10] = (1 - (xx + yy)) * sz; e[11] = 0;
            e[12] = x; e[13] = y; e[14] = z; e[15] = 1;
        }

        // stmSeg: a box from a to b (dummy.lookAt(b) from the middle), w thick; its glow 2.4 times as thick
        void Seg(int n, double[] a, double[] b, double w)
        {
            double dx = b[0] - a[0], dy = b[1] - a[1], dz = b[2] - a[2], L = TerraMath.JsHypot(dx, dy, dz); if (L == 0) L = .01;
            double mx = (a[0] + b[0]) / 2, my = (a[1] + b[1]) / 2, mz = (a[2] + b[2]) / 2;
            double zx = b[0] - mx, zy = b[1] - my, zz = b[2] - mz;
            if (zx * zx + zy * zy + zz * zz == 0) zz = 1;
            Norm(ref zx, ref zy, ref zz);
            double xx = zz, xy = 0, xz = -zx;   // up (0, 1, 0) × z
            if (xx * xx + xy * xy + xz * xz == 0) { zz += .0001; Norm(ref zx, ref zy, ref zz); xx = zz; xy = 0; xz = -zx; }
            Norm(ref xx, ref xy, ref xz);
            double yx = zy * xz - zz * xy, yy = zz * xx - zx * xz, yz = zx * xy - zy * xx;   // z × x
            double m11 = xx, m12 = yx, m13 = zx, m21 = xy, m22 = yy, m23 = zy, m31 = xz, m32 = yz, m33 = zz, tr = m11 + m22 + m33, qx, qy, qz, qw;
            if (tr > 0) { double s = .5 / Math.Sqrt(tr + 1.0); qw = .25 / s; qx = (m32 - m23) * s; qy = (m13 - m31) * s; qz = (m21 - m12) * s; }
            else if (m11 > m22 && m11 > m33) { double s = 2.0 * Math.Sqrt(1.0 + m11 - m22 - m33); qw = (m32 - m23) / s; qx = .25 * s; qy = (m12 + m21) / s; qz = (m13 + m31) / s; }
            else if (m22 > m33) { double s = 2.0 * Math.Sqrt(1.0 + m22 - m11 - m33); qw = (m13 - m31) / s; qx = (m12 + m21) / s; qy = .25 * s; qz = (m23 + m32) / s; }
            else { double s = 2.0 * Math.Sqrt(1.0 + m33 - m11 - m22); qw = (m21 - m12) / s; qx = (m13 + m31) / s; qy = (m23 + m32) / s; qz = .25 * s; }
            Compose(M[n], mx, my, mz, qx, qy, qz, qw, w, w, L + w * .6);
            Compose(G[n], mx, my, mz, qx, qy, qz, qw, w * 2.4, w * 2.4, L + w * 1.4);
        }

        // stmSpot: where the bolt strikes and how far it is from the camera
        double[] Spot(out bool sea)
        {
            double[] best = null; sea = false;
            for (int q = 0; q < 28; q++)
            {
                double a = Rand() * 6.283, d = 5 + Rand() * 16, x = CamX() + Math.Sin(a) * d, z = CamZ() + Math.Cos(a) * d;
                if (x < 4 || z < 4 || x > land.W - 4 || z > land.H - 4) continue;
                int c = land.Idx((int)Math.Floor(x), (int)Math.Floor(z));
                if (lands.Hidden(c)) continue;
                var v = Project != null ? Project(x, LandShape.LevelY(Math.Max(2, land.Heights[c])) + 3, z) : new double[] { 0, 0, 0 };
                if (v[2] >= 1 || Math.Abs(v[0]) > .8 || v[1] < -.6 || v[1] > .75) continue;
                bool s = land.Heights[c] <= 1;
                if (best == null || s && !sea) { best = new[] { x, z, TerraMath.JsHypot(x - CamPX(), z - CamPZ()) }; sea = s; if (s) break; }
            }
            return best ?? new[] { CamX(), CamZ(), CamDist() };
        }

        // stmBolt
        public void Bolt()
        {
            var sp = Spot(out _);
            double x1 = sp[0], z1 = sp[1], d = sp[2];
            int i = (int)Math.Floor(x1), j = (int)Math.Floor(z1);
            double y1 = land.Inb(i, j) ? Math.Max(LandShape.WATER, land.CurY[land.Idx(i, j)]) : LandShape.WATER, y0 = y1 + 9 + Rand() * 3;
            double x0 = x1 + (Rand() - .5) * 3, z0 = z1 + (Rand() - .5) * 3, w = .13 + d * .005;
            const int n = 9; var pts = new double[n + 1][];
            for (int q = 0; q <= n; q++)
            {
                double u = q / (double)n, jt = q != 0 && q < n ? 1 : 0;
                double px = x0 + (x1 - x0) * u + (Rand() - .5) * 1.2 * jt, py = y0 + (y1 - y0) * Math.Pow(u, 1.08), pz = z0 + (z1 - z0) * u + (Rand() - .5) * 1.2 * jt;
                pts[q] = new[] { px, py, pz };
            }
            int m = 0;
            for (int q = 0; q < n; q++) Seg(m++, pts[q], pts[q + 1], w);
            {
                var p = pts[3]; double sa = Rand() * 6.28;
                for (int q = 0; q < 3 && m < SEG; q++)
                {
                    double bx = p[0] + Math.Sin(sa) * .9 + (Rand() - .5) * .5, by = p[1] - 1.1 - Rand() * .5, bz = p[2] + Math.Cos(sa) * .9 + (Rand() - .5) * .5;
                    var b = new[] { bx, by, bz };
                    Seg(m++, p, b, w * .6); p = b;
                }
            }
            Count = m; At[0] = (x0 + x1) / 2; At[1] = (y0 + y1) / 2; At[2] = (z0 + z1) / 2;
            X = x0; Y = y0 + .6; Z = z0; Sx = 18 + Rand() * 8; Sy = 8 + Rand() * 3;
            int fl = 2 + (int)Math.Floor(Rand() * 2);
            for (int q = 0; q < fl; q++) { var e = new HeatFlicker(); e.T = q * (.08 + Rand() * .12); e.K = q != 0 ? .5 + Rand() * .4 : 1; Queue.Add(e); }
            N++; Th = .4 + d / 16; Vol = .36 * TerraMath.Clamp(1.3 - d / 50, .35, 1);
            if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.4f);
        }

        public void Update(double dt, double t)
        {
            string cur = Cur != null ? Cur() : "clear"; double wk = K != null ? K() : 0;
            bool summer = Season == null || Season();
            bool wet = cur == "rain" && wk > .05;
            if (wet && !Was) Spell = summer && Rand() < .55;
            Was = wet;
            bool on = Spell && summer && cur == "rain" && wk > .55;
            Sk += ((on ? 1 : 0) - Sk) * Math.Min(1, dt * .6);
            if (Sk > .5 && (T -= dt) <= 0) { T = 5 + Rand() * 8; Bolt(); }
            for (int q = Queue.Count - 1; q >= 0; q--)
            {
                var e = Queue[q];
                if ((e.T -= dt) <= 0) { Fk = Math.Max(Fk, e.K); Queue.RemoveAt(q); }
            }
            if (Hold > 0) { Hold -= dt; Fk = Math.Max(Fk, .9); }
            if (Th > 0 && (Th -= dt) <= 0) Thunder?.Invoke(Vol);
            Fk = Math.Max(0, Fk - dt * (Reduced ? 2.5 : 5));
            double k = Fk * (Reduced ? .5 : 1);
            Dark = Sk > .01 ? Sk : 0;
            Visible = k > .02; BoltOp = Math.Min(1, k * 1.5); GlowOp = Math.Min(.35, k * .45); SprOp = k * .8;
            Flash = k > .01 ? k : 0;
        }

        // the storm on a linear sky colour: darker with the storm, lit by the flash
        public double[] Tint(double[] sky)
        {
            double[] s = sky;
            if (Dark > 0) s = Lerp(s, Evening.Lin(DARK), Dark * .42);
            if (Flash > 0) s = Lerp(s, Evening.Lin(SKY), Flash * .5);
            return s;
        }
        public double HemiK => (Dark > 0 ? 1 - .22 * Dark : 1) * (Flash > 0 ? 1 + Flash * .7 : 1);
        public double SunK => Dark > 0 ? 1 - .3 * Dark : 1;

        static double[] Lerp(double[] a, double[] b, double f) => new[] { a[0] + (b[0] - a[0]) * f, a[1] + (b[1] - a[1]) * f, a[2] + (b[2] - a[2]) * f };
    }
}
