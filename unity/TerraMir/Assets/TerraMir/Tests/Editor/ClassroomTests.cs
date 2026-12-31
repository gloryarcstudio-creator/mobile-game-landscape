// A look into the school (step U1190): the class keeps within its walls, everybody finds a seat round the desks, hands go up while the teacher explains, in the evening the copybooks are looked through.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class ClassroomTests
    {
        static readonly double[] U = { -1.02, -.60, -.18 }, W = { -.37, .37 };      // where the desks stand
        static Sculpt Fresh(out List<double> pos, out List<double> nor, out List<double> col, out List<int> tri) { pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); return new Sculpt(pos, nor, col, tri); }

        [Test]
        public void TheClassKeepsWithinItsWalls()
        {
            var p = Rooms.Sample(Rooms.SCHOOL); Assert.IsTrue(p.Class && !p.Round && !p.Small); Assert.Greater(p.A, 1.5); Assert.That(p.B, Is.InRange(.65, .8)); int all = 0; for (int k = 0; k < 4; k++) Assert.Less(p.Low(k), .33, "the wall before the camera goes under the sills");
            foreach (var (name, make) in new (string, Action<Sculpt>)[] { ("floor", m => Herds.Roomfloor(m, p)), ("things", m => Herds.Roomthings(m, p)), ("right", m => Herds.Roomwall(m, p, 0)), ("left", m => Herds.Roomwall(m, p, 1)), ("front", m => Herds.Roomwall(m, p, 2)), ("back", m => Herds.Roomwall(m, p, 3)) })
            {
                make(Fresh(out var pos, out var nor, out var col, out var tri)); Assert.Greater(tri.Count, 0, name); all += tri.Count / 3; Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), name); int n = pos.Count / 3; Assert.IsTrue(tri.TrueForAll(q => q >= 0 && q < n), name);
                double u = 0, w = 0, top = 0, low = 0; for (int k = 0; k < pos.Count; k += 3) { u = Math.Max(u, Math.Abs(pos[k])); w = Math.Max(w, Math.Abs(pos[k + 2])); top = Math.Max(top, pos[k + 1]); low = Math.Min(low, pos[k + 1]); }
                double more = name == "things" ? .002 : .06; Assert.LessOrEqual(u, p.A + more, name + " to the side"); Assert.LessOrEqual(w, p.B + more, name + " to the front"); Assert.LessOrEqual(top, name == "floor" ? .02 : Rooms.TALL + .05, name + " above"); Assert.GreaterOrEqual(low, -.04, name + " below");
            }
            Assert.Less(all, 90000);
        }

        [Test]
        public void TheAbacusAndTheStoveStandOnTheFloor()
        {
            var p = Rooms.Sample(Rooms.SCHOOL); Herds.Roomthings(Fresh(out var pos, out _, out _, out _), p); double Lowest(double u, double w, double r) { double low = 9; for (int k = 0; k < pos.Count; k += 3) if (TerraMath.JsHypot(pos[k] - u, pos[k + 2] - w) < r) low = Math.Min(low, pos[k + 1]); return low; }
            Assert.That(Lowest(-1.44, .54, .16), Is.InRange(-.02, .02), "the abacus"); Assert.That(Lowest(.80, -.60, .12), Is.InRange(-.02, .02), "the stove"); foreach (double u in U) foreach (double w in W) Assert.That(Lowest(u, w, .20), Is.InRange(-.02, .01), "a desk");
        }

        static HouseLife Class(int kids, bool teacher, out List<object> here, bool night = false)
        {
            var life = new HouseLife(Rooms.Sample(Rooms.SCHOOL), 1190) { Night = night }; here = new List<object>(); for (int k = 0; k < kids; k++) { var h = new Kids.Kid { K = k }; here.Add(h); life.Enter(null, h, k, true); } if (teacher) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, 0, true); } return life;
        }

        [Test]
        public void EverybodyFindsASeatAndNobodyWalksThroughADesk()
        {
            var life = Class(Rooms.PUPILS, true, out var here); var p = life.P; var did = new HashSet<string>(); double step = 0; Assert.IsNull(life.Cat); Assert.AreEqual(Rooms.PUPILS, life.List.Count(o => o.Child && o.Settled && o.Stance == Figure.Stance.Sit), "as the roof comes off all of them sit at their desks");
            for (int n = 0; n < 30 * 600; n++)
            {
                var was = life.List.Select(o => (o, o.U, o.W)).ToList(); life.Update(1 / 30.0, here.Contains); Assert.AreEqual(Rooms.PUPILS + 1, life.List.Count); foreach (var (o, u, w) in was) step = Math.Max(step, TerraMath.JsHypot(o.U - u, o.W - w));
                foreach (var o in life.List)
                {
                    did.Add(o.Does); Assert.IsTrue(Math.Abs(o.U) < p.A && Math.Abs(o.W) < p.B, o.Does); foreach (double u in U) foreach (double w in W) Assert.IsFalse(o.U > u - .06 && o.U < u + .06 && Math.Abs(o.W - w) < .16, o.Does + " on a desk"); foreach (var q in life.List) if (q != o && q.Settled && o.Settled) Assert.Greater(TerraMath.JsHypot(o.U - q.U, o.W - q.W), .10, o.Does + " and " + q.Does);
                }
            }
            Assert.Less(step, .06, "nobody leaps"); foreach (string s in new[] { "объясняет урок", "показывает острова на карте", "смотрит, как пишут", "тянет руку", "пишет в тетради", "рисует мелом на доске", "щёлкает на счётах", "листает книжку", "строит башню из кубиков", "поливает цветы" }) Assert.Contains(s, did.ToList());
        }

        [Test]
        public void TheClassComesInOneAfterAnother()
        {
            var life = Class(0, true, out var here); for (int n = 0; n < 60; n++) life.Update(1 / 30.0, here.Contains); for (int k = 0; k < 6; k++) { var h = new Kids.Kid { K = k }; here.Add(h); life.Enter(null, h, k, false); } double near = 9; int most = 0; var known = new HashSet<object>();
            for (int n = 0; n < 30 * 14; n++)
            {
                life.Update(1 / 30.0, here.Contains); var seen = life.List.Where(o => o.Child && o.Comes <= 0).ToList(); if (seen.Count > most) { var fresh = seen.First(o => known.Add(o)); foreach (var o in seen) if (o != fresh) near = Math.Min(near, TerraMath.JsHypot(o.U - fresh.U, o.W - fresh.W)); } Assert.LessOrEqual(seen.Count - most, 1, "two at once"); most = Math.Max(most, seen.Count);
                if (seen.Count > 2) StringAssert.Contains("В классе " + seen.Count, life.Words());
            }
            Assert.AreEqual(6, most); Assert.Greater(near, .15, "one in the other"); Assert.AreEqual(6, life.List.Count(o => o.Child)); var late = new Kids.Kid { K = 6 }; var next = new Kids.Kid { K = 7 }; here.Add(late); life.Enter(null, late, 6, false); life.Enter(null, next, 7, false); life.Update(.05, here.Contains); Assert.AreEqual(7, life.List.Count(o => o.Child), "who turns back at the door is not waited for");
        }

        [Test]
        public void OneAfterAnotherPutsUpAHand()
        {
            var life = Class(6, true, out var here); var asked = new HashSet<int>(); int up = 0, n = 0; for (; n < 30 * 40; n++) { life.Update(1 / 30.0, here.Contains); var hands = life.List.Where(o => o.Does == "тянет руку").ToList(); Assert.LessOrEqual(hands.Count, 1); foreach (var o in hands) { up++; asked.Add(o.K); Assert.AreEqual(Figure.Hands.Up, o.Hands); Assert.AreEqual(Figure.Stance.Sit, o.Stance); } }
            Assert.That(up / (double)n, Is.InRange(.1, .8)); Assert.Greater(asked.Count, 2); var quiet = Class(6, false, out here); for (n = 0; n < 30 * 20; n++) { quiet.Update(1 / 30.0, here.Contains); Assert.IsFalse(quiet.List.Exists(o => o.Does == "тянет руку"), "nobody asks them anything"); }
        }

        [Test]
        public void TheCardTellsOfTheClass()
        {
            string Words(int kids) { var life = Class(kids, true, out var here); life.Update(1 / 30.0, here.Contains); return life.Words(); } StringAssert.Contains("объясняет урок", Words(3)); StringAssert.EndsWith(". В классе 3 ребёнка", Words(3)); StringAssert.EndsWith(". В классе 5 детей", Words(5)); StringAssert.EndsWith(". В классе 12 детей", Words(12)); StringAssert.DoesNotContain("В классе", Words(2)); Assert.Less(Words(12).Length, 80);
        }

        [Test]
        public void InTheEveningTheTeacherLooksThroughTheCopybooks()
        {
            var life = Class(0, true, out var here, true); var o = life.List[0]; for (int n = 0; n < 30 * 60; n++) { life.Update(1 / 30.0, here.Contains); Assert.IsTrue(o.Settled); Assert.AreEqual("проверяет тетради", o.Does); Assert.AreEqual(Figure.Stance.Sit, o.Stance); }
            var lamp = Rooms.Lamp(life.P); Assert.Less(TerraMath.JsHypot(o.U - lamp[0], o.W - lamp[2]), .3, "by the lamp"); here.Clear(); for (int n = 0; n < 30 * 20; n++) life.Update(1 / 30.0, here.Contains); Assert.AreEqual(0, life.List.Count, "called away they go out of the door");
        }

        [Test]
        public void ChalkIsHeardAtTheBlackboard()
        {
            var life = Class(12, true, out var here); int chalk = 0; var h = new Homely { Tone = (f, d, v, t, to, w) => { }, Rustle = (f, to, d, v, q) => { if (f > 3500 && q == 3) chalk++; } }; bool wrote = false; for (int n = 0; n < 30 * 600; n++) { life.Update(1 / 30.0, here.Contains); int was = chalk; h.Update(1 / 30.0, life); bool writes = life.List.Exists(o => o.Chalks); wrote |= writes; if (!writes) Assert.AreEqual(was, chalk); } Assert.IsTrue(wrote); Assert.Greater(chalk, 20); Assert.AreEqual(0, h.Spoons);
        }

        [Test]
        public void TheLessonLastsWhileOneLooksIn()
        {
            var rig = new SceneRig(); var s = new School(rig.land, rig.lands, rig.sites, rig.folk, new Kids(rig.folk, rig.land, rig.lands, rig.sites)); Assert.IsFalse(s.Held); bool Always(Func<bool> what, bool want) { for (s.Now = 0; s.Now < 900; s.Now += 5) if (what() != want) return false; return true; }
            Assert.IsFalse(Always(() => s.Lesson, true), "there are breaks"); Assert.IsFalse(Always(() => s.Time, true)); s.Held = true; Assert.IsTrue(Always(() => s.Lesson && s.Time, true)); s.Held = false; Assert.IsFalse(Always(() => s.Lesson, true));
        }

        [Test]
        public void ALongRoomIsLookedAtAlong()
        {
            var at = new Company { Turn = 1.2 }; Assert.AreEqual(1.2 + Stroll.ASIDE, at.From(2.5), 1e-9); Assert.AreEqual(1.2 - Stroll.ASIDE, at.From(.1), 1e-9); at.Aside = .2; Assert.AreEqual(1.4, at.From(2.5), 1e-9); Assert.AreEqual(1.0, at.From(.1), 1e-9);
            var walk = new Stroll { Open = (x, y, z, ux, uy, uz, far) => far, Aside = .2 }; walk.Fit(0, 5, .72, .42, 12); walk.Begin(0, 0, 0, 1.2, 1.4); for (int n = 0; n < 30 * 20; n++) walk.Update(1 / 30.0, 0, 0, 0, 1.2); Assert.AreEqual(1.4, walk.Yaw, .02, "and it stays there");
        }
    }
}
