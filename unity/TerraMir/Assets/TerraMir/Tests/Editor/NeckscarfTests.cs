// Step U1253: the player's scarf as a present: it is tied round the shoulders of whoever is chosen, lies outside the body they have, is kept with the game, and is told of in their story.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class NeckscarfTests
    {
        [SetUp] public void Bare() => Wardrobe.Clear(); [TearDown] public void BareAgain() => Wardrobe.Clear();

        [Test]
        public void ItLiesRoundTheShoulders()
        {
            var p = new List<double>(); var n = new List<double>(); var w = new List<double>(); var t = new List<int>(); Herds.Neckscarf(p, n, w, t); Assert.AreEqual(p.Count / 3, w.Count / 2); Assert.AreEqual(p.Count, n.Count); Assert.That(t.Count / 3, Is.InRange(400, 1600)); Assert.IsTrue(t.All(k => k >= 0 && k < p.Count / 3)); Assert.IsTrue(w.All(q => q >= 0 && q <= 1)); int wrong = 0;
            for (int k = 0; k < t.Count; k += 3) { double[] V(int q) => new[] { p[t[k + q] * 3], p[t[k + q] * 3 + 1], p[t[k + q] * 3 + 2] }; double[] a = V(0), b = V(1), c = V(2); double ux = b[0] - a[0], uy = b[1] - a[1], uz = b[2] - a[2], vx = c[0] - a[0], vy = c[1] - a[1], vz = c[2] - a[2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx, d = 0; for (int q = 0; q < 3; q++) d += x * n[t[k + q] * 3] + y * n[t[k + q] * 3 + 1] + z * n[t[k + q] * 3 + 2]; if (d < -1e-9) wrong++; } Assert.Less(wrong, t.Count / 3 * .03, "its faces look outwards");
            double low = 9, front = 9, high = -9; for (int k = 0; k < p.Count; k += 3) { low = Math.Min(low, p[k + 1]); high = Math.Max(high, p[k + 1]); if (p[k + 2] > .05 && Math.Abs(p[k]) > .04) front = Math.Min(front, p[k + 1]); Assert.Less(Math.Abs(p[k]), .125); Assert.Less(Math.Abs(p[k + 2]), .115); } Assert.That(low, Is.InRange(.14, .18), "behind"); Assert.Greater(front, low + .025, "shorter in front"); Assert.Less(high, .318);
        }

        [Test]
        public void ItIsKeptWithTheGame()
        {
            const string TIED = "2;1,62;2,62"; int was = Wardrobe.Version; Assert.IsNull(Wardrobe.Scarf(3, false)); Wardrobe.Tie(3, false, TIED); Wardrobe.Tie(1, true, "0;0,50"); Assert.Greater(Wardrobe.Version, was); Assert.AreEqual(TIED, Wardrobe.Scarf(3, false)); Assert.IsNull(Wardrobe.Scarf(3, true)); Assert.IsFalse(Wardrobe.Given(3, false), "they have their own name and clothes"); var kept = Wardrobe.Save(); Assert.AreEqual(2, kept.Length); Wardrobe.Clear(); Assert.IsNull(Wardrobe.Scarf(3, false)); Wardrobe.Load(kept); Assert.AreEqual(TIED, Wardrobe.Scarf(3, false)); Assert.AreEqual("0;0,50", Wardrobe.Scarf(1, true));
            Wardrobe.Wear(3, false, 0, Wardrobe.TINTS[0], Wardrobe.SKINS[0], 1, Wardrobe.CLOTHS[2]); Wardrobe.Undo(3, false); Assert.AreEqual(TIED, Wardrobe.Scarf(3, false), "the scarf stays"); Wardrobe.Tie(3, false, null); Wardrobe.Tie(1, true, "3"); Assert.AreEqual(0, Wardrobe.Count, "none, and a white cloth is none either"); foreach (string odd in new[] { "", "x", "7;9,9", "0;0,1" }) { Wardrobe.Load(new[] { new Suit { k = 2, scarf = odd } }); Assert.IsNull(Wardrobe.Scarf(2, false), odd); }
        }

        [Test]
        public void TheBookCountsWhatWasGivenAway()
        {
            var b = Dyebook.From("2|5|0;0,50|1;0,50"); Assert.AreEqual(2, b.Made); Assert.AreEqual(0, b.Given); var c = Knotdye.From("4;1,60"); string hung = b.Rail(0).Saved + b.Rail(1).Saved; Assert.IsTrue(b.Give(c)); Assert.IsFalse(b.Give(c)); Assert.IsFalse(b.Give(new Knotdye())); Assert.AreEqual(2, b.Given); Assert.AreEqual(hung, b.Rail(0).Saved + b.Rail(1).Saved, "those on the rail stay where they are"); var d = Dyebook.From(b.Saved); Assert.AreEqual(2, d.Given); Assert.AreEqual(2, d.Made); Assert.AreEqual(b.Kinds, d.Kinds); Assert.AreEqual(0, Dyebook.From("3,-4|1").Given);
        }

        [Test]
        public void WhoeverIsChosenWearsIt()
        {
            var rig = new SceneRig(); rig.sites.List.Add(new Building { T = Vatyard.KIND, I = 18, J = 13, Done = true, Prog = 1, Lvl = 1 }); rig.sites.IndexBuildings(); var s = new Vatlife(rig.land, rig.lands, rig.sites, rig.folk, null); rig.Wire(s, 97); var got = new List<(Gathering.Actor a, Knotdye c, bool first)>(); int hung = 0; s.Gave += (a, c, first) => got.Add((a, c, first)); s.Hung += (c, first) => hung++; s.Watched = true; Assert.IsTrue(s.Start(true, s.Courts()[0]), s.Why); s.Play(true); double t = 0; void For(double secs) { for (double n = 0; n < secs; n += .05, t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } } void Until(Func<bool> so) { for (int n = 0; n < 400 && !so(); n++) For(.05); Assert.IsTrue(so(), s.Own.St + " " + s.Own.T); }
            void Dye(int vat) { Until(() => s.Folds); s.Fold(1); Assert.IsTrue(s.Dips(vat)); Until(() => s.Ready && s.Own.St == "fold"); Assert.IsFalse(s.Offer(), "it is not opened yet"); Assert.IsTrue(s.Unfold()); Until(() => s.Own.St == "show"); }
            Dye(1); Assert.IsTrue(s.Offer()); Assert.IsTrue(s.Offers); StringAssert.Contains("Кому подарить", s.Tells(0)); Assert.IsFalse(s.Shown); For(1); Assert.IsTrue(s.Keeps()); Assert.IsTrue(s.Shown, "the player thinks again"); Assert.IsTrue(s.Offer()); For(1); Assert.IsFalse(s.Give(null)); var to = s.Actors.First(a => a.K == Vatyard.DYER); Assert.IsTrue(s.Give(to)); Assert.IsFalse(s.Give(to)); double last = s.Own.X; for (int n = 0; n < 30 && s.Own.St == "give"; n++) { For(.05); if (s.Own.St == "give") Assert.Less(Math.Abs(s.Own.X - last), .05); last = s.Own.X; }
            Assert.AreEqual("given", s.Own.St); Assert.IsFalse(s.Own.Open, "it is tied"); Assert.AreEqual(1, got.Count); Assert.AreSame(to, got[0].a); Assert.IsTrue(got[0].first); Assert.AreEqual(1, s.Book.Given); Assert.AreEqual(0, s.Book.Made); StringAssert.Contains(Folk.Name(rig.folk.People.IndexOf(to.F)), s.Tells(0)); StringAssert.Contains("Спасибо", s.Tells(0)); For(2); Assert.Less(Math.Abs(Math.IEEERemainder(to.Rot - s.Actors.First(a => a.Host).Rot, 2 * Math.PI)), 1.9);
            s.Play(); Assert.IsTrue(s.Folds, "another one"); Assert.IsNull(s.Glad); Dye(0); Assert.IsTrue(s.Offer()); s.Quit(); Assert.AreEqual(1, hung, "nobody was chosen: it hangs on the rail"); Assert.AreEqual(1, s.Book.Made); Assert.AreEqual(1, got.Count); Assert.IsFalse(s.Mine);
        }

        [Test]
        public void TheirStoryTellsOfIt()
        {
            var rig = new SceneRig(); var L = new Lifestory(rig.sites, rig.folk, null, new Doings(rig.land, rig.sites, rig.folk, null), null); L.Scarved(2, false, Knotdye.From("0;0,50")); L.Scarved(2, false, Knotdye.From("4;2,50")); var told = L.Days(2, false).Select(q => q.Text).Where(q => q.Contains("платок")).ToList(); Assert.AreEqual(1, told.Count, "only the last one"); StringAssert.Contains(Knotdye.From("4;2,50").Name, told[0]); StringAssert.StartsWith(Lifestory.POTTED, told[0]);
        }
    }
}
