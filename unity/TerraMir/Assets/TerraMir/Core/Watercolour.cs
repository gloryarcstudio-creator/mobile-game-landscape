// Step U1283: watercolour on a pencil drawing (Core/Sketches). Of each point is kept how much paint lies there, as what it takes away of the red, the green and the blue of the paper, so that a colour
// laid over another mixes with it as paint does, and much water lets the paper shine through. A touch on a region lets a wash run over it from the finger: paint gathers at its edge, stands in clouds and in
// the grain of the paper. Who draws the finger along paints a stroke, which stays within the region where it began. Every deed is written down in letters (`Saved`), and from them the whole picture is painted anew:
// so it is kept, taken back step by step, and painted small or large. Nothing depends on how quickly frames come.
using System;
using System.Collections.Generic;
using System.Text;

namespace TerraMir.Core
{
    public sealed class Watercolour
    {
        const float SPREADS = 1.63f;      // where the front of a wash is when it has settled everywhere, in parts of the way to the farthest point
        // the paints of the box
        public static readonly string[] PAINTS = { "Охра", "Солнечная", "Оранжевая", "Алая", "Розовая", "Фиолетовая", "Ультрамарин", "Голубая", "Бирюзовая", "Травяная", "Хвойная", "Коричневая", "Серая", "Персиковая" };
        public static readonly int[] HEX = { 0xdb9d34, 0xf8cf3a, 0xee8636, 0xd64336, 0xdd6290, 0x7b57a8, 0x3455a6, 0x54aede, 0x2c9f9a, 0x78ab3e, 0x2c6c4c, 0x85502f, 0x5d6675, 0xf3b48d };
        public const int WATER = 14;      // clear water: it takes paint away
        public static readonly double[] STRENGTH = { .42, .74, 1.18 }; public static readonly double[] BRUSH = { 11, 27, 58 };      // how thick the paint is; how broad a stroke (half, in the measure of the sheets)
        public const double WASHES = 1.05;      // seconds until a wash has run over its region
        public const int DEEDS = 400, LETTERS = 12000;

        public struct Deed { public int Paint, Thick, Brush; public double[] P; public bool Stroke; }      // P: x, y, … of the finger, 0 … WIDE and 0 … HIGH

        public readonly Sketch Sheet; public readonly int W, H; public readonly List<Deed> Deeds = new List<Deed>();
        readonly byte[] region, line; readonly float[] edge, cloud, grain; readonly int[][] points; readonly float[] d; readonly double k; int letters;
        public byte[] Px { get; }      // rows from below, 4 bytes a point, as a screen shows them
        public int Regions => points.Length;

        public Watercolour(int sheet, int wide)
        {
            Sheet = Sketches.Of(sheet); W = wide; H = (int)Math.Round(wide * Sketch.HIGH / Sketch.WIDE); k = W / Sketch.WIDE; region = new byte[W * H]; line = new byte[W * H]; edge = new float[W * H]; d = new float[W * H * 3]; Px = new byte[W * H * 4];
            (cloud, grain) = Paper(W, H); Draw(); points = Sorted(); Edges(); Show(0, 0, W, H);
        }

        // ---- the paper, the same for every sheet of one size
        static readonly Dictionary<int, (float[], float[])> papers = new Dictionary<int, (float[], float[])>();
        static (float[], float[]) Paper(int W, int H)
        {
            lock (papers)
            {
                if (papers.TryGetValue(W, out var has)) return has; var a = new float[W * H]; var b = new float[W * H]; double s = Sketch.WIDE / W; for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
                {
                    double u = x * s, v = y * s; a[y * W + x] = (float)(TerraMath.VNoise(u / 118 + 3, v / 118 + 9) * .55 + TerraMath.VNoise(u / 47 + 31, v / 47 + 5) * .30 + TerraMath.VNoise(u / 19 + 7, v / 19 + 51) * .15) * 2 - 1; b[y * W + x] = (float)(TerraMath.VNoise(u / 5.2 + 71, v / 5.2 + 13) * .6 + TerraMath.VNoise(u / 2.6 + 17, v / 2.6 + 91) * .4) * 2 - 1;
                }
                return papers[W] = (a, b);
            }
        }

