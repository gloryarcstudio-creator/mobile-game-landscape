using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U991: the travellers at the inn, the accordion player and the rowers are people (Core/Strangers); the table before the inn is laid; the school's windows can be seen (Core/Joinery)
    public class StrangersTests
    {
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public int Count => P.Count / 3; public double Low(int i) { double r = 99; for (int k = i; k < P.Count; k += 3) r = Math.Min(r, P[k]); return r; } public double High(int i) { double r = -99; for (int k = i; k < P.Count; k += 3) r = Math.Max(r, P[k]); return r; } }
        static Shape Of(string type) { var s = new Shape(); Assert.IsTrue(Herds.Is(type), type); Assert.IsTrue(Herds.Shape(type, s.P, s.N, s.C, s.T), type); return s; }
        static MeshData Page(string name) => MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(d => d.name == name);
        static void Sound(Shape s, string type)
        {
            Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.AreEqual(0, s.T.Count % 3); foreach (int k in s.T) Assert.IsTrue(k >= 0 && k < s.Count, type); foreach (double v in s.P.Concat(s.N).Concat(s.C)) Assert.IsFalse(double.IsNaN(v) || double.IsInfinity(v), type);
        }

        [Test]
        public void TheirThingsAreSound()
        {
            foreach (string type in Strangers.MADE) { var s = Of(type); Assert.That(s.Count, Is.InRange(40, 3500), type); Sound(s, type); }
        }

        [Test]
        public void EverybodyHasALookAndAFeltHatOnlyOnBareHair()
        {
            Assert.AreEqual(Inn.COL.Length, Strangers.FELT.Length); Assert.AreEqual(Inn.COL.Length, Strangers.CLOTH.Length); Assert.AreEqual(Inn.COL.Length, Strangers.CLOTH.Distinct().Count());
            for (int k = 0; k < Inn.COL.Length; k++) { var g = Strangers.Guest(k); Assert.IsNotNull(g); } for (int k = 0; k < Rowing.N; k++) Assert.IsNotNull(Strangers.Rower(k)); Assert.AreEqual(Rowing.N, Enumerable.Range(0, Rowing.N).Select(Strangers.RowerCloth).Distinct().Count()); Assert.IsNotNull(Strangers.Player);
            var hat = Of("own_trv_hat"); Assert.That(hat.Low(1), Is.InRange(.42, .435), "it sits on the head"); Assert.Less(hat.High(1), .55);
        }

        // the crown has a crease along its middle: there it is lower than beside it
        [Test]
        public void TheHatHasACrease()
        {
            var s = Of("own_trv_hat"); double mid = -9, side = -9; for (int k = 0; k < s.Count; k++) { double x = s.P[k * 3], y = s.P[k * 3 + 1], z = s.P[k * 3 + 2]; if (Math.Abs(z) > .02 || Math.Abs(x) > .06) continue; if (Math.Abs(x) < .004) mid = Math.Max(mid, y); else if (Math.Abs(x) > .02) side = Math.Max(side, y); } Assert.Greater(side, mid + .004);
        }

        static void Reached(Grips.At h, int side, string what) => Assert.Less(Math.Sqrt(Math.Pow(h.X - side * Grips.ARM_X, 2) + Math.Pow(h.Y - Grips.ARM_Y, 2) + h.Z * h.Z), Grips.STRETCH, what);

        [Test]
        public void TheHandsReachTheThings()
        {
            for (double t = 0; t < 12; t += .05)
            {
                Reached(Strangers.Mug(t, 1.3, out _), -1, "a mug"); var f = Strangers.Frog(t); Reached(f, -1, "the bow"); double w = Math.Max(0, Math.Min(1, t / 12)); for (int e = -1; e < 2; e += 2) Reached(Strangers.Squeezes(.6 + .8 * w, e), e, "the accordion");
                // the bow lies on the strings all the time: somewhere between its frog and its tip
                double u = 0; var on = new[] { Strangers.CHIN[0] + Strangers.NECK[0] * Strangers.STRINGS, Strangers.CHIN[1] + Strangers.NECK[1] * Strangers.STRINGS + Strangers.BRIDGE, Strangers.CHIN[2] + Strangers.NECK[2] * Strangers.STRINGS }; double[] at = { f.X, f.Y, f.Z }; for (int i = 0; i < 3; i++) u += (on[i] - at[i]) * Strangers.BOW[i]; Assert.That(u, Is.InRange(.015, .185)); for (int i = 0; i < 3; i++) Assert.AreEqual(on[i], at[i] + Strangers.BOW[i] * u, 1e-9);
            }
            Reached(Strangers.Fingers, 1, "the fiddle's neck"); Reached(Strangers.REST, 1, "the table");
        }

        [Test]
        public void AMugGoesToTheLipsNowAndThenAndIsTiltedOnlyThere()
        {
            int up = 0, down = 0; for (double t = 0; t < 9; t += .02) { var h = Strangers.Mug(t, 0, out double tilt); if (h.Y > Strangers.LIPS.Y - .002) up++; if (h.Y < Strangers.TABLE.Y + .002) { down++; Assert.AreEqual(0, tilt, .02); } if (tilt < -.5) Assert.Greater(h.Y, Strangers.TABLE.Y + .8 * (Strangers.LIPS.Y - Strangers.TABLE.Y)); } Assert.Greater(up, 40); Assert.Greater(down, 200);
        }

        [Test]
        public void TheAccordionHoldsTogether()
        {
            var b = Of("own_acc_bel"); var e = Of("own_acc_end"); Assert.AreEqual(Strangers.FOLDS, b.High(0), .004); Assert.AreEqual(-Strangers.FOLDS, b.Low(0), .004); foreach (double w in new[] { .5, 1, 1.5 }) Assert.AreEqual(Strangers.FOLDS * w, Strangers.EndX(w) - Strangers.END, 1e-9); Assert.That(e.High(0), Is.InRange(Strangers.END, Strangers.END + .02)); Assert.Greater(Strangers.CHEST[2] + e.Low(2), .06, "before the chest");
        }

        // the pack comes down to the ground behind the bench as its owner sits down
        [Test]
        public void ThePackStandsOnTheGround()
        {
            CollectionAssert.AreEqual(new double[3], Strangers.Pack(0, .1).Select(v => Math.Abs(v)).ToArray()); var s = Of("own_trv_pack"); Assert.AreEqual(Strangers.PACK_FOOT, s.Low(1), .012); Assert.AreEqual(-.1, s.Low(1) + Strangers.Pack(1, .1)[1], .012); Assert.Less(s.High(2), .08);
        }

        [Test]
        public void TheTableBeforeTheInnIsLaid()
        {
            var d = Page("bld_inn"); var s = new Shape(); Assert.IsTrue(Fittings.Strip("bld_inn", d.pos, d.col, s.Rest, s.P, s.N, s.C, s.T)); Sound(s, "inn"); Assert.AreEqual(5 * 24 + 32 + 80 + 40 + 50 * 12, d.n / 3 - s.Rest.Count / 3, "five mugs, a jug, a loaf, a plate; step U1052: the roofs, the porch, the tables, the sign (Core/Hostelry)");
            var laid = Enumerable.Range(0, s.Count).Select(k => new[] { s.P[k * 3], s.P[k * 3 + 1], s.P[k * 3 + 2] }).Where(p => Math.Abs(p[0]) < .84 && p[1] > .3305 && p[2] > .7 && p[2] < 1.3).ToList(); Assert.That(laid.Count, Is.InRange(1000, 5000)); Assert.AreEqual(.33, laid.Min(p => p[1]), .012, "they stand on the table"); Assert.Less(laid.Max(p => p[1]), .50); Assert.Greater(laid.Min(p => p[2]), .8); Assert.Less(laid.Max(p => p[2]), 1.2);
        }

        // the balls beside the walls are flowers, the gilded knob of the flag's pole is none
        [TestCase("bld_nhall", 8)] [TestCase("bld_school", 7)] [TestCase("bld_inn", 6)]
        public void FlowersInPlaceOfBalls(string type, int flowers)
        {
            var d = Page(type); Assert.IsTrue(Posies.Is(type)); Assert.AreEqual(flowers, Sculpt.Split(d.pos, d.col).Count(Posies.Flower)); var s = new Shape(); Assert.IsTrue(Crowns.Strip(type, d.pos, d.col, s.Rest, s.P, s.N, s.C, s.T)); Sound(s, type); Assert.LessOrEqual(80 * flowers, d.n / 3 - s.Rest.Count / 3);
        }

        [Test]
        public void TheSchoolHasWindows()
        {
            var d = Page("bld_school"); var all = Joinery.Find(d.pos, d.col, "bld_school"); Assert.AreEqual(1, all.Count(q => q.Door)); var w = all.Where(q => !q.Door).ToList(); Assert.AreEqual(12, w.Count); Assert.IsTrue(w.All(q => q.Pale && !q.New)); Assert.AreEqual(0, Joinery.Find(d.pos, d.col).Count(q => !q.Door), "only the school's");
            var s = new Shape(); Assert.IsTrue(Joinery.Make(d.pos, d.col, s.P, s.N, s.C, s.T, "bld_school")); Sound(s, "school"); int dark = 0; for (int k = 0; k < s.Count; k++) if (s.C[k * 3 + 2] > 3 * s.C[k * 3] && s.C[k * 3 + 2] < .4) dark++; Assert.GreaterOrEqual(dark, 12 * 4, "panes darker than the wall");
            foreach (string o in new[] { "bld_office", "bld_nhall", "bld_museum" }) { var e = Page(o); Assert.AreEqual(Joinery.Find(e.pos, e.col).Count, Joinery.Find(e.pos, e.col, o).Count, o); }
        }
    }
}
