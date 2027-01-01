// The store from within (step U1247): on its shelves lies what the settlement has; what somebody brings goes over the pallet to its place, what somebody asks for comes from there; nothing leaps, nothing hangs in the air, nobody walks
// through the shelves, the hands reach what they carry, and the mouse is gone as soon as somebody comes by.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class StoreroomTests
    {
        static Sculpt Fresh(out List<double> pos, out List<double> nor, out List<double> col, out List<int> tri) { pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); return new Sculpt(pos, nor, col, tri); }
        static double Far(double[] a, double[] b) => Math.Sqrt(Math.Pow(a[0] - b[0], 2) + Math.Pow(a[1] - b[1], 2) + Math.Pow(a[2] - b[2], 2));

        [Test]
        public void AllOfItStandsBetweenTheWalls()
        {
            foreach (string model in new[] { Rooms.STOREHOUSE, Rooms.STOREHOUSE + "2" }) { var q = Rooms.Sample(model); Assert.IsTrue(q.Stores && !q.Boards && !q.Irons && !q.Carves && !q.Weaves && !q.Bakes && !q.Horses && !q.Lived && !q.Round && !q.Class && !q.Tap && !q.Tower, model); } var p = Rooms.Sample(Rooms.STOREHOUSE); int all = 0; Assert.AreEqual(1, p.Holes[0].Count, "the window on the right"); Assert.Less(p.Low(0), p.Holes[0][0][2]); Assert.AreEqual(0, p.Holes[1].Count + p.Holes[2].Count + p.Holes[3].Count);
            var made = new List<(string name, Action<Sculpt> make)> { ("floor", m => Herds.Roomfloor(m, p)), ("walls", m => { for (int side = 0; side < 4; side++) Herds.Roomwall(m, p, side); }), ("things", m => Herds.Roomthings(m, p)), ("chalk", Herds.Storebar), ("quill", Herds.Storequill), ("slate", Herds.Storeslate), ("crumb", Herds.Storecrumb), ("mouse", Herds.Storemouse), ("stool", Herds.Storestool), ("red apple", m => Herds.Storeapple(m, true)), ("green apple", m => Herds.Storeapple(m, false)) };
            for (int k = 0; k < Herds.FOODKINDS; k++) { int kind = k; made.Add(("crate " + k, m => Herds.Storecrate(m, kind))); } for (int k = 0; k < 3; k++) { int kind = k; made.Add(("chair " + k, m => Herds.Storechair(m, kind))); made.Add(("stone " + k, m => Herds.Storestone(m, kind))); } for (int k = 0; k < Herds.ROLLDYES; k++) { int kind = k; made.Add(("roll " + k, m => Herds.Storeroll(m, kind))); }
            foreach (var (name, make) in made)
            {
                make(Fresh(out var pos, out var nor, out var col, out var tri)); Assert.Greater(tri.Count, 0, name); all += tri.Count / 3; Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), name); int n = pos.Count / 3; Assert.IsTrue(tri.TrueForAll(q => q >= 0 && q < n), name);
                if (name == "things") for (int k = 0; k < pos.Count; k += 3) { Assert.That(pos[k], Is.InRange(-p.A - .012, p.A + .012), $"through a side wall at {pos[k + 1]:F3}, {pos[k + 2]:F3}"); Assert.That(pos[k + 2], Is.InRange(-p.B - .018, p.B + .018), $"through a wall at {pos[k]:F3}, {pos[k + 1]:F3}"); Assert.That(pos[k + 1], Is.InRange(-.018, Rooms.TALL + .010), name); }
                // a crate fits between two shelves and two posts, a chair under the cloth
                if (name.StartsWith("crate")) for (int k = 0; k < pos.Count; k += 3) { Assert.LessOrEqual(Math.Abs(pos[k]), .0615, name); Assert.LessOrEqual(Math.Abs(pos[k + 2]), .058, name); Assert.That(pos[k + 1], Is.InRange(-.002, .136), name); } if (name.StartsWith("chair")) for (int k = 0; k < pos.Count; k += 3) { Assert.Less(Math.Abs(pos[k]), .0525, name); Assert.Less(pos[k + 1], Rooms.CLOTHY[0] - .020, name); }
            }
            Assert.Less(all, 110000); Assert.AreEqual(Rooms.GOODS + 1, Rooms.STORESIGHTS.Length);
        }

        // each piece has a place of its own in the room, on the floor or a shelf; of little one piece is seen, of nothing none
        [Test]
        public void WhatIsSeenIsWhatThereIs()
        {
            var p = Rooms.Sample(Rooms.STOREHOUSE); for (int kind = 0; kind < Rooms.GOODS; kind++)
            {
                for (int k = 0; k < Rooms.STACKED[kind]; k++) { var at = Rooms.Storespot(kind, k); Assert.That(at[0], Is.InRange(-p.A + .02, p.A - .02)); Assert.That(at[2], Is.InRange(-p.B + .02, p.B - .02)); Assert.Greater(at[1], 0); for (int q = 0; q < k; q++) Assert.Greater(Far(at, Rooms.Storespot(kind, q)), .013, kind + ": " + k + " in " + q); var stand = Rooms.Storestand(kind, k); double du = at[0] - stand[0], dw = at[2] - stand[1]; Assert.That(TerraMath.JsHypot(du, dw), Is.InRange(.09, .29), $"from where he stands to {kind}, {k}"); Assert.Less(Math.Abs(Stroll.Wrap(Math.Atan2(du, dw) - stand[2])), .75, $"he looks at {kind}, {k}"); }
                Assert.AreEqual(0, Rooms.Stacks(0, 0, kind)); Assert.AreEqual(1, Rooms.Stacks(1, .01, kind)); Assert.AreEqual(Rooms.STACKED[kind], Rooms.Stacks(70, 1, kind)); int was = 0; for (int k = 1; k <= 70; k++) { int now = Rooms.Stacks(k, k / 70.0, kind); Assert.GreaterOrEqual(now, was); was = now; }
            }
            var c = new HouseLife.Depotwork(); for (int n = 0; n < 2500; n++) { c.Sorted = n / 100.0; double t = HouseLife.Sorttime(c); int held = HouseLife.Appleheld(c); for (int k = 0; k < HouseLife.APPLES; k++) { var at = HouseLife.Applespot(c, k); if (t > 15.1 && t < 17) Assert.Greater((at[2] - Rooms.SORTAT[1]) * (HouseLife.Redapple(k) ? 1 : -1), .035, "in the basket of its colour"); Assert.Greater(at[1], .004); for (int q = 0; q < k && t < 15; q++) if (k != held && q != held) Assert.Greater(Far(at, HouseLife.Applespot(c, q)), .0165, $"apple {k} in {q} at {t:F2}"); } } Assert.AreEqual(5, Enumerable.Range(0, HouseLife.APPLES).Count(HouseLife.Redapple));
        }

        static readonly int[] MUCH = { 62, 41, 55, 20, 12, 30 }; static readonly double[] FULL = { .89, .59, .79, .29, .55, .75 };
        static HouseLife Open(int grown, int children, out List<object> here, int seed = 1247, int[] have = null, double[] part = null)
        {
            var life = new HouseLife(Rooms.Sample(Rooms.STOREHOUSE), seed); life.Stocked(have ?? MUCH, part ?? FULL); here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < children; k++) { var h = new Kids.Kid { K = k, Ok = true }; here.Add(h); life.Enter(null, h, k, true); } return life;
        }
        // nobody goes through the racks, the logs, the boards, the bin and the desk
        static readonly (string name, double u0, double u1, double w0, double w1)[] BLOCKS = { ("the food", -.401, .003, -.383, -.262), ("the cloth", .077, .401, -.383, -.252), ("the logs", -.401, -.160, -.060, .205), ("the bin", -.401, -.232, .228, .383), ("the boards", .258, .401, -.107, .197), ("the desk", .297, .401, .250, .374), ("the pallet", -.108, .008, .278, .374) };
        // what lies on something has it under it
        static void Whole(HouseLife.Depotwork c, string when)
        {
            for (int kind = 0; kind < Rooms.GOODS; kind++) { var lie = c.Goods.Where(b => b.Dye == kind && b.At == HouseLife.Rests.Shelf).Select(b => b.Slot).OrderBy(k => k).ToList(); for (int k = 0; k < lie.Count; k++) Assert.AreEqual(k, lie[k], $"a gap in {kind}, {when}: " + string.Join(" ", lie)); }
        }

        [Test]
        public void WhatIsBroughtComesToItsPlace([Values(2, 1)] int grown, [Values(0, 2)] int children)
        {
            var life = Open(grown, children, out var here, 9 + grown); var c = life.Depot; Assert.IsNotNull(life.Cat); Assert.AreEqual(grown, life.Hands1); var want = Enumerable.Range(0, Rooms.GOODS).Select(k => Rooms.Stacks(MUCH[k], FULL[k], k)).ToArray(); for (int k = 0; k < Rooms.GOODS; k++) Assert.AreEqual(want[k], c.Shelved(k)); var did = new HashSet<string>(); var hauls = new HashSet<HouseLife.Hauls>(); var was = new Dictionary<string, double[]>(); var kept = new Dictionary<HouseLife.Woven, double[]>(); string worst = ""; double leap = 0; int hands = 0, came = 0, k0 = 40; double alone = 0;
            for (int n = 0; n < 30 * 400; n++)
            {
                // one visitor after another
                if (grown > 1 && !life.List.Exists(o => o.Buyer)) { alone += 1 / 30.0; if (alone > 2) { alone = 0; var f = new Folk.Person(); here.Add(f); Assert.IsTrue(life.Enter(f, null, k0++, false).Buyer); came++; } }
                life.Update(1 / 30.0, here.Contains); hauls.Add(c.Haul); foreach (var o in life.List) if (o.Comes <= 0) did.Add(o.Does); Whole(c, c.Haul + " at " + n / 30); foreach (var gone in kept.Keys.Where(b => !c.Goods.Contains(b)).ToList()) kept.Remove(gone);
                void See(string name, double[] at, double most) { if (was.TryGetValue(name, out var b)) { double d = Far(at, b); if (d > most) worst += $"{name} {d:F3} at {n / 30.0:F1}; "; } was[name] = (double[])at.Clone(); } See("quill", c.Quill.At, .09); See("slate", c.Slate.At, .07); See("mouse", HouseLife.Mousespot(c), .03); for (int k = 0; k < HouseLife.APPLES; k++) See("apple " + k, HouseLife.Applespot(c, k), .02);
                foreach (var b in c.Goods) { var at = new[] { b.U, b.Y, b.W }; if (kept.TryGetValue(b, out var old)) leap = Math.Max(leap, Far(at, old)); kept[b] = at; }
                foreach (var o in life.List) { foreach (var (name, u0, u1, w0, w1) in BLOCKS) if (o.U > u0 && o.U < u1 && o.W > w0 && o.W < w1) Assert.Fail($"{o.Does}: in {name} at {o.U:F3}, {o.W:F3}, {n / 30.0:F1}"); Assert.That(o.U, Is.InRange(-.40, .40)); Assert.That(o.W, Is.InRange(-.38, .38)); }
                for (int kind = 0; kind < Rooms.GOODS; kind++) Assert.That(c.Shelved(kind), Is.InRange(want[kind] - 1, want[kind] + 1), "seen of " + kind);
                foreach (var o in life.List) if (life.Grasp(o, n / 30.0, out var r, out var l)) { hands++; foreach (var (h, side) in new[] { (r, -1), (l, 1) }) { double d = Math.Sqrt(Math.Pow(h.X - side * Grips.ARM_X, 2) + Math.Pow(h.Y - Grips.ARM_Y, 2) + h.Z * h.Z); Assert.LessOrEqual(d, Grips.REACH + 1e-3, o.Does); Assert.Greater(h.Z, -.02, o.Does + ": a hand behind"); } }
            }
            Assert.AreEqual("", worst.Length > 400 ? worst.Substring(0, 400) : worst); Assert.Less(leap, .07, "a thing leaps"); Assert.Greater(c.Scratches, 100); Assert.Greater(hands, grown > 1 ? 9000 : 5000); if (grown > 1) { Assert.Greater(came, 8); Assert.AreEqual(5, hauls.Count, string.Join(", ", hauls)); Assert.Greater(c.Puts, 12); }
            foreach (string s in new[] { "записывает в книгу учёта" }.Concat(children > 0 ? new[] { "раскладывает яблоки: красные и зелёные", "любуется: всё разложено", "высыпает яблоки обратно", "ждёт мышку", "видит мышку" } : new string[0])) Assert.IsTrue(did.Contains(s), grown + " without: " + s + " of " + string.Join(", ", did.Take(60)));
            if (grown > 1) foreach (string s in new[] { "считает ", "берёт ", "достаёт ", "ставит на поддон ", "просит ", "забирает ", "отдаёт" }) Assert.IsTrue(did.Any(d => d.StartsWith(s)), grown + " without: " + s + " of " + string.Join(", ", did.Take(60))); Assert.IsFalse(did.Contains(""), "somebody does nothing that has a name");
        }

        // the numbers change while one looks on: many at once by themselves, and the board follows
        [Test]
        public void TheShelvesFollowTheNumbers()
        {
            var life = Open(0, 0, out var here); var c = life.Depot; var less = new[] { 0, 4, 70, 69, 1, 0 }; var part = new[] { 0, .06, 1, .99, .02, 0 }; life.Stocked(less, part); for (int n = 0; n < 30 * 30; n++) { life.Update(1 / 30.0, here.Contains); Whole(c, "at " + n / 30); } for (int k = 0; k < Rooms.GOODS; k++) { int want = Rooms.Stacks(less[k], part[k], k); Assert.That(c.Shelved(k), Is.InRange(Math.Max(Math.Min(want, 1), want - 1), want == 0 ? 0 : want + 1), "kind " + k); Assert.AreEqual(part[k], c.Bars[k], .02); } foreach (var b in c.Goods) Assert.AreEqual(1, b.Size, 1e-6);
            var empty = Open(2, 0, out here, 3, new int[6], new double[6]); var did = new HashSet<string>(); var guest = new Folk.Person(); here.Add(guest); empty.Enter(guest, null, 7, false); for (int n = 0; n < 30 * 60; n++) { empty.Update(1 / 30.0, here.Contains); Assert.AreEqual(0, empty.Depot.Goods.Count); foreach (var o in empty.List) did.Add(o.Does); } Assert.IsTrue(did.Contains("смотрит, что есть на складе"), string.Join(", ", did)); Assert.AreEqual(2, empty.List.Count); Assert.IsTrue(did.Any(d => d.EndsWith("пора подвезти")), string.Join(", ", did));
        }

        // the mouse comes out only while it is quiet, and runs home from the cat and from whoever walks by
        [Test]
        public void TheMouseIsShy()
        {
            var life = Open(1, 1, out var here, 5); var c = life.Depot; double far = 0; bool ate = false; for (int n = 0; n < 30 * 120 && !ate; n++) { life.Update(1 / 30.0, here.Contains); far = Math.Max(far, c.Mouse); ate = c.Nibbles && c.Mousetime > .5; } Assert.IsTrue(ate, "it never ate: " + far); life.Stroke(); for (int n = 0; n < 45; n++) life.Update(1 / 30.0, here.Contains); Assert.Less(c.Mouse, .05, "the cat is awake"); Assert.Greater(c.Squeaks, 1); for (int n = 0; n < 60; n++) { life.Update(1 / 30.0, here.Contains); if (life.Cat.Awake > .4) Assert.AreEqual(0, c.Mouse, 1e-9); }
            for (int n = 0; n < 30 * 120 && !(c.Nibbles && c.Mousetime > .5); n++) life.Update(1 / 30.0, here.Contains); int was = c.Squeaks; life.Shoo(); Assert.AreEqual(was + 1, c.Squeaks); life.Shoo(); Assert.AreEqual(was + 1, c.Squeaks, "once is enough"); for (int n = 0; n < 45; n++) life.Update(1 / 30.0, here.Contains); Assert.Less(c.Mouse, .05);
        }

        // whoever is called away in the midst of it leaves nothing in the air, and who waited does not wait for ever
        [Test]
        public void WhoIsCalledAwayLeavesNothingInTheAir()
        {
            var life = Open(2, 0, out var here, 21); var c = life.Depot; int k0 = 50; for (int round = 0; round < 6; round++)
            {
                for (int n = 0; n < 30 * 60 && c.On(HouseLife.Rests.Arms) == 0; n++) { if (!life.List.Exists(o => o.Buyer)) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k0++, false); } life.Update(1 / 30.0, here.Contains); } Assert.AreEqual(1, c.On(HouseLife.Rests.Arms), "nobody carries anything, round " + round);
                var by = life.List.Where(o => !o.Buyer && !o.Leaves).OrderByDescending(o => o.Does.StartsWith("несёт") || o.Does.StartsWith("берёт") || o.Does.StartsWith("достаёт") || o.Does.StartsWith("ставит") || o.Does.StartsWith("укладывает") ? 1 : 0).First(); here.Remove(by.Who); life.Update(1 / 30.0, here.Contains); var next = new Folk.Person(); here.Add(next); life.Enter(next, null, k0++, false); for (int n = 0; n < 30 * 90; n++) { life.Update(1 / 30.0, here.Contains); Whole(c, "round " + round); } Assert.LessOrEqual(c.On(HouseLife.Rests.Arms) + c.On(HouseLife.Rests.Basket), 1);
            }
        }

        // the sounds: a thing put down, the quill, the mouse
        [Test]
        public void TheStoreIsHeard()
        {
            var life = Open(2, 1, out var here, 31); int tones = 0, hisses = 0, k0 = 60; var h = new Homely { Tone = (f, d, v, t, to, w) => { tones++; Assert.Less(v, .025); }, Rustle = (f, to, d, v, q) => { hisses++; Assert.Less(v, .03); } };
            for (int n = 0; n < 30 * 120; n++) { if (!life.List.Exists(o => o.Buyer)) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k0++, false); } life.Update(1 / 30.0, here.Contains); h.Update(1 / 30.0, life); } Assert.Greater(h.Puts1, 3, "what is put down"); Assert.Greater(h.Scratches1, 40, "the quill"); Assert.Greater(h.Squeaks1, 0, "the mouse"); Assert.Greater(life.Depot.Drops, 20, "the apples"); Assert.Greater(tones, 30); Assert.Greater(hisses, 50);
        }

        // the gate, its hinges, the awning and the crates at the right wall go with the roof; the flower pots on the deck stay
        [Test]
        public void TheCratesOutsideGo()
        {
            var p = Rooms.Sample(Rooms.STOREHOUSE); double cs = Math.Cos(p.Turn), sn = Math.Sin(p.Turn); var xyz = new List<float>(); void Tri(double u, double y, double w, double tall) { foreach (var (a, b, e) in new[] { (u, y, w), (u + .02, y, w + .01), (u, y + tall, w) }) { xyz.Add((float)(a * cs + e * sn)); xyz.Add((float)(b + p.Floor)); xyz.Add((float)(-a * sn + e * cs)); } } Tri(-.24, .08, .325, .02); Tri(-.1, .01, .30, .5); Tri(.50, .08, .37, .06); Tri(.30, .01, .26, .19); Tri(-.48, .455, .275, .16); Tri(.60, .05, .60, .06); Tri(-.62, -.01, .60, .08);
            CollectionAssert.AreEqual(new[] { true, true, true, true, true, false, false }, Rooms.Posts(xyz.ToArray(), Enumerable.Range(0, 21).ToArray(), p, .135));
        }
    }
}
