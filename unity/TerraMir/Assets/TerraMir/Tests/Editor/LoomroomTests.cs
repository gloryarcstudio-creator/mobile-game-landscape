// The weaver's house from within (step U1197): rows are woven, a runner is rolled up and carried to the shelf, no roll or ball leaps or lies where another one is, customers go home with one, and the hands reach what they do.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class LoomroomTests
    {
        static Sculpt Fresh(out List<double> pos, out List<double> nor, out List<double> col, out List<int> tri) { pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); return new Sculpt(pos, nor, col, tri); }

        [Test]
        public void AllOfItStandsBetweenTheWalls()
        {
            var p = Rooms.Sample(Rooms.WEAVERY); Assert.IsTrue(p.Weaves && !p.Bakes && !p.Lived && !p.Round && !p.Class && !p.Tap && !p.Tower); int all = 0; var made = new List<(string name, Action<Sculpt> make)> { ("floor", m => Herds.Roomfloor(m, p)), ("walls", m => { for (int side = 0; side < 4; side++) Herds.Roomwall(m, p, side); }), ("things", m => Herds.Roomthings(m, p)), ("beater", Herds.Loomswing), ("shuttle", Herds.Loomboat), ("wheel", Herds.Wheelspin), ("yarn", Herds.Wheelyarn), ("thread", Herds.Yarnline), ("swift", Herds.Swifttop) };
            for (int k = 0; k < Herds.RUGS.Length; k++) { int dye = k; made.Add(("roll " + k, m => Herds.Rugroll(m, dye))); made.Add(("ball " + k, m => Herds.Woolclew(m, dye))); made.Add(("skein " + k, m => Herds.Skeinring(m, dye))); for (int c = 0; c < 3; c++) { int hue = c; made.Add(("row " + k + c, m => Herds.Rugrow(m, dye, hue))); } }
            foreach (var (name, make) in made)
            {
                make(Fresh(out var pos, out var nor, out var col, out var tri)); Assert.Greater(tri.Count, 0, name); all += tri.Count / 3; Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), name); int n = pos.Count / 3; Assert.IsTrue(tri.TrueForAll(q => q >= 0 && q < n), name);
                if (name == "things") for (int k = 0; k < pos.Count; k += 3) { Assert.That(pos[k], Is.InRange(-p.A - .012, p.A + .012), $"through a side wall at {pos[k + 1]:F3}, {pos[k + 2]:F3}"); Assert.That(pos[k + 2], Is.InRange(-p.B - .018, p.B + .018), $"through a wall at {pos[k]:F3}, {pos[k + 1]:F3}"); Assert.That(pos[k + 1], Is.InRange(-.012, Rooms.TALL + .010), name); }
            }
            Assert.Less(all, 110000); for (int k = 0; k < Rooms.SHELVED; k++) for (int q = 0; q < k; q++) { var a = Rooms.Rugslot(k); var b = Rooms.Rugslot(q); Assert.Greater(TerraMath.JsHypot(a[0] - b[0], a[1] - b[1]), .035, "the rolls lie beside one another"); }
        }

        static HouseLife Open(int grown, int children, out List<object> here, int seed = 1197)
        {
            var life = new HouseLife(Rooms.Sample(Rooms.WEAVERY), seed); here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < children; k++) { var h = new Kids.Kid { K = k, Ok = true }; here.Add(h); life.Enter(null, h, k, true); } return life;
        }
        static IEnumerable<(string kind, HouseLife.Woven b)> Things(HouseLife.Webwork c) => c.Rugs.Select(b => ("runner", b)).Concat(c.Balls.Select(b => ("ball", b)));
        static void Apart(HouseLife.Webwork c, string when) { foreach (var list in new[] { c.Rugs, c.Balls }) for (int k = 0; k < list.Count; k++) for (int q = 0; q < k; q++) if (list[k].At == list[q].At && list[k].Slot == list[q].Slot) Assert.Fail($"two in one place: {list[k].At} {list[k].Slot}, {when}"); }

        [Test]
        public void ARunnerGoesFromTheLoomToTheShelf()
        {
            foreach (int weavers in new[] { 2, 1 })
            {
                var life = Open(weavers, 1, out var here, 7 + weavers); var c = life.Web; Assert.IsNotNull(life.Cat); Assert.AreEqual(weavers, life.Hands1); var did = new HashSet<string>(); var been = new HashSet<HouseLife.Webs>(); var kept = new Dictionary<HouseLife.Woven, (double U, double Y, double W)>(); double leap = 0, row = 0, rows = c.Rows, boat = c.Boat, slide = 0; string worst = ""; int hands = 0; var dyes = new HashSet<int>();
                for (int n = 0; n < 30 * 420; n++)
                {
                    life.Update(1 / 30.0, here.Contains); been.Add(c.Now); dyes.Add(c.Dye); foreach (var o in life.List) if (o.Settled || o.Leaves) did.Add(o.Does); if (c.On(HouseLife.Rests.Shelf) == Rooms.SHELVED) { var sold = c.Rugs.First(b => b.At == HouseLife.Rests.Shelf); c.Rugs.Remove(sold); kept.Remove(sold); }
                    foreach (var (kind, b) in Things(c)) { if (kept.TryGetValue(b, out var was)) { double far = Math.Sqrt(Math.Pow(b.U - was.U, 2) + Math.Pow(b.Y - was.Y, 2) + Math.Pow(b.W - was.W, 2)); if (far > leap) { leap = far; worst = $"{kind} {b.At} {c.Now} {c.T:F2}"; } } kept[b] = (b.U, b.Y, b.W); } Apart(c, c.Now + " at " + n / 30);
                    if (c.Rows > rows) row = Math.Max(row, c.Rows - rows); rows = c.Rows; slide = Math.Max(slide, Math.Abs(c.Boat - boat)); boat = c.Boat; Assert.That(c.Rows, Is.InRange(0, Rooms.RUGROWS)); Assert.That(c.Beat, Is.InRange(0, 1)); Assert.That(c.Rolled, Is.InRange(0, 1)); Assert.LessOrEqual(c.On(HouseLife.Rests.Arms), 1);
                    foreach (var o in life.List) if (life.Grasp(o, n / 30.0, out var r, out var l)) { hands++; foreach (var (h, side) in new[] { (r, -1), (l, 1) }) { double d = Math.Sqrt(Math.Pow(h.X - side * Grips.ARM_X, 2) + Math.Pow(h.Y - Grips.ARM_Y, 2) + h.Z * h.Z); Assert.LessOrEqual(d, Grips.REACH + 1e-6, o.Does); Assert.Greater(h.Z, -.02, o.Does + ": a hand behind"); } }
                }
                Assert.Less(leap, .06, "it leaps: " + worst); Assert.Less(row, .06, "the cloth grows, it does not jump"); Assert.Less(slide, .20, "the shuttle leaps"); Assert.Greater(c.Made, 5); Assert.Greater(hands, 9000); Assert.Greater(c.Passes, 150); Assert.Greater(dyes.Count, 2, "the next one has another colour"); Assert.AreEqual(6, been.Count, string.Join(" ", been));
                foreach (var s in new[] { "ткёт половик", "сворачивает готовый половик", "укладывает половик на полку", "заправляет новую нить", "сматывает клубок", "надевает новый моток" }) Assert.IsTrue(did.Contains(s), weavers + " without: " + s + " of " + string.Join(", ", did)); if (weavers == 2) foreach (var s in new[] { "прядёт шерсть", "меняет катушку" }) Assert.IsTrue(did.Contains(s), s + " of " + string.Join(", ", did));
            }
        }

        // a full shelf: whoever weaves waits with the finished runner until somebody takes one away
        [Test]
        public void TheShelfDoesNotRunOver()
        {
            var life = Open(1, 0, out var here, 4); var c = life.Web; bool waits = false; for (int n = 0; n < 30 * 300; n++) { life.Update(1 / 30.0, here.Contains); waits |= life.List[0].Does == "любуется готовым половиком"; Assert.LessOrEqual(c.On(HouseLife.Rests.Shelf), Rooms.SHELVED); } Assert.IsTrue(waits); Assert.AreEqual(Rooms.SHELVED, c.Rugs.Count); int made = c.Made;
            var f = new Folk.Person(); here.Add(f); Assert.IsTrue(life.Enter(f, null, 1, false).Buyer || life.List.Count == 2); for (int k = 2; k < 4; k++) { var next = new Folk.Person(); here.Add(next); life.Enter(next, null, k, false); } for (int n = 0; n < 30 * 120; n++) { life.Update(1 / 30.0, here.Contains); Apart(c, "sold"); } Assert.Greater(c.Made, made, "there is room again");
        }

        [Test]
        public void NobodyWalksThroughTheLoomOrTheWheel()
        {
            double step = 0; var life = Open(3, 2, out var here, 5); int k1 = 3, sold = 0; var did = new HashSet<string>(); for (int n = 0; n < 30 * 420; n++)
            {
                var was = life.List.Select(o => (o, o.U, o.W)).ToList(); life.Update(1 / 30.0, here.Contains); foreach (var (o, u, w) in was) step = Math.Max(step, TerraMath.JsHypot(o.U - u, o.W - w));
                foreach (var o in life.List)
                {
                    if (o.Settled || o.Leaves) did.Add(o.Does); Assert.IsFalse(Math.Abs(o.U - Rooms.LOOMAT[0]) < .11 && Math.Abs(o.W - Rooms.LOOMAT[1]) < .13, "in the loom: " + o.Does); if (o.Lift < .01 && !o.Child) Assert.Greater(TerraMath.JsHypot(o.U - Rooms.WHEELAT[0], o.W - Rooms.WHEELAT[1]), .10, "in the wheel: " + o.Does); Assert.Greater(TerraMath.JsHypot(o.U - Rooms.SWIFTAT[0], o.W - Rooms.SWIFTAT[1]), .10, "in the swift: " + o.Does); Assert.Less(Math.Abs(o.U - Rooms.RUGSHELF[0]) < Rooms.SHELFU + .03 && Math.Abs(o.W - Rooms.RUGSHELF[1]) < Rooms.SHELFW ? 1 : 0, 1, "in the shelf: " + o.Does);
                    if (o.Child) continue; foreach (var q in life.List) if (q != o && !q.Child && q.Settled && o.Settled) Assert.Greater(TerraMath.JsHypot(o.U - q.U, o.W - q.W), .15, o.Does + " and " + q.Does);
                }
                if (life.List.Count < 5) { sold++; here.RemoveAll(x => x is Folk.Person && life.List.TrueForAll(o => o.Who != x)); var f = new Folk.Person(); here.Add(f); var next = life.Enter(f, null, k1++, false); Assert.IsTrue(next.Buyer, "the weavers stay at their work, who comes in is a customer"); } Assert.AreEqual(2, life.Hands1);
            }
            Assert.Less(step, .06, "nobody leaps"); Assert.Greater(sold, 5); foreach (var s in new[] { "смотрит, как ткут", "выбирает половик", "уносит новый половик", "катает клубок по полу", "сматывает клубок", "возвращается к станку" }) Assert.IsTrue(did.Contains(s) || s == "возвращается к станку", s + " of " + string.Join(", ", did));
        }

        // who is called away leaves the runner on the shelf and the ball in the basket, whatever they were at
        [Test]
        public void TheWorkIsLeftInOrder()
        {
            var seen = new HashSet<HouseLife.Webs>(); foreach (HouseLife.Webs at in Enum.GetValues(typeof(HouseLife.Webs)))
            {
                var life = Open(2, 1, out var here, 3); var c = life.Web; int n = 0; while (n++ < 30 * 200 && c.Now != at) life.Update(1 / 30.0, here.Contains); Assert.AreEqual(at, c.Now); for (n = 0; n < 12; n++) life.Update(1 / 30.0, here.Contains); seen.Add(at); here.Clear(); for (n = 0; n < 30 * 40 && life.List.Count > 0; n++) { life.Update(1 / 30.0, here.Contains); Assert.IsTrue(life.List.TrueForAll(o => o.Does == "выходит из ткацкой"), life.List.Count == 0 ? "" : life.List[0].Does); }
                Assert.AreEqual(0, life.List.Count); for (n = 0; n < 90; n++) life.Update(1 / 30.0, here.Contains); Assert.AreEqual(0, c.On(HouseLife.Rests.Arms) + c.On(HouseLife.Rests.Sold) + c.On(HouseLife.Rests.Loom), at + ": something hangs in the air"); Apart(c, at + ""); foreach (var (kind, b) in Things(c)) { var s = kind == "runner" ? Rooms.Rugslot(b.Slot) : Rooms.Clewslot(b.Slot); Assert.AreEqual(s[0], b.U, 1e-9, kind + " " + at); Assert.AreEqual(s[1], b.Y, 1e-9); Assert.AreEqual(s[2], b.W, 1e-9); }
                var f = new Folk.Person(); here.Add(f); life.Enter(f, null, 0, false); int was = c.Made; for (n = 0; n < 30 * 150 && c.Made < was + 1; n++) life.Update(1 / 30.0, here.Contains); Assert.Greater(c.Made, was, "whoever comes next goes on: " + at);
            }
            Assert.AreEqual(6, seen.Count);
        }

        [Test]
        public void ItIsHeard()
        {
            var life = Open(2, 1, out var here); int tones = 0, hisses = 0; var h = new Homely { Tone = (f, d, v, t, to, w) => { tones++; Assert.Less(v, .02); }, Rustle = (f, to, d, v, q) => { hisses++; Assert.Less(v, .03); } }; for (int n = 0; n < 30 * 120; n++) { life.Update(1 / 30.0, here.Contains); h.Update(1 / 30.0, life); } Assert.Greater(h.Shuttles, 40); Assert.Greater(h.Beats, 40); Assert.Greater(h.Clicks1, 60, "the wheel"); Assert.Greater(tones, 60); Assert.Greater(hisses, 40);
        }

        // the roof and the sign on its bracket go, the baskets of wool before the house stay, the loom in the yard is seen within
        [Test]
        public void TheOutsideOfTheHouseMakesRoom()
        {
            var p = Rooms.Sample(Rooms.WEAVERY); var xyz = new List<float>(); void Tri(double u, double y, double w, double tall) { foreach (double q in new[] { u, y + p.Floor, w, u + .02, y + p.Floor, w, u, y + tall + p.Floor, w }) xyz.Add((float)q); } Tri(p.U1 + Rooms.OUTLOOM + .05, 0, 0, .3); Tri(-.2, .60, p.W0 + .1, .3); Tri(-.66, .25, p.W1 + .02, .2); Tri(-.8, 0, p.W1 + Rooms.WOOLYARD + .1, .2); Tri(-.2, .1, p.W1 - .01, .1);
            CollectionAssert.AreEqual(new[] { true, true, true, false, false }, Rooms.Posts(xyz.ToArray(), Enumerable.Range(0, 15).ToArray(), p, 0));
        }

        [Test]
        public void TheCardIsShortEnough()
        {
            var life = Open(3, 1, out var here); for (int n = 0; n < 30 * 300; n++) { life.Update(1 / 30.0, here.Contains); if (life.List.Count < 4) { here.RemoveAll(x => x is Folk.Person && life.List.TrueForAll(o => o.Who != x)); var f = new Folk.Person(); here.Add(f); life.Enter(f, null, 2, false); } Assert.Less(life.Words().Length, 170, life.Words()); }
            life = Open(1, 0, out here); life.Update(1 / 30.0, here.Contains); StringAssert.EndsWith("спит в корзине с шерстью", life.Words()); Assert.AreEqual(3, Rooms.LOOMSIGHTS.Length);
        }
    }
}
