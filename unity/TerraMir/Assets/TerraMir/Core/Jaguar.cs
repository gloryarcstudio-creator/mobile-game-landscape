// A jaguar fishing in the shallows of the Far land (step U281), the prototype's updateJgr402 (JGR, jgrAvoid, jgrShelf, jgrCoast,
// jgrLine, jgrSite, jgrAt, jgrCome, jgrSplash): while the Far land is open, before late evening (eve < .9), without rain over .3 and
// the camera under 34, the walk's middle within 14 of the view; it fades in and out. The Far land coast is a low bank dropping onto
// a shallow shelf before deep water, so the jaguar wades the shelf. The walk (looked for every 3 s while away, when there is none or
// the view is 14 away, and it has faded): from coast cells (free Far land meadow with water around, not the capybaras' lake) within
// 9 of the view, 8 to 17 points, each on the shelf just off a neighbouring coast cell, keeping its direction, every .15 on the
// shelf, clear of the ibises, the tapirs' shore, the coatis' route and the macaws. Away 40–60 s (2–4 s at first), then it wades .4
// a second (fading in and out at the ends, ripples every .5); at the middle it stalks 2.2 s (crouched, turned to the sea), pounces
// .7 s (a lunge .3 seaward, a splash, a ripple and a thud), shakes and looks round 2 s, steps back onto the walk and goes on. The
// chronicle and a message on the first pounce near. Looks and sound only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Jaguar
    {
        public const string CHRON = "jgr402";       // «По мелководью у Дальней земли прошёл ягуар и бросился лапой за рыбой»
        public const string SEEN_T = "Ягуар ловит рыбу на мелководье";
        public const int DROPS = 16;
        public const double SZ = .95;
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        static readonly double[][] HIPS = { new[] { -.1, .22 }, new[] { .1, .22 }, new[] { -.1, -.24 }, new[] { .1, -.24 } };
        public static readonly string[] STATES = { "away", "walk", "stalk", "pounce", "look", "back" };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        // jgrAvoid's other animals: IBS.patch, TPR.E, MCW.C ([x, z] or null), NSH.R (the coatis' route points, or null)
        public Func<double[]> IbisPatchAt = () => null, TapirsAt = () => null, MacawsAt = () => null;
        public Func<double[][]> CoatisAt = () => null;
        public Action<double, double> Ripple;       // ripple(x, z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, T; }

        // JGR
        public double K, Chk, T, Dur = 3, S, L, LastR, X, Z, Y, Ry, Ph, Cr, Lg, Sea, Vis, Px, Pz, Fx, Fz;
        public double[][] P;                        // the walk's points [x, z, toward the sea], or null
        public double[] Cum, C;                     // the length along the walk to each point; its middle [x, z]
        public Capybaras.Lake Lake;                 // cpbLake() when the walk was found
        public int Sites, Pounces, Trips, Bad, Ripples, Splashes;
        public string Why = "", St = "away";
        public bool Said, Done;
        public readonly List<Drop> Sp = new List<Drop>();
        // drawn while Shown (YXZ, each [x, y, z, turn about y, then about x, size]): the body at BodyAt [.., pitch], the head at HeadAt
        // [x, y, z, turn, nod, tilt about z, size], the tail at TailAt [.., raised], the legs at LegAt[0..3] [.., swing]; NDrop splash
        // drops at DropAt [.., turn, tumble, size]
        public bool Shown; public int NDrop;
        public readonly double[] BodyAt = new double[6], HeadAt = new double[7], TailAt = new double[6];
        public readonly double[][] LegAt = new double[4][], DropAt = new double[DROPS][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Bustards drf; readonly Capybaras cpb;

        public Jaguar(LandShape land, Lands lands, Construction sites, Bustards drf, Capybaras cpb, int seed = 402)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.drf = drf; this.cpb = cpb;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 4; k++) LegAt[k] = new double[6];
            for (int k = 0; k < DROPS; k++) DropAt[k] = new double[6];
        }

        public bool Ok() => lands.LandOpen(5) && Eve() < .9 && !(WetK() > .3) && CamDist() < 34;   // jgrOk

        static bool Near(double[] p, double x, double z, double r) => p != null && TerraMath.JsHypot(x - p[0], z - p[1]) < r;

        // jgrAvoid(x, z)
        bool Avoid(double x, double z)
        {
            if (Near(IbisPatchAt?.Invoke(), x, z, 2.5)) return false;
            if (Near(TapirsAt?.Invoke(), x, z, 2.5)) return false;
            var rt = CoatisAt?.Invoke();
            if (rt != null) foreach (var p in rt) if (TerraMath.JsHypot(x - p[0], z - p[1]) < 2) return false;
            if (Near(MacawsAt?.Invoke(), x, z, 4)) return false;
            return true;
        }

        bool InLake(int c) => Lake != null && Lake.Set.Contains(c);

        // Step U673: how much deeper than the page's .15 the shelf may lie (the terraces of U455 go down in steps of .3); the jaguar then
        // keeps its paws no deeper than .15, so its back stays above the water.
        public double Deeper;

        // jgrShelf(x, z, lo, hi): the ground from lo to hi under the sea, no building or bridge, not the lake
        public bool Shelf(double x, double z, double lo = .15, double hi = .02)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j); double wl = WaterY(), y = land.StandY(x, z);
            return y >= wl - lo - Deeper && y <= wl - hi && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && !InLake(c);
        }

        bool Wet(double x, double z)               // ibsWet(x, z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return land.Inb(i, j) && sites.WaterAt(land.Idx(i, j));
        }

        // jgrCoast(i, j): from a coast cell toward the water to the first ground .03 to .12 under the sea, .1 further [x, z, heading]
        public double[] Coast(int i, int j)
        {
            if (!land.Inb(i, j)) return null;
            int c = land.Idx(i, j);
            if (!drf.Meadow(c)) return null;
            double nx = 0, nz = 0;
            for (int b = -1; b <= 1; b++)
                for (int a = -1; a <= 1; a++)
                    if ((a != 0 || b != 0) && Wet(i + a + .5, j + b + .5) && !InLake(land.Idx(i + a, j + b))) { double l = TerraMath.JsHypot(a, b); nx += a / l; nz += b / l; }
            double ln = TerraMath.JsHypot(nx, nz);
            if (ln < .5) return null;
            nx /= ln; nz /= ln;
            double wl = WaterY();
            for (double t = .2; t <= 1; t += .05)
            {
                double y = land.StandY(i + .5 + nx * t, j + .5 + nz * t);
                if (y <= wl - .03)
                {
                    double x = i + .5 + nx * (t + .1), z = j + .5 + nz * (t + .1);
                    if (y < wl - .12 - Deeper || !Shelf(x, z) || !Avoid(x, z)) return null;
                    return new[] { x, z, Math.Atan2(nx, nz) };
                }
            }
            return null;
        }

        // jgrLine(x0, z0, x1, z1): every .15 between on the shelf
        bool Line(double x0, double z0, double x1, double z1)
        {
            int n = (int)Math.Ceiling(TerraMath.JsHypot(x1 - x0, z1 - z0) / .15);
            for (int k = 1; k < n; k++) if (!Shelf(x0 + (x1 - x0) * k / n, z0 + (z1 - z0) * k / n)) return false;
            return true;
        }

        // jgrSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            Lake = cpb.FindLake();
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            List<double[]> best = null; double bs = -1e9;
            for (int j = cj - 9; j <= cj + 9; j++)
                for (int i = ci - 9; i <= ci + 9; i++)
                {
                    var p0 = Coast(i, j);
                    if (p0 == null) continue;
                    foreach (var d0 in DIRS)
                    {
                        var pts = new List<double[]> { p0 }; var seen = new HashSet<int> { land.Idx(i, j) };
                        double dx = d0[0], dz = d0[1]; int pi = i, pj = j;
                        for (int st = 0; st < 16; st++)
                        {
                            int na = 0, nb = 0; double[] nq = null; double ns = -9;
                            for (int b = -1; b <= 1; b++)
                                for (int a = -1; a <= 1; a++)
                                {
                                    if (a == 0 && b == 0) continue;
                                    int ni = pi + a, nj = pj + b;
                                    if (!land.Inb(ni, nj) || seen.Contains(land.Idx(ni, nj))) continue;
                                    double l = TerraMath.JsHypot(a, b), dot = (a * dx + b * dz) / l;
                                    if (dot < .2) continue;
                                    var q = Coast(ni, nj);
                                    if (q == null) continue;
                                    var p = pts[pts.Count - 1]; double dl = TerraMath.JsHypot(q[0] - p[0], q[1] - p[1]);
                                    if (dl < .5 || dl > 1.6 || !Line(p[0], p[1], q[0], q[1])) continue;
                                    double sc = dot + TerraMath.Hash(ni + 402, nj) * .2;
                                    if (sc > ns) { ns = sc; na = a; nb = b; nq = q; }
                                }
                            if (nq == null) break;
                            pts.Add(nq); pi += na; pj += nb; seen.Add(land.Idx(pi, pj));
                            double ll = TerraMath.JsHypot(na, nb);
                            dx = (dx + na / ll) / 2; dz = (dz + nb / ll) / 2;
                        }
                        if (pts.Count < 8) continue;
                        var m = pts[pts.Count / 2];
                        bool onScr = false;
                        if (Project != null) { var v = Project(m[0], WaterY(), m[1]); onScr = v[2] < 1 && Math.Abs(v[0]) < .75 && Math.Abs(v[1]) < .7; }
                        double sco = -TerraMath.JsHypot(m[0] - CamX(), m[1] - CamZ()) * .4 + (onScr ? 4 : 0) + pts.Count * .15 + TerraMath.Hash(i + 7, j + 402) * .3;
                        if (sco > bs) { bs = sco; best = pts; }
                    }
                }
            if (best == null) { Why = "noshelf"; return false; }
            P = best.ToArray(); Cum = new double[P.Length];
            for (int k = 1; k < P.Length; k++) Cum[k] = Cum[k - 1] + TerraMath.JsHypot(P[k][0] - P[k - 1][0], P[k][1] - P[k - 1][1]);
            L = Cum[P.Length - 1];
            var mid = P[P.Length / 2]; C = new[] { mid[0], mid[1] }; Sea = mid[2];
            K = 0; Sites++; St = "away"; T = 0; Dur = 2 + Rand() * 2; Sp.Clear();
            return true;
        }

        // jgrAt(s): the point s along the walk [x, z, heading]
        public double[] At(double s)
        {
            s = Math.Max(0, Math.Min(L, s));
            int k = 1;
            while (k < P.Length - 1 && Cum[k] < s) k++;
            double f = (s - Cum[k - 1]) / Math.Max(1e-6, Cum[k] - Cum[k - 1]); var a = P[k - 1]; var b = P[k];
            return new[] { a[0] + (b[0] - a[0]) * f, a[1] + (b[1] - a[1]) * f, Math.Atan2(b[0] - a[0], b[1] - a[1]) };
        }

        // jgrCome(): it sets off along the walk
        public bool Come()
        {
            if (P == null || St != "away") return false;
            St = "walk"; T = 0; S = 0; Done = false; Cr = 0; Lg = 0; LastR = 0;
            var p = At(0); X = p[0]; Z = p[1]; Ry = p[2];
            return true;
        }

        // jgrSplash(x, z, n)
        void Splash(double x, double z, int n)
        {
            double wl = WaterY();
            for (int k = 0; k < n; k++)
            {
                double a = Rand() * 6.283, v = .3 + Rand() * .5;
                Sp.Add(new Drop { X = x, Y = wl + .04, Z = z, Vx = Math.Sin(a) * v, Vy = 1 + Rand() * .9, Vz = Math.Cos(a) * v });
            }
            if (Sp.Count > DROPS) Sp.RemoveRange(0, Sp.Count - DROPS);
            Splashes++;
        }

        static double Wrap(double a) => Math.Atan2(Math.Sin(a), Math.Cos(a));

        // updateJgr402(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok() && St == "away")
                {
                    bool far = C == null || TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) > 14;
                    if (far && K < .01) Site();
                }
            }
            bool show = Ok() && C != null && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 14;
            K = C == null ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0)) { Shown = false; NDrop = 0; return; }
            double m = ReducedMotion ? 0 : 1;
            bool near = CamDist() < 30 && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 12;
            T += d; bool walking = false;
            if (St == "away") { Vis = 0; if (T >= Dur) Come(); }
            else if (St == "walk")
            {
                S += .4 * d; walking = true;
                var p = At(S); X = p[0]; Z = p[1]; Ry += Wrap(p[2] - Ry) * Math.Min(1, d * 5);
                Vis = Math.Max(0, Math.Min(1, Math.Min(S / .5, (L - S) / .5))); Cr = Math.Max(0, Cr - d * 2); Lg = Math.Max(0, Lg - d * 2);
                if (S - LastR >= .5 && Vis > .3) { LastR = S; Ripple?.Invoke(X, Z); Ripples++; }
                if (!Done && S >= L / 2) { Done = true; St = "stalk"; T = 0; Dur = 2.2; }
                if (S >= L) { St = "away"; T = 0; Dur = 40 + Rand() * 20; Trips++; Vis = 0; }
            }
            else if (St == "stalk")
            {
                Cr = Math.Min(1, Cr + d * 1.5); Ry += Wrap(Sea - Ry) * Math.Min(1, d * 2.5);
                if (T >= Dur) { St = "pounce"; T = 0; Dur = .7; Pounces++; Px = X; Pz = Z; }
            }
            else if (St == "pounce")
            {
                double f = Math.Min(1, T / .35); Lg = Math.Sin(Math.PI * Math.Min(1, T / .7));
                double ln = .3 * f; X = Px + Math.Sin(Ry) * ln; Z = Pz + Math.Cos(Ry) * ln; Cr = Math.Max(0, 1 - T * 2.5);
                if (T >= .35 && T - d < .35)
                {
                    double hx = X + Math.Sin(Ry) * .42, hz = Z + Math.Cos(Ry) * .42;
                    Ripple?.Invoke(hx, hz); Splash(hx, hz, 10);
                    if (near) Tone?.Invoke(120, .18, .012, "triangle", 70, 0);
                    if (near && !Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                }
                if (T >= Dur) { St = "look"; T = 0; Dur = 2; }
            }
            else if (St == "look") { if (T >= Dur) { St = "back"; T = 0; Fx = X; Fz = Z; } }
            else if (St == "back")
            {
                var p = At(S); double f = Math.Min(1, T / .8);
                X = Fx + (p[0] - Fx) * f; Z = Fz + (p[1] - Fz) * f; walking = true; Ry += Wrap(p[2] - Ry) * Math.Min(1, d * 4);
                if (f >= 1) { St = "walk"; T = 0; }
            }
            Y = land.StandY(X, Z); if (Deeper > 0) Y = Math.Max(Y, WaterY() - .15);
            if (St != "away" && Vis > .5 && !Shelf(X, Z, St == "walk" || St == "stalk" ? .16 : .26, -.03)) Bad++;
            if (walking) Ph += d * 6.5;
            double sk = SZ * K * Vis, cr = Math.Cos(Ry), sr = Math.Sin(Ry), bob = walking ? Math.Abs(Math.Cos(Ph)) * .012 * m : 0, sw = walking ? Math.Sin(Ph) * .45 * m : 0, c = Cr, lg = Lg;
            double shake = St == "look" && T < .8 ? Math.Sin(T * 30) * .35 * m : 0, low = -.07 * c * sk;
            BodyAt[0] = X; BodyAt[1] = Y + bob + low; BodyAt[2] = Z; BodyAt[3] = Ry; BodyAt[4] = .12 * c - .15 * lg; BodyAt[5] = sk;
            double hd = .4 * sk;
            HeadAt[0] = X + sr * hd; HeadAt[1] = Y + bob + low + (.38 - .1 * c) * sk; HeadAt[2] = Z + cr * hd; HeadAt[3] = Ry + shake + (St == "look" ? Math.Sin(T * 2) * .4 * m : 0);
            HeadAt[4] = (walking ? Math.Sin(Ph * 2) * .04 * m : 0) + .45 * c + .2 * lg; HeadAt[5] = shake * .3; HeadAt[6] = sk;
            double td = -.36 * sk;
            TailAt[0] = X + sr * td; TailAt[1] = Y + bob + low + .36 * sk; TailAt[2] = Z + cr * td; TailAt[3] = Ry + Math.Sin(t * (c != 0 ? 6 : 1.6)) * (c != 0 ? .12 : .25) * m;
            TailAt[4] = .8 - .3 * c + Math.Sin(Ph) * .06 * m; TailAt[5] = sk;
            for (int k = 0; k < 4; k++)
            {
                var h = HIPS[k]; bool front = k < 2; var g = LegAt[k];
                g[0] = X + (h[0] * cr + h[1] * sr) * sk; g[1] = Y + bob + low + .24 * sk; g[2] = Z + (-h[0] * sr + h[1] * cr) * sk; g[3] = Ry;
                g[4] = front && k == 1 ? -1.3 * lg + (k == 0 ? sw : -sw) : (k == 0 || k == 3 ? sw : -sw) + (front ? .25 * c : -.25 * c); g[5] = sk;
            }
            double wy = WaterY();
            Sp.RemoveAll(o => (o.T += d) >= .6);
            int n = 0;
            foreach (var o in Sp)
            {
                o.X += o.Vx * d; o.Z += o.Vz * d; o.Vy -= 5 * d; o.Y += o.Vy * d;
                var r = DropAt[n++]; r[0] = o.X; r[1] = Math.Max(o.Y, wy); r[2] = o.Z; r[3] = o.T * 5; r[4] = o.T * 4; r[5] = K * (1 - o.T / .6);
            }
            NDrop = n; Shown = true;
        }
    }
}
