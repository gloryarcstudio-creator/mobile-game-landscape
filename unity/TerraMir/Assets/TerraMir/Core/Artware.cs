// Step U1283: the things of a painter for «Картина своей рукой», painted here as pictures with a clear ground (rows from below, 4 bytes a point): the pans of the paint box, brushes, blots, a jar of water,
// the box itself, the table it lies on and the frame of a finished picture.
using System;

namespace TerraMir.Core
{
    public static class Artware
    {
        struct Ink { public double R, G, B, A; public void Over(double r, double g, double b, double a) { if (a <= 0) return; if (a > 1) a = 1; double all = a + A * (1 - a); R = (r * a + R * A * (1 - a)) / all; G = (g * a + G * A * (1 - a)) / all; B = (b * a + B * A * (1 - a)) / all; A = all; } public void Over(int hex, double a, double k = 1) => Over((hex >> 16 & 255) / 255.0 * k, (hex >> 8 & 255) / 255.0 * k, (hex & 255) / 255.0 * k, a); }
        static byte[] Painted(int w, int h, Action<double, double, Ink[]> at)
        {
            var px = new byte[w * h * 4]; var ink = new Ink[1]; for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) { ink[0] = default; at(i + .5, h - j - .5, ink); int q = (j * w + i) * 4; px[q] = Byte(ink[0].R); px[q + 1] = Byte(ink[0].G); px[q + 2] = Byte(ink[0].B); px[q + 3] = Byte(ink[0].A); } return px;
        }
        static byte Byte(double v) => (byte)Math.Max(0, Math.Min(255, v * 255 + .5));
        static double Smooth(double a, double b, double x) { double t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }
        // how far a point is outside a box with round corners (less than 0: inside)
        static double Box(double x, double y, double hx, double hy, double r) { double qx = Math.Abs(x) - hx + r, qy = Math.Abs(y) - hy + r, ox = Math.Max(qx, 0), oy = Math.Max(qy, 0); return Math.Sqrt(ox * ox + oy * oy) + Math.Min(Math.Max(qx, qy), 0) - r; }
        static double In(double far) => Math.Max(0, Math.Min(1, .5 - far));
        static double Noise(double x, double y) => TerraMath.VNoise(x, y) * 2 - 1;

        // a pan with paint: the enamel, the well, the wet paint that is worn out in the middle
        public const int PAN = 112;
        public static byte[] Pan(int paint) => Painted(PAN, PAN, (x, y, k) =>
        {
            double u = x - PAN / 2.0, v = y - PAN / 2.0, outer = Box(u, v, 50, 50, 18), well = Box(u, v, 40, 40, 12), lean = (u + v) / 100; k[0].Over(0x2b1a10, .42 * Math.Max(0, 1 - Math.Max(0, Box(u - 1.5, v - 3.5, 49, 49, 18)) / 5)); k[0].Over(.99 - .10 * Math.Max(0, lean), .97 - .11 * Math.Max(0, lean), .92 - .12 * Math.Max(0, lean), In(outer)); k[0].Over(0x8d7f70, .55 * In(Math.Abs(outer + 1) - .6)); if (well > 1) return;
            int hex = paint < Watercolour.WATER ? Watercolour.HEX[paint] : 0xcfe9ef; double clouds = Noise(x / 17 + paint * 7, y / 17) * .6 + Noise(x / 7, y / 7 + paint * 3) * .4, worn = Math.Exp(-(Math.Pow((u + 3) / 22, 2) + Math.Pow((v - 2) / 19, 2))), wall = Smooth(-9, 0, well), lit = .80 + .07 * clouds + .26 * worn - .20 * wall + .10 * lean; k[0].Over(hex, In(well), lit);
            double shade = Math.Max(0, 1 - (v + 40) / 13) * .34 + Math.Max(0, 1 - (u + 40) / 11) * .20; k[0].Over(.12, .06, .04, shade * In(well)); double wet = Math.Exp(-(Math.Pow((u + 14 + (v + 17) * .5) / 15, 2) + Math.Pow((v + 17) / 4.2, 2))) * .62 + Math.Exp(-(Math.Pow((u - 21) / 5, 2) + Math.Pow((v - 20) / 3.2, 2))) * .26; k[0].Over(1, 1, .98, wet * In(well));
        });

        // a blot of water and paint, white: whoever draws it gives the colour
        public const int BLOT = 96;
        public static byte[] Blot(int seed) => Painted(BLOT, BLOT, (x, y, k) =>
        {
            double u = x - BLOT / 2.0, v = y - BLOT / 2.0, a = Math.Atan2(v, u), r = 39 + 1.9 * Math.Sin(a * 3 + seed * 1.9) + 1.3 * Math.Sin(a * 5 + seed * .7) + .8 * Math.Sin(a * 9 + seed * 3.1), far = Math.Sqrt(u * u + v * v) - r; if (far > 1) return; double rim = Math.Exp(-Math.Pow((far + 2.6) / 2.7, 2)), c = .74 + .12 * Noise(x / 13 + seed * 9, y / 13) + .07 * Noise(x / 4, y / 4 + seed); k[0].Over(1, 1, 1, In(far) * Math.Min(1, c + .30 * rim));
        });

