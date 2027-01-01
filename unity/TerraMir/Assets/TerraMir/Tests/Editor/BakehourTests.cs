using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U1242: a loaf of one's own in the bakery (Core/Ownbread, Core/Bakehour) and what the bakers do meanwhile (HouseLife.Host in Core/Bakers)
    public class BakehourTests
    {
        const double DT = 1 / 30.0; readonly Building bakery = new Building { T = "bakery", I = 18, J = 13, Done = true, Prog = 1, Lvl = 1 };
        Bakehour Kneaded() { var h = new Bakehour(); h.Begin(bakery); Knead(h); return h; }
        static void Knead(Bakehour h) { for (int k = 0; k < 500 && h.St == Bakehour.Stage.Knead; k++) { h.Stroke(k % 2 == 0 ? .02 : -.02, .004); h.Update(DT); } Assert.AreEqual(Bakehour.Stage.Deck, h.St); }
        static void Lay(Bakehour h, Ownbread.Bit what, double r, double a) { h.Bit = what; h.Touch(r, a); Assert.NotNull(h.Held); Assert.IsTrue(h.Lift()); }
        static void Till(Bakehour h, Func<bool> done, double most) { for (double t = 0; t < most && !done(); t += DT) h.Update(DT); Assert.IsTrue(done(), h.St + " " + h.Tells()); }

        [Test]
        public void ARoundIsWholeWhereverTheFingerIs()
        {
            foreach (Ownbread.Base kind in Enum.GetValues(typeof(Ownbread.Base))) foreach (Ownbread.Bit what in Enum.GetValues(typeof(Ownbread.Bit)))
            {
                var b = new Ownbread { Kind = kind }; int most = 0, before = 0; for (double r = 0; r < .08; r += .002)
                {
                    var o = b.Laid(what, r, 1); if (o.N == 1) { Assert.AreEqual(0, o.R); Assert.AreNotEqual(Ownbread.Base.Kalach, kind, "the kalach has a hole in the middle"); continue; }
                    Assert.GreaterOrEqual(o.N, 4); Assert.GreaterOrEqual(o.N, before, "fewer of them farther out"); before = o.N; most = Math.Max(most, o.N); Assert.LessOrEqual(o.R, .0530); double gap = 2 * Math.PI * o.R / o.N; Assert.Greater(gap, .006, $"{kind} {what} at {r}: {o.N} of them"); var m = new double[16]; for (int k = 0; k < o.N; k++) { b.Stand(o, k, m); Assert.Less(Math.Sqrt(m[12] * m[12] + m[14] * m[14]), Ownbread.WIDE + .002); Assert.That(m[13], Is.InRange(.008, b.High)); Assert.Greater(m[5], .4, "it lies on the loaf, not on its side"); for (int q = 0; q < 12; q += 4) Assert.AreEqual(1, m[q] * m[q] + m[q + 1] * m[q + 1] + m[q + 2] * m[q + 2], 1e-6); }
                }
                Assert.Greater(most, 4, kind + " " + what);
            }
        }

        // a second round falls in with the first when the finger is near enough, and lies higher where it covers it
        [Test]
        public void RoundsFallInWithEachOther()
        {
            var b = new Ownbread(); b.Put(b.Laid(Ownbread.Bit.Leaf, .046, .30)); var first = b.Rounds[0]; double step = 2 * Math.PI / first.N; var near = b.Laid(Ownbread.Bit.Leaf, .046, .30 + step * .06); Assert.AreEqual(0, Math.IEEERemainder(near.A - first.A, step), 1e-9); var free = b.Laid(Ownbread.Bit.Leaf, .046, .30 + step * .30); Assert.AreEqual(.30 + step * .30, free.A, 1e-9);
            double[] low = new double[16], high = new double[16]; new Ownbread().Stand(near, 0, low); b.Stand(near, 0, high); Assert.Greater(high[13], low[13] + .001); for (int k = 0; k < Ownbread.MOST + 3; k++) b.Put(b.Laid(Ownbread.Bit.Flower, .02, k)); Assert.AreEqual(Ownbread.MOST, b.Rounds.Count); Assert.IsFalse(b.Put(near)); Assert.IsFalse(new Ownbread().Put(null));
        }

        [Test]
        public void ItIsNamedAfterWhatLiesOnIt()
        {
            var said = new HashSet<string>(); var b = new Ownbread(); Assert.AreEqual("Каравай", b.Name); foreach (Ownbread.Base kind in Enum.GetValues(typeof(Ownbread.Base))) foreach (Ownbread.Bit one in Enum.GetValues(typeof(Ownbread.Bit))) foreach (Ownbread.Bit two in Enum.GetValues(typeof(Ownbread.Bit)))
            {
                b = new Ownbread { Kind = kind }; b.Put(b.Laid(one, .034, 0)); b.Put(b.Laid(two, .046, 0)); said.Add(b.Name); Assert.LessOrEqual(b.Name.Length, 34, b.Name); StringAssert.StartsWith(Ownbread.BASENAMES[(int)kind], b.Name); Assert.IsFalse(b.Name.Contains("  ") || b.Name.EndsWith(" ") || b.Name.EndsWith(" и"), b.Name);
            }
            Assert.Greater(said.Count, 120); b = new Ownbread { Kind = Ownbread.Base.Pie }; Assert.AreEqual("Пирог с ягодами", b.Name); Assert.AreEqual(4, new[] { 0, .5, 1, 1.3 }.Select(x => new Ownbread { Baked = x }.Crust).Distinct().Count());
        }

        [Test]
        public void ItIsKeptAsItWas()
        {
            var h = new Bakehour(); h.Begin(bakery); for (int n = 0; n < Bakehour.KEPT + 3; n++)
            {
                Knead(h); Assert.AreEqual((Ownbread.Base)(n % 3), h.Now.Kind, "another one each time"); Lay(h, (Ownbread.Bit)(n % Ownbread.BITS), .030, n); Lay(h, Ownbread.Bit.Ear, .047, .2); Assert.IsTrue(h.Bake()); Till(h, () => h.Now.Baked >= .3 + n * .05, 40); Assert.IsTrue(h.Take()); Till(h, () => h.St == Bakehour.Stage.Done, 4); Assert.AreEqual(n + 1, h.Ever); Assert.IsTrue(h.Again());
            }
            Assert.AreEqual(Bakehour.KEPT, h.Made.Count); Assert.AreEqual(3, h.Made[0].Nth); var c = new Bakehour(); c.Read(h.Saved); Assert.AreEqual(h.Saved, c.Saved); Assert.AreEqual(h.Ever, c.Ever); for (int k = 0; k < h.Made.Count; k++) { Assert.AreEqual(h.Made[k].Name, c.Made[k].Name); Assert.AreEqual(h.Made[k].Nth, c.Made[k].Nth); Assert.AreEqual(h.Made[k].Done, c.Made[k].Done); Assert.AreEqual(h.Made[k].Rounds.Count, c.Made[k].Rounds.Count); }
            foreach (string junk in new[] { null, "", "x", "3;9,9", "1;0,50,77.1.1.1:0", "2;0", ";;;" }) { c.Read(junk); Assert.AreEqual(0, c.Made.Count, junk); } Assert.Less(h.Saved.Length, 900);
        }

        [Test]
        public void FromTheDoughToTheTable()
        {
            var h = new Bakehour(); Assert.IsFalse(h.On); h.Begin(bakery); Assert.IsTrue(h.On); Assert.IsFalse(h.Bake(), "the dough is not ready"); var told = new HashSet<string> { h.Tells() }; double was = 0; int strokes = 0; while (h.St == Bakehour.Stage.Knead && strokes++ < 1000) { h.Stroke(.015, 0); Assert.Greater(h.Kneaded, was); was = h.Kneaded; h.Update(DT); told.Add(h.Tells()); Assert.That(h.Press, Is.InRange(0, 1)); } Assert.That(strokes, Is.InRange(40, 140), "some strokes of the finger");
            Assert.Less(h.Risen, .2); Till(h, () => h.Since > Bakehour.RISES, 3); Assert.AreEqual(1, h.Risen, 1e-6); Lay(h, Ownbread.Bit.Plait, .05, 0); Lay(h, Ownbread.Bit.Rose, 0, 0); int shape = h.Shape; Assert.IsTrue(h.Undo()); Assert.Greater(h.Shape, shape); Assert.AreEqual(1, h.Now.Rounds.Count); h.Touch(.03, 1); h.Drop(); Assert.IsFalse(h.Lift()); Assert.AreEqual(1, h.Now.Rounds.Count); told.Add(h.Tells());
            h.Touch(.03, 1); var at = h.Place(); Assert.IsTrue(h.Bake(), "what the finger holds goes with it"); Assert.AreEqual(2, h.Now.Rounds.Count); Assert.IsFalse(h.Take(), "it is not in the oven yet"); double leap = 0; var last = h.Place(); bool took = false; for (double t = 0; t < 40 && h.St == Bakehour.Stage.Oven; t += DT) { told.Add(h.Tells()); if (!took && h.Now.Baked >= 1) { Assert.AreEqual(0, 1 - h.Slide, 1e-9); took = h.Take(); } h.Update(DT); if (h.St != Bakehour.Stage.Oven) break; var p = h.Place(); leap = Math.Max(leap, Math.Sqrt(Math.Pow(p[0] - last[0], 2) + Math.Pow(p[1] - last[1], 2) + Math.Pow(p[2] - last[2], 2))); last = p; }
            Assert.Less(leap, .03, "it slides on the peel"); Assert.AreEqual(Bakehour.Stage.Done, h.St); Assert.AreEqual(2, h.Now.Done); Assert.IsFalse(h.Late); StringAssert.StartsWith("Ваш первый хлеб!", h.Tells()); CollectionAssert.AreEqual(at, h.Place()); told.Add(h.Tells()); Assert.GreaterOrEqual(told.Count, 9); foreach (string s in told) { Assert.LessOrEqual(s.Length, 62, s); Assert.IsFalse(s.EndsWith("."), s); }
        }

        // whoever forgets it has the baker, whoever goes away finds it on the shelf
        [Test]
        public void NothingBurns()
        {
            var h = Kneaded(); h.Bake(); Till(h, () => h.St == Bakehour.Stage.Done, 60); Assert.IsTrue(h.Late); Assert.AreEqual(3, h.Now.Done); Assert.Less(h.Now.Baked, Ownbread.BURNT); Assert.AreEqual(1, h.Made.Count);
            h.Again(); Assert.IsFalse(h.Late); Knead(h); h.Bake(); Till(h, () => h.Ready, 10); h.End(); Assert.IsFalse(h.On); Assert.AreEqual(2, h.Made.Count); Assert.AreEqual(2, h.Made[1].Done, "the baker took it out when it was brown"); h.Begin(bakery); Knead(h); h.End(); Assert.AreEqual(2, h.Made.Count, "dough is not bread"); Assert.AreEqual("", h.Headline); Assert.AreEqual("", h.Tells());
        }

        [Test]
        public void AnotherBaseKeepsWhatFits()
        {
            var h = Kneaded(); h.Base(Ownbread.Base.Loaf); Lay(h, Ownbread.Bit.Leaf, .046, 0); Lay(h, Ownbread.Bit.Flower, .012, 0); Lay(h, Ownbread.Bit.Rose, 0, 0); h.Base(Ownbread.Base.Kalach); Assert.AreEqual(1, h.Now.Rounds.Count, "there is a hole in the middle"); Assert.IsTrue(h.Now.Rounds.All(o => Math.Abs(o.R - Ownbread.CROWN) < .0106)); h.Base(Ownbread.Base.Pie); Assert.AreEqual(1, h.Now.Rounds.Count); while (!h.Full) Lay(h, Ownbread.Bit.Ear, .03, 0); h.Touch(.02, 0); Assert.IsNull(h.Held); Assert.AreEqual("Весь в узорах. Пора в печь!", h.Tells());
        }

        // ---- the models
        [Test]
        public void TheLoafStandsOnTheTable()
        {
            foreach (Ownbread.Base kind in Enum.GetValues(typeof(Ownbread.Base))) foreach (double baked in new[] { 0, 1, 1.36 })
            {
                var b = new Ownbread { Kind = kind }; b.Put(b.Laid(Ownbread.Bit.Plait, .047, 0)); b.Put(b.Laid(Ownbread.Bit.Bird, .034, .2)); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Herds.Ownloaf(new Sculpt(pos, nor, col, tri), b, baked); double low = 9, high = -9, wide = 0; for (int k = 0; k < pos.Count; k += 3) { low = Math.Min(low, pos[k + 1]); high = Math.Max(high, pos[k + 1]); wide = Math.Max(wide, TerraMath.JsHypot(pos[k], pos[k + 2])); }
                Assert.AreEqual(0, low, .003, kind.ToString()); Assert.Less(high, b.High + .012); Assert.Less(wide, .075); Assert.Less(tri.Count / 3, 60000); Assert.IsTrue(col.TrueForAll(v => v >= 0 && v <= 1)); double light = col.Average(); Assert.That(light, baked < .5 ? Is.GreaterThan(.55) : Is.LessThan(.52), $"{kind} {baked}: raw dough is light, baked bread is brown");
            }
            Assert.AreEqual(1, Herds.Names.Count(q => q == "own_bk_cloth")); for (int k = 0; k < 3; k++) { Assert.IsTrue(Herds.Names.Contains("own_bk_base_" + k)); Assert.IsTrue(Herds.Names.Contains("own_bk_loaf_" + k)); }
        }

        // ---- the bakers: they help, the oven is free, nobody steps between the eye and the table, and afterwards they go on
        [Test]
        public void TheBakersMakeRoom()
        {
            foreach (int seed in new[] { 3, 8, 21 })
            {
                var life = new HouseLife(Rooms.Sample(Rooms.BAKERY), seed); var here = new List<object>(); for (int k = 0; k < 3; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < 2; k++) { var kid = new Kids.Kid { K = k, Ok = true }; here.Add(kid); life.Enter(null, kid, k, true); } void Goes(double seconds, Action each = null) { for (double t = 0; t < seconds; t += DT) { life.Update(DT, here.Contains); each?.Invoke(); } }
                Goes(20 + seed * 3); var c = life.Bakes; int bread = c.Loaves.Count; var h = new Bakehour(); life.Host(h); Assert.AreEqual(0, c.Guest, "not before it begins"); h.Begin(bakery); life.Host(h); Assert.AreEqual(1, c.Guest); foreach (var at in new[] { HouseLife.Lies.Peel, HouseLife.Lies.Oven, HouseLife.Lies.Held }) Assert.AreEqual(0, c.On(at), at.ToString()); foreach (var b in c.Loaves) foreach (var q in c.Loaves) if (b != q) Assert.IsFalse(b.At == q.At && b.Slot == q.Slot, "two in one place"); Goes(14); var said = new HashSet<string>();
                void See() { life.Host(h); foreach (var o in life.List) { if (!o.Settled) continue; said.Add(o.Does); if (o.Child) Assert.AreNotEqual("рисует пальцем по муке", o.Does); if (o.Buyer) Assert.Greater(TerraMath.JsHypot(o.U - Rooms.OWNBREAD[0], o.W - Rooms.OWNBREAD[2]), .25, o.Does); } Assert.AreEqual(0, c.On(HouseLife.Lies.Oven)); }
                Goes(4, See); Knead(h); Goes(5, () => { h.Update(DT); See(); }); h.Bake(); double leap = 0; for (double t = 0; t < 40 && h.St == Bakehour.Stage.Oven; t += DT) { h.Update(DT); if (h.Ready && h.Now.Baked > 1) h.Take(); double was = c.Peel; Goes(DT * .9, See); leap = Math.Max(leap, Math.Abs(c.Peel - was)); } Assert.AreEqual(Bakehour.Stage.Done, h.St); Goes(3, See); foreach (string s in new[] { "месит тесто вместе с вами", "смотрит, как вы печёте", "держит лопату с вашим хлебом", "следит за вашим хлебом" }) Assert.IsTrue(said.Contains(s), $"{seed} without: {s} of {string.Join(", ", said)}"); Assert.Less(leap, .2);
                h.End(); life.Host(h); Assert.AreEqual(0, c.Guest); int made = c.Out; var been = new HashSet<HouseLife.Batch>(); Goes(150, () => been.Add(c.Now)); Assert.Greater(c.Out, made, "they bake again"); Assert.GreaterOrEqual(been.Count, 5); Assert.IsFalse(life.List.Exists(o => o.Does != null && o.Does.Contains("ваш")), "nobody speaks of it any more");
            }
        }

        [Test]
        public void ItIsOffered()
        {
            var r = new SceneRig(); var free = new Freetime(r.sites); Assert.AreNotEqual(Freetime.Way.Go, free.Of(Freetime.What.Bake).Way); r.sites.List.Add(bakery); r.sites.IndexBuildings(); Assert.AreEqual(Freetime.Way.Go, free.Of(Freetime.What.Bake).Way); Assert.AreEqual("bakery", Freetime.Kind(Freetime.What.Bake)); Assert.AreEqual(Herds.TOYS.Length - 1, (int)Freetime.What.Bake, "kept as bits: new ones only at the end");
            var news = Updates.Rows.Single(q => q.To == Updates.Go.Bake); Assert.LessOrEqual(news.Act.Length, 9); StringAssert.EndsWith(".", news.Words);
        }
    }
}
