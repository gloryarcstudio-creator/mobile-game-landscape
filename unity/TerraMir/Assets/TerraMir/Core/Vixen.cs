// Step U1154 (Core/Flesh): the fox with her cubs, and the head and legs of the sheep, of one skin. The fox has a waist, black stockings that end in paws, white cheeks with a clean edge, amber eyes under lids; a cub is
// shorter of leg and nose and larger of head. The sheep's legs have knees and claws, its face a brow, a muzzle and lips; the shorn one is one skin from its neck to its knees.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // a cub: shorter legs and back than its mother
        static double Low(double y) => y < .08 ? y * .70 : .056 + (y - .08) * 1.02;
        static double[,] Cubby(double[,] rows) { var r = (double[,])rows.Clone(); for (int k = 0; k < r.GetLength(0); k++) { r[k, 0] *= r[k, 0] < -.10 ? .74 : .80; r[k, 1] = Low(r[k, 1]); r[k, 2] *= 1.08; } return r; }
        static Sinew[] FoxLeg(bool cub, params double[][] joints) { if (cub) foreach (var j in joints) { j[1] = Low(j[1]); j[2] *= .80; } return Sinews(joints); }
        static Sinew[] FoxFore(bool cub) => FoxLeg(cub, C2(.0230, .1300, .0660, .0250), C2(.0320, .0960, .0710, .0175), C2(.0350, .0670, .0750, .0120), C2(.0350, .0450, .0760, .0112), C2(.0350, .0290, .0750, .0098), C2(.0350, .0140, .0765, .0102));
        static Sinew[] FoxHind(bool cub) => FoxLeg(cub, C2(.0230, .1330, -.0720, .0285), C2(.0320, .1000, -.0680, .0228), C2(.0350, .0750, -.0740, .0146), C2(.0350, .0550, -.0855, .0104), C2(.0350, .0350, -.0825, .0095), C2(.0350, .0140, -.0755, .0100));
        static Func<double, double, double, double> FoxHead(bool cub)
        {
            double up = cub ? .1620 : .1760, on = cub ? .1130 : .1310, size = cub ? 1.16 : 1, nose = cub ? .70 : 1; Sinew skull = new Sinew(0, .0040, -.0200, .0330, 0, .0010, .0040, .0330), cheek = new Sinew(.0230, -.0060, -.0120, .0230, .0160, -.0110, .0120, .0180), snout = new Sinew(0, -.0080, .0200, .0240, 0, -.0215, .0980 * nose, .0092), jaw = new Sinew(0, -.0200, .0160, .0150, 0, -.0300, .0800 * nose, .0062), brow = new Sinew(.0140, .0150, .0170, .0095, .0210, .0100, .0140, .0085);
            return (x, y, z) => { x = Math.Abs(x) / size; y = (y - up) / size; z = (z - on) / size; double h = Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .016), snout.Far(x, y, z), .018); h = Melted(h, jaw.Far(x, y, z), .010); return Melted(h, brow.Far(x, y, z), .010) * size; };
        }
        internal static Func<double, double, double, double> FoxField(bool cub)
        {
            double[,] rows = { { -.094, .130, .022, .022, .024 }, { -.066, .127, .035, .033, .036 }, { -.015, .125, .037, .033, .040 }, { .035, .127, .040, .036, .048 }, { .070, .134, .035, .038, .045 }, { .090, .141, .027, .031, .033 } }; var barrel = Along(cub ? Cubby(rows) : rows); var neck = cub ? new Sinew(0, .1170, .0600, .0310, 0, .1480, .0900, .0300) : new Sinew(0, .1420, .0740, .0310, 0, .1650, .1060, .0290); var head = FoxHead(cub);
            var body = Fourfooted((x, y, z) => z < 0 ? barrel(x, y, z) : Melted(barrel(x, y, z), neck.Far(x, y, z), .028), FoxLeg(cub, C2(.0180, .1290, -.0790, .0255), C2(.0280, .1110, -.0750, .0240)), FoxHind(cub), FoxLeg(cub, C2(.0180, .1440, .0580, .0240), C2(.0280, .1180, .0690, .0220)), FoxFore(cub), .020, .003); double from = cub ? .02 : .04; return (x, y, z) => { double d = body(x, y, z); return z < from ? d : Melted(d, head(x, y, z), .014); };
        }
        static void Fox(Sculpt m, double[] red, bool cub)
        {
            var field = FoxField(cub); double up = cub ? .1620 : .1760, on = cub ? .1130 : .1310, size = cub ? 1.16 : 1, nose = cub ? .70 : 1, back = cub ? .80 : 1; double[] Black(double y) => Mix(STOCK, red, Ease(cub ? .046 : .066, cub ? .067 : .096, y)); double[] dusk = C(red[0] * .72, red[1] * .60, red[2] * .55);
            // white: the cheeks and the chin, a bib down the chest
            double White(double[] p)
            {
                double y = (p[1] - up) / size, z = (p[2] - on) / size, face = Math.Min(-.0060 - .16 * (z - .010) - y + .0025 * Math.Sin(Math.Abs(p[0]) * 260), z + .026), bib = Math.Min(.0215 - Math.Abs(p[0]) + .05 * (p[1] - up), Math.Min(Math.Min(p[2] - .074 * back, on - .012 - p[2]), Math.Min(up - p[1], p[1] - .5 * up))); return Math.Max(face, bib);
            }
            double[] Coat(double[] p, double[] n) => White(p) > 0 ? CHIN : p[1] < (cub ? .062 : .080) && Math.Abs(p[0]) > .016 ? Black(p[1]) : Mix(Mix(red, dusk, Ease(.75, .97, n[1]) * Ease(up, up - .02, p[1])), CHIN, Ease(.60, .90, -n[1]) * Ease(.022, .014, Math.Abs(p[0])));
            double top = cub ? .056 : .078; Flesh(m, field, C(-.066, top - .008, -.130 * back), C(.066, up - .008, on - .004), .0118, Coat, (p, n) => Open(field, p, n, .022, .72), White); Flesh(m, field, C(-.060, up - .044 * size, on - .110 * back), C(.060, up + .046 * size, on + .122 * size), .0080, Coat, (p, n) => Open(field, p, n, .015, .80), White);
            Paws(m, FoxFore(cub), FoxHind(cub), .0350, .0775 * back, -.0735 * back, top, .0064, .003, Black, .84, C(.012, .008, .007)); double tip = on + .1040 * nose * size; Ball(m, 0, up - .0190 * size, tip, .0092 * size, .0078 * size, .0076 * size, NOSEY); Peepers(m, field, C(.0100 * size, up + .0040 * size, on + .0100 * size), C(.70, .12, 1), cub ? .0092 : .0076, C(.60, .33, .05), .44, STOCK);
            Ears(m, C(.0270 * size, up + .025 * size, on - .015 * size), C(.32, 1, -.04), C(.22, 0, 1), .064 * (cub ? 1.12 : 1), .0225 * size, STOCK, C(.86, .70, .56)); foreach (int s in new[] { -1, 1 }) { var lip = new double[6][]; for (int k = 0; k < 6; k++) { double t = k / 5.0; lip[k] = Skin(field, C(0, up + (-.0260 - .0030 * t) * size, on + (.0420 + .0480 * t) * nose * size), C(s * (1 - t), -.12, 1.1 * t * t)); } m.Stick(lip, new[] { .0003, .0009, .0011, .0011, .0011, .0011 }, STOCK, t => 1, 4); }
            for (int k = 0; k < 12; k++) { int s = k % 2 == 0 ? 1 : -1; double a = (k / 2) / 5.0; var g = Sculpt.Unit(C(s, .2 - .6 * a, .10)); var p = Skin(field, C(.012 * s, up - (.004 + .018 * a) * size, on - (.010 - .010 * a) * size), g); Lock(m, C(p[0] - g[0] * .003, p[1] - g[1] * .003, p[2] - g[2] * .003), Sculpt.Unit(C(s * .8, -.45 - .5 * a, -.75)), Sculpt.Unit(C(s, .2, .5)), .028, .0085, CHIN, .88 + .16 * Sculpt.Dice(k, 167), .1, true); }
            DogTuft(m, field, up - .024 * size, up * .60, on - .030, on - .052, 13, .026, CHIN, 161);
            // the brush
            double[,] brush = { { -.284, .104, .007, .007, .007 }, { -.262, .107, .023, .022, .022 }, { -.226, .112, .0345, .032, .033 }, { -.180, .119, .0345, .033, .034 }, { -.134, .126, .0225, .022, .023 }, { -.088, .131, .0140, .014, .015 } }; var tail = new Hide(cub ? Cubby(brush) : brush); double[] Tip(double u, double w) => Mix(CHIN, red, Ease(1.25, 1.75, u + .12 * Math.Sin(w * 5))); tail.Draw(m, 16, 4, Tip);
            for (int k = 0; k < 54; k++) { double u = .5 + 3.9 * ((k * .7548777 + .3) % 1), w = 2 * Math.PI * ((k * .5698403) % 1); double[] p = tail.At(u, w), g = tail.Out(u, w); Lock(m, C(p[0] - g[0] * .003, p[1] - g[1] * .003, p[2] - g[2] * .003), Sculpt.Unit(C(g[0] * .30, g[1] * .30 - .12, -1)), g, (cub ? .8 : 1) * (.030 + .012 * Sculpt.Dice(k, 165)), .0085, Tip(u - .25, w), .84 + .26 * Sculpt.Dice(k, 166), .1); }
        }

        // ---- the sheep's face and legs
        static Sinew[] SheepFore() => Sinews(C2(.0550, .1650, .0880, .0270), C2(.0550, .1080, .0900, .0178), C2(.0550, .0800, .0920, .0168), C2(.0550, .0620, .0905, .0118), C2(.0550, .0420, .0900, .0112), C2(.0550, .0310, .0905, .0140), C2(.0550, .0215, .0920, .0120));
        static Sinew[] SheepHind() => Sinews(C2(.0550, .1720, -.0850, .0320), C2(.0550, .1240, -.0870, .0230), C2(.0550, .0880, -.0980, .0158), C2(.0550, .0640, -.0945, .0120), C2(.0550, .0420, -.0900, .0113), C2(.0550, .0310, -.0895, .0140), C2(.0550, .0215, -.0880, .0120));
        internal static Func<double, double, double, double> SheepHead()
        {
            Sinew skull = new Sinew(0, .2500, .1260, .0330, 0, .2440, .1600, .0345), face = new Sinew(0, .2440, .1600, .0320, 0, .2110, .2160, .0215), jaw = new Sinew(0, .2220, .1650, .0200, 0, .1990, .2120, .0130), jowl = new Sinew(.0100, .2330, .1380, .0260, .0080, .2210, .1700, .0210), muzzle = new Sinew(0, .2070, .2230, .0190, .0045, .2060, .2240, .0175), chin = new Sinew(0, .1905, .2170, .0095, 0, .1905, .2200, .0090), brow = new Sinew(.0245, .2630, .1620, .0100, .0275, .2550, .1800, .0078);
            return (x, y, z) => { x = Math.Abs(x); double h = Melted(Melted(skull.Far(x, y, z), face.Far(x, y, z), .014), Melted(jowl.Far(x, y, z), jaw.Far(x, y, z), .018), .018); h = Melted(h, muzzle.Far(x, y, z), .014); h = Melted(h, chin.Far(x, y, z), .007); return Melted(h, brow.Far(x, y, z), .010); };
        }
        static Func<double, double, double, double> ShornField()
        {
            var barrel = Along(new[,] { { -.140, .196, .036, .036, .040 }, { -.110, .192, .066, .056, .060 }, { -.070, .187, .080, .066, .070 }, { -.010, .184, .086, .068, .074 }, { .045, .187, .080, .068, .072 }, { .085, .196, .062, .062, .064 }, { .112, .208, .045, .050, .052 } }); var neck = new Sinew(0, .2200, .1000, .0440, 0, .2440, .1300, .0330); var head = SheepHead();
            var body = Fourfooted((x, y, z) => z < 0 ? barrel(x, y, z) : Melted(barrel(x, y, z), neck.Far(x, y, z), .034), Sinews(C2(.0360, .2050, -.1020, .0420), C2(.0470, .1700, -.0920, .0390)), SheepHind(), Sinews(C2(.0360, .2050, .0720, .0380), C2(.0470, .1680, .0860, .0330)), SheepFore(), .030, .003); return (x, y, z) => { double d = body(x, y, z); return z < .06 ? d : Melted(d, head(x, y, z), .018); };
        }
        static void SheepFace(Sculpt m, Func<double, double, double, double> field)
        {
            Peepers(m, field, C(.0120, .2470, .1660), C(.92, .10, .42), .0088, C(.80, .60, .24), .80, C(.10, .080, .072), .36); Ears(m, C(.033, .256, .146), C(1, -.30, -.10), C(0, .15, 1), .050, .0135, FACE, C(.30, .17, .14)); foreach (int s in new[] { -1, 1 })
            {
                var hole = Skin(field, C(.0060 * s, .2110, .2220), C(.62 * s, .22, .76)); Orb(m, C(hole[0], hole[1], hole[2] - .0012), .0036, .0030, .0026, y => C(.012, .010, .010), 7, 5); var lip = new double[7][]; for (int k = 0; k < 7; k++) { double t = k / 6.0; lip[k] = Skin(field, C(0, .2010 - .0010 * t, .1960 + .0220 * t), C(s * (1 - t), -.04, 1.1 * t * t)); } m.Stick(lip, new[] { .0004, .0011, .0013, .0013, .0013, .0013, .0013 }, C(.30, .20, .18), t => 1, 4);
            }
        }
    }
}