        // a brush lying with its tip to the left; the hair apart, white, so that it can take the colour of the paint
        public const int BRUSHW = 224, BRUSHH = 56; static readonly double[] TIP = { 5.5, 11, 18 }, LONG = { 34, 42, 46 };
        public static byte[] Brush(int size, bool hair) => Painted(BRUSHW, BRUSHH, (x, y, k) => Lying(x, y, k, size, hair));
        // the same in the hand of the one who paints: the tip is at HELDX, HELDY from the upper left, in parts of the picture
        public const int HELD = 200; public const double HELDX = .09, HELDY = .14; public static byte[] Held(int size, bool hair) => Painted(HELD, HELD, (x, y, k) => { const double TILT = .74; double u = x - HELDX * HELD, v = y - HELDY * HELD, c = Math.Cos(TILT), s = Math.Sin(TILT); double px = u * c + v * s + 6, py = -u * s + v * c + BRUSHH / 2.0; if (py > -6 && py < BRUSHH + 6) Lying(px, py, k, size, hair); });
        static void Lying(double x, double y, Ink[] k, int size, bool hair)
        {
            double v = y - BRUSHH / 2.0, tip = TIP[size], hairs = 6 + LONG[size], metal = hairs + 30, end = BRUSHW - 7, s = Math.Max(0, Math.Min(1, (x - 6) / LONG[size]));
            if (hair) { double half = size == 2 ? tip * (.86 + .14 * Math.Sin(s * Math.PI)) * Smooth(-.10, .12, s + .03 * Math.Sin(v * 1.7)) : tip * Math.Pow(s, .62) * (1.16 - .16 * s); double far = Math.Max(Math.Abs(v) - half, Math.Max(6 - x, x - hairs - 2)); double l = .80 + .20 * Noise(v * 1.1, 3) - .22 * Math.Max(0, v / (half + 1)) + .10 * (1 - s); k[0].Over(l, l, l, In(far)); return; }
            double neck = tip * 1.0, b = neck * (1 - .10 * (x - hairs) / 30), m = Math.Max(Math.Abs(v) - b, Math.Max(hairs - x, x - metal)); double w = (x - metal) / (end - metal), hold = w < 0 ? 0 : (neck * .9 * (1 - w) + 2.4 * w) + 2.6 * Math.Sin(Math.Min(1, w * 2.6) * Math.PI) * (size + 1) * .5, h = Math.Max(Math.Abs(v) - hold, Math.Max(metal - x, x - end));
            k[0].Over(.10, .05, .03, .30 * Math.Max(0, 1 - Math.Max(0, Math.Max(Math.Abs(v - 3) - Math.Max(hold, x < metal ? b : 0), Math.Max(hairs - x, x - end))) / 4)); double lit = 1.05 - .5 * Math.Max(0, v / (hold + 1)) + .35 * Math.Exp(-Math.Pow((v + hold * .42) / (hold * .20 + .6), 2)); k[0].Over(w > .84 ? 0xe9d6a8 : size == 0 ? 0x2f7d78 : size == 1 ? 0x9c3d2e : 0x33507f, In(h), lit); if (w > .815 && w < .84) k[0].Over(0xf4e6bd, In(h), lit);
            double shine = .62 + .42 * Math.Exp(-Math.Pow((v + b * .35) / (b * .34 + .5), 2)) - .22 * Math.Max(0, v / b); foreach (double ring in new[] { hairs + 7, hairs + 11, metal - 5 }) shine -= .22 * Math.Exp(-Math.Pow((x - ring) / .9, 2)); k[0].Over(shine * .98, shine * .94, shine * .84, In(m));
        }

