// Step U1250: the yard for rings. A ring thrown at a post drops over it, one thrown beside it does not, and none leaves the sand; the posts are where the scene takes them to be and nobody walks through one; neighbours play a game to
// its end, gather the rings and go home, and the player's throws count for the one on the right.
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
    public class QuoitTests
    {
        // the yard as it is drawn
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
        static Quoit Thrown(List<Quoit> all, int whose, double x, double z, double dt = .05)
        {
            var q = new Quoit(whose, 0) { X = Ringyard.PLACES[whose][0] + .08, Y = .53, Z = .30 }; all.Add(q); q.Throw(x, z); double lx = q.X, ly = q.Y, lz = q.Z; for (double t = 0; q.Moves; t += dt)
            {
                Assert.Less(t, 6, "it comes to rest"); q.Update(dt, all); Assert.Less(Math.Sqrt((q.X - lx) * (q.X - lx) + (q.Y - ly) * (q.Y - ly) + (q.Z - lz) * (q.Z - lz)), 2.4 * dt + .03, "it leaps at " + t); Assert.LessOrEqual(Math.Abs(q.X), Ringyard.SIDE + 1e-6); Assert.GreaterOrEqual(q.Z, -Ringyard.BACK - 1e-6); Assert.Greater(q.Y, Ringyard.FLOOR); lx = q.X; ly = q.Y; lz = q.Z;
            }
            return q;
        }

        [Test]
        public void AWellThrownRingStaysOnThePost()
        {
            for (int p = 0; p < 3; p++)
            {
                var all = new List<Quoit>(); double high = 0; for (int n = 0; n < 6; n++) { var q = Thrown(all, n % 2, Ringyard.POSTS[p][0] + .02 * Math.Cos(n), Ringyard.POSTS[p][1] + .02 * Math.Sin(n)); Assert.AreEqual("post", q.St); Assert.AreEqual(p, q.Post); Assert.AreEqual(p == 0 ? 1 : 2, q.Counts); Assert.Greater(q.Y, high + .02, "one on the other"); Assert.Less(q.Y, Ringyard.TOP - .03); high = q.Y; Assert.Less(Quoit.Hyp(q.X - Ringyard.POSTS[p][0], q.Z - Ringyard.POSTS[p][1]), .06); }
            }
            var far = Thrown(new List<Quoit>(), 1, .17, -.02); Assert.AreEqual("sand", far.St); Assert.AreEqual(0, far.Counts); var by = Thrown(new List<Quoit>(), 1, .09, -.10); Assert.AreEqual("sand", by.St, "it knocks against the knob and falls beside it"); Assert.Greater(Quoit.Hyp(by.X, by.Z + .10), Ringyard.STANDR + Quoit.R, "not through the stand");
        }

        [Test]
        public void TheMissesStayOnTheSand()
        {
            var r = new System.Random(3); int on = 0; var all = new List<Quoit>(); for (int n = 0; n < 240; n++) { if (n % 10 == 0) all.Clear(); var p = Ringyard.POSTS[n % 3]; var q = Thrown(all, n % 2, p[0] + .09 * (r.NextDouble() * 2 - 1), p[1] + .09 * (r.NextDouble() * 2 - 1), 1 / 30.0); if (q.Counts > 0) on++; } Assert.That(on, Is.InRange(60, 180), "neither too easy nor too hard");
        }

        [Test]
        public void TwoTakeTurnsWithFiveRingsEach()
        {
            var m = new Ringmatch(); m.Begin(1); Assert.AreEqual(10, m.Rings.Count); for (int n = 0; n < 10; n++) { Assert.IsFalse(m.Over); int who = n % 2 == 0 ? 1 : 0; Assert.AreEqual(who, m.Turn); Assert.AreEqual(5 - n / 2, m.Left(who)); var q = m.Next(); Assert.AreEqual(who, q.Whose); q.St = who == 1 ? "post" : "sand"; q.Post = who == 1 ? n % 3 : -1; Assert.AreEqual(who == 1 ? n % 3 == 0 ? 1 : 2 : 0, m.Counted(q)); } Assert.IsTrue(m.Over); Assert.IsNull(m.Next()); Assert.AreEqual(1, m.Winner); Assert.AreEqual(0, m.Score[0]); Assert.AreEqual(8, m.Score[1]); m.Begin(0); Assert.AreEqual(-1, m.Winner); Assert.AreEqual(5, m.Left(0));
            var b = Ringbook.From(""); Assert.IsTrue(b.Note(4, 6)); Assert.AreEqual(0, b.Won); Assert.IsFalse(b.Note(3, 1)); Assert.IsTrue(b.Note(7, 7)); var again = Ringbook.From(b.Saved); Assert.AreEqual(7, again.Best); Assert.AreEqual(1, again.Won); Assert.AreEqual(3, again.Played); Assert.AreEqual(0, Ringbook.From("x,-4,z").Played); Assert.AreEqual(Ringbook.MOST, Ringbook.From("99,1,1").Best);
        }

        [TestCase("bld_ringyard"), TestCase("bld_ringyard2")]
        public void ThePostsStandThereAndNobodyWalksThroughOne(string key)
        {
            var walls = Walls(key); Assert.NotNull(walls, key); double Under(double u, double w, double from) { double d = SwallowNest.Ray(walls, u, from, w, 0, -1, 0, from + .1); return double.IsInfinity(d) || d > from + .1 ? 0 : from - d; }
            foreach (var p in Ringyard.POSTS) { Assert.AreEqual(Ringyard.TOP, Under(p[0] + .004, p[1] + .003, .90), .020, key + ": the knob"); Assert.AreEqual(Ringyard.FLOOR, Under(p[0] + .21, p[1] + .01, .60), .012, key + ": sand beside it"); } Assert.Less(Under(.0 + .05, -.10, .50), Ringyard.Foot(0) + .004, "the small ring on the middle post");
            for (int k = 0; k < Ringyard.SEATS; k++) { var s = Ringyard.PLACES[k]; for (int q = 0; q < 8; q++) { double y = Under(s[0] + .05 * Math.Cos(q * Math.PI / 4), s[1] + .05 * Math.Sin(q * Math.PI / 4), .60); Assert.Less(y, Ringyard.Lift(s[0], s[1]) + .02, $"{key}: place {k} is free"); Assert.Greater(y, Ringyard.Lift(s[0], s[1]) - .02, $"{key}: place {k} has a floor"); } }
            void Free(double au, double av, double bu, double bv, string what) { for (double t = 0; t <= 1; t += .1) { double u = au + (bu - au) * t, w = av + (bv - av) * t; if (Math.Abs(u) > .80 || Math.Abs(w) > .80) continue; foreach (double side in new[] { -.045, 0, .045 }) { bool over = Math.Abs(bu - au) > Math.Abs(bv - av); double a = u + (over ? 0 : side), b = w + (over ? side * .6 : 0); Assert.Less(Under(a, b, .60), Ringyard.Lift(u, w) + .060, $"{key}: {what} at {a:F2},{b:F2}"); } } }
            for (int g = 0; g < Ringyard.GATES.Length; g++) for (int k = 0; k < Ringyard.SEATS; k++) { var way = Ringyard.Way(g, k, out double far); Assert.Greater(way.Length, 1); Assert.Less(far, 4.4, $"{g} to {k}"); Assert.AreSame(Ringyard.PLACES[k], way[way.Length - 1]); for (int q = 1; q < way.Length; q++) Free(way[q - 1][0], way[q - 1][1], way[q][0], way[q][1], $"from {g} to {k}"); }
            for (int k = 0; k < 2; k++) { var r = Ringyard.ROUND[k]; Free(Ringyard.PLACES[k][0], Ringyard.PLACES[k][1], r[0].u, r[0].v, "round " + k); for (int q = 1; q < r.Length; q++) Free(r[q - 1].u, r[q - 1].v, r[q].u, r[q].v, "round " + k + " " + q); Free(r[r.Length - 1].u, r[r.Length - 1].v, Ringyard.PLACES[k][0], Ringyard.PLACES[k][1], "back " + k); CollectionAssert.AreEquivalent(new[] { 0, 1, 2 }, r.Where(q => q.post >= 0).Select(q => q.post)); }
        }

        static SceneRig Village(out Ringlife s, int yards = 1, bool kids = false)
        {
            var rig = new SceneRig(); for (int k = 0; k < yards; k++) rig.sites.List.Add(new Building { T = Ringyard.KIND, I = 18 + 5 * k, J = 13, Done = true, Prog = 1, Lvl = 1 }); rig.sites.IndexBuildings(); s = new Ringlife(rig.land, rig.lands, rig.sites, rig.folk, null); rig.Wire(s, 91); return rig;
        }
        static void Look(SceneRig rig, Ringlife s, Dictionary<object, double[]> was, double t)
        {
            foreach (var who in was.Keys.ToList()) if (!(who is Quoit) && !s.Actors.Exists(a => a.St != "way" && ReferenceEquals(a.F, who))) was.Remove(who); foreach (var a in s.Actors)
            {
                if (a.St == "way") continue; double x = a.F.X, z = a.F.Z, y = rig.land.StandY(x, z) + a.F.SitY; string at = $"{a.K} {a.St} at {t:F2} s {a.U:F2},{a.V:F2} {s.Show} {s.ShowT:F2}"; if (was.TryGetValue(a.F, out var q)) { Assert.Less(TerraMath.JsHypot(x - q[0], z - q[1]), .085, at + " leaps"); Assert.Less(Math.Abs(y - q[2]), .13, at + " leaps up or down"); } was[a.F] = new[] { x, z, y };
                s.Grasp(a.F, out var right, out var left); foreach (var (g, side) in new[] { (right, -1), (left, 1) }) if (g.HasValue) Assert.Less(Math.Sqrt(Math.Pow(g.Value.X - side * Grips.ARM_X, 2) + Math.Pow(g.Value.Y - Grips.ARM_Y, 2) + Math.Pow(g.Value.Z, 2)), Grips.REACH + .005, at + ": out of reach");
            }
            if (!s.On) return; foreach (var r in s.Match.Rings) { if (r.St == "pile") { was.Remove(r); continue; } if (was.TryGetValue(r, out var q)) Assert.Less(Math.Sqrt(Math.Pow(r.X - q[0], 2) + Math.Pow(r.Z - q[1], 2) + Math.Pow(r.Y - q[2], 2)), .19, $"the ring {r.Whose}.{r.Nth} {r.St} leaps at {t:F2} s, {s.Show} {s.ShowT:F2}"); was[r] = new[] { r.X, r.Z, r.Y }; }
        }

        [Test]
        public void NeighboursPlayToTheEndAndGatherTheRings()
        {
            var rig = Village(out var s); var was = new Dictionary<object, double[]>(); var shows = new HashSet<string>(); int games = 0, most = 0, hits = 0; bool clapped = false; double score = 0; Assert.IsTrue(s.Start(), s.Why); double t = 0; for (; t < 700 && s.On; t += .05)
            {
                rig.folk.Update(.05, t); s.Update(.05, t); Look(rig, s, was, t); shows.Add(s.Show); games = Math.Max(games, s.Games); most = Math.Max(most, s.Looking); if (s.Show == "after" && s.Lately > 0) { hits++; StringAssert.StartsWith("Есть!", s.Tells(0)); } clapped |= s.Actors.Any(a => s.Says(a.F) == "хлопает меткому броску"); score = Math.Max(score, s.Match.Score[0] + s.Match.Score[1]); Assert.IsFalse(s.Mine);
                foreach (var say in new[] { s.Tells(0), s.Tells(1), s.Score() }) Assert.That(say.Length, Is.InRange(3, 90), say); Assert.LessOrEqual(s.Match.Rings.Count(r => r.St == "hand"), 1);
            }
            Assert.IsFalse(s.On, "it ends by itself"); Assert.GreaterOrEqual(games, 2); Assert.GreaterOrEqual(most, 1, "somebody looks on"); Assert.Greater(hits, 0); Assert.Greater(score, 2); Assert.IsTrue(clapped); foreach (var show in new[] { "turn", "aim", "swing", "fly", "after", "over", "gather", "lay" }) Assert.Contains(show, shows.ToList()); Assert.IsTrue(s.Match.Rings.All(r => r.St == "pile")); foreach (var f in rig.folk.People) { Assert.AreEqual(0, f.SitY, 1e-9); Assert.AreEqual(0, f.RotX, 1e-9); Assert.IsTrue(!f.Hw, "everyone is free again"); }
        }

        [Test]
        public void ThePlayersThrowsCountForTheOneOnTheRight()
        {
            var rig = Village(out var s); var b = s.Courts()[0]; int mine = -1, theirs = -1, ended = 0; s.Ended += (m, o) => { mine = m; theirs = o; ended++; }; s.Watched = true; s.Reduced = true; Assert.IsTrue(s.Start(true, b), s.Why); s.Play(true); Assert.IsTrue(s.Both); Assert.IsTrue(s.Mine); double t = 0; void For(double secs) { for (double n = 0; n < secs; n += .05, t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } } void Until(Func<bool> so) { for (int n = 0; n < 1200 && !so(); n++) For(.05); Assert.IsTrue(so(), s.Show + " " + s.ShowT); }
            for (int k = 0; k < Ringmatch.EACH; k++)
            {
                Until(() => s.Aims); Assert.AreEqual(Ringmatch.EACH - k, s.Match.Left(1) + 1); For(4); Assert.IsTrue(s.Aims, "it waits for the player"); var p = Ringyard.POSTS[k % 3]; s.Aim(p[0], p[1]); Assert.AreEqual(p[0], s.Aimx, 1e-9); var end = s.Path(Quoit.FLIES); Assert.AreEqual(p[0], end[0], 1e-6); Assert.AreEqual(Ringyard.TOP, end[1], 1e-6); Assert.AreEqual(p[1], end[2], 1e-6); For(.6); s.Fire(); Assert.IsFalse(s.Aims); int had = s.Match.Score[1]; Until(() => s.Show == "after"); Assert.AreEqual(had + Ringyard.COUNTS[k % 3], s.Match.Score[1]); Assert.AreEqual(Ringyard.COUNTS[k % 3], s.Lately);
            }
            Until(() => s.Show == "over"); Assert.AreEqual(1, ended); Assert.AreEqual(8, mine); Assert.AreEqual(s.Match.Score[0], theirs); StringAssert.StartsWith("Вы 8 : ", s.Score()); For(2); s.Play(); Until(() => s.Aims); Assert.AreEqual(0, s.Match.Score[1]); Assert.AreEqual(1, s.Match.Turn, "the player begins"); s.Aim(3, 3); Assert.Less(Math.Abs(s.Tox), .51); Assert.Less(s.Toz, .07);
            s.Watched = false; s.Quit(); int games = s.Games; for (int n = 0; n < 500 && s.On; n++) For(1); Assert.IsFalse(s.On, "afterwards they play on and go home"); Assert.Greater(games + 1, 1); Assert.AreEqual(1, ended, "a game without the player is not the player's");
        }

        [Test]
        public void RainSendsThemHome()
        {
            double wet = 0; var rig = Village(out var s); s.WetK = () => wet; Assert.IsTrue(s.Start(), s.Why); double t = 0; for (; t < 150 && s.Match.Thrown < 3; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } Assert.AreEqual(3, s.Match.Thrown); wet = 1; double from = t; for (; t < from + 120 && s.On; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } Assert.IsFalse(s.On, "all have gone: " + s.Show + " " + string.Join(" ", s.Actors.Select(a => a.K + a.St))); Assert.IsEmpty(s.Actors); StringAssert.Contains("дождь", s.Tells(0)); for (; t < from + 260; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); Assert.IsFalse(s.On); }
        }

        [Test]
        public void TwoPairsShareTheYards()
        {
            var rig = Village(out var s, 2); var other = new Ringlife(rig.land, rig.lands, rig.sites, rig.folk, null, 1) { Mate = s }; s.Mate = other; rig.Wire(other, 92); var at = s.Courts(); Assert.AreEqual(2, at.Count); Assert.IsTrue(s.Start(true, at[1])); Assert.IsTrue(other.Start()); Assert.AreSame(at[0], other.House); double t = 0; for (; t < 20; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); other.Update(.05, t); Assert.AreNotSame(s.House, other.House); } Assert.AreEqual(2, s.Parts.First(p => p.Mesh == "own_quoit_stump").N, "a stump in each yard");
            var one = Village(out var first); var second = new Ringlife(one.land, one.lands, one.sites, one.folk, null, 1) { Mate = first }; first.Mate = second; one.Wire(second, 93); Assert.IsFalse(second.Start(), "a single yard belongs to the first"); Assert.IsTrue(first.Start()); first.Update(.05, 0); Assert.AreEqual(5, first.Parts.First(p => p.Mesh == "own_quoit_0").N, "the rings lie ready");
        }
        // the player waits for somebody elsewhere and everybody is here: one who looks on goes there, from the gate, and not while the player looks at the yard
        [Test]
        public void WhoLooksOnIsCalledAway()
        {
            var rig = Village(out var s); s.Watched = true; Assert.IsTrue(s.Start(true)); int all = s.Actors.Count; Assert.Greater(all, 2); rig.folk.Yields = s.Yield; Assert.IsNull(s.Yield(), "the player is here"); s.Watched = false; var players = new[] { s.Thrower(0).F, s.Thrower(1).F };
            for (int k = all; k > 0; k--) { var f = s.Yield(); Assert.IsNotNull(f); Assert.AreEqual(k - 1, s.Actors.Count); Assert.IsFalse(s.Holds(f)); Assert.AreEqual(0, f.SitY); Assert.IsTrue(rig.folk.Walkable(rig.folk.CellOf(f)), "it stands on the ground"); if (k > 2) CollectionAssert.DoesNotContain(players, f, "first who only looks on"); f.Wait = 0; Assert.IsTrue(rig.folk.SceneFree(f)); }
            Assert.IsNull(s.Yield()); for (double t = 0; t < 1; t += .05) s.Update(.05, t); Assert.IsFalse(s.On);
        }
    }
}
