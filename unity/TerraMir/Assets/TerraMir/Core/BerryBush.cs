// Step U960: the bush with berries. Each berry was a little double pyramid of one red, and from afar a bush had none at all, so that one did not see which of them were worth a walk. The bush of the groves keeps its shape:
// round berries hang on it in bunches where the old ones were, and one spot for each bunch from afar. The other lands have bushes of their own (Core/LandBushes).
// Step U1018: from close by it is covered with sprigs of leaves (Core/Sprigs), and its berries are round and shine.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class BerryBush
    {
        public const string FULL = "bush", BARE = "bushEmpty"; public const int BUNCHES = 20;
        const double APART = .085, SIZE = .0235, MIDDLE = .24;                       // between two bunches; a berry; how high the heart of a bush is
        static readonly double[] RED = Evening.Lin(0xd8271f), DARK = Evening.Lin(0x9c1420), LIGHT = Evening.Lin(0xf0563a);

        static bool Berry(MeshData t, int v) => t.twig[v * 3 + 2] < .5f && t.col[v * 3] > .6f && t.col[v * 3 + 1] < .3f;
        static double[] At(float[] p, int v) => new double[] { p[v * 3], p[v * 3 + 1], p[v * 3 + 2] };

        // the ways from the heart of the bush to its berries, those too near to another left out
        public static List<double[]> Ways(MeshData full)
        {
            var ways = new List<double[]>(); var spots = new List<double[]>(); for (int t = 0; t + 2 < full.idx.Length && ways.Count < BUNCHES; t += 3)
            {
                if (!Berry(full, full.idx[t]) || !Berry(full, full.idx[t + 1]) || !Berry(full, full.idx[t + 2])) continue; var p = At(full.pos, full.idx[t]); if (spots.Exists(o => Math.Sqrt((o[0] - p[0]) * (o[0] - p[0]) + (o[1] - p[1]) * (o[1] - p[1]) + (o[2] - p[2]) * (o[2] - p[2])) < APART)) continue;
                spots.Add(p); ways.Add(Sculpt.Unit(new[] { p[0], p[1] - MIDDLE, p[2] }));
            }
            return ways;
        }

        // where a way from the heart leaves the bush
        static double Skin(MeshData t, double[] d)
        {
            double best = 0; for (int k = 0; k + 2 < t.idx.Length; k += 3)
            {
                double[] a = At(t.pos, t.idx[k]), e = Sculpt.Less(At(t.pos, t.idx[k + 1]), a), f = Sculpt.Less(At(t.pos, t.idx[k + 2]), a), p = Rounding.Cross(d, f); double det = Rounding.Dot(e, p); if (Math.Abs(det) < 1e-12) continue; var s = new[] { -a[0], MIDDLE - a[1], -a[2] };
                double u = Rounding.Dot(s, p) / det; if (u < 0 || u > 1) continue; var q = Rounding.Cross(s, e); double v = Rounding.Dot(d, q) / det; if (v < 0 || u + v > 1) continue; best = Math.Max(best, Rounding.Dot(f, q) / det);
            }
            return best;
        }

        // step U1018: which corners are the round body of the bush; the rest are its berries and the paper tufts that stood out of it
        static bool[] Body(MeshData bush)
        {
            var up = new int[bush.n]; var at = new Dictionary<(int, int, int), int>(); for (int v = 0; v < bush.n; v++) { var key = (Step(bush.pos[v * 3]), Step(bush.pos[v * 3 + 1]), Step(bush.pos[v * 3 + 2])); if (at.TryGetValue(key, out int one)) up[v] = one; else at[key] = up[v] = v; }
            int Root(int v) { while (up[v] != v) v = up[v] = up[up[v]]; return v; } static int Step(float x) => (int)Math.Round(x * 1e4);
            for (int t = 0; t + 2 < bush.idx.Length; t += 3) for (int q = 1; q < 3; q++) up[Root(bush.idx[t + q])] = Root(bush.idx[t]);
            var many = new int[bush.n]; for (int v = 0; v < bush.n; v++) many[Root(v)]++; var body = new bool[bush.n]; for (int v = 0; v < bush.n; v++) body[v] = many[Root(v)] >= 50; return body;
        }

        // bush: one of the groves' (its own berries are left out); ways: null for a bush that has been picked
        public static MeshData Make(MeshData bush, List<double[]> ways, bool far)
        {
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); var m = new Sculpt(pos, nor, col, tri); var own = new List<float>(); var now = new int[bush.n]; var body = Body(bush);
            for (int v = 0; v < bush.n; v++)
            {
                if (Berry(bush, v) || !far && !body[v]) { now[v] = -1; continue; } double inner = far ? 1 : WITHIN; var c = new double[] { bush.col[v * 3] * inner, bush.col[v * 3 + 1] * inner, bush.col[v * 3 + 2] * inner };
                now[v] = m.Corner(At(bush.pos, v), At(bush.nor, v), c); for (int q = 0; q < 3; q++) own.Add(bush.twig[v * 3 + q]);
            }
            for (int t = 0; t + 2 < bush.idx.Length; t += 3) { int a = now[bush.idx[t]], b = now[bush.idx[t + 1]], c = now[bush.idx[t + 2]]; if (a >= 0 && b >= 0 && c >= 0) m.Face(a, b, c); }
            var cards = new Barks.Coat(); var fruit = new Sprigs.Fruit(); if (!far) Leafy(m, cards, bush, body); if (ways != null) for (int k = 0; k < ways.Count; k++) Bunch(m, fruit, bush, ways[k], k, far);
            var twig = new float[m.Count * 3]; own.CopyTo(twig); for (int k = 0; k < cards.At.Count; k++) { int v = cards.At[k] * 3; twig[v] = (float)cards.U[k]; twig[v + 1] = (float)cards.V[k]; twig[v + 2] = Corollas.CARD; } fruit.Into(twig);
            return new MeshData { name = bush.name, n = m.Count, pos = Floats(pos), nor = Floats(nor), col = Floats(col), twig = twig, own = new float[0], idx = tri.ToArray(), first = new float[0] };
        }

        // sprigs all over the body, lying on it like shingles with their ends off it
        public const int SPRIGS = 190; const double WITHIN = .58;      // how light the body is between them
        static void Leafy(Sculpt m, Barks.Coat cards, MeshData bush, bool[] body)
        {
            var idx = new List<int>(); for (int t = 0; t + 2 < bush.idx.Length; t += 3) if (body[bush.idx[t]]) { for (int q = 0; q < 3; q++) idx.Add(bush.idx[t + q]); } var skin = new MeshData { pos = bush.pos, idx = idx.ToArray() };
            for (int k = 0; k < SPRIGS; k++)
            {
                double y = 1 - 1.42 * (k + .5) / SPRIGS, flat = Math.Sqrt(1 - y * y), w = k * 2.399963, turn = 2 * Math.PI * Sculpt.Dice(k, 1018), tone = Sculpt.Dice(k, 1019); var d = new[] { Math.Cos(w) * flat, y, Math.Sin(w) * flat }; double r = Skin(skin, d); if (r <= 0) continue;
                var u = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .9 ? new double[] { 0, 1, 0 } : new double[] { 1, 0, 0 })); var v = Rounding.Cross(d, u); double a = Math.Cos(turn), b = Math.Sin(turn); var p = new double[3]; var o = new double[3]; for (int q = 0; q < 3; q++) { p[q] = d[q] * r * .97 + (q == 1 ? MIDDLE : 0); o[q] = d[q] * .42 + u[q] * a + v[q] * b + (q == 1 ? .30 : 0); }
                double[] own = null; double least = 1e9; for (int e = 0; e < bush.n; e++) { if (!body[e]) continue; var g = Sculpt.Less(At(bush.pos, e), p); double far = Rounding.Dot(g, g); if (far < least) { least = far; own = new double[] { bush.col[e * 3], bush.col[e * 3 + 1], bush.col[e * 3 + 2] }; } }      // the colour the bush has there
                double size = .118 * (.85 + .35 * Sculpt.Dice(k, 1020)), light = .88 + .30 * tone; Sprigs.Sprig(m, cards, p, Sculpt.Unit(o), d, size, size * .44, Mixed(own, new double[3], .35), new[] { own[0] * light + .02 * tone, own[1] * light, own[2] * light * .9 }, 1.12);
            }
        }
        static float[] Floats(List<double> a) { var r = new float[a.Count]; for (int k = 0; k < r.Length; k++) r[k] = (float)a[k]; return r; }

        static void Bunch(Sculpt m, Sprigs.Fruit fruit, MeshData bush, double[] d, int k, bool far)
        {
            double r = Skin(bush, d); if (r <= 0) return; var mid = new[] { d[0] * r, MIDDLE + d[1] * r, d[2] * r }; if (mid[1] < .09) return; var skin = Mixed(RED, DARK, Sculpt.Dice(k, 3) * .8);
            if (far) { Sprigs.Berry(m, fruit, new[] { mid[0] + d[0] * .008, mid[1] + d[1] * .008, mid[2] + d[2] * .008 }, SIZE * 1.75, false, d, skin); return; }
            var u = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .9 ? new double[] { 0, 1, 0 } : new double[] { 1, 0, 0 })); var v = Rounding.Cross(d, u); int many = 4 + (Sculpt.Dice(k, 7) > .5 ? 1 : 0); for (int q = 0; q < many; q++)
            {
                double a = 2 * Math.PI * q / many + k, off = SIZE * (1.0 + .7 * Sculpt.Dice(q, k + 21)), s = SIZE * (.86 + .3 * Sculpt.Dice(k, q + 11)), x = Math.Cos(a) * off, y = Math.Sin(a) * off, o = SIZE * (.35 + .4 * Sculpt.Dice(q, k)); Sprigs.Berry(m, fruit, new[] { mid[0] + u[0] * x + v[0] * y + d[0] * o, mid[1] + u[1] * x + v[1] * y + d[1] * o, mid[2] + u[2] * x + v[2] * y + d[2] * o }, s, false, d, Mixed(skin, LIGHT, Sculpt.Dice(q, k + 5) * .5));
            }
        }
        static double[] Mixed(double[] a, double[] b, double k) => new[] { a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k };
    }
}
