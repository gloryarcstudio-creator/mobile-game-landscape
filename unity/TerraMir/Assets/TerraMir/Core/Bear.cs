// The brown bear (step U178), the prototype's updateBear84 in the meadow look in summer. A few seconds in (3 s at first, 12 s
// on when there is nowhere to go, 50 to 100 s after it has gone) it comes out at a forest edge near the view: brSpot picks a
// free cell next to one to five trees, within 16 cells of the view's centre and on screen, whose region (free level cells next
// to trees, 4 or more cells from buildings and paths, 6 to about 60 of them) is big enough. It walks the region cell by cell
// (.32 a second), and at each stop sniffs the ground (2 to 3.5 s, its head down), rears up and growls (3.4 s), or walks on. Early
// in the summer (seasonPos() below 1.6) two cubs follow its trail. After 70 to 110 s it turns into the wood; if something is
// built or put on its cell it goes at once. The first time it is seen near the view, the chronicle notes it, with a message.
// Looks only. (As in the prototype, a leaving bear does not fade: each frame brings it back up by dt and the leaving takes .8 dt
// off, so it keeps walking off at .25 a second. The winter den, the waking in spring and the growls' sound are not ported.)
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Bear : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public const string CHRON = "bear1";
        public const string SEEN_T = "У опушки леса бродит медведь", SEEN_CUBS_T = "У опушки бродит медведица с медвежатами";
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };   // DIRS
        public Func<double> Rand;               // Math.random
        public Func<double> Phase;              // summerPhase325(): seasonPos() is 1 + it in summer
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<double, double, bool> Busy; // the wild boars are out within 8 of this point (step U179)
        public bool ReducedMotion;              // reducedMotion: no bob, no nodding
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // BR
        public string St = "off";               // off, walk, sniff, rear, leave
        public double T = 3, X, Z, Ry, Vis, Rear, Pitch, Life;
        public int Cur = -1, Goal = -1, Cubs;
        public HashSet<int> Set; public List<int> SetList;   // the region, and its cells in the order they were found
        public List<int> Path;
        public readonly List<double[]> Tr = new List<double[]>();   // its trail, 40 points at most
        public bool Said;
        public int Visits, Rears;               // brN, brRears
        // drawn: the bear, then its cubs: x, y, z, turn, size, rear, head down
        public int Shown;
        public readonly double[][] At = { new double[7], new double[7], new double[7] };
        readonly LandShape land; readonly Lands lands;

        public Bear(LandShape land, Lands lands, int seed = 178)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        static double Sq(double v) => v * v;

        bool NearCam(int c) => Math.Sqrt(Sq(c % land.W + .5 - CamX()) + Sq(c / land.W + .5 - CamZ())) < 12 && CamDist() < 40;

        // brTreeN(c): trees round the cell
        public int TreeN(int c)
        {
            int i = c % land.W, j = c / land.W, n = 0;
            for (int y = j - 1; y <= j + 1; y++)
                for (int x = i - 1; x <= i + 1; x++)
                    if ((x != i || y != j) && land.Inb(x, y) && land.Obj[land.Idx(x, y)] == Flora.T_TREE) n++;
            return n;
        }

        // brNearB(c): a building or a path within 4
        public bool NearB(int c)
        {
            int i = c % land.W, j = c / land.W;
            for (int y = j - 4; y <= j + 4; y++)
                for (int x = i - 4; x <= i + 4; x++)
                    if (land.Inb(x, y) && (land.Bld[land.Idx(x, y)] != 0 || land.Path[land.Idx(x, y)] != 0)) return true;
            return false;
        }

        // brCell(c, h): free ground (at level h, when given) by the trees, away from buildings and paths
        public bool Cell(int c, int h = -1) => !land.Warm(c) && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.Path[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && land.Heights[c] >= 2
            && (h < 0 || land.Heights[c] == h) && !lands.Hidden(c) && TreeN(c) > 0 && !NearB(c);

        // brRegion(a): such cells joined to a at its level, about 60 at most, in the order they were found
        public List<int> Region(int a)
        {
            int h = land.Heights[a]; var set = new HashSet<int> { a }; var q = new List<int> { a };
            for (int k = 0; k < q.Count && set.Count < 60; k++)
            {
                int c = q[k], i = c % land.W, j = c / land.W;
                for (int d = 0; d < 4; d++)
                {
                    int x = i + DX[d], y = j + DZ[d];
                    if (!land.Inb(x, y)) continue;
                    int n = land.Idx(x, y);
                    if (!set.Contains(n) && Cell(n, h)) { set.Add(n); q.Add(n); }
                }
            }
            return q;
        }

        // brPath(a, b, set): the shortest way through the set, without a, or null
        public List<int> Way(int a, int b, HashSet<int> set)
        {
            if (a == b) return new List<int> { b };
            var prev = new Dictionary<int, int> { [a] = -1 }; var q = new List<int> { a };
            for (int h = 0; h < q.Count; h++)
            {
                int c = q[h], i = c % land.W, j = c / land.W;
                for (int d = 0; d < 4; d++)
                {
                    int x = i + DX[d], y = j + DZ[d];
                    if (!land.Inb(x, y)) continue;
                    int n = land.Idx(x, y);
                    if (prev.ContainsKey(n) || !set.Contains(n)) continue;
                    prev[n] = c;
                    if (n == b)
                    {
                        var p = new List<int> { n }; int k = c;
                        while (k != a) { p.Add(k); k = prev[k]; }
                        p.Reverse(); return p;
                    }
                    q.Add(n);
                }
            }
            return null;
        }

        // brSpot(): a forest-edge cell on screen near the view whose region has 6 cells or more (12 tries), or -1
        public int Spot(Func<double> rand, out List<int> region)
        {
            region = null;
            var L = new List<int>(); double cx = CamX(), cz = CamZ();
            for (int j = (int)Math.Floor(cz) - 16; j <= cz + 16; j++)
                for (int i = (int)Math.Floor(cx) - 16; i <= cx + 16; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (Math.Sqrt(Sq(i + .5 - cx) + Sq(j + .5 - cz)) > 16) continue;
                    int tn = TreeN(c);
                    if (tn < 1 || tn > 5 || !Cell(c)) continue;
                    var v = Project != null ? Project(i + .5, LandShape.LevelY(land.Heights[c]) + .3, j + .5) : new double[3];
                    if (v[2] >= 1 || Math.Abs(v[0]) > .85 || Math.Abs(v[1]) > .85) continue;
                    L.Add(c);
                }
            for (int k = 0; k < 12 && L.Count > 0; k++)
            {
                int q = (int)Math.Floor(rand() * L.Count), c = L[q]; L.RemoveAt(q);
                var set = Region(c);
                if (set.Count >= 6) { region = set; return c; }
            }
            return -1;
        }

        void Place(int c, List<int> region)
        {
            Cur = c; SetList = region; Set = new HashSet<int>(region); X = c % land.W + .5; Z = c / land.W + .5; Path = null; Tr.Clear(); Rear = 0; Pitch = 0;
        }

        void Go(int c) { Goal = c; Path = Way(Cur, c, Set) ?? new List<int>(); }

        void Wander() => Go(SetList[(int)Math.Floor(Rand() * SetList.Count)]);

        // brStep(dt, sp): on along the way to a spot of its own in each cell; true when there
        bool Step(double dt, double sp)
        {
            if (Path == null || Path.Count == 0) return true;
            int c = Path[0], i = c % land.W, j = c / land.W;
            double tx = i + .5 + (TerraMath.Hash(i, j) - .5) * .3, tz = j + .5 + (TerraMath.Hash(j + 3, i) - .5) * .3, dx = tx - X, dz = tz - Z, d = Math.Sqrt(dx * dx + dz * dz);
            if (d < .05) { Cur = c; Path.RemoveAt(0); return Path.Count == 0; }
            double st = Math.Min(d, sp * dt); X += dx / d * st; Z += dz / d * st;
            double da = Math.Atan2(dx, dz) - Ry; da = Math.Atan2(Math.Sin(da), Math.Cos(da)); Ry += da * Math.Min(1, dt * 4);
            var L = Tr.Count > 0 ? Tr[Tr.Count - 1] : null;
            if (L == null || Math.Sqrt(Sq(X - L[0]) + Sq(Z - L[1])) > .04) { Tr.Add(new[] { X, Z }); if (Tr.Count > 40) Tr.RemoveAt(0); }
            return false;
        }

        void Put(int k, double x, double z, double ry, double sc, double rear, double pitch, double bob)
        {
            var P = At[k];
            P[0] = x; P[1] = land.Underfoot(x, z) + bob; P[2] = z; P[3] = ry; P[4] = sc; P[5] = rear; P[6] = pitch;
        }

        // updateBear84(dt, t)
        public void Update(double dt, double t)
        {
            if (St != "off" && St != "leave" && Set != null && (land.Obj[Cur] != 0 || land.Bld[Cur] != 0)) { St = "leave"; T = 1.2; }
            if (St == "off")
            {
                Vis = 0;
                if ((T -= dt) <= 0)
                {
                    int c = Spot(Rand, out var region);
                    if (c < 0 || Busy != null && Busy(c % land.W + .5, c / land.W + .5)) T = 12;
                    else
                    {
                        Place(c, region); St = "walk"; Life = 70 + Rand() * 40;
                        Cubs = 1 + (Phase != null ? Phase() : 0) < 1.6 ? 2 : 0;
                        Wander(); Visits++;
                    }
                }
            }
            else
            {
                bool done = St == "leave" ? false : Life <= 0;
                Life -= dt; Vis = Math.Min(1, Vis + dt);
                if (St == "walk")
                {
                    if (Step(dt, .32))
                    {
                        double r = Rand();
                        if (done) { St = "leave"; T = 1.6; }
                        else if (r < .35) { St = "sniff"; T = 2 + Rand() * 1.5; }
                        else if (r < .6) { St = "rear"; T = 3.4; Rears++; if (NearCam(Cur)) { this.Beep(96, .55, .035, "sawtooth", 70); this.Beep(122, .42, .02, "sawtooth", 84, .09); } }   // brGrowl()
                        else Wander();
                    }
                }
                else if (St == "sniff" || St == "rear") { if ((T -= dt) <= 0) { St = "walk"; Wander(); } }
                else if (St == "leave")
                {
                    Vis -= dt * .8; X += Math.Sin(Ry) * dt * .25; Z += Math.Cos(Ry) * dt * .25;
                    if (Vis <= 0) { St = "off"; T = 50 + Rand() * 50; Vis = 0; }
                }
                if (St == "walk" && !Said && Vis > .9 && NearCam(Cur))
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(Cubs != 0 ? SEEN_CUBS_T : SEEN_T, 3.4f);
                }
            }
            double rT = St == "rear" && T < 3.1 && T > .4 ? 1.05 : 0, pT = St == "sniff" ? .2 + (ReducedMotion ? 0 : Math.Sin(t * 5) * .06) : 0;
            Rear += (rT - Rear) * Math.Min(1, dt * 4); Pitch += (pT - Pitch) * Math.Min(1, dt * 5);
            if (St == "off" || Vis <= 0) { Shown = 0; return; }
            bool moving = St == "walk" || St == "leave";
            double bob = moving && !ReducedMotion ? Math.Abs(Math.Sin(t * 9)) * .012 : 0, sc = 1.12 * Math.Max(.01, Vis);
            int n = 0;
            Put(n++, X, Z, Ry, sc, Rear, Pitch, bob);
            for (int k = 1; k <= Cubs; k++)
            {
                int q = Math.Max(0, Tr.Count - 1 - k * 9), q2 = Math.Min(Tr.Count - 1, q + 2);
                var p = q < Tr.Count ? Tr[q] : new[] { X - Math.Sin(Ry) * .4 * k, Z - Math.Cos(Ry) * .4 * k };
                var p2 = q2 >= 0 ? Tr[q2] : new[] { X, Z };
                double ry = Math.Sqrt(Sq(p2[0] - p[0]) + Sq(p2[1] - p[1])) > .01 ? Math.Atan2(p2[0] - p[0], p2[1] - p[1]) : Ry;
                double cb = !ReducedMotion ? (St == "rear" || St == "sniff" ? Math.Abs(Math.Sin(t * 6 + k * 2)) * .03 : moving ? Math.Abs(Math.Sin(t * 12 + k)) * .01 : 0) : 0;
                Put(n++, p[0] + (k == 2 ? .06 : -.06), p[1], ry + (St == "rear" ? Math.Sin(t * 2 + k) * .5 : 0), sc * .48, 0, 0, cb);
            }
            Shown = n;
        }
    }
}
