// The rows of the «Запасы» sheet (step U707): what is there, who brings it, and the one thing that helps.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class SuppliesTests
    {
        Construction town; Folk folk; long now;

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works) { NowSeconds = () => now }; now = 1000000;
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); folk = town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; folk.Spawn(5); var s = town.Stock; s.Wood = 10; s.Stone = s.Planks = s.Furn = s.Cloth = 0; s.Food = 6;
        }

        Supply Row(string res) => Supplies.Of(town).Find(s => s.Res == res);
        Building Add(string kind) { var b = new Building { T = kind, I = 10, J = 10, Done = true, Prog = 1 }; town.List.Add(b); return b; }

        [Test]
        public void FirstAWorkplaceThenAWorker()
        {
            var wood = Row("wood"); Assert.AreEqual(Supply.Do.Build, wood.Act); Assert.AreEqual("lumber", wood.Kind); Assert.AreEqual(10, wood.Have); Assert.AreEqual(town.StoreCap(), wood.Cap); Assert.AreEqual(Supply.Do.None, Row("planks").Act, "the sawmill is locked"); Assert.AreNotEqual("", Row("planks").Line);
            var b = Add("lumber"); b.Done = false; b.Prog = .3; wood = Row("wood"); Assert.AreEqual(Supply.Do.Show, wood.Act); Assert.AreSame(b, wood.At); Assert.AreEqual("ждёт строителей", wood.Line); b.Done = true;
            wood = Row("wood"); Assert.AreEqual(Supply.Do.Worker, wood.Act); Assert.IsTrue(wood.Can); Assert.AreEqual("никто не работает", wood.Line);
            Assert.IsTrue(folk.AddWorker(b, Construction.MaxW(b))); Assert.AreEqual("работают 1 из 2", Row("wood").Line); Assert.IsTrue(folk.AddWorker(b, Construction.MaxW(b))); Assert.AreEqual(Supply.Do.None, Row("wood").Act, "every place is taken");
            var hut = Add("gather"); foreach (var f in folk.People) if (f.Role == null) f.Role = b; var food = Row("food"); Assert.AreEqual(Supply.Do.Worker, food.Act); Assert.AreSame(hut, food.At); Assert.IsFalse(food.Can); StringAssert.EndsWith("свободных нет", food.Line);
        }

        [Test]
        public void AFullStoreAsksForRoomFirst()
        {
            Assert.AreEqual("store", Supplies.Of(town).Last().Res); Add("lumber"); Add("house"); town.Stock.Wood = town.StoreCap(); var L = Supplies.Of(town); Assert.AreEqual("store", L[0].Res); Assert.AreEqual(Supply.Do.Build, L[0].Act); Assert.AreEqual("запас полон", Row("wood").Line); Assert.AreEqual(Supply.Do.None, Row("wood").Act); Assert.AreEqual(1, Row("wood").Part);
            var store = Add("store"); town.Stock.Wood = town.StoreCap(); L = Supplies.Of(town); Assert.AreSame(store, L[0].At); Assert.AreEqual(Supply.Do.Show, L[0].Act, "it can be made larger"); Assert.IsNotNull(Construction.UpCost(store));
            Add("sawmill"); town.Stock.Planks = Supplies.PLANKS_REST - 1; Assert.AreEqual(Supply.Do.Worker, Row("planks").Act); town.Stock.Planks++; Assert.AreEqual(Supply.Do.None, Row("planks").Act); Assert.AreEqual("досок достаточно", Row("planks").Line); Assert.IsTrue(Folk.PROC["sawmill"].Full(folk), "the sawmill's own rule");
        }
    }
}
