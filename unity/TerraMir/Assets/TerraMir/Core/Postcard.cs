// Step U842: «Снимок долины» (the page's takeSnap): which part of the screen a photograph takes, how large it is, and the postcard it can be put on: paper, a thin rule round the picture,
// the settlement's name and a line below, a stamp with a boat and its postmark. Pictures are four bytes a point, the lowest row first, as Unity's textures have them.
using System;

namespace TerraMir.Core
{
    public static class Postcard
    {
        public enum Of { Screen, Card, Square, Story }
        public static readonly Of[] ALL = { Of.Screen, Of.Card, Of.Square, Of.Story };
        public static string Name(Of k) => k == Of.Screen ? "Экран" : k == Of.Card ? "Открытка" : k == Of.Square ? "Квадрат" : "Сторис";
        public static string Sign(Of k) => k == Of.Screen ? "wide" : k == Of.Card ? "card" : k == Of.Square ? "square" : "tall";

        // the postcard, and on it the picture's left, top (from above) and size
        public const int WIDE = 1800, HIGH = 1200, LEFT = 54, TOP = 54, SEEN = WIDE - 2 * LEFT, TALL = 972, LONG = 1920;
        const int PAPER = 0xFBF4E4, SHADE = 0xE9DCC0, INK = 0x3B2A1C, BROWN = 0x8A6A47, STAMP = 0x2D8C8A, MARK = 0x33484F;

        // the points of the photograph itself, on a screen of so many
        public static (int W, int H) Size(Of k, double screenW, double screenH)
        {
            if (k == Of.Card) return (SEEN, TALL); if (k == Of.Square) return (1440, 1440); if (k == Of.Story) return (1080, 1920);
            double a = Math.Max(.4, Math.Min(2.6, screenW / Math.Max(1, screenH))); return a >= 1 ? (LONG, Even(LONG / a)) : (Even(LONG * a), LONG);
        }
        static int Even(double v) => (int)Math.Round(v / 2) * 2;

        // the part of the screen that will be on it, about the screen's middle: as high as the screen, or as wide where that is less. A postcard leaves room for its paper all round
        public static (double X, double Y, double W, double H) Window(Of k, double screenW, double screenH, double edge, double side = 0)      // side: the strip at the left and the right that the buttons need (step U922)
        {
            if (k == Of.Screen) return (0, 0, screenW, screenH); var (w, h) = Size(k, screenW, screenH); side = Math.Max(edge, side);
            double s = k == Of.Card ? Math.Min((screenH / 2 - edge) / (HIGH - TOP - TALL / 2.0), (screenW - 2 * side) / WIDE) : Math.Min((screenH - 2 * edge) / h, (screenW - 2 * side) / w); return ((screenW - w * s) / 2, (screenH - h * s) / 2, w * s, h * s);
        }
        // the camera's angle for a window that is only a part of the screen's height
        public static double Angle(double angle, double window, double screenH) => 2 * 180 / Math.PI * Math.Atan(Math.Tan(angle * Math.PI / 360) * window / screenH);

        public static string Residents(int n) => n + " " + (n % 10 == 1 && n % 100 != 11 ? "житель" : n % 10 >= 2 && n % 10 <= 4 && (n % 100 < 12 || n % 100 > 14) ? "жителя" : "жителей");
        static readonly string[] MONTHS = { "января", "февраля", "марта", "апреля", "мая", "июня", "июля", "августа", "сентября", "октября", "ноября", "декабря" };
        public static string Title(string town) => string.IsNullOrWhiteSpace(town) ? "Синий пролив" : town.Trim();
        public static string Line(string town, int residents, DateTime day) => (string.IsNullOrWhiteSpace(town) ? "" : "Синий пролив · ") + Residents(residents) + " · " + day.Day + " " + MONTHS[day.Month - 1] + " " + day.Year;
        public static string File(DateTime day) => "terramir-" + day.ToString("yyyyMMdd-HHmmss", System.Globalization.CultureInfo.InvariantCulture) + ".jpg";

        // every point covered: the game's own picture may have holes where glass or water was drawn
        public static byte[] Whole(byte[] px) { for (int k = 3; k < px.Length; k += 4) px[k] = 255; return px; }
        // a picture of one colour: nothing was drawn
        public static bool Flat(byte[] px) { int low = 765, high = 0; for (int k = 0; k + 3 < px.Length; k += 4 * 397) { int v = px[k] + px[k + 1] + px[k + 2]; low = Math.Min(low, v); high = Math.Max(high, v); } return high - low < 18; }

