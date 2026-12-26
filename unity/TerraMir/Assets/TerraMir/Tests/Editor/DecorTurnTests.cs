// The player turns a decoration (step U862): a quarter at a time, and it stays so when it is moved, saved and put down once more.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class DecorTurnTests
    {
        LandShape land; Lands lands; Earthworks works; Construction town; Folk folk; Decor decor; List<int> free;

        [SetUp]
        public void World()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin); town.IndexBuildings(); folk = town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; folk.Spawn(5);
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, town); decor.Unseat = folk.Unseat; folk.ShoreRot = decor.WaterRot; var s = town.Stock; s.Wood = s.Planks = s.Stone = 500;
            free = Enumerable.Range(0, land.N).Where(c => decor.Spot(c, 10) == "").ToList(); Assert.Greater(free.Count, 40);
        }
        static double Off(double a, double b) { double d = (a - b) % (Math.PI * 2); if (d < 0) d += Math.PI * 2; return Math.Min(d, Math.PI * 2 - d); }

        [Test]
        public void EveryKindGoesRoundInFour()
        {
            int turning = 0, n = 0;
            foreach (var d in decor.Set.kinds)
            {
                if (d.t == SkiRack.T_SKIS) for (int o = 0; o < lands.Open.Length; o++) lands.Open[o] = true;   // step U910: it stands on the snow of the mountain only
                int c = free[n++ % free.Count]; if (decor.Spot(c, d.t) != "") c = Enumerable.Range(0, land.N).FirstOrDefault(q => decor.Spot(q, d.t) == ""); decor.RareN[d.k] = 1; Assert.IsTrue(decor.Place(c, d.k), d.k); Assert.AreEqual(0, land.Turned[c]); double first = decor.Rot(c); int version = land.ObjVersion;
                if (!Decor.CanTurn(d.t)) { Assert.IsFalse(decor.Turn(c), d.k); Assert.AreEqual(version, land.ObjVersion); }
                else
                {
                    turning++; for (int q = 1; q <= 4; q++) { double was = decor.Rot(c); Assert.IsTrue(decor.Turn(c), d.k); Assert.AreEqual(Math.PI / 2, Off(decor.Rot(c), was), 1e-9, d.k); Assert.AreEqual(0, Off(decor.Rot(c), folk.DecRot(c)), 1e-9, d.k + ": where the residents take it to be"); Assert.Greater(land.ObjVersion, version); }
                    Assert.AreEqual(0, Off(decor.Rot(c), first), 1e-9, d.k + ": once round");
                }
                Assert.IsTrue(decor.Remove(c)); Assert.AreEqual(0, land.Turned[c]);
            }
            Assert.Greater(turning, 40); Assert.IsFalse(decor.Turn(free[0]), "there is nothing"); Assert.IsFalse(decor.Turn(-1));
        }

        [Test]
        public void ItStaysSoWhenItIsMovedAndSaved()
        {
            int a = free[0], b = free.First(c => (int)Decor.QuarterTurns(c % land.W, c / land.W) % 4 != (int)Decor.QuarterTurns(a % land.W, a / land.W) % 4), plain = free[5]; if (plain == b) plain = free[6];
            Assert.IsTrue(decor.Place(a, "bench")); Assert.IsTrue(decor.Place(plain, "bench")); decor.Turn(a); double way = decor.Rot(a); Assert.IsTrue(decor.Lift(a)); decor.Hover(b); Assert.AreEqual(0, Off(decor.HoverRot(b), way), 1e-9, "over the ground as well"); Assert.IsTrue(decor.Drop(true)); Assert.AreEqual(0, Off(decor.Rot(b), way), 1e-9); Assert.AreEqual(0, land.Turned[a]);
            var s = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(SaveGame.Capture(land, lands, works, town, folk))); CollectionAssert.AreEqual(new[] { b * 8 + land.Turned[b] }, s.tu); Array.Clear(land.Turned, 0, land.N); land.Turned[plain] = 3;
            Assert.IsTrue(SaveGame.Apply(s, land, lands, works, town, folk)); Assert.AreEqual(0, Off(decor.Rot(b), way), 1e-9); Assert.AreEqual(0, land.Turned[plain]);
            s.tu = new[] { -5, land.N * 8 + 1, b * 8 + 7 }; Assert.IsTrue(SaveGame.Apply(s, land, lands, works, town, folk), "a save gone bad"); Assert.AreEqual(0, land.Turned[b]); s.tu = null; Assert.IsTrue(SaveGame.Apply(s, land, lands, works, town, folk), "an older one");
        }

        // «Поставить ещё»: the next stands as this one, another kind does not
        [Test]
        public void OneMoreStandsTheSameWay()
        {
            decor.Way = 3; decor.WayOf = "bench"; Assert.IsTrue(decor.Place(free[0], "bench")); Assert.IsTrue(decor.Place(free[1], "swing")); Assert.AreEqual(3, land.Turned[free[0]]); Assert.AreEqual(0, land.Turned[free[1]]); decor.WayOf = ""; Assert.IsTrue(decor.Place(free[2], "bench")); Assert.AreEqual(0, land.Turned[free[2]]);
        }

        [Test]
        public void TheCardHasAButtonForIt()
        {
            decor.Place(free[0], "bench"); var card = PlaceCard.Of(free[0], land, folk, decor, town); Assert.AreEqual(1, card.Acts.Count(a => a.What == PlaceCard.Do.Turn)); var shore = decor.Set.kinds.First(d => Decor.Shore(d.t)); land.Obj[free[1]] = (byte)shore.t; Assert.IsFalse(PlaceCard.Of(free[1], land, folk, decor, town).Acts.Any(a => a.What == PlaceCard.Do.Turn), "it looks at the water");
        }

        // a resident on the bench gets up, and the next one sits down as it stands now
        [Test]
        public void WhoeverRestsThereGetsUp()
        {
            int c = free[0]; decor.Place(c, "bench"); var f = folk.People[0]; f.Rest = true; f.RestC = c; f.Wait = 9; decor.Turn(c); Assert.AreEqual(0, f.Wait); folk.BanLocal(c, 0, .2, out double x, out double z); decor.Turn(c); folk.BanLocal(c, 0, .2, out double x2, out double z2); Assert.Greater(Math.Abs(x - x2) + Math.Abs(z - z2), .1);
        }
    }
}
