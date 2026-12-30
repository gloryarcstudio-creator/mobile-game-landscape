// Step U1168: the owl flies. In the page it sat in the air with its wings folded and only grew thinner and broader; the mother of the owlets flapped a pair of wings and sat between them. Now both lie flat in the air,
// the round face looking ahead, the feet drawn up, the tail spread, and beat two broad barred wings (Runtime/HenView). The sitting owl's head is feathered at the back as well, where there was a pit.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] OWLBROWN = { .400, .255, .130 }, OWLDARK = { .185, .110, .056 }, OWLPALE = { .78, .64, .43 }, OWLFACE = { .86, .75, .54 };
        // how far the head is from its place on the sitting owl while it flies; where the right wing is hinged (x outwards, z ahead), the left one is its picture in a mirror
        public static readonly double[] OWLHEAD = { 0, -.066, .110 }, OWLWING = { .038, .118, .052 };
        static double[] OwlCoat(double u, double w) { double s = Math.Sin(w); var c = Mix(OWLBROWN, OWLPALE, Ease(.05, .45, -s)); return Sculpt.Dice(Math.Round(u * 4), Math.Round(w * 5)) > .66 ? Mix(c, OWLDARK, .8) : c; }

        static void OwlTrunk(Sculpt m)
        {
            var h = new Hide(new[,] { { -.006, -.008, .034, .034, .036 }, { -.004, .018, .0620, .058, .060 }, { .000, .070, .0745, .070, .071 }, { .000, .115, .0690, .066, .067 }, { .000, .150, .0540, .054, .053 }, { .000, .172, .046, .046, .044 } });
            h.Draw(m, 18, 2, OwlCoat); Tiles(m, h, .4, 4.9, 0, 2 * Math.PI, 10, 15, OwlCoat, (u, w) => Lit(OwlCoat(u, w), 1.25), 1.9, .08, 1021);
        }
        static void OwlFace(Sculpt m)
        {
            var h = new Hide(new[,] { { -.056, .200, .018, .018, .018 }, { -.042, .200, .0440, .042, .042 }, { -.006, .200, .0590, .055, .055 }, { .022, .199, .0540, .050, .050 }, { .038, .198, .0400, .038, .038 }, { .046, .197, .0200, .020, .020 } });
            double[] Coat(double u, double w) => u > 2.75 ? OWLFACE : OwlCoat(u, w); h.Draw(m, 20, 3, Coat); Tiles(m, h, .4, 2.7, 0, 2 * Math.PI, 5, 15, OwlCoat, (u, w) => Lit(OwlCoat(u, w), 1.25), 1.9, .08, 1023);
            // the crown of the back of the head, feathers from its middle outwards
            for (int ring = 0; ring < 3; ring++) for (int k = 0; k < 9 + 3 * ring; k++)
            {
                double w = 2 * Math.PI * (k + .5 * ring) / (9 + 3 * ring), r = .004 + .011 * ring; var d = C(Math.Cos(w), Math.Sin(w), 0); Lock(m, C(d[0] * r, .200 + d[1] * r, -.0590 + .0030 * ring * ring), Sculpt.Unit(C(d[0], d[1], .10 + .22 * ring)), C(0, 0, -1), .024, .0085, Sculpt.Dice(k, 1031 + ring) > .6 ? OWLDARK : OWLBROWN, .9 + .4 * Sculpt.Dice(k, 1034 + ring), .10, true);
            }
            foreach (int s in new[] { -1, 1 })
            {
                // the rays of the face about each eye, darker at its rim, a pale stroke and a dark brow between them, a tuft over each
                for (int ring = 0; ring < 2; ring++) for (int k = 0; k < 20; k++) { double a = 2 * Math.PI * (k + .5 * ring) / 20; var d = C(Math.Cos(a), Math.Sin(a), -.42 - .25 * ring); double far = .010 + .012 * ring; Lock(m, C(.0235 * s + d[0] * far, .203 + d[1] * far, .0440 - .0050 * ring), Sculpt.Unit(d), C(0, 0, 1), .019, .0044, ring == 0 ? (k % 2 == 0 ? OWLFACE : C(.66, .52, .33)) : Mix(OWLFACE, OWLBROWN, .55 + .25 * (k % 2)), 1.02, .02); }
                for (int k = 0; k < 6; k++) Lock(m, C(.004 * s + .0060 * k * s, .216 + .0050 * k, .046 - .0032 * k), Sculpt.Unit(C(s * .85, .60, -.35)), C(0, .2, 1), .022, .0042, k < 2 ? C(.86, .80, .66) : OWLDARK, 1.2, 0, true);
                for (int k = 0; k < 7; k++) Lock(m, C((.030 + .0024 * (k - 3)) * s, .240 - .0010 * Math.Abs(k - 3), .002 + .002 * (k % 2)), Sculpt.Unit(C(s * (.30 + .07 * (k - 3)), 1, -.05)), C(0, 0, 1), .044 - .004 * Math.Abs(k - 3), .0056, k % 2 == 0 ? OWLDARK : OWLBROWN, 1.1, 0, true);
            }
            m.Stick(new[] { C(0, .198, .045), C(0, .190, .057), C(0, .178, .056) }, new[] { .0072, .0056, .0010 }, C(.60, .38, .07), t => 1 - .3 * t, 7);
        }
        static void Owl(Sculpt m)
        {
            OwlTrunk(m); OwlFace(m); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 6; k++)
            {
                double t = k / 5.0; var at = Fowl.Bow(C((.070 - .014 * t) * s, .136, .022 - .040 * t), C((.083 - .012 * t) * s, .078, .010 - .046 * t), C((.054 - .012 * t) * s, .002 + .010 * t, -.022 - .030 * t), 5); var g = Sculpt.Unit(C(s, 0, .30 - .9 * t)); var way = Sculpt.Unit(Rounding.Cross(g, C(0, -1, 0))); if (Rounding.Dot(Rounding.Cross(way, C(0, -1, 0)), g) < 0) way = C(-way[0], -way[1], -way[2]);
                Quill(m, at, way, .0135, u => Math.Sin(u * 20 + k) > .45 ? C(.62, .46, .27) : C(.290, .180, .090), .8, 1.15, false);
            }
            foreach (int s in new[] { -1, 1 }) for (int k = -1; k <= 1; k++) m.Stick(new[] { C(.024 * s, .002, .036), C((.024 + .008 * k) * s, -.006, .054), C((.024 + .009 * k) * s, -.013, .060) }, new[] { .0074, .0052, .0010 }, C(.52, .40, .24), t => 1 - .6 * t, 5);
        }

        // in the air: the trunk lies, the face looks on
        static void OwlFlying(Sculpt m)
        {
            var on = Sculpt.Unit(C(0, .22, 1)); Posed(m, C(0, .108 - .085 * on[1], -.004 - .085 * on[2]), on, C(0, -1, .22), OwlTrunk); Placed(m, OwlFace, 1, OWLHEAD[0], OWLHEAD[1], OWLHEAD[2]);
            // the short tail, a fan of ten; the feet drawn up under it
            for (int layer = 0; layer < 2; layer++) for (int k = 0; k < 10; k++)
            {
                double e = (k - 4.5) / 4.5, a = .62 * e; var o = C(.018 * e, .098 - .004 * layer - .006 * e * e, -.062); var d = C(Math.Sin(a), -.06, -Math.Cos(a)); double l = .092 - .010 * Math.Abs(e) - .022 * layer; Quill(m, new[] { o, Plus(o, d, l * .35), Plus(o, d, l * .7), Plus(o, d, l) }, C(Math.Cos(a), 0, Math.Sin(a)), .0135, u => Math.Sin(u * 17 + 1) > .25 ? C(.66, .50, .30) : C(.290, .180, .090), .9);
            }
            foreach (int s in new[] { -1, 1 }) { Orb(m, C(.021 * s, .052, -.040), .0130, .0115, .0220, y => Mix(OWLPALE, OWLBROWN, .3), 10, 6); for (int k = -1; k <= 1; k++) m.Stick(new[] { C(.021 * s, .047, -.056), C((.021 + .006 * k) * s, .040, -.070), C((.021 + .006 * k) * s, .032, -.072) }, new[] { .0052, .0036, .0008 }, C(.52, .40, .24), t => 1 - .6 * t, 5); }
        }
        // the right wing, spread: broad, round at its end, its long feathers barred, three rows of small ones over them
        static void OwlWing(Sculpt m)
        {
            double[] Arm(double t) => C(-.010 + .205 * t, .012 * Math.Sin(Math.PI * t), .034 * Math.Sin(Math.PI * Math.Min(1, t * 1.10)) - .010 * t); double[] Way(double a) => C(Math.Sin(a), 0, -Math.Cos(a));
            for (int k = 0; k < 17; k++)
            {
                double t = k / 16.0, a = -.06 + 1.36 * Math.Pow(t, 1.9), l = .118 + .038 * Math.Sin(Math.PI * Math.Min(1, .10 + .86 * t)) - .030 * Ease(.86, 1, t); var o = Plus(Arm(t), C(0, 1, 0), -.0006 * k); var d = Way(a); int n = k;
                Quill(m, new[] { o, Plus(o, d, l * .30), Plus(Plus(o, d, l * .65), C(0, 1, 0), .001), Plus(Plus(o, d, l), C(0, 1, 0), .009 * t) }, C(-d[2], 0, d[0]), .0150, u => Math.Sin(u * 21 + n * .35) > .30 ? C(.70, .54, .33) : C(.290, .180, .090), .95);
            }
            for (int row = 0; row < 3; row++) for (int k = 0; k < 14; k++)
            {
                double t = (k + .5 * (row % 2)) / 14, a = -.05 + 1.10 * Math.Pow(t, 1.9), l = .066 - .015 * row; var o = Plus(Arm(t), C(0, 1, 0), .0035 + .0024 * row); var d = Way(a); bool dark = Sculpt.Dice(k, 1041 + row) > .62; Quill(m, new[] { o, Plus(o, d, l * .5), Plus(Plus(o, d, l), C(0, 1, 0), -.002) }, C(-d[2], 0, d[0]), .0140, u => u > .82 ? OWLPALE : dark ? OWLDARK : OWLBROWN, 1.0);
            }
            m.Stick(new[] { Plus(Arm(0), C(1, 0, 0), -.012), Arm(.05), Arm(.35), Arm(.7), Arm(1) }, new[] { .0165, .0155, .0120, .0085, .0034 }, OWLBROWN, t => 1, 9);
        }
    }
}
