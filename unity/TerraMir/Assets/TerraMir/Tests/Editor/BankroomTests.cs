// The port bank from within (step U1248): the safe is as full as the settlement is rich, the piece on the press as far as the next mark, a mark that is ready comes to the tray and, fetched, to the velvet; the bag goes its round from the
// safe over the counter and the scales; nothing leaps, nobody walks through the counter, the hands reach what they hold.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class BankroomTests
    {
        static Sculpt Fresh(out List<double> pos, out List<double> nor, out List<double> col, out List<int> tri) { pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); return new Sculpt(pos, nor, col, tri); }
        static double Far(double[] a, double[] b) => Math.Sqrt(Math.Pow(a[0] - b[0], 2) + Math.Pow(a[1] - b[1], 2) + Math.Pow(a[2] - b[2], 2));

        [Test]
        public void AllOfItStandsBetweenTheWalls()
        {
            var p = Rooms.Sample(Rooms.BANKHOUSE); Assert.IsTrue(p.Tills && !p.Stores && !p.Boards && !p.Irons && !p.Carves && !p.Weaves && !p.Bakes && !p.Horses && !p.Lived && !p.Round && !p.Class && !p.Tap && !p.Tower); Assert.AreEqual(0, p.Holes.Sum(h => h.Count), "a bank without windows"); int all = 0;
            var made = new List<(string name, Action<Sculpt> make)> { ("floor", m => Herds.Roomfloor(m, p)), ("walls", m => { for (int side = 0; side < 4; side++) Herds.Roomwall(m, p, side); }), ("things", m => Herds.Roomthings(m, p)), ("coin", Herds.Bankcoin), ("pair", Herds.Bankpair), ("leaf", m => Herds.Bankleaf(m, 1)), ("other leaf", m => Herds.Bankleaf(m, -1)), ("screw", Herds.Bankscrew), ("beam", Herds.Bankbeam), ("pan", Herds.Bankpan), ("box", Herds.Bankbox), ("hand", Herds.Bankhand), ("pig", Herds.Bankpig), ("brush", Herds.Bankbrush), ("note", Herds.Banknote) };
            void Many(string name, int n, Action<Sculpt, int> draw) { for (int k = 0; k < n; k++) { int kind = k; made.Add((name + " " + k, m => draw(m, kind))); } } Many("mark", Rooms.MARKSTEPS + 1, Herds.Bankmark); Many("bag", 3, Herds.Bankbag); Many("kept", Herds.KEEPS, Herds.Bankkeep); Many("weight", HouseLife.WEIGHTS, Herds.Bankweight); Many("disc", Herds.BANKDISCS, Herds.Bankdisc);
            foreach (var (name, make) in made)
            {
                make(Fresh(out var pos, out var nor, out var col, out var tri)); Assert.Greater(tri.Count, 0, name); all += tri.Count / 3; Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), name); int n = pos.Count / 3; Assert.IsTrue(tri.TrueForAll(q => q >= 0 && q < n), name);
                if (name == "things") for (int k = 0; k < pos.Count; k += 3) { Assert.That(pos[k], Is.InRange(-p.A - .012, p.A + .012), $"through a side wall at {pos[k + 1]:F3}, {pos[k + 2]:F3}"); Assert.That(pos[k + 2], Is.InRange(-p.B - .018, p.B + .018), $"through a wall at {pos[k]:F3}, {pos[k + 1]:F3}"); Assert.That(pos[k + 1], Is.InRange(-.018, Rooms.TALL + .010), name); }
                // the stacks fit under the shelf over them, what is kept into its box
                if (name == "pair") for (int k = 0; k < pos.Count; k += 3) { Assert.Less(pos[k + 1], Rooms.SAFEY[2] - Rooms.SAFEY[1] - .020); Assert.Less(Math.Abs(pos[k]), .0285 / 2); } if (name.StartsWith("kept")) for (int k = 0; k < pos.Count; k += 3) { Assert.Less(Math.Abs(pos[k]), .0185, name); Assert.Less(Math.Abs(pos[k + 2]), .0175, name); Assert.That(pos[k + 1], Is.InRange(-.001, .032), name); }
            }
            Assert.Less(all, 90000); Assert.AreEqual(7, Rooms.BANKSIGHTS.Length); Assert.AreEqual(9, Enumerable.Range(0, Rooms.CELLROWS * Rooms.CELLCOLS).Count(Rooms.Cellopens));
        }

        [Test]
        public void TheSafeIsAsFullAsTheSettlementIsRich()
        {
            Assert.AreEqual(0, Rooms.Hoard(0)); Assert.AreEqual(1, Rooms.Hoard(1)); Assert.AreEqual(Rooms.PAIRS, Rooms.Hoard(8000)); Assert.AreEqual(Rooms.PAIRS, Rooms.Hoard(2000000000)); int was = 0; for (int k = 0; k < 9000; k += 7) { int now = Rooms.Hoard(k); Assert.GreaterOrEqual(now, was); was = now; } Assert.That(Rooms.Hoard(300), Is.InRange(5, 8));
            for (int k = 0; k < Rooms.PAIRS; k++) { var at = Rooms.Pairspot(k); Assert.Less(Math.Abs(at[0] - Rooms.SAFEU), Rooms.SAFEHALF - .020); for (int q = 0; q < k; q++) Assert.Greater(Far(at, Rooms.Pairspot(q)), .0284); } for (int k = 0; k < Rooms.PEGS; k++) for (int q = 0; q < k; q++) Assert.Greater(Far(Rooms.Pegspot(Rooms.Sample(Rooms.BANKHOUSE), k), Rooms.Pegspot(Rooms.Sample(Rooms.BANKHOUSE), q)), .05);
            var c = new HouseLife.Bankwork(); foreach (var (part, ready, want) in new[] { (0.0, 0, 0), (.32, 0, 0), (.34, 1, 1), (.67, 1, 2), (.999, 0, 2), (1, 2, -1) }) { c.Part = part; c.Ready = ready; Assert.AreEqual(want, HouseLife.Pieced(c)); }
        }

        static HouseLife Open(int grown, int children, out List<object> here, int seed = 1248, int coins = 900, int marks = 3, int ready = 0, double part = .4)
        {
            var life = new HouseLife(Rooms.Sample(Rooms.BANKHOUSE), seed); life.Banked(coins, marks, ready, part); here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < children; k++) { var h = new Kids.Kid { K = k, Ok = true }; here.Add(h); life.Enter(null, h, k, true); } return life;
        }
        // nobody goes through the counter, the safe, the press, the boxes, the bench and the pig's stand
        static readonly (string name, double u0, double u1, double w0, double w1)[] BLOCKS = { ("the counter", -.442, .134, .003, .088), ("the safe", -.272, .002, -.423, -.268), ("the press", .291, .415, -.257, -.073), ("the boxes", -.442, -.388, .113, .397), ("the cabinet", .105, .305, -.423, -.343), ("the stand", .365, .442, .018, .072) };

        [Test]
        public void TheBagGoesItsRound([Values(2, 1)] int grown, [Values(0, 2)] int children)
        {
            var life = Open(grown, children, out var here, 7 + grown); var c = life.Bank; Assert.IsNotNull(life.Cat); Assert.AreEqual(grown, life.Hands1); var did = new HashSet<string>(); var now = new HashSet<HouseLife.Tellings>(); var was = new Dictionary<string, double[]>(); var kept = new Dictionary<HouseLife.Woven, double[]>(); string worst = "", who = ""; double leap = 0, alone = 0, lean = 0, most = 0; int hands = 0, came = 0, k0 = 40;
            for (int n = 0; n < 30 * 420; n++)
            {
                if (grown > 1 && life.List.Count(o => o.Buyer) < 2) { alone += 1 / 30.0; if (alone > 4) { alone = 0; var f = new Folk.Person(); here.Add(f); Assert.IsTrue(life.Enter(f, null, k0++, false).Buyer); came++; } }
                life.Update(1 / 30.0, here.Contains); now.Add(c.Now); lean = Math.Max(lean, Math.Abs(c.Lean)); most = Math.Max(most, HouseLife.Screwed(c)); foreach (var o in life.List) if (o.Comes <= 0) did.Add(o.Does); foreach (var gone in kept.Keys.Where(b => !c.Goods.Contains(b)).ToList()) kept.Remove(gone);
                void See(string name, double[] at, double far) { if (at == null) { was.Remove(name); return; } if (was.TryGetValue(name, out var b)) { double d = Far(at, b); if (d > far) worst += $"{name} {d:F3} at {n / 30.0:F1} {c.Now} {c.T:F2}; "; } was[name] = (double[])at.Clone(); }
                See("quill", c.Quill.At, .09); See("brush", c.Brush.At, .07); for (int k = 0; k < HouseLife.COINS; k++) See("coin " + k, HouseLife.Coinspot(c, k), .022); for (int k = 0; k < HouseLife.DISCS; k++) See("disc " + k, HouseLife.Discspot(c, k), .020); for (int k = 0; k < HouseLife.WEIGHTS; k++) See("weight " + k, HouseLife.Weightspot(c, k), .020); See("pig's coin", HouseLife.Pigcoin(c), .012);
                foreach (var b in c.Goods) { var at = new[] { b.U, b.Y, b.W }; if (kept.TryGetValue(b, out var old)) { double d = Far(at, old); if (d > leap) { leap = d; who = $"{b.Dye} {b.At} {b.Slot} at {n / 30.0:F2} {c.Now} {c.T:F2}: {old[0]:F3} {old[1]:F3} {old[2]:F3} to {at[0]:F3} {at[1]:F3} {at[2]:F3}"; } } kept[b] = at; Assert.That(b.Y, Is.InRange(-.001, .60)); }
                foreach (var o in life.List) { if (o.Stance != Figure.Stance.Sit) foreach (var (name, u0, u1, w0, w1) in BLOCKS) if (o.U > u0 && o.U < u1 && o.W > w0 && o.W < w1) Assert.Fail($"{o.Does}: in {name} at {o.U:F3}, {o.W:F3}, {n / 30.0:F1}"); Assert.That(o.U, Is.InRange(-.42, .42)); Assert.That(o.W, Is.InRange(-.40, .40)); }
                foreach (var o in life.List) if (life.Grasp(o, n / 30.0, out var r, out var l)) { hands++; foreach (var (h, side) in new[] { (r, -1), (l, 1) }) { double d = Math.Sqrt(Math.Pow(h.X - side * Grips.ARM_X, 2) + Math.Pow(h.Y - Grips.ARM_Y, 2) + h.Z * h.Z); Assert.LessOrEqual(d, Grips.REACH + 1e-3, o.Does); Assert.Greater(h.Z, -.02, o.Does + ": a hand behind"); } }
            }
            Assert.AreEqual("", worst.Length > 500 ? worst.Substring(0, 500) : worst); Assert.Less(leap, .07, "a thing leaps: " + who); Assert.AreEqual(9, now.Count, string.Join(", ", now)); Assert.That(lean, Is.InRange(.10, .27), "the scales"); Assert.AreEqual(1, most, 1e-9); Assert.Greater(c.Strokes, 20); Assert.Greater(c.Clinks, 60); Assert.Greater(c.Scratches, 10); Assert.Greater(hands, 9000); Assert.IsFalse(did.Contains(""), "somebody does nothing that has a name");
            foreach (string s in new[] { "достаёт мешочек из сейфа", "высыпает монеты", "считает монеты: 16", "складывает монеты в мешочек", "взвешивает мешочек", "убирает мешочек в сейф", "чеканит на марке якорь", "чистит марку щёткой", "разглядывает марку" }.Concat(children > 0 ? new[] { "бросает монетку в копилку", "слушает, как звенит копилка", "строит башню из деревянных монет", "любуется башней", "смеётся: башня рассыпалась" } : new string[0])) Assert.IsTrue(did.Contains(s), grown + " without: " + s + " of " + string.Join(", ", did.Take(70)));
            if (grown > 1) { Assert.Greater(came, 8); foreach (string s in new[] { "отдаёт мешочек на хранение", "пишет расписку", "получает расписку", "уходит с распиской", "открывает свою ячейку", "кладёт ", "запирает ячейку", "ждёт своей очереди" }) Assert.IsTrue(did.Any(d => d.StartsWith(s)), "without: " + s + " of " + string.Join(", ", did.Take(70))); }
        }

        // a mark that is ready is carried to the tray, by whoever is here; what is fetched flies to the velvet
        [Test]
        public void TheMarksComeAndGo([Values(2, 1, 0)] int grown)
        {
            var life = Open(grown, 0, out var here, 3, marks: 4, ready: 0, part: .98); var c = life.Bank; void Run(double seconds) { for (int n = 0; n < seconds * 30; n++) life.Update(1 / 30.0, here.Contains); } Run(20); Assert.AreEqual(4, c.Of(HouseLife.MARK, HouseLife.Rests.Loom)); Assert.AreEqual(0, c.Of(HouseLife.MARK, HouseLife.Rests.Shelf)); life.Banked(900, 4, 1, .0); var did = new HashSet<string>(); int after = 0; for (; after < 30 * 80 && c.Of(HouseLife.MARK, HouseLife.Rests.Shelf) < 1; after++) { life.Update(1 / 30.0, here.Contains); foreach (var o in life.List) did.Add(o.Does); } Assert.AreEqual(1, c.Of(HouseLife.MARK, HouseLife.Rests.Shelf), "no mark in the tray"); Run(3); if (grown > 0) Assert.IsTrue(did.Contains("несёт готовую марку"), string.Join(", ", did)); if (grown == 2) Assert.Less(after, 30 * 12);
            life.Banked(900, 4, 2, 1); Run(90); Assert.AreEqual(2, c.Of(HouseLife.MARK, HouseLife.Rests.Shelf)); Assert.AreEqual(-1, HouseLife.Pieced(c)); var tray = c.Goods.Where(b => b.Dye == HouseLife.MARK && b.At == HouseLife.Rests.Shelf).ToList(); Assert.AreEqual(2, tray.Select(b => b.Slot).Distinct().Count()); life.Banked(900, 6, 0, 0); Run(2.4); Assert.IsTrue(tray.All(b => b.At == HouseLife.Rests.Loom), "those from the tray hang on the velvet"); Assert.AreEqual(6, c.Of(HouseLife.MARK, HouseLife.Rests.Loom)); Assert.AreEqual(6, c.Goods.Where(b => b.At == HouseLife.Rests.Loom && b.Dye == HouseLife.MARK).Select(b => b.Slot).Distinct().Count()); foreach (var b in tray) Assert.AreEqual(1, b.Up, .02, "it hangs upright");
            life.Banked(900, 5, 0, .1); Run(3); Assert.AreEqual(5, c.Of(HouseLife.MARK, HouseLife.Rests.Loom), "one was spent"); var rich = Open(0, 0, out here, 5, 20, 40, 2, 1); Assert.AreEqual(Rooms.PEGS, rich.Bank.Of(HouseLife.MARK, HouseLife.Rests.Loom)); rich.Banked(20, 42, 0, 0); for (int n = 0; n < 90; n++) rich.Update(1 / 30.0, here.Contains); Assert.AreEqual(Rooms.PEGS, rich.Bank.Goods.Count(b => b.Dye == HouseLife.MARK), "the velvet is full: they are laid away");
        }

        // the safe opens for the player; the stacks grow and dwindle with the coins; the pig jingles
        [Test]
        public void TheSafeOpensForWhoeverLooks()
        {
            var life = Open(0, 0, out var here, coins: 100); var c = life.Bank; void Run(double seconds) { for (int n = 0; n < seconds * 30; n++) life.Update(1 / 30.0, here.Contains); } Run(1); Assert.AreEqual(0, c.Opened); c.Shown = true; Run(1); Assert.AreEqual(1, c.Opened); Assert.AreEqual(1, c.Doors); double was = c.Pile; life.Banked(4000, 3, 0, .5); Run(.5); Assert.That(c.Pile, Is.InRange(was + .5, Rooms.Hoard(4000) - .5)); Run(3); Assert.AreEqual(Rooms.Hoard(4000), c.Pile, 1e-6); life.Banked(0, 3, 0, .5); Run(4); Assert.AreEqual(0, c.Pile, 1e-6); c.Shown = false; Run(1); Assert.AreEqual(0, c.Opened);
            int rings = c.Jingles; life.Jingle(); Assert.AreEqual(rings + 1, c.Jingles); life.Jingle(); Assert.AreEqual(rings + 1, c.Jingles, "once is enough"); Run(1); life.Jingle(); Assert.AreEqual(rings + 2, c.Jingles);
        }

        // the sounds of it: coins, strokes, the pig
        [Test]
        public void ItSounds()
        {
            var life = Open(2, 2, out var here); var sounds = new Homely(5); for (int n = 0; n < 30 * 60; n++) { life.Update(1 / 30.0, here.Contains); sounds.Update(1 / 30.0, life); } Assert.Greater(sounds.Clinks5, 10); Assert.Greater(sounds.Strokes5, 5); Assert.Greater(sounds.Jingles5, 3);
        }
    }
}
