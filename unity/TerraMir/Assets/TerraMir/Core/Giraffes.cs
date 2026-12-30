// A giraffe and her young at the warm land's forest edges (step U303), the prototype's updateGrf426 (GRF, grfGood, grfFar, grfEdge,
// grfPath, grfRoute, grfChain, grfSite, grfYoungSpot, grfOk, grfGo, grfTurn, grfStep, grfDraw): every 6 s while browsing the sites
// are checked: open flat ground cells of the warm land (no object) with a tree on one side and open ground on the other, kept 3 from
// the zebras' and the elephants' spots and 2.5 from the warm spring; in the order of a fixed hash, the first that starts a ring of
// three (or else two) such sites 2.5–5 apart (nearest 3.5 first) with clear paths both ways, straight or round one side. The giraffe
// (1.1 times true size) stands .15 back from the tree, faces it and browses 12–20 s (6 s at first), her neck leaning and her head
// nibbling at the crown while leaves flutter down, then walks .2 a second to the next site and turns to its tree. Her young (.62 of
// her) follows behind and browses beside her. Shown while land 7 is open, the view under 32 and the giraffe within 15 of it; they
// fade in and out. The chronicle and a message when first seen browsing near. Looks only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Giraffes
    {
        public const string CHRON = "grf426";       // «У опушки Тёплой земли жирафы объедают листья с деревьев»
        public const string SEEN_T = "Жирафы объедают листья с деревьев!";
        public const double SIZE = 1.1;             // GRF_S
        public const double BACK = .42, LEAN = .22;             // step U1163: so far from the middle of its cell it stands at an acacia at the most
        public const int NL = 16, PH3 = 100;        // grfF's count; the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.grfHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Browse, Walk, Turn }
        // a giraffe: place, heading, size, the neck's lean, the walk's phase, the head's place (x, height over the ground, z)
        public sealed class Beast { public double X, Z, H, S, Tilt = .3, Wph, Hx, Hy, Hz; }
        public sealed class Leaf { public double X, Y, Z, Ph, Age; }
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        static readonly double[][] NEAR4 = { new[] { .3, 0 }, new[] { -.3, 0 }, new[] { 0, .3 }, new[] { 0, -.3 } };
        static readonly double[] AROUND = { .8, -.8, 1.5, -1.5, 2.2, -2.2 };
        // the legs' places on the body and which way each swings (both legs of a side together: a pacing gait)
        public static readonly double[][] LEGS = { new[] { .12, .62, .06, 1 }, new[] { .12, .62, -.06, -1 }, new[] { -.12, .6, .06, 1 }, new[] { -.12, .6, -.06, -1 } };

        // GRF
        public double K, Chk, T = 6, Tt, Em;
        public int Sites, Cur, Browses, Walks;
        public bool Init, Said;
        public Doing St;
        public List<double[]> S = new List<double[]>();             // the sites [x, z, the way to the tree]
        public List<List<double[]>> R = new List<List<double[]>>(); // R[k]: the way from site k to the next, [x, z] points
        public readonly List<double[]> Route = new List<double[]>();
        public readonly Beast A = new Beast { S = SIZE }, Y = new Beast { S = SIZE * .62 };
        public readonly List<Leaf> Lf = new List<Leaf>();
        // drawn while Shown: the giraffe (0) and her young (1) at BodyAt [x, y, z, turn about y, 0, size], on each the neck and head
        // moved (.16, .74, 0) and turned NeckA about z, each leg moved (LEGS x, y, z) and swung LEGS sign × LegSw about z; NLeaf
        // leaves at LeafAt [x, y, z, turn about y, 0, size]
        public bool Shown;
        public int NLeaf;
        public readonly double[][] BodyAt = { new double[6], new double[6] }, LeafAt = new double[NL][];
        public readonly double[] NeckA = new double[2], LegSw = new double[2];
        readonly LandShape land; readonly Lands lands; readonly Elephants ele; readonly Zebras zbr; readonly WarmSpring spring;

        public Giraffes(LandShape land, Lands lands, Elephants ele, Zebras zbr, WarmSpring spring, int seed = 426)
        {
            this.land = land; this.lands = lands; this.ele = ele; this.zbr = zbr; this.spring = spring;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NL; k++) LeafAt[k] = new double[6];
        }

        // lifeGround68(c, 7)
        bool Life(int c)
        {
            int o = land.Obj[c];
            return !land.Thorny(c) && land.Region[c] == 7 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0
                && (o == 0 || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY) && !lands.Hidden(c);
        }

        // grfGood(x, z): open flat ground
        public bool Good(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            if (!Life(c) || land.Obj[c] != 0) return false;
            double y = land.Underfoot(x, z);
            foreach (var o in NEAR4) if (Math.Abs(land.Underfoot(x + o[0], z + o[1]) - y) > .08) return false;
            return true;
        }

        // grfFar(x, z)
        public bool Far(double x, double z)
        {
            if (zbr.Init && (TerraMath.JsHypot(x - zbr.A[0], z - zbr.A[1]) < 3 || TerraMath.JsHypot(x - zbr.B[0], z - zbr.B[1]) < 3)) return false;
            if (ele.Init && (TerraMath.JsHypot(x - ele.Hp[0], z - ele.Hp[1]) < 3 || TerraMath.JsHypot(x - ele.Sp[0], z - ele.Sp[1]) < 3)) return false;
            double tx = spring.C != null ? spring.C[0] : 36.5, tz = spring.C != null ? spring.C[1] : 115.5;
            return TerraMath.JsHypot(x - tx, z - tz) > 2.5;
        }

        // grfEdge(i, j): the spot .15 back from a tree on one side, facing it, or null
        double[] Edge(int i, int j)
        {
            double x = i + .5, z = j + .5;
            if (!Good(x, z) || !Far(x, z)) return null;
            foreach (var o in DIRS)
            {
                int a = o[0], b = o[1];
                if (!land.Inb(i + a, j + b) || land.Obj[land.Idx(i + a, j + b)] != Flora.T_TREE || land.Region[land.Idx(i + a, j + b)] != 7) continue;
                if (!Good(x - a, z - b)) continue;
                if (land.Climate != null && Acacias.On(land, land.Idx(i + a, j + b))) return Under(x, z, a, b); return new[] { x - a * .15, z - b * .15, Math.Atan2(b, a) };
            }
            return null;
        }

        // step U1163: the place at an acacia one cell on: so far from it that the giraffe's lips are in the leaves at the rim of its crown (Core/Canopy), and how far her neck leans for it
        double[] Under(double x, double z, int a, int b)
        {
            double back = BACK, lean = LEAN; var rim = land.Canopy?.Rim(land.Idx((int)Math.Floor(x) + a, (int)Math.Floor(z) + b), 1, Math.Atan2(-b, -a), .86);
            if (rim != null)
            {
                double up = (rim[1] - land.Underfoot(x, z)) / SIZE; for (lean = .10; lean < .80 && .19 * Math.Sin(-lean) + .62 * Math.Cos(lean) + .74 > up + .05; ) lean += .02;
                back = Math.Max(0, Math.Min(BACK, (x - rim[0]) * a + (z - rim[2]) * b + SIZE * (.19 * Math.Cos(lean) + .62 * Math.Sin(lean) + .16)));
            }
            return new[] { x - a * back, z - b * back, Math.Atan2(b, a), lean };
        }

        // grfPath(x0, z0, x1, z1): a clear walk in steps of .12
        public bool Path(double x0, double z0, double x1, double z1)
        {
            double d = TerraMath.JsHypot(x1 - x0, z1 - z0); int n = (int)Math.Ceiling(d / .12), pc = Guide.CellAt(land, x0, z0);
            for (int q = 1; q <= n; q++)
            {
                int c = Guide.CellAt(land, x0 + (x1 - x0) * q / n, z0 + (z1 - z0) * q / n);
                if (!Life(c) || Math.Abs(land.Heights[c] - land.Heights[pc]) > 1) return false;
                pc = c;
            }
            return true;
        }

        // grfRoute(a, b): straight, or round one side through a point beside the middle; null if neither
        List<double[]> Way(double[] a, double[] b)
        {
            if (Path(a[0], a[1], b[0], b[1])) return new List<double[]> { new[] { b[0], b[1] } };
            double mx = (a[0] + b[0]) / 2, mz = (a[1] + b[1]) / 2, L = TerraMath.JsHypot(b[0] - a[0], b[1] - a[1]);
            if (L == 0) L = 1;
            double px = -(b[1] - a[1]) / L, pz = (b[0] - a[0]) / L;
            foreach (double k in AROUND)
            {
                double x = mx + px * k, z = mz + pz * k;
                if (Good(x, z) && Path(a[0], a[1], x, z) && Path(x, z, b[0], b[1])) return new List<double[]> { new[] { x, z }, new[] { b[0], b[1] } };
            }
            return null;
        }

        // grfChain(C, A): up to three sites in a ring from A, and the ways between them
        void Chain(List<double[]> C, double[] a0, out List<double[]> s, out List<List<double[]>> r)
        {
            s = new List<double[]> { a0 }; r = new List<List<double[]>>();
            for (int n = 0; n < 2; n++)
            {
                var L = s[s.Count - 1]; double[] best = null; double bs = 1e9; List<double[]> br = null;
                foreach (var e in C)
                {
                    double dd = TerraMath.JsHypot(e[0] - L[0], e[1] - L[1]);
                    if (dd < 2.5 || dd > 5 || s.Exists(o => TerraMath.JsHypot(o[0] - e[0], o[1] - e[1]) < 2.5)) continue;
                    double q = Math.Abs(dd - 3.5);
                    if (q >= bs) continue;
                    var w = Way(L, e);
                    if (w == null || Way(e, L) == null) continue;
                    if (n == 1 && (Way(e, s[0]) == null || Way(s[0], e) == null)) continue;
                    bs = q; best = e; br = w;
                }
                if (best == null) break;
                r.Add(br); s.Add(best);
            }
            if (s.Count == 3) r.Add(Way(s[2], s[0])); else if (s.Count == 2) r.Add(Way(s[1], s[0]));
        }

        // grfSite()
        public bool Site()
        {
            Sites++;
            var c0 = new List<double[]>();
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 7) continue;
                    var e = Edge(i, j);
                    if (e != null) c0.Add(e);
                }
            // step U1163: they browsed at the edge of the jungle, their necks and heads in its crowns, and nobody saw them. Now by the acacias of the plains, if there are two such places a walk apart; better not behind the tree,
            // as the player looks at it
            if (land.Climate != null) { var plains = c0.FindAll(e => { var (a, b) = Tree(e); return Acacias.On(land, land.Idx((int)Math.Floor(e[0]) + a, (int)Math.Floor(e[1]) + b)); }); if (Settle(plains.FindAll(e => Tree(e).b < 1)) || Settle(plains)) return true; }
            return Settle(c0);
        }

        // from a place's cell to that of its tree
        static (int a, int b) Tree(double[] e) => ((int)Math.Round(Math.Cos(e[2])), (int)Math.Round(Math.Sin(e[2])));

        // the first of these places that starts a ring of three, or else of two
        bool Settle(List<double[]> c0)
        {
            if (c0.Count == 0) { Init = false; return false; }
            var C = c0.OrderBy(p => TerraMath.Hash(Math.Floor(p[0]) * 2.3, Math.Floor(p[1]) * 1.1)).ToList();   // a stable sort, as the prototype's
            List<double[]> s = new List<double[]>(); List<List<double[]>> r = new List<List<double[]>>();
            foreach (int need in new[] { 3, 2 })
            {
                foreach (var a0 in C)
                {
                    Chain(C, a0, out var ts, out var tr);
                    if (ts.Count >= need) { s = ts; r = tr; break; }
                }
                if (s.Count > 0) break;
            }
            if (s.Count < 2) { Init = false; return false; }
            S = s; R = r; Route.Clear(); Cur = 0; St = Doing.Browse; T = 6; Lf.Clear();
            A.X = S[0][0]; A.Z = S[0][1]; A.H = S[0][2];
            var sp = YoungSpot(); Y.X = sp[0]; Y.Z = sp[1]; Y.H = A.H; Init = true;
            return true;
        }

        // grfYoungSpot(): beside and a little behind her, else behind her
        double[] YoungSpot()
        {
            double fx = Math.Cos(A.H), fz = Math.Sin(A.H);
            foreach (int sg in new[] { 1, -1 })
            {
                double x = A.X - fz * .6 * sg - fx * .3, z = A.Z + fx * .6 * sg - fz * .3;
                if (Good(x, z)) return new[] { x, z };
            }
            return new[] { A.X - fx * .75, A.Z - fz * .75 };
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 32 && TerraMath.JsHypot(A.X - CamX(), A.Z - CamZ()) < 15;   // grfOk

        // grfGo(): off to the next site now
        public bool Go()
        {
            if (!Init || St != Doing.Browse) return false;
            St = Doing.Walk; Route.Clear(); foreach (var p in R[Cur]) Route.Add(new[] { p[0], p[1] });
            Cur = (Cur + 1) % S.Count; Walks++;
            return true;
        }

        // grfTurn(E, th, d)
        static double Turn(Beast e, double th, double d)
        {
            double dh = th - e.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); e.H += dh * Math.Min(1, d * 2.5);
            return Math.Abs(dh);
        }

        // grfStep(E, tx, tz, sp, d): true when there
        static bool Step(Beast e, double tx, double tz, double sp, double d)
        {
            double dx = tx - e.X, dz = tz - e.Z, L = TerraMath.JsHypot(dx, dz);
            if (L < .05) return true;
            if (Turn(e, Math.Atan2(dz, dx), d) < .6) { double v = Math.Min(L, sp * d); e.X += dx / L * v; e.Z += dz / L * v; e.Wph += v * 9 / e.S; }
            return false;
        }

        // grfDraw(E, n, K, walking, lean)
        void Draw(Beast e, int n, double kk, bool walking, double lean)
        {
            double s = e.S * kk, y = land.Underfoot(e.X, e.Z);
            var o = BodyAt[n]; o[0] = e.X; o[1] = y; o[2] = e.Z; o[3] = -e.H; o[4] = 0; o[5] = s;
            e.Tilt += (lean - e.Tilt) * .08; NeckA[n] = -e.Tilt;
            // the head: (.19, .62, 0) on the neck, through the body's matrix
            double c = Math.Cos(-e.Tilt), sn = Math.Sin(-e.Tilt), hx = .19 * c - .62 * sn + .16, hy = .19 * sn + .62 * c + .74;
            e.Hx = e.X + s * hx * Math.Cos(-e.H); e.Hy = s * hy; e.Hz = e.Z - s * hx * Math.Sin(-e.H);
            LegSw[n] = walking ? Math.Sin(e.Wph) * .32 : 0;
        }

        // updateGrf426(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7))
            {
                if (Init) { Init = false; K = 0; Lf.Clear(); Shown = false; NLeaf = 0; }
                return;
            }
            if ((Chk -= d) <= 0)
            {
                Chk = 6;
                if (!Init || (St == Doing.Browse && S.Exists(e => !Good(e[0], e[1])))) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; NLeaf = 0; return; }
            double kk = K, m = ReducedMotion ? 0 : 1; var T0 = S[Cur]; bool aw = false, yw = false;
            if (!Hold)
            {
                Tt += d * m; double dd = d * m;
                if (St == Doing.Browse)
                {
                    if ((T -= d) <= 0) Go();
                    else
                    {
                        Em += dd * .9;
                        while (Em >= 1)
                        {
                            Em--;
                            foreach (var e in new[] { A, Y })
                                if (Lf.Count < NL)
                                {
                                    var p = new Leaf { X = e.Hx + (Rand() - .5) * .15, Y = e.Hy + land.Underfoot(e.X, e.Z) + .05 };
                                    p.Z = e.Hz + (Rand() - .5) * .15; p.Ph = Rand() * 6.28;
                                    Lf.Add(p);
                                }
                        }
                        if (!Said && CamDist() < 24 && TerraMath.JsHypot(A.X - CamX(), A.Z - CamZ()) < 10)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                    }
                }
                else if (St == Doing.Walk)
                {
                    aw = true; var P = Route.Count > 0 ? Route[0] : T0;
                    if (Step(A, P[0], P[1], .2, dd)) { if (Route.Count > 1) Route.RemoveAt(0); else St = Doing.Turn; }
                }
                else if (St == Doing.Turn)
                {
                    if (Turn(A, T0[2], dd) < .08 || m == 0) { St = Doing.Browse; T = 12 + Rand() * 8; Browses++; }
                }
                var sp = St == Doing.Browse || St == Doing.Turn ? YoungSpot() : new[] { A.X - Math.Cos(A.H) * .8, A.Z - Math.Sin(A.H) * .8 };
                if (TerraMath.JsHypot(sp[0] - Y.X, sp[1] - Y.Z) > .06 && Good(sp[0], sp[1])) { yw = true; Step(Y, sp[0], sp[1], St == Doing.Walk ? .26 : .22, dd); }
                else Turn(Y, St == Doing.Walk ? A.H : T0[2], dd);
                foreach (var p in Lf) { p.Age += dd; p.Y -= .22 * dd; p.X += Math.Sin(p.Ph + p.Age * 3) * .12 * dd; p.Z += Math.Cos(p.Ph + p.Age * 2.5) * .12 * dd; }
                Lf.RemoveAll(p => !(p.Age < 6 && p.Y > land.Underfoot(p.X, p.Z) + .01));
            }
            else aw = St == Doing.Walk;
            double nib = St == Doing.Browse ? .05 * Math.Abs(Math.Sin(Tt * 2.2)) : 0;
            Draw(A, 0, kk, aw, St == Doing.Browse ? (T0.Length > 3 ? T0[3] : LEAN) + .06 * Math.Sin(Tt * .9) + nib : .45 + .05 * Math.Sin(A.Wph));
            Draw(Y, 1, kk, yw, !yw && St == Doing.Browse ? .25 + .06 * Math.Sin(Tt * 1.1 + 1) + nib : .5 + .05 * Math.Sin(Y.Wph));
            Shown = true;
            int n = 0;
            foreach (var p in Lf) { var o = LeafAt[n++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = p.Ph + p.Age * 2; o[4] = 0; o[5] = kk; }
            NLeaf = n;
        }
    }
}
