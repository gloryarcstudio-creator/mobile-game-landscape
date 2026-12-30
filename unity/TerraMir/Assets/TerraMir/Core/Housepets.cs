// Step U1154 (Core/Flesh): the cat, the dog of the yard and the brown one that swims and fetches, of one skin. The cat was a sausage with a ball for a head on four stumps; the dogs' legs stood under the belly like pegs.
// Now the back runs on into neck and head, the haunches into hocks and paws with toes; the cat has cheeks, a chin and eyes with lids, the dogs a brow, a stop, flews and a jaw. Feet, back and head are where they were.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // the lower legs with their paws, flat on the ground: x, z of the feet, how high the finer cubes go, how large a paw is; line: the colour between the toes
        static void Paws(Sculpt m, Sinew[] fore, Sinew[] hind, double x, double zf, double zh, double top, double cell, double joint, Func<double, double[]> shin, double size, double[] line)
        {
            foreach (int s in new[] { -1, 1 }) for (int e = 0; e < 2; e++)
            {
                var leg = e == 0 ? fore : hind; double z = e == 0 ? zf : zh, a = z - .012 * size, c = z + .032 * size; foreach (var b in leg) b.Reach(top, ref a, ref c); Sinew paw = new Sinew(x, .0100 * size, z - .002 * size, .0118 * size, x, .0092 * size, z + .0130 * size, .0122 * size), toes = new Sinew(x - .0050 * size, .0078 * size, z + .0185 * size, .0088 * size, x + .0050 * size, .0078 * size, z + .0185 * size, .0088 * size);
                double Leg(double px, double py, double pz) => Math.Max(Melted(Far(leg, px * s, py, pz, joint), Melted(paw.Far(px * s, py, pz), toes.Far(px * s, py, pz), .006 * size), .010 * size), -py);
                int from = m.Count; double wide = .030 * size; Flesh(m, Leg, C(x * s - wide, -cell * .6, a - cell), C(x * s + wide, top + cell * .6, c + cell), cell, (p, n) => shin(p[1]), (p, n) => .84 + .16 * Ease(0, .035, p[1])); for (int k = from; k < m.Count; k++) if (m.Pos[k * 3 + 1] < .0022) m.Pos[k * 3 + 1] = 0;
                foreach (int t in new[] { -1, 1 }) { var at = new double[4][]; for (int k = 0; k < 4; k++) at[k] = Skin(Leg, C(x * s + t * .0046 * size, .0080 * size, z + .0150 * size), C(t * .10, 1.25 - .55 * k, .45 + .30 * k)); at[3][1] = Math.Max(at[3][1], .0014 * size); m.Stick(at, new[] { .0004 * size, .0010 * size, .0011 * size, .0006 * size }, line, q => 1, 4); }
            }
        }
        // round eyes with a lid over each, laid on the skin; slit: the pupil of a cat, 0 = a dark eye
        static void Peepers(Sculpt m, Func<double, double, double, double> field, double[] at, double[] look, double r, double[] iris, double slit, double[] lid, double high = .74)
        {
            foreach (int s in new[] { -1, 1 })
            {
                var d = Sculpt.Unit(C(look[0] * s, look[1], look[2])); var e = Skin(field, C(at[0] * s, at[1], at[2]), d); var side = Sculpt.Unit(Rounding.Cross(C(0, 1, 0), d)); var up = Rounding.Cross(d, side); double[] On(double u, double v, double w) => C(e[0] + (side[0] * u + up[0] * v + d[0] * w) * r, e[1] + (side[1] * u + up[1] * v + d[1] * w) * r, e[2] + (side[2] * u + up[2] * v + d[2] * w) * r);
                void Disc(double u, double v, double w, double wide, double high, double deep, double[] c) { const int A = 10, U = 4; int from = m.Count; for (int i = 0; i <= U; i++) for (int k = 0; k < A; k++) { double a = Math.PI / 2 * i / U, b = 2 * Math.PI * k / A, x = Math.Sin(a) * Math.Cos(b), y = Math.Sin(a) * Math.Sin(b), z = Math.Cos(a); var n = C(side[0] * x / wide + up[0] * y / high + d[0] * z / deep, side[1] * x / wide + up[1] * y / high + d[1] * z / deep, side[2] * x / wide + up[2] * y / high + d[2] * z / deep); m.Corner(On(u + x * wide, v + y * high, w + z * deep), n, c); } for (int i = 0; i < U; i++) for (int k = 0; k < A; k++) { int a = from + i * A + k, b = from + i * A + (k + 1) % A; m.Lay(a, a + A, b); m.Lay(b, a + A, b + A); } }
                Disc(0, 0, -.30, 1.10, 1.06, .52, C(.030, .022, .020)); if (iris != null) { Disc(0, 0, -.22, .92, .90, .56, iris); Disc(0, 0, -.10, slit, high, .50, C(.012, .010, .010)); } Disc(.24, .36, .10, .22, .22, .22, C(.95, .95, .92));
                var arc = new double[6][]; for (int k = 0; k < 6; k++) { double w = Math.PI * (.04 + .92 * k / 5); arc[k] = On(1.10 * Math.Cos(w), .16 + .98 * Math.Sin(w), .08 + .16 * Math.Sin(w)); } m.Stick(arc, new[] { .06 * r, .12 * r, .16 * r, .16 * r, .12 * r, .06 * r }, lid, t => 1, 5);
            }
        }

        // ---- the cat: striped in a darker shade of its own colour
        static Sinew[] CatFore() => Sinews(C2(.0240, .0880, .0500, .0250), C2(.0320, .0560, .0550, .0170), C2(.0350, .0340, .0570, .0126), C2(.0350, .0150, .0590, .0116));
        static Sinew[] CatHind() => Sinews(C2(.0260, .0780, -.0640, .0280), C2(.0350, .0480, -.0580, .0200), C2(.0360, .0290, -.0720, .0118), C2(.0352, .0140, -.0630, .0112));
        internal static Func<double, double, double, double> CatField()
        {
            var barrel = Along(new[,] { { -.106, .084, .020, .020, .020 }, { -.084, .084, .036, .033, .034 }, { -.045, .082, .043, .035, .039 }, { 0, .082, .043, .034, .038 }, { .036, .087, .039, .035, .039 }, { .060, .094, .031, .031, .033 } });
            Sinew neck = new Sinew(0, .0960, .0440, .0310, 0, .1180, .0560, .0330), skull = new Sinew(0, .1370, .0480, .0385, 0, .1350, .0690, .0400), cheek = new Sinew(.0190, .1200, .0640, .0270, .0170, .1180, .0780, .0220), bridge = new Sinew(0, .1330, .0860, .0220, 0, .1215, .1060, .0100), pad = new Sinew(.0070, .1130, .1010, .0118, .0085, .1130, .1035, .0112), chin = new Sinew(0, .1045, .0960, .0088, 0, .1045, .0985, .0080), brow = new Sinew(.0170, .1530, .0860, .0110, .0300, .1500, .0760, .0100);
            var body = Fourfooted((x, y, z) => { double d = barrel(x, y, z); return z < 0 ? d : Melted(d, neck.Far(x, y, z), .030); }, Sinews(C2(.0190, .0880, -.0780, .0280), C2(.0290, .0660, -.0680, .0260)), CatHind(), Sinews(C2(.0190, .0980, .0420, .0230), C2(.0270, .0760, .0500, .0200)), CatFore(), .020, .005);
            return (x, y, z) => { double d = body(x, y, z); if (z < -.02) return d; x = Math.Abs(x); double h = Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .020), bridge.Far(x, y, z), .014); h = Melted(h, brow.Far(x, y, z), .012); h = Melted(h, Math.Min(pad.Far(x, y, z), chin.Far(x, y, z)), .006); return Melted(d, h, .014); };
        }
        static void Cat(Sculpt m)
        {
            double[] dim = C(.50, .44, .40), pale = C(1, 1, 1), coat = C(.90, .87, .84); var field = CatField(); double[] Leggy(double y) => Mix(pale, coat, Ease(.015, .030, y));
            double[] Coat(double[] p, double[] n)
            {
                double x = Math.Abs(p[0]); if (p[1] < .040) return Leggy(p[1]);
                if (p[2] > .030 && p[1] > .100) { double front = p[2] - .10 * (p[1] - .120); var c = Mix(coat, pale, Math.Max(Ease(.086, .094, front) * Ease(.137, .127, p[1]), Ease(.2, .7, -n[1]))); double brows = Ease(.146, .152, p[1]) * Ease(.0, .5, Math.Cos(x * 380)), sides = Ease(.024, .030, x) * Ease(.078, .070, p[2]) * .75 * Ease(-.5, 1, Math.Sin((p[1] + .45 * p[2]) * 210 + .8)) * Ease(.108, .114, p[1]); return Mix(c, dim, Math.Max(brows, sides) * Ease(.106, .096, front)); }
                double band = Ease(-.1, .8, Math.Sin(p[2] * 168 + .9 * Math.Sin(p[1] * 60) + 1.2)) * Ease(-.45, .05, n[1]) * Ease(.050, .064, p[1]) * Math.Max(Ease(.050, .020, p[2]), Ease(.092, .076, p[1])); return Mix(Mix(coat, pale, Ease(.2, .8, -n[1])), dim, Math.Max(band, Ease(.012, .006, x) * Ease(.7, .95, n[1])));
            }
            Flesh(m, field, C(-.062, .034, -.140), C(.062, .134, .092), .0100, Coat, (p, n) => Open(field, p, n, .020, .70)); Flesh(m, field, C(-.062, .0900, .000), C(.062, .196, .130), .0072, Coat, (p, n) => Open(field, p, n, .012, .82));
            Paws(m, CatFore(), CatHind(), .0350, .0580, -.0630, .0400, .0060, .005, Leggy, .88, C(.55, .48, .44)); Peepers(m, field, C(.0150, .1370, .0700), C(.34, .06, 1), .0096, C(.60, .80, .20), .42, C(.20, .17, .16));
            var nose = Skin(field, C(0, .1200, .0900), C(0, 0, 1)); Ball(m, 0, nose[1] - .0004, nose[2] - .0008, .0052, .0036, .0030, C(.80, .33, .32)); Ears(m, C(.0265, .163, .058), C(.36, 1, -.06), C(.20, 0, 1), .044, .0205, coat, C(.86, .52, .47));
            foreach (int s in new[] { -1, 1 })
            {
                var lip = new double[5][]; for (int k = 0; k < 5; k++) lip[k] = Skin(field, C(.0040 * k * s, .1125 - .0012 * k, .0900), C(s * .16 * k, k == 0 ? .28 : -.32 + .05 * k, 1)); m.Stick(lip, Even(5, .0009), C(.40, .25, .23), t => 1, 4);
                for (int k = 0; k < 3; k++) { double y = .1165 - .0045 * k; m.Stick(new[] { C(.013 * s, y, .1130), C(.034 * s, y + .003 - .003 * k, .1160), C(.052 * s, y + .004 - .006 * k, .1100) }, new[] { .0007, .0006, .0003 }, pale, t => 1, 3); }
            }
        }

        // ---- the dogs: the stout one of the yard, painted by its own colour, and the brown one that swims and fetches. One build: the brown one is smaller and slimmer
        static Sinew[] DogFore() => Sinews(C2(.0280, .1600, .0700, .0330), C2(.0370, .1180, .0760, .0235), C2(.0400, .0820, .0800, .0166), C2(.0400, .0560, .0815, .0152), C2(.0400, .0360, .0800, .0134), C2(.0400, .0180, .0820, .0136));
        static Sinew[] DogHind() => Sinews(C2(.0280, .1640, -.0780, .0380), C2(.0370, .1230, -.0730, .0300), C2(.0400, .0930, -.0790, .0200), C2(.0400, .0680, -.0915, .0140), C2(.0400, .0440, -.0890, .0126), C2(.0400, .0180, -.0810, .0134));
        static Sinew[] HoundFore() => Sinews(C2(.0240, .1300, .0660, .0265), C2(.0320, .0960, .0710, .0185), C2(.0350, .0670, .0750, .0128), C2(.0350, .0450, .0760, .0118), C2(.0350, .0290, .0750, .0104), C2(.0350, .0140, .0765, .0106));
        static Sinew[] HoundHind() => Sinews(C2(.0240, .1330, -.0720, .0300), C2(.0320, .1000, -.0680, .0240), C2(.0350, .0750, -.0740, .0156), C2(.0350, .0550, -.0850, .0110), C2(.0350, .0350, -.0825, .0100), C2(.0350, .0140, -.0755, .0104));
        // the head of a dog: its middle between the eyes (up, on), its size, how long and how thick the nose is
        static Func<double, double, double, double> DogHead(double up, double on, double size, double slim)
        {
            Sinew skull = new Sinew(0, .0030, -.0260, .0350, 0, .0010, 0, .0365), muzzle = new Sinew(0, -.0150, .0180, .0265 * slim, 0, -.0240, .0820, .0185 * slim), flew = new Sinew(.0060, -.0300, .0520, .0150 * slim, .0090 * slim, -.0310, .0740, .0140 * slim), jaw = new Sinew(0, -.0300, .0180, .0190 * slim, 0, -.0420, .0660, .0105 * slim), brow = new Sinew(.0170, .0190, .0140, .0125, .0230, .0120, .0140, .0110), cheek = new Sinew(.0200, -.0120, -.0060, .0230, .0140, -.0180, .0180, .0180);
            return (x, y, z) => { x = Math.Abs(x) / size; y = (y - up) / size; z = (z - on) / size; double h = Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .018), muzzle.Far(x, y, z), .016); h = Melted(h, jaw.Far(x, y, z), .012); h = Melted(h, flew.Far(x, y, z), .010); return Melted(h, brow.Far(x, y, z), .012) * size; };
        }
        internal static Func<double, double, double, double> DogField(bool stout)
        {
            Func<double, double, double, double> barrel, body, head; if (stout)
            {
                barrel = Along(new[,] { { -.104, .160, .028, .028, .030 }, { -.075, .158, .046, .042, .046 }, { -.020, .157, .049, .043, .049 }, { .035, .160, .052, .046, .058 }, { .075, .168, .046, .048, .056 }, { .098, .176, .036, .040, .042 } }); var neck = new Sinew(0, .1820, .0800, .0400, 0, .2380, .1230, .0350); head = DogHead(.2640, .1450, 1, 1.12);
                body = Fourfooted((x, y, z) => z < 0 ? barrel(x, y, z) : Melted(barrel(x, y, z), neck.Far(x, y, z), .034), Sinews(C2(.0210, .1600, -.0860, .0330), C2(.0320, .1380, -.0810, .0320)), DogHind(), Sinews(C2(.0210, .1800, .0620, .0300), C2(.0320, .1460, .0740, .0280)), DogFore(), .024, .003); return (x, y, z) => { double d = body(x, y, z); return z < .05 ? d : Melted(d, head(x, y, z), .018); };
            }
            barrel = Along(new[,] { { -.096, .130, .022, .022, .024 }, { -.070, .128, .037, .034, .037 }, { -.020, .127, .039, .034, .040 }, { .030, .129, .042, .037, .048 }, { .070, .135, .037, .039, .046 }, { .090, .141, .028, .032, .034 } }); var throat = new Sinew(0, .1440, .0740, .0320, 0, .1720, .1060, .0290); head = DogHead(.1880, .1240, .87, .82);
            body = Fourfooted((x, y, z) => z < 0 ? barrel(x, y, z) : Melted(barrel(x, y, z), throat.Far(x, y, z), .028), Sinews(C2(.0180, .1290, -.0790, .0260), C2(.0280, .1110, -.0750, .0250)), HoundHind(), Sinews(C2(.0180, .1450, .0580, .0240), C2(.0280, .1180, .0690, .0225)), HoundFore(), .020, .003); return (x, y, z) => { double d = body(x, y, z); return z < .04 ? d : Melted(d, head(x, y, z), .015); };
        }
        // nose, mouth and eyes of a dog, laid on its skin
        static void DogFace(Sculpt m, Func<double, double, double, double> field, double up, double on, double size, double slim, double eye, double[] lid, double[] iris = null, double snout = 1)
        {
            var nose = Skin(field, C(0, up - .0165 * size, on + .0600 * size), C(0, .10, 1)); Ball(m, 0, nose[1], nose[2] - .0020 * size, .0132 * size * (.5 + .5 * slim) * snout, .0098 * size * snout, .0088 * size * snout, NOSEY); Peepers(m, field, C(.0100 * size, up + .0050 * size, on + .0080 * size), C(.72, .16, .92), eye, iris, iris == null ? 0 : .64, lid, iris == null ? .74 : .66);
            foreach (int s in new[] { -1, 1 }) { var lip = new double[7][]; for (int k = 0; k < 7; k++) { double t = k / 6.0; lip[k] = Skin(field, C(0, up + (-.0385 + .0040 * t) * size, on + (.0360 + .0380 * t) * size), C(s * (1 - t), -.10 + .10 * t, 1.1 * t * t)); } double wide = size > 1 ? 1 + 3 * (size - 1) : 1; m.Stick(lip, new[] { .0004 * wide, .0012 * wide, .0014 * wide, .0014 * wide, .0014 * wide, .0014 * wide, .0014 * wide }, C(.10, .065, .055), t => 1, 4); }
        }
        static void DogTuft(Sculpt m, Func<double, double, double, double> field, double y0, double y1, double z0, double z1, int n, double length, double[] c, int seed)
        {
            for (int k = 0; k < n; k++) { double t = (k * .7548777 + .3) % 1, w = (Sculpt.Dice(k, seed) - .5) * 1.7; var g = Sculpt.Unit(C(Math.Sin(w), -.25, Math.Cos(w))); var p = Skin(field, C(0, y0 + (y1 - y0) * t, z0 + (z1 - z0) * t), g); Lock(m, C(p[0] - g[0] * .003, p[1] - g[1] * .003, p[2] - g[2] * .003), Sculpt.Unit(C(g[0] * .45, -1, g[2] * .35)), g, length * (1 + .4 * Sculpt.Dice(k, seed + 1)), .0085, c, .86 + .2 * Sculpt.Dice(k, seed + 2), 0); }
        }
        static void Dog(Sculpt m)
        {
            double[] saddle = C(.62, .56, .50), pale = C(.86, .80, .70); var field = DogField(true); double[] Coat(double[] p, double[] n) => p[2] > .110 && p[1] > .200 ? Mix(SNOW, pale, Ease(.160, .182, p[2])) : Mix(SNOW, saddle, Ease(.30, .55, n[1] + .10 * Math.Sin(p[2] * 60)) * Ease(-.108, -.088, p[2]) * Ease(.066, .044, p[2]) * Ease(.150, .160, p[1]));
            Flesh(m, field, C(-.080, .094, -.145), C(.080, .225, .150), .0150, Coat, (p, n) => Open(field, p, n, .030, .72)); Flesh(m, field, C(-.060, .206, .028), C(.060, .312, .262), .0092, Coat, (p, n) => Open(field, p, n, .018, .80)); Paws(m, DogFore(), DogHind(), .0400, .0830, -.0790, .1020, .0080, .003, y => SNOW, 1.12, C(.58, .52, .47));
            DogFace(m, field, .2640, .1450, 1, 1.12, .0098, C(.50, .44, .38)); Flaps(m, new[] { C(.026, .2915, .134), C(.0435, .2935, .136), C(.0560, .2790, .140), C(.0600, .2540, .145), C(.0580, .2310, .149), C(.0540, .2150, .151) }, new[] { .0110, .0175, .0225, .0240, .0190, .0060 }, .0046, C(.56, .46, .37), C(.40, .27, .22)); DogTuft(m, field, .225, .150, .110, .080, 16, .034, SNOW, 121);
        }
        static void Hound(Sculpt m)
        {
            double[] dark = C(.30, .115, .03); var field = DogField(false); double[] Sock(double y) => Mix(BIB, TAN, Ease(.030, .052, y));
            double[] Coat(double[] p, double[] n)
            {
                if (p[1] < .076 && Math.Abs(p[0]) > .016) return Sock(p[1]); if (p[2] > .094 && p[1] > .150) return Mix(TAN, BIB, Math.Max(Ease(.146, .158, p[2]) * Ease(.182, .172, p[1] - .10 * (p[2] - .15)), Ease(.0085, .0050, Math.Abs(p[0])) * Ease(.112, .122, p[2]) * Ease(.2, .5, n[1] + n[2])));
                return Mix(Mix(TAN, dark, .55 * Ease(.55, .95, n[1])), BIB, Math.Max(Ease(.45, .72, -n[1]) * Ease(-.02, .04, p[2]), Ease(.35, .60, n[2]) * Ease(.060, .075, p[2]) * Ease(.034, .026, Math.Abs(p[0]))));
            }
            Flesh(m, field, C(-.066, .070, -.130), C(.066, .165, .126), .0125, Coat, (p, n) => Open(field, p, n, .024, .72)); Flesh(m, field, C(-.054, .149, .020), C(.054, .232, .230), .0080, Coat, (p, n) => Open(field, p, n, .015, .80)); Paws(m, HoundFore(), HoundHind(), .0350, .0775, -.0735, .0780, .0066, .003, Sock, .90, C(.42, .32, .24));
            DogFace(m, field, .1880, .1240, .87, .82, .0084, dark); Flaps(m, new[] { C(.021, .2125, .115), C(.0360, .2145, .116), C(.0470, .2030, .119), C(.0510, .1830, .123), C(.0490, .1650, .126), C(.0455, .1535, .128) }, new[] { .0090, .0150, .0190, .0200, .0155, .0050 }, .0038, C(.25, .095, .024), C(.36, .17, .07)); DogTuft(m, field, .166, .118, .096, .076, 12, .027, BIB, 131);
        }

        // ---- the goat of the pens: its neck goes with the head
        static Sinew[] GoatFore() => Sinews(C2(.0220, .1500, .0600, .0250), C2(.0300, .1180, .0660, .0190), C2(.0320, .0900, .0695, .0135), C2(.0320, .0700, .0710, .0130), C2(.0320, .0550, .0700, .0092), C2(.0320, .0340, .0700, .0110), C2(.0320, .0215, .0715, .0095));
        static Sinew[] GoatHind() => Sinews(C2(.0220, .1540, -.0700, .0280), C2(.0300, .1240, -.0670, .0225), C2(.0320, .0970, -.0700, .0156), C2(.0320, .0740, -.0785, .0120), C2(.0320, .0540, -.0755, .0093), C2(.0320, .0340, -.0700, .0110), C2(.0320, .0215, -.0685, .0095));
        internal static Func<double, double, double, double> GoatField()
        {
            var barrel = Along(new[,] { { -.094, .158, .022, .023, .026 }, { -.072, .153, .036, .034, .039 }, { -.030, .148, .044, .038, .049 }, { .015, .147, .046, .039, .051 }, { .055, .150, .038, .040, .046 }, { .080, .155, .029, .034, .037 }, { .092, .158, .021, .025, .027 } });
            return Fourfooted(barrel, Sinews(C2(.0170, .1620, -.0790, .0250), C2(.0260, .1350, -.0720, .0245)), GoatHind(), Sinews(C2(.0170, .1650, .0540, .0230), C2(.0260, .1340, .0640, .0220)), GoatFore(), .020, .003);
        }
        static void Goat(Sculpt m)
        {
            var field = GoatField(); double[] Shin(double y) => Mix(KNEE, NANNY, Ease(.045, .095, y)); double[] Coat(double[] p, double[] n) => p[1] < .098 && Math.Abs(p[0]) > .014 && Math.Abs(p[2]) > .045 ? Shin(p[1]) : Mix(NANNY, C(.62, .52, .40), .7 * Ease(.014, .006, Math.Abs(p[0])) * Ease(.6, .9, n[1]));
            const double TOP = .080; Flesh(m, field, C(-.064, TOP - .008, -.135), C(.064, .205, .128), .0120, Coat, (p, n) => Open(field, p, n, .026, .70)); Shanks(m, GoatFore(), GoatHind(), .0320, .0745, -.0655, TOP + .002, .0190, .0180, .0062, .003, Shin, HOOF, .64);
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 24; k++) { double z = -.078 + .150 * k / 23, w = -.15 - .55 * Sculpt.Dice(k, 141); var g = Sculpt.Unit(C(s * Math.Cos(w), Math.Sin(w), 0)); var p = Skin(field, C(0, .146, z), g); Lock(m, C(p[0] - g[0] * .003, p[1], p[2]), Sculpt.Unit(C(g[0] * .22, -1, (Sculpt.Dice(k, 142) - .5) * .3)), g, .030 + .014 * Sculpt.Dice(k, 143), .0088, NANNY, .84 + .2 * Sculpt.Dice(k, 144), 0); }
            for (int k = 0; k < 7; k++) { double x = (k - 3) * .0030; Lock(m, C(x, .184, -.099), Sculpt.Unit(C(x * 25, 1, -.30)), Sculpt.Unit(C(x * 30, .2, -1)), .046 + .010 * Sculpt.Dice(k, 145), .0065, NANNY, .9 + .15 * Sculpt.Dice(k, 146), .15, true); }
        }
        static void GoatHead(Sculpt m)
        {
            var neck = Along(new[,] { { -.040, -.052, .029, .033, .041 }, { -.018, -.024, .0260, .029, .036 }, { .003, .000, .0215, .024, .027 }, { .015, .013, .0165, .015, .018 } }); Sinew skull = new Sinew(0, .0240, .0100, .0190, 0, .0180, .0350, .0210), face = new Sinew(0, .0180, .0350, .0190, 0, -.0080, .0870, .0122), jowl = new Sinew(.0070, .0080, .0200, .0145, .0050, -.0010, .0440, .0122), jaw = new Sinew(0, -.0020, .0480, .0110, 0, -.0170, .0850, .0082), muzzle = new Sinew(0, -.0110, .0930, .0118, .0045, -.0125, .0945, .0108), chin = new Sinew(0, -.0225, .0880, .0064, 0, -.0225, .0910, .0062), brow = new Sinew(.0160, .0290, .0340, .0072, .0175, .0230, .0470, .0058);
            double Field(double x, double y, double z) { x = Math.Abs(x); double h = Melted(Melted(skull.Far(x, y, z), face.Far(x, y, z), .010), Melted(jowl.Far(x, y, z), jaw.Far(x, y, z), .012), .012); h = Melted(h, muzzle.Far(x, y, z), .010); h = Melted(h, chin.Far(x, y, z), .005); h = Melted(h, brow.Far(x, y, z), .008); return Melted(h, neck(x, y, z), .014); }
            Flesh(m, Field, C(-.048, -.104, -.076), C(.048, .058, .122), .0072, (p, n) => Mix(NANNY, C(.66, .47, .40), Ease(.082, .098, p[2] - .3 * (p[1] + .010))), (p, n) => Open(Field, p, n, .014, .80)); Peepers(m, Field, C(.0080, .0190, .0390), C(.92, .10, .38), .0064, C(.80, .56, .14), .78, C(.45, .38, .30), .34); Ears(m, C(.0205, .026, .010), C(1, -.30, -.10), C(0, .2, 1), .042, .0110, NANNY, C(.72, .48, .40));
            foreach (int s in new[] { -1, 1 })
            {
                m.Stick(new[] { C(.0115 * s, .036, .016), C(.0165 * s, .058, .010), C(.0215 * s, .076, -.006), C(.0255 * s, .085, -.027), C(.0285 * s, .083, -.044) }, new[] { .0076, .0070, .0058, .0040, .0012 }, C(.27, .205, .145), t => .85 + .5 * t, 8); var hole = Skin(Field, C(.0045 * s, -.0090, .0920), C(.70 * s, .18, .70)); Ball(m, hole[0], hole[1], hole[2] - .0004, .0024, .0020, .0018, C(.10, .05, .045));
                var lip = new double[6][]; for (int k = 0; k < 6; k++) { double t = k / 5.0; lip[k] = Skin(Field, C(0, -.0150 - .0030 * t, .0740 + .0180 * t), C(s * (1 - t), -.06, 1.1 * t * t)); } m.Stick(lip, new[] { .0003, .0009, .0010, .0010, .0010, .0010 }, C(.16, .09, .07), t => 1, 4);
            }
            for (int k = 0; k < 9; k++) { double w = k * 2.4; var g = C(Math.Cos(w), 0, Math.Sin(w)); Lock(m, C(g[0] * .004, -.024, .080 + g[2] * .005), Sculpt.Unit(C(g[0] * .10, -1, -.10)), g, .034 + .012 * Sculpt.Dice(k, 147), .0052, C(.74, .67, .56), .9 + .2 * Sculpt.Dice(k, 148), 0, true); }
        }
    }
}
