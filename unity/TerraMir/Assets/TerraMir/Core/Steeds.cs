// Step U1152 (Core/Flesh): the horses, all of them: the herd's, the stable's, the one in the shafts, the mounts. Their legs were tubes that stuck to the belly, the muzzle ended in a flat cut with a black hole. Now the body
// is one skin over a barrel with withers and croup, shoulders and haunches that run on into the legs; the legs have a knee or a hock, a thin shank, a fetlock; hooves lean forward; the head has jowls, a brow,
// a soft muzzle with nostrils, lips and a chin. Feet, back and head are where they were, so the harness, the riders and the gait still fit.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        const double KNEES = .195;      // below this the legs are laid in smaller cubes
        static double[,] BarrelRows() => new[,] { { -.200, .373, .040, .040, .050 }, { -.186, .371, .058, .058, .068 }, { -.160, .366, .074, .076, .080 }, { -.100, .358, .080, .079, .080 }, { -.030, .348, .082, .078, .086 }, { .050, .345, .081, .087, .095 }, { .110, .350, .076, .092, .098 }, { .160, .354, .067, .082, .090 }, { .196, .358, .052, .062, .070 }, { .214, .360, .038, .044, .052 } };
        // a leg to one side: x is told without its sign
        static Sinew[] Foreleg() => Sinews(C2(.0480, .2900, .1480, .0340), C2(.0530, .2080, .1530, .0195), C2(.0530, .1720, .1545, .0172), C2(.0530, .1560, .1560, .0188), C2(.0530, .1320, .1530, .0134), C2(.0530, .0700, .1510, .0114), C2(.0530, .0530, .1510, .0152), C2(.0530, .0300, .1565, .0130));
        static Sinew[] Hindleg() => Sinews(C2(.0480, .3000, -.1360, .0420), C2(.0530, .2350, -.1480, .0270), C2(.0530, .1800, -.1700, .0172), C2(.0530, .1600, -.1735, .0188), C2(.0530, .1340, -.1665, .0140), C2(.0530, .0720, -.1545, .0118), C2(.0530, .0535, -.1520, .0156), C2(.0530, .0300, -.1450, .0130));
        static double[] C2(double x, double y, double z, double r) => new[] { x, y, z, r };

        // the body as a field. Without its legs the shoulders and haunches end where the legs that move by themselves begin
        internal static Func<double, double, double, double> Barrel(bool legs)
        {
            var rows = BarrelRows(); var hide = new Hide(rows); var barrel = new Backbone(hide.Row, rows.GetLength(0)); var fore = Foreleg(); var hind = Hindleg(); double t = legs ? 1 : .45; Sinew To(double x, double y, double z, double r, double u, double v, double w, double s) => new Sinew(x, y, z, r, x + (u - x) * t, y + (v - y) * t, z + (w - z) * t, r + (s - r) * t);
            Sinew croup = To(.0340, .3820, -.1480, .0500, .0420, .3000, -.1500, .0420), seat = To(.0330, .3700, -.1820, .0340, .0440, .2900, -.1680, .0280), flank = To(.0420, .3350, -.1350, .0400, .0480, .2850, -.1180, .0300), blade = To(.0250, .3920, .1000, .0400, .0390, .3280, .1600, .0390), chest = To(.0200, .3560, .1920, .0400, .0240, .3150, .1760, .0370), rise = new Sinew(0, .4000, .0900, .0360, 0, .3930, .1750, .0390);
            return (x, y, z) =>
            {
                x = Math.Abs(x); double d = barrel.Far(x, y, z); if (z < 0) { double h = Melted(croup.Far(x, y, z), Melted(seat.Far(x, y, z), flank.Far(x, y, z), .03), .03); if (legs) h = Melted(h, Far(hind, x, y, z, .012), .022); return Melted(d, h, .040); }
                double f = Melted(blade.Far(x, y, z), chest.Far(x, y, z), .055); if (legs) f = Melted(f, Far(fore, x, y, z, .012), .030); return Melted(Melted(d, f, .036), rise.Far(x, y, z), .040);
            };
        }
        // the body, with its legs down to the shank or without them
        static void HorseSkin(Sculpt m, bool legs, double[] coat, double[] belly)
        {
            var Field = Barrel(legs);
            double Open(double[] p, double[] n) => .70 + .30 * TerraMath.Clamp(Field(p[0] + n[0] * .045, p[1] + n[1] * .045, p[2] + n[2] * .045) / .045, 0, 1);
            Flesh(m, Field, C(-.115, legs ? KNEES - .014 : .235, -.250), C(.115, .475, .270), .0190, (p, n) => { double t = Ease(.15, .95, -n[1]) * Ease(.235, .262, p[1]); return t < .01 ? coat : Mix(coat, belly, t); }, Open);
        }
        static void HorseShanks(Sculpt m, Func<double, double[]> shin, double[] hoof)
        {
            foreach (int s in new[] { -1, 1 }) for (int e = 0; e < 2; e++)
            {
                var leg = e == 0 ? Foreleg() : Hindleg(); double z = e == 0 ? .154 : -.158; Flesh(m, (x, y, q) => Far(leg, x * s, y, q, .012), C(.053 * s - .036, .0240, z - .048), C(.053 * s + .036, KNEES + .004, z + .048), .0094, (p, n) => shin(p[1]), (p, n) => .86 + .14 * Ease(.02, .08, p[1]));
                Hoof(m, .0530 * s, e == 0 ? .1562 : -.1455, hoof);
            }
        }
        // a hoof: the wall leans forward, the band above it is a little thicker, the sole is flat
        static void Hoof(Sculpt m, double x, double z, double[] c, double size = 1)
        {
            const int S = 12; double[,] row = { { .0380, .0100, -.0010 }, { .0380, .0172, -.0010 }, { .0330, .0184, 0 }, { .0160, .0210, .0035 }, { .0020, .0238, .0070 }, { 0, .0230, .0070 } }; int n = row.GetLength(0), from = m.Count, first = m.Tri.Count;
            for (int k = 0; k < n; k++) for (int q = 0; q < S; q++) { double w = 2 * Math.PI * q / S, a = Math.Cos(w), b = Math.Sin(w); m.Corner(C(x + a * row[k, 1] * .92 * size, row[k, 0] * size, z + (row[k, 2] + b * row[k, 1] * (b > 0 ? 1.12 : 1.02)) * size), C(a, k == 0 ? 9 : k == 1 ? 1.2 : .22, b), c, k < 2 ? 1.6 : k == 2 ? 1.2 : 1); }
            for (int k = 0; k < n - 1; k++) for (int q = 0; q < S; q++) { int a = from + k * S + q, b = from + k * S + (q + 1) % S; m.Lay(a, b, a + S); m.Lay(b, b + S, a + S); } m.Settle(first);
            int sole = m.Corner(C(x, 0, z + .0070 * size), C(0, -1, 0), c, .8), ring = m.Count; for (int q = 0; q < S; q++) m.Corner(C(m.Pos[(from + (n - 1) * S + q) * 3], 0, m.Pos[(from + (n - 1) * S + q) * 3 + 2]), C(0, -1, 0), c, .8); for (int q = 0; q < S; q++) m.Face(sole, ring + q, ring + (q + 1) % S);
        }

        // the leg of a mount, which swings by itself: the hip in 0, 0, 0; its hoof this deep below
        const double HIPDEEP = .2500;
        static void MountLeg(Sculpt m)
        {
            var leg = Sinews(C2(0, .2400, -.0030, .0300), C2(0, .2150, 0, .0255), C2(0, .1850, .0020, .0185), C2(0, .1450, .0030, .0176), C2(0, .1220, .0010, .0126), C2(0, .0660, 0, .0106), C2(0, .0480, 0, .0142), C2(0, .0260, .0050, .0122)); double[] dark = C(.050, .030, .020); double[] Shin(double y) => Mix(dark, BAY, Ease(.05, .16, y + HIPDEEP));
            Flesh(m, (x, y, z) => Far(leg, x, y + HIPDEEP, z, .012), C(-.045, -HIPDEEP + .0220, -.050), C(.045, .040, .050), .0105, (p, n) => Shin(p[1])); int from = m.Count; Hoof(m, 0, .0040, HOOF); for (int k = from; k < m.Count; k++) m.Pos[k * 3 + 1] -= HIPDEEP;
        }

        static void HorseBody(Sculpt m)
        {
            HorseSkin(m, true, COAT, BELLY); HorseTail(m, C(0, .414, -.200), .260, MANE, 1.7); HorseShanks(m, y => Mix(C(.62, .58, .54), COAT, Ease(.05, .19, y)), HOOF);
        }
        // the same without its legs
        static void HorseTrunk(Sculpt m) { HorseSkin(m, false, COAT, BELLY); HorseTail(m, C(0, .414, -.200), .260, MANE, 1.7); }

        // the skull of all of the horse's kin, with its poll at a place, so large, its nose so much lower; T: from the places of the horse's own head to those of this one
        static Func<double, double, double, double> EquineSkull(double[] poll, double size, double tilt, out Func<double, double, double, double[]> T)
        {
            double co = Math.Cos(tilt), si = Math.Sin(tilt); Func<double, double, double, double[]> To = (x, y, z) => C(x * size, poll[1] + ((y - .1960) * co - (z - .0900) * si) * size, poll[2] + ((z - .0900) * co + (y - .1960) * si) * size); T = To;
            Sinew S(double x0, double y0, double z0, double r0, double x1, double y1, double z1, double r1) { double[] a = To(x0, y0, z0), b = To(x1, y1, z1); return new Sinew(a[0], a[1], a[2], r0 * size, b[0], b[1], b[2], r1 * size); }
            Sinew skull = S(0, .1960, .0900, .0350, 0, .1790, .1420, .0300), nose = S(0, .1790, .1420, .0285, 0, .1355, .2340, .0205), jowl = S(.0130, .1640, .1180, .0300, .0110, .1530, .1450, .0260), jaw = S(0, .1450, .1650, .0220, 0, .1200, .2280, .0165), snout = S(0, .1300, .2360, .0225, 0, .1240, .2500, .0215),
                wing = S(.0125, .1330, .2500, .0118, .0130, .1300, .2560, .0100), chin = S(0, .1040, .2380, .0115, 0, .1050, .2450, .0110), lip = S(.0060, .1160, .2580, .0115, .0070, .1130, .2560, .0110), brow = S(.0255, .2085, .1130, .0120, .0275, .2030, .1340, .0095), cheek = S(.0235, .1830, .1500, .0060, .0170, .1620, .1950, .0050);
            return (x, y, z) =>
            {
                x = Math.Abs(x); double d = Melted(skull.Far(x, y, z), nose.Far(x, y, z), .015 * size); d = Melted(d, Melted(jowl.Far(x, y, z), jaw.Far(x, y, z), .020 * size), .022 * size); d = Melted(d, snout.Far(x, y, z), .018 * size); d = Melted(d, Melted(wing.Far(x, y, z), lip.Far(x, y, z), .008 * size), .010 * size); d = Melted(d, chin.Far(x, y, z), .010 * size);
                return Melted(d, Melted(brow.Far(x, y, z), cheek.Far(x, y, z), .004 * size), .012 * size);
            };
        }
        // eyes with an upper lid, nostrils, the mouth
        static void EquineFace(Sculpt m, Func<double, double, double, double> field, Func<double, double, double, double[]> T, double size, double[] muzzle)
        {
            double[] Way(double x, double y, double z) { double[] a = T(x, .1960 + y, .0900 + z), o = T(0, .1960, .0900); return C(a[0] - o[0], a[1] - o[1], a[2] - o[2]); }
            foreach (int s in new[] { -1, 1 })
            {
                var eye = Skin(field, T(.012 * s, .1960, .1270), Way(s, .05, .12)); Orb(m, C(eye[0] - .0030 * size * s, eye[1], eye[2]), .0062 * size, .0085 * size, .0092 * size, y => C(.014, .010, .008), 9, 6); Ball(m, eye[0] + .0025 * size * s, eye[1] + .0036 * size, eye[2] + .0030 * size, .0022 * size, .0022 * size, .0022 * size, C(.85, .85, .82));
                double[] L(double x, double y, double z) => C(eye[0] + x * size * s, eye[1] + y * size, eye[2] + z * size); m.Stick(new[] { L(-.0005, .0030, -.0100), L(.0010, .0082, -.0035), L(.0010, .0082, .0035), L(-.0010, .0028, .0100) }, new[] { .0014 * size, .0026 * size, .0026 * size, .0014 * size }, muzzle, t => 2.2, 5);
                var hole = Skin(field, T(.0100 * s, .1310, .2500), Way(.80 * s, .16, .58)); Orb(m, C(hole[0] - .0018 * size * s, hole[1], hole[2] - .0010 * size), .0036 * size, .0062 * size, .0040 * size, y => C(.012, .009, .008), 8, 5);
                var mouth = new double[6][]; for (int k = 0; k < 6; k++) { double t = k / 5.0; mouth[k] = Skin(field, T(0, .1235 - .0095 * t, .2100 + .0480 * t), Way(s * (1 - .55 * t), -.02, .85 * t * t)); } m.Stick(mouth, Even(6, .0013 * size), muzzle, t => .30, 4);
            }
        }
        static void HorseHead(Sculpt m)
        {
            double[,] rows = { { -.048, -.074, .036, .032, .054 }, { -.012, -.014, .052, .057, .075 }, { .024, .052, .046, .062, .068 }, { .054, .112, .039, .053, .053 }, { .082, .163, .034, .044, .043 }, { .104, .192, .026, .028, .030 } }; var neck = new Hide(rows); var throat = new Backbone(neck.Row, rows.GetLength(0));
            var skull = EquineSkull(C(0, .1960, .0900), 1, 0, out var T); double Field(double x, double y, double z) => Melted(skull(x, y, z), throat.Far(x, y, z), .026);
            double Nose(double[] p) => Ease(.205, .243, p[2] - .20 * (p[1] - .125)); double Hair(double[] p, double[] n) => p[2] < .092 && p[1] < .235 ? Ease(.018, .010, Math.Abs(p[0])) * Ease(.05, .30, -n[2] + .6 * n[1]) : 0;
            Flesh(m, Field, C(-.066, -.150, -.125), C(.066, .062, .125), .0180, (p, n) => Mix(COAT, MANE, Hair(p, n))); Flesh(m, Field, C(-.060, .046, -.052), C(.060, .250, .285), .0100, (p, n) => Mix(Mix(COAT, MANE, Hair(p, n)), MUZZLE, Nose(p)), (p, n) => .80 + .20 * TerraMath.Clamp(Field(p[0] + n[0] * .02, p[1] + n[1] * .02, p[2] + n[2] * .02) / .02, 0, 1));
            EquineFace(m, Field, T, 1, MUZZLE);
            Ears(m, C(.0205, .2200, .0860), C(.24, 1, .10), C(.35, 0, 1), .056, .0150, COAT, C(.30, .24, .20));
            HorseMane(m, neck, 1.45, 4.85, MANE, 1.7); Forelock(m, z => Skin(Field, C(0, .1800 - .35 * (z - .10), z), C(0, 1, 0))[1], .086, .176, MANE, 1.7);
        }
    }
}
