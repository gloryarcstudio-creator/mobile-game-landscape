// Step U1278: hide-and-seek with the children (Core/Seeking, Core/Seeklife, Core/Seekware).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class SeeklifeTests
    {
        static Seeking Game(int many, List<string> heard = null, int seed = 1) { var all = new List<Seeking.Child>(); for (int k = 0; k < many; k++) all.Add(new Seeking.Child { K = k, Kind = k }); var p = new Seeking(all, seed); if (heard != null) p.Heard = (what, c) => heard.Add(what); return p; }
        static void Until(Seeking p, Func<bool> done, double most = 40) { for (double t = 0; t < most && !done(); t += .05) p.Update(.05); Assert.IsTrue(done(), "it does not come to that, it is " + p.St); }

        [Test]
        public void OneCountsToFiveAndWhoPeepsWaits()
        {
            var heard = new List<string>(); var p = Game(4, heard); Assert.AreEqual(0, p.Shut); Until(p, () => p.St == "count"); Assert.IsFalse(p.Find(p.Children[0]), "not while one counts"); Until(p, () => p.Said == 2); Assert.AreEqual(1, p.Shut, 1e-6); p.Peeps = true; for (int k = 0; k < 200; k++) p.Update(.05); Assert.AreEqual(2, p.Said); Assert.AreEqual(1, heard.Count(h => h == "peeps"), "it is said once"); p.Peeps = false; Until(p, () => p.St == "seek"); Assert.AreEqual(Seeking.COUNTS, p.Said); Assert.AreEqual(Seeking.COUNTS, heard.Count(h => h == "number")); Assert.AreEqual(0, p.Shut, 1e-6); Assert.AreEqual(1, heard.Count(h => h == "opens"));
        }

        [Test]
        public void TheyShowThemselvesNowAndThenAndAnswerACall()
        {
            for (int seed = 0; seed < 12; seed++)
            {
                var heard = new List<string>(); var p = Game(3, heard, seed); Until(p, () => p.Seeks); heard.Clear(); var shown = new bool[3]; for (int k = 0; k < 400; k++) { p.Update(.05); for (int q = 0; q < 3; q++) { Assert.That(p.Children[q].Tell, Is.InRange(0, 1)); if (p.Children[q].Tell > .9) shown[q] = true; } } Assert.IsTrue(shown.All(s => s), "each of them in twenty seconds"); Assert.GreaterOrEqual(heard.Count(h => h == "tells"), 6);
                Assert.IsTrue(p.Calm); Assert.IsTrue(p.Call(p.Children[1])); Assert.Greater(p.Children[1].Calls, 2); Assert.IsFalse(p.Call(p.Children[1]), "a breath between two calls"); for (int k = 0; k < 20; k++) p.Update(.05); Assert.Greater(p.Children[1].Tell, .5, "and it shows itself at once"); Until(p, () => p.Calm); Assert.AreEqual(1, p.Calls);
                // found once, and only once; the last one ends it
                Assert.IsTrue(p.Find(p.Children[1])); Assert.IsFalse(p.Find(p.Children[1])); Assert.IsFalse(p.Call(p.Children[1])); Assert.IsFalse(p.Find(new Seeking.Child())); Assert.IsFalse(p.Find(null)); StringAssert.Contains("двоих", p.Tells()); p.Find(p.Children[0]); Assert.IsFalse(p.Over); p.Find(p.Children[2]); Assert.AreEqual(3, p.Found); p.Update(.05); Assert.IsFalse(p.Over, "it still jumps out"); Until(p, () => p.Over); Assert.AreEqual(1, heard.Count(h => h == "over")); Assert.AreEqual("Нашлись все", p.Tells());
            }
        }

        [Test]
        public void TheBookKeepsWhoWasWhereAndOffersWhatIsNew()
        {
            var b = new Seekbook(); Assert.AreEqual(3, b.Most); double far = b.Far; b.Rounds = 1; Assert.AreEqual(4, b.Most); b.Rounds = 9; Assert.AreEqual(5, b.Most); Assert.Greater(b.Far, far); Assert.LessOrEqual(b.Most, Seeklife.MANY); b.Came(2); b.Came(2); b.Came(7); b.Came(-1); b.Came(99); Assert.AreEqual(2, b.Found); Assert.AreEqual(3, b.Finds); var c = Seekbook.Read(b.Saved); Assert.AreEqual(b.Saved, c.Saved); Assert.AreEqual(3, c.Finds); Assert.IsFalse(b.Saved.Contains("|"));
            foreach (string bad in new[] { null, "", "x", "1.2", "1.a.0.0.0.0.0.0.0", "-4.1.1.1.1.1.1.1.1" }) Assert.AreEqual(0, Seekbook.Read(bad).Found, bad);
            for (int k = 0; k < 8; k++) b.Times[k] = k is 1 or 6 ? 0 : 3; var dice = new Random(5); for (int n = 0; n < 30; n++) { var all = b.Order(() => dice.NextDouble()); Assert.AreEqual(Seeking.KINDS, all.Distinct().Count()); CollectionAssert.AreEquivalent(new[] { 1, 6 }, all.Take(2)); }
            Assert.AreEqual(Seeking.KINDS, Seeking.PLACES.Length); Assert.AreEqual(Seeking.COUNTS, Seeking.RHYME.Length); foreach (var p in Seeking.PLACES) { Assert.That(p.Says.Length, Is.InRange(18, 62), p.Name); Assert.That(p.Hint.Length, Is.InRange(15, 62), p.Name); }
        }

        static readonly string[] PIECES = { "barrel", "lid", "eyes", "boots", "bush", "hay", "pole", "hat", "line", "sheet", "crate", "cap", "boat", "oar", "show0", "show1", "show2", "show3", "show4", "show5", "show6", "show7" };
        [Test]
        public void TheHidingPlacesAreAsHighAsAChild()
        {
            foreach (string s in PIECES) { List<double> pos = new List<double>(), nor = new List<double>(), col = new List<double>(); var tri = new List<int>(); Herds.Shape("own_hs_" + s, pos, nor, col, tri); Assert.Greater(tri.Count, 60, s); Assert.AreEqual(pos.Count, nor.Count, s); double low = 9, top = -9, wide = 0; for (int k = 0; k < pos.Count; k += 3) { Assert.IsFalse(double.IsNaN(pos[k] + pos[k + 1] + pos[k + 2]), s); low = Math.Min(low, pos[k + 1]); top = Math.Max(top, pos[k + 1]); wide = Math.Max(wide, Math.Abs(pos[k])); } Assert.That(top - low, Is.InRange(.005, .48), s); Assert.Less(wide, .42, s); }
        }

        // a village with children: three houses of the third level
        static SceneRig Village(out Kids kids, out Seeklife s)
        {
            var rig = new SceneRig(); rig.land.ArtRevision = 455; kids = new Kids(rig.folk, rig.land, rig.lands, rig.sites) { Eve = () => 0, RainNow = () => false, Rain = over => false }; s = new Seeklife(rig.land, rig.lands, rig.sites, rig.folk, kids); rig.Wire(s, 1278); int built = 0; for (int n = 0; n < 4 && rig.sites.SuggestSpot("house", out int i, out int j); n++) { var b = rig.sites.Place(i, j, "house"); if (b == null) break; b.Prog = 1; rig.sites.Finish(b); b.Lvl = 3; built++; } Assert.GreaterOrEqual(built, 2); return rig;
        }
        [Test]
        public void TheyHideApartAreFoundAndGoHome()
        {
            var rig = Village(out var kids, out var s); double t = 0; void Goes(double seconds) { for (double e = t + seconds; t < e;) { t += .05; rig.folk.Update(.05, t); kids.Update(.05, t); s.Update(.05, t); } } Goes(3); Assert.IsFalse(s.On); int players = s.Players; Assert.GreaterOrEqual(players, 2, "children of the three houses"); int kept = 0; s.Kept = () => kept++; var heard = new List<string>(); s.Heard = (what, n) => heard.Add(what);
            for (int round = 0; round < 3; round++)
            {
                heard.Clear(); if (round == 1) s.Stop(); Assert.AreEqual(players, s.On ? players : s.Players, "once more: they are asked at once"); Assert.IsTrue(s.Start(), s.Why); int many = s.Nests.Count; Assert.AreEqual(Math.Min(players, s.Book.Most), many); Assert.AreEqual(many, s.Actors.Count); Assert.AreEqual(many, s.Nests.Select(n => n.Child.Kind).Distinct().Count()); Assert.IsTrue(s.Takes(s.From));
                for (int a = 0; a < many; a++)
                {
                    var n = s.Nests[a]; int c = n.Cell; Assert.IsTrue(s.Takes(c)); Assert.AreEqual(0, rig.land.Path[c]); Assert.AreEqual(0, rig.land.Bld[c]); Assert.AreEqual(0, rig.land.Obj[c]); Assert.GreaterOrEqual(n.Seen, 2); Assert.IsFalse(rig.lands.Hidden(c)); double far = Math.Sqrt(Math.Pow(n.X - s.From % rig.land.W - .5, 2) + Math.Pow(n.Z - s.From / rig.land.W - .5, 2)); Assert.That(far, Is.InRange(Seeklife.LEASTFAR, s.Book.Far + 12.6)); for (int b = 0; b < a; b++) Assert.GreaterOrEqual(Math.Sqrt(Math.Pow(n.X - s.Nests[b].X, 2) + Math.Pow(n.Z - s.Nests[b].Z, 2)), Seeklife.APART - 1 - 1e-6); Assert.AreEqual(Kids.GUEST, n.H.St);
                }
                Goes(Seeking.MEETS + 2); Assert.AreEqual("count", s.Play.St); Goes(Seeking.COUNTS * Seeking.EACH + 3); Assert.IsTrue(s.Play.Seeks); foreach (var n in s.Nests) { Assert.Less(Math.Abs(n.H.X - n.X) + Math.Abs(n.H.Z - n.Z), .8, "it sits in its place"); s.At(n, out double x, out double y, out double z); Assert.That(y - n.Y, Is.InRange(.05, .30)); Assert.IsTrue(s.Plain(n, x, y + 5, z + 4)); } Assert.GreaterOrEqual(s.Parts.Sum(p => p.N), many);
                var near = s.Nests[many - 1]; Assert.AreSame(near, s.Closest(near.X, near.Z)); Assert.IsTrue(s.Play.Call(near.Child)); Goes(1); int had = s.Book.Finds; while (s.Play.Found < s.Play.All) { var n = s.Closest(s.X, s.Z); Assert.IsTrue(s.Play.Find(n.Child)); Goes(1.2); } Assert.IsNull(s.Closest(s.X, s.Z)); Assert.AreEqual(had + many, s.Book.Finds); Goes(2); Assert.IsTrue(s.Play.Over); Assert.AreEqual(round + 1, s.Book.Rounds); Assert.AreEqual(many, heard.Count(h => h == "found")); Assert.AreEqual(1, heard.Count(h => h == "over")); s.Together(); Goes(1); double x0 = s.From % rig.land.W + .5, z0 = s.From / rig.land.W + .5; foreach (var n in s.Nests) Assert.Less(Math.Abs(n.H.X - x0) + Math.Abs(n.H.Z - z0), 1.6, "they stand together again");
            }
            Assert.AreEqual(3 + s.Book.Finds, kept); var all = s.Nests.Select(n => n.H).ToList(); s.Stop(); Assert.IsFalse(s.On); Assert.AreEqual(0, s.Actors.Count); Goes(.1); Assert.AreEqual(0, s.Parts.Sum(p => p.N)); foreach (var h in all) Assert.AreNotEqual(Kids.GUEST, h.St); Goes(40); Assert.AreEqual(players, s.Players, "all of them are at home again");
        }

        [Test]
        public void WithoutChildrenNobodyHides()
        {
            var rig = new SceneRig(); rig.land.ArtRevision = 455; var kids = new Kids(rig.folk, rig.land, rig.lands, rig.sites) { Eve = () => 0, RainNow = () => false, Rain = over => false }; var s = new Seeklife(rig.land, rig.lands, rig.sites, rig.folk, kids); rig.Wire(s, 1278); Assert.AreEqual(0, s.Players); Assert.IsFalse(s.Start()); Assert.AreEqual("no children", s.Why); s.Update(.05, 1); Assert.AreEqual(0, s.Parts.Sum(p => p.N)); s.Stop();
        }
    }
}