        // ---- the drawing: which region each point belongs to, and the pencil
        void Draw()
        {
            for (int q = 0; q < region.Length; q++) region[q] = 255; var inside = new List<int>(); int seed = 0;
            foreach (var it in Sheet.Items)
            {
                seed++; byte clip = it.Clip < 0 ? (byte)255 : (byte)it.Clip; bool[] may = null; if (it.Region < 0) { Pencil(it, clip, null, seed); continue; }
                Fill(it.P, inside); if (it.Clip >= 0) { may = new bool[W * H]; for (int q = 0; q < may.Length; q++) may[q] = region[q] == clip; }
                foreach (int q in inside) if (may == null || may[q]) { region[q] = (byte)it.Region; line[q] = 0; } Pencil(it, clip, may, seed);
            }
        }
        void Fill(double[] p, List<int> into)
        {
            into.Clear(); int n = p.Length / 2; double low = 1e9, high = -1e9; for (int q = 0; q < n; q++) { low = Math.Min(low, p[q * 2 + 1]); high = Math.Max(high, p[q * 2 + 1]); } var cuts = new List<(double X, int Way)>(); for (int j = Math.Max(0, (int)(low * k)); j <= Math.Min(H - 1, (int)(high * k) + 1); j++)
            {
                double y = (j + .5) / k; cuts.Clear(); for (int q = 0; q < n; q++) { int r = (q + 1) % n; double y0 = p[q * 2 + 1], y1 = p[r * 2 + 1]; if (y0 <= y == y1 <= y) continue; cuts.Add((p[q * 2] + (p[r * 2] - p[q * 2]) * (y - y0) / (y1 - y0), y1 > y0 ? 1 : -1)); }
                cuts.Sort((a, b) => a.X.CompareTo(b.X)); int around = 0; for (int q = 0; q + 1 < cuts.Count; q++) { around += cuts[q].Way; if (around == 0) continue; int from = Math.Max(0, (int)Math.Ceiling(cuts[q].X * k - .5)), to = Math.Min(W - 1, (int)Math.Floor(cuts[q + 1].X * k - .5)); for (int i = from; i <= to; i++) into.Add((H - 1 - j) * W + i); }
            }
        }
        void Pencil(Sketch.Item it, byte clip, bool[] may, int seed)
        {
            var p = it.P; int n = p.Length / 2; if (it.R > 0) { Stick(p[0], p[1], p[0], p[1], it.R, it.R, 1, clip, may); return; } int parts = it.Region >= 0 ? n : n - 1; double at = seed * 37.7; for (int q = 0; q < parts; q++)
            {
                int r = (q + 1) % n; double ax = p[q * 2], ay = p[q * 2 + 1], bx = p[r * 2], by = p[r * 2 + 1], far = Math.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay)); int steps = Math.Max(1, (int)(far / 24)); for (int s = 0; s < steps; s++)
                {
                    double t0 = (double)s / steps, t1 = (s + 1.0) / steps, w0 = Wide(at + far * t0), w1 = Wide(at + far * t1); double Sway(double a) => (TerraMath.VNoise(a / 46, seed * 1.7) - .5) * 3.2; double nx = far < 1e-6 ? 0 : -(by - ay) / far, ny = far < 1e-6 ? 0 : (bx - ax) / far, s0 = far < 24 ? 0 : Sway(at + far * t0), s1 = far < 24 ? 0 : Sway(at + far * t1);
                    Stick(ax + (bx - ax) * t0 + nx * s0, ay + (by - ay) * t0 + ny * s0, ax + (bx - ax) * t1 + nx * s1, ay + (by - ay) * t1 + ny * s1, w0, w1, .62 + .38 * TerraMath.VNoise((at + far * t0) / 70, seed * 3.1 + 9), clip, may);
                }
                at += far;
            }
            double Wide(double a) => 1.55 + 1.35 * TerraMath.VNoise(a / 62, seed * 2.3 + 40);
        }
        void Stick(double ax, double ay, double bx, double by, double ra, double rb, double dark, byte clip, bool[] may)
        {
            double r = Math.Max(ra, rb) + 1.4 / k; int x0 = Math.Max(0, (int)((Math.Min(ax, bx) - r) * k)), x1 = Math.Min(W - 1, (int)((Math.Max(ax, bx) + r) * k) + 1), y0 = Math.Max(0, (int)((Math.Min(ay, by) - r) * k)), y1 = Math.Min(H - 1, (int)((Math.Max(ay, by) + r) * k) + 1); double ux = bx - ax, uy = by - ay, uu = ux * ux + uy * uy;
            for (int j = y0; j <= y1; j++) for (int i = x0; i <= x1; i++)
            {
                double x = (i + .5) / k, y = (j + .5) / k, t = uu < 1e-9 ? 0 : Math.Max(0, Math.Min(1, ((x - ax) * ux + (y - ay) * uy) / uu)), qx = ax + ux * t - x, qy = ay + uy * t - y, far = Math.Sqrt(qx * qx + qy * qy), a = ((ra + (rb - ra) * t) - far) * k + .5; if (a <= 0) continue; int q = (H - 1 - j) * W + i; if (may != null ? !may[q] : clip != 255 && region[q] != clip) continue;
                byte v = (byte)(Math.Min(1, a) * dark * 255); if (v > line[q]) line[q] = v;
            }
        }
        int[][] Sorted()
        {
            var many = new int[Sheet.Pan.Count]; foreach (byte r in region) if (r < many.Length) many[r]++; var all = new int[many.Length][]; for (int r = 0; r < all.Length; r++) { all[r] = new int[many[r]]; many[r] = 0; } for (int q = 0; q < region.Length; q++) { int r = region[q]; if (r < all.Length) all[r][many[r]++] = q; } return all;
        }
        // how far a point is from the next region, in the measure of the sheets
        void Edges()
        {
            const float FAR = 1e6f; for (int q = 0; q < edge.Length; q++) { int x = q % W, y = q / W; byte r = region[q]; edge[q] = x > 0 && region[q - 1] != r || x < W - 1 && region[q + 1] != r || y > 0 && region[q - W] != r || y < H - 1 && region[q + W] != r ? .5f : FAR; }
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { int q = y * W + x; if (x > 0) Less(q, q - 1, 1); if (y > 0) { Less(q, q - W, 1); if (x > 0) Less(q, q - W - 1, 1.414f); if (x < W - 1) Less(q, q - W + 1, 1.414f); } }
            for (int y = H - 1; y >= 0; y--) for (int x = W - 1; x >= 0; x--) { int q = y * W + x; if (x < W - 1) Less(q, q + 1, 1); if (y < H - 1) { Less(q, q + W, 1); if (x < W - 1) Less(q, q + W + 1, 1.414f); if (x > 0) Less(q, q + W - 1, 1.414f); } }
            for (int q = 0; q < edge.Length; q++) edge[q] = (float)Math.Min(200, edge[q] / k);
        }
        void Less(int q, int of, float more) { float v = edge[of] + more; if (v < edge[q]) edge[q] = v; }

        // the region of a point, by the shapes themselves and not by the dots of this size: a narrow part that was painted on the large sheet must not turn into the part beside it on a small one (step U1284)
        public int RegionAt(double x, double y)
        {
            if (x < 0 || y < 0 || x >= Sketch.WIDE || y >= Sketch.HIGH) return -1; int r = -1; foreach (var it in Sheet.Items) if (it.Region >= 0 && it.Region < points.Length && (it.Clip < 0 || it.Clip == r) && Inside(it.P, x, y)) r = it.Region; return r;
        }
        static bool Inside(double[] p, double x, double y) { int n = p.Length / 2, around = 0; for (int q = 0; q < n; q++) { int r = (q + 1) % n; double y0 = p[q * 2 + 1], y1 = p[r * 2 + 1]; if (y0 <= y == y1 <= y || p[q * 2] + (p[r * 2] - p[q * 2]) * (y - y0) / (y1 - y0) > x) continue; around += y1 > y0 ? 1 : -1; } return around != 0; }
        // as it will be read again
        static double Snap(double v, double most) => Math.Min((int)(most * 3) - 1, Coded(v)) / 3.0;
        // a point in the middle of a region, as far from its edge as can be
        public (double X, double Y) Middle(int r) { int best = -1; float far = -1; foreach (int q in points[r]) if (edge[q] > far) { far = edge[q]; best = q; } return best < 0 ? (0, 0) : ((best % W + .5) / k, (H - 1 - best / W + .5) / k); }
        // what the finger means: small things are hard to hit, so a touch close beside one is for it. reach: in the measure of the sheets
        public const double TINY = .0014; public (double X, double Y) Meant(double x, double y, double reach)
        {
            int own = RegionAt(x, y); if (own < 0 || Share(own) < TINY) return (x, y); int best = -1; double least = reach * k; int i0 = (int)(x * k), j0 = (int)(y * k), s = (int)Math.Ceiling(least); for (int j = Math.Max(0, j0 - s); j <= Math.Min(H - 1, j0 + s); j++) for (int i = Math.Max(0, i0 - s); i <= Math.Min(W - 1, i0 + s); i++) { int r = region[(H - 1 - j) * W + i]; if (r == own || r >= points.Length || Share(r) >= TINY) continue; double far = Math.Sqrt((i - i0) * (i - i0) + (j - j0) * (j - j0)); if (far < least) { least = far; best = (H - 1 - j) * W + i; } } return best < 0 ? (x, y) : ((best % W + .5) / k, (H - 1 - best / W + .5) / k);
        }
        public double Share(int r) => points[r].Length / (double)(W * H);

        // ---- the paints: what a full layer takes away
        static readonly double[][] TAKES = Taken();
        static double[][] Taken() { var all = new double[HEX.Length][]; for (int q = 0; q < all.Length; q++) { double T(int v) => -Math.Log(Math.Max(.012, Math.Pow(v / 255.0, 2.2))); all[q] = new[] { T(HEX[q] >> 16 & 255), T(HEX[q] >> 8 & 255), T(HEX[q] & 255) }; } return all; }
        const int STEPS = 1024; const double DEEPEST = 6; static readonly byte[] SEEN = Seen(); static byte[] Seen() { var s = new byte[STEPS + 1]; for (int q = 0; q <= STEPS; q++) s[q] = (byte)(255 * Math.Pow(Math.Exp(-DEEPEST * q / STEPS), 1 / 2.2) + .5); return s; }

        void Show(int x0, int y0, int x1, int y1) { for (int y = Math.Max(0, y0); y < Math.Min(H, y1); y++) for (int q = y * W + Math.Max(0, x0), to = y * W + Math.Min(W, x1); q < to; q++) Show(q); }
        void Show(int q)
        {
            float paper = 1 + grain[q] * .022f + cloud[q] * .008f, a = line[q] * (.0030f + .0006f * grain[q]); for (int c = 0; c < 3; c++)
            {
                float v = d[q * 3 + c]; int at = v <= 0 ? 0 : v >= (float)DEEPEST ? STEPS : (int)(v * (float)(STEPS / DEEPEST)); float s = SEEN[at] * paper * (c == 0 ? .992f : c == 1 ? .972f : .925f); if (a > 0) s += ((c == 0 ? 66 : c == 1 ? 50 : 46) - s) * (a > 1 ? 1 : a); Px[q * 4 + c] = (byte)(s > 255 ? 255 : s < 0 ? 0 : s);
            }
            Px[q * 4 + 3] = 255;
        }

        // ---- a wash
        int washes = -1, washPaint, washThick; double washX, washY, washFar, washAt, washDid; float[] before, whens; public bool Runs => washes >= 0;
        public bool Changed { get; set; }      // there is something new to be seen in Px

        // a touch: the wash begins to run; false: there is no region
        public bool Wash(double x, double y, int paint, int thick, bool written = true)
        {
            End(); if (x < 0 || y < 0 || x >= Sketch.WIDE || y >= Sketch.HIGH) return false; x = Snap(x, Sketch.WIDE); y = Snap(y, Sketch.HIGH); int r = RegionAt(x, y); if (r < 0) return false; washes = r; washPaint = paint; washThick = thick; washX = x; washY = y; washAt = washDid = 0; washFar = 1; var all = points[r]; before = new float[all.Length * 3]; whens = written ? new float[all.Length] : null; for (int n = 0; n < all.Length; n++)
            {
                int q = all[n]; before[n * 3] = d[q * 3]; before[n * 3 + 1] = d[q * 3 + 1]; before[n * 3 + 2] = d[q * 3 + 2]; if (!written) continue; double dx = (q % W + .5) / k - x, dy = (H - 1 - q / W + .5) / k - y, far = Math.Sqrt(dx * dx + dy * dy); whens[n] = (float)far; washFar = Math.Max(washFar, far);
            }
            if (written) for (int n = 0; n < all.Length; n++) whens[n] = (float)(whens[n] / washFar) + (cloud[all[n]] * .5f + .5f) * .24f + grain[all[n]] * .012f; if (written) Write(new Deed { Paint = paint, Thick = thick, P = new[] { x, y } }); return true;
        }
        // the wash runs on; at the end everything is as it will stay
        public void Step(double dt) { if (washes < 0) return; washAt += dt / (WASHES * (.45 + .55 * Math.Min(1, washFar / 700))); Lay(Math.Min(1, washAt)); if (washAt >= 1) { washes = -1; before = null; } Changed = true; }
        public void End() { if (washes >= 0) { Lay(1); washes = -1; before = null; Changed = true; } End1(); }

        void Lay(double share)
        {
            var all = points[washes]; bool water = washPaint == WATER; var takes = water ? null : TAKES[washPaint]; float s = water ? 0 : (float)STRENGTH[washThick], t0 = takes == null ? 0 : (float)takes[0], t1 = takes == null ? 0 : (float)takes[1], t2 = takes == null ? 0 : (float)takes[2], front = (float)(share * SPREADS), settled = (float)(washDid * SPREADS), left = water ? .06f : .025f; bool over = share >= 1;
            for (int n = 0; n < all.Length; n++)
            {
                int q = all[n]; float rim = 0, come = 1; if (!over)
                {
                    float t = whens[n]; if (t > front || (settled - t) * 9 > 3.4f) continue; come = (front - t) * 9; if (come > 1) { rim = Math.Max(0, 1 - (come - 1) * .42f); come = 1; } else rim = 1;
                }
                float e = edge[q], dry = e < 7 ? e < .8f ? .30f + .7f * Math.Max(0, cloud[q]) : 1 : 1, k1 = s * dry * (.90f + .44f * Gather(e) + .25f * cloud[q] + .11f * grain[q] + .30f * rim), warm = .07f * cloud[q]; if (k1 < 0) k1 = 0;
                Put(q, 0, n, left, t0 * k1 * (1 - warm), come); Put(q, 1, n, left, t1 * k1, come); Put(q, 2, n, left, t2 * k1 * (1 + warm), come); Show(q);
            }
            washDid = share;
        }
        void Put(int q, int c, int n, float left, float more, float come) { float was = before[n * 3 + c], v = was * left + more; d[q * 3 + c] = was + (v - was) * come; }
        // paint gathers along the edge of a region
        static float Gather(float e) { float v = 1 - e / 15; if (v <= 0) return 0; return v * v; }

        // ---- a stroke
        int strokeIn = -1, strokePaint, strokeThick; double strokeWide; float[] under, near; readonly List<double> path = new List<double>(); int rx0, rx1, ry0, ry1; public bool Draws => strokeIn >= 0;
        public bool Begin(double x, double y, int paint, int thick, int brush)
        {
            End(); if (x < 0 || y < 0 || x >= Sketch.WIDE || y >= Sketch.HIGH) return false; x = Snap(x, Sketch.WIDE); y = Snap(y, Sketch.HIGH); int r = RegionAt(x, y); if (r < 0) return false; strokeIn = r; strokePaint = paint; strokeThick = thick; strokeBrush = brush; strokeWide = BRUSH[brush]; under ??= new float[d.Length]; near ??= new float[W * H]; Array.Copy(d, under, d.Length); for (int q = 0; q < near.Length; q++) near[q] = 1e6f; path.Clear(); path.Add(x); path.Add(y); Along(x, y, x, y); return true;
        }
        int strokeBrush;
        public void Go(double x, double y)
        {
            if (strokeIn < 0) return; x = Math.Max(0, Math.Min(Sketch.WIDE, x)); y = Math.Max(0, Math.Min(Sketch.HIGH, y)); double ax = path[path.Count - 2], ay = path[path.Count - 1]; if ((x - ax) * (x - ax) + (y - ay) * (y - ay) < 9) return; path.Add(x); path.Add(y); Along(ax, ay, x, y);
        }
        void Along(double ax, double ay, double bx, double by)
        {
            double r = strokeWide * 1.3; int x0 = Math.Max(0, (int)((Math.Min(ax, bx) - r) * k)), x1 = Math.Min(W - 1, (int)((Math.Max(ax, bx) + r) * k) + 1), y0 = Math.Max(0, (int)((Math.Min(ay, by) - r) * k)), y1 = Math.Min(H - 1, (int)((Math.Max(ay, by) + r) * k) + 1); double ux = bx - ax, uy = by - ay, uu = ux * ux + uy * uy;
            for (int j = y0; j <= y1; j++) for (int i = x0; i <= x1; i++)
            {
                int q = (H - 1 - j) * W + i; if (region[q] != strokeIn) continue; double x = (i + .5) / k, y = (j + .5) / k, t = uu < 1e-9 ? 0 : Math.Max(0, Math.Min(1, ((x - ax) * ux + (y - ay) * uy) / uu)), qx = ax + ux * t - x, qy = ay + uy * t - y; float far = (float)(Math.Sqrt(qx * qx + qy * qy) / strokeWide); if (far < near[q]) { near[q] = far; Touch(q); }
            }
            Changed = true;
        }
        void Touch(int q)
        {
            float f = near[q] * (1 + .16f * cloud[q]) + .05f * grain[q]; if (f >= 1.08f) return; float body = f < .84f ? .86f : f < .98f ? .86f + .44f * (f - .84f) / .14f : 1.30f * (1.08f - f) / .10f, hold = f < .9f ? 1 : Math.Max(0, (1.08f - f) / .18f); bool water = strokePaint == WATER; float left = water ? .30f : .62f;
            for (int c = 0; c < 3; c++) { float was = under[q * 3 + c]; d[q * 3 + c] = was * (1 - (1 - left) * hold) + (water ? 0 : (float)(TAKES[strokePaint][c] * STRENGTH[strokeThick]) * body * (1 + .20f * cloud[q] + .12f * grain[q])); } Show(q);
        }
        public void Lift() => End1();
        void End1()
        {
            if (strokeIn < 0) return; strokeIn = -1; before0 = under; Write(new Deed { Stroke = true, Paint = strokePaint, Thick = strokeThick, Brush = strokeBrush, P = Thinned(path, 1.6) }); before0 = null;
        }

        // ---- what was done
        void Write(Deed v) { Shoot(); Deeds.Add(v); letters += Letters(v); }
        // now and then the state is kept, so that a deed is taken back without painting all the others anew
        const int EVERY = 8, KEPT = 3; readonly List<(int N, float[] D)> shots = new List<(int, float[])>(); public bool Steps;      // Steps: somebody is at work on it
        void Shoot() { if (!Steps || Deeds.Count == 0 || Deeds.Count % EVERY != 0 || shots.Count > 0 && shots[shots.Count - 1].N >= Deeds.Count) return; var to = shots.Count == KEPT ? shots[0].D : new float[d.Length]; if (shots.Count == KEPT) shots.RemoveAt(0); Array.Copy(before0 ?? d, to, d.Length); shots.Add((Deeds.Count, to)); }
        float[] before0;      // what lay there before the stroke that is being written down
        static int Letters(Deed v) => 3 + (v.P.Length / 2) * 4;
        public bool Full => Deeds.Count >= DEEDS || letters >= LETTERS;
        void Do(Deed v) { if (!v.Stroke) { if (Wash(v.P[0], v.P[1], v.Paint, v.Thick, false)) End(); return; } if (!Begin(v.P[0], v.P[1], v.Paint, v.Thick, v.Brush)) return; for (int q = 2; q + 1 < v.P.Length; q += 2) Go(v.P[q], v.P[q + 1]); strokeIn = -1; }
        // the last deed is taken back: everything before it is painted anew
        public void Undo() { End(); if (Deeds.Count == 0) return; Deeds.RemoveAt(Deeds.Count - 1); Again(); }
        public void Clear() { End(); Deeds.Clear(); shots.Clear(); Again(); }
        void Again()
        {
            int from = 0; shots.RemoveAll(s => s.N > Deeds.Count); if (shots.Count > 0) { from = shots[shots.Count - 1].N; Array.Copy(shots[shots.Count - 1].D, d, d.Length); } else Array.Clear(d, 0, d.Length); letters = 0; var all = Deeds.ToArray(); foreach (var v in all) letters += Letters(v); Deeds.Clear(); for (int n = 0; n < from; n++) Deeds.Add(all[n]); Show(0, 0, W, H);
            for (int n = from; n < all.Length; n++) { Shoot(); Do(all[n]); Deeds.Add(all[n]); } Changed = true;
        }

        const string SIGNS = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-_";
        public string Saved { get { var s = new StringBuilder(); foreach (var v in Deeds) { s.Append(SIGNS[v.Paint]).Append(SIGNS[v.Thick + v.Brush * 4 + (v.Stroke ? 32 : 0)]); s.Append(SIGNS[Math.Min(63, v.P.Length / 2)]); for (int q = 0; q < Math.Min(63, v.P.Length / 2) * 2; q++) { int n = Coded(v.P[q]); s.Append(SIGNS[n >> 6]).Append(SIGNS[n & 63]); } } return s.ToString(); } }
        static int Coded(double v) => Math.Max(0, Math.Min(4095, (int)Math.Round(v * 3)));
        public static List<Deed> Read(string saved)
        {
            var all = new List<Deed>(); if (string.IsNullOrEmpty(saved)) return all; int at = 0; while (at + 7 <= saved.Length)
            {
                int paint = SIGNS.IndexOf(saved[at]), how = SIGNS.IndexOf(saved[at + 1]), n = SIGNS.IndexOf(saved[at + 2]); at += 3; if (paint < 0 || paint > WATER || how < 0 || (how & 3) > 2 || n < 1 || at + n * 4 > saved.Length) break; var p = new double[n * 2]; bool good = true; for (int q = 0; q < n * 2; q++) { int a = SIGNS.IndexOf(saved[at + q * 2]), b = SIGNS.IndexOf(saved[at + q * 2 + 1]); if (a < 0 || b < 0) good = false; p[q] = (a * 64 + b) / 3.0; } at += n * 4; if (!good) break; all.Add(new Deed { Paint = paint, Thick = how & 3, Brush = Math.Min(2, how >> 2 & 7), Stroke = (how & 32) != 0, P = p }); if (all.Count >= DEEDS) break;
            }
            return all;
        }
        public Watercolour Painted(List<Deed> deeds) { End(); shots.Clear(); Deeds.Clear(); foreach (var v in deeds) Deeds.Add(v); Again(); return this; }
        public static Watercolour Of(int sheet, int wide, string saved) => new Watercolour(sheet, wide).Painted(Read(saved));
        // as a neighbour would paint it
        public static Watercolour Sample(int sheet, int wide) { var w = new Watercolour(sheet, wide); var all = new List<Deed>(); for (int r = 0; r < w.Regions; r++) if (w.points[r].Length > 0) { var (x, y) = w.Middle(r); all.Add(new Deed { Paint = w.Sheet.Pan[r], Thick = w.Sheet.Water[r], P = new[] { x, y } }); } return w.Painted(all); }

        // for the page where a sheet is chosen: the sample runs out towards the right into the bare drawing
        public static byte[] Pale(int sheet, int wide)
        {
            var bare = new Watercolour(sheet, wide); var full = Sample(sheet, wide); var px = bare.Px; for (int q = 0; q < px.Length / 4; q++) { double x = (q % bare.W + .5) / bare.W, y = (q / bare.W + .5) / bare.H, t = x * .80 + y * .34 + .16 * bare.cloud[q], a = sheet == Sketches.EMPTY ? 0 : 1 - Math.Max(0, Math.Min(1, (t - .60) / .10)); for (int c = 0; c < 3; c++) px[q * 4 + c] = (byte)(px[q * 4 + c] + (full.Px[q * 4 + c] - px[q * 4 + c]) * a); } return px;
        }

        // how much of the sheet has paint on it, 0 … 1
        public double Covered { get { long n = 0; for (int q = 0; q < d.Length; q += 3) if (d[q] + d[q + 1] + d[q + 2] > .06f) n++; return n / (double)(W * H); } }
        // which paints there are most of, by what they cover: the first is the most
        public List<int> Most()
        {
            var sum = new double[HEX.Length]; var last = new int[Regions]; for (int r = 0; r < last.Length; r++) last[r] = -1; foreach (var v in Deeds) { if (v.Stroke) { if (v.Paint < WATER) { double far = 0; for (int q = 2; q < v.P.Length; q += 2) far += Math.Sqrt(Math.Pow(v.P[q] - v.P[q - 2], 2) + Math.Pow(v.P[q + 1] - v.P[q - 1], 2)); sum[v.Paint] += (far * 2 + 3 * BRUSH[v.Brush]) * BRUSH[v.Brush] / (Sketch.WIDE * Sketch.HIGH); } } else { int r = RegionAt(v.P[0], v.P[1]); if (r >= 0) last[r] = v.Paint; } }
            for (int r = 0; r < last.Length; r++) if (last[r] >= 0 && last[r] < WATER) sum[last[r]] += Share(r); var order = new List<int>(); for (int q = 0; q < sum.Length; q++) if (sum[q] > 0) order.Add(q); order.Sort((a, b) => sum[b].CompareTo(sum[a])); return order;
        }

        // a path with fewer points that keeps to the old one
        public static double[] Thinned(List<double> p, double off)
        {
            int n = p.Count / 2; if (n <= 2) return p.ToArray(); var keep = new bool[n]; keep[0] = keep[n - 1] = true; var todo = new Stack<(int, int)>(); todo.Push((0, n - 1)); while (todo.Count > 0)
            {
                var (a, b) = todo.Pop(); double best = off; int at = -1; double ax = p[a * 2], ay = p[a * 2 + 1], ux = p[b * 2] - ax, uy = p[b * 2 + 1] - ay, uu = ux * ux + uy * uy; for (int q = a + 1; q < b; q++) { double t = uu < 1e-9 ? 0 : Math.Max(0, Math.Min(1, ((p[q * 2] - ax) * ux + (p[q * 2 + 1] - ay) * uy) / uu)), dx = ax + ux * t - p[q * 2], dy = ay + uy * t - p[q * 2 + 1], far = Math.Sqrt(dx * dx + dy * dy); if (far > best) { best = far; at = q; } }
                if (at > 0) { keep[at] = true; todo.Push((a, at)); todo.Push((at, b)); }
            }
            var o = new List<double>(); for (int q = 0; q < n; q++) if (keep[q]) { o.Add(p[q * 2]); o.Add(p[q * 2 + 1]); } return o.ToArray();
        }
    }
}