        // a glass of water, seen from above and from the side
        public const int JARW = 112, JARH = 128;
        public static byte[] Jar() => Painted(JARW, JARH, (x, y, k) =>
        {
            double u = x - JARW / 2.0, half = 43 - (y - 22) * .075, side = Math.Max(Math.Abs(u) - half, 0), foot = (y - 104) - 10 * Math.Sqrt(Math.Max(0, 1 - u * u / (half * half))), mouth = Ell(u, y - 22, 43, 11), body = y < 22 ? mouth : Math.Max(Math.Abs(u) - half, foot); k[0].Over(.10, .05, .03, .34 * Math.Exp(-Math.Pow(Math.Max(0, Ell(u - 3, y - 109, 41, 10)) / 3.2, 2)));
            double glass = Math.Min(body, mouth); k[0].Over(.86, .95, .95, .42 * In(glass)); double top = Ell(u, y - 44, 40.5, 9.5), water = y < 44 ? top : Math.Max(Math.Abs(u) - half + 3, foot + 4); k[0].Over(.50 + .14 * (y - 44) / 70, .76 + .06 * (y - 44) / 70, .84, .72 * In(Math.Min(water, top))); k[0].Over(.78, .92, .95, .70 * In(top)); k[0].Over(1, 1, 1, .50 * In(Math.Abs(top + 1) - .8)); k[0].Over(1, 1, 1, .78 * In(Math.Abs(mouth + .8) - 1.1)); k[0].Over(.35, .52, .56, .35 * In(Math.Abs(glass) - .8));
            double l = Math.Exp(-Math.Pow((u + 29) / 3.6, 2)) * Smooth(30, 48, y) * Smooth(104, 84, y) * .75 + Math.Exp(-Math.Pow((u - 33) / 1.8, 2)) * Smooth(36, 52, y) * Smooth(100, 80, y) * .45; k[0].Over(1, 1, 1, l); _ = side;
        });
        static double Ell(double x, double y, double a, double b) { double q = Math.Sqrt(x * x / (a * a) + y * y / (b * b)); return (q - 1) * Math.Min(a, b); }

        // the open box: enamel with a dark floor; w, h: its size
        public static byte[] Tin(int w, int h) => Painted(w, h, (x, y, k) =>
        {
            double u = x - w / 2.0, v = y - h / 2.0, outer = Box(u, v - -1, w / 2.0 - 5, h / 2.0 - 6, 14), floor = Box(u, v + 1, w / 2.0 - 12, h / 2.0 - 13, 9), lean = v / h; k[0].Over(.10, .05, .03, .44 * Math.Max(0, 1 - Math.Max(0, Box(u - 1, v - 3, w / 2.0 - 5, h / 2.0 - 6, 14)) / 5)); k[0].Over(.98 - .09 * lean, .955 - .10 * lean, .89 - .12 * lean, In(outer)); k[0].Over(0x7a6a58, .6 * In(Math.Abs(outer + .8) - .5)); double deep = .86 + .05 * Noise(x / 9, y / 9) - .24 * Math.Max(0, 1 + floor / 7) * (v < 0 ? 1 : .45); k[0].Over(.80 * deep, .775 * deep, .70 * deep, In(floor));
        });

        // the table: boards, warm and quiet
        public const int TABLEW = 512, TABLEH = 288;
        public static byte[] Table() => Painted(TABLEW, TABLEH, (x, y, k) =>
        {
            const double B = TABLEH / 5.0; int board = (int)(y / B); double v = y - board * B, shift = board * 173.0, ring = Noise((x + shift) / 90, y / 9.0 + board * 31) * 1.7 + Noise((x + shift) / 210, y / 30.0 + board * 11) * 2.2, grain = Math.Sin((y / 3.4 + ring * 3.1)) * .5 + .5, fine = Noise((x + shift) / 26, y * 1.3); double tone = .93 + .07 * Noise(board * 3.7, 1.5) + .055 * (grain - .5) + .030 * fine, seam = Math.Max(Math.Exp(-v / 1.1), Math.Exp(-(B - v) / 1.0)), end = (x + shift * 1.7) % 430, joint = end < 430 ? Math.Exp(-Math.Abs(end - 215) / .9) : 0;
            double far = Math.Pow((x / TABLEW - .5) * 1.25, 2) + Math.Pow((y / TABLEH - .5) * 1.25, 2), dusk = 1.08 - .52 * far; tone *= dusk * (1 - .50 * seam) * (1 - .42 * joint); k[0].Over(.655 * tone, .470 * tone, .302 * tone, 1);
        });

