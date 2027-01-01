// Step U1251: dinner in the festive grove. The seats, the plates and the dishes are where the drawn tables are, nobody walks through a table or a pole; neighbours and children sit down, wish for something, get it, eat, lift their mugs
// and go home; the player's gifts are right or wrong, and the longest row of wishes guessed at once is kept.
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
    public class GroveTests
    {
        // the grove as it is drawn
        static float[] Walls(string only)
        {
            using (var rd = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("TerraMir/village455").bytes)))
            {
                bool indexed = Encoding.ASCII.GetString(rd.ReadBytes(4)) == "V451"; int models = rd.ReadInt32(); for (int k = 0; k < models; k++)
                {
                    string key = Encoding.UTF8.GetString(rd.ReadBytes(rd.ReadInt32())); int n = rd.ReadInt32(), m = indexed ? rd.ReadInt32() : n; var v = new float[n * 11]; for (int j = 0; j < v.Length; j++) v[j] = rd.ReadSingle(); var at = new int[m]; for (int j = 0; j < m; j++) at[j] = indexed ? rd.ReadUInt16() : j; if (key != only) continue;
                    var p = at.SelectMany(t => new[] { v[t * 11], v[t * 11 + 1], v[t * 11 + 2] }).ToArray(); var c = at.SelectMany(t => new[] { v[t * 11 + 8], v[t * 11 + 9], v[t * 11 + 10] }).Select(q => (float)Evening.ToLinear(q)).ToArray(); var rest = new List<int>(); var pos = new List<double>(); var tri = new List<int>();
                    Assert.IsTrue(Fittings.Strip(key, p, c, rest, pos, new List<double>(), new List<double>(), tri)); return rest.SelectMany(q => new[] { p[q * 3], p[q * 3 + 1], p[q * 3 + 2] }).Concat(tri.SelectMany(q => new[] { (float)pos[q * 3], (float)pos[q * 3 + 1], (float)pos[q * 3 + 2] })).Select((h, k) => k % 3 == 1 ? h + (float)Festivities.Rise(key) : h).ToArray();
                }
            }
            return null;
        }

        [TestCase("bld_feastgrove"), TestCase("bld_feastgrove2")]
        public void TheSeatsAreAtTheTablesAndTheWaysAreFree(string key)
        {
            var walls = Walls(key); Assert.NotNull(walls, key); double Under(double u, double w, double from) { double d = SwallowNest.Ray(walls, u, from, w, 0, -1, 0, from + .1); return double.IsInfinity(d) || d < 0 || d > from + .1 ? 0 : from - d; }
            // (from under the awning: what hangs or stands lower than a resident's head counts)
            void Free(double au, double av, double bu, double bv, string what) { for (double t = 0; t <= 1; t += .1) { double u = au + (bu - au) * t, w = av + (bv - av) * t; if (Math.Abs(u) > .84 || Math.Abs(w) > .84) continue; foreach (double side in new[] { -.035, 0, .035 }) { bool over = Math.Abs(bu - au) > Math.Abs(bv - av); double a = u + (over ? 0 : side), b = w + (over ? side : 0); Assert.Less(Under(a, b, .52), Grovetable.Lift(u, w) + .060, $"{key}: {what} at {a:F2},{b:F2}"); } } }
            for (int g = 0; g < Grovetable.GATES.Length; g++) for (int k = -1; k < Grovetable.SEATS; k++) { var way = Grovetable.Way(g, k, out double far); Assert.Greater(way.Length, 1); Assert.Less(far, 4.4, $"{g} to {k}"); Assert.AreSame(Grovetable.GATES[g], way[0]); for (int q = 1; q < way.Length; q++) Free(way[q - 1][0], way[q - 1][1], way[q][0], way[q][1], $"from {g} to {k}"); }
            for (int k = 0; k < Grovetable.SEATS; k++)
            {
                var s = Grovetable.SEAT[k]; var p = Grovetable.PLATES[k]; for (int q = 0; q < 8; q++) { double y = Under(s[0] + .035 * Math.Cos(q * Math.PI / 4), s[1] + .035 * Math.Sin(q * Math.PI / 4), .52); Assert.Less(y, Grovetable.DECK + .06, $"{key}: seat {k} is free"); Assert.Greater(y, Grovetable.DECK - .02, $"{key}: seat {k} has a floor"); }
                for (int q = 0; q < 8; q++) Assert.AreEqual(Grovetable.CLOTH, Under(p[0] + .030 * Math.Cos(q * Math.PI / 4), p[1] + .030 * Math.Sin(q * Math.PI / 4), .60), Grovetable.Own(k) ? .010 : .014, $"{key}: plate {k} lies on the cloth"); double face = Grovetable.Facing(k), ahead = (p[0] - s[0]) * Math.Sin(face) + (p[1] - s[1]) * Math.Cos(face), aside = Math.Abs((p[0] - s[0]) * Math.Cos(face) - (p[1] - s[1]) * Math.Sin(face));
                Assert.That(ahead, Is.InRange(.09, .19), "plate " + k + " is before the guest"); Assert.Less(aside, .05, "plate " + k); for (int j = 0; j < k; j++) { Assert.Greater(Grovetable.Hyp(p[0] - Grovetable.PLATES[j][0], p[1] - Grovetable.PLATES[j][1]), .085, $"plates {j}, {k}"); Assert.Greater(Grovetable.Hyp(s[0] - Grovetable.SEAT[j][0], s[1] - Grovetable.SEAT[j][1]), .18, $"seats {j}, {k}"); }
            }
            for (int k = 0; k < Grovefare.ALL; k++) { var d = Grovefare.DISH[k]; Assert.Greater(Under(d[0], d[2], .60), Grovetable.CLOTH + .012, $"{key}: {Grovefare.NAMES[k]} stands there"); foreach (var p in Grovetable.PLATES) Assert.Greater(Grovetable.Hyp(d[0] - p[0], d[2] - p[1]), .10, Grovefare.NAMES[k]); }
            foreach (var b in Grovetable.BENCHES) for (double t = -1; t <= 1; t += .25) { double u = b[0] + Math.Cos(b[2]) * t * Grovetable.BENCHL * b[3], w = b[1] - Math.Sin(b[2]) * t * Grovetable.BENCHL * b[3]; Assert.Less(Under(u, w, .52), Grovetable.DECK + .03, $"{key}: the bench stands in something at {u:F2},{w:F2}"); }
        }

        [Test]
        public void EveryWishHasItsRiddles()
        {
            Assert.AreEqual(Grovefare.ALL, Grovefare.WISHES.Length); Assert.AreEqual(Grovefare.ALL, Grovefare.NAMES.Length); Assert.AreEqual(Grovefare.ALL, Grovefare.GIVES.Length); var all = Grovefare.WISHES.SelectMany(w => w).ToList(); Assert.AreEqual(36, all.Count); Assert.AreEqual(36, all.Distinct().Count()); foreach (var w in all.Concat(Grovefare.TOASTS)) Assert.That(w.Length, Is.InRange(6, 60), w); foreach (var t in Grovefare.TOASTS) StringAssert.EndsWith("!", t);
            // a riddle does not name the dish, the last one does
            var roots = new[] { "пирог", "квас", "яблок", "булоч", "похлёб", "сбит" }; for (int k = 0; k < Grovefare.ALL; k++) for (int n = 0; n < 6; n++) Assert.AreEqual(n == 5, Grovefare.WISHES[k][n].ToLowerInvariant().Contains(roots[k]), Grovefare.WISHES[k][n]);
            foreach (string name in new[] { "own_gv_bench", "own_gv_stool", "own_gv_plate0", "own_gv_plate1", "own_gv_2b" }.Concat(Enumerable.Range(0, Grovefare.ALL).Select(k => "own_gv_" + k))) { var tri = new List<int>(); Herds.Shape(name, new List<double>(), new List<double>(), new List<double>(), tri); Assert.That(tri.Count / 3, Is.InRange(20, 2600), name); }
        }

        [Test]
        public void TheLongestRowIsKept()
        {
            var b = Hostbook.From(""); Assert.IsTrue(b.Served(true)); Assert.IsTrue(b.Served(true)); Assert.IsFalse(b.Served(false)); Assert.IsFalse(b.Served(true)); b.Dinners++; var c = Hostbook.From(b.Saved); Assert.AreEqual(2, c.Best); Assert.AreEqual(4, c.Fed); Assert.AreEqual(1, c.Row); Assert.AreEqual(1, c.Dinners); Assert.IsFalse(c.Served(true)); Assert.IsTrue(c.Served(true)); Assert.AreEqual(3, c.Best); var odd = Hostbook.From("2,x,-5,9"); Assert.AreEqual(0, odd.Fed); Assert.AreEqual(0, odd.Dinners); Assert.AreEqual(2, odd.Row);
        }

        static SceneRig Village(out Grovelife s, out Kids small, int groves = 1, bool kids = false)
        {
            var rig = new SceneRig(); for (int k = 0; k < groves; k++) rig.sites.List.Add(new Building { T = Grovetable.KIND, I = 18 + 5 * k, J = 13, Done = true, Prog = 1, Lvl = 1 }); rig.sites.IndexBuildings(); small = null; if (kids) { rig.sites.List.Add(new Building { T = "school", I = 22, J = 16, Done = true, Prog = 1, Lvl = 1 }); rig.sites.IndexBuildings(); small = new Kids(rig.folk, rig.land, rig.lands, rig.sites) { Eve = () => 0, RainNow = () => false, Rain = over => false }; }
            s = new Grovelife(rig.land, rig.lands, rig.sites, rig.folk, small); rig.Wire(s, 97); return rig;
        }
        // nobody leaps, no hand holds what is out of its reach, and no food is drawn twice at one place
        static void Look(SceneRig rig, Grovelife s, Dictionary<object, double[]> was, double t)
        {
            foreach (var who in was.Keys.ToList()) if (!s.Actors.Exists(a => a.St != "way" && (ReferenceEquals(a.F, who) || ReferenceEquals(a.H, who)))) was.Remove(who); foreach (var a in s.Actors)
            {
                if (a.St == "way") continue; double x = a.H != null ? a.H.X : a.F.X, z = a.H != null ? a.H.Z : a.F.Z, y = s.Head(a)[1]; object key = a.H != null ? (object)a.H : a.F; string at = $"{a.K} {a.St} at {t:F2} s {a.U:F2},{a.V:F2} {s.Show} {s.ShowT:F2}"; if (was.TryGetValue(key, out var q)) { Assert.Less(TerraMath.JsHypot(x - q[0], z - q[1]), .085, at + " leaps"); Assert.Less(Math.Abs(y - q[2]), .13, at + " leaps up or down"); } was[key] = new[] { x, z, y };
                Grips.At? right, left; if (a.H != null) s.Grasp(a.H, out right, out left); else s.Grasp(a.F, out right, out left); foreach (var (g, side) in new[] { (right, -1), (left, 1) }) if (g.HasValue) Assert.Less(Math.Sqrt(Math.Pow(g.Value.X - side * Grips.ARM_X, 2) + Math.Pow(g.Value.Y - Grips.ARM_Y, 2) + Math.Pow(g.Value.Z, 2)), Grips.REACH + .01, at + ": out of reach");
            }
        }

        [Test]
        public void NeighboursDineAndGoHome()
        {
            var rig = Village(out var s, out _); var was = new Dictionary<object, double[]>(); var shows = new HashSet<string>(); var says = new HashSet<string>(); int most = 0, food = 0; Assert.IsTrue(s.Start(), s.Why); double t = 0; for (; t < 700 && s.On; t += .05)
            {
                rig.folk.Update(.05, t); s.Update(.05, t); Look(rig, s, was, t); shows.Add(s.Show); most = Math.Max(most, s.Dining); Assert.IsFalse(s.Mine); foreach (var a in s.Actors) says.Add(s.Says(a.F)); foreach (var say in new[] { s.Tells(0), s.Tells(1), s.Score }) Assert.That(say.Length, Is.InRange(3, 110), say); food = Math.Max(food, Enumerable.Range(0, Grovefare.ALL).Sum(k => s.Parts.First(p => p.Mesh == "own_gv_" + k).N));
            }
            Assert.IsFalse(s.On, "it ends by itself"); Assert.GreaterOrEqual(s.Dinners, 2); Assert.GreaterOrEqual(most, 2, "of five"); Assert.GreaterOrEqual(food, 2); foreach (var show in new[] { "ask", "pass", "thanks", "toast", "over", "clear" }) Assert.Contains(show, shows.ToList()); Assert.Greater(says.Count, 5, string.Join(", ", says)); foreach (var f in rig.folk.People) { Assert.AreEqual(0, f.SitY, 1e-9); Assert.AreEqual(0, f.RotX, 1e-9); Assert.IsTrue(!f.Hw, "everyone is free again"); }
        }

        [Test]
        public void ThePlayerGivesWhatTheGuestsWishFor()
        {
            var rig = Village(out var s, out var small, 1, true); var b = s.Courts()[0]; int right = 0, late = 0, guessed = -1, asked = -1, ended = 0; s.Gave += q => { if (q) right++; else late++; }; s.Ended += (g, a) => { guessed = g; asked = a; ended++; }; s.Watched = true; Assert.IsTrue(s.Start(true, b), s.Why); s.Play(true); Assert.IsTrue(s.Mine); Assert.IsTrue(s.Hosted); var was = new Dictionary<object, double[]>(); double t = 0;
            void For(double secs) { for (double n = 0; n < secs; n += .05, t += .05) { rig.folk.Update(.05, t); small.Update(.05, t); s.Update(.05, t); Look(rig, s, was, t); } } void Until(Func<bool> so) { for (int n = 0; n < 1200 && !so(); n++) For(.05); Assert.IsTrue(so(), s.Show + " " + s.ShowT); }
            int Lying(int kind) => s.Parts.First(p => p.Mesh == "own_gv_" + kind).N + (kind == Grovefare.FRUIT ? s.Parts.First(p => p.Mesh == "own_gv_2b").N : 0); Until(() => s.Asks); var first = s.Who; For(5); Assert.IsTrue(s.Asks, "they wait for the player"); Assert.AreSame(first, s.Who); string riddle = s.Wished; StringAssert.Contains(riddle, s.Tells(0)); Assert.AreEqual(s.Title, s.Score);
            int wrong = (s.Want + 1) % Grovefare.ALL; s.Carry(wrong, .0, .45, .2); For(.1); Assert.AreEqual(wrong, s.Held); Assert.AreEqual(1, Lying(wrong)); int other = s.Actors.First(a => a.K >= 0 && a != s.Who).K; Assert.AreEqual(-1, s.Give(wrong, other), "another guest asks for nothing"); Assert.AreEqual(0, s.Missed); For(1.2); Assert.AreEqual(0, Lying(wrong), "it is back on the table"); Assert.AreEqual(0, s.Give(wrong, s.Who.K)); Assert.IsFalse(s.Asks, "they shake their head"); StringAssert.Contains("Нет", s.Tells(0)); Until(() => s.Asks); Assert.AreEqual(1, s.Missed); StringAssert.Contains(char.ToLowerInvariant(Grovefare.WISHES[s.Want][5][0]) + Grovefare.WISHES[s.Want][5].Substring(1), s.Wished, "now they say it plainly");
            int want = s.Want; Assert.AreEqual(1, s.Give(want, s.Who.K)); Assert.AreEqual(1, late); Until(() => s.Show == "thanks"); For(.1); Assert.AreEqual(1, Lying(want)); var seen = new HashSet<Gathering.Actor> { first }; int served = 1; while (true) { Until(() => s.Asks || s.Show == "toast"); if (s.Show == "toast") break; Assert.IsTrue(seen.Add(s.Who), "each of them once"); Assert.AreEqual(1, s.Give(s.Want, s.Who.K)); served++; } Assert.That(served, Is.InRange(3, Grovelife.ASKS)); Assert.AreEqual(served - 1, right);
            Assert.AreEqual(1, ended); Assert.AreEqual(served - 1, guessed); Assert.AreEqual(served, asked); Assert.AreEqual($"Угадано: {served - 1} из {served}", s.Score); Until(() => s.Show == "over"); For(2); Assert.AreEqual(1, s.Dinners); s.Play(); Until(() => s.Asks); Assert.AreEqual(s.Title, s.Score, "once more"); s.Carry(0, 0, .45, 0); s.Watched = false; s.Quit(); Assert.AreEqual(-1, s.Held); Assert.IsFalse(s.Mine); for (int n = 0; n < 500 && s.On; n++) For(1); Assert.IsFalse(s.On, "they go on without the player and go home"); Assert.AreEqual(1, ended);
        }

        [Test]
        public void RainSendsThemHomeAndWhoDinesIsCalledAway()
        {
            double wet = 0; var rig = Village(out var s, out _); s.WetK = () => wet; s.Watched = true; Assert.IsTrue(s.Start(true), s.Why); int all = s.Actors.Count; Assert.Greater(all, 3); rig.folk.Yields = s.Yield; Assert.IsNull(s.Yield(), "the player is here"); s.Watched = false; var host = s.Lead.F; var f = s.Yield(); Assert.IsNotNull(f); Assert.AreNotSame(host, f); Assert.AreEqual(all - 1, s.Actors.Count); Assert.AreEqual(0, f.SitY); Assert.IsTrue(rig.folk.Walkable(rig.folk.CellOf(f)), "on the ground");
            double t = 0; for (; t < 60 && s.Show != "ask"; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } wet = 1; double from = t; for (; t < from + 200 && s.On; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } Assert.IsFalse(s.On, "all have gone: " + s.Show + " " + string.Join(" ", s.Actors.Select(a => a.K + a.St))); StringAssert.Contains("дождь", s.Tells(0));
        }

        // the benches and the stools stand in every grove, whoever dines there
        [Test]
        public void TheTablesAreLaidInEveryGrove()
        {
            var rig = Village(out var s, out _, 2); var other = new Grovelife(rig.land, rig.lands, rig.sites, rig.folk, null, 1) { Mate = s }; s.Mate = other; rig.Wire(other, 98); var at = s.Courts(); Assert.IsTrue(s.Start(true, at[1]), s.Why); Assert.AreSame(at[1], s.House); Assert.IsTrue(other.At(at[0]) || !other.On); for (double t = 0; t < 3; t += .05) { s.Update(.05, t); other.Update(.05, t); } Assert.AreEqual(8, s.Parts.First(p => p.Mesh == "own_gv_bench").N); Assert.AreEqual(8, s.Parts.First(p => p.Mesh == "own_gv_stool").N); Assert.AreEqual(0, other.Parts.First(p => p.Mesh == "own_gv_bench").N);
            foreach (var row in Updates.Rows.Where(r => r.Where == Grovetable.KIND)) Assert.That(row.Words.Length, Is.InRange(20, 115));
        }
    }
}
