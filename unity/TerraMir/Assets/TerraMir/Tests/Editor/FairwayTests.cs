using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U935: the buoys of the ship's way and their lamps on the sea
    public class FairwayTests
    {
        // a way of so many cells from west to east with open water on both sides of it
        static List<int> Open(SceneRig rig, int long_)
        {
            var land = rig.land; for (int j = 3; j < land.H - 3; j++) for (int i = 2; i + long_ < land.W - 2; i++)
            {
                bool free = true; for (int k = -1; k <= long_ && free; k++) for (int d = -3; d <= 3 && free; d++) free = rig.sites.Navigable(land.Idx(i + k, j + d)); if (!free) continue;
                return Enumerable.Range(0, long_).Select(k => land.Idx(i + k, j)).ToList();
            }
            return null;
        }

        [Test]
        public void RedIsLeftOfWhoComesInAndGreenIsRight()
        {
            var rig = new SceneRig(); var land = rig.land; var way = Open(rig, 14); Assert.IsNotNull(way, "open sea"); var buoys = new List<Fairway.Buoy>(); Fairway.Mark(land, rig.sites.Navigable, way, buoys); double z = way[0] / land.W + .5;
            Assert.AreEqual(4, buoys.Count, "two gates"); foreach (var b in buoys) { Assert.AreEqual(b.Red, b.Z < z, "east is ahead, north is left"); Assert.Greater(Math.Abs(b.Z - z), 1.05, "the ship passes"); Assert.IsTrue(rig.sites.Navigable(land.Idx((int)b.X, (int)b.Z))); }
            way.Reverse(); Fairway.Mark(land, rig.sites.Navigable, way, buoys); foreach (var b in buoys) Assert.AreEqual(b.Red, b.Z > z, "the other way round");
        }

        [Test]
        public void WithoutAWayThereAreNone()
        {
            var rig = new SceneRig(); var buoys = new List<Fairway.Buoy> { default }; Fairway.Mark(rig.land, rig.sites.Navigable, null, buoys); Assert.IsEmpty(buoys);
            Fairway.Mark(rig.land, c => false, Open(rig, 14), buoys); Assert.IsEmpty(buoys, "no water beside the way"); var f = new Fairway(rig.land, rig.lands, rig.sites, rig.folk) { Eve = () => 1 }; f.Update(.1, 1); Assert.AreEqual(0, f.Red.N + f.Green.N); Assert.IsFalse(f.Lights.Any(l => l.On));
        }

        [Test]
        public void TheLampsBlinkInTheEveningOneGateAfterAnother()
        {
            double First(int gate) { for (double t = 34; t < 40; t += .01) if (Fairway.Blink(t, gate) > .5 && Fairway.Blink(t - .02, gate) <= .5) return t; return -1; }
            for (int g = 1; g < Fairway.GATES; g++) Assert.AreEqual(.32, First(g - 1) - First(g), .03, "gate " + g + " lies farther out"); int lit = 0; for (int k = 0; k < 3400; k++) { double b = Fairway.Blink(k * .001, 2); Assert.That(b, Is.InRange(0.0, 1.0)); if (b > .05) lit++; } Assert.That(lit, Is.InRange(400, 720));
            var rig = new SceneRig(); var way = Open(rig, 14); double eve = 0; var f = new Fairway(rig.land, rig.lands, rig.sites, rig.folk) { Way = () => way, Sea = rig.sites.Navigable, Eve = () => eve }; bool any = false; for (double t = 0; t < 4; t += .1) { f.Update(.1, t); any |= f.Lights.Any(l => l.On); }
            Assert.IsFalse(any, "not by day"); Assert.Greater(f.Red.N + f.Green.N, 0); eve = 1; for (double t = 4; t < 8; t += .1) { f.Update(.1, t); foreach (var l in f.Lights) if (l.On) { any = true; Assert.AreEqual(0, l.Far, "it does not light the land"); Assert.IsTrue(l.Own); Assert.That(l.Y - LandShape.WATER, Is.InRange(.45, .7)); } } Assert.IsTrue(any);
        }

        // step U974
        [Test]
        public void ATouchedBuoyRocksAndRings()
        {
            var rig = new SceneRig(); var way = Open(rig, 14); var tones = new List<(double at, double f, double loud)>(); double now = 0; var f = new Fairway(rig.land, rig.lands, rig.sites, rig.folk) { Way = () => way, Sea = rig.sites.Navigable, Tone = (q, d, v, w, to, dl) => tones.Add((now, q, v)) };
            Assert.IsFalse(f.Knock(0), "there is none yet"); f.Update(.05, 0); int k = f.Buoys.FindIndex(b => b.Red); Assert.IsFalse(f.Knock(-1)); double Lean() { var m = f.Red.M[0]; return Math.Sqrt(m[4] * m[4] + m[6] * m[6]) / Fairway.SIZE; }      // the first red one is the first of its part
            double calm = 0; for (now = .05; now < 6; now += .05) { f.Update(.05, now); calm = Math.Max(calm, Lean()); } Assert.IsEmpty(tones); Assert.IsTrue(f.Knock(k)); Assert.IsFalse(f.Knock(k), "not again at once"); double most = 0, step = 0, was = Lean(); bool lit = false; double from = now;
            for (; now < from + Fairway.RINGS + .3; now += .05) { f.Update(.05, now); double l = Lean(); most = Math.Max(most, l); step = Math.Max(step, Math.Abs(l - was)); was = l; lit |= f.Lights.Any(q => q.On); } Assert.Greater(most, calm + .1); Assert.Less(most, .5); Assert.Less(step, .09, "without a jerk"); Assert.IsTrue(lit, "its lamp too");
            Assert.AreEqual(12, tones.Count, "four strokes"); var loud = tones.Where(q => q.f < 700).Select(q => q.loud).ToList(); Assert.AreEqual(4, loud.Count); for (int q = 1; q < 4; q++) Assert.Less(loud[q], loud[q - 1]); f.Update(.05, now); Assert.LessOrEqual(Lean(), .1, "and calm again"); Assert.IsTrue(f.Knock(k));
            var mid = f.Middle(k); Assert.AreEqual(f.Buoys[k].X, mid[0]); Assert.Greater(mid[1], LandShape.WATER);
        }

        [Test]
        public void TheBuoysFloat()
        {
            foreach (string name in Fairway.MADE)
            {
                Assert.IsTrue(Herds.Is(name)); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Herds.Shape(name, pos, nor, col, tri)); Assert.LessOrEqual(tri.Count / 3, 900, name);
                var y = pos.Where((v, k) => k % 3 == 1).ToList(); Assert.That(y.Min(), Is.InRange(-.13, -.08)); Assert.That(y.Max(), Is.InRange(Fairway.LAMP, Fairway.LAMP + .05));
            }
        }

        [Test]
        public void ALampFarFromTheWaterIsFaintOnIt()
        {
            Assert.AreEqual(1, Glimmer.Carry(0)); Assert.AreEqual(1, Glimmer.Carry(Glimmer.NEAR)); Assert.AreEqual(.5, Glimmer.Carry(Glimmer.NEAR + Glimmer.HALF), 1e-9); Assert.Less(Glimmer.Carry(6.5), .25);
            var towers = new List<double[]> { new[] { 14.8, 5.5, 18.0 } }; Assert.IsTrue(Glimmer.Within(towers, 15.0, 18.1), "a pane of the lighthouse"); Assert.IsFalse(Glimmer.Within(towers, 16.2, 18.0), "a house beside it");
        }
    }
}
