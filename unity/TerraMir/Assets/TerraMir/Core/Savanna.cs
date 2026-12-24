// Step U804: zebras, impalas, gazelles and the roe with her fawn, drawn anew like the herds (Core/Herds). On the page their bodies are eggs on sticks. They come in parts that the scenes move: a body, a
// neck with its head that turns about the shoulders, legs that swing about the hip; every part keeps the place it turns about. Zebra, impala and gazelle look along +x: they are drawn along +z like all the
// others and turned at the end.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // drawn along +z, wanted along +x
        static Action<Sculpt> Turned(Action<Sculpt> draw) => m =>
        {
            int from = m.Count; draw(m); for (int k = from; k < m.Count; k++) { double x = m.Pos[k * 3], z = m.Pos[k * 3 + 2], nx = m.Nor[k * 3], nz = m.Nor[k * 3 + 2]; m.Pos[k * 3] = z; m.Pos[k * 3 + 2] = -x; m.Nor[k * 3] = nz; m.Nor[k * 3 + 2] = -nx; }
        };

        // ---- zebra: black stripes on white, across the body, turning along the rump; across the legs
        static readonly double[] ZWHITE = { .90, .87, .80 }, ZBLACK = { .028, .024, .022 };
        static double Stripe(double phase, double wide = 0) => Ease(-.16 - wide, .16 - wide, Math.Sin(phase * 2 * Math.PI));
        static void ZebraBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.200, .345, .018, .022, .026 }, { -.188, .342, .048, .050, .060 }, { -.150, .336, .070, .078, .086 }, { -.090, .331, .079, .083, .092 }, { -.010, .326, .082, .082, .096 }, { .060, .328, .079, .082, .096 }, { .110, .334, .072, .088, .094 }, { .150, .342, .060, .082, .082 }, { .180, .350, .042, .056, .058 }, { .196, .356, .024, .030, .032 } });
            h.Draw(m, 30, 8, (u, w) =>
            {
                var p = h.At(u, w); double back = Math.Max(0, -.045 - p[2]), f = p[2] / .043 + back * (p[1] - .27) * 95 + .16 * Math.Sin(p[1] * 60 + p[0] * 25), on = Stripe(f, .10) * Ease(.236, .262, p[1]); if (Math.Sin(w) > .985) on = 1; return Mix(ZWHITE, ZBLACK, on);
            });
        }
        static readonly double[,] ZHOOF = { { -.196, 0, .0150 }, { -.222, .002, .0178 }, { -.250, .007, .0235 } };
        static void ZebraLeg(Sculpt m)
        {
            var h = new Hide(new[,] { { .000, .050, .020, .022, .022 }, { .000, .032, .034, .038, .038 }, { .002, -.020, .031, .037, .035 }, { .003, -.070, .0230, .026, .025 }, { .004, -.106, .0185, .0195, .0195 }, { .005, -.124, .0195, .0205, .0205 }, { .002, -.146, .0155, .0160, .0160 }, { 0, -.180, .0145, .0148, .0148 }, { .001, -.206, .0160, .0168, .0168 } });
            h.Draw(m, 12, 5, (u, w) => { double y = h.At(u, w)[1]; return Mix(ZWHITE, ZBLACK, Stripe(y / .030 + .10 * Math.Sin(w), .12) * Ease(-.198, -.186, y)); }); Leg(m, 0, 0, ZHOOF, y => ZBLACK, ZBLACK);
        }
        static void ZebraHead(Sculpt m)
        {
            var neck = new Hide(new[,] { { -.034, -.046, .040, .050, .074 }, { .010, .020, .046, .055, .072 }, { .055, .078, .041, .050, .060 }, { .105, .138, .034, .043, .050 }, { .150, .192, .030, .037, .042 }, { .178, .224, .026, .026, .030 } }); double Neck(double u) => Stripe(u * 1.42 + .25, .05);
            neck.Draw(m, 20, 9, (u, w) => Mix(ZWHITE, ZBLACK, Neck(u + .05 * Math.Sin(w * 2))));
            var head = new Hide(new[,] { { .162, .240, .018, .017, .024 }, { .182, .246, .034, .030, .044 }, { .222, .230, .037, .031, .046 }, { .262, .204, .031, .026, .037 }, { .300, .178, .026, .022, .027 }, { .335, .155, .0255, .022, .025 }, { .358, .140, .018, .015, .017 } });
            head.Draw(m, 22, 9, (u, w) => Mix(Mix(ZWHITE, ZBLACK, Stripe(u * 2.1 + .55 * Math.Abs(Math.Cos(w)) + .2, .22) * Ease(4.0, 3.2, u)), ZBLACK, Ease(3.9, 4.4, u))); Eyes(m, .0345, .236, .216, .0080); foreach (int s in new[] { -1, 1 }) Ball(m, .0165 * s, .156, .352, .0050, .0055, .0060, C(.09, .075, .07));
            Ears(m, C(.021, .272, .176), C(.26, 1, -.12), C(.40, 0, 1), .056, .0150, ZWHITE, C(.16, .13, .11));
            // the mane stands up like a brush and goes on with the stripes
            for (int k = 0; k < 84; k++) { double u = .35 + 4.5 * k / 83; int s = k % 2 == 0 ? 1 : -1; double[] p = neck.At(u, Math.PI / 2 - s * .10), g = neck.Out(u, Math.PI / 2); Lock(m, C(p[0], p[1] - .003, p[2]), Sculpt.Unit(C(s * .10, g[1] + .1, g[2] * .9)), Sculpt.Unit(C(s, .1, .1)), .046 + .006 * Sculpt.Dice(k, 181), .0095, Mix(ZWHITE, ZBLACK, Neck(u)), .92 + .16 * Sculpt.Dice(k, 182), 0, true); }
            for (int k = 0; k < 8; k++) { double x = (k % 4 - 1.5) * .005; Lock(m, C(x, .272, .184 + .003 * (k / 4)), Sculpt.Unit(C(x * 12, .75, .65)), Sculpt.Unit(C(x * 20, .3, 1)), .036, .0075, ZBLACK, 1 + Sculpt.Dice(k, 183), .2, true); }
        }
        static void ZebraTail(Sculpt m) => Tassel(m, .95, ZWHITE, BLACK, 1);

        // ---- impala: red above, pale on the flanks, white below, black lines on the rump
        static readonly double[] IRED = { .44, .165, .045 }, IPALE = { .66, .355, .150 }, IWHITE = { .88, .83, .74 };
        static readonly double[,] ILEG = { { .054, 0, .004 }, { .044, 0, .026 }, { -.030, .002, .034 }, { -.092, .003, .0255 }, { -.146, .003, .0190 }, { -.170, .005, .0200 }, { -.200, .002, .0152 }, { -.275, 0, .0138 }, { -.300, .001, .0168 }, { -.318, .003, .0157 }, { -.345, .008, .0215 } };
        static void ImpalaBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.262, .435, .022, .026, .030 }, { -.246, .432, .060, .060, .068 }, { -.196, .426, .086, .088, .092 }, { -.120, .418, .096, .090, .100 }, { -.020, .412, .099, .088, .106 }, { .070, .414, .096, .090, .106 }, { .140, .422, .087, .096, .102 }, { .195, .432, .070, .086, .090 }, { .232, .440, .046, .056, .060 }, { .254, .446, .026, .030, .034 } });
            h.Draw(m, 26, 5, (u, w) => { double s = Math.Sin(w), a = Math.Abs(Math.Cos(w)); var c = Mix(Mix(IRED, IPALE, Ease(.42, .22, s)), IWHITE, Ease(-.42, -.62, s)); return Mix(Mix(c, IWHITE, Ease(1.0, .6, u) * Ease(.95, .7, s)), ZBLACK, Ease(1.35, 1.0, u) * Ease(.13, .04, Math.Abs(a - .62)) * Ease(.2, .5, s) + Ease(.97, .995, s) * Ease(1.6, .9, u)); });
            for (int k = 0; k < 11; k++) { double x = (k % 4 - 1.5) * .006; Lock(m, C(x, .478 - .004 * (k / 4), -.250), Sculpt.Unit(C(x * 12, -1, -.40)), Sculpt.Unit(C(x * 20, .3, -1)), .094 + .014 * Sculpt.Dice(k, 185), .0090, k % 4 == 1 || k % 4 == 2 ? (k < 4 ? ZBLACK : IWHITE) : IWHITE, .88 + .2 * Sculpt.Dice(k, 186), .05, true); }
        }
        static void ImpalaNeck(Sculpt m)
        {
            var neck = new Hide(new[,] { { -.054, -.050, .043, .054, .070 }, { -.022, -.005, .046, .052, .066 }, { .012, .060, .037, .040, .052 }, { .038, .125, .030, .033, .041 }, { .058, .182, .028, .029, .034 }, { .070, .212, .022, .018, .022 } }); neck.Draw(m, 18, 4, (u, w) => Mix(Mix(IRED, IPALE, Ease(.35, .05, Math.Sin(w))), IWHITE, Ease(3.4, 4.3, u) * Ease(.45, .8, -Math.Sin(w))));
            var head = new Hide(new[,] { { .036, .230, .017, .015, .022 }, { .056, .238, .034, .027, .038 }, { .092, .232, .0375, .028, .040 }, { .130, .220, .029, .0225, .031 }, { .165, .208, .0225, .0185, .0235 }, { .192, .200, .0205, .0165, .0190 }, { .206, .196, .0125, .0110, .0120 } });
            head.Draw(m, 18, 4, (u, w) => { double s = Math.Sin(w); return Mix(Mix(Mix(IRED, IPALE, Ease(.5, .0, s)), IWHITE, Ease(.35, .8, -s)), IWHITE, .7 * Ease(4.3, 5.0, u) * Ease(.7, .3, s)); }); Ball(m, 0, .2025, .2045, .0125, .0088, .0080, NOSEY); Eyes(m, .0350, .241, .100, .0092); Ears(m, C(.026, .262, .050), C(.78, .80, -.22), C(.30, -.05, 1), .080, .0200, IPALE, C(.84, .72, .60));
            foreach (int s in new[] { -1, 1 }) { var p = Sculpt.Unit(C(.78 * s, .80, -.22)); Ball(m, .026 * s + p[0] * .075, .262 + p[1] * .075, .050 + p[2] * .075, .0050, .0070, .0036, ZBLACK); }
        }
        static void ImpalaHorns(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 }) { var at = new List<double[]>(); var wide = new List<double>(); for (int k = 0; k <= 16; k++) { double t = k / 16.0; at.Add(C((.018 + .046 * Math.Sin(Math.PI * Math.Min(1, t * 1.16)) + .012 * t) * s, .258 + .240 * t, .062 - .062 * Math.Sin(Math.PI * Math.Min(1, t * 1.05)) + .012 * t)); wide.Add(k == 16 ? .0014 : (.0108 - .0070 * t) * (t < .72 && k % 2 == 0 ? 1.13 : 1)); } m.Stick(at, wide, C(.060, .044, .034), t => 1 + .7 * t, 8); }
        }
        static void ImpalaLeg(Sculpt m) { Leg(m, 0, 0, ILEG, y => Mix(Mix(IPALE, IWHITE, Ease(-.12, -.22, y) * .35), IRED, Ease(-.10, .02, y) * .6), ZBLACK); }

        // ---- gazelle: small, a dark band along the flank, a striped face
        static readonly double[] GTAN = { .60, .315, .115 }, GWHITE = { .90, .86, .78 }, GBAND = { .105, .050, .024 };
        static readonly double[,] ZLEG = { { .174, 0, .0185 }, { .142, 0, .0150 }, { .112, .001, .0102 }, { .088, .002, .0078 }, { .076, .002, .0083 }, { .062, .001, .0062 }, { .032, 0, .0057 }, { .021, .001, .0070 }, { .013, .002, .0066 }, { 0, .004, .0092 } };
        static void GazelleBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.090, .176, .008, .010, .011 }, { -.083, .175, .021, .022, .025 }, { -.060, .172, .029, .030, .034 }, { -.025, .170, .0315, .030, .035 }, { .015, .170, .0315, .030, .036 }, { .045, .173, .028, .032, .036 }, { .068, .178, .021, .028, .030 }, { .084, .184, .011, .014, .015 } });
            h.Draw(m, 26, 4, (u, w) => { double s = Math.Sin(w); return Mix(Mix(Mix(GTAN, GWHITE, Ease(-.26, -.38, s)), GBAND, Ease(-.36, -.28, s) * Ease(.02, -.08, s) * Ease(1.4, 2.0, u) * Ease(6.2, 5.6, u)), GWHITE, Ease(1.2, .8, u) * Ease(.90, .65, s)); });
            foreach (int s in new[] { -1, 1 }) { double[] Shin(double y) => Mix(GWHITE, GTAN, Ease(-.2, .10, y)); Leg(m, .020 * s, .055, ZLEG, Shin, HOOF); Leg(m, .020 * s, -.055, ZLEG, Shin, HOOF); }
            for (int k = 0; k < 6; k++) Lock(m, C((k % 3 - 1) * .002, .188, -.086), Sculpt.Unit(C((k % 3 - 1) * .15, -1, -.35)), Sculpt.Unit(C((k % 3 - 1) * .4, .2, -1)), .034, .0032, GBAND, .6 + .5 * Sculpt.Dice(k, 187), .05, true);
        }
        static void GazelleNeck(Sculpt m)
        {
            var neck = new Hide(new[,] { { -.024, -.028, .016, .020, .027 }, { -.004, .002, .0165, .019, .025 }, { .016, .036, .0130, .0145, .0185 }, { .034, .066, .0110, .0125, .0150 }, { .046, .084, .0090, .0080, .0095 } }); neck.Draw(m, 16, 3, (u, w) => Mix(GTAN, GWHITE, Ease(.45, .8, -Math.Sin(w))));
            var head = new Hide(new[,] { { .036, .090, .007, .006, .009 }, { .045, .094, .0150, .0115, .0155 }, { .064, .091, .0165, .0120, .0165 }, { .085, .085, .0120, .0095, .0125 }, { .104, .079, .0092, .0078, .0092 }, { .118, .075, .0075, .0065, .0072 }, { .124, .073, .0045, .0040, .0045 } });
            head.Draw(m, 22, 5, (u, w) => { double s = Math.Sin(w); var c = Mix(GTAN, GWHITE, Math.Max(Ease(-.15, -.40, s), Ease(.24, .36, s) * Ease(.80, .66, s) * Ease(.9, 1.5, u))); return Mix(c, GBAND, Ease(.20, .10, Math.Abs(s - .06)) * Ease(2.2, 2.7, u) * Ease(5.0, 4.5, u)); });
            Ball(m, 0, .0755, .1232, .0052, .0038, .0034, NOSEY); Eyes(m, .0152, .0955, .067, .0048); Ears(m, C(.0100, .104, .046), C(.50, 1, -.32), C(.30, 0, 1), .038, .0100, GTAN, C(.86, .76, .64)); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0068 * s, .101, .056), C(.0090 * s, .124, .051), C(.0098 * s, .140, .055), C(.0096 * s, .153, .062) }, new[] { .0030, .0026, .0018, .0007 }, C(.060, .044, .034), t => 1 + .5 * t, 6);
        }
        static void GazelleHorns(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 }) { var at = new List<double[]>(); var wide = new List<double>(); for (int k = 0; k <= 14; k++) { double t = k / 14.0; at.Add(C((.0070 + .0125 * Math.Sin(Math.PI * Math.Min(1, t * 1.1))) * s, .100 + .104 * t, .057 - .026 * Math.Sin(Math.PI * t * .92) + .006 * t)); wide.Add(k == 14 ? .0008 : (.0053 - .0033 * t) * (t < .75 && k % 2 == 0 ? 1.14 : 1)); } m.Stick(at, wide, C(.060, .044, .034), t => 1 + .7 * t, 7); }
        }

        // ---- the roe and her fawn, on the same legs, necks and heads
        static readonly double[] RRED = { .43, .140, .045 }, RPALE = { .66, .40, .22 };
        static readonly double[,] RLEG = { { .054, 0, .004 }, { .044, 0, .021 }, { -.015, .002, .0265 }, { -.062, .002, .0190 }, { -.105, .002, .0145 }, { -.125, .004, .0155 }, { -.150, .001, .0115 }, { -.212, 0, .0104 }, { -.232, .001, .0126 }, { -.246, .003, .0118 }, { -.270, .007, .0172 } };
        static readonly double[,] RHIDE = { { -.176, .342, .018, .022, .024 }, { -.163, .338, .046, .048, .054 }, { -.122, .328, .064, .062, .070 }, { -.060, .318, .074, .062, .072 }, { .010, .314, .077, .062, .074 }, { .065, .317, .073, .066, .074 }, { .108, .326, .061, .066, .070 }, { .142, .336, .044, .050, .054 }, { .160, .342, .026, .030, .034 } };
        static void Roe(Sculpt m) { var h = new Hide(RHIDE); h.Draw(m, 20, 4, (u, w) => { double s = Math.Sin(w); return Mix(Mix(RRED, C(.30, .092, .032), Ease(.7, .97, s)), RPALE, Ease(.45, .85, -s)); }); }
        static void Fawn(Sculpt m)
        {
            var row = (double[,])RHIDE.Clone(); for (int k = 0; k < row.GetLength(0); k++) { row[k, 0] *= .94; row[k, 1] += .035; row[k, 2] *= .95; } var h = new Hide(row); h.Draw(m, 20, 4, (u, w) => { double s = Math.Sin(w); return Mix(Mix(C(.37, .105, .036), C(.26, .075, .028), Ease(.7, .97, s)), RPALE, Ease(.45, .85, -s)); });
            for (int line = 0; line < 3; line++) for (int k = 0; k < 8 - line % 2; k++) foreach (int s in new[] { -1, 1 })
            {
                double z = -.130 + .031 * k + .0155 * (line % 2) + .005 * (Sculpt.Dice(k, line + 191) - .5), a = .34 + .34 * line + .05 * (Sculpt.Dice(k, line + 194) - .5), low = 0, high = h.N - 1, w = s > 0 ? a : Math.PI - a; for (int q = 0; q < 22; q++) { double mid = (low + high) / 2; if (h.At(mid, w)[2] < z) low = mid; else high = mid; }
                Spot(m, h.At(low, w), h.Out(low, w), .0062 + .0016 * Sculpt.Dice(k, line + 197), 1.25, C(.90, .84, .72));
            }
        }
        // a round mark that lies on a hide, a little longer along the animal
        static void Spot(Sculpt m, double[] p, double[] g, double r, double longer, double[] c)
        {
            var side = Sculpt.Unit(Rounding.Cross(g, C(0, 0, 1))); var along = Rounding.Cross(side, g); int mid = m.Corner(C(p[0] + g[0] * .0016, p[1] + g[1] * .0016, p[2] + g[2] * .0016), g, c), from = m.Count; const int N = 9;
            for (int k = 0; k < N; k++) { double w = 2 * Math.PI * k / N, x = Math.Cos(w) * r, z = Math.Sin(w) * r * longer; m.Corner(C(p[0] + side[0] * x + along[0] * z + g[0] * .0004, p[1] + side[1] * x + along[1] * z + g[1] * .0004, p[2] + side[2] * x + along[2] * z + g[2] * .0004), g, c, .92); } for (int k = 0; k < N; k++) m.Face(mid, from + k, from + (k + 1) % N);
        }
        static void RoeNeck(Sculpt m)
        {
            var h = new Hide(new[,] { { -.006, -.042, .038, .046, .056 }, { -.002, .010, .035, .038, .048 }, { 0, .080, .0280, .029, .036 }, { .002, .150, .0245, .0255, .030 }, { .004, .215, .0240, .0245, .0265 }, { .008, .254, .0200, .0195, .0205 } });
            h.Draw(m, 16, 5, (u, w) => { double front = -Math.Sin(w); return Mix(Mix(RRED, RPALE, .55 * Ease(.5, .95, front)), C(.86, .77, .64), Ease(.3, .6, front) * Ease(3.35, 3.6, u) * Ease(4.25, 4.0, u)); });
        }
        static void RoeHead(Sculpt m)
        {
            var h = new Hide(new[,] { { -.030, .004, .014, .013, .018 }, { -.012, .008, .030, .024, .032 }, { .020, .006, .0335, .0255, .034 }, { .052, .000, .0265, .0205, .027 }, { .082, -.006, .0210, .0170, .0215 }, { .108, -.009, .0185, .0150, .0175 }, { .124, -.011, .0115, .0095, .0105 } });
            h.Draw(m, 18, 5, (u, w) => { double s = Math.Sin(w); return Mix(Mix(RRED, C(.86, .79, .69), Math.Max(Ease(.45, .8, -s), Ease(4.7, 5.1, u) * Ease(.4, .0, s))), C(.040, .028, .024), Ease(4.0, 4.25, u) * Ease(4.75, 4.5, u) * Ease(-.55, -.3, s)); });
            Ball(m, 0, -.0030, .1220, .0125, .0090, .0080, NOSEY); Eyes(m, .0310, .0135, .030, .0086); Ears(m, C(.021, .023, -.010), C(.72, .92, -.12), C(.30, 0, 1), .076, .0205, C(.33, .105, .040), C(.78, .66, .54));
        }
        static void RoeLeg(Sculpt m) => Leg(m, 0, 0, RLEG, y => Mix(C(.27, .088, .040), RRED, Ease(-.17, -.02, y)), HOOF);
    }
}
