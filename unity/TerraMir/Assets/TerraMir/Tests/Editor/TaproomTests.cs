// A look into the inn (step U1192): the taproom keeps within its walls, one of the settlement keeps the house, the travellers sit at the tables and one of them plays the fiddle; nobody walks through the tables or the bar.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class TaproomTests
    {
        static Sculpt Fresh(out List<double> pos, out List<double> nor, out List<double> col, out List<int> tri) { pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); return new Sculpt(pos, nor, col, tri); }

        [Test]
        public void TheTaproomKeepsWithinItsWalls()
        {
            var p = Rooms.Sample(Rooms.HOSTEL); Assert.IsTrue(p.Tap && p.Logs && !p.Lived && !p.Round); Assert.That(p.A, Is.InRange(1.4, 1.5)); Assert.That(p.B, Is.InRange(.6, .7)); int all = 0; for (int k = 0; k < 4; k++) Assert.That(p.Low(k), Is.InRange(.07, .125)); Assert.AreEqual(4, p.Holes[2].Count); Assert.AreEqual(1, p.Holes[3].Count, "the stairs and the hearth stand before the others");
            foreach (var (name, make) in new (string, Action<Sculpt>)[] { ("floor", m => Herds.Roomfloor(m, p)), ("things", m => Herds.Roomthings(m, p)), ("right", m => Herds.Roomwall(m, p, 0)), ("left", m => Herds.Roomwall(m, p, 1)), ("front", m => Herds.Roomwall(m, p, 2)), ("back", m => Herds.Roomwall(m, p, 3)) })
            {
                make(Fresh(out var pos, out var nor, out var col, out var tri)); Assert.Greater(tri.Count, 0, name); all += tri.Count / 3; Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), name); int n = pos.Count / 3; Assert.IsTrue(tri.TrueForAll(q => q >= 0 && q < n), name);
                double u = 0, w = 0, back = 0, top = 0, low = 0; for (int k = 0; k < pos.Count; k += 3) { u = Math.Max(u, Math.Abs(pos[k])); w = Math.Max(w, pos[k + 2]); back = Math.Min(back, pos[k + 2]); top = Math.Max(top, pos[k + 1]); low = Math.Min(low, pos[k + 1]); }
                double more = name == "things" ? .012 : .06; Assert.LessOrEqual(u, p.A + more, name + " to the side"); Assert.LessOrEqual(w, p.B + (name == "floor" ? .55 : more), name + " to the front"); Assert.GreaterOrEqual(back, -p.B - more, name + " to the back"); Assert.LessOrEqual(top, name == "floor" ? .02 : name == "things" ? Rooms.TALL + .22 : Rooms.TALL + .05, name + " above"); Assert.GreaterOrEqual(low, -.04, name + " below");
            }
            Assert.Less(all, 110000);
        }

        static HouseLife Open(int grown, int travellers, out List<object> here, bool night = false)
        {
            var life = new HouseLife(Rooms.Sample(Rooms.HOSTEL), 1192) { Night = night }; here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < travellers; k++) { var g = new Inn.Guest { Col = k, St = "in" }; here.Add(g); life.Lodge(g, true); } return life;
        }

        [Test]
        public void GuestsGoRoundTheTablesAndTheBar()
        {
            var life = Open(4, 3, out var here, true); var p = life.P; var did = new HashSet<string>(); double step = 0; int plays = 0, n = 0; Assert.IsNotNull(life.Cat); var keeper = life.List.Find(o => o.F != null);
            for (; n < 30 * 900; n++)
            {
                var was = life.List.Select(o => (o, o.U, o.W)).ToList(); life.Update(1 / 30.0, here.Contains); Assert.AreEqual(7, life.List.Count); foreach (var (o, u, w) in was) step = Math.Max(step, TerraMath.JsHypot(o.U - u, o.W - w)); int fiddlers = 0;
                foreach (var o in life.List)
                {
                    if (o.Settled) did.Add(o.Does); Assert.IsTrue(Math.Abs(o.U) < p.A && Math.Abs(o.W) < p.B, o.Does); foreach (double t in new[] { -.42, .44 }) Assert.IsFalse(Math.Abs(o.U - t) < .215 && Math.Abs(o.W - .05) < .09, o.Does + " on a table"); Assert.IsFalse(Math.Abs(o.U + 1.02) < .060 && o.W > -.44 && o.W < .06, o.Does + " through the bar"); Assert.IsFalse(Math.Abs(o.U - .9) < .25 && o.W < -.46, o.Does + " in the hearth"); Assert.IsFalse(o.U < -.29 && o.U > -.92 && o.W < -.52, o.Does + " under the stairs"); Assert.IsFalse(TerraMath.JsHypot(o.U - 1.01, o.W - .25) < .085, o.Does + " on the draughts");
                    if (o.Place == "keeper") Assert.AreSame(keeper, o, "one keeper"); if (o.Place == "fiddle") { fiddlers++; Assert.IsNotNull(o.G); } foreach (var q in life.List) if (q != o && q.Settled && o.Settled) Assert.Greater(TerraMath.JsHypot(o.U - q.U, o.W - q.W), .10, o.Does + " and " + q.Does);
                }
                Assert.LessOrEqual(fiddlers, 1); if (life.Music) plays++;
            }
            Assert.Less(step, .06, "nobody leaps"); Assert.Greater(plays, n * .5, "in the evening there is music"); foreach (string s in new[] { "наливает квас", "протирает кружки", "нацеживает квас из бочки", "помешивает похлёбку", "пьёт квас", "ест похлёбку", "угощается пирогом", "беседует за столом", "греется у очага", "играет в шашки", "играет на скрипке", "слушает скрипку" }) Assert.Contains(s, did.ToList());
        }

        [Test]
        public void WhoIsCalledAwayGoesOutOfTheDoor()
        {
            var life = Open(2, 2, out var here, true); for (int n = 0; n < 30 * 20; n++) life.Update(1 / 30.0, here.Contains); here.RemoveAll(q => q is Inn.Guest); life.Update(1 / 30.0, here.Contains); Assert.AreEqual(2, life.List.Count(o => o.Does == "выходит во двор")); for (int n = 0; n < 30 * 20; n++) life.Update(1 / 30.0, here.Contains); Assert.AreEqual(2, life.List.Count); Assert.IsFalse(life.Music);
        }

        [Test]
        public void TheCardTellsOfTheGuests()
        {
            var life = Open(1, 3, out var here, true); for (int n = 0; n < 30 * 4; n++) life.Update(1 / 30.0, here.Contains); StringAssert.Contains("путник играет на скрипке", life.Words()); StringAssert.EndsWith(". Гостей: 3", life.Words()); Assert.Less(life.Words().Length, 100); var alone = Open(1, 0, out here); alone.Update(1 / 30.0, here.Contains); StringAssert.EndsWith("наливает квас", alone.Words().Replace("протирает кружки", "наливает квас")); Assert.AreEqual(6, Strangers.FEMALE.Length);
        }

        [Test]
        public void TheFiddleIsHeardWhileSomebodyPlays()
        {
            int Tunes(HouseLife life, List<object> here, out Homely h) { h = new Homely { Tone = (f, d, v, t, to, w) => { }, Rustle = (f, to, d, v, q) => { } }; for (int n = 0; n < 30 * 60; n++) { life.Update(1 / 30.0, here.Contains); h.Update(1 / 30.0, life); } return h.Tunes; }
            Assert.That(Tunes(Open(2, 2, out var evening, true), evening, out var loud), Is.InRange(6, 26)); Assert.Greater(loud.Crackles, 20, "and the fire"); Assert.AreEqual(0, Tunes(Open(3, 0, out var day), day, out _), "nobody plays by day");
        }
    }
}
