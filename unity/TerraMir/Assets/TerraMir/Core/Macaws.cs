// Scarlet macaws at a clay lick on the Far land bank (step U283), the prototype's updateMcw404 (MCW, mcwSpot, mcwFree, mcwSite,
// mcwCome): while the Far land is open, before late evening (eve < .9), without rain over .3 and the camera under 34, the lick
// within 14 of the view; they fade in and out. The coast is a low steep bank: a cling spot is on its face (ground about .2 above
// the sea, facing the land) for a free Far land coast cell with water around that is not the capybaras' lake, from the cell's middle
// and .33 to each side along the coast. The lick (looked for every 3 s while away, when there is none or the view is 14 away, and it
// has faded): a spot within 9 of the view with six others within 2.2 (.32 apart, seven birds), 3 from the ibises and the tapirs, 4
// from the jaguar's walk's middle and 2.5 from its path; they come from the top of the nearest Far land tree 2.5–8 inland. Away
// 40–60 s (2–4 s at first), then they arrive one after another on arcs from the forest (3–3.8 s), cling 14–20 s (each nibbles every
// 1–3 s, leaning in, clay crumbs fall; squawks), rise toward the forest over 4 s fading, and are away again. The chronicle and a
// message on the first cling near. Looks and sound only, nothing is saved.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Macaws
    {
        public const string CHRON = "mcw404";       // «На глиняный берег Дальней земли прилетела стая ара: попугаи висят на обрыве и клюют глину»
        public const string SEEN_T = "Ара прилетели к глиняному берегу";
        public const int BIRDS = 7, CRUMBS = 18;
        public const double SZ = .75;
        static readonly double[] SIDE = { -.33, 0, .33 };
        public static readonly string[] STATES = { "away", "arrive", "cling", "leave" };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        // mcwFree's other animals: IBS.patch, TPR.E, JGR.C ([x, z] or null), JGR.P (the jaguar's walk points, or null)
        public Func<double[]> IbisPatchAt = () => null, TapirsAt = () => null, JaguarAt = () => null;
        public Func<double[][]> JaguarWalk = () => null;
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        // a cling spot on the bank face: where, the way to the sea (nx, nz), the turn facing the land, the coast cell
        public sealed class Spot { public double X, Z, Nx, Nz, Ry; public int C; }
        public sealed class Bird
        {
            public Spot P; public int I; public bool On;
            public double X, Y, Z, Ry, Rx, Ph, D0, Dur, Fx, Fy, Fz, Nib, Lean, Vis, Jy, Jr, Sx, Sy, Sz, Tx, Ty, Tz;
        }
        public sealed class Crumb { public double X, Y, Z, Vx, Vy, Vz, T; }

        // MCW
        public double K, Chk, T, Dur = 3, MinSep = 9;
        public Spot[] S;                            // the seven spots, or null
        public double[] F, C;                       // the forest point [x, y, z]; the lick's middle [x, z]
        public int Sites, Nibbles, Calls, Trips, Bad;
        public string Why = "", St = "away";
        public bool Said;
        public List<Bird> A = new List<Bird>();
        public readonly List<Crumb> Cr = new List<Crumb>();
        // drawn (YXZ, each [x, y, z, turn about y, then about x, size]): NBird birds, each a body at BodyAt, folded wings at FoldAt
        // and open wings at WingRAt and WingLAt [x, y, z, turn, then about x, then about z, size]; NCrumb clay crumbs at CrumbAt
        // [.., turn, tumble, size]. As in the prototype the counts are cleared on fading out only while birds show
        public int NBird, NCrumb;
        public readonly double[][] BodyAt = new double[BIRDS][], FoldAt = new double[BIRDS][], WingRAt = new double[BIRDS][], WingLAt = new double[BIRDS][], CrumbAt = new double[CRUMBS][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Bustards drf; readonly Capybaras cpb; readonly Toucans tcn;

        public Macaws(LandShape land, Lands lands, Construction sites, Bustards drf, Capybaras cpb, Toucans tcn, int seed = 404)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.drf = drf; this.cpb = cpb; this.tcn = tcn;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < BIRDS; k++) { BodyAt[k] = new double[6]; FoldAt[k] = new double[6]; WingRAt[k] = new double[7]; WingLAt[k] = new double[7]; }
            for (int k = 0; k < CRUMBS; k++) CrumbAt[k] = new double[6];
        }

        public bool Ok() => lands.LandOpen(5) && Eve() < .9 && !(WetK() > .3) && CamDist() < 34;   // mcwOk

        bool Wet(double x, double z)               // ibsWet(x, z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return land.Inb(i, j) && sites.WaterAt(land.Idx(i, j));
        }

        // mcwSpot(i, j, lake, u)
        public Spot SpotAt(int i, int j, Capybaras.Lake lake, double u)
        {
            if (!land.Inb(i, j)) return null;
            int c = land.Idx(i, j);
            if (!drf.Meadow(c)) return null;
            double nx = 0, nz = 0;
            for (int b = -1; b <= 1; b++)
                for (int a = -1; a <= 1; a++)
                    if ((a != 0 || b != 0) && Wet(i + a + .5, j + b + .5) && !(lake != null && lake.Set.Contains(land.Idx(i + a, j + b)))) { double l = TerraMath.JsHypot(a, b); nx += a / l; nz += b / l; }
            double ln = TerraMath.JsHypot(nx, nz);
            if (ln < .5) return null;
            nx /= ln; nz /= ln;
            double wl = WaterY(), cx = i + .5 - nz * u, cz = j + .5 + nx * u;
            if (land.Underfoot(cx, cz) < wl + .24) return null;
            for (double t = .1; t <= .9; t += .025)
            {
                double y = land.Underfoot(cx + nx * t, cz + nz * t);
                if (y <= wl + .2)
                {
                    double y2 = land.Underfoot(cx + nx * (t + .2), cz + nz * (t + .2));
                    if (y2 > wl - .02) return null;
                    return new Spot { X = cx + nx * t, Z = cz + nz * t, Nx = nx, Nz = nz, Ry = Math.Atan2(-nx, -nz), C = c };
                }
            }
            return null;
        }

        static bool Near(double[] p, double x, double z, double r) => p != null && TerraMath.JsHypot(x - p[0], z - p[1]) < r;

        // mcwFree(x, z)
        bool Free(double x, double z)
        {
            if (Near(IbisPatchAt?.Invoke(), x, z, 3)) return false;
            if (Near(TapirsAt?.Invoke(), x, z, 3)) return false;
            if (Near(JaguarAt?.Invoke(), x, z, 4)) return false;
            var jp = JaguarWalk?.Invoke();
            if (jp != null) foreach (var p in jp) if (TerraMath.JsHypot(x - p[0], z - p[1]) < 2.5) return false;
            return true;
        }

        // mcwSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            var lake = cpb.FindLake(); int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ()), w = land.W;
            var L = new List<Spot>();
            for (int j = cj - 11; j <= cj + 11; j++)
                for (int i = ci - 11; i <= ci + 11; i++)
                    foreach (double u in SIDE) { var p = SpotAt(i, j, lake, u); if (p != null && Free(p.X, p.Z)) L.Add(p); }
            List<Spot> best = null; double[] bf = null; double bs = -1e9;
            foreach (var p in L)
            {
                if (TerraMath.JsHypot(p.X - CamX(), p.Z - CamZ()) > 9) continue;
                var nb = L.Where(q => q != p && TerraMath.JsHypot(q.X - p.X, q.Z - p.Z) <= 2.2).OrderBy(q => TerraMath.JsHypot(q.X - p.X, q.Z - p.Z)).ToList();   // a stable sort, as V8's
                var s = new List<Spot> { p };
                foreach (var q in nb)
                {
                    if (s.Count >= BIRDS) break;
                    if (s.TrueForAll(o => TerraMath.JsHypot(o.X - q.X, o.Z - q.Z) >= .32)) s.Add(q);
                }
                if (s.Count < BIRDS) continue;
                var tr = tcn.Trees(p.X, p.Z, 8).FindAll(c =>
                {
                    double dd = TerraMath.JsHypot(c % w + .5 - p.X, c / w + .5 - p.Z);
                    return dd >= 2.5 && (c % w + .5 - p.X) * -p.Nx + (c / w + .5 - p.Z) * -p.Nz > 1;
                });
                if (tr.Count == 0) continue;
                tr = tr.OrderBy(a => TerraMath.JsHypot(a % w + .5 - p.X, a / w + .5 - p.Z)).ToList();
                bool onScr = false;
                if (Project != null) { var v = Project(p.X, WaterY() + .2, p.Z); onScr = v[2] < 1 && Math.Abs(v[0]) < .75 && Math.Abs(v[1]) < .7; }
                double sc = -TerraMath.JsHypot(p.X - CamX(), p.Z - CamZ()) * .4 + (onScr ? 4 : 0) + TerraMath.Hash(Math.Floor(p.X) + 404, Math.Floor(p.Z)) * .3;
                if (sc > bs) { bs = sc; best = s; bf = tcn.TopOf(tr[0]); }
            }
            if (best == null) { Why = "nobank"; return false; }
            S = best.ToArray(); F = bf;
            double sx = 0, sz = 0;
            foreach (var p in S) sx += p.X;
            foreach (var p in S) sz += p.Z;
            C = new[] { sx / BIRDS, sz / BIRDS };
            K = 0; Sites++; St = "away"; T = 0; Dur = 2 + Rand() * 2; A = new List<Bird>(); Cr.Clear();
            return true;
        }

        // mcwCome(): they set off from the forest
        public bool Come()
        {
            if (S == null || St != "away") return false;
            St = "arrive"; T = 0;
            A = new List<Bird>();
            for (int i = 0; i < S.Length; i++)
            {
                var b = new Bird { P = S[i], I = i, X = F[0], Y = F[1], Z = F[2] };
                b.Ph = Rand() * 6; b.D0 = i * .15; b.Dur = 3 + Rand() * .8;
                b.Fx = F[0] + (Rand() - .5) * 2; b.Fy = F[1] + .1 + Rand() * .6; b.Fz = F[2] + (Rand() - .5) * 2;
                b.Nib = 1 + Rand() * 2; b.Jy = (Rand() - .5) * .1; b.Jr = (Rand() - .5) * .5;
                A.Add(b);
            }
            return true;
        }

        // updateMcw404(dt, t)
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
            if (!(K > 0)) { if (NBird != 0) NBird = NCrumb = 0; return; }
            double m = ReducedMotion ? 0 : 1, wl = WaterY();
            bool near = CamDist() < 30 && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 12;
            T += d;
            if (St == "away") { if (T >= Dur) Come(); }
            else if (St == "arrive")
            {
                bool all = true;
                foreach (var q in A)
                {
                    double tt = T - q.D0;
                    if (tt < 0) { all = false; q.Vis = 0; continue; }
                    double f = Math.Min(1, tt / q.Dur), e = f * f * (3 - 2 * f); var p = q.P;
                    double tx = p.X + p.Nx * .09, tz = p.Z + p.Nz * .09, ty = wl + .3 + q.Jy;
                    double nx = q.Fx + (tx - q.Fx) * e, nz = q.Fz + (tz - q.Fz) * e, ny = q.Fy + (ty - q.Fy) * e + Math.Sin(Math.PI * f) * 1.1;
                    q.Ry = f < .92 ? Math.Atan2(nx - q.X, nz - q.Z) : q.Ry + (p.Ry + q.Jr - q.Ry) * Math.Min(1, d * 8);
                    q.X = nx; q.Y = ny; q.Z = nz; q.Vis = Math.Min(1, tt / .4); q.On = f >= 1;
                    if (!q.On) all = false;
                }
                if (all)
                {
                    St = "cling"; T = 0; Dur = 14 + Rand() * 6;
                    foreach (var q in A) q.Ry = q.P.Ry + q.Jr;
                    if (near && !Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                }
            }
            else if (St == "cling")
            {
                foreach (var q in A)
                {
                    if ((q.Nib -= d) <= 0)
                    {
                        q.Nib = 1 + Rand() * 2; q.Lean = 1; Nibbles++; var p = q.P;
                        for (int b = 0; b < 2; b++)
                            Cr.Add(new Crumb { X = p.X - p.Nx * .02 + (Rand() - .5) * .05, Y = wl + .22, Z = p.Z - p.Nz * .02 + (Rand() - .5) * .05, Vx = p.Nx * .15, Vz = p.Nz * .15 });
                    }
                    q.Lean = Math.Max(0, q.Lean - d * 2.2);
                }
                if (near && Rand() < d * .9)
                {
                    Calls++;
                    double fq = 650 + Rand() * 350;   // drawn whether or not a sound plays
                    Tone?.Invoke(fq, .11, .007, "square", 480, 0);
                }
                if (T >= Dur)
                {
                    St = "leave"; T = 0; Dur = 4.5;
                    foreach (var q in A)
                    {
                        q.Sx = q.X; q.Sy = q.Y; q.Sz = q.Z; q.D0 = Rand() * .4;
                        q.Tx = F[0] + (Rand() - .5) * 1.5 - q.P.Nx * 3; q.Ty = F[1] + 1.2 + Rand() * .6; q.Tz = F[2] + (Rand() - .5) * 1.5 - q.P.Nz * 3;
                    }
                }
            }
            else if (St == "leave")
            {
                foreach (var q in A)
                {
                    double tt = Math.Max(0, T - q.D0), f = Math.Min(1, tt / 3.8), e = f * f;
                    double nx = q.Sx + (q.Tx - q.Sx) * e, nz = q.Sz + (q.Tz - q.Sz) * e, ny = q.Sy + (q.Ty - q.Sy) * Math.Sqrt(f);
                    if (tt > 0) { double a = Math.Atan2(nx - q.X, nz - q.Z); if (a != 0) q.Ry = a; }   // || q.ry
                    q.X = nx; q.Y = ny; q.Z = nz; q.On = tt <= 0; q.Vis = Math.Max(0, 1 - Math.Max(0, f - .7) / .3);
                }
                if (T >= Dur) { St = "away"; T = 0; Dur = 40 + Rand() * 20; Trips++; A = new List<Bird>(); }
            }
            if (Cr.Count > CRUMBS) Cr.RemoveRange(0, Cr.Count - CRUMBS);
            var vis = A.FindAll(q => q.On && St == "cling");
            for (int i = 0; i < vis.Count; i++)
            {
                var q = vis[i];
                if (!(land.Underfoot(q.X - q.P.Nx * .09, q.Z - q.P.Nz * .09) > wl - .03)) Bad++;
                for (int j = i + 1; j < vis.Count; j++) MinSep = Math.Min(MinSep, TerraMath.JsHypot(q.X - vis[j].X, q.Z - vis[j].Z));
            }
            double kk = K; int n = 0;
            foreach (var q in A)
            {
                double sk = SZ * kk * q.Vis; q.Ph += d * (q.On ? 0 : 16);
                var bo = BodyAt[n]; var fo = FoldAt[n]; var wr = WingRAt[n]; var wlg = WingLAt[n];
                if (q.On)
                {
                    double ln = q.Lean, bx = q.X - q.P.Nx * .03 * ln, by = q.Y - .02 * ln, bz = q.Z - q.P.Nz * .03 * ln;
                    bo[0] = bx; bo[1] = by; bo[2] = bz; bo[3] = q.Ry; bo[4] = -1.15 + .45 * ln; bo[5] = sk;
                    fo[0] = bx; fo[1] = by; fo[2] = bz; fo[3] = q.Ry; fo[4] = -1.15 + .45 * ln; fo[5] = sk;
                    wr[0] = q.X; wr[1] = q.Y; wr[2] = q.Z; wr[3] = q.Ry; wr[4] = 0; wr[5] = 0; wr[6] = 0;
                    wlg[0] = q.X; wlg[1] = q.Y; wlg[2] = q.Z; wlg[3] = q.Ry; wlg[4] = 0; wlg[5] = 0; wlg[6] = 0;
                }
                else
                {
                    double fl = Math.Sin(q.Ph) * .9 * m, cr = Math.Cos(q.Ry), sr = Math.Sin(q.Ry);
                    bo[0] = q.X; bo[1] = q.Y; bo[2] = q.Z; bo[3] = q.Ry; bo[4] = .08; bo[5] = sk;
                    fo[0] = q.X; fo[1] = q.Y; fo[2] = q.Z; fo[3] = q.Ry; fo[4] = 0; fo[5] = 0;
                    wr[0] = q.X + cr * .06 * sk; wr[1] = q.Y + .03 * sk; wr[2] = q.Z - sr * .06 * sk; wr[3] = q.Ry; wr[4] = .08; wr[5] = -fl; wr[6] = sk;
                    wlg[0] = q.X - cr * .06 * sk; wlg[1] = q.Y + .03 * sk; wlg[2] = q.Z + sr * .06 * sk; wlg[3] = q.Ry; wlg[4] = .08; wlg[5] = fl; wlg[6] = sk;
                }
                n++;
            }
            Cr.RemoveAll(o => (o.T += d) >= .8);
            int k2 = 0;
            foreach (var o in Cr)
            {
                o.Vy -= 3 * d; o.X += o.Vx * d; o.Z += o.Vz * d; o.Y = Math.Max(wl, o.Y + o.Vy * d);
                var r = CrumbAt[k2++]; r[0] = o.X; r[1] = o.Y; r[2] = o.Z; r[3] = o.T * 6; r[4] = o.T * 4; r[5] = kk * (1 - o.T / .8);
            }
            NCrumb = k2; NBird = n;
        }
    }
}
