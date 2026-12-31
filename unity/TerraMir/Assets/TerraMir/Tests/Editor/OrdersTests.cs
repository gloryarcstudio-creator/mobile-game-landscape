// Step U1224 (Core/Orders): what the player asks of the joiner, the weaver, the bakers, the players on the stage and the teacher.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class OrdersTests
    {
        static readonly string[] ROOMS = { Rooms.JOINERS, Rooms.WEAVERY, Rooms.BAKERY, Rooms.ASSEMBLY, Rooms.SCHOOL };
        static HouseLife Open(string room, int grown, int children, out List<object> here, int order = 0)
        {
            var life = new HouseLife(Rooms.Sample(room), 1224); if (order > 0) life.Order(order, true); here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < children; k++) { var h = new Kids.Kid { K = k, Ok = true }; here.Add(h); life.Enter(null, h, k, true); } return life;
        }
        static void Goes(HouseLife life, List<object> here, double seconds, Action each = null) { for (int n = 0; n < 30 * seconds; n++) { life.Update(1 / 30.0, here.Contains); each?.Invoke(); } }

        [Test]
        public void WhatCanBeAskedFor()
        {
            foreach (string room in ROOMS)
            {
                var of = Orders.Of(Rooms.Sample(room)); Assert.IsNotNull(of, room); int n = of.Names.Length; Assert.AreEqual(n, of.Now.Length); Assert.AreEqual(n, of.Says.Length); if (of.Colours != null) Assert.AreEqual(n - 1, of.Colours.Length); else Assert.IsTrue(of.Names.All(q => q.Length > 0)); Assert.IsNotEmpty(of.Names[0]); Assert.IsTrue(of.Now.Concat(of.Says).All(q => q.Length > 0) && of.Says.Distinct().Count() == n);
                for (int k = 0; k < n; k++) Assert.AreEqual(k, Orders.Get(k, of)); Assert.AreEqual(0, Orders.Get(7, of), "of a later version");
            }
            Assert.IsNull(Orders.Of(null)); Assert.IsNull(Orders.Of(Rooms.Sample("bld_house_v0"))); Assert.IsNull(Orders.Of(Rooms.Sample("bld_palm_small")));
        }

        [Test]
        public void TheJoinerAndTheWeaverTakeTheirColour()
        {
            var life = Open(Rooms.JOINERS, 2, 1, out var here); var c = life.Make; Goes(life, here, 3); var had = new HashSet<HouseLife.Woven>(c.Chairs); bool wet = c.Coat > 0; life.Order(3); Assert.AreEqual(3, life.Ordered); if (!wet) Assert.AreEqual(2, c.Stain);
            Goes(life, here, 260, () => { if (c.On(HouseLife.Rests.Shelf) == Rooms.SHOWN) c.Chairs.Remove(c.Chairs.First(b => b.At == HouseLife.Rests.Shelf)); }); var made = c.Chairs.Where(b => !had.Contains(b)).ToList(); Assert.Greater(made.Count, 1); Assert.IsTrue(made.Skip(wet ? 1 : 0).All(b => b.Dye == 2), "as it was asked for"); life.Order(0); int stain = c.Stain; Goes(life, here, 240, () => { if (c.On(HouseLife.Rests.Shelf) == Rooms.SHOWN) c.Chairs.Remove(c.Chairs.First(b => b.At == HouseLife.Rests.Shelf)); }); Assert.Greater(c.Chairs.Select(b => b.Dye).Distinct().Count(), 1, "by themselves each has another one");

            var loom = Open(Rooms.WEAVERY, 2, 1, out var there); var w = loom.Web; Goes(loom, there, 2); loom.Order(4); int from = w.Made, dye = w.Dye; Goes(loom, there, 400, () => { if (w.On(HouseLife.Rests.Shelf) == Rooms.SHELVED) w.Rugs.Remove(w.Rugs.First(b => b.At == HouseLife.Rests.Shelf)); if (w.Made > from + 1) Assert.IsTrue(w.Dye == 3 || w.Now != HouseLife.Webs.Weave, "the one after that"); }); Assert.Greater(w.Made, from + 1);

            // it was asked for before the player came: some of it is there
            Assert.GreaterOrEqual(Open(Rooms.JOINERS, 1, 0, out _, 4).Make.Chairs.Count(b => b.Dye == 3), 2); Assert.GreaterOrEqual(Open(Rooms.WEAVERY, 1, 0, out _, 1).Web.Rugs.Count(b => b.Dye == 0), 3);
        }

        [Test]
        public void TheBakersBakeWhatIsWanted([Values(1, 2, 3)] int wish)
        {
            var life = Open(Rooms.BAKERY, 2, 1, out var here); var c = life.Bakes; Goes(life, here, 1); life.Order(wish); var had = new HashSet<HouseLife.Bread>(c.Loaves); int fresh = 0; Goes(life, here, 200, () => { foreach (var b in c.Loaves) if (had.Add(b)) { fresh++; Assert.AreEqual(wish - 1, b.Shape); } }); Assert.Greater(fresh, 3); Assert.Less(wish - 1, Herds.LOAVESHAPES);
            Assert.GreaterOrEqual(Open(Rooms.BAKERY, 1, 0, out _, wish).Bakes.Loaves.Count(b => b.Shape == wish - 1), 4);
        }

        [Test]
        public void TheNextNumberIsAskedForOnce()
        {
            var life = Open(Rooms.ASSEMBLY, 5, 2, out var here); var s = life.Show; while (s.Is != HouseLife.Scene.Playing) life.Update(1 / 30.0, here.Contains); int now = s.Act, wish = now; life.Order(wish + 1); Assert.AreEqual(now, s.Act, "the one that is played goes on"); int played = s.Played; for (int n = 0; n < 30 * 200 && s.Played == played; n++) life.Update(1 / 30.0, here.Contains); Assert.AreEqual(played + 1, s.Played); Assert.AreEqual(wish, s.Act, "the same once more"); Assert.AreEqual(0, life.Ordered); for (int n = 0; n < 30 * 200 && s.Played == played + 1; n++) life.Update(1 / 30.0, here.Contains); Assert.AreEqual((wish + 1) % 3, s.Act, "and then as before");
            // while the curtain is shut the players change at once
            var other = Open(Rooms.ASSEMBLY, 5, 0, out var there); Assert.AreEqual(HouseLife.Scene.Making, other.Show.Is); int next = (other.Show.Act + 2) % 3; other.Order(next + 1); Assert.AreEqual(next, other.Show.Act); for (int n = 0; n < 30 * 60 && other.Show.Played == 0; n++) other.Update(1 / 30.0, there.Contains); Assert.AreEqual(1, other.Show.Played); Assert.AreEqual(next, other.Show.Act);
        }

        [Test]
        public void TheBlackboard()
        {
            (List<double> pos, int faces) Board(int topic) { var p = Rooms.Sample(Rooms.SCHOOL).With(0, 0); p.Taste = topic; var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Herds.Roomwall(new Sculpt(pos, nor, col, tri), p, 1); Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q))); for (int k = 0; k < pos.Count; k += 3) Assert.LessOrEqual(pos[k + 1], Rooms.TALL + .01); return (pos, tri.Count / 3); }
            var plain = Board(0); var seen = new HashSet<int>(); for (int topic = 1; topic < 4; topic++) { var now = Board(topic); Assert.IsTrue(seen.Add(now.faces)); Assert.AreNotEqual(plain.faces, now.faces); Assert.Less(now.faces, 60000); } CollectionAssert.AreEqual(plain.pos, Board(6).pos, "of a later version");
            var life = Open(Rooms.SCHOOL, 1, 4, out var here, 1); Goes(life, here, 6); Assert.IsTrue(life.List.Exists(o => o.Does == Orders.TOPICS[1]), string.Join(", ", life.List.Select(o => o.Does)));
        }

        [Test]
        public void TheHousesFollow()
        {
            var rig = new SceneRig(); var town = rig.sites; int before = town.List.Count; Assert.AreEqual(0, Orders.Fashion(town)); town.AddStart("carpenter", 3, 3, false); town.AddStart("weaver", 6, 3, false); var joiner = town.List.Last(b => b.T == "carpenter"); var weaver = town.List.Last(b => b.T == "weaver"); joiner.Done = weaver.Done = true; Assert.AreEqual(0, Orders.Fashion(town)); joiner.Taste = 2; weaver.Taste = 4; int all = Orders.Fashion(town); Assert.AreEqual((2, 4), (Homestyle.Get(all, Homestyle.Part.Chairs), Homestyle.Get(all, Homestyle.Part.Runner))); joiner.Done = false; Assert.AreEqual(0, Homestyle.Get(Orders.Fashion(town), Homestyle.Part.Chairs)); joiner.Done = true;
            var p = Rooms.Sample("bld_house_v0").With(2, 2); p.Common = all; Assert.AreEqual(2, Homestyle.Of(p, Homestyle.Part.Chairs)); Assert.AreEqual(Herds.STAINS[1], Homestyle.Own(p, Homestyle.Part.Chairs)); Assert.AreEqual(Herds.RUGS[3][0], Homestyle.Now(p, Homestyle.Part.Runner)); Assert.AreEqual(0, Homestyle.Of(p, Homestyle.Part.Walls)); p.Taste = Homestyle.With(0, Homestyle.Part.Chairs, 4); Assert.AreEqual(4, Homestyle.Of(p, Homestyle.Part.Chairs), "the wish of the house goes first"); Assert.AreEqual(Herds.STAINS[1], Homestyle.Row(p, Homestyle.Part.Chairs)[0]);
            string Look(int common, int taste) { var q = Rooms.Sample("bld_house_v0").With(2, 2); q.Common = common; q.Taste = taste; var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Herds.Roomthings(new Sculpt(pos, nor, col, tri), q); return string.Join(",", col.Select(v => (int)(v * 999))); } Assert.AreNotEqual(Look(0, 0), Look(all, 0)); Assert.AreEqual(Look(all, 0), Look(0, all), "both ways it is the same chair");
        }

        [Test]
        public void ThePretzelLiesOnTheBoard()
        {
            for (int baked = 0; baked < 3; baked++) { var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Herds.Breadloaf(new Sculpt(pos, nor, col, tri), 2, baked); Assert.Greater(tri.Count, 900); double low = 1, high = 0, wide = 0; for (int k = 0; k < pos.Count; k += 3) { low = Math.Min(low, pos[k + 1]); high = Math.Max(high, pos[k + 1]); wide = Math.Max(wide, TerraMath.JsHypot(pos[k], pos[k + 2])); } Assert.That(low, Is.InRange(-.002, .002)); Assert.Less(high, .034); Assert.That(wide, Is.InRange(.030, .046)); }
        }
    }
}
