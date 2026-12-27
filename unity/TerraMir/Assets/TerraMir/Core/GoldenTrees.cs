// Golden trees (ipe) in bloom on the Far land (step U280), the prototype's updateIpe401 (IPE, ipeTree, ipeCrown, ipeGround, ipeSite,
// ipeBloom): while the Far land is open, before late evening (eve < .9) and the camera under 36, the group's middle within 15 of the
// view; they fade in and out. The group (looked for every 3 s while away, when there is none or the view is 15 away, and it has
// faded): two or three grown Far land trees within 9 of the view (the others within 3.5 of the first and 1.4 apart), on screen
// preferred, not the last group. 84 yellow flower clusters on each crown's upper part. Away 2–4 s, then the flowers open one
// after another over 6 s, the trees stay in full bloom 70–100 s while petals flutter down (1.6 a second a tree) and lie under them
// as a yellow carpet (at most 160, the oldest replaced), then everything fades over 8 s and 20–30 s later another group blooms. A
// felled tree loses its flowers. The chronicle and a message on the first full bloom near. Looks only, nothing is saved.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class GoldenTrees
    {
        public const string CHRON = "ipe401";       // «На Дальней земле зацвели золотые деревья ипе, и под ними лёг жёлтый ковёр из лепестков»
        public const string SEEN_T = "Зацвели золотые деревья";
        public const int FL = 84, FLOWERS = 260, PETALS = 48, CARPET = 160;
        public static readonly string[] STATES = { "away", "bloom", "full", "fade" };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0;
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // a tree of the group: its cell, size, flowers (each [x, y, z] on the crown, size, turn, when it opens) and crown (middle,
        // radii across and up, top)
        public sealed class GTree { public int C; public double Sc, X, Y, Z, Rx, Ry, Top; public double[][] Fl; }
        public sealed class Petal { public double X, Y, Z, Ph, Vy, Vx, Vz, Ry; }
        public sealed class Leaf { public double X, Y, Z, Ry, A; }

        // IPE
        public double K, Chk, T, Dur = 3, B;
        public double[] C;                          // the group's middle [x, z], kept after it fades
        public readonly List<GTree> Group = new List<GTree>();
        public List<int> Last = new List<int>();
        public int Sites, Fallen, Landed, Bad;
        public string Why = "", St = "away";
        public bool Said;
        public readonly List<Petal> Fall = new List<Petal>();
        public readonly List<Leaf> Carpet = new List<Leaf>();
        // drawn (YXZ, each [x, y, z, turn about y, then about x, then about z, size]): NFlower flowers at FlowerAt, NPetal falling petals
        // at PetalAt, NCarpet fallen ones at CarpetAt. As in the prototype the counts are cleared on fading out only while flowers show
        public int NFlower, NPetal, NCarpet;
        public readonly double[][] FlowerAt = new double[FLOWERS][], PetalAt = new double[PETALS][], CarpetAt = new double[CARPET][];
        readonly LandShape land; readonly Lands lands; readonly Toucans tcn;

        public GoldenTrees(LandShape land, Lands lands, Toucans tcn, int seed = 401)
        {
            this.land = land; this.lands = lands; this.tcn = tcn;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < FLOWERS; k++) FlowerAt[k] = new double[7];
            for (int k = 0; k < PETALS; k++) PetalAt[k] = new double[7];
            for (int k = 0; k < CARPET; k++) CarpetAt[k] = new double[7];
        }

        public bool Ok() => lands.LandOpen(5) && Eve() < .9 && CamDist() < 36;   // ipeOk

        // ipeTree(c)
        public GTree Make(int c)
        {
            int i = c % land.W, j = c / land.W;
            var g = new GTree { C = c, Sc = (.85 + TerraMath.Hash(i + 13, j + 29) * .4) * tcn.Grown(c), Fl = new double[FL][] };
            for (int k = 0; k < FL; k++)
            {
                double th = Math.Acos(1 - 1.55 * ((k + .5) / FL)), ph = k * 2.39996 + TerraMath.Hash(i + k, j) * .4, f = 1.02 + TerraMath.Hash(i * 3 + k, j * 5) * .06;
                if (land.Canopy != null)          // step U770: on the crown as it is drawn, wider and higher than the page's ball
                {
                    double up = 1 - 1.05 * ((k + .5) / FL), out1 = Math.Sqrt(1 - up * up); var p = land.Canopy.Skin(c, g.Sc, out1 * Math.Cos(ph), up, out1 * Math.Sin(ph)); if (k == 0) Crown(g);
                    if (p != null) { g.Fl[k] = new[] { (p[0] - g.X) / g.Rx, (p[1] - g.Y) / g.Ry, (p[2] - g.Z) / g.Rx, 1.1 + TerraMath.Hash(k + i * 7, j * 11 + k) * .5, ph, TerraMath.Hash(k * 13 + i, j + k * 3) }; continue; }
                }
                g.Fl[k] = new[] { Math.Sin(th) * Math.Cos(ph) * f, Math.Cos(th) * f, Math.Sin(th) * Math.Sin(ph) * f, .85 + TerraMath.Hash(k + i * 7, j * 11 + k) * .5, ph, TerraMath.Hash(k * 13 + i, j + k * 3) };
            }
            return g;
        }

        // ipeCrown(T): the crown from treeTop (the wind's sway included)
        public void Crown(GTree g)
        {
            var p = tcn.TopOf(g.C);                 // treeTop, .13 higher
            g.X = p[0]; g.Z = p[2]; g.Y = p[1] - .5 * g.Sc; g.Rx = .62 * g.Sc; g.Ry = .5 * g.Sc; g.Top = p[1];
        }

        // ipeGround(x, z): lifeGround68(c, 5, true) (free Far land, bushes and trees allowed), .03 above the sea
        public bool Ground(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j), o = land.Obj[c];
            return !land.Thorny(c) && land.Region[c] == 5 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0
                && (o == 0 || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY || o == Flora.T_TREE) && !lands.Hidden(c) && land.Underfoot(x, z) > WaterY() + .03;
        }

        // ipeSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            int w = land.W;
            var L = tcn.Trees(CamX(), CamZ(), 9); List<int> best = null; double bs = -1e9;
            foreach (int c in L)
            {
                if (Last.Contains(c)) continue;
                int i = c % w, j = c / w; var g = new List<int> { c };
                var near = tcn.Trees(i + .5, j + .5, 3.5).Where(a => a != c && !Last.Contains(a)).OrderBy(a => TerraMath.JsHypot(a % w - i, a / w - j)).ToList();   // a stable sort, as V8's
                foreach (int o in near)
                {
                    if (g.Count >= 3) break;
                    if (g.TrueForAll(u => TerraMath.JsHypot(u % w - o % w, u / w - o / w) >= 1.4)) g.Add(o);
                }
                if (g.Count < 2) continue;
                bool onScr = false;
                if (Project != null) { var v = Project(i + .5, (double)land.CurY[c] + 1, j + .5); onScr = v[2] < 1 && Math.Abs(v[0]) < .75 && Math.Abs(v[1]) < .7; }
                double sc = -TerraMath.JsHypot(i + .5 - CamX(), j + .5 - CamZ()) * .4 + (onScr ? 4 : 0) + g.Count * .8 + TerraMath.Hash(i + 401, j) * .3;
                if (sc > bs) { bs = sc; best = g; }
            }
            if (best == null) { Why = "notrees"; return false; }
            Group.Clear();
            foreach (int c in best) Group.Add(Make(c));
            foreach (var g in Group) Crown(g);
            double sx = 0, sz = 0;
            foreach (var g in Group) sx += g.X;
            foreach (var g in Group) sz += g.Z;
            C = new[] { sx / Group.Count, sz / Group.Count };
            K = 0; Sites++; St = "away"; T = 0; Dur = 2 + Rand() * 2; B = 0; Fall.Clear(); Carpet.Clear();
            return true;
        }

        // ipeBloom(): the flowers start to open
        public bool Bloom()
        {
            if (Group.Count == 0 || St != "away") return false;
            St = "bloom"; T = 0; Dur = 6;
            return true;
        }

        // updateIpe401(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok() && St == "away")
                {
                    bool far = C == null || TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) > 15;
                    if ((far || Group.Count == 0) && K < .01) Site();
                }
            }
            bool show = Ok() && C != null && Group.Count > 0 && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 15;
            K = C == null ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0)) { if (NFlower != 0) NFlower = NPetal = NCarpet = 0; return; }
            double m = ReducedMotion ? 0 : 1;
            T += d;
            Group.RemoveAll(g => land.Obj[g.C] != Flora.T_TREE || lands.Hidden(g.C));
            if (St == "away") { B = 0; if (Group.Count > 0 && T >= Dur) Bloom(); }
            else if (St == "bloom")
            {
                B = Math.Min(1, T / Dur);
                if (T >= Dur)
                {
                    St = "full"; T = 0; Dur = 70 + Rand() * 30;
                    if (!Said && CamDist() < 30 && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 12)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                    }
                }
            }
            else if (St == "full") { B = 1; if (T >= Dur) { St = "fade"; T = 0; Dur = 8; } }
            else if (St == "fade")
            {
                B = Math.Max(0, 1 - T / Dur);
                if (T >= Dur) { St = "away"; T = 0; Dur = 20 + Rand() * 10; Last = Group.Select(g => g.C).ToList(); Group.Clear(); Fall.Clear(); Carpet.Clear(); }
            }
            // falling petals
            if ((St == "full" || St == "bloom" && B > .6) && m != 0)
                foreach (var g in Group)
                    if (Rand() < 1.6 * d)
                    {
                        Crown(g); var f = g.Fl[(int)Math.Floor(Rand() * FL)];
                        Fall.Add(new Petal { X = g.X + f[0] * g.Rx, Y = g.Y + f[1] * g.Ry, Z = g.Z + f[2] * g.Rx, Ph = Rand() * 6.283, Vy = .32 + Rand() * .14, Vx = (Rand() - .5) * .16 + .06, Vz = (Rand() - .5) * .16 + .04, Ry = Rand() * 6.283 });
                        Fallen++;
                    }
            if (Fall.Count > PETALS) Fall.RemoveRange(0, Fall.Count - PETALS);
            int kept = 0;
            for (int i = 0; i < Fall.Count; i++)
            {
                var o = Fall[i];
                o.Ph += d * 2.6; o.X += (o.Vx + Math.Cos(o.Ph) * .18) * d; o.Z += (o.Vz + Math.Sin(o.Ph * .8) * .12) * d; o.Y -= o.Vy * d; o.Ry += d * 2;
                double gy = land.Underfoot(o.X, o.Z) + .012;
                if (o.Y > gy) { Fall[kept++] = o; continue; }
                if (St != "fade" && Ground(o.X, o.Z))
                {
                    Carpet.Add(new Leaf { X = o.X, Y = gy, Z = o.Z, Ry = o.Ry, A = 0 }); Landed++;
                    if (Carpet.Count > CARPET) Carpet.RemoveAt(0);
                }
            }
            Fall.RemoveRange(kept, Fall.Count - kept);
            int n = 0; double tilt = land.Canopy != null ? .4 : .5;
            foreach (var g in Group)
            {
                Crown(g);
                for (int k = 0; k < g.Fl.Length; k++)
                {
                    var f = g.Fl[k];
                    double bk = Math.Max(0, Math.Min(1, (St == "fade" ? B * 1.3 - f[5] * .3 : B * 1.6 - f[5] * .6) / .4 * 1)), sk = Math.Min(1, bk) * f[3] * K;
                    var r = FlowerAt[n++];
                    r[0] = g.X + f[0] * g.Rx; r[1] = g.Y + f[1] * g.Ry; r[2] = g.Z + f[2] * g.Rx; r[3] = f[4] + Math.Sin(t * 1.5 + k) * .08 * m; r[4] = f[2] * tilt; r[5] = -f[0] * tilt; r[6] = sk;
                }
            }
            NFlower = n;
            int q = 0;
            foreach (var o in Fall)
            {
                var r = PetalAt[q++];
                r[0] = o.X; r[1] = o.Y; r[2] = o.Z; r[3] = o.Ry; r[4] = Math.Sin(o.Ph) * .6; r[5] = Math.Cos(o.Ph) * .5; r[6] = K;
            }
            NPetal = q;
            q = 0;
            foreach (var o in Carpet)
            {
                o.A = Math.Min(1, o.A + d * 3);
                if (!Ground(o.X, o.Z)) Bad++;
                var r = CarpetAt[q++];
                r[0] = o.X; r[1] = o.Y; r[2] = o.Z; r[3] = o.Ry; r[4] = 0; r[5] = 0; r[6] = K * o.A * (St == "fade" ? B : 1);
            }
            NCarpet = q;
        }
    }
}
