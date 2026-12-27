// The life of a ploughed field from step U900: sown rye stays until it is ripe, two residents (or one) reap it and bind it into stooks, then the soil is grass again and another field may be ploughed.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class ReapingTests
    {
        static Reaping New(out SceneRig rig, out Ploughing field, bool tilled = true)
        {
            var r = rig = new SceneRig(); var f = field = new Ploughing(r.land, r.lands, r.sites, r.folk) { Tilled = tilled }; r.Wire(f, 159); f.Cool = 1e9; f.Phase = () => .4; new Sower(r.land, r.lands, r.sites, r.folk, f) { Rand = () => .5 };
            var s = new Reaping(r.land, r.lands, r.sites, r.folk, f); r.Wire(s, 900); s.Cool = 0; return s;
        }
        // so many seconds, whoever is called is there at once; what: done after each frame
        static double Run(SceneRig rig, Ploughing field, Reaping s, double t, double seconds, System.Func<bool> until = null)
        {
            for (double end = t + seconds; t < end; t += .05)
            {
                rig.Frame(s, t); if (s.St == "go") { foreach (var f in s.Band.Where(f => f.State == "walk")) { f.Path = null; s.Arrive(f); } } field.Update(.05, t); if (until != null && until()) return t;
            }
            return t;
        }

        [Test]
        public void TwoReapItAndItIsGrassAgain()
        {
            var s = New(out var rig, out var field); Assert.IsTrue(field.Sown(17, 14, 0, 100)); Assert.AreEqual(5, field.Furrows.Count); double from = 100, long_ = System.Math.Abs(field.To(0) - field.From(0)); Assert.IsFalse(s.Ready(110)); Assert.IsFalse(field.Start(true), "no second field while this one lives");
            Assert.IsFalse(field.Sown(17, 14, 0, 100)); double t = Run(rig, field, s, from, 400, () => s.St == "reap"); Assert.That(t - from, Is.InRange(Tilth.RIPE + 50, Tilth.RIPE + 75), "when the last row is ripe"); Assert.AreEqual(2, s.Band.Count); Assert.IsNotNull(rig.land.Acre); Assert.AreEqual(field.Cells.Count, rig.land.Acre.Count);
            double cut = 0; int most = 0; t = Run(rig, field, s, t, 200, () => { double c = field.Furrows.Sum(q => q.Cut); Assert.GreaterOrEqual(c, cut); cut = c; most = System.Math.Max(most, s.Bits.Count); foreach (var f in s.Band) { var m = field.On(field.L / 2.0, 1); Assert.Less(TerraMath.JsHypot(f.X - m[0], f.Z - m[1]), field.L * .5 + 1.2); } return s.St == "off"; });
            Assert.AreEqual("off", s.St); Assert.AreEqual(long_ * 5, cut, 1e-6, "all of it"); Assert.Greater(most, 3); int stooks = s.Stooks.Count; Assert.That(stooks, Is.InRange(5, Reaping.STOOKS)); Assert.AreEqual(1, rig.says, "told once"); Assert.IsFalse(s.Ready(t), "nothing is left to reap");
            foreach (var a in s.Stooks) foreach (var b in s.Stooks) if (a != b) Assert.Greater(TerraMath.JsHypot(a.X - b.X, a.Z - b.Z), .45); Assert.IsFalse(rig.folk.People.Any(f => s.Holds(f)), "they are free");
            t = Run(rig, field, s, t, Reaping.DRY - 5); Assert.AreEqual(stooks, s.Stooks.Count); Assert.AreEqual(0, field.Fallow); Assert.AreEqual(5, field.Furrows.Count); t = Run(rig, field, s, t, 60, () => field.Furrows.Count == 0); Assert.AreEqual(0, field.Furrows.Count); Assert.AreEqual("off", field.St); Assert.AreEqual(0, field.Fallow);
            Run(rig, field, s, t, 1); Assert.IsNull(rig.land.Acre); Assert.AreEqual(0, s.Stooks.Count); Assert.IsTrue(field.Start(true), "another field may be ploughed");
        }

        [Test]
        public void OneDoesTheWorkOfTwo()
        {
            var s = New(out var rig, out var field); while (rig.folk.People.Count(rig.folk.SceneFree) > 1) rig.folk.People.First(rig.folk.SceneFree).Load = true; Assert.IsTrue(field.Sown(17, 14, 400, 500)); double t = Run(rig, field, s, 500, 30, () => s.St == "reap"); Assert.AreEqual(1, s.Band.Count);
            t = Run(rig, field, s, t, 60); Assert.AreEqual(0, s.Stooks.Count, "first the scythe"); Run(rig, field, s, t, 300, () => s.St == "off"); Assert.AreEqual("off", s.St); Assert.Greater(s.Stooks.Count, 4);
        }

        [Test]
        public void WhatIsLeftIsReapedLater()
        {
            var s = New(out var rig, out var field); Assert.IsTrue(field.Sown(17, 14, 400, 500)); double t = Run(rig, field, s, 500, 30, () => s.St == "reap"); t = Run(rig, field, s, t, 40); double cut = field.Furrows.Sum(q => q.Cut); Assert.Greater(cut, 2); int had = s.Stooks.Count;
            foreach (var f in s.Band) f.State = "work"; t = Run(rig, field, s, t, 1); Assert.AreEqual("off", s.St); foreach (var f in rig.folk.People) { f.State = "idle"; f.Next = "idle"; } Assert.IsTrue(s.Ready(t)); Assert.AreEqual(cut, field.Furrows.Sum(q => q.Cut));
            t = Run(rig, field, s, t, 30, () => s.St == "reap"); Assert.AreEqual("reap", s.St); Assert.AreEqual(had, s.Stooks.Count); Run(rig, field, s, t, 200, () => s.St == "off"); Assert.IsFalse(s.Ready(t + 200)); Assert.Greater(s.Stooks.Count, had);
        }

        [Test]
        public void AHouseOnTheFieldEndsIt()
        {
            var s = New(out var rig, out var field); Assert.IsTrue(field.Sown(17, 14, 400, 500)); double t = Run(rig, field, s, 500, 30, () => s.St == "reap"); t = Run(rig, field, s, t, 20); rig.land.Obj[field.Cells[3]] = Flora.T_TREE; t = Run(rig, field, s, t, .2); Assert.AreEqual(0, field.Furrows.Count); Assert.AreEqual("off", s.St); Assert.AreEqual(0, s.Stooks.Count); Assert.AreEqual("off", field.St);
        }

        // step U968: what grazes there would stand in the rye; a sparrow or a resident is in nobody's way, nor is a horse of the page's field
        [Test]
        public void NoFieldWhereAHorseGrazes()
        {
            New(out _, out var first); Assert.IsTrue(first.Sown(17, 14, 0, 100)); var mid = first.On(first.L / 2.0, 1);
            Ploughing With(double half, double thick, bool person, bool tilled = true) { New(out var rig, out var f, tilled); rig.land.Around.Tell(null, mid[0], rig.land.StandY(mid[0], mid[1]), mid[1], 0, 1, half, thick, person); rig.land.Around.Next(); if (tilled) Assert.IsTrue(f.Sown(17, 14, 0, 100)); else Assert.IsTrue(f.Start(true)); return f; }
            var other = With(.3, .2, false); Assert.IsFalse(other.Cells.SequenceEqual(first.Cells)); double x0 = System.Math.Min(other.X0, other.X0 + other.Ax * other.L + other.Cx * 2), z0 = other.Z0; Assert.IsTrue(mid[0] < x0 || mid[0] > x0 + other.Ax * other.L + other.Cx * 2 || mid[1] < z0 || mid[1] > z0 + other.Az * other.L + other.Cz * 2, "beside the horse");
            CollectionAssert.AreEqual(first.Cells, With(.05, .08, false).Cells, "a sparrow"); CollectionAssert.AreEqual(first.Cells, With(.3, .2, true).Cells, "a resident"); New(out _, out var page, false); Assert.IsTrue(page.Start(true)); CollectionAssert.AreEqual(page.Cells, With(.3, .2, false, false).Cells);
        }

        [Test]
        public void ThePagesFieldIsLeftAsItIs()
        {
            var s = New(out var rig, out var field, false); Assert.IsFalse(field.Sown(17, 14, 0, 100)); Assert.IsTrue(field.Start(true)); Run(rig, field, s, 100, 5); Assert.AreEqual("off", s.St); Assert.IsNull(rig.land.Acre);
        }

        [Test]
        public void ItsModels([Values("rs_rp_sheaf", "rs_rp_stook", "rs_rp_straw")] string name)
        {
            CollectionAssert.Contains(Reaping.MADE, name); var pos = new System.Collections.Generic.List<double>(); var nor = new System.Collections.Generic.List<double>(); var col = new System.Collections.Generic.List<double>(); var tri = new System.Collections.Generic.List<int>(); Assert.IsTrue(Herds.Is(name)); Assert.IsTrue(Herds.Shape(name, pos, nor, col, tri)); Assert.Less(tri.Count / 3, 14000);
            if (name != "rs_rp_stook") return; double lo = 9, hi = 0, wide = 0; for (int k = 0; k < pos.Count; k += 3) { lo = System.Math.Min(lo, pos[k + 1]); hi = System.Math.Max(hi, pos[k + 1]); wide = System.Math.Max(wide, TerraMath.JsHypot(pos[k], pos[k + 2])); } Assert.That(lo, Is.InRange(-.04, .02)); Assert.That(hi, Is.InRange(.24, .36)); Assert.That(wide, Is.InRange(.08, .2));
        }
    }
}
