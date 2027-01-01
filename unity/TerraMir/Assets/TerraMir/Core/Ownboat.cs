// Step U1256: the boat of the player's own: the colour of its sail and what is sewn on it, the colour of its side, the name on its board. The newcomers sail in it (Core/Landfall), so do those who go for a trip and to fish (Core/Cruise), and
// between whiles it lies at anchor near the pier (Core/Boatberth). The sail, the small sail, the pennant and the two name boards are small meshes with painted textures (Runtime/Boatcloth, the shader TerraMir/Canvas); what is of wood is a
// model (own_boat_hull0 …, own_boat_boom).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Ownboat
    {
        public readonly struct Cloth { public readonly string Name; public readonly int A, B, C; public Cloth(string name, int a, int b, int c) { Name = name; A = a; B = b; C = c; } }      // A: the cloth, B: its band and its edge, C: the picture
        public readonly struct Side { public readonly string Name; public readonly int Top, Middle, Low, Letters; public Side(string name, int top, int middle, int low, int letters) { Name = name; Top = top; Middle = middle; Low = low; Letters = letters; } }
        public static readonly Cloth[] CLOTHS = { new Cloth("Сливочный", 0xf7f0de, 0x299298, 0xf1bb55), new Cloth("Бирюзовый", 0x2f9ba2, 0xfbf1da, 0xffe3a0), new Cloth("Терракотовый", 0xc65f42, 0xfbecd0, 0xfbecd0), new Cloth("Синий", 0x3f78b8, 0xfdf6e6, 0xffd75e), new Cloth("Жёлтый", 0xf3bd4b, 0xc9573e, 0xa8432f), new Cloth("Зелёный", 0x6ba35a, 0xfdf3d6, 0xffe08a), new Cloth("Розовый", 0xee9fb4, 0x8a4f97, 0xfff4ea), new Cloth("Белый", 0xfcf8ee, 0x35568f, 0x35568f) };
        public static readonly Side[] SIDES = { new Side("Бирюзовый", 0x299298, 0xf2e6c8, 0xc55c3f, 0x1d6d73), new Side("Синий", 0x2f62a3, 0xf2e6c8, 0xc55c3f, 0x264f86), new Side("Красный", 0xbd4430, 0xf2e6c8, 0x3a6073, 0x96301f), new Side("Жёлтый", 0xe7ab3b, 0xf2e6c8, 0x2c7c84, 0x8a4a1c), new Side("Зелёный", 0x5b9450, 0xf2e6c8, 0x8a4a2c, 0x3f6e37), new Side("Белый", 0xf2e6c8, 0x3f78b8, 0x2c4f7e, 0x2c4f7e) };
        public static readonly string[] MOTIFS = { "Солнышко", "Якорь", "Рыбка", "Чайка", "Роза ветров", "Ромашка", "Кит", "Полоски" };
        public static readonly string[] NAMES = { "Чайка", "Ласточка", "Волна", "Удача", "Бриз", "Жемчужина", "Звёздочка", "Улитка", "Мечта", "Дельфин", "Кувшинка", "Светлячок", "Пёрышко", "Калинка", "Заря", "Ракушка" };
        public const int LONGEST = 12; public const string FIRST = "Чайка";

        public int Hue, Motif, Hull, Prow = -1; public string Name = FIRST; public bool Own;      // Own: the player has chosen something
        public string Saved => Own ? Hue + "," + Motif + "," + (Hull + TENS * (Prow + 1)) + "," + Name : ""; const int TENS = 10;      // step U1259: Prow: the carved figure at the bow (Core/Figureheads), −1: none; it is kept together with the colour of the side
        public static Ownboat Read(string s)
        {
            var o = new Ownboat(); var q = (s ?? "").Split(new[] { ',' }, 4); if (q.Length < 4 || !int.TryParse(q[0], out int h) || !int.TryParse(q[1], out int m) || !int.TryParse(q[2], out int b) || h < 0 || m < 0 || b < 0) return o; int w = b / TENS - 1; b %= TENS; if (h >= CLOTHS.Length || m >= MOTIFS.Length || b >= SIDES.Length || w >= Figureheads.Count) return o;
            o.Hue = h; o.Motif = m; o.Hull = b; o.Prow = w; o.Own = true; o.Name = Clean(q[3]); if (o.Name.Length == 0) o.Name = FIRST; return o;
        }
        // what can be painted: letters, figures, a hyphen, single spaces
        public static string Clean(string s)
        {
            string r = ""; foreach (char c in s ?? "") { if (r.Length >= LONGEST) break; if (c == ' ' ? r.Length == 0 || r[r.Length - 1] == ' ' : !Handletters.Knows(c)) continue; r += c; } return r.TrimEnd();
        }
        // another name from the list, not the one it has
        public static string Another(string now, Func<double> rand) { string s; do s = NAMES[(int)(rand() * NAMES.Length) % NAMES.Length]; while (s == now); return s; }
        public string Sailcloth => Hue + "," + Motif; public string Board => Hull + "," + Name; public bool Dressed;      // what is painted: its sail, its boards; Dressed: both paintings are there (Runtime/Boatcloth)
        public string Called => "«" + Name + "»";
        public string Hullmodel => "own_boat_hull" + Hull; public const string BOOM = "own_boat_boom";

        // ---- the colours
        static double[] Hex(int c) => new[] { (c >> 16 & 255) / 255.0, (c >> 8 & 255) / 255.0, (c & 255) / 255.0 };
        static double[] Shade(double[] c, double k) => new[] { Math.Min(1, c[0] * k), Math.Min(1, c[1] * k), Math.Min(1, c[2] * k) };
        internal static double[] Paint(int c) { var h = Hex(c); return new[] { Evening.ToLinear(h[0]), Evening.ToLinear(h[1]), Evening.ToLinear(h[2]) }; }

        // the middle of the board on that side (1: starboard seen from astern on the left … the side of +x), in the boat's frame
        public static double[] Boardmiddle(int side) => Skiffs.Boardat(.5, .5, side, .0062);

        // ---- the large sail: x from the mast, y over its foot; its picture stands on a square of cloth of which the sail takes the half by the mast, and what is free is for the small sail and the pennant
        public const double WIDE = .82, HIGH = .895, LOW = Skiffs.FERRYBOOM + .025, EX = .262, EY = .385, ER = .172;      // the picture's middle and size
        public static double Chord(double v) => .800 * Math.Pow(Math.Max(0, 1 - v), .80) + .020;
        static readonly double[] JIB = { .46, .62, .80, 1 }, FLAG = { .66, .82, .86, 1 };      // x0, x1 of the picture's width in cells, y0, y1 of its height
        static double Round(double x, double y, double cx, double cy, double rx, double ry) => Math.Sqrt((x - cx) * (x - cx) / (rx * rx) + (y - cy) * (y - cy) / (ry * ry));
        static double Off(double x, double y, double ax, double ay, double bx, double by) { double dx = bx - ax, dy = by - ay, t = Math.Max(0, Math.Min(1, ((x - ax) * dx + (y - ay) * dy) / (dx * dx + dy * dy))), px = x - ax - dx * t, py = y - ay - dy * t; return Math.Sqrt(px * px + py * py); }

        // what is sewn on, in a circle of 1: 0 nothing, 1 the picture's colour, 2 the cloth shows through, 3 a shade darker
        static int Sewn(int motif, double x, double y)
        {
            double r = Math.Sqrt(x * x + y * y), t = Math.Atan2(y, x), ax = Math.Abs(x); switch (motif)
            {
                case 0: { if (r < .50) return 1; double k = ((t / (Math.PI / 5)) % 1 + 1) % 1, a = Math.Abs(k - .5) * 2; int n = (int)Math.Floor(t / (Math.PI / 5) + 10); double far = n % 2 == 0 ? 1 : .86; return r > .61 && r < far && 1 - a < .56 * (far - r) / (far - .61) * 1.05 ? 1 : 0; }
                case 1:
                {
                    double ring = Math.Abs(Round(x, y, 0, .80, 1, 1) - .125); if (ring < .055) return 1; if (ax < .075 && y > -.80 && y < .68) return 1; if (Math.Abs(y - .42) < .065 && ax < .38) return 1; if (Round(ax, y, .40, .42, .085, .085) < 1) return 1;
                    double arm = Math.Abs(Math.Sqrt(x * x + (y + .10) * (y + .10)) - .68), w = Math.Atan2(y + .10, ax); if (arm < .075 && w < -.30 && y < .2) return 1; double fx = ax - .66, fy = y + .28; return fx > -.17 && fx < .17 && fy > -.10 && fy < .20 - Math.Abs(fx - .01) * 1.75 ? 1 : 0;
                }
                case 2:
                {
                    double body = Round(x, y, -.14, 0, .68, .40 * (1 - .18 * (x + .14))); if (Round(x, y, -.52, .07, .075, .075) < 1) return 2; if (body < 1) return Math.Abs(x + .30 - .10 * Math.Cos(y * 3)) < .030 ? 2 : x > -.16 && Math.Abs(((x * 5.2 + Math.Cos(y * 9) * .25) % 1 + 1) % 1 - .5) < .085 ? 2 : 1;
                    if (x > .40 && x < .96) { double k = (x - .40) / .56; return Math.Abs(y) < .10 + .42 * k && Math.Abs(y) > .46 * Math.Max(0, k - .52) ? 1 : 0; } return x > -.30 && x < .18 && y > .30 && y < .30 + .26 * (1 - Math.Abs(x + .02) / .24) ? 1 : 0;
                }
                case 3:
                {
                    double wing = Math.Min(Math.Min(Off(ax, y, 0, .06, .24, .34), Off(ax, y, .24, .34, .52, .44)), Off(ax, y, .52, .44, .96, .22)), thick = ax < .24 ? .125 : ax < .52 ? .105 : .105 * (1 - (ax - .52) / .50); if (wing < thick) return 1; if (Round(x, y, 0, .02, .135, .25) < 1) return 1;
                    for (int k = 0; k < 2; k++) { double wave = y + .46 + .27 * k - .055 * Math.Sin(x * 9 + k * 1.6); if (Math.Abs(wave) < .050 && ax < .78 - .22 * k) return 1; } return 0;
                }
                case 4:
                {
                    double d1 = Math.Min(ax / .20 + Math.Abs(y), ax + Math.Abs(y) / .20), c = (x + y) * .70711, s = (y - x) * .70711, d2 = Math.Min(Math.Abs(c) / .17 + Math.Abs(s) / .66, Math.Abs(c) / .66 + Math.Abs(s) / .17); if (r < .095) return 2; if (d1 < 1) return (ax / .20 + Math.Abs(y) < ax + Math.Abs(y) / .20 ? x * y > 0 : x * y < 0) ? 1 : 3; if (d2 < 1) return (Math.Abs(c) < Math.Abs(s) ? c * s > 0 : c * s < 0) ? 1 : 3; return Math.Abs(r - .50) < .032 ? 1 : 0;
                }
                case 5: { double k = ((t / (Math.PI / 4.5)) % 1 + 1) % 1, leaf = Math.Abs(k - .5) * 2; if (r < .27) return r < .22 ? 4 : 3; return r < .96 && leaf < .84 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((r - .66) / .44, 2))) ? 1 : 0; }
                case 6:
                {
                    if (Round(x, y, -.56, -.13, .052, .060) < 1) return 2; double body = Round(x, y, -.18, -.14, .70, .47); bool flat = y > -.50; if (body < 1 && flat) return y < -.30 + .16 * (x + .5) && x < .22 && y > -.47 && ((int)Math.Floor((x + 2) * 11) & 1) == 0 ? 2 : 1; double stem = Off(x, y, .36, -.16, .74, .20); if (stem < .17 - .10 * Math.Max(0, (x - .36) / .40)) return 1;
                    double cx = x - .76, cy = y - .30, l1 = (cx + cy) * .70711, l2 = (cy - cx) * .70711; if (Round(cx + .15, cy - .07, 0, 0, .20, .105) < 1 || Round(cx - .13, cy + .01, 0, 0, .18, .100) < 1) return 1; double jet = Math.Min(Off(x, y, -.30, .36, -.30, .58), Math.Min(Off(x, y, -.30, .58, -.44, .74), Off(x, y, -.30, .58, -.16, .74))); return jet < .045 || Round(x, y, -.53, .66, .06, .07) < 1 || Round(x, y, -.07, .66, .06, .07) < 1 ? 1 : 0;
                }
                default: return 0;
            }
        }
        // the colour of a spot as the eye sees it, 0 … 1
        public static double[] Spot(int hue, int motif, double x, double y)
        {
            var d = CLOTHS[hue]; double[] a = Hex(d.A), b = Hex(d.B), c = Hex(d.C); double v = y / HIGH; if (x > FLAG[0] - .01 && v > FLAG[2] - .01) return v < (FLAG[2] + FLAG[3]) / 2 ? a : b; if (x > JIB[0] - .01 && v > JIB[2] - .01) return Shade(a, .93 + .07 * ((int)((v - JIB[2]) / (1 - JIB[2]) * 9) & 1));
            double seam = .945 + .055 * ((int)(v * 9) & 1), chord = Chord(v), edge = Math.Min(x - .004, Math.Min((chord - x) * .76, Math.Min(y, (1 - v) * HIGH))); if (v < .97 && edge < .014) return Shade(b, seam); if (motif == MOTIFS.Length - 1) return Shade(((int)(y / .099) & 1) == 0 ? a : b, seam); if (y > .090 && y < .168) return Shade(b, seam);
            double ex = (x - EX) / ER, ey = (y - EY) / ER; int s = ex * ex + ey * ey < 1.1 ? Sewn(motif, ex, ey) : 0; return s == 1 ? Shade(c, seam * 1.03) : s == 3 ? Shade(c, seam * .78) : s == 4 ? Shade(Hex(hue is 4 or 0 ? 0xd9763a : 0xffc93c), seam) : Shade(a, seam);
        }
        // the same in linear light, for a model
        internal static double[] Dye(int hue, int motif, double x, double y) { var c = Spot(hue, motif, x, y); return new[] { Evening.ToLinear(c[0]), Evening.ToLinear(c[1]), Evening.ToLinear(c[2]) }; }
        static byte Byte(double v) => (byte)Math.Max(0, Math.Min(255, Math.Round(v * 255))); static double Root(double v) => Math.Sqrt(Evening.ToLinear(v));
        // its picture, rows from below. cut: for a button, what is not the sail is clear; else as the shader wants it: the root of the linear colour, alpha 0
        public static byte[] Picture(int hue, int motif, int wide, int high, bool cut)
        {
            var px = new byte[wide * high * 4]; for (int j = 0; j < high; j++) for (int i = 0; i < wide; i++)
            {
                double r = 0, g = 0, b = 0, full = 0; for (int s = 0; s < 4; s++) { double x = (i + .25 + .5 * (s & 1)) / wide * WIDE, y = (j + .25 + .5 * (s >> 1)) / high * HIGH; if (cut && x > Chord(y / HIGH)) continue; var c = Spot(hue, motif, x, y); r += c[0]; g += c[1]; b += c[2]; full++; } if (full > 0) { r /= full; g /= full; b /= full; }
                int at = (j * wide + i) * 4; px[at] = Byte(cut ? r : Root(r)); px[at + 1] = Byte(cut ? g : Root(g)); px[at + 2] = Byte(cut ? b : Root(b)); px[at + 3] = cut ? (byte)(255 * full / 4) : (byte)0;
            }
            return px;
        }
        // the board with the name, rows from below: a light board with an edge, the letters in the colour of the side
        public const double BOARDL = .372, BOARDH = .058; public static byte[] Nameboard(string name, int hull, int wide, int high)
        {
            var L = new List<double[]>(); double far = Handletters.Strokes(name, L), cap = Math.Min(BOARDH * .56, (BOARDL - .040) / Math.Max(.1, far)), x0 = (BOARDL - far * cap) / 2, y0 = (BOARDH - cap) / 2; double[] ground = Hex(0xfaf0d8), ink = Hex(SIDES[hull].Letters), rim = Hex(0xa8713a); var px = new byte[wide * high * 4]; double dot = BOARDL / wide;
            for (int j = 0; j < high; j++) for (int i = 0; i < wide; i++)
            {
                double x = (i + .5) / wide * BOARDL, y = (j + .5) / high * BOARDH, edge = Math.Min(Math.Min(x, BOARDL - x), Math.Min(y, BOARDH - y)), k = Math.Max(0, Math.Min(1, .5 + (Handletters.BRUSH * cap * (1 + .10 * Math.Sin(x * 310 + y * 90)) - Handletters.Near(L, (x - x0) / cap, (y - y0) / cap) * cap) / dot)), e = Math.Max(0, Math.Min(1, .5 + (.0055 - edge) / dot)), tone = .97 + .03 * Math.Sin(y * 900 + Math.Sin(x * 40) * 2);
                int at = (j * wide + i) * 4; for (int q = 0; q < 3; q++) { double c = ground[q] * tone; c += (ink[q] - c) * k; c += (rim[q] - c) * e; px[at + q] = Byte(Root(c)); }
            }
            return px;
        }

        // ---- the meshes: corners, their directions, their places in the picture (0 … 1)
        static void Cloths(int nu, int nv, Func<double, double, double[]> at, Func<double, double, (double x, double y)> where, int sides, List<double> pos, List<double> nor, List<double> uv, List<int> tri)
        {
            const double E = .01; for (int side = 0; side < sides; side++)
            {
                int from = pos.Count / 3; double turn = side == 0 ? 1 : -1; for (int i = 0; i <= nu; i++) for (int j = 0; j <= nv; j++) { double u = i / (double)nu, v = j / (double)nv; var g = Sculpt.Unit(Rounding.Cross(Sculpt.Less(at(Math.Min(1, u + E), v), at(Math.Max(0, u - E), v)), Sculpt.Less(at(u, Math.Min(1, v + E)), at(u, Math.Max(0, v - E))))); var p = at(u, v); for (int q = 0; q < 3; q++) { pos.Add(p[q] + g[q] * turn * .0012 * (sides - 1)); nor.Add(g[q] * turn); } var w = where(u, v); uv.Add(w.x); uv.Add(w.y); }
                for (int i = 0; i < nu; i++) for (int j = 0; j < nv; j++) { int a = from + i * (nv + 1) + j, b = a + nv + 1; if (side == 0) tri.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1 }); else tri.AddRange(new[] { a, a + 1, b, a + 1, b + 1, b }); }
            }
        }
        // the large sail; the mast's foot is the origin, as in the model of the boom
        public static void Sail(List<double> pos, List<double> nor, List<double> uv, List<int> tri) => Cloths(14, 18, Skiffs.Sailat, (u, v) => (u * Chord(v) / WIDE, v), 2, pos, nor, uv, tri);
        // the small sail and the pennant, in the boat's own frame
        public static void Small(List<double> pos, List<double> nor, List<double> uv, List<int> tri) { Cloths(7, 12, Skiffs.Jibat, (u, v) => ((JIB[0] + (JIB[1] - JIB[0]) * (.1 + .8 * u)) / WIDE, JIB[2] + (JIB[3] - JIB[2]) * (.04 + .9 * (1 - v))), 2, pos, nor, uv, tri); Cloths(9, 2, Skiffs.Pennantat, (u, v) => ((FLAG[0] + (FLAG[1] - FLAG[0]) * (.1 + .8 * u)) / WIDE, FLAG[2] + (FLAG[3] - FLAG[2]) * (.1 + .8 * v)), 2, pos, nor, uv, tri); }
        // the two boards at the bow: on either side the name runs from left to right for who looks at it
        public static void Boards(List<double> pos, List<double> nor, List<double> uv, List<int> tri) { Cloths(10, 1, (u, v) => Skiffs.Boardat(1 - u, v, 1, .0062), (u, v) => (u, v), 1, pos, nor, uv, tri); Cloths(10, 1, (u, v) => Skiffs.Boardat(u, v, -1, .0062), (u, v) => (u, v), 1, pos, nor, uv, tri); }
    }
}
