// Dik-diks at one of the giraffes' forest edges on the warm land (step U392), the prototype's updateDkd515 (DKD, dkdSpots, dkdInit,
// dkdGo, dkdOk, dkdScare, dkdWalk): when the giraffes' sites change, home is a site the giraffe is not at (or heading to); two
// browsing points beside its bush (good ground, .3–.6 aside and .15–.4 back, .25 apart, a clear walk from the site); a thicket 1–1.8
// from the site in 16 directions (good ground, a clear walk both ways from both browsing points, 1 from the giraffe's standing
// point and .7 from every giraffe route touching home). Two dik-diks (grey-brown, pale belly, big dark eyes ringed white, long
// snout, the male with short horns) nibble low leaves 2–5 s and shuffle .05/s about their points. When the giraffe walks toward
// home or comes within 1.3 (or on Scare()) they freeze heads up .8 s, whistle and dash 1.1/s, zigzagging, to the thicket; they hide
// there (at least 3 s) until she has left home (her goal elsewhere and 1.5 away), then walk back .25/s and browse. Shown with the
// giraffes when the view is within 30 and 14; fades. The chronicle and a message on the first dash seen near.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class DikDiks
    {
        public const string CHRON = "dkd515";       // «У опушки на Тёплой земле паслись дик-дики…»
        public const string SEEN_T = "Дик-дики удирают зигзагами!";
        public const double SIZE = 1.3;             // DKD_S
        public const int N = 2;
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.dkdHold holds the giraffes too)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Phase { Browse, Alert, Dash, Hide, Walk }
        public enum Doing { Browse, Shuffle, Alert, Dash, Hide, Walk }
        public sealed class Dikdik
        {
            public int Q; public Doing St;
            public double X, Z, H, T, U, Hd, Wph, Tx, Tz, Zz;
            public List<double[]> Route = new List<double[]>();
        }

        // DKD
        public double K, Chk, T, Tt, MinGrf = 9, MaxOff;
        public int Home, Dashes, Alerts, Backs, Hides, Off;
        public bool Init, Said;
        public Phase St = Phase.Browse;
        public double[][] Sp = new double[0][];     // the two browsing points
        public double[] Hd = { 0, 0 };              // the thicket
        public string Key = "";                     // DKD.key: the giraffes' sites they were put by
        public readonly int[] Why = new int[3];     // DKD.why: tries, with browsing points, with a thicket
        public List<Dikdik> A = new List<Dikdik>();
        // drawn while Shown: for each of the NDik dik-diks the three.js matrices (16 numbers, column by column) of its body B[q], head
        // Hm[q] (the male's horns at Hm[0]) and four legs Lm[q * 4 + k]
        public bool Shown;
        public int NDik;
        public readonly double[][] B = new double[N][], Hm = new double[N][], Lm = new double[N * 4][];
        static readonly double[][] LEGS = { new[] { .07, .035, 0 }, new[] { .07, -.035, Math.PI }, new[] { -.07, .035, Math.PI }, new[] { -.07, -.035, 0 } };
        readonly double[] w = new double[16], m = new double[16], x4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Giraffes grf;

        public DikDiks(LandShape land, Lands lands, Giraffes grf, int seed = 515)
        {
            this.land = land; this.lands = lands; this.grf = grf;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { B[k] = new double[16]; Hm[k] = new double[16]; }
            for (int k = 0; k < Lm.Length; k++) Lm[k] = new double[16];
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
        void TurnZ(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, c, s, 0, -s, c, 0, 0, 0, 1, 0, 0, 0); Mul(m, x4); }
        void Scale(double x, double y, double z) { Set(x4, x, 0, 0, 0, y, 0, 0, 0, z, 0, 0, 0); Mul(m, x4); }

        static double Wrap(double a) => Math.Atan2(Math.Sin(a), Math.Cos(a));

        // toFixed(2) as the prototype writes it: the giraffes' sites keep two decimals, rounded half away from zero on the
        // double's exact value, which is what C#'s "F2" does
        static string Fix2(double v) => v.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);

        string KeyNow()
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < grf.S.Count; i++) { if (i > 0) sb.Append('|'); sb.Append(Fix2(grf.S[i][0])).Append(',').Append(Fix2(grf.S[i][1])); }
            return sb.ToString();
        }

        // dkdSpots(S): two browsing points beside site S, or null
        double[][] Spots(double[] S)
        {
            double fx = Math.Cos(S[2]), fz = Math.Sin(S[2]);
            var o = new List<double[]>();
            foreach (var lb in new[] { new[] { .4, .15 }, new[] { -.4, .15 }, new[] { .6, .25 }, new[] { -.6, .25 }, new[] { .3, .35 }, new[] { -.3, .35 }, new[] { .5, .4 }, new[] { -.5, .4 } })
            {
                double lat = lb[0], back = lb[1], x = S[0] - fz * lat - fx * back, z = S[1] + fx * lat - fz * back;
                if (!grf.Good(x, z) || !grf.Path(S[0], S[1], x, z)) continue;
                bool close = false;
                foreach (var p in o) if (TerraMath.JsHypot(p[0] - x, p[1] - z) < .25) { close = true; break; }
                if (close) continue;
                o.Add(new[] { x, z });
                if (o.Count == 2) break;
            }
            return o.Count == 2 ? o.ToArray() : null;
        }

        // dkdInit's segD: (px, pz) to the segment a–b
        static double SegD(double px, double pz, double[] a, double[] b)
        {
            double vx = b[0] - a[0], vz = b[1] - a[1], L2 = vx * vx + vz * vz; if (L2 == 0) L2 = 1;
            double u = Math.Max(0, Math.Min(1, ((px - a[0]) * vx + (pz - a[1]) * vz) / L2));
            return TerraMath.JsHypot(px - a[0] - vx * u, pz - a[1] - vz * u);
        }

        // dkdInit(): false when the giraffes have fewer than two sites («Мало опушек для дик-диков») or no thicket
        // («Нет укрытия для дик-диков»)
        public bool Start()
        {
            Key = KeyNow(); Init = false; A = new List<Dikdik>();
            int n = grf.S.Count;
            if (n < 2) return false;
            Array.Clear(Why, 0, Why.Length);
            int[] order = n == 3 ? new[] { (grf.Cur + 2) % 3, (grf.Cur + 1) % 3 } : new[] { grf.Cur == 0 ? 1 : 0 };
            foreach (int h in order)
            {
                Why[0]++;
                var S = grf.S[h]; var sp = Spots(S);
                if (sp == null) continue;
                Why[1]++;
                var segs = new List<double[][]>();
                for (int i = 0; i < n; i++)
                {
                    if (i >= grf.R.Count || grf.R[i] == null) continue;
                    if (i != h && (i + 1) % n != h) continue;
                    var pts = new List<double[]> { new[] { grf.S[i][0], grf.S[i][1] } };
                    foreach (var p in grf.R[i]) pts.Add(new[] { p[0], p[1] });
                    for (int k = 1; k < pts.Count; k++) segs.Add(new[] { pts[k - 1], pts[k] });
                }
                double[] hd = null;
                foreach (double r in new[] { 1.3, 1.6, 1, 1.8 })
                {
                    for (int q = 0; q < 16 && hd == null; q++)
                    {
                        double a = S[2] + Math.PI + q * .3927 * (q % 2 != 0 ? 1 : -1) * .5, x = S[0] + Math.Cos(a) * r, z = S[1] + Math.Sin(a) * r;
                        if (!grf.Good(x, z) || TerraMath.JsHypot(x - S[0], z - S[1]) < 1) continue;
                        bool onRoute = false;
                        foreach (var g in segs) if (SegD(x, z, g[0], g[1]) < .7) { onRoute = true; break; }
                        if (onRoute) continue;
                        bool clear = true;
                        foreach (var p in sp) if (!(grf.Path(p[0], p[1], x, z) && grf.Path(x, z, p[0], p[1]))) { clear = false; break; }
                        if (!clear) continue;
                        hd = new[] { x, z };
                    }
                    if (hd != null) break;
                }
                if (hd == null) continue;
                Why[2]++; Home = h; Sp = sp; Hd = hd;
                break;
            }
            if (Why[2] == 0) return false;
            var Sh = grf.S[Home];
            for (int q = 0; q < N; q++)
            {
                var p = Sp[q];
                A.Add(new Dikdik { Q = q, X = p[0], Z = p[1], H = Sh[2] + (q == 1 ? .3 : -.3), St = Doing.Browse, T = 1 + q, U = 0, Hd = -.9, Wph = q * 1.7, Tx = p[0], Tz = p[1], Zz = 0 });
            }
            St = Phase.Browse; Init = true;
            return true;
        }

        // dkdGo(dash): off to the thicket, or back to the browsing points
        void Go(bool dash)
        {
            St = dash ? Phase.Dash : Phase.Walk;
            if (dash) Dashes++; else Backs++;
            foreach (var o in A)
            {
                o.St = dash ? Doing.Dash : Doing.Walk; o.Zz = 0;
                o.Route = new List<double[]> { dash ? new[] { Hd[0] + (o.Q == 1 ? .12 : -.12), Hd[1] + (o.Q == 1 ? .08 : -.08) } : (double[])Sp[o.Q].Clone() };
            }
        }

        // dkdOk()
        public bool Ok()
        {
            if (!Init || !grf.Init || !lands.LandOpen(7) || !(CamDist() < 30)) return false;
            var o = A[0];
            return TerraMath.JsHypot(o.X - CamX(), o.Z - CamZ()) < 14;
        }

        // dkdScare() (G.dkdScare): false with no dik-diks («Нет дик-диков») or already running («Дик-дики уже бегут»)
        public bool Scare()
        {
            if (!Init || St != Phase.Browse) return false;
            St = Phase.Alert; T = .8; Alerts++;
            foreach (var o in A) o.St = Doing.Alert;
            if (CamDist() < 24 && TerraMath.JsHypot(A[0].X - CamX(), A[0].Z - CamZ()) < 10) { Tone?.Invoke(2100, .06, .02, "sine", -300, 0); Tone?.Invoke(2100, .06, .02, "sine", -300, .14); }
            return true;
        }

        // dkdWalk(A, tx, tz, sp, d): true when there
        static bool Walk(Dikdik o, double tx, double tz, double sp, double d)
        {
            double dx = tx - o.X, dz = tz - o.Z, Ln = TerraMath.JsHypot(dx, dz);
            if (Ln < .03) return true;
            double dh = Wrap(Math.Atan2(dz, dx) - o.H);
            o.H += dh * Math.Min(1, d * 9);
            double v = Math.Min(Ln, sp * d); o.X += dx / Ln * v; o.Z += dz / Ln * v; o.Wph += v * (sp > .5 ? 34 : 50);
            return false;
        }

        void Hide() { Shown = false; NDik = 0; }

        // updateDkd515(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7) || !grf.Init) { if (Init) { Init = false; K = 0; Key = ""; } Hide(); return; }
            if (St == Phase.Browse && (Init ? Key != KeyNow() : (Chk -= d) <= 0)) { Chk = 8; Start(); }
            if (!Init) { Hide(); return; }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0)) { Hide(); return; }
            double kk = K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(A[0].X - CamX(), A[0].Z - CamZ()) < 10;
            var G = grf.A;
            if (!Hold)
            {
                Tt += d;
                if (St == Phase.Browse)
                {
                    bool close = grf.St == Giraffes.Doing.Walk && grf.Cur == Home;
                    if (!close) foreach (var o in A) if (TerraMath.JsHypot(o.X - G.X, o.Z - G.Z) < 1.3) { close = true; break; }
                    if (close) Scare();
                }
                if (St == Phase.Alert && (T -= d) <= 0)
                {
                    Go(true);
                    if (!Said && near && kk > .5)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                    }
                }
                if (St == Phase.Dash && A.TrueForAll(o => o.St == Doing.Hide)) { St = Phase.Hide; T = 3; Hides++; }
                if (St == Phase.Hide)
                {
                    T -= d; var Sh = grf.S[Home];
                    if (T <= 0 && grf.Cur != Home && TerraMath.JsHypot(G.X - Sh[0], G.Z - Sh[1]) > 1.5) Go(false);
                }
                if (St == Phase.Walk && A.TrueForAll(o => o.St == Doing.Browse)) St = Phase.Browse;
                foreach (var o in A)
                {
                    double hd = -.9;
                    if (o.St == Doing.Browse)
                    {
                        hd = -.95 + .12 * Math.Sin(Tt * 6 + o.Q);
                        if ((o.T -= d) <= 0)
                        {
                            o.St = Doing.Shuffle; var p = Sp[o.Q];
                            o.Tx = p[0] + (Rand() - .5) * .16; o.Tz = p[1] + (Rand() - .5) * .16;
                            if (!grf.Good(o.Tx, o.Tz)) { o.Tx = p[0]; o.Tz = p[1]; }
                        }
                    }
                    else if (o.St == Doing.Shuffle) { hd = -.4; if (Walk(o, o.Tx, o.Tz, .05, d)) { o.St = Doing.Browse; o.T = 2 + Rand() * 3; } }
                    else if (o.St == Doing.Alert) { hd = .25; o.H += Wrap(Math.Atan2(G.Z - o.Z, G.X - o.X) - o.H) * Math.Min(1, d * 4); }
                    else if (o.St == Doing.Hide) { hd = .05 + .15 * Math.Sin(Tt * 2 + o.Q); o.H += Wrap(Math.Atan2(G.Z - o.Z, G.X - o.X) - o.H) * Math.Min(1, d * 2); }
                    else if (o.St == Doing.Dash || o.St == Doing.Walk)
                    {
                        bool dash = o.St == Doing.Dash; hd = dash ? .1 : -.2; o.Zz += d;
                        var tp = o.Route[0]; double tx = tp[0], tz = tp[1], Ln = TerraMath.JsHypot(tx - o.X, tz - o.Z); if (Ln == 0) Ln = 1;
                        double wz = dash && (o.Route.Count > 1 || Ln > .4) ? .1 * Math.Sin(o.Zz * 9 + o.Q * 1.5) : 0;
                        double nx = -(tz - o.Z) / Ln * wz, nz = (tx - o.X) / Ln * wz;
                        if (Walk(o, tx + nx, tz + nz, dash ? 1.1 : .25, d) || TerraMath.JsHypot(tx - o.X, tz - o.Z) < .06)
                        {
                            o.Route.RemoveAt(0);
                            if (o.Route.Count == 0)
                            {
                                if (dash) o.St = Doing.Hide;
                                else { o.St = Doing.Browse; o.T = 1 + Rand() * 2; o.H = grf.S[Home][2] + (o.Q == 1 ? .3 : -.3); }
                            }
                        }
                    }
                    o.Hd += (hd - o.Hd) * Math.Min(1, d * 6);
                    MinGrf = Math.Min(MinGrf, TerraMath.JsHypot(o.X - G.X, o.Z - G.Z));
                    if (o.St == Doing.Browse || o.St == Doing.Shuffle)
                    {
                        var p = Sp[o.Q]; MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(o.X - p[0], o.Z - p[1]));
                        if (!grf.Good(o.X, o.Z)) Off++;
                    }
                }
            }
            Shown = true;
            int n = 0, nl = 0; double s = SIZE * kk;
            foreach (var o in A)
            {
                bool run = o.St == Doing.Dash;
                double sw = run ? .7 * Math.Sin(o.Wph) : o.St == Doing.Shuffle || o.St == Doing.Walk ? .3 * Math.Sin(o.Wph) : 0;
                double gy = land.Underfoot(o.X, o.Z) + (run ? .03 * Math.Abs(Math.Sin(o.Wph * .5)) : 0);
                // compose(position, the quaternion about y by -h, (s, s, s))
                double yy = Math.Sin(-o.H / 2), wq = Math.Cos(-o.H / 2), y2 = yy + yy, yy2 = yy * y2, wy = wq * y2;
                Set(w, (1 - yy2) * s, 0, -wy * s, 0, s, 0, wy * s, 0, (1 - yy2) * s, o.X, gy, o.Z);
                Array.Copy(w, B[n], 16);
                Array.Copy(w, m, 16); Move(.12, .24, 0); TurnZ(o.Hd); Array.Copy(m, Hm[n], 16);
                foreach (var g in LEGS)
                {
                    Array.Copy(w, m, 16); Move(g[0], .15, g[1]); TurnZ(sw * Math.Cos(g[2])); Scale(1, .15, 1); Array.Copy(m, Lm[nl++], 16);
                }
                n++;
            }
            NDik = n;
        }
    }
}
