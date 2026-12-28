// Step U1050: the people's hall and the stable. The page had bare wedges for roofs, a slab over the hall's porch on two square sticks, a tower with dark boards for its bell and a stable under a roof that looked
// like paving. Their walls, windows, doors, benches, fences and yards stay. Here come roofs laid tile by tile, gables, a porch with turned posts, carved edges, railings and a lantern, an open belfry with a bell of
// gold, a chimney of bricks, a lamppost of cast iron and a hay door under its own little roof. In the model's own space (y up, the door looks to +z).
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const int HALLTILE = 0x507E5D, STABLETILE = 0x5C6270; const int HALLWALL = 0xF6EFDC;
        static double[] Hallwood(double shade) => C(.690 * shade, .540 * shade, .190 * shade); static double[] Barnred(double shade) => C(.380 * shade, .080 * shade, .040 * shade);

        // what comes in the place of this part of the people's hall; false: it stays
        internal static bool Commonhouse(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces != 12 && q.Faces != 48) return false; double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); int side = Math.Sign(x); bool At(double ax, double ay, double az, double e = .03) => Math.Abs(x - ax) < e && Math.Abs(y - ay) < e && Math.Abs(z - az) < e;
            if (At(0, 1.478, -1.05))
            {
                var r = new Roofing { AlongX = true, U0 = -1.500, U1 = 1.500, Mid = -1.050, Wide = .700, Over = .115, End = .120, Eave = 1.078, Top = 1.890, Rgb = HALLTILE, Bend = .16 }; Roofed(m, r, Laid.Beaver, 7, .165, LACEWOOD, 8201); foreach (int s in new[] { -1, 1 }) Gablewall(m, r, s, 1.090, Hallwood(1), LACEWOOD, 8205 + s);
                foreach (int s in new[] { -1, 1 }) { double e = -1.050 + s * .8250; if (s < 0) Lace(m, C(-1.600, 1.0680, e), C(1.600, 1.0680, e), 32, .060, LACEWOOD); else foreach (int w in new[] { -1, 1 }) Lace(m, C(w > 0 ? .640 : -1.600, 1.0680, e), C(w > 0 ? 1.600 : -.640, 1.0680, e), 10, .060, LACEWOOD); } return true;
            }
            // the gable over the porch, with a round window
            if (At(0, 1.502, -.465)) { var r = Hallgable(); Roofed(m, r, Laid.Beaver, 5, .135, LACEWOOD, 8221); return true; }
            if (At(0, 1.475, .035)) { Plastered(m, Hallgable(), 1, 1.238, HALLWALL, .0820, 8231); foreach (int s in new[] { -1, 1 }) Fernleaf(m, C(s * .1350, 1.2840, .0420), s, .300, LEAFGOLD); return true; }
            if (q.Faces == 48) return At(0, 1.42, .06); if (q.Faces != 12) return false;
            // the porch
            if (At(0, 1.09, .12))
            {
                double[] On(double u, double t, double h) => C(u, 1.0360 + .1240 * t + h * .97, .4400 - .4860 * t + h * .25); Tiles(m, On, -.6000, .6000, 4, 9, HALLTILE, Laid.Beaver, 8241); foreach (int s in new[] { 1, -1 }) { var g = C(0, .97 * s, .25 * s); double h = s > 0 ? -.001 : -.014; var c = s > 0 ? Workshops.Tint(HALLTILE, .5) : Lit(LACEWOOD, .7); int f = m.Corner(On(-.600, 0, h), g, c); m.Corner(On(.600, 0, h), g, c); m.Corner(On(-.600, 1, h), g, c); m.Corner(On(.600, 1, h), g, c); m.Face(f, f + 1, f + 2); m.Face(f + 1, f + 3, f + 2); }
                Slat(m, C(-.600, 1.0280, .4360), C(.600, 1.0280, .4360), C(0, 0, 1), .0160, .0100, LACEWOOD, 8243); Lace(m, C(-.600, 1.0180, .4440), C(.600, 1.0180, .4440), 15, .056, LACEWOOD); foreach (int s in new[] { -1, 1 }) Slat(m, C(s * .600, 1.0280, .4380), C(s * .600, 1.1520, -.0440), C(s, 0, 0), .0160, .0095, LACEWOOD, 8245 + s);
                Slat(m, C(-.600, 1.1660, -.0440), C(.600, 1.1660, -.0440), C(0, .3, 1), .0170, .0120, LACEWOOD, 8246); Beam(m, C(0, .9980, .3800), C(.4950, .0230, .0300), LACEWOOD, 8247, 2, .2); foreach (int s in new[] { -1, 1 }) Beam(m, C(s * .4500, .9980, .1700), C(.0260, .0230, .1850), LACEWOOD, 8249 + s, 2, .2); Ornaments.Put(m, WatchLamp, C(0, .9760, .3600), 1.3, .4); return true;
            }
            if (At(side * .45, .555, .38))
            {
                Beam(m, C(x, .5280, z), C(.0290, .4480, .0290), LACEWOOD, 8251 + side, 2, .30); foreach (var (h, w) in new[] { (.1080, .0440), (.1450, .0370), (.8080, .0370), (.9560, .0420) }) Beam(m, C(x, h, z), C(w, h < .12 ? .0280 : .0110, w), LACEWOOD, 8253 + side, 1, .3); foreach (var (dx, dz) in new[] { (-side * 1.0, .0), (.0, -1.0) }) m.Stick(new[] { C(x, .8200, z), C(x + dx * .0420, .9000, z + dz * .0420), C(x + dx * .1300, .9700, z + dz * .1300) }, new[] { .0120, .0125, .0100 }, LACEWOOD, t => 1, 6);
                foreach (double h in new[] { .1700, .3900 }) Slat(m, C(x, h, z - .030), C(x, h, -.0100), C(side, 0, 0), .0140, .0140, LACEWOOD, 8255 + side); for (int k = 0; k < 4; k++) Turned(m, x, .2880 - .0800 * k, .1820, .3780, .0125, LACEWOOD, 6); return true;
            }
            // the belfry over the ridge: boards below, four posts, a bell, a pointed roof (the ball on its top stays)
            if (At(0, 1.88, -1.05)) { Tooth(m, C(0, 1.8000, -1.050), .1520, .1370, .1520, Hallwood(1)); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Tooth(m, C(a * .1420, 1.8000, -1.050 + b * .1420), .0160, .1370, .0160, LACEWOOD); Beam(m, C(0, 1.9500, -1.050), C(.1750, .0140, .1750), LACEWOOD, 8261, 1, .3); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) { Beam(m, C(a * .1330, 2.0350, -1.050 + b * .1330), C(.0200, .0800, .0200), LACEWOOD, 8262 + a + 3 * b, 2, .3); } Belfrybell(m, C(0, 2.0850, -1.050)); return true; }
            if (At(0, 1.95, -1.05) && q.Half(1) < .1) return true;      // its dark boards
            if (At(0, 2.125, -1.05)) { Beam(m, C(0, 2.1240, -1.050), C(.1800, .0160, .1800), LACEWOOD, 8271, 1, .3); return true; }
            if (At(0, 2.395, -1.05)) { Tented(m, C(0, 0, -1.050), 4, 0, .2150, 2.1380, 2.6500, .34, 6, .066, HALLTILE, LACEWOOD, 8273); return true; }
            if (At(-1, 1.6, -1.35)) { Chimney(m, x, z, .0740, 1.440, 1.850, 8281); return true; } if (At(-1, 1.92, -1.35)) return true;
            // the lamppost: its glass stays
            if (At(-1.5, .4, 1.4)) { Lamppost(m, x, z, .8000); return true; } if (At(-1.5, .955, 1.4)) { Lamphood(m, x, z, .9420); return true; }
            return false;
        }
        static Roofing Hallgable() => new Roofing { AlongX = false, U0 = -.900, U1 = .0200, Mid = 0, Wide = .5000, Over = .070, End = .0550, Eave = 1.2340, Top = 1.7640, Rgb = HALLTILE, Bend = .10 };
        // a bell under its yoke; o: where it hangs
        static void Belfrybell(Sculpt m, double[] o)
        {
            Beam(m, C(o[0], o[1] + .0100, o[2]), C(.1400, .0110, .0140), OAKEN, 8291, 2, .2); Ornaments.Put(m, b => Turn(b, new[,] { { .0560, -.1120 }, { .0660, -.1160 }, { .0690, -.1090 }, { .0560, -.0880 }, { .0470, -.0560 }, { .0420, -.0300 }, { .0280, -.0130 }, { .0110, -.0080 }, { .0100, .0040 }, { 0, .0040 } }, 18, (k, w) => Lit(LEAFGOLD, k == 1 ? .70 : k == 4 ? .84 : 1)), o, 1);
            m.Stick(new[] { C(o[0], o[1] - .040, o[2]), C(o[0], o[1] - .1240, o[2]) }, Even(2, .0050), WROUGHT, t => 1, 5); Orb(m, C(o[0], o[1] - .1280, o[2]), .0140, .0140, .0140, t => Lit(WROUGHT, 1.3), 8, 6);
        }
        // a post of cast iron up to this height, and the hood over its glass
        static void Lamppost(Sculpt m, double x, double z, double high) => Ornaments.Put(m, b => Turn(b, new[,] { { .0620, 0 }, { .0620, .0180 }, { .0520, .0220 }, { .0460, .0600 }, { .0300, .0820 }, { .0340, .0960 }, { .0220, .1140 }, { .0180, high * .55 }, { .0170, high - .1100 }, { .0270, high - .1000 }, { .0270, high - .0880 }, { .0170, high - .0780 }, { .0180, high - .0360 }, { .0480, high - .0120 }, { .0600, high - .0040 }, { .0600, high + .0030 }, { 0, high + .0030 } }, 12, (k, w) => Lit(WROUGHT, k % 3 == 1 ? 1.5 : 1.15)), C(x, 0, z), 1);
        static void Lamphood(Sculpt m, double x, double z, double low)
        {
            foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) m.Stick(new[] { C(x + a * .0610, low - .1420, z + b * .0610), C(x + a * .0610, low, z + b * .0610) }, Even(2, .0062), WROUGHT, t => 1.2, 5);
            Coping(m, C(x, low - .0020, z), .0840, .0840, .0120, .0600, Lit(WROUGHT, 1.35)); Ornaments.Put(m, b => Turn(b, new[,] { { .0200, .0520 }, { .0180, .0720 }, { .0080, .0780 }, { .0140, .0880 }, { .0130, .0980 }, { .0040, .1080 }, { 0, .1240 } }, 9, (k, w) => Lit(WROUGHT, 1.4)), C(x, low, z), 1);
        }

        // what comes in the place of this part of the stable (what lies in its yard: Core/Teamster)
        internal static bool Stablehouse(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces != 12) return false; double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); bool At(double ax, double ay, double az, double e = .03) => Math.Abs(x - ax) < e && Math.Abs(y - ay) < e && Math.Abs(z - az) < e;
            if (At(0, 1.22, -1.15))
            {
                var r = new Roofing { AlongX = true, U0 = -1.600, U1 = 1.600, Mid = -1.150, Wide = .650, Over = .115, End = .110, Eave = .8060, Top = 1.6500, Rgb = STABLETILE, Bend = .14 }; Roofed(m, r, Laid.Beaver, 8, .155, LACEWOOD, 8301); foreach (int s in new[] { -1, 1 }) Gablewall(m, r, s, .8020, Barnred(1), LACEWOOD, 8305 + s); return true;
            }
            if (At(0, 1.65, -1.15)) return true;      // the page's ridge
            if (At(.7, 1.277, -.62)) { var r = new Roofing { AlongX = false, U0 = -.8200, U1 = -.4200, Mid = .7000, Wide = .2300, Over = .0560, End = .0500, Eave = 1.1500, Top = 1.4080, Rgb = STABLETILE, Bend = .12 }; Roofed(m, r, Laid.Beaver, 3, .115, LACEWOOD, 8321); Gablewall(m, r, 1, 1.1560, Barnred(1), LACEWOOD, 8325); return true; }
            // the frame of the hay door
            if (At(.7, .98, -.415)) { foreach (int s in new[] { -1, 1 }) { Slat(m, C(x + s * .1420, .8700, -.4100), C(x + s * .1420, 1.0900, -.4100), C(0, 0, 1), .0130, .0110, LACEWOOD, 8331 + s); Slat(m, C(x + s * .2160, .8300, -.4120), C(x + s * .2160, 1.1500, -.4120), C(0, 0, 1), .0150, .0090, LACEWOOD, 8334 + s); } Slat(m, C(x - .1700, 1.0920, -.4080), C(x + .1700, 1.0920, -.4080), C(0, 0, 1), .0130, .0130, LACEWOOD, 8337); return false; }
            return false;
        }
    }
}
