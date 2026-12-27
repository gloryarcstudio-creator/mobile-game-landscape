// The goldeneye and her ducklings (step U236), the prototype's updateGoldeneye264, looks only: in early summer (the summer phase
// under .35) on the meadow, by day (eve under .7), no storm, no rain over .3, the camera within 38: 45 s in (counted only while it
// may; 200 to 320 s after a visit, 20 after a failed try) a grown tree within 7 of the view (as the nuthatch takes it, not the
// nuthatch's own), its trunk on the screen and nobody within 2: the hole at .2 of its size on the side facing the camera, the duck's
// spot .36 out from the bark on free level ground, and a low bank cell within 3.2 of it with water .9 and 1.5 beyond, on a clear
// level line. Houses and trees toward the camera and horses on the way score badly; the best (with a little chance) wins. One clock:
// emerge (.6 s: the duck pushes out of the hole) -> down (1 s: she flutters to her spot) -> turn (.8 s, three-quarter toward the hole,
// calling while ducklings are due) -> 5 to 7 ducklings one after another every 1.2 s: peek (.55 s), jump (.65 s, an arc out and down,
// tumbling), land (.3 s, two bounces) and waddle to a cluster round her -> walk (2.5 s after the last, at .32 a second) to the bank
// and on into the water, the ducklings following .11 apart; on the water they float (a ripple each) -> fade (1.5 s) once she is .8
// past the end. A cut tree ends it. The first landing near the view: the chronicle and a message. The calls and peeps are not ported
// (they draw no chance). Nothing is saved. Positions are on the grid; the drawing adds the ground's warp.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Goldeneye : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public const string CHRON = "goldeneye1";   // «Гоголята впервые прыгнули из дупла»
        public const string JUMP_T = "Гоголята один за другим прыгают из дупла к маме-утке";
        public const double SC = 2, DS = 2.8;       // GGL_SC (the duck), GGL_DS (the ducklings)
        public const int MAX = 7;                   // GGL_N
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // seasonPos .35 to 1.35, the meadow look, no winter
        public Func<double> Eve;                    // eve
        public Func<bool> Storm;                    // a storm
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<List<double[]>> Horses;         // the horses' x, z (hrs)
        public Action<double, double> Ripple;       // ripple(x, z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // the duck (GGL.m) and each duckling (GGL.k): where it is, its turn, on the water; a duckling's landing spot and its place in
        // the cluster round her, its peep, its landing, its jump counted
        public sealed class Duck
        {
            public double X, Z, Y, Rot;
            public bool W, Said, Land;
            public int Jt;
            public double[] Lk = new double[2], Ck = new double[2];
        }

        // GGL
        public bool On, Said;
        public string St = "off", Why = "";
        public double Cool = 45, T, Px, Pz, Base, S = 1, A, H, R, Len, Tw = 99, G = 1;
        public int N, C = -1, NDucks = 6, Calls, Jumps, Landed;
        public readonly double[][] Path = { new double[2], new double[2], new double[2] };
        public readonly Duck M = new Duck();
        public readonly List<Duck> K = new List<Duck>();
        // drawn: the duck while Shown at DuckAt [x, y, z (warped), pitch, turn, roll (YXZ), size]; her wings while WingOn at (0, .06, 0)
        // on her, the second mirrored, turned WingA about z; NDrawn ducklings at DuckletAt (the same); the hole while Shown at HoleAt
        // [x, y, z (warped), turn, size]
        public bool Shown, WingOn;
        public double WingA;
        public int NDrawn;
        public readonly double[] DuckAt = new double[7], HoleAt = new double[5];
        public readonly double[][] DuckletAt = new double[MAX][];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites; readonly Squirrels sqs; readonly Nuthatch nh;

        public Goldeneye(LandShape land, Lands lands, Folk folk, Construction sites, Squirrels sqs, Nuthatch nh, int seed = 264)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites; this.sqs = sqs; this.nh = nh;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < MAX; k++) DuckletAt[k] = new double[7];
        }

        // gglOk()
        bool Ok() => Season() && (Eve != null ? Eve() : 0) < .7 && !(Storm != null && Storm()) && !((RainK != null ? RainK() : 0) > .3) && CamDist() < 38;

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);

        bool Free(int c) => land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && !lands.Hidden(c);

        // gglP(s): the point s along the path and the way it goes there
        double[] At(double sv)
        {
            double s0 = Math.Max(0, sv);
            for (int i = 0; i + 1 < Path.Length; i++)
            {
                double[] a = Path[i], b = Path[i + 1]; double l = TerraMath.JsHypot(b[0] - a[0], b[1] - a[1]);
                if (s0 <= l || i + 2 == Path.Length) { double e = s0 / l; return new[] { a[0] + (b[0] - a[0]) * e, a[1] + (b[1] - a[1]) * e, Math.Atan2(b[0] - a[0], b[1] - a[1]) }; }
                s0 -= l;
            }
            return new[] { Path[0][0], Path[0][1], 0 };
        }

        sealed class Site { public int C; public double[] P; public double S, A, H, R, Lx, Lz, Sc, Bx, Bz, Bd, Wx, Wz; }

        // gglStart(false)
        bool Start()
        {
            Why = "";
            if (On) { Why = "busy"; return false; }
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l;
            var hrs = Horses != null ? Horses() : null;
            Site best = null;
            foreach (int c in sqs.Trees((int)Math.Floor(CamX()), (int)Math.Floor(CamZ()), 7))
            {
                if (!nh.TreeOk(c) || nh.Taken(c)) continue;
                var p = sqs.TrunkAt(c); double s = p[2], a = Math.Atan2(u0, u1), h = .2 * s, r = (.1 - .06 * Math.Min(.5, h / s)) * s * .93 + .004;
                if (folk.People.Exists(f => Math.Abs(f.X - p[0]) + Math.Abs(f.Z - p[1]) < 2)) continue;
                double lx = p[0] + Math.Sin(a) * (r + .36), lz = p[1] + Math.Cos(a) * (r + .36); int lc = CellAt(lx, lz);
                if (!(lc == c || Free(lc)) || sites.WaterAt(lc) || Math.Abs(land.Heights[lc] - land.Heights[c]) > 0) continue;
                var v = Project(p[0] + TerraMath.Wdx(p[0], p[1]), land.CurY[c] + h, p[1] + TerraMath.Wdz(p[0], p[1]));
                if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .6) continue;
                bool found = false; double fbx = 0, fbz = 0, fd = 0, fwx = 0, fwz = 0;
                int ci = c % land.W, cj = c / land.W;
                for (int j = cj - 4; j <= cj + 4; j++)
                    for (int i = ci - 4; i <= ci + 4; i++)
                    {
                        if (!land.Inb(i, j)) continue;
                        int b = land.Idx(i, j);
                        if (!Sandpipers.LowShore(land, lands, sites, b) || land.Obj[b] != 0 || land.Bld[b] != 0 || land.StairCell[b] != 0 || lands.Hidden(b)) continue;
                        double bx = i + .5, bz = j + .5, d = TerraMath.JsHypot(bx - lx, bz - lz);
                        if (d > 3.2 || found && d >= fd) continue;
                        double w = Sandpipers.WaterRot(land, sites, b), wx = Math.Sin(w), wz = Math.Cos(w);
                        if (!sites.WaterAt(CellAt(bx + wx * .9, bz + wz * .9)) || !sites.WaterAt(CellAt(bx + wx * 1.5, bz + wz * 1.5))) continue;
                        bool ok = true;
                        for (int k = 1; k < 16 && ok; k++)
                        {
                            double e = k / 16.0; int q = CellAt(lx + (bx - lx) * e, lz + (bz - lz) * e);
                            if (q == c || q == b) continue;
                            if (land.Bld[q] != 0 || land.StairCell[q] != 0 || land.Rock[q] != 0 || lands.Hidden(q) || sites.WaterAt(q) || land.Obj[q] != 0 || Math.Abs(land.Heights[q] - land.Heights[c]) > 1) ok = false;
                        }
                        if (ok) { found = true; fbx = bx; fbz = bz; fd = d; fwx = wx; fwz = wz; }
                    }
                if (!found) continue;
                double sc = TerraMath.JsHypot(p[0] - CamX(), p[1] - CamZ()) * .3 + fd * .4 + Rand();
                for (double st = .6; st <= 2.6; st += .5)
                {
                    int q = CellAt(p[0] + u0 * st, p[1] + u1 * st);
                    if (land.Bld[q] != 0) sc += 6; else if (land.Obj[q] == Flora.T_TREE) sc += 3; else if (land.Obj[q] != 0) sc += 1.5;
                }
                if (hrs != null)
                    foreach (var hh in hrs)
                        for (double st = 0; st <= 2.6; st += .45)
                            if (TerraMath.JsHypot(hh[0] - lx - u0 * st, hh[1] - lz - u1 * st) < .8) { sc += 8; break; }
                if (best == null || sc < best.Sc)
                    best = new Site { C = c, P = p, S = s, A = a, H = h, R = r, Lx = lx, Lz = lz, Sc = sc, Bx = fbx, Bz = fbz, Bd = fd, Wx = fwx, Wz = fwz };
            }
            if (best == null) { Why = "nosite"; return false; }
            int n = 5 + (int)Math.Floor(Rand() * 3);
            On = true; St = "emerge"; T = 0; C = best.C; Px = best.P[0]; Pz = best.P[1]; Base = land.CurY[best.C]; S = best.S; A = best.A; H = best.H; R = best.R; NDucks = n; if (land.Boles != null && land.Boles.Middle(C, S, H, out double mx, out double mz)) { Px += mx; Pz += mz; R = land.Boles.Bark(C, S, H, Math.Sin(A), Math.Cos(A)) + .004; }
            Path[0][0] = best.Lx; Path[0][1] = best.Lz; Path[1][0] = best.Bx; Path[1][1] = best.Bz; Path[2][0] = best.Bx + best.Wx * 1.6; Path[2][1] = best.Bz + best.Wz * 1.6;
            Tw = 2.4 + 1.2 * (n - 1) + 2.5; G = 1; Calls = 0; Jumps = 0; Landed = 0; Said = false;
            Len = 0;
            for (int i = 0; i + 1 < Path.Length; i++) Len += TerraMath.JsHypot(Path[i + 1][0] - Path[i][0], Path[i + 1][1] - Path[i][1]);
            double ax = Math.Sin(best.A), az = Math.Cos(best.A), px = Math.Cos(best.A), pz = -Math.Sin(best.A);
            K.Clear();
            for (int k = 0; k < n; k++)
            {
                int sd = k % 2 != 0 ? 1 : -1;
                var D = new Duck { Rot = best.A };
                D.Lk[0] = best.Lx + ax * (.1 + .05 * (k % 3)) + px * sd * (.06 + .025 * k); D.Lk[1] = best.Lz + az * (.1 + .05 * (k % 3)) + pz * sd * (.06 + .025 * k);
                D.Ck[0] = best.Lx + ax * (.08 + .05 * (k >> 1)) - px * sd * .06; D.Ck[1] = best.Lz + az * (.08 + .05 * (k >> 1)) - pz * sd * .06;
                K.Add(D);
            }
            M.X = best.Lx; M.Z = best.Lz; M.Y = 0; M.Rot = best.A; M.W = false;
            N++;
            return true;
        }

        // gglEnd()
        void End() { On = false; St = "off"; Cool = 200 + Rand() * 120; Hide(); }

        void Hide() { Shown = WingOn = false; NDrawn = 0; }

        static void Put(double[] o, double x, double y, double z, double rot, double pitch, double roll, double sc)
        {
            o[0] = x + TerraMath.Wdx(x, z); o[1] = y; o[2] = z + TerraMath.Wdz(x, z); o[3] = pitch; o[4] = rot; o[5] = roll; o[6] = Math.Max(.001, sc);
        }

        // updateGoldeneye264(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                if (Shown) Hide();
                if (!Ok() || (Cool -= dt) > 0) return;
                Cool = Start() ? 200 + Rand() * 120 : 20;
                return;
            }
            if (land.Obj[C] != Flora.T_TREE || lands.Hidden(C)) { End(); return; }
            bool near = TerraMath.JsHypot(Px - CamX(), Pz - CamZ()) < 11 && CamDist() < 38;
            double mo = ReducedMotion ? 0 : 1;
            T += dt; double tt = T;
            double a = A, ax = Math.Sin(a), az = Math.Cos(a), hx = Px + ax * R, hz = Pz + az * R, hy = Base + H, sm = Math.Max(0, (tt - Tw) * .32);
            St = tt < .6 ? "emerge" : tt < 1.6 ? "down" : tt < 2.4 ? "turn" : tt < Tw ? "jumps" : sm < Len + .8 ? "walk" : "fade";
            if (St == "fade") { G -= dt / 1.5; if (G <= 0) { End(); return; } }
            // the duck
            double msc = 1, pitch = 0, roll = 0; bool wing = false; double wa = 0;
            if (tt < .6)
            {
                double e = tt / .6;
                M.X = hx + ax * .07 * e; M.Z = hz + az * .07 * e; M.Y = hy - .035; M.Rot = a; msc = .35 + .65 * TerraMath.SStep(0, .7, e); pitch = -.2 * (1 - e);
            }
            else if (tt < 1.6)
            {
                double e = (tt - .6) / 1, k = TerraMath.SStep(0, 1, e), x0 = hx + ax * .07, z0 = hz + az * .07;
                M.X = x0 + (Path[0][0] - x0) * k; M.Z = z0 + (Path[0][1] - z0) * k; M.Y = (hy - .035) * (1 - k) + land.StandY(M.X, M.Z) * k + .05 * Math.Sin(Math.PI * e);
                M.Rot = a; pitch = .25 * Math.Sin(Math.PI * e); wing = true; wa = mo != 0 ? Math.Sin(tt * 40) * .7 + .2 : .4;
            }
            else if (tt < Tw - .6)
            {
                M.X = Path[0][0]; M.Z = Path[0][1]; M.Y = land.StandY(M.X, M.Z);
                double d = a + Math.PI + .9 - M.Rot; d = Math.Atan2(Math.Sin(d), Math.Cos(d)); M.Rot += d * Math.Min(1, dt * 5);
                int cs = (int)Math.Floor((tt - 2.1) / 1.2);
                if (tt >= 2.1 && cs < NDucks && cs >= Calls) { Calls = cs + 1; if (near) { this.Beep(380, .1, .007, "square", 260); this.Beep(380, .1, .007, "square", 260, .16); } }
                if (tt >= 2.1 && ((tt - 2.1) % 1.2) < .3) pitch = -.15 * mo;
            }
            else
            {
                var P = At(sm); M.X = P[0]; M.Z = P[1];
                double d = P[2] - M.Rot; d = Math.Atan2(Math.Sin(d), Math.Cos(d)); M.Rot += d * Math.Min(1, dt * (sm > 0 ? 6 : 3));
                bool wq = sites.WaterAt(CellAt(M.X, M.Z));
                if (wq && !M.W) { M.W = true; Ripple?.Invoke(M.X, M.Z); }
                M.Y = wq ? WaterY() - .02 * SC : land.StandY(M.X, M.Z);
                if (!wq && sm > 0) roll = Math.Sin(tt * 9) * .12 * mo;
            }
            double g = Math.Max(0, G);
            Put(DuckAt, M.X, M.Y, M.Z, M.Rot, pitch, roll, SC * msc * g); Shown = true;
            WingOn = wing; WingA = wa;
            // the ducklings
            int n = 0;
            for (int k = 0; k < NDucks; k++)
            {
                var D = K[k]; double pk = 2.4 + 1.2 * k;
                if (tt < pk) continue;
                double v = tt - pk, sc = 1, dp = 0, dr = 0, rot = D.Rot;
                if (v < .55)
                {
                    D.X = hx + ax * .005; D.Z = hz + az * .005; D.Y = hy - .03; rot = a; sc = .75 * TerraMath.SStep(0, .2, v); dp = -.25 * Math.Sin(Math.PI * v / .55) * mo;
                    if (!D.Said && v > .1) { D.Said = true; if (near) this.Beep(2900, .06, .003, "sine", 3300); }
                }
                else if (v < 1.2)
                {
                    double e = (v - .55) / .65, x0 = hx + ax * .005, z0 = hz + az * .005;
                    D.X = x0 + (D.Lk[0] - x0) * e; D.Z = z0 + (D.Lk[1] - z0) * e;
                    double gy = land.StandY(D.X, D.Z);
                    D.Y = (hy - .03) + (gy - (hy - .03)) * e * e + .07 * Math.Sin(Math.PI * Math.Min(1, e * 1.4)) * (1 - e * .4);
                    rot = a; sc = .75 + .25 * TerraMath.SStep(0, .3, e); dp = Math.Sin(Math.PI * e) * 1.1 * mo; dr = Math.Sin(e * 12) * .4 * mo;
                    if (e > .02 && D.Jt != N) { D.Jt = N; Jumps++; }
                }
                else if (v < 1.5)
                {
                    double e = (v - 1.2) / .3;
                    D.X = D.Lk[0]; D.Z = D.Lk[1]; D.Y = land.StandY(D.X, D.Z) + Math.Abs(Math.Sin(Math.PI * 2 * e)) * .025 * (1 - e) * (mo != 0 ? mo : .3); rot = a;
                    if (!D.Land)
                    {
                        D.Land = true; Landed++; if (near) this.Beep(200, .04, .005, "triangle", 140);
                        if (!Said && near) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(JUMP_T, 3.4f); }
                    }
                }
                else
                {
                    double sk = sm - .11 * (k + 1) - .04, f = Math.Min(1, dt * (tt < Tw ? 2.5 : 5)), ox = D.X, oz = D.Z;
                    double[] tg = tt < Tw ? D.Ck : sk >= 0 ? At(sk) : Path[0];
                    D.X += (tg[0] - D.X) * f; D.Z += (tg[1] - D.Z) * f;
                    double vx = (D.X - ox) / Math.Max(dt, 1e-4), vz = (D.Z - oz) / Math.Max(dt, 1e-4), sp = TerraMath.JsHypot(vx, vz);
                    bool wq = sites.WaterAt(CellAt(D.X, D.Z));
                    if (sp > .04)
                    {
                        double d = Math.Atan2(vx, vz) - D.Rot; d = Math.Atan2(Math.Sin(d), Math.Cos(d)); D.Rot += d * Math.Min(1, dt * 10);
                        if (!wq) dr = Math.Sin(tt * 15 + k) * .16 * mo;
                    }
                    else { double d = Math.Atan2(M.X - D.X, M.Z - D.Z) - D.Rot; d = Math.Atan2(Math.Sin(d), Math.Cos(d)); D.Rot += d * Math.Min(1, dt * 4); }
                    rot = D.Rot;
                    if (wq && !D.W) { D.W = true; Ripple?.Invoke(D.X, D.Z); }
                    D.Y = wq ? WaterY() - .012 * DS : land.StandY(D.X, D.Z) + (sp > .04 && !wq ? Math.Abs(Math.Sin(tt * 15 + k)) * .008 * mo : 0);
                }
                D.Rot = rot;
                Put(DuckletAt[n++], D.X, D.Y, D.Z, rot, dp, dr, DS * sc * g);
            }
            NDrawn = n;
            double hs = Math.Max(.001, S * 1.8 * g * (tt < .3 ? TerraMath.SStep(0, .3, tt) : 1)), hx2 = hx + ax * .004, hz2 = hz + az * .004;
            HoleAt[0] = hx2 + TerraMath.Wdx(hx2, hz2); HoleAt[1] = hy; HoleAt[2] = hz2 + TerraMath.Wdz(hx2, hz2); HoleAt[3] = a; HoleAt[4] = hs;
        }
    }
}
