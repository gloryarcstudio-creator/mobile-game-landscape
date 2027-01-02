// Step U967: the painted strip at the head of the sheets that greet the player: a new game, a return, a new stage. Their first line was a name on empty paper. It shows the strait in the colours of the game:
// the sun over far islands, the island with its terraces, houses and lighthouse, a boat with a striped sail. Painted once for the width of the sheet; everything is measured in hundredths of its height.
using System;

namespace TerraMir.Core
{
    public sealed partial class Vista
    {
        readonly int w, h; readonly float k; readonly float[] px; readonly float wide;      // k: points of the picture to a hundredth of its height
        Vista(int w, int h) { this.w = w; this.h = h; k = h / 100f; wide = w / k; px = new float[w * h * 3]; }

        const float SEA = 64;
        // four bytes a pixel, the lowest row first; round: how round its upper corners are, in pixels
        public static byte[] Draw(int w, int h, float round)
        {
            var v = new Vista(w, h); v.Paint(); var o = new byte[w * h * 4]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                int from = (y * w + x) * 3, to = ((h - 1 - y) * w + x) * 4; for (int i = 0; i < 3; i++) o[to + i] = (byte)(Near(v.px[from + i]) * 255 + .5f);
                float cx = Math.Max(round - x - .5f, x + .5f - w + round), cy = round - y - .5f, a = 1; if (cx > 0 && cy > 0) a = Near(round - (float)Math.Sqrt(cx * cx + cy * cy) + .5f); o[to + 3] = (byte)(a * 255 + .5f);
            }
            return o;
        }

        static float Near(float v) => v < 0 ? 0 : v > 1 ? 1 : v;
        void Lay(int at, int c, float on) { if (on <= 0) return; px[at] += ((c >> 16 & 255) / 255f - px[at]) * on; px[at + 1] += ((c >> 8 & 255) / 255f - px[at + 1]) * on; px[at + 2] += ((c & 255) / 255f - px[at + 2]) * on; }
        // whatever has a distance to its rim (in hundredths, less than nothing within), between x0…x1 and y0…y1; soft: how far it fades
        void Fill(float x0, float y0, float x1, float y1, int c, float on, float soft, Func<float, float, float> off)
        {
            int l = Math.Max(0, (int)((x0 - soft) * k) - 1), r = Math.Min(w - 1, (int)((x1 + soft) * k) + 1), t = Math.Max(0, (int)((y0 - soft) * k) - 1), b = Math.Min(h - 1, (int)((y1 + soft) * k) + 1);
            for (int y = t; y <= b; y++) for (int x = l; x <= r; x++) { float d = off((x + .5f) / k, (y + .5f) / k); Lay((y * w + x) * 3, c, on * (soft > 0 ? Near(.5f - d / soft) : Near(.5f - d * k))); }
        }
        void Disc(float x, float y, float rx, float ry, int c, float on = 1, float soft = 0) => Fill(x - rx - soft * rx / Math.Min(rx, ry), y - ry - soft * ry / Math.Min(rx, ry), x + rx + soft * rx / Math.Min(rx, ry), y + ry + soft * ry / Math.Min(rx, ry), c, on, soft, (a, b) => { float p = (a - x) / rx, q = (b - y) / ry, l = (float)Math.Sqrt(p * p + q * q); return (l - 1) * Math.Min(rx, ry); });
        // the part of an ellipse over a line
        void Hill(float x, float foot, float rx, float ry, int c, float on = 1) => Fill(x - rx, foot - ry, x + rx, foot, c, on, 0, (a, b) => { float p = (a - x) / rx, q = (b - foot) / ry; return Math.Max(((float)Math.Sqrt(p * p + q * q) - 1) * Math.Min(rx, ry), b - foot); });
        // a shape with straight sides, its corners in turn; round: its corners
        void Poly(int c, float round, params float[] p)
        {
            float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f; for (int i = 0; i < p.Length; i += 2) { x0 = Math.Min(x0, p[i]); x1 = Math.Max(x1, p[i]); y0 = Math.Min(y0, p[i + 1]); y1 = Math.Max(y1, p[i + 1]); }
            Fill(x0 - round, y0 - round, x1 + round, y1 + round, c, 1, 0, (x, y) =>
            {
                float near = 1e9f; bool within = false; for (int i = 0, j = p.Length - 2; i < p.Length; j = i, i += 2)
                {
                    float ex = p[j] - p[i], ey = p[j + 1] - p[i + 1], wx = x - p[i], wy = y - p[i + 1], t = Near((wx * ex + wy * ey) / Math.Max(1e-6f, ex * ex + ey * ey)), dx = wx - ex * t, dy = wy - ey * t; near = Math.Min(near, dx * dx + dy * dy);
                    if (p[i + 1] > y != p[j + 1] > y && x < ex * (y - p[i + 1]) / ey + p[i]) within = !within;
                }
                near = (float)Math.Sqrt(near); return (within ? -near : near) - round;
            });
        }
        void Line(int c, float thick, float on, params float[] p)
        {
            for (int i = 0; i + 3 < p.Length; i += 2) { float ax = p[i], ay = p[i + 1], ex = p[i + 2] - ax, ey = p[i + 3] - ay; Fill(Math.Min(ax, ax + ex) - thick, Math.Min(ay, ay + ey) - thick, Math.Max(ax, ax + ex) + thick, Math.Max(ay, ay + ey) + thick, c, on, 0, (x, y) => { float t = Near(((x - ax) * ex + (y - ay) * ey) / Math.Max(1e-6f, ex * ex + ey * ey)), dx = x - ax - ex * t, dy = y - ay - ey * t; return (float)Math.Sqrt(dx * dx + dy * dy) - thick / 2; }); }
        }
        static float Dice(int a, int b) => (float)Sculpt.Dice(a, b);

