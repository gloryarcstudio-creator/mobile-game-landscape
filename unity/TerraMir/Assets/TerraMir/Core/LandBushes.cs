// Step U963: the bushes with berries of the sands and of the rocks. The round green bush of the meadow with its red berries grew on the dunes and on bare stone too. On the sands it is sea buckthorn: upright stems with narrow
// silvery leaves and orange berries sitting close along them; on the rocks barberry: long canes that bow outwards, golden green leaves in tufts, redder towards the ends, and scarlet berries that hang under them in rows.
// Both are as large as the bush of the meadow and stand with their berries and without. Those of the snow and of the jungle: FarBushes.cs (step U1001).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class LandBushes
    {
        public const string SANDS = "sandBush", SANDS_BARE = "sandBushEmpty", ROCKS = "rockBush", ROCKS_BARE = "rockBushEmpty", SNOW = "snowBush", SNOW_BARE = "snowBushEmpty", JUNGLE = "jungleBush", JUNGLE_BARE = "jungleBushEmpty"; public static readonly string[] Kinds = { SANDS, SANDS_BARE, ROCKS, ROCKS_BARE, SNOW, SNOW_BARE, JUNGLE, JUNGLE_BARE };
        static readonly double[] ORANGE = Evening.Lin(0xf58a12), AMBER = Evening.Lin(0xffb02e), SILVER = Evening.Lin(0x9fb585), PALE = Evening.Lin(0xc9d6ab), DUSK = Evening.Lin(0x5d7a50), STEM = Evening.Lin(0x7a6650);
        static readonly double[] SCARLET = Evening.Lin(0xe2251c), CRIMSON = Evening.Lin(0xb01526), GOLD = Evening.Lin(0xa9b03c), MOSS = Evening.Lin(0x66802f), RUST = Evening.Lin(0xcf7434), DEEP = Evening.Lin(0x4c5f26), CANE = Evening.Lin(0x7d5638);

        // which of them stands on this cell, null: the one of the meadow
        public static string At(LandShape land, int c, bool ripe)
        {
            if (!Orchard.Bears(land)) return null; string kind = LandSurface.BayRegion(c % land.W, c / land.W, land.ArtRevision); return kind switch { "sand" => ripe ? SANDS : SANDS_BARE, "rock" => ripe ? ROCKS : ROCKS_BARE, "snow" => ripe ? SNOW : SNOW_BARE, "jungle" => ripe ? JUNGLE : JUNGLE_BARE, _ => null };
        }
        public static string Name(LandShape land, int c) => At(land, c, true) switch { SANDS => "Облепиха", ROCKS => "Барбарис", SNOW => "Голубика", JUNGLE => "Какао", _ => null };

        public static MeshData Make(string kind, bool far)
        {
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); var m = new Sculpt(pos, nor, col, tri); var cards = new Barks.Coat(); var fruit = new Sprigs.Fruit(); bool ripe = kind == SANDS || kind == ROCKS || kind == SNOW || kind == JUNGLE; if (kind == SANDS || kind == SANDS_BARE) Buckthorn(m, ripe, far, cards, fruit); else if (kind == ROCKS || kind == ROCKS_BARE) Barberry(m, ripe, far, cards, fruit); else if (kind == SNOW || kind == SNOW_BARE) Blueberry(m, ripe, far, cards, fruit); else Cacao(m, ripe, far, cards);
            var twig = new float[m.Count * 3]; for (int k = 0; k < cards.At.Count; k++) { int v = cards.At[k] * 3; twig[v] = (float)cards.U[k]; twig[v + 1] = (float)cards.V[k]; twig[v + 2] = Corollas.CARD; } fruit.Into(twig);
            return new MeshData { name = kind, n = m.Count, pos = Floats(pos), nor = Floats(nor), col = Floats(col), twig = twig, own = new float[0], idx = tri.ToArray(), first = new float[0] };
        }
        static float[] Floats(List<double> a) { var r = new float[a.Count]; for (int k = 0; k < r.Length; k++) r[k] = (float)a[k]; return r; }
        static double[] Mixed(double[] a, double[] b, double k) => new[] { a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k };

        static void Buckthorn(Sculpt m, bool ripe, bool far, Barks.Coat cards, Sprigs.Fruit fruit)
        {
            Within(m, far ? null : cards, .27, .17, .15, Mixed(DUSK, SILVER, .3), far, .10, .022); int stems = far ? 8 : 12;
            for (int k = 0; k < stems; k++)
            {
                double w = 2.4 * k + .5 * Sculpt.Dice(k, 1), lean = k < 3 ? .07 + .03 * k : .17 + .13 * Sculpt.Dice(k, 2), high = .56 - lean * .42 + .04 * (Sculpt.Dice(k, 3) - .5), c = Math.Cos(w), s = Math.Sin(w);
                double foot = .03 + .07 * Sculpt.Dice(k, 13); double[] P(double t) { double r = foot + (lean - foot * .5) * Math.Pow(t, 1.4) + .008 * Math.Sin(t * 9 + k); return new[] { c * r, high * t * (1.08 - .08 * t), s * r }; }
                m.Stick(far ? new[] { P(0), P(.9) } : new[] { P(0), P(.35), P(.68), P(.96) }, far ? new[] { .013, .006 } : new[] { .012, .010, .007, .004 }, STEM, t => .55 + .5 * t, far ? 3 : 4);
                Clothe(P, .14, 1, far ? 10 : 12, k); if (ripe) Hold(P, .30, .92, far ? 6 : 10, k); if (far) continue;
                for (int q = 0; q < 2; q++)      // side shoots
                {
                    double from = .40 + .26 * q, turn = w + (q == 0 ? 1.0 : -1.0) * (.8 + .3 * Sculpt.Dice(k, q + 5)), l = .13 - .03 * q; var a = P(from); double[] S(double t) => new[] { a[0] + Math.Cos(turn) * l * t * .8, a[1] + l * t * (.75 + .1 * t), a[2] + Math.Sin(turn) * l * t * .8 };
                    m.Stick(new[] { S(0), S(1) }, new[] { .006, .003 }, STEM, t => 1, 3); Clothe(S, .1, 1.02, 5, k + 20 + q * 11); if (ripe) Hold(S, .15, .95, 3, k + 40 + q * 7);
                }
            }

            // narrow leaves all round, pointing on and outwards
            void Clothe(Func<double, double[]> way, double from, double to, int many, int seed)
            {
                for (int q = 0; q < many; q++)
                {
                    double t = from + (to - from) * (q + .5 * Sculpt.Dice(q, seed)) / Math.Max(1, many - 1); t = Math.Min(t, to); var p = way(t); double fruit = ripe && t > .3 && t < .85 ? .72 : 1; var on = Sculpt.Unit(Sculpt.Less(way(t + .02), way(t - .02))); double w = q * 2.4 + seed, l = (far ? .150 : .105) * fruit * (.8 + .4 * Sculpt.Dice(q, seed + 3)); double[] side = { Math.Cos(w), .1, Math.Sin(w) };
                    var d = Sculpt.Unit(new[] { on[0] * .8 + side[0], on[1] * .8 + side[1], on[2] * .8 + side[2] }); Leaves(m, far ? null : cards, p, d, l, far ? .034 : .0195, .45, Mixed(SILVER, PALE, Sculpt.Dice(q, seed + 6) * .5 + .5 * t), Mixed(DUSK, SILVER, .5));
                }
            }
            // berries close to the wood
            void Hold(Func<double, double[]> way, double from, double to, int many, int seed)
            {
                for (int q = 0; q < many; q++)
                {
                    double t = from + (to - from) * (q + .3 * Sculpt.Dice(q, seed + 9)) / many, w = q * 2.1 + seed, size = (far ? .034 : .0235) * (.85 + .3 * Sculpt.Dice(q, seed + 4)); var p = way(t); double off = size * 1.25; Sprigs.Berry(m, fruit, new[] { p[0] + Math.Cos(w) * off, p[1], p[2] + Math.Sin(w) * off }, size, false, Out(p, w), Mixed(ORANGE, AMBER, Sculpt.Dice(q, seed + 8) * .6));
                }
            }
        }

        static void Barberry(Sculpt m, bool ripe, bool far, Barks.Coat cards, Sprigs.Fruit fruit)
        {
            Within(m, far ? null : cards, .19, .16, .20, Mixed(DEEP, MOSS, .5), far, .095, .034); int canes = far ? 9 : 14;
            for (int k = 0; k < canes; k++)
            {
                double w = 2.4 * k + .4 * Sculpt.Dice(k, 1), reach = k < 3 ? .17 + .03 * k : .30 + .09 * Sculpt.Dice(k, 2), high = (k < 3 ? .55 : .47) + .05 * (Sculpt.Dice(k, 3) - .5), c = Math.Cos(w), s = Math.Sin(w);
                double foot = .03 + .08 * Sculpt.Dice(k, 13); double[] P(double t) { double r = foot + (reach - foot) * ((1 - Math.Cos(t * Math.PI * .5)) * .45 + t * .55); return new[] { c * r, high * Math.Sin(Math.Min(t, 1.05) * Math.PI * .72), s * r }; }
                m.Stick(far ? new[] { P(0), P(.5), P(.95) } : new[] { P(0), P(.28), P(.56), P(.8), P(1) }, far ? new[] { .012, .009, .005 } : new[] { .010, .009, .007, .005, .003 }, CANE, t => .5 + .6 * t, far ? 3 : 4);
                int tufts = far ? 6 : 10; for (int q = 0; q < tufts; q++)
                {
                    double t = .13 + .87 * (q + .3 * Sculpt.Dice(q, k + 4)) / (tufts - .7); t = Math.Min(t, 1); var p = P(t); int leaves = 2; for (int e = 0; e < leaves; e++)
                    {
                        double a = 2 * Math.PI * e / leaves + q * 1.3 + k, l = (far ? .135 : .092) * (.8 + .4 * Sculpt.Dice(q * 3 + e, k)); var d = Sculpt.Unit(new[] { Math.Cos(a) + c * (t < .4 ? 1.1 : .4), t < .4 ? .15 : .55, Math.Sin(a) + s * (t < .4 ? 1.1 : .4) }); var tint = Mixed(Mixed(MOSS, GOLD, Math.Min(1, t * 1.1)), RUST, Math.Max(0, t - .55) * 1.7 * Sculpt.Dice(q + e * 5, k + 8)); Leaves(m, far ? null : cards, p, d, l, far ? .050 : .029, .62, tint, Mixed(tint, DEEP, .5));
                    }
                    if (!ripe || q == 0 || q % 2 == 0 && !far || far && q % 2 == 0) continue; int drops = far ? 1 : 3; for (int e = 0; e < drops; e++)      // they hang in rows under the cane
                    {
                        double g = t - .035 * (e - 1), size = far ? .030 : .0175; var h = P(Math.Min(1, g)); double sway = far ? 0 : .012 * (e % 2 == 0 ? 1 : -1); Sprigs.Berry(m, fruit, new[] { h[0] - s * sway, h[1] - (far ? .045 : .036 + .012 * (e % 2)), h[2] + c * sway }, size, true, Out(h, w), Mixed(SCARLET, CRIMSON, Sculpt.Dice(q + e, k + 6) * .7));
                    }
                }
            }
        }

        // darker leaves within, down to the ground, so that one does not look through the bush
        static void Within(Sculpt m, Barks.Coat cards, double y, double high, double wide, double[] c, bool far, double l, double half)
        {
            int many = far ? 16 : 44; if (far) { l *= 1.7; half *= 1.7; } for (int k = 0; k < many; k++) { double up = 1 - 2 * (k + .5) / many, w = 2.4 * k, r = Math.Sqrt(1 - up * up), a = Math.Cos(w), b = Math.Sin(w), deep = .55 + .45 * Sculpt.Dice(k, 5); Leaves(m, cards, new[] { a * r * wide * deep, y + up * high * deep, b * r * wide * deep }, Sculpt.Unit(new[] { a, .25 + .5 * up, b }), l * (.8 + .4 * Sculpt.Dice(k, 6)), half, .55, Mixed(c, new double[] { c[0] * .6, c[1] * .6, c[2] * .6 }, (1 - up) * .5), new[] { c[0] * .5, c[1] * .5, c[2] * .5 }); }
        }

        // step U1018: from close by a sprig (Core/Sprigs) stands for a leaf, from afar the leaf itself
        static void Leaves(Sculpt m, Barks.Coat cards, double[] p, double[] d, double l, double half, double belly, double[] c, double[] root)
        {
            if (cards == null) { Blade(m, p, d, l, half, belly, c, root); return; } var up = new[] { p[0] * 1.4 - d[0] * .3, .75, p[2] * 1.4 - d[2] * .3 };
            double reach = l * 1.55; while (reach > l * .8 && TerraMath.JsHypot(p[0] + d[0] * reach, p[2] + d[2] * reach) > .44) reach *= .94;      // not into the next cell
            Sprigs.Sprig(m, cards, p, d, up, reach, half * (belly < .5 ? 1.9 : 2.5), root, c, 1.08);
        }
        // the side of the bush a berry is on: the light falls on it from there
        static double[] Out(double[] p, double w) { double l = TerraMath.JsHypot(p[0], p[2]); return Sculpt.Unit(new[] { p[0] / (l + .05) + Math.Cos(w) * .4, .55, p[2] / (l + .05) + Math.Sin(w) * .4 }); }

        // a leaf folded along its middle, widest at `belly` of its length; darker where it grows out
        static void Blade(Sculpt m, double[] p, double[] d, double l, double half, double belly, double[] c, double[] root)
        {
            var side = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .95 ? new double[] { 0, 1, 0 } : new double[] { 1, 0, 0 })); var up = Rounding.Cross(side, d); if (up[1] < 0) up = new[] { -up[0], -up[1], -up[2] }; double[] On(double along, double off, double rise) => new[] { p[0] + d[0] * l * along + side[0] * off + up[0] * rise, p[1] + d[1] * l * along + side[1] * off + up[1] * rise, p[2] + d[2] * l * along + side[2] * off + up[2] * rise };
            double[] N(double k) => new[] { up[0] + side[0] * k + d[0] * .2, up[1] + side[1] * k + .35, up[2] + side[2] * k + d[2] * .2 }; int a = m.Corner(p, N(0), root), e = m.Corner(On(1, 0, 0), N(0), c, 1.05); for (int k = -1; k < 2; k += 2) { int b = m.Corner(On(belly, half * k, half * .35), N(-k * .45), c); m.Face(a, b, e); }
        }

    }
}
