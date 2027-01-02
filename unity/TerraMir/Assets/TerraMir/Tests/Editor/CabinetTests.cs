// A look into the cabinet of finds (step U1191): the cases show just what was found, a complete collection wears a ribbon, the keeper keeps the book, and the guests walk round the cases.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class CabinetTests
    {
        static Sculpt Fresh(out List<double> pos, out List<double> nor, out List<double> col, out List<int> tri) { pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); return new Sculpt(pos, nor, col, tri); }
        static Rooms.Plan With(params int[] finds) { var p = Rooms.Sample(Rooms.MUSEUM); p.Finds = finds; return p; }

        [Test]
        public void TheCabinetKeepsWithinItsWalls()
        {
            var p = Rooms.Sample(Rooms.MUSEUM); Assert.IsTrue(p.Show && !p.Class && !p.Round); Assert.AreEqual(5, p.Finds.Length); int all = 0; for (int k = 0; k < 4; k++) Assert.That(p.Low(k), Is.InRange(.07, .125), "the frames of the front go with the wall before the camera");
            foreach (var (name, make) in new (string, Action<Sculpt>)[] { ("floor", m => Herds.Roomfloor(m, p)), ("things", m => Herds.Roomthings(m, p)), ("right", m => Herds.Roomwall(m, p, 0)), ("left", m => Herds.Roomwall(m, p, 1)), ("front", m => Herds.Roomwall(m, p, 2)), ("back", m => Herds.Roomwall(m, p, 3)) })
            {
                make(Fresh(out var pos, out var nor, out var col, out var tri)); Assert.Greater(tri.Count, 0, name); all += tri.Count / 3; Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), name); int n = pos.Count / 3; Assert.IsTrue(tri.TrueForAll(q => q >= 0 && q < n), name);
                double u = 0, w = 0, top = 0, low = 0; for (int k = 0; k < pos.Count; k += 3) { u = Math.Max(u, Math.Abs(pos[k])); w = Math.Max(w, Math.Abs(pos[k + 2])); top = Math.Max(top, pos[k + 1]); low = Math.Min(low, pos[k + 1]); }
                double more = name == "things" ? .002 : .06; Assert.LessOrEqual(u, p.A + more, name + " to the side"); Assert.LessOrEqual(w, p.B + more, name + " to the front"); Assert.LessOrEqual(top, name == "floor" ? .02 : Rooms.TALL + .05, name + " above"); Assert.GreaterOrEqual(low, -.04, name + " below");
            }
            Assert.Less(all, 90000);
        }

        [Test]
        public void ACaseShowsJustWhatWasFound()
        {
            int Faces(params int[] finds) { Herds.Roomthings(Fresh(out _, out _, out _, out var tri), With(finds)); return tri.Count / 3; } int none = Faces(0, 0, 0, 0, 0), ribbon = 0;
            for (int set = 0; set < 5; set++)
            {
                var one = new int[4]; for (int k = 0; k < 4; k++) { var finds = new int[5]; finds[set] = 1 << k; one[k] = Faces(finds) - none; Assert.AreNotEqual(0, one[k], "the piece " + set + "," + k + " takes the place of its card"); }
                var three = new int[5]; three[set] = 7; Assert.AreEqual(one[0] + one[1] + one[2], Faces(three) - none, "each piece by itself"); var full = new int[5]; full[set] = 15; int more = Faces(full) - none - one.Sum(); Assert.AreNotEqual(0, more, "a complete collection wears a ribbon and not a medal"); if (set > 0) Assert.AreEqual(ribbon, more, "the same ribbon for all of them"); ribbon = more;
            }
            Assert.AreEqual(none, Faces(), "a journal that is not begun yet"); var at = Enumerable.Range(0, 5).Select(Rooms.Case).ToList(); var p = Rooms.Sample(Rooms.MUSEUM); foreach (var a in at) { Assert.IsTrue(Math.Abs(a[0]) < p.A - .15 && Math.Abs(a[2]) < p.B - .06 && a[1] > .2 && a[1] < .35); Assert.AreEqual(1, at.Count(b => TerraMath.JsHypot(a[0] - b[0], a[2] - b[2]) < .33), "the cases stand apart"); }
        }

        // step U1272: the stones of the quarry lie in the case on the wall, each in its own place
        [Test]
        public void TheStonesHangInTheirOwnCase()
        {
            int Faces(int stones, out double top, out double deep) { var p = Rooms.Sample(Rooms.MUSEUM); p.Finds = new int[5]; p.Stones = stones; Herds.Roomwall(Fresh(out var pos, out _, out var col, out var tri), p, 1); Assert.IsTrue(pos.TrueForAll(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4)); top = deep = 0; for (int k = 0; k < pos.Count; k += 3) { top = Math.Max(top, pos[k + 1]); deep = Math.Max(deep, pos[k] + p.A); } return tri.Count / 3; }
            int none = Faces(0, out double high, out double far), sum = 0; for (int k = 0; k < Geode.KINDS; k++) { int one = Faces(1 << k, out double t, out double d) - none; sum += one; Assert.Greater(one, 200, Geode.NAMES[k]); Assert.Less(one, 9000, Geode.NAMES[k]); Assert.AreEqual(high, t, 1e-9, "no stone stands out above"); Assert.Less(d, far + .012, Geode.NAMES[k] + " stays in the case"); }
            int all = Faces((1 << Geode.KINDS) - 1, out _, out _) - none; Assert.Greater(all, sum, "a complete one wears a ribbon"); Assert.Less(all, 45000); var at = Rooms.Case(Rooms.STONECASE); var room = Rooms.Sample(Rooms.MUSEUM); Assert.IsTrue(Math.Abs(at[0]) < room.A && Math.Abs(at[2]) < room.B && at[1] > .35 && at[1] < Rooms.TALL);
            var book = new Geodebook(); StringAssert.StartsWith("Пока пусто", book.Tells()); Assert.AreEqual(0, book.Mask); book.Add(3); Assert.AreEqual(8, book.Mask); StringAssert.StartsWith("Открыто 1 из 12: малахит", book.Tells()); for (int k = 0; k < Geode.KINDS; k++) { book.Add(k); Assert.Less(book.Tells().Length, 115); } StringAssert.StartsWith("Собраны все 12: среди них", book.Tells());
        }

        static HouseLife Open(int grown, int kids, out List<object> here, bool night = false, params int[] finds)
        {
            var life = new HouseLife(With(finds.Length > 0 ? finds : new[] { 15, 15, 15, 15, 15 }), 1191) { Night = night }; here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < kids; k++) { var h = new Kids.Kid { K = k }; here.Add(h); life.Enter(null, h, k, true); } return life;
        }

        [Test]
        public void GuestsWalkRoundTheCases()
        {
            var life = Open(3, 3, out var here); var p = life.P; var did = new HashSet<string>(); double step = 0; Assert.IsNull(life.Cat, "no cat among the finds"); var at = Enumerable.Range(0, 5).Select(Rooms.Case).ToList(); int kept = 0, n = 0;
            for (; n < 30 * 600; n++)
            {
                var was = life.List.Select(o => (o, o.U, o.W)).ToList(); life.Update(1 / 30.0, here.Contains); Assert.AreEqual(6, life.List.Count); foreach (var (o, u, w) in was) step = Math.Max(step, TerraMath.JsHypot(o.U - u, o.W - w)); var keeper = life.List.Find(o => !o.Child);
                foreach (var o in life.List)
                {
                    if (o.Settled) did.Add(o.Does); Assert.IsTrue(Math.Abs(o.U) < p.A && Math.Abs(o.W) < p.B, o.Does); foreach (var a in at) Assert.IsFalse(Math.Abs(o.U - a[0]) < .165 && Math.Abs(o.W - a[2]) < .078, o.Does + " in a case"); foreach (var q in life.List) if (q != o && q.Settled && o.Settled) Assert.Greater(TerraMath.JsHypot(o.U - q.U, o.W - q.W), .09, o.Does + " and " + q.Does);
                    if (o.Settled && (o.Does == "записывает в книгу находок" || o.Does == "протирает стекло витрины" || o.Does == "рассказывает о находках")) { Assert.AreSame(keeper, o, "one keeper"); if (o.Does.StartsWith("записывает", StringComparison.Ordinal)) kept++; }
                }
            }
            Assert.Less(step, .06, "nobody leaps"); Assert.Greater(kept, n / 5, "the book is not forgotten"); foreach (string s in new[] { "записывает в книгу находок", "протирает стекло витрины", "рассказывает о находках", "любуется каменной раковиной", "отдыхает на скамье" }) Assert.Contains(s, did.ToList()); Assert.Greater(did.Count(s => s.StartsWith("рассматривает ", StringComparison.Ordinal)), 9);
        }

        [Test]
        public void TheyLookOnlyAtWhatIsThere()
        {
            var life = Open(2, 3, out var here, false, 2, 0, 0, 0, 0); var did = new HashSet<string>(); for (int n = 0; n < 30 * 300; n++) { life.Update(1 / 30.0, here.Contains); foreach (var o in life.List) did.Add(o.Does); } CollectionAssert.AreEqual(new[] { "рассматривает серебряную монету" }, did.Where(s => s.StartsWith("рассматривает", StringComparison.Ordinal)).ToArray()); Assert.Contains("читает таблички", did.ToList()); StringAssert.EndsWith(". Находок 1 из 20", life.Words());
        }

        [Test]
        public void TheCardTellsOfTheFinds()
        {
            var life = Open(2, 2, out var here); life.Update(1 / 30.0, here.Contains); StringAssert.Contains("записывает в книгу находок", life.Words()); StringAssert.EndsWith(". Находок 20 из 20", life.Words()); Assert.Less(life.Words().Length, 120); var half = Open(1, 0, out here, false, 3, 1, 0, 8, 15); half.Update(1 / 30.0, here.Contains); StringAssert.EndsWith(". Находок 8 из 20", half.Words());
        }

        [Test]
        public void InTheEveningTheKeeperIsAtTheBook()
        {
            var life = Open(1, 0, out var here, true); var o = life.List[0]; var lamp = Rooms.Lamp(life.P); int writes = 0, all = 30 * 600; for (int n = 0; n < all; n++) { life.Update(1 / 30.0, here.Contains); Assert.AreNotEqual("рассказывает о находках", o.Does, "there is nobody to tell"); if (o.Settled && o.Does == "записывает в книгу находок") { writes++; Assert.AreEqual(Figure.Stance.Sit, o.Stance); Assert.Less(TerraMath.JsHypot(o.U - lamp[0], o.W - lamp[2]), .35, "by the lamp"); } }
            Assert.Greater(writes, all * .6); here.Clear(); for (int n = 0; n < 30 * 20; n++) life.Update(1 / 30.0, here.Contains); Assert.AreEqual(0, life.List.Count, "called away one goes out of the door");
        }

        [Test]
        public void TheClockTicksAndNoStoveCrackles()
        {
            var life = Open(2, 2, out var here); var h = new Homely { Tone = (f, d, v, t, to, w) => { }, Rustle = (f, to, d, v, q) => { } }; for (int n = 0; n < 30 * 60; n++) { life.Update(1 / 30.0, here.Contains); h.Update(1 / 30.0, life); } Assert.That(h.Ticks, Is.InRange(58, 62)); Assert.AreEqual(0, h.Crackles + h.Spoons + h.Purrs);
            var home = new HouseLife(Rooms.Sample("bld_house_v0"), 3); var other = new Homely { Tone = (f, d, v, t, to, w) => { }, Rustle = (f, to, d, v, q) => { } }; for (int n = 0; n < 30 * 20; n++) other.Update(1 / 30.0, home); Assert.AreEqual(0, other.Ticks); Assert.Greater(other.Crackles, 5);
        }

        [Test]
        public void NoTrunkStandsRightBeforeTheLens()
        {
            Stroll Look(bool trunk) { var walk = new Stroll { Open = (x, y, z, ux, uy, uz, far) => uy < -.99 ? y : far, Down = true }; if (trunk) walk.Barred = (x, y, z, ux, uz) => TerraMath.JsHypot(x, z) > 3; walk.Fit(0, 5, .72, .42, 12); walk.Begin(0, 0, 0, 0, 0); for (int n = 0; n < 30 * 20; n++) walk.Update(1 / 30.0, 0, 0, 0, 0); return walk; }
            double Far(Stroll s) => s.Dist * Math.Cos(s.Pitch); Assert.Greater(Far(Look(false)), 3.3); Assert.Less(Far(Look(true)), 3.1, "the lens stays on this side of the trunk");
        }
    }
}
