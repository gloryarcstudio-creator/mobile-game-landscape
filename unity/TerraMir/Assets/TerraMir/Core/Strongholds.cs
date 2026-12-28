// Step U1049: the mountain fort as it is restored. The page had bare blocks: a great tower with four dark boards for windows, cubes along the walls, a box for a shed and a well of three sticks. The walls, the round
// towers with their roofs, the gatehouse, the banners, the hay, the casks and the fire stay (Core/Garrison, Core/Gatehouse). Here come corner stones and a sloping foot, a crown on corbels with capped battlements,
// windows with leads and shutters that are lit in the evening, buttresses and arrow slits, a door under an arch between two lanterns, a stable under shakes, a ladder to the wall's walk and a well with a windlass.
// In the model's own space (y up, the gate looks to +z).
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        const double KEEPX = -.250, KEEPZ = -.300, KEEPHALF = .600;
        static double[] Fortstone(double k, int seed) => Lit(ASHLAR, .82 + .30 * Sculpt.Dice(k, seed));

        // a stone with a blunt point that sheds the snow; o: the middle of its foot
        static void Coping(Sculpt m, double[] o, double hx, double hz, double edge, double rise, double[] c)
        {
            double[] P(double x, double y, double z) => C(o[0] + x, o[1] + y, o[2] + z); var ring = new[] { new[] { -hx, -hz }, new[] { hx, -hz }, new[] { hx, hz }, new[] { -hx, hz } };
            for (int k = 0; k < 4; k++)
            {
                double[] a = ring[k], b = ring[(k + 1) % 4], side = Sculpt.Unit(C((a[0] + b[0]) / hx, 0, (a[1] + b[1]) / hz)); double run = side[0] != 0 ? hx : hz; var slope = Sculpt.Unit(C(side[0] * rise, run, side[2] * rise));
                int f = m.Corner(P(a[0], 0, a[1]), side, c, .90); m.Corner(P(b[0], 0, b[1]), side, c, .90); m.Corner(P(b[0], edge, b[1]), side, c); m.Corner(P(a[0], edge, a[1]), side, c); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3);
                f = m.Corner(P(a[0], edge, a[1]), slope, c, 1.08); m.Corner(P(b[0], edge, b[1]), slope, c, 1.08); m.Corner(P(0, edge + rise, 0), slope, c, 1.16); m.Face(f, f + 1, f + 2);
            }
            int low = m.Count; foreach (var p in ring) m.Corner(P(p[0], 0, p[1]), C(0, -1, 0), c, .6); m.Face(low, low + 1, low + 2); m.Face(low, low + 2, low + 3);
        }
        // a stone that leans against a wall (z = wall, looking to +z): deep at its foot, thin at its top
        static void Ramp(Sculpt m, double x, double y, double wall, double half, double high, double foot, double top, double[] c)
        {
            var n = Sculpt.Unit(C(0, foot - top, high)); double b = wall - .010; int f = m.Corner(C(x - half, y, wall + foot), n, c, .92); m.Corner(C(x + half, y, wall + foot), n, c, .92); m.Corner(C(x + half, y + high, wall + top), n, c, 1.08); m.Corner(C(x - half, y + high, wall + top), n, c, 1.08); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3);
            foreach (int s in new[] { -1, 1 }) { f = m.Corner(C(x + s * half, y, b), C(s, 0, 0), c, .82); m.Corner(C(x + s * half, y, wall + foot), C(s, 0, 0), c, .82); m.Corner(C(x + s * half, y + high, wall + top), C(s, 0, 0), c, .92); m.Corner(C(x + s * half, y + high, b), C(s, 0, 0), c, .92); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }
            f = m.Corner(C(x - half, y + high, b), C(0, 1, 0), c, 1.1); m.Corner(C(x + half, y + high, b), C(0, 1, 0), c, 1.1); m.Corner(C(x + half, y + high, wall + top), C(0, 1, 0), c, 1.1); m.Corner(C(x - half, y + high, wall + top), C(0, 1, 0), c, 1.1); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3);
        }
        // one tooth of a battlement and the stone on top of it; o: the middle of its foot. A low one is of one block: what stands up no more than Snowcaps.SEAM * 1.6 is buried in the snow round it
        static void Merlon(Sculpt m, double[] o, double hx, double hz, double high, int seed)
        {
            int courses = high > .16 ? 2 : 1; double h = high / courses / 2; for (int k = 0; k < courses; k++) Tooth(m, C(o[0], o[1] + (2 * k + 1) * h, o[2]), hx - .0025 * k, h - .0010, hz - .0025 * k, Fortstone(k + 1, seed)); Coping(m, C(o[0], o[1] + high, o[2]), hx + .0140, hz + .0140, .0200, .0330, Fortstone(3, seed + 7));
        }
        // a window in a thick wall; at: its middle on the wall, n: the way out; the glass lies .027 before the wall (its light in the evening, Fittings.Slits, stands .003 to .005 before the glass)
        const double GLASS = .0270;
        static void Casement(Sculpt m, double[] at, double[] n, double w, double h, bool shutters, int seed) => Posed(m, at, C(0, 1, 0), n, q =>
        {
            Inlay(q, C(0, 0, 1), C(.070, .210, .270), 1, C(-w, -h, GLASS), C(w, -h, GLASS), C(w, h, GLASS), C(-w, h, GLASS)); const double LEAD = GLASS + .0095; double r = Math.Min(.0042, w * .07); q.Stick(new[] { C(0, -h, LEAD), C(0, h, LEAD) }, Even(2, r), WROUGHT, t => 1.2, 4); int rows = (int)Math.Round(h * 2 / .062); for (int k = 1; k < rows; k++) { double y = -h + 2 * h * k / rows; q.Stick(new[] { C(-w, y, LEAD), C(w, y, LEAD) }, Even(2, r), WROUGHT, t => 1.2, 4); }
            double broad = Math.Min(.0180, w * .26); Beam(q, C(0, -h - .0140, .0180), C(w + broad * 2 + .0120, .0140, .0320), Fortstone(0, seed), seed + 1, 1, .2); const int COURSES = 4; for (int k = 0; k < COURSES; k++) foreach (int s in new[] { -1, 1 }) { double b = broad * (k % 2 == 0 ? 1.20 : .84); Tooth(q, C(s * (w - .0010 + b), -h + h * 2 * (k + .5) / COURSES, .0170), b, h / COURSES - .0015, .0260, Fortstone(k * 2 + s, seed + 2)); }
            Tooth(q, C(0, h + .0100, .0140), w + .0040, .0110, .0250, Fortstone(5, seed)); double far = w * 1.45; for (int k = 0; k < 5; k++) { double a = (k - 2) * .345, d = far + broad * 1.7; Posed(q, C(Math.Sin(a) * d, h - far * .92 + Math.Cos(a) * d, .0190), C(Math.Sin(a), Math.Cos(a), 0), C(0, 0, 1), e => Tooth(e, C(0, k == 2 ? .0060 : 0, 0), d * .160, broad * (k == 2 ? 1.45 : 1.10), k == 2 ? .0290 : .0250, Fortstone(k, seed + 3))); }
            if (!shutters) return; foreach (int s in new[] { -1, 1 }) { double x = s * (w + .0700); foreach (int e in new[] { -1, 1 }) Tooth(q, C(x + e * .0142, 0, .0130), .0136, h - .0040, .0080, Lit(CURTAINTEAL, (e * s < 0 ? 1.15 : 1.35))); foreach (int e in new[] { -1, 1 }) Tooth(q, C(x, e * h * .62, .0230), .0250, .0110, .0045, Lit(CURTAINTEAL, .80)); }
        });
        // a cross for the archers, cut in a wall (z = wall, looking to +z)
        static void Arrowslit(Sculpt m, double x, double y, double wall, int seed)
        {
            double z = wall + .0030; var dark = C(.022, .020, .020); void Hole(double hx, double hy, double at) => Inlay(m, C(0, 0, 1), dark, 1, C(x - hx, y - hy, at), C(x + hx, y - hy, at), C(x + hx, y + hy, at), C(x - hx, y + hy, at)); Hole(.0130, .0900, z); Hole(.0370, .0130, z + .0006);
            foreach (int s in new[] { -1, 1 }) { foreach (int e in new[] { -1, 1 }) Tooth(m, C(x + s * .0360, y + e * .0520, wall + .0050), .0230, .0385, .0100, Fortstone(s + e * 3, seed)); Tooth(m, C(x, y + s * .1060, wall + .0060), .0440, .0150, .0120, Fortstone(s, seed + 1)); }
        }
        // the front of an arch: wedges on a half circle of this radius
        static void Stonearch(Sculpt m, double x, double y, double wall, double r, double broad, int count, int seed)
        {
            for (int k = 0; k < count; k++) { double a = Math.PI * (k + .5) / count; bool key = k == count / 2; Posed(m, C(x + Math.Cos(a) * (r + broad), y + Math.Sin(a) * (r + broad), wall + .0090), C(Math.Cos(a), Math.Sin(a), 0), C(0, 0, 1), e => Beam(e, C(0, key ? .0070 : 0, 0), C(Math.PI * (r + broad) / count / 2 - .0012, broad + (key ? .0100 : 0), key ? .0220 : .0160), Lit(ASHLAR, key ? 1.12 : .86 + .26 * Sculpt.Dice(k, seed)), seed + 1 + k, 1, .3)); }
        }

        // what comes in the place of this part of the fort; false: it stays
        internal static bool Stronghold(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces == 110) { Roundtower(m, q.Mid(0), q.Mid(2)); return false; }
            double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); if (Math.Abs(x - .85) < .16 && Math.Abs(z - .6) < .02 && y > .1 && y < .72) { if (q.Faces == 40) Windlass(m, x, z); return true; }
            if (q.Faces != 12) return false; double hx = q.Half(0), hy = q.Half(1), hz = q.Half(2); bool At(double ax, double ay, double az, double e = .03) => Math.Abs(x - ax) < e && Math.Abs(y - ay) < e && Math.Abs(z - az) < e;
            // the walls between the towers, with their battlements; what the page had for these goes
            if (Math.Abs(hy - .36) < .01 && Math.Min(hx, hz) < .13) { bool wide = hx > hz; int way = Math.Sign(wide ? z : x); Posed(m, C(x, 0, z), C(0, 1, 0), wide ? C(0, 0, way) : C(way, 0, 0), e => Curtainwall(e, Math.Max(hx, hz), wide && way > 0 ? x : 0, wide ? way : way * 3)); return false; }
            if (hy < .085 && (y > .84 && y < .90 && Math.Max(Math.Abs(x), Math.Abs(z)) > 1.6 || y > 1.15 && y < 1.19 && Math.Abs(z - 1.68) < .02 || y > 2.2 && y < 2.24)) return true;
            // the gatehouse
            if (hx < .6 && hy > .5 && At(0, .59, 1.68)) { foreach (int s in new[] { -1, 1 }) foreach (double u in new[] { -.4100, -.1370, .1370, .4100 }) Merlon(m, C(u, 1.0990, 1.680 + s * .1600), .0830, .0500, .1350, 7801 + (int)(u * 20) + s * 40); foreach (int s in new[] { -1, 1 }) { Tooth(m, C(0, 1.1200, 1.680 + s * .1640), .4600, .0220, .0380, Fortstone(s, 7811)); Sconce(m, C(s * .3150, .7600, GATE_FACE), .0520, 1.15); } return false; }
            // the great tower
            if (hy > .9 && At(KEEPX, 1.08, KEEPZ)) { Greatkeep(m); return false; }
            if (At(KEEPX, 2.10, KEEPZ)) { Keepcrown(m); return true; }
            if (At(KEEPX, .31, .31)) { Keepdoor(m); return false; }
            if (hy > .11 && hy < .13 && Math.Max(hx, hz) < .08) { bool front = hx > hz; int way = Math.Sign(front ? z - KEEPZ : x - KEEPX); Casement(m, front ? C(x, y, z + way * (hz + .0020 - GLASS)) : C(x + way * (hx + .0020 - GLASS), y, z), front ? C(0, 0, way) : C(way, 0, 0), .0700, .1200, true, 7821 + (int)(y * 20) + way); return true; }
            if (hx < .03 && hy > .08 && hy < .10 && Math.Abs(z) > 2) { int way = Math.Sign(z); Casement(m, C(x, y, z + way * (hz + .0020 - GLASS)), C(0, 0, way), .0350, .0800, false, 7841 + way + 3 * Math.Sign(x)); return true; }
            // the stable
            if (At(.90, .29, -.85)) { Stablewalls(m); return false; }
            if (At(.90, .615, -.85)) { var r = new Roofing { AlongX = true, U0 = .590, U1 = 1.210, Mid = -.850, Wide = .250, Over = .072, End = .050, Eave = .488, Top = .768, Rgb = 0x8A6A48, Bend = .16 }; Roofed(m, r, Laid.Shake, 5, .090, HONEYWOOD, 7861); foreach (int s in new[] { -1, 1 }) Gablewall(m, r, s, .500, HONEYWOOD, DARKWOOD, 7865 + s); return true; }
            return false;
        }

        // before the outer face of a wall, and its battlement; half: half its length, mid: where its middle is along the front beside the gatehouse (0: a whole wall)
        static void Curtainwall(Sculpt m, double half, double mid, int seed)
        {
            const double FACE = .1200, TOP = .800; int own = 7871 + seed * 11 + (int)(mid * 7); bool whole = mid == 0; Beam(m, C(0, .7440, FACE), C(half, .0140, .0150), Fortstone(0, own), own, 1, .10);
            var at = whole ? new[] { -1.08, -.72, -.36, 0, .36, .72, 1.08 } : new[] { Math.Sign(mid) * .74 - mid, Math.Sign(mid) * 1.10 - mid }; foreach (double u in at) { Merlon(m, C(u, TOP - .001, .0700), .0880, .0500, .1450, own + (int)(u * 30)); }
            int n = whole ? 14 : 4; for (int k = 0; k < n; k++) { double w = (whole ? 2.60 : 2 * half) / n; Tooth(m, C((k - (n - 1) / 2.0) * w, TOP + .0180, .0750), w / 2 - .0012, .0200, .0400, Fortstone(k, own + 1)); }
            foreach (double u in whole ? new[] { -.80, 0, .80 } : new[] { Math.Sign(mid) * .92 - mid }) Arrowslit(m, u, .460, FACE, own + 3 + (int)(u * 10)); if (!whole) return;
            foreach (double u in new[] { -.40, .40 }) { Tooth(m, C(u, .1700, FACE + .0400), .0620, .0885, .0560, Fortstone(u, own + 5)); Tooth(m, C(u, .3420, FACE + .0340), .0560, .0800, .0500, Fortstone(u, own + 7)); Ramp(m, u, .4230, FACE, .0560, .2000, .0840, .0060, Fortstone(u, own + 9)); }
        }
        // the round towers: corbels under the ring that carries the roof, a course of stones half way up
        static void Roundtower(Sculpt m, double x, double z)
        {
            const int N = 14; int own = 7901 + Math.Sign(x) * 3 + Math.Sign(z) * 7; for (int k = 0; k < N; k++) { double a = 2 * Math.PI * k / N; var d = C(Math.Sin(a), 0, Math.Cos(a)); Posed(m, C(x + d[0] * .3900, 1.2960, z + d[2] * .3900), C(0, 1, 0), d, e => { Tooth(e, C(0, .0130, .0040), .0360, .0210, .0400, Fortstone(k, own)); Tooth(e, C(0, -.0270, -.0100), .0310, .0190, .0320, Fortstone(k, own + 1)); }); }
            Posed(m, C(x, 0, z), C(0, 1, 0), null, e => Turn(e, new[,] { { .3500, .7560 }, { .4000, .7560 }, { .4000, .7560 }, { .4030, .7620 }, { .4030, .7800 }, { .4030, .7800 }, { .3600, .7920 } }, 28, (k, w) => Fortstone(Math.Round(w * 28 / (2 * Math.PI) / 2), own + 2)));
        }
        static void Greatkeep(Sculpt m)
        {
            const double LOW = .230, HIGH = 1.930; const int N = 12; double h = (HIGH - LOW) / N; for (int k = 0; k < N; k++) foreach (int sx in new[] { -1, 1 }) foreach (int sz in new[] { -1, 1 }) { double ax = k % 2 == 0 ? .0820 : .0540, az = k % 2 == 0 ? .0540 : .0820; Tooth(m, C(KEEPX + sx * (KEEPHALF + .0120 - ax), LOW + h * (k + .5), KEEPZ + sz * (KEEPHALF + .0120 - az)), ax, h / 2 - .0022, az, Fortstone(k * 4 + sx + 2 * sz, 7921)); }
            for (int side = 0; side < 4; side++)
            {
                double a = side * Math.PI / 2; Posed(m, C(KEEPX, 0, KEEPZ), C(0, 1, 0), C(Math.Sin(a), 0, Math.Cos(a)), e =>
                {
                    const int S = 7; double w = 2 * (KEEPHALF + .030) / S; for (int k = 0; k < S; k++) if (side != 0 || k < 2 || k > 4) Ramp(e, (k - (S - 1) / 2.0) * w, .0780, KEEPHALF, w / 2 - .0012, .1500, .0560, .0140, Fortstone(k + side * 9, 7931));
                    Beam(e, C(0, 1.0960, KEEPHALF), C(KEEPHALF + .0060, .0150, .0190), Fortstone(side, 7941), 7942 + side, 1, .12);
                });
            }
        }
        // the crown: corbels, a course that stands out, a floor, a low wall and capped battlements
        static void Keepcrown(Sculpt m)
        {
            const double OUT = .7000, FLOOR = 2.140; for (int side = 0; side < 4; side++)
            {
                double a = side * Math.PI / 2; int own = 7951 + side * 20; Posed(m, C(KEEPX, 0, KEEPZ), C(0, 1, 0), C(Math.Sin(a), 0, Math.Cos(a)), e =>
                {
                    for (int k = 0; k < 7; k++) { double u = (k - 3) * .1880; Tooth(e, C(u, 1.9680, KEEPHALF + .0120), .0320, .0240, .0360, Fortstone(k, own)); Tooth(e, C(u, 2.0150, KEEPHALF + .0340), .0360, .0240, .0560, Fortstone(k, own + 1)); }
                    const int S = 7; double from = -OUT, to = OUT - .1240, w = (to - from) / S; for (int k = 0; k < S; k++) Tooth(e, C(from + w * (k + .5), 2.0900, OUT - .0620), w / 2 - .0015, .0510, .0620, Fortstone(k, own + 2));
                    for (int k = 0; k < S; k++) { double b = 2 * (OUT - .070) / S; Tooth(e, C((k - 3) * b, FLOOR + .0360, OUT - .0560), b / 2 - .0012, .0420, .0400, Fortstone(k, own + 11)); } foreach (double u in new[] { -.2150, .2150 }) Merlon(e, C(u, FLOOR, OUT - .0560), .0860, .0480, .2100, own + 13 + (u > 0 ? 1 : 0)); Merlon(e, C(OUT - .0750, FLOOR, OUT - .0750), .0880, .0880, .2200, own + 16);
                });
            }
            double q = OUT - .1000; int f = m.Corner(C(KEEPX - q, FLOOR - .002, KEEPZ - q), C(0, 1, 0), ASHLAR, .80); m.Corner(C(KEEPX + q, FLOOR - .002, KEEPZ - q), C(0, 1, 0), ASHLAR, .80); m.Corner(C(KEEPX + q, FLOOR - .002, KEEPZ + q), C(0, 1, 0), ASHLAR, .80); m.Corner(C(KEEPX - q, FLOOR - .002, KEEPZ + q), C(0, 1, 0), ASHLAR, .80); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3);
        }
        // an iron arm in a wall that looks to +z, and the lantern on it
        static void Sconce(Sculpt m, double[] wall, double reach, double size)
        {
            Beam(m, C(wall[0], wall[1] - .0100, wall[2] + .0040), C(.0110, .0340, .0040), WROUGHT, 7981, 1, .3); m.Stick(new[] { C(wall[0], wall[1], wall[2]), C(wall[0], wall[1] + .0060, wall[2] + reach * .6), C(wall[0], wall[1], wall[2] + reach), C(wall[0], wall[1] - .0100, wall[2] + reach) }, Even(4, .0048), WROUGHT, t => 1.3, 6); m.Stick(new[] { C(wall[0], wall[1] - .0360, wall[2]), C(wall[0], wall[1] + .0020, wall[2] + reach * .7) }, Even(2, .0036), WROUGHT, t => 1.2, 5); Ornaments.Put(m, WatchLamp, C(wall[0], wall[1] - .0060, wall[2] + reach), size, .4);
        }
        static void Keepdoor(Sculpt m)
        {
            const double WALL = KEEPZ + KEEPHALF, HALF = .1900, SPRING = .5600; for (int k = 0; k < 4; k++) foreach (int s in new[] { -1, 1 }) { double b = k % 2 == 0 ? .0380 : .0270; Tooth(m, C(KEEPX + s * (HALF + b - .004), .0800 + .1200 * (k + .5), WALL + .0120), b, .0588, .0210, Fortstone(k * 2 + s, 7991)); }
            var tymp = new double[15][]; for (int k = 0; k < 15; k++) { double a = Math.PI * k / 14; tymp[k] = C(KEEPX - Math.Cos(a) * HALF, SPRING - .004 + Math.Sin(a) * HALF, WALL + .0040); } Inlay(m, C(0, 0, 1), ASHLAR, .66, tymp); Stonearch(m, KEEPX, SPRING, WALL, HALF - .002, .0290, 9, 8011); Shield(m, C(KEEPX, SPRING + .0880, WALL + .0060), .0640, .0800);
            Beam(m, C(KEEPX, .0850, WALL + .0900), C(.2300, .0140, .0760), Fortstone(3, 8021), 8022, 1, .2); foreach (int s in new[] { -1, 1 }) Sconce(m, C(KEEPX + s * .3350, .6900, WALL), .0600, 1.2);
        }
        // the page's walls of boards stay; posts, a plate and a sill, a door in two halves, a window and the ladder to the walk on the wall
        static void Stablewalls(Sculpt m)
        {
            const double X0 = .590, X1 = 1.210, Z0 = -1.100, Z1 = -.600; Framed(m, X0, X1, Z0, Z1, .080, .500, .0180, DARKWOOD, 8031); const double AT = .790, HALF = .1000; double z = Z1 + .0060;
            foreach (int half in new[] { 0, 1 }) { double y0 = half == 0 ? .0860 : .2580, y1 = half == 0 ? .2500 : .4080; for (int k = 0; k < 4; k++) Tooth(m, C(AT + (k - 1.5) * HALF / 2, (y0 + y1) / 2, z + .0040), HALF / 4 - .0012, (y1 - y0) / 2, .0080, Lit(CURTAINTEAL, 1.05 + .30 * Sculpt.Dice(k + half * 5, 8041))); foreach (int s in new[] { -1, 1 }) Slat(m, C(AT - HALF, (y0 + y1) / 2 - s * (y1 - y0) * .42, z + .0140), C(AT + HALF, (y0 + y1) / 2 + s * (y1 - y0) * .42, z + .0140), C(0, 0, 1), .0090, .0040, HONEYWOOD, 8043 + half * 2 + s); foreach (double y in new[] { y0 + .012, y1 - .012 }) Slat(m, C(AT - HALF, y, z + .0150), C(AT + HALF, y, z + .0150), C(0, 0, 1), .0100, .0046, HONEYWOOD, 8049 + half); }
            foreach (int s in new[] { -1, 1 }) Slat(m, C(AT + s * (HALF + .0140), .0800, z + .0080), C(AT + s * (HALF + .0140), .4200, z + .0080), C(0, 0, 1), .0130, .0120, DARKWOOD, 8055 + s); Slat(m, C(AT - HALF - .030, .4260, z + .0080), C(AT + HALF + .030, .4260, z + .0080), C(0, 0, 1), .0130, .0130, DARKWOOD, 8057);
            const double WX = 1.060, WY = .330, W = .0620, H = .0560; Inlay(m, C(0, 0, 1), C(.070, .210, .270), 1, C(WX - W, WY - H, z), C(WX + W, WY - H, z), C(WX + W, WY + H, z), C(WX - W, WY + H, z)); foreach (int s in new[] { -1, 1 }) { Slat(m, C(WX - W - .020, WY + s * (H + .009), z + .0060), C(WX + W + .020, WY + s * (H + .009), z + .0060), C(0, 0, 1), .0110, .0110, HONEYWOOD, 8061 + s); Slat(m, C(WX + s * (W + .009), WY - H, z + .0060), C(WX + s * (W + .009), WY + H, z + .0060), C(0, 0, 1), .0105, .0090, HONEYWOOD, 8064 + s); } m.Stick(new[] { C(WX, WY - H, z + .004), C(WX, WY + H, z + .004) }, Even(2, .0044), HONEYWOOD, t => 1, 4); m.Stick(new[] { C(WX - W, WY, z + .004), C(WX + W, WY, z + .004) }, Even(2, .0044), HONEYWOOD, t => 1, 4);
            // the ladder leans on the wall to the left of the gate's yard
            double[] On(double side, double t) => C(-1.250 - .3000 * t, .080 + .8200 * t, -.560 + side * .0900); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { On(s, 0), On(s * .92, .5), On(s * .86, 1) }, new[] { .0135, .0125, .0115 }, HONEYWOOD, t => .95, 7); for (int k = 0; k < 7; k++) { double t = .10 + .125 * k; m.Stick(new[] { On(-1.06, t), On(1.06, t) }, Even(2, .0090), PINEWOOD, e => 1, 6); }
        }
        // a well: two rings of stones, the water in it, a drum with its rope and crank, a bucket, a roof of shakes
        static void Windlass(Sculpt m, double x, double z)
        {
            const double YARD = .080, RIM = .2650; for (int row = 0; row < 2; row++) for (int k = 0; k < 10; k++) { double a = 2 * Math.PI * (k + row * .5) / 10, r = .1430; var d = C(Math.Sin(a), 0, Math.Cos(a)); Posed(m, C(x + d[0] * r, YARD + .0450 + row * .0880, z + d[2] * r), C(0, 1, 0), d, e => Beam(e, C(0, 0, 0), C(.0460, .0430, .0300), Fortstone(k + row * 13, 8071), 8072 + k + row * 11, 1, .34)); }
            Turn(m, new[,] { { .1300, .1500 }, { 0, .1500 } }, 16, (k, w) => C(.020, .105, .125)); for (int k = m.Count - 34; k < m.Count; k++) { m.Pos[k * 3] += x; m.Pos[k * 3 + 2] += z; }
            foreach (int s in new[] { -1, 1 }) { Slat(m, C(x + s * .1640, YARD, z), C(x + s * .1640, .6300, z), C(0, 0, 1), .0150, .0150, DARKWOOD, 8101 + s); foreach (int e in new[] { -1, 1 }) Slat(m, C(x + s * .1640, .5000, z + e * .010), C(x + s * .1640, .6000, z + e * .1200), C(s, 0, 0), .0090, .0090, DARKWOOD, 8104 + s * 2 + e); }
            const double AXLE = .4350; Ornaments.Bar(m, C(x - .1350, AXLE, z), C(x + .1350, AXLE, z), .0270, HONEYWOOD, 11); Ornaments.Bar(m, C(x - .1900, AXLE, z), C(x + .2150, AXLE, z), .0085, WROUGHT, 7); for (int k = 0; k < 5; k++) { var coil = new double[9][]; for (int i = 0; i < 9; i++) { double a = 2 * Math.PI * i / 8; coil[i] = C(x - .0260 + k * .0120, AXLE + Math.Sin(a) * .0310, z + Math.Cos(a) * .0310); } m.Stick(coil, Even(9, .0060), HEMPEN, t => .9 + .1 * (k % 2), 4); }
            m.Stick(new[] { C(x + .2150, AXLE, z), C(x + .2150, AXLE - .0560, z + .0340) }, Even(2, .0080), WROUGHT, t => 1.2, 6); Ornaments.Bar(m, C(x + .2100, AXLE - .0560, z + .0340), C(x + .2650, AXLE - .0560, z + .0340), .0105, HONEYWOOD, 8);
            m.Stick(new[] { C(x, AXLE - .010, z + .0310), C(x, RIM + .1050, z + .0310) }, Even(2, .0055), HEMPEN, t => 1, 5);
            Posed(m, C(x, 0, z + .0310), C(0, 1, 0), null, e => { Turn(e, new[,] { { 0, RIM - .0060 }, { .0360, RIM - .0060 }, { .0360, RIM - .0060 }, { .0460, RIM + .0620 }, { .0460, RIM + .0620 }, { .0400, RIM + .0620 }, { .0360, RIM + .0400 }, { 0, RIM + .0400 } }, 12, (k, w) => k > 5 ? C(.020, .105, .125) : Lit(HONEYWOOD, .86 + .28 * Sculpt.Dice(Math.Round(w * 1.9), 8111))); foreach (double h in new[] { .0120, .0470 }) { double r = .0366 + .0100 * (h / .0620); Turn(e, new[,] { { r, RIM + h - .0050 }, { r + .0022, RIM + h - .0050 }, { r + .0022, RIM + h + .0050 }, { r, RIM + h + .0050 } }, 12, (k, w) => Lit(WROUGHT, 1.3)); } var hoop = new double[9][]; for (int k = 0; k < 9; k++) { double a = Math.PI * k / 8; hoop[k] = C(Math.Cos(a) * .0455, RIM + .0600 + Math.Sin(a) * .0460, 0); } e.Stick(hoop, Even(9, .0032), WROUGHT, t => 1.4, 5); });
            var roof = new Roofing { AlongX = true, U0 = x - .1640, U1 = x + .1640, Mid = z, Wide = .1450, Over = .050, End = .050, Eave = .580, Top = .742, Rgb = 0x8A6A48, Bend = .12 }; Roofed(m, roof, Laid.Shake, 3, .080, HONEYWOOD, 8121); foreach (int s in new[] { -1, 1 }) Slat(m, C(x + s * .1640, .5920, z - .1500), C(x + s * .1640, .5920, z + .1500), C(s, 0, 0), .0130, .0110, DARKWOOD, 8125 + s);
        }
    }
}
