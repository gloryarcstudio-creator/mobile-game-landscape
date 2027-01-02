// Step U1287: the neighbours look at a picture of the player's: Core/Vernissage.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class VernissageTests
    {
        static int Place(SceneRig r)
        {
            r.sites.SuggestSpot("house", out int i, out int j); int c = r.land.Idx(i, j); r.land.Obj[c] = (byte)Folk.T_EASEL; return c;
        }
        static (SceneRig, Vernissage, int, Kids) Made(bool children)
        {
            var r = new SceneRig(); r.land.ArtRevision = 455; var kids = new Kids(r.folk, r.land, r.lands, r.sites) { Eve = () => 0, RainNow = () => false, Rain = over => false };
            if (children) { r.sites.SuggestSpot("house", out int i, out int j); var b = r.sites.Place(i, j, "house"); b.Prog = 1; r.sites.Finish(b); b.Lvl = 3; double t = 0; for (int n = 0; n < 400 && kids.List.Count(h => kids.Idle(h)) < 2; n++, t += .05) { r.folk.Update(.05, t); kids.Update(.05, t); } }
            var s = new Vernissage(r.land, r.lands, r.sites, r.folk, kids); r.Wire(s, 1287); return (r, s, Place(r), kids);
        }
        static bool Begin(SceneRig r, Vernissage s, int c, int sheet, string colours = "") { double x = c % r.land.W + .5, z = c / r.land.W + .5; return s.Start(c, x + TerraMath.Wdx(x, z), r.land.StandY(x, z), z + TerraMath.Wdz(x, z), .45, sheet, colours); }

        [Test]
        public void TheyComeAreAmazedAndSayWhatTheyThink()
        {
            var (r, s, c, kids) = Made(false); double t = 0; void Go(double time) { for (double e = t + time; t < e; t += .05) { r.folk.Update(.05, t); s.Update(.05, t); } } int petals = 0; s.Clod = (x, y, z, vx, vy, vz, life, size, hue) => { petals++; Assert.Greater(size * Clods.SIZE, .004, "one can see it"); };
            Assert.IsFalse(s.On); Assert.IsTrue(Begin(r, s, c, 1, "Сколько солнца!")); Assert.IsTrue(s.Veiled); Assert.GreaterOrEqual(s.Actors.Count, 3); Assert.IsFalse(s.Next(), "the cloth is still on it"); Assert.IsFalse(s.Ask(s.Actors[0])); Go(5); Assert.IsTrue(s.Actors.All(a => a.St == "here")); Assert.IsTrue(s.Veiled, "it waits for the player");
            foreach (var a in s.Actors) foreach (var o in s.Actors) if (a != o) Assert.Greater(Math.Abs(a.U - o.U) + Math.Abs(a.V - o.V), .25, "they do not stand in each other");
            foreach (var a in s.Actors) Assert.Greater(Math.Abs(a.U), .25, "nobody stands before the picture"); Assert.IsTrue(s.Unveil()); Assert.IsFalse(s.Unveil()); double slid = 0; for (int n = 0; n < 24; n++) { Go(.05); Assert.GreaterOrEqual(s.Slid, slid); slid = s.Slid; } Assert.AreEqual(1, slid); Assert.Greater(petals, 20);
            var heard = new List<string>(); for (int n = 0; n < 900 && !s.Over; n++) { Go(.05); if (s.Line != "" && !heard.Contains(s.Line)) heard.Add(s.Line); } Assert.IsTrue(s.Over, "all of them speak by themselves"); Assert.AreEqual(s.Actors.Count, s.Heard); Assert.AreEqual(s.Actors.Count, heard.Count, "each says something else"); CollectionAssert.Contains(heard, "Сколько солнца!");
            Assert.IsTrue(s.Ask(s.Actors[0])); Assert.IsFalse(heard.Contains(s.Line), "the second time something else"); s.Stop(); Assert.IsFalse(s.On); Assert.IsNull(r.land.Kept); Assert.AreEqual(0, r.folk.People.Count(f => f.Hw), "all are free again");
        }

        [Test]
        public void WhoIsTouchedSpeaksAndNobodyPaintsMeanwhile()
        {
            var (r, s, c, kids) = Made(false); double t = 0; void Go(double time) { for (double e = t + time; t < e; t += .05) { r.folk.Update(.05, t); s.Update(.05, t); } } var lazy = r.folk.People[0]; lazy.Rest = true; lazy.RestC = c; r.folk.Resting[c] = 1;
            Assert.IsTrue(Begin(r, s, c, 0)); Assert.AreNotEqual(c, lazy.RestC); s.Unveil(); for (int n = 0; n < 200 && s.Heard == 0; n++) Go(.05); Assert.AreEqual(1, s.Heard); var a = s.Actors[s.Actors.Count - 1]; Gathering.Drawn(a, out double x, out double y, out double z); Assert.AreSame(a, s.Touch(x, y + 3, z, 0, -1, 0)); Assert.IsNull(s.Touch(x + 3, y + 3, z, 0, -1, 0)); Assert.IsTrue(s.Ask(a)); Assert.AreSame(a, s.Who);
            var late = r.folk.People.First(f => !s.Holds(f)); late.RestC = c; Go(.1); Assert.AreNotEqual(c, late.RestC, "who wanted to paint goes somewhere else"); r.land.Obj[c] = 0; Go(.1); Assert.IsFalse(s.On, "the easel is gone");
        }

        [Test]
        public void WhoComesToAPictureOfThePlayersHoldsNoBrush()
        {
            foreach (bool own in new[] { false, true })
            {
                var (r, s, c, kids) = Made(false); r.folk.Hangs = k => own; var f = r.folk.Invite(c); Assert.IsNotNull(f); Assert.AreEqual(!own, f.Paint); string now = new Doings(r.land, r.sites, r.folk, null).Of(f); Assert.AreEqual(own, now.Contains("вашей картиной"), now);
            }
        }

        [Test]
        public void ChildrenComeToo()
        {
            var (r, s, c, kids) = Made(true); Assert.GreaterOrEqual(kids.List.Count(h => kids.Idle(h)), 1); Assert.IsTrue(Begin(r, s, c, 11)); Assert.IsTrue(s.Actors.Any(a => a.H != null)); var h1 = s.Actors.First(a => a.H != null); Assert.IsTrue(s.Has(h1.H)); Assert.AreEqual("смотрит вашу картину", s.Says(h1.H)); s.Stop(); Assert.IsFalse(s.Has(h1.H));
        }

        [Test]
        public void TheWordsFitAndEveryPictureHasItsOwn()
        {
            Assert.AreEqual(Sketches.N, Vernissage.Known); var all = Vernissage.Lines.ToList(); Assert.AreEqual(all.Count, all.Distinct().Count()); foreach (string s in all) { Assert.That(s.Length, Is.InRange(14, 72), s); Assert.IsTrue(s.EndsWith(".") || s.EndsWith("!") || s.EndsWith("?") || s.EndsWith("…"), s); }
        }

        [Test]
        public void TheCardOfAnEaselOffersIt()
        {
            var (r, s, c, kids) = Made(false); var decor = new Decor(UnityEngine.JsonUtility.FromJson<DecorSet>(UnityEngine.Resources.Load<UnityEngine.TextAsset>("TerraMir/decor").text), r.land, r.lands, r.sites); PlaceCard Card(bool shown) => PlaceCard.Of(c, r.land, r.folk, decor, r.sites, shown: shown); Assert.IsFalse(Card(false).Acts.Any(a => a.What == PlaceCard.Do.Show)); var with = Card(true); Assert.AreEqual(PlaceCard.Do.Show, with.Acts.First(a => a.First).What); Assert.AreEqual(1, with.Acts.Count(a => a.First));
        }
    }
}
