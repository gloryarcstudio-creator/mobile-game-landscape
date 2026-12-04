// Eiders along the Bird Island's shore (step U429), the prototype's updateEid362 (EID, eidLine, eidPos, eidSite, eidHide, eidDiveAll,
// eidCooNow): the swim line: for 72 directions from the island's middle the shore R is the first of three water samples every .25;
// the point R + .8 is kept when R + .45, R + .8 and R + 1.2 are all water. A site is the run of kept points nearest the view's
// direction whose neighbours are under 1.4 apart, up to 8 each side (at least 5 steps). The group (three ducks, two drakes, eight
// ducklings) moves along it at .1 a second and turns back at its ends; each bird chases its own place (forward, seaward) in the
// group's frame. The ducklings dive together every 9 to 17 s (staggered up to .4 s, under 1 to 1.6 s); a drake coos every 6 to 13 s
// near the view (chest up .9 s, a rising and a falling tone). Shown while the Bird Island is open, the camera under 40, eve under
// .85 and the group within 14 of the view (fading in and out); when it has faded and the view is within 18 of the island it is
// sited again near the view (every 2 s); every 4 s the line is checked again (a point gone dry ends the site). Looks and sound only:
// nothing is saved. Drawn: the ducks, the drakes and the ducklings as three.js matrices (warped like the land; a bird under water
// scaled to nothing).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Eiders
    {
        public const string CHRON = "eid362";       // «У Птичьего острова плавают гаги с гагачатами»
        public const string SEEN_T = "Вдоль берега Птичьего острова плывут гаги с гагачатами";
        public const int A = 72, NF = 3, ND = 2, NK = 8;   // EID_A, EID_NF, EID_ND, EID_NK
        const int LAND = 6;
        const double CX = 61.4, CZ = 87;            // LANDS[6]: the Bird Island's middle (skuC)
        static readonly double[] KEEP = { .45, .8, 1.2 };
        static readonly double[][] FO = { new[] { .3, 0 }, new[] { -.35, .25 }, new[] { -.55, -.12 } }, DO = { new[] { -.1, .6 }, new[] { -.6, .55 } },
            KO = { new[] { .12, -.06 }, new[] { .04, .12 }, new[] { -.02, -.13 }, new[] { -.12, .04 }, new[] { -.2, .18 }, new[] { -.25, -.08 }, new[] { -.33, .1 }, new[] { -.42, -.02 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0;
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => .19;   // cam
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Action<double, double> Ripple;       // ripple(x, z)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;   // tone(f, dur, vol, type, end f, delay)
        public bool ReducedMotion;

        // a bird (EID.m): kind (0 duck, 1 drake, 2 duckling), its place forward and seaward in the group, where it is, its heading,
        // its bob phase, the dive's delay (-1: none), the time left under water and the coo's time left
        public sealed class Duck { public int Kind; public double Fo, So, X, Z, Rot, Ph, Dv = -1, Under, Coo; }

        // EID
        public double K, S, Chk, Lc = 4, DiveT = 9, CooT = 5;
        public double[][] Line;                     // the swim line's 72 points (x, z), null where none; null before a site
        public int Base = -1, Lo, Hi, Dir = 1, Flips, Dives, Coos;
        public bool Said;
        public string Why = "";
        public double[] G;                          // the group's middle (x, z)
        public readonly List<Duck> M = new List<Duck>();
        // drawn (eidF.count NFd, eidDk.count NDd, eidK.count NKd): at FM, DM, KM; FUp, DUp, KUp say which are not scaled to nothing
        public int NFd, NDd, NKd;
        public readonly double[][] FM = new double[NF][], DM = new double[ND][], KM = new double[NK][];
        public readonly bool[] FUp = new bool[NF], DUp = new bool[ND], KUp = new bool[NK];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Eiders(LandShape land, Lands lands, Construction sites, int seed = 362)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NF; k++) FM[k] = new double[16];
            for (int k = 0; k < ND; k++) DM[k] = new double[16];
            for (int k = 0; k < NK; k++) KM[k] = new double[16];
        }

        // gntSea(x, z)
        bool Sea(double x, double z) => land.Inb((int)Math.Floor(x), (int)Math.Floor(z)) && sites.WaterAt(Guide.CellAt(land, x, z));

        // eidW(i)
        static int W(int i) => ((i % A) + A) % A;

        // eidLine()
        double[][] MakeLine()
        {
            var L = new double[A][];
            for (int i = 0; i < A; i++)
            {
                double a = (double)i / A * 6.2832, dx = Math.Sin(a), dz = Math.Cos(a), R = 0; int wn = 0;
                for (double r = 1; r < 16 && wn < 3; r += .25)
                {
                    if (Sea(CX + dx * r, CZ + dz * r)) { if (wn == 0) R = r; wn++; }
                    else wn = 0;
                }
                bool all = wn >= 3;
                for (int k = 0; k < KEEP.Length && all; k++) all = Sea(CX + dx * (R + KEEP[k]), CZ + dz * (R + KEEP[k]));
                L[i] = all ? new[] { CX + dx * (R + .8), CZ + dz * (R + .8) } : null;
            }
            return L;
        }

        // eidPos(s): the point s steps from the site's middle along the line (null where the JS would give none)
        public double[] Pos(double s)
        {
            var L = Line; double f = Base + s; int i = (int)Math.Floor(f); double e = f - i;
            var P = L[W(i)]; var Q = L[W(i + 1)] ?? P;
            if (P == null) return Q;
            return new[] { P[0] + (Q[0] - P[0]) * e, P[1] + (Q[1] - P[1]) * e };
        }

        static double JsRound(double v) => Math.Floor(v + .5);   // Math.round

        bool Near14(int i, int j)
        {
            var P = Line[W(i)]; var Q = Line[W(j)];
            return P != null && Q != null && TerraMath.JsHypot(P[0] - Q[0], P[1] - Q[1]) < 1.4;
        }

        // eidSite(): 1 when the group is placed on a new site, else 0 (Why: closed, noshore, short)
        public int Site()
        {
            Why = "";
            if (!lands.LandOpen(LAND)) { Why = "closed"; return 0; }
            var L = MakeLine(); Line = L;
            double cd = TerraMath.JsHypot(CamX() - CX, CamZ() - CZ);
            double fx = cd > 2 ? CamX() - CX : Math.Sin(CamYaw()), fz = cd > 2 ? CamZ() - CZ : Math.Cos(CamYaw());
            int i0 = (int)JsRound(Math.Atan2(fx, fz) / 6.2832 * A), c = -1;
            for (int d = 0; d < A / 2 && c < 0; d++)
                foreach (int q in new[] { i0 + d, i0 - d })
                    if (L[W(q)] != null) { c = W(q); break; }
            if (c < 0) { Why = "noshore"; Base = -1; return 0; }
            int lo = 0, hi = 0;
            while (lo < 8 && Near14(c - lo, c - lo - 1)) lo++;
            while (hi < 8 && Near14(c + hi, c + hi + 1)) hi++;
            if (lo + hi < 5) { Why = "short"; Base = -1; return 0; }
            Base = c; Lo = -lo; Hi = hi; S = Math.Max(-lo + 1, Math.Min(hi - 1, 0)); Dir = Rand() < .5 ? 1 : -1;
            M.Clear();
            foreach (var o in FO) Add(0, o);
            foreach (var o in DO) Add(1, o);
            foreach (var o in KO) Add(2, o);
            G = Pos(S);
            return 1;
        }

        void Add(int kind, double[] o)
        {
            var p = Pos(S);
            M.Add(new Duck { Kind = kind, Fo = o[0], So = o[1], X = p[0] + (Rand() - .5) * .3, Z = p[1] + (Rand() - .5) * .3, Rot = 0, Ph = Rand() * 6.28, Dv = -1, Under = 0, Coo = 0 });
        }

        // eidHide()
        void Hide() { NFd = NDd = NKd = 0; }

        // eidDiveAll(): the ducklings not yet diving go under, staggered; the number sent
        public int DiveAll()
        {
            int n = 0;
            foreach (var m in M) if (m.Kind == 2 && m.Dv < 0 && m.Under <= 0) { m.Dv = Rand() * .4; n++; }
            if (n > 0) { Dives++; DiveT = Math.Max(DiveT, 9); }
            return n;
        }

        // eidCooNow(near): a drake not cooing coos
        public int CooNow(bool near)
        {
            var D = M.FindAll(m => m.Kind == 1 && m.Coo <= 0);
            if (D.Count == 0) return 0;
            D[(int)Math.Floor(Rand() * D.Count)].Coo = .9; Coos++;
            if (near) { Tone?.Invoke(290, .28, .008, "sine", 430, 0); Tone?.Invoke(430, .38, .007, "sine", 250, .26); }
            return 1;
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0;
            e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }

        // Object3D.updateMatrix with Euler (rx, ry, 0, 'YXZ') and scale sc
        static void PutYXZ(double[] e, double x, double y, double z, double rx, double ry, double sc)
        {
            double c1 = Math.Cos(rx / 2), c2 = Math.Cos(ry / 2), c3 = Math.Cos(0 / 2.0), s1 = Math.Sin(rx / 2), s2 = Math.Sin(ry / 2), s3 = Math.Sin(0 / 2.0);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 - s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 + s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(e, (1 - (yy + zz)) * sc, (xy + wz) * sc, (xz - wy) * sc, (xy - wz) * sc, (1 - (xx + zz)) * sc, (yz + wx) * sc, (xz + wy) * sc, (yz - wx) * sc, (1 - (xx + yy)) * sc, x, y, z);
        }

        // updateEid362(dt, t)
        public void Update(double dt, double t)
        {
            bool open = lands.LandOpen(LAND) && CamDist() < 40;
            if (!open)
            {
                K = Math.Max(0, K - dt * .6);
                if (K < .02) { Hide(); if (!lands.LandOpen(LAND)) { Base = -1; Line = null; } return; }
            }
            if (Base < 0 || K < .02)
            {
                if (TerraMath.JsHypot(CamX() - CX, CamZ() - CZ) < 18 && (Chk -= dt) <= 0)
                {
                    Chk = 2;
                    if (Base < 0 || TerraMath.JsHypot(G[0] - CamX(), G[1] - CamZ()) > 12) Site();
                }
                if (Base < 0) { Hide(); return; }
            }
            if ((Lc -= dt) <= 0)
            {
                Lc = 4;
                for (int q = Lo; q <= Hi; q++)
                {
                    var p = Line[W(Base + q)];
                    if (p == null || !Sea(p[0], p[1])) { Line[W(Base + q)] = null; Why = "shore"; }
                }
            }
            bool bad = Why == "shore"; var G0 = Pos(S);
            if (G0 == null) { Hide(); Base = -1; Why = ""; return; }   // the JS would throw: the line is gone under the group
            G = G0;
            bool on = open && !bad && Eve() < .85 && TerraMath.JsHypot(G0[0] - CamX(), G0[1] - CamZ()) < 14;
            K += ((on ? 1 : 0) - K) * Math.Min(1, dt * .6);
            if (K < .02) { Hide(); if (bad) { Base = -1; Why = ""; } return; }
            bool near = TerraMath.JsHypot(G0[0] - CamX(), G0[1] - CamZ()) < 10 && CamDist() < 32; double WL = WaterY(), mo = ReducedMotion ? 0 : 1;
            // the group moves along the line and turns back at its ends
            double[] pa = Pos(S + .5), pb = Pos(S - .5);
            if (pa == null || pb == null) { Hide(); Base = -1; Why = ""; return; }   // the JS would throw
            double seg = Math.Max(.2, TerraMath.JsHypot(pa[0] - pb[0], pa[1] - pb[1])); S += Dir * .1 * dt / seg;
            if (S > Hi - .5 && Dir > 0 || S < Lo + .5 && Dir < 0) { Dir = -Dir; Flips++; }
            S = Math.Max(Lo, Math.Min(Hi, S));
            var Q = Pos(S + .3 * Dir);
            if (Q == null) { Hide(); Base = -1; Why = ""; return; }   // the JS would throw
            double fx = Q[0] - G0[0], fz = Q[1] - G0[1], fl = TerraMath.JsHypot(fx, fz);
            if (fl == 0) fl = 1;
            fx /= fl; fz /= fl;
            double ox = G0[0] - CX, oz = G0[1] - CZ, ol = TerraMath.JsHypot(ox, oz);
            if (ol == 0) ol = 1;
            ox /= ol; oz /= ol;
            if ((DiveT -= dt) <= 0) { DiveT = 9 + Rand() * 8; DiveAll(); }
            if (near && (CooT -= dt) <= 0) { CooT = 6 + Rand() * 7; CooNow(true); }
            int nf = 0, nd = 0, nk = 0;
            foreach (var m in M)
            {
                double wb = .05 * Math.Sin(t * .8 + m.Ph) * mo, tx = G0[0] + fx * m.Fo + ox * m.So + (-fz) * wb, tz = G0[1] + fz * m.Fo + oz * m.So + fx * wb;
                if (!Sea(tx, tz)) { tx = G0[0] + fx * m.Fo * .5; tz = G0[1] + fz * m.Fo * .5; }
                double dx = tx - m.X, dz = tz - m.Z, d = TerraMath.JsHypot(dx, dz), ha = Math.Atan2(fx, fz);
                if (d > .005)
                {
                    double sp = Math.Min(d, (.08 + d * .9) * dt), nx = m.X + dx / d * sp, nz = m.Z + dz / d * sp;
                    if (Sea(nx, nz)) { m.X = nx; m.Z = nz; }
                    if (d > .06) ha = Math.Atan2(dx, dz);
                }
                double da = ha - m.Rot;
                while (da > Math.PI) da -= 2 * Math.PI;
                while (da < -Math.PI) da += 2 * Math.PI;
                m.Rot += da * Math.Min(1, dt * 2.5);
                if (m.Dv >= 0) { m.Dv -= dt; if (m.Dv < 0) { m.Under = 1 + Rand() * .6; Ripple?.Invoke(m.X, m.Z); } }
                else if (m.Under > 0) { m.Under -= dt; if (m.Under <= 0) Ripple?.Invoke(m.X, m.Z); }
                double pitch = 0, y = WL + .004 + Math.Sin(t * 1.7 + m.Ph) * .006 * mo;
                if (m.Coo > 0)
                {
                    m.Coo -= dt; double ck = Math.Sin(Math.PI * Math.Min(1, 1 - m.Coo / .9));
                    pitch = -.45 * ck; y += .02 * ck;
                }
                if (m.Kind == 2 && m.Dv >= 0 && m.Dv < .15) pitch = .5;
                double sc = (m.Kind == 2 ? 1 : 1.12) * K * (m.Under > 0 ? 0 : 1);
                double px = m.X + TerraMath.Wdx(m.X, m.Z), pz = m.Z + TerraMath.Wdz(m.X, m.Z);
                if (m.Kind == 0) { FUp[nf] = sc != 0; PutYXZ(FM[nf++], px, y, pz, pitch, m.Rot, sc); }
                else if (m.Kind == 1) { DUp[nd] = sc != 0; PutYXZ(DM[nd++], px, y, pz, pitch, m.Rot, sc); }
                else { KUp[nk] = sc != 0; PutYXZ(KM[nk++], px, y, pz, pitch, m.Rot, sc); }
            }
            NFd = nf; NDd = nd; NKd = nk;
            if (K > .7 && near && !Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
        }
    }
}
