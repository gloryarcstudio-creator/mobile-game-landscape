// Step U755: the rocks on which the animals of the scenes stand and sun themselves, the termite mounds, the anthill, the heaps before a sett and a den. On the page: smooth balls and cones. Here a rock
// is hewn, with worn edges; a termite mound has flutes and lumps; a heap of earth is rough. Each keeps its size and place, and its top, for somebody stands on it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Outcrops
    {
        enum Stuff { Rock, Clay, Earth }
        static readonly Dictionary<string, Stuff> THESE = new Dictionary<string, Stuff>
        {
            { "mrn_rock", Stuff.Rock }, { "kkr_rock", Stuff.Rock }, { "bbn_rock", Stuff.Rock }, { "agm_rock", Stuff.Rock }, { "plh_rocks", Stuff.Rock }, { "dmn_rocks", Stuff.Rock }, { "klp_rock", Stuff.Rock }, { "cht_rock", Stuff.Rock }, { "rs_uha_stones", Stuff.Rock }, { "own_mrm_stone", Stuff.Rock },
            { "atr_mound", Stuff.Clay }, { "pgl_mound", Stuff.Clay }, { "mng_mound", Stuff.Clay },
            { "ah_mound", Stuff.Earth }, { "badger_sett", Stuff.Earth }, { "lsy_den", Stuff.Earth }, { "syc_mound", Stuff.Earth }, { "xrs_mound", Stuff.Earth },
        };
        public static bool Painted;                                   // the rocks are drawn with the rock of the slopes (Shaders/Stone), which wants a light tint of them
        public static bool Hewn(string type) => THESE.TryGetValue(type, out var s) && s == Stuff.Rock && type != "mrn_rock";   // (sea anemones grow on that one)
        public static bool Is(string type) => THESE.ContainsKey(type);

        public static bool Shape(string type, IReadOnlyList<float> p, IReadOnlyList<float> c, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            if (!THESE.TryGetValue(type, out var stuff)) return false; var parts = Sculpt.Split(p, c); double most = 0; foreach (var q in parts) most = Math.Max(most, Large(q)); var small = new List<Sculpt.Part>(); var body = new List<Sculpt.Part>();
            foreach (var q in parts) if (Large(q) > .24 * most && q.Faces > 14 && q.Hi[1] - q.Lo[1] > .15 * Large(q) && q.Col[0] + q.Col[1] + q.Col[2] > .1) body.Add(q); else { small.Add(q); rest.AddRange(q.At); }
            var m = new Sculpt(pos, nor, col, tri); int seed = type.Length * 5 + type[0]; foreach (var q in body) One(m, p, q, small, stuff, seed += 7, Large(q) > .5 * most && most > .15, Painted && Hewn(type)); return true;
        }
        static double Large(Sculpt.Part q) => Math.Max(q.Half(0), Math.Max(q.Half(1), q.Half(2)));

        static void One(Sculpt m, IReadOnlyList<float> p, Sculpt.Part q, List<Sculpt.Part> small, Stuff stuff, int seed, bool fine, bool bare)
        {
            double[] mid = { q.Mid(0), q.Mid(1), q.Mid(2) }, half = { q.Half(0), q.Half(1), q.Half(2) }; double large = Large(q); double[] tint = bare ? new[] { q.Col[0] * .45 + .55, q.Col[1] * .45 + .55, q.Col[2] * .45 + .55 } : q.Col; Planes(p, q, mid, half, stuff == Stuff.Rock, seed, out var way, out var far); Boulders.Ball(fine ? 3 : 2, out var dirs, out var faces); int from = m.Count, first = m.Tri.Count, n = dirs.Count;
            var at = new double[n * 3]; var hollow = new double[n]; var facing = stuff == Stuff.Rock ? new double[n][] : null; var edge = new double[n]; double[] lo = { 9, 9, 9 }, hi = { -9, -9, -9 };
            for (int v = 0; v < n; v++)
            {
                var d = dirs[v]; double t = 1e9; int by = 0; for (int k = 0; k < way.Count; k++) { double a = Rounding.Dot(d, way[k]); if (a > 1e-6 && far[k] / a < t) { t = far[k] / a; by = k; } }
                double[] w = { mid[0] + d[0] * t * half[0], mid[1] + d[1] * t * half[1], mid[2] + d[2] * t * half[2] };
                // how rough it is here: nowhere on its top, nor beside a door, a hole, a stick that lies on it
                double calm = 1 - .9 * Step(.45, .9, way[by][1] * half[1] < 0 ? 0 : Steep(way[by], half)); foreach (var o in small) { double r = 0; for (int i = 0; i < 3; i++) { double e = (w[i] - o.Mid(i)) / (o.Half(i) + large * .05); r += e * e; } calm *= Step(.8, 2.2, r); }
                double turn = Math.Atan2(d[2], d[0]), high = (w[1] - q.Lo[1]) / (2 * half[1]), z = 0, l = 1 / large;
                if (stuff == Stuff.Clay) z = .11 * Wavy(turn * 4.5 + 1.6 * Noise(w, 1.6 * l, seed), seed) * (1 - .55 * high) + .13 * (Noise(w, 3.2 * l, seed + 3) - .5) + .05 * (Noise(w, 8 * l, seed + 5) - .5);
                else if (stuff == Stuff.Earth) z = .16 * (Noise(w, 3.4 * l, seed) - .5) + .12 * (Noise(w, 9 * l, seed + 4) - .5);
                else z = .05 * (Noise(w, 3 * l, seed) - .5) + .03 * (Noise(w, 9 * l, seed + 2) - .5);
                if (facing != null) { facing[v] = Facing(d, t, way, far, by, half, out edge[v]); } hollow[v] = z; double s = t * (1 + z * calm); for (int i = 0; i < 3; i++) { at[v * 3 + i] = d[i] * s; lo[i] = Math.Min(lo[i], d[i] * s); hi[i] = Math.Max(hi[i], d[i] * s); }
            }
            for (int v = 0; v < n; v++)
            {
                var w = new double[3]; for (int i = 0; i < 3; i++) w[i] = q.Lo[i] + (at[v * 3 + i] - lo[i]) / (hi[i] - lo[i]) * 2 * half[i];     // as large as it was
                double high = (w[1] - q.Lo[1]) / (2 * half[1]), light = .7 + .32 * Step(.05, .75, high), l = 1 / large; light += .2 * edge[v] * Step(.15, .5, high); light *= 1 + (stuff == Stuff.Clay ? 1.6 : 1.3) * hollow[v]; light *= .9 + .2 * Noise(w, 6 * l, seed + 11) + (stuff == Stuff.Earth ? .3 * (Sculpt.Dice(v, seed) - .5) : .08 * (Sculpt.Dice(v, seed) - .5));
                m.Corner(w, dirs[v], tint, Math.Max(.4, Math.Min(1.3, light)));
            }
            for (int t = 0; t < faces.Count; t += 3) { int a = from + faces[t], b = from + faces[t + 1], d = from + faces[t + 2]; m.Tri.Add(a); m.Tri.Add(b); m.Tri.Add(d); }
            m.Light(from, first);
            if (facing != null) for (int v = 0; v < n; v++) { var g = Sculpt.Unit(new[] { facing[v][0] * 2.2 + m.Nor[(from + v) * 3], facing[v][1] * 2.2 + m.Nor[(from + v) * 3 + 1], facing[v][2] * 2.2 + m.Nor[(from + v) * 3 + 2] }); for (int i = 0; i < 3; i++) m.Nor[(from + v) * 3 + i] = g[i]; }     // flat faces, worn edges
            for (int t = m.Tri.Count - 3; t >= first; t -= 3) if (Math.Max(m.Nor[m.Tri[t] * 3 + 1], Math.Max(m.Nor[m.Tri[t + 1] * 3 + 1], m.Nor[m.Tri[t + 2] * 3 + 1])) < -.6) m.Tri.RemoveRange(t, 3);     // its bottom
        }

        // the way a rock looks there; edge: 1 where two of its faces meet
        static double[] Facing(double[] d, double t, List<double[]> way, List<double> far, int by, double[] half, out double edge)
        {
            var g = new double[3]; double next = 0; for (int k = 0; k < way.Count; k++) { double a = Rounding.Dot(d, way[k]) * t / far[k]; if (a < .8) continue; double q = Math.Pow(a, 40); for (int i = 0; i < 3; i++) g[i] += q * way[k][i] / half[i]; if (Rounding.Dot(way[k], way[by]) < .93) next = Math.Max(next, a); }
            edge = Step(.9, 1, next); return Sculpt.Unit(g);
        }

        // what the part lies within, in halves of its size from its middle: the planes of its triangles; a rock is hewn besides, everywhere but from above
        static void Planes(IReadOnlyList<float> p, Sculpt.Part q, double[] mid, double[] half, bool hewn, int seed, out List<double[]> way, out List<double> far)
        {
            way = new List<double[]>(); far = new List<double>(); var pts = new List<double[]>(); foreach (int k in q.At) pts.Add(new[] { (p[k * 3] - mid[0]) / half[0], (p[k * 3 + 1] - mid[1]) / half[1], (p[k * 3 + 2] - mid[2]) / half[2] });
            for (int k = 0; k + 2 < pts.Count; k += 3)
            {
                var g = Rounding.Cross(Sculpt.Less(pts[k + 1], pts[k]), Sculpt.Less(pts[k + 2], pts[k])); if (Rounding.Dot(g, g) < 1e-9) continue; g = Sculpt.Unit(g); double f = Rounding.Dot(g, pts[k]); if (f < 0) { f = -f; for (int i = 0; i < 3; i++) g[i] = -g[i]; }
                foreach (var o in pts) f = Math.Max(f, Rounding.Dot(g, o)); way.Add(g); far.Add(f);
            }
            for (int s = -1; s < 2; s += 2) { way.Add(new double[] { 0, s, 0 }); far.Add(1); } if (!hewn) return;
            for (int k = 0; k < 15; k++)
            {
                double y = .82 - 1.5 * (k + .5) / 15, w = seed * 1.7 + k * 2.39996, c = Math.Sqrt(1 - y * y); var g = new[] { c * Math.Cos(w), y + .3 * (Sculpt.Dice(k, seed) - .5), c * Math.Sin(w) }; g = Sculpt.Unit(g); if (g[1] > .8) continue; double f = 0; foreach (var o in pts) f = Math.Max(f, Rounding.Dot(g, o));
                way.Add(g); far.Add(f * (.68 + .2 * Sculpt.Dice(k, seed + 5)));
            }
        }
        static double Steep(double[] g, double[] half) { double x = g[0] / half[0], y = g[1] / half[1], z = g[2] / half[2]; return y / Math.Sqrt(x * x + y * y + z * z); }
        static double Step(double a, double b, double x) { x = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return x * x * (3 - 2 * x); }
        static double Wavy(double x, double seed) => .5 * Math.Sin(x + seed) + .35 * Math.Sin(x * 2.3 + seed * 1.7) + .15 * Math.Sin(x * 5.1 + seed * .7);
        // 0..1, `often` lumps in a unit of length
        static double Noise(double[] p, double often, double seed)
        {
            double x = p[0] * often + 40, y = p[1] * often + 40, z = p[2] * often + 40; double i = Math.Floor(x), j = Math.Floor(y), k = Math.Floor(z), a = x - i, b = y - j, c = z - k; a = a * a * (3 - 2 * a); b = b * b * (3 - 2 * b); c = c * c * (3 - 2 * c);
            double At(double u, double v, double w) => Sculpt.Dice(i + u + (k + w) * 57, (j + v) * 13 + seed); double Two(double v, double w) => At(0, v, w) * (1 - a) + At(1, v, w) * a; return (Two(0, 0) * (1 - b) + Two(1, 0) * b) * (1 - c) + (Two(0, 1) * (1 - b) + Two(1, 1) * b) * c;
        }
    }
}
