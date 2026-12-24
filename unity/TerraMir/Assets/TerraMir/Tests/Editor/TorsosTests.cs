// Step U763: the trunks of four-legged animals (Core/Torsos).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class TorsosTests
    {
        const int S = 9; const double V = .06, W = .065, U = .21, HIGH = .36;
        [TearDown] public void After() => Torsos.Works = true;

        static void Box(List<float> c, double x, double y, double z, double hx, double hy, double hz, float red)
        {
            var o = new[] { x, y, z }; var h = new[] { hx, hy, hz };
            for (int f = 0; f < 6; f++) { int n = f / 2, u = (n + 1) % 3, v = (n + 2) % 3; double s = f % 2 == 0 ? 1 : -1; foreach (var (i, j) in s > 0 ? new[] { (-1, -1), (1, -1), (1, 1), (-1, -1), (1, 1), (-1, 1) } : new[] { (-1, -1), (1, 1), (1, -1), (-1, -1), (-1, 1), (1, 1) }) { var p = new double[S]; p[n] = o[n] + h[n] * s; p[u] = o[u] + h[u] * i; p[v] = o[v] + h[v] * j; p[3 + n] = s; p[6] = red; p[7] = p[8] = .3; foreach (double q in p) c.Add((float)q); } }
        }
        // a deer: a trunk along z, four legs, a neck
        static List<float> Deer(bool legs = true)
        {
            var c = new List<float>(); Box(c, 0, HIGH, 0, V, W, U, .3f); if (legs) foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Box(c, .045 * a, .155, .16 * b, .017, .145, .017, .3f); Box(c, 0, .47, .2, .033, .1, .035, .3f); return c;
        }
        static (List<float>, List<int>) Made(List<float> c, bool trunk) { Torsos.Works = trunk; var into = new List<float>(); var tri = new List<int>(); Curves.Shape(new List<float>(c), S, Rounding.LIVING, -1, into, tri, -1, 1); return (into, tri); }
        static IEnumerable<int> All(List<float> c) => Enumerable.Range(0, c.Count / S);

        // the share of the triangles whose light comes from behind (deep in a joint a skin has some)
        static double Inside(List<float> c, List<int> tri)
        {
            int off = 0; for (int t = 0; t < tri.Count; t += 3) { int a = tri[t] * S, b = tri[t + 1] * S, d = tri[t + 2] * S; double ux = c[b] - c[a], uy = c[b + 1] - c[a + 1], uz = c[b + 2] - c[a + 2], vx = c[d] - c[a], vy = c[d + 1] - c[a + 1], vz = c[d + 2] - c[a + 2]; if ((uy * vz - uz * vy) * c[a + 3] + (uz * vx - ux * vz) * c[a + 4] + (ux * vy - uy * vx) * c[a + 5] < -1e-9) off++; } return off * 3.0 / tri.Count;
        }

        [Test]
        public void ADeerHasATrunkAndNoBox()
        {
            var (was, old) = Made(Deer(), false); var (now, tri) = Made(Deer(), true); double Corner(List<float> c) => All(c).Where(k => Math.Abs(c[k * S + 2]) < .157).Max(k => Math.Min(Math.Abs(c[k * S]) / V, (c[k * S + 1] - HIGH) / W)); Assert.Less(Corner(was), .76); Assert.Less(Corner(now), .74, "round across, not a box");
            double Low(double z) => All(now).Where(k => Math.Abs(now[k * S]) < .035 && Math.Abs(now[k * S + 2] - z) < .045).Min(k => now[k * S + 1]); double Top(double z) => All(now).Where(k => Math.Abs(now[k * S]) < .035 && Math.Abs(now[k * S + 2] - z) < .045).Max(k => now[k * S + 1]);
            Assert.Greater(Low(-.1), Low(.1) + .008, "the belly is drawn up before the hind legs"); Assert.Less(Low(.1), HIGH - W, "a deep chest"); Assert.Less(Top(0), Top(-.1), "the back dips a little"); double End(double z) => All(now).Where(k => Math.Abs(now[k * S + 2] - z) < .03 && now[k * S + 1] > .3 && now[k * S + 1] < .42).Max(k => Math.Abs(now[k * S])); Assert.Less(All(now).Where(k => now[k * S + 2] < -.197 && now[k * S + 1] > .3).Max(k => Math.Abs(now[k * S])), .8 * End(-.1), "a round rump");
            foreach (int t in tri) Assert.IsTrue(t >= 0 && t < now.Count / S); foreach (float v in now) Assert.IsFalse(float.IsNaN(v)); foreach (int k in All(now)) Assert.AreEqual(1, Math.Sqrt(now[k * S + 3] * now[k * S + 3] + now[k * S + 4] * now[k * S + 4] + now[k * S + 5] * now[k * S + 5]), .02, "light"); Assert.Less(tri.Count / 3, 4500);
            Assert.Less(Inside(now, tri), Inside(was, old) + .005, "seen from outside as before");
        }

        [Test]
        public void ItStandsAndLooksWhereItDid()
        {
            var (was, _) = Made(Deer(), false); var (now, _) = Made(Deer(), true); double Edge(List<float> c, int i, double from, double to, bool high) { var q = All(c).Where(k => c[k * S + 1] >= from && c[k * S + 1] <= to).Select(k => (double)c[k * S + i]); return high ? q.Max() : q.Min(); }
            for (int i = 0; i < 3; i++) foreach (bool high in new[] { false, true }) { Assert.AreEqual(Edge(was, i, 0, .12, high), Edge(now, i, 0, .12, high), .002, "the feet"); Assert.AreEqual(Edge(was, i, .52, 1, high), Edge(now, i, .52, 1, high), .004, "the head"); Assert.AreEqual(Edge(was, i, -1, 1, high), Edge(now, i, -1, 1, high), .012, "as large as it was"); }
        }

        [Test]
        public void WithoutLegsItIsNoTrunk()
        {
            var (was, a) = Made(Deer(false), false); var (now, b) = Made(Deer(false), true); Assert.AreEqual(a.Count, b.Count); for (int k = 0; k < was.Count; k++) Assert.AreEqual(was[k], now[k]);
        }

        [Test]
        public void TheStripesOfAPigletLieOnItsSides()
        {
            double[] X = { 1, 0, 0 }, Y = { 0, 1, 0 }, Z = { 0, 0, 1 }; double[][] B(double x, double y, double z, double hx, double hy, double hz) => new[] { new[] { x, y, z }, new[] { hx, 0, 0 }, new[] { 0, hy, 0 }, new[] { 0, 0, hz } }; var l = new List<double[][]> { B(0, .1, 0, .06, .05, .1), B(-.061, .11, 0, .006, .03, .09), B(.035, .152, 0, .01, .006, .095), B(0, .11, .13, .045, .04, .04) };
            Torsos.Press(l); Assert.AreEqual(-.063, l[1][0][0] - .006, 1e-9); Assert.AreEqual(.1525, l[2][0][1] + .006, 1e-9); Assert.AreEqual(.13, l[3][0][2], "the head stays");
        }
    }
}
