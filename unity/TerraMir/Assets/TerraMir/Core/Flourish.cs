// Step U966: what makes a sheet of the interface look made by hand. Its paper was one even colour in a plain rim. Now there are threads and flecks in the paper, and round two corners of the wooden frame
// (Core/Plates) grows a painted twig with leaves, a daisy and forget-me-nots. Both are drawn here once for the size of this screen.
using System;

namespace TerraMir.Core
{
    public static class Flourish
    {
        // the threads of the paper, to be laid over the sheet: n by n, it goes on without a seam on every side. Four bytes a pixel, the lowest row first
        public static byte[] Paper(int n)
        {
            var px = new byte[n * n * 4]; var sum = new float[n * n];
            void Threads(int wide, int high, float strong, int seed)
            {
                var knot = new float[wide * high]; for (int k = 0; k < knot.Length; k++) knot[k] = (float)Sculpt.Dice(k % wide + seed * 17, k / wide + seed * 5) - .5f; var at = new int[n]; var part = new float[n]; for (int x = 0; x < n; x++) { float u = (float)x * wide / n; at[x] = (int)u; u -= at[x]; part[x] = u * u * (3 - 2 * u); }
                for (int y = 0; y < n; y++)
                {
                    float v = (float)y * high / n; int j = (int)v; v -= j; v = v * v * (3 - 2 * v); int one = j * wide, two = (j + 1) % high * wide;
                    for (int x = 0; x < n; x++) { int l = at[x], r = (l + 1) % wide; float a = knot[one + l] + (knot[one + r] - knot[one + l]) * part[x], b = knot[two + l] + (knot[two + r] - knot[two + l]) * part[x]; sum[y * n + x] += strong * (a + (b - a) * v); }
                }
            }
            Threads(5, 5, .9f, 1); Threads(7, 46, .7f, 2); Threads(12, 90, .5f, 3); Threads(120, 120, .5f, 4);
            for (int k = 0; k < sum.Length; k++) { float on = Math.Min(1, Math.Abs(sum[k]) * 1.1f); int o = k * 4; bool dark = sum[k] > 0; px[o] = (byte)(dark ? 0x8a : 0xff); px[o + 1] = (byte)(dark ? 0x5e : 0xfb); px[o + 2] = (byte)(dark ? 0x2c : 0xee); px[o + 3] = (byte)((dark ? 20 : 34) * on); }
            for (int k = 0; k < n / 11; k++)      // flecks: short hairs of the pulp
            {
                double x = Sculpt.Dice(k, 1) * n, y = Sculpt.Dice(k, 2) * n, w = Sculpt.Dice(k, 3) * 6.283, bend = (Sculpt.Dice(k, 4) - .5) * .14; int l = 5 + (int)(Sculpt.Dice(k, 5) * 13);
                for (int q = 0; q < l; q++) { x += Math.Cos(w); y += Math.Sin(w) * .7; w += bend; int o = ((((int)y % n + n) % n) * n + ((int)x % n + n) % n) * 4; px[o] = 0x8a; px[o + 1] = 0x5e; px[o + 2] = 0x2c; px[o + 3] = Math.Max(px[o + 3], (byte)(46 * Math.Sin(Math.PI * (q + .5) / l))); }
            }
            return px;
        }

        public const float SIZE = 40, OUT = 11;                             // points: the picture of the twig is a square; its corner lies so far outside of the sheet's
        static readonly (float x, float y, float toX, float toY, float wide, int hue)[] LEAVES =
        {
            (2, -3.2f, 9.5f, -8.6f, 2.5f, 0), (4, -3, 12.5f, 1.6f, 2.5f, 1), (11, -3.4f, 18.5f, -8, 2.2f, 1), (13.5f, -3.4f, 21.5f, .6f, 2.1f, 0), (19.5f, -3.6f, 27, -5.4f, 1.7f, 0),
            (-3.2f, 2, -8.6f, 9.5f, 2.5f, 1), (-3, 4, 1.6f, 12.5f, 2.5f, 0), (-3.4f, 11, -8, 18.5f, 2.2f, 0), (-3.4f, 13.5f, .6f, 21.5f, 2.1f, 1), (-3.6f, 19.5f, -5.4f, 27, 1.7f, 1)
        };
        static readonly (float x, float y, float r, int petals, float turn, int hue)[] FLOWERS = { (-2.6f, -2.6f, 5.0f, 11, .2f, 0), (5.6f, -5.6f, 2.7f, 5, .5f, 1), (-5.6f, 5.6f, 2.7f, 5, 1.1f, 1), (16.2f, -2.4f, 2.3f, 5, .9f, 1), (-2.4f, 16.2f, 2.3f, 5, .1f, 1) };
        static readonly int[] LEAF = { 0x9cc653, 0x7fb045 }, DEEP = { 0x6f9f38, 0x5a8c33 }, PETAL = { 0xfffaf0, 0x8fb8ea }, SHADE = { 0xe3d8c4, 0x6d97d2 }, EDGE = { 0xa08f72, 0x3f6399 }, HEART = { 0xf7c033, 0xfde58a }; const int VEIN = 0xd3e79b, RIM = 0x44652a, STEM = 0x5d7a2e, YOLK = 0xc98a1c;

