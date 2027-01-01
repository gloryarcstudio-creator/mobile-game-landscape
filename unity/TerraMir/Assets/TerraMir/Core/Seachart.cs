// Step U1258: the player's own sea chart (Core/Freesail). Whatever has been seen from the boat is on it, cell by cell, and the places one has sailed past with their names; the rest is bare paper. It is drawn in ink and thin paint on an old
// sheet, out of the same picture as the map of the archipelago (Core/ChartArt), turned so that north lies to the left: thus the long chain of islands fits on a screen that lies on its side.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Seachart
    {
        public readonly int W, H; readonly bool[] has; public readonly List<string> Places = new List<string>(); public int Cells { get; private set; } public int Version { get; private set; }
        public Seachart(int w, int h) { W = w; H = h; has = new bool[w * h]; }
        public bool Has(int c) => has[c]; public bool Knows(string key) => Places.Contains(key); public bool[] Seen() => (bool[])has.Clone();
        public bool Enter(string key) { if (key == "" || Knows(key)) return false; Places.Add(key); Version++; return true; }
        // what is new of all that lies so near; hidden: what is under the clouds still
        readonly List<int> fresh = new List<int>(); static (int, int)[] disc; static double discs;
        public static (int a, int b)[] Disc(double r) { if (disc != null && discs == r) return disc; var l = new List<(int, int)>(); int n = (int)r + 1; for (int b = -n; b <= n; b++) for (int a = -n; a <= n; a++) if (a * a + b * b <= r * r) l.Add((a, b)); discs = r; return disc = l.ToArray(); }
        public List<int> Look(double x, double z, double far, Func<int, bool> hidden)
        {
            fresh.Clear(); int i = (int)Math.Floor(x), j = (int)Math.Floor(z); foreach (var (a, b) in Disc(far)) { int p = i + a, q = j + b; if (p < 0 || q < 0 || p >= W || q >= H || has[q * W + p] || hidden != null && hidden(q * W + p)) continue; has[q * W + p] = true; fresh.Add(q * W + p); } if (fresh.Count > 0) { Cells += fresh.Count; Version++; } return fresh;
        }
        public string Saved { get { var b = new byte[(has.Length + 7) / 8]; for (int c = 0; c < has.Length; c++) if (has[c]) b[c >> 3] |= (byte)(1 << (c & 7)); return W + "x" + H + ";" + Convert.ToBase64String(b) + ";" + string.Join(",", Places); } }
        // a chart of another world is of no use
        public static Seachart From(string s, int w, int h)
        {
            var m = new Seachart(w, h); var q = (s ?? "").Split(';'); if (q.Length != 3 || q[0] != w + "x" + h) return m; byte[] b; try { b = Convert.FromBase64String(q[1]); } catch (FormatException) { return m; } if (b.Length != (w * h + 7) / 8) return m; for (int c = 0; c < w * h; c++) if ((b[c >> 3] >> (c & 7) & 1) != 0) { m.has[c] = true; m.Cells++; } foreach (string p in q[2].Split(',')) if (p != "" && !m.Places.Contains(p)) m.Places.Add(p); return m;
        }
    }

    public sealed partial class ChartArt
    {
        public const int RIM = 28; public int Across => h + 2 * RIM; public int Tall => w + 2 * RIM; public float RoseX, RoseY, RoseR;      // the margin of the sheet; its size, known after Take(); where the compass is, from the upper left corner
        const int SHEET = 0xf4e7c6, STAIN = 0xd6b983, INK = 0x584129, WASH = 0x86c3c0, TEAL = 0x2c7c80, RUST = 0xb4552f;
        // where a cell of the map lies on the sheet, 0 … 1 from the left and from above
        public static void On(int W, int H, double x, double z, out float u, out float v) { u = (float)((z * S + RIM) / (H * S + 2 * RIM)); v = (float)(((W - x) * S + RIM) / (W * S + 2 * RIM)); }
        public static void Cell(int W, int H, float u, float v, out double x, out double z) { z = (u * (H * S + 2 * RIM) - RIM) / S; x = W - (v * (W * S + 2 * RIM) - RIM) / S; }

        // the sheet, Across wide and Tall high, four bytes a pixel, its lowest row first; has: what is on the chart already
        public byte[] Inked(bool[] has)
        {
            img = new byte[w * h * 4]; Ground(); Things(); var seen = new float[W * H]; for (int c = 0; c < seen.Length; c++) seen[c] = has[c] ? 1 : 0; float[] M = Spread(mask), V = Spread(seen); Compass(); int A = Across, T = Tall; var o = new byte[A * T * 4]; var rough = new Noise(A, T, .09f); var fine = new Noise(A, T, .45f); var blot = new Noise(A, T, .012f); var edge = new Noise(A, T, .16f);
            for (int y = 0; y < T; y++) for (int x = 0; x < A; x++)
            {
                float n = rough.Of(x, y), f = fine.Of(x, y), rim = Math.Min(Math.Min(x, A - 1 - x), Math.Min(y, T - 1 - y)), old = .10f + .12f * Math.Max(0, blot.Of(x, y)) + .03f * f + .34f * (1 - Step(0, 46, rim)); Mix(SHEET, STAIN, Math.Max(0, Math.Min(1, old)), out float r, out float g, out float b);
                int px = w - 1 - (y - RIM), py = x - RIM; bool on = px >= 0 && py >= 0 && px < w && py < h; float dry = 0, known = 0; if (on)
                {
                    int q = py * w + px; float m = M[q]; known = Step(.38f, .62f, V[q] + .15f * n); if (known > 0)
                    {
                        float gx = M[py * w + Math.Min(w - 1, px + 1)] - M[py * w + Math.Max(0, px - 1)], gy = M[Math.Min(h - 1, py + 1) * w + px] - M[Math.Max(0, py - 1) * w + px], slope = .5f * (float)Math.Sqrt(gx * gx + gy * gy) + .004f; dry = Step(COAST - .035f, COAST + .035f, m); float pr = r, pg = g, pb = b;
                        // the sea: thin paint, stronger by the shore, and three lines along it as engravers draw them
                        Over(WASH, .30f + .34f * Step(.02f, .40f, m) + .05f * n, ref r, ref g, ref b); for (int k = 0; k < 3; k++) { float at = .31f - .115f * k, line = Math.Max(0, 1 - Math.Abs(m - at) / (slope * .75f)); Over(TEAL, line * (.50f - .13f * k), ref r, ref g, ref b); }
                        if (dry > 0)
                        {
                            int i = Index(px, py); float lr = img[i], lg = img[i + 1], lb = img[i + 2], light = (.30f * lr + .59f * lg + .11f * lb) / 190f; lr += (pr * light - lr) * .40f; lg += (pg * light - lg) * .40f; lb += (pb * light - lb) * .40f; r += (lr - r) * dry; g += (lg - g) * dry; b += (lb - b) * dry;
                        }
                        Over(INK, .88f * Math.Max(0, Math.Min(1, 1.45f - Math.Abs(m - COAST) / slope)), ref r, ref g, ref b); float wet = 4 * known * (1 - known); r = pr + (r * (1 - .10f * wet) - pr) * known; g = pg + (g * (1 - .08f * wet) - pg) * known; b = pb + (b * (1 - .05f * wet) - pb) * known;
                    }
                }
                // the lines of the winds over the open sea and the bare paper, the compass, the frame with its degrees
                float dx = x + .5f - RoseX, dy = y + .5f - RoseY, far = (float)Math.Sqrt(dx * dx + dy * dy); if (rim > RIM - 3 && far > RoseR) { float a = (float)(Math.Atan2(dy, dx) / (Math.PI / 8)), off = Math.Abs(a - (float)Math.Round(a)) * (float)(Math.PI / 8) * far; Over(INK, .13f * Math.Max(0, 1.1f - off) * (1 - .8f * dry * known), ref r, ref g, ref b); } if (far < RoseR + 2) Star(dx, dy, far, ref r, ref g, ref b);
                float band = Math.Max(0, 1 - Math.Abs(rim - RIM + 3) * .9f); Over(INK, band * .9f, ref r, ref g, ref b); if (rim >= RIM - 15 && rim < RIM - 7) { bool side = Math.Min(x, A - 1 - x) < Math.Min(y, T - 1 - y); int step = (int)Math.Floor(((side ? y : x) - RIM) / (10f * S)); if ((step & 1) == 0) Over(INK, .78f, ref r, ref g, ref b); } if (Math.Abs(rim - RIM + 15) < 1 || Math.Abs(rim - RIM + 7) < 1) Over(INK, .8f, ref r, ref g, ref b);
                float torn = Step(0, 2, rim - 2.6f - 2.4f * edge.Of(x, y)); int to = ((T - 1 - y) * A + x) * 4; o[to] = Byte(r); o[to + 1] = Byte(g); o[to + 2] = Byte(b); o[to + 3] = Byte(255 * torn);
            }
            return o;
        }
        float[] Spread(float[] cell) { var wide = Wide(cell); var all = new float[w * h]; var row = new float[w]; for (int py = 0; py < h; py++) { Row(wide, py, row); Array.Copy(row, 0, all, py * w, w); } return all; }
        // the compass stands on the widest open water
        void Compass()
        {
            int best = 0; double most = -1; for (int j = 3; j < H - 3; j++) for (int i = 3; i < W - 3; i++) { double least = Math.Min(Math.Min(i, W - 1 - i), Math.Min(j, H - 1 - j)) + 1.0; for (int q = -8; q <= 8; q++) for (int t = -8; t <= 8; t++) { int a = i + t, b = j + q; if (a >= 0 && b >= 0 && a < W && b < H && mask[b * W + a] > 0) least = Math.Min(least, Math.Sqrt(t * t + q * q)); } if (least > most + 1e-9) { most = least; best = j * W + i; } }
            RoseX = (best / W + .5f) * S + RIM; RoseY = (W - best % W - .5f) * S + RIM; RoseR = Math.Max(18, Math.Min(44, (float)(most - .8) * S));
        }
        // a star of eight points, one half of each dark; north lies to the left
        void Star(float dx, float dy, float far, ref float r, ref float g, ref float b)
        {
            void Ring(float at, float wide, float on, ref float r0, ref float g0, ref float b0) => Over(INK, on * Math.Max(0, Math.Min(1, wide - Math.Abs(far - at))), ref r0, ref g0, ref b0); Over(SHEET, .55f * Step(RoseR * .80f, RoseR * .60f, far), ref r, ref g, ref b); Ring(RoseR * .70f, 1.3f, .7f, ref r, ref g, ref b); Ring(RoseR * .62f, .9f, .5f, ref r, ref g, ref b);
            for (int star = 1; star >= 0; star--)
            {
                float tip = RoseR * (star == 0 ? 1 : .64f), waist = RoseR * .20f, c = star == 0 ? 1 : .70710678f, s = star == 0 ? 0 : .70710678f, x = dx * c + dy * s, y = -dx * s + dy * c; if (Math.Abs(y) > Math.Abs(x)) (x, y) = (y, -x); if (x < 0) { x = -x; y = -y; } float side = Math.Abs(y), vx = waist * .70710678f, l = (float)Math.Sqrt((tip - vx) * (tip - vx) + vx * vx), inside = ((tip - x) * vx - side * (tip - vx)) / l; float on = Math.Max(0, Math.Min(1, inside + .5f)); if (on <= 0) continue;
                Over(y > 0 ? star == 0 ? TEAL : RUST : SHEET, on, ref r, ref g, ref b); Over(INK, on * Math.Max(0, Math.Min(1, 1.2f - inside)), ref r, ref g, ref b); if (y <= 0) Over(INK, on * .8f * Math.Max(0, .8f - side), ref r, ref g, ref b);
            }
        }
    }
}
