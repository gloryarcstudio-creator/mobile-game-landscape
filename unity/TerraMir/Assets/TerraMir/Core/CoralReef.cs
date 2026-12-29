// Corals and reef fish in the lagoon of the coral atoll (step U290), the prototype's updateKrl413 (KRL, krlLagoon, krlScan,
// krlPlaceCorals, krlPick, krlSchools, krlOk): the lagoon cells are land 8's shallow water (no bridge or building) well inside the
// atoll, looked at again every 4 s while land 8 is open. Corals: on each lagoon cell 2–3 clumps at hashed spots (branching, brain
// or fan), each in one of six colours, on the floor under the water; they show while the lagoon is within 60 of the view. Fish: two
// schools of 7 (yellow and blue) follow a leader swimming .45 a second toward random lagoon spots; each fish keeps its place round
// the leader with a slow wobble, turns toward where it goes and swims between the floor and the surface (hidden where that is under
// .05). The fish show while the camera is under 34 and the lagoon within 16 of the view; they fade in and out. The chronicle and a
// message when first seen near. Looks only, nothing is saved.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class CoralReef
    {
        public const string CHRON = "krl413";       // «В лагуне Кораллового атолла среди кораллов снуют стайки ярких рыбок»
        public const string SEEN_T = "В бухте у Дымной горы среди кораллов снуют яркие рыбки";
        public const int MAXC = 150, PH3 = 100;     // KRL_MAXC; the warm lands' first row
        public static readonly int[] COL = { 0xff7fa8, 0xff9a4a, 0xb27ad8, 0xffd34a, 0x4fd1c5, 0xff6b6b };   // KRL_COL
        public static readonly int[] FISH = { 0xffd23f, 0x3f8cff };   // KRL_FC
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.krlHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Fish { public double Ox, Oz, X, Z, Y, H, Ph; }
        public sealed class School { public double X, Z, Tx, Tz, Sc; public int Col; public readonly List<Fish> F = new List<Fish>(); }

        // KRL
        public double K, Chk;
        public double[] Lc = { 0, 0 };              // the lagoon's middle
        public List<int> Cells = new List<int>();
        public readonly List<School> S = new List<School>();
        public bool Said;
        // drawn: the corals of each kind (0 branching, 1 brain, 2 fan) while CoralsShown, NCoral[kind] of them at CoralAt[kind][n]
        // [x, y, z, turn, 0, size] in CoralCol[kind][n] (a colour); NFish fish at FishAt [x, y, z, turn, 0, size] in FishCol
        public bool CoralsShown;
        public readonly int[] NCoral = new int[3];
        public readonly double[][][] CoralAt = new double[3][][];
        public readonly int[][] CoralCol = new int[3][];
        public int NFish;
        public readonly double[][] FishAt = new double[14][];
        public readonly int[] FishCol = new int[14];
        readonly LandShape land; readonly Lands lands;

        public CoralReef(LandShape land, Lands lands, int seed = 413)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 3; k++) { CoralAt[k] = new double[MAXC][]; CoralCol[k] = new int[MAXC]; for (int n = 0; n < MAXC; n++) CoralAt[k][n] = new double[6]; }
            for (int k = 0; k < 14; k++) FishAt[k] = new double[6];
        }

        // landF(8, x, z): how far inside the atoll
        public static double LandF8(double x, double z) => 1 - TerraMath.JsHypot((x - 61.5) / 5.8, (z - 116) / 7) + (TerraMath.Fbm(x * .16 + 8 * 13.7, z * .16 + 8 * 5.3) - .5) * .34;

        // Step U672: the island U455 has no lagoon in its atoll (the middle is dry land), so the reef lies in the cove between the volcano
        // and the sand spit, the widest shallow water of the warm land. Null: the page's lagoon.
        public Func<int, bool> Bay;
        // Step U1105: the reef grows in heads (Core/Reefbeds), and the single corals are young ones round them. A head takes a cell for itself: the animals neither live there nor swim there (it is not one of the Cells)
        public bool Beds; public List<Reefbeds.Head> Heads = new List<Reefbeds.Head>();
        public Func<double, double, bool> Lived;                                        // whether somebody's home is there already (a clam, an anemone, the moray's rock): no young coral is drawn within it, though the animals still know the place
        public readonly List<double[]> Young = new List<double[]>();                    // x, z on the page's grid, y, kind, size: those the animals know, one of each three in the shallows
        public static bool Cove(LandShape land, int c)
        {
            int i = c % land.W, j = c / land.W;
            return i >= 34 && i <= 50 && j >= 121 && j <= 126 && (land.Region[c] == 7 || land.Region[c] == 0) && land.Heights[c] < 2;
        }

        // krlLagoon(c)
        public bool Lagoon(int c)
        {
            int w = land.W, i = c % w, j = c / w;
            if (Bay != null) return Bay(c) && land.BridgeAt[c] == 0 && land.Bld[c] == 0;
            return !land.Thorny(c) && land.Region[c] == 8 && land.Heights[c] < 2 && land.BridgeAt[c] == 0 && land.Bld[c] == 0 && LandF8(i + .5, j + .5) > .46;
        }

        // krlScan()
        public void Scan()
        {
            var a = new List<int>();
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++) { int c = land.Idx(i, j); if (Lagoon(c)) a.Add(c); }
            Cells = a;
            double sx = 0, sz = 0; int w = land.W;
            foreach (int c in a) { sx += c % w + .5; sz += Math.Floor((double)c / w) + .5; }
            Lc = a.Count > 0 ? new[] { sx / a.Count, sz / a.Count } : new double[] { 0, 0 };
            if (Beds) { Heads = Reefbeds.Lay(land, a); Cells = a.FindAll(c => !Heads.Exists(h => land.Idx((int)h.X, (int)h.Z) == c)); }
            PlaceCorals();
        }

        // krlPlaceCorals()
        void PlaceCorals()
        {
            NCoral[0] = NCoral[1] = NCoral[2] = 0; int w = land.W; if (Beds) { Grow(); return; }
            foreach (int c in Cells)
            {
                int i = c % w, j = c / w;
                for (int q = 0; q < 3; q++)
                {
                    double r = TerraMath.Hash(i * 3.1 + q * 7.7, j * 2.3 + q * 1.9);
                    if (q == 2 && r < .4) continue;
                    double x = i + .2 + .6 * TerraMath.Hash(i + q * 5.3, j * 1.7 + 3), z = j + .2 + .6 * TerraMath.Hash(i * 1.3 + 2, j + q * 4.1), y = land.SampleY(x, z);
                    if (y > LandShape.WATER - .05) continue;
                    int kind = r < .45 ? 0 : r < .75 ? 1 : 2;
                    if (NCoral[kind] >= MAXC) continue;
                    double sc = .8 + .5 * TerraMath.Hash(i + q, j * 3.3), ry = TerraMath.Hash(i * 7 + q, j) * 6.283;
                    var o = CoralAt[kind][NCoral[kind]]; o[0] = x + TerraMath.Wdx(x, z); o[1] = y - .01; o[2] = z + TerraMath.Wdz(x, z); o[3] = ry; o[4] = 0; o[5] = sc;
                    CoralCol[kind][NCoral[kind]] = COL[(int)Math.Floor(TerraMath.Hash(i * 2.9 + q * 3, j * 5.1) * COL.Length) % COL.Length];
                    NCoral[kind]++;
                }
            }
        }

        void Grow()
        {
            Young.Clear();
            void Put(double x, double z, double size, double seed, bool own = true)
            {
                double H(double n) => TerraMath.Hash(x * 7.3 + seed + n, z * 5.1 + n * 2.3); double y = land.SampleY(x, z), pick = H(3); int kind = pick < .5 ? 0 : pick < .8 ? 1 : 2, n = NCoral[kind]; if (y > LandShape.WATER - .30 || n >= MAXC) return; if (own) Young.Add(new[] { x, z, y, kind, size * (.75 + .5 * H(5)) }); if (Lived != null && Lived(x, z)) return;
                var o = CoralAt[kind][n]; o[0] = x + TerraMath.Wdx(x, z); o[1] = y - .01; o[2] = z + TerraMath.Wdz(x, z); o[3] = 6.283 * H(4); o[4] = 0; o[5] = size * (.75 + .5 * H(5)); CoralCol[kind][n] = COL[(int)(H(6) * COL.Length) % COL.Length]; NCoral[kind]++;
            }
            foreach (var h in Heads) for (int k = 0; k < Reefbeds.YOUNG; k++)
            {
                double a = 6.2832 * (k + .7 * TerraMath.Hash(h.X * 7.3 + k, h.Z)) / Reefbeds.YOUNG, r = Reefbeds.WIDE * h.Size * (1.02 + .38 * TerraMath.Hash(h.X, h.Z * 5.1 + k)); Put(h.X + r * Math.Cos(a), h.Z + r * Math.Sin(a), .85, k);
            }
            // in the shallows, where no head has room, three together here and there
            foreach (int c in Cells)
            {
                int i = c % land.W, j = c / land.W; double x = i + .3 + .4 * TerraMath.Hash(i * 2.3, j * 1.7), z = j + .3 + .4 * TerraMath.Hash(i * 1.3, j * 4.1), depth = LandShape.WATER - land.SampleY(x, z); if (depth < .3 || depth > 1.2) continue;
                for (int k = 0; k < 3; k++) { double a = 2.0944 * k + 6.283 * TerraMath.Hash(i, j * 7.7); Put(x + .085 * Math.Cos(a), z + .085 * Math.Sin(a), k == 0 ? 1.15 : .75, k * 3.3, k == 0); }
            }
        }

        // krlPick(): a random lagoon cell, or -1
        public int Pick() => Cells.Count > 0 ? Cells[(int)Math.Floor(Rand() * Cells.Count)] : -1;

        // krlSchools()
        public void Schools()
        {
            S.Clear(); int w = land.W;
            for (int s = 0; s < 2; s++)
            {
                int c = Pick(); double x = c % w + .5, z = Math.Floor((double)c / w) + .5;
                var sc = new School { X = x, Z = z, Tx = x, Tz = z, Col = FISH[s] };
                for (int q = 0; q < 7; q++)
                    sc.F.Add(new Fish { Ox = Math.Cos(q * .9 + s) * .16 * (1 + q % 3 * .4), Oz = Math.Sin(q * .9 + s) * .13 * (1 + q % 2 * .5), X = x, Z = z, Y = 0, H = 0, Ph = Rand() * 6.28 });
                S.Add(sc);
            }
        }

        public bool Ok() => lands.LandOpen(8) && CamDist() < 34 && Cells.Count > 0 && TerraMath.JsHypot(Lc[0] - CamX(), Lc[1] - CamZ()) < 16;   // krlOk

        // updateKrl413(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(8))
            {
                if (Cells.Count > 0 || NFish > 0) { Cells = new List<int>(); S.Clear(); K = 0; NCoral[0] = NCoral[1] = NCoral[2] = 0; NFish = 0; }
                CoralsShown = false;
                return;
            }
            if ((Chk -= d) <= 0)
            {
                Chk = 4; var was = Cells;
                Scan();
                if (!Cells.SequenceEqual(was) || S.Count == 0) Schools();
            }
            bool far = Cells.Count == 0 || TerraMath.JsHypot(Lc[0] - CamX(), Lc[1] - CamZ()) > 60;
            CoralsShown = !far;
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0)) { NFish = 0; return; }
            double kk = K, m = ReducedMotion ? 0 : 1; int n = 0, w = land.W;
            if (on && CamDist() < 24 && TerraMath.JsHypot(Lc[0] - CamX(), Lc[1] - CamZ()) < 10 && !Said)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
            foreach (var sc in S)
            {
                if (!Hold)
                {
                    double dx = sc.Tx - sc.X, dz = sc.Tz - sc.Z, L = TerraMath.JsHypot(dx, dz);
                    if (L < .15)
                    {
                        int c = Pick();
                        if (c >= 0) { sc.Tx = c % w + .2 + .6 * Rand(); sc.Tz = Math.Floor((double)c / w) + .2 + .6 * Rand(); }
                    }
                    else { double v = Math.Min(L, .45 * (1 + 2 * sc.Sc) * d * m); sc.X += dx / L * v; sc.Z += dz / L * v; }
                }
                foreach (var f in sc.F)
                {
                    double wb = Math.Sin(t * 1.3 + f.Ph) * .05 * m, sk = 1 + 2.4 * sc.Sc, gx = sc.X + f.Ox * sk + wb, gz = sc.Z + f.Oz * sk + Math.Cos(t * 1.1 + f.Ph) * .05 * m;
                    if (!Hold)
                    {
                        double ex = gx - f.X, ez = gz - f.Z, e = TerraMath.JsHypot(ex, ez);
                        if (e > .001)
                        {
                            double v = Math.Min(e, (.5 + e * 2) * d); f.X += ex / e * v; f.Z += ez / e * v;
                            double want = Math.Atan2(-ez, ex), dh = want - f.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); f.H += dh * Math.Min(1, d * 6);
                        }
                    }
                    double fl = land.SampleY(f.X, f.Z) + .06, top = LandShape.WATER - .07;
                    if (Beds) fl = Math.Max(fl, Math.Min(top - .09, fl + Reefbeds.Over(Heads, f.X, f.Z)));
                    if (top - fl < .05) continue;
                    double y = fl + (top - fl) * (.45 + .25 * Math.Sin(t * .7 + f.Ph) * m), fs = kk * (1.3 + .25 * Math.Sin(f.Ph));
                    var o = FishAt[n]; o[0] = f.X + TerraMath.Wdx(f.X, f.Z); o[1] = y; o[2] = f.Z + TerraMath.Wdz(f.X, f.Z); o[3] = f.H + Math.Sin(t * 9 + f.Ph) * .18 * m; o[4] = 0; o[5] = fs;
                    FishCol[n] = sc.Col; n++;
                }
            }
            NFish = n;
        }
    }
}
