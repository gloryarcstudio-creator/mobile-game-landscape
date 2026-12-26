// The old apple trees when their fruit is ripe (step U937). The page has a tree for each state: orchMesh in blossom, fruitMesh with apples. Only the first was brought over, so from the day the garden house stood
// again the four old trees beside it vanished from the map while their apples were ripe, and residents picked apples off nothing. Here the ripe tree is the same tree as the one in blossom: where its flowers were
// hangs the fruit, so that it keeps its shape when it changes.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Orchard
    {
        public const string RIPE = "fruit"; const double APART = .16, SIZE = .043, HANG = .030;      // the name of its mesh; how far apart the apples are, how large, how far under the flower
        static readonly double[] RED = Evening.Lin(0xcf2f24), WINE = Evening.Lin(0xa81f22), SUNNY = Evening.Lin(0xf0a23c), STALK = Evening.Lin(0x5b4020);

        public static bool Bears(LandShape land) => land.ArtRevision >= 455;      // the frozen page's lists know nothing of it
        // a tree of the garden house, whatever it carries
        public static bool Old(int obj) => obj == Flora.T_ORCHARD || obj == Flora.T_FRUIT;

        static bool Petal(float[] col, int v) => col[v * 3] > .9f && col[v * 3 + 1] < .55f;      // the flowers of the groves are of one colour, and nothing else on the tree is so pink

        // where the apples hang: the flowers, those too near to another left out
        public static List<double[]> Places(MeshData bloom)
        {
            var at = new List<double[]>(); for (int t = 0; t + 2 < bloom.idx.Length; t += 3)
            {
                int a = bloom.idx[t], b = bloom.idx[t + 1], c = bloom.idx[t + 2]; if (!Petal(bloom.col, a) || !Petal(bloom.col, b) || !Petal(bloom.col, c)) continue; var m = new double[3]; for (int q = 0; q < 3; q++) m[q] = (bloom.pos[a * 3 + q] + bloom.pos[b * 3 + q] + bloom.pos[c * 3 + q]) / 3.0;
                if (at.TrueForAll(o => (o[0] - m[0]) * (o[0] - m[0]) + (o[1] - m[1]) * (o[1] - m[1]) + (o[2] - m[2]) * (o[2] - m[2]) > APART * APART)) at.Add(m);
            }
            return at;
        }

        // the tree itself (its flowers left out), with apples at those places; far: rounder ones are not to be seen
        public static MeshData Ripe(MeshData tree, List<double[]> places, bool far)
        {
            var pos = new List<float>(); var nor = new List<float>(); var col = new List<float>(); var twig = new List<float>(); var idx = new List<int>(); var now = new int[tree.n];
            for (int v = 0; v < tree.n; v++)
            {
                if (Petal(tree.col, v)) { now[v] = -1; continue; } now[v] = pos.Count / 3; for (int q = 0; q < 3; q++) { pos.Add(tree.pos[v * 3 + q]); nor.Add(tree.nor[v * 3 + q]); col.Add(tree.col[v * 3 + q]); twig.Add(tree.twig[v * 3 + q]); }
            }
            for (int t = 0; t + 2 < tree.idx.Length; t += 3) { int a = now[tree.idx[t]], b = now[tree.idx[t + 1]], c = now[tree.idx[t + 2]]; if (a < 0 || b < 0 || c < 0) continue; idx.Add(a); idx.Add(b); idx.Add(c); }
            for (int k = 0; k < places.Count; k++) Apple(places[k], k, far);
            return new MeshData { name = tree.name, n = pos.Count / 3, pos = pos.ToArray(), nor = nor.ToArray(), col = col.ToArray(), twig = twig.ToArray(), own = new float[0], idx = idx.ToArray(), first = new float[0] };

            int Corner(double x, double y, double z, double nx, double ny, double nz, double[] c, double k)
            {
                double l = Math.Sqrt(nx * nx + ny * ny + nz * nz); if (l < 1e-9) l = 1; pos.Add((float)x); pos.Add((float)y); pos.Add((float)z); nor.Add((float)(nx / l)); nor.Add((float)(ny / l)); nor.Add((float)(nz / l)); for (int q = 0; q < 3; q++) { col.Add((float)(c[q] * k)); twig.Add(0); } return pos.Count / 3 - 1;
            }
            void Apple(double[] at, int k, bool plain)
            {
                double r = SIZE * (.88 + .26 * TerraMath.Hash(k, 11)), out_ = Math.Sqrt(at[0] * at[0] + at[2] * at[2]), sx = out_ > 1e-6 ? at[0] / out_ : 1, sz = out_ > 1e-6 ? at[2] / out_ : 0, y0 = at[1] - HANG; int round = plain ? 5 : 9, rows = plain ? 3 : 6, first = pos.Count / 3;
                for (int j = 0; j <= rows; j++)
                {
                    double v = Math.PI * j / rows, up = Math.Cos(v), wide = Math.Sin(v), dent = up > .8 ? (up - .8) * .9 : 0;      // drawn in at the stalk
                    for (int i = 0; i < round; i++)
                    {
                        double a = Math.PI * 2 * i / round, x = Math.Cos(a) * wide, z = Math.Sin(a) * wide, sun = Math.Max(0, (x * sx + z * sz) * .55 + up * .45); var c = new double[3]; double wine = TerraMath.Hash(k, 5) * .7, gold = Math.Min(.85, sun * (.35 + .6 * TerraMath.Hash(k, 23)));
                        for (int q = 0; q < 3; q++) { double skin = RED[q] + (WINE[q] - RED[q]) * wine; c[q] = skin + (SUNNY[q] - skin) * gold * gold; }
                        Corner(at[0] + x * r, y0 + (up - dent) * r * .92, at[2] + z * r, x, up, z, c, dent > 0 ? .8 : up < -.7 ? .7 : 1);
                    }
                }
                for (int j = 0; j < rows; j++) for (int i = 0; i < round; i++)
                {
                    int a = first + j * round + i, b = first + j * round + (i + 1) % round, c = a + round, d = b + round; if (j > 0) { idx.Add(a); idx.Add(b); idx.Add(c); } if (j < rows - 1) { idx.Add(b); idx.Add(d); idx.Add(c); }
                }
                if (plain) return; int s = pos.Count / 3; for (int q = 0; q < 2; q++) for (int i = 0; i < 3; i++) { double a = Math.PI * 2 * i / 3; Corner(at[0] + Math.Cos(a) * .0045, y0 + r * .70 + q * r * .85, at[2] + Math.Sin(a) * .0045, Math.Cos(a), 0, Math.Sin(a), STALK, 1); }
                for (int i = 0; i < 3; i++) { int a = s + i, b = s + (i + 1) % 3; idx.Add(a); idx.Add(a + 3); idx.Add(b); idx.Add(b); idx.Add(a + 3); idx.Add(b + 3); }
            }
        }
    }
}