        // the frame of a finished picture: wood, a mount of card, the window (WINDOW…: where the picture lies, in parts of the frame, from above)
        public const int FRAMEW = 400, FRAMEH = 348; public const double WINX = 42.0 / FRAMEW, WINY = 42.0 / FRAMEH, WINW = 316.0 / FRAMEW, WINH = 260.0 / FRAMEH;
        public static byte[] Frame(int wood) => Painted(FRAMEW, FRAMEH, (x, y, k) =>
        {
            double left = x, top = y, right = FRAMEW - x, low = FRAMEH - y, off = Math.Min(Math.Min(left, right), Math.Min(top, low)); bool flat = Math.Min(top, low) < Math.Min(left, right); const double RIM = 24, EDGE = 4; if (off < EDGE) { k[0].Over(.08, .04, .02, .26 * off / EDGE); return; } double s = (off - EDGE) / (RIM - EDGE); if (s < 1)
            {
                double along = flat ? x : y, across = off, grain = Noise(along / 46 + (flat ? 7 : 31), across * .9) * .09 + Noise(along / 15, across * 2.1 + (top < low ? 3 : 9)) * .04, round = Math.Sin(s * Math.PI), face = flat ? top < low ? 1.10 : .80 : left < right ? 1.0 : .88; double lit = face * (.78 + .30 * round) * (1 + grain); if (s > .74 && s < .84) lit *= 1.28; if (s > .84) lit *= .74; double mitre = Math.Abs(Math.Min(left, right) - Math.Min(top, low)); lit *= 1 - .35 * Math.Exp(-mitre / .9); k[0].Over(wood == 0 ? 0xb47a3c : wood == 1 ? 0xe6d3a6 : 0x6f4a33, 1, lit); return;
            }
            double wx = Math.Max(WINX * FRAMEW - x, x - (WINX + WINW) * FRAMEW), wy = Math.Max(WINY * FRAMEH - y, y - (WINY + WINH) * FRAMEH), win = Math.Max(wx, wy), card = .985 + .012 * Noise(x / 3, y / 3); card -= .16 * Math.Exp(-(off - RIM) / 2.4) * (top < low || left < right ? 1 : .5); k[0].Over(.985 * card, .955 * card, .885 * card, 1); if (win < 2.6) { double bevel = wy > wx ? top < low ? .80 : 1.03 : left < right ? .86 : 1.0; k[0].Over(bevel, bevel * .98, bevel * .93, In(win - 2.1)); }
        });

        // a finished picture in its frame, in the middle of a square with a clear ground; pic: rows from below
        public static byte[] Hung(int wood, byte[] pic, int pw, int ph, int side)
        {
            var frame = Frame(wood); var o = new byte[side * side * 4]; double high = side * (double)FRAMEH / FRAMEW, low = (side - high) / 2; for (int j = 0; j < side; j++) for (int i = 0; i < side; i++)
            {
                double r = 0, g = 0, b = 0, a = 0; for (int s = 0; s < 9; s++)
                {
                    double x = (i + (s % 3 + .5) / 3) / side, y = (j + (s / 3 + .5) / 3 - low) / high; if (y < 0 || y >= 1) continue; double u = (x - WINX) / WINW, v = (y - (1 - WINY - WINH)) / WINH; if (u >= 0 && u < 1 && v >= 0 && v < 1 && pic != null) { int q = (Math.Min(ph - 1, (int)(v * ph)) * pw + Math.Min(pw - 1, (int)(u * pw))) * 4; r += pic[q]; g += pic[q + 1]; b += pic[q + 2]; a += 1; continue; }
                    int f = (Math.Min(FRAMEH - 1, (int)(y * FRAMEH)) * FRAMEW + Math.Min(FRAMEW - 1, (int)(x * FRAMEW))) * 4; double k = frame[f + 3] / 255.0; r += frame[f] * k; g += frame[f + 1] * k; b += frame[f + 2] * k; a += k;
                }
                if (a <= 0) continue; int to = (j * side + i) * 4; o[to] = (byte)(r / a); o[to + 1] = (byte)(g / a); o[to + 2] = (byte)(b / a); o[to + 3] = (byte)(a / 9 * 255);
            }
            return o;
        }
        // the same picture for Shaders/Canvas: the root of the linear colour, all of it painted from the beginning
        public static byte[] Canvas(byte[] px) { var to = new byte[256]; for (int v = 0; v < 256; v++) to[v] = (byte)(Math.Sqrt(Math.Pow(v / 255.0, 2.2)) * 255 + .5); var o = new byte[px.Length]; for (int q = 0; q < px.Length; q += 4) { o[q] = to[px[q]]; o[q + 1] = to[px[q + 1]]; o[q + 2] = to[px[q + 2]]; o[q + 3] = 0; } return o; }

        // a soft shadow: its edge is an eighth of the picture
        public const int SHADE = 64; public static byte[] Shade() => Painted(SHADE, SHADE, (x, y, k) => { double far = Box(x - SHADE / 2.0, y - SHADE / 2.0, 24, 24, 5); k[0].Over(.09, .04, .02, 1 - Smooth(-4, 8, far)); });
        // the ring about the paint in use
        public const int RING = 112; public static byte[] Ring() => Painted(RING, RING, (x, y, k) => { double far = Box(x - RING / 2.0, y - RING / 2.0, 51, 51, 20); k[0].Over(.05, .18, .20, .35 * Math.Max(0, 1 - Math.Abs(far) / 4.5)); k[0].Over(1, 1, 1, In(Math.Abs(far + .5) - 2.6)); k[0].Over(0x1f8f8f, In(Math.Abs(far + .5) - 1.5)); });
    }
}
