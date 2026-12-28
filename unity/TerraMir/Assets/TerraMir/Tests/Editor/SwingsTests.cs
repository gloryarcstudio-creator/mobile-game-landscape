using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U1024: whoever rests on the swing swings (Core/Swings), and the shapes of the swing, the seesaw and the swing boat (Core/SwingSet)
    public class SwingsTests
    {
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(); public IEnumerable<double[]> At() { for (int k = 0; k < P.Count; k += 3) yield return new[] { P[k], P[k + 1], P[k + 2] }; } }
        static Shape Of(string type) { var s = new Shape(); Leafage.Listen(); Planks.Listen(); Assert.IsTrue(Ornaments.Strip(type, new float[0], new float[0], new List<int>(), s.P, s.N, s.C, s.T), type); Planks.Grain(s.P, .5); Leafage.Refine(s.P, s.N, s.C, s.T); return s; }

        [TestCase("dec_22", 9000)] [TestCase("bare_22", 8000)] [TestCase("swingboard", 2200)] [TestCase("dec_47", 1800)] [TestCase("sawplank", 3000)] [TestCase("dec_83", 11000)] [TestCase("bare_83", 5000)] [TestCase("swingboat", 7000)]
        public void Shapes(string type, int most)
        {
            var s = Of(type); int n = s.P.Count / 3; Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); foreach (int k in s.T) Assert.IsTrue(k >= 0 && k < n); Assert.Less(s.T.Count / 3, most, type); foreach (double v in s.P.Concat(s.C)) Assert.IsFalse(double.IsNaN(v) || double.IsInfinity(v), type);
            for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02, type); Assert.Less(s.At().Max(p => Math.Max(Math.Abs(p[0]), Math.Abs(p[2]))), .52, "within its place"); if (type.Contains("_")) Assert.GreaterOrEqual(s.At().Min(p => p[1]), -.02, "only its stones go into the ground");
        }

        static (SceneRig rig, Folk.Person f, int c) Seated(int art)
        {
            var rig = new SceneRig(); rig.land.ArtRevision = art; int c = Enumerable.Range(0, rig.land.N).First(k => rig.land.Heights[k] >= 2 && rig.land.Bld[k] == 0 && rig.land.Obj[k] == 0 && rig.land.Region[k] == 0); rig.land.Obj[c] = Folk.T_SWING; rig.land.ObjVersion++; if (rig.folk.People.Count == 0) rig.folk.Spawn(3);
            var f = rig.folk.People[0]; f.X = c % rig.land.W + .5; f.Z = c / rig.land.W + .5; f.State = "idle"; f.RestC = c; rig.folk.Resting[c] = 1; rig.folk.Sit(f); return (rig, f, c);
        }

        [Test]
        public void TheySwingWithTheBoardAndLetItRunOut()
        {
            var (rig, f, c) = Seated(455); var folk = rig.folk; double turn = rig.land.DecorTurn(c) * Math.PI / 2, cx = c % rig.land.W + .5, cz = c / rig.land.W + .5; Assert.AreEqual(turn, f.Rot, 1e-9, "the way the swing is turned"); Assert.IsTrue(f.Swing && f.Rest); Assert.That(f.Wait, Is.InRange(14.0, 24.0)); f.Wait = 16;
            double far = 0, last = 0, before = double.NaN; int strokes = 0; for (double t = 0; f.Wait > .1; t += .05)
            {
                f.Wait -= .05; folk.UpdateSwings(.05); folk.SwingFolk(f); double a = folk.SwingA[c].Ang; far = Math.Max(far, Math.Abs(a)); if (a * last < 0) strokes++; last = a; Assert.AreEqual(a, f.RotX, 1e-12);
                // their hands stay on the ropes: the place on the rope, turned about the bar as the board is
                Grips.Find(null, f, out var right, out var left); foreach (var h in new[] { right.Value, left.Value })
                {
                    double y = f.SitY + h.Y * Math.Cos(a) - h.Z * Math.Sin(a), z = (f.X - cx) * Math.Sin(turn) + (f.Z - cz) * Math.Cos(turn) + h.Y * Math.Sin(a) + h.Z * Math.Cos(a), up = y - Herds.SWING_BAR, ropeY = up * Math.Cos(a) + z * Math.Sin(a), ropeZ = z * Math.Cos(a) - up * Math.Sin(a); Assert.AreEqual(Herds.SWING_ROPE, Math.Abs(h.X), 1e-9); Assert.AreEqual(0, ropeZ, .012, "on the rope"); Assert.IsTrue(ropeY < -.12 && ropeY > Herds.SWING_FORK - Herds.SWING_BAR, "over the fork");
                }
                double ahead = (f.X - cx) * Math.Sin(turn) + (f.Z - cz) * Math.Cos(turn); if (!double.IsNaN(before) && Math.Abs(ahead - before) > .012) Assert.AreEqual(Math.Sign(ahead - before), Math.Sign(folk.Stretch(f)), "legs out on the way forward"); before = ahead; Assert.IsTrue(f.SitY > .08 && f.SitY < .24, "as one who sits (Core/Figure)");
                Assert.IsTrue(folk.SwingMiddle(f, out double mx, out double mz)); Assert.AreEqual(cx + TerraMath.Wdx(cx, cz), mx, 1e-9); Assert.AreEqual(cz + TerraMath.Wdz(cx, cz), mz, 1e-9);
            }
            Assert.That(far, Is.InRange(.42, Folk.SWING_FAR)); Assert.Greater(strokes, 9); Assert.Less(folk.SwingA[c].Wide, .02, "it has nearly stopped when they get up"); folk.EndRest(f); Assert.IsFalse(f.Swing); Assert.AreEqual(0, f.RotX); Assert.AreEqual(0, folk.Stretch(f)); for (int k = 0; k < 200; k++) folk.UpdateSwings(.05); Assert.AreEqual(0, folk.SwingA[c].Ang, 1e-9); Assert.IsFalse(folk.SwingMiddle(f, out _, out _));
        }

        [Test]
        public void SomebodyWhoIsCalledAwayLeavesTheBoardSwinging()
        {
            var (rig, f, c) = Seated(455); var folk = rig.folk; f.Wait = 60; for (int k = 0; k < 200; k++) folk.UpdateSwings(.05); double was = folk.SwingA[c].Wide; Assert.Greater(was, .45); folk.EndRest(f); folk.UpdateSwings(.05); Assert.Greater(folk.SwingA[c].Wide, was * .9, "no jump"); double before = folk.SwingA[c].Ang; for (int k = 0; k < 40; k++) { folk.UpdateSwings(.05); Assert.Less(Math.Abs(folk.SwingA[c].Ang - before), .08); before = folk.SwingA[c].Ang; } Assert.Less(folk.SwingA[c].Wide, was * .3);
        }

        [Test]
        public void ThePagesOwnGameStaysAsItWas()
        {
            var (rig, f, c) = Seated(0); Assert.IsFalse(f.Swing); Assert.AreEqual(rig.land.DecorTurn(c) * Math.PI / 2 + Math.PI / 2, f.Rot, 1e-9); Assert.AreEqual(.12, f.SitY); rig.folk.UpdateSwings(1); Assert.IsEmpty(rig.folk.SwingA); Assert.IsFalse(rig.folk.SwingMiddle(f, out _, out _));
        }

        // where the children sit (Core/Kids, Core/Rides) there is a seat under them, and nothing in their bodies
        [Test]
        public void SeatsForTheChildren()
        {
            var saw = Of("sawplank"); foreach (int s in new[] { -1, 1 }) { double top = saw.At().Where(p => Math.Abs(p[0] - s * .37) < .03 && Math.Abs(p[2]) < .03).Max(p => p[1]); Assert.AreEqual(.03, top, .015, "they are drawn .03 over the axle"); Assert.IsFalse(saw.At().Any(p => Math.Abs(p[0] - s * .37) < .045 && p[1] > .06 && p[1] < .30), "nothing where they are"); }
            var boat = Of("swingboat"); foreach (int s in new[] { -1, 1 }) { var near = boat.At().Where(p => Math.Abs(p[0]) < .05 && Math.Abs(p[2] - s * .16) < .05 && p[1] > -.665 && p[1] < -.45).ToList(); Assert.IsTrue(near.Count == 0 || near.Max(p => p[1]) < -.59, "a bench and nothing higher"); } Assert.Less(boat.At().Min(p => p[1]), -.70); Assert.Greater(boat.At().Min(p => p[1]), -.73, "over the ground");
            // no plank of its floor comes through its hull
            var hull = boat.At().Where(p => p[1] < -.69 && Math.Abs(p[2]) < .15).ToList(); Assert.IsTrue(hull.All(p => Math.Abs(p[0]) < .09));
        }

        [Test]
        public void TheGrassIsWornUnderTheSwing()
        {
            var rig = new SceneRig(); var land = rig.land; land.ArtRevision = 455; int c = Enumerable.Range(land.W * 5, land.N - land.W * 10).First(q => q % land.W > 4 && q % land.W < land.W - 5 && Enumerable.Range(0, 9).All(d => { int o = q + d % 3 - 1 + (d / 3 - 1) * land.W; return land.Heights[o] == land.Heights[q] && land.Heights[q] >= 2 && land.Bld[o] == 0 && land.Obj[o] == 0 && land.StairCell[o] == 0 && land.BridgeAt[o] == 0; }));
            foreach (int kind in new[] { Folk.T_SWING, Rides.T_SWINGBOAT }) { land.Obj[c] = (byte)kind; var pos = new List<double>(); var there = new List<double>(); var tri = new List<int>(); Trodden.Ring(land, c, pos, there, tri); Assert.AreEqual(Trodden.ROUND * Trodden.ACROSS, there.Count); double wide = 0; for (int k = 0; k < there.Count; k++) { if (k % Trodden.ACROSS == 0) Assert.Greater(there[k], .9, "whole in its middle"); if (k % Trodden.ACROSS == Trodden.ACROSS - 1) Assert.AreEqual(0, there[k], 1e-9); wide = Math.Max(wide, Math.Abs(pos[k * 3] - pos[0])); } Assert.That(wide, Is.InRange(.25, .35)); }
        }
    }
}
