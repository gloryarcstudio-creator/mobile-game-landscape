// The mountain brook of the Far land (step U261), the prototype's updateBrk353 (brkPath, brkBuild): while the Far land is open. The
// way: the cheapest walk over the Far land's cells (8 neighbours, never higher than the cell before, no buildings, bridges or stairs,
// trees cost more) from the highest free cell nearest the west peak (9.5, 86.5) down to the lake (23.5, 88.8), or to the nearest
// water when no way downhill reaches the lake. Its centre line is smoothed twice (Chaikin) and sampled every .12 on the ground; the
// ribbon .14 wide at the source and .34 at the mouth, its streaks scrolling down (the view's texture), foam where it drops steeply and
// at the mouth. Laid out again when the world changes (once the ground stops moving, or 1.5 s after it changed while it still moves),
// and when a building or a bridge comes onto it (checked every 3 s). With the camera under 22 and the brook within 3.5 of the view:
// the chronicle once and a soft plink every .18 to .63 s. Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Brook
    {
        public const string CHRON = "brk353";       // «На нагорье Дальней земли нашли горный ручей»
        public const int FN = 27;                   // BRK_FN: the foam puffs drawn
        public const double PX = 9.5, PZ = 86.5;    // the west peak
        public Func<double> Rand;                   // Math.random
        public Func<int> WorldV;                    // wv: goes up when the world changes
        public Func<bool> Busy;                     // active.size: the ground is still moving
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<string, bool> ChronOnce;
        public Action<double, double, double> Tone;  // tone(f, .09, vol, 'sine', end f): f, vol, end f

        // BRK353
        public int Wv = -2, Builds, Plinks, Tones;
        public double Pend, Chk, Len, Plink = 1, Near = 9;
        public List<int> Cells;                     // the way, source first, or null
        public List<double[]> Pts;                  // the samples [x, y, z] (warped), or null
        public List<double[]> Way;                  // step U891: the same on the grid [x, z] (Core/BrookBed)
        public readonly List<double[]> Foam = new List<double[]>();   // [x, y, z, size]
        // the ribbon while Shown: Pos [x, y, z] (warped) two per sample (left, right), Uv [u, v] the same, Ind three per triangle
        // (the prototype's order); MeshV goes up each time it is laid out; TexV the streaks' offset (the texture's v)
        public bool Shown;
        public double[] Pos = new double[0], Uv = new double[0];
        public int[] Ind = new int[0];
        public int MeshV;
        public double TexV;
        // the foam: NFoam puffs at FoamAt [x, y, z, turn about x, then about y (XYZ), size]
        public int NFoam;
        public readonly double[][] FoamAt = new double[FN][];
        readonly LandShape land; readonly Lands lands;

        public Brook(LandShape land, Lands lands, int seed = 353)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < FN; k++) FoamAt[k] = new double[6];
        }

        // (step U980: the houses of the neighbours are taken cells now, but the brook runs under the porches of their huts and shall go on doing so)
        bool House(int c) => land.Bld[c] != 0 && land.Bld[c] != LandShape.THEIRS;
        // whether its k-th point lies under a house of the neighbours: no bear stands there and no fish leaps
        public bool Under(int k) { TerraMath.Unwarp(Pts[k][0], Pts[k][2], out double x, out double z); int i = (int)Math.Floor(x), j = (int)Math.Floor(z); return land.Inb(i, j) && land.NeighbourAt(land.Idx(i, j)); }
        bool Housed(int x, int y) { for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) if (land.Inb(x + di, y + dj) && House(land.Idx(x + di, y + dj))) return true; return false; }

        double Shaded(int x, int y) { double sum = 0; for (int dj = -2; dj <= 2; dj++) for (int di = -2; di <= 2; di++) if (land.Inb(x + di, y + dj) && land.Obj[land.Idx(x + di, y + dj)] == Flora.T_TREE) sum += di * di + dj * dj < 3 ? 1.5 : .6; return sum; }

        // brkPath(lake)
        public List<int> Path(bool lake)
        {
            int n = land.N, w = land.W, src = -1, sh = -1;
            double sd = 1e9;
            for (int c = 0; c < n; c++)
            {
                if (land.Region[c] != 5 || land.Heights[c] < 4 || House(c) || land.BridgeAt[c] != 0 || land.StairCell[c] != 0 || lands.Hidden(c)) continue;
                int i = c % w, j = (c - i) / w;
                double d = TerraMath.JsHypot(i + .5 - PX, j + .5 - PZ); if (land.ArtRevision >= 455) d += Shaded(i, j);   // step U891: the spring lies in the open
                if (land.Heights[c] > sh || (land.Heights[c] == sh && d < sd)) { sh = land.Heights[c]; sd = d; src = c; }
            }
            if (src < 0) return null;
            var dist = new Dictionary<int, double> { { src, 0 } };
            var prev = new Dictionary<int, int>();
            var done = new HashSet<int>();
            var q = new List<int> { src };
            int end = -1;
            while (q.Count > 0)
            {
                int bi = 0;
                for (int k = 1; k < q.Count; k++) if (dist[q[k]] < dist[q[bi]]) bi = k;
                int c = q[bi];
                q[bi] = q[q.Count - 1]; q.RemoveAt(q.Count - 1);
                if (done.Contains(c)) continue;
                done.Add(c);
                int i = c % w, j = (c - i) / w;
                if (land.Heights[c] <= 1)
                {
                    if (!lake || TerraMath.JsHypot(i + .5 - Lotuses.LX, j + .5 - Lotuses.LZ) < 4) { end = c; break; }
                    continue;
                }
                for (int dx = -1; dx <= 1; dx++)
                    for (int dz = -1; dz <= 1; dz++)
                    {
                        if (dx == 0 && dz == 0) continue;
                        int x = i + dx, y = j + dz;
                        if (!land.Inb(x, y)) continue;
                        int e = land.Idx(x, y);
                        if (done.Contains(e) || land.Heights[e] > land.Heights[c]) continue;
                        if (land.Heights[e] > 1 && (land.Region[e] != 5 || House(e) || land.BridgeAt[e] != 0 || land.StairCell[e] != 0)) continue;
                        if (dx != 0 && dz != 0)
                        {
                            int a = land.Idx(i + dx, j), b = land.Idx(i, j + dz);
                            if (land.Heights[a] > land.Heights[c] || land.Heights[b] > land.Heights[c] || House(a) || House(b)) continue;
                        }
                        double nd = dist[c] + (dx != 0 && dz != 0 ? 1.41 : 1) + (land.Obj[e] == Flora.T_TREE ? 1.5 : 0) + (land.Heights[e] == land.Heights[c] ? .15 : 0); if (land.ArtRevision >= 455 && land.Heights[e] > 1) nd += (land.Path[e] != 0 ? 1.2 : 0) + (Housed(x, y) ? .9 : 0) + (land.Obj[e] == Flora.T_TREE ? 2 : 0) + Shaded(x, y) * .1;   // step U891: round the paths and the trees and not under the porches
                        if (nd < (dist.TryGetValue(e, out double de) ? de : 1e9)) { dist[e] = nd; prev[e] = c; q.Add(e); }
                    }
            }
            if (end < 0) return null;
            var l = new List<int> { end };
            while (l[0] != src) l.Insert(0, prev[l[0]]);
            return l;
        }

        // brkBuild()
        public void Build()
        {
            Builds++;
            var cells = Path(true) ?? Path(false);
            Cells = cells; Foam.Clear(); Pts = null;
            if (cells == null || cells.Count < 3) { Shown = false; return; }
            int w = land.W;
            var p = new List<double[]>();
            foreach (int c in cells) p.Add(new[] { c % w + .5, Math.Floor((double)c / w) + .5 });
            for (int r = 0; r < 2; r++)
            {
                var qq = new List<double[]> { p[0] };
                for (int k = 0; k < p.Count - 1; k++)
                {
                    var a = p[k]; var b = p[k + 1];
                    qq.Add(new[] { a[0] * .75 + b[0] * .25, a[1] * .75 + b[1] * .25 }); qq.Add(new[] { a[0] * .25 + b[0] * .75, a[1] * .25 + b[1] * .75 });
                }
                qq.Add(p[p.Count - 1]);
                p = qq;
            }
            var s = new List<double[]>();
            double acc = 0;
            for (int k = 0; k < p.Count - 1; k++)
            {
                var a = p[k]; var b = p[k + 1];
                double d = TerraMath.JsHypot(b[0] - a[0], b[1] - a[1]);
                while (acc <= d) { double u = d != 0 ? acc / d : 0; s.Add(new[] { a[0] + (b[0] - a[0]) * u, a[1] + (b[1] - a[1]) * u }); acc += .12; }
                acc -= d;
            }
            int n = s.Count;
            if (n < 3) { Shown = false; return; }
            var pos = new double[n * 6]; var uv = new double[n * 4]; var ind = new List<int>(); var ys = new double[n];
            double len = 0;
            for (int k = 0; k < n; k++)
            {
                var pt = s[k]; var a = s[Math.Max(0, k - 1)]; var b = s[Math.Min(n - 1, k + 1)];
                double tx = b[0] - a[0], tz = b[1] - a[1], tl = TerraMath.JsHypot(tx, tz);
                if (tl == 0) tl = 1;
                double nx = -tz / tl, nz = tx / tl;
                if (k > 0) len += TerraMath.JsHypot(pt[0] - s[k - 1][0], pt[1] - s[k - 1][1]);
                double hw = (.14 + .2 * k / (n - 1)) / 2;
                ys[k] = Math.Max(land.SampleY(pt[0], pt[1]) + .035, LandShape.WATER + .012);
                for (int sd = 0; sd < 2; sd++)
                {
                    double x = pt[0] + nx * hw * (sd != 0 ? 1 : -1), z = pt[1] + nz * hw * (sd != 0 ? 1 : -1);
                    int o = (k * 2 + sd) * 3;
                    pos[o] = x + TerraMath.Wdx(x, z); pos[o + 1] = Math.Max(land.SampleY(x, z) + .035, LandShape.WATER + .012); pos[o + 2] = z + TerraMath.Wdz(x, z);
                    uv[(k * 2 + sd) * 2] = sd; uv[(k * 2 + sd) * 2 + 1] = len / .7;
                }
                if (k < n - 1) ind.AddRange(new[] { k * 2, k * 2 + 1, k * 2 + 2, k * 2 + 1, k * 2 + 3, k * 2 + 2 });
            }
            for (int u = 0; u < 4; u++) Rand();   // new THREE.BufferGeometry() draws four for its uuid
            Pos = pos; Uv = uv; Ind = ind.ToArray(); Len = len; Shown = true; MeshV++;
            Pts = new List<double[]>(); Way = s;
            for (int k = 0; k < n; k++) Pts.Add(new[] { s[k][0] + TerraMath.Wdx(s[k][0], s[k][1]), ys[k], s[k][1] + TerraMath.Wdz(s[k][0], s[k][1]) });
            for (int k = 1; k < n - 1 && Foam.Count < 8; k++)
                if (ys[k - 1] - ys[k] > .06 && !(ys[k] - ys[k + 1] > .06)) Foam.Add(new[] { Pts[k][0], Pts[k][1], Pts[k][2], .7 });
            Foam.Add(new[] { Pts[n - 1][0], Pts[n - 1][1], Pts[n - 1][2], 1.2 });
            if (Foam.Count > 9) Foam.RemoveRange(0, Foam.Count - 9);
        }

        // updateBrk353(dt, t)
        public void Update(double dt, double t)
        {
            if (!lands.LandOpen(5)) { if (Shown) { Shown = false; NFoam = 0; } Wv = -2; return; }
            int wv = WorldV != null ? WorldV() : 0;
            if (Wv != wv)
            {
                Pend += dt;
                if (!(Busy != null && Busy())) { Wv = wv; Pend = 0; Build(); }
                else if (Pend > 1.5 && Pend - dt <= 1.5) Build();
            }
            else if ((Chk -= dt) <= 0)
            {
                Chk = 3;
                if (Cells != null && Cells.Exists(c => House(c) || land.BridgeAt[c] != 0)) Build();
            }
            if (!Shown) return;
            TexV = -(t * 1.25 % 1);
            int nf = 0;
            double near = 99;
            for (int q = 0; q < Foam.Count; q++)
            {
                var f = Foam[q];
                for (int e = 0; e < 3 && nf < FN; e++)
                {
                    double a = t * 2.2 + q * 1.7 + e * 2.1, r = .05 + .04 * e * f[3];
                    var o = FoamAt[nf++];
                    o[0] = f[0] + Math.Cos(a) * r; o[1] = f[1] + .02 + .025 * Math.Abs(Math.Sin(t * 5 + q + e)); o[2] = f[2] + Math.Sin(a) * r;
                    o[3] = a; o[4] = a * .6; o[5] = (.6 + .35 * Math.Sin(t * 4.3 + q * 2 + e)) * f[3];
                }
            }
            NFoam = nf;
            if (Pts != null && CamDist() < 22)
            {
                double cx = CamX(), cz = CamZ();
                for (int k = 0; k < Pts.Count; k += 4) { var p = Pts[k]; double d = TerraMath.JsHypot(p[0] - cx, p[2] - cz); if (d < near) near = d; }
            }
            Near = near;
            if (near < 3.5)
            {
                ChronOnce?.Invoke(CHRON);
                if ((Plink -= dt) <= 0)
                {
                    Plink = .18 + Rand() * .45; Plinks++;
                    double f = 900 + Rand() * 1300;
                    Tone?.Invoke(f, .0035 * (1 - near / 3.5), f * (.7 + Rand() * .5)); Tones++;
                }
            }
        }
    }
}
