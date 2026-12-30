// The anthills at the forest edges (step U442), the prototype's updateAnthill163, in the meadow look. A cell can hold an
// anthill when it is open land with nothing on it (no building, plant, rock, path, water, stairs or bridge), not shore,
// with three to six trees among its eight neighbours (a forest edge), not within two cells of the bear's den or the
// badger's sett, and its hash(i·1.3 + 7, j·2.1 + 3) is under .14 (or it is the cell anthillHere() chose). Every 2 s the
// three such cells nearest the view in the 21 × 21 cells round it are kept; when they change, each gets a mound (sized
// .85 to 1.15 and turned by its hash, a little off the cell's middle), trails to its one or two nearest neighbouring tree
// trunks with eight ants each running back and forth (wiggling, some carrying a needle home), and seven ants crawling round
// the mound. The ants show by day (eve under .7) with the camera within 34 and no rain or storm over .4. The first time an
// anthill is within 8 of a close view (under 30) the chronicle notes it, with a message. The Unity world is always summer
// (seasonK.winter 0), so the winter's snow cap never shows: known. Looks only: not saved. Positions are on the grid; the
// drawing adds the ground's warp. Drawn: the mounds, ants and needles at their three.js matrices.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Anthills
    {
        public const string CHRON = "ant1";        // «У опушки заметили большой муравейник»
        public const string SEEN_T = "У опушки муравейник: по тропкам бегут муравьи";
        public const int MAX = 3, ANTS = 110;      // AH_A
        public sealed class Trail { public double Ax, Az, Bx, Bz, Len; }
        public sealed class Hill { public int C; public double X, Z, S, Ry, Gy; public List<Trail> Tr = new List<Trail>(); }
        // a trail ant (Tr 0 or 1: its place S along the trail, Dir, speed Sp) or one round the mound (Tr -1: angle A, speed W, height H)
        public sealed class Ant { public int M, Tr; public double S, Dir, Sp, Ph, A, W, H; }
        public Func<double> Rand;                  // Math.random
        public Func<double> Eve;                   // eve
        public Func<double> RainK;                 // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<int> Den, Sett;                // BR.den (the bear's den: not ported, -1) and BDG.c (the badger's sett)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // AH
        public double T;
        public string Key = "";
        public bool Said;
        public int Force = -1;
        public readonly List<Hill> List = new List<Hill>();
        public readonly List<Ant> Ants = new List<Ant>();   // ahAnts
        // drawn: NM mounds (dummy: Euler (0, ry, 0), scale s), NA ants and NN needles (Euler (0, yaw, 0)), as three.js matrices
        public int NM, NA, NN;
        public readonly double[][] MoundM = new double[MAX][], AntM = new double[ANTS][], NeedleM = new double[ANTS][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Folk folk; readonly Bear bear;

        public Anthills(LandShape land, Lands lands, Construction sites, Folk folk, Bear bear, int seed = 163)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.folk = folk; this.bear = bear;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < MAX; k++) MoundM[k] = new double[16];
            for (int k = 0; k < ANTS; k++) { AntM[k] = new double[16]; NeedleM[k] = new double[16]; }
        }

        // ahNear(q, i, j)
        bool Near(int q, int i, int j)
        {
            if (q < 0) return false;
            int a = q % land.W, b = q / land.W;
            return Math.Abs(a - i) <= 2 && Math.Abs(b - j) <= 2;
        }

        // ahCell(c) (the seasonal piece by the hall, decC, is not ported)
        public bool Cell(int c)
        {
            int n = bear.TreeN(c), i = c % land.W, j = c / land.W;
            if (Near(Den != null ? Den() : -1, i, j) || Near(Sett != null ? Sett() : -1, i, j)) return false;
            return !land.Cold(c) && !land.Hot(c) && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.Obj[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0 && !sites.WaterAt(c) && land.StairCell[c] == 0
                   && land.BridgeAt[c] == 0 && !lands.Hidden(c) && !folk.IsShore(c) && n >= 3 && n <= 6;
        }

        // step U1147: in the scene a mound lies on level ground and beside the trees. The page put it near the middle of its cell, whatever was there: on a brow it hung over the edge with one side, and an olive of the headland's garden
        // grew out of its top. It goes to the nearest place in the cell where all of its foot rests; a cell without such a place has none
        public bool Settled; const double FOOT = .40, RISE = .055, SEEK = .12;
        public bool Rests(double x, double z, double s)
        {
            double r = FOOT * s, y = land.StandY(x, z); for (int k = 0; k < 12; k++) { double a = k * Math.PI / 6, u = x + Math.Sin(a) * r, v = z + Math.Cos(a) * r; int i = (int)Math.Floor(u), j = (int)Math.Floor(v); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); if (Math.Abs(land.StandY(u, v) - y) > RISE || land.Garden != null && land.Garden[c] || land.Yard(c) || land.Bld[c] != 0 || sites.WaterAt(c)) return false; }
            int ci = (int)Math.Floor(x), cj = (int)Math.Floor(z); for (int j = cj - 1; j <= cj + 1; j++) for (int i = ci - 1; i <= ci + 1; i++) if (land.Inb(i, j) && land.Obj[land.Idx(i, j)] != 0) { var p = TrunkAt(land.Idx(i, j)); if (TerraMath.JsHypot(p[0] - x, p[1] - z) < r + .10) return false; } return true;
        }
        static readonly (int a, int b)[] ROUND = Enumerable.Range(0, 49).Select(k => (a: k % 7 - 3, b: k / 7 - 3)).OrderBy(q => q.a * q.a + q.b * q.b).ToArray();
        bool Settle(int c, double s, ref double x, ref double z)
        {
            if (land.Garden != null && land.Garden[c] || land.Yard(c)) return false; foreach (var (a, b) in ROUND) { double u = x + a * SEEK, v = z + b * SEEK; if ((int)Math.Floor(u) == c % land.W && (int)Math.Floor(v) == c / land.W && Rests(u, v, s)) { x = u; z = v; return true; } } return false;
        }
        double[] Middle(int c)
        {
            int i = c % land.W, j = c / land.W; double x = i + .5 + (TerraMath.Hash(i + 3, j + 11) - .5) * .24, z = j + .5 + (TerraMath.Hash(j + 5, i + 2) - .5) * .24, s = .85 + TerraMath.Hash(i + 17, j + 5) * .3; return !Settled || Settle(c, s, ref x, ref z) ? new[] { x, z, s } : null;
        }

        // trunkAt(c): the trunk's foot x, z
        double[] TrunkAt(int c)
        {
            int i = c % land.W, j = c / land.W;
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1);
            return new[] { land.StandX(i, j, r1), land.StandZ(i, j, r2) };
        }

        // ahScan(): the three nearest (a stable sort, as the page's); new mounds, trails and ants when they change
        public void Scan()
        {
            var L = new List<KeyValuePair<int, double>>();
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            for (int j = cj - 10; j <= cj + 10; j++)
                for (int i = ci - 10; i <= ci + 10; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if ((c == Force || TerraMath.Hash(i * 1.3 + 7, j * 2.1 + 3) < .14) && Cell(c) && (!Settled || Middle(c) != null)) L.Add(new KeyValuePair<int, double>(c, TerraMath.JsHypot(i + .5 - CamX(), j + .5 - CamZ())));
                }
            var C = L.OrderBy(p => p.Value).Take(MAX).Select(p => p.Key).ToList();
            string key = string.Join(",", C);
            if (key == Key) return;
            Key = key; Ants.Clear(); List.Clear();
            foreach (int c in C)
            {
                int i = c % land.W, j = c / land.W;
                var at = Middle(c); double x = at[0], z = at[1], s = at[2];
                var T2 = new List<double[]>();
                for (int y = j - 1; y <= j + 1; y++)
                    for (int q = i - 1; q <= i + 1; q++)
                        if ((q != i || y != j) && land.Inb(q, y) && land.Obj[land.Idx(q, y)] == Flora.T_TREE)
                        {
                            var p = TrunkAt(land.Idx(q, y)); T2.Add(new[] { p[0], p[1], TerraMath.JsHypot(p[0] - x, p[1] - z) });
                        }
                var h = new Hill { C = c, X = x, Z = z, S = s, Ry = TerraMath.Hash(i + 29, j + 31) * 6.28 };
                foreach (var p in T2.OrderBy(p => p[2]).Take(2))
                {
                    double dx = p[0] - x, dz = p[1] - z, d = TerraMath.JsHypot(dx, dz);
                    if (d == 0) d = 1;
                    double ax = x + dx / d * .33 * s, az = z + dz / d * .33 * s, bx = p[0] - dx / d * .1, bz = p[1] - dz / d * .1;
                    h.Tr.Add(new Trail { Ax = ax, Az = az, Bx = bx, Bz = bz, Len = Math.Max(.2, TerraMath.JsHypot(bx - ax, bz - az)) });
                }
                List.Add(h);
            }
            for (int mi = 0; mi < List.Count; mi++)
            {
                for (int ti = 0; ti < List[mi].Tr.Count; ti++)
                    for (int k = 0; k < 8; k++)
                    {
                        double s = Rand(), dir = Rand() < .5 ? 1 : -1, sp = .1 + Rand() * .06, ph = Rand() * 6.28;
                        Ants.Add(new Ant { M = mi, Tr = ti, S = s, Dir = dir, Sp = sp, Ph = ph });
                    }
                for (int k = 0; k < 7; k++)
                {
                    double a = Rand() * 6.28, w = .4 + Rand() * .5; w *= Rand() < .5 ? 1 : -1;
                    double hh = .15 + Rand() * .6, ph = Rand() * 6.28;
                    Ants.Add(new Ant { M = mi, Tr = -1, A = a, W = w, H = hh, Ph = ph });
                }
            }
        }

        // anthillHere(): the nearest anthill cell in the 21 × 21 round the view, forced; -1 when there is none
        public int Here()
        {
            int best = -1; double bd = 1e9;
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            for (int j = cj - 10; j <= cj + 10; j++)
                for (int i = ci - 10; i <= ci + 10; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j); double d = TerraMath.JsHypot(i + .5 - CamX(), j + .5 - CamZ());
                    if (d < bd && Cell(c) && (!Settled || Middle(c) != null)) { bd = d; best = c; }
                }
            Force = best; T = 0; Key = "";
            return best;
        }

        // compose(position, the quaternion of Euler (0, yaw, 0), (s, s, s))
        static void Compose(double[] e, double px, double py, double pz, double yaw, double s)
        {
            double qy = Math.Sin(yaw / 2), qw = Math.Cos(yaw / 2), y2 = qy + qy, yy = qy * y2, wy = qw * y2;
            e[0] = (1 - yy) * s; e[1] = 0; e[2] = -wy * s; e[3] = 0;
            e[4] = 0; e[5] = s; e[6] = 0; e[7] = 0;
            e[8] = wy * s; e[9] = 0; e[10] = (1 - yy) * s; e[11] = 0;
            e[12] = px; e[13] = py; e[14] = pz; e[15] = 1;
        }

        // updateAnthill163(dt, t)
        public void Update(double dt, double t)
        {
            if ((T -= dt) <= 0) { T = 2; Scan(); }
            if (List.Count == 0) { NM = NA = NN = 0; return; }
            int n = 0;
            foreach (var m in List)
            {
                double gy = land.StandY(m.X, m.Z); m.Gy = gy;
                Compose(MoundM[n++], m.X + TerraMath.Wdx(m.X, m.Z), gy, m.Z + TerraMath.Wdz(m.X, m.Z), m.Ry, m.S);
            }
            NM = n;
            bool live = (Eve != null ? Eve() : 0) < .7 && CamDist() < 34 && !((RainK != null ? RainK() : 0) > .4);
            if (!live) { NA = NN = 0; return; }
            double rm = ReducedMotion ? .4 : 1; int a = 0, b = 0;
            foreach (var q in Ants)
            {
                var m = List[q.M]; double x, z, y, yaw;
                if (q.Tr >= 0)
                {
                    var tr = m.Tr[q.Tr];
                    q.S += q.Dir * q.Sp * dt * rm / tr.Len;
                    if (q.S > 1) { q.S = 1; q.Dir = -1; }
                    else if (q.S < 0) { q.S = 0; q.Dir = 1; }
                    double dx = (tr.Bx - tr.Ax) / tr.Len, dz = (tr.Bz - tr.Az) / tr.Len, wg = Math.Sin(q.S * tr.Len * 40 + q.Ph) * .018;
                    x = tr.Ax + (tr.Bx - tr.Ax) * q.S - dz * wg; z = tr.Az + (tr.Bz - tr.Az) * q.S + dx * wg; y = land.StandY(x, z) + .003; yaw = Math.Atan2(dx * q.Dir, dz * q.Dir);
                }
                else
                {
                    q.A += q.W * dt * rm * 1.5; q.H = Math.Max(.1, Math.Min(.85, q.H + Math.Sin(t * 1.3 + q.Ph) * dt * .15));
                    double r = .3 * m.S * (1 - q.H) + .012;
                    x = m.X + Math.Sin(q.A) * r; z = m.Z + Math.Cos(q.A) * r; y = m.Gy + q.H * .3 * m.S + .006; yaw = q.A + (q.W > 0 ? Math.PI / 2 : -Math.PI / 2);
                }
                if (a >= ANTS) break;
                var e = AntM[a++];
                Compose(e, x + TerraMath.Wdx(x, z), y, z + TerraMath.Wdz(x, z), yaw, 1);
                if (q.Tr >= 0 && q.Dir < 0 && q.Ph < 1.6) Array.Copy(e, NeedleM[b++], 16);
            }
            NA = a; NN = b;
            if (!Said && CamDist() < 30 && List.Exists(m => TerraMath.JsHypot(m.X - CamX(), m.Z - CamZ()) < 8))
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
        }
    }
}
