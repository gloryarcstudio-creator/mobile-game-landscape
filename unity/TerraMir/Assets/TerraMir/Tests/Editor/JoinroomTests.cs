// The joiner's house from within (step U1198): a board becomes a seat and a back, legs are turned, a chair is put together, painted and carried to the stage; nothing leaps, no leg comes from nowhere, and the hands reach what they do.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class JoinroomTests
    {
        static Sculpt Fresh(out List<double> pos, out List<double> nor, out List<double> col, out List<int> tri) { pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); return new Sculpt(pos, nor, col, tri); }

        [Test]
        public void AllOfItStandsBetweenTheWalls()
        {
            var p = Rooms.Sample(Rooms.JOINERS); Assert.IsTrue(p.Carves && !p.Weaves && !p.Bakes && !p.Lived && !p.Round && !p.Class && !p.Tap && !p.Tower); Assert.AreEqual(3, p.Windows.Count); foreach (int side in new[] { 0, 1, 2 }) { Assert.AreEqual(1, p.Holes[side].Count, "a window in wall " + side); Assert.Less(p.Low(side), p.Holes[side][0][2], "the wall goes down under its sill"); } Assert.Greater(p.Holes[2][0][0], p.Door + .13, "the window is beside the door"); int all = 0;
            var made = new List<(string name, Action<Sculpt> make)> { ("floor", m => Herds.Roomfloor(m, p)), ("walls", m => { for (int side = 0; side < 4; side++) Herds.Roomwall(m, p, side); }), ("things", m => Herds.Roomthings(m, p)), ("flower", Herds.Backflowers), ("board", Herds.Boardrest), ("plane", Herds.Smoother), ("saw", Herds.Handsaw), ("mallet", Herds.Joinmallet), ("gouge", Herds.Turngouge), ("curl", Herds.Woodcurl), ("wheel", Herds.Lathewheel), ("treadle", Herds.Treadle), ("stand", Herds.Standtop) };
            for (int k = -1; k < Herds.STAINS.Length; k++) { int dye = k; made.Add(("leg " + k, m => Herds.Chairleg(m, dye))); made.Add(("sticks " + k, m => Herds.Chairrungs(m, dye))); made.Add(("seat " + k, m => Herds.Chairseat(m, dye))); made.Add(("posts " + k, m => Herds.Chairposts(m, dye))); made.Add(("slat " + k, m => Herds.Chairslat(m, dye))); if (k >= 0) { made.Add(("chair " + k, m => Herds.Paintedchair(m, dye))); made.Add(("brush " + k, m => Herds.Stainbrush(m, dye))); made.Add(("pot " + k, m => Herds.Stainpot(m, dye))); } } for (int k = 0; k <= Rooms.LEGSTAGES; k++) { int stage = k; made.Add(("stage " + k, m => Herds.Legstage(m, stage))); }
            foreach (var (name, make) in made)
            {
                make(Fresh(out var pos, out var nor, out var col, out var tri)); Assert.Greater(tri.Count, 0, name); all += tri.Count / 3; Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), name); int n = pos.Count / 3; Assert.IsTrue(tri.TrueForAll(q => q >= 0 && q < n), name);
                if (name == "things") for (int k = 0; k < pos.Count; k += 3) { Assert.That(pos[k], Is.InRange(-p.A - .012, p.A + .012), $"through a side wall at {pos[k + 1]:F3}, {pos[k + 2]:F3}"); Assert.That(pos[k + 2], Is.InRange(-p.B - .018, p.B + .018), $"through a wall at {pos[k]:F3}, {pos[k + 1]:F3}"); Assert.That(pos[k + 1], Is.InRange(-.012, Rooms.TALL + .010), name); }
                if (name.StartsWith("stage") || name.StartsWith("leg")) for (int k = 0; k < pos.Count; k += 3) { Assert.That(pos[k + 1], Is.InRange(-.001, Rooms.LEGLONG + .001), name); Assert.Less(TerraMath.JsHypot(pos[k], pos[k + 2]), .0145, name); } if (name.StartsWith("chair")) { double top = 0, wide = 0; for (int k = 0; k < pos.Count; k += 3) { top = Math.Max(top, pos[k + 1]); wide = Math.Max(wide, Math.Abs(pos[k])); } Assert.That(top, Is.InRange(.25, .29)); Assert.Less(wide, .066, "two of them stand beside one another"); }
            }
            Assert.Less(all, 110000); for (int k = 0; k < Rooms.SHOWN; k++) for (int q = 0; q < k; q++) Assert.Greater(Math.Abs(Rooms.Showslot(k)[0] - Rooms.Showslot(q)[0]), .135); for (int k = 0; k < Rooms.TUBBED; k++) for (int q = 0; q < k; q++) Assert.Greater(TerraMath.JsHypot(Rooms.Tubslot(k)[0] - Rooms.Tubslot(q)[0], Rooms.Tubslot(k)[2] - Rooms.Tubslot(q)[2]), .0125);
        }

        static HouseLife Open(int grown, int children, out List<object> here, int seed = 1198)
        {
            var life = new HouseLife(Rooms.Sample(Rooms.JOINERS), seed); here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < children; k++) { var h = new Kids.Kid { K = k, Ok = true }; here.Add(h); life.Enter(null, h, k, true); } return life;
        }
        static void Apart(HouseLife.Joinwork c, string when) { for (int k = 0; k < c.Chairs.Count; k++) for (int q = 0; q < k; q++) if (c.Chairs[k].At == c.Chairs[q].At && c.Chairs[k].Slot == c.Chairs[q].Slot) Assert.Fail($"two in one place: {c.Chairs[k].At} {c.Chairs[k].Slot}, {when}"); }

        [Test]
        public void ABoardBecomesAChair([Values(2, 1)] int joiners, [Values(0, 1)] int painters)
        {
            var life = Open(joiners, painters, out var here, 7 + joiners); var c = life.Make; Assert.IsNotNull(life.Cat); Assert.AreEqual(joiners, life.Hands1); var did = new HashSet<string>(); var been = new HashSet<HouseLife.Joinsteps>(); var kept = new Dictionary<HouseLife.Woven, (double U, double Y, double W)>(); var stains = new HashSet<int>(); double leap = 0, tip = 0; string worst = ""; int hands = 0, legs = c.Legs, used = 0; double[] was1 = null;
            for (int n = 0; n < 30 * 420; n++)
            {
                double built = c.Built, coat = c.Coat; int made = c.Made; life.Update(1 / 30.0, here.Contains); been.Add(c.Now); foreach (var o in life.List) if (o.Settled || o.Leaves) did.Add(o.Does); if (c.Coat > 0) stains.Add(c.Stain); if (c.On(HouseLife.Rests.Shelf) == Rooms.SHOWN) { var sold = c.Chairs.First(b => b.At == HouseLife.Rests.Shelf); c.Chairs.Remove(sold); kept.Remove(sold); }
                foreach (var b in c.Chairs.Concat(new[] { c.Seat, c.Top, c.Pot }.Where(b => b != null))) { if (kept.TryGetValue(b, out var was)) { double far = Math.Sqrt(Math.Pow(b.U - was.U, 2) + Math.Pow(b.Y - was.Y, 2) + Math.Pow(b.W - was.W, 2)); if (far > leap) { leap = far; worst = $"{b.At} {c.Now} {c.T:F2} {c.Built:F2}"; } } kept[b] = (b.U, b.Y, b.W); } Apart(c, c.Now + " at " + n / 30);
                if (built >= 0 && c.Built >= 0) Assert.GreaterOrEqual(c.Built, built, "a chair does not fall to pieces"); if (c.Coat > 0) Assert.GreaterOrEqual(c.Coat, coat); if (c.Coat > 0) Assert.IsTrue(c.Whole, "it is painted when it stands"); if (c.Made > made) used += 4; Assert.LessOrEqual(c.On(HouseLife.Rests.Arms), 1); Assert.That(c.Leg, Is.InRange(0, 1)); if (c.Built >= 3.3) Assert.AreEqual(4, c.From.Count(q => q >= 0), "four legs came from the tub");
                if (c.Paints) { if (was1 != null) tip = Math.Max(tip, Math.Sqrt(Math.Pow(c.Tip[0] - was1[0], 2) + Math.Pow(c.Tip[1] - was1[1], 2) + Math.Pow(c.Tip[2] - was1[2], 2))); was1 = (double[])c.Tip.Clone(); Assert.Less(TerraMath.JsHypot(c.Tip[0] - Rooms.STANDAT[0], c.Tip[2] - Rooms.STANDAT[1]), .10, "the brush is at the chair"); } else was1 = null;
                foreach (var o in life.List) if (life.Grasp(o, n / 30.0, out var r, out var l)) { hands++; foreach (var (h, side) in new[] { (r, -1), (l, 1) }) { double d = Math.Sqrt(Math.Pow(h.X - side * Grips.ARM_X, 2) + Math.Pow(h.Y - Grips.ARM_Y, 2) + h.Z * h.Z); Assert.LessOrEqual(d, Grips.REACH + 1e-3, o.Does); Assert.Greater(h.Z, -.02, o.Does + ": a hand behind"); } }
            }
            Assert.Less(leap, .06, "it leaps: " + worst); Assert.Less(tip, .06, "the brush leaps"); Assert.Greater(c.Made, joiners == 2 ? 6 : 3); Assert.AreEqual(legs + c.Turned - (c.Flies >= 0 ? 1 : 0) - c.Legs, used + (c.Built >= 0 && !c.Whole ? c.From.Count(q => q >= 0) : 0), "every leg was turned here"); Assert.Greater(hands, 9000); Assert.Greater(c.Strokes, 20); Assert.Greater(c.Saws, 15); Assert.Greater(c.Taps, 60); Assert.Greater(stains.Count, 2, "the next one has another colour"); Assert.AreEqual(painters == 0 ? 9 : 8, been.Count, string.Join(" ", been));
            foreach (var s in new[] { "строгает доску", "отпиливает сиденье", "вырезает спинку", "собирает стул", "красит стул", "рисует цветок на спинке", "поднимает готовый стул", "ставит стул на помост", "вытачивает ножку", "берёт новую заготовку" }) Assert.IsTrue(did.Contains(s), joiners + " without: " + s + " of " + string.Join(", ", did));
        }

        // a full stage: the joiner sharpens the plane until somebody takes a chair away
        [Test]
        public void TheStageDoesNotRunOver()
        {
            var life = Open(2, 1, out var here, 4); var c = life.Make; var did = new HashSet<string>(); for (int n = 0; n < 30 * 260; n++) { life.Update(1 / 30.0, here.Contains); foreach (var o in life.List) did.Add(o.Does); Assert.LessOrEqual(c.On(HouseLife.Rests.Shelf), Rooms.SHOWN); } Assert.IsTrue(did.Contains("точит рубанок") && did.Contains("шлифует ножку") && did.Contains("любуется новым стулом"), string.Join(", ", did)); Assert.AreEqual(Rooms.SHOWN, c.Chairs.Count); int made = c.Made;
            for (int k = 2; k < 4; k++) { var next = new Folk.Person(); here.Add(next); Assert.IsTrue(life.Enter(next, null, k, false).Buyer); } for (int n = 0; n < 30 * 120; n++) { life.Update(1 / 30.0, here.Contains); Apart(c, "sold"); } Assert.Greater(c.Made, made, "there is room again");
        }

        [Test]
        public void NobodyWalksThroughTheBenchOrTheLathe()
        {
            double step = 0; var life = Open(3, 2, out var here, 5); int k1 = 3, sold = 0; var did = new HashSet<string>(); for (int n = 0; n < 30 * 420; n++)
            {
                var was = life.List.Select(o => (o, o.U, o.W)).ToList(); life.Update(1 / 30.0, here.Contains); foreach (var (o, u, w) in was) step = Math.Max(step, TerraMath.JsHypot(o.U - u, o.W - w));
                foreach (var o in life.List)
                {
                    if (o.Settled || o.Leaves) did.Add(o.Does); Assert.IsFalse(Math.Abs(o.U - Rooms.BENCHAT[0]) < .115 && Math.Abs(o.W - Rooms.BENCHAT[1]) < .21, "in the bench: " + o.Does); Assert.IsFalse(Math.Abs(o.U - Rooms.LATHEAT[0]) < .10 && Math.Abs(o.W - Rooms.LATHEAT[1]) < .17, "in the lathe: " + o.Does); Assert.Greater(TerraMath.JsHypot(o.U - Rooms.STANDAT[0], o.W - Rooms.STANDAT[1]), .115, "in the stand: " + o.Does); Assert.Greater(o.W, Rooms.SHOWW + .12, "on the stage: " + o.Does); Assert.Greater(TerraMath.JsHypot(o.U - Rooms.LEGTUB[0], o.W - Rooms.LEGTUB[1]), .07, "in the tub: " + o.Does);
                    if (o.Child) continue; foreach (var q in life.List) if (q != o && !q.Child && q.Settled && o.Settled) Assert.Greater(TerraMath.JsHypot(o.U - q.U, o.W - q.W), .15, o.Does + " and " + q.Does);
                }
                if (life.List.Count < 5) { sold++; here.RemoveAll(x => x is Folk.Person && life.List.TrueForAll(o => o.Who != x)); var f = new Folk.Person(); here.Add(f); var next = life.Enter(f, null, k1++, false); Assert.IsTrue(next.Buyer, "the joiners stay at their work, who comes in is a customer"); } Assert.AreEqual(2, life.Hands1);
            }
            Assert.Less(step, .06, "nobody leaps"); Assert.Greater(sold, 5); foreach (var s in new[] { "смотрит, как мастерят", "выбирает стул", "уносит новый стул", "подсыпает стружку коту", "красит стул", "любуется новым стулом" }) Assert.IsTrue(did.Contains(s), s + " of " + string.Join(", ", did));
        }

        // who is called away leaves nothing in the air: the seat lies on the bench, the chair stands together, a carried one is on the stage
        [Test]
        public void TheWorkIsLeftInOrder()
        {
            var seen = new HashSet<HouseLife.Joinsteps>(); foreach (HouseLife.Joinsteps at in Enum.GetValues(typeof(HouseLife.Joinsteps)))
            {
                var life = Open(2, 0, out var here, 3); var c = life.Make; int n = 0; while (n++ < 30 * 200 && c.Now != at) life.Update(1 / 30.0, here.Contains); Assert.AreEqual(at, c.Now); for (n = 0; n < 12; n++) life.Update(1 / 30.0, here.Contains); seen.Add(at); here.Clear(); for (n = 0; n < 30 * 40 && life.List.Count > 0; n++) { life.Update(1 / 30.0, here.Contains); Assert.IsTrue(life.List.TrueForAll(o => o.Does == "выходит из столярной"), life.List.Count == 0 ? "" : life.List[0].Does); }
                Assert.AreEqual(0, life.List.Count); for (n = 0; n < 150; n++) life.Update(1 / 30.0, here.Contains); Assert.AreEqual(0, c.On(HouseLife.Rests.Arms) + c.On(HouseLife.Rests.Sold), at + ": something hangs in the air"); Assert.IsNotNull(c.Seat); Assert.AreEqual(HouseLife.Rests.Loom, c.Seat.At); Assert.IsNull(c.Top, at + ": the seat hangs over the stand"); Assert.IsTrue(c.Built < 0 || c.Whole); Assert.AreEqual(-1, c.Flies); Apart(c, at + ""); foreach (var b in c.Chairs) { var s = Rooms.Showslot(b.Slot); Assert.AreEqual(s[0], b.U, 1e-9); Assert.AreEqual(s[1], b.Y, 1e-9); Assert.AreEqual(s[2], b.W, 1e-9); }
                var f = new Folk.Person(); here.Add(f); life.Enter(f, null, 0, false); int was = c.Made; for (n = 0; n < 30 * 200 && c.Made < was + 1; n++) life.Update(1 / 30.0, here.Contains); Assert.Greater(c.Made, was, "whoever comes next goes on: " + at);
            }
            Assert.AreEqual(9, seen.Count);
        }

        [Test]
        public void ItIsHeard()
        {
            var life = Open(2, 1, out var here); int tones = 0, hisses = 0; var h = new Homely { Tone = (f, d, v, t, to, w) => { tones++; Assert.Less(v, .02); }, Rustle = (f, to, d, v, q) => { hisses++; Assert.Less(v, .03); } }; for (int n = 0; n < 30 * 120; n++) { life.Update(1 / 30.0, here.Contains); h.Update(1 / 30.0, life); } Assert.Greater(h.Planes, 10); Assert.Greater(h.Saws, 6); Assert.Greater(h.Mallets, 15); Assert.Greater(h.Hums, 60, "the lathe"); Assert.Greater(h.Brushes, 20); Assert.Greater(tones, 60); Assert.Greater(hisses, 80);
        }

        // the roof and the sign on its bracket go, the bench before the house and the boards beside it stay
        [Test]
        public void TheOutsideOfTheHouseMakesRoom()
        {
            var p = Rooms.Sample(Rooms.JOINERS); var xyz = new List<float>(); void Tri(double u, double y, double w, double tall) { foreach (double q in new[] { u, y + p.Floor, w, u + .02, y + p.Floor, w, u, y + tall + p.Floor, w }) xyz.Add((float)q); } Tri(-.2, .60, p.W0 + .1, .3); Tri(-.66, .25, p.W1 + .02, .2); Tri(.3, 0, p.W1 + Rooms.TIMBERYARD + .2, .3); Tri(p.U1 + .2, 0, p.W0 + .3, .2); Tri(-.2, .1, p.W1 - .01, .1);
            CollectionAssert.AreEqual(new[] { true, true, false, false, false }, Rooms.Posts(xyz.ToArray(), Enumerable.Range(0, 15).ToArray(), p, 0));
        }

        [Test]
        public void TheCardIsShortEnough()
        {
            var life = Open(3, 1, out var here); for (int n = 0; n < 30 * 300; n++) { life.Update(1 / 30.0, here.Contains); if (life.List.Count < 4) { here.RemoveAll(x => x is Folk.Person && life.List.TrueForAll(o => o.Who != x)); var f = new Folk.Person(); here.Add(f); life.Enter(f, null, 2, false); } Assert.Less(life.Words().Length, 170, life.Words()); }
            life = Open(1, 0, out here); life.Update(1 / 30.0, here.Contains); StringAssert.EndsWith("спит в корзине со стружкой", life.Words()); Assert.AreEqual(4, Rooms.JOINSIGHTS.Length);
        }
    }
}
