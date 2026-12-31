// A look into the people's hall (step U1194): the room keeps within its walls, the numbers follow one another behind a closed curtain, only those who play stand on the stage, nobody walks through the benches, and each song is played to its end.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class ConcertTests
    {
        static Sculpt Fresh(out List<double> pos, out List<double> nor, out List<double> col, out List<int> tri) { pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); return new Sculpt(pos, nor, col, tri); }

        static HouseLife Open(int grown, int children, out List<object> here)
        {
            var life = new HouseLife(Rooms.Sample(Rooms.ASSEMBLY), 1194); here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); }
            for (int k = 0; k < children; k++) { var h = new Kids.Kid { K = k, Ok = true }; here.Add(h); life.Enter(null, h, k, true); } return life;
        }

        [Test]
        public void TheRoomKeepsWithinItsWalls()
        {
            var p = Rooms.Sample(Rooms.ASSEMBLY).Nearer(0); Assert.IsTrue(p.Plays && !p.Lived && !p.Round && !p.Tap && !p.Rule); CollectionAssert.AreEqual(new[] { 1, 1, 4, 2 }, p.Holes.Select(h => h.Count)); int all = 0;
            foreach (var (name, make) in new (string, Action<Sculpt>)[] { ("floor", m => Herds.Roomfloor(m, p)), ("things", m => Herds.Roomthings(m, p)), ("right", m => Herds.Roomwall(m, p, 0)), ("left", m => Herds.Roomwall(m, p, 1)), ("front", m => Herds.Roomwall(m, p, 2)), ("back", m => Herds.Roomwall(m, p, 3)), ("curtain left", m => Herds.Curtainhalf(m, -1)), ("curtain right", m => Herds.Curtainhalf(m, 1)), ("waves", m => Herds.Stagewaves(m, 0)), ("waves", m => Herds.Stagewaves(m, 1)), ("waves", m => Herds.Stagewaves(m, 2)), ("ship", Herds.Stageship), ("moon", Herds.Papermoon), ("fence", Herds.Stagefence) })
            {
                make(Fresh(out var pos, out var nor, out var col, out var tri)); Assert.Greater(tri.Count, 0, name); all += tri.Count / 3; Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), name); int n = pos.Count / 3; Assert.IsTrue(tri.TrueForAll(q => q >= 0 && q < n), name);
                double u = 0, w = 0, top = 0, low = 0; for (int k = 0; k < pos.Count; k += 3) { u = Math.Max(u, Math.Abs(pos[k])); w = Math.Max(w, Math.Abs(pos[k + 2])); top = Math.Max(top, pos[k + 1]); low = Math.Min(low, pos[k + 1]); }
                double more = name == "things" ? .012 : .06; Assert.LessOrEqual(u, p.A + more, name + " to the side"); Assert.LessOrEqual(w, p.B + more, name + " to the front or the back"); Assert.LessOrEqual(top, name == "floor" ? .02 : name == "things" ? .86 : name.StartsWith("curtain") ? Rooms.RODY + .02 : Rooms.TALL + .05, name + " above"); Assert.GreaterOrEqual(low, name == "moon" ? -Rooms.RODY : -.05, name + " below");
            }
            Assert.Less(all, 110000);
        }

        // boards that are sawn out have a face before and one behind: from the benches one sees the painted side
        [Test]
        public void TheBoardsAreSeenFromTheBenches()
        {
            foreach (var (name, make, least) in new (string, Action<Sculpt>, double)[] { ("waves", m => Herds.Stagewaves(m, 0), .10), ("waves behind", m => Herds.Stagewaves(m, 2), .10), ("ship", Herds.Stageship, .06), ("moon", Herds.Papermoon, .004), ("fence", Herds.Stagefence, .05), ("curtain", m => Herds.Curtainhalf(m, 1), .02) })
            {
                make(Fresh(out var pos, out var nor, out _, out var tri)); double front = 0, back = 0; for (int k = 0; k < tri.Count; k += 3)
                {
                    int a = tri[k] * 3, b = tri[k + 1] * 3, c = tri[k + 2] * 3; double z = ((pos[b] - pos[a]) * (pos[c + 1] - pos[a + 1]) - (pos[b + 1] - pos[a + 1]) * (pos[c] - pos[a])) / 2; if (z > 0) front += z; else back -= z;
                    if (Math.Abs(z) > 1e-6 && Math.Abs(nor[a + 2] + nor[b + 2] + nor[c + 2]) > 1.5) Assert.AreEqual(Math.Sign(z), Math.Sign(nor[a + 2] + nor[b + 2] + nor[c + 2]), name + ": the light falls on the side one sees");
                }
                Assert.Greater(front, least, name); Assert.That(back / front, Is.InRange(.6, 1.6), name + " from behind");
            }
        }

        [Test]
        public void OneStandsAsHighAsTheStage()
        {
            Assert.AreEqual(Rooms.DECK, Rooms.Deckat(0, -.33)); Assert.AreEqual(0, Rooms.Deckat(0, .14)); Assert.AreEqual(0, Rooms.Deckat(1.3, -.29)); double last = Rooms.DECK; for (double u = .79; u < 1.05; u += .01) { double y = Rooms.Deckat(u, -.29); Assert.LessOrEqual(y, last + 1e-9); Assert.Less(last - y, .012, "no leap on the stairs"); last = y; } Assert.AreEqual(0, last);
        }

        [Test]
        public void TheNumbersFollowOneAnother()
        {
            var life = Open(6, 4, out var here); var p = life.P; var s = life.Show; var band = life.List[0]; var acts = new HashSet<int>(); var did = new HashSet<string>(); var cast = new HashSet<object>(); var words = new HashSet<string>(); double step = 0, ends = 0; int played = 0; Assert.IsNull(life.Cat); Assert.IsNotNull(s);
            Assert.AreEqual(Rooms.SHIP, s.Act); Assert.IsNotNull(s.A); Assert.IsNotNull(s.B); HouseLife.One a = s.A, b = s.B; var scene = s.Is; var began = new List<(HouseLife.One, double, double)>();
            for (int n = 0; n < 30 * 600; n++)
            {
                var was = life.List.Select(o => (o, o.U, o.W, o.Lift)).ToList(); int act = s.Act; life.Update(1 / 30.0, here.Contains); Assert.AreEqual(10, life.List.Count); foreach (var (o, u, w, y) in was) { step = Math.Max(step, TerraMath.JsHypot(o.U - u, o.W - w)); }
                if (s.A != a || s.B != b || s.Act != act) { Assert.AreEqual(0, s.Curtain, "they change behind the curtain"); a = s.A; b = s.B; } if (s.Is != scene) { if (scene == HouseLife.Scene.Playing) { ends = s.Lasts; Assert.AreEqual(HouseLife.Scene.Bowing, s.Is); foreach (var (o, u, w) in began) Assert.Less(TerraMath.JsHypot(o.U - u, o.W - w), .02, "at the end one stands where one began"); } scene = s.Is; if (scene == HouseLife.Scene.Playing) began = new[] { a, b }.Select(o => (o, o.U, o.W)).ToList(); }
                if (s.Is == HouseLife.Scene.Playing) { acts.Add(s.Act); played = s.Played; cast.Add(s.A.Who); cast.Add(s.B.Who); Assert.AreEqual(1, s.Curtain); Assert.IsTrue(s.A.Settled && s.B.Settled && band.Settled); } words.Add(life.Words()); Assert.Less(life.Words().Length, 105, life.Words());
                foreach (var o in life.List)
                {
                    if (o.Settled) did.Add(o.Does); Assert.IsTrue(Math.Abs(o.U) < p.A && Math.Abs(o.W) < p.B, o.Does); if (o.Settled && o.Place == "band") Assert.AreSame(band, o); bool stage = o.W < Rooms.STAGEFRONT && Math.Abs(o.U) < Rooms.STAGEHALF - .01; if (stage && s.Curtain > .3) Assert.IsTrue(o == s.A || o == s.B, o.Does + " on the stage");
                    double along = Math.Abs(o.U - was.Find(q => q.o == o).U); foreach (double x in new[] { -.470, .470 }) foreach (double z in new[] { .140, .355 }) Assert.IsFalse(along > .004 && Math.Abs(o.U - x) < .330 && Math.Abs(o.W - z) < .030, o.Does + " along a bench"); Assert.IsFalse(Math.Abs(o.U + 1.160) < .150 && Math.Abs(o.W + .430) < .110, o.Does + " on the table");
                    foreach (var q in life.List) if (q != o && q.Settled && o.Settled) Assert.Greater(TerraMath.JsHypot(o.U - q.U, o.W - q.W), .09, o.Does + " and " + q.Does);
                }
            }
            CollectionAssert.AreEquivalent(new[] { Rooms.MOON, Rooms.FENCE, Rooms.SHIP }, acts); Assert.Greater(played, 9); Assert.AreEqual(5, cast.Count, "all but the player take their turns"); Assert.Less(step, .06, "nobody leaps"); Assert.Greater(ends, 12);
            foreach (string w in new[] { "играет на аккордеоне", "поёт песню", "пляшет", "играет сценку", "хлопает артистам", "хлопает в такт", "слушает песню", "смотрит сценку", "кланяется", "ждёт начала", "пьёт чай из самовара", "читает афишу", "выбирает костюм" }) CollectionAssert.Contains(did, w); Assert.Greater(words.Count, 12);
        }

        // they clap when it is over, on the beat of the dance, and when the player touches the stage
        [Test]
        public void TheHallClaps()
        {
            var life = Open(4, 3, out var here); var s = life.Show; var h = new Homely { Tone = (f, d, v, t, to, w) => { }, Rustle = (f, to, d, v, q) => { } }; var by = new int[5, 3]; int cheered = 0; Assert.IsFalse(life.Grasp(life.List[1], 0, out _, out _) && !life.List[1].Settled);
            for (int n = 0; n < 30 * 240; n++)
            {
                int was = h.Claps; if (n == 30 * 20) { Assert.AreEqual(HouseLife.Scene.Playing, s.Is); life.Applaud(); } life.Update(1 / 30.0, here.Contains); h.Update(1 / 30.0, life); if (n >= 30 * 20 && n < 30 * 22) cheered += h.Claps - was; else if (n > 30 * 24) by[(int)s.Is, s.Act] += h.Claps - was;
                foreach (var o in life.List) if (life.Clapping(o)) { Assert.IsTrue(life.Grasp(o, n / 30.0, out var r, out var l)); Assert.AreEqual(0, r.X + l.X, 1e-9); Assert.That(l.X, Is.InRange(.005, .07)); }
            }
            Assert.Greater(cheered, 10); for (int k = 0; k < 3; k++) { Assert.Greater(by[(int)HouseLife.Scene.Bowing, k], 20, "after number " + k); Assert.AreEqual(0, by[(int)HouseLife.Scene.Making, k]); } Assert.Greater(by[(int)HouseLife.Scene.Playing, Rooms.FENCE], 20); Assert.AreEqual(0, by[(int)HouseLife.Scene.Playing, Rooms.MOON]); Assert.AreEqual(0, h.Crackles, "there is no stove");
        }

        [Test]
        public void OneAloneMayHaveTheStage()
        {
            var life = Open(1, 0, out var here); for (int n = 0; n < 30 * 60; n++) life.Update(1 / 30.0, here.Contains); StringAssert.Contains(Folk.Name(0), life.Words()); life = Open(2, 1, out here); for (int n = 0; n < 30 * 8; n++) life.Update(1 / 30.0, here.Contains); StringAssert.StartsWith(Folk.Name(1) + " играет сценку о море, " + Folk.Name(0) + " играет на аккордеоне. Зрителей:\u00a01", life.Words());
            life = Open(0, 3, out here); for (int n = 0; n < 30 * 60; n++) life.Update(1 / 30.0, here.Contains); StringAssert.StartsWith("Сцена пока пуста", life.Words()); Assert.AreEqual(0, life.Show.Played, "children look on, they do not play"); Assert.AreEqual(0, life.Show.Curtain);
            life = Open(5, 0, out here); for (int n = 0; n < 30 * 12; n++) life.Update(1 / 30.0, here.Contains); here.Remove(life.Show.A.Who); for (int n = 0; n < 30 * 90; n++) life.Update(1 / 30.0, here.Contains); Assert.AreEqual(4, life.List.Count); Assert.Greater(life.Show.Played, 1, "one is called away, the evening goes on");
        }

        [Test]
        public void EachSongIsPlayedToItsEnd()
        {
            Assert.AreEqual(3, Songbook.CONCERT.Length); foreach (var song in Songbook.CONCERT)
            {
                double now = 0; var L = new List<Played>(); var m = new Minstrel(5) { Now = () => now, For = () => SongFor.Rain, Send = L.Add }; m.Held = true; for (; now < 30; now += .05) m.Update(true); Assert.AreEqual(0, L.Count, "nothing of its own while the hall is open"); double from = now; m.Perform(song); double lasts = Minstrel.Lasts(song); Assert.That(lasts, Is.InRange(14, 45), song.Name);
                for (; now < from + lasts + 12; now += .05) m.Update(true); Assert.IsNull(m.Song); Assert.IsTrue(L.Exists(p => p.By == Instrument.Reed), "the accordion leads"); double end = L.Max(p => p.At) - from; Assert.That(end, Is.InRange(lasts - 6, lasts + 1), song.Name + ": the last note comes as they bow"); Assert.AreEqual(Minstrel.Arrange(song, new Random(1)).Notes.Count / (double)L.Count, 1, .35, "nothing is left out");
            }
        }

        [Test]
        public void ThePlaybillNamesTheNumbers()
        {
            Assert.AreEqual(3, HouseLife.BILL.Length); foreach (var b in HouseLife.BILL) StringAssert.StartsWith("«", b); var p = Rooms.Sample(Rooms.ASSEMBLY); Assert.AreEqual(4, Rooms.STAGESIGHTS.Length); foreach (var s in Rooms.STAGESIGHTS) Assert.IsTrue(Math.Abs(s[0]) < p.A && Math.Abs(s[2]) < p.B && s[1] > 0 && s[1] < Rooms.TALL);
        }
    }
}
