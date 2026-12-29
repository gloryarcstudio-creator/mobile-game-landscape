// What lies flat on a meadow follows the ground under it (step U1101).
using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class CarpetTests
    {
        // a round plate of N corners, r wide, and its matrix at a place of the map (the picture's z is the map's turned round)
        const int N = 12;
        static (List<double> pos, List<int> tri) Plate(double r) { var pos = new List<double> { 0, 0, 0 }; var tri = new List<int>(); for (int k = 0; k < N; k++) { double w = 2 * Math.PI * k / N; pos.AddRange(new[] { Math.Cos(w) * r, 0, Math.Sin(w) * r }); tri.AddRange(new[] { 0, 1 + (k + 1) % N, 1 + k }); } return (pos, tri); }
        static double[] At(double x, double y, double z, double size = 1, double turn = 0) { double c = Math.Cos(turn) * size, s = Math.Sin(turn) * size; return new[] { c, 0, s, x, 0, size, 0, y, -s, 0, c, -z }; }
        static double Side(List<double> pos, int a, int b) { double x = pos[a * 3] - pos[b * 3], y = pos[a * 3 + 1] - pos[b * 3 + 1], z = pos[a * 3 + 2] - pos[b * 3 + 2]; return Math.Sqrt(x * x + y * y + z * z); }
        static double Area(List<double> pos, List<int> tri) { double sum = 0; for (int t = 0; t < tri.Count; t += 3) { int a = tri[t] * 3, b = tri[t + 1] * 3, c = tri[t + 2] * 3; sum += (pos[b + 2] - pos[a + 2]) * (pos[c] - pos[a]) - (pos[b] - pos[a]) * (pos[c + 2] - pos[a + 2]); } return sum / 2; }

        [Test]
        public void ItIsCutFineAndHasNoGaps([Values(.12, .4, 1.1)] double r)
        {
            var (pos, tri) = Plate(r); double was = Area(pos, tri); var halves = new List<(int a, int b)>(); int corners = pos.Count / 3; Carpet.Cut(pos, tri, 1, halves);
            Assert.AreEqual(pos.Count / 3 - corners, halves.Count); Assert.AreEqual(was, Area(pos, tri), 1e-9, "as large as before, every triangle the same way round");
            var sides = new Dictionary<(int, int), int>(); for (int t = 0; t < tri.Count; t += 3) for (int k = 0; k < 3; k++) { int a = tri[t + k], b = tri[t + (k + 1) % 3]; Assert.LessOrEqual(Side(pos, a, b), Carpet.STEP + 1e-9); sides.TryGetValue((a, b), out int n); Assert.AreEqual(0, n); sides[(a, b)] = 1; }
            // a side without a neighbour lies on the rim of the plate: elsewhere it would be a gap
            double inner = r * Math.Cos(Math.PI / N) - 1e-9; foreach (var (a, b) in sides.Keys) if (!sides.ContainsKey((b, a))) { double x = (pos[a * 3] + pos[b * 3]) / 2, z = (pos[a * 3 + 2] + pos[b * 3 + 2]) / 2; Assert.GreaterOrEqual(Math.Sqrt(x * x + z * z), inner); }
            for (int k = 0; k < halves.Count; k++) for (int i = 0; i < 3; i++) Assert.AreEqual((pos[halves[k].a * 3 + i] + pos[halves[k].b * 3 + i]) / 2, pos[(corners + k) * 3 + i], 1e-12);
        }

        [Test]
        public void EveryCornerLiesOnTheGround([Values(0, .7, 2.6)] double turn, [Values(1, 1.7)] double size)
        {
            double Ground(double x, double z) => 2 + .3 * Math.Sin(x * 1.3) + .2 * (z - 5) * (z - 5); var (pos, tri) = Plate(.3); Carpet.Cut(pos, tri, size, new List<(int, int)>()); int n = pos.Count / 3;
            var at = At(4, Ground(4, 5.4) + .004, 5.4, size, turn); Assert.IsTrue(Carpet.Upright(at)); Assert.IsTrue(Carpet.Needed(pos, at, Ground, (x, z, y) => Ground(x, z))); double[] up = new double[n], dx = new double[n], dz = new double[n]; Carpet.Lay(pos, at, Ground, (x, z, y) => Ground(x, z), up, dx, dz);
            for (int k = 0; k < n; k++)
            {
                double a = pos[k * 3], c = pos[k * 3 + 2], x = at[0] * a + at[2] * c + at[3], z = -(at[8] * a + at[10] * c + at[11]), y = at[7] + size * (pos[k * 3 + 1] + up[k]); Assert.AreEqual(Ground(x, z) + .004 + Carpet.OVER, y, 1e-9);
                // the slope for the light: a step along the model's own x, and one along its own z
                const double E = 1e-3; Assert.AreEqual((Ground(x + E * at[0], z - E * at[8]) - Ground(x, z)) / E / size, dx[k], .03); Assert.AreEqual((Ground(x + E * at[2], z - E * at[10]) - Ground(x, z)) / E / size, dz[k], .03);
            }
        }

        [Test]
        public void LevelGroundNeedsNothingAndACliffDoesNotTearIt()
        {
            var (pos, tri) = Plate(.3); var at = At(4, 2, 5); Assert.IsFalse(Carpet.Needed(pos, at, (x, z) => 2 + .004 * Math.Sin(x), (x, z, y) => 2)); Func<double, double, double> cliff = (x, z) => x > 4.1 ? 9 : 2; Assert.IsTrue(Carpet.Needed(pos, at, cliff, (x, z, y) => 2));
            int n = pos.Count / 3; double[] up = new double[n], dx = new double[n], dz = new double[n]; Carpet.Lay(pos, at, cliff, (x, z, y) => 2, up, dx, dz); foreach (double u in up) Assert.LessOrEqual(u, Carpet.MOST + Carpet.OVER + 1e-9); foreach (double d in dx) Assert.LessOrEqual(Math.Abs(d), Carpet.STEEP + 1e-9);
            Assert.IsFalse(Carpet.Needed(pos, At(4, 2.3, 5), cliff, (x, z, y) => 2), "a hammock hangs between its trees");
            var tilted = At(4, 2, 5); tilted[1] = .3; Assert.IsFalse(Carpet.Upright(tilted), "what is thrown or leans is not laid out");
        }

        [Test]
        public void TheDrawnGroundIsTheOneOfTheTriangles()
        {
            var land = new SceneRig().land; land.ArtRevision = 455; var net = new LandSurface(land, false); net.RebuildAll(); int S = LandSurface.S, seen = 0; double most = 0;
            for (int j = 8; j < 60; j += 3) for (int i = 6; i < 60; i += 3)
            {
                int v = (j * S + 3) * net.NX + i * S + 2; if (land.Heights[land.Idx(i, j)] < 1) continue; seen++; int w = net.CutAcross(v) ? v + net.NX + 1 : v + net.NX, u = net.CutAcross(v) ? v : v + 1;
                Assert.AreEqual(net.Hgt[v], net.Drawn(net.PosX[v], net.PosZ[v]), .004, "a corner");
                // the middle of the side by which the square is cut in two
                Assert.AreEqual((net.Hgt[u] + net.Hgt[w]) / 2, net.Drawn((net.PosX[u] + net.PosX[w]) / 2, (net.PosZ[u] + net.PosZ[w]) / 2), .006, "between two corners"); most = Math.Max(most, Math.Abs(net.Drawn(net.PosX[v], net.PosZ[v]) - land.Below(net.PosX[v], net.PosZ[v])));
            }
            Assert.Greater(seen, 60); Assert.Less(most, .1, "near to the ground as it is reckoned");
            // whoever has put a thing on the ground, by whichever reckoning, is understood
            double x0 = 12.3, z0 = 14.6; foreach (double g in new[] { net.Drawn(x0, z0), land.Below(x0, z0), land.SampleY(x0, z0) }) Assert.AreEqual(g, Carpet.Stood(land, net, x0, z0, g), 1e-12);
        }
    }
}
