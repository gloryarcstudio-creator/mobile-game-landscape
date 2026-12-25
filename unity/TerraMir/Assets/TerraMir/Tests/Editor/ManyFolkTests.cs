// Checks a settlement of more than sixty (step U858): in the campaign everybody is there again after a start of the game, and each has a name of their own up to the hundredth.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class ManyFolkTests
    {
        [TearDown] public void Back() { Folk.Many = false; Wardrobe.Clear(); }

        [Test]
        public void EverybodyIsThereAfterAStart()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); var town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin); town.IndexBuildings(); var folk = town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; folk.Spawn(83);
            var s = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(SaveGame.Capture(land, lands, works, town, folk))); Assert.AreEqual(83, s.pop); folk.Spawn(5); Assert.IsTrue(SaveGame.Apply(s, land, lands, works, town, folk)); Assert.AreEqual(83, folk.People.Count);
            s.pop = 100000; Assert.IsTrue(SaveGame.Apply(s, land, lands, works, town, folk)); Assert.AreEqual(SaveGame.MANY, folk.People.Count, "a save gone bad fills no valley"); s.pop = 0; Assert.IsTrue(SaveGame.Apply(s, land, lands, works, town, folk)); Assert.AreEqual(Folk.START_FOLK, folk.People.Count);
        }

        [Test]
        public void AHundredNames()
        {
            Assert.AreEqual("Мила 2", Folk.Name(28), "the page's"); var page = Enumerable.Range(0, 28).Select(Folk.Name).ToArray(); Folk.Many = true; var all = Enumerable.Range(0, 100).Select(Folk.Name).ToArray(); CollectionAssert.AreEqual(page, all.Take(28)); CollectionAssert.AllItemsAreUnique(all);
            foreach (string n in all) { Assert.LessOrEqual(n.Length, 8, n); Assert.IsFalse(n.Contains(" "), n); } Assert.AreEqual("Мила 2", Folk.Name(100)); Assert.AreEqual("Платон 3", Folk.Name(299));
            // women and men by turns, as Core/Figure dresses them: their names end in «а» or «я», those of men hardly ever do
            string[] men = { "Савва", "Фома", "Лука", "Данила", "Кузьма", "Никита", "Илья" }; for (int k = 0; k < 100; k++) Assert.AreEqual(k % 2 == 0, (all[k].EndsWith("а") || all[k].EndsWith("я")) && !men.Contains(all[k]), all[k]);
        }

        [Test]
        public void ChildrenAreNotCalledAsTheGrownUps()
        {
            Folk.Many = true; var more = Enumerable.Range(28, 72).Select(Folk.Name).ToArray(); for (int k = 0; k < Kids.KID_N; k++) Assert.IsFalse(more.Contains(Doings.KidName(k)), Doings.KidName(k));
        }
    }
}
