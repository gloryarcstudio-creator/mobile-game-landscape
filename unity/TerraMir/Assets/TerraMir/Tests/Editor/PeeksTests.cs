// Step U1199 (Core/Peeks): which rooms the player has not looked into yet, and that the news lead to them.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class PeeksTests
    {
        static Building House(string kind, int i) => new Building { T = kind, I = i, J = 5, Done = true };

        [Test]
        public void EachKindOnce()
        {
            var list = new List<Building> { House("house", 1), House("house", 2), House("house", 3), House("inn", 4), House("hall", 5), House("market", 6) }; var p = new Peeks { Inside = b => Peeks.Kind(b, b.I == 3) };
            Assert.AreEqual("hut", p.Inside(list[2])); Assert.IsNull(p.Inside(list[5])); Assert.IsNull(Peeks.Kind(null, true)); var seen = new List<string>();
            while (p.Next(list, out string kind) is Building b) { Assert.AreEqual(kind, p.Inside(b)); Assert.Greater(p.Draw(b), 0); Assert.IsTrue(p.Note(kind)); Assert.IsFalse(p.Note(kind)); Assert.AreEqual(0, p.Draw(b)); seen.Add(kind); Assert.LessOrEqual(seen.Count, 4); }
            CollectionAssert.AreEqual(new[] { "hall", "house", "inn", "hut" }, seen); Assert.AreEqual(4, p.Count); Assert.AreEqual("hall,house,inn,hut", p.Saved); Assert.IsFalse(p.Note(null)); Assert.IsFalse(p.Note("market"));
            var again = new Peeks(p.Saved + ",market,") { Inside = p.Inside }; Assert.AreEqual(4, again.Count); Assert.IsNull(again.Next(list, out _)); Assert.AreEqual(0, new Peeks(null).Count);
        }

        [Test]
        public void RatherWhereSomebodyIsAtHome()
        {
            var list = new List<Building> { House("house", 1), House("house", 2) }; var p = new Peeks { Inside = b => Peeks.Kind(b, false) }; Assert.AreSame(list[0], p.Find(list, "house")); p.Home = b => b.I == 2; Assert.AreSame(list[1], p.Find(list, "house")); Assert.IsNull(p.Find(list, "school"));
        }

        // the rehearsal in the real Unity pressed the button when only the hall stood
        [Test]
        public void AnotherHouseAndNotTheSameAgain()
        {
            var list = new List<Building> { House("hall", 0) }; var p = new Peeks("hall,house") { Inside = b => b.T == "market" ? null : Peeks.Kind(b, false), Home = b => true }; double Far(Building b) => b.I; Assert.IsNull(p.Other(list[0], list, Far)); Assert.IsNull(p.Other(list[0], list, Far));
            list.Add(House("market", 1)); Assert.IsNull(p.Other(list[0], list, Far)); list.Add(House("house", 2)); Assert.AreSame(list[2], p.Other(list[0], list, Far)); Assert.AreSame(list[0], p.Other(list[2], list, Far)); Assert.AreSame(list[2], p.Other(list[0], list, Far));
            for (int k = 3; k < 20; k++) list.Add(House("house", k)); var been = new List<Building>(); var at = list[0]; for (int k = 0; k < 40; k++) { var to = p.Other(at, list, Far); Assert.IsNotNull(to); Assert.IsFalse(been.Skip(System.Math.Max(0, been.Count - 7)).Contains(to), "not one of the last seven, nor where they are"); been.Add(at); at = to; }
            list.Add(House("school", 25)); p.Note("school"); Assert.AreEqual("house", p.Other(list[0], list, Far).T); list.Add(House("inn", 24)); Assert.AreEqual("inn", p.Other(list[0], list, Far).T, "one that was never seen comes first");
        }

        [Test]
        public void TheLinesAreShortAndTheNewsLeadThere()
        {
            foreach (string k in Peeks.KINDS) { Assert.LessOrEqual(Peeks.Line(k).Length, 36, k); Assert.GreaterOrEqual(Updates.Rows.Count(r => r.Where == k), 1, "the news tell of " + k); }
            foreach (var r in Updates.Rows) Assert.AreEqual(r.To == Updates.Go.Peek, r.Where != null, r.Name);
        }
    }
}
