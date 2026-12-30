// Leafcutter ants on the Far land (step U282), the prototype's updateLct403 (LCT, lctAt, lctClear, lctSite): while the Far land is
// open, before late evening (eve < .9), without rain over .3 and the camera under 34, the trail's middle within 13 of the view and
// its bush still there; they fade in and out. The trail (looked for every 3 s when there is none or the view is 13 away, or its bush
// is gone, and it has faded): a Far land bush within 9 of the view; a nest 2.2–3.2 from it on free Far land at the bush's height, .9
// clear of objects; a curved trail between them (bent .3–.7 sideways) whose every sample, and .07 to each side for the two lanes, is
// free Far land at that height (the bush's own cell allowed), clear of the anteater and its mounds, the capuchins' anvil, the
// armadillos, the coatis' route and the tapirs. A sandy nest mound, a cleared strip along the trail, 30 ants: loaded ones carry a
// leaf piece held up like a sail to the nest, drop it and run back; empty ones reach the bush, cut for .6–1.4 s and take a new
// piece. The chronicle and a message near, once a piece is delivered. Looks only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class LeafcutterAnts
    {
        public const string CHRON = "lct403";       // «На Дальней земле муравьи-листорезы несут к гнезду кусочки листьев»
        public const string SEEN_T = "Муравьи-листорезы несут листья";
        public const int ANTS = 30, STRIP = 24;
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        // lctClear's other animals: ATR.C, KPC.anv, ARM.C ([x, z] or null), NSH.R (the coatis' route points, or null), TPR.E and TPR.F
        // (both or null); whether one of ATR.m (the anteater's mounds) is nearer than r to x, z
        public Func<double[]> AnteaterAt = () => null, AnvilAt = () => null, ArmadillosAt = () => null;
        public Func<double, double, double, bool> MoundNear = (x, z, r) => false;
        public Func<double[][]> CoatisAt = () => null, TapirsAt = () => null;
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Ant { public double U, Dir, Lat, V, Wait, Ph; public bool Load; }

        // LCT
        public double K, Chk, L = 1;
        public double[] B, N, Q, Nm, C;             // the trail's start by the bush, its end by the nest, its bend; the nest; the middle
        public int Bc = -1;                         // the bush's cell
        public int Sites, Cut, Delivered, Bad, Turns;
        public string Why = "";
        public bool Said;
        public readonly List<Ant> A = new List<Ant>();
        // drawn while Shown: the nest at NestAt [x, y, z, turn about y, 0, size]; the strip's 24 pieces at StripAt [x, y, z, turn,
        // width, length]; the ants at AntAt [x, y, z, turn, 0, size]; NLeaf leaf pieces at LeafAt [x, y, z, turn, then about x, then
        // about z, size] (YXZ)
        public bool Shown; public int NLeaf;
        public readonly double[] NestAt = new double[6];
        public readonly double[][] StripAt = new double[STRIP][], AntAt = new double[ANTS][], LeafAt = new double[ANTS][];
        readonly LandShape land; readonly Lands lands; readonly Bustards drf;

        public LeafcutterAnts(LandShape land, Lands lands, Bustards drf, int seed = 403)
        {
            this.land = land; this.lands = lands; this.drf = drf;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < STRIP; k++) StripAt[k] = new double[6];
            for (int k = 0; k < ANTS; k++) { AntAt[k] = new double[6]; LeafAt[k] = new double[7]; }
        }

        public bool Ok() => lands.LandOpen(5) && Eve() < .9 && !(WetK() > .3) && CamDist() < 34;   // lctOk

        bool Bush(int c) => land.Obj[c] == Flora.T_BUSH || land.Obj[c] == Flora.T_BUSH_EMPTY;

        // lctAt(u, B, Q, N): the point u along the trail [x, z, heading]
        public static double[] At(double u, double[] b, double[] q, double[] n)
        {
            double v = 1 - u;
            return new[] { v * v * b[0] + 2 * v * u * q[0] + u * u * n[0], v * v * b[1] + 2 * v * u * q[1] + u * u * n[1],
                Math.Atan2(2 * v * (q[0] - b[0]) + 2 * u * (n[0] - q[0]), 2 * v * (q[1] - b[1]) + 2 * u * (n[1] - q[1])) };
        }
        public double[] At(double u) => At(u, B, Q, N);

        static bool Near(double[] p, double x, double z, double r) => p != null && TerraMath.JsHypot(x - p[0], z - p[1]) < r;

        // lctClear(x, z)
        bool Clear(double x, double z)
        {
            if (Near(AnteaterAt?.Invoke(), x, z, 3)) return false;
            if (MoundNear != null && MoundNear(x, z, 1.8)) return false;
            if (Near(AnvilAt?.Invoke(), x, z, 1.5)) return false;
            if (Near(ArmadillosAt?.Invoke(), x, z, 2)) return false;
            var rt = CoatisAt?.Invoke();
            if (rt != null)
                for (int k = 1; k < 4; k++)
                {
                    var a = rt[k - 1]; var b = rt[k]; double dx = b[0] - a[0], dz = b[1] - a[1], l2 = dx * dx + dz * dz, f = Math.Max(0, Math.Min(1, ((x - a[0]) * dx + (z - a[1]) * dz) / l2));
                    if (TerraMath.JsHypot(x - a[0] - dx * f, z - a[1] - dz * f) < 1.2) return false;
                }
            var tp = TapirsAt?.Invoke();
            if (tp != null && (Near(tp[0], x, z, 2) || Near(tp[1], x, z, 2))) return false;
            return true;
        }

        // atrFree(x, z, r): no object or rock cell with its middle within r
        bool Free(double x, double z, double r)
        {
            for (int j = (int)Math.Floor(z - 1.5); j <= (int)Math.Floor(z + 1.5); j++)
                for (int i = (int)Math.Floor(x - 1.5); i <= (int)Math.Floor(x + 1.5); i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if ((land.Obj[c] != 0 || land.Rock[c] != 0) && TerraMath.JsHypot(i + .5 - x, j + .5 - z) < r) return false;
                }
            return true;
        }

        // lctSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            double[] bB = null, bN = null, bT = null, bQ = null; int bBc = -1; double bs = -1e9;
            for (int j = cj - 9; j <= cj + 9; j++)
                for (int i = ci - 9; i <= ci + 9; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int bc = land.Idx(i, j);
                    if (land.Region[bc] != 5 || !Bush(bc) || lands.Hidden(bc)) continue;
                    int h0 = land.Heights[bc];
                    for (int u = 0; u < 10; u++)
                    {
                        double a = TerraMath.Hash(i + u * 7, j + 403) * 6.283 + u * .63, r = 2.2 + TerraMath.Hash(i + u, j * 3 + u) * 1, nx = i + .5 + Math.Sin(a) * r, nz = j + .5 + Math.Cos(a) * r;
                        int ni = (int)Math.Floor(nx), nj = (int)Math.Floor(nz);
                        if (!land.Inb(ni, nj)) continue;
                        int nc = land.Idx(ni, nj);
                        if (!drf.Meadow(nc) || land.Heights[nc] != h0 || !Free(nx, nz, .9) || !Clear(nx, nz)) continue;
                        var b = new[] { i + .5 + Math.Sin(a) * .36, j + .5 + Math.Cos(a) * .36 }; var n = new[] { nx - Math.Sin(a) * .3, nz - Math.Cos(a) * .3 };
                        double sd = (TerraMath.Hash(i * 5 + u, j) < .5 ? -1 : 1) * (.3 + TerraMath.Hash(i + u * 3, j + 9) * .4);
                        var q = new[] { (b[0] + n[0]) / 2 + Math.Cos(a) * sd, (b[1] + n[1]) / 2 - Math.Sin(a) * sd };
                        bool ok = true;
                        for (int k = 0; k <= 24 && ok; k++)
                        {
                            var p = At(k / 24.0, b, q, n);
                            foreach (double o in new[] { 0, -.07, .07 })
                            {
                                int c = Guide.CellAt(land, p[0] - Math.Cos(p[2]) * o, p[1] + Math.Sin(p[2]) * o);
                                if (land.Heights[c] != h0 || c != bc && !drf.Meadow(c) || o == 0 && land.Drowned(p[0], p[1])) ok = false;
                            }
                            if (k % 3 == 0 && !Clear(p[0], p[1])) ok = false;
                        }
                        if (!ok) continue;
                        bool onScr = false;
                        if (Project != null) { var v = Project(nx, (double)land.CurY[nc], nz); onScr = v[2] < 1 && Math.Abs(v[0]) < .75 && Math.Abs(v[1]) < .7; }
                        double sc = -TerraMath.JsHypot(nx - CamX(), nz - CamZ()) * .4 + (onScr ? 4 : 0) + TerraMath.Hash(i + u, j + u * 5) * .3;
                        if (sc > bs) { bs = sc; bB = b; bN = new[] { nx, nz }; bT = n; bQ = q; bBc = bc; }
                    }
                }
            if (bB == null) { Why = "nobush"; return false; }
            B = bB; Nm = bN; N = bT; Q = bQ; Bc = bBc;
            double len = 0; var pp = At(0);
            for (int k = 1; k <= 20; k++) { var qq = At(k / 20.0); len += TerraMath.JsHypot(qq[0] - pp[0], qq[1] - pp[1]); pp = qq; }
            L = len;
            C = new[] { (B[0] + Nm[0]) / 2, (B[1] + Nm[1]) / 2 };
            A.Clear();
            for (int k = 0; k < ANTS; k++)
            {
                bool load = k % 2 == 0;
                A.Add(new Ant { U = (k + .5) / ANTS, Dir = load ? 1 : -1, Load = load, Lat = (Rand() - .5) * .05, V = .1 + Rand() * .04, Wait = 0, Ph = Rand() * 6 });
            }
            K = 0; Sites++;
            return true;
        }

        // updateLct403(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok())
                {
                    bool far = C == null || TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) > 13;
                    if (far && K < .01) Site();
                    else if (C != null && !Bush(Bc) && K < .01) Site();
                }
            }
            bool show = Ok() && C != null && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 13 && Bush(Bc);
            K = C == null ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0)) { Shown = false; NLeaf = 0; return; }
            double m = ReducedMotion ? 0 : 1, kk = K;
            if (!Said && CamDist() < 26 && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 10 && Delivered > 0)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
            double ny = land.Underfoot(Nm[0], Nm[1]);
            NestAt[0] = Nm[0]; NestAt[1] = ny - .02; NestAt[2] = Nm[1]; NestAt[3] = TerraMath.Hash(Bc, 3) * 6; NestAt[4] = 0; NestAt[5] = kk;
            for (int k = 0; k < STRIP; k++)
            {
                double u = (k + .5) / STRIP; var p = At(u); var s = StripAt[k];
                s[0] = p[0]; s[1] = land.Underfoot(p[0], p[1]) + .004; s[2] = p[1]; s[3] = p[2]; s[4] = .1 * kk; s[5] = L / 24 * 1.05 * kk;
            }
            int na = 0, nl = 0;
            foreach (var q in A)
            {
                if (q.Wait > 0) { q.Wait -= d; if (q.Wait <= 0) { q.Load = true; q.Dir = 1; Cut++; } }
                else
                {
                    q.U += q.Dir * q.V / L * d * (1 + .25 * Math.Sin(t * 3 + q.Ph)) * (m != 0 ? 1 : .5);
                    if (q.Dir > 0 && q.U >= 1) { q.U = 1; q.Load = false; q.Dir = -1; Delivered++; Turns++; }
                    else if (q.Dir < 0 && q.U <= 0) { q.U = 0; q.Dir = 0; q.Wait = .6 + Rand() * .8; }
                }
                var p = At(Math.Max(0, Math.Min(1, q.U)));
                double hd = p[2] + (q.Dir < 0 ? Math.PI : 0), nx = -Math.Cos(p[2]), nz = Math.Sin(p[2]), off = q.Lat + (q.Dir < 0 ? .035 : -.035), x = p[0] + nx * off, z = p[1] + nz * off, y = land.Underfoot(x, z) + .004;
                if (q.U > .08 && q.U < .92) { int c = Guide.CellAt(land, x, z); if (!drf.Meadow(c) && c != Bc) Bad++; }
                double wob = Math.Sin(t * 14 + q.Ph) * .15 * m;
                var o = AntAt[na++]; o[0] = x; o[1] = y; o[2] = z; o[3] = hd + wob * .3; o[4] = 0; o[5] = kk;
                if (q.Load)
                {
                    var f = LeafAt[nl++];
                    f[0] = x + Math.Sin(hd) * .01; f[1] = y + .045; f[2] = z + Math.Cos(hd) * .01; f[3] = hd + wob; f[4] = 1.25; f[5] = Math.Sin(t * 5 + q.Ph) * .15 * m; f[6] = kk;
                }
            }
            NLeaf = nl; Shown = true;
        }
    }
}
