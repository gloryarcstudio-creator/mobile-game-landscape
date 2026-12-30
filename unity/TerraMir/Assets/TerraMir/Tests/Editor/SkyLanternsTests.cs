// Step U1177: the sky lanterns of the summer bonfire: from hand to sky.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class SkyLanternsTests
    {
        static SummerBonfire Fire(out SceneRig rig)
        {
            rig = new SceneRig(); rig.land.ArtRevision = 455; var s = new SummerBonfire(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 41); s.Eve = () => .8; s.Update(.05, 20); Assert.IsTrue(s.Shown); return s;
        }

        // the resident goes to the fire and is there at once
        static void Come(SummerBonfire s, SceneRig rig, Folk.Person f)
        {
            int tries = 0; while (!s.Wander(f)) Assert.Less(tries++, 60, "nobody goes to the fire"); if (f.State == "walk") { int c = f.Path[f.Path.Count - 1]; f.X = c % rig.land.W + .5; f.Z = c / rig.land.W + .5; f.Path = null; Assert.IsTrue(s.Arrive(f)); }
            f.Y = rig.land.StandY(f.X, f.Z); Assert.IsTrue(s.Holds(f));
        }

        [Test]
        public void ALanternComesFromSomebodysHands()
        {
            var s = Fire(out var rig); double t = 20; for (int k = 0; k < 200; k++) s.Update(.05, t += .05); Assert.AreEqual(0, s.Lanterns.Count, "nobody is there who could let one go");
            var f = rig.folk.People[0]; Come(s, rig, f); SummerBonfire.Lantern q = null; for (int k = 0; k < 100 && q == null; k++) { s.Update(.05, t += .05); q = s.Lanterns.FirstOrDefault(); }
            Assert.IsNotNull(q); Assert.AreSame(f, q.By); double last = 0; int held = 0;
            while (q.By != null)
            {
                Assert.Less(held++, 200); s.Update(.05, t += .05); if (q.By == null) break; Folk.Drawn(f, out double gx, out _, out double gz); Assert.AreEqual(.182, TerraMath.JsHypot(q.X - gx, q.Z - gz), .01, "before the one who holds it"); Assert.GreaterOrEqual(q.Y, last - 1e-9); last = q.Y;
                if (q.Life > 1 && q.Life < SummerBonfire.HOLD - SummerBonfire.LIFT) { Grips.Find(s, f, out var right, out var left); Assert.IsNotNull(right, "the right hand is on the paper"); Assert.IsNotNull(left, "so is the left"); Assert.Less(right.Value.X, -.05); Assert.Greater(left.Value.X, .05); }
            }
            Assert.Greater(held, 40); Assert.IsTrue(s.Holds(f), "whoever let it go looks after it"); double y = q.Y, x = q.X, z = q.Z;
            for (int k = 0; k < 200; k++) { double was = q.Y; s.Update(.05, t += .05); Assert.GreaterOrEqual(q.Y, was); }
            Assert.Greater(q.Y, y + 1.5); Assert.Less(TerraMath.JsHypot(q.X - x, q.Z - z), 3); for (int k = 0; k < 60 * 20 && s.Lanterns.Contains(q); k++) { s.Update(.05, t += .05); Assert.Less(q.Y, y + SummerBonfire.CEILING); } Assert.IsFalse(s.Lanterns.Contains(q), "it goes out in the end");
        }

        [Test]
        public void WhoeverIsCalledAwayFoldsItUp()
        {
            var s = Fire(out var rig); double t = 20; var f = rig.folk.People[0]; Come(s, rig, f); for (int k = 0; k < 100 && s.Lanterns.Count == 0; k++) s.Update(.05, t += .05); Assert.AreEqual(1, s.Lanterns.Count);
            for (int k = 0; k < 10; k++) s.Update(.05, t += .05); f.State = "walk"; s.Update(.05, t += .05); Assert.AreEqual(0, s.Lanterns.Count);
        }

        [Test]
        public void ThePaperIsWideOverANarrowHoop()
        {
            var pos = new System.Collections.Generic.List<double>(); var nor = new System.Collections.Generic.List<double>(); var col = new System.Collections.Generic.List<double>(); var tri = new System.Collections.Generic.List<int>(); Assert.IsTrue(Herds.Shape("own_lantern", pos, nor, col, tri));
            var high = pos.Where((v, k) => k % 3 == 1).ToList(); Assert.AreEqual(-.107, high.Min(), .004); Assert.AreEqual(.157, high.Max(), .004); Assert.Less(tri.Count / 3, 2600);
            double wide = Enumerable.Range(0, high.Count).Where(k => high[k] < -.09).Max(k => TerraMath.JsHypot(pos[k * 3], pos[k * 3 + 2])); Assert.Less(wide, .072, "narrow at the hoop");
        }
    }
}