        // the twig round the upper left corner of a sheet; right, low: for the other corners. u: points of the screen to one of the interface
        public static byte[] Twig(float u, bool right, bool low, out int n)
        {
            n = (int)Math.Ceiling(SIZE * u); var px = new byte[n * n * 4]; const int FINE = 3;
            for (int py = 0; py < n; py++) for (int qx = 0; qx < n; qx++)
            {
                float a = 0, r = 0, g = 0, b = 0; for (int s = 0; s < FINE * FINE; s++)
                {
                    float x = (qx + (s % FINE + .5f) / FINE) / u - OUT, y = (py + (s / FINE + .5f) / FINE) / u - OUT; int c = At(x, y); if (c < 0) continue; a++; r += c >> 16 & 255; g += c >> 8 & 255; b += c & 255;
                }
                if (a == 0) continue; int tx = right ? n - 1 - qx : qx, ty = low ? py : n - 1 - py, o = (ty * n + tx) * 4; px[o] = (byte)(r / a + .5f); px[o + 1] = (byte)(g / a + .5f); px[o + 2] = (byte)(b / a + .5f); px[o + 3] = (byte)(255 * a / (FINE * FINE) + .5f);
            }
            return px;
        }
        // the colour at a place, -1: nothing there. x, y in points from the corner of the sheet, to the right and down
        static int At(float x, float y)
        {
            foreach (var f in FLOWERS)
            {
                float dx = x - f.x, dy = y - f.y, d = (float)Math.Sqrt(dx * dx + dy * dy); if (d > f.r + .5f) continue; float heart = f.r * (f.hue == 0 ? .34f : .28f); if (d < heart) return dx + dy > heart * .7f ? YOLK : HEART[f.hue];
                // the petals: each as wide as its share of the circle, round at the end
                double w = (Math.Atan2(dy, dx) / (2 * Math.PI) + 1) * f.petals + f.turn, mid = Math.Abs(w - Math.Floor(w) - .5) * 2; float far = f.r * (float)(1 - (f.hue == 0 ? .30 : .34) * Math.Pow(mid, f.hue == 0 ? 3 : 2.2)); if (d > far + .5f) continue; if (d > far) return EDGE[f.hue]; return mid > (f.hue == 0 ? .84 : .9) && d > heart * 1.2f || d < heart * 1.35f ? SHADE[f.hue] : PETAL[f.hue];
            }
            for (int k = LEAVES.Length - 1; k >= 0; k--)
            {
                var l = LEAVES[k]; float ax = l.toX - l.x, ay = l.toY - l.y, len = (float)Math.Sqrt(ax * ax + ay * ay); ax /= len; ay /= len; float t = ((x - l.x) * ax + (y - l.y) * ay) / len, off = (x - l.x) * -ay + (y - l.y) * ax; if (t < -.06f || t > 1.07f) continue;
                float half = l.wide * (float)Math.Pow(Math.Sin(Math.PI * Math.Pow(Math.Max(0, Math.Min(1, t)), .78)), .85), side = Math.Abs(off); if (side > half + .55f) continue; if (side > half || t < 0 || t > 1) return RIM; if (side < .26f && t < .86f) return VEIN; return off > 0 ? LEAF[l.hue] : DEEP[l.hue];
            }
            // the stem runs along both sides of the frame and gets thinner
            float along = Math.Max(x, y), across = x > y ? y + 3.3f + .5f * (float)Math.Sin(x * .5f) : x + 3.3f + .5f * (float)Math.Sin(y * .5f); if (along > -3 && along < 23 && Math.Abs(across) < .85f - along * .022f) return STEM; return -1;
        }
    }
}
