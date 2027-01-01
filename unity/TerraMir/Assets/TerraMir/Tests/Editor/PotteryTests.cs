// Step U1234: a pot shaped with the finger at the potter's wheel: the wall goes along with the finger, there is only so much clay, no wall hangs in the air; the outline gives it its name; it is painted, fired and kept.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class PotteryTests
    {
        static Claypot Pot(double high, params double[] r) { var p = Claypot.Lump(); p.H = high; for (int k = 0; k < Claypot.RINGS; k++) p.R[k] = r[k]; return p; }

        [Test]
        public void TheWallGoesWithTheFinger()
        {
            var p = Claypot.Lump(); double h = p.H, rim = p.R[8], foot = p.R[0]; p.Draw(1, .010, 0); Assert.Greater(p.R[8], rim + .006); Assert.AreEqual(foot, p.R[0], .001, "far below nothing moves"); Assert.Less(p.H, h, "the wider, the lower"); h = p.H; double mean = p.R.Average(); p.Draw(.9, 0, .020); Assert.Greater(p.H, h + .015); Assert.Less(p.R.Average(), mean, "drawn up, it gets narrower");
            var dice = new System.Random(4); for (int n = 0; n < 4000; n++)
            {
                p.Draw(dice.NextDouble(), (dice.NextDouble() - .5) * .02, (dice.NextDouble() - .5) * .02); Assert.That(p.H, Is.InRange(Claypot.LOW, Claypot.HIGH)); Assert.GreaterOrEqual(p.R[0], .024, "it stands"); for (int k = 0; k < Claypot.RINGS; k++) Assert.That(p.R[k], Is.InRange(Claypot.LEAST, Claypot.MOST)); for (double t = 0; t <= 1; t += .1) Assert.That(p.At(t), Is.InRange(Claypot.LEAST * .7, Claypot.MOST * 1.04));
                for (int k = 0; k < 8; k++) Assert.Less(Math.Abs(p.R[k + 1] - p.R[k]), 1.9 * p.H / 8 + .004, "no shelf of wet clay");
            }
        }

        [Test]
        public void TheOutlineNamesIt()
        {
            Assert.AreEqual("Широкая миска", Pot(.060, .030, .045, .055, .061, .066, .070, .073, .075, .076).Name); StringAssert.EndsWith("тарелка", Pot(.045, .040, .050, .058, .064, .068, .071, .074, .076, .078).Name); StringAssert.EndsWith("ваза", Pot(.150, .030, .038, .046, .050, .048, .040, .032, .030, .036).Name); StringAssert.EndsWith("бутыль", Pot(.160, .036, .044, .048, .046, .038, .026, .016, .015, .018).Name);
            StringAssert.EndsWith("кубок", Pot(.120, .040, .024, .016, .018, .034, .046, .050, .051, .052).Name); StringAssert.EndsWith("стакан", Pot(.130, .034, .035, .035, .036, .036, .036, .036, .036, .036).Name); StringAssert.EndsWith("горшок", Pot(.100, .038, .048, .055, .058, .058, .055, .048, .044, .046).Name);
            var dice = new System.Random(9); var seen = new HashSet<string>(); for (int n = 0; n < 300; n++) { var p = Claypot.Lump(); for (int k = 0; k < 60; k++) p.Draw(dice.NextDouble(), (dice.NextDouble() - .5) * .016, (dice.NextDouble() - .42) * .012); string name = p.Name; seen.Add(name); var w = name.Split(' '); Assert.AreEqual(2, w.Length); Assert.IsTrue(char.IsUpper(name[0])); bool she = w[1].EndsWith("а") || w[1] == "бутыль"; Assert.AreEqual(she, w[0].EndsWith("ая"), name); } Assert.Greater(seen.Count, 8);
        }

        [Test]
        public void ItIsKeptAsItWas()
        {
            var p = Pot(.1203, .0301, .038, .046, .050, .048, .040, .032, .030, .034); p.Glaze = 7; p.Motif = 5; var q = Claypot.Read(p.Saved); Assert.AreEqual(p.Saved, q.Saved); Assert.AreEqual(.1203, q.H, 1e-9); Assert.AreEqual(p.Name, q.Name); foreach (string bad in new[] { null, "", "1.2.3", "a.b.c.d.e.f.g.h.i.j.k.l", "-1.2.3.4.5.6.7.8.9.10.1.1" }) Assert.IsNull(Claypot.Read(bad), bad); q = Claypot.Read("9999.9999.1.1.1.1.1.1.1.9999.99.99"); Assert.AreEqual(Claypot.GLAZES.Length - 1, q.Glaze); Assert.AreEqual(Claypot.MOTIFS.Length - 1, q.Motif); Assert.LessOrEqual(q.Wide, Claypot.MOST);
        }

        [Test]
        public void ItsFormIsClosedAndLooksOutwards()
        {
            var f = Claypot.Faces(); var uv = Claypot.Places(); Assert.AreEqual(Claypot.Corners * 2, uv.Length); Assert.IsTrue(uv.All(v => v >= 0 && v <= 1)); Assert.IsTrue(f.All(k => k >= 0 && k < Claypot.Corners)); Assert.AreEqual(0, f.Length % 3);
            foreach (var p in new[] { Claypot.Lump(), Pot(.150, .030, .038, .046, .050, .048, .040, .032, .030, .036), Pot(.060, .030, .045, .055, .061, .066, .070, .073, .075, .076) })
            {
                var at = new float[Claypot.Corners * 3]; var n = new float[at.Length]; p.Form(at, n); double volume = 0; int wrong = 0; double[] V(float[] a, int k) => new double[] { a[k * 3], a[k * 3 + 1], a[k * 3 + 2] };
                for (int t = 0; t < f.Length; t += 3)
                {
                    var a = V(at, f[t]); var b = V(at, f[t + 1]); var c = V(at, f[t + 2]); double ux = b[0] - a[0], uy = b[1] - a[1], uz = b[2] - a[2], vx = c[0] - a[0], vy = c[1] - a[1], vz = c[2] - a[2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx; volume += a[0] * x + a[1] * y + a[2] * z; double l = Math.Sqrt(x * x + y * y + z * z); if (l < 1e-9) continue; double dot = 0; for (int q = 0; q < 3; q++) { var m = V(n, f[t + q]); dot += (m[0] * x + m[1] * y + m[2] * z) / l; } if (dot < 0) wrong++;
                }
                Assert.Greater(volume / 6, 1e-5, "its inside is inside"); Assert.Less(wrong, f.Length / 3 * .02, "and its light comes from outside"); Assert.AreEqual(p.H, at.Where((v, k) => k % 3 == 1).Max(), .003); Assert.AreEqual(0, at.Where((v, k) => k % 3 == 1).Min(), 1e-6); for (int k = 0; k < Claypot.Corners; k++) { var m = V(n, k); Assert.AreEqual(1, Math.Sqrt(m[0] * m[0] + m[1] * m[1] + m[2] * m[2]), .001); }
            }
        }

        [Test]
        public void EveryGlazeAndEveryPatternCanBeSeen()
        {
            var p = Pot(.120, .034, .045, .052, .055, .052, .044, .036, .034, .038); var all = new List<byte[]>(); for (int m = 0; m < Claypot.MOTIFS.Length; m++) { p.Motif = m; p.Glaze = 3; all.Add(p.Skin(128, 64, true)); } int Apart(byte[] a, byte[] b) { int n = 0; for (int k = 0; k < a.Length; k += 4) if (Math.Abs(a[k] - b[k]) + Math.Abs(a[k + 1] - b[k + 1]) + Math.Abs(a[k + 2] - b[k + 2]) > 60) n++; return n; }
            for (int a = 0; a < all.Count; a++) for (int b = a + 1; b < all.Count; b++) Assert.That(Apart(all[a], all[b]), Is.InRange(128 * 64 / 40, 128 * 64 / 2), Claypot.MOTIFS[a] + " and " + Claypot.MOTIFS[b]); double Shine(byte[] px) { double s = 0; for (int k = 3; k < px.Length; k += 4) s += px[k]; return s / (px.Length / 4) / 255; } Assert.Greater(Shine(all[0]), .7); Assert.Less(Shine(p.Skin(64, 32, false)), .2, "before the kiln it is dull"); Assert.Greater(Shine(Claypot.Wet(64, 64)), .2);
            p.Motif = 0; var one = Enumerable.Range(0, Claypot.GLAZES.Length).Select(g => { p.Glaze = g; return p.Skin(64, 32, true); }).ToArray(); for (int a = 0; a < one.Length; a++) for (int b = a + 1; b < one.Length; b++) Assert.Greater(Apart(one[a], one[b]), 64 * 32 / 3); for (int m = 0; m < Claypot.MOTIFS.Length; m++) Assert.AreEqual(96 * 64 * 4, Claypot.Sample(2, m, 96, 64).Length);
        }

        [Test]
        public void FromTheLumpToTheShelf()
        {
            var w = new Pottery(); Assert.IsFalse(w.On); w.Begin(7, null); Assert.AreEqual(Pottery.Stage.Shape, w.St); Assert.IsFalse(w.Touched); StringAssert.StartsWith("Коснитесь", w.Tells()); int form = w.Shape; w.Draw(.8, -.004, .01); Assert.IsTrue(w.Touched); Assert.Greater(w.Shape, form); Assert.IsFalse(w.Fire(), "not before it is painted"); Assert.IsTrue(w.Ready()); w.Draw(.5, .01, 0); w.Glaze(2); w.Motif(3); Assert.AreEqual("Небо · горошек", w.Tells()); string now = w.Now.Saved; Assert.IsTrue(w.Back()); Assert.IsTrue(w.Ready()); Assert.IsTrue(w.Fire()); Assert.IsFalse(w.Again(), "not out of the kiln"); w.Glaze(5);
            double hot = 0; bool was = false; int n = 0; for (; n < 400 && w.St == Pottery.Stage.Kiln; n++) { bool done = w.Update(.02); hot = Math.Max(hot, w.Heat); if (w.Fired && !was) { was = true; Assert.Greater(w.Heat, .9, "the glaze changes while it glows"); } if (done) Assert.AreEqual(Pottery.Stage.Done, w.St); } Assert.Greater(hot, .98); Assert.AreEqual(Pottery.FIRES, n * .02, .1); Assert.AreEqual(0, w.Heat); Assert.AreEqual(1, w.Made.Count); Assert.AreEqual(now, w.Made[0].Saved, "nothing changes it any more"); Assert.AreEqual(0, w.Shelf().Count(), "it still stands on the wheel");
            Assert.IsTrue(w.Again()); Assert.AreEqual(1, w.Shelf().Count()); for (int k = 0; k < 20; k++) { w.Draw(.9, .001 * (k % 5), .002); w.Ready(); w.Fire(); for (int q = 0; q < 200; q++) w.Update(.02); w.Again(); } Assert.AreEqual(Pottery.KEPT, w.Made.Count); Assert.AreEqual(21, w.Ever); CollectionAssert.AreEquivalent(new[] { 0, 1, 2, 3 }, w.Shelf().Select(q => q.slot)); var kept = w.Shelf().ToDictionary(q => q.pot, q => q.slot); w.Ready(); w.Fire(); for (int q = 0; q < 200; q++) w.Update(.02); w.Again(); foreach (var (pot, slot) in w.Shelf()) if (kept.TryGetValue(pot, out int at)) Assert.AreEqual(at, slot, "each stays in its place");
            var again = new Pottery(); again.Read(w.Saved); Assert.AreEqual(w.Saved, again.Saved); again.Read("rubbish;;x"); Assert.AreEqual(0, again.Made.Count); Assert.AreEqual(0, again.Ever); w.Ready(); w.Fire(); w.Update(.5); w.End(); Assert.AreEqual(23, w.Ever, "who goes away while it is in the kiln finds it on the shelf"); Assert.IsFalse(w.On); foreach (var p in w.Made) { double k = Pottery.Fits(p); Assert.LessOrEqual(p.Wide * k, .0741); Assert.LessOrEqual(p.H * k, .1561); }
        }

        [Test]
        public void SomebodySitsAtTheWheel()
        {
            var r = new SceneRig(); r.land.ArtRevision = 455; var decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), r.land, r.lands, r.sites); var crafts = new Crafts(r.folk, r.lands) { Lesson = new Pottery() }; int c = -1; for (int k = r.land.Idx(13, 14); c < 0; k++) if (r.land.Obj[k] == 0 && r.land.Bld[k] == 0 && r.folk.Walkable(k) && r.folk.Walkable(k + 1)) c = k; r.land.Obj[c] = Folk.T_POTTER;
            var card = PlaceCard.Of(c, r.land, r.folk, decor, r.sites); Assert.AreEqual(PlaceCard.Do.Make, card.Acts[0].What); Assert.IsTrue(card.Acts[0].First); Assert.IsFalse(card.Acts[1].First); foreach (var f in r.folk.People) { f.State = "idle"; f.Path = null; f.Wait = 9; } var who = r.folk.Invite(c); Assert.IsNotNull(who); Assert.IsTrue(who.Rest && who.Potter); Assert.AreEqual(c, who.RestC); Assert.AreSame(who, r.folk.Invite(c), "who sits there stays"); Assert.AreEqual(1, r.folk.Resting[c]);
            var w = crafts.Lesson; w.Begin(c, who); Assert.IsTrue(crafts.Lent(c)); Assert.IsTrue(crafts.PotBusy(c)); double made = crafts.PotS[c].P; for (int k = 0; k < 800; k++) { r.folk.Update(.05, k * .05); w.Update(.05); } Assert.IsTrue(who.Rest && who.Potter, "as long as the player shapes"); Assert.AreSame(who, w.Who); Assert.AreEqual(made, crafts.PotS[c].P, 1e-9, "the page's jug does not grow meanwhile"); var hands = new Handwork(r.land, decor) { Crafts = crafts };
            foreach (double h in new[] { Claypot.LOW, .09, Claypot.HIGH }) { w.Now.H = h; for (int k = 0; k < 30; k++) w.Draw(.9, 0, 0); Assert.IsTrue(hands.Find(who, 1.0, out var right, out var left)); foreach (var (q, x) in new[] { (right.Value, -Grips.ARM_X), (left.Value, Grips.ARM_X) }) Assert.Less(Math.Sqrt((q.X - x) * (q.X - x) + (q.Y - Grips.ARM_Y) * (q.Y - Grips.ARM_Y) + q.Z * q.Z), Handwork.FAR + 1e-6); } w.End(); Assert.Less(who.Wait, 2.6, "and will soon get up"); Assert.IsFalse(crafts.Lent(c));
            r.folk.EndRest(who); foreach (var f in r.folk.People) f.Role = r.sites.Hall; Assert.IsNull(r.folk.Invite(c), "nobody has time");
        }

        [Test]
        public void ALanternByTheWheelInTheEvening()
        {
            var r = new SceneRig(); var decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), r.land, r.lands, r.sites); int c = r.land.Idx(14, 15); r.land.Obj[c] = Folk.T_POTTER; var w = new Pottery(); var lamp = new Potlamp(r.land, r.lands, r.sites, r.folk, decor, w); r.Wire(lamp, 1234); double eve = .9, t = 0; lamp.Eve = () => eve; void Go(double s) { for (double q = 0; q < s; q += .05) { t += .05; lamp.Update(.05, t); } }
            Go(1); Assert.AreEqual(0, lamp.Parts.Sum(p => p.N), "nobody is at the wheel"); w.Begin(c, null); Go(1.5); Assert.Greater(lamp.Shown, .9); Assert.AreEqual(2, lamp.Parts.Sum(p => p.N)); eve = .1; Go(.1); Assert.AreEqual(0, lamp.Parts.Sum(p => p.N), "by day there is none"); eve = .9; Go(1); w.End(); Go(.1); Assert.AreEqual(0, lamp.Parts.Sum(p => p.N));
        }

        // step U1235: the pot goes to a house and stays there
        [Test]
        public void APotAsAPresent()
        {
            var r = new SceneRig(); var town = r.sites; var near = new Building { T = "house", I = 18, J = 13, Done = true, Prog = 1, Lvl = 1 }; var far = new Building { T = "house", I = 26, J = 13, Done = true, Prog = 1, Lvl = 1 }; var shop = new Building { T = "tools", I = 22, J = 13, Done = true, Prog = 1, Lvl = 1 }; var ruin = new Building { T = "house", I = 22, J = 16, Done = true, Ruin = true, Prog = 1, Lvl = 1 }; town.List.Clear(); town.List.AddRange(new[] { far, near, shop, ruin }); town.IndexBuildings();
            var w = new Pottery(); Assert.IsFalse(w.Give(near)); w.Begin(7, null); void Fire() { w.Draw(.9, .004, .003); w.Ready(); w.Glaze(3); w.Motif(4); w.Fire(); for (int k = 0; k < 400 && w.St == Pottery.Stage.Kiln; k++) w.Update(.02); } Assert.IsFalse(w.Give(near), "not while it is soft"); Fire(); string pot = w.Now.Saved; int living = 1; List<Building> To() => w.Neighbours(town, b => living, b => true, 17, 13);
            CollectionAssert.AreEqual(new[] { near, far }, To()); living = 0; Assert.AreEqual(0, To().Count, "nobody lives there"); living = 1; Assert.AreEqual(0, w.Neighbours(town, b => 1, b => false, 17, 13).Count); Assert.IsFalse(w.Give(null)); Assert.IsTrue(w.Give(near)); Assert.AreEqual(pot, near.Pot); Assert.AreEqual(0, w.Made.Count, "it is theirs now"); Assert.IsFalse(w.Give(far), "only once");
            CollectionAssert.AreEqual(new[] { far, near }, To(), "first who has none"); Assert.IsTrue(w.Again()); Fire(); Assert.AreEqual(1, w.Made.Count); Assert.AreEqual(2, w.Ever); Assert.AreEqual(1, w.Now.Nth, "the next one keeps its own number"); var back = new Pottery(); back.Read(w.Saved); Assert.AreEqual(1, back.Made[0].Nth); var old = new Pottery(); old.Read("3;" + pot + ";" + pot); CollectionAssert.AreEqual(new[] { 0, 1 }, old.Made.Select(p => p.Nth), "pots kept before they had numbers");
            foreach (bool open in new[] { false, true }) { var p = open ? Pot(.050, .030, .040, .050, .056, .060, .062, .064, .066, .068) : Claypot.Read(pot); Assert.AreEqual(open, p.Open); for (int k = 0; k < 8; k++) { string says = Pottery.Thanks(p, k); Assert.Less(says.Length, 60); if (open) StringAssert.DoesNotContain("цветы", says); else StringAssert.DoesNotContain("яблок", says); } StringAssert.Contains(open ? "яблок" : "цветы", Pottery.Given(p)); }
        }

        [Test]
        public void ThePotStandsOnTheChest()
        {
            var b = new Building { T = "house", I = 18, J = 13, Done = true, Prog = 1, Lvl = 1 }; var r = new SceneRig(); var plan = Rooms.Sample("bld_house_v0"); Assert.IsNull(Rooms.Furnished(plan, r.sites, b).Pot);
            foreach (var p in new[] { Pot(.120, .034, .045, .052, .055, .052, .044, .036, .034, .038), Pot(.050, .030, .040, .050, .056, .060, .062, .064, .066, .068) })
            {
                b.Pot = p.Saved; var q = Rooms.Furnished(plan, r.sites, b); Assert.IsNotNull(q.Pot); Assert.AreEqual(b.Pot, q.Pot.Saved); double k = Rooms.Potsize(q.Pot); Assert.LessOrEqual(q.Pot.Wide * k, .0530, "no wider than the chest"); Assert.LessOrEqual(q.Pot.H * k, .1240); var at = Rooms.Potplace(q); Assert.Less(Math.Abs(at[0]) + q.Pot.Wide * k, q.A, "not in the wall");
            }
            Assert.IsNull(plan.Pot, "another plan"); b.Pot = "nonsense"; Assert.IsNull(Rooms.Furnished(plan, r.sites, b).Pot);
        }
    }
}
