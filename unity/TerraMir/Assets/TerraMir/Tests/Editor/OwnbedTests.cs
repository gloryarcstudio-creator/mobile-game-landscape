// Step U1238: the player's own flower bed: what is chosen grows by the clock, watering and rain help once in each age, a nosegay can be cut once it blooms and the bed blooms again; it is kept in the save, goes along when the bed is
// moved, and the eight kinds of flowers are sound models that stay in their plots.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class OwnbedTests
    {
        static readonly int[] PLAN = { 0, 1, 2, 3, Ownbed.BARE, 5, 6, 7, 0 };
        static SceneRig Village(out int c, out int other) { var r = new SceneRig(); var free = Enumerable.Range(0, r.land.N).Where(q => r.land.Region[q] == 0 && r.land.CurY[q] > LandShape.WATER + .2 && r.land.Obj[q] == 0 && r.land.Bld[q] == 0).Take(2).ToArray(); c = free[0]; other = free[1]; r.land.Obj[c] = Flowerbeds.KIND; r.land.ArtRevision = 455; return r; }

        [Test]
        public void ItGrowsByTheClock()
        {
            var r = Village(out int c, out int bare); long t = 1000000; var beds = new Ownbed(r.land, () => t); Assert.IsNull(beds.At(c)); Assert.IsNull(beds.Plant(bare, PLAN), "no flower bed there"); var b = beds.Plant(c, PLAN); Assert.AreSame(b, beds.At(c)); Assert.AreEqual(Ownbed.SPROUTS, beds.Stage(b)); Assert.AreEqual(Pace.Bed, beds.Left(b));
            int was = 0; double grown = 0; var ages = new HashSet<int>(); for (; t <= 1000000 + Pace.Bed; t += 60) { int s = beds.Stage(b); Assert.GreaterOrEqual(s, was); Assert.LessOrEqual(s, was + 1); Assert.GreaterOrEqual(beds.Grown(b), grown); Assert.That(beds.Within(b), Is.InRange(0.0, 1.0)); was = s; grown = beds.Grown(b); ages.Add(s); StringAssert.DoesNotContain("-", beds.Tells(b)); Assert.Less(beds.Tells(b).Length, 60); }
            Assert.AreEqual(4, ages.Count); Assert.AreEqual(Ownbed.BLOOM, beds.Stage(b)); Assert.IsFalse(beds.Thirsty(b)); Assert.AreEqual(2, beds.Calls(out int at)); Assert.AreEqual(c, at);
            beds.Plant(c, PLAN); t -= 500000; Assert.AreEqual(Ownbed.SPROUTS, beds.Stage(beds.At(c))); t += Pace.Bed; Assert.AreEqual(Ownbed.BLOOM, beds.Stage(beds.At(c)), "a clock that was put back does not hold it up");
            beds.Plant(c, Enumerable.Repeat(Ownbed.BARE, 9).ToArray()); Assert.IsNull(beds.At(c), "the village's own again"); Assert.AreEqual(0, beds.Calls(out at)); Assert.AreEqual(c, at); r.land.Obj[c] = 0; Assert.AreEqual(0, beds.Calls(out at)); Assert.AreEqual(-1, at);
        }

        [Test]
        public void WaterHelpsOnceInEachAge()
        {
            var r = Village(out int c, out _); long t = 5000; var beds = new Ownbed(r.land, () => t); var b = beds.Plant(c, PLAN); int times = 0; Assert.AreEqual(1, beds.Calls(out _)); for (; beds.Stage(b) < Ownbed.BLOOM; t += 30) { int before = beds.Left(b), seen = beds.Seen(); if (!beds.Water(b)) continue; times++; Assert.AreNotEqual(seen, beds.Seen()); Assert.LessOrEqual(beds.Left(b), before - Pace.BedWater + 1); Assert.IsFalse(beds.Water(b)); Assert.IsFalse(beds.Thirsty(b)); }
            Assert.That(times, Is.InRange(2, 3)); Assert.That(t - 5000, Is.InRange(Pace.Bed - 3 * Pace.BedWater - 60, Pace.Bed - 2 * Pace.BedWater + 60)); b = beds.Plant(c, PLAN); Assert.IsTrue(beds.Rain()); Assert.IsFalse(beds.Rain()); Assert.AreEqual(1, b.Waters);
        }

        [Test]
        public void ANosegayIsCutAndItBloomsAgain()
        {
            var r = Village(out int c, out _); long t = 5000; var beds = new Ownbed(r.land, () => t); var b = beds.Plant(c, PLAN); Assert.IsNull(beds.Cut(b), "not yet"); t += Pace.Bed; string posy = beds.Cut(b); Assert.AreEqual("00123567", posy); Assert.AreEqual(posy, Ownbed.Read(posy)); Assert.AreEqual(Ownbed.BUDS, beds.Stage(b)); Assert.IsTrue(beds.Thirsty(b)); Assert.Less(beds.Left(b), Pace.Bed / 2); t += beds.Left(b); Assert.AreEqual(Ownbed.BLOOM, beds.Stage(b)); Assert.AreEqual(1, b.Cuts);
            foreach (string bad in new[] { null, "", "8", "x1", "0000000000" }) Assert.IsNull(Ownbed.Read(bad)); Assert.AreEqual("розы", Ownbed.Words("00")); Assert.AreEqual("розы и маки", Ownbed.Words("0033")); Assert.AreEqual("розы, маки и лаванда", Ownbed.Words("035")); Assert.AreEqual("розы, тюльпаны и другие цветы", Ownbed.Words("0123")); Assert.AreEqual("Маки", Ownbed.Given("3")); for (int k = -3; k < 9; k++) Assert.IsNotEmpty(Ownbed.Thanks(k));
        }

        [Test]
        public void ItIsKeptAndGoesAlong()
        {
            var r = Village(out int c, out int to); long t = 9000; var beds = new Ownbed(r.land, () => t); Assert.IsNull(beds.Save()); var b = beds.Plant(c, PLAN); beds.Water(b); t += 700; var again = new Ownbed(r.land, () => t); again.Load(beds.Save()); var q = again.At(c); CollectionAssert.AreEqual(b.Kinds, q.Kinds); Assert.AreEqual(beds.Grown(b), again.Grown(q)); Assert.AreEqual(beds.Thirsty(b), again.Thirsty(q));
            again.Load(new[] { null, "", "1:2", c + ":---------:5:0:0:0", c + ":00000000:5:0:0:0", to + ":000000000:5:0:0:0", "-4:000000000:5:0:0:0", c + ":0000000z0:5:9:9:-2" }); q = again.At(c); Assert.AreEqual(1, again.All.Count()); Assert.AreEqual(Ownbed.BARE, q.Kinds[7]); Assert.AreEqual(3, q.Waters); Assert.AreEqual(0, q.Cuts); again.Load(null); Assert.AreEqual(0, again.All.Count());
            r.land.Obj[c] = 0; Assert.IsNull(beds.Save(), "without its bed"); r.land.Obj[c] = Flowerbeds.KIND; Assert.IsNotNull(beds.At(c), "taken back"); r.land.Obj[c] = 0; r.land.Obj[to] = Flowerbeds.KIND; beds.Moved(c, to); CollectionAssert.AreEqual(PLAN, beds.At(to).Kinds); beds.Laid(to); Assert.IsNull(beds.At(to), "a new bed is the village's");
        }

        [Test]
        public void AHandMovesItWithItsFlowers()
        {
            var r = Village(out int c, out _); r.land.Obj[c] = 0; var decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), r.land, r.lands, r.sites); var beds = new Ownbed(r.land, () => 77); decor.Moved = beds.Moved; decor.Laid = beds.Laid; r.sites.Stock.Wood = 50; var free = Enumerable.Range(0, r.land.N).Where(q => decor.Spot(q, Flowerbeds.KIND) == "").Take(2).ToArray(); Assert.IsTrue(decor.Place(free[0], "flower")); beds.Plant(free[0], PLAN);
            Assert.IsTrue(decor.Lift(free[0])); decor.Hover(free[1]); Assert.IsTrue(decor.Drop(true)); Assert.IsNull(beds.At(free[0])); Assert.IsNotNull(beds.At(free[1])); var card = PlaceCard.Of(free[1], r.land, r.folk, decor, r.sites, beds); Assert.AreEqual("Ваш цветник", card.Name); Assert.AreEqual("Полить", card.Acts.First(a => a.What == PlaceCard.Do.Plant).Text); Assert.IsTrue(card.Acts[0].First); Assert.AreEqual(1, card.Acts.Count(a => a.First));
            decor.Remove(free[1]); decor.Place(free[1], "flower"); Assert.IsNull(beds.At(free[1])); Assert.AreEqual("Посадить свои цветы", PlaceCard.Of(free[1], r.land, r.folk, decor, r.sites, beds).Acts[0].Text);
        }

        [Test]
        public void ThePlayersHandPlansAndTheCanGoesOver()
        {
            var r = Village(out int c, out _); long t = 100; var beds = new Ownbed(r.land, () => t); var p = new Bedplay(beds, c); Assert.IsTrue(p.Plans); Assert.AreEqual(1, p.Size(0)); for (int k = 0; k < 9; k++) while (p.Plan[k] != Ownbed.BARE) p.Put(k, p.Plan[k], true); Assert.IsTrue(p.Empty); Assert.IsTrue(p.Put(4, 2, true)); Assert.IsFalse(p.Put(4, 2, false), "the finger goes on"); Assert.IsFalse(p.Put(9, 2, true)); for (int n = 0; n < 40; n++) { p.Update(.05); for (int k = 0; k < 9; k++) Assert.That(p.Size(k), Is.InRange(0.0, 1.4)); } Assert.AreEqual(0, p.Size(0)); Assert.AreEqual(1, p.Size(4), .01); Assert.AreEqual(Ownbed.BLOOM, p.Stage[4]);
            Assert.IsFalse(p.Begin(), "nothing is sown yet"); Assert.IsTrue(p.Sow()); Assert.IsFalse(p.Plans); for (int n = 0; n < 40; n++) p.Update(.05); Assert.AreEqual(Ownbed.SPROUTS, p.Stage[4]); Assert.IsFalse(p.Wet); Assert.IsTrue(p.Begin()); Assert.IsFalse(p.Begin()); int drops = 0; double low = 9; while (p.Pour >= 0) { p.Update(.05); if (p.Pour < 0) break; p.Can(p.Pour, out double x, out double y, out double z, out double tip); Assert.Greater(y, .3); Assert.That(tip, Is.InRange(0.0, .7)); for (int k = 0; k < Bedplay.DROPS; k++) if (p.Drop(k, out double dx, out double dy, out double dz)) { drops++; low = Math.Min(low, dy); Assert.Less(Math.Abs(dx), .34); Assert.Less(Math.Abs(dz), .30); } }
            Assert.Greater(drops, 200); Assert.Less(low, .16, "they reach the earth"); Assert.AreEqual(1, p.Bed.Waters); Assert.IsTrue(p.Wet); p.Replan(); CollectionAssert.AreEqual(p.Bed.Kinds, p.Plan); p.Leave(); Assert.IsNotNull(beds.At(c)); var seen = new HashSet<string>(); for (int n = 0; n < 40; n++) { var m = Ownbed.Mixed(n * 7 - 50); Assert.IsTrue(m.All(k => k >= 0 && k < Ownbed.SORTS)); Assert.That(m.Distinct().Count(), Is.InRange(2, 3)); seen.Add(string.Concat(m)); } Assert.Greater(seen.Count, 25);
        }

        [Test]
        public void TheFlowersAreSoundAndStayInTheirPlots()
        {
            (List<double> pos, List<double> nor, List<double> col, List<int> tri) Made(string type) { var q = (new List<double>(), new List<double>(), new List<double>(), new List<int>()); Assert.IsTrue(Ornaments.Is(type)); Assert.IsTrue(Ornaments.Strip(type, new float[0], new float[0], new List<int>(), q.Item1, q.Item2, q.Item3, q.Item4)); return q; }
            for (int k = 0; k < Flowerbeds.PIECES; k++)
            {
                string type = Flowerbeds.Piece(k); Assert.AreEqual(k, Flowerbeds.PieceOf(type)); Assert.AreEqual(-1, Flowerbeds.Sort(type)); var (pos, nor, col, tri) = Made(type); Assert.That(tri.Count / 3, Is.InRange(16, 3000), type); Assert.AreEqual(pos.Count, nor.Count); Assert.AreEqual(pos.Count, col.Count); Assert.IsTrue(tri.All(i => i >= 0 && i < pos.Count / 3)); Assert.IsTrue(col.All(v => v >= 0 && v <= 1.0001), type); if (k < 2) continue;
                int stage = (k - 2) % 4, sort = (k - 2) / 4; double high = 0, wide = 0; for (int q = 0; q < pos.Count; q += 3) { high = Math.Max(high, pos[q + 1]); wide = Math.Max(wide, Math.Max(Math.Abs(pos[q]), Math.Abs(pos[q + 2]))); } Assert.Less(wide, .135, type); Assert.That(high, Is.InRange(stage == 0 ? .01 : .015, sort == 7 ? .34 : .22), type);
            }
            foreach (string no in new[] { "dec_10", "dec_10b", "dec_10_", "dec_10_34", "dec_10_x" }) Assert.AreEqual(-1, Flowerbeds.PieceOf(no)); Assert.Greater(Made(Flowerbeds.Piece(0)).col.Sum(), Made(Flowerbeds.Piece(1)).col.Sum(), "wet earth is darker"); for (int k = 0; k < 9; k++) { Ownbed.Plot(k, out double x, out double z); Assert.That(Herds.Obearth(x, z), Is.InRange(.07, .12)); }
        }

        [Test]
        public void TheNosegayStandsOnTheChest()
        {
            var r = Village(out _, out _); var b = new Building { T = "house", I = 18, J = 13, Done = true, Prog = 1, Lvl = 1 }; r.sites.List.Add(b); var plan = Rooms.Sample("bld_house_v0"); int Size(Rooms.Plan p) { var pos = new List<double>(); var tri = new List<int>(); Herds.Roomthings(new Sculpt(pos, new List<double>(), new List<double>(), tri), p); return tri.Count; }
            Assert.IsNull(Rooms.Furnished(plan, r.sites, b).Posy); int plain = Size(Rooms.Furnished(plan, r.sites, b)); b.Posy = "0357"; var q = Rooms.Furnished(plan, r.sites, b); Assert.AreEqual("0357", q.Posy); Assert.Greater(Size(q), plain); b.Pot = Claypot.Lump().Saved; Assert.Greater(Size(Rooms.Furnished(plan, r.sites, b)), plain / 2); Assert.AreEqual("В доме ваш подарок: ", BuildingCard.Adorned(b).Substring(0, 20)); StringAssert.EndsWith("с вашим букетом", BuildingCard.Adorned(b)); b.Pot = null; Assert.AreEqual("В доме букет из вашего цветника", BuildingCard.Adorned(b));
            var near = Ownbed.Neighbours(r.sites, o => 1, o => true, 18, 13); Assert.AreEqual(b, near.Single(o => o == b)); var s = SaveGame.Capture(r.land, r.lands, new Earthworks(r.land, r.lands, new LandSurface(r.land)), r.sites, r.folk); Assert.AreEqual("0357", s.b.First(o => o.i == 18 && o.j == 13).posy);
        }
    }
}
