// Step U1155 (Core/Flesh): the roe and her fawn. Legs, necks and heads are models of their own, both animals wear the same ones; each is now a skin with muscles and joints, the face is that of the other deer.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] RRED = { .43, .140, .045 }, RPALE = { .66, .40, .22 };
        static readonly double[,] RHIDE = { { -.146, .330, .046, .046, .054 }, { -.108, .327, .060, .059, .067 }, { -.060, .320, .066, .058, .068 }, { .010, .315, .070, .060, .073 }, { .065, .317, .066, .064, .074 }, { .108, .326, .054, .062, .068 }, { .137, .334, .042, .050, .054 } };
        // the trunk with shoulders and haunches; the legs hang below them and swing by themselves
        internal static Func<double, double, double, double> RoeField(bool fawn)
        {
            var row = (double[,])RHIDE.Clone(); double up = fawn ? .035 : 0; if (fawn) for (int k = 0; k < row.GetLength(0); k++) { row[k, 0] *= .94; row[k, 1] += up; row[k, 2] *= .95; } var trunk = Along(row);
            Sinew[] haunch = Sinews(C2(.0240, .3440 + up, -.1300, .0370), C2(.0380, .3080 + up, -.1180, .0370), C2(.0450, .2680 + up, -.1100, .0305)), blade = Sinews(C2(.0240, .3460 + up, .1000, .0330), C2(.0370, .3020 + up, .1090, .0320), C2(.0450, .2680 + up, .1100, .0295));
            return (x, y, z) => { x = Math.Abs(x); double d = trunk(x, y, z); return Melted(d, Far(z < 0 ? haunch : blade, x, y, z, .010), .024); };
        }
        static void Roe(Sculpt m) => RoeBody(m, false);
        static void Fawn(Sculpt m)
        {
            RoeBody(m, true); var field = RoeField(true);
            for (int line = 0; line < 3; line++) for (int k = 0; k < 8 - line % 2; k++) foreach (int s in new[] { -1, 1 })
            {
                double z = -.130 + .031 * k + .0155 * (line % 2) + .005 * (Sculpt.Dice(k, line + 191) - .5), w = .34 + .34 * line + .05 * (Sculpt.Dice(k, line + 194) - .5); var g = C(Math.Cos(w) * s, Math.Sin(w), 0); var p = Skin(field, C(0, .352, z), g);
                const double E = .004; g = Sculpt.Unit(C(field(p[0] + E, p[1], p[2]) - field(p[0] - E, p[1], p[2]), field(p[0], p[1] + E, p[2]) - field(p[0], p[1] - E, p[2]), field(p[0], p[1], p[2] + E) - field(p[0], p[1], p[2] - E))); Spot(m, p, g, .0062 + .0016 * Sculpt.Dice(k, line + 197), 1.25, C(.90, .84, .72));
            }
        }
        static void RoeBody(Sculpt m, bool fawn)
        {
            var field = RoeField(fawn); double up = fawn ? .035 : 0; double[] fur = fawn ? C(.37, .105, .036) : RRED, back = fawn ? C(.26, .075, .028) : C(.30, .092, .032);
            Flesh(m, field, C(-.092, .235 + up, -.224), C(.092, .400 + up, .225), .0135, (p, n) => Mix(Mix(fur, back, Ease(.75, .98, n[1]) * Ease(.040, .018, Math.Abs(p[0]))), RPALE, Ease(.45, .85, -n[1]) * Ease(.060, .030, Math.Abs(p[0]))), (p, n) => Open(field, p, n, .034, .72));
        }
        // a round mark that lies on a hide, a little longer along the animal
        static void Spot(Sculpt m, double[] p, double[] g, double r, double longer, double[] c)
        {
            var side = Sculpt.Unit(Rounding.Cross(g, C(0, 0, 1))); var along = Rounding.Cross(side, g); int mid = m.Corner(C(p[0] + g[0] * .0016, p[1] + g[1] * .0016, p[2] + g[2] * .0016), g, c), from = m.Count; const int N = 9;
            for (int k = 0; k < N; k++) { double w = 2 * Math.PI * k / N, x = Math.Cos(w) * r, z = Math.Sin(w) * r * longer; m.Corner(C(p[0] + side[0] * x + along[0] * z + g[0] * .0004, p[1] + side[1] * x + along[1] * z + g[1] * .0004, p[2] + side[2] * x + along[2] * z + g[2] * .0004), g, c, .92); } for (int k = 0; k < N; k++) m.Face(mid, from + k, from + (k + 1) % N);
        }
        static readonly double[,] ROENECK = { { -.006, -.042, .034, .044, .052 }, { -.002, .010, .0320, .037, .046 }, { 0, .080, .0265, .029, .036 }, { .002, .150, .0235, .0250, .030 }, { .004, .215, .0225, .0235, .0265 }, { .008, .254, .0190, .0190, .0205 } };
        static void RoeNeck(Sculpt m)
        {
            var h = new Hide(ROENECK); h.Draw(m, 18, 6, (u, w) => { double front = -Math.Sin(w); return Mix(Mix(RRED, RPALE, .55 * Ease(.5, .95, front)), C(.86, .77, .64), Ease(.3, .6, front) * Ease(3.35, 3.6, u) * Ease(4.25, 4.0, u)); });
        }
        const double ROEUP = -.5800, ROEON = -.2080;
        internal static Func<double, double, double, double> RoeFace() { var head = HartHead(ROEUP, ROEON); return (x, y, z) => head(x, y, z); }
        static void RoeHead(Sculpt m)
        {
            var field = RoeFace(); Flesh(m, field, C(-.044, -.075, -.050), C(.044, .048, .140), .0078, (p, n) => HartFace(RRED, p, n, ROEUP, ROEON), (p, n) => Open(field, p, n, .016, .80)); HartEyes(m, field, ROEUP, ROEON, .0084); Ears(m, C(.019, .021, -.010), C(.78, .80, -.14), C(.30, -.05, 1), .078, .0205, C(.33, .105, .040), C(.78, .66, .54));
        }
        // one leg for all four, told from its joint at the hip
        internal static Sinew[] RoeShank() => Sinews(C2(0, .0200, 0, .0285), C2(0, -.0250, .0010, .0235), C2(0, -.0760, .0020, .0160), C2(0, -.1100, .0025, .0128), C2(0, -.1300, .0035, .0136), C2(0, -.1520, .0010, .0098), C2(0, -.2080, 0, .0088), C2(0, -.2310, .0015, .0112), C2(0, -.2480, .0040, .0096));
        static void RoeLeg(Sculpt m)
        {
            var leg = RoeShank(); double Field(double x, double y, double z) => Far(leg, x, y, z, .004); Flesh(m, Field, C(-.036, -.2620, -.036), C(.036, .0560, .038), .0078, (p, n) => Mix(C(.27, .088, .040), RRED, Ease(-.17, -.02, p[1])));
            int from = m.Count; Cloven(m, 0, .0050, HOOF, .60); for (int k = from; k < m.Count; k++) m.Pos[k * 3 + 1] -= .2700;
        }
    }
}
