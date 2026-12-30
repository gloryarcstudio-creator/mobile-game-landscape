using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1131: the yards of the bigger sawmill and quarry: a pennant on its pole, a lamp, a kerb (Core/Upgraded)
    public class UpgradedTests
    {
        static (float[] p, float[] c) Old(string type) { var b = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(q => q.name == type); return (b.pos, b.col); }
        static (List<double> pos, List<double> col, List<int> rest) Made(string type) { var (p, c) = Old(type); var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Fittings.Strip(type, p, c, rest, pos, nor, col, tri)); Assert.IsFalse(pos.Concat(nor).Any(double.IsNaN)); return (pos, col, rest); }

        [TestCase("bld_sawmill2")]
        [TestCase("bld_quarry2")]
        public void ThePennantHangsAtItsPoleAndTheWindHasIt(string type)
        {
            var (pos, _, _) = Made(type); var high = Enumerable.Range(0, pos.Count / 3).Where(k => pos[k * 3 + 1] > .98 && Math.Abs(pos[k * 3 + 2] + .78) < .03 && pos[k * 3] > -.82 && pos[k * 3] < -.45).ToList(); Assert.Greater(high.Count, 60, "the cloth");
            Assert.That(high.Average(k => pos[k * 3 + 1]), Is.InRange(1.06, 1.18), "as high as the page's flag"); double Sway(int k) => Fittings.Sway(type, pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2]); Assert.Greater(high.Max(Sway), .6, "its loose end"); Assert.Less(high.OrderBy(k => pos[k * 3]).Take(6).Max(Sway), .10, "at the pole it is held");
            Assert.AreEqual(0, Fittings.Sway(type, -.86, 1.1, -.78), "the pole stands still"); Assert.AreEqual(0, Fittings.Sway(type.TrimEnd('2'), -.6, 1.1, -.78), "the smaller one has none");
        }

        [TestCase("bld_sawmill2")]
        [TestCase("bld_quarry2")]
        public void TheGlassOfTheLampStaysSoThatItGlows(string type)
        {
            var (p, c) = Old(type); var (pos, _, rest) = Made(type); int lamp = Quayside.Lamp(type); Assert.AreNotEqual(0, lamp); double Paint(double v) => v <= .0031308 ? v * 12.92 : 1.055 * Math.Pow(v, 1 / 2.4) - .055;
            var glass = rest.Where(k => Quayside.Near(lamp, c[k * 3], c[k * 3 + 1], c[k * 3 + 2]) || Quayside.Near(lamp, Paint(c[k * 3]), Paint(c[k * 3 + 1]), Paint(c[k * 3 + 2]))).ToList(); Assert.AreEqual(36, glass.Count, "one box of glass"); double top = glass.Max(k => p[k * 3 + 1]), low = glass.Min(k => p[k * 3 + 1]);
            double Reach(double from, double to) => Enumerable.Range(0, pos.Count / 3).Where(k => pos[k * 3 + 1] > from && pos[k * 3 + 1] < to && TerraMath.JsHypot(pos[k * 3] - .86, pos[k * 3 + 2] - .78) < .14).Select(k => pos[k * 3 + 1]).DefaultIfEmpty(-9).Max();
            Assert.AreEqual(low, Reach(0, low + .02), .012, "the post ends under the glass"); Assert.Greater(Reach(top, 2), top + .08, "a hood over it");
        }

        [Test]
        public void TheSmallerOnesKeepTheirGround()
        {
            foreach (string type in new[] { "bld_sawmill", "bld_quarry" }) { Assert.IsFalse(Upgraded.Is(type)); var (p, c) = Old(type); Assert.IsNull(Masonry.Of(type, p, c)); }
        }
    }
}
