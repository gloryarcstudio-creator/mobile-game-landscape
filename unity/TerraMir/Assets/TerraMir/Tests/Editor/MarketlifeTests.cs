// Step U1255: trade at the market. The goods, the scales and the ways are where the drawn counters are; what the buyers wish for can be weighed out with a few pieces, the beam comes to rest level only when the weight is right; neighbours and
// children are served by the seller or by the player, and go home with full baskets.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class MarketlifeTests
    {
        // the market as it is drawn, turned back into the frame of its own counters
        static float[] Walls(string only)
        {
            using (var rd = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("TerraMir/village455").bytes)))
            {
                bool indexed = Encoding.ASCII.GetString(rd.ReadBytes(4)) == "V451"; int models = rd.ReadInt32(); for (int k = 0; k < models; k++)
                {
                    string key = Encoding.UTF8.GetString(rd.ReadBytes(rd.ReadInt32())); int n = rd.ReadInt32(), m = indexed ? rd.ReadInt32() : n; var v = new float[n * 11]; for (int j = 0; j < v.Length; j++) v[j] = rd.ReadSingle(); var at = new int[m]; for (int j = 0; j < m; j++) at[j] = indexed ? rd.ReadUInt16() : j; if (key != only) continue;
                    var p = at.SelectMany(t => new[] { v[t * 11], v[t * 11 + 1], v[t * 11 + 2] }).ToArray(); var c = at.SelectMany(t => new[] { v[t * 11 + 8], v[t * 11 + 9], v[t * 11 + 10] }).Select(q => (float)Evening.ToLinear(q)).ToArray(); var rest = new List<int>(); var pos = new List<double>(); var tri = new List<int>();
                    Assert.IsTrue(Fittings.Strip(key, p, c, rest, pos, new List<double>(), new List<double>(), tri)); var all = rest.SelectMany(q => new[] { p[q * 3], p[q * 3 + 1], p[q * 3 + 2] }).Concat(tri.SelectMany(q => new[] { (float)pos[q * 3], (float)pos[q * 3 + 1], (float)pos[q * 3 + 2] })).ToArray();
                    float cos = (float)Math.Cos(Marketstall.SLANT), sin = (float)Math.Sin(Marketstall.SLANT); for (int q = 0; q < all.Length; q += 3) { float x = all[q], z = all[q + 2]; all[q] = x * cos - z * sin; all[q + 2] = x * sin + z * cos; } return all;
                }
            }
            return null;
        }

        [TestCase("bld_market"), TestCase("bld_market2")]
        public void TheGoodsAndTheWaysFitTheDrawnMarket(string key)
        {
            var walls = Walls(key); Assert.NotNull(walls, key); double Under(double u, double w, double from) { double d = SwallowNest.Ray(walls, u, from, w, 0, -1, 0, from + .1); return double.IsInfinity(d) || d < 0 || d > from + .1 ? 0 : from - d; }
            void Free(double au, double av, double bu, double bv, string what) { for (double t = 0; t <= 1; t += .1) { double u = au + (bu - au) * t, w = av + (bv - av) * t; if (Math.Abs(u) > .95 || Math.Abs(w) > .95) continue; foreach (double side in new[] { -.03, 0, .03 }) { bool over = Math.Abs(bu - au) > Math.Abs(bv - av); double a = u + (over ? 0 : side), b = w + (over ? side : 0); double floor = new[] { Marketstall.Lift(a - .03, b), Marketstall.Lift(a + .03, b), Marketstall.Lift(a, b - .03), Marketstall.Lift(a, b + .03) }.Max(); Assert.Less(Under(a, b, .80), floor + .075, $"{key}: {what} at {a:F2},{b:F2}"); } } }
            for (int g = 0; g < Marketstall.GATES.Length; g++) for (int k = -1; k < Marketstall.SEATS; k++) { var way = Marketstall.Way(g, k, out double far); Assert.Greater(way.Length, 1); Assert.Less(far, 5.2, $"{g} to {k}"); Assert.AreSame(Marketstall.GATES[g], way[0]); var to = k < 0 ? Marketstall.SELLER : Marketstall.WAITS[k]; Assert.AreEqual(to[0], way[way.Length - 1][0], 1e-9); Assert.AreEqual(to[1], way[way.Length - 1][1], 1e-9); for (int q = 1; q < way.Length; q++) Free(way[q - 1][0], way[q - 1][1], way[q][0], way[q][1], $"from {g} to {k}"); }
            foreach (var at in Marketstall.WAITS.Concat(new[] { Marketstall.SELLER, Marketstall.BUYER, Marketstall.CHILD })) for (int q = 0; q < 8; q++) { double y = Under(at[0] + .04 * Math.Cos(q * Math.PI / 4), at[1] + .04 * Math.Sin(q * Math.PI / 4), .80); Assert.AreEqual(Marketstall.DECK, y, .035, $"{key}: a floor at {at[0]},{at[1]}"); }
            for (int k = 0; k < Marketstall.SEATS; k++) for (int j = 0; j < k; j++) Assert.Greater(TerraMath.JsHypot(Marketstall.WAITS[k][0] - Marketstall.WAITS[j][0], Marketstall.WAITS[k][1] - Marketstall.WAITS[j][1]), .12, $"{j} and {k}");
            // every kind lies at its places, the scales and the baskets have a free board
            var kinds = new HashSet<int>(); foreach (double c in Marketstall.COLUMNS) foreach (double r in Marketstall.ROWS) { double top = 0; for (int q = 0; q < 9; q++) top = Math.Max(top, Under(c + (q % 3 - 1) * .02, r + (q / 3 - 1) * .02, .80)); Assert.That(top, Is.InRange(Marketstall.TOP + .02, Marketstall.TOP + .16), $"{key}: goods at {c},{r}"); kinds.Add(Marketstall.Kind(c)); } CollectionAssert.AreEquivalent(new[] { 0, 1, 2, 3 }, kinds.ToArray()); Assert.AreEqual(-1, Marketstall.Kind(0)); for (int k = 0; k < Weighing.ALL; k++) foreach (double x in new[] { -.6, 0, .6 }) Assert.AreEqual(k, Marketstall.Kind(Marketstall.Goods(k, x)[0]));
            foreach (var (u, w, r) in new[] { (Marketstall.SCALEX, Marketstall.SCALEZ, .06), (Marketstall.SCALEX - Marketstall.ARM, Marketstall.SCALEZ, .03), (Marketstall.SCALEX + Marketstall.ARM, Marketstall.SCALEZ, .03), (Marketstall.BAG[0], Marketstall.BAG[1], .04), (Marketstall.KIDBAG[0], Marketstall.KIDBAG[1], .03) }) for (int q = 0; q < 8; q++) { double a = u + r * Math.Cos(q * Math.PI / 4), y = Under(a, w + r * Math.Sin(q * Math.PI / 4), .80); Assert.Less(y, Marketstall.TOP + .012, $"{key}: nothing lies at {a:F2},{w:F2}"); }
        }

        [Test]
        public void EveryWishCanBeWeighedOut()
        {
            uint seed = 5; double Rand() { seed = seed * 1664525 + 1013904223; return (seed >> 8) / 16777216.0; } var w = new Weighing(); var wishes = new HashSet<string>(); for (int n = 0; n < 400; n++)
            {
                w.Ask(n % Weighing.BUYERS, Rand); int kinds = w.Want.Count(q => q); Assert.AreEqual(new[] { 1, 1, 2, 2, 3 }[n % 5], kinds); Assert.That(w.Plan.Sum(), Is.InRange(2, 5)); Assert.That(w.Total, Is.InRange(2, 12)); Assert.AreEqual(w.Total, w.Brass.Sum()); Assert.LessOrEqual(w.Brass.Count, 4); for (int k = 0; k < Weighing.ALL; k++) Assert.AreEqual(w.Want[k], w.Plan[k] > 0); Assert.AreEqual(w.Total, Enumerable.Range(0, Weighing.ALL).Sum(k => w.Plan[k] * Weighing.POUNDS[k])); wishes.Add(w.Wish); Assert.That(w.Wish.Length, Is.InRange(10, 48), w.Wish); Assert.That(w.Weigh.Length, Is.InRange(10, 80), w.Weigh);
            }
            Assert.Greater(wishes.Count, 25); foreach (var (n, s) in new[] { (1, "1 фунт"), (2, "2 фунта"), (5, "5 фунтов"), (11, "11 фунтов"), (12, "12 фунтов"), (21, "21 фунт"), (22, "22 фунта") }) Assert.AreEqual(s, Weighing.Pounds(n));
        }

        static void Settles(Weighing w, double seconds = 4) { while (w.Coming.Count > 0) { w.Land(); for (int q = 0; q < 8; q++) w.Update(.05); } for (double t = 0; t < seconds; t += .05) w.Update(.05); }

        [Test]
        public void TheBeamStandsLevelOnlyWhenItIsRight()
        {
            uint seed = 77; double Rand() { seed = seed * 1664525 + 1013904223; return (seed >> 8) / 16777216.0; } var w = new Weighing(); for (int n = 0; n < 60; n++)
            {
                w.Ask(n % 5, Rand); foreach (int b in w.Brass) w.Lay(b); Settles(w); Assert.Less(w.Tilt, -.05, "the weights hang lower"); Assert.IsFalse(w.Right); StringAssert.Contains("Коснитесь", w.Hint); var todo = Enumerable.Range(0, Weighing.ALL).SelectMany(k => Enumerable.Repeat(k, w.Plan[k])).ToList(); for (int q = 0; q < todo.Count; q++)
                {
                    Assert.IsFalse(w.Right, "not before the last piece"); if (q == 1) StringAssert.Contains("легче", w.Hint); Assert.IsTrue(w.Send(todo[q], .06, out var p)); Assert.AreEqual(todo[q], p.Kind); Assert.Less(Math.Sqrt(p.X * p.X + p.Z * p.Z), .066); Settles(w, q == todo.Count - 1 ? 4 : 2);
                }
                Assert.IsTrue(w.Level); Assert.IsTrue(w.Right, w.Hint); Assert.IsFalse(w.Spoilt); Assert.AreEqual("Ровно!", w.Hint); Assert.AreEqual(0, w.Tilt, .02); foreach (var a in w.Pan) foreach (var b in w.Pan) if (!a.Equals(b)) Assert.Greater(Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y) + (a.Z - b.Z) * (a.Z - b.Z)), (Weighing.SIZES[a.Kind] + Weighing.SIZES[b.Kind]) * .8, "two pieces at one place");
                // one more is too much, and it can be taken back
                Assert.IsTrue(w.Send(Weighing.APPLE, .06, out _)); Assert.IsFalse(w.Back(out _), "it is still in the air"); Settles(w); Assert.Greater(w.Tilt, .05); StringAssert.Contains("Перевесило", w.Hint); Assert.IsFalse(w.Right); Assert.IsTrue(w.Back(out var top)); Assert.AreEqual(Weighing.APPLE, top.Kind); Settles(w); Assert.IsTrue(w.Right); Assert.IsTrue(w.Spoilt);
            }
            // the right weight of the wrong thing
            do w.Ask(1, Rand); while (w.Want[Weighing.APPLE] || w.Total > Weighing.MOST); foreach (int b in w.Brass) w.Lay(b); for (int q = 0; q < w.Total; q++) Assert.IsTrue(w.Send(Weighing.APPLE, .06, out _)); Settles(w); Assert.IsTrue(w.Level); Assert.IsFalse(w.Right); StringAssert.Contains("не просили", w.Hint); while (w.Pan.Count < Weighing.MOST) { w.Send(Weighing.APPLE, .06, out _); Settles(w, .1); } Assert.IsTrue(w.Full); Assert.IsFalse(w.Send(Weighing.APPLE, .06, out _));
        }

        [Test]
        public void TheBestTurnIsKept()
        {
            var b = Weighbook.From(""); Assert.AreEqual(0, b.Served); b.Serve(); b.Serve(); Assert.IsTrue(b.Note(3)); Assert.IsFalse(b.Note(2)); var c = Weighbook.From(b.Saved); Assert.AreEqual(2, c.Served); Assert.AreEqual(2, c.Turns); Assert.AreEqual(3, c.Best); Assert.AreEqual(0, Weighbook.From("1,x,2").Turns); Assert.AreEqual(Weighing.BUYERS, Weighbook.From("1,2,99").Best); Assert.AreEqual(0, Weighbook.From("-4,2,1").Served);
        }

        static SceneRig Village(out Marketlife s, out Kids small, int stalls = 1, bool kids = false)
        {
            var rig = new SceneRig(); for (int k = 0; k < stalls; k++) rig.sites.List.Add(new Building { T = Marketstall.KIND, I = 18 + 5 * k, J = 13, Done = true, Prog = 1, Lvl = 1 }); rig.sites.IndexBuildings(); small = null; if (kids) { int homes = 0; for (int c = 0; c < rig.land.N && homes < 2; c++) { int i = c % rig.land.W, j = c / rig.land.W; if (Math.Abs(i - 18) + Math.Abs(j - 13) is < 4 or > 12 || rig.sites.PlaceCheck(i, j, "house").Length > 0 || rig.folk.PathTo(rig.land.Idx(i + 1, j + 2), rig.land.Idx(18, 15), 120) == null) continue; rig.sites.List.Add(new Building { T = "house", I = i, J = j, Done = true, Prog = 1, Lvl = 3 }); rig.sites.IndexBuildings(); homes++; } Assert.AreEqual(2, homes); small = new Kids(rig.folk, rig.land, rig.lands, rig.sites) { Eve = () => 0, RainNow = () => false, Rain = over => false }; }
            s = new Marketlife(rig.land, rig.lands, rig.sites, rig.folk, small); rig.Wire(s, 97); return rig;
        }
        // nobody leaps, and no hand holds what is out of its reach
        static void Look(Marketlife s, Dictionary<object, double[]> was, double t)
        {
            foreach (var who in was.Keys.ToList()) if (!s.Actors.Exists(a => a.St != "way" && (ReferenceEquals(a.F, who) || ReferenceEquals(a.H, who)))) was.Remove(who); foreach (var a in s.Actors)
            {
                if (a.St == "way") continue; double x = a.H != null ? a.H.X : a.F.X, z = a.H != null ? a.H.Z : a.F.Z, y = a.High + (a.H != null ? a.Rise * Marketstall.STEP : 0); object key = a.H != null ? (object)a.H : a.F; string at = $"{a.K} {a.St} at {t:F2} s {a.U:F2},{a.V:F2} {s.Show} {s.ShowT:F2}"; if (was.TryGetValue(key, out var q)) { Assert.Less(TerraMath.JsHypot(x - q[0], z - q[1]), .085, at + " leaps"); Assert.Less(Math.Abs(y - q[2]), .13, at + " leaps up or down"); } was[key] = new[] { x, z, y };
                Grips.At? right, left; if (a.H != null) s.Grasp(a.H, out right, out left); else s.Grasp(a.F, out right, out left); foreach (var (g, side) in new[] { (right, -1), (left, 1) }) if (g.HasValue) Assert.Less(Math.Sqrt(Math.Pow(g.Value.X - side * Grips.ARM_X, 2) + Math.Pow(g.Value.Y - Grips.ARM_Y, 2) + Math.Pow(g.Value.Z, 2)), Grips.REACH + .01, at + ": out of reach");
            }
        }
        static int Lacking(Marketlife s) { for (int k = Weighing.ALL - 1; k >= 0; k--) if (s.Scale.Pan.Count(p => p.Kind == k) + s.Scale.Coming.Count(p => p.Kind == k) < s.Scale.Plan[k]) return k; return -1; }

        [Test]
        public void NeighboursTradeAndGoHome()
        {
            var rig = Village(out var s, out _); var was = new Dictionary<object, double[]>(); var shows = new HashSet<string>(); var says = new HashSet<string>(); int served = 0; s.Served += _ => served++; Assert.IsTrue(s.Start(), s.Why); double t = 0; string before = "none"; int sold = 0; for (; t < 700 && s.On; t += .05)
            {
                rig.folk.Update(.05, t); s.Update(.05, t); Look(s, was, t); shows.Add(s.Show); if (s.Show == "right" && before != "right") sold++; before = s.Show; Assert.IsFalse(s.Mine); foreach (var a in s.Actors) says.Add(s.Says(a.F)); foreach (var say in new[] { s.Tells(0), s.Tells(1) }) Assert.That(say.Length, Is.InRange(3, 110), say);
            }
            Assert.IsFalse(s.On, "it ends by itself"); Assert.GreaterOrEqual(sold, 2); Assert.AreEqual(0, served, "the player did nothing"); Assert.AreEqual(0, s.Book.Served); foreach (var show in new[] { "call", "ask", "weigh", "right", "pack" }) Assert.Contains(show, shows.ToList()); Assert.Greater(says.Count, 5, string.Join(", ", says)); foreach (var f in rig.folk.People) { Assert.AreEqual(0, f.SitY, 1e-9); Assert.IsTrue(!f.Hw, "everyone is free again"); }
        }

        [Test]
        public void ThePlayerServesTheBuyers()
        {
            var rig = Village(out var s, out var small, 1, true); var b = s.Courts()[0]; int neat = 0, late = 0, ended = 0, first = -1, all = -1; s.Served += q => { if (q) neat++; else late++; }; s.Ended += (n, a) => { first = n; all = a; ended++; }; double t = 0; for (; t < 20 || t < 300 && !small.List.Exists(h => small.Idle(h) && Math.Abs(h.X - 19) < 12 && Math.Abs(h.Z - 14) < 12); t += .05) { rig.folk.Update(.05, t); small.Update(.05, t); } s.Watched = true; Assert.IsTrue(s.Start(true, b), s.Why); s.Play(true); Assert.IsTrue(s.Mine); Assert.IsTrue(s.Hosted); Assert.IsTrue(s.Actors.Exists(a => a.H != null), "a child comes as well"); var was = new Dictionary<object, double[]>();
            void For(double secs) { for (double n = 0; n < secs; n += .05, t += .05) { rig.folk.Update(.05, t); small.Update(.05, t); s.Update(.05, t); Look(s, was, t); } } void Until(Func<bool> so) { for (int n = 0; n < 1200 && !so(); n++) For(.05); Assert.IsTrue(so(), s.Show + " " + s.ShowT); }
            int Drawn(int kind) => s.Parts.First(p => p.Mesh == "own_mk_" + kind).N; Until(() => s.Serves); var who = s.Who; For(6); Assert.IsTrue(s.Serves, "they wait for the player"); Assert.AreSame(who, s.Who); Assert.AreEqual(s.Scale.Wish, s.Scale.Wish.Trim()); Assert.IsFalse(s.Return(), "the pan is empty"); Assert.AreEqual(s.Scale.Brass.Count(q => q == 5), s.Parts.First(p => p.Mesh == "own_mk_w5").N);
            // too much, and back again
            Assert.IsTrue(s.Send(Weighing.PUMPKIN, 0)); Assert.IsFalse(s.Takes1); For(.1); Assert.AreEqual(1, Drawn(Weighing.PUMPKIN)); For(2.5); Assert.AreEqual(1, s.Scale.Pan.Count); Assert.AreEqual("Перевесило: коснитесь чаши, и верхнее вернётся", s.Tells(0)); Assert.IsTrue(s.Return()); For(1); Assert.AreEqual(0, Drawn(Weighing.PUMPKIN)); while (Lacking(s) is int k && k >= 0) { Assert.IsTrue(s.Send(k, 0)); For(.3); } Until(() => s.Show == "right"); Assert.AreEqual(1, late); Assert.AreEqual(0, neat); Assert.AreEqual(1, s.Done);
            Until(() => s.Show == "pack"); For(1); var seen = new HashSet<Gathering.Actor> { who }; while (s.Show != "over") { Until(() => s.Serves || s.Show == "over"); if (s.Show == "over") break; if (seen.Count < s.Actors.Count - 1) Assert.IsTrue(seen.Add(s.Who), "whoever was not served yet comes first"); while (Lacking(s) is int k && k >= 0) { Assert.IsTrue(s.Send(k, 0)); For(.3); } Until(() => !s.Serves); }
            Assert.AreEqual(1, ended); Assert.AreEqual(Weighing.BUYERS, all); Assert.AreEqual(Weighing.BUYERS - 1, first); Assert.AreEqual(Weighing.BUYERS - 1, neat); Assert.AreEqual(Weighing.BUYERS, s.Book.Served); For(2); s.Play(); Until(() => s.Serves); Assert.AreEqual(0, s.Done, "once more"); s.Send(Lacking(s), 0); s.Watched = false; s.Quit(); Assert.IsFalse(s.Mine); Assert.IsFalse(s.Send(0, 0)); for (int n = 0; n < 500 && s.On; n++) For(1); Assert.IsFalse(s.On, "they go on without the player and go home: " + s.Show); Assert.AreEqual(1, ended); Assert.AreEqual(Weighing.BUYERS, s.Book.Served);
        }

        [Test]
        public void RainSendsThemHome()
        {
            double wet = 0; var rig = Village(out var s, out _); s.WetK = () => wet; s.Watched = true; Assert.IsTrue(s.Start(true), s.Why); int all = s.Actors.Count; Assert.Greater(all, 2); rig.folk.Yields = s.Yield; Assert.IsNull(s.Yield(), "the player is here"); s.Watched = false; double t = 0; for (; t < 60 && s.Show != "weigh"; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } wet = 1; double from = t; for (; t < from + 240 && s.On; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } Assert.IsFalse(s.On, "all have gone: " + s.Show + " " + string.Join(" ", s.Actors.Select(a => a.K + a.St))); StringAssert.Contains("дождь", s.Tells(0));
        }

        // the scales and the box stand in every market, whoever trades there, and its lanterns burn in the evening
        [Test]
        public void EveryMarketHasItsScales()
        {
            double eve = 0; var rig = Village(out var s, out _, 2); var other = new Marketlife(rig.land, rig.lands, rig.sites, rig.folk, null, 1) { Mate = s }; s.Mate = other; rig.Wire(other, 98); s.Eve = other.Eve = () => eve; int N(Marketlife l, string mesh) => l.Parts.First(p => p.Mesh == mesh).N; var at = s.Courts(); Assert.AreEqual(2, at.Count); for (int turn = 0; turn < 2; turn++)
            {
                if (turn == 1) { Assert.IsTrue(s.Start(true, at[1]), s.Why); Assert.AreSame(at[1], s.House); eve = 1; } for (double t = 0; t < 2; t += .05) { s.Update(.05, t); other.Update(.05, t); } Assert.AreEqual(2, N(s, "own_mk_base") + N(other, "own_mk_base")); Assert.AreEqual(2, N(s, "own_mk_beam") + N(other, "own_mk_beam")); Assert.AreEqual(4, N(s, "own_mk_pan") + N(other, "own_mk_pan")); Assert.AreEqual(2, N(s, "own_mk_box")); Assert.AreEqual(4, N(s, "own_stl_lamp")); Assert.AreEqual(turn * 4, N(s, "rs_wm_core"));
            }
            foreach (var row in Updates.Rows.Where(r => r.Where == Marketstall.KIND)) Assert.That(row.Words.Length, Is.InRange(20, 115)); foreach (string name in new[] { "base", "beam", "pan", "box", "basket", "w1", "w2", "w5", "0", "1", "2", "3" }) { var tri = new List<int>(); Herds.Shape("own_mk_" + name, new List<double>(), new List<double>(), new List<double>(), tri); Assert.That(tri.Count / 3, Is.InRange(20, 4200), name); }
        }
    }
}
