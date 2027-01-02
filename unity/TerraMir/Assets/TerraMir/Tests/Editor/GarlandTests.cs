// Step U1289: a wreath of flowers for a neighbour: Core/Garland, Core/Garlandware, Core/Garlandlife, Core/Wardrobe.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class GarlandTests
    {
        static Garland Woven(string code) { var g = new Garland(); for (int k = 0; k < code.Length; k++) if (code[k] != '-') { g.Choose(code[k] - '0'); g.Begin(); g.Draw(k); } return g; }

        [Test]
        public void EachOfTheTenHasItsNameAndItsSample()
        {
            foreach (var list in new[] { Garland.NAMES, Garland.SAYS, Garland.HINTS, Garland.SAMPLES }) { Assert.AreEqual(Garland.NAMED, list.Length); Assert.AreEqual(Garland.NAMED, list.Distinct().Count()); } Assert.AreEqual(Garland.KINDS, Garland.FLOWERS.Length); Assert.AreEqual(Garland.KINDS, Garland.WISHES.Length);
            for (int k = 0; k < Garland.NAMED; k++) { var g = Garland.From(Garland.SAMPLES[k]); Assert.IsNotNull(g, Garland.NAMES[k]); Assert.AreEqual(k, g.Name, Garland.NAMES[k]); Assert.AreEqual(Garland.PLACES, g.Count); Assert.AreEqual(Garland.SAMPLES[k], g.Saved); Assert.AreEqual(Garland.SAMPLES[k], Woven(Garland.SAMPLES[k]).Saved); }
            Assert.AreEqual(Garland.ROUND, Garland.From("234234234234234234").Name); Assert.AreEqual(Garland.MEADOW, Garland.From("23423423423423423-").Name, "a gap breaks the round"); Assert.AreEqual(Garland.WHITE, Garland.From("000000000---------").Name); Assert.AreEqual(Garland.MEADOW, Garland.From("012012013--------4").Name);
            foreach (string s in Garland.Words) { Assert.That(s.Length, Is.InRange(8, 75), s); Assert.That(s[s.Length - 1], Is.EqualTo('.').Or.EqualTo('!').Or.EqualTo('?'), s); } Assert.AreEqual(Garland.Words.Count(), Garland.Words.Distinct().Count());
        }

        [Test]
        public void TheFingerFillsWhatItJumpsOverAndOneStepTakesItBack()
        {
            var g = new Garland(); var set = new List<int>(); g.Choose(Garland.POPPY); g.Begin(); Assert.AreEqual(1, g.Draw(16, (p, k) => set.Add(p))); Assert.AreEqual(0, g.Draw(16), "it stays there"); Assert.AreEqual(3, g.Draw(1, (p, k) => set.Add(p)), "over the top of the ring"); CollectionAssert.AreEqual(new[] { 16, 17, 0, 1 }, set); Assert.AreEqual(0, g.Draw(17), "back over the same"); Assert.AreEqual(1, g.Draw(9), "too far to be a way"); Assert.AreEqual(5, g.Count); Assert.IsFalse(g.Enough);
            g.Choose(Garland.DAISY); g.Begin(); g.Draw(0); g.Draw(3); Assert.AreEqual(4, g.Of(Garland.DAISY)); Assert.AreEqual(3, g.Of(Garland.POPPY)); g.Begin(); Assert.AreEqual(0, g.Draw(0), "it is a daisy already"); Assert.IsTrue(g.Undo()); Assert.AreEqual(5, g.Of(Garland.POPPY)); Assert.AreEqual(5, g.Count); Assert.IsTrue(g.Undo()); Assert.AreEqual(0, g.Count); Assert.IsFalse(g.Undo()); Assert.IsFalse(g.Undoes); foreach (int bad in new[] { -1, 18, 99 }) Assert.AreEqual(0, g.Draw(bad));
            g.Clears = true; Assert.AreEqual(-1, g.Next); g.Begin(); Assert.AreEqual(0, g.Draw(4)); g.Choose(Garland.BELL); Assert.IsFalse(g.Clears, "who takes a flower lays the other aside"); g.Begin(); g.Draw(4); g.Clears = true; g.Begin(); Assert.AreEqual(1, g.Draw(4)); Assert.AreEqual(0, g.Count);
        }

        [Test]
        public void FlowersTakeTurns()
        {
            var g = new Garland(); g.Mix(true); g.Choose(Garland.BELL); g.Choose(Garland.EARS); CollectionAssert.AreEqual(new[] { Garland.DAISY, Garland.BELL, Garland.EARS }, g.Bunch); g.Begin(); for (int k = 0; k < Garland.PLACES; k++) g.Draw(k); Assert.AreEqual("057057057057057057", g.Saved); Assert.AreEqual(Garland.ROUND, g.Name); g.Choose(Garland.POPPY); CollectionAssert.AreEqual(new[] { Garland.BELL, Garland.EARS, Garland.POPPY }, g.Bunch, "three at most");
            g.Choose(Garland.EARS); g.Choose(Garland.POPPY); g.Choose(Garland.BELL); Assert.AreEqual(1, g.Bunch.Count, "the last one stays in the hand"); g.Choose(Garland.LEAVES); g.Mix(false); Assert.AreEqual(1, g.Bunch.Count); g.Choose(Garland.CLOVER); CollectionAssert.AreEqual(new[] { Garland.CLOVER }, g.Bunch); g.Choose(-1); g.Choose(9); CollectionAssert.AreEqual(new[] { Garland.CLOVER }, g.Bunch);
            g.Wish = Garland.EARS; Assert.IsTrue(g.Pleased); string glad = g.Worn(); g.Wish = Garland.CORNFLOWER; Assert.IsFalse(g.Pleased); Assert.AreNotEqual(glad, g.Worn());
        }

        [Test]
        public void WhatIsKeptIsReadBackAndNonsenseIsNot()
        {
            foreach (string bad in new[] { null, "", "0", "01010101010101010", "0101010101010101011", "01010101010101010x", "010101010101010109", "00000000----------", "------------------" }) Assert.IsNull(Garland.From(bad), bad); Assert.AreEqual("000000000---------", Garland.From("000000000---------").Saved);
            var b = new Garlandbook(); Assert.IsTrue(b.Add(3)); Assert.IsFalse(b.Add(3)); Assert.IsTrue(b.Add(9)); Assert.IsFalse(b.Add(-1)); Assert.IsFalse(b.Add(10)); var c = Garlandbook.Read(b.Saved); Assert.AreEqual(3, c.Woven); Assert.AreEqual(2, c.Kinds); Assert.AreEqual(b.Saved, c.Saved); foreach (string bad in new[] { null, "", "x", "-5,,3,99999999999", "1,2,3,4,5,6,7,8,9,10,11,12" }) Assert.DoesNotThrow(() => Garlandbook.Read(bad));
            // on a head: with the other things of the wardrobe, over any hair
            Wardrobe.Clear(); try
            {
                int v = Wardrobe.Version; Wardrobe.Crown(4, false, Garland.SAMPLES[1]); Wardrobe.Crown(0, true, Garland.SAMPLES[2]); Assert.Greater(Wardrobe.Version, v); Wardrobe.Crown(5, false, "nothing"); Assert.AreEqual(2, Wardrobe.Count); var saved = Wardrobe.Save(); saved[1].crown += "0"; Wardrobe.Load(saved); Assert.AreEqual(1, Wardrobe.Count); saved[1].crown = Garland.SAMPLES[1]; Wardrobe.Load(saved); Assert.AreEqual(Garland.SAMPLES[1], Wardrobe.Crown(4, false)); Assert.AreEqual(Garland.SAMPLES[2], Wardrobe.Crown(0, true)); Assert.IsNull(Wardrobe.Crown(0, false)); Assert.IsFalse(Wardrobe.Dressed(4, false));
                Assert.IsFalse(Wardrobe.Bare(0, true)); Wardrobe.Uncover(0, true); Assert.IsTrue(Wardrobe.Bare(0, true)); Assert.IsFalse(Wardrobe.Bare(0, false)); Wardrobe.Uncover(-1, false); Assert.IsFalse(Wardrobe.Bare(0, true)); Wardrobe.Crown(4, false, null); Assert.AreEqual(1, Wardrobe.Count);
            }
            finally { Wardrobe.Clear(); }
        }

        static (SceneRig, Garlandlife, Kids) Made(bool children)
        {
            var r = new SceneRig(); r.land.ArtRevision = 455; var kids = new Kids(r.folk, r.land, r.lands, r.sites) { Eve = () => 0, RainNow = () => false, Rain = over => false }; Assert.IsTrue(r.sites.SuggestSpot("house", out int i, out int j)); var b = r.sites.Place(i, j, "house"); b.Prog = 1; r.sites.Finish(b); if (children) { b.Lvl = 3; double t = 0; for (int n = 0; n < 400 && kids.List.Count(h => kids.Idle(h)) < 2; n++, t += .05) { r.folk.Update(.05, t); kids.Update(.05, t); } }
            var s = new Garlandlife(r.land, r.lands, r.sites, r.folk, kids); r.Wire(s, 1289); return (r, s, kids);
        }

        [Test]
        public void ANeighbourHoldsTheRingAndWearsTheWreathAfterwards()
        {
            foreach (bool children in new[] { false, true }) try
            {
                Wardrobe.Clear(); var (r, s, kids) = Made(children); double t = 0; void Go(int n) { for (int k = 0; k < n; k++) { t += .04; r.folk.Update(.04, t); if (children) kids.Update(.04, t); s.Update(.04, t); } } void Till(Func<bool> done, int most, string what) { for (int k = 0; k < most && !done(); k++) Go(1); Assert.IsTrue(done(), what); } int petals = 0; s.Clod = (x, y, z, vx, vy, vz, life, size, hue) => { petals++; Assert.Greater(size * Clods.SIZE, .003); };
                Assert.AreEqual(-1, s.Touch(0, 5, 0, 0, -1, 0)); Assert.IsTrue(s.Calls, "there is a lawn"); int hx = r.sites.Hall != null ? r.sites.Hall.I + 1 : r.land.W / 2, hz = r.sites.Hall != null ? r.sites.Hall.J + 1 : 20; Assert.IsTrue(s.Start(hx, hz, 0), "somebody comes"); Assert.AreEqual("weave", s.Stage); var one = s.Who; Assert.IsNull(one.H); Assert.IsTrue(s.Holds(one.F), "is held"); int first = r.folk.People.IndexOf(one.F); Assert.IsTrue(Wardrobe.Bare(first, false), "bare"); Assert.IsFalse(s.Start(hx, hz, 0), "one at a time"); Go(10); Assert.IsNotNull(s.Says(one.F));
                // the way of sight of whoever stands before the neighbour meets every place of the ring, and nothing beside it
                void Aim(int place, double off, out double x, out double y, out double z, out double dx, out double dy, out double dz) { s.Look(false, out double lx, out double ly, out double lz, out double turn); double ex = lx + Math.Sin(turn) * .6, ey = ly + .15, ez = lz + Math.Cos(turn) * .6; s.Spot(place, out double px, out double py, out double pz); s.Spot((place + 9) % 18, out double qx, out double qy, out double qz); px += (px - qx) * off; py += (py - qy) * off; pz += (pz - qz) * off; double l = Math.Sqrt((px - ex) * (px - ex) + (py - ey) * (py - ey) + (pz - ez) * (pz - ez)); x = ex; y = ey; z = ez; dx = (px - ex) / l; dy = (py - ey) / l; dz = (pz - ez) / l; }
                for (int k = 0; k < Garland.PLACES; k++) { Aim(k, 0, out double x, out double y, out double z, out double dx, out double dy, out double dz); Assert.AreEqual(k, s.Touch(x, y, z, dx, dy, dz)); Aim(k, -.45, out x, out y, out z, out dx, out dy, out dz); Assert.AreEqual(-1, s.Touch(x, y, z, dx, dy, dz), "the middle of the ring"); Aim(k, .45, out x, out y, out z, out dx, out dy, out dz); Assert.AreEqual(-1, s.Touch(x, y, z, dx, dy, dz), "far beside it"); Assert.AreEqual(k, s.Touch(x, y, z, dx, dy, dz, true), "a finger on its way may be there"); }
                s.Grasp(one.F, out var right, out var left); Assert.IsTrue(right.HasValue && left.HasValue, "both hands are on the ring"); Assert.IsFalse(s.Wear(), "there is nothing on it"); s.Play.Wish = Garland.POPPY; s.Play.Choose(Garland.POPPY); s.Play.Begin(); for (int k = 0; k < 5; k++) Assert.AreEqual(1, s.Draw(k)); Go(4); Assert.IsFalse(s.Mothy); Assert.IsTrue(s.Play.Pleased); s.Play.Choose(Garland.BUTTERCUP); s.Play.Begin(); for (int k = 5; k < 13; k++) s.Draw(k); Assert.IsTrue(s.Undo()); Assert.IsFalse(s.Wear()); s.Play.Choose(Garland.POPPY); s.Play.Begin(); for (int k = 5; k < 13; k++) s.Draw(k); Assert.Greater(petals, 20); Till(() => s.Mothy, 60, "a butterfly comes"); Go(120); Assert.IsTrue(s.Mothy);
                Garland done = null; s.Finished = g => done = g; Assert.IsTrue(s.Wear()); Assert.AreEqual(0, s.Draw(15), "it is on its way to the head"); Assert.IsFalse(s.Undo()); Till(() => s.Stage == "over", 200, "it is on"); Assert.AreSame(s.Play, done); Assert.AreEqual(Garland.SUNSET, s.Name); Assert.IsNotEmpty(s.Line); Assert.AreEqual(s.Play.Saved, Wardrobe.Crown(first, false)); Assert.IsFalse(Wardrobe.Bare(first, false));
                // the next one: a child, if there is any; whoever was before looks on
                Assert.IsTrue(s.Start(hx, hz, 1)); Assert.AreEqual("come", s.Stage); Assert.AreNotSame(one, s.Who); Assert.AreEqual(children, s.Who.H != null); if (children) { Assert.IsTrue(s.Has(s.Who.H)); Assert.IsTrue(Wardrobe.Bare(s.Who.H.K, true)); } Till(() => s.Stage == "weave", 100, "comes"); Assert.AreEqual(0, s.Play.Count); s.Play.Choose(Garland.DAISY); s.Play.Begin(); for (int k = 0; k < 18; k++) s.Draw(k); Assert.IsTrue(s.Wear()); Till(() => s.Stage == "over", 200, "on"); int woven = 2; while (woven < 7) { Assert.IsTrue(s.Start(hx, hz, 0)); Till(() => s.Stage == "weave", 100, "the next"); s.Play.Begin(); for (int k = 0; k < 18; k++) s.Draw(k); s.Wear(); Till(() => s.Stage == "over", 200, "on"); woven++; Assert.LessOrEqual(s.Actors.Count, 5); if (r.folk.People.Count(f => !f.Hw) == 0) break; }
                // somebody goes away in the middle of it: no wreath, the old one is still there
                string old = Wardrobe.Crown(first, false); var held = s.Actors.ToList(); s.Stop(); Assert.IsFalse(s.On); Assert.AreEqual(old, Wardrobe.Crown(first, false)); foreach (var a in held) if (a.H == null) Assert.IsFalse(a.F.Hw); Assert.IsNull(r.land.Kept); Assert.IsNull(r.land.Alone); Assert.IsFalse(Wardrobe.Bare(first, false)); Go(20);
            }
            finally { Wardrobe.Clear(); Wardrobe.Uncover(-1, false); }
        }

        [Test]
        public void TheWreathSitsOnTheHeadAndIsLightFromAfar()
        {
            foreach (string code in Garland.SAMPLES) { var near = Herds.Garlanded(code, true); var far = Herds.Garlanded(code, false); Assert.That(near.Tri.Count / 3, Is.InRange(3000, 24000)); Assert.Less(far.Tri.Count / 3, 800, "a whole village wears them"); foreach (var m in new[] { near, far }) { Assert.AreEqual(m.Pos.Count, m.Nor.Count); Assert.AreEqual(m.Pos.Count, m.Col.Count); Assert.IsTrue(m.Tri.All(k => k >= 0 && k < m.Count)); double wide = 0, low = 9, high = -9, least = 9; for (int k = 0; k < m.Count; k++) { double r = Math.Sqrt(m.Pos[k * 3] * m.Pos[k * 3] + m.Pos[k * 3 + 2] * m.Pos[k * 3 + 2]); wide = Math.Max(wide, r); least = Math.Min(least, r); low = Math.Min(low, m.Pos[k * 3 + 1]); high = Math.Max(high, m.Pos[k * 3 + 1]); } Assert.Less(wide, .125, code); Assert.Greater(least, .045, code); Assert.Greater(low, -.040, code); Assert.Less(high, .045, code); } }
            Assert.IsNull(Herds.Garlanded("x", true)); foreach (string name in new[] { "ring", "basket", "jug", "wing", "wingl", "moth" }) { var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Herds.Shape("own_wr_" + name, pos, nor, col, tri); Assert.Greater(tri.Count, 60, name); Assert.Less(tri.Count / 3, 26000, name); }
        }
    }
}
