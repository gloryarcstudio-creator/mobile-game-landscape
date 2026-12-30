// Step U787: the yards of the terem, the bird station and the apiary. The page laid a square slab, 3.9 cells wide, whose sharp corners stuck out over the slope. Now the paving ends in rounded corners and
// kerb stones, no two alike, on a low wall that goes down into the slope, with grass between them; the apiary stands on a lawn whose edge is grass too. In the model's own space.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    static class Courtyard
    {
        internal const double TOP = .05, DEEP = .55; const double CORNER = .46; internal const int AROUND = 96;
        static double[] C(params double[] c) => c;
        static readonly double[] GRASS = { .22, .42, .06 }, DRY = { .36, .42, .10 };

        internal static bool Paved(string type) => PLANS.ContainsKey(type);
        internal static bool Slab(Sculpt.Part q) => q.Faces == 12 && q.Half(0) > 1.9 && q.Half(2) > 1.9 && q.Half(1) < .05;

        // step U1112: a paved yard: its middle, how far it reaches from there, how round its corners are towards the road and towards the house, how high it lies; Bare: where it has no kerb
        internal sealed class Plan
        {
            public double X, Z, Hx = 1.89, Hz = 1.89, Front = CORNER, Back = CORNER, Top = TOP, Fine = 1; public Func<double, double, bool> Bare;      // Fine: how big its stones are
            internal bool Square => Hx == Hz && Front == Back && X == 0 && Z == 0;
            public double Round => 4 * (Hx + Hz) - 4 * (Front + Back) + Math.PI * (Front + Back);
            // the slab of the page it takes the place of
            internal bool Slab(Sculpt.Part q) => q.Faces == 12 && q.Half(1) < .05 && q.Lo[1] < .01 && Math.Abs(q.Hi[1] - Top) < .012 && Math.Abs(q.Mid(0) - X) < .06 && Math.Abs(q.Mid(2) - Z) < .08 && Math.Abs(q.Half(0) - Hx) < .09 && Math.Abs(q.Half(2) - Hz) < .09;
        }
        // the yards before the school and the inn end at the wall of the house; into the shipyard's the rails of the slip come up from the water
        static readonly Dictionary<string, Plan> PLANS = new Dictionary<string, Plan>
        {
            ["terem"] = new Plan(), ["birdst"] = new Plan(), ["bld_nhall"] = new Plan { Top = .04, Front = .15, Back = .30 }, ["bld_shipyard"] = new Plan { Top = .06, Hx = 1.90, Hz = 1.90, Front = .30, Back = .30, Bare = (x, z) => z > 1.6 && Math.Abs(x) < .50 },
            ["bld_sawmill2"] = Larger(), ["bld_quarry2"] = Larger(),      // step U1131 (Core/Upgraded)
            ["bld_school"] = new Plan { Z = .86, Hx = 1.76, Hz = 1.03, Front = .42, Back = .05, Top = .03, Bare = (x, z) => z < 0 }, ["bld_inn"] = new Plan { Z = .96, Hx = 1.85, Hz = 1.01, Front = .42, Back = .05, Top = .02, Bare = (x, z) => z < .06 },
        };
        static Plan Larger() => new Plan { Top = Upgraded.PAVING, Hx = .94, Hz = .86, Front = .13, Back = .13, Fine = .68, Bare = Upgraded.Corner };
        internal static Plan Of(string type) => PLANS.TryGetValue(type, out var p) || PLANS.TryGetValue("bld_" + type, out p) ? p : null;
        internal static double[] Rim(double u, Plan p, out double nx, out double nz)
        {
            if (p.Square) return Rim(u, p.Hx, p.Front, out nx, out nz); double s = (u - Math.Floor(u)) * p.Round; double[] sides = { 2 * p.Hz - p.Front - p.Back, 2 * (p.Hx - p.Front), 2 * p.Hz - p.Front - p.Back, 2 * (p.Hx - p.Back) }, round = { p.Front, p.Front, p.Back, p.Back };
            for (int k = 0; ; k++)
            {
                double arc = Math.PI / 2 * round[k], before = round[(k + 3) % 4], along = k % 2 == 0 ? p.Hz : p.Hx, off = k % 2 == 0 ? p.Hx : p.Hz, r = round[k], x, z; if (s >= sides[k] + arc && k < 3) { s -= sides[k] + arc; continue; }
                if (s < sides[k]) { x = off; z = -along + before + s; nx = 1; nz = 0; } else { double w = Math.Min(Math.PI / 2, (s - sides[k]) / r); nx = Math.Cos(w); nz = Math.Sin(w); x = off - r + nx * r; z = along - r + nz * r; }
                for (int q = 0; q < k; q++) { double o = x; x = -z; z = o; o = nx; nx = -nz; nz = o; } return C(p.X + x, p.Z + z);
            }
        }

        // the way round the yard, u from 0 to 1: where, and which way is outward
        internal static double[] Rim(double u, double half, double corner, out double nx, out double nz)
        {
            double side = 2 * (half - corner), arc = Math.PI / 2 * corner, all = 4 * (side + arc), s = (u - Math.Floor(u)) * all; int k = (int)Math.Min(3, Math.Floor(s / (side + arc))); s -= k * (side + arc); double x, z;
            if (s < side) { x = half; z = -half + corner + s; nx = 1; nz = 0; } else { double w = (s - side) / corner; nx = Math.Cos(w); nz = Math.Sin(w); x = half - corner + nx * corner; z = half - corner + nz * corner; }
            for (; k > 0; k--) { double o = x; x = -z; z = o; o = nx; nx = -nz; nz = o; } return C(x, z);
        }
        // the edge of the paving under the stones, and which way is outward there: it wavers a little
        internal static double[] Edge(int k, Plan plan) { var p = Rim((double)k / AROUND, plan, out double nx, out double nz); double d = .035 * (Sculpt.Dice(k % AROUND, 17) - .5); return C(p[0] + nx * d, p[1] + nz * d, nx, nz); }

        // the kerb: stones one after another, each as long as it happened to be, and the grass that grew in between
        internal static void Kerb(Sculpt m, double[] c) => Kerb(m, PLANS["terem"], c);
        internal static void Kerb(Sculpt m, Plan plan, double[] c)
        {
            double round = plan.Round, s = 0; for (int k = 0; s < round - .05; k++)
            {
                double l = Math.Min((.17 + .15 * Sculpt.Dice(k, 3)) * plan.Fine, round - s); if (round - s - l < .12 * plan.Fine) l = round - s; var p = Rim((s + l / 2) / round, plan, out double nx, out double nz); s += l; if (plan.Bare != null && plan.Bare(p[0], p[1])) continue;
                Stone(m, C(p[0] + nx * .012 * (Sculpt.Dice(k, 9) - .5), 0, p[1] + nz * .012 * (Sculpt.Dice(k, 9) - .5)), C(nx, 0, nz), l * .5 - .008, (.062 + .02 * Sculpt.Dice(k, 5)) * plan.Fine, plan.Top + (.012 + .026 * Sculpt.Dice(k, 7)) * plan.Fine, c, k);
                if (Sculpt.Dice(k, 21) < .46) { var g = Rim(s / round, plan, out nx, out nz); Tuft(m, g[0] + nx * .055 * plan.Fine, plan.Top - .035, g[1] + nz * .055 * plan.Fine, (.062 + .045 * Sculpt.Dice(k, 23)) * plan.Fine, 5, Sculpt.Dice(k, 25) < .5 ? GRASS : DRY, k); }
            }
            if (!plan.Square) { for (int k = 0; k < 12; k++) { var g = Rim(Sculpt.Dice(k, 35), plan, out double nx, out double nz); if (plan.Bare != null && plan.Bare(g[0], g[1])) continue; double inward = .13 + .20 * Sculpt.Dice(k, 37); Tuft(m, g[0] - nx * inward, plan.Top - .005, g[1] - nz * inward, .040 + .025 * Sculpt.Dice(k, 33), 4, k % 3 == 0 ? DRY : GRASS, k + 100); } return; }
            // a few tufts in the joints of the paving, away from where people walk
            for (int k = 0; k < 14; k++) { double a = k * 2.4, r = 1.38 + .34 * Sculpt.Dice(k, 31); double x = Math.Cos(a) * r * 1.08, z = Math.Sin(a) * r * 1.08; Tuft(m, x, plan.Top - .005, z, .040 + .025 * Sculpt.Dice(k, 33), 4, k % 3 == 0 ? DRY : GRASS, k + 100); }
        }

        // step U1112: small stones along both sides of a paved path through grass, from z0 to z1; y: how high it lies
        internal static void Lined(Sculpt m, double x0, double x1, double z0, double z1, double y, double[] c, int seed)
        {
            foreach (int e in new[] { -1, 1 }) for (double z = z0; z < z1 - .05;)
            {
                int k = seed + (int)(z * 97) + e * 500; double l = Math.Min(.085 + .085 * Sculpt.Dice(k, 3), z1 - z); if (z1 - z - l < .06) l = z1 - z; double x = (e < 0 ? x0 : x1) + e * (.006 + .012 * Sculpt.Dice(k, 9)); Stone(m, C(x, 0, z + l / 2), C(e, 0, 0), l * .5 - .005, .030 + .012 * Sculpt.Dice(k, 5), y + .006 + .014 * Sculpt.Dice(k, 7), c, k, -.02); z += l;
                if (Sculpt.Dice(k, 21) < .30) Tuft(m, x + e * .035, y - .012, z, .045 + .030 * Sculpt.Dice(k, 23), 4, Sculpt.Dice(k, 25) < .6 ? GRASS : DRY, k);
            }
        }

        // one stone of the kerb: its top a little higher in the middle, its edges worn, its foot in the ground; out: which way it looks
        static void Stone(Sculpt m, double[] at, double[] side, double along, double deep, double top, double[] c, double seed, double foot = -.16)
        {
            const int N = 10; double[] far = { -side[2], 0, side[0] }, y = { foot, top - .040, top - .012, top }, r = { 1.05, 1, .90, .66 }; int from = m.Count, first = m.Tri.Count; double own = .84 + .34 * Sculpt.Dice(seed, 41), warm = 1 + .10 * (Sculpt.Dice(seed, 43) - .5); var paint = C(c[0] * warm, c[1], c[2] / warm);
            for (int u = 0; u < 4; u++) for (int k = 0; k < N; k++)
            {
                double w = 2 * Math.PI * (k + .5) / N, co = Math.Cos(w), si = Math.Sin(w), box = 1 / Math.Pow(Math.Pow(Math.Abs(co), 5) + Math.Pow(Math.Abs(si), 5), .2), e = r[u] * (.95 + .10 * Sculpt.Dice(seed * 3 + k, 45)), a = co * box * along * (u == 0 ? 1 : e), d = si * box * deep * e;
                m.Corner(C(at[0] + far[0] * a + side[0] * d, at[1] + y[u] + (u > 1 ? .012 * (Sculpt.Dice(seed + k, 47) - .5) : 0), at[2] + far[2] * a + side[2] * d), C(far[0] * co + side[0] * si, u, far[2] * co + side[2] * si), paint, own * (u == 0 ? .62 : u == 1 ? .88 : 1.04) * (.93 + .14 * Sculpt.Dice(seed + k * 7, 49)));
            }
            for (int u = 0; u < 3; u++) for (int k = 0; k < N; k++) { int a = from + u * N + k, b = from + u * N + (k + 1) % N; m.Face(a, b, a + N); m.Face(b, b + N, a + N); }
            int mid = m.Corner(C(at[0], at[1] + top + .004, at[2]), C(0, 1, 0), paint, own * 1.03); for (int k = 0; k < N; k++) m.Face(mid, from + 3 * N + k, from + 3 * N + (k + 1) % N); m.Light(from, first);
        }

        internal static void Tuft(Sculpt m, double x, double y, double z, double size, int blades, double[] c, double seed)
        {
            for (int k = 0; k < blades; k++) { double w = 2 * Math.PI * (k + .7 * Sculpt.Dice(seed, k)) / blades, lean = .30 + .45 * Sculpt.Dice(seed + 5, k), l = size * (.75 + .5 * Sculpt.Dice(seed + 9, k)); var t = Sculpt.Unit(C(Math.Cos(w) * lean, 1, Math.Sin(w) * lean)); Spear(m, C(x + Math.Cos(w) * size * .10, y, z + Math.Sin(w) * size * .10), t, w, l, c, .82 + .4 * Sculpt.Dice(seed, k + 11)); }
        }
        // a narrow blade of grass that bends at its tip
        static void Spear(Sculpt m, double[] foot, double[] t, double w, double l, double[] c, double light)
        {
            double bx = -Math.Sin(w) * l * .085, bz = Math.Cos(w) * l * .085; var up = C(Math.Cos(w) * .35, 1, Math.Sin(w) * .35); double[] On(double u, double s) => C(foot[0] + t[0] * l * u + bx * s + Math.Cos(w) * l * .16 * u * u, foot[1] + t[1] * l * u - l * .08 * u * u, foot[2] + t[2] * l * u + bz * s + Math.Sin(w) * l * .16 * u * u);
            int a = m.Corner(On(0, -1), up, c, light * .72), b = m.Corner(On(0, 1), up, c, light * .72), d = m.Corner(On(.55, .8), up, c, light), e = m.Corner(On(.55, -.8), up, c, light), f = m.Corner(On(1, 0), up, c, light * 1.18); m.Face(a, b, d); m.Face(a, d, e); m.Face(e, d, f);
        }

        // the apiary's ground: a lawn, darker and lighter in places, that ends in grass
        internal static void Lawn(Sculpt m, double[] c)
        {
            const int N = 26; const double HALF = 1.93, ROUND = .30; int from = m.Count; double[] low = C(c[0], c[1], c[2]);
            double[] At(double a, double b) { double x = (a * 2 - 1) * HALF, z = (b * 2 - 1) * HALF, qx = Math.Abs(x) - (HALF - ROUND), qz = Math.Abs(z) - (HALF - ROUND); if (qx > 0 && qz > 0) { double r = Math.Max(qx, qz) / Math.Sqrt(qx * qx + qz * qz); x = Math.Sign(x) * (HALF - ROUND + qx * r); z = Math.Sign(z) * (HALF - ROUND + qz * r); } return C(x, z); }
            for (int i = 0; i <= N; i++) for (int j = 0; j <= N; j++) { var p = At((double)i / N, (double)j / N); bool rim = i == 0 || j == 0 || i == N || j == N; double patch = Math.Sin(p[0] * 2.3 + 1.1) * Math.Sin(p[1] * 2.9 + .4) + .6 * Math.Sin(p[0] * 5.1 - p[1] * 4.3); m.Corner(C(p[0], TOP + (rim ? -.012 : 0), p[1]), C(0, 1, 0), low, 1 + .075 * patch + .09 * (Sculpt.Dice(i, j) - .5)); }
            for (int i = 0; i < N; i++) for (int j = 0; j < N; j++) { int k = from + i * (N + 1) + j; m.Face(k, k + 1, k + N + 1); m.Face(k + 1, k + N + 2, k + N + 1); }
            Sods.Heard(m, from);
            // its side goes down into the slope, earth under the sod
            int side = m.Count; double[] earth = { .30, .17, .07 }; const int R = 72; for (int u = 0; u < 3; u++) for (int k = 0; k < R; k++) { var p = Rim((double)k / R, HALF, ROUND, out double nx, out double nz); double o = u == 2 ? .10 : u == 1 ? .025 : 0; m.Corner(C(p[0] + nx * o, u == 0 ? TOP - .012 : u == 1 ? -.03 : -DEEP, p[1] + nz * o), C(nx, .3, nz), u == 0 ? low : earth, u == 0 ? .85 : .85 + .3 * Sculpt.Dice(k, u)); }
            for (int u = 0; u < 2; u++) for (int k = 0; k < R; k++) { int a = side + u * R + k, b = side + u * R + (k + 1) % R; m.Face(a, b, a + R); m.Face(b, b + R, a + R); }
            for (int k = 0; k < 130; k++) { var p = Rim((k + Sculpt.Dice(k, 61)) / 130, HALF, ROUND, out double nx, out double nz); double o = .05 * (Sculpt.Dice(k, 63) - .3); Tuft(m, p[0] + nx * o, TOP - .035, p[1] + nz * o, .075 + .055 * Sculpt.Dice(k, 65), 4, k % 4 == 0 ? DRY : GRASS, k + 300); }
            for (int k = 0; k < 90; k++) { double x = (Sculpt.Dice(k, 71) * 2 - 1) * 1.75, z = (Sculpt.Dice(k, 73) * 2 - 1) * 1.75; if (x > -1.06 && x < -.44 && z > -.7 || x < -.1 && z < -.5) continue; Tuft(m, x, TOP - .004, z, .045 + .035 * Sculpt.Dice(k, 75), 3, k % 5 == 0 ? DRY : GRASS, k + 500); }
        }
    }
}
