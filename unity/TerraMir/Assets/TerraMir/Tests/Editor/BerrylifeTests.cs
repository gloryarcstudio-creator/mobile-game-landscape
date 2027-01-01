// Step U1264: picking berries with a neighbour (Core/Berrying, Core/Berrylife, Core/Berryware).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BerrylifeTests
    {
        static void Grove() { Berrying.Grove ??= MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes.First(m => m.name == BerryBush.FULL); }
        static Berrylife Life(SceneRig rig, out int c)
        {
            Grove(); rig.land.ArtRevision = 455; var s = new Berrylife(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 1264); c = -1;
            for (int k = 0; k < rig.land.N && c < 0; k++) { if (rig.land.Obj[k] != 0 || rig.land.Heights[k] < 2 || rig.land.Bld[k] != 0 || rig.land.Rock[k] != 0 || rig.lands.Hidden(k) || !rig.folk.Walkable(k)) continue; rig.land.Obj[k] = Flora.T_BUSH; if (!double.IsNaN(s.Side(k)) && Berrying.At(rig.land, k) == Berrying.MEADOW) c = k; else rig.land.Obj[k] = 0; } Assert.GreaterOrEqual(c, 0, "somewhere a bush can be got at"); return s;
        }
        static bool Runs(Berrylife s, double seconds, Func<bool> till, Action each = null) { for (double t = 0; t < seconds; t += .05) { if (till()) return true; s.Update(.05, t); each?.Invoke(); } return till(); }

        [Test]
        public void EveryBushHasRipeBerriesInSightAFewGreenOnesAndOneLarge()
        {
            Grove(); var dice = new System.Random(3); for (int kind = 0; kind < Berrying.KINDS; kind++) for (int turn = 0; turn < 8; turn++)
            {
                string what = Berrying.NAMES[kind] + " " + turn; var p = new Berrying(kind, Berrying.On(kind), turn * Math.PI / 4, dice.NextDouble); bool wild = kind == Berrying.WILD; Assert.That(p.All.Count, Is.InRange(wild ? 3 : 20, Berrying.MOST), what); int green = p.All.Count(b => !b.Ripe); Assert.That(green, wild ? Is.EqualTo(1).Or.EqualTo(0) : Is.InRange(p.All.Count / 10, p.All.Count / 3), what + ": green ones");
                Assert.AreEqual(1, p.All.Count(b => b.Big), what); Assert.IsTrue(p.All.Where(b => b.Big).All(b => b.Ripe)); Assert.AreEqual(p.All.Count - green, p.Ripe); Assert.IsNotNull(p.Lady, what); foreach (var b in p.All) { Assert.Greater(b.R, .01, what); Assert.Greater(b.Y, .05, what); if (b.Ripe) continue; Assert.Greater(b.Colour[1], b.Colour[0], what + ": green is green"); Assert.Greater(b.Colour[1], b.Colour[2] * 2); }
                for (int k = 0; k < p.All.Count; k++) { int got = p.Take(k); Assert.AreEqual(p.All[k].Ripe ? 1 : 0, got, what); Assert.AreEqual(-1, p.Take(k), "only once"); } Assert.IsTrue(p.Whole); Assert.AreEqual(0, p.Left); Assert.IsFalse(p.Settled); p.Update(Berrying.FLIGHT + .01); Assert.IsTrue(p.Settled); CollectionAssert.AreEqual(Enumerable.Range(0, p.Ripe), p.All.Where(b => b.Ripe).Select(b => b.Nth).OrderBy(n => n)); Assert.IsTrue(p.Shoo()); Assert.IsFalse(p.Shoo());
            }
        }

        [Test]
        public void TheBerriesLieInTheBasketAndNotInOneAnother()
        {
            double R = Herds.PICKRIM * .93, r = .0215; var all = new List<double[]>(); for (int n = 0; n < Berrying.MOST; n++) { Berrying.Lies(n, R, r, out double x, out double y, out double z); Assert.LessOrEqual(Math.Sqrt(x * x + z * z) + r, R + .004, "inside"); Assert.Greater(y, r * .8, "on the floor"); Assert.Less(y, Herds.PICKHIGH + .08, "no tower"); all.Add(new[] { x, y, z }); }
            for (int a = 0; a < all.Count; a++) for (int b = 0; b < a; b++) Assert.Greater(Math.Sqrt(Math.Pow(all[a][0] - all[b][0], 2) + Math.Pow(all[a][1] - all[b][1], 2) + Math.Pow(all[a][2] - all[b][2], 2)), r * .95, "berry " + a + " in berry " + b);
        }

        [Test]
        public void TheyPickABushTogetherAndTheNeighbourLiftsTheBasket()
        {
            var rig = new SceneRig(); var s = Life(rig, out int c); int from = c % rig.land.W, to = c / rig.land.W; Assert.AreEqual(c, s.Find(from, to, out double turn)); Assert.AreEqual(s.Side(c), turn); Assert.IsFalse(s.Start(c + 1), "no bush there"); Assert.IsTrue(s.Start(c)); s.Watched = true; Assert.AreEqual(1, s.Actors.Count, "the neighbour is there at once"); var f = s.Actors[0].F; Assert.IsTrue(f.Hw); Assert.AreEqual(Flora.T_BUSH_EMPTY, rig.land.Obj[c], "its bare picture, the berries hang on it one by one"); Assert.IsNotNull(rig.land.Kept); Assert.IsNotNull(rig.land.Alone);
            var berries = s.Parts.First(q => q.Mesh == "own_bp_berry"); var basket = s.Parts.First(q => q.Mesh == "own_bp_basket"); int own = 0, fell = 0, full = 0; double near = 9, low = 9, high = 0; s.Fell = b => fell++; s.Full = q => full++; Assert.AreEqual(-1, s.Take(0), "not in the very first moment"); double wait = 0;
            Assert.IsTrue(Runs(s, 120, () => s.Show == "full", () =>
            {
                f.Y = rig.land.StandY(f.X, f.Z) + f.SitY; Assert.AreEqual(s.Play.All.Count, berries.N); Assert.AreEqual(1, basket.N); low = Math.Min(low, basket.M[0][13]); s.Grasp(f, out var right, out var left); var hand = left ?? right; foreach (var b in s.Play.All) if (b.St == 3 && hand is Grips.At h) { double arm = Math.Sqrt(Math.Pow(Math.Abs(h.X) - Grips.ARM_X, 2) + Math.Pow(h.Y - Grips.ARM_Y, 2) + h.Z * h.Z); Assert.Less(arm, .42, "no arm is so long: " + h.X + " " + h.Y + " " + h.Z + " at " + s.Actors[0].U + " " + s.Actors[0].V + " berry " + b.X * s.Size + " " + b.Y * s.Size + " " + b.Z * s.Size); near = Math.Min(near, arm); }
                if (!s.Picks) return; wait += .05; if (wait < .4) return; wait = 0; int k = s.Play.All.FindIndex(b => b.Ripe && b.St == 0 && b.X < .05); if (k >= 0) { Assert.AreEqual(1, s.Take(k)); own++; }
                else { k = s.Play.Left <= 4 ? s.Play.All.FindIndex(b => b.Ripe && b.St == 0) : -1; if (k >= 0) { Assert.AreEqual(1, s.Take(k)); own++; } }
            }), "all are picked"); Assert.AreEqual(1, full); Assert.AreEqual(s.Play.Ripe, fell); Assert.Less(own, fell, "the neighbour picks some too"); Assert.Less(near, 1, "with its hand"); StringAssert.Contains(Berrying.Count(0, s.Play.Ripe), s.Tells());
            Runs(s, 4, () => false); high = basket.M[0][13]; Assert.Greater(high, low + .10, "the basket is lifted"); s.Grasp(f, out var r2, out var l2); Assert.IsNotNull(r2); Assert.IsNotNull(l2); Assert.IsTrue(s.On, "until the player goes");
            s.Stop(); Assert.IsFalse(s.On); Assert.IsFalse(f.Hw); Assert.AreEqual(0, f.RotX); Assert.IsNull(rig.land.Kept); Assert.IsNull(rig.land.Alone); Assert.AreEqual(Flora.T_BUSH_EMPTY, rig.land.Obj[c]); Assert.That(rig.folk.BushT[c], Is.InRange(20f, 40f), "then it has berries again"); Assert.AreNotEqual(c, s.Find(from, to, out _), "until then another one");
        }

        [Test]
        public void ABushHardlyTouchedStaysRipe()
        {
            var rig = new SceneRig(); var s = Life(rig, out int c); Assert.IsTrue(s.Start(c)); Runs(s, .5, () => false); int k = s.Play.All.FindIndex(b => b.Ripe); Assert.AreEqual(1, s.Take(k)); int green = s.Play.All.FindIndex(b => !b.Ripe); Assert.AreEqual(0, s.Take(green)); Assert.AreEqual(0, s.Play.All[green].St, "a green one stays"); Assert.IsTrue(s.Sits(out _, out _, out _)); Assert.IsTrue(s.Shoo()); Assert.IsFalse(s.Sits(out _, out _, out _)); s.Stop(); Assert.AreEqual(Flora.T_BUSH, rig.land.Obj[c]);
            foreach (int kind in new[] { Berrying.SAND, Berrying.ROCK }) Assert.AreEqual(-1, s.Find(c % rig.land.W, c / rig.land.W, out _, -1, kind), "no such bush here"); Assert.AreNotEqual(c, s.Find(c % rig.land.W, c / rig.land.W, out _, c), "not that one again");
        }

        [Test]
        public void InTheEveningALanternStandsThereAndLightsTheBush()
        {
            var rig = new SceneRig(); var s = Life(rig, out int c); double eve = 0; s.Eve = () => eve; Assert.IsTrue(s.Start(c)); s.Watched = true; Runs(s, .3, () => false); Assert.IsFalse(s.Lights.Any(l => l.On)); eve = 1; Runs(s, .3, () => false); Assert.IsTrue(s.Lights.Any(l => l.On && l.Meant && l.Walks && l.Power > 1)); Assert.AreEqual(1, s.Parts.First(p => p.Mesh == "own_stl_lamp").N); s.Stop(); Assert.IsFalse(s.Lights.Any(l => l.On));
        }

        [Test]
        public void WhatHasBeenPickedIsRemembered()
        {
            var b = new Berrybook(); Assert.AreEqual(0, b.Found); Assert.IsTrue(b.Add(Berrying.SAND, 30)); Assert.IsFalse(b.Add(Berrying.SAND, 12)); Assert.IsTrue(b.Add(Berrying.WILD, 7)); var c = Berrybook.Read(b.Saved); CollectionAssert.AreEqual(b.Of, c.Of); Assert.AreEqual(3, c.Bushes); Assert.AreEqual(2, c.Found); Assert.AreEqual(0, Berrybook.Read("").Bushes); Assert.AreEqual(0, Berrybook.Read("x:1.y").Bushes);
            Assert.AreEqual("1 ягода", Berrying.Count(0, 1)); Assert.AreEqual("3 ягоды", Berrying.Count(2, 3)); Assert.AreEqual("8 плодов", Berrying.Count(Berrying.WILD, 8));
        }
    }
}
