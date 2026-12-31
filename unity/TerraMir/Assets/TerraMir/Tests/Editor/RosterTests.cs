// The «Жители» tab (step U855): who is in the list, in what order, and the work offered to those who have none.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class RosterTests
    {
        Construction town; Folk folk; Kids kids;
        Building Add(string t, int i, int j) { var b = new Building { T = t, I = i, J = j, Done = true, Prog = 1 }; town.List.Add(b); return b; }
        System.Collections.Generic.List<Roster.Row> Of(Roster.Who who, Wish wish = null) => Roster.Of(who, town, kids, f => "гуляет", h => "играет", wish);

        [SetUp]
        public void Town()
        {
            Wardrobe.Clear(); var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works) { NowSeconds = () => 1000000 };
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); folk = town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; folk.Spawn(8); var s = town.Stock; s.Wood = 5; s.Stone = 20; s.Food = 10; s.Planks = 20;
            kids = new Kids(folk, land, lands, town); for (int k = 0; k < 3; k++) { kids.List[k].B = town.Hall; kids.List[k].Ok = true; } kids.List[3].B = null;
        }
        [TearDown] public void Empty() => Wardrobe.Clear();

        [Test]
        public void EverybodyIsThereAsTheyCame()
        {
            var all = Of(Roster.Who.All); Assert.AreEqual(11, all.Count); Assert.AreEqual(all.Count, Roster.Count(Roster.Who.All, folk, kids)); CollectionAssert.AreEqual(Enumerable.Range(0, 8).Select(Folk.Name).Concat(new[] { "Тёма", "Маша", "Лёва" }), all.Select(r => r.Name)); Assert.AreEqual("Гуляет", all[0].Now); Assert.AreEqual("Играет", all[8].Now); Assert.IsNull(all[0].Jobs);
            var young = Of(Roster.Who.Children); Assert.AreEqual(3, young.Count); Assert.AreEqual(3, Roster.Count(Roster.Who.Children, folk, kids)); Assert.IsTrue(young.All(r => r.Kid != null && r.K == -1)); kids.List[1].St = "in"; kids.List[1].Grow = 0; Assert.AreEqual("Дома", Of(Roster.Who.Children)[1].Now);
            kids = null; Assert.AreEqual(8, Of(Roster.Who.All).Count); Assert.AreEqual(8, Roster.Count(Roster.Who.All, folk, null)); Assert.IsEmpty(Of(Roster.Who.Children));
        }

        [Test]
        public void WhoAsksAndWhomThePlayerKnowsComeFirst()
        {
            Wardrobe.Rename(6, false, "Аглая"); Wardrobe.Wear(1, true, FigureShape.WREATH, 0x2a1d16, 0xf0c9a0, 5, 0xd9694f);
            var all = Of(Roster.Who.All, new Wish { who = Folk.Name(4) }); CollectionAssert.AreEqual(new[] { Folk.Name(4), "Аглая", "Маша", Folk.Name(0) }, all.Take(4).Select(r => r.Name)); Assert.IsTrue(all[0].Asks); Assert.AreEqual(1, all.Count(r => r.Asks));
        }

        [Test]
        public void WhoHasNoWorkIsOfferedSome()
        {
            int hi = town.Hall.I, hj = town.Hall.J; Assert.AreEqual(8, Of(Roster.Who.Free).Count); Assert.IsTrue(Of(Roster.Who.Free).All(r => r.Jobs.Count == 0)); var lumber = Add("lumber", hi, hj + 2); Add("gather", hi, hj - 2); int max = Construction.MaxW(lumber);
            var free = Of(Roster.Who.Free); Assert.AreSame(lumber, free[0].Jobs[0]); Assert.AreEqual("Рубить лес", ResidentCard.Job(free[0].Jobs[0])); Assert.LessOrEqual(free.Max(r => r.Jobs.Count), ResidentCard.JOBS);
            Assert.IsTrue(folk.Employ(folk.People[free[0].K], lumber, max)); Assert.AreEqual(7, Of(Roster.Who.Free).Count); Assert.AreEqual(7, Roster.Count(Roster.Who.Free, folk, kids)); Assert.AreSame(lumber, Of(Roster.Who.All).Find(r => r.K == free[0].K).Work); Assert.IsFalse(Of(Roster.Who.Free).Any(r => r.K == free[0].K));
        }

        [Test]
        public void WhoseDayIsNextComesFirst()
        {
            var days = new Birthdays { Clock = () => new System.DateTime(2026, 5, 14, 12, 0, 0) }; System.Collections.Generic.List<Roster.Row> By() => Roster.Of(Roster.Who.Days, town, kids, f => "гуляет", h => "играет", new Wish { who = Folk.Name(4) }, days); Assert.IsEmpty(By(), "nobody has one yet");
            days.Give(Enumerable.Range(0, 8).Select(k => (k, false)).Concat(Enumerable.Range(0, 3).Select(k => (k, true))), false); var all = By(); Assert.AreEqual(11, all.Count); Assert.AreEqual(3, all.Count(r => r.Kid != null)); Assert.AreEqual(0, all[0].Until); Assert.AreEqual("Сегодня, 14 мая", all[0].Now);
            for (int k = 1; k < all.Count; k++) Assert.Greater(all[k].Until, all[k - 1].Until); Assert.IsFalse(all.Any(r => r.Asks || r.Jobs != null)); Assert.IsTrue(Of(Roster.Who.All).All(r => r.Until == -1)); Assert.AreEqual(1, Of(Roster.Who.All, new Wish { who = Folk.Name(4) }).Count(r => r.Asks));
        }
    }
}
