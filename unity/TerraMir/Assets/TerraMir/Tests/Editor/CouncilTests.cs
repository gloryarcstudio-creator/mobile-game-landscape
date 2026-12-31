// A look into the hall (step U1193): the room keeps within its walls, the model on its table is the player's own land, the clerk keeps the chronicle, whoever has an open wish tells of it, and nobody walks through the things.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class CouncilTests
    {
        static Sculpt Fresh(out List<double> pos, out List<double> nor, out List<double> col, out List<int> tri) { pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); return new Sculpt(pos, nor, col, tri); }

        // a sea with one island of three terraces, a second one nobody has been to
        static Rooms.Relief Model(out Lands lands, out LandShape land)
        {
            land = new LandShape(70, 62) { ArtRevision = 455 }; for (int c = 0; c < land.N; c++) { int i = c % land.W, j = c / land.W; double far = TerraMath.JsHypot(i - 14, j - 14), other = TerraMath.JsHypot(i - 38, j - 36); land.Heights[c] = (sbyte)(far < 3 ? 4 : far < 6 ? 3 : far < 9 ? 2 : other < 6 ? 2 : -2); }
            lands = new Lands(land); for (int c = 0; c < land.N; c++) if (land.Heights[c] >= 2 && c % land.W > 25) land.Region[c] = 3; land.Obj[land.Idx(18, 14)] = Flora.T_TREE;
            return Rooms.Relief.Take(land, lands, new List<Building> { new Building { T = "hall", I = 13, J = 13, Done = true }, new Building { T = "house", I = 10, J = 12, Done = true }, new Building { T = "house", I = 17, J = 17 }, new Building { T = "mill", I = 11, J = 16, Done = true, Ruin = true }, new Building { T = "store", I = 37, J = 36, Done = true } }, 13, 13);
        }

        [Test]
        public void TheModelIsThePlayersOwnLand()
        {
            var r = Model(out var lands, out var land); const int N = Rooms.Relief.N; Assert.AreEqual(0, r.I0); Assert.AreEqual(0, r.J0); Assert.AreEqual(4, r.Level[14 * N + 14]); Assert.AreEqual(-2, r.Level[2 * N + 30]); Assert.AreEqual(1, r.Grows[14 * N + 18]);
            Assert.AreEqual(2, r.Houses.Count, "neither a site nor a ruin nor what stands on a land nobody has seen"); Assert.IsTrue(r.Houses.Exists(h => h[0] == 13 && h[1] == 13 && h[3] == 2), "the hall has its flag"); Assert.IsTrue(r.Dark[36 * N + 38]); Assert.IsFalse(r.Dark[14 * N + 14]); Assert.IsFalse(r.Dark[2 * N + 30], "the sea is the sea");
            Assert.AreNotEqual(r.Tint[14 * N + 14], r.Tint[2 * N + 30]); Assert.AreNotEqual(r.Tint[14 * N + 14], r.Tint[14 * N + 6], "the beach has another colour than the terraces");
            // the terraces rise out of the tray and stay within its frame
            var p = Rooms.Sample(Rooms.COUNCIL).Nearer(0); p.Land = r; double Top(Rooms.Relief of) { p.Land = of; Herds.Roomthings(Fresh(out var pos, out _, out _, out _), p); double top = 0; for (int k = 0; k < pos.Count; k += 3) if (Math.Abs(pos[k] - Rooms.SIGHTS[0][0]) < .150 && Math.Abs(pos[k + 2] - Rooms.SIGHTS[0][2]) < .150) top = Math.Max(top, pos[k + 1]); return top; }
            Assert.That(Top(r), Is.InRange(.170, .215)); Assert.Less(Top(null), .172, "without a land it is a tray of sea"); land.Heights[land.Idx(14, 14)] = -2; Assert.AreEqual(4, r.Level[14 * N + 14], "taken once, it is a copy");
        }

        [Test]
        public void TheRoomKeepsWithinItsWalls()
        {
            var p = Rooms.Sample(Rooms.COUNCIL).Nearer(0); p.Land = Model(out _, out _); p.Coins = 300; Assert.IsTrue(p.Rule && !p.Lived && !p.Round && !p.Tap); Assert.That(p.A, Is.InRange(.50, .52)); Assert.That(p.B, Is.InRange(.37, .39)); Assert.AreEqual(Workplaces.Turn("hall"), p.Turn); int all = 0; CollectionAssert.AreEqual(new[] { 0, 2, 2, 2 }, p.Holes.Select(h => h.Count)); for (int k = 0; k < 4; k++) Assert.That(p.Low(k), Is.InRange(.07, .14));
            foreach (var (name, make) in new (string, Action<Sculpt>)[] { ("floor", m => Herds.Roomfloor(m, p)), ("things", m => Herds.Roomthings(m, p)), ("right", m => Herds.Roomwall(m, p, 0)), ("left", m => Herds.Roomwall(m, p, 1)), ("front", m => Herds.Roomwall(m, p, 2)), ("back", m => Herds.Roomwall(m, p, 3)), ("pendulum", Herds.Clockbob), ("hand", Herds.Clockhand) })
            {
                make(Fresh(out var pos, out var nor, out var col, out var tri)); Assert.Greater(tri.Count, 0, name); all += tri.Count / 3; Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), name); int n = pos.Count / 3; Assert.IsTrue(tri.TrueForAll(q => q >= 0 && q < n), name); if (name == "pendulum" || name == "hand") continue;
                double u = 0, w = 0, top = 0, low = 0; for (int k = 0; k < pos.Count; k += 3) { u = Math.Max(u, Math.Abs(pos[k])); w = Math.Max(w, Math.Abs(pos[k + 2])); top = Math.Max(top, pos[k + 1]); low = Math.Min(low, pos[k + 1]); }
                double more = name == "things" ? .012 : .06; Assert.LessOrEqual(u, p.A + more, name + " to the side"); Assert.LessOrEqual(w, p.B + more, name + " to the front or the back"); Assert.LessOrEqual(top, name == "floor" ? .02 : Rooms.TALL + .05, name + " above"); Assert.GreaterOrEqual(low, -.05, name + " below");
            }
            Assert.Less(all, 110000);
        }

        // the more coins wait the fuller is the chest
        [Test]
        public void TheChestFillsWithTheCoins()
        {
            int Gold(int coins) { var p = Rooms.Sample(Rooms.COUNCIL).Nearer(0); p.Coins = coins; Herds.Roomthings(Fresh(out _, out _, out _, out var tri), p); return tri.Count; } int none = Gold(0), some = Gold(20), many = Gold(400); Assert.Less(none, some); Assert.Less(some, many); Assert.AreEqual(many, Gold(100000), "and no fuller than full");
        }

        static HouseLife Open(int grown, int children, int asker, out List<object> here, bool night = false)
        {
            var life = new HouseLife(Rooms.Sample(Rooms.COUNCIL), 1193) { Night = night, Asker = asker }; here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < children; k++) { var h = new Kids.Kid { K = k, Ok = true }; here.Add(h); life.Enter(null, h, k, true); } return life;
        }

        [Test]
        public void EverybodyGoesRoundTheModel()
        {
            var life = Open(4, 2, 1, out var here); var p = life.P; var did = new HashSet<string>(); double step = 0; int asks = 0, n = 0; Assert.IsNull(life.Cat); var asker = life.List[1]; var clerk = life.List[0];
            for (; n < 30 * 1200; n++)
            {
                var was = life.List.Select(o => (o, o.U, o.W)).ToList(); life.Update(1 / 30.0, here.Contains); Assert.AreEqual(6, life.List.Count); foreach (var (o, u, w) in was) step = Math.Max(step, TerraMath.JsHypot(o.U - u, o.W - w));
                foreach (var o in life.List)
                {
                    if (o.Settled) did.Add(o.Does); Assert.IsTrue(Math.Abs(o.U) < p.A && Math.Abs(o.W) < p.B, o.Does); Assert.IsFalse(Math.Abs(o.U - .060) < .195 && Math.Abs(o.W - .030) < .195, o.Does + " on the model"); Assert.IsFalse(Math.Abs(o.U + .360) < .098 && Math.Abs(o.W + .190) < .070, o.Does + " on the desk"); Assert.IsFalse(Math.Abs(o.U - .420) < .080 && o.W < -.290, o.Does + " in the clock"); Assert.IsFalse(o.U > .420 && Math.Abs(o.W + .060) < .070, o.Does + " in the chest"); Assert.IsFalse(Math.Abs(o.U) < .124 && o.W < -.315, o.Does + " in the pigeonholes");
                    if (o.Place == "clerk") Assert.AreSame(clerk, o, "one clerk"); if (o.Place == "ask") { asks++; Assert.AreSame(asker, o); } foreach (var q in life.List) if (q != o && q.Settled && o.Settled) Assert.Greater(TerraMath.JsHypot(o.U - q.U, o.W - q.W), .09, o.Does + " and " + q.Does);
                }
            }
            Assert.Less(step, .06, "nobody leaps"); Assert.Greater(asks, n * .4, "whoever wishes for something tells of it"); foreach (var s in life.Spots) CollectionAssert.Contains(did, s.Does); Assert.IsTrue(Open(3, 0, -1, out _).List.TrueForAll(o => o.Place != "ask"));
        }

        [Test]
        public void WhoIsCalledAwayGoesOutOfTheDoor()
        {
            var life = Open(4, 0, -1, out var here); for (int n = 0; n < 30 * 20; n++) life.Update(1 / 30.0, here.Contains); here.RemoveRange(1, 3); life.Update(1 / 30.0, here.Contains); Assert.AreEqual(3, life.List.Count(o => o.Does == "выходит на площадь")); for (int n = 0; n < 30 * 20; n++) life.Update(1 / 30.0, here.Contains); Assert.AreEqual(1, life.List.Count);
        }

        [Test]
        public void TheCardTellsOfTheWishFirst()
        {
            var life = Open(4, 0, 2, out var here, true); for (int n = 0; n < 30 * 3; n++) life.Update(1 / 30.0, here.Contains); StringAssert.StartsWith(Folk.Name(2) + " рассказывает о своей просьбе, " + Folk.Name(0) + " пишет летопись", life.Words()); StringAssert.EndsWith(". В\u00a0зале:\u00a04", life.Words()); Assert.Less(life.Words().Length, 100);
            life = Open(1, 0, -1, out here); life.Update(1 / 30.0, here.Contains); Assert.AreEqual(Folk.Name(0) + " пишет летопись", life.Words());
        }

        // the clock is heard, once a second, and no fire
        [Test]
        public void TheClockTicks()
        {
            var life = Open(2, 0, -1, out var here); var h = new Homely { Tone = (f, d, v, t, to, w) => { }, Rustle = (f, to, d, v, q) => { } }; for (int n = 0; n < 30 * 60; n++) { life.Update(1 / 30.0, here.Contains); h.Update(1 / 30.0, life); } Assert.That(h.Ticks, Is.InRange(58, 61)); Assert.AreEqual(0, h.Crackles);
            var at = Rooms.Pendulum(); var dial = Rooms.Dial(); Assert.AreEqual(at[0], dial[0]); Assert.Less(at[1], dial[1]); foreach (var s in Rooms.SIGHTS) Assert.IsTrue(Math.Abs(s[0]) < life.P.A && Math.Abs(s[2]) < life.P.B && s[1] > 0 && s[1] < Rooms.TALL);
        }
    }
}
