// The dogs, cats, cows and sheep have names, and the player may give them others (step U866).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class PetNamesTests
    {
        static readonly int[] MANY = { Dogs.N, Cats.N, Cows.N, Flock.N };
        [SetUp] public void Begin() => PetNames.Clear();
        [TearDown] public void End() => PetNames.Clear();

        [Test]
        public void EachHasANameOfItsOwn()
        {
            var all = new HashSet<string>(); for (int kind = 0; kind < 4; kind++) for (int k = 0; k < MANY[kind]; k++) { string n = PetNames.Name(kind, k); Assert.IsTrue(all.Add(n), n); Assert.LessOrEqual(n.Length, Wardrobe.NAME_MAX); Assert.IsFalse(PetNames.Taken(kind, k, n), "its own is free for it"); }
            Assert.AreEqual("Пёс Дружок", Doings.NameOf(new Dog { K = 0 })); Assert.IsNull(PetNames.Save(), "nothing is saved of the names they were born with");
        }

        [Test]
        public void AGivenNameStaysAndIsSaved()
        {
            PetNames.Rename(PetNames.CAT, 2, "  Мистер   Кот "); Assert.AreEqual("Мистер Кот", PetNames.Name(PetNames.CAT, 2)); Assert.IsTrue(PetNames.Given(PetNames.CAT, 2)); Assert.IsTrue(PetNames.Taken(PetNames.COW, 0, "мистер кот")); PetNames.Rename(PetNames.DOG, 1, "Рекс"); Assert.AreEqual("Пёс Рекс", Doings.NameOf(new Dog { K = 1 }));
            var back = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(new SaveData { pn = PetNames.Save() })); PetNames.Clear(); Assert.AreEqual("Уголёк", PetNames.Name(PetNames.CAT, 2)); PetNames.Load(back.pn); Assert.AreEqual("Мистер Кот", PetNames.Name(PetNames.CAT, 2)); Assert.AreEqual("Рекс", PetNames.Name(PetNames.DOG, 1));
            PetNames.Rename(PetNames.CAT, 2, ""); Assert.AreEqual("Уголёк", PetNames.Name(PetNames.CAT, 2)); PetNames.Rename(PetNames.DOG, 1, "Шарик"); Assert.IsNull(PetNames.Save()); PetNames.Load(null); PetNames.Load(new[] { new PetName { kind = 9, k = 1, nm = "?" }, new PetName { kind = 1, k = 77, nm = "?" }, null }); Assert.IsNull(PetNames.Save(), "what no pet answers to is left out");
        }

        [Test]
        public void TheFingerMeetsTheNearestOne()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); var town = new Construction(land, lands, works);
            var cats = new Cats(land, lands, town); var home = new Building { T = "house", I = 10, J = 10 }; for (int k = 0; k < 3; k++) { var c = cats.List[k]; c.B = home; c.Ok = true; c.X = 10 + k; c.Z = 12; }
            double X(double x, double z) => x + TerraMath.Wdx(x, z); double Z(double x, double z) => z + TerraMath.Wdz(x, z);
            Assert.AreEqual(1, PetNames.At("cat", X(11, 12) + .2, Z(11, 12), null, cats, null, null, out int kind)); Assert.AreEqual(PetNames.CAT, kind); Assert.AreEqual(-1, PetNames.At("cat", X(11, 14), Z(11, 14), null, cats, null, null, out kind)); Assert.AreEqual(-1, PetNames.At("fox", X(11, 12), Z(11, 12), null, cats, null, null, out kind)); Assert.AreEqual(-1, kind);
            cats.List[1].Ok = false; Assert.AreEqual(-1, PetNames.At("cat", X(11, 12), Z(11, 12), null, cats, null, null, out kind), "it is at home");
            foreach (var says in new[] { PetNames.Now(cats.List[0]), PetNames.Now(new Cow()), PetNames.Now(new Cow { Milk = 2 }), PetNames.Now(new Sheep { Shorn = 1 }) }) StringAssert.EndsWith(".", says);
        }

        // step U930
        [Test]
        public void TheFarmsOthersHaveNamesToo()
        {
            var all = new HashSet<string>(); for (int kind = 0; kind < 4; kind++) for (int k = 0; k < MANY[kind]; k++) all.Add(PetNames.Name(kind, k)); foreach (var (kind, many) in new[] { (PetNames.PIG, FarmPigs.N + 1), (PetNames.ROOSTER, Roosters.N), (PetNames.HORSE, 1) }) for (int k = 0; k < many; k++) { string n = PetNames.Name(kind, k); Assert.IsTrue(all.Add(n), n); Assert.LessOrEqual(n.Length, Wardrobe.NAME_MAX); }
            for (int c = 100; c < 130; c++) { string n = PetNames.Name(PetNames.GOAT, c); Assert.IsTrue(all.Add(n), n); Assert.LessOrEqual(n.Length, Wardrobe.NAME_MAX); Assert.IsFalse(PetNames.Given(PetNames.GOAT, c)); }
        }

        [Test]
        public void AGoatKeepsItsNameWhileItIsThere()
        {
            Assert.AreEqual("Белка", PetNames.Name(PetNames.GOAT, 700)); Assert.AreEqual("Роза", PetNames.Name(PetNames.GOAT, 300)); Assert.AreEqual("Фиалка", PetNames.Name(PetNames.GOAT, 12000)); PetNames.Rename(PetNames.GOAT, 300, "Баронесса"); Assert.IsTrue(PetNames.Taken(PetNames.GOAT, 700, "баронесса")); Assert.IsTrue(PetNames.Taken(PetNames.CAT, 0, "Белка")); Assert.IsFalse(PetNames.Taken(PetNames.GOAT, 300, "Баронесса"));
            PetNames.Keep(c => c != 700); var back = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(new SaveData { pn = PetNames.Save() })); PetNames.Clear(); PetNames.Load(back.pn);
            Assert.AreEqual("Фиалка", PetNames.Name(PetNames.GOAT, 12000)); Assert.AreEqual("Баронесса", PetNames.Name(PetNames.GOAT, 300)); Assert.IsTrue(PetNames.Given(PetNames.GOAT, 300)); Assert.IsFalse(PetNames.Given(PetNames.GOAT, 12000));
            string fresh = PetNames.Name(PetNames.GOAT, 55); Assert.AreNotEqual("Фиалка", fresh); Assert.AreNotEqual("Баронесса", fresh); PetNames.Rename(PetNames.GOAT, 300, ""); Assert.IsFalse(PetNames.Given(PetNames.GOAT, 300)); PetNames.Keep(c => false); Assert.IsNull(PetNames.Save());
        }

        [Test]
        public void TheSowIsNotHerPiglet()
        {
            var rig = new SceneRig(); var hens = new Hens(rig.land, rig.lands, rig.sites); var pigs = new FarmPigs(rig.land, rig.lands, rig.sites, rig.folk, hens) { On = true }; for (int k = -1; k < 2; k++) pigs.List.Add(new FarmPig { K = k, St = k < 0 ? "root" : "follow", X = 11.5 + k + 1, Z = 12.5 });
            double X(double x, double z) => x + TerraMath.Wdx(x, z); double Z(double x, double z) => z + TerraMath.Wdz(x, z);
            Assert.AreEqual(0, PetNames.At("pigs211", X(11.5, 12.5), Z(11.5, 12.5), null, null, null, null, out int kind, null, pigs)); Assert.AreEqual(PetNames.PIG, kind); Assert.AreEqual(1, PetNames.At("pigs211", X(12.5, 12.5), Z(12.5, 12.5), null, null, null, null, out kind, null, pigs)); StringAssert.StartsWith("Свинья.", PetNames.Now(pigs, 0)); StringAssert.StartsWith("Поросёнок.", PetNames.Now(pigs, 1));
            var pens = new Pens(rig.folk, rig.land, rig.lands); int c = 12 * rig.land.W + 11; pens.Goats[c] = new Pens.Goat(); rig.land.Obj[c] = (byte)Pens.T_GOAT; Assert.AreEqual(c, PetNames.At("goat", X(11.7, 12.4), Z(11.7, 12.4), null, null, null, null, out kind, pens, null, null, rig.land)); rig.land.Obj[c] = 0; Assert.AreEqual(-1, PetNames.At("goat", X(11.7, 12.4), Z(11.7, 12.4), null, null, null, null, out kind, pens, null, null, rig.land));
            foreach (string says in new[] { PetNames.Now(new Pens.Goat()), PetNames.Now(new Pens.Goat { St = 2 }), PetNames.Now(pigs, 0), PetNames.Now(pigs, 1) }) StringAssert.EndsWith(".", says);
        }
    }
}
