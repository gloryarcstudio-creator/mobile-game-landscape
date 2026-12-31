// The card of a touched resident (step U716): the words, which workplaces are offered and in what order, and that this very resident goes there and is let go.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class ResidentCardTests
    {
        ResidentCard Of(int k, string now = "гуляет", Building home = null, bool with = false, Wish wish = null) => ResidentCard.Of(k, folk.People[k], town, now, home, with, wish);
        static string[] Words(ResidentCard c) => c.Acts.Select(a => a.Text).ToArray();

        Construction town; Folk folk;
        Building Add(string t, int i, int j) { var b = new Building { T = t, I = i, J = j, Done = true, Prog = 1 }; town.List.Add(b); return b; }

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works) { NowSeconds = () => 1000000 };
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); folk = town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; folk.Spawn(8); var s = town.Stock; s.Wood = 5; s.Stone = 20; s.Food = 10; s.Planks = 20;
        }

        [Test]
        public void TheWords()
        {
            var home = Add("house", 20, 20); var c = Of(0, "несёт дерево на склад");
            Assert.AreEqual(Folk.Name(0), c.Name); Assert.AreEqual("Несёт дерево на склад", c.Line); Assert.AreEqual("Без постоянной работы, помогает на стройках. Живёт у ратуши.", c.Note); CollectionAssert.AreEqual(new[] { "Следить", "Пройтись", "Подробнее" }, Words(c)); Assert.IsTrue(c.Acts[0].First);
            var q = Add("quarry", 24, 20); folk.People[0].Role = q; c = Of(0, "ждёт работы", home, true);
            StringAssert.StartsWith("Работает: " + char.ToLowerInvariant(Construction.DisplayName(q)[0]), c.Note); StringAssert.Contains("Живёт: ", c.Note); CollectionAssert.AreEqual(new[] { "Не следить", "Где работает", "Где живёт", "Освободить", "Подробнее" }, Words(c)); Assert.IsFalse(c.Acts[0].First); Assert.AreSame(q, c.Acts[1].At); Assert.AreSame(home, c.Acts[2].At);
            var w = new Wish { who = Folk.Name(0), t = "просит скамью" }; c = Of(0, "гуляет", home, false, w); Assert.AreEqual("просит скамью", c.Note, "the wish instead"); CollectionAssert.AreEqual(new[] { "Показать просьбу", "Следить", "Пройтись", "Где работает", "Где живёт" }, Words(c)); Assert.IsTrue(c.Acts[0].First); Assert.IsFalse(c.Acts[1].First);
            w.who = Folk.Name(1); Assert.IsFalse(Words(Of(0, "гуляет", home, false, w)).Contains("Показать просьбу"), "somebody else's wish");
        }

        [Test]
        public void TheCardOfAChild()
        {
            var house = Add("house", 20, 20); var h = new Kids.Kid { B = house, K = 1, Ok = true }; var c = ResidentCard.Of(h, "играет у дома", false);
            Assert.AreEqual("Маша", c.Name); Assert.AreEqual("Играет у дома", c.Line); StringAssert.StartsWith("Живёт: ", c.Note); CollectionAssert.AreEqual(new[] { "Следить", "Пройтись", "Где живёт", "Подробнее" }, Words(c)); Assert.AreSame(house, c.Acts[2].At);
            Assert.AreEqual("Не следить", ResidentCard.Of(h, "спит", true).Acts[0].Text);
            h.St = "in"; h.Grow = 1; Assert.AreEqual("Возвращается к дому", ResidentCard.Of(h, "возвращается к дому", false).Line); h.Grow = 0; c = ResidentCard.Of(h, "возвращается к дому", false); Assert.AreEqual("Дома", c.Line); CollectionAssert.AreEqual(new[] { "Где живёт", "Подробнее" }, Words(c));
            for (int k = 0; k < Doings.KID_NM.Length; k++) Assert.AreEqual(k % 2 == 1, Figure.Of(k, true).Dress, Doings.KID_NM[k] + ": the look fits the name");
        }

        [Test]
        public void TheWorkplacesOffered()
        {
            int hi = town.Hall.I, hj = town.Hall.J; var f = folk.People[0]; f.X = hi; f.Z = hj; Assert.IsEmpty(ResidentCard.Wanted(town, f));
            var stone = Add("quarry", hi + 2, hj); var far = Add("lumber", hi - 6, hj); var near = Add("lumber", hi, hj + 2); var food = Add("gather", hi, hj - 2); Add("sawmill", hi + 2, hj + 2);
            CollectionAssert.AreEqual(new[] { near, food }, ResidentCard.Wanted(town, f), "wood is lacking most, then food; the nearer of the two; the sawmill rests at twenty planks");
            CollectionAssert.AreEqual(new[] { "Следить", "Пройтись", "Рубить лес", "Собирать еду", "Подробнее" }, Words(Of(0)));
            var other = folk.People[1]; int max = Construction.MaxW(near); for (int n = 1; n <= max; n++) folk.People[n].Role = near; Assert.AreSame(far, ResidentCard.Wanted(town, f)[0], "a full workplace is not offered");
            Assert.IsFalse(folk.Employ(f, near, max)); Assert.IsTrue(folk.Employ(f, far, max)); Assert.AreSame(far, f.Role); Assert.IsFalse(folk.Employ(f, stone, 2), "one job at a time");
            Assert.IsTrue(folk.Dismiss(f)); Assert.IsNull(f.Role); Assert.IsFalse(folk.Dismiss(f)); Assert.AreSame(near, other.Role);
            town.Stock.Wood = town.StoreCap(); Assert.IsFalse(ResidentCard.Wanted(town, f).Any(b => b.T == "lumber"), "the store is full of it");
        }
    }
}