        static double Noise(int i, int j) { unchecked { uint h = (uint)(i * 374761393 + j * 668265263); h = (h ^ h >> 13) * 1274126177; return (h >> 16 & 255) / 255.0; } }
        static double Smooth(double a, double b, double x) { double t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }

        // photo: SEEN × TALL points; without one the place of the picture is left to be seen through, as the frame while one looks for the view
        public static byte[] Make(byte[] photo, Caption letters, string title, string line, string day)
        {
            if (photo != null && photo.Length != SEEN * TALL * 4) throw new ArgumentException("the photograph of a postcard has " + SEEN + " × " + TALL + " points"); var o = new byte[WIDE * HIGH * 4]; int right = LEFT + SEEN, foot = TOP + TALL;
            for (int j = 0; j < HIGH; j++)
            {
                int row = (HIGH - 1 - j) * WIDE * 4; bool beside = j >= TOP && j < foot; if (beside && photo != null) Buffer.BlockCopy(photo, (TALL - 1 - (j - TOP)) * SEEN * 4, o, row + LEFT * 4, SEEN * 4);
                for (int i = 0; i < WIDE; i++)
                {
                    int at = row + i * 4; if (beside && i >= LEFT && i < right) { if (photo != null) for (; i < right; i++) o[row + i * 4 + 3] = 255; i = right - 1; continue; } o[at + 3] = 255;
                    double rim = Math.Min(Math.Min(i, WIDE - 1 - i), Math.Min(j, HIGH - 1 - j)), grain = (Noise(i, j) - .5) * 3 + (Noise(i / 3, j / 9) - .5) * 3, k = 1 - Smooth(0, 90, rim); o[at] = Tone(PAPER >> 16, SHADE >> 16, k * .5, grain); o[at + 1] = Tone(PAPER >> 8, SHADE >> 8, k * .5, grain); o[at + 2] = Tone(PAPER, SHADE, k * .5, grain);
                }
            }
            // the rule about the picture, with a little shade where the picture lies in the paper
            void Dot(int i, int j, int ink, double a) { if (i >= 0 && j >= 0 && i < WIDE && j < HIGH) Caption.Mix(o, ((HIGH - 1 - j) * WIDE + i) * 4, ink, a); }
            for (int d = 0; d < 12; d++) { double a = d < 2 ? .55 : .20 * (1 - d / 12.0); for (int i = LEFT + d; i < right - d; i++) { Dot(i, TOP + d, INK, a); if (d < 2) Dot(i, foot - 1 - d, INK, a * .6); } for (int j = TOP + d + 1; j < foot - (d < 2 ? d + 1 : 0); j++) { Dot(LEFT + d, j, INK, a * (d < 2 ? 1 : .6)); if (d < 2) Dot(right - 1 - d, j, INK, a * .6); } }
            for (int e = 0; e < 2; e++) { int b = 9; for (int i = LEFT - b; i < right + b; i++) { Dot(i, TOP - b - e, BROWN, .55); Dot(i, foot + b + e, BROWN, .55); } for (int j = TOP - b; j < foot + b; j++) { Dot(LEFT - b - e, j, BROWN, .55); Dot(right + b + e, j, BROWN, .55); } }
            const int room = 1180; double size = letters.Fit(title, 74, room), small = letters.Fit(line, 40, room); letters.Write(o, WIDE, HIGH, title, LEFT + 4, foot + 92, size, INK, .95); letters.Write(o, WIDE, HIGH, line, LEFT + 6, foot + 145, small, BROWN);
            Stamp(o, letters, day); return o;
        }
        static byte Tone(int a, int b, double k, double grain) { double x = a & 255, y = b & 255, v = x + (y - x) * k + grain; return (byte)(v < 0 ? 0 : v > 255 ? 255 : v); }

