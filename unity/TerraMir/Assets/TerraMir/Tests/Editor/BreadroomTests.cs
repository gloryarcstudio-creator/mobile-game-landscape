// The bakery from within (step U1196): the oven is open towards the room, loaves go round from the dough to the shelves without a leap and never two in one place, a customer takes one away, and the hands reach what they do.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class BreadroomTests
    {
        static Sculpt Fresh(out List<double> pos, out List<double> nor, out List<double> col, out List<int> tri) { pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); return new Sculpt(pos, nor, col, tri); }

        [Test]
        public void AllOfItStandsBetweenTheWalls()
        {
            var p = Rooms.Sample(Rooms.BAKERY); Assert.IsTrue(p.Bakes && !p.Lived && !p.Round && !p.Class && !p.Tap && !p.Tower); int all = 0;
            foreach (var (name, make) in new (string, Action<Sculpt>)[] { ("floor", m => Herds.Roomfloor(m, p)), ("walls", m => { for (int side = 0; side < 4; side++) Herds.Roomwall(m, p, side); }), ("things", m => Herds.Roomthings(m, p)), ("board", Herds.Breadboard), ("peel", Herds.Bakepeel), ("dough", Herds.Breaddough), ("bun", Herds.Warmbun), ("loaf", m => Herds.Breadloaf(m, 0, 0)), ("long loaf", m => Herds.Breadloaf(m, 1, 2)) })
            {
                make(Fresh(out var pos, out var nor, out var col, out var tri)); Assert.Greater(tri.Count, 0, name); all += tri.Count / 3; Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), name); int n = pos.Count / 3; Assert.IsTrue(tri.TrueForAll(q => q >= 0 && q < n), name);
                if (name == "things") for (int k = 0; k < pos.Count; k += 3) { Assert.That(pos[k], Is.InRange(-p.A - .012, p.A + .012), $"through a side wall at {pos[k + 1]:F3}, {pos[k + 2]:F3}"); Assert.That(pos[k + 2], Is.InRange(-p.B - .018, p.B + .018), $"through a wall at {pos[k]:F3}, {pos[k + 1]:F3}"); Assert.That(pos[k + 1], Is.InRange(-.012, Rooms.TALL + .010), name); }
            }
            Assert.Less(all, 110000);
        }

        // towards the room only a rim of the dome stands, behind the fire it rises to the flue; the loaves lie on the open hearth
        [Test]
        public void TheOvenIsOpenTowardsTheRoom()
        {
            Herds.Roomthings(Fresh(out var pos, out _, out _, out _), Rooms.Sample(Rooms.BAKERY)); double before = 0, behind = 0; for (int k = 0; k < pos.Count; k += 3)
            {
                double du = pos[k] - Rooms.OVENAT[0], dw = pos[k + 2] - Rooms.OVENAT[1], d = du * Rooms.OVENWAY[0] + dw * Rooms.OVENWAY[1], a = du * Rooms.OVENWAY[1] - dw * Rooms.OVENWAY[0], r = TerraMath.JsHypot(d, a); if (r > Rooms.DOMER + .01) continue; if (d > .02 && r < .150) before = Math.Max(before, pos[k + 1]); if (d < -.05) behind = Math.Max(behind, pos[k + 1]);
            }
            Assert.Less(before, Rooms.HEARTHAT + .050); Assert.Greater(behind, .40); for (int k = 0; k < Rooms.BATCH; k++) { var s = Rooms.Bakeslot(k); Assert.Less(TerraMath.JsHypot(s[0] - Rooms.OVENAT[0], s[2] - Rooms.OVENAT[1]), Rooms.DOMER - .06); for (int q = 0; q < k; q++) { var t = Rooms.Bakeslot(q); Assert.Greater(TerraMath.JsHypot(s[0] - t[0], s[2] - t[2]), .06, "the loaves lie apart"); } }
        }

        static HouseLife Open(int grown, int children, out List<object> here, int seed = 1196)
        {
            var life = new HouseLife(Rooms.Sample(Rooms.BAKERY), seed); here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < children; k++) { var h = new Kids.Kid { K = k, Ok = true }; here.Add(h); life.Enter(null, h, k, true); } return life;
        }

        [Test]
        public void TheBreadGoesFromTheDoughToTheShelves()
        {
            foreach (int bakers in new[] { 2, 1 })
            {
                var life = Open(bakers, 0, out var here, 7 + bakers); var c = life.Bakes; Assert.IsNotNull(life.Cat); Assert.AreEqual(bakers, life.Hands1); var did = new HashSet<string>(); var been = new HashSet<HouseLife.Batch>(); double leap = 0, board = 0; var kept = new Dictionary<HouseLife.Bread, (double U, double Y, double W, int Look)>(); int hands = 0; string worst = ""; double bu = c.BoardU, bw = c.BoardW, by = c.BoardY;
                for (int n = 0; n < 30 * 330; n++)
                {
                    life.Update(1 / 30.0, here.Contains); been.Add(c.Now); foreach (var o in life.List) if (o.Settled) did.Add(o.Does);
                    foreach (var b in c.Loaves)
                    {
                        if (kept.TryGetValue(b, out var was)) { double by1 = Math.Sqrt(Math.Pow(b.U - was.U, 2) + Math.Pow(b.Y - was.Y, 2) + Math.Pow(b.W - was.W, 2)); if (by1 > leap) { leap = by1; worst = $"{b.At} {c.Now} {c.T:F2}"; } Assert.GreaterOrEqual(b.Look, was.Look, "bread does not turn raw again"); } kept[b] = (b.U, b.Y, b.W, b.Look);
                        if (b.At == HouseLife.Lies.Rack || b.At == HouseLife.Lies.Basket) Assert.AreEqual(2, b.Look, "only brown bread is laid out"); foreach (var q in c.Loaves) if (q != b && q.At == b.At && b.At != HouseLife.Lies.Held && q.Slot == b.Slot) Assert.Fail($"two in one place: {b.At} {b.Slot} at {n / 30}, {c.Now}");
                    }
                    board = Math.Max(board, Math.Sqrt(Math.Pow(c.BoardU - bu, 2) + Math.Pow(c.BoardY - by, 2) + Math.Pow(c.BoardW - bw, 2))); bu = c.BoardU; by = c.BoardY; bw = c.BoardW;
                    foreach (var o in life.List) if (life.Grasp(o, n / 30.0, out var r, out var l)) { hands++; foreach (var (h, side) in new[] { (r, -1), (l, 1) }) { double d = Math.Sqrt(Math.Pow(h.X - side * Grips.ARM_X, 2) + Math.Pow(h.Y - Grips.ARM_Y, 2) + h.Z * h.Z); Assert.LessOrEqual(d, Grips.REACH + 1e-6, o.Does); Assert.Greater(h.Z, -.02, o.Does + ": a hand behind"); } }
                }
                Assert.Less(leap, .06, "a loaf leaps: " + worst); Assert.Less(board, .06, "the board leaps"); Assert.AreEqual(7, been.Count, string.Join(" ", been)); Assert.GreaterOrEqual(c.Out, bakers == 2 ? 9 : 6); Assert.Greater(hands, 4000); Assert.Greater(c.Sold, 0, "the basket is taken to the tables");
                foreach (var s in new[] { "месит тесто", "лепит каравай", "сажает хлеб в печь", "следит за печью", "достаёт хлеб из печи", "выкладывает хлеб на полку" }) Assert.IsTrue(did.Contains(s), bakers + " without: " + s + " of " + string.Join(", ", did)); Assert.IsTrue(did.Contains("замешивает новое тесто"));
            }
        }

        [Test]
        public void NobodyWalksThroughTheTableOrTheOven()
        {
            double step = 0; var life = Open(3, 2, out var here, 5); int k1 = 3, sold = 0; var did = new HashSet<string>(); for (int n = 0; n < 30 * 420; n++)
            {
                var was = life.List.Select(o => (o, o.U, o.W)).ToList(); life.Update(1 / 30.0, here.Contains); foreach (var (o, u, w) in was) step = Math.Max(step, TerraMath.JsHypot(o.U - u, o.W - w));
                foreach (var o in life.List)
                {
                    if (o.Settled) did.Add(o.Does); if (o.Leaves) did.Add(o.Does); Assert.IsFalse(Math.Abs(o.U - Rooms.KNEADS[0]) < Rooms.KNEADU - .01 && Math.Abs(o.W - Rooms.KNEADS[1]) < Rooms.KNEADW - .01, "in the table: " + o.Does); if (o.Lift < .01) Assert.Greater(TerraMath.JsHypot(o.U - Rooms.OVENAT[0], o.W - Rooms.OVENAT[1]), Rooms.DOMER + .03, "in the oven: " + o.Does);
                    if (o.Child) continue; foreach (var q in life.List) if (q != o && !q.Child && q.Settled && o.Settled) Assert.Greater(TerraMath.JsHypot(o.U - q.U, o.W - q.W), .16, o.Does + " and " + q.Does);
                }
                if (life.List.Count < 5) { sold++; here.RemoveAll(x => x is Folk.Person && life.List.TrueForAll(o => o.Who != x)); var f = new Folk.Person(); here.Add(f); var next = life.Enter(f, null, k1++, false); Assert.IsTrue(next.Buyer, "the bakers stay at their work, who comes in is a customer"); }
                Assert.AreEqual(2, life.Hands1); Assert.LessOrEqual(life.Bakes.On(HouseLife.Lies.Held), 1);
            }
            Assert.Less(step, .06, "nobody leaps"); Assert.Greater(sold, 5); foreach (var s in new[] { "выбирает хлеб", "берёт тёплый каравай", "платит за хлеб", "уносит тёплый хлеб", "ест тёплую булочку", "рисует пальцем по муке" }) Assert.IsTrue(did.Contains(s), s + " of " + string.Join(", ", did));
        }

        // who is called away leaves the board, the peel and the bread where they belong, whatever they were at
        [Test]
        public void TheWorkIsLeftInOrder()
        {
            var seen = new HashSet<HouseLife.Batch>(); foreach (HouseLife.Batch at in Enum.GetValues(typeof(HouseLife.Batch)))
            {
                var life = Open(2, 0, out var here, 3); var c = life.Bakes; int n = 0; while (n++ < 30 * 200 && !(c.Now == at && (at != HouseLife.Batch.Load && at != HouseLife.Batch.Unload || c.On(HouseLife.Lies.Peel) > 0))) life.Update(1 / 30.0, here.Contains); Assert.AreEqual(at, c.Now); seen.Add(at); here.Clear(); for (n = 0; n < 30 * 40 && life.List.Count > 0; n++) { life.Update(1 / 30.0, here.Contains); Assert.IsTrue(life.List.TrueForAll(o => o.Does == "выходит из пекарни")); }
                Assert.AreEqual(0, life.List.Count); for (n = 0; n < 60; n++) life.Update(1 / 30.0, here.Contains); Assert.AreEqual(0, c.Carried); Assert.AreEqual(0, c.Peel); Assert.AreEqual(Rooms.BOARDAT[0], c.BoardU, 1e-9); Assert.AreEqual(0, c.On(HouseLife.Lies.Peel) + c.On(HouseLife.Lies.Held)); foreach (var b in c.Loaves) foreach (var q in c.Loaves) if (b != q) Assert.IsFalse(b.At == q.At && b.Slot == q.Slot, at + ": two in one place");
                var f = new Folk.Person(); here.Add(f); life.Enter(f, null, 0, false); int was = c.Out; for (n = 0; n < 30 * 150 && c.Out < was + 3; n++) life.Update(1 / 30.0, here.Contains); Assert.GreaterOrEqual(c.Out, was + 3, "whoever comes next goes on: " + at);
            }
            Assert.AreEqual(7, seen.Count);
        }

        [Test]
        public void ItIsHeard()
        {
            var life = Open(3, 1, out var here); int tones = 0, hisses = 0; var h = new Homely { Tone = (f, d, v, t, to, w) => { tones++; Assert.Less(v, .02); }, Rustle = (f, to, d, v, q) => { hisses++; Assert.Less(v, .03); } }; for (int n = 0; n < 30 * 200; n++) { life.Update(1 / 30.0, here.Contains); h.Update(1 / 30.0, life); } Assert.Greater(h.Thumps, 60); Assert.Greater(h.Slides, 8); Assert.Greater(h.Knocks, 10); Assert.Greater(h.Crackles, 100, "the fire"); Assert.Greater(tones, 60); Assert.Greater(hisses, 100);
        }

        // the dome without and the roof go away as wholes, what stands in the yard stays
        [Test]
        public void TheOutsideOfTheHouseMakesRoom()
        {
            var p = Rooms.Sample(Rooms.BAKERY); var xyz = new List<float>(); void Tri(double u, double y, double w, double tall) { foreach (double q in new[] { u, y + p.Floor, w, u + .02, y + p.Floor, w, u, y + tall + p.Floor, w }) xyz.Add((float)q); } Tri(p.U1 + Rooms.OUTDOME + .05, 0, 0, .3); Tri(0, .60, -p.W1, .3); Tri(-.2, 0, p.W1 + Rooms.BREADYARD + .1, .9); Tri(0, .1, p.W1 - .01, .1);
            CollectionAssert.AreEqual(new[] { true, true, false, false }, Rooms.Posts(xyz.ToArray(), Enumerable.Range(0, 12).ToArray(), p, 0));
        }

        [Test]
        public void TheCardIsShortEnough()
        {
            var life = Open(3, 1, out var here); for (int n = 0; n < 30 * 300; n++) { life.Update(1 / 30.0, here.Contains); if (life.List.Count < 4) { here.RemoveAll(x => x is Folk.Person && life.List.TrueForAll(o => o.Who != x)); var f = new Folk.Person(); here.Add(f); life.Enter(f, null, 2, false); } Assert.Less(life.Words().Length, 170, life.Words()); }
            life = Open(1, 0, out here); life.Update(1 / 30.0, here.Contains); StringAssert.EndsWith("спит на мешке с мукой", life.Words()); Assert.AreEqual(3, Rooms.BREADSIGHTS.Length);
        }
    }
}
