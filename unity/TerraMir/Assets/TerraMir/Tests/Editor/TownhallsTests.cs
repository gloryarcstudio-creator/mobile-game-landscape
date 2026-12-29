using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1050: the people's hall and the stable (Core/Townhalls), and how snow lies on tiles (Core/Snowcaps)
    public class TownhallsTests
    {
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public float[] Page, Paint; public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public int Count => P.Count / 3; public IEnumerable<double[]> All => Enumerable.Range(0, Count).Select(At); }
        static readonly Dictionary<string, Shape> MADE = new Dictionary<string, Shape>();
        static Shape Of(string type) { if (MADE.TryGetValue(type, out var s)) return s; var b = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(q => q.name == type); s = new Shape { Page = (float[])b.pos.Clone(), Paint = b.col }; Hips.Straighten(type, s.Page); Assert.IsTrue(Fittings.Strip(type, s.Page, b.col, s.Rest, s.P, s.N, s.C, s.T), type); return MADE[type] = s; }

        [TestCase("bld_nhall")]
        [TestCase("bld_stable")]
        public void Shapes(string type)
        {
            var s = Of(type); Assert.That(s.T.Count / 3, Is.InRange(5000, type == "bld_stable" ? 32000 : 25000), "from step U1055 with its yard, its paddock and three bales; from step U1112 the hall with a kerb"); Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(double.IsNaN)); Assert.IsTrue(s.C.All(v => v >= 0 && v <= 1)); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
            double[] Edge(int i) { var v = Enumerable.Range(0, s.Page.Length / 3).Select(k => (double)s.Page[k * 3 + i]).ToList(); return new[] { v.Min(), v.Max() }; } for (int i = 0; i < 3; i += 2) { Assert.Greater(s.All.Min(p => p[i]), Edge(i)[0] - (type == "bld_nhall" ? .10 : .02)); Assert.Less(s.All.Max(p => p[i]), Edge(i)[1] + (type == "bld_nhall" ? .10 : .02)); } Assert.AreEqual(Edge(1)[1], s.All.Max(p => p[1]), .13); Assert.Greater(s.All.Min(p => p[1]), type == "bld_nhall" ? -.17 : -.05);
        }

        // no wedge of the page is left under the tiles, and the tiles have the shades by which a player's paint knows them
        [TestCase("bld_nhall", 1.89, -1.05)]
        [TestCase("bld_stable", 1.65, -1.15)]
        public void TheRoofIsLaidWhereItWas(string type, double top, double mid)
        {
            var s = Of(type); int laid = Workshops.Roof(type); Assert.GreaterOrEqual(laid, 0); bool Tile(int k) { double r = Evening.ToSrgb(s.C[k * 3]) * 255 / (laid >> 16 & 255), g = Evening.ToSrgb(s.C[k * 3 + 1]) * 255 / (laid >> 8 & 255), b = Evening.ToSrgb(s.C[k * 3 + 2]) * 255 / (laid & 255); return Math.Abs(r - g) < .004 && Math.Abs(b - g) < .004; }
            var tiles = Enumerable.Range(0, s.Count).Where(Tile).Select(s.At).Where(p => Math.Abs(p[0]) > 1.0).ToList(); Assert.Greater(tiles.Count, 2000); Assert.AreEqual(top, tiles.Max(p => p[1]), .04); Assert.AreEqual(-tiles.Min(p => p[2]) + mid, tiles.Max(p => p[2]) - mid, .02, "both slopes reach as far");
            Assert.IsFalse(s.Rest.Any(k => Math.Abs(s.Page[k * 3]) > 1.0 && s.Page[k * 3 + 2] < 0 && s.Page[k * 3 + 1] > top - .30), "a wedge of the page");
        }

        [Test]
        public void OneWalksInThroughThePorch()
        {
            var s = Of("bld_nhall"); Assert.IsFalse(s.All.Any(p => Math.Abs(p[0]) < .36 && p[2] > -.02 && p[2] < 1.2 && p[1] > .10 && p[1] < .82), "the way to the door"); Assert.IsFalse(s.All.Any(p => Math.Abs(p[0]) > .56 && Math.Abs(p[0]) < 1.45 && p[2] > -.33 && p[2] < 0 && p[1] > .40 && p[1] < .84), "before the windows");
            foreach (int side in new[] { -1, 1 }) { var post = s.All.Where(p => Math.Abs(p[0] - side * .45) < .05 && Math.Abs(p[2] - .38) < .05).ToList(); Assert.AreEqual(.08, post.Min(p => p[1]), .01); Assert.Greater(post.Max(p => p[1]), .96); }
            var glow = Evening.Lin(Quayside.Lamp("nhall")); var glass = Enumerable.Range(0, s.Count).Where(k => Enumerable.Range(0, 3).All(i => Math.Abs(s.C[k * 3 + i] - glow[i]) < 1e-6)).Select(s.At).ToList(); Assert.Greater(glass.Count, 20); Assert.IsTrue(glass.All(p => p[1] > .85 && p[1] < .96 && Math.Abs(p[0]) < .04), "the lantern hangs under the porch");
        }

        [Test]
        public void TheBellHangsInTheOpen()
        {
            var s = Of("bld_nhall"); var gold = Enumerable.Range(0, s.Count).Where(k => s.P[k * 3 + 1] > 1.95 && s.P[k * 3 + 1] < 2.12 && Math.Abs(s.P[k * 3]) < .2 && s.C[k * 3] > .5 && s.C[k * 3 + 2] < .2).Select(s.At).ToList(); Assert.Greater(gold.Count, 80); double r = gold.Max(p => Math.Sqrt(p[0] * p[0] + (p[2] + 1.05) * (p[2] + 1.05))); Assert.That(r, Is.InRange(.05, .09)); Assert.IsFalse(s.All.Any(p => Math.Max(Math.Abs(p[0]), Math.Abs(p[2] + 1.05)) > .08 && Math.Max(Math.Abs(p[0]), Math.Abs(p[2] + 1.05)) < .20 && Math.Min(Math.Abs(p[0]), Math.Abs(p[2] + 1.05)) < .09 && p[1] > 1.98 && p[1] < 2.07), "nothing before it");
            Assert.IsFalse(s.Rest.Any(k => Math.Abs(s.Page[k * 3]) < .2 && Math.Abs(s.Page[k * 3 + 2] + 1.05) < .2 && s.Page[k * 3 + 1] > 1.7 && s.Page[k * 3 + 1] < 2.6), "the page's dark boards are gone");
        }

        // snow lies on a tiled roof as on one of boards: white at the ridge, bare at the eaves, one tile like its neighbour. Every tile by itself was white from edge to edge
        [TestCase("bld_nhall", 1.89, 1.08)]
        [TestCase("bld_stable", 1.65, .81)]
        public void SnowLeavesTheEavesFree(string type, double ridge, double eave)
        {
            var s = Of(type); var nor = s.N.Select(v => (float)v).ToArray(); var on = Snowcaps.Lie(s.P.Select(v => (float)v).ToArray(), nor, s.T.ToArray()); int bare = 0, white = 0; for (int k = 0; k < s.Count; k++)
            {
                double y = s.P[k * 3 + 1], up = s.N[k * 3 + 1]; if (up < .5 || up > .9 || Math.Abs(s.P[k * 3]) < 1.05 || Math.Abs(s.P[k * 3]) > 1.5 || on[k] == Snowcaps.NONE || on[k] > Snowcaps.LEVEL + 3) continue; if (y < eave + (ridge - eave) * .22 && y > eave - .03) { bare++; Assert.Less(on[k], Snowcaps.LEVEL, string.Join(" ", s.At(k))); } if (y > eave + (ridge - eave) * .45 && y < ridge) { white++; Assert.Greater(on[k], Snowcaps.LEVEL, string.Join(" ", s.At(k))); }
            }
            Assert.Greater(bare, 100); Assert.Greater(white, 200);
        }
    }
}
