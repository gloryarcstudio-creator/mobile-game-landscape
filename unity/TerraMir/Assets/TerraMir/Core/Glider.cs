// The flying squirrel (step U238), the prototype's updateGlider222, looks only: on the meadow look in the warm months, at dusk (eve
// .3 to .8), no rain or storm over .3, the camera within 40. 40 s in (then a try every 20 s; 200 s after a start) it picks a chain of
// grown trees within 8 of the view: a glide a to b needs trunks 1.8 to 3.6 apart, b not higher than a, no other tree within .45 of
// the line, no house or fog under it, the ground .12 below the line, and no tree in the next cell from b toward the camera (the trunk
// must show). The first tree is on the screen, with no tree in front of it; the nearest dozen are tried and the greedy chain of up to
// three glides with the best score wins (across the view reads best, a length near 2.6, near the view). It peeks out of a hollow on
// the camera side at .3 of the tree's size (2.4 s, looks round), runs up the trunk into the crown (1.6 s, the turn eased from head out
// to head up), hides (1 to 1.5 s), glides from the crown's edge (the broadleaf crown's four ellipsoids turned by the tree's yaw) to the
// trunk of b at .38 of its size on the side between a and the camera (dips 10% below and swoops up; the skin spread at the start,
// folded on landing), clings head up (1.4 s), runs up (1.1 s), hides .8 to 1.4 s and glides on, or is gone. The hollow shows while it
// runs. The chronicle and a message on the first landing near the view. Nothing is saved.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Glider : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U635
        public const string CHRON = "glider1";      // «В сумерках впервые пролетела белка-летяга»
        public const string GLIDE_T = "Белка-летяга перелетела с дерева на дерево";
        public const double SC = 2.2;               // LTG_SC
        const double EPS = 2.220446049250313e-16;   // Number.EPSILON
        // LTG_E: the broadleaf crown's ellipsoids (x, y, z of the centre, the radius across and up, all by the tree's size)
        static readonly double[][] CROWN =
        {
            new[] { 0, .92, 0, .432, .359 }, new[] { .24, .76, .08, .312, .259 }, new[] { -.232, .8, .096, .336, .279 }, new[] { .04, .792, -.24, .32, .266 },
        };
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // the meadow look; spring after .4, summer, autumn before .5; no winter
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // ltgTree(c)
        public sealed class Tree { public int C; public double X, Z, S, Y0, Wx, Wz; }
        // LTG.gl: where the glide leaves the crown (L), where it lands on the next trunk (P), its way, the side it lands on
        public sealed class Leg { public double Lx, Ly, Lz, Px, Py, Pz, Dx, Dz, Ox, Oz; public Tree A, B; }

        // LTG
        public string St = "off", Why = "";
        public double Cool = 40, U, Dur = 1, X, Y, Z, Wx, Wz, Ox, Oz = 1, Wg, Score;
        public int N, K, Tones;
        public bool Said;
        public readonly List<Tree> T = new List<Tree>();
        public Leg Gl;
        public int[] Chain;                         // LTG.dbg: the chain's cells
        // drawn: the squirrel while Shown at BodyAt [x, y, z (warped by the tree's place), the turn as the page's quaternion x, y, z,
        // w], size SC; its skin while WingOn, scaled WingS [x, z] on the body's; the hollow while HoleOn at HoleAt [x, y, z, turn],
        // size SC × .85
        public bool Shown, WingOn, HoleOn;
        public readonly double[] BodyAt = new double[7], WingS = new double[2], HoleAt = new double[4];
        readonly double[] qa = new double[4], qb = new double[4];   // ltgQa, ltgQb
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Squirrels sqs; readonly Nuthatch nh;

        public Glider(LandShape land, Lands lands, Folk folk, Squirrels sqs, Nuthatch nh, int seed = 222)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sqs = sqs; this.nh = nh;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // ltgOk()
        bool Ok()
        {
            double eve = Eve != null ? Eve() : 0;
            return Season() && eve > .3 && eve < .8 && !((WetK != null ? WetK() : 0) > .3) && CamDist() < 40;
        }

        // nbTree(c): a grown tree out of the fog, nobody's (the nuthatch's tree, the woodpecker's, the owl's, a squirrel's), not marked
        // for felling or promised to a woodcutter
        bool TreeOk(int c) => nh.TreeOk(c) && !nh.Taken(c) && folk.Mark[c] == 0 && !folk.Reserved.Contains(c);

        // nearCam(c)
        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        // ltgTrunk(s, h): the trunk's radius at height h
        static double Trunk(double s, double h) => s * .8 * (.15 - .075 * (h / s / .8 + .025) / 1.05);

        // ltgExit(c, dx, dz, hy): how far from the trunk, along dx, dz at height hy, the crown ends
        double Exit(int c, double dx, double dz, double hy)
        {
            var p = sqs.TrunkAt(c); int i = c % land.W, j = c / land.W;
            double yw = TerraMath.Hash(i + 13, j + 29) * 6.28, cs = Math.Cos(yw), sn = Math.Sin(yw), s = p[2], best = 0;
            foreach (var q in CROWN)
            {
                double ex = (q[0] * cs + q[2] * sn) * s, ez = (-q[0] * sn + q[2] * cs) * s, ey = q[1] * s, a = q[3] * s, b = q[4] * s, w = (hy - ey) / b, k = 1 - w * w;
                if (k <= 0) continue;
                double wx = -ex, wz = -ez, wd = wx * dx + wz * dz, disc = wd * wd - (wx * wx + wz * wz) + a * a * k;
                if (disc < 0) continue;
                double tt = -wd + Math.Sqrt(disc);
                if (tt > best) best = tt;
            }
            return best;
        }

        Tree MakeTree(int c)
        {
            var p = sqs.TrunkAt(c);
            return new Tree { C = c, X = p[0], Z = p[1], S = p[2], Y0 = land.CurY[c], Wx = TerraMath.Wdx(p[0], p[1]), Wz = TerraMath.Wdz(p[0], p[1]) };
        }

        // front(c, skip): a tree in the next cell from c toward the camera
        bool Front(int c, int skip, double px, double pz)
        {
            var p = sqs.TrunkAt(c); double d = TerraMath.JsHypot(px - p[0], pz - p[1]);
            if (d == 0) d = 1;
            int n1 = Guide.CellAt(land, p[0] + (px - p[0]) / d * 1.1, p[1] + (pz - p[1]) / d * 1.1);
            return n1 >= 0 && n1 != skip && land.Obj[n1] == Flora.T_TREE;
        }

        // edge(a, b): the glide's score, or -1 when it cannot be flown
        double Edge(int a, int b, double u0, double u1, double px, double pz)
        {
            if (a == b) return -1;
            var A = sqs.TrunkAt(a); var B = sqs.TrunkAt(b);
            double D = TerraMath.JsHypot(B[0] - A[0], B[1] - A[1]);
            if (D < 1.8 || D > 3.6 || land.CurY[b] > land.CurY[a] + .05) return -1;
            double dx = (B[0] - A[0]) / D, dz = (B[1] - A[1]) / D, yL = land.CurY[a] + .95 * A[2], yP = land.CurY[b] + .38 * B[2];
            for (double q = .5; q <= D - .3; q += .25)
            {
                double yl = yL + (yP - yL) * Math.Min(1.1, q / D * 1.1);
                for (int s = -1; s <= 1; s++)
                {
                    double lo = s * .45, x = A[0] + dx * q - dz * lo, z = A[1] + dz * q + dx * lo;
                    int c = Guide.CellAt(land, x, z);
                    if (c < 0) return -1;
                    if (c == a || c == b) continue;
                    if (land.Obj[c] == Flora.T_TREE || s == 0 && (land.Bld[c] != 0 || lands.Hidden(c))) return -1;
                    if (s == 0 && land.StandY(x, z) > yl - .12) return -1;
                }
            }
            if (Front(b, a, px, pz)) return -1;
            return Math.Abs(dx * u0 + dz * u1) * 2 + Math.Abs(D - 2.6) * .5;
        }

        // ltgChain(any): the best chain of trees, or null
        int[] FindChain(bool any)
        {
            double px = CamPX(), pz = CamPZ(), cx = CamX(), cz = CamZ(), ux = px - cx, uz = pz - cz, ul = TerraMath.JsHypot(ux, uz);
            if (ul == 0) ul = 1;
            double u0 = ux / ul, u1 = uz / ul;
            var Tl = sqs.Trees((int)Math.Floor(cx), (int)Math.Floor(cz), 8).FindAll(TreeOk);
            var S = Tl.Where(c =>
            {
                if (Front(c, -1, px, pz)) return false;
                if (any) return true;
                var p = sqs.TrunkAt(c);
                var v = Project(p[0] + TerraMath.Wdx(p[0], p[1]), land.CurY[c] + .4 * p[2], p[1] + TerraMath.Wdz(p[0], p[1]));
                return v[2] < 1 && Math.Abs(v[0]) < .8 && v[1] > -.7 && v[1] < .75;
            }).OrderBy(c => { var p = sqs.TrunkAt(c); return TerraMath.JsHypot(p[0] - cx, p[1] - cz); }).Take(12).ToList();   // a stable sort, as the page's
            int[] best = null; double bestSc = 0;
            foreach (int c0 in S)
            {
                var ch = new List<int> { c0 }; var p0 = sqs.TrunkAt(c0);
                double sc = TerraMath.JsHypot(p0[0] - cx, p0[1] - cz) * .3;
                while (ch.Count < 4)
                {
                    int a = ch[ch.Count - 1], bb = -1; double bk = 1e9;
                    foreach (int b in Tl)
                    {
                        if (ch.Contains(b)) continue;
                        double e = Edge(a, b, u0, u1, px, pz);
                        if (e < 0) continue;
                        var B = sqs.TrunkAt(b); double k = e + TerraMath.JsHypot(B[0] - cx, B[1] - cz) * .4;
                        if (k < bk) { bk = k; bb = b; }
                    }
                    if (bb < 0) break;
                    ch.Add(bb); sc += bk - 5;
                }
                if (ch.Count > 1 && (best == null || sc < bestSc)) { best = ch.ToArray(); bestSc = sc; }
            }
            Score = best != null ? bestSc : 0;
            return best;
        }

        // ltgStart(any)
        public bool Start(bool any)
        {
            Why = "";
            if (St != "off") { Why = "busy"; return false; }
            if (!any && !Ok()) { Why = "notok"; return false; }
            var ch = FindChain(any);
            if (ch == null) { Why = "nochain"; return false; }
            T.Clear();
            foreach (int c in ch) T.Add(MakeTree(c));
            var A = T[0]; double px = CamPX(), pz = CamPZ(), d = TerraMath.JsHypot(px - A.X, pz - A.Z);
            if (d == 0) d = 1;
            St = "peek"; N = 0; U = 0; Dur = 2.4; Ox = (px - A.X) / d; Oz = (pz - A.Z) / d; Wx = A.Wx; Wz = A.Wz; Gl = null; Wg = 0; Said = false; Chain = ch;
            K++;
            if (NearCam(A.C) && !ReducedMotion) { Tones += 2; this.Beep(2600, .06, .003, "sine", 3100); this.Beep(2900, .05, .0025, "sine", 3300, .12); }   // a squeak, twice
            return true;
        }

        // ltgEnd()
        void End() { St = "off"; Cool = 200 + Rand() * 80; Gl = null; Shown = WingOn = HoleOn = false; }

        void Next(string st, double dur) { St = st; U = 0; Dur = dur; }

        // ltgLeg(): the next glide; its time
        double MakeLeg()
        {
            Tree A = T[N], B = T[N + 1];
            double D = TerraMath.JsHypot(B.X - A.X, B.Z - A.Z), dx = (B.X - A.X) / D, dz = (B.Z - A.Z) / D, tE = Exit(A.C, dx, dz, .95 * A.S);
            if (tE < .15 * A.S) tE = .3 * A.S;
            double rb = Trunk(B.S, .38 * B.S) + .03, cx = CamPX() - B.X, cz = CamPZ() - B.Z, cl = TerraMath.JsHypot(cx, cz);
            if (cl == 0) cl = 1;
            double ox = -dx + cx / cl * 1.2, oz = -dz + cz / cl * 1.2, ol = TerraMath.JsHypot(ox, oz);
            if (ol == 0) ol = 1;
            ox /= ol; oz /= ol;
            Gl = new Leg { Lx = A.X + dx * tE, Ly = A.Y0 + .95 * A.S, Lz = A.Z + dz * tE, Px = B.X + ox * rb, Py = B.Y0 + .38 * B.S, Pz = B.Z + oz * rb, Dx = dx, Dz = dz, Ox = ox, Oz = oz, A = A, B = B };
            return Math.Max(1.1, Math.Min(2.4, (D - tE - rb) / 1.4));
        }

        // the glide's height curve: down 10% past the line, then up to the landing
        static double Fall(double e) => e < .82 ? 1.1 * Math.Pow(e / .82, 1.15) : 1.1 - .1 * TerraMath.SStep(.82, 1, e);

        // three.js Quaternion.setFromEuler, order YXZ
        public static void Euler(double x, double y, double z, double[] q)
        {
            double c1 = Math.Cos(x / 2), c2 = Math.Cos(y / 2), c3 = Math.Cos(z / 2), s1 = Math.Sin(x / 2), s2 = Math.Sin(y / 2), s3 = Math.Sin(z / 2);
            q[0] = s1 * c2 * c3 + c1 * s2 * s3;
            q[1] = c1 * s2 * c3 - s1 * c2 * s3;
            q[2] = c1 * c2 * s3 - s1 * s2 * c3;
            q[3] = c1 * c2 * c3 + s1 * s2 * s3;
        }

        // three.js q.copy(a).slerp(b, t), into q
        public static void Slerp(double[] a, double[] b, double t, double[] q)
        {
            double x = a[0], y = a[1], z = a[2], w = a[3];
            if (t == 0) { q[0] = x; q[1] = y; q[2] = z; q[3] = w; return; }
            if (t == 1) { q[0] = b[0]; q[1] = b[1]; q[2] = b[2]; q[3] = b[3]; return; }
            double ch = w * b[3] + x * b[0] + y * b[1] + z * b[2], qx, qy, qz, qw;
            if (ch < 0) { qw = -b[3]; qx = -b[0]; qy = -b[1]; qz = -b[2]; ch = -ch; }
            else { qw = b[3]; qx = b[0]; qy = b[1]; qz = b[2]; }
            if (ch >= 1.0) { q[0] = x; q[1] = y; q[2] = z; q[3] = w; return; }
            double sqr = 1.0 - ch * ch;
            if (sqr <= EPS)
            {
                double s = 1 - t;
                qw = s * w + t * qw; qx = s * x + t * qx; qy = s * y + t * qy; qz = s * z + t * qz;
                double l = Math.Sqrt(qx * qx + qy * qy + qz * qz + qw * qw);
                if (l == 0) { q[0] = 0; q[1] = 0; q[2] = 0; q[3] = 1; return; }
                l = 1 / l;
                q[0] = qx * l; q[1] = qy * l; q[2] = qz * l; q[3] = qw * l;
                return;
            }
            double sh = Math.Sqrt(sqr), half = Math.Atan2(sh, ch), ra = Math.Sin((1 - t) * half) / sh, rb = Math.Sin(t * half) / sh;
            q[3] = w * ra + qw * rb; q[0] = x * ra + qx * rb; q[1] = y * ra + qy * rb; q[2] = z * ra + qz * rb;
        }

        // updateGlider222(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                Shown = WingOn = HoleOn = false;
                if ((Cool -= dt) <= 0) { Cool = 20; if (Ok() && Start(false)) Cool = 200; }
                return;
            }
            foreach (var q in T)
                if (land.Obj[q.C] != Flora.T_TREE || lands.Hidden(q.C)) { End(); return; }
            U += dt;
            double e = Math.Min(1, U / Dur), m = ReducedMotion ? .4 : 1;
            var A0 = T[0]; double H0 = .3 * A0.S, r0 = Trunk(A0.S, H0), hx = A0.X + Ox * r0, hz = A0.Z + Oz * r0; land.Boles?.Cling(A0.C, A0.S, H0, r0, A0.X, A0.Z, ref hx, ref hz);
            double yaw = 0, pitch = 0, roll = 0, slerp = -1, wgT = 0;
            bool show = true;
            if (St == "peek")
            {
                double k = TerraMath.SStep(0, .6, U);
                X = hx + Ox * (-.035 + .05 * k); Z = hz + Oz * (-.035 + .05 * k); Y = A0.Y0 + H0 - .012; Wx = A0.Wx; Wz = A0.Wz;
                yaw = Math.Atan2(Ox, Oz) + (U > .8 ? .55 * Math.Sin((U - .8) * 2.6) * m : 0); pitch = -.15;
                if (e >= 1) Next("out", 1.6);
            }
            else if (St == "out")
            {
                double k = TerraMath.SStep(0, .3, e), h = H0 + (.62 * A0.S - H0) * TerraMath.SStep(.2, 1, e), r = Trunk(A0.S, h) + .022;
                X = A0.X + Ox * (r + .03 * (1 - k)); Z = A0.Z + Oz * (r + .03 * (1 - k)); Y = A0.Y0 + h; land.Boles?.Cling(A0.C, A0.S, h, r - .022, A0.X, A0.Z, ref X, ref Z);
                Euler(-.15, Math.Atan2(Ox, Oz), 0, qa); Euler(-Math.PI / 2, Math.Atan2(-Ox, -Oz), 0, qb); slerp = k;
                if (e >= 1) Next("hide", 1 + Rand() * .5);
            }
            else if (St == "hide")
            {
                show = false;
                if (e >= 1)
                {
                    double d = MakeLeg(); Next("glide", d);
                    if (NearCam(T[N].C) && !ReducedMotion) { Tones++; this.Beep(520, .35, .0025, "sine", 260); }   // the leap's whoosh
                }
            }
            else if (St == "glide")
            {
                var G = Gl; double f = Fall(e), drop = G.Ly - G.Py;
                X = G.Lx + (G.Px - G.Lx) * e; Z = G.Lz + (G.Pz - G.Lz) * e; Y = G.Ly - drop * f; Wx = G.A.Wx + (G.B.Wx - G.A.Wx) * e; Wz = G.A.Wz + (G.B.Wz - G.A.Wz) * e;
                double yb = Math.Min(Y - G.B.Y0, G.B.S); land.Boles?.Cling(G.B.C, G.B.S, yb, Trunk(G.B.S, .38 * G.B.S), G.B.X, G.B.Z, ref X, ref Z);
                double e2 = Math.Min(1, e + .03), f2 = Fall(e2), hd = TerraMath.JsHypot(G.Px - G.Lx, G.Pz - G.Lz) * .03;
                if (hd == 0) hd = .01;
                double sl = Math.Atan2(drop * (f2 - f), hd);
                yaw = Math.Atan2(G.Dx, G.Dz); pitch = e < .82 ? Math.Min(.5, sl * .6) : -1.4 * TerraMath.SStep(.82, 1, e); roll = Math.Sin(e * 7.5) * .06 * m; wgT = e < .95 ? 1 : 0;
                if (e >= 1)
                {
                    Next("land", 1.4); Ox = G.Ox; Oz = G.Oz; var B = G.B; Wx = B.Wx; Wz = B.Wz;
                    if (NearCam(B.C) && !ReducedMotion) { Tones++; this.Beep(170, .05, .006, "triangle", 120); }   // the claws on the bark
                    if (!Said && NearCam(B.C)) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(GLIDE_T, 3.2f); }
                }
            }
            else if (St == "land" || St == "up")
            {
                var B = T[N + 1]; bool land0 = St == "land";
                double h = land0 ? .38 * B.S : .38 * B.S + (.64 * B.S - .38 * B.S) * TerraMath.SStep(0, 1, e), r = Trunk(B.S, h) + .022;
                X = B.X + Ox * r; Z = B.Z + Oz * r; land.Boles?.Cling(B.C, B.S, h, r - .022, B.X, B.Z, ref X, ref Z); Y = B.Y0 + h + (land0 ? Math.Sin(U * 9) * .003 * m : 0);
                yaw = Math.Atan2(-Ox, -Oz); pitch = -Math.PI / 2; roll = land0 ? .35 * Math.Sin(U * 2.4) * TerraMath.SStep(.3, .6, U) * m : 0;
                if (e >= 1)
                {
                    if (land0) Next("up", 1.1);
                    else
                    {
                        N++;
                        if (N + 1 < T.Count) Next("hide", .8 + Rand() * .6);
                        else { End(); return; }
                    }
                }
            }
            Wg += (wgT - Wg) * Math.Min(1, dt * (wgT != 0 ? 9 : 6));
            if (show)
            {
                BodyAt[0] = X + Wx; BodyAt[1] = Y; BodyAt[2] = Z + Wz;
                var q = new double[4];
                if (slerp >= 0) Slerp(qa, qb, slerp, q); else Euler(pitch, yaw, roll, q);
                BodyAt[3] = q[0]; BodyAt[4] = q[1]; BodyAt[5] = q[2]; BodyAt[6] = q[3];
                Shown = true;
                WingOn = Wg > .03;
                if (WingOn) { WingS[0] = .25 + .75 * Wg; WingS[1] = .6 + .4 * Wg; }
            }
            else Shown = WingOn = false;
            HoleAt[0] = hx + Ox * -.003 + A0.Wx; HoleAt[1] = A0.Y0 + H0; HoleAt[2] = hz + Oz * -.003 + A0.Wz; HoleAt[3] = Math.Atan2(Ox, Oz);
            HoleOn = true;
        }
    }
}
