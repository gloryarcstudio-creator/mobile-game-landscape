// A jay caching acorns (step U532), the prototype's updateJay142: in autumn (no seasons in the game: any time), by day (the evening
// under .4), not in rain or a storm, with the camera within 45, a jay comes to a tree within 6 cells of a point 2 cells in front of
// the view (one of the 12 nearest, in random order, with free ground on two sides and a free spot near it), 50 s in, then 150 to 240
// s after each visit (25 s when there is no tree). It flies in to the top (2.2 s), perches (1.2 s, an acorn in its beak), flies down
// to a free spot .6 to 1.1 from the tree on its level, mostly on the camera's side and away from a drop, digs with three pecks
// (earth flies), drops the acorn in, covers it with a fallen leaf and flies up again; after three caches it flies away. The leaves
// (up to six) stay 90 s and fade over 10. The first cache near the view goes into the chronicle, with a message. Looks only: the
// screeches are not ported, nothing is saved. Everything is given as three.js matrices (16 numbers, column by column, prototype
// coordinates).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class JayLeaf
    {
        public double X, Z, Ry, T, G;
    }

    public sealed class JayCache : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const string CHRON = "jay1";        // «Сойка впервые прятала жёлуди на зиму»
        public const string SAY = "Сойка прячет жёлуди на зиму";
        public const int LEAVES = 6;
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> RainK, StormK;          // weather.k while it rains / storms, else 0
        public Func<bool> Season;                   // autumn before the snow, not the sand or jungle look (null: yes)
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<int, bool> Taken;               // a tree another scene uses (the game only)
        public Action<double, double, double, double, double, double, double> Throw;   // an earth bit: x, y, z, vx, vy, vz, life (BB.dirt)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // JY
        public bool On, Said;
        public string St = "off", Why = "";
        public double U, X, Y, Z, A, Sx, Sy, Sz, Tx, Ty, Tz, Gx, Gz, Ag, Cool = 50;
        public int Tree = -1, Ac, N, Want = 3, Visits, Caches, Pk;
        public readonly List<JayLeaf> Leaves = new List<JayLeaf>();
        // drawn: the jay BirdM while Shown, its wings WingM while WingOn, the acorn AcornM while AcornOn, the leaves LeafM[0..NLeaf)
        public bool Shown, WingOn, AcornOn;
        public int NLeaf;
        public readonly double[] BirdM = new double[16], WingM = new double[16], AcornM = new double[16];
        public readonly double[][] LeafM = new double[LEAVES][];
        readonly LandShape land; readonly Lands lands; readonly Folk folk;

        public JayCache(LandShape land, Lands lands, Folk folk, int seed = 142)
        {
            this.land = land; this.lands = lands; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < LEAVES; k++) LeafM[k] = new double[16];
        }

        // jyWant()
        public bool Ok() => (Season == null || Season()) && (Eve != null ? Eve() : 0) < .4 && !((RainK != null ? RainK() : 0) > .3) && !((StormK != null ? StormK() : 0) > .2);

        double Grown(int c) => folk.GrowS != null && folk.GrowS[c] != 0 ? folk.GrowS[c] : 1;   // growS[c] || 1

        // treeTop(c)
        double[] TreeTop(int c)
        {
            int i = c % land.W, j = c / land.W;
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
            double x = land.StandX(i, j, r1), z = land.StandZ(i, j, r2), sc = (.85 + r3 * .4) * Grown(c);
            return new[] { x + TerraMath.Wdx(x, z), land.Treetop(c, sc), z + TerraMath.Wdz(x, z) };
        }

        // freeGround58(c)
        bool Free(int c) => !land.Warm(c) && land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0
                            && land.Rock[c] == 0 && !lands.Hidden(c);

        bool Low(int u, int v, int h0) => !land.Inb(u, v) || land.Heights[land.Idx(u, v)] < h0;

        // jyEdge(x, z, c, h0): not by a drop
        bool Edge(double x, double z, int c, int h0)
        {
            int i = c % land.W, j = c / land.W;
            double lx = x - i, lz = z - j;
            return !(lx < .28 && Low(i - 1, j, h0) || lx > .72 && Low(i + 1, j, h0) || lz < .28 && Low(i, j - 1, h0) || lz > .72 && Low(i, j + 1, h0));
        }

        // jySpot()
        bool Spot()
        {
            int i = Tree % land.W, j = Tree / land.W, h0 = land.Heights[Tree];
            double ca = Math.Atan2(CamPX() - i - .5, CamPZ() - j - .5);
            for (int k = 0; k < 20; k++)
            {
                double a = k < 12 ? ca + (Rand() - .5) * 2.4 : Rand() * 6.283, r = .6 + Rand() * .5, x = i + .5 + Math.Sin(a) * r, z = j + .5 + Math.Cos(a) * r;
                int c = Guide.CellAt(land, x, z);
                if (c >= 0 && Free(c) && land.Heights[c] == h0 && Edge(x, z, c, h0) && !Leaves.Exists(l => TerraMath.JsHypot(l.X - x, l.Z - z) < .25)
                    && !folk.People.Exists(f => TerraMath.JsHypot(f.X - x, f.Z - z) < .8)) { Gx = x; Gz = z; return true; }
            }
            return false;
        }

        // jyStart()
        bool Start()
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), dd = TerraMath.JsHypot(dx, dz);
            if (dd == 0) dd = 1;
            double px = CamX() + dx / dd * 2, pz = CamZ() + dz / dd * 2;
            const int R = 6;
            var L = new List<KeyValuePair<double, int>>();
            Why = "";
            for (int j = (int)Math.Floor(pz) - R; j <= (int)Math.Floor(pz) + R; j++)
                for (int i = (int)Math.Floor(px) - R; i <= (int)Math.Floor(px) + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Warm(c) || land.Obj[c] != Flora.T_TREE || lands.Hidden(c) || folk.Mark[c] != 0 || folk.Reserved.Contains(c) || Taken != null && Taken(c)) continue;
                    int open = 0;
                    foreach (var d in DIRS) if (land.Inb(i + d[0], j + d[1]) && Free(land.Idx(i + d[0], j + d[1]))) open++;
                    if (open < 2) continue;
                    L.Add(new KeyValuePair<double, int>(TerraMath.JsHypot(i + .5 - px, j + .5 - pz), c));
                }
            if (L.Count == 0) { Why = "no tree"; return false; }
            // a stable sort by distance, as the page's Array.sort, then the nearest 12 shuffled as the page's browser does
            var order = new int[L.Count];
            for (int k = 0; k < order.Length; k++) order[k] = k;
            Array.Sort(order, (p, q) => { int s = L[p].Key.CompareTo(L[q].Key); return s != 0 ? s : p.CompareTo(q); });
            var C = new List<int>();
            for (int k = 0; k < Math.Min(12, order.Length); k++) C.Add(L[order[k]].Value);
            TerraMath.CoinSort(C, Rand);
            int found = -1;
            foreach (int c in C) { Tree = c; if (Spot()) { found = c; break; } }
            if (found < 0) { Why = "no spot"; Tree = -1; return false; }
            var p0 = TreeTop(found);
            double a = Rand() * 6.283;
            On = true; St = "in"; U = 0; Tree = found; Tx = p0[0]; Ty = p0[1] + .06; Tz = p0[2];
            Sx = p0[0] + Math.Sin(a) * 4; Sy = p0[1] + 1.4; Sz = p0[2] + Math.Cos(a) * 4; X = p0[0]; Y = p0[1]; Z = p0[2]; A = a + Math.PI;
            Ac = 0; Ag = 0; N = 0; Want = 3; Pk = 0;
            Visits++;
            return true;
        }

        // jyGone()
        public void Gone() { On = false; St = "off"; Ac = 0; Shown = WingOn = AcornOn = false; }

        static double Sm(double k) { k = Math.Max(0, Math.Min(1, k)); return k * k * (3 - 2 * k); }

        // three.js compose with the Euler (pitch, yaw, 0) in the order YXZ and the scale (sx, sy, sz)
        static void Compose(double[] m, double x, double y, double z, double yaw, double pitch, double sx, double sy, double sz)
        {
            double a = Math.Cos(pitch), b = Math.Sin(pitch), c = Math.Cos(yaw), d = Math.Sin(yaw);
            m[0] = c * sx; m[1] = 0; m[2] = -d * sx; m[3] = 0;
            m[4] = d * b * sy; m[5] = a * sy; m[6] = c * b * sy; m[7] = 0;
            m[8] = a * d * sz; m[9] = -b * sz; m[10] = a * c * sz; m[11] = 0;
            m[12] = x; m[13] = y; m[14] = z; m[15] = 1;
        }

        // jyScreech()
        void Screech()
        {
            if (!(TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14 && CamDist() < 40)) return;
            this.Beep(980, .16, .01, "sawtooth", 720); this.Beep(1300, .12, .004, "square", 900, .02); this.Beep(900, .14, .008, "sawtooth", 680, .24);
        }

        // updateJay142(dt, t)
        public void Update(double dt, double t)
        {
            for (int q = Leaves.Count - 1; q >= 0; q--)
            {
                var l = Leaves[q]; l.T += dt;
                int c = Guide.CellAt(land, l.X, l.Z);
                if (l.T > 100 || land.Bld[c] != 0 || lands.Hidden(c)) Leaves.RemoveAt(q);
            }
            int nl = 0;
            foreach (var l in Leaves)
            {
                double g = Math.Min(1, l.G) * (l.T > 90 ? Math.Max(.02, 1 - (l.T - 90) / 10) : 1);
                Compose(LeafM[nl++], l.X, land.StandY(l.X, l.Z) + .003, l.Z, l.Ry, 0, g, g, g);
            }
            NLeaf = nl;
            if (!On)
            {
                Shown = WingOn = AcornOn = false;
                if (!Ok() || CamDist() > 45 || (Cool -= dt) > 0) return;
                Cool = 150 + Rand() * 90;
                if (!Start()) Cool = 25;
                return;
            }
            U += dt;
            double u = U, x = X, z = Z, y = Y, pitch = 0, yaw = A;
            bool fly = false;
            bool treeOk = land.Obj[Tree] == Flora.T_TREE && !lands.Hidden(Tree);
            if (!treeOk && St != "away") { St = "away"; U = 0; Sx = x; Sy = y; Sz = z; }
            if (St == "in" || St == "up")
            {
                double T = St == "in" ? 2.2 : 1.4, k = Sm(u / T);
                x = Sx + (Tx - Sx) * k; z = Sz + (Tz - Sz) * k; y = Sy + (Ty - Sy) * k + Math.Sin(Math.PI * k) * (St == "in" ? .3 : .2);
                yaw = Math.Atan2(Tx - Sx, Tz - Sz); fly = k < .97;
                if (u > T) { St = "perch"; U = 0; A = yaw; }
            }
            else if (St == "perch")
            {
                x = Tx; z = Tz; y = Ty; A += Math.Sin(t * .9) * dt * .5; yaw = A; pitch = Math.Sin(t * 2.5) * .05;
                if (u > .3 && u - dt <= .3 && N == 0) Screech();
                if (u > 1.2)
                {
                    if (!Ok() && N > 0 || !Spot()) { St = "away"; U = 0; Sx = x; Sy = y; Sz = z; }
                    else { Ac = 1; St = "down"; U = 0; Sx = x; Sy = y; Sz = z; }
                }
            }
            else if (St == "down")
            {
                double k = Sm(u / 1.4), gy = land.StandY(Gx, Gz) + .091;
                x = Sx + (Gx - Sx) * k; z = Sz + (Gz - Sz) * k; y = Sy + (gy - Sy) * k + Math.Sin(Math.PI * k) * .12;
                yaw = Math.Atan2(Gx - Sx, Gz - Sz); fly = k < .97;
                if (u > 1.4) { St = "dig"; U = 0; A = yaw; Pk = 0; }
            }
            else if (St == "dig")
            {
                x = Gx - Math.Sin(A) * .1; z = Gz - Math.Cos(A) * .1; y = land.StandY(x, z) + .091;
                double ph = (u % .5) / .5;
                pitch = ph < .5 ? .75 * Math.Sin(Math.PI * ph * 2) : 0;
                if (Math.Floor(u / .5) > Pk && Pk < 3)
                {
                    Pk++;
                    double a = A + Math.PI + (Rand() - .5) * 1.4;
                    Throw?.Invoke(Gx, land.StandY(Gx, Gz) + .02, Gz, Math.Sin(a) * .25, .6, Math.Cos(a) * .25, .9);
                }
                if (u > .9 && Ac == 1) { Ac = 2; Ag = 0; }
                if (Ac == 2) Ag = Math.Min(1, Ag + dt * 1.4);
                if (u > 1.6)
                {
                    St = "cover"; U = 0;
                    Leaves.Add(new JayLeaf { X = Gx, Z = Gz, Ry = Rand() * 6.283 });
                    if (Leaves.Count > LEAVES) Leaves.RemoveAt(0);
                }
            }
            else if (St == "cover")
            {
                x = Gx - Math.Sin(A) * .1; z = Gz - Math.Cos(A) * .1; y = land.StandY(x, z) + .091;
                pitch = u < .6 ? .5 * Math.Sin(Math.PI * u / .6) : 0;
                if (Leaves.Count > 0) Leaves[Leaves.Count - 1].G = Math.Min(1, u / .6);
                if (u > .6 && Ac != 0) Ac = 0;
                if (u > .9)
                {
                    N++; Caches++;
                    if (!Said && TerraMath.JsHypot(x - CamX(), z - CamZ()) < 14)
                    {
                        Said = true;
                        if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f);
                    }
                    Sx = x; Sy = y; Sz = z; U = 0;
                    if (N >= Want) { St = "away"; A = Rand() * 6.283; Screech(); } else St = "up";
                }
            }
            else
            {
                double k = Sm(u / 3);
                x = Sx + Math.Sin(A) * 8 * k; z = Sz + Math.Cos(A) * 8 * k; y = Sy + 3 * k; yaw = A; fly = true;
                if (u > 3) { Gone(); return; }
            }
            X = x; Y = y; Z = z;
            double p = fly ? -.1 : pitch;
            Compose(BirdM, x, y, z, yaw, p, 1.4, 1.4, 1.4); Shown = true;
            WingOn = fly;
            if (fly) { double w = 1.4 * (.3 + .7 * Math.Abs(Math.Sin(t * 16))); Compose(WingM, x, y, z, yaw, p, w, 1.4, 1.4); }
            AcornOn = Ac == 1 || Ac == 2;
            if (Ac == 1)
            {
                // in the beak: .024 up and .1 forward on the bird (at its size 1.4), turned a quarter about x, size 1.2
                double ly = .024 * 1.4, lz = .1 * 1.4, cp = Math.Cos(p), sp = Math.Sin(p);
                double vy = ly * cp - lz * sp, vz = ly * sp + lz * cp;
                Compose(AcornM, x + vz * Math.Sin(yaw), y + vy, z + vz * Math.Cos(yaw), yaw, p + Math.PI / 2, 1.2, 1.2, 1.2);
            }
            else if (Ac == 2) Compose(AcornM, Gx, land.StandY(Gx, Gz) + .016 - .03 * Ag, Gz, 0, 0, 1.4, 1.4, 1.4);
        }
    }
}