        void Cloud(float x, float y, float s, float on)
        {
            for (int pass = 0; pass < 2; pass++) { int c = pass == 0 ? 0xcfe2ea : 0xffffff; float low = pass == 0 ? 1.6f * s : 0; Disc(x, y + low, 13 * s, 5.4f * s, c, on); Disc(x - 9 * s, y + 1.6f * s + low, 8 * s, 4 * s, c, on); Disc(x + 10 * s, y + 1.4f * s + low, 9 * s, 4.2f * s, c, on); Disc(x + 2.5f * s, y - 3.6f * s + low, 8 * s, 5.4f * s, c, on); }
        }
        // a terrace of the island: earth with a lit rim and grass on it
        void Terrace(float x0, float x1, float top, float foot)
        {
            float lean = (foot - top) * .22f; Poly(0x9c5f35, 1.2f, x0 + lean, top + 2, x1 - lean, top + 2, x1, foot, x0, foot); Poly(0xb97844, .8f, x0 + lean + 1, top + 3, x0 + (x1 - x0) * .62f, top + 3, x0 + (x1 - x0) * .55f, foot - 1.5f, x0 + 2, foot - 1.5f);
            for (int n = 0; n < (x1 - x0) / 13; n++) { float x = x0 + 7 + n * 13 + 4 * Dice(n, (int)top); if (x > x1 - 5) break; Line(0x83502c, .6f, .7f, x, top + 5, x - 1.4f + 2 * Dice(n, 3), (top + foot) / 2 + 1, x + .8f, foot - 2); }
            Poly(0x5f9c33, 1.6f, x0 + 1, top + 1.6f, x1 - 1, top + 1.6f, x1 - 2.4f, top + 3.4f, x0 + 2.4f, top + 3.4f); Poly(0x8cc748, 1.4f, x0 + 2, top, x1 - 2, top, x1 - 2, top + 1.2f, x0 + 2, top + 1.2f);
        }
        void Tree(float x, float foot, float s, int tone = 0)
        {
            Line(0x6b4522, 1.7f * s, 1, x, foot, x, foot - 7 * s); int deep = tone == 0 ? 0x4f8a2c : 0x3f7a35, mid = tone == 0 ? 0x74b53a : 0x5b9a42, sun = tone == 0 ? 0xa9d95a : 0x86bd5c;
            Disc(x, foot - 11 * s, 7.4f * s, 6 * s, deep); Disc(x - 1, foot - 12.2f * s, 6.6f * s, 5.2f * s, mid); Disc(x - 2.6f * s, foot - 14 * s, 3.5f * s, 2.5f * s, sun, .9f); Disc(x + 2.8f * s, foot - 12.4f * s, 2.2f * s, 1.5f * s, sun, .5f);
        }
        void Fir(float x, float foot, float s) { Line(0x5a3a1c, 1.6f * s, 1, x, foot, x, foot - 4 * s); for (int n = 0; n < 3; n++) { float y = foot - (3 + 5 * n) * s, r = (6 - 1.4f * n) * s; Poly(n == 0 ? 0x2f6e4a : n == 1 ? 0x37805a : 0x43936a, .4f, x - r, y, x + r, y, x, y - 8 * s); } }
        void House(float x, float foot, float s, int wall, int roof, int shade)
        {
            float a = 8 * s, b = 9 * s; Poly(wall, .3f, x - a, foot, x + a, foot, x + a, foot - b, x - a, foot - b); Poly(shade, .3f, x + a * .35f, foot, x + a, foot, x + a, foot - b, x + a * .35f, foot - b); Poly(roof, .8f, x - a - 1.6f * s, foot - b, x + a + 1.6f * s, foot - b, x + a * .55f, foot - b - 6.4f * s, x - a * .55f, foot - b - 6.4f * s);
            Line(0xffffff, .7f * s, .35f, x - a * .5f, foot - b - 5.8f * s, x - a - .6f * s, foot - b - .6f * s); Poly(0x5b3719, .2f, x - 5.6f * s, foot, x - 2.4f * s, foot, x - 2.4f * s, foot - 5.6f * s, x - 5.6f * s, foot - 5.6f * s); Poly(0xffe9a8, .2f, x - .2f * s, foot - 3 * s, x + 2 * s, foot - 3 * s, x + 2 * s, foot - 5.8f * s, x - .2f * s, foot - 5.8f * s); Poly(0xf2d487, .2f, x + 4 * s, foot - 3 * s, x + 6.2f * s, foot - 3 * s, x + 6.2f * s, foot - 5.8f * s, x + 4 * s, foot - 5.8f * s);
            Line(0x9c6233, 1.1f * s, 1, x - a - 1.4f * s, foot + .3f, x + a + 1.4f * s, foot + .3f); lamps?.Add((x + .9f * s, foot - 4.4f * s, s)); lamps?.Add((x + 5.1f * s, foot - 4.4f * s, s));
        }

