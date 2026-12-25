// «Имя и наряд»: names, hair and clothes given to residents and children (step U854).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class WardrobeTests
    {
        [SetUp] [TearDown] public void Empty() => Wardrobe.Clear();

        static void Wear(int k, bool kid, int hair = FigureShape.CAP, int garb = 1) => Wardrobe.Wear(k, kid, hair, Wardrobe.TINTS[2], Wardrobe.SKINS[1], garb, Wardrobe.CLOTHS[3]);

        [Test]
        public void WhoWasGivenNothingIsAsBefore()
        {
            for (int k = 0; k < 40; k++) { Assert.AreEqual(Figure.Born(k, false), Figure.Of(k, false)); Assert.AreEqual(Figure.Born(k, true), Figure.Of(k, true)); Assert.IsFalse(Wardrobe.Given(k, false)); Assert.AreEqual(7, Wardrobe.Cloth(k, false, 7)); }
            Assert.AreEqual("Мила", Folk.Name(0)); Assert.AreEqual("Маша", Doings.KidName(1)); Assert.AreEqual(0, Wardrobe.Save().Length);
        }

        [Test]
        public void ANameIsGivenAndTakenBack()
        {
            int was = Wardrobe.Version; Wardrobe.Rename(3, false, "  Дед \n Савва <b> "); Assert.AreEqual("Дед Савва b", Folk.Name(3)); Assert.Greater(Wardrobe.Version, was); Assert.AreEqual("Соня", Doings.KidName(3), "the child of the same number keeps its own");
            Wardrobe.Rename(3, true, "Кнопка"); Assert.AreEqual("Кнопка", Doings.NameOf(new Kids.Kid { K = 3 })); Assert.AreEqual("Дед Савва b", Folk.Name(3));
            Wardrobe.Rename(3, false, "Савва"); Assert.IsFalse(Wardrobe.Given(3, false), "their own name is no gift"); Wardrobe.Rename(3, false, "Пётр"); Wardrobe.Rename(3, false, " "); Assert.AreEqual("Савва", Folk.Name(3));
            Assert.LessOrEqual(Wardrobe.Clean("Александра Константиновна").Length, Wardrobe.NAME_MAX); Assert.AreEqual("", Wardrobe.Clean(null));
        }

        [Test]
        public void TwoResidentsAreNotCalledTheSame()
        {
            Assert.IsTrue(Wardrobe.Taken(0, false, "тихон", 5)); Assert.IsFalse(Wardrobe.Taken(1, false, "Тихон", 5), "their own"); Assert.IsFalse(Wardrobe.Taken(0, false, "Матвей", 5), "not here yet"); Assert.IsFalse(Wardrobe.Taken(0, false, "Маша", 5), "a child may be called so");
            Wardrobe.Rename(1, false, "Пётр"); Assert.IsFalse(Wardrobe.Taken(0, false, "Тихон", 5)); Assert.IsTrue(Wardrobe.Taken(0, false, "Пётр", 5)); Assert.IsTrue(Wardrobe.Taken(0, true, "Маша", 5)); Assert.IsFalse(Wardrobe.Taken(1, true, "Маша", 5));
        }

        [Test]
        public void TheWishGoesOnUnderTheNewName()
        {
            var w = new Wish { who = "Мила", t = "Мила просит скамью возле своего дома" }; Wardrobe.Rename(0, false, "Люда", w); Assert.AreEqual("Люда", w.who); Assert.AreEqual("Люда просит скамью возле своего дома", w.t);
            Wardrobe.Rename(1, false, "Пётр", w); Assert.AreEqual("Люда", w.who); Wardrobe.Undo(0, false, w); Assert.AreEqual("Мила просит скамью возле своего дома", w.t); Wardrobe.Rename(0, true, "Мила", w); Assert.AreEqual("Мила", w.who);
        }

        [Test]
        public void TheClothesAreWornAndTakenOff()
        {
            Wear(4, false, FigureShape.HAT, 2); var o = Figure.Of(4, false); Assert.AreEqual(FigureShape.HAT, o.Hair); Assert.AreEqual(2, o.Garb); Assert.IsFalse(o.Dress); Assert.AreEqual(Wardrobe.SKINS[1], o.Skin); Assert.AreEqual(Wardrobe.TINTS[2], o.HairCol); Assert.AreEqual(Wardrobe.CLOTHS[3], Wardrobe.Cloth(4, false, 1)); Assert.AreEqual(Figure.Born(4, true), Figure.Of(4, true));
            Wear(4, false, FigureShape.WREATH, 6); Assert.IsTrue(Figure.Of(4, false).Dress); Assert.AreNotEqual(o.Legs, Figure.Of(4, false).Legs, "stockings with a dress");
            Wardrobe.Rename(4, false, "Люба"); Wardrobe.Undo(4, false); Assert.AreEqual(Figure.Born(4, false), Figure.Of(4, false)); Assert.AreEqual("Лада", Folk.Name(4)); Assert.AreEqual(0, Wardrobe.Count);
            Wear(2, true, FigureShape.BEARD); Assert.AreEqual(0, Figure.Of(2, true).Hair, "a child has no beard");
        }

        [Test]
        public void ByChanceTheyStayWhoTheyAre()
        {
            var luck = new Random(5); var hats = new HashSet<int>();
            for (int n = 0; n < 300; n++)
                foreach (bool kid in new[] { false, true })
                {
                    int k = n % 8; var was = Figure.Of(k, kid); Wardrobe.Chance(k, kid, was, luck); var o = Figure.Of(k, kid); hats.Add(o.Hair); Assert.AreEqual(was.Dress, o.Dress); Assert.AreEqual(was.Skin, o.Skin); CollectionAssert.Contains(Wardrobe.HairsOf(kid), o.Hair); CollectionAssert.Contains(Wardrobe.TintsOf(o.Hair), o.HairCol);
                    if (o.Dress) Assert.That(o.Hair, Is.Not.EqualTo(FigureShape.BEARD).And.Not.EqualTo(FigureShape.BALD)); else Assert.That(o.Hair, Is.Not.EqualTo(FigureShape.PLAITS).And.Not.EqualTo(FigureShape.KERCHIEF));
                }
            Assert.AreEqual(FigureShape.HAIRS, hats.Count, "everything comes up");
        }

        [Test]
        public void TheRowsGoRoundAndTheColoursFit()
        {
            Assert.AreEqual(FigureShape.HAIRS, Wardrobe.HAIR_NAMES.Length); Assert.AreEqual(FigureShape.BODIES, Wardrobe.GARB_NAMES.Length); CollectionAssert.AreEquivalent(Enumerable.Range(0, FigureShape.HAIRS), Wardrobe.HairsOf(false));
            foreach (bool kid in new[] { false, true }) { var all = Wardrobe.HairsOf(kid); int at = all[0]; var seen = new HashSet<int>(); foreach (int _ in all) { seen.Add(at); at = Wardrobe.Turn(all, at, 1); } Assert.AreEqual(all[0], at); Assert.AreEqual(all.Length, seen.Count); Assert.AreEqual(all[all.Length - 1], Wardrobe.Turn(all, all[0], -1)); }
            foreach (int c in Folk.Cols) CollectionAssert.Contains(Wardrobe.CLOTHS, c, "what they came in can be chosen again"); for (int k = 0; k < 60; k++) { var o = Figure.Born(k, false); CollectionAssert.Contains(Wardrobe.TintsOf(o.Hair), o.HairCol); CollectionAssert.Contains(Wardrobe.SKINS, o.Skin); }
            Assert.AreEqual(Wardrobe.TINTS[4], Wardrobe.Tint(0, Wardrobe.TINTS[4])); CollectionAssert.Contains(Wardrobe.KERCHIEFS, Wardrobe.Tint(FigureShape.KERCHIEF, Wardrobe.TINTS[4])); CollectionAssert.Contains(Wardrobe.TINTS, Wardrobe.Tint(0, Wardrobe.KERCHIEFS[4]));
        }

        [Test]
        public void ItIsSavedWithTheGame()
        {
            Wardrobe.Rename(7, false, "Яша"); Wear(2, false); Wear(5, true, FigureShape.WREATH, 5); Wardrobe.Rename(5, true, "Мотя"); var saved = Wardrobe.Save(); Assert.AreEqual(3, saved.Length); var look = Figure.Of(2, false); var child = Figure.Of(5, true);
            Wardrobe.Clear(); Assert.AreEqual("Яков", Folk.Name(7)); Wardrobe.Load(saved); Assert.AreEqual("Яша", Folk.Name(7)); Assert.AreEqual(Figure.Born(7, false), Figure.Of(7, false)); Assert.AreEqual(look, Figure.Of(2, false)); Assert.AreEqual("Ива", Folk.Name(2)); Assert.AreEqual(child, Figure.Of(5, true)); Assert.AreEqual("Мотя", Doings.KidName(5));
            Wardrobe.Load(new[] { null, new Suit { k = -1, nm = "Кто" }, new Suit { k = 80, kid = true, nm = "Кто" }, new Suit { k = 1, nm = "", hair = 99 }, new Suit { k = 0, nm = "", hair = 3, garb = 44 }, new Suit { k = 6, nm = "Ве<ра" } }); Assert.AreEqual(1, Wardrobe.Count); Assert.AreEqual("Вера", Folk.Name(6)); Wardrobe.Load(null); Assert.AreEqual(0, Wardrobe.Count);
        }

        [Test]
        public void ASceneWithAHatOfItsOwnTakesTheirsOff()
        {
            foreach (string s in Figure.HATS) Assert.IsNotNull(typeof(Figure).Assembly.GetType("TerraMir.Core." + s), s);
            for (int k = 0; k < FigureShape.HAIRS; k++) { int bare = FigureShape.Bare(k); Assert.Less(bare, FigureShape.HAT); if (k < FigureShape.HAT) Assert.AreEqual(k, bare); }
        }
    }
}
