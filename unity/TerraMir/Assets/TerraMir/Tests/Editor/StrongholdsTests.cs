using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1049: the mountain fort as it is restored (Core/Strongholds)
    public class StrongholdsTests
    {
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public float[] Page; public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public int Count => P.Count / 3; public IEnumerable<double[]> All => Enumerable.Range(0, Count).Select(At); }
        static Shape fort; static Shape Fort() { if (fort != null) return fort; var b = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes).First(q => q.Type == "fort"); var s = new Shape { Page = b.Pos }; Assert.IsTrue(Fittings.Strip("fort", b.Pos, b.Col, s.Rest, s.P, s.N, s.C, s.T)); return fort = s; }
        static bool Dye(Shape s, int k, double r, double g, double b) { double x = s.C[k * 3] / r; return x > .4 && Math.Abs(s.C[k * 3 + 1] / g - x) < .02 && Math.Abs(s.C[k * 3 + 2] / b - x) < .02; }

        [Test]
        public void ItStandsWhereItStood()
        {
            var s = Fort(); Assert.That(s.T.Count / 3, Is.InRange(20000, 35000)); var all = s.All.ToList(); Assert.Greater(all.Min(p => p[1]), .04); Assert.IsTrue(all.All(p => Math.Abs(p[0]) < 2.13 && Math.Abs(p[2]) < 2.13), "on its own ground"); double top = Enumerable.Range(0, s.Page.Length / 3).Max(k => (double)s.Page[k * 3 + 1]); Assert.Less(all.Max(p => p[1]), top + .02, "the flag is still the highest");
        }

        // every pane that is lit in the evening has its glass just behind it, and nothing before it but the leads
        [Test]
        public void ThePanesAreFree()
        {
            var s = Fort(); var slits = Fittings.Slits("fort"); Assert.AreEqual(8, slits.Count); foreach (var g in slits)
            {
                double nx = Math.Sin(g[3]), nz = Math.Cos(g[3]); double[] In(double[] p) => new[] { (p[0] - g[0]) * nz - (p[2] - g[2]) * nx, p[1] - g[1], (p[0] - g[0]) * nx + (p[2] - g[2]) * nz };
                var near = Enumerable.Range(0, s.Count).Select(k => (k, In(s.At(k)))).Where(q => Math.Abs(q.Item2[0]) < g[4] / 2 + .002 && Math.Abs(q.Item2[1]) < g[5] / 2 + .002 && q.Item2[2] > -.012 && q.Item2[2] < .06).ToList();
                Assert.AreEqual(5, near.Count(q => Dye(s, q.k, .070, .210, .270) && q.Item2[2] < 0 && q.Item2[2] > -.010), "the glass of the window at " + string.Join(" ", g)); Assert.IsFalse(near.Any(q => q.Item2[2] > 0 && Math.Abs(q.Item2[0]) < g[4] / 2 - .003 && Math.Abs(q.Item2[1]) < g[5] / 2 - .003 && !Dye(s, q.k, .085, .092, .105)), "before the window at " + string.Join(" ", g));
            }
        }

        [Test]
        public void TheDoorIsFreeBetweenTwoLanterns()
        {
            var s = Fort(); Assert.IsFalse(s.All.Any(p => Math.Abs(p[0] + .25) < .150 && p[1] > .105 && p[1] < .535 && p[2] > .30 && p[2] < .60)); Assert.AreEqual(Herds.GLOWS, Quayside.Lamp("fort"));
            var glow = Evening.Lin(Herds.GLOWS); var glass = Enumerable.Range(0, s.Count).Where(k => Enumerable.Range(0, 3).All(i => Math.Abs(s.C[k * 3 + i] - glow[i]) < 1e-6)).Select(s.At).ToList(); foreach (var (x, z) in new[] { (-.585, .36), (.085, .36), (-.315, 1.952), (.315, 1.952) }) Assert.Greater(glass.Count(p => Math.Abs(p[0] - x) < .04 && Math.Abs(p[2] - z) < .04), 20, x + " " + z); Assert.IsTrue(glass.All(p => p[1] > .55 && p[1] < .76));
        }

        // snow buries whatever stands up only a little over a roof: a battlement is a block higher than that, or half of its sides were white
        [Test]
        public void TheBattlementsStandOutOfTheSnow()
        {
            var s = Fort(); var pos = s.P.Select(v => (float)v).ToArray(); var nor = s.N.Select(v => (float)v).ToArray(); var on = Snowcaps.Lie(pos, nor, s.T.ToArray()); Assert.IsNotNull(on); int sides = 0, tops = 0; for (int t = 0; t < s.T.Count; t += 3)
            {
                var k = new[] { s.T[t], s.T[t + 1], s.T[t + 2] }; var y = k.Select(v => s.P[v * 3 + 1]).ToArray(); double high = y.Max() - y.Min(); var at = s.At(k[0]); bool wall = y.Min() > .795 && y.Max() < .97 && Math.Max(Math.Abs(at[0]), Math.Abs(at[2])) > 1.6 && Math.Min(Math.Abs(at[0]), Math.Abs(at[2])) < 1.25 && !(at[2] > 1.4 && Math.Abs(at[0]) < .6); bool keep = y.Min() > 2.13 && y.Max() < 2.42 && Math.Max(Math.Abs(at[0] + .25), Math.Abs(at[2] + .3)) > .55; if (!wall && !keep) continue;
                if (Math.Abs(s.N[k[0] * 3 + 1]) < .01 && high > .09) { sides++; Assert.IsTrue(k.All(v => on[v] == Snowcaps.NONE), string.Join(" ", at)); } else if (s.N[k[0] * 3 + 1] > .5 && y.Min() > (keep ? 2.34 : .94)) { tops++; Assert.IsTrue(k.All(v => on[v] > Snowcaps.LEVEL - 2), string.Join(" ", at)); }
            }
            Assert.Greater(sides, 200); Assert.Greater(tops, 80);
        }

        // what burns has no snow on it
        [Test]
        public void NoSnowLiesOnTheFire()
        {
            var s = Fort(); var pos = s.P.Select(v => (float)v).ToArray(); var on = Snowcaps.Lie(pos, s.N.Select(v => (float)v).ToArray(), s.T.ToArray()); double Far(int k) => Math.Sqrt(Math.Pow(s.P[k * 3] - Garrison.FIRE[0], 2) + Math.Pow(s.P[k * 3 + 2] - Garrison.FIRE[2], 2)); var fire = Enumerable.Range(0, s.Count).Where(k => s.P[k * 3 + 1] > 2.15 && Far(k) < .20).ToList(); Assert.Greater(fire.Count, 500);
            Assert.IsTrue(fire.Any(k => on[k] != Snowcaps.NONE)); var before = (float[])on.Clone(); Snowcaps.Melt(pos, on, Garrison.FIRE, .21); Assert.IsTrue(fire.All(k => on[k] == Snowcaps.NONE)); Assert.IsTrue(Enumerable.Range(0, s.Count).Where(k => Far(k) > .22 || s.P[k * 3 + 1] < 2.1).All(k => on[k] == before[k]), "the rest keeps it");
        }

        // the ladder stands on the paving and leans on the edge of the wall; the bucket hangs over the water, inside the ring of stones
        [Test]
        public void TheLadderReachesTheWallAndTheBucketTheWater()
        {
            var s = Fort(); var ladder = s.All.Where(p => p[0] > -1.57 && p[0] < -1.22 && Math.Abs(p[2] + .56) < .12 && p[1] < .95).ToList(); Assert.Greater(ladder.Count, 100); Assert.AreEqual(.08, ladder.Min(p => p[1]), .02); Assert.Greater(ladder.Max(p => p[1]), .84); Assert.Less(ladder.Where(p => p[1] > .84).Max(p => p[0]), -1.50);
            var pail = Enumerable.Range(0, s.Count).Select(s.At).Where(p => Math.Sqrt(Math.Pow(p[0] - .85, 2) + Math.Pow(p[2] - .631, 2)) < .055 && p[1] > .25 && p[1] < .33).ToList(); Assert.Greater(pail.Count, 60); var ring = s.All.Where(p => p[1] > .09 && p[1] < .245 && Math.Abs(p[0] - .85) < .30 && Math.Abs(p[2] - .60) < .30).Select(p => Math.Sqrt(Math.Pow(p[0] - .85, 2) + Math.Pow(p[2] - .60, 2))).ToList(); Assert.Greater(ring.Count(r => r > .10 && r < .19), 300);
        }
    }
}
