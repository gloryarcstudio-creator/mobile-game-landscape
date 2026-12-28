// Step U1029: the pictures on the easels. The page filled the canvas with three plain bands and a square for the sun. Now a painter puts dab after dab of paint on it: first the sky, then what is far away, the ground
// or the water, the things and at last the lights on them, and every picture shows something: the five the page had names for and eight of the island. A subject says what is to be seen at a place of the canvas
// (`Look`), `Picture` lays the dabs and writes down when each of them is put there (alpha), by which Shaders/Canvas shows only what is painted already.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Canvases
    {
        public const int ACROSS = 192, HIGH = 158;                                   // points of a picture; a canvas is 1.215 times as wide as it is high
        public const double WIDE = 1.215, FIRST = .03, LAST = .96, WHOLE = .98;     // x goes from 0 to WIDE, y from 0 below to 1; when the first and the last dab is there (0..1) and when nothing more comes: where no paint is, there is 1
        public const int GARDEN = 0, MEADOW = 1, AUTUMN = 2, FROST = 3, EVENING = 4, LIGHTHOUSE = 5, MILL = 6, SAIL = 7, SMOKE = 8, FIRS = 9, PALM = 10, APPLES = 11, CAT = 12;
        public static readonly string[] NAME = { "Весенний сад", "Летний луг", "Осенний лес", "Зимняя тишина", "Вечер над долиной", "Маяк у моря", "Мельница на холме", "Парус в бухте", "Дымная гора", "Ели под снегом", "Пальма у лагуны", "Яблоки и кувшин", "Рыжий кот" };
        static readonly int[] HOME = { LIGHTHOUSE, GARDEN, MILL, CAT, SAIL, MEADOW, APPLES }, NORTH = { FIRS, CAT, APPLES, LIGHTHOUSE }, SOUTH = { PALM, SMOKE, SAIL, APPLES };

        // what is painted next on the easel of cell c: in the evening the evening, by day in turn what there is to see in that land; before: the last picture there, -1: none
        public static int Next(LandShape land, int c, double eve, int before)
        {
            if (eve > .55) return EVENING; var o = land.Cold(c) ? NORTH : land.Warm(c) || land.Hot(c) ? SOUTH : HOME; int at = Array.IndexOf(o, before); return o[at < 0 ? (int)(Sculpt.Dice(c % land.W, c / land.W) * o.Length) % o.Length : (at + 1) % o.Length];
        }

        // ---- the brush
        const int LAYERS = 6;
        static readonly double[] LONG = { 9, 6.4, 5.4, 3.5, 2.3, 1.7 }, BROAD = { 2.7, 2.5, 2.1, 1.9, 1.4, 1.1 };       // half measures of a dab of each layer, in points

        struct Dab { public double X, Y, A, L, B, When; public double R, G, H; public int Seed; }

        // rows from below, 4 bytes a point: the root of the linear colour, so that the dark is not in steps, and when it is painted
        public static byte[] Picture(int which)
        {
            var dabs = new List<Dab>(); var c = new double[3]; for (int layer = 0; layer < LAYERS; layer++)
            {
                double dx = LONG[layer] * .92, dy = BROAD[layer] * 1.12; int rows = (int)(HIGH / dy) + 2, cols = (int)(ACROSS / dx) + 2, seed = which * 7 + layer;
                for (int j = 0; j < rows; j++) for (int i = 0; i < cols; i++)
                {
                    double own = Sculpt.Dice(i + seed * 3.1, j), x = (i + (j & 1) * .5 + .5 * own - .4) * dx, y = (j + .6 * Sculpt.Dice(j + seed, i) - .3) * dy; double lean = 0; if (Look(which, x / HIGH, y / HIGH, c, ref lean) != layer) continue;
                    double tone = 1 + .16 * (Sculpt.Dice(i * 1.7, j + seed) - .5), warm = .035 * (Sculpt.Dice(i + 5, j * 2.3 + seed) - .5);
                    dabs.Add(new Dab { X = x, Y = y, A = lean + .5 * (own - .5), L = LONG[layer] * (.8 + .4 * Sculpt.Dice(i, j * 3 + seed)), B = BROAD[layer], When = layer + .7 * (1 - (double)j / rows) + .3 * Sculpt.Dice(i, j + 77 + seed), R = Full(c[0] * tone + warm), G = Full(c[1] * tone), H = Full(c[2] * tone - warm), Seed = i * 31 + j });
                }
            }
            dabs.Sort((a, b) => a.When.CompareTo(b.When)); var px = new byte[ACROSS * HIGH * 4]; for (int k = 3; k < px.Length; k += 4) px[k] = 255;
            for (int n = 0; n < dabs.Count; n++)
            {
                var d = dabs[n]; double co = Math.Cos(d.A), si = Math.Sin(d.A), r = d.L + 1; byte when = (byte)Math.Round((FIRST + (LAST - FIRST) * n / dabs.Count) * 255); for (int j = Math.Max(0, (int)(d.Y - r)); j <= Math.Min(HIGH - 1, (int)(d.Y + r)); j++) for (int i = Math.Max(0, (int)(d.X - r)); i <= Math.Min(ACROSS - 1, (int)(d.X + r)); i++)
                {
                    double x = i + .5 - d.X, y = j + .5 - d.Y, u = (x * co + y * si) / d.L, v = (y * co - x * si) / d.B, end = u * u * u * u + v * v; if (end > 1) continue;      // a dab with blunt ends
                    double hair = 1 + .09 * Math.Sin(v * 5.1 + d.Seed) * (.6 + .4 * u) + .05 * v; int o = (j * ACROSS + i) * 4; px[o] = Byte(d.R * hair); px[o + 1] = Byte(d.G * hair); px[o + 2] = Byte(d.H * hair); px[o + 3] = when;
                }
            }
            return px;
        }
        // the colour, linear, at a place of the canvas (0..1 both ways): for the catalogue, whose models have colours only at their corners
        public static double[] At(int which, double s, double t) { var c = new double[3]; double lean = 0; Look(which, s * WIDE, t, c, ref lean); for (int k = 0; k < 3; k++) { double v = Full(c[k]); c[k] = v <= .04045 ? v / 12.92 : Math.Pow((v + .055) / 1.055, 2.4); } return c; }
        static double Full(double v) => Math.Max(0, Math.Min(1, v));
        static byte Byte(double shown) { double s = Full(shown); return (byte)Math.Round(Math.Sqrt(s <= .04045 ? s / 12.92 : Math.Pow((s + .055) / 1.055, 2.4)) * 255); }

        // ---- the subjects, in the colours as they are seen
        static void Paint(double[] c, int hex, double light = 1) { c[0] = (hex >> 16 & 255) / 255.0 * light; c[1] = (hex >> 8 & 255) / 255.0 * light; c[2] = (hex & 255) / 255.0 * light; }
        static void Paint(double[] c, int from, int to, double t, double light = 1) { t = Full(t); for (int k = 0; k < 3; k++) { int s = 16 - 8 * k; c[k] = ((from >> s & 255) * (1 - t) + (to >> s & 255) * t) / 255 * light; } }
        static double Hill(double x, double y0, double high, double often, double own) => y0 + high * (Math.Sin(often * x + own) + .4 * Math.Sin(2.3 * often * x + own * 1.7));
        static double Round(double x, double y, double cx, double cy, double rx, double ry) { x = (x - cx) / rx; y = (y - cy) / ry; return x * x + y * y; }      // under 1: within
        static double Rough(double x, double y) => .5 + .25 * Math.Sin(x * 31 + y * 17) + .25 * Math.Sin(x * 13 - y * 41 + 2);
        static double Spot(double x, double y, double fine) => Sculpt.Dice(Math.Floor(x * fine), Math.Floor(y * fine));
        static bool Within(double x, double y, double x0, double x1, double y0, double y1) => x > x0 && x < x1 && y > y0 && y < y1;
        // a triangle or a trapezium: its middle, half its width at y0 and at y1
        static bool Taper(double x, double y, double cx, double y0, double w0, double y1, double w1) => y >= y0 && y <= y1 && Math.Abs(x - cx) < w0 + (w1 - w0) * (y - y0) / (y1 - y0);
        static double Along(double x, double y, double x0, double y0, double x1, double y1, out double t) { double dx = x1 - x0, dy = y1 - y0; t = Full(((x - x0) * dx + (y - y0) * dy) / (dx * dx + dy * dy)); double ex = x - x0 - dx * t, ey = y - y0 - dy * t; return Math.Sqrt(ex * ex + ey * ey); }

        static int Sky(double x, double y, double[] c, int low, int high, int cloud, double base0 = .35, bool clouds = true)
        {
            Paint(c, low, high, (y - base0) / (1 - base0)); if (!clouds) return 0;
            for (int k = 0; k < 4; k++) { double cx = .12 + k * .33 + .05 * Math.Sin(k * 2.4), cy = .84 - .10 * (k % 2) + .03 * Math.Sin(k * 5), r = Math.Min(Round(x, y, cx, cy, .13, .035), Math.Min(Round(x, y, cx - .03, cy + .025, .06, .04), Round(x, y, cx + .04, cy + .018, .05, .034))); if (r < 1) { Paint(c, cloud, y < cy - .008 ? .90 : 1); return 1; } }
            return 0;
        }
        static int House(double x, double y, double[] c, double cx, double y0, double s, int wall, int roof, int window)
        {
            double u = (x - cx) / s, v = (y - y0) / s; if (Within(u, v, .45, .62, 1.0, 1.62)) { Paint(c, 0x8f6a52); return 3; } if (Taper(u, v, 0, .82, 1.16, 1.42, .28)) { Paint(c, roof, 1.08 - .3 * Math.Max(0, u)); return 3; }
            if (Within(u, v, -.92, .92, 0, .84)) { if (Within(u, v, -.62, -.22, .30, .64) || Within(u, v, .34, .70, .30, .64)) { Paint(c, window); return 4; } if (Within(u, v, -.08, .20, 0, .58)) { Paint(c, 0x7a4a2c); return 4; } Paint(c, wall, u > .5 ? .86 : 1); return 3; }
            return -1;
        }
        // a round crown on its trunk
        static int Tree(double x, double y, double[] c, double cx, double y0, double s, int dark, int light, int trunk)
        {
            double u = (x - cx) / s, v = (y - y0) / s, near = 9; int at = 0; double[] ball = { 0, 1.15, .62, -.45, .95, .46, .46, .98, .46, .1, 1.55, .44, -.2, .72, .40 }; for (int k = 0; k < 5; k++) { double r = Round(u, v, ball[k * 3], ball[k * 3 + 1], ball[k * 3 + 2], ball[k * 3 + 2] * .92); if (r < near) { near = r; at = k; } }
            if (near < 1) { double up = (v - ball[at * 3 + 1]) / ball[at * 3 + 2], left = (ball[at * 3] - u) / ball[at * 3 + 2]; Paint(c, dark, light, .45 + .42 * up + .22 * left + .30 * (Rough(x * 2.4, y * 2.4) - .5)); return 3; }
            if (Taper(u, v, .02, 0, .13, .9, .07)) { Paint(c, trunk, u > .03 ? .75 : 1.05); return 3; } return -1;
        }
        static int Fir(double x, double y, double[] c, double cx, double y0, double s, bool snow)
        {
            double u = (x - cx) / s, v = (y - y0) / s; for (int k = 3; k >= 0; k--) { double b = .16 + k * .40, w = .62 - k * .13, edge = b + .06 * Math.Sin(u * 21 + k); if (!Taper(u, v, 0, edge, w, b + .62, .02)) continue; double high = (v - b) / .62; if (snow && (u < .02 && high > .12 || Rough(x * 3, y * 3) > .72)) Paint(c, u < 0 ? 0xf6f8fb : 0xc3d3e8); else Paint(c, 0x24513f, 0x3f7f57, high + (u < 0 ? .3 : -.1)); return 3; }
            if (Within(u, v, -.07, .07, 0, .2)) { Paint(c, 0x5a3a26); return 3; } return -1;
        }

        // what is to be seen there: its colour, which way the brush goes, and with which layer it is painted
        static int Look(int which, double x, double y, double[] c, ref double lean)
        {
            int own; switch (which)
            {
                case GARDEN: case AUTUMN: case MEADOW: case FROST:
                {
                    bool cold = which == FROST, warm = which == AUTUMN, open = which == MEADOW; int dark = cold ? 0xb9c9de : warm ? 0xa8431c : open ? 0x3f7d36 : 0xd9799f, light = cold ? 0xffffff : warm ? 0xf0a63a : open ? 0x9fcf57 : 0xffd9e4, trunk = cold ? 0x6d5a55 : 0x7b5136;
                    double near = Hill(x, .26, .035, 4.2, .6), road = .60 + .22 * Math.Sin(y * 7.5 + .5) * (.5 - y), wide = .085 * (1 - y * 2.0);
                    if (open) { own = Tree(x, y, c, .84, .27, .235, dark, light, trunk); if (own >= 0) return own; own = House(x, y, c, .30, .37, .070, 0xf1dfb8, 0xc8553a, 0x4b87a3); if (own >= 0) return own; }
                    else foreach (var (tx, ty, ts) in TREES) { own = Tree(x, y, c, tx, ty, ts, dark, light, trunk); if (own >= 0) return own; }
                    if (y < near)
                    {
                        if (!open && Math.Abs(x - road) < wide) { Paint(c, cold ? 0xd9dfea : 0xe8cf9c, .94 + .12 * Rough(x, y)); lean = .3; return 3; } double s = Spot(x, y, 46), t = Spot(x + 3, y, 46);
                        if (!cold && s > (open ? .80 : .90) && y < near - .02) { Paint(c, t < .34 ? 0xf7d84a : t < .67 ? 0xf3f0e6 : warm ? 0xd8642a : 0xe77f9b); return 5; } Paint(c, cold ? 0xdfe8f3 : warm ? 0xb99a3e : 0x5f9c3c, cold ? 0xffffff : warm ? 0xe3c768 : 0xb5d763, y / near * .8 + .3 * Rough(x, y)); lean = cold ? .1 : 1.2; return 2;
                    }
                    if (y < Hill(x, .40, .035, 3.1, 2.2)) { Paint(c, cold ? 0xbccbdd : warm ? 0xcf8a45 : 0x79b06a, cold ? 0xe2eaf3 : warm ? 0xe0a860 : 0xa5cb82, (y - .30) * 7); lean = .25; return 1; } if (y < Hill(x, .49, .030, 4.4, 5)) { Paint(c, cold ? 0xa8b9d2 : 0x86a9b4); lean = .2; return 1; }
                    if (Round(x, y, .22, .80, .058, .058) < 1) { Paint(c, 0xffe48a); return 2; } return Sky(x, y, c, cold ? 0xe9eef5 : 0xf6efd2, cold ? 0xa9bfdb : 0x6fb4dd, 0xffffff);
                }
                case EVENING:
                {
                    own = House(x, y, c, .27, .20, .095, 0x6b5a7c, 0x54304f, 0xffd27a); if (own >= 0) return own; own = House(x, y, c, .53, .25, .070, 0x75628a, 0x643a58, 0xffd27a); if (own >= 0) return own; own = Tree(x, y, c, 1.03, .15, .20, 0x2c3a4c, 0x55607a, 0x33283a); if (own >= 0) return own;
                    if (y < Hill(x, .245, .03, 3.6, .4)) { if (Math.Abs(x - .72 - .5 * (y - .1)) < .10 * (1 - y * 2.4)) { Paint(c, 0xf0a06a, 0x9a6f9c, Rough(x * 2, y * 3)); return 3; } Paint(c, 0x2f4150, 0x53687a, y * 3.4); lean = .4; return 2; } if (y < Hill(x, .37, .035, 3.3, 2.4)) { Paint(c, 0x4d4a78, 0x6d5f92, (y - .25) * 6); lean = .2; return 1; } if (y < Hill(x, .47, .03, 4.7, 4.2)) { Paint(c, 0x8a6a9e); lean = .2; return 1; }
                    double sun = Round(x, y, .80, .555, .070, .070); if (sun < 1) { Paint(c, 0xfff0b0); return 2; } if (Spot(x, y, 60) > .994 && y > .82) { Paint(c, 0xfff6d8); return 5; } double band = .5 + .5 * Math.Sin(y * 44 + 2 * Math.Sin(x * 3)); if (y > .56 && band > .80 && Rough(x * .5, y) > .45) { Paint(c, 0xf58f6c, 0xb0689a, (y - .55) * 2.6); return 1; } Paint(c, 0xffc57a, 0x584f96, (y - .47) * 2.0); if (sun < 5) Paint(c, 0xffe0a0, 0xffc57a, (sun - 1) / 4); return 0;
                }
                case LIGHTHOUSE:
                {
                    const double LX = .84; if (Taper(x, y, LX, .805, .050, .860, .004)) { Paint(c, 0xc4472f, x > LX ? .8 : 1.05); return 3; } if (Within(x, y, LX - .034, LX + .034, .745, .810)) { Paint(c, Math.Abs(x - LX) < .022 ? 0xffe58c : 0x3f5560); return 4; } if (Within(x, y, LX - .062, LX + .062, .725, .748)) { Paint(c, 0x5b4a42); return 4; }
                    if (Taper(x, y, LX, .34, .088, .73, .046)) { if (Within(x, y, LX - .016, LX + .014, .60, .65) || Within(x, y, LX - .022, LX + .018, .36, .44)) { Paint(c, 0x46525c); return 4; } bool red = y > .44 && y < .53 || y > .66 && y < .705; double side = (x - LX) / .08; Paint(c, red ? 0xd0573a : 0xf7efdc, 1.04 - .30 * Math.Max(0, side + .1)); lean = 1.4; return 3; }
                    own = House(x, y, c, 1.075, .335, .078, 0xf3e3c0, 0xc8553a, 0x4b87a3); if (own >= 0) return own; double cliff = x < .56 ? 0 : .36 * Full((x - .56) * 9) - .03 * Full((x - 1) * 5) + .012 * Math.Sin(x * 40); if (y < cliff) { if (y > cliff - .055) { Paint(c, 0x76a944, 0xb4d265, Rough(x, y)); lean = 1.1; return 3; } Paint(c, 0x8d6a4c, 0xd1a877, .55 * Rough(x * 2, y) + .5 * (y / .36)); lean = 1.35; return 3; }
                    if (Math.Abs(y - cliff - .02 - .012 * Math.Sin(x * 60)) < .018 && x > .52 && x < .66) { Paint(c, 0xf4fbfb); return 5; } foreach (var (gx, gy) in GULLS) { double w = Math.Abs(x - gx); if (w < .034 && Math.Abs(y - gy - .30 * w + 6 * w * w) < .0060) { Paint(c, 0x4c5a66); return 5; } }
                    if (y < .42) { double wave = Math.Sin(y * 95 + 2.2 * Math.Sin(x * 9)); if (wave > .86 && Rough(x * .7, y) > .5) { Paint(c, 0xe9f6f4); return 4; } Paint(c, 0x1f6f95, 0x64b9c4, .35 + (.42 - y) * 1.5 + .16 * wave); return 2; } if (Taper(x, y, .20, .42, .035, .455, .055)) { Paint(c, 0x7a4a2c); return 3; } if (y > .462 && y < .59 && x > .165 && x < .205 + (.59 - y) * .42) { Paint(c, 0xfdf6e4); return 3; } return Sky(x, y, c, 0xf3f0dc, 0x5fa9d8, 0xffffff, .42);
                }
                case MILL:
                {
                    const double MX = .70, MY = .635; for (int k = 0; k < 4; k++) { double a = .42 + k * Math.PI / 2, ux = Math.Cos(a), uy = Math.Sin(a), l = (x - MX) * ux + (y - MY) * uy, w = (y - MY) * ux - (x - MX) * uy; if (l > .02 && l < .255 && Math.Abs(w) < .006) { Paint(c, 0x5c3b25); lean = a; return 4; } if (l > .055 && l < .25 && w > 0 && w < .050) { Paint(c, Math.Sin(l * 130) > .6 ? 0xcdb48a : 0xfbf1d8); lean = a; return 4; } }
                    if (Round(x, y, MX, MY, .020, .020) < 1) { Paint(c, 0x4a2f1e); return 5; } if (Taper(x, y, MX, .66, .088, .765, .018)) { Paint(c, 0x9c4630, x > MX ? .82 : 1.08); return 3; } if (Taper(x, y, MX, .335, .112, .665, .078)) { if (Within(x, y, MX - .025, MX + .02, .335, .43)) { Paint(c, 0x6a4128); return 4; } if (Within(x, y, MX - .06, MX - .025, .50, .55)) { Paint(c, 0x4b7c93); return 4; } Paint(c, 0xf5e6c6, 1.05 - .35 * Math.Max(0, (x - MX + .02) / .1)); lean = 1.45; return 3; }
                    own = Tree(x, y, c, 1.06, .30, .115, 0x3f7d36, 0xa4cc58, 0x7b5136); if (own >= 0) return own; own = Tree(x, y, c, .33, .29, .085, 0x47853a, 0xa9cf5e, 0x7b5136); if (own >= 0) return own;
                    double hill = .29 + .075 * Math.Exp(-Math.Pow((x - MX) / .30, 2)); if (y < hill) { double road = .52 + .5 * (y - .02) + .05 * Math.Sin(y * 20); if (Math.Abs(x - road) < .065 * (1.05 - y * 2.5)) { Paint(c, 0xe6c892, .95 + .1 * Rough(x, y)); return 3; } if (y < .20 + .03 * Math.Sin(x * 3)) { if (Spot(x, y, 50) > .94) { Paint(c, Spot(x, y + 9, 50) > .5 ? 0xd9512f : 0x4f74b8); return 5; } Paint(c, 0xc98f2c, 0xf4d06a, .55 * Rough(x * 1.5, y * .8) + y * 2.6); lean = 1.35; return 2; } Paint(c, 0x6fa544, 0xb9d56a, (y - .2) * 7 + .2 * Rough(x, y)); lean = .5; return 2; }
                    if (y < Hill(x, .40, .03, 4, 1)) { Paint(c, 0x8fb7a0); lean = .2; return 1; } return Sky(x, y, c, 0xfaf0d0, 0x74b6de, 0xffffff);
                }
                case SAIL:
                {
                    const double BX = .55; if (Math.Abs(x - BX) < .006 && y > .27 && y < .90) { Paint(c, 0x6b4327); lean = 1.57; return 4; } if (x > BX + .012 && y > .325 && y < .87 && x < BX + .012 + (.87 - y) * .46 + .03 * Math.Sin((y - .325) * 5.8)) { double s = (y - .325) / .545; Paint(c, s > .26 && s < .42 ? 0xe8843c : 0xfdf4de, 1.02 - .16 * Full((x - BX) * 4)); lean = 1.1; return 3; }
                    if (x < BX - .012 && y > .335 && y < .80 && x > BX - .012 - (.80 - y) * .37) { Paint(c, 0xf3e4c2, .97 + .06 * Rough(x, y)); lean = 2; return 3; } if (Within(x, y, BX, BX + .075, .872, .905 - .2 * Math.Abs(x - BX - .03))) { Paint(c, 0xd0573a); return 4; }
                    if (y > .20 && y < .30 + .10 * Math.Pow((x - BX - .02) * 3.2, 2) && x > BX - .25 + (.30 - y) * .7 && x < BX + .30 - (.30 - y) * .5) { double top = .30 + .10 * Math.Pow((x - BX - .02) * 3.2, 2); Paint(c, y > top - .022 ? 0xe9c98f : 0x9a5a30, y > top - .022 ? 1 : .8 + 2.2 * (y - .2)); return 3; }
                    double isle = .455 + .060 * Math.Exp(-Math.Pow((x - .12) / .13, 2)) + .10 * Math.Exp(-Math.Pow((x - 1.08) / .12, 2)); if (y >= .45 && y < isle) { Paint(c, 0x4f8f6b, 0x9cc184, (y - .45) * 11); lean = .3; return 1; } if (y < .45)
                    {
                        double wave = Math.Sin(y * 88 + 2 * Math.Sin(x * 8 + 1)); if (y < .20 && Math.Abs(x - BX - .03) < .17 + .03 * wave && wave > -.2) { Paint(c, y > .15 ? 0x7a6048 : 0xe9e0c4, y > .15 ? 1 : .96); return 3; } if (wave > .88 && Rough(x, y * .5) > .55) { Paint(c, 0xf0fbf6); return 4; } Paint(c, 0x1b8a9c, 0x7fd6cc, .15 + (.45 - y) * 1.5 + .18 * wave); return 2;
                    }
                    return Sky(x, y, c, 0xfdf0cf, 0x62b4dc, 0xffffff, .45);
                }
                case SMOKE:
                {
                    foreach (var (px, py, h) in PALMS) { own = Frond(x, y, c, px, py, h, 0x1d2b33, 0x36505a, 0x2a2024); if (own >= 0) return own; } if (y < .13 + .02 * Math.Sin(x * 7)) { Paint(c, 0x2b2a3a, 0x54465c, y * 6); lean = .1; return 3; }
                    const double VX = .66, TOP = .665; double rim = TOP + .012 * Math.Sin(x * 70); if (Taper(x, y, VX, .30, .47, .90, .0) && y < rim) { double stream = VX + .025 * Math.Sin(y * 24) + (TOP - y) * .16; if (y > .40 && Math.Abs(x - stream) < .010 + (y - .40) * .035) { Paint(c, 0xff7a2a, 0xffd45a, (y - .45) * 4); lean = 1.3; return 4; } if (y > rim - .022) { Paint(c, 0xff9a3c); return 4; } Paint(c, 0x43314f, 0x8d5c72, (x < VX ? .62 : .12) + .4 * (Rough(x * 1.6, y) - .5) + (y - .3) * .4); lean = x < VX ? .95 : -.95; return 2; }
                    if (y < .30) { double wave = Math.Sin(y * 100 + 2 * Math.Sin(x * 8)); if (wave > .75 && Math.Abs(x - VX) < .24) { Paint(c, 0xffb765); return 4; } Paint(c, 0x4a4470, 0xb56c80, (.30 - y) * 3 + .2 * wave); return 2; }
                    for (int k = 0; k < 6; k++) { double t = k / 5.0, cx = VX + .02 + .30 * t * t, cy = TOP + .045 + .27 * t, r = .045 + .065 * t, q = Round(x, y, cx, cy, r, r * .85); if (q < 1) { Paint(c, 0x6e5a78, 0xe8b7a4, .55 + .5 * (y - cy) / r - .35 * (x - cx) / r); lean = 1; return 3; } } Paint(c, 0xffb066, 0x6d5b9c, (y - .30) * 1.5); lean = .1; return 0;
                }
                case FIRS:
                {
                    foreach (var (fx, fy, fs) in WOOD) { own = Fir(x, y, c, fx, fy, fs, true); if (own >= 0) return own; } double u = (x - .60) / .10, v = (y - .255) / .10; if (Taper(u, v, 0, .80, 1.25, 1.50, .16)) { Paint(c, v > .90 ? 0xf7f9fc : 0xc3d3e8); return 3; } if (Within(u, v, .45, .66, 1.1, 1.8)) { Paint(c, 0x8a6a58); return 3; } if (Within(u, v, -.95, .95, 0, .84)) { if (Within(u, v, -.60, -.12, .28, .62)) { Paint(c, 0xffd06a); return 4; } if (Within(u, v, .16, .50, 0, .62)) { Paint(c, 0x4d2f1e); return 4; } Paint(c, Math.Sin(v * 34) > .5 ? 0x6b4329 : 0x9a663c); return 3; }
                    for (int k = 0; k < 4; k++) { double t = k / 3.0; if (Round(x, y, .655 + .05 * t, .455 + .10 * t, .018 + .012 * t, .020 + .010 * t) < 1) { Paint(c, 0xeef0f4); return 4; } }
                    if (y < Hill(x, .27, .022, 3.4, .8)) { double road = .57 + .10 * Math.Sin(y * 13 + 1); if (Math.Abs(x - road) < .045 * (1.1 - y * 2.6)) { Paint(c, 0xb9cbe3); return 3; } Paint(c, 0xcbd9ec, 0xffffff, y * 2.6 + .5 * (Rough(x * .8, y) - .3)); lean = .15; return 2; } if (y < Hill(x, .41, .03, 3.8, 2)) { Paint(c, 0x8fa9c9, 0xc4d4e6, (y - .27) * 6); lean = .4; return 1; }
                    double peak = .44 + .20 * Math.Max(0, 1 - Math.Abs(x - .86) * 3.2) + .14 * Math.Max(0, 1 - Math.Abs(x - .40) * 3.8); if (y < peak) { Paint(c, y > peak - .055 ? 0xffffff : 0x9fb3d2); lean = .8; return 1; } return Sky(x, y, c, 0xf4e9e4, 0x86a9d8, 0xffffff, .4);
                }
                case PALM:
                {
                    own = Frond(x, y, c, .36, .15, .60, 0x2f7d45, 0xa4d25a, 0x9a6b42); if (own >= 0) return own; own = Frond(x, y, c, .17, .19, .40, 0x2f7d45, 0x8fc652, 0x8a5f3b); if (own >= 0) return own; double shore = .20 - .10 * Full((x - .45) * 1.8) + .015 * Math.Sin(x * 13);
                    if (y < shore) { if (Round(x, y, .74, .055, .030, .017) < 1) { Paint(c, 0xf0855a); return 5; } Paint(c, 0xe9c88b, 0xfff0c8, y / shore * .7 + .4 * (Rough(x, y) - .2)); lean = .15; return 3; } if (y < shore + .022) { Paint(c, 0xf5fdf9); return 4; } if (y < .46) { double wave = Math.Sin(y * 80 + 2 * Math.Sin(x * 7)); if (wave > .92 && Rough(x, y) > .5) { Paint(c, 0xe6fbf6); return 4; } Paint(c, 0x1784a8, 0x8fe6d6, (.46 - y) * 3.2 + .12 * wave); return 2; }
                    double isle = .46 + .085 * Math.Exp(-Math.Pow((x - .92) / .13, 2)); if (y < isle) { Paint(c, y < .475 ? 0xf0d9a0 : 0x4f9a5c, .95 + .3 * (y - .46) * 8); return 1; } if (Round(x, y, 1.02, .80, .062, .062) < 1) { Paint(c, 0xffeb96); return 2; } return Sky(x, y, c, 0xfaf3d8, 0x4fb0e0, 0xffffff, .46);
                }
                case APPLES:
                {
                    foreach (var (ax, ay, ar, dark, light) in FRUIT) { double q = Round(x, y, ax, ay, ar, ar * .92); if (Math.Abs(x - ax - .012 * (y - ay) / ar) < .005 && y > ay + ar * .70 && y < ay + ar * 1.35) { Paint(c, 0x5a3a22); lean = 1.4; return 5; } if (q >= 1) continue; if (Round(x, y, ax - ar * .38, ay + ar * .40, ar * .17, ar * .20) < 1) { Paint(c, 0xfff6e0); return 5; } Paint(c, dark, light, .55 + .45 * (y - ay) / ar - .55 * (x - ax) / ar); lean = 1.57 + (x - ax) / ar; return 3; }
                    const double JX = .42; double half = y < .22 ? 0 : y < .52 ? .075 + .095 * Math.Sin((y - .22) / .30 * 2.6 + .35) : y < .66 ? .078 - .020 * Math.Sin((y - .52) / .14 * Math.PI) : y < .70 ? .082 + .3 * (y - .66) : 0; if (Math.Abs(x - JX) < half) { double side = (x - JX) / half; if (side < -.38 && side > -.62 && y > .32 && y < .50) { Paint(c, 0xe8fbfa); return 5; } if (y > .385 && y < .43) { Paint(c, Math.Sin(x * 95) > 0 ? 0xf6e7c4 : 0xe59a3c, 1 - .35 * Full(side)); return 4; } Paint(c, 0x0f5f68, 0x4fb8b4, .62 - .62 * side + .1 * Rough(x, y)); lean = 1.5; return 3; }
                    double loop = Math.Sqrt(Round(x, y, JX - .115, .55, .070, .100)); if (loop > .72 && loop < 1.04 && x < JX - .05) { Paint(c, 0x2b8a8c); return 3; }
                    if (y < .30 - .03 * x) { bool shade = Round(x, y, .56, .165, .24, .045) < 1 || Round(x, y, .92, .125, .15, .035) < 1; int fold = Math.Sin(x * 24 + y * 9) > .82 ? 1 : 0; if (y < .055 + .012 * Math.Sin(x * 19)) { Paint(c, Math.Sin(x * 52) > 0 ? 0xd9724a : 0xf2dfb8); return 4; } Paint(c, 0xf7ead0, shade ? .74 : fold == 1 ? .90 : 1); lean = .1; return 2; } Paint(c, 0x5d4a3c, 0xb98f5c, .85 - x * .55 + .35 * (Rough(x * .6, y * .6) - .5)); lean = .9; return 0;
                }
                default:
                {
                    const double KX = .60; double hx = (x - KX) / .235, hy = (y - .53) / .205;                         // the cat: head, ears, breast
                    foreach (int s in new[] { -1, 1 })
                    {
                        double ex = (x - KX - s * .088) / .036, ey = (y - .555) / .034, e = ex * ex + ey * ey; if (e < 1) { if (Math.Abs(ex) < .26 && Math.Abs(ey) < .86) { Paint(c, 0x1d1a16); return 5; } Paint(c, e > .72 ? 0x4a2a18 : 0x8fc05a); return 4; }
                        for (int k = -1; k <= 1; k++) if (Along(x, y, KX + s * .055, .462 + k * .010, KX + s * .235, .455 + k * .038, out _) < .0045) { Paint(c, 0xfffaf0); lean = s * k * .2; return 5; }
                    }
                    if (Taper(x, y, KX, .478, .004, .500, .022)) { Paint(c, 0xe08a86); return 5; } if (Math.Abs(y - .455 + .35 * Math.Abs(Math.Abs(x - KX) - .028) - .004) < .0055 && Math.Abs(x - KX) < .056) { Paint(c, 0x6b3a22); return 5; } if (Round(x, y, KX - .036, .458, .046, .036) < 1 || Round(x, y, KX + .036, .458, .046, .036) < 1) { Paint(c, 0xfff1dc); return 4; }
                    foreach (int s in new[] { -1, 1 }) if (y > .62 && y < .80 && Math.Abs(x - KX - s * (.128 + (y - .62) * .25)) < .072 * (1 - (y - .62) / .185)) { bool within = Math.Abs(x - KX - s * (.130 + (y - .62) * .25)) < .040 * (1 - (y - .62) / .15); Paint(c, within ? 0xf2b7a0 : 0xd9792c); lean = 1.5; return within ? 4 : 3; }
                    if (hx * hx + hy * hy < 1) { bool stripe = hy > .42 && Math.Abs(Math.Sin(hx * 9.4)) > .86 || Math.Abs(hx) > .62 && Math.Sin(y * 105) > .35; if (stripe) { Paint(c, 0xb4541c); lean = hy > .42 ? 1.57 : .1; return 4; } Paint(c, 0xd9792c, 0xf6b060, .55 + .30 * hy - .35 * hx); lean = 1.2 - hx; return 3; }
                    if (Within(x, y, KX - .13, KX + .13, .305, .345)) { Paint(c, Math.Abs(x - KX) < .022 ? 0xf4cf52 : 0x1f8a86); return 4; } double body = Round(x, y, KX, .10, .26, .27); if (body < 1) { if (Round(x, y, KX, .17, .10, .17) < 1) { Paint(c, 0xfdeccf, .95 + .1 * Rough(x, y)); lean = 1.5; return 3; } bool stripe = Math.Sin(y * 74 + 2 * Math.Abs(x - KX) * 9) > .62; Paint(c, stripe ? 0xb4541c : 0xe5913f, 1.05 - .5 * Math.Max(0, x - KX)); lean = stripe ? .5 : 1.3; return 3; }
                    if (y < .115) { Paint(c, 0x8a5a34, 0xc58f56, y * 8); return 3; } if (Math.Abs(x - .135) < .016 || Math.Abs(x - 1.075) < .016 || Math.Abs(y - .90) < .014) { Paint(c, 0xf5ead2); lean = Math.Abs(y - .90) < .014 ? 0 : 1.57; return 3; } if (x < .12 || x > 1.09) { Paint(c, Math.Sin(x * 160) > .2 ? 0xd97a5a : 0xe99a74, .9 + .2 * Rough(x, y)); lean = 1.5; return 3; }
                    if (y < Hill(x, .30, .03, 5, 1)) { Paint(c, 0x74a94e, 0xa9cf6a, y * 3); lean = .3; return 1; } return Sky(x, y, c, 0xf7f2dc, 0x7cc0e2, 0xffffff, .3);
                }
            }
        }
        static readonly (double, double, double)[] TREES = { (.20, .20, .170), (1.00, .19, .185), (.76, .315, .095), (.45, .325, .080) }, WOOD = { (.18, .15, .30), (1.02, .13, .34), (.33, .27, .17), (.84, .28, .17), (.04, .25, .20), (1.17, .27, .20) }, PALMS = { (.13, .08, .52), (1.10, .07, .44), (1.00, .09, .30) };
        static readonly (double, double)[] GULLS = { (.42, .74), (.52, .80), (.33, .67) };
        static readonly (double, double, double, int, int)[] FRUIT = { (.655, .250, .092, 0x8f1f1c, 0xec6a3c), (.835, .215, .085, 0xb8862a, 0xf8dc6a), (.985, .185, .074, 0x9c2a20, 0xf08a4a), (.560, .165, .070, 0x6f8f2c, 0xc9dc62) };

        // a palm that leans to the right: its trunk from the foot, eight fronds that hang from the top
        static int Frond(double x, double y, double[] c, double px, double py, double h, int dark, int light, int trunk)
        {
            double tx = px + h * .30, ty = py + h; for (int k = 0; k < 9; k++)
            {
                double a = -.55 + k * .53, dx = Math.Cos(a), dy = Math.Sin(a), l = h * .46, u = (x - tx) * Math.Sign(dx == 0 ? 1 : dx) / Math.Max(.35, Math.Abs(dx)) / l; if (u < 0 || u > 1) continue; double line = ty + dy * l * u * .9 - l * .62 * u * u, thick = h * .060 * Math.Sin(Math.Min(1, u * 1.05 + .08) * 3.0) + .003, off = y - line;
                if (off < thick * .35 && off > -thick * (1.1 + .5 * Math.Sin(u * 46))) { Paint(c, dark, light, .5 + off / thick * .5 + .3 * dy + .2 * Math.Sin(u * 46)); return k % 2 == 0 ? 3 : 4; }
            }
            if (Round(x, y, tx - .012, ty - .020, .017, .017) < 1 || Round(x, y, tx + .018, ty - .024, .016, .016) < 1) { Paint(c, dark == 0x1d2b33 ? 0x241a1c : 0x7a4a26); return 5; } double t = (y - py) / h; if (t > 0 && t < 1 && Math.Abs(x - px - h * .30 * t * t) < h * (.034 - .014 * t)) { Paint(c, trunk, (Math.Sin(y * 160) > .5 ? .82 : 1.05) - (x > px + h * .30 * t * t ? .15 : 0)); return 3; } return -1;
        }
    }
}