        // a stamp with scalloped edges at the lower right corner, set a little askew, half on the picture, and the postmark over its side
        const double SX = WIDE - LEFT - 92, SY = HIGH - 134, HALF = 78, TALLER = 92, TILT = .07;
        static void Stamp(byte[] o, Caption letters, string day)
        {
            const int n = 118; var boat = Glyphs.Draw("boat", n, 0xffffff); double co = Math.Cos(TILT), si = Math.Sin(TILT);
            for (int j = (int)(SY - TALLER - 24); j < HIGH && j < SY + TALLER + 24; j++) for (int i = (int)(SX - HALF - 24); i < WIDE && i < SX + HALF + 24; i++)
            {
                int at = ((HIGH - 1 - j) * WIDE + i) * 4; double x = i + .5 - SX, y = j + .5 - SY, u = x * co + y * si, v = y * co - x * si; double shade = Edge(u - 4, v - 7); Caption.Mix(o, at, 0x201810, .34 * (1 - Smooth(-6, 9, shade)));
                double e = Edge(u, v), k = 1 - Smooth(-.7, .7, e); if (k <= 0) continue; Caption.Mix(o, at, 0xFFFDF6, k); double inner = Math.Max(Math.Abs(u) - (HALF - 15), Math.Abs(v) - (TALLER - 15)), f = 1 - Smooth(-.7, .7, inner); if (f <= 0) continue;
                Caption.Mix(o, at, STAMP, f); Caption.Mix(o, at, 0xBFE6E0, f * .75 * Smooth(30, -TALLER, v)); double sea = v - 38 - 3.5 * Math.Sin(u * .16); Caption.Mix(o, at, 0x1D6E78, f * (1 - Smooth(.8, -.8, sea))); double sun = Math.Sqrt((u - 34) * (u - 34) + (v + 46) * (v + 46)) - 13; Caption.Mix(o, at, 0xFFE9A8, f * (1 - Smooth(-.8, .8, sun)));
                double bx = u + n / 2.0 + 4, by = v + n / 2.0 + 2; if (bx >= 0 && by >= 0 && bx < n - 1 && by < n - 1) { int p = (int)bx, q = (int)by; double r = bx - p, s = by - q; double Of(int c) { double At(int a, int b) => boat[((n - 1 - b) * n + a) * 4 + c]; return (At(p, q) * (1 - r) + At(p + 1, q) * r) * (1 - s) + (At(p, q + 1) * (1 - r) + At(p + 1, q + 1) * r) * s; } double a = Of(3) / 255; if (a > .01) Caption.Mix(o, at, (int)Of(0) << 16 | (int)Of(1) << 8 | (int)Of(2), a * f); }
            }
            // the postmark: two rings with the day between two lines, and waves that run to the left
            const double px = SX - 128, py = SY + 22, R = 70;
            for (int j = (int)(py - R - 4); j < HIGH && j < py + R + 4; j++) for (int i = (int)(px - 330); i < px + R + 4; i++)
            {
                double x = i + .5 - px, y = j + .5 - py, d = Math.Sqrt(x * x + y * y), a = Math.Max(Ring(d - R, 2.2), Ring(d - R + 13, 1.1)); if (Math.Abs(x) < R - 15 && d < R - 13) a = Math.Max(a, Ring(Math.Abs(y) - 21, 1.0));
                if (d > R && x < 0) for (int w = -2; w <= 2; w++) a = Math.Max(a, Ring(y - w * 18 - 5 * Math.Sin(x * .085), 1.5) * Smooth(-326, -292, x)); if (a > 0) Dotted(o, i, j, a * (.42 + .30 * Noise(i / 2, j / 2)));
            }
            double wide = letters.Width(day, 26); letters.Write(o, WIDE, HIGH, day, px - wide / 2, py + 9, 26, MARK, .72);
        }
        static void Dotted(byte[] o, int i, int j, double a) { if (i >= 0 && i < WIDE && j >= 0 && j < HIGH) Caption.Mix(o, ((HIGH - 1 - j) * WIDE + i) * 4, MARK, a); }
        static double Ring(double d, double half) => 1 - Smooth(half - .6, half + .6, Math.Abs(d));
        // how far outside the stamp's edge, its scallops cut out
        static double Edge(double u, double v)
        {
            double box = Math.Max(Math.Abs(u) - HALF, Math.Abs(v) - TALLER), step = 13, cu = u - Math.Round(u / step) * step, cv = v - Math.Round(v / step) * step, a = Math.Sqrt(cu * cu + (Math.Abs(v) - TALLER) * (Math.Abs(v) - TALLER)), b = Math.Sqrt(cv * cv + (Math.Abs(u) - HALF) * (Math.Abs(u) - HALF)); return Math.Max(box, 4.2 - Math.Min(a, b));
        }
    }
}
