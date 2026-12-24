// Coatis on the Far land meadow (step U279), the prototype's updateNsh400 (NSH, nshOkCell, nshClear, nshSeg, nshSite, nshRouteOk,
// nshAt, nshCome): while the Far land is open, before late evening (eve < .9), without rain over .3 and the camera under 34, the
// route's middle within 14 of the view; they fade in and out. The route (looked for every 3 s while they are away, when there is none
// or the view is 14 away, and it has faded): four points within 9 of the view, legs 2–3.5 long (the first 3.2–4.2) turning at most
// .8, every sample and .25 to each side the Far land's free meadow .12 above the sea, no steps over .1 per .2, clear of the other
// animals' places. While they are away the route is checked again every 3 s and found anew if something now blocks it. They stay
// away 30–50 s (2–4 s at first), then five walk the route in single file (the leader .5 a second, the others .54 apart with a little
// weave, each fading in and out at the ends), stop to forage at the second and third points (5–7 s: each steps aside .15–.55 and
// noses in the ground, dirt flies), chirp now and then, and walk on and away. Ringed tails held up. The chronicle and a message on
// the first forage near the view. Looks and sound only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Coatis
    {
        public const string CHRON = "nsh400";       // «По лугу Дальней земли гуськом прошли носухи, задрав полосатые хвосты, и порылись носами в земле»
        public const string SEEN_T = "Носухи роются в земле";
        public const int N = 5, BITS = 14;
        public const double GAP = .54;
        static readonly double[] SIZES = { 1, .93, .86, .8, .74 };
        static readonly double[][] HIPS = { new[] { -.09, .17 }, new[] { .09, .17 }, new[] { -.09, -.17 }, new[] { .09, -.17 } };
        public static readonly string[] STATES = { "away", "walk", "forage" };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        // nshClear's other animals: SYC.C, IBS.patch, KPC.anv, ATR.C, ARM.C ([x, z] or null), TPR.E and TPR.F (both or null); whether
        // one of ATR.m (the anteater's mounds) is nearer than r to x, z
        public Func<double[]> SycAt = () => null, IbisPatchAt = () => null, AnvilAt = () => null, AnteaterAt = () => null, ArmadillosAt = () => null;
        public Func<double, double, double, bool> MoundNear = (x, z, r) => false;
        public Func<double[][]> TapirsAt = () => null;
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Coati { public double S, X, Z, Y, Ry, Ph, Ox, Oz, Gx, Gz, Dig, Vis, Bit; }
        public sealed class Bit { public double X, Y, Z, Vx, Vy, Vz, T; }

        // NSH
        public double K, Chk, T, Dur = 3, S, L, MinSep = 9, Chirp = 2;
        public double[][] R;                        // the route's four points [x, z], or null
        public double[] Cum;                        // the length along the route to each point
        public int Sites, Next = 1, Forages, Digs, Trips, Bad, Moved;
        public string Why = "", St = "away";
        public bool Said;
        public readonly List<Coati> A = new List<Coati>();
        public readonly List<Bit> Bits = new List<Bit>();
        // drawn while Shown (YXZ, each [x, y, z, turn about y, then about x, size]): each coati's body at BodyAt [.., nose down], its head
        // at HeadAt [.., nod], its tail at TailAt [x, y, z, turn, raised about x, swish about z, size] and its legs at LegAt[4n..4n + 3]
        // [.., swing]; NBit dirt bits at BitAt [.., turn, tumble about x, size]
        public bool Shown; public int NBit;
        public readonly double[][] BodyAt = new double[N][], HeadAt = new double[N][], TailAt = new double[N][], LegAt = new double[4 * N][], BitAt = new double[BITS][];
        readonly LandShape land; readonly Lands lands; readonly Bustards drf;

        public Coatis(LandShape land, Lands lands, Bustards drf, int seed = 400)
        {
            this.land = land; this.lands = lands; this.drf = drf;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { BodyAt[k] = new double[6]; HeadAt[k] = new double[6]; TailAt[k] = new double[7]; }
            for (int k = 0; k < 4 * N; k++) LegAt[k] = new double[6];
            for (int k = 0; k < BITS; k++) BitAt[k] = new double[6];
            Herd();
        }

        // the five coatis as the prototype makes them at load, each with a random step phase
        public void Herd()
        {
            A.Clear();
            foreach (double s in SIZES) A.Add(new Coati { S = s, Ph = Rand() * 6 });
        }

        public bool Ok() => lands.LandOpen(5) && Eve() < .9 && !(WetK() > .3) && CamDist() < 34;   // nshOk

        // nshOkCell(x, z): the Far land's free meadow, .12 above the sea
        public bool OkCell(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return land.Inb(i, j) && drf.Meadow(land.Idx(i, j)) && land.Underfoot(x, z) > WaterY() + .12;
        }

        static bool Near(double[] p, double x, double z, double r) => p != null && TerraMath.JsHypot(x - p[0], z - p[1]) < r;

        // nshClear(x, z): away from the other animals' places
        public bool Clear(double x, double z)
        {
            if (Near(SycAt?.Invoke(), x, z, 2.5)) return false;
            if (Near(IbisPatchAt?.Invoke(), x, z, 3)) return false;
            if (Near(AnvilAt?.Invoke(), x, z, 1.6)) return false;
            if (Near(AnteaterAt?.Invoke(), x, z, 4.2)) return false;
            if (MoundNear != null && MoundNear(x, z, 2.6)) return false;
            if (Near(ArmadillosAt?.Invoke(), x, z, 2)) return false;
            var tp = TapirsAt?.Invoke();
            if (tp != null && (Near(tp[0], x, z, 2.2) || Near(tp[1], x, z, 2.2))) return false;
            return true;
        }

        // nshSeg(x0, z0, x1, z1)
        bool Seg(double x0, double z0, double x1, double z1)
        {
            double ln = TerraMath.JsHypot(x1 - x0, z1 - z0), tx = -(z1 - z0) / ln, tz = (x1 - x0) / ln, py = land.Underfoot(x0, z0);
            int n = (int)Math.Ceiling(ln / .2);
            for (int k = 0; k <= n; k++)
            {
                double f = (double)k / n, x = x0 + (x1 - x0) * f, z = z0 + (z1 - z0) * f;
                foreach (double o in new[] { 0, -.25, .25 }) if (!OkCell(x + tx * o, z + tz * o)) return false;
                if (k % 2 == 0 && !Clear(x, z)) return false;
                double y = land.Underfoot(x, z);
                if (Math.Abs(y - py) > .1) return false;
                py = y;
            }
            return true;
        }

        static double JsRound(double v) => Math.Floor(v + .5);   // Math.round

        // nshSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            List<double[]> best = null; double bs = -1e9;
            for (int tries = 0; tries < 160; tries++)
            {
                double ax = ci + .5 + JsRound((Rand() * 2 - 1) * 9), az = cj + .5 + JsRound((Rand() * 2 - 1) * 9);
                if (!OkCell(ax, az) || !Clear(ax, az)) continue;
                double a0 = Rand() * 6.283; var rt = new List<double[]> { new[] { ax, az } }; bool ok = true;
                for (int k = 0; k < 3 && ok; k++)
                {
                    ok = false;
                    for (int u = 0; u < 8; u++)
                    {
                        double a = a0 + (Rand() - .5) * 1.6, l = k == 0 ? 3.2 + Rand() : 2 + Rand() * 1.5;
                        var p = rt[rt.Count - 1]; double x = p[0] + Math.Sin(a) * l, z = p[1] + Math.Cos(a) * l;
                        if (OkCell(x, z) && Seg(p[0], p[1], x, z)) { rt.Add(new[] { x, z }); a0 = a; ok = true; break; }
                    }
                }
                if (!ok) continue;
                double mx = (rt[1][0] + rt[2][0]) / 2, mz = (rt[1][1] + rt[2][1]) / 2;
                bool onScr = false;
                if (Project != null) { var v = Project(mx, land.Underfoot(mx, mz), mz); onScr = v[2] < 1 && Math.Abs(v[0]) < .75 && Math.Abs(v[1]) < .7; }
                double sc = -TerraMath.JsHypot(mx - CamX(), mz - CamZ()) * .4 + (onScr ? 4 : 0) + Rand() * .3;
                if (sc > bs) { bs = sc; best = rt; }
            }
            if (best == null) { Why = "noroute"; return false; }
            R = best.ToArray(); Cum = new double[R.Length];
            for (int k = 1; k < R.Length; k++) Cum[k] = Cum[k - 1] + TerraMath.JsHypot(R[k][0] - R[k - 1][0], R[k][1] - R[k - 1][1]);
            L = Cum[3]; K = 0; Sites++; St = "away"; T = 0; Dur = 2 + Rand() * 2; Bits.Clear();
            return true;
        }

        // nshRouteOk()
        bool RouteOk()
        {
            for (int k = 1; k < 4; k++) if (!Seg(R[k - 1][0], R[k - 1][1], R[k][0], R[k][1])) return false;
            return true;
        }

        // nshAt(s): the point s along the route [x, z, heading]
        public double[] At(double s)
        {
            s = Math.Max(0, Math.Min(L, s));
            int k = 1;
            while (k < 3 && Cum[k] < s) k++;
            double f = (s - Cum[k - 1]) / Math.Max(1e-6, Cum[k] - Cum[k - 1]); var a = R[k - 1]; var b = R[k];
            return new[] { a[0] + (b[0] - a[0]) * f, a[1] + (b[1] - a[1]) * f, Math.Atan2(b[0] - a[0], b[1] - a[1]) };
        }

        // nshCome(): they set off along the route
        public bool Come()
        {
            if (R == null || St != "away") return false;
            St = "walk"; T = 0; S = 0; Next = 1;
            foreach (var q in A) { q.Ox = q.Oz = q.Gx = q.Gz = 0; q.Dig = 0; q.Vis = 0; var p = At(0); q.X = p[0]; q.Z = p[1]; q.Ry = p[2]; }
            return true;
        }

        double MidDist() => TerraMath.JsHypot(CamX() - (R[1][0] + R[2][0]) / 2, CamZ() - (R[1][1] + R[2][1]) / 2);

        // updateNsh400(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok() && St == "away")
                {
                    bool far = R == null || MidDist() > 14;
                    if (far && K < .01) Site();
                    else if (R != null && !RouteOk()) { Moved++; if (!Site()) R = null; }
                }
            }
            bool show = Ok() && R != null && MidDist() < 14;
            K = R == null ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0)) { Shown = false; NBit = 0; return; }
            double m = ReducedMotion ? 0 : 1;
            bool near = CamDist() < 30 && TerraMath.JsHypot(CamX() - R[1][0], CamZ() - R[1][1]) < 12;
            T += d;
            if (St == "away") { if (T >= Dur) Come(); }
            else if (St == "walk")
            {
                S += .5 * d;
                if (Next <= 2 && S >= Cum[Next])
                {
                    S = Cum[Next]; Next++; St = "forage"; T = 0; Dur = 5 + Rand() * 2; Forages++;
                    var tg = new List<double[]>();
                    for (int i = 0; i < A.Count; i++)
                    {
                        var q = A[i]; q.Gx = q.Gz = 0; var p = At(S - i * GAP);
                        double bs = -1, bx = 0, bz = 0;
                        for (int u = 0; u < 16; u++)
                        {
                            double a = p[2] + ((i + u) % 2 != 0 ? 1 : -1) * (1.57 + (Rand() - .5) * 1.1), l = .15 + Rand() * .4, x = p[0] + Math.Sin(a) * l, z = p[1] + Math.Cos(a) * l;
                            if (!OkCell(x, z)) continue;
                            double sep = .6;
                            foreach (var o in tg) sep = Math.Min(sep, TerraMath.JsHypot(x - o[0], z - o[1]));
                            if (sep > bs) { bs = sep; bx = Math.Sin(a) * l; bz = Math.Cos(a) * l; }
                            if (sep >= .42) break;
                        }
                        q.Gx = bx; q.Gz = bz; tg.Add(new[] { p[0] + bx, p[1] + bz }); q.Bit = .3 + Rand() * .5;
                    }
                    if (near && !Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                }
                else if (S >= L + 4 * GAP + .4) { St = "away"; T = 0; Dur = 30 + Rand() * 20; Trips++; }
            }
            else if (St == "forage") { if (T >= Dur) { St = "walk"; foreach (var q in A) { q.Gx = q.Gz = 0; } } }
            if (near && St != "away" && (Chirp -= d) <= 0)
            {
                Chirp = 1.5 + Rand() * 2.5;
                double f = 1700 + Rand() * 400;   // drawn whether or not a sound plays
                Tone?.Invoke(f, .05, .005, "square", 2100, 0);
            }
            var vis = new List<Coati>();
            for (int i = 0; i < A.Count; i++)
            {
                var q = A[i];
                double si = S - i * GAP; var p = At(si); double w = Math.Sin(t * 1.3 + i * 1.7) * .08 * (St == "walk" ? 1 : 0), px = -Math.Cos(p[2]), pz = Math.Sin(p[2]);
                q.Vis = St == "away" ? 0 : Math.Max(0, Math.Min(1, Math.Min(si / .3, (L - si) / .3)));
                double e = Math.Min(1, d * 2.2);
                q.Ox += (q.Gx - q.Ox) * e; q.Oz += (q.Gz - q.Oz) * e;
                double nx = p[0] + px * w + q.Ox, nz = p[1] + pz * w + q.Oz, mv = TerraMath.JsHypot(nx - q.X, nz - q.Z);
                if (mv > 1e-4)
                {
                    double ta = Math.Atan2(nx - q.X, nz - q.Z), da = ta - q.Ry;
                    da = Math.Atan2(Math.Sin(da), Math.Cos(da)); q.Ry += da * Math.Min(1, d * 8);
                }
                q.X = nx; q.Z = nz; q.Y = land.Underfoot(q.X, q.Z);
                if (mv > .004 * Math.Max(d / .016, .1)) q.Ph += d * 11;
                bool digging = St == "forage" && TerraMath.JsHypot(q.Gx - q.Ox, q.Gz - q.Oz) < .06 && (q.Gx != 0 || q.Gz != 0);
                q.Dig += ((digging ? 1 : 0) - q.Dig) * Math.Min(1, d * 4);
                if (digging && (q.Bit -= d) <= 0)
                {
                    q.Bit = .5 + Rand() * .4; Digs++;
                    double sz = q.S * .64;
                    for (int b = 0; b < 2; b++)
                        Bits.Add(new Bit { X = q.X + Math.Sin(q.Ry) * .44 * sz, Y = q.Y + .02, Z = q.Z + Math.Cos(q.Ry) * .44 * sz, Vx = (Rand() - .5) * .5, Vy = .7 + Rand() * .5, Vz = (Rand() - .5) * .5 });
                }
                if (q.Vis > .5) { vis.Add(q); if (!OkCell(q.X, q.Z)) Bad++; }
            }
            for (int i = 0; i < vis.Count; i++)
                for (int j = i + 1; j < vis.Count; j++) MinSep = Math.Min(MinSep, TerraMath.JsHypot(vis[i].X - vis[j].X, vis[i].Z - vis[j].Z));
            if (Bits.Count > BITS) Bits.RemoveRange(0, Bits.Count - BITS);
            for (int i = 0; i < A.Count; i++)
            {
                var q = A[i];
                double sz = q.S * .64, sk = sz * K * q.Vis, cr = Math.Cos(q.Ry), sr = Math.Sin(q.Ry);
                bool w = St != "away" && q.Vis > 0 && q.Dig == 0;
                double bob = w ? Math.Abs(Math.Cos(q.Ph)) * .015 * sz * m : 0, sw = w ? Math.Sin(q.Ph) * .5 * m : 0, bp = q.Dig * .22;
                var o = BodyAt[i]; o[0] = q.X; o[1] = q.Y + bob; o[2] = q.Z; o[3] = q.Ry; o[4] = bp; o[5] = sk;
                double hy = q.Y + bob + (.3 - Math.Sin(bp) * .27) * sk, hd = .27 * sk * Math.Cos(bp);
                var h = HeadAt[i]; h[0] = q.X + sr * hd; h[1] = hy; h[2] = q.Z + cr * hd; h[3] = q.Ry; h[4] = q.Dig * (.85 + Math.Sin(t * 13 + i) * .18 * m) + (1 - q.Dig) * Math.Sin(t * 2 + i) * .08 * m; h[5] = sk;
                double td = -.3 * sk;
                var tl = TailAt[i]; tl[0] = q.X + sr * td; tl[1] = q.Y + bob + (.29 + Math.Sin(bp) * .3) * sk; tl[2] = q.Z + cr * td; tl[3] = q.Ry; tl[4] = -.42 - q.Dig * .3 + Math.Sin(q.Ph) * .05 * m; tl[5] = Math.Sin(t * 2.6 + i * 1.3) * .14 * m; tl[6] = sk;
                for (int k = 0; k < 4; k++)
                {
                    var hp = HIPS[k]; var g = LegAt[i * 4 + k];
                    g[0] = q.X + (hp[0] * cr + hp[1] * sr) * sk; g[1] = q.Y + bob + .17 * sk; g[2] = q.Z + (-hp[0] * sr + hp[1] * cr) * sk; g[3] = q.Ry; g[4] = k == 0 || k == 3 ? sw : -sw; g[5] = sk;
                }
            }
            Bits.RemoveAll(o => (o.T += d) >= .5);
            int n2 = 0;
            foreach (var o in Bits)
            {
                o.X += o.Vx * d; o.Z += o.Vz * d; o.Vy -= 4 * d; o.Y += o.Vy * d;
                var r = BitAt[n2++]; r[0] = o.X; r[1] = Math.Max(o.Y, land.Underfoot(o.X, o.Z)); r[2] = o.Z; r[3] = o.T * 6; r[4] = o.T * 5; r[5] = K * (1 - o.T / .5);
            }
            NBit = n2; Shown = true;
        }
    }
}
