// The sawmill from within (step U1246): a log rolls from the slope on the carriage, goes through the blades tooth by tooth and becomes three boards that are carried to the bin of their wood; nothing leaps, nobody walks over the track, and
// the hands reach what they do.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class SawroomTests
    {
        static Sculpt Fresh(out List<double> pos, out List<double> nor, out List<double> col, out List<int> tri) { pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); return new Sculpt(pos, nor, col, tri); }
        static double Far(double[] a, double[] b) => Math.Sqrt(Math.Pow(a[0] - b[0], 2) + Math.Pow(a[1] - b[1], 2) + Math.Pow(a[2] - b[2], 2));

        [Test]
        public void AllOfItStandsBetweenTheWalls()
        {
            foreach (string model in new[] { Rooms.SAWMILL, Rooms.SAWMILL + "2" }) { var q = Rooms.Sample(model); Assert.IsTrue(q.Boards && q.Logs && !q.Irons && !q.Carves && !q.Weaves && !q.Bakes && !q.Horses && !q.Lived && !q.Round && !q.Class && !q.Tap && !q.Tower, model); } var p = Rooms.Sample(Rooms.SAWMILL); int all = 0;
            foreach (int side in new[] { 1, 2 }) { Assert.AreEqual(1, p.Holes[side].Count, "a window in wall " + side); Assert.Less(p.Low(side), p.Holes[side][0][2], "the wall goes down under its sill"); } Assert.AreEqual(0, p.Holes[0].Count + p.Holes[3].Count);
            var made = new List<(string name, Action<Sculpt> make)> { ("floor", m => Herds.Roomfloor(m, p)), ("walls", m => { for (int side = 0; side < 4; side++) Herds.Roomwall(m, p, side); }), ("things", m => Herds.Roomthings(m, p)), ("cuts", Herds.Sawkerf), ("sash", Herds.Sawsash), ("shaft", Herds.Sawshaft), ("rod", Herds.Sawrod), ("wheel", Herds.Sawwheel), ("seam", Herds.Sawseam), ("carriage", Herds.Sawtrolley), ("lever", Herds.Sawlever), ("ratchet", Herds.Sawratchet), ("stop", Herds.Sawstop), ("chip", Herds.Sawchip), ("heap", Herds.Sawheap), ("broom", Herds.Sawbroom) };
            for (int k = 0; k < Herds.LOGKINDS; k++) { int kind = k; made.Add(("log " + k, m => Herds.Sawlog(m, kind))); made.Add(("slab " + k, m => Herds.Sawslab(m, kind))); made.Add(("board " + k, m => Herds.Sawnboard(m, kind))); made.Add(("block " + k, m => Herds.Sawblock(m, kind))); }
            foreach (var (name, make) in made)
            {
                make(Fresh(out var pos, out var nor, out var col, out var tri)); Assert.Greater(tri.Count, 0, name); all += tri.Count / 3; Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), name); int n = pos.Count / 3; Assert.IsTrue(tri.TrueForAll(q => q >= 0 && q < n), name);
                if (name == "things") for (int k = 0; k < pos.Count; k += 3) { Assert.That(pos[k], Is.InRange(-p.A - .012, p.A + .012), $"through a side wall at {pos[k + 1]:F3}, {pos[k + 2]:F3}"); Assert.That(pos[k + 2], Is.InRange(-p.B - .018, p.B + .018), $"through a wall at {pos[k]:F3}, {pos[k + 1]:F3}"); Assert.That(pos[k + 1], Is.InRange(-.018, Rooms.TALL + .010), name); }
                if (name.StartsWith("log")) for (int k = 0; k < pos.Count; k += 3) { Assert.LessOrEqual(Math.Abs(pos[k]), Rooms.LOGHALF + .002, name); Assert.Less(TerraMath.JsHypot(pos[k + 1], pos[k + 2]), Rooms.LOGR * 1.12, name); } if (name.StartsWith("board")) for (int k = 0; k < pos.Count; k += 3) Assert.IsTrue(Math.Abs(pos[k]) < Rooms.LOGHALF + .003 && Math.Abs(pos[k + 1]) < Rooms.LOGR && Math.Abs(pos[k + 2]) < Rooms.BLADEGAP / 2, name);
            }
            Assert.Less(all, 110000); for (int k = 0; k < Rooms.BINS * Rooms.BINFUL; k++) for (int q = 0; q < k; q++) Assert.Greater(Far(Rooms.Binspot(k), Rooms.Binspot(q)), .020); Assert.AreEqual(4, Rooms.SAWSIGHTS.Length);
        }

        // the blades are always longer than the log is thick, and it goes past them from end to end; the belt is one closed line round both wheels
        [Test]
        public void TheBladesReachThroughTheLog()
        {
            var c = new HouseLife.Gangwork(); double low = 9, high = -9; for (int k = 0; k < 360; k++) { c.Angle = k * Math.PI / 180 / Rooms.SAWGEAR * 2; low = Math.Min(low, c.Sash); high = Math.Max(high, c.Sash); Assert.Less(c.Sash - Rooms.SASHHIGH + .012, Rooms.LOGY - Rooms.LOGR, "under the log"); Assert.Greater(c.Sash + Rooms.SASHHIGH - .012, Rooms.LOGY + Rooms.LOGR, "over the log"); } Assert.AreEqual(2 * Rooms.SAWSTROKE, high - low, .004);
            c.Feed = 0; Assert.Less(c.Carriage + Rooms.LOGHALF, -.01); c.Feed = 1; Assert.Greater(c.Carriage - Rooms.LOGHALF, .01); Assert.Greater(3 * Rooms.BLADEGAP, 1.2 * Rooms.LOGR); Assert.Less(3 * Rooms.BLADEGAP, 2 * Rooms.LOGR);
            double[] was = null; double around = 0; for (int k = 0; k <= 400; k++) { var at = Rooms.Beltspot(k / 400.0); double small = TerraMath.JsHypot(at[0], at[1] - Rooms.SAWSHAFT), big = TerraMath.JsHypot(at[0] - Rooms.FLYAT[0], at[1] - Rooms.FLYAT[1]); Assert.Greater(small, Rooms.PULLEYR - 1e-6); Assert.Greater(big, Rooms.FLYR - 1e-6); Assert.AreEqual(1, TerraMath.JsHypot(at[2], at[3]), 1e-6); if (was != null) { double d = TerraMath.JsHypot(at[0] - was[0], at[1] - was[1]); around += d; Assert.Less(d, Rooms.Beltlong / 400 * 1.02); } was = at; } Assert.AreEqual(Rooms.Beltlong, around, .002); Assert.Less(Far(Rooms.Beltspot(0), Rooms.Beltspot(1)), 1e-6);
        }

        static HouseLife Open(int grown, int children, out List<object> here, int seed = 1246, int order = 0)
        {
            var life = new HouseLife(Rooms.Sample(Rooms.SAWMILL), seed); if (order > 0) life.Order(order, true); here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < children; k++) { var h = new Kids.Kid { K = k, Ok = true }; here.Add(h); life.Enter(null, h, k, true); } return life;
        }
        static void Apart(HouseLife.Gangwork c, string when) { for (int k = 0; k < c.Boards.Count; k++) for (int q = 0; q < k; q++) if (c.Boards[k].At == HouseLife.Rests.Shelf && c.Boards[q].At == HouseLife.Rests.Shelf && c.Boards[k].Slot == c.Boards[q].Slot) Assert.Fail($"two boards in one place: {c.Boards[k].Slot}, {when}"); }

        [Test]
        public void ALogBecomesThreeBoards([Values(2, 1)] int grown, [Values(0, 2)] int children)
        {
            var life = Open(grown, children, out var here, 9 + grown); var c = life.Gang; Assert.IsNotNull(life.Cat); Assert.AreEqual(grown, life.Hands1); var did = new HashSet<string>(); var been = new HashSet<HouseLife.Sawsteps>(); var kinds = new HashSet<int>(); int hands = 0, logs = 0, put = 0; string worst = ""; var was = new Dictionary<string, double[]>(); var kept = new Dictionary<HouseLife.Woven, double[]>(); double leap = 0;
            for (int n = 0; n < 30 * 300; n++)
            {
                double feed = c.Feed; var step = c.Now; int kind = c.Kind, left = c.Left, rolled = c.Rolled; life.Update(1 / 30.0, here.Contains); been.Add(c.Now); foreach (var o in life.List) if (o.Settled || o.Leaves) did.Add(o.Does); Apart(c, c.Now + " at " + n / 30); foreach (var gone in kept.Keys.Where(b => !c.Boards.Contains(b)).ToList()) kept.Remove(gone);
                if (c.Now == HouseLife.Sawsteps.Saw && step == c.Now) { Assert.GreaterOrEqual(c.Feed, feed - 1e-9, "a log is not sewn together"); if (c.Feed > feed) Assert.Greater(c.Speed, 1, "the saw stands still"); } if (step == HouseLife.Sawsteps.Roll && c.Now == HouseLife.Sawsteps.Saw) { logs++; kinds.Add(c.Kind); Assert.AreEqual(3, c.Left); Assert.AreEqual(0, c.Feed, 1e-9); } if (c.Left < left) put++; Assert.That(c.Left, Is.InRange(0, 3)); Assert.That(c.Feed, Is.InRange(0, 1)); Assert.That(c.Dust, Is.InRange(.3, 1.2));
                void See(string name, double[] at, double most) { if (was.TryGetValue(name, out var b)) { double d = Far(at, b); if (d > most) worst += $"{name} {d:F3} at {c.Now} {c.T:F2}; "; } was[name] = (double[])at.Clone(); } See("carriage", new[] { c.Carriage, 0, 0 }, .03); See("lever", new[] { c.Lever[0], c.Lever[1], 0 }, .04); See("grip", new[] { c.Grip[0], c.Grip[1], 0 }, .02); See("file", c.File.At, .06); See("broom", c.Broom, .05);
                foreach (var b in c.Boards) { Assert.That(b.Dye, Is.InRange(0, 2)); var at = new[] { b.U, b.Y, b.W }; if (kept.TryGetValue(b, out var old)) leap = Math.Max(leap, Far(at, old)); kept[b] = at; if (b.At == HouseLife.Rests.Shelf) Assert.AreEqual(b.Dye, b.Slot / Rooms.BINFUL, "the bin of its wood"); }
                foreach (var o in life.List) if (life.Grasp(o, n / 30.0, out var r, out var l)) { hands++; foreach (var (h, side) in new[] { (r, -1), (l, 1) }) { double d = Math.Sqrt(Math.Pow(h.X - side * Grips.ARM_X, 2) + Math.Pow(h.Y - Grips.ARM_Y, 2) + h.Z * h.Z); Assert.LessOrEqual(d, Grips.REACH + 1e-3, o.Does); Assert.Greater(h.Z, -.02, o.Does + ": a hand behind"); } }
            }
            Assert.AreEqual("", worst.Length > 400 ? worst.Substring(0, 400) : worst); Assert.Less(leap, .07, "a board leaps"); Assert.AreEqual(3, kinds.Count, "each wood"); Assert.Greater(logs, grown == 2 ? 6 : 5); Assert.That(put, Is.InRange(3 * logs, 3 * logs + 3)); Assert.AreEqual(4, been.Count); Assert.Greater(c.Strokes, 300); Assert.Greater(hands, grown == 2 ? 7000 : 5000); if (grown == 2) Assert.Greater(c.Clicks, 30);
            foreach (var s in new[] { "спускает бревно с горки", "смотрит, как катится бревно", "сбрасывает горбыль", "снимает дубовую доску", "ставит берёзовую доску в стойку" }.Concat(grown == 2 ? new[] { "крутит маховик", "подаёт под пилу сосну", "точит запасную пилу" } : new[] { "крутит маховик, пилит сосну" }).Concat(children > 0 ? new[] { "подметает опилки", "строит башню из чурбачков", "любуется башней", "смеётся: башня рассыпалась" } : new string[0])) Assert.IsTrue(did.Contains(s), grown + " without: " + s + " of " + string.Join(", ", did));
        }

        // where the hands are: at the crank that goes round, at the lever that goes to and fro
        [Test]
        public void TheHandsGoWithTheCrank()
        {
            var life = Open(2, 0, out var here); var c = life.Gang; double most = 0, mostlever = 0; int seen = 0; for (int n = 0; n < 60 * 90; n++)
            {
                life.Update(1 / 60.0, here.Contains); foreach (var o in life.List) { if (!o.Settled || o.Place is not ("wheel" or "lever") || c.Now != HouseLife.Sawsteps.Saw || !life.Grasp(o, n / 60.0, out var r, out _)) continue; double cs = Math.Cos(o.Rot), sn = Math.Sin(o.Rot), u = o.U + r.X * cs + r.Z * sn, y = r.Y + o.Lift; var to = o.Place == "wheel" ? c.Grip : c.Lever; double d = TerraMath.JsHypot(u - to[0], y - to[1]); seen++; if (o.Place == "wheel") most = Math.Max(most, d); else mostlever = Math.Max(mostlever, d); }
            }
            Assert.Greater(seen, 3000); Assert.Less(most, .035, "beside the crank"); Assert.Less(mostlever, .035, "beside the lever");
        }

        // when a bin is full the two oldest boards make room; who comes for a board takes one of the wood there is most of
        [Test]
        public void TheBinsDoNotRunOver()
        {
            var life = Open(2, 0, out var here, 4, 1); var c = life.Gang; for (int n = 0; n < 30 * 240; n++) { life.Update(1 / 30.0, here.Contains); for (int k = 0; k < Rooms.BINS; k++) Assert.LessOrEqual(c.Of(k), Rooms.BINFUL); Apart(c, "full"); } Assert.Greater(c.Of(0), 1); int sold = 0; var did = new HashSet<string>(); var kept = new Dictionary<HouseLife.Woven, double[]>(); double leap = 0;
            for (int k = 2; k < 4; k++) { var next = new Folk.Person(); here.Add(next); Assert.IsTrue(life.Enter(next, null, k, false).Buyer); } for (int n = 0; n < 30 * 150; n++) { life.Update(1 / 30.0, here.Contains); sold = Math.Max(sold, c.On(HouseLife.Rests.Sold)); foreach (var o in life.List) did.Add(o.Does); foreach (var b in c.Boards) { var at = new[] { b.U, b.Y, b.W }; if (kept.TryGetValue(b, out var old)) leap = Math.Max(leap, Far(at, old)); kept[b] = at; } }
            Assert.Greater(sold, 0); Assert.Less(leap, .07, "what one has taken does not fly to the other"); Assert.AreEqual(2, life.List.Count, "both went out"); Assert.AreEqual(0, c.On(HouseLife.Rests.Sold)); foreach (var s in new[] { "смотрит, как пилят", "выбирает доску" }) Assert.IsTrue(did.Contains(s), s + " of " + string.Join(", ", did));
        }

        [Test]
        public void NobodyWalksOverTheTrack()
        {
            double step = 0; var life = Open(3, 2, out var here, 5); int k1 = 3, sold = 0; for (int n = 0; n < 30 * 420; n++)
            {
                var was = life.List.Select(o => (o, o.U, o.W)).ToList(); life.Update(1 / 30.0, here.Contains); foreach (var (o, u, w) in was) step = Math.Max(step, TerraMath.JsHypot(o.U - u, o.W - w));
                foreach (var o in life.List)
                {
                    double wide = o.Child ? .035 : .055; Assert.IsFalse(Math.Abs(o.U) < .52 && Math.Abs(o.W - Rooms.SAWLINE) < .052 + wide, $"on the track: {o.Does} {o.U:F3} {o.W:F3}"); Assert.IsFalse(Math.Abs(o.U - Rooms.FLYAT[0]) < Rooms.FLYR - .03 + wide && Math.Abs(o.W - Rooms.BELTW) < .012 + wide, $"in the wheel: {o.Does} {o.U:F3} {o.W:F3}"); Assert.IsFalse(o.U < -.10 && o.U > -.50 && o.W < -.08, "on the slope: " + o.Does);
                    if (o.Child) continue; foreach (var q in life.List) if (q != o && !q.Child && q.Settled && o.Settled) Assert.Greater(TerraMath.JsHypot(o.U - q.U, o.W - q.W), .10, o.Does + " and " + q.Does);
                }
                if (life.List.Count < 5) { sold++; here.RemoveAll(x => x is Folk.Person && life.List.TrueForAll(o => o.Who != x)); var f = new Folk.Person(); here.Add(f); var next = life.Enter(f, null, k1++, false); Assert.IsTrue(next.Buyer, "the sawyers stay at their work, who comes in wants a board"); } Assert.AreEqual(2, life.Hands1);
            }
            Assert.Less(step, .06, "nobody leaps"); Assert.Greater(sold, 4);
        }

        // who is called away leaves nothing in the air: the boards stand in their bins, the file lies on the bench, the wheel runs down
        [Test]
        public void TheWorkIsLeftInOrder()
        {
            foreach (HouseLife.Sawsteps at in Enum.GetValues(typeof(HouseLife.Sawsteps)))
            {
                var life = Open(2, 1, out var here, 3); var c = life.Gang; int n = 0; while (n++ < 30 * 200 && c.Now != at) life.Update(1 / 30.0, here.Contains); Assert.AreEqual(at, c.Now); for (n = 0; n < 15; n++) life.Update(1 / 30.0, here.Contains); here.Clear(); for (n = 0; n < 30 * 40 && life.List.Count > 0; n++) { life.Update(1 / 30.0, here.Contains); Assert.IsTrue(life.List.TrueForAll(o => o.Does == "выходит с лесопилки"), life.List.Count == 0 ? "" : life.List[0].Does); }
                Assert.AreEqual(0, life.List.Count); for (n = 0; n < 600; n++) life.Update(1 / 30.0, here.Contains); Assert.IsTrue(c.Boards.TrueForAll(b => b.At == HouseLife.Rests.Shelf && Far(new[] { b.U, b.Y, b.W }, Rooms.Binspot(b.Slot)) < .01), at + ": a board hangs in the air"); Assert.AreEqual(0, c.Speed, at + ": the wheel turns by itself"); Assert.Less(c.File.At[1], .17); Assert.Less(c.Broom[1], .01); Assert.AreEqual(1, c.Rolls, 1e-9); Assert.AreEqual(0, c.Slide, 1e-9); Apart(c, at + "");
                var f = new Folk.Person(); here.Add(f); life.Enter(f, null, 0, false); int was = c.Clacks; for (n = 0; n < 30 * 200 && c.Clacks < was + 5; n++) life.Update(1 / 30.0, here.Contains); Assert.GreaterOrEqual(c.Clacks, was + 5, "whoever comes next goes on: " + at);
            }
        }

        // «Заказать»: the slope is filled with the wood that was asked for; it was asked for before he came: so it is already
        [Test]
        public void WhatIsAskedForIsSawn([Values(1, 2, 3)] int wish)
        {
            var of = Orders.Of(Rooms.Sample(Rooms.SAWMILL)); Assert.AreEqual(4, of.Names.Length); Assert.AreEqual(4, of.Now.Length); Assert.AreEqual(4, of.Says.Distinct().Count()); Assert.IsNull(of.Colours);
            var life = Open(2, 0, out var here, 6); var c = life.Gang; for (int n = 0; n < 60; n++) life.Update(1 / 30.0, here.Contains); int kind = c.Kind; life.Order(wish); Assert.AreEqual(kind, c.Kind, "the log under the saw stays what it is"); Assert.IsTrue(c.Deck.All(k => k == wish - 1), "the logs on the slope"); int right = 0; for (int n = 0; n < 30 * 120; n++) { bool had = c.Has; life.Update(1 / 30.0, here.Contains); if (!had && c.Has) { right++; Assert.AreEqual(wish - 1, c.Kind); } } Assert.Greater(right, 1); Assert.Greater(c.Of(wish - 1), 1);
            Assert.IsTrue(Open(1, 0, out _, 7, wish).Gang.Deck.All(k => k == wish - 1));
        }

        // a tower of odd ends: each block goes up from the floor, the tower stands, sways and falls, and the blocks lie there as before
        [Test]
        public void TheTowerFalls()
        {
            var c = new HouseLife.Gangwork(); var was = new double[HouseLife.BLOCKS][]; double leap = 0, high = 0, end = 0; for (c.Tower = 0; HouseLife.Towertime(c) >= end; c.Tower += 1 / 60.0) { end = HouseLife.Towertime(c); for (int k = 0; k < was.Length; k++) { var at = HouseLife.Blockspot(c, k, out double turn); Assert.IsFalse(double.IsNaN(at[0] + at[1] + at[2] + turn)); Assert.GreaterOrEqual(at[1], Herds.BLOCK - 1e-9, "in the floor"); Assert.Less(TerraMath.JsHypot(at[0] - Rooms.TOWERAT[0], at[2] - Rooms.TOWERAT[1]), .11); if (was[k] != null) leap = Math.Max(leap, Far(at, was[k])); was[k] = at; high = Math.Max(high, at[1]); } if (c.Tower > 60) break; }
            Assert.Less(leap, .025, "a block leaps"); Assert.Greater(high, Herds.BLOCK * (2 * HouseLife.BLOCKS - 1) - .001); Assert.Greater(end, HouseLife.BLOCKS * HouseLife.BLOCKTIME + 4); c.Tower = 0; for (int k = 0; k < was.Length; k++) Assert.Less(Far(HouseLife.Blockspot(c, k, out _), was[k]), .002, "they lie where they lay");
        }

        [Test]
        public void ItIsHeard()
        {
            var life = Open(2, 1, out var here); int tones = 0, hisses = 0; var h = new Homely { Tone = (f, d, v, t, to, w) => { tones++; Assert.Less(v, .02); }, Rustle = (f, to, d, v, q) => { hisses++; Assert.Less(v, .03); } }; for (int n = 0; n < 30 * 120; n++) { life.Update(1 / 30.0, here.Contains); h.Update(1 / 30.0, life); } Assert.Greater(h.Cuts1, 60, "the saw"); Assert.Greater(h.Thuds, 2, "the logs"); Assert.Greater(h.Boards1, 6, "the boards"); Assert.Greater(tones, 60); Assert.Greater(hisses, 100);
        }

        // the roof, the page's round blade and the bright box within the logs go; the log on its sled and the boards of the yard stay
        [Test]
        public void TheYardKeepsItsLog()
        {
            var p = Rooms.Sample(Rooms.SAWMILL); var xyz = new List<float>(); void Tri(double u, double y, double w, double tall, double deep) { foreach (double q in new[] { u, y + p.Floor, w, u + .02, y + p.Floor, w + deep, u, y + tall + p.Floor, w }) xyz.Add((float)q); } Tri(-.2, .50, p.W0 + .1, .3, 0); Tri(-.5, .01, p.W1 + Rooms.SAWYARD + .15, .1, .05); Tri(.1, .05, p.W1, .2, 0); Tri(-.75, -.03, p.W0 + .035, .6, .85); Tri(-.7, .01, p.W0 - .02, .08, .9);
            CollectionAssert.AreEqual(new[] { true, false, true, true, false }, Rooms.Posts(xyz.ToArray(), Enumerable.Range(0, 15).ToArray(), p, 0));
        }

        [Test]
        public void TheCardIsShortEnough()
        {
            var life = Open(3, 1, out var here); for (int n = 0; n < 30 * 300; n++) { life.Update(1 / 30.0, here.Contains); if (life.List.Count < 4) { here.RemoveAll(x => x is Folk.Person && life.List.TrueForAll(o => o.Who != x)); var f = new Folk.Person(); here.Add(f); life.Enter(f, null, 2, false); } Assert.Less(life.Words().Length, 170, life.Words()); }
            life = Open(1, 0, out here); life.Update(1 / 30.0, here.Contains); StringAssert.EndsWith("спит на мешках с опилками", life.Words());
        }
    }
}
