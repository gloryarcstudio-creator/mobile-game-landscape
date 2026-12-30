// Step U986: what the small beasts of the warm lands sit on, hide in and drink from. On the page: a post with a plank and green balls (the chameleon's tree, the leopard's thorn tree), orange balls on sticks
// (the sunbirds' shrub), five spikes (the serval's grass) and bare sticks (the drongo's and the pied kingfisher's perches). Here: umbrella acacias with forked trunks and flat crowns, lion's tail with whorls of
// orange flowers, a tuft of the golden grass, dead twigs. The boughs, flowers and tips are where they were, so feet and bills still find them.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] THORNBARK = { .235, .140, .075 }, THORNLEAF = { .150, .330, .055 }, DRYTWIG = { .300, .225, .150 };

        // a bough: through these points, so thick at each, its bark in long furrows
        static void Limb(Sculpt m, double[][] at, double[] wide, double[] c, int seed, int sides = 8)
        {
            if (Leafage.Twigs is Greenery g) { g.Wood(at, wide, c, sides + 1, seed, t => .92 + .10 * t, null, wide[0] > .03 ? 1.6 : 2.6); return; }      // step U1118
            // rounded between its points, or it breaks like a stick
            var p = new List<double[]>(); var w = new List<double>(); int n = at.Length;
            for (int k = 0; k + 1 < n; k++) for (int q = 0; q < 3; q++)
            {
                double t = q / 3.0; double[] a = at[Math.Max(0, k - 1)], b = at[k], d = at[k + 1], e = at[Math.Min(n - 1, k + 2)], o = new double[3];
                for (int i = 0; i < 3; i++) o[i] = .5 * (2 * b[i] + (d[i] - a[i]) * t + (2 * a[i] - 5 * b[i] + 4 * d[i] - e[i]) * t * t + (3 * b[i] - a[i] - 3 * d[i] + e[i]) * t * t * t); p.Add(o); w.Add((wide[k] + (wide[k + 1] - wide[k]) * t) * (1 + .07 * (Sculpt.Dice(p.Count, seed) - .5)));
            }
            p.Add(at[n - 1]); w.Add(wide[n - 1]); m.Stick(p, w, c, t => .82 + .20 * Math.Sin(t * 29 + seed) * Math.Sin(t * 11), sides);
        }

        // the flat crown of an acacia: wide low cushions of small leaves, the upper ones lighter
        static void Umbrella(Sculpt m, IEnumerable<(double x, double y, double z, double wide, double high)> pads, int seed)
        {
            // step U1118: with sprigs the size of an acacia's, on a flat dark heart, which belongs to the leaves (step U1179): right before the lens of a walk the sprigs went and a heap of dark cushions stayed
            if (Leafage.Twigs is Greenery g) { var hearts = new Sculpt(g.Pos, g.Nor, g.Col, g.Tri); foreach (var (x, y, z, wide, high) in pads) { seed++; double deep = wide * (.86 + .2 * Sculpt.Dice(seed, 3)), k = .84 + .32 * Sculpt.Dice(seed, 7); int from = hearts.Count; Orb(hearts, C(x, y - high * .10, z), wide * .80, high * .55, deep * .80, t => Lit(THORNLEAF, .30 + .10 * t), 11, 6); for (int q = from; q < hearts.Count; q++) g.Hearts.Add(q); g.Cushion(C(x, y, z), C(wide, high, deep), Math.Min(.085, .030 + wide * .24), seed, Lit(THORNLEAF, .62 * k), Lit(C(.215, .420, .065), k)); } return; }
            foreach (var (x, y, z, wide, high) in pads) { seed++; Crowns.Clump(m, C(x, y, z), C(wide, high, wide * (.86 + .2 * Sculpt.Dice(seed, 3))), Lit(THORNLEAF, .84 + .32 * Sculpt.Dice(seed, 7)), seed); }
        }

        // blades of dry grass round a foot
        static void Skirt(Sculpt m, double x, double z, double far, double high, int blades, int seed)
        {
            for (int k = 0; k < blades; k++)
            {
                double own = Sculpt.Dice(k, seed), w = 2.4 * k + seed, co = Math.Cos(w), si = Math.Sin(w), r = far * (.45 + .55 * own), h = high * (.7 + .6 * Sculpt.Dice(k, seed + 1)), lean = h * .55, s = .0075; var foot = C(.20, .24, .05); var tip = Mix(C(.62, .50, .16), C(.34, .42, .10), own);
                double[] At(double up, double t, double b) => C(x + co * (r + lean * t) - si * b, up, z + si * (r + lean * t) + co * b); var g = Sculpt.Unit(C(co * .5, 1, si * .5));
                int a = m.Corner(At(-.01, 0, -s), g, foot, .8), b0 = m.Corner(At(-.01, 0, s), g, foot, .8), p = m.Corner(At(h * .6, .34, -s * .8), g, Mix(foot, tip, .7), 1), q = m.Corner(At(h * .6, .34, s * .8), g, Mix(foot, tip, .7), 1.06), e = m.Corner(At(h, 1, 0), g, tip, 1.1); m.Face(a, b0, p); m.Face(b0, q, p); m.Face(p, q, e);
            }
        }

        // the chameleon walks from .06 to .3 along the bough that leaves to the right, its feet at .465
        static void ChameleonTree(Sculpt m)
        {
            Limb(m, new[] { C(.020, -.030, .006), C(.008, .120, -.004), C(-.020, .270, .004), C(-.030, .420, -.006), C(-.062, .560, .004), C(-.080, .690, .010) }, new[] { .040, .030, .026, .022, .017, .010 }, THORNBARK, 11, 10);
            foreach (double w in new[] { .5, 2.5, 4.4 }) Wooden(m, new[] { C(.016 + .010 * Math.Cos(w), .060, .010 * Math.Sin(w)), C(.018 + .048 * Math.Cos(w), .008, .046 * Math.Sin(w)), C(.020 + .085 * Math.Cos(w), -.020, .080 * Math.Sin(w)) }, new[] { .020, .015, .006 }, THORNBARK, t => .82 + .1 * t, 6);
            Limb(m, new[] { C(-.020, .290, .002), C(.012, .372, .004), C(.062, .428, .002), C(.150, .441, .004), C(.240, .447, -.002), C(.330, .453, .004), C(.415, .470, -.004) }, new[] { .015, .018, .0175, .0165, .0150, .0120, .0050 }, THORNBARK, 13, 9);
            Limb(m, new[] { C(.325, .452, .003), C(.352, .478, .030), C(.392, .498, .046) }, new[] { .0080, .0060, .0030 }, THORNBARK, 17, 6);
            Limb(m, new[] { C(-.028, .430, -.004), C(-.004, .560, -.050), C(.020, .660, -.085) }, new[] { .015, .012, .007 }, THORNBARK, 19, 7); Limb(m, new[] { C(-.045, .500, 0), C(-.110, .590, .055), C(-.170, .668, .080) }, new[] { .014, .010, .006 }, THORNBARK, 23, 7);
            for (int k = 0; k < 9; k++) { double t = Sculpt.Dice(k, 31), w = 2.4 * k; bool fork = k % 2 == 1; double[] at = fork ? C(.352 + .042 * t, .480 + .020 * t, .030 + .018 * t) : C(.350 + .066 * t, .458 + .012 * t, .002); Crowns.Blade(m, at, Sculpt.Unit(C(Math.Cos(w) + .5, .30, Math.Sin(w))), C(0, 1, 0), .042, Lit(THORNLEAF, .9 + .4 * t), 1); }
            // step U1003: round from above, a dome of cushions; six flat ones lay in a square
            var crown = new List<(double, double, double, double, double)> { (-.100, .742, 0, .150, .052), (-.110, .790, .004, .105, .040) }; for (int k = 0; k < 7; k++) { double w = 2 * Math.PI * (k + .3 * Sculpt.Dice(k, 57)) / 7, r = .150 + .022 * Sculpt.Dice(k, 58); crown.Add((-.100 + Math.Cos(w) * r, .706 + .016 * Sculpt.Dice(k, 59), Math.Sin(w) * r, .082 + .016 * Sculpt.Dice(k, 60), .034)); } Umbrella(m, crown, 40);
            Skirt(m, .02, 0, .085, .110, 26, 51);
        }

        // the leopard lies along the bough on the right, .5 high; the crown is where it was, over the other side
        static void LeopardTree(Sculpt m)
        {
            Limb(m, new[] { C(.050, -.060, .020), C(.020, .150, -.010), C(-.020, .330, .010), C(-.010, .500, 0), C(-.060, .680, .005), C(-.150, .840, -.005), C(-.300, 1.020, .004), C(-.400, 1.170, 0) }, new[] { .108, .080, .070, .066, .052, .044, .034, .020 }, THORNBARK, 61, 13);
            foreach (double w in new[] { .3, 1.7, 2.9, 4.1, 5.3 }) Wooden(m, new[] { C(.03 + .03 * Math.Cos(w), .130, .03 * Math.Sin(w)), C(.04 + .11 * Math.Cos(w), .015, .11 * Math.Sin(w)), C(.05 + .20 * Math.Cos(w), -.050, .19 * Math.Sin(w)) }, new[] { .042, .034, .012 }, THORNBARK, t => .80 + .12 * t, 7);
            Limb(m, new[] { C(-.015, .380, .004), C(.060, .462, .002), C(.200, .496, .004), C(.400, .504, -.004), C(.600, .500, .004), C(.780, .506, 0), C(.900, .540, -.010) }, new[] { .050, .056, .052, .046, .039, .030, .011 }, THORNBARK, 67, 11);
            Limb(m, new[] { C(.740, .505, 0), C(.830, .545, .060), C(.930, .600, .100) }, new[] { .020, .014, .006 }, THORNBARK, 71, 7);
            Limb(m, new[] { C(-.030, .600, .003), C(-.050, .780, .100), C(-.130, .960, .200), C(-.230, 1.110, .260) }, new[] { .044, .034, .024, .012 }, THORNBARK, 73, 9); Limb(m, new[] { C(-.120, .800, 0), C(-.330, .930, -.080), C(-.560, 1.060, -.170), C(-.700, 1.130, -.215) }, new[] { .036, .027, .019, .010 }, THORNBARK, 79, 8);
            Limb(m, new[] { C(-.050, .640, 0), C(-.030, .800, -.020), C(-.015, .960, -.010) }, new[] { .032, .022, .010 }, THORNBARK, 83, 8); Limb(m, new[] { C(-.200, .900, 0), C(-.420, 1.010, .070), C(-.640, 1.130, .150) }, new[] { .028, .020, .010 }, THORNBARK, 87, 8);
            Umbrella(m, new[] { (-.480, 1.225, .000, .300, .070), (-.250, 1.165, .230, .215, .055), (-.720, 1.170, -.210, .210, .055), (-.690, 1.180, .160, .200, .055), (-.300, 1.185, -.180, .200, .052), (-.020, 1.015, .000, .150, .046), (-.480, 1.275, .020, .190, .045) }, 90);
            for (int k = 0; k < 10; k++) { double t = Sculpt.Dice(k, 101), w = 2.4 * k; Crowns.Blade(m, k % 2 == 0 ? C(.820 + .080 * t, .520 + .020 * t, -.008) : C(.840 + .090 * t, .552 + .048 * t, .064 + .036 * t), Sculpt.Unit(C(Math.Cos(w) + .4, .3, Math.Sin(w))), C(0, 1, 0), .085, Lit(THORNLEAF, .9 + .4 * t), 1); }
            Skirt(m, .04, 0, .20, .20, 34, 107);
        }

        // lion's tail: each stalk leans as it did; at the page's heights sit whorls of curved orange flowers over a pair of leaves. Their middles: Core/Sunbirds
        static readonly (double x, double z, double high, double[] at)[] STALKS =
        {
            (0, 0, .500, new[] { .275, .478 }), (.004, .265, .600, new[] { .336, .460, .584 }), (-.219, .075, .710, new[] { .397, .690 }), (-.151, -.201, .525, new[] { .293, .401, .509 }), (.127, -.180, .635, new[] { .354, .615 }),
        };
        static void LionsTail(Sculpt m)
        {
            var stem = C(.13, .20, .055); var leaf = C(.085, .230, .045);
            for (int s = 0; s < STALKS.Length; s++)
            {
                var (tx, tz, high, at) = STALKS[s]; double bx = s == 0 ? 0 : tx * .635, bz = s == 0 ? 0 : tz * .532;      // the page's stalks begin so far out and lean on
                double[] P(double y) { double t = y / high; return C(bx + (tx - bx) * t, y, bz + (tz - bz) * t); }
                m.Stick(new[] { P(-.02), P(high * .35), P(high * .7), P(high + .01) }, new[] { .0095, .0085, .0070, .0045 }, stem, t => .85 + .25 * t, 7);
                for (int k = 0; k < at.Length; k++)
                {
                    double[] o = P(at[k]); double big = k == at.Length - 1 ? .86 : 1; Orb(m, C(o[0], o[1] - .006, o[2]), .017 * big, .014 * big, .017 * big, y => Lit(C(.16, .20, .05), .8 + .3 * y), 9, 5);
                    for (int q = 0; q < 15; q++)
                    {
                        // a flower: a bent tube, pale at its foot, its hood pointing up and out
                        double w = 2.4 * q + s + k, up = -.15 + .95 * ((q * .618) % 1), co = Math.Cos(w), si = Math.Sin(w), f = big * (.92 + .2 * Sculpt.Dice(q, s * 7 + k)); double[] g = Sculpt.Unit(C(co, up, si)), a = C(o[0] + g[0] * .013 * f, o[1] + g[1] * .011 * f, o[2] + g[2] * .013 * f), b = C(o[0] + co * .030 * f, o[1] + (.004 + .020 * up) * f, o[2] + si * .030 * f), e = C(o[0] + co * .038 * f, o[1] + (.022 + .024 * up) * f, o[2] + si * .038 * f);
                        var red = q % 3 == 0 ? C(.86, .250, .015) : C(.84, .170, .010); int from = m.Count; m.Stick(new[] { a, b, e }, new[] { .0036 * f, .0052 * f, .0024 * f }, red, t => .80 + .45 * t, 5);
                    }
                    for (int q = 0; q < 2; q++) for (int e = -1; e <= 1; e += 2)
                    {
                        double w = s * 1.1 + k * 1.57 + q * 1.35, co = Math.Cos(w) * e, si = Math.Sin(w) * e, y = o[1] - .034 - .008 * q; double[] foot = P(y); Lance(m, foot, C(co, .10, si), .062 - .014 * q, .0105, Lit(leaf, .92 + .3 * Sculpt.Dice(q + 2 * k, s)));
                    }
                }
                for (int q = 0; q < 6; q++) { double w = s + q * 1.9; Lance(m, P(.03 + q * .032), C(Math.Cos(w), .45, Math.Sin(w)), .085 - .005 * q, .014, Lit(leaf, .80 + .3 * Sculpt.Dice(q, s + 9))); }
            }
        }
        // a narrow leaf that bows down toward its tip
        static void Lance(Sculpt m, double[] foot, double[] way, double length, double wide, double[] c)
        {
            var d = Sculpt.Unit(way); var side = Sculpt.Unit(C(-d[2], 0, d[0])); int was = -1; double[] At(double t) => C(foot[0] + d[0] * length * t, foot[1] + d[1] * length * t - length * .42 * t * t, foot[2] + d[2] * length * t);
            for (int k = 0; k <= 3; k++) { double t = k / 3.0, w = wide * (k == 0 ? .35 : k == 1 ? 1 : k == 2 ? .8 : .08); var p = At(t); double[] N(double s) => Sculpt.Unit(C(side[0] * s, 1, side[2] * s)); int a = m.Corner(C(p[0] + side[0] * w, p[1] + w * .3, p[2] + side[2] * w), N(-.4), c, .85 + .3 * t); m.Corner(C(p[0] - side[0] * w, p[1] + w * .3, p[2] - side[2] * w), N(.4), c, .95 + .3 * t); if (was >= 0) { m.Face(was, was + 1, a); m.Face(was + 1, a + 1, a); } was = a; }
        }

        // the serval waits in tufts of the golden grass (Core/Undergrowth): two of them grown into one, as high as the page's spikes were
        static void ServalGrass(Sculpt m)
        {
            for (int q = 0; q < 2; q++)
            {
                var o = Undergrowth.Model(Undergrowth.OATS, q); double k = q == 0 ? 1.18 : .98, r = .70 * k, x = q == 0 ? -.016 : .030, z = q == 0 ? .008 : -.018; int from = m.Count;
                for (int i = 0; i < o.Count; i++) m.Corner(C(o.Pos[i * 3] * r + x, o.Pos[i * 3 + 1] * k, o.Pos[i * 3 + 2] * r + z), C(o.Nor[i * 3], o.Nor[i * 3 + 1], o.Nor[i * 3 + 2]), C(o.Col[i * 3], o.Col[i * 3 + 1], o.Col[i * 3 + 2]));
                for (int i = 0; i < o.Tri.Count; i += 3) m.Face(from + o.Tri[i], from + o.Tri[i + 1], from + o.Tri[i + 2]);
            }
        }

        // a dead sapling, bleached by the sun: the drongo sits on its tip, .5 high
        static void DrongoTwig(Sculpt m)
        {
            Limb(m, new[] { C(.004, -.020, 0), C(-.006, .110, .006), C(.008, .230, -.004), C(-.004, .360, .004), C(.004, .450, 0), C(0, .500, 0) }, new[] { .0200, .0150, .0130, .0105, .0085, .0060 }, DRYTWIG, 121, 8);
            Limb(m, new[] { C(.004, .285, -.002), C(.045, .335, .004), C(.085, .372, -.004), C(.118, .418, .002) }, new[] { .0085, .0070, .0052, .0022 }, DRYTWIG, 123, 6); Limb(m, new[] { C(.082, .370, -.003), C(.112, .372, -.024), C(.135, .385, -.040) }, new[] { .0040, .0030, .0014 }, DRYTWIG, 127, 5);
            Limb(m, new[] { C(-.002, .390, .003), C(.004, .425, .034), C(-.006, .478, .066) }, new[] { .0065, .0050, .0018 }, DRYTWIG, 129, 6); Limb(m, new[] { C(.002, .190, 0), C(-.040, .235, -.024), C(-.066, .292, -.030) }, new[] { .0070, .0050, .0018 }, DRYTWIG, 131, 6);
            foreach (double w in new[] { .8, 2.9, 5.0 }) Wooden(m, new[] { C(.006 * Math.Cos(w), .030, .006 * Math.Sin(w)), C(.030 * Math.Cos(w), .004, .030 * Math.Sin(w)), C(.050 * Math.Cos(w), -.012, .050 * Math.Sin(w)) }, new[] { .0110, .0080, .0030 }, DRYTWIG, t => .8, 5); Skirt(m, 0, 0, .045, .075, 14, 133);
        }

        // the pied kingfisher looks for fish from a twig that stands in the shallows between a few leaves of reed; its tip is .36 high
        static void KingfisherReed(Sculpt m)
        {
            Limb(m, new[] { C(.003, -.030, 0), C(-.004, .080, .004), C(.004, .190, -.002), C(-.002, .290, .002), C(0, .360, 0) }, new[] { .0115, .0095, .0082, .0068, .0050 }, DRYTWIG, 141, 7); Limb(m, new[] { C(.002, .165, 0), C(-.028, .200, .004), C(-.062, .238, -.002) }, new[] { .0055, .0042, .0016 }, DRYTWIG, 143, 5);
            for (int k = 0; k < 9; k++)
            {
                double w = 2.4 * k + .6, own = Sculpt.Dice(k, 147), co = Math.Cos(w), si = Math.Sin(w), r = .014 + .026 * own, h = .100 + .080 * Sculpt.Dice(k, 149), s = .0052, lean = h * (.18 + .3 * own); var foot = C(.055, .130, .030); var tip = Mix(C(.16, .34, .06), C(.40, .42, .10), own); int was = -1;
                for (int q = 0; q <= 3; q++) { double t = q / 3.0, u = r + lean * t * t, b = s * (q == 3 ? .1 : 1 - .25 * t); var g = Sculpt.Unit(C(co * .7, .7, si * .7)); int a = m.Corner(C(co * u - si * b, h * t - .02, si * u + co * b), g, Mix(foot, tip, t), 1); m.Corner(C(co * u + si * b, h * t - .02, si * u - co * b), g, Mix(foot, tip, t), 1.08); if (was >= 0) { m.Face(was, was + 1, a); m.Face(was + 1, a + 1, a); } was = a; }
            }
        }
    }
}
