// Step U1270: the shelves with all that was gathered (Core/Curios, Core/Curioware).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class CuriosTests
    {
        // step U1272: the shells of the fireworks stand there once they were launched; each evening with a finale adds one
        [Test]
        public void TheFireworksHaveTheirShelf()
        {
            Curios With(Skybook sky) => Curios.Of(new Geodebook(), new Catch(), k => false, new Berrybook(), new Jambook(), new Mowbook(), new Fables.Heard(), sky); Curios.Shelf Sky(Skybook sky) => With(sky).Shelves.Find(s => s.Key == "sky");
            Assert.AreEqual(Skyfire.KINDS, Sky(null).List.Count); Assert.AreEqual(0, Sky(null).Found); Assert.AreEqual(0, Sky(new Skybook()).Found, "nobody has launched one yet"); Assert.AreEqual(Skyfire.FIRST, Sky(new Skybook { Rockets = 3 }).Found); Assert.AreEqual(Skyfire.FIRST + 2, Sky(new Skybook { Rockets = 90, Evenings = 2 }).Found); Assert.IsTrue(Sky(new Skybook { Rockets = 900, Evenings = 40 }).Full);
            foreach (var c in Sky(null).List) { Assert.That(c.Says.Length, Is.InRange(20, 90), c.Name); Assert.That(c.Hint.Length, Is.InRange(20, 90), c.Name); } CollectionAssert.AllItemsAreUnique(Sky(null).List.ConvertAll(c => c.Says));
        }

        static Curios Empty() => Curios.Of(new Geodebook(), new Catch(), k => false, new Berrybook(), new Jambook(), new Mowbook(), new Fables.Heard());

        [Test]
        public void EveryThingHasAModelANameAStoryAndAHint()
        {
            var all = Empty(); Assert.AreEqual(0, all.Found); Assert.AreEqual(Geode.KINDS + Catch.KINDS.Length + Figureheads.Count + Berrying.KINDS + Jamming.KINDS + Mowing.BEASTS + Fables.ALL.Length + Skyfire.KINDS + Honeying.KINDS + Purring.CATS + Woofing.DOGS + Beaconing.KINDS + Seeking.KINDS + Sketches.N + Sandwork.PLANS.Length + Garland.NAMED + Skimming.KINDS, all.All); var models = new HashSet<string>(); var keys = new HashSet<string>(); var names = new HashSet<string>(Herds.Names); foreach (var s in all.Shelves)
            {
                Assert.IsTrue(keys.Add(s.Key)); Assert.That(s.List.Count, Is.InRange(4, 24), s.Title); Assert.AreEqual(s.List.Count, s.List.Select(c => c.Name).Distinct().Count(), s.Title); foreach (var c in s.List)
                {
                    Assert.IsTrue(models.Add(c.Model), c.Model); Assert.IsTrue(c.Model.StartsWith("cut:") || s.Key == "art" && c.Model.StartsWith("art:") || s.Key == "sky" && c.Model.StartsWith("sky:") || names.Contains(c.Model), c.Model); Assert.That(c.Name.Length, Is.InRange(3, 26), c.Name); Assert.IsTrue(char.IsUpper(c.Name[0]), c.Name); Assert.That(c.Says.Length, Is.InRange(18, 120), c.Name + ": " + c.Says); Assert.That(c.Hint.Length, Is.InRange(15, 70), c.Name + ": " + c.Hint); Assert.AreEqual("", c.Much); Assert.IsFalse(c.Has);
                }
            }
        }

        [Test]
        public void TheShelvesReadTheBooksOfThePastimes()
        {
            var stones = new Geodebook(); stones.Add(3); stones.Add(3); var fish = new Catch(); var berries = new Berrybook(); berries.Of[1] = 12; var jam = new Jambook(); jam.Of[2] = 21; var meadow = new Mowbook(); meadow.Met[4] = 2; var tales = new Fables.Heard(); tales.Note(5); var all = Curios.Of(stones, fish, k => k == 8, berries, jam, meadow, tales); Assert.AreEqual(6, all.Found);
            Curio Of(string key, int k) => all.Shelves.Find(s => s.Key == key).List[k]; Assert.AreEqual("Найдено: 2", Of("stone", 3).Much); Assert.AreEqual("Собрано: 12", Of("berry", 1).Much); Assert.AreEqual("Сварено: 21 банка", Of("jam", 2).Much); Assert.AreEqual("Встреч: 2", Of("meadow", 4).Much); Assert.IsTrue(Of("figure", 8).Has); Assert.IsFalse(Of("figure", 0).Has); Assert.IsTrue(Of("tale", 5).Has);
            jam.Of[2] = 3; Assert.AreEqual("Сварено: 3 банки", Curios.Of(stones, fish, k => false, berries, jam, meadow, tales).Shelves.Find(s => s.Key == "jam").List[2].Much); jam.Of[2] = 12; Assert.AreEqual("Сварено: 12 банок", Curios.Of(stones, fish, k => false, berries, jam, meadow, tales).Shelves.Find(s => s.Key == "jam").List[2].Much);
            foreach (var k in Catch.KINDS) if (k.Land > 0) StringAssert.Contains(Voyage.LANDS[k.Land].Name, Curios.Where(k, 0)); Assert.AreNotEqual(Curios.Where(Catch.KINDS[0], 0), Curios.Where(Catch.KINDS[2], 2), "near the shore and out at sea");
        }

        [Test]
        public void WhatIsNewSinceTheLastLookIsMarkedOnce()
        {
            var stones = new Geodebook(); stones.Add(0); Curios Now() => Curios.Of(stones, new Catch(), k => false, new Berrybook(), new Jambook(), new Mowbook(), new Fables.Heard()); CollectionAssert.AreEqual(new[] { "own_gd_h0a" }, Now().Fresh("")); string seen = Now().Seen; Assert.AreEqual(0, Now().Fresh(seen).Count); stones.Add(0); Assert.AreEqual(0, Now().Fresh(seen).Count, "another one of the same is nothing new"); stones.Add(7); CollectionAssert.AreEqual(new[] { "own_gd_h7a" }, Now().Fresh(seen)); Assert.AreEqual(1, Now().Shelves.Count(s => s.Found == 2));
        }

        [Test]
        public void TheRowsAreFilledEvenly()
        {
            for (int n = 1; n <= 24; n++) for (int most = 3; most <= 9; most++) { int a = Curios.Across(n, most); Assert.That(a, Is.InRange(1, most)); int rows = (n + a - 1) / a; Assert.AreEqual((n + most - 1) / most, rows, "no more rows than needed"); int last = n - (rows - 1) * a; Assert.GreaterOrEqual(last, 1); if (rows > 1 && n > 2 * most) Assert.GreaterOrEqual(a - last, 0); } Assert.AreEqual(6, Curios.Across(12, 8)); Assert.AreEqual(8, Curios.Across(22, 8)); Assert.AreEqual(5, Curios.Across(10, 9));
        }

        [Test]
        public void TheWoodHasNoSeamWhereItBeginsAnew()
        {
            const int N = 128; var px = Curiowood.Boards(N, 2); Assert.AreEqual(N * N * 4, px.Length); double At(int x, int y) => px[(y * N + x) * 4]; double side = 0, inner = 0; for (int y = 0; y < N; y++) { side += Math.Abs(At(0, y) - At(N - 1, y)); inner += Math.Abs(At(N / 2, y) - At(N / 2 - 1, y)); } Assert.Less(side, inner * 2.5 + N, "from right to left"); for (int k = 3; k < px.Length; k += 4) Assert.AreEqual(255, px[k]); double low = 255, high = 0; for (int k = 0; k < px.Length; k += 4) { low = Math.Min(low, px[k]); high = Math.Max(high, px[k]); } Assert.Greater(high - low, 60, "grain and seams"); Assert.Greater(px[0 + 4 * (N / 4 * N)], px[2 + 4 * (N / 4 * N)], "brown");
        }

        [Test]
        public void TheBowlsAndJarsStandOnTheirFeet()
        {
            for (int k = 0; k < 9; k++) { string name = k < 5 ? "own_cu_b" + k : "own_cu_j" + (k - 5); var p = new List<double>(); Herds.Shape(name, p, new List<double>(), new List<double>(), new List<int>()); double low = 1e9, high = -1e9, wide = 0; for (int i = 0; i < p.Count; i += 3) { low = Math.Min(low, p[i + 1]); high = Math.Max(high, p[i + 1]); wide = Math.Max(wide, Math.Max(Math.Abs(p[i]), Math.Abs(p[i + 2]))); } Assert.That(low, Is.InRange(-.002, .002), name); Assert.That(high, Is.InRange(.09, .17), name); Assert.Less(wide, .13, name); }
        }
    }
}
