// Step U1239: the kite of the player's own (Core/Kiteflight): what it is made of. A bowed sail on a cross of two sticks, eight pairs of colours and six pictures; the sail is a small mesh with a painted texture, the sticks and the
// bridle are a model of their own (own_kt_frame).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public struct Kitecraft
    {
        public const double TOP = .270, BAR = .085, FOOT = -.360, HALF = .255, KNOT = .170, KNOTY = .030;      // its corners; where the string is tied: so far before the sail, towards the one who holds it
        public readonly struct Dye { public readonly string Name; public readonly int A, B; public Dye(string name, int a, int b) { Name = name; A = a; B = b; } }      // A: the sail, B: what is painted on it
        public static readonly Dye[] DYES = { new Dye("Красный", 0xd9453c, 0xfbe9c6), new Dye("Жёлтый", 0xf6b93b, 0xdf4f38), new Dye("Синий", 0x3a78c2, 0xfdf6e6), new Dye("Зелёный", 0x5fa645, 0xffd75e), new Dye("Розовый", 0xee86ab, 0x84479a), new Dye("Лиловый", 0x8661cc, 0xffd166), new Dye("Оранжевый", 0xee7f2c, 0x2b8a90), new Dye("Бирюзовый", 0x38ada2, 0xfbe9c6) };
        public static readonly string[] MOTIFS = { "Ромбы", "Полоски", "Солнышко", "Котик", "Рыбка", "Ромашка" };

        public int Hue, Motif;
        public string Saved => Hue + "," + Motif;
        public static Kitecraft Read(string s) { var q = (s ?? "").Split(','); var k = new Kitecraft { Hue = 1, Motif = 2 }; if (q.Length == 2 && int.TryParse(q[0], out int h) && int.TryParse(q[1], out int m) && h >= 0 && h < DYES.Length && m >= 0 && m < MOTIFS.Length) { k.Hue = h; k.Motif = m; } return k; }

        // half the width of the sail at a height
        public static double Wide(double y) => y >= TOP || y <= FOOT ? 0 : y > BAR ? HALF * (TOP - y) / (TOP - BAR) : HALF * (y - FOOT) / (BAR - FOOT);
        // how far the sail bends away from the one who holds the string: the ends of the cross stick are bent back, and the wind stands in the cloth
        public static double Bow(double x, double y) { double w = Wide(y), u = Math.Abs(x) / HALF; return -.075 * u * u - (w > 1e-6 ? .020 * Math.Sin(Math.PI * Math.Min(1, Math.Abs(x) / w)) * Math.Min(1, w / .12) : 0); }

        // ---- the painting: what colour a spot has, 0…1 per channel as the eye sees them (sRGB)
        static double[] Hex(int c) => new[] { (c >> 16 & 255) / 255.0, (c >> 8 & 255) / 255.0, (c & 255) / 255.0 };
        static double Round(double x, double y, double cx, double cy, double rx, double ry) => Math.Sqrt((x - cx) * (x - cx) / (rx * rx) + (y - cy) * (y - cy) / (ry * ry));      // below 1: inside
        static bool Line(double x, double y, double ax, double ay, double bx, double by, double w) { double dx = bx - ax, dy = by - ay, t = Math.Max(0, Math.Min(1, ((x - ax) * dx + (y - ay) * dy) / (dx * dx + dy * dy))), px = x - ax - dx * t, py = y - ay - dy * t; return px * px + py * py < w * w; }
        static bool Smile(double x, double y, double cx, double cy, double r, double w) { double d = Math.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)); return y < cy && Math.Abs(d - r) < w && Math.Abs(x - cx) < r * .86; }

        public static double[] Spot(int hue, int motif, double x, double y)
        {
            double[] a = Hex(DYES[hue].A), b = Hex(DYES[hue].B), dark = Hex(0x3b2a22), white = Hex(0xfffaf0), pink = Hex(0xf28b8b), gold = Hex(0xffc93c); double w = Wide(y), slope = y > BAR ? HALF / (TOP - BAR) : HALF / (BAR - FOOT), rim = (w - Math.Abs(x)) / Math.Sqrt(1 + slope * slope);
            double[] Shade(double[] c, double k) => new[] { c[0] * k, c[1] * k, c[2] * k }; if (rim < .012) return Shade(b, .92); double ax = Math.Abs(x);
            switch (motif)
            {
                case 0: { bool other = x > 0 ^ y > BAR; double d = Math.Abs(x) / .105 + Math.Abs(y - BAR) / .125; return d < .55 ? other ? a : b : d < 1 ? other ? b : a : other ? a : b; }
                case 1: { double k = (y + ax * .62 - FOOT) / .085; return ((int)Math.Floor(k) & 1) == 0 ? a : b; }
                case 2:
                {
                    double cy = .050, r = Round(x, y, 0, cy, .088, .088), t = Math.Atan2(y - cy, x); double[] sun = hue == 1 || hue == 6 ? white : gold; if (Round(ax, y, .032, cy + .020, .0095, .0135) < 1 || Smile(x, y, 0, cy - .006, .042, .0050)) return dark; if (Round(ax, y, .056, cy - .010, .0150, .0110) < 1) return pink; if (r < 1) return sun;
                    double ray = Math.Abs(((t / (Math.PI / 6)) % 1 + 1) % 1 - .5) * 2, far = 1.20 + .62 * (1 - ray); return r > 1.14 && r < far && ray < .72 ? sun : y + ax * .8 < -.160 && ((int)Math.Floor((y + ax * .8) / .040) & 1) == 0 ? b : a;
                }
                case 3:
                {
                    double cy = .035; if (Round(ax, y, .040, cy + .014, .0115, .0170) < 1) return Round(ax, y, .037, cy + .019, .0040, .0055) < 1 ? white : dark; if (Round(x, y, 0, cy - .016, .0110, .0075) < 1) return pink; if (Smile(ax, y, .014, cy - .024, .0140, .0032)) return dark; for (int k = -1; k <= 1; k++) if (Line(ax, y, .052, cy - .022 + .006 * k, .118, cy - .016 + .020 * k, .0026)) return dark;
                    double ear = ax - .062; bool ears = y > cy + .040 && y < cy + .128 - Math.Abs(ear) * 2.3 && Math.Abs(ear) < .040; if (ears) return y < cy + .108 - Math.Abs(ear) * 2.9 && Math.Abs(ear) < .020 ? pink : b; double head = Round(x, y, 0, cy, .104, .084); if (head < 1) return y > cy + .046 && ax < .030 && ((int)Math.Floor(ax / .0075) & 1) == 1 ? Shade(a, .95) : b; return Round(ax, y, .034, -.182, .0120, .0150) < 1 || Round(ax, y, .0125, -.164, .0110, .0150) < 1 || Round(x, y, 0, -.216, .026, .020) < 1 ? b : a;
                }
                case 4:
                {
                    if (Round(ax, y, .058, .105, .030, .032) < 1) return Round(ax, y, .052, .102, .014, .017) < 1 ? dark : white; if (Smile(x, y, 0, .090, .030, .0050)) return dark; if (y > .050 + ax * .18) return a; double row = (.050 - y + ax * .18) / .046; int n = (int)Math.Floor(row); double cx = ((x / .064 + (n & 1) * .5) % 1 + 1) % 1 - .5, part = row - n, arc = Math.Sqrt(Math.Max(0, 1 - 4 * cx * cx)); return part > arc ? (n & 1) == 0 ? a : b : part > arc - .20 ? Shade(a, .78) : (n & 1) == 0 ? b : a;
                }
                default:
                {
                    double cy = .045, d = Math.Sqrt(x * x + (y - cy) * (y - cy)), t = Math.Atan2(y - cy, x) / (Math.PI / 5), leaf = Math.Abs(((t % 1) + 1) % 1 - .5) * 2; if (d < .034) return d < .026 ? gold : Shade(gold, .86); if (d < .118 && leaf < .86 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((d - .076) / .046, 2)))) return Shade(white, leaf < .10 && d < .09 ? .90 : 1);
                    if (Line(x, y, 0, cy - .05, 0, -.300, .0055)) return b; double lx = ax - .040, ly = y + .165 - ax * .6; return Round(lx, ly, 0, 0, .036, .016) < 1 ? b : a;
                }
            }
        }

        // the picture of the sail, rows from below. cut: as a small picture for a button, what is not sail is clear; otherwise as the shader TerraMir/Canvas wants it: the root of the linear colour, alpha 0
        public static byte[] Picture(int hue, int motif, int wide, int high, bool cut)
        {
            var px = new byte[wide * high * 4]; for (int j = 0; j < high; j++) for (int i = 0; i < wide; i++)
            {
                double r = 0, g = 0, b = 0, full = 0; for (int s = 0; s < 4; s++) { double x = ((i + .25 + .5 * (s & 1)) / wide * 2 - 1) * HALF, y = FOOT + (j + .25 + .5 * (s >> 1)) / high * (TOP - FOOT); bool on = Math.Abs(x) < Wide(y); if (cut && !on) continue; if (!on) x = Math.Sign(x) * Math.Max(0, Wide(y) - .001); var c = Spot(hue, motif, x, y); r += c[0]; g += c[1]; b += c[2]; full++; }
                int at = (j * wide + i) * 4; if (full > 0) { r /= full; g /= full; b /= full; } byte B(double v) => (byte)Math.Max(0, Math.Min(255, Math.Round((cut ? v : Math.Sqrt(v <= .04045 ? v / 12.92 : Math.Pow((v + .055) / 1.055, 2.4))) * 255))); px[at] = B(r); px[at + 1] = B(g); px[at + 2] = B(b); px[at + 3] = cut ? (byte)(255 * full / 4) : (byte)0;
            }
            return px;
        }

        // the sail: both its sides, with the place of each corner in the picture
        public static void Sail(List<double> pos, List<double> nor, List<double> uv, List<int> tri)
        {
            const int M = 14, N = 14; for (int side = 1; side >= -1; side -= 2)
            {
                int from = pos.Count / 3; for (int j = 0; j <= M; j++)
                {
                    double y = j <= M / 2 ? FOOT + (BAR - FOOT) * j / (M / 2) : BAR + (TOP - BAR) * (j - M / 2) / (M - M / 2), w = Wide(y); for (int i = 0; i <= N; i++) { double x = w * (2.0 * i / N - 1), e = .004, dx = (Bow(x + e, y) - Bow(x - e, y)) / (2 * e), dy = (Bow(x, Math.Min(TOP - .01, y + e)) - Bow(x, Math.Max(FOOT + .01, y - e))) / (2 * e); var n = Sculpt.Unit(new[] { -dx * side, -Math.Max(-.6, Math.Min(.6, dy)) * side, side }); pos.Add(x); pos.Add(y); pos.Add(Bow(x, y) - (side < 0 ? .0015 : 0)); nor.AddRange(n); uv.Add(x / HALF * .5 + .5); uv.Add((y - FOOT) / (TOP - FOOT)); }
                }
                for (int j = 0; j < M; j++) for (int i = 0; i < N; i++) { int a = from + j * (N + 1) + i, b = a + 1, c = a + N + 1, d = c + 1; if (side > 0) tri.AddRange(new[] { a, b, d, a, d, c }); else tri.AddRange(new[] { a, d, b, a, c, d }); }
            }
        }
    }

    public static partial class Herds
    {
        // the cross behind the sail, and the bridle before it
        static void Kiteframe(Sculpt m)
        {
            const double R = .0042; m.Stick(new[] { C(0, Kitecraft.FOOT - .012, -.004), C(0, -.120, -.007), C(0, .090, -.008), C(0, Kitecraft.TOP + .012, -.004) }, Even(4, R), HONEYWOOD, t => 1, 6); var cross = new List<double[]>(); for (int k = 0; k <= 10; k++) { double x = (Kitecraft.HALF + .012) * (k / 5.0 - 1); cross.Add(C(x, Kitecraft.BAR, -.075 * x * x / (Kitecraft.HALF * Kitecraft.HALF) - .010)); } m.Stick(cross, Even(11, R * .9), HONEYWOOD, t => .92, 6);
            m.Stick(new[] { C(-.010, Kitecraft.BAR - .010, -.010), C(.010, Kitecraft.BAR + .010, -.014) }, Even(2, .0062), ROOMROSE, t => 1, 6); var knot = C(0, Kitecraft.KNOTY, Kitecraft.KNOT); foreach (double y in new[] { .170, -.190 }) m.Stick(new[] { C(0, y, .001), knot }, Even(2, .0016), SIGNCREAM, t => 1, 4); Orb(m, knot, .0058, .0058, .0058, y => SIGNCREAM, 7, 5);
        }
        // the stick in both hands with the string wound on it: it lies across, 0, 0, 0 is its middle
        static void Kitereel(Sculpt m)
        {
            m.Stick(new[] { C(-.040, 0, 0), C(.040, 0, 0) }, Even(2, .0048), HONEYWOOD, t => 1, 7); Posed(m, C(0, 0, 0), C(1, 0, 0), null, q => Turn(q, new[,] { { .0052, -.017 }, { .0100, -.012 }, { .0122, 0 }, { .0100, .012 }, { .0052, .017 } }, 9, (k, w) => Lit(SIGNCREAM, k % 2 == 0 ? 1.02 : .90))); foreach (int e in new[] { -1, 1 }) Orb(m, C(.041 * e, 0, 0), .0062, .0062, .0062, y => ROOMROSE, 7, 5);
        }
        // a bow of the tail, white: its knot at 0, 0, 0, its wings along x
        static void Kitebow(Sculpt m)
        {
            foreach (int e in new[] { -1, 1 }) for (int side = 1; side >= -1; side -= 2) { var n = Sculpt.Unit(C(e * .35, 0, side)); int f = m.Corner(C(0, 0, 0), n, C(1, 1, 1), .74); m.Corner(C(e * .046, .026, .010), n, C(1, 1, 1), 1.0); m.Corner(C(e * .038, .001, .018), n, C(1, 1, 1), .93); m.Corner(C(e * .046, -.024, .008), n, C(1, 1, 1), .97); bool flip = e * side < 0; if (flip) { m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); } else { m.Face(f, f + 2, f + 1); m.Face(f, f + 3, f + 2); } }
            Orb(m, C(0, 0, .002), .0078, .0088, .0078, y => C(.86, .86, .86), 8, 5);
        }
        // a small paper lantern at the end of the tail; it hangs from 0, 0, 0
        static void Kitelamp(Sculpt m) => Festivities.Lantern(m, C(0, 0, 0), .044, C(1, .560, .160));
    }
}
