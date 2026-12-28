// Step U1048: the terem of the snowy land as it is restored: a log house with two towers. The page had smooth boxes, pyramids of four flat sides, a slope for stairs and red wedges over the windows. Its walls,
// windows, door, fence, birches and bench stay; here the walls are laid of round logs, the tents are shingled and flare at the eaves with carved lace under them, ogee gables stand over the windows and in
// the great roof, turned posts carry the porch, there are steps to climb, and a gilded cock turns to the wind. In the model's own space (y up, the door looks to +z).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        const int TEREMRED = 0xA8473A, TEREMGREEN = 0x4F8A62, TEREMLOG = 0xBB8448, TEREMFOOT = 0x8F5F36; static readonly double[] LACEWOOD = { .820, .700, .480 };

        // half logs on a wall: x: it runs along x, at: where its face is, way: to which side it looks; from u0 to u1 and y0 to y1; holes: where nothing may be, from, to, low, high
        static void Halflogs(Sculpt m, bool x, double at, int way, double u0, double u1, double y0, double y1, int rows, int rgb, int seed, params double[][] holes)
        {
            double high = (y1 - y0) / rows, r = high / 2; const int CUT = 4; for (int k = 0; k < rows; k++)
            {
                double y = y0 + high * (k + .5), own = .86 + .20 * Sculpt.Dice(k, seed); var cuts = new List<double[]>(); foreach (var h in holes) if (y + r * .8 > h[2] && y - r * .8 < h[3]) cuts.Add(h); cuts.Sort((p, q) => p[0].CompareTo(q[0])); double begin = u0; void Lay(double a, double b)
                {
                    if (b - a < .02) return; int o = m.Count; for (int i = 0; i <= CUT; i++) { double w = (i / (double)CUT - .5) * Math.PI * .94, c = Math.Cos(w), s = Math.Sin(w), out0 = at + way * (c * r * .62 - .006); var n = x ? Sculpt.Unit(C(0, s, way * c)) : Sculpt.Unit(C(way * c, s, 0)); foreach (double u in new[] { a, b }) m.Corner(x ? C(u, y + s * r, out0) : C(out0, y + s * r, u), n, Workshops.Tint(rgb, own * (.72 + .30 * c + .10 * s))); }
                    for (int i = 0; i < CUT; i++) { int f = o + i * 2; m.Face(f, f + 1, f + 3); m.Face(f, f + 3, f + 2); } Planks.Board(m, o, x ? C(1, 0, 0) : C(0, 0, 1), C(0, 1, 0), x ? C((a + b) / 2, y, at) : C(at, y, (a + b) / 2), k * 2.3 + seed);
                    foreach (double u in new[] { a, b }) if (u > u0 + .001 && u < u1 - .001) { int f = m.Count; var n = x ? C(u == a ? -1 : 1, 0, 0) : C(0, 0, u == a ? -1 : 1); for (int i = 0; i <= CUT; i++) { double w = (i / (double)CUT - .5) * Math.PI * .94, out0 = at + way * (Math.Cos(w) * r * .62 - .006); m.Corner(x ? C(u, y + Math.Sin(w) * r, out0) : C(out0, y + Math.Sin(w) * r, u), n, SAPWOOD, .8); } for (int i = 1; i < CUT; i++) m.Face(f, f + i, f + i + 1); }
                }
                foreach (var h in cuts) { Lay(begin, h[0]); begin = h[1]; } Lay(begin, u1);
            }
        }
        // the end of a log that stands out at the corner of a house, with its rings
        static void Stub(Sculpt m, double[] o, double[] d, double r, double l, int rgb, double own) => Posed(m, o, d, C(0, 1, 0), q => Turn(q, new[,] { { r, 0 }, { r, l }, { r * .94, l + .002 }, { r * .50, l + .002 }, { 0, l + .002 } }, 7, (k, w) => k < 2 ? Workshops.Tint(rgb, own) : k == 4 ? HEARTWOOD : SAPWOOD));

        // carved lace that hangs under an eave from a to b, n tongues
        static void Lace(Sculpt m, double[] a, double[] b, int n, double high, double[] c)
        {
            var d = Sculpt.Less(b, a); double l = Math.Sqrt(Rounding.Dot(d, d)); var side = Sculpt.Unit(C(-d[2], 0, d[0])); double[] P(double u, double y, double z) => C(a[0] + d[0] * u + side[0] * z, a[1] - y, a[2] + d[2] * u + side[2] * z);
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < n; k++) { double u = (k + .5) / n, h = .5 / n; var g = C(side[0] * s, 0, side[2] * s); double z = s * .0045, light = s > 0 ? 1 : .92; int f = m.Corner(P(u - h, 0, z), g, c, light * .84); m.Corner(P(u + h, 0, z), g, c, light * .84); m.Corner(P(u + h * .92, high * .42, z), g, c, light); m.Corner(P(u + h * .34, high * .66, z), g, c, light); m.Corner(P(u, high, z), g, c, light * 1.05); m.Corner(P(u - h * .34, high * .66, z), g, c, light); m.Corner(P(u - h * .92, high * .42, z), g, c, light); for (int i = 1; i < 6; i++) m.Face(f, f + i, f + i + 1); }
        }

        // an ogee gable, as on old northern houses: a board with a rim and a sun in it; back: how far its little roof runs back (0: none)
        static readonly double[,] OGEE = { { 1, 0 }, { 1.02, .16 }, { .96, .34 }, { .80, .50 }, { .55, .62 }, { .30, .72 }, { .12, .85 }, { 0, 1.02 } };
        static void Kokoshnik(Sculpt m, double[] o, int way, double half, double high, double[] board, double back, int rgb, int rays)
        {
            var at = new List<double[]>(); for (int k = 0; k < 15; k++) { int i = k < 8 ? k : 14 - k, s = k < 8 ? 1 : -1; at.Add(C(o[0] + s * way * half * OGEE[i, 0], o[1] + high * OGEE[i, 1], o[2])); } var n = C(0, 0, way); int mid = m.Corner(C(o[0], o[1] + high * .34, o[2]), n, board), f = m.Count; foreach (var p in at) m.Corner(p, n, board, .92); for (int k = 0; k + 1 < at.Count; k++) m.Face(mid, f + k, f + k + 1); m.Face(mid, f + 14, f);
            var rim = new List<double[]>(); foreach (var p in at) rim.Add(C(p[0], p[1], p[2] + way * .004)); double thick = Math.Min(.0130, high * .085); m.Stick(rim, Even(rim.Count, thick), LACEWOOD, t => 1, 5); Beam(m, C(o[0], o[1], o[2] + way * .006), C(half * 1.06, thick * .95, thick * 1.1), LACEWOOD, 7601, 1, .3);
            double r = Math.Min(half, high) * .20, y = o[1] + high * .30; Posed(m, C(o[0], y, o[2]), n, C(0, 1, 0), q => Turn(q, new[,] { { r, 0 }, { r * .94, r * .30 }, { r * .5, r * .48 }, { 0, r * .52 } }, 12, (k, w) => LEAFGOLD)); for (int k = 0; k < rays; k++) { double w = 2 * Math.PI * k / rays, l = r * (k % 2 == 0 ? 2.25 : 1.75); if (y - Math.Cos(w) * l < o[1] + thick) continue; m.Stick(new[] { C(o[0] + Math.Sin(w) * r * 1.12, y - Math.Cos(w) * r * 1.12, o[2] + way * .003), C(o[0] + Math.Sin(w) * l, y - Math.Cos(w) * l, o[2] + way * .002) }, new[] { r * .20, r * .05 }, LEAFGOLD, t => 1, 4); }
            if (back <= 0) return; for (int k = 0; k + 1 < at.Count; k++) { double[] p = at[k], z = at[k + 1]; var g = Sculpt.Unit(C((z[1] - p[1]) * way, -(z[0] - p[0]) * way, 0)); if (g[1] < 0 && k != 0 && k != 13) g = C(-g[0], -g[1], 0); for (int j = 0; j < 4; j++) { double z0 = back * j / 4, z1 = back * (j + 1) / 4 + .006, up0 = .0060, up1 = .0010; double[] Q(double[] v, double b, double up) => C(v[0] + g[0] * up, v[1] + g[1] * up, v[2] - way * b); int c = m.Count; double own = .84 + .22 * Sculpt.Dice(k * 5 + j, 7603); m.Corner(Q(p, z0, up0), g, Workshops.Tint(rgb, own)); m.Corner(Q(z, z0, up0), g, Workshops.Tint(rgb, own)); m.Corner(Q(z, z1, up1), g, Workshops.Tint(rgb, own * .84)); m.Corner(Q(p, z1, up1), g, Workshops.Tint(rgb, own * .84)); m.Face(c, c + 1, c + 2); m.Face(c, c + 2, c + 3); } }
        }

        // the gilded cock on the ridge: it looks along x
        static void Gildedcock(Sculpt m)
        {
            m.Stick(new[] { C(0, -.1500, 0), C(0, -.0200, 0) }, new[] { .0110, .0070 }, LEAFGOLD, t => .9, 7); Orb(m, C(0, -.1000, 0), .0260, .0240, .0260, y => LEAFGOLD, 10, 7); m.Stick(new[] { C(-.0750, .0560, 0), C(-.0450, .0360, 0), C(0, .0260, 0), C(.0400, .0480, 0), C(.0600, .0900, 0), C(.0660, .1230, 0) }, new[] { .0150, .0330, .0390, .0330, .0190, .0165 }, LEAFGOLD, t => 1, 9); Orb(m, C(.0690, .1320, 0), .0205, .0195, .0170, y => LEAFGOLD, 9, 7);
            m.Stick(new[] { C(.0840, .1310, 0), C(.1060, .1240, 0) }, new[] { .0075, .0010 }, C(.80, .32, .06), t => 1, 5); for (int k = 0; k < 3; k++) Orb(m, C(.0540 + .0130 * k, .1550 + (k == 1 ? .005 : 0), 0), .0085, .0125, .0045, y => RINGRED, 7, 5); Orb(m, C(.0830, .1130, 0), .0060, .0110, .0040, y => RINGRED, 6, 5);
            for (int k = 0; k < 5; k++) { double a = .45 + .34 * k, l = .125 - .012 * Math.Abs(k - 1.5); m.Stick(new[] { C(-.0600, .0540, 0), C(-.0600 - Math.Cos(a) * l * .62, .0540 + Math.Sin(a) * l * .92, 0), C(-.0600 - Math.Cos(a) * l * 1.10, .0540 + Math.Sin(a) * l, 0), C(-.0600 - Math.Cos(a) * l * 1.32, .0540 + Math.Sin(a) * l * .74, 0) }, new[] { .0100, .0125, .0100, .0025 }, Lit(LEAFGOLD, .88 + .06 * k), t => 1, 5); }
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0240, .0460, s * .0300), C(-.0120, .0460, s * .0390), C(-.0560, .0640, s * .0280) }, new[] { .0120, .0210, .0030 }, Lit(LEAFGOLD, .84), t => 1, 6);
        }
        // a post turned thick and thin, y0 to y1
        static void Turned(Sculpt m, double x, double z, double y0, double y1, double r, double[] c, int around = 9) { double h = y1 - y0; Ornaments.Put(m, q => Turn(q, new[,] { { r * 1.15, 0 }, { r * 1.15, h * .07 }, { r * .62, h * .10 }, { r * .70, h * .16 }, { r * 1.22, h * .30 }, { r * .72, h * .44 }, { r * .58, h * .50 }, { r * .72, h * .56 }, { r * 1.16, h * .70 }, { r * .70, h * .84 }, { r * .62, h * .90 }, { r * 1.15, h * .93 }, { r * 1.15, h } }, around, (k, w) => Lit(c, k % 5 == 1 ? .82 : 1)), C(x, y0, z), 1); }

        internal static bool Teremhouse(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); bool At(double ax, double ay, double az, double e = .03) => Math.Abs(x - ax) < e && Math.Abs(y - ay) < e && Math.Abs(z - az) < e; double[] Pane(double u) => new[] { u - .132, u + .132, .690, 1.100 };
            // walls of logs: the house on its high foot, the towers. The boxes under them stay
            if (q.Faces == 12 && At(0, .80, -.70)) { Halflogs(m, true, .010, 1, -1.020, 1.020, .562, 1.092, 5, TEREMLOG, 7611, Pane(.25), Pane(.67), Pane(-.85), new[] { -.660, -.240, .5, 1.092 }); Halflogs(m, true, -1.410, -1, -1.020, 1.020, .562, 1.092, 5, TEREMLOG, 7612, Pane(-.55), Pane(0), Pane(.55)); foreach (int s in new[] { -1, 1 }) Halflogs(m, false, s * 1.020, s, -1.410, .010, .562, 1.092, 5, TEREMLOG, 7613 + s); foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) for (int k = 0; k < 5; k++) { double ly = .562 + .106 * (k + .5), cz = e > 0 ? -.022 : -1.378; Stub(m, C(s * 1.010, ly, cz), C(s, 0, 0), .0500, .0700, TEREMLOG, .90 + .16 * Sculpt.Dice(k, 7615 + s + e)); Stub(m, C(s * .988, ly + (k < 4 ? .053 : 0), cz + e * .024), C(0, 0, e), .0460, .0720, TEREMLOG, .88 + .16 * Sculpt.Dice(k, 7625 + s + e)); } return false; }
            if (q.Faces == 12 && At(0, .25, -.70)) { Halflogs(m, true, -.050, 1, -.950, .950, .045, .497, 4, TEREMFOOT, 7631); Halflogs(m, true, -1.350, -1, -.950, .950, .045, .497, 4, TEREMFOOT, 7632); foreach (int s in new[] { -1, 1 }) Halflogs(m, false, s * .950, s, -1.350, -.050, .045, .497, 4, TEREMFOOT, 7633 + s); return false; }
            if (q.Faces == 12 && q.Half(1) > .7 && Math.Abs(q.Half(0) - .33) < .01)
            {
                double top = q.Hi[1] - .012, high = x < 0 ? 1.200 : 1.320; int rows = x < 0 ? 10 : 12, seed = x < 0 ? 7641 : 7651; var hole = new[] { x - .132, x + .132, high - .170, high + .240 }; Halflogs(m, true, z + .330, 1, x - .330, x + .330, .502, top, rows, TEREMLOG, seed, hole); Halflogs(m, true, z - .330, -1, x - .330, x + .330, .502, top, rows, TEREMLOG, seed + 1, hole); foreach (int s in new[] { -1, 1 }) Halflogs(m, false, x + s * .330, s, z - .330, z + .330, .502, top, rows, TEREMLOG, seed + 3 + s);
                foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) Beam(m, C(x + s * .3260, (.502 + top) / 2, z + e * .3260), C(.0340, (top - .502) / 2, .0340), LACEWOOD, seed + 6, 1, .12); return false;
            }
            if (q.Faces == 12 && q.Half(1) < .26 && q.Half(1) > .24 && Math.Abs(q.Half(0) - .34) < .01) { for (int s = -1; s <= 1; s += 2) { Halflogs(m, true, z + s * .340, s, x - .340, x + .340, .045, .497, 4, TEREMFOOT, 7661 + s); Halflogs(m, false, x + s * .340, s, z - .340, z + .340, .045, .497, 4, TEREMFOOT, 7665 + s); } return false; }
            if (q.Faces == 24 && q.Half(0) > 1 && q.Half(1) < .02) return true;                                                     // the page's lines on the walls

            // the tents: a great red one, drawn wide, with an ogee gable in it, and a green one on each tower
            if (q.Faces == 12 && At(0, 1.62, -.70, .04))
            {
                const double WIDE = 1.047 / .742; int from = m.Count; Tented(m, C(0, 0, 0), 4, 0, .742, 1.095, 2.145, .30, 9, .092, TEREMRED, LACEWOOD, 7671, Laid.Point); for (int k = from; k < m.Count; k++) { m.Pos[k * 3] *= WIDE; m.Pos[k * 3 + 2] -= .700; double nx = m.Nor[k * 3] / WIDE, l = Math.Sqrt(nx * nx + m.Nor[k * 3 + 1] * m.Nor[k * 3 + 1] + m.Nor[k * 3 + 2] * m.Nor[k * 3 + 2]); m.Nor[k * 3] = nx / l; m.Nor[k * 3 + 1] /= l; m.Nor[k * 3 + 2] /= l; }
                foreach (int s in new[] { -1, 1 }) { Lace(m, C(-1.045, 1.088, -.700 + s * .738), C(1.045, 1.088, -.700 + s * .738), 22, .060, LACEWOOD); Lace(m, C(s * 1.043, 1.088, -1.440), C(s * 1.043, 1.088, .040), 16, .060, LACEWOOD); } Kokoshnik(m, C(.080, 1.190, -.030), 1, .230, .390, CURTAINTEAL, .330, TEREMRED, 12); return true;
            }
            if (q.Faces == 12 && q.Half(1) > .4 && Math.Abs(q.Half(0) - .368) < .01) { Tented(m, C(x, 0, z), 4, 0, .372, q.Lo[1], q.Hi[1], .34, x < 0 ? 8 : 9, .098, TEREMGREEN, LACEWOOD, 7681 + (x < 0 ? 0 : 7), Laid.Point); foreach (int s in new[] { -1, 1 }) { Lace(m, C(x - .370, q.Lo[1] - .006, z + s * .366), C(x + .370, q.Lo[1] - .006, z + s * .366), 7, .056, LACEWOOD); Lace(m, C(x + s * .366, q.Lo[1] - .006, z - .370), C(x + s * .366, q.Lo[1] - .006, z + .370), 7, .056, LACEWOOD); } return true; }
            if (q.Faces == 24 && At(0, 2.25, -.70)) { Ornaments.Put(m, Gildedcock, C(0, 2.2900, -.7000), 1.25, .5); return true; } if (q.Faces == 80 && At(0, 2.38, -.70)) return true; if (q.Faces == 80 && At(-1.33, 2.58, -.95)) { m.Stick(new[] { C(x, 2.610, z), C(x, 2.730, z) }, new[] { .0130, .0015 }, LEAFGOLD, t => 1, 7); return false; }
            if (q.Faces == 12 && At(1.43, 3.06, -.45)) { Pennant(m, C(1.342, 3.075, -.450), .235, .135); return true; } if (q.Faces == 16 && At(1.33, 2.95, -.45)) { Orb(m, C(1.33, 3.170, -.450), .0230, .0230, .0230, v => LEAFGOLD, 10, 7); return false; }
            if (q.Faces == 9 && q.Half(0) < .15) { bool tower = Math.Abs(x) > 1; Kokoshnik(m, C(x, q.Lo[1] + .004, z + (z > -.7 ? .024 : -.024)), z > -.7 ? 1 : -1, .138, tower ? .165 : .092, CURTAINTEAL, 0, 0, tower ? 10 : 0); return true; }

            // the porch: steps, turned posts, two small roofs, a rail
            if (q.Faces == 12 && At(-.45, .28, .48, .04))
            {
                for (int k = 0; k < 6; k++) { double ty = .5500 - .0920 * k, tz = .0700 + .1560 * k; Beam(m, C(-.450, ty - .012, tz), C(.2150, .0130, .0860), PINEWOOD, 7701 + k, 2, .3); Beam(m, C(-.450, ty - .060, tz + .064), C(.2000, .0400, .0060), OAKEN, 7711 + k, 2, .2); } foreach (int s in new[] { -1, 1 }) { double sx = -.450 + s * .2080; Slat(m, C(sx, .500, .010), C(sx, .006, .920), C(s, 0, 0), .0420, .0130, OAKEN, 7721 + s); Turned(m, sx, .905, .006, .420, .0300, LACEWOOD); Orb(m, C(sx, .442, .905), .0300, .0280, .0300, v => LEAFGOLD, 9, 7); m.Stick(new[] { C(sx, .885, .130), C(sx, .640, .520), C(sx, .400, .900) }, Even(3, .0150), PINEWOOD, t => 1, 6); for (int k = 1; k < 5; k++) { double tz = .130 + .155 * k, foot = .5500 - .0920 * (tz - .070) / .1560; Turned(m, sx, tz, foot - .02, .885 - .620 * (tz - .130), .0150, LACEWOOD, 6); } } return true;
            }
            if (q.Faces == 12 && Math.Abs(q.Half(1) - .31) < .01 && q.Half(0) < .03) { Turned(m, x, z, q.Lo[1], q.Hi[1], .0400, LACEWOOD); return true; }
            if (q.Faces == 12 && At(-.45, 1.24, .22)) { var r = new Roofing { AlongX = false, U0 = -.020, U1 = .450, Mid = -.450, Wide = .200, Over = .036, End = .030, Eave = 1.128, Top = 1.366, Rgb = TEREMRED, Bend = .30 }; Roofed(m, r, Laid.Point, 4, .094, LACEWOOD, 7731); Kokoshnik(m, C(-.450, 1.140, .486), 1, .150, .200, CURTAINTEAL, 0, 0, 10); Lace(m, C(-.655, 1.128, .482), C(-.245, 1.128, .482), 6, .050, LACEWOOD); Ornaments.Put(m, WatchLamp, C(-.4500, 1.1050, .4000), 1.35, .3); return true; }
            if (q.Faces == 12 && At(.45, 1.12, .17))
            {
                double[] On(double u, double t, double h) => C(.450 + u, 1.092 + .078 * t + h * .98, .390 - .390 * t + h * .19); Tiles(m, On, -.520, .520, 4, 11, TEREMRED, Laid.Point, 7741); foreach (int s in new[] { 1, -1 }) { var g = C(0, .98 * s, .19 * s); double h = s > 0 ? -.001 : -.013; int f = m.Corner(On(-.520, 0, h), g, s > 0 ? Workshops.Tint(TEREMRED, .5) : PINEWOOD); m.Corner(On(.520, 0, h), g, s > 0 ? Workshops.Tint(TEREMRED, .5) : PINEWOOD); m.Corner(On(-.520, 1, h), g, s > 0 ? Workshops.Tint(TEREMRED, .5) : PINEWOOD); m.Corner(On(.520, 1, h), g, s > 0 ? Workshops.Tint(TEREMRED, .5) : PINEWOOD); m.Face(f, f + 1, f + 2); m.Face(f + 1, f + 3, f + 2); }
                Slat(m, C(-.070, 1.084, .384), C(.970, 1.084, .384), C(0, 0, 1), .0140, .0100, LACEWOOD, 7745); Lace(m, C(-.070, 1.076, .392), C(.970, 1.076, .392), 15, .050, LACEWOOD); foreach (int s in new[] { -1, 1 }) Slat(m, C(.450 + s * .520, 1.084, .388), C(.450 + s * .520, 1.160, .004), C(s, 0, 0), .0140, .0090, LACEWOOD, 7746 + s); return true;
            }
            if (q.Faces == 12 && Math.Abs(z - .34) < .01 && q.Half(0) < .012 && Math.Abs(y - .64) < .02) { Turned(m, x, z, .545, .748, .0170, LACEWOOD, 6); Turned(m, x + .1000, z, .545, .748, .0170, LACEWOOD, 6); return true; }
            if (q.Faces == 12 && At(.55, 1.6, -1.05)) { Chimney(m, x, z, .0760, 1.450, 1.830, 7751); return true; } if (q.Faces == 12 && At(.55, 1.885, -1.05)) return true;
            return false;
        }
        // a pennant with two tails that flies from a staff at o along x
        static void Pennant(Sculpt m, double[] o, double l, double high)
        {
            const int N = 8; foreach (int s in new[] { 1, -1 }) { int f = m.Count; for (int k = 0; k <= N; k++) for (int j = 0; j <= 4; j++) { double u = (double)k / N, v = j / 4.0 - .5, cut = 1 - .30 * u * u * (1 - 2 * Math.Abs(v)), px = l * u * cut, wave = .020 * Math.Sin(u * 7 + v) * Math.Sqrt(u); m.Corner(C(o[0] + px, o[1] + v * high * (1 - .25 * u) - .030 * u * u, o[2] + wave + s * .0015), Sculpt.Unit(C(-.5 * Math.Cos(u * 7) * s, 0, s)), Math.Abs(v) > .3 ? LEAFGOLD : CURTAINTEAL, (s > 0 ? 1 : .9) * (1 + .18 * Math.Sin(u * 7 + v))); } for (int k = 0; k < N; k++) for (int j = 0; j < 4; j++) { int a = f + k * 5 + j; m.Face(a, a + 1, a + 5); m.Face(a + 1, a + 6, a + 5); } }
        }
    }
}
