// Step U1020: the palms of the sands (Core/Palms) from close by. Their fronds were a few large green teeth each, the bunches of dates faceted beads, the trunk a plain pole with paper scales. Near the camera a
// frond is a card bent along its rib with this picture on it, some thirty narrow leaflets to each side, folded along their middle and cut out one by one; the trunk wears the rings that old fronds leave, or
// fibres between the stumps of the cut ones; the fruit is round (Core/Sprigs.Berry). The line of the trunk, the places and colours of the fronds stay, and so does the whole palm from afar.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Pinnate
    {
        public const int WIDE = 256, HIGH = 512, AROUND = 256, UP = 256; const int PAIRS = 30; const double HALF = .285, LONG = .76;      // the card of a frond, half its width and its length, as the picture has them

        // what the near palm is dressed in, corner by corner
        internal sealed class Dress
        {
            public readonly Barks.Coat Leaf = new Barks.Coat(), Wood = new Barks.Coat(); public readonly Sprigs.Fruit Fruit = new Sprigs.Fruit();
            // three numbers a corner for Foliage.shader
            public void Into(List<float> twig, int n)
            {
                var all = new float[n * 3]; void Put(Barks.Coat c, double card) { for (int k = 0; k < c.At.Count; k++) { int v = c.At[k] * 3; all[v] = (float)c.U[k]; all[v + 1] = (float)c.V[k]; all[v + 2] = (float)card; } }
                Put(Leaf, Needles.CARD); Put(Wood, Barks.CARD); Fruit.Into(all); twig.AddRange(all);
            }
        }

        // how far the leaflets reach to the side so far along the frond, 1: the edge of the card
        public static double Reach(double v) => v <= .05 || v >= 1 ? 0 : .97 * Math.Pow(Math.Min(1, (v - .05) / .27), .6) * Math.Pow(Math.Min(1, (1 - v) / .62), .72);

        // the frond, rows from its root to its tip, 4 bytes a point: red how light a place is, alpha what there is
        public static byte[] Leaf()
        {
            var light = new double[WIDE * HIGH]; var there = new double[WIDE * HIGH]; Array.Fill(light, .5); double px = WIDE / (2 * HALF), py = HIGH / LONG;
            for (int k = 0; k < PAIRS; k++) for (int s = -1; s <= 1; s += 2)
            {
                double v = .055 + .90 * (k + (s > 0 ? .5 : 0)) / PAIRS, lean = 1.16 - .80 * v + .10 * (Sculpt.Dice(k * 2 + (s + 1) / 2, 2001) - .5), end = v; while (end < .995 && Reach(end) * HALF > (end - v) * LONG * Math.Tan(lean)) end += .002;      // out and forward, as far as the frond is wide there
                double l = (end - v) * LONG / Math.Cos(lean) * (.93 + .09 * Sculpt.Dice(k, 2002 + s)), half = .0112 * (1 - .35 * v), tone = .56 + .20 * Sculpt.Dice(k, 2005 + s), ox = 0, oy = v * LONG, dx = Math.Sin(lean) * s, dy = Math.Cos(lean); if (l < .02) l = .02;
                int xa = Math.Max(0, (int)((Math.Min(ox, dx * l) - .03 + HALF) * px)), xb = Math.Min(WIDE - 1, (int)((Math.Max(ox, dx * l) + .03 + HALF) * px)), ya = Math.Max(0, (int)((oy - .03) * py)), yb = Math.Min(HIGH - 1, (int)((oy + dy * l + .03) * py));
                for (int y = ya; y <= yb; y++) for (int x = xa; x <= xb; x++)
                {
                    double qx = (x + .5) / px - HALF - ox, qy = (y + .5) / py - oy, t = (qx * dx + qy * dy) / l; if (t < 0 || t > 1) continue; double off = (qx * dy - qy * dx) * s + .014 * t * t; if (Math.Abs(off) > half + 1.5 / px) continue;      // off: across the leaflet, which bends towards the tip of the frond
                    double w = half * Math.Min(1, .45 + t / .16) * Math.Pow(1 - t, .55), a = Math.Max(0, Math.Min(1, (w - Math.Abs(off)) * px * .8 + .5)); if (a <= 0) continue;
                    double fold = off > 0 ? 1.14 : .80, spine = Math.Max(0, 1 - Math.Abs(off) * px / 1.1), c = tone * fold * (.62 + .38 * Math.Min(1, t / .22)) * (1 + .16 * t) + .20 * spine; int i = y * WIDE + x; light[i] += (c - light[i]) * a; there[i] = Math.Max(there[i], a);
                }
            }
            // the rib over them
            for (int y = 0; y < HIGH; y++) { double v = (y + .5) / HIGH, w = .0105 * (1 - .82 * v); if (v > .975) break; for (int x = 0; x < WIDE; x++) { double u = (x + .5) / px - HALF, a = Math.Max(0, Math.Min(1, (w - Math.Abs(u)) * px + .5)); if (a <= 0) continue; int i = y * WIDE + x; light[i] += (.98 - .42 * Math.Abs(u) / w - light[i]) * a; there[i] = Math.Max(there[i], a); } }
            var r = new byte[WIDE * HIGH * 4]; for (int i = 0; i < light.Length; i++) { bool edge = i % WIDE == 0 || i % WIDE == WIDE - 1 || i / WIDE == HIGH - 1; byte b = (byte)Math.Round(Math.Max(0, Math.Min(1, light[i])) * 255); r[i * 4] = r[i * 4 + 1] = r[i * 4 + 2] = b; r[i * 4 + 3] = edge ? (byte)0 : (byte)Math.Round(there[i] * 255); }
            return r;
        }

        // the wood of the trunk, half as light as white on the whole: in the left half the rings of a coconut palm, in the right one the fibres of a date palm; each half goes round the trunk once, and both go on above
        public static byte[] Wood()
        {
            const int RINGS = 5; const int ROUND = AROUND / 2; var r = new byte[AROUND * UP * 4]; double Wave(double a, double b) => Math.Sin(a * 2 * Math.PI + b);
            for (int y = 0; y < UP; y++) for (int x = 0; x < AROUND; x++)
            {
                double u = (x % ROUND + .5) / ROUND, v = (y + .5) / UP, c;
                if (x < ROUND)
                {
                    double at = (v + .012 * Wave(u, .4) + .006 * Wave(u * 3, 1.7)) * RINGS, k = Math.Floor(at), f = at - k, crack = Math.Pow(Math.Max(0, Wave(u * 9 + .3 * Wave(v * 2, 0), k * 1.9)), 6) * Math.Max(0, Wave(v * RINGS * .5, k)); int ring = ((int)k % RINGS + RINGS) % RINGS;
                    c = .47 + .05 * Sculpt.Dice(ring, 2011) + .20 * Smooth(.78, .93, f) - .34 * (1 - Smooth(.02, .15, f)) - .16 * crack + .05 * Wave(u * 5, ring * 2.1) * Wave(v * 3, .6);
                }
                else { double strand = Wave(u * 14 + .25 * Wave(v, 0), 0), fine = Wave(u * 31 + .4 * Wave(v * 2, 1), 2); c = .44 + .17 * strand + .10 * fine + .07 * Wave(v * 3 + .5 * strand, u * 6.28); }
                byte b = (byte)Math.Round(Math.Max(.05, Math.Min(1, c)) * 255); int i = (y * AROUND + x) * 4; r[i] = r[i + 1] = r[i + 2] = b; r[i + 3] = 255;
            }
            return r;
        }
        static double Smooth(double a, double b, double x) { x = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return x * x * (3 - 2 * x); }

        // a frond: a card along its rib (on), folded there; its sides rise a little and then hang, each on its own
        internal static void Frond(Sculpt m, Barks.Coat cards, Func<double, double[]> on, Func<double, double[]> up, double[] side, double len, double droop, double[] c, double light, int seed)
        {
            const int STEPS = 8, ACROSS = 4; double half = HALF * (.72 + .28 * Math.Min(1.2, len / LONG)); int from = m.Count;
            for (int k = 0; k <= STEPS; k++)
            {
                double t = (double)k / STEPS; var p = on(t); var u = up(t); for (int q = 0; q <= ACROSS; q++)
                {
                    double x = q * 2.0 / ACROSS - 1, far = Math.Abs(x), hang = droop * (.8 + .5 * Sculpt.Dice(k / 2 + (x > 0 ? 40 : 0), seed + 7)) * (.55 + .45 * t), out_ = half * x * (1 - .10 * far * hang), rise = half * (.26 * far - .62 * hang * far * far), y = .022 * far * (Sculpt.Dice(k * 5 + q, seed + 9) - .5); var at = new double[3]; var g = new double[3];
                    for (int i = 0; i < 3; i++) { at[i] = p[i] + side[i] * out_ + u[i] * (rise * .5 + y); g[i] = u[i] * .75 + side[i] * x * .34; } at[1] += rise * .5; g[1] += .25;
                    cards.Add(m.Corner(at, g, c, light * (.70 + .30 * Math.Min(1, t * 3.2)) * (1 + .10 * t) * (1 + .05 * x)), .5 + .5 * x * .985, t);
                }
            }
            for (int k = 0; k < STEPS; k++) for (int q = 0; q < ACROSS; q++) { int a = from + k * (ACROSS + 1) + q, b = a + 1, d = a + ACROSS + 1, e = d + 1; if (q < ACROSS / 2) { m.Face(a, b, d); m.Face(b, e, d); } else { m.Face(a, b, e); m.Face(a, e, d); } }
        }

        // the trunk: ringed: with the rings of old fronds, else in fibres
        internal static void Stem(Sculpt m, Barks.Coat wood, Func<double, double[]> line, Func<double, double> wide, double[] c, bool ringed)
        {
            const int RISE = 13, ROUND = 11; int from = m.Count; const double IN = 1.5 / AROUND; for (int k = 0; k <= RISE; k++)
            {
                double t = (double)k / RISE, w = wide(t); var p = line(t); for (int q = 0; q <= ROUND; q++) { double a = 2 * Math.PI * (q % ROUND) / ROUND, co = Math.Cos(a), si = Math.Sin(a); wood.Add(m.Corner(new[] { p[0] + co * w, p[1], p[2] + si * w }, new[] { co, .08, si }, c, .80 + .34 * t), (ringed ? 0 : .5) + IN + (.5 - 2 * IN) * q / ROUND, t * 3.4); }
            }
            for (int k = 0; k < RISE; k++) for (int q = 0; q < ROUND; q++) { int a = from + k * (ROUND + 1) + q, b = a + 1, d = a + ROUND + 1, e = d + 1; m.Face(a, d, b); m.Face(b, d, e); }
        }

        // the stump of a cut frond: wide at its foot, leaning out, its end sawn off. at(r, s, y): out of the trunk, to the side, up
        internal static void Stump(Sculpt m, Barks.Coat wood, Func<double, double, double, double[]> at, double co, double si, double wide, double half, double high, double[] foot, double[] end, double light, int seed)
        {
            double u = .56 + .32 * Sculpt.Dice(seed, 2021), v = Sculpt.Dice(seed, 2022), n = half * .52; int Put(double r, double s, double y, double[] g, double[] c, double k) { int a = m.Corner(at(r, s, y), g, c, k); wood.Add(a, u + .05 * s / half, v + y * 2.4); return a; }
            var front = new[] { co, .30, si }; int a0 = Put(wide * .86, -half, 0, front, foot, light * .58), b0 = Put(wide * .86, half, 0, front, foot, light * .58), a1 = Put(wide * 1.36, -n, high, front, end, light * 1.10), b1 = Put(wide * 1.36, n, high, front, end, light * 1.10), mid = Put(wide * 1.22, 0, high * .45, front, end, light * .95);
            m.Face(a0, a1, mid); m.Face(a1, b1, mid); m.Face(b1, b0, mid); m.Face(b0, a0, mid);
            var top = new[] { co * .25, 1, si * .25 }; int c0 = Put(wide * 1.36, -n, high, top, end, light * 1.25), d0 = Put(wide * 1.36, n, high, top, end, light * 1.25), c1 = Put(wide * .90, -n, high * 1.04, top, end, light * .7), d1 = Put(wide * .90, n, high * 1.04, top, end, light * .7); m.Face(c0, c1, d0); m.Face(d0, c1, d1);
            foreach (int s in new[] { -1, 1 }) { var g = new[] { -si * s, .2, co * s }; int e0 = Put(wide * .86, half * s, 0, g, foot, light * .5), e1 = Put(wide * 1.36, n * s, high, g, end, light * .85), e2 = Put(wide * .88, n * s, high, g, foot, light * .5); if (s > 0) m.Face(e0, e2, e1); else m.Face(e0, e1, e2); }
        }
    }
}
