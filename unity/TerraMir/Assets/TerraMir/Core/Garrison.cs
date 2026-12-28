// Step U794: what belongs to the fort. In its yard lay a yellow ball for a haystack and two brown drums for casks, and on its great tower stood a brown cup. Now there is hay on a pole, casks of staves
// under iron hoops, a fire basket on three legs with logs over the embers, a flag that moves in the wind, and a knob on the point of every round roof (the roofs themselves: Core/Masonry).
using System;

namespace TerraMir.Core
{
    public static class Garrison
    {
        static double[] C(params double[] c) => c;
        static readonly double[] IRON = { .055, .055, .065 }, OAK = { .36, .175, .06 }, LID = { .46, .25, .095 }, EMBER = { .98, .27, .02 }, LEAD = { .16, .18, .22 }, GILT = { .78, .46, .07 };

        // what comes in the place of this part of the fort; false: it stays (and may have got something on its top)
        internal static bool Instead(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), z = q.Mid(2), low = q.Lo[1]; bool built = Herds.Stronghold(m, q); if (built) return true;      // step U1049 (Core/Strongholds)
            if (q.Faces == 110) { Knob(m, x, q.Hi[1], z, LEAD, GILT); return false; }
            if (q.Faces == 12 && Math.Abs(x) < .01 && Math.Abs(z - 1.68) < .01 && q.Half(0) < .6) { Herds.Gatehouse(m); return false; }      // step U994 (Core/Gatehouse)
            if (q.Faces == 12 && q.Half(1) > .9 && Math.Abs(x + .25) < .01) { Herds.KeepBanners(m); return false; }
            if (q.Faces == 80) { Ornaments.Put(m, Trinkets.Haystack, C(x, YARD, z), .80, .7); return true; }
            if (q.Faces == 32) { if (low > 1.5) Fire(m, x, low, z); else Cask(m, x, YARD, z, q.Half(0) * 1.02, q.Half(1) * 2, x); return true; }
            return false;
        }
        const double YARD = .08;             // the paving of the yard
        public static readonly double[] FIRE = { -.25, 2.27, -.30 };      // where the flames of the great tower begin; it burns in the evening

        // a ball on a short neck, and a spike
        internal static void Knob(Sculpt m, double x, double top, double z, double[] neck, double[] ball)
        {
            Ornaments.Lathe(m, x, z, new[] { .050, top - .062, .044, top - .030, .020, top - .004, .017, top + .020, .026, top + .026 }, neck, 14); Fittings.Ball(m, C(x, top + .052, z), .032, ball, 12, 8); m.Stick(new[] { C(x, top + .078, z), C(x, top + .165, z) }, new[] { .0075, .002 }, ball, t => .9, 5);
        }

        // staves that bulge, darker where they meet, three hoops and a sunken lid of boards
        internal static void Cask(Sculpt m, double x, double y, double z, double r, double high, double seed)
        {
            const int STAVES = 13; double[] h = { 0, .12, .32, .5, .68, .88, 1 }, w = { .84, .92, .99, 1.02, .99, .92, .84 };
            for (int s = 0; s < STAVES; s++)
            {
                double own = .82 + .34 * Sculpt.Dice(s, seed), a0 = 2 * Math.PI * s / STAVES + seed, step = 2 * Math.PI / STAVES; int from = m.Count;
                for (int u = 0; u < h.Length; u++) for (int e = 0; e < 4; e++) { double a = a0 + step * (e == 0 ? .01 : e == 1 ? .12 : e == 2 ? .88 : .99), deep = e == 0 || e == 3 ? .955 : 1; m.Corner(C(x + Math.Cos(a) * r * w[u] * deep, y + high * h[u], z + Math.Sin(a) * r * w[u] * deep), C(Math.Cos(a), .25 * (h[u] - .5), Math.Sin(a)), OAK, own * (e == 0 || e == 3 ? .5 : 1)); }
                for (int u = 0; u + 1 < h.Length; u++) for (int e = 0; e < 3; e++) { int k = from + u * 4 + e; m.Face(k, k + 1, k + 4); m.Face(k + 1, k + 5, k + 4); }
            }
            foreach (double t in new[] { .14, .5, .86 }) { double rim = r * (t == .5 ? 1.02 : .935) + .004, at = y + high * t; Ornaments.Lathe(m, x, z, new[] { rim - .006, at - .013, rim + .003, at - .012, rim + .003, at + .012, rim - .006, at + .013 }, IRON, 18, .5); }
            Ornaments.Lathe(m, x, z, new[] { r * .84, y + high, r * .75, y + high, r * .74, y + high - .018 }, OAK, 18, 0, .1); Ornaments.Disc(m, C(x, y + high - .017, z), r * .745, LID, C(LID[0] * .8, LID[1] * .8, LID[2] * .8), 18);
            for (int k = -1; k <= 1; k++) { double o = k * r * .36, half = Math.Sqrt(r * r * .55 - o * o), co = Math.Cos(seed), si = Math.Sin(seed); double[] On(double u, double v) => C(x + co * u - si * v, y + high - .0155, z + si * u + co * v); int from = m.Count; foreach (double v in new[] { -.0035, .0035 }) { m.Corner(On(-half, o + v), C(0, 1, 0), OAK, .45); m.Corner(On(half, o + v), C(0, 1, 0), OAK, .45); } m.Face(from, from + 1, from + 2); m.Face(from + 1, from + 3, from + 2); }
        }

        // a basket of iron on three legs, embers in it and logs leaning together
        static void Fire(Sculpt m, double x, double y, double z)
        {
            for (int k = 0; k < 3; k++) { double w = 2 * Math.PI * k / 3 + .5; m.Stick(new[] { C(x + Math.Cos(w) * .165, y, z + Math.Sin(w) * .165), C(x + Math.Cos(w) * .115, y + .095, z + Math.Sin(w) * .115), C(x + Math.Cos(w) * .172, y + .215, z + Math.Sin(w) * .172) }, new[] { .013, .011, .008 }, IRON, t => 1.1, 6); }
            Ornaments.Lathe(m, x, z, new[] { .010, y + .055, .085, y + .066, .135, y + .100, .158, y + .150, .170, y + .152, .170, y + .164, .150, y + .162, .128, y + .112 }, IRON, 20, .6);
            for (int k = 0; k < 10; k++) { double w = 2 * Math.PI * k / 10; m.Stick(new[] { C(x + Math.Cos(w) * .160, y + .155, z + Math.Sin(w) * .160), C(x + Math.Cos(w) * .176, y + .205, z + Math.Sin(w) * .176) }, new[] { .006, .004 }, IRON, t => 1, 4); }
            Ornaments.Disc(m, C(x, y + .135, z), .140, EMBER, C(.30, .045, .01), 18); for (int k = 0; k < 13; k++) { double w = k * 2.4, r = .115 * Math.Sqrt((k + .5) / 13); Fittings.Pebble(m, C(x + Math.Cos(w) * r, y + .142, z + Math.Sin(w) * r), .024, k % 3 == 0 ? C(.10, .05, .04) : k % 3 == 1 ? EMBER : C(.70, .12, .015), k * 1.7); }
            for (int k = 0; k < 4; k++) { double w = 2 * Math.PI * k / 4 + .3; Ornaments.Log(m, C(x + Math.Cos(w) * .105, y + .140, z + Math.Sin(w) * .105), C(x - Math.Cos(w + .5) * .030, y + .295 + .02 * k, z - Math.Sin(w + .5) * .030), .0225, k + 2); }
        }
    }
}
