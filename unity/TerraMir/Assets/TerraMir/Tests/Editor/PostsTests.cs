// Checks the posts of the festival grounds (step U1091, Core/Posts): they are found in a model whatever stripes they have, the map does not mind them, and the camera of a walk does not stop with one before its lens.
using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class PostsTests
    {
        // a box, twelve triangles
        static void Box(List<float> p, List<float> c, double x, double z, double hx, double hz, double lo, double hi)
        {
            double[][] v = new double[8][]; for (int k = 0; k < 8; k++) v[k] = new[] { x + ((k & 1) * 2 - 1) * hx, (k & 2) != 0 ? hi : lo, z + ((k >> 2) * 2 - 1) * hz };
            foreach (int k in new[] { 0, 2, 1, 1, 2, 3, 4, 5, 6, 5, 7, 6, 0, 1, 4, 1, 5, 4, 2, 6, 3, 3, 6, 7, 0, 4, 2, 2, 4, 6, 1, 3, 5, 3, 7, 5 }) for (int i = 0; i < 3; i++) { p.Add((float)v[k][i]); c.Add(.5f); }
        }
        // a floor, a post of five stripes at (.7, .6), a whole one at (-.7, .6), a table's leg and a wall
        static void Ground(out List<float> p, out List<float> c)
        {
            p = new List<float>(); c = new List<float>(); Box(p, c, 0, 0, .83, .81, 0, .08); for (int k = 0; k < 5; k++) Box(p, c, .7, .6, .05 - .004 * (k % 2), .05 - .004 * (k % 2), .10 + .2 * k, .28 + .2 * k); Box(p, c, -.7, .6, .04, .04, .1, 1.0); Box(p, c, .1, -.3, .03, .03, .1, .4); Box(p, c, 0, -.7, .5, .05, .1, 1.2);
        }

        [Test]
        public void StripedOrWhole()
        {
            Ground(out var p, out var c); var all = Posts.Of(Sculpt.Split(p, c)); Assert.AreEqual(2, all.Count, "neither the table's leg nor the wall"); all.Sort((a, b) => a[0].CompareTo(b[0]));
            Assert.AreEqual(-.7, all[0][0], 1e-3); Assert.AreEqual(.7, all[1][0], 1e-3); Assert.AreEqual(.6, all[1][1], 1e-3); Assert.AreEqual(.05, all[1][2], 1e-3); Assert.AreEqual(.10, all[1][3], 1e-3); Assert.AreEqual(1.08, all[1][4], 1e-3);
            Assert.IsNull(Posts.Of("test_ground")); Posts.Note("test_ground", p, c); Assert.AreEqual(2, Posts.Of("test_ground").Count); Posts.Note("test_ground", new List<float>(), new List<float>()); Assert.AreEqual(2, Posts.Of("test_ground").Count, "its ruin has none and the same name");
        }

        static ViewLine With(out LandShape land, out double x, out double y, out double z)
        {
            Ground(out var p, out var c); Posts.Note("test_yard", p, c); land = new SceneRig().land; for (int k = 0; k < land.N; k++) land.CurY[k] = land.TgtY[k]; var v = new ViewLine(land); v.Clear(); y = land.StandY(17.5, 14.5); v.Crowns("test_yard", 17, y, 14); Assert.AreEqual(2, v.Count); x = 17.7; z = 14.6; return v;
        }

        [Test]
        public void TheMapDoesNotMindThem()
        {
            var v = With(out var land, out double x, out double y, out double z); double ux = x - TerraMath.Wdx(x, z), uz = z - .5; Assert.IsTrue(v.Seen(ux, uz, .3, 0, .87, 1), "a post hides nobody"); Assert.Less(v.Over(x, z, .5, c => 0), y + .5, "and is no hill");
            Assert.AreEqual(.3, v.Post(x + .3, y + 1, z, out double px, out double pz), 1e-3); Assert.AreEqual(x, px, 1e-3); Assert.AreEqual(z, pz, 1e-3); Assert.AreEqual(9, v.Post(x + 1.2, y + 1, z, out _, out _), "too far"); Assert.AreEqual(9, v.Post(x, y + 3, z, out _, out _), "high over it");
        }

        // the eye looks towards smaller z; the post is before it, behind it, beside it, far enough from it
        [TestCase(.0, .4, true)] [TestCase(.0, -.4, false)] [TestCase(.5, .1, false)] [TestCase(.2, .5, true)] [TestCase(.0, 1.1, false)]
        public void BeforeTheLens(double aside, double back, bool barred) { var v = With(out _, out double x, out double y, out double z); Assert.AreEqual(barred, v.Barred(x + aside, y + .9, z + back, 0, 1)); Assert.IsFalse(v.Barred(x + aside, y + 2, z + back, 0, 1), "over it"); }

        // the camera of a walk stands three steps behind them; with a post right there it comes nearer until that is behind it
        [Test]
        public void AWalkComesNearer()
        {
            double Far(Func<double, double, double, double, double, bool> barred) { var s = new Stroll(); if (barred != null) s.Barred = barred; s.Begin(10, 2, 10, 0); for (int k = 0; k < 400; k++) s.Update(.02, 10, 2, 10, 0); return s.Dist; }
            double usual = Far(null), near = Far((x, y, z, ux, uz) => TerraMath.JsHypot(x - 10, z - 10) > 2); Assert.AreEqual(Stroll.DIST, usual, .05); Assert.That(near, Is.InRange(1.6, 2.2)); Assert.AreEqual(usual, Far((x, y, z, ux, uz) => true), .05, "posts everywhere: as ever");
        }
    }
}
