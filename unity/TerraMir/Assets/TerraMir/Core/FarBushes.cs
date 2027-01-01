// Step U1001: the bushes of the snow and of the jungle. In the snow stood the bush of the meadow under one great smooth cap, with red berries on dark green, like something for a feast; in the jungle, where most of the
// bushes are, the very bush of the first valley. In the snow it is a blueberry now: brown twigs that come up through the snow, small leaves with a blue bloom, cushions of snow on the boughs and dark blue berries in
// bunches under it. In the jungle it is cacao: leaning trunks, long glossy leaves that hang, the young ones copper, and ribbed pods, yellow, orange and wine red, on the wood itself.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class LandBushes
    {
        static readonly double[] BLUE = Evening.Lin(0x3a58b4), INDIGO = Evening.Lin(0x283a86), BLOOM = Evening.Lin(0x86a4e2), FROST = Evening.Lin(0x86b58c), COLD = Evening.Lin(0x44805f), NIGHT = Evening.Lin(0x24493f), TWIG = Evening.Lin(0x8a5440), SNOW_TOP = { .90, .94, .98 }, SNOW_EDGE = { .64, .74, .87 };
        static readonly double[] GLOSS = Evening.Lin(0x4f9a38), LUSH = Evening.Lin(0x7dbb45), UNDER = Evening.Lin(0x2c6330), COPPER = Evening.Lin(0xc9764a), TRUNK = Evening.Lin(0x7c5a41); static readonly double[][] PODS = { Evening.Lin(0xf2b325), Evening.Lin(0xe9852a), Evening.Lin(0xb23c38), Evening.Lin(0xd9c43a) };

        static void Blueberry(Sculpt m, bool ripe, bool far, Barks.Coat cards, Sprigs.Fruit fruit)
        {
            Within(m, far ? null : cards, .19, .15, .19, Mixed(NIGHT, COLD, .45), far, .085, .030); int boughs = far ? 10 : 15;
            for (int k = 0; k < boughs; k++)
            {
                bool tall = k < 5; double w = 2.4 * k + .5 * Sculpt.Dice(k, 31), lean = tall ? .05 + .025 * k : .22 + .10 * Sculpt.Dice(k, 32), high = (tall ? .48 : .36) + .06 * (Sculpt.Dice(k, 33) - .5) - (tall ? 0 : lean * .2), c = Math.Cos(w), s = Math.Sin(w), foot = .02 + .06 * Sculpt.Dice(k, 34);
                double[] P(double t) { double r = foot + (lean - foot) * Math.Pow(t, 1.25) + .007 * Math.Sin(t * 8 + k); return new[] { c * r, high * t * (1.12 - .12 * t), s * r }; }
                m.Stick(far ? new[] { P(0), P(1) } : new[] { P(0), P(.4), P(.72), P(k < 3 || k % 3 != 0 ? .92 : 1.04) }, far ? new[] { .011, .005 } : new[] { .010, .008, .006, .003 }, TWIG, t => .6 + .5 * t, far ? 3 : 4);
                int leaves = far ? 9 : 11; for (int q = 0; q < leaves; q++)
                {
                    double t = Math.Min(1, .20 + .84 * (q + .5 * Sculpt.Dice(q, k + 35)) / leaves), a = q * 2.4 + k, l = (far ? .128 : .094) * (.8 + .4 * Sculpt.Dice(q, k + 36)); var p = P(t); var d = Sculpt.Unit(new[] { Math.Cos(a) + c * .5, .15 + .45 * t, Math.Sin(a) + s * .5 });
                    Leaves(m, far ? null : cards, p, d, l, far ? .046 : .0275, .55, Mixed(COLD, FROST, .25 + .55 * t * Sculpt.Dice(q, k + 37)), Mixed(NIGHT, COLD, .5));
                }
                // three broad cushions lie over the middle, smaller ones slope outwards on the lower boughs; a few boughs have shed theirs
                if (k < 3 || k % 3 != 0) { var end = P(k < 3 ? .97 : .93); double wide = (k < 3 ? .106 - .012 * k : tall ? .080 : .072) * (.88 + .24 * Sculpt.Dice(k, 38)); Cushion(m, new[] { end[0], end[1] + .004, end[2] }, wide, k < 3 ? .058 : .040, w, k < 3 ? .12 : .42, k, far); }
                if (!ripe) continue; bool bare = k > 2 && k % 3 == 0; if (k == 0 || k == 1) continue; const int bunches = 2; for (int q = 0; q < bunches; q++)      // on the outer side, below the cushion
                {
                    double t = bare ? .96 - .26 * q : .80 - .24 * q, turn = w + (q == 0 ? .25 : -.45) * (k % 2 == 0 ? 1 : -1); var p = P(t); double off = bare ? .038 : .074, x = p[0] + Math.Cos(turn) * off, z = p[2] + Math.Sin(turn) * off;
                    if (far) { Sprigs.Berry(m, fruit, new[] { x, p[1] - .004, z }, .030, false, Out(p, turn), Mixed(BLUE, INDIGO, Sculpt.Dice(k, 39) * .5)); continue; }
                    for (int e = 0; e < 4; e++) { double a = 2 * Math.PI / 4 * e + k, size = .0205 * (.85 + .3 * Sculpt.Dice(e, k + 40)); Sprigs.Berry(m, fruit, new[] { x + Math.Cos(a) * .021, p[1] - .010 * (e % 2), z + Math.Sin(a) * .021 }, size, false, Out(p, turn + .6 * Math.Sin(a)), Mixed(Mixed(BLUE, INDIGO, Sculpt.Dice(e, k + 41) * .8), BLOOM, .16)); }
                }
            }
        }

        // a cushion of snow over a bough: flat, with lobes round its edge, blue where it turns under. way, slope: which side it leans to and how much
        static void Cushion(Sculpt m, double[] at, double r, double high, double way, double slope, int seed, bool far)
        {
            // step U1018: from close by it was a slab with corners; now it swells and turns under softly
            int sides = far ? 7 : 12; var rings = far ? new[] { (.80, .55), (1.0, -.25) } : new[] { (.45, .93), (.80, .70), (1.0, .22), (.96, -.14), (.72, -.28) }; double c = Math.Cos(way), s = Math.Sin(way); int top = m.Corner(new[] { at[0], at[1] + high, at[2] }, new[] { c * slope * .5, 1, s * slope * .5 }, SNOW_TOP), first = m.Count;
            foreach (var (wide, up) in rings) for (int k = 0; k < sides; k++)
            {
                double a = 2 * Math.PI * k / sides + seed, lobe = far ? .80 + .30 * Sculpt.Dice(k / 2, seed + 51) + .16 * (k % 2) : 1 + .15 * Math.Sin(a * 3 + seed * 1.7) + .08 * Math.Sin(a * 5 + seed * 2.9), l = r * wide * (up > .8 ? 1 : lobe), x = Math.Cos(a) * l, z = Math.Sin(a) * l, n = up > .8 ? .35 : up > .3 ? .8 : up > 0 ? 1.6 : 1.4, past = Math.Max(0, x * c + z * s), hang = up < .2 ? .012 * (far ? Sculpt.Dice(k, seed + 52) : .5 + .5 * Math.Sin(a * 4 + seed)) : 0;
                m.Corner(new[] { at[0] + x, at[1] + high * up - slope * past - hang, at[2] + z }, Sculpt.Unit(new[] { Math.Cos(a) * n + c * slope * .5, up > .2 ? 1 : up > 0 ? .45 : -.1 + up, Math.Sin(a) * n + s * slope * .5 }), Mixed(SNOW_EDGE, SNOW_TOP, up > .8 ? 1 : up > .3 ? .90 : up > 0 ? .62 : .10));
            }
            for (int k = 0; k < sides; k++) { int n = (k + 1) % sides; m.Face(top, first + n, first + k); for (int q = 0; q + 1 < rings.Length; q++) { int a = first + q * sides + k, b = first + q * sides + n; m.Face(a, b, a + sides); m.Face(b, b + sides, a + sides); } }
        }

        static void Cacao(Sculpt m, bool ripe, bool far, Barks.Coat cards)
        {
            const int STEMS = 5; for (int k = 0; k < STEMS; k++)
            {
                double w = 2 * Math.PI * k / STEMS + .5 * (Sculpt.Dice(k, 61) - .5), lean = k == 0 ? .07 : .17 + .05 * Sculpt.Dice(k, 62), high = (k == 0 ? .50 : .40) + .05 * (Sculpt.Dice(k, 63) - .5), c = Math.Cos(w), s = Math.Sin(w);
                double[] P(double t) { double r = .035 + (lean - .035) * Math.Pow(t, 1.2) + .010 * Math.Sin(t * 6 + k); return new[] { c * r, high * t, s * r }; }
                m.Stick(far ? new[] { P(0), P(1) } : new[] { P(0), P(.3), P(.65), P(1) }, far ? new[] { .024, .014 } : new[] { .028, .021, .017, .011 }, TRUNK, t => .62 + .45 * t, far ? 4 : 6);
                int leaves = far ? 6 : 8; for (int q = 0; q < leaves; q++)
                {
                    bool young = q >= leaves - 2; double a = w + (young ? 2.1 * q : (q - (leaves - 3) * .5) * (2 * Math.PI / (leaves - 1))) + .35 * (Sculpt.Dice(q, k + 64) - .5), up = young ? 1.05 : .55 - .10 * (q % 3), droop = young ? .9 : 1.55 + .25 * Sculpt.Dice(q, k + 65), l = (young ? .15 : .245) * (.88 + .24 * Sculpt.Dice(q, k + 66));
                    var from = P(young ? 1 : .86 + .05 * (q % 3)); var tint = young ? Mixed(COPPER, LUSH, .15 + .4 * Sculpt.Dice(q, k + 67)) : Mixed(GLOSS, LUSH, .75 * Sculpt.Dice(q, k + 68)); Hanging(m, cards, from, a, up, droop, l, young ? .034 : .056, tint, young ? Mixed(COPPER, GLOSS, .4) : UNDER, far);
                }
                if (!ripe) continue; int pods = far ? 2 : 3; for (int q = 0; q < pods; q++)      // they grow on the wood, on the sides where one can see them: between two crowns of leaves
                {
                    double t = q == 0 ? .74 : q == 1 ? .52 : .30, side = w + Math.PI / STEMS * (q % 2 == 0 ? 1.05 : -.95), size = .036 * (1.05 - .13 * q); var p = P(t); double off = q == 0 ? .115 : .070; Pod(m, new[] { p[0] + Math.Cos(side) * off + c * .03, p[1] - .004, p[2] + Math.Sin(side) * off + s * .03 }, side, size, PODS[(k + q * 2) % PODS.Length], far);
                    if (!far) m.Stick(new[] { P(t + .06), new[] { p[0] + Math.Cos(side) * off * .9 + c * .03, p[1] + size * 1.9, p[2] + Math.Sin(side) * off * .9 + s * .03 } }, new[] { .008, .006 }, TRUNK, _ => .9, 3);
                }
            }
        }

        // a long leaf that goes out, bends over and hangs: a pale rib, the two halves folded up a little, a drawn-out tip. Step U1015: its outline and its ribs are the picture of Core/Corollas
        static void Hanging(Sculpt m, Barks.Coat cards, double[] p, double w, double up, double droop, double l, double half, double[] c, double[] root, bool far)
        {
            int parts = far ? 2 : 5; double co = Math.Cos(w), si = Math.Sin(w), u = 0, y = 0; int rib = -1, left = -1, right = -1;
            for (int k = 0; k <= parts; k++)
            {
                double t = (double)k / parts, a = up - droop * t; if (k > 0) { double b = up - droop * (t - .5 / parts); u += Math.Cos(b) * l / parts; y += Math.Sin(b) * l / parts; } double wide = half * 1.32, nu = -Math.Sin(a), ny = Math.Cos(a), fold = wide * .30; if (ny < 0) { nu = -nu; ny = -ny; }
                double[] At(double off, double rise) => new[] { p[0] + co * (u + nu * rise) - si * off, p[1] + y + ny * rise, p[2] + si * (u + nu * rise) + co * off }; double[] N(double q) => Sculpt.Unit(new[] { co * nu * .6 + si * q, ny + .45, si * nu * .6 - co * q }); var skin = Mixed(root, c, Math.Min(1, .25 + 1.3 * t));
                int r = m.Corner(At(0, 0), N(0), skin, 1.05), e = m.Corner(At(-wide, fold), N(-.45), skin), f = m.Corner(At(wide, fold), N(.45), skin, .95); for (int q = -1; q <= 1; q++) { Corollas.Leaf(q, t, out double cu, out double cv); cards.Add(q < 0 ? e : q > 0 ? f : r, cu, cv); } if (k > 0) { m.Face(rib, r, left); m.Face(r, e, left); m.Face(rib, right, r); m.Face(right, f, r); } rib = r; left = e; right = f;
            }
        }

        // step U1264: where its pods hang (Core/Berrying), as Cacao puts them from close by
        public static List<Berrying.Berry> Pods()
        {
            var all = new List<Berrying.Berry>(); const int STEMS = 5; for (int k = 0; k < STEMS; k++)
            {
                double w = 2 * Math.PI * k / STEMS + .5 * (Sculpt.Dice(k, 61) - .5), lean = k == 0 ? .07 : .17 + .05 * Sculpt.Dice(k, 62), high = (k == 0 ? .50 : .40) + .05 * (Sculpt.Dice(k, 63) - .5), c = Math.Cos(w), s = Math.Sin(w);
                for (int q = 0; q < 3; q++) { double t = q == 0 ? .74 : q == 1 ? .52 : .30, r = .035 + (lean - .035) * Math.Pow(t, 1.2) + .010 * Math.Sin(t * 6 + k), side = w + Math.PI / STEMS * (q % 2 == 0 ? 1.05 : -.95), size = .036 * (1.05 - .13 * q), off = q == 0 ? .115 : .070; all.Add(new Berrying.Berry { X = c * r + Math.Cos(side) * off + c * .03, Y = high * t - .004, Z = s * r + Math.Sin(side) * off + s * .03, R = size, Nx = Math.Cos(side), Nz = Math.Sin(side), Colour = PODS[(k + q * 2) % PODS.Length] }); }
            }
            return all;
        }

        // a pod: twice as long as wide, ribbed, with a point below
        static void Pod(Sculpt m, double[] at, double turn, double r, double[] c, bool far)
        {
            int sides = far ? 5 : 10; var rings = far ? new[] { (.95, .35), (.85, -.55) } : new[] { (.52, 1.25), (.92, .70), (1.0, .05), (.84, -.70), (.42, -1.40) }; double tilt = .22; int Point(double x, double h, double z, double n, double light) { double hang = -h * tilt * r; return m.Corner(new[] { at[0] + x * r + Math.Cos(turn) * hang, at[1] + h * r, at[2] + z * r + Math.Sin(turn) * hang }, Sculpt.Unit(new[] { x, n, z }), c, light); }
            int top = Point(0, 1.5, 0, 1, .72), first = m.Count; foreach (var (wide, h) in rings) for (int k = 0; k < sides; k++) { double a = 2 * Math.PI * k / sides + turn, rib = far ? 1 : k % 2 == 0 ? 1.06 : .90; Point(Math.Cos(a) * wide * rib, h, Math.Sin(a) * wide * rib, h * .5, (far ? .98 : k % 2 == 0 ? 1.14 : .70) * (.92 + .08 * h)); }
            int low = Point(0, -1.95, 0, -1, .75); int last = first + (rings.Length - 1) * sides; for (int k = 0; k < sides; k++) { int n = (k + 1) % sides; m.Face(top, first + n, first + k); m.Face(low, last + k, last + n); for (int q = 0; q + 1 < rings.Length; q++) { int a = first + q * sides + k, b = first + q * sides + n; m.Face(a, b, a + sides); m.Face(b, b + sides, a + sides); } }
        }
    }
}
