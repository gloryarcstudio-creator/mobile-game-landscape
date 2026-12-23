// Market day (step U548), the prototype's updateBzr327 (BZR, bzrOk, bzrPick, bzrOpen): with a finished market (not a ruin, not
// hidden) within 18 of the view, now and then three stalls open round it for 100 s: copies of the prototype's fair stalls with pies,
// toys and honey (the seller is part of the stall). Not before late evening (eve under .6), not in rain or a storm over .2. Cells:
// 1 to 3 from the market's 2×2 footprint, at the market's height, free (no building, object, bridge, rock, stair or path, not hidden),
// not the two rows in front of its door, two apart from each other and with a free neighbour; nearest first, the back rows cost 6
// more, plus a little hash. At least two stalls or no market day. The stalls pop up over .6 s, face the market and shrink away at
// the end. A bell when it opens near the view (not ported), coins now and then (their random draws are kept). The first market day
// near the view goes in the chronicle, with a message. Every 40 to 70 s a try, 360 to 540 s after a market day (150 s at the start).
// The residents who come to buy: MarketBuyers (step U611). Not ported: the tap tip. Nothing is saved. The stalls are
// given as three.js matrices (16 numbers, column by column, prototype coordinates).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class MarketDay : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const double LEN = 100;               // BZR_LEN
        public const string CHRON = "bzr1";          // «У рынка впервые прошёл базарный день: торговцы разложили пироги, игрушки и мёд»
        public const string SAY = "У рынка базарный день: торговцы разложили товары";
        public Func<double> Rand;                    // Math.random
        public Func<double> Eve, WetK;               // eve; weather.k in rain or a storm, else 0
        public Func<bool> Buying;                       // whether a resident stands at a stall
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 35;
        public Func<int, bool> Busy;                 // a cell the earth tool is working on (op.cells), or the decor being placed
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // BZR
        public bool On, Said, Shown;
        public double T, Cool = 150, Coin = 4;
        public int B = -1, N;
        public readonly int[] C = { -1, -1, -1 };          // bzrC: the stalls' cells (pies, toys, honey)
        public readonly double[] Pop = new double[3];      // bzrPop
        public readonly bool[] Vis = new bool[3];          // BZR_M[k].visible
        public readonly double[][] M = { new double[16], new double[16], new double[16] };

        readonly LandShape land; readonly Lands lands; readonly Construction sites;
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };   // DIRS

        public MarketDay(LandShape land, Lands lands, Construction sites, int seed = 327)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        // bzrOk (no autumn fair in the game)
        public bool Ok() => (Eve != null ? Eve() : 0) < .6 && !((WetK != null ? WetK() : 0) > .2);

        // bzrCellOk
        bool CellOk(int c, Building b)
        {
            return c >= 0 && land.Heights[c] == land.Heights[land.Idx(b.I, b.J)] && land.Bld[c] == 0 && land.Obj[c] == 0 && land.BridgeAt[c] == 0 && land.Rock[c] == 0
                && land.StairCell[c] == 0 && land.Path[c] == 0 && !lands.Hidden(c) && !(Busy != null && Busy(c));
        }

        // bzrPick
        int Pick(Building b, int k)
        {
            int best = -1; double bs = 1e9;
            for (int j = b.J - 3; j <= b.J + 4; j++)
                for (int i = b.I - 3; i <= b.I + 4; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j), dx = Math.Max(Math.Max(b.I - i, 0), i - b.I - 1), dz = Math.Max(Math.Max(b.J - j, 0), j - b.J - 1), d = Math.Max(dx, dz);
                    if (d < 1 || !CellOk(c, b) || (j > b.J + 1 && dx == 0 && dz <= 2)) continue;
                    bool near = false;
                    for (int q = 0; q < 3; q++) { int o = C[q]; if (q != k && o >= 0 && Math.Max(Math.Abs(o % land.W - i), Math.Abs(o / land.W - j)) < 2) near = true; }
                    if (near) continue;
                    int free = 0;
                    for (int q = 0; q < 4; q++)
                    {
                        int x = i + DX[q], y = j + DZ[q];
                        if (land.Inb(x, y)) { int e = land.Idx(x, y); if (land.Heights[e] >= 2 && land.Bld[e] == 0 && land.Obj[e] == 0 && Array.IndexOf(C, e) < 0) free++; }
                    }
                    if (free == 0) continue;
                    double sc = d * 10 + (j > b.J + 1 ? 0 : 6) + TerraMath.Hash(i * 5 + k, j * 3) * 6;
                    if (sc < bs) { bs = sc; best = c; }
                }
            return best;
        }

        bool MarketOk(Building b, bool any) => b.T == "market" && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J)) && (any || TerraMath.JsHypot(b.I + 1 - CamX(), b.J + 1 - CamZ()) < 18);

        // bzrOpen
        public bool Open(bool any)
        {
            if (On) return false;
            if (!any && !Ok()) return false;
            var ms = new List<int>();
            for (int q = 0; q < sites.List.Count; q++) if (MarketOk(sites.List[q], any)) ms.Add(q);
            double D(int q) { var mb = sites.List[q]; return TerraMath.JsHypot(mb.I + 1 - CamX(), mb.J + 1 - CamZ()); }
            for (int a = 1; a < ms.Count; a++) { int v = ms[a], p = a - 1; while (p >= 0 && D(ms[p]) - D(v) > 0) { ms[p + 1] = ms[p]; p--; } ms[p + 1] = v; }   // stable, as JS sort
            foreach (int q in ms)
            {
                var b = sites.List[q];
                for (int k = 0; k < 3; k++) C[k] = -1;
                On = true;
                for (int k = 0; k < 3; k++) C[k] = Pick(b, k);
                int n = 0; foreach (int c in C) if (c >= 0) n++;
                if (n >= 2) { B = q; T = 0; Coin = 4; for (int k = 0; k < 3; k++) Pop[k] = 0; N++; if (NearCam(land.Idx(sites.List[q].I, sites.List[q].J))) for (int k = 0; k < 4; k++) this.Beep(1320, .22, .018, "triangle", 1290, k * .28); return true; }   // the bell
                On = false;
            }
            for (int k = 0; k < 3; k++) C[k] = -1;
            return false;
        }

        // bzrEnd
        public void End()
        {
            On = false; T = 0; Shown = false;
            for (int k = 0; k < 3; k++) { C[k] = -1; Vis[k] = false; }
        }

        public void Update(double dt, double t)
        {
            if (!On)
            {
                if ((Cool -= dt) <= 0) { Cool = 40 + Rand() * 30; if (Open(false)) Cool = 360 + Rand() * 180; }
                return;
            }
            var b = B >= 0 && B < sites.List.Count ? sites.List[B] : null;
            if (b == null || b.T != "market" || !b.Done || lands.Hidden(land.Idx(b.I, b.J))) { End(); return; }
            T += dt; bool closing = T > LEN;
            if (!Said && T > 1.5 && NearCam(land.Idx(b.I, b.J)) && CamDist() < 40)
            {
                Said = true;
                if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.4f);
            }
            if (!closing && (Coin -= dt) <= 0)
            {
                Coin = 6 + Rand() * 5;   // a coin chinks while someone buys
                if (Buying != null && Buying() && NearCam(land.Idx(b.I, b.J))) { this.Beep(2350, .05, .01, "triangle", 2200); this.Beep(2600, .06, .009, "triangle", 2450, .07); }
            }
            bool any = false;
            for (int k = 0; k < 3; k++)
            {
                int c = C[k];
                if (c < 0) { Vis[k] = false; continue; }
                if (!closing && !CellOk(c, b)) { C[k] = -1; Vis[k] = false; continue; }
                double x = c % land.W + .5, z = c / land.W + .5;
                double ry = Math.Floor(Math.Atan2(b.I + 1 - x, b.J + 1 - z) / (Math.PI / 2) + .5) * (Math.PI / 2);
                if (closing) Pop[k] = Math.Max(0, Pop[k] - dt / .6); else if (Pop[k] < 1) Pop[k] = Math.Min(1, Pop[k] + dt / .6);
                double e = Pop[k]; Vis[k] = e > .01;
                if (Vis[k])
                {
                    any = true; double q = e - 1;
                    double s = closing ? Math.Max(.01, e * e * (3 - 2 * e)) : Math.Max(.01, 1 + 2.2 * q * q * q + 1.2 * q * q);
                    double cs = Math.Cos(ry), sn = Math.Sin(ry); var m = M[k];
                    m[0] = cs * s; m[1] = 0; m[2] = -sn * s; m[3] = 0;
                    m[4] = 0; m[5] = s; m[6] = 0; m[7] = 0;
                    m[8] = sn * s; m[9] = 0; m[10] = cs * s; m[11] = 0;
                    m[12] = x + TerraMath.Wdx(x, z); m[13] = land.CurY[c]; m[14] = z + TerraMath.Wdz(x, z); m[15] = 1;
                }
            }
            Shown = any;
            if (closing && !any) End();
        }
    }
}
