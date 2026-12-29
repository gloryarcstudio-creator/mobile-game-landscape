// Step U1123: what neighbours on a bench say (Core/BenchTalk): a card of the game's own paper with a tail that points at the speaker, and on it a small painted picture. The page draws them on a canvas
// of 46 points, and here they were a mosaic of black and white squares. The pictures are written as those of Core/Glyphs (a square of 24, y down) and lie in one row of one picture.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Says
    {
        public const int SIDE = 160, KINDS = 10, BLANK = -1; const string PAGE = "rs_psd_b";
        // dots, «!», «?», a heart, a fish, a rain cloud, the sun, laughter, eyes to the left, eyes to the right
        static readonly string[] ART =
        {
            "disc teal 4.6 12.6 2.7 | disc gold 12 12.6 2.7 | disc red 19.4 12.6 2.7",
            "poly red 1 9.6 3 14.4 3 13.4 14.4 10.6 14.4 | disc red 12 19.4 2.5",
            "ring teal 3.8 12 8.2 4.7 180 440 | line teal 3.8 12.9 12.4 12 14.6 | disc teal 12 20.2 2.3",
            "disc red 7.9 8.8 4.7 | disc red 16.1 8.8 4.7 | poly red .8 3.9 11.2 12 6.6 20.1 11.2 12 20.6 | line pink 1.7 5.7 8.9 7.3 6.4",
            "poly amber 1.2 15.8 12 21.8 7 20.6 12 21.8 17 | poly amber 1 9 7 12.4 4 14.6 7.6 | poly blue 1.4 2.4 12.4 5.4 8.6 9.6 6.9 13.6 7.8 17.2 12 13.6 16.4 9.6 17.6 5.4 16 | line glass 1.2 10 9.4 11.4 12.2 10 15 | line glass 1.2 13 10 14 12.2 13 14.4 | disc white 6.4 11.2 1.6 | disc dark 6.1 11.3 .9",
            "disc rock 7.4 10.4 4 | disc rock 12.6 7.8 5 | disc rock 17.4 10.8 3.7 | poly rock 1 6 10.4 18.6 10.4 18.6 13.8 6 13.8 | line chalk 1.5 9.6 6 12 4.6 | line blue 2 7.4 17.2 6.2 20.8 | line blue 2 12.6 17.2 11.4 20.8 | line blue 2 17.8 17.2 16.6 20.8",
            "line gold 2.1 12 2.4 12 4.6 | line gold 2.1 12 19.4 12 21.6 | line gold 2.1 2.4 12 4.6 12 | line gold 2.1 19.4 12 21.6 12 | line gold 2.1 5.2 5.2 6.8 6.8 | line gold 2.1 17.2 17.2 18.8 18.8 | line gold 2.1 18.8 5.2 17.2 6.8 | line gold 2.1 6.8 17.2 5.2 18.8 | disc gold 12 12 5.4 | disc light 10.6 10.4 2",
            "disc gold 12 12 9.4 | disc pink 6.2 13.6 1.7 | disc pink 17.8 13.6 1.7 | ring bark 1.6 8.2 10 1.9 185 355 | ring bark 1.6 15.8 10 1.9 185 355 | poly wine .8 7.6 13.6 16.4 13.6 15 17.4 12 19 9 17.4 | line white 1.5 8.6 13.9 15.4 13.9",
            "disc white 7 12.8 4.9 | disc white 17 12.8 4.9 | disc teal 4.9 13.2 2.7 | disc teal 14.9 13.2 2.7 | disc dark 4.5 13.2 1.5 | disc dark 14.5 13.2 1.5 | line bark 1.7 2.8 6.6 5.4 4.8 9.4 5.2 | line bark 1.7 13.6 5.6 16.8 4.4 20.4 5.8",
            "disc white 7 12.8 4.9 | disc white 17 12.8 4.9 | disc teal 9.1 13.2 2.7 | disc teal 19.1 13.2 2.7 | disc dark 9.5 13.2 1.5 | disc dark 19.5 13.2 1.5 | line bark 1.7 3.6 5.8 7.2 4.4 10.4 5.6 | line bark 1.7 14.6 5.2 18.6 4.8 21.2 6.6",
        };

        public static bool Of(string mesh, out int kind) { kind = -1; return mesh != null && mesh.Length == PAGE.Length + 1 && mesh.StartsWith(PAGE, StringComparison.Ordinal) && (kind = mesh[PAGE.Length] - '0') >= 0 && kind < KINDS; }

        // the card in a square of 24: how far a point is outside it; the tail's point is at (12, TIP)
        public const double LEFT = 1.7, TOP = 1.5, LOW = 17.9, TIP = 22.9; const double ROUND = 4.6, FOOT = 2.9;
        static double Card(double x, double y)
        {
            double dx = Math.Abs(x - 12) - (12 - LEFT - ROUND), dy = Math.Abs(y - (TOP + LOW) / 2) - ((LOW - TOP) / 2 - ROUND), box = Math.Min(0, Math.Max(dx, dy)) + TerraMath.JsHypot(Math.Max(0, dx), Math.Max(0, dy)) - ROUND;
            if (y <= LOW - 1.8 || y >= TIP) return Math.Min(box, y >= TIP ? TerraMath.JsHypot(x - 12, y - TIP) : box);
            double f = Math.Max(0, (TIP - y) / (TIP - LOW)), half = FOOT * Math.Min(1.3, Math.Pow(f, 1.25)); return Math.Min(box, (Math.Abs(x - 12) - half) * .82);
        }

        // n × n points of four bytes, the lowest row first; kind BLANK: the card without a picture
        public static byte[] Draw(int kind, int n)
        {
            var o = new byte[n * n * 4]; double unit = 24.0 / n; const double SMALL = .60; int m = (int)Math.Round(n * SMALL), left = (n - m) / 2, high = (int)Math.Round(n * (TOP + LOW) / 48 - m * .5); var pic = kind >= 0 ? Glyphs.Paint(ART[kind], m, Glyphs.Ink) : null;
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
            {
                double x = (i + .5) * unit, y = (n - 1 - j + .5) * unit, d = Card(x, y), a = 0, r = 0x4a, g = 0x34, b = 0x20;
                void On(int c, double k) { if (k <= 0) return; if (k > 1) k = 1; double under = a * (1 - k), all = k + under; r = ((c >> 16 & 255) * k + r * under) / all; g = ((c >> 8 & 255) * k + g * under) / all; b = ((c & 255) * k + b * under) / all; a = all; }
                double soft = 1 - Math.Max(0, Math.Min(1, (Card(x, y - .55) + .5) / 1.6)); On(0x4a3420, .42 * soft * soft); double In(double by) => .5 - (d + by) / unit;
                On(0x9a6a3c, In(0)); On(0xc99a62, In(.55)); double down = Math.Max(0, Math.Min(1, (y - TOP) / (LOW - TOP))); On(Mix(0xfffcf4, 0xf4e4c2, down * down), In(1.0));      // wood, its lit edge, paper
                if (pic != null) { int u = i - left, v = n - 1 - j - high; if (u >= 0 && u < m && v >= 0 && v < m) { int q = ((m - 1 - v) * m + u) * 4; On(pic[q] << 16 | pic[q + 1] << 8 | pic[q + 2], pic[q + 3] / 255.0); } }
                int at = (j * n + i) * 4; o[at] = (byte)Math.Round(r); o[at + 1] = (byte)Math.Round(g); o[at + 2] = (byte)Math.Round(b); o[at + 3] = (byte)Math.Round(a * 255);
            }
            return o;
        }
        static int Mix(int p, int q, double k) { int C(int s) => (int)Math.Round((p >> s & 255) * (1 - k) + (q >> s & 255) * k); return C(16) << 16 | C(8) << 8 | C(0); }

        // all of them side by side
        public static byte[] Picture()
        {
            var o = new byte[SIDE * KINDS * SIDE * 4]; for (int k = 0; k < KINDS; k++) { var one = Draw(k, SIDE); for (int j = 0; j < SIDE; j++) Array.Copy(one, j * SIDE * 4, o, (j * SIDE * KINDS + k * SIDE) * 4, SIDE * 4); } return o;
        }

        // how large a card is that has just come: it grows out of its tail's point and goes a little too far
        public static double Grown(double clear) { double k = Math.Max(0, Math.Min(1, clear)); return .35 + .65 * k + .38 * Math.Sin(Math.PI * k) * k; }
    }
}
