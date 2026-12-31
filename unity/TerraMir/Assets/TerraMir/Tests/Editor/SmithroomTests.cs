// The smithy from within (step U1226): a bar grows hot in the coals, becomes a horseshoe, a vane or a lantern under the hammer, is quenched and hung on the wall; nothing leaps, nobody walks through the fire, and the hands reach what they do.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class SmithroomTests
    {
        static Sculpt Fresh(out List<double> pos, out List<double> nor, out List<double> col, out List<int> tri) { pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); return new Sculpt(pos, nor, col, tri); }

        [Test]
        public void AllOfItStandsBetweenTheWalls()
        {
            var p = Rooms.Sample(Rooms.IRONWORKS); Assert.IsTrue(p.Irons && !p.Carves && !p.Weaves && !p.Bakes && !p.Horses && !p.Lived && !p.Round && !p.Class && !p.Tap && !p.Tower); Assert.AreEqual(2, p.Windows.Count); foreach (int side in new[] { 0, 1 }) { Assert.AreEqual(1, p.Holes[side].Count, "a window in wall " + side); Assert.Less(p.Low(side), p.Holes[side][0][2], "the wall goes down under its sill"); } Assert.AreEqual(0, p.Holes[2].Count + p.Holes[3].Count); Assert.Less(p.Low(2), .02, "the front is open"); int all = 0;
            var made = new List<(string name, Action<Sculpt> make)> { ("floor", m => Herds.Roomfloor(m, p)), ("walls", m => { for (int side = 0; side < 4; side++) Herds.Roomwall(m, p, side); }), ("things", m => Herds.Roomthings(m, p)), ("tongs", Herds.Smithtongs), ("hammer", Herds.Smithhammer), ("file", Herds.Smithfile), ("nail", Herds.Smithnail), ("magnet", Herds.Smithmagnet), ("thread", Herds.Smiththread), ("wand", Herds.Smithwand), ("rag", Herds.Smithrag), ("lid", Herds.Blastlid), ("leather", Herds.Blastskin), ("lever", Herds.Blastlever), ("rod", Herds.Blastrod), ("coals", Herds.Hearthcoals), ("chip", Herds.Smithspark) };
            for (int k = 0; k < Herds.IRONKINDS; k++) { int kind = k; made.Add(("ware " + k, m => Herds.Ironware(m, kind))); for (int s = 0; s < Herds.IRONSTAGES; s++) { int stage = s; made.Add(($"stage {k} {s}", m => Herds.Ironstage(m, kind, stage, false))); made.Add(($"heat {k} {s}", m => Herds.Ironstage(m, kind, stage, true))); } }
            foreach (var (name, make) in made)
            {
                make(Fresh(out var pos, out var nor, out var col, out var tri)); Assert.Greater(tri.Count, 0, name); all += tri.Count / 3; Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), name); int n = pos.Count / 3; Assert.IsTrue(tri.TrueForAll(q => q >= 0 && q < n), name);
                if (name == "things") for (int k = 0; k < pos.Count; k += 3) { Assert.That(pos[k], Is.InRange(-p.A - .012, p.A + .012), $"through a side wall at {pos[k + 1]:F3}, {pos[k + 2]:F3}"); Assert.That(pos[k + 2], Is.InRange(-p.B - .018, p.B + .018), $"through a wall at {pos[k]:F3}, {pos[k + 1]:F3}"); Assert.That(pos[k + 1], Is.InRange(-.012, Rooms.TALL + .010), name); }
                if (name.StartsWith("stage") || name.StartsWith("ware")) for (int k = 0; k < pos.Count; k += 3) { Assert.That(pos[k + 2], Is.InRange(-.065, .150), name); Assert.Less(TerraMath.JsHypot(pos[k], pos[k + 1]), .085, name); } if (name.StartsWith("heat")) Assert.IsTrue(col.TrueForAll(q => q <= 1), "its light comes from the view");
            }
            Assert.Less(all, 110000); for (int k = 0; k < Rooms.HOOKS; k++) for (int q = 0; q < k; q++) { double[] a = Rooms.Hookspot(k), b = Rooms.Hookspot(q); Assert.Greater(TerraMath.JsHypot(a[0] - b[0], a[1] - b[1]), .10); }
        }

        static HouseLife Open(int grown, int children, out List<object> here, int seed = 1226, int order = 0)
        {
            var life = new HouseLife(Rooms.Sample(Rooms.IRONWORKS), seed); if (order > 0) life.Order(order, true); here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < children; k++) { var h = new Kids.Kid { K = k, Ok = true }; here.Add(h); life.Enter(null, h, k, true); } return life;
        }
        static void Apart(HouseLife.Ironworks c, string when) { for (int k = 0; k < c.Wares.Count; k++) for (int q = 0; q < k; q++) if (c.Wares[k].At == HouseLife.Rests.Shelf && c.Wares[q].At == HouseLife.Rests.Shelf && c.Wares[k].Slot == c.Wares[q].Slot) Assert.Fail($"two on one hook: {c.Wares[k].Slot}, {when}"); }
        static void Sell(HouseLife.Ironworks c) { if (c.On(HouseLife.Rests.Shelf) == Rooms.HOOKS) c.Wares.Remove(c.Wares.First(b => b.At == HouseLife.Rests.Shelf)); }
        static double Far(double[] a, double[] b) => Math.Sqrt(Math.Pow(a[0] - b[0], 2) + Math.Pow(a[1] - b[1], 2) + Math.Pow(a[2] - b[2], 2));

        [Test]
        public void ABarBecomesSomethingUseful([Values(2, 1)] int smiths, [Values(0, 2)] int children)
        {
            var life = Open(smiths, children, out var here, 9 + smiths); var c = life.Iron; Assert.IsNotNull(life.Cat); Assert.AreEqual(smiths, life.Hands1); var did = new HashSet<string>(); var been = new HashSet<HouseLife.Ironsteps>(); var kinds = new HashSet<int>(); int hands = 0; double hottest = 0; string worst = ""; var leaps = new Dictionary<string, double>(); var was = new Dictionary<string, double[]>(); var kept = new Dictionary<HouseLife.Woven, double[]>(); double leap = 0;
            for (int n = 0; n < 30 * 300; n++)
            {
                double shape = c.Shape; int half = c.Half, kind = c.Kind; bool had = c.Has; int blows = c.Blows; life.Update(1 / 30.0, here.Contains); Sell(c); foreach (var gone in kept.Keys.Where(b => !c.Wares.Contains(b)).ToList()) kept.Remove(gone); been.Add(c.Now); foreach (var o in life.List) if (o.Settled || o.Leaves) did.Add(o.Does); Apart(c, c.Now + " at " + n / 30);
                if (had && c.Has && c.Kind == kind) Assert.GreaterOrEqual(c.Shape, shape - 1e-9, "iron does not grow back"); if (c.Blows > blows) { Assert.Greater(c.Hot, .25, "cold iron is not beaten"); Assert.IsTrue(c.Beats); } if (c.Now == HouseLife.Ironsteps.Hang && c.Has) { Assert.IsTrue(c.Cold); Assert.AreEqual(4, c.Shape, 1e-6); kinds.Add(c.Kind); } hottest = Math.Max(hottest, c.Hot); Assert.That(c.Hot, Is.InRange(0, 1.05)); Assert.That(c.Lid, Is.InRange(.08, .46));
                void See(string name, double[] at, double most) { if (was.TryGetValue(name, out var b)) { double d = Far(at, b); if (d > most) worst += $"{name} {d:F3} at {c.Now} {c.T:F2}; "; } was[name] = (double[])at.Clone(); } if (c.Has) See("piece", c.Piece.At, .085); else was.Remove("piece"); See("tongs", c.Tongs1.At, .085); See("hammer", c.Hammer.At, .085); See("file", c.File.At, .11); See("wand", c.Wand.At, .06); See("magnet", c.Magnet, .30); See("shoe", c.Shoe.At, .12);
                foreach (var b in c.Wares) { var at = new[] { b.U, b.Y, b.W }; if (kept.TryGetValue(b, out var old)) leap = Math.Max(leap, Far(at, old)); kept[b] = at; }
                foreach (var o in life.List) if (life.Grasp(o, n / 30.0, out var r, out var l)) { hands++; foreach (var (h, side) in new[] { (r, -1), (l, 1) }) { double d = Math.Sqrt(Math.Pow(h.X - side * Grips.ARM_X, 2) + Math.Pow(h.Y - Grips.ARM_Y, 2) + h.Z * h.Z); Assert.LessOrEqual(d, Grips.REACH + 1e-3, o.Does); Assert.Greater(h.Z, -.02, o.Does + ": a hand behind"); } }
            }
            Assert.AreEqual("", worst.Length > 400 ? worst.Substring(0, 400) : worst); Assert.Less(leap, .06, "what hangs on the wall leaps"); Assert.AreEqual(3, kinds.Count, "each of the three"); Assert.Greater(c.Made, smiths == 2 ? 7 : 5); Assert.AreEqual(5, been.Count); Assert.Greater(hottest, .99); Assert.Greater(c.Blows, 60); Assert.Greater(c.Dips, 4); Assert.Greater(hands, 8000); if (smiths == 2) { Assert.Greater(c.Puffs, 40); Assert.Greater(c.Strokes, 20); }
            foreach (var s in new[] { "берёт новый прут", "греет железо в горне", "куёт подкову", "куёт флюгер", "куёт фонарь", "закаляет фонарь в воде", "вешает подкову на стену" }.Concat(smiths == 2 ? new[] { "раздувает мехи", "шлифует петлю напильником" } : new string[0]).Concat(children > 0 ? new[] { "собирает гвозди магнитом", "ссыпает гвозди в баночку", "начищает подкову до блеска" } : new string[0])) Assert.IsTrue(did.Contains(s), smiths + " without: " + s + " of " + string.Join(", ", did));
        }

        // where the tools really are: the hammer meets the iron on the anvil, the jaws hold it, the iron goes under water
        [Test]
        public void TheHammerMeetsTheIron()
        {
            var life = Open(2, 0, out var here); var c = life.Iron; int met = 0; double low = 9, high = 0, held = 0, deep = 9; for (int n = 0; n < 60 * 120; n++)
            {
                int blows = c.Blows; life.Update(1 / 60.0, here.Contains); Sell(c); if (c.Has && c.Now != HouseLife.Ironsteps.Take) held = Math.Max(held, Far(c.Tongs1.At, c.Piece.At)); if (c.Now == HouseLife.Ironsteps.Beat && c.T > 1) { var head = HouseLife.Along1(c.Hammer, Herds.HAMMERLONG); high = Math.Max(high, head[1]); if (c.Blows > blows) { met++; low = Math.Min(low, head[1]); Assert.That(head[1], Is.InRange(Rooms.ANVILY, Rooms.ANVILY + .050), "the blow lands"); Assert.Less(TerraMath.JsHypot(head[0] - Rooms.ANVILAT[0], head[2] - Rooms.ANVILAT[1]), .035); } }
                if (c.Now == HouseLife.Ironsteps.Dip && c.T > .8 && c.T < 2) deep = Math.Min(deep, HouseLife.Along1(c.Piece, .08)[1]);
            }
            Assert.Greater(met, 20); Assert.Greater(high, Rooms.ANVILY + .10, "it is raised"); Assert.Less(held, .05, "the tongs hold it"); Assert.Less(deep, Rooms.WATERY, "it goes into the water"); Assert.AreEqual(0, HouseLife.Raised(HouseLife.BEAT * .9999), .01); Assert.AreEqual(1, HouseLife.Raised(HouseLife.BEAT * .7), 1e-9);
        }

        // a full wall: the smith stirs the coals until somebody takes a thing away; two customers each take their own
        [Test]
        public void TheWallDoesNotRunOver()
        {
            var life = Open(2, 1, out var here, 4); var c = life.Iron; var did = new HashSet<string>(); for (int n = 0; n < 30 * 200; n++) { life.Update(1 / 30.0, here.Contains); foreach (var o in life.List) did.Add(o.Does); Assert.LessOrEqual(c.Wares.Count, Rooms.HOOKS); } Assert.IsTrue(did.Contains("поправляет угли в горне"), string.Join(", ", did)); Assert.AreEqual(Rooms.HOOKS, c.On(HouseLife.Rests.Shelf)); int made = c.Made; var kept = new Dictionary<HouseLife.Woven, double[]>(); double leap = 0;
            for (int k = 2; k < 4; k++) { var next = new Folk.Person(); here.Add(next); Assert.IsTrue(life.Enter(next, null, k, false).Buyer); } int least = Rooms.HOOKS; for (int n = 0; n < 30 * 120; n++) { life.Update(1 / 30.0, here.Contains); Apart(c, "sold"); least = Math.Min(least, c.On(HouseLife.Rests.Shelf)); foreach (var b in c.Wares) { var at = new[] { b.U, b.Y, b.W }; if (kept.TryGetValue(b, out var old)) leap = Math.Max(leap, Far(at, old)); kept[b] = at; } } Assert.Greater(c.Made, made, "there is room again"); Assert.Less(least, Rooms.HOOKS); Assert.Less(leap, .07, "what one has bought does not fly to the other"); Assert.AreEqual(2, life.List.Count(o => !o.Child), "both went out"); Assert.AreEqual(0, c.On(HouseLife.Rests.Sold));
        }

        [Test]
        public void NobodyWalksThroughTheFire()
        {
            double step = 0; var life = Open(3, 2, out var here, 5); int k1 = 3, sold = 0; var did = new HashSet<string>(); bool In(HouseLife.One o, double[] at, double hu, double hw) => Math.Abs(o.U - at[0]) < hu && Math.Abs(o.W - at[1]) < hw; for (int n = 0; n < 30 * 420; n++)
            {
                var was = life.List.Select(o => (o, o.U, o.W)).ToList(); life.Update(1 / 30.0, here.Contains); foreach (var (o, u, w) in was) step = Math.Max(step, TerraMath.JsHypot(o.U - u, o.W - w));
                foreach (var o in life.List)
                {
                    if (o.Settled || o.Leaves) did.Add(o.Does); double wide = o.Child ? .035 : .055; Assert.IsFalse(In(o, Rooms.FORGEAT, .125 + wide, .095 + wide), "in the forge: " + o.Does); Assert.Greater(TerraMath.JsHypot(o.U - Rooms.ANVILAT[0], o.W - Rooms.ANVILAT[1]), .075 + wide, "in the anvil: " + o.Does); Assert.Greater(TerraMath.JsHypot(o.U - Rooms.QUENCHAT[0], o.W - Rooms.QUENCHAT[1]), .045 + wide, "in the tub: " + o.Does); Assert.IsFalse(o.U > Rooms.BLASTAT[0] && o.U < Rooms.BLASTAT[0] + Rooms.BLASTLONG && Math.Abs(o.W - Rooms.BLASTAT[2]) < .07 + wide, "in the bellows: " + o.Does); Assert.IsFalse(o.U < Rooms.VICEAT[0] + .06 && o.W < .02 && !o.Child, "in the bench: " + o.Does);
                    if (o.Child) continue; foreach (var q in life.List) if (q != o && !q.Child && q.Settled && o.Settled) Assert.Greater(TerraMath.JsHypot(o.U - q.U, o.W - q.W), .15, o.Does + " and " + q.Does);
                }
                if (life.List.Count < 5) { sold++; here.RemoveAll(x => x is Folk.Person && life.List.TrueForAll(o => o.Who != x)); var f = new Folk.Person(); here.Add(f); var next = life.Enter(f, null, k1++, false); Assert.IsTrue(next.Buyer, "the smiths stay at their work, who comes in is a customer"); } Assert.AreEqual(2, life.Hands1);
            }
            Assert.Less(step, .06, "nobody leaps"); Assert.Greater(sold, 5); foreach (var s in new[] { "смотрит, как куют", "выбирает, что взять", "уносит обновку от кузнеца", "раздувает мехи" }) Assert.IsTrue(did.Contains(s), s + " of " + string.Join(", ", did));
        }

        // who is called away leaves nothing in the air: the iron lies in the coals or hangs on the wall, the tools are at their places
        [Test]
        public void TheWorkIsLeftInOrder()
        {
            foreach (HouseLife.Ironsteps at in Enum.GetValues(typeof(HouseLife.Ironsteps)))
            {
                var life = Open(2, 1, out var here, 3); var c = life.Iron; int n = 0; while (n++ < 30 * 200 && c.Now != at) life.Update(1 / 30.0, here.Contains); Assert.AreEqual(at, c.Now); for (n = 0; n < 15; n++) life.Update(1 / 30.0, here.Contains); here.Clear(); for (n = 0; n < 30 * 40 && life.List.Count > 0; n++) { life.Update(1 / 30.0, here.Contains); Assert.IsTrue(life.List.TrueForAll(o => o.Does == "выходит из кузницы"), life.List.Count == 0 ? "" : life.List[0].Does); }
                Assert.AreEqual(0, life.List.Count); for (n = 0; n < 300; n++) life.Update(1 / 30.0, here.Contains); Assert.AreEqual(0, c.On(HouseLife.Rests.Sold)); if (c.Has) { Assert.Less(TerraMath.JsHypot(c.Piece.At[0] - Rooms.FORGEAT[0], c.Piece.At[2] - Rooms.FORGEAT[1]), .12, at + ": the iron hangs in the air"); Assert.Less(c.Piece.At[1], Rooms.COALY + .03); } Assert.Less(c.Tongs1.At[1], Rooms.COALY + .03); Assert.Less(c.Hammer.At[1], Rooms.ANVILY + .03); Assert.Less(c.File.At[1], Rooms.FORGEBENCH + .02); Assert.Less(c.Wand.At[1], .01); Assert.Less(c.Shoe.At[1], Rooms.CRATEY + .02); Assert.Less(c.Fire, .5, "the coals burn low"); Apart(c, at + "");
                var f = new Folk.Person(); here.Add(f); life.Enter(f, null, 0, false); int was = c.Made; for (n = 0; n < 30 * 200 && c.Made < was + 1; n++) { life.Update(1 / 30.0, here.Contains); Sell(c); } Assert.Greater(c.Made, was, "whoever comes next goes on: " + at);
            }
        }

        // «Заказать»: what the player asks for is forged, one after another; it was asked for before he came: some of it hangs there
        [Test]
        public void WhatIsAskedForIsForged([Values(1, 2, 3)] int wish)
        {
            var of = Orders.Of(Rooms.Sample(Rooms.IRONWORKS)); Assert.AreEqual(4, of.Names.Length); Assert.AreEqual(4, of.Now.Length); Assert.AreEqual(4, of.Says.Distinct().Count()); Assert.IsNull(of.Colours);
            var life = Open(2, 0, out var here, 6); var c = life.Iron; for (int n = 0; n < 60; n++) life.Update(1 / 30.0, here.Contains); life.Order(wish); int from = c.Made; var seen = new HashSet<HouseLife.Woven>(c.Wares); int fresh = 0; for (int n = 0; n < 30 * 260; n++) { life.Update(1 / 30.0, here.Contains); Sell(c); foreach (var b in c.Wares) if (seen.Add(b) && c.Made > from + 1) { fresh++; Assert.AreEqual(wish - 1, b.Dye); } } Assert.Greater(fresh, 3);
            Assert.GreaterOrEqual(Open(1, 0, out _, 7, wish).Iron.Wares.Count(b => b.Dye == wish - 1), 2);
        }

        [Test]
        public void ItIsHeard()
        {
            var life = Open(2, 1, out var here); int tones = 0, hisses = 0; var h = new Homely { Tone = (f, d, v, t, to, w) => { tones++; Assert.Less(v, .02); }, Rustle = (f, to, d, v, q) => { hisses++; Assert.Less(v, .03); } }; for (int n = 0; n < 30 * 120; n++) { life.Update(1 / 30.0, here.Contains); h.Update(1 / 30.0, life); } Assert.Greater(h.Rings, 25, "the hammer"); Assert.Greater(h.Breaths, 12, "the bellows"); Assert.Greater(h.Hisses, 1, "the water"); Assert.Greater(h.Rasps, 6, "the file"); Assert.Greater(tones, 40); Assert.Greater(hisses, 25);
        }

        // the awning and the sign go, the anvil and the grindstone of the yard stay
        [Test]
        public void TheYardKeepsItsGrindstone()
        {
            var p = Rooms.Sample(Rooms.IRONWORKS); var xyz = new List<float>(); void Tri(double u, double y, double w, double tall) { foreach (double q in new[] { u, y + p.Floor, w, u + .02, y + p.Floor, w, u, y + tall + p.Floor, w }) xyz.Add((float)q); } Tri(-.2, .60, p.W0 + .1, .3); Tri(.3, 0, p.W1 + Rooms.SMITHYARD + .1, .3); Tri(-.2, .50, p.W1 - .05, .2); Tri(-.2, .01, p.W1 - .2, .02);
            CollectionAssert.AreEqual(new[] { true, false, true, false }, Rooms.Posts(xyz.ToArray(), Enumerable.Range(0, 12).ToArray(), p, 0));
        }

        [Test]
        public void TheCardIsShortEnough()
        {
            var life = Open(3, 1, out var here); for (int n = 0; n < 30 * 300; n++) { life.Update(1 / 30.0, here.Contains); if (life.List.Count < 4) { here.RemoveAll(x => x is Folk.Person && life.List.TrueForAll(o => o.Who != x)); var f = new Folk.Person(); here.Add(f); life.Enter(f, null, 2, false); } Assert.Less(life.Words().Length, 170, life.Words()); }
            life = Open(1, 0, out here); life.Update(1 / 30.0, here.Contains); StringAssert.EndsWith("спит на сундуке в тепле", life.Words()); Assert.AreEqual(4, Rooms.IRONSIGHTS.Length);
        }
    }
}
