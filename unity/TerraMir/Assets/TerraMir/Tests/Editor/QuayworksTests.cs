using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1046: what stands on the harbour's quay, and the windows of its houses (Core/Quayworks, Core/Fishhouses)
    public class QuayworksTests
    {
        static readonly BuildingMesh[] ALL = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/harbour").bytes).ToArray();
        static readonly BuildingMesh QUAY = ALL.Single(b => b.Type == "harbour3");
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public int Count => P.Count / 3; public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public IEnumerable<double[]> All => Enumerable.Range(0, Count).Select(At); }
        static readonly Shape MADE = Made();
        static Shape Made() { var s = new Shape(); Assert.IsTrue(Quayworks.Strip(QUAY, s.Rest, s.P, s.N, s.C, s.T)); return s; }
        static double Away(double[] p, double[] o) => Math.Sqrt((p[0] - o[0]) * (p[0] - o[0]) + (p[2] - o[2]) * (p[2] - o[2]));
        static bool Paint(Shape s, int k, int rgb) => Enumerable.Range(0, 3).All(i => Math.Abs(Evening.ToSrgb(s.C[k * 3 + i]) * 255 - (rgb >> (16 - 8 * i) & 255)) < 1.5);

        [Test]
        public void Shapes()
        {
            var s = MADE; int n = s.Count; Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.IsTrue(s.T.All(k => k >= 0 && k < n)); Assert.That(s.T.Count / 3, Is.InRange(8000, 24000)); Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(double.IsNaN));
            for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
        }

        // only the pillar, the lantern and the two boxes go: thirteen parts of the page's quay; its boards, posts and stairs stay
        [Test]
        public void TheQuayStays()
        {
            var parts = Sculpt.Split(QUAY.Pos, QUAY.Col).ToList(); var rest = new HashSet<int>(MADE.Rest); Assert.AreEqual(MADE.Rest.Count, rest.Count); var gone = parts.Where(q => !rest.Contains(q.At[0])).ToList(); Assert.AreEqual(13, gone.Count); Assert.IsTrue(gone.All(q => q.At.All(k => !rest.Contains(k)))); Assert.AreEqual(QUAY.N, rest.Count + gone.Sum(q => q.At.Count()));
            foreach (var q in gone) Assert.IsTrue(new[] { Quayworks.LIGHTHOUSE, Quayworks.LANTERN, Quayworks.CRATE, Quayworks.POT }.Any(o => Away(new[] { q.Mid(0), 0, q.Mid(2) }, o) < .10), "each has something in its place");
            foreach (var other in new[] { "harbour0", "harbour4", "harbour7", "hall" }) Assert.IsFalse(Quayworks.Has(other));
        }

        // the new things stand where the old ones stood, on the boards, and leave the way free
        [Test]
        public void TheyStandInTheirPlaces()
        {
            bool Rope(double[] p) => Quayworks.TIED.Any(t => Away(p, new[] { t[0], 0, t[1] }) < .145 && Math.Abs(p[1] - t[2]) < .16) && Away(p, Quayworks.LIGHTHOUSE) > .1615; var ropes = MADE.All.Where(Rope).ToList(); Assert.Greater(ropes.Count, 900);
            var spots = new (double[] o, double r, double low, double high)[] { (Quayworks.LIGHTHOUSE, .235, 1.25, 2.757), (Quayworks.LANTERN, .215, 1.22, 2.256), (Quayworks.CRATE, .18, 1.28, 1.43), (Quayworks.POT, .23, 1.28, 1.44) };
            foreach (var (o, r, low, high) in spots) { var own = MADE.All.Where(p => !Rope(p) && Away(p, o) < r && spots.All(q => Away(p, q.o) / q.r >= Away(p, o) / r)).ToList(); Assert.Greater(own.Count, 400); Assert.GreaterOrEqual(own.Min(p => p[1]), low - .005); Assert.AreEqual(high, own.Max(p => p[1]), .03); } var lost = MADE.All.Where(p => !Rope(p) && spots.All(q => Away(p, q.o) >= q.r)).ToList(); Assert.IsEmpty(lost.Select(p => string.Join(" ", p)).Take(3), "something lies about");
            // the foot of the lighthouse passes between two posts
            foreach (var q in Sculpt.Split(QUAY.Pos, QUAY.Col)) if (q.Faces >= 64 && q.Hi[1] > 1.3 && q.Half(0) < .06 && Math.Abs(q.Mid(0) - Quayworks.LIGHTHOUSE[0]) < .4 && Math.Abs(q.Mid(2) - Quayworks.LIGHTHOUSE[2]) < .4) Assert.Greater(MADE.All.Where(p => !Rope(p) && p[1] < 1.36 && p[1] > 1.2).Min(p => Away(p, new[] { q.Mid(0), 0, q.Mid(2) })), .0585);
        }

        // the lamp of the lighthouse and the lantern shine all round, and Core/Quayside finds them, with two panes in the tower
        [Test]
        public void TheirLightsAreFound()
        {
            var s = MADE; var at = new List<double>(); var kind = new List<int>(); foreach (int k in s.T) at.AddRange(s.At(k)); for (int t = 0; t < s.T.Count; t += 3) { int k = s.T[t]; kind.Add(Quayside.Glass(Evening.ToSrgb(s.C[k * 3]), Evening.ToSrgb(s.C[k * 3 + 1]), Evening.ToSrgb(s.C[k * 3 + 2]))); }
            var all = Quayside.Find(at, kind); var lamps = all.Where(l => l.Kind == Quayside.LANTERN).OrderBy(l => l.Y).ToList(); Assert.AreEqual(2, lamps.Count); Assert.Less(Away(new[] { lamps[0].X, 0, lamps[0].Z }, Quayworks.LANTERN), .01); Assert.Less(Away(new[] { lamps[1].X, 0, lamps[1].Z }, Quayworks.LIGHTHOUSE), .01); Assert.That(lamps[1].Y, Is.InRange(2.4, 2.6)); Assert.AreEqual(2, all.Count(l => l.Kind == Quayside.PANE));
        }

        // ropes lie close round their posts
        [Test]
        public void RopesHoldTheirPosts()
        {
            var parts = Sculpt.Split(QUAY.Pos, QUAY.Col).ToList(); foreach (var t in Quayworks.TIED)
            {
                Assert.IsTrue(parts.Any(q => q.Faces >= 64 && Math.Abs(q.Mid(0) - t[0]) < .002 && Math.Abs(q.Mid(2) - t[1]) < .002 && q.Lo[1] < t[2] - .05 && q.Hi[1] > t[2] + .035), "a post"); var o = new[] { t[0], 0, t[1] }; double near = MADE.All.Where(p => Math.Abs(p[1] - t[2]) < .02 && Away(p, o) < .12).Min(p => Away(p, o)); Assert.That(near, Is.InRange(.050, .0595));
            }
        }

        // curtains and bars before every pane of the houses, on the side one looks at; the pane itself stays, for it is the light of the evening
        [TestCase(0)] [TestCase(1)] [TestCase(2)]
        public void CurtainsInTheWindows(int house)
        {
            var b = ALL.Single(q => q.Type == "harbour" + house); var s = new Shape(); Fishhouses.Strip(b, s.Rest, s.P, s.N, s.C, s.T); var t = b.Matrix; double size = t[0] * t[0] + t[1] * t[1] + t[2] * t[2]; double[] Home(double[] p) { var d = new[] { p[0] - t[12], p[1] - t[13], p[2] - t[14] }; return Enumerable.Range(0, 3).Select(i => (d[0] * t[i * 4] + d[1] * t[i * 4 + 1] + d[2] * t[i * 4 + 2]) / size).ToArray(); }
            var own = s.All.Select(Home).ToList(); var stay = new HashSet<int>(s.Rest); int panes = 0; foreach (var q in Sculpt.Split(b.Pos, b.Col))
            {
                if (Quayside.Glass(Evening.ToSrgb(q.Col[0]), Evening.ToSrgb(q.Col[1]), Evening.ToSrgb(q.Col[2])) != Quayside.PANE || q.Hi[1] > 1.3) continue; bool side = q.Half(0) < q.Half(2); Assert.IsTrue(q.At.All(stay.Contains)); panes++;
                double o = side ? Math.Sign(q.Mid(0)) : Math.Sign(q.Mid(2)), face = side ? Math.Max(Math.Abs(q.Lo[0]), Math.Abs(q.Hi[0])) : Math.Max(Math.Abs(q.Lo[2]), Math.Abs(q.Hi[2])); int before = own.Count(p => Math.Abs(p[1] - q.Mid(1)) <= q.Half(1) + 1e-6 && Math.Abs(p[side ? 2 : 0] - q.Mid(side ? 2 : 0)) <= (side ? q.Half(2) : q.Half(0)) + 1e-6 && p[side ? 0 : 2] * o > face + .001 && p[side ? 0 : 2] * o < face + .016); Assert.Greater(before, 80);
            }
            Assert.GreaterOrEqual(panes, 2);
        }
    }
}