        void Paint()
        {
            for (int y = 0; y < h; y++)
            {
                float t = (y + .5f) / k; bool sky = t < SEA; float u = sky ? t / SEA : (t - SEA) / (100 - SEA); int a = sky ? 0x9fd6ea : 0x57c3c6, b = sky ? 0xfaf1d6 : 0x1f8799;
                for (int x = 0; x < w; x++) { int at = (y * w + x) * 3; for (int i = 0; i < 3; i++) { int s = 16 - 8 * i; float p = (a >> s & 255) / 255f, q = (b >> s & 255) / 255f; px[at + i] = p + (q - p) * (sky ? u * u : u); } }
            }
            float isle = Math.Max(wide * .60f, 250), boat = isle - 172, sun = isle - 92;      // the name stands at the left, the button at the right
            Disc(sun, 35, 34, 34, 0xfff2bf, .85f, 34); Disc(sun, 35, 10.5f, 10.5f, 0xfff8dc); Cloud(isle - 210, 20, 1.1f, .85f); Cloud(isle + 118, 24, 1.25f, .9f); Cloud(isle - 16, 11, .8f, .8f); Cloud(wide - 20, 40, .9f, .6f);
            Hill(isle - 250, SEA, 96, 9, 0xa6cfca); Hill(isle - 120, SEA, 66, 13, 0x93c3ba); Hill(isle + 190, SEA, 110, 17, 0x93c3ba); Hill(isle + 120, SEA, 60, 10, 0x86b9a8); Hill(wide - 30, SEA, 90, 11, 0xa6cfca); Hill(20, SEA, 80, 6, 0xb3d6d0);
            Disc(sun, SEA + 1.5f, 26, 3, 0xfff6cf, .55f, 5);
            for (int n = 0; n < (int)(wide / 9); n++) { float x = Dice(n, 1) * wide, y = SEA + 4 + Dice(n, 2) * 29, l = (3 + 7 * Dice(n, 3)) * (.5f + (y - SEA) / 36); Line(n % 3 == 0 ? 0x1b7485 : 0xd9f5ee, .8f + (y - SEA) * .018f, n % 3 == 0 ? .28f : .42f, x - l, y, x, y - .7f, x + l, y); }
            // the island
            Disc(isle, SEA + 6, 92, 8, 0x8fe0d6, .6f, 6); Disc(isle, SEA + 4.4f, 80, 6, 0xe0bd7c); Disc(isle, SEA + 2.8f, 78, 5.4f, 0xf4dda6); Terrace(isle - 62, isle + 58, 54, SEA + 2.4f); Terrace(isle - 44, isle + 36, 43.5f, 55); Terrace(isle - 22, isle + 18, 33, 44.5f);
            Fir(isle + 12, 33.5f, .9f); Tree(isle - 14, 33.5f, .82f); House(isle - 1, 33.8f, .92f, 0xf0c050, 0x2c8f96, 0xd39c36);
            Fir(isle + 31, 44, .85f); House(isle - 32, 44.3f, .84f, 0x2f9a97, 0xe2673a, 0x237b7c); Tree(isle + 23, 44, .7f, 1);
            Tree(isle - 56, 54.6f, .85f); House(isle - 41, 54.8f, .8f, 0xe07a5c, 0x2c8f96, 0xbe5d42); Tree(isle - 24, 54.6f, .6f, 1); House(isle + 21, 54.8f, .84f, 0xf0c050, 0xe2673a, 0xd39c36); Tree(isle + 38, 54.6f, .72f); Fir(isle - 8, 54.4f, .6f);
            // the lighthouse on its spit
            float lx = isle + 62; Poly(0xf7f0e2, .3f, lx - 5, 66, lx + 5, 66, lx + 3.2f, 38, lx - 3.2f, 38); Poly(0xcf4331, .1f, lx - 4.2f, 53.5f, lx + 4.2f, 53.5f, lx + 3.7f, 46, lx - 3.7f, 46); Poly(0xd9cdb8, .1f, lx + 1.6f, 66, lx + 5, 66, lx + 3.2f, 38, lx + 1, 38); Poly(0xa93526, .1f, lx + 1.4f, 53.5f, lx + 4.2f, 53.5f, lx + 3.7f, 46, lx + 1.2f, 46);
            Disc(lx, 34.6f, 7, 7, 0xfff0a8, .7f, 8); Poly(0xffe48a, .2f, lx - 2.4f, 37.4f, lx + 2.4f, 37.4f, lx + 2.4f, 33, lx - 2.4f, 33); Line(0x7b4a24, 1.2f, 1, lx - 4.6f, 38, lx + 4.6f, 38); Poly(0xcf4331, .5f, lx - 3.6f, 33, lx + 3.6f, 33, lx, 28.4f);
            // a palm on the beach
            float qx = isle - 70, qy = 52; Line(0x8a5c30, 1.6f, 1, qx - 3, 67, qx - 1.6f, 59, qx, qy); for (int n = 0; n < 7; n++) { double a = (-200 + 36 * n) * Math.PI / 180; float ex = qx + 9 * (float)Math.Cos(a), ey = qy + 6 * (float)Math.Sin(a) + 1.6f; Line(n % 2 == 0 ? 0x5fa838 : 0x86c94c, 1.7f, 1, qx, qy, (qx + ex) / 2, (qy + ey) / 2 - 2, ex, ey + 1.6f); }
            // the boat
            float bx = boat, by = 75; Disc(bx, by + 4.6f, 21, 2, 0x17697a, .45f, 3); Line(0x6b4522, 1.4f, 1, bx + 1, by, bx + 1, by - 34); Poly(0xfdf3dc, .6f, bx - 1, by - 32, bx - 1, by - 6, bx - 17, by - 6); Poly(0xd9543c, 0, bx - 1, by - 24.5f, bx - 1, by - 18.5f, bx - 9, by - 18.5f, bx - 5.4f, by - 24.5f); Poly(0xd9543c, 0, bx - 1, by - 12.5f, bx - 1, by - 6.5f, bx - 16.4f, by - 6.5f, bx - 12.8f, by - 12.5f); Poly(0xf0dfba, .6f, bx + 3.4f, by - 28, bx + 3.4f, by - 6, bx + 14, by - 6);
            Poly(0xcf4331, .2f, bx + 1.4f, by - 34, bx + 1.4f, by - 31, bx + 8, by - 32.8f); Poly(0x8a4f26, 1, bx - 19, by - 3, bx + 19, by - 3, bx + 13, by + 4, bx - 14, by + 4); Line(0xc98a4b, 1.2f, 1, bx - 19, by - 3, bx + 19.4f, by - 3); Line(0xe9fbf6, 1.1f, .8f, bx - 24, by + 5.2f, bx - 8, by + 4.4f, bx + 6, by + 5.2f, bx + 24, by + 4.6f);
            foreach (var (gx, gy, s) in new[] { (boat + 34, 30f, 1f), (boat + 46, 23f, .8f), (isle + 92, 45f, .9f), (isle - 104, 14f, .7f) }) { Line(0x5d7f86, 1.1f * s, .9f, gx - 5 * s, gy - 1.8f * s, gx - 2 * s, gy - 2.6f * s, gx, gy, gx + 2 * s, gy - 2.6f * s, gx + 5 * s, gy - 1.6f * s); }
            Line(0x7b4a24, 3.2f, 1, -5, 99.4f, wide + 5, 99.4f); Line(0xd9a769, .9f, .8f, -5, 97.4f, wide + 5, 97.4f);
        }
    }
}
