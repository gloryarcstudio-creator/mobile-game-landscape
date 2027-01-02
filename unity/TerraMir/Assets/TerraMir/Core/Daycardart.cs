// Step U1279: the postcards of the neighbours (Core/Daycard) as pictures: in front a view painted like an old travel poster (the small scene of Core/Toybox is laid on it by Runtime/DaycardPanel), paper behind, a perforated stamp, a postmark with the day.
// Four bytes a point, the lowest row first, as Unity's textures have them. Colours are as on the screen (sRGB).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Daycardart
    {
        public const int WIDE = 336, HIGH = 240, STAMPW = 104, STAMPH = 124, POSTW = 236, POSTH = 152, RING = 116, RINGX = 62, RINGY = 74; public const double MARGIN = .045, BAND = .235;      // of the height: the white border, the dark strip below with the words
        // sky above, sky below, sun, far, middle, near, the strip with the words
        static readonly int[][] WATERS = { new[] { 0x74bfd6, 0xf1f2d6, 0xfff6cf, 0x7fb59c, 0x3fa3ab, 0x23808f, 0x11505f }, new[] { 0xee9a72, 0xffe3b4, 0xfff4d2, 0xb56c7c, 0x4795a0, 0x2f7186, 0x56304d }, new[] { 0xa3b2e0, 0xfce5d3, 0xfff6df, 0x8292bc, 0x58a5b5, 0x3b829e, 0x2c416e } };
        static readonly int[][] CRAFTS = { new[] { 0xf3ca77, 0xfae7b8, 0xfff6d8, 0xe9b25a, 0xc68647, 0xa3652f, 0x5e3618 }, new[] { 0xefa790, 0xfbd8c6, 0xfff0e4, 0xe08b74, 0xbb7a55, 0x96583a, 0x5f2c2b }, new[] { 0x95cabd, 0xd2eadd, 0xf4fbf0, 0x74b3a5, 0xbd8750, 0x986236, 0x1d5051 } };
        static readonly int[][] GAMES = { new[] { 0xf5ad84, 0xfff1d2, 0xfff8e2, 0xf0c070, 0x9cc464, 0x74a84a, 0x7c3527 }, new[] { 0x9ccfe3, 0xfdf4d8, 0xfffbe6, 0xbcd9a0, 0x93c061, 0x6ba147, 0x205667 }, new[] { 0xd2aed8, 0xffefdf, 0xfff8ea, 0xe7bfae, 0x97bf6a, 0x6fa24f, 0x57356c } };
        static readonly int[][] WALKS = { new[] { 0x86c7df, 0xf5f4d9, 0xfff8da, 0xaed3a6, 0x83ba6f, 0x5d9b4b, 0x285331 }, new[] { 0xf2bd80, 0xfff3d2, 0xfffae2, 0xd6bd7c, 0xa8b560, 0x739d4a, 0x5c4421 }, new[] { 0xb1bee9, 0xfcebda, 0xfff7e8, 0xa0b7cb, 0x7fab9d, 0x5d956a, 0x2e4c5b } };
        static readonly int[] NIGHT = { 0x14254d, 0x56699e, 0xfff2cc, 0x34477a, 0x26396a, 0x1b2b54, 0x101c3b };
        static readonly int[] FLAGS = { 0xd9534a, 0xf2b53d, 0x2f8f8a, 0xf7ead0, 0x6a7fc0 };
        static bool Dark(Freetime.What w) => w is Freetime.What.Stars or Freetime.What.Skyfire or Freetime.What.Beacon;
        public static int[] Palette(int what) { var w = (Freetime.What)what; if (Dark(w)) return NIGHT; int g = Freetime.Group(w), k = (what * 7 + what / 3) % 3; return (g == Freetime.WATER ? WATERS : g == Freetime.CRAFTS ? CRAFTS : g == Freetime.GAMES ? GAMES : WALKS)[k]; }

        struct Ink
        {
            public double R, G, B; public static Ink Of(int hex) => new Ink { R = (hex >> 16 & 255) / 255.0, G = (hex >> 8 & 255) / 255.0, B = (hex & 255) / 255.0 };
            public void Over(Ink c, double a) { if (a <= 0) return; if (a > 1) a = 1; R += (c.R - R) * a; G += (c.G - G) * a; B += (c.B - B) * a; } public void Light(double k) { R *= k; G *= k; B *= k; }
        }
        static double Hash(int x, int y) { unchecked { uint h = (uint)(x * 374761393) + (uint)(y * 668265263); h = (h ^ h >> 13) * 1274126177; return ((h ^ h >> 16) & 0xffff) / 65535.0; } }
        static double Smooth(double a, double b, double x) { double t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }
        static double Len(double x, double y) => Math.Sqrt(x * x + y * y);

        // the view: x from 0 to wide, y from 0 (below) to 1; px: how large a point is. Everything is filled with soft edges of one point
        sealed class View
        {
            readonly double wide, px; readonly int what, kind, seed; readonly Ink[] p = new Ink[7]; readonly Ink white = Ink.Of(0xfffdf2); readonly bool night; readonly Ink[] flags = new Ink[FLAGS.Length]; readonly double sunX, sunY, sunR; readonly double[] clouds, trees, stars;
            public View(int what, double wide, double px)
            {
                this.what = what; this.wide = wide; this.px = px; var c = Palette(what); for (int k = 0; k < 7; k++) p[k] = Ink.Of(c[k]); for (int k = 0; k < flags.Length; k++) flags[k] = Ink.Of(FLAGS[k]); var w = (Freetime.What)what; night = Dark(w); kind = w is Freetime.What.Skyfire ? Freetime.WATER : w is Freetime.What.Stars ? Freetime.WALKS : Freetime.Group(w); seed = what * 13 + 5;
                double R(int k) => Hash(seed, k); sunX = wide * (R(1) < .5 ? .17 + .10 * R(2) : .74 + .10 * R(2)); sunY = night ? .80 : kind == Freetime.WATER ? .60 + .12 * R(3) : .74 + .08 * R(3); sunR = night ? .060 : .085 + .03 * R(4);
                clouds = new double[9]; for (int k = 0; k < 3; k++) { clouds[k * 3] = wide * ((k + .15 + .7 * R(10 + k)) / 3); clouds[k * 3 + 1] = .70 + .20 * R(20 + k); clouds[k * 3 + 2] = .045 + .035 * R(30 + k); }
                trees = new double[14 * 3]; for (int k = 0; k < 14; k++) { trees[k * 3] = wide * ((k + .2 + .6 * R(40 + k)) / 14); trees[k * 3 + 1] = .050 + .045 * R(60 + k); trees[k * 3 + 2] = R(80 + k); }
                stars = new double[40 * 3]; for (int k = 0; k < 40; k++) { stars[k * 3] = wide * R(100 + k); stars[k * 3 + 1] = .40 + .58 * R(150 + k); stars[k * 3 + 2] = .0022 + .0045 * R(200 + k) * R(250 + k); }
            }
            double In(double d) => Math.Max(0, Math.Min(1, .5 - d / px));      // d: how far outside the edge
            double Cloud(double x, double y, int k) { double cx = clouds[k * 3], cy = clouds[k * 3 + 1], r = clouds[k * 3 + 2], d = Math.Min(Len(x - cx, y - cy - r * .35) - r, Math.Min(Len(x - cx + r * 1.15, y - cy) - r * .66, Len(x - cx - r * 1.10, y - cy) - r * .74)); return In(Math.Max(d, cy - r * .42 - y)); }
            double Hill(double x, double at, double high, int k) => at + high * (.55 * Math.Sin(x * (2.1 + .7 * Hash(seed, 300 + k)) + 6.28 * Hash(seed, 310 + k)) + .30 * Math.Sin(x * (4.6 + k) + 6.28 * Hash(seed, 320 + k)) + .07 * Math.Sin(x * 13 + k));
            void Sky(ref Ink c, double x, double y)
            {
                double t = Smooth(.25, 1, y); c = p[1]; c.Over(p[0], t); double d = Len(x - sunX, y - sunY); if (night)
                {
                    for (int k = 0; k < 40; k++) { double r = stars[k * 3 + 2], e = Len(x - stars[k * 3], y - stars[k * 3 + 1]); if (e < r * 6) { c.Over(p[2], .9 * In(e - r)); c.Over(p[2], .16 * Math.Max(0, 1 - e / (r * 6))); } } c.Over(p[2], .22 * Math.Exp(-Math.Max(0, d - sunR) * 9)); c.Over(p[2], In(d - sunR) * (1 - In(Len(x - sunX - sunR * .45, y - sunY - sunR * .18) - sunR * .86))); return;      // the moon is a sickle
                }
                c.Over(p[2], .55 * Math.Exp(-Math.Max(0, d - sunR) * 5.5)); c.Over(p[2], In(d - sunR)); c.Over(white, .55 * In(d - sunR * .80)); for (int k = 0; k < 3; k++) { double a = Cloud(x, y, k); if (a > 0) { double low = clouds[k * 3 + 1] - clouds[k * 3 + 2] * .42; var shade = white; shade.Over(p[0], .30 * (1 - Smooth(low, low + clouds[k * 3 + 2] * .9, y))); c.Over(shade, .92 * a); } }
            }
            void Trees(ref Ink c, double x, double y, double at, double high, int layer, Ink of)
            {
                for (int k = 0; k < 14; k++)
                {
                    double tx = trees[k * 3] + layer * .09, s = trees[k * 3 + 1] * (layer == 0 ? .75 : 1.1), g = Hill(tx, at, high, layer); if (trees[k * 3 + 2] < .45 || Math.Abs(x - tx) > s || y < g - .02 || y > g + s * 2.4) continue; double up = (y - g) / s; var tint = of; tint.Light(x < tx ? 1.04 : .90); if (trees[k * 3 + 2] > .74) { double half = .62 * (1.9 - up) / 1.9 * (1 + .18 * Math.Abs((up * 3) % 1 - .5)); c.Over(tint, In(Math.Max(Math.Abs(x - tx) - s * half, y - g - s * 1.9))); } else { c.Over(tint, In(Len(x - tx, y - g - s * 1.05) - s * .62)); c.Over(tint, In(Math.Max(Math.Abs(x - tx) - s * .09, y - g - s))); }
                }
            }
            void Sea(ref Ink c, double x, double y)
            {
                // an island far off, then four rows of waves with light crests; under the sun they glitter
                double ix = wide - sunX, il = .385, top = il + .13 * Math.Exp(-Math.Pow((x - ix) / .26, 2)) + .065 * Math.Exp(-Math.Pow((x - ix + .25) / .13, 2)) + .012 * Math.Sin(x * 31); if (top > il + .004) { var far = p[3]; far.Light(.94 + .12 * Smooth(il, il + .16, y)); c.Over(far, In(y - top)); } double sea = .392; if (y < sea + .01) { var w = p[4]; w.Over(p[1], .40 * Smooth(.27, sea, y)); w.Over(p[5], .75 * Smooth(.30, .16, y)); c.Over(w, In(y - sea)); c.Over(p[2], (night ? .55 : .75) * In(y - sea) * Smooth(.13 * (1.2 - y), 0, Math.Abs(x - sunX)) * Smooth(.45, .75, .5 + .5 * Math.Sin(y * 190 + Math.Sin(x * 23) * 1.4))); }
                for (int k = 0; k < 3; k++) { double l = .17 + .02 * k, at = .335 - k * .052, ph = 6.28 * Hash(seed, 400 + k), u = (x / l + ph) % 1, crest = at + .017 * (1 - Math.Pow(Math.Abs(2 * u - 1), 1.7)) * (1 + .3 * k); if (y > crest + .01) continue; var w = p[4]; w.Over(p[5], .35 + .32 * k); double under = crest - y; w.Light(1.08 - .9 * Math.Min(.18, under)); c.Over(w, In(y - crest)); c.Over(white, (.75 - .12 * k) * In(y - crest) * In(under - .0068 - .002 * k)); }
            }
            void Rays(ref Ink c, double x, double y)
            {
                double cx = wide * .5, cy = .46, a = Math.Atan2(y - cy, x - cx) / (2 * Math.PI) * 22 + .25, f = a - Math.Floor(a), d = Len(x - cx, y - cy), edge = Math.Abs(f - .5) * 2, soft = px / Math.Max(.02, d * .2856); c = p[1]; c.Over(p[0], .80 * Smooth(.5 - soft, .5 + soft, edge)); c.Over(p[2], .85 * Math.Exp(-d * 2.6)); double table = .345; if (y > table + .01) return; var wood = p[4]; double row = (table - y) / .055, n = Math.Floor(row), q = row - n; wood.Light(.94 + .12 * Hash((int)n, seed) + .05 * Math.Sin(x * 21 + n * 2.4 + Math.Sin(x * 6.3 + n) * 2.2) * (.5 + .5 * Math.Sin(y * 420 + Math.Sin(x * 5) * 3))); wood.Over(p[5], .55 * (1 - Smooth(0, .07, q)) + .30 * Smooth(.05, .30, table - y)); c.Over(wood, In(y - table)); c.Over(p[2], .55 * In(y - table) * In(table - y - .008));
            }
            void Bunting(ref Ink c, double x, double y)
            {
                for (int line = 0; line < 2; line++)
                {
                    double half = wide * (line == 0 ? .5 : .62), x0 = line == 0 ? 0 : -wide * .12, u = (x - x0) / half, n = Math.Floor(u), s = u - n, sag = .085 + .02 * line, top = .965 - .075 * line - sag * 4 * s * (1 - s); double w = .060, v = (x - x0) / w, i = Math.Floor(v), m = (v - i - .5) * w; double fx = x0 + (i + .5) * w, fu = (fx - x0) / half, fs = fu - Math.Floor(fu), ft = .965 - .075 * line - sag * 4 * fs * (1 - fs), deep = .066, down = ft - y; if (down > -.01 && down < deep + .01) { double wide1 = .0245 * (1 - Math.Max(0, down) / deep), d = Math.Max(Math.Abs(m) - wide1, Math.Max(-down, down - deep)); var f = flags[(int)(((long)i + line * 2 + seed) % flags.Length + flags.Length) % flags.Length]; f.Light(m < 0 ? 1.03 : .93); c.Over(f, In(d * .93)); } c.Over(p[6], .75 * In(Math.Abs(y - top) - .0032));
                }
                for (int k = 0; k < 26; k++) { double cx = wide * Hash(seed, 500 + k), cy = .42 + .42 * Hash(seed, 530 + k), r = .006 + .005 * Hash(seed, 560 + k), e = Len(x - cx, (y - cy) * 1.25); if (e < r * 2) c.Over(flags[k % 3], .70 * In(e - r)); }
            }
            void Shells(ref Ink c, double x, double y)
            {
                // three flowers of fire
                for (int k = 0; k < 3; k++) { double cx = wide * (k == 0 ? .24 : k == 1 ? .56 : .82), cy = k == 1 ? .86 : .74, r = k == 1 ? .19 : .15, d = Len(x - cx, y - cy); if (d > r * 1.15) continue; var of = k == 0 ? Ink.Of(0xffc46b) : k == 1 ? Ink.Of(0xff8fa0) : Ink.Of(0x9fe3d4); double a = Math.Atan2(y - cy, x - cx) / 6.2831853 * (k == 1 ? 22 : 18), f = Math.Abs(a - Math.Round(a)) * 6.2831853 / (k == 1 ? 22 : 18) * d; c.Over(of, .28 * Math.Exp(-d * 9)); if (d > r * .18) c.Over(of, (.35 + .6 * d / r) * In(f - .0034) * In(d - r)); double e = Math.Abs(d - r); if (e < .02) c.Over(Ink.Of(0xfffbe8), In(Len(f, e) - .0075)); }
            }
            public Ink_ At(double x, double y)
            {
                Ink c = default; if (kind == Freetime.CRAFTS) Rays(ref c, x, y); else Sky(ref c, x, y); if (kind == Freetime.WATER) { if ((Freetime.What)what == Freetime.What.Skyfire) Shells(ref c, x, y); Sea(ref c, x, y); }
                else if (kind == Freetime.WALKS) { double h0 = Hill(x, .46, .075, 0), h1 = Hill(x, .385, .050, 1), h2 = Hill(x, .30, .030, 2); var far = p[3]; far.Over(p[1], .30 * (1 - Smooth(.2, .5, y))); c.Over(far, In(y - h0)); Trees(ref c, x, y, .46, .075, 0, Mixed(p[3], p[4], .55)); var mid = p[4]; mid.Light(1.06 - .9 * Math.Min(.16, Math.Max(0, h1 - y))); c.Over(mid, In(y - h1)); Trees(ref c, x, y, .385, .050, 1, Mixed(p[4], p[5], .75)); var near = p[5]; near.Light(1.07 - .9 * Math.Min(.2, Math.Max(0, h2 - y))); c.Over(near, In(y - h2)); }
                else if (kind == Freetime.GAMES) { double h1 = Hill(x, .40, .035, 1), h2 = Hill(x, .315, .020, 2); var mid = p[4]; mid.Over(p[3], .45); c.Over(mid, In(y - h1)); var near = p[5]; near.Over(p[4], .55 * Smooth(.16, .33, y)); c.Over(near, In(y - h2)); Bunting(ref c, x, y); }
                double band = BAND + .006 * Math.Sin(x * 9 + seed); { var low = p[6]; low.Light(1.10 - .22 * y / BAND); c.Over(low, In(y - band)); c.Over(p[2], .80 * In(Math.Abs(y - band - .001) - .0038)); } double rim = Math.Min(Math.Min(x, wide - x), Math.Min(y, 1 - y)); c.Light(.93 + .07 * Smooth(0, .10, rim)); return new Ink_ { R = c.R, G = c.G, B = c.B };
            }
            static Ink Mixed(Ink a, Ink b, double t) { a.Over(b, t); return a; }
        }
        struct Ink_ { public double R, G, B; }

        static byte Byte(double v) => (byte)Math.Max(0, Math.Min(255, v * 255 + .5));
        // the front: a white border, rounded corners, the view
        public static byte[] Front(int what, int w = WIDE, int h = HIGH)
        {
            var px = new byte[w * h * 4]; double m = MARGIN * h, high = h - 2 * m, unit = 1 / high; var v = new View(what, (w - 2 * m) * unit, unit); for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                double ax = x + .5, ay = y + .5, grain = Hash(x, y) - .5, r = h * .035, ex = Math.Max(0, Math.Abs(ax - w * .5) - w * .5 + r + .5), ey = Math.Max(0, Math.Abs(ay - h * .5) - h * .5 + r + .5), cover = Math.Max(0, Math.Min(1, r - Len(ex, ey) + .5)); double R = .985 + grain * .012, G = .965 + grain * .012, B = .905 + grain * .014; double inside = Math.Min(Math.Min(ax - m, w - m - ax), Math.Min(ay - m, h - m - ay)) + .5; if (inside > 0) { var c = v.At((ax - m) * unit, (ay - m) * unit); double a = Math.Min(1, inside), g = 1 + grain * .035; R += (c.R * g - R) * a; G += (c.G * g - G) * a; B += (c.B * g - B) * a; } int at = (y * w + x) * 4; px[at] = Byte(R); px[at + 1] = Byte(G); px[at + 2] = Byte(B); px[at + 3] = Byte(cover);
            }
            return px;
        }
        // the back: paper with fibres, a line down the middle, four lines for the address, a small wave below
        public static byte[] Back(int w = WIDE, int h = HIGH)
        {
            var px = new byte[w * h * 4]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                double ax = x + .5, ay = y + .5, s = ax / h, t = ay / h, grain = Hash(x, y) - .5, r = h * .035, ex = Math.Max(0, Math.Abs(ax - w * .5) - w * .5 + r + .5), ey = Math.Max(0, Math.Abs(ay - h * .5) - h * .5 + r + .5), cover = Math.Max(0, Math.Min(1, r - Len(ex, ey) + .5)), A = w / (double)h; var c = Ink.Of(0xf8efd8); c.Over(Ink.Of(0xead9b4), .35 * Smooth(.18, 0, Math.Min(Math.Min(s, A - s), Math.Min(t, 1 - t)))); double fibre = Math.Sin(s * 61 + Math.Sin(t * 47) * 2) * Math.Sin(t * 83 + Math.Sin(s * 39) * 2); c.Light(1 + grain * .022 + .010 * fibre);
                double In(double d) => Math.Max(0, Math.Min(1, .5 - d * h)); var ink = Ink.Of(0x9a7b4f); double mid = A * .555; c.Over(ink, .55 * In(Math.Max(Math.Abs(s - mid) - .0020, Math.Abs(t - .50) - .38))); for (int k = 0; k < 3; k++) c.Over(ink, .50 * In(Math.Max(Math.Abs(t - .405 + k * .115) - .0018, Math.Abs(s - (mid + A - .06) * .5 - .01) - (A - .06 - mid) * .5 + .035)));
                px[(y * w + x) * 4] = Byte(c.R); px[(y * w + x) * 4 + 1] = Byte(c.G); px[(y * w + x) * 4 + 2] = Byte(c.B); px[(y * w + x) * 4 + 3] = Byte(cover);
            }
            return px;
        }
        // the stamp: paper with teeth all round, in it the same view standing upright
        public const int TEETHX = 10, TEETHY = 12;
        public static byte[] Stamp(int what, int w = STAMPW, int h = STAMPH)
        {
            var px = new byte[w * h * 4]; double m = h * .075, unit = 1 / (h - 2 * m), dx = w / (double)TEETHX, dy = h / (double)TEETHY, r = Math.Min(dx, dy) * .30; var v = new View(what, (w - 2 * m) * unit, unit); for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                double ax = x + .5, ay = y + .5, hx = Math.Round(ax / dx) * dx, hy = Math.Round(ay / dy) * dy, d = Math.Min(Math.Min(Len(ax - hx, ay), Len(ax - hx, h - ay)), Math.Min(Len(ax, ay - hy), Len(w - ax, ay - hy))) - r, cover = Math.Max(0, Math.Min(1, d + .5)), grain = Hash(x, y) - .5, R = .975 + grain * .012, G = .955 + grain * .012, B = .90 + grain * .014, inside = Math.Min(Math.Min(ax - m, w - m - ax), Math.Min(ay - m, h - m - ay)) + .5; if (inside > 0) { var c = v.At((ax - m) * unit, (ay - m) * unit); double a = Math.Min(1, inside); R += (c.R - R) * a; G += (c.G - G) * a; B += (c.B - B) * a; } int at = (y * w + x) * 4; px[at] = Byte(R); px[at + 1] = Byte(G); px[at + 2] = Byte(B); px[at + 3] = Byte(cover);
            }
            return px;
        }
        // the postmark: two rings with the name of the strait between them, the day in the middle, waves that run out over the stamp; white, the ink's strength in the last byte
        public static byte[] Postmark(string day, string year, double tilt = .15)
        {
            int w = POSTW, hh = POSTH, h = RING; double ca = Math.Cos(tilt), sa = Math.Sin(tilt); var near = new double[w * hh]; for (int k = 0; k < near.Length; k++) near[k] = 99; void Line(double ax, double ay, double bx, double by, double half)
            {
                { double mid = h * .5, ux = ax - mid, uy = ay - mid, vx = bx - mid, vy = by - mid; ax = RINGX + ux * ca - uy * sa; ay = RINGY + ux * sa + uy * ca; bx = RINGX + vx * ca - vy * sa; by = RINGY + vx * sa + vy * ca; }      /* laid down askew, as one does in a hurry */
                int x0 = Math.Max(0, (int)(Math.Min(ax, bx) - half - 2)), x1 = Math.Min(w - 1, (int)(Math.Max(ax, bx) + half + 2)), y0 = Math.Max(0, (int)(Math.Min(ay, by) - half - 2)), y1 = Math.Min(hh - 1, (int)(Math.Max(ay, by) + half + 2)); double dx = bx - ax, dy = by - ay, l = dx * dx + dy * dy; for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { double px1 = x + .5 - ax, py1 = y + .5 - ay, t = l < 1e-9 ? 0 : Math.Max(0, Math.Min(1, (px1 * dx + py1 * dy) / l)), d = Len(px1 - dx * t, py1 - dy * t) - half; if (d < near[y * w + x]) near[y * w + x] = d; }
            }
            double c = h * .5, R = h * .47, r1 = h * .30; for (int k = 0; k < 96; k++) { double a = k * Math.PI / 48, b = (k + 1) * Math.PI / 48; Line(c + R * Math.Cos(a), c + R * Math.Sin(a), c + R * Math.Cos(b), c + R * Math.Sin(b), h * .0105); Line(c + r1 * Math.Cos(a), c + r1 * Math.Sin(a), c + r1 * Math.Cos(b), c + r1 * Math.Sin(b), h * .0065); }
            // words along the ring: up: over the middle, read from left to right
            void Round(string word, bool up) { var L = new List<double[]>(); double size = h * .080, wide = Handletters.Strokes(word, L) * size, at = h * (up ? .345 : .425), all = wide / (at + size * .5 * (up ? 1 : -1)); void To(double x, double y, out double ox, out double oy) { double rr = up ? at + y * size : at - y * size, a = up ? Math.PI / 2 + all * .5 - all * x * size / wide : -Math.PI / 2 - all * .5 + all * x * size / wide; ox = c + rr * Math.Cos(a); oy = c + rr * Math.Sin(a); } foreach (var s in L) { To(s[0], s[1], out double ax, out double ay); To(s[2], s[3], out double bx, out double by); Line(ax, ay, bx, by, h * .0075); } }
            Round("СИНИЙ ПРОЛИВ", true); Round("ПОЧТА", false); foreach (double side in new[] { 155.0, 25.0 }) Line(c + h * .385 * Math.Cos((side + 180) * Math.PI / 180), c + h * .385 * Math.Sin((side + 180) * Math.PI / 180), c + h * .385 * Math.Cos((side + 180) * Math.PI / 180), c + h * .385 * Math.Sin((side + 180) * Math.PI / 180), h * .016);
            void Flat(string word, double y, double size) { var L = new List<double[]>(); double x = c - Dotted(word, null, 0) * size * .5; Dotted(word, L, 0); foreach (var s in L) Line(x + s[0] * size, y + s[1] * size, x + s[2] * size, y + s[3] * size, size * .068); } Flat(day, c + h * .010, h * .145); Flat(year, c - h * .140, h * .095);
            for (int n = 0; n < 5; n++) { double y = c + (n - 2) * h * .145, px0 = 0, py0 = 0; for (int k = 0; k <= 60; k++) { double x = h * 1.0 + h * .94 * k / 60, yy = y + h * .030 * Math.Sin(k * .36 + .4); if (k > 0) Line(px0, py0, x, yy, h * .0105); px0 = x; py0 = yy; } }
            var px = new byte[w * hh * 4]; for (int k = 0; k < near.Length; k++) { int x = k % w, y = k / w; double a = Math.Max(0, Math.Min(1, .5 - near[k])), worn = .74 + .26 * Smooth(.22, .62, .5 + .5 * Math.Sin(x * .11 + Math.Sin(y * .09) * 2.1) * Math.Sin(y * .13 + Math.Sin(x * .07) * 1.7)) - .20 * (Hash(x, y) > .88 ? 1 : 0); px[k * 4] = px[k * 4 + 1] = px[k * 4 + 2] = 255; px[k * 4 + 3] = Byte(a * worn); } return px;
        }
        // a date has dots, which the painter of boats does not know: how long it is, its strokes
        static double Dotted(string word, List<double[]> lines, double x) { var q = word.Split('.'); for (int k = 0; k < q.Length; k++) { if (k > 0) { x += .16; lines?.Add(new[] { x, .03, x, .03 }); x += .22; } var L = new List<double[]>(); double l = Handletters.Strokes(q[k], L); if (lines != null) foreach (var s in L) lines.Add(new[] { s[0] + x, s[1], s[2] + x, s[3] }); x += l; } return x; }
    }
}
