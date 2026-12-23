// The card of a touched tree, boulder, bush or decoration (step U722).
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class PlaceCardTests
    {
        static Decor Decorations(SceneRig r) => new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), r.land, r.lands, r.sites);
        static string Acts(PlaceCard c) => string.Join(",", c.Acts.Select(a => a.Text));
        static int Free(SceneRig r, int i0, int j0) { for (int j = j0; j < r.land.H; j++) for (int i = i0; i < r.land.W; i++) { int c = r.land.Idx(i, j); if (r.land.Obj[c] == 0 && r.land.Bld[c] == 0 && r.land.Heights[c] > 0) return c; } return -1; }

        [Test]
        public void WhatGrowsThere()
        {
            var r = new SceneRig(); var d = Decorations(r); int c = Free(r, 14, 13); PlaceCard Card() => PlaceCard.Of(c, r.land, r.folk, d, r.sites);
            Assert.IsNull(Card()); r.land.Obj[c] = Flora.T_TREE; r.sites.Stock.Wood = 5; var p = Card(); Assert.AreEqual("Дерево", p.Name); Assert.AreEqual("Срубить", Acts(p)); StringAssert.Contains("+2", p.Line); StringAssert.StartsWith("На складе: дерево 5 из ", p.Note);
            r.sites.Stock.Wood = 999; StringAssert.StartsWith("Склад полон: ", Card().Note);
            r.folk.ToggleMark(c); p = Card(); Assert.AreEqual("Снять отметку", Acts(p)); StringAssert.Contains("скоро придёт", p.Line); r.folk.Reserved.Add(c); StringAssert.Contains("уже занялся", Card().Line); r.folk.Reserved.Clear();
            foreach (var f in r.folk.People) f.Role = r.sites.Hall; StringAssert.Contains("свободных жителей нет", Card().Line); r.folk.ToggleMark(c); Assert.AreEqual("Срубить", Acts(Card()));
            r.land.Obj[c] = Flora.T_BOULDER; Assert.AreEqual("Валун: Расколоть", Card().Name + ": " + Acts(Card())); r.land.Obj[c] = Flora.T_BUSH; Assert.AreEqual("Ягодный куст: Убрать куст", Card().Name + ": " + Acts(Card()));
            r.land.Obj[c] = Flora.T_BUSH_EMPTY; Assert.AreEqual("Куст без ягод", Card().Name); foreach (byte k in new byte[] { Flora.T_ORCHARD, Flora.T_FRUIT, Flora.T_ARCH }) { r.land.Obj[c] = k; Assert.IsEmpty(Card().Acts, "the old garden stays"); }
        }

        [Test]
        public void ADecoration()
        {
            var r = new SceneRig(new[] { 13, 15 }); var d = Decorations(r); int far = Free(r, 14, 24), near = -1; for (int k = 0; k < r.land.N && near < 0; k++) if (r.land.Obj[k] == 0 && r.land.Bld[k] == 0 && Decor.ByHouse(k, r.land, r.sites.List)) near = k;
            var arch = d.Kinds["arch"]; r.sites.Stock.Wood = r.sites.Stock.Planks = 9; r.land.Obj[near] = r.land.Obj[far] = (byte)arch.t; var p = PlaceCard.Of(near, r.land, r.folk, d, r.sites);
            Assert.AreEqual("Цветочная арка", p.Name); Assert.AreEqual("arch", p.Pic); Assert.AreEqual("Переставить,Поставить ещё,Убрать", Acts(p)); Assert.AreEqual("Уют +1: рядом стоит дом. Если убрать, вернётся: дерево 1, доски 2.", p.Note);
            Assert.IsFalse(Decor.ByHouse(far, r.land, r.sites.List)); StringAssert.StartsWith("Уюта не добавляет", PlaceCard.Of(far, r.land, r.folk, d, r.sites).Note);
            r.sites.Stock.Planks = 1; Assert.AreEqual("Переставить,Убрать", Acts(PlaceCard.Of(near, r.land, r.folk, d, r.sites)), "not enough for one more");
            int was = r.land.ArtRevision; try { r.land.ArtRevision = 455; Assert.IsTrue(d.Remove(near)); Assert.AreEqual(3, r.sites.Stock.Planks, "its planks come back"); r.land.ArtRevision = 0; Assert.IsTrue(d.Remove(far)); Assert.AreEqual(3, r.sites.Stock.Planks, "on the page they do not"); } finally { r.land.ArtRevision = was; }
            foreach (var k in d.Kinds.Values) { r.land.Obj[near] = (byte)k.t; p = PlaceCard.Of(near, r.land, r.folk, d, r.sites); Assert.IsNotEmpty(p.Name, k.k); Assert.IsNotEmpty(p.Line, k.k); Assert.IsFalse(p.Note.Contains(": ."), k.k + ": " + p.Note); }
        }
    }
}
