// The grass snake on a boulder (step U242), the prototype's updateSnake169, looks only: in summer by day (eve under .42), no rain or
// storm over .1, not the snow look, the camera within 40: 50 s in (then a try every 20 s; 70 to 130 s after a visit) a boulder within
// 9 of the view (on land, nobody within 2.2; the nearest four, a little at random) gets a snake from the side away from the rock's
// small lump: the cells .7 to 1.9 out on that line must be free land at the rock's height. The rock lies where the flora put it and
// its top is an ellipsoid (.36 and .31 of its size across, .382 up) with a ramp at the rim. The head follows a trail: in from 2.06
// out with a sideways wave, then a spiral on top from .15 to .04 round 1.6 times; the body (22 beads) lies on the trail behind the
// head, so it ends in a coil. It basks 35 to 55 s, head raised, the tongue flicking. Somebody within 1.3, the time, or the weather
// sends it off fast along a new wavy line to 1.9 out, and it shrinks into the grass. Drawn with the rock's own warp. Nothing saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Snake
    {
        public const string CHRON = "snake1";       // «На тёплом валуне впервые грелся уж»
        public const string BASK_T = "На валуне греется уж: у него жёлтые пятна на голове";
        public const int N = 22;                    // UZ_N
        public const double L = .46;                // UZ_L
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // late spring, summer, early autumn; no winter; not the snow look
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<List<double[]>> Children;       // the children out of doors (kids ok, not at home): x, z
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // UZ
        public string St = "off", Why = "";
        public bool Said;
        public int C = -1, Runs, Ci;
        public double Rx, Rz, Ry, S = 1, Gy, Ox, Oz, Hs, Sc, U, Dur, Cool = 50, Flick = 2, Tong, Lift, Spd = .5, End;
        public readonly List<double> X = new List<double>(), Y = new List<double>(), Z = new List<double>(), A = new List<double>();
        // drawn while Shown: N beads at BeadAt [x, y, z, the turn as the page's quaternion x, y, z, w, size x, y, z]; the head at HeadAt
        // [x, y, z, pitch, turn (YXZ), size]; the tongue while TongueOn at TongueAt [x, y, z, size x, y, z] turned as the head
        public bool Shown, TongueOn;
        public readonly double[][] BeadAt = new double[N][];
        public readonly double[] HeadAt = new double[6], TongueAt = new double[6];
        readonly double[] dq = { 0, 0, 0, 1 };      // uzD's turn, kept from bead to bead and from frame to frame
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public Snake(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 169)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) BeadAt[k] = new double[10];
        }

        // uzOk()
        bool Ok()
        {
            double eve = Eve != null ? Eve() : 0;
            return Season() && eve < .42 && !((WetK != null ? WetK() : 0) > .1) && CamDist() < 40;
        }

        // uzRockY(px, pz): the rock's top over its foot
        double RockY(double px, double pz)
        {
            double dx = px - Rx, dz = pz - Rz, cs = Math.Cos(Ry), sn = Math.Sin(Ry), lx = dx * cs - dz * sn, lz = dx * sn + dz * cs, s = S, r = TerraMath.JsHypot(lx / (.36 * s), lz / (.31 * s));
            return r < 1 ? s * (.16 + .222 * Math.Sqrt(1 - r * r)) : r < 1.15 ? s * .16 * (1.15 - r) / .15 : 0;
        }

        // uzFree(x, z, c)
        bool Free(double x, double z, int c)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int q = land.Idx(i, j);
            return q == c || land.Heights[q] == land.Heights[c] && !sites.WaterAt(q) && land.Bld[q] == 0 && land.StairCell[q] == 0 && land.BridgeAt[q] == 0 && land.Obj[q] == 0 && !lands.Hidden(q);
        }

        // uzDirOk(a, c, d0, d1): not over the lump, free land all the way
        bool DirOk(double a, int c, double d0, double d1)
        {
            double lump = Ry + .5, dl = a - lump;
            dl = Math.Atan2(Math.Sin(dl), Math.Cos(dl));
            if (Math.Abs(dl) < 1.05) return false;
            for (double d = d0; d <= d1 + 1e-6; d += .3) if (!Free(Rx + Math.Sin(a) * d, Rz + Math.Cos(a) * d, c)) return false;
            return true;
        }

        // uzPush(x, z, lift)
        void Push(double x, double z, double lift = 0)
        {
            int n = X.Count; double y = Gy + RockY(x, z) + .019 + lift;
            if (n > 0)
            {
                double a = A[n - 1] + TerraMath.JsHypot(x - X[n - 1], z - Z[n - 1], y - Y[n - 1]);
                if (a - A[n - 1] < 1e-4) return;
                A.Add(a);
            }
            else A.Add(0);
            X.Add(x); Y.Add(y); Z.Add(z);
        }

        // uzLine(a, d0, d1, back): a straight wavy run along a between d0 and d1 from the rock's centre
        void Line(double a, double d0, double d1, bool back)
        {
            double ex = Math.Sin(a), ez = Math.Cos(a); int n = (int)Math.Ceiling(Math.Abs(d1 - d0) / .02);
            for (int k = 0; k <= n; k++)
            {
                double d = d0 + (d1 - d0) * k / n, w = Math.Sin(Math.Abs(d - d0) / .24 * Math.PI * 2) * .035 * Math.Min(1, Math.Min(Math.Abs(d - d0) / .15, back ? 1 : Math.Max(0, d - .15) / .15));
                Push(Rx + ex * d + ez * w, Rz + ez * d - ex * w);
            }
        }

        // uzAt(arc, o): the trail's point at that length
        void At(double arc, double[] o)
        {
            int i = Math.Max(0, Math.Min(Ci, A.Count - 2));
            if (arc <= 0) { o[0] = X[0]; o[1] = Y[0]; o[2] = Z[0]; return; }
            while (i > 0 && A[i] > arc) i--;
            while (i < A.Count - 2 && A[i + 1] < arc) i++;
            if (i >= A.Count - 1) { int n = A.Count - 1; o[0] = X[n]; o[1] = Y[n]; o[2] = Z[n]; return; }
            double u = (arc - A[i]) / Math.Max(1e-6, A[i + 1] - A[i]);
            o[0] = X[i] + (X[i + 1] - X[i]) * u; o[1] = Y[i] + (Y[i + 1] - Y[i]) * u; o[2] = Z[i] + (Z[i + 1] - Z[i]) * u;
            Ci = i;
        }

        // uzNear(): somebody within 1.3 of the rock
        double[] Near()
        {
            foreach (var f in folk.People) if (TerraMath.JsHypot(f.X - Rx, f.Z - Rz) < 1.3) return new[] { f.X, f.Z };
            var ks = Children != null ? Children() : null;
            if (ks != null) foreach (var h in ks) if (TerraMath.JsHypot(h[0] - Rx, h[1] - Rz) < 1.3) return h;
            return null;
        }

        void Clear() { X.Clear(); Y.Clear(); Z.Clear(); A.Clear(); Ci = 0; }

        // uzStart(any)
        public bool Start(bool any)
        {
            Why = "";
            if (St != "off") { Why = "busy"; return false; }
            if (!any && !Ok()) return false;
            double cx = CamX(), cz = CamZ(); int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz);
            var Ls = new List<KeyValuePair<double, int>>();
            for (int j = cj - 9; j <= cj + 9; j++)
                for (int i = ci - 9; i <= ci + 9; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Cold(c) || land.Obj[c] != Flora.T_BOULDER || lands.Hidden(c) || land.Heights[c] < 2 || folk.DyingList.Exists(d => d.C == c)) continue;
                    double dd = TerraMath.JsHypot(i + .5 - cx, j + .5 - cz);
                    if (dd > 9) continue;
                    if (folk.People.Exists(f => TerraMath.JsHypot(f.X - i - .5, f.Z - j - .5) < 2.2)) continue;
                    Ls.Add(new KeyValuePair<double, int>(dd + Rand() * 3, c));
                }
            if (Ls.Count == 0) { Why = "norock"; return false; }
            var sorted = new List<KeyValuePair<double, int>>(Ls);
            sorted.Sort((p, q) => p.Key.CompareTo(q.Key));   // keys drawn at random: no ties to keep in order
            for (int m = 0; m < Math.Min(4, sorted.Count); m++)
            {
                int c = sorted[m].Value, i = c % land.W, j = c / land.W;
                double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
                C = c; Rx = i + .5 + (r1 - .5) * .36; Rz = j + .5 + (r2 - .5) * .36; Ry = r3 * 6.28; S = .85 + r3 * .4; Gy = land.CurY[c]; Ox = TerraMath.Wdx(Rx, Rz); Oz = TerraMath.Wdz(Rx, Rz);
                double a0 = Ry + .5 + Math.PI;
                foreach (double da in new[] { 0, .5, -.5, 1, -1, 1.5, -1.5 })
                {
                    double a = a0 + da + (Rand() - .5) * .3;
                    if (!DirOk(a, c, .7, 1.9)) continue;
                    Clear(); Line(a, 1.6 + L, .15, false);
                    double t0 = Math.Atan2(X[X.Count - 1] - Rx, Z[Z.Count - 1] - Rz), dir = Rand() < .5 ? 1 : -1;
                    End = A[A.Count - 1];
                    for (int k = 1; k <= 100; k++) { double u = k / 100.0, th = t0 + dir * u * 1.6 * Math.PI * 2, r = .15 - .11 * u; Push(Rx + Math.Sin(th) * r, Rz + Math.Cos(th) * r); }
                    St = "in"; Hs = L; U = 0; Sc = 0; Said = false; Flick = 1.5; Tong = 0; Lift = 0; Spd = .55; Runs++;
                    return true;
                }
            }
            Why = "noside";
            return false;
        }

        // uzAway(from)
        void Away(double[] from)
        {
            Why = from != null ? "near" : St == "bask" && U >= Dur ? "time" : "other";
            var o = new double[3]; At(Hs, o);
            int n = A.FindIndex(v => v > Hs);
            if (n > 0) { X.RemoveRange(n, X.Count - n); Y.RemoveRange(n, Y.Count - n); Z.RemoveRange(n, Z.Count - n); A.RemoveRange(n, A.Count - n); }
            Push(o[0], o[2], 0);
            double bs = from != null ? Math.Atan2(Rx - from[0], Rz - from[1]) : Ry + .5 + Math.PI + (Rand() - .5) * 2, d0 = TerraMath.JsHypot(o[0] - Rx, o[2] - Rz);
            foreach (double da in new[] { 0, .5, -.5, 1, -1, 1.5, -1.5, 2, -2, 2.6, -2.6, Math.PI })
            {
                double a = bs + da;
                if (!DirOk(a, C, Math.Max(.7, d0), 1.9)) continue;
                double ex = Math.Sin(a), ez = Math.Cos(a), sx = o[0], sz = o[2]; int m = (int)Math.Ceiling(1.9 / .02);
                for (int k = 1; k <= m; k++) { double d = 1.9 * k / m, w = Math.Sin(d / .24 * Math.PI * 2) * .035 * Math.Min(1, d / .15); Push(sx + ex * d + ez * w, sz + ez * d - ex * w); }
                St = "away"; Spd = 1.15; U = 0; Lift = 0; Tong = 0;
                return;
            }
            St = "hide"; U = 0;
        }

        void Off(double cool) { St = "off"; Cool = cool; Shown = TongueOn = false; }

        // Object3D.lookAt for a mesh: its z toward (tx, ty, tz) from (px, py, pz); the turn into q
        static void Look(double px, double py, double pz, double tx, double ty, double tz, double[] q)
        {
            double zx = tx - px, zy = ty - py, zz = tz - pz;
            if (zx * zx + zy * zy + zz * zz == 0) zz = 1;
            double l = Math.Sqrt(zx * zx + zy * zy + zz * zz); if (l == 0) l = 1;
            zx /= l; zy /= l; zz /= l;
            double xx = zz, xy = 0, xz = -zx;   // up (0, 1, 0) × z
            if (xx * xx + xy * xy + xz * xz == 0)
            {
                zz += .0001; l = Math.Sqrt(zx * zx + zy * zy + zz * zz); zx /= l; zy /= l; zz /= l;
                xx = zz; xy = 0; xz = -zx;
            }
            l = Math.Sqrt(xx * xx + xy * xy + xz * xz); if (l == 0) l = 1;
            xx /= l; xy /= l; xz /= l;
            double yx = zy * xz - zz * xy, yy = zz * xx - zx * xz, yz = zx * xy - zy * xx;
            // Quaternion.setFromRotationMatrix
            double m11 = xx, m12 = yx, m13 = zx, m21 = xy, m22 = yy, m23 = zy, m31 = xz, m32 = yz, m33 = zz, tr = m11 + m22 + m33, s;
            if (tr > 0) { s = .5 / Math.Sqrt(tr + 1.0); q[3] = .25 / s; q[0] = (m32 - m23) * s; q[1] = (m13 - m31) * s; q[2] = (m21 - m12) * s; }
            else if (m11 > m22 && m11 > m33) { s = 2.0 * Math.Sqrt(1.0 + m11 - m22 - m33); q[3] = (m32 - m23) / s; q[0] = .25 * s; q[1] = (m12 + m21) / s; q[2] = (m13 + m31) / s; }
            else if (m22 > m33) { s = 2.0 * Math.Sqrt(1.0 + m22 - m11 - m33); q[3] = (m13 - m31) / s; q[0] = (m12 + m21) / s; q[1] = .25 * s; q[2] = (m23 + m32) / s; }
            else { s = 2.0 * Math.Sqrt(1.0 + m33 - m11 - m22); q[3] = (m21 - m12) / s; q[0] = (m13 + m31) / s; q[1] = (m23 + m32) / s; q[2] = .25 * s; }
        }

        // v turned by the quaternion q (Vector3.applyQuaternion)
        static void Turn(double[] q, double vx, double vy, double vz, double[] o)
        {
            double tx = 2 * (q[1] * vz - q[2] * vy), ty = 2 * (q[2] * vx - q[0] * vz), tz = 2 * (q[0] * vy - q[1] * vx);
            o[0] = vx + q[3] * tx + q[1] * tz - q[2] * ty; o[1] = vy + q[3] * ty + q[2] * tx - q[0] * tz; o[2] = vz + q[3] * tz + q[0] * ty - q[1] * tx;
        }

        // updateSnake169(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                Shown = TongueOn = false;
                if ((Cool -= dt) <= 0) Cool = Start(false) ? 70 + Rand() * 60 : 20;
                return;
            }
            if (land.Obj[C] != Flora.T_BOULDER || lands.Hidden(C)) { Off(40); return; }
            var near = St == "in" || St == "bask" ? Near() : null;
            double len = A[A.Count - 1];
            if (St == "in")
            {
                Sc = Math.Min(1, Sc + dt / .5); Hs = Math.Min(len, Hs + dt * (Hs > End ? .32 : Spd));
                if (near != null || !Ok()) Away(near);
                else if (Hs >= len) { St = "bask"; U = 0; Dur = 35 + Rand() * 20; }
            }
            else if (St == "bask")
            {
                U += dt; Lift = Math.Min(1, Lift + dt * 1.5);
                if ((Flick -= dt) <= 0) { Flick = 1.6 + Rand() * 1.6; Tong = .4; }
                if (Tong > 0) Tong = Math.Max(0, Tong - dt);
                if (!Said && TerraMath.JsHypot(Rx - CamX(), Rz - CamZ()) < 12 && CamDist() < 36 && U > 1)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(BASK_T, 3.2f);
                }
                if (near != null || U >= Dur || !Ok()) Away(near);
            }
            else if (St == "away")
            {
                Hs = Math.Min(len, Hs + dt * Spd);
                if (len - Hs < L + .2) Sc = Math.Max(0, Sc - dt / .5);
                if (Sc <= 0 || Hs >= len) { Off(70 + Rand() * 60); return; }
            }
            else if (St == "hide")
            {
                Sc = Math.Max(0, Sc - dt / .6);
                if (Sc <= 0) { Off(70 + Rand() * 60); return; }
            }
            double sc = Math.Max(.01, Sc), step = L / (N - 1);
            var P = new double[N + 1][];
            for (int k = 0; k <= N; k++)
            {
                var p = new double[3]; At(Hs - k * step, p);
                if (k == 0 && St != "away") p[1] += .016 * Lift;
                P[k] = p;
            }
            for (int k = 0; k < N; k++)
            {
                double[] a = P[k], b = P[k + 1];
                double r = (k < 4 ? .019 + k * .0012 : k < N * .35 ? .023 : .023 * Math.Max(.18, 1 - (k - N * .35) / (N * .65))) * sc;
                double mx = (a[0] + b[0]) / 2, my = (a[1] + b[1]) / 2, mz = (a[2] + b[2]) / 2, d = TerraMath.JsHypot(a[0] - b[0], a[1] - b[1], a[2] - b[2]);
                double px = mx + Ox, py = my - .019 + r * .85, pz = mz + Oz;
                if (d > 1e-5) Look(px, py, pz, a[0] + Ox, a[1] - .019 + r * .85, a[2] + Oz, dq);
                var o = BeadAt[k];
                o[0] = px; o[1] = py; o[2] = pz; o[3] = dq[0]; o[4] = dq[1]; o[5] = dq[2]; o[6] = dq[3]; o[7] = r * 2; o[8] = r * 1.7; o[9] = Math.Max(r * 2, d * 1.5);
            }
            double[] h = P[0], n1 = P[1];
            double hx = h[0] - n1[0], hz = h[2] - n1[2], hl = TerraMath.JsHypot(hx, hz);
            if (hl == 0) hl = 1;
            double hy = h[1] - .019 + .017 * sc + (St == "bask" ? Math.Sin(t * 1.3) * .002 : 0);
            HeadAt[0] = h[0] + hx / hl * .018 * sc + Ox; HeadAt[1] = hy; HeadAt[2] = h[2] + hz / hl * .018 * sc + Oz;
            HeadAt[3] = St == "bask" ? -.18 * Lift : 0; HeadAt[4] = Math.Atan2(hx, hz); HeadAt[5] = sc;
            Glider.Euler(HeadAt[3], HeadAt[4], 0, dq);
            Shown = true; TongueOn = false;
            if (Tong > 0)
            {
                double fl = Math.Abs(Math.Sin((.4 - Tong) * Math.PI * 7.5));
                var v = new double[3];
                Turn(dq, 0, 0, 1, v); double x = HeadAt[0] + v[0] * (.032 * sc), y = HeadAt[1] + v[1] * (.032 * sc), z = HeadAt[2] + v[2] * (.032 * sc);
                Turn(dq, 0, 1, 0, v); x += v[0] * (-.003 * sc); y += v[1] * (-.003 * sc); z += v[2] * (-.003 * sc);
                TongueAt[0] = x; TongueAt[1] = y; TongueAt[2] = z; TongueAt[3] = sc; TongueAt[4] = sc; TongueAt[5] = sc * Math.Max(.05, fl);
                TongueOn = true;
            }
        }
    }
}
