// Step U1228: the tea house. Its tables and stools are where the scene takes them to be, one gets to each of them without walking through another; a neighbour opens it, pours from the samovar, brings the
// cups on a tray, the guests drink and go, and in the rain it is shut.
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
    public class TealifeTests
    {
        static float[] Walls(string only)
        {
            using (var rd = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("TerraMir/village455").bytes)))
            {
                bool indexed = Encoding.ASCII.GetString(rd.ReadBytes(4)) == "V451"; int models = rd.ReadInt32(); for (int k = 0; k < models; k++)
                {
                    string key = Encoding.UTF8.GetString(rd.ReadBytes(rd.ReadInt32())); int n = rd.ReadInt32(), m = indexed ? rd.ReadInt32() : n; var v = new float[n * 3]; for (int j = 0; j < n; j++) for (int q = 0; q < 11; q++) { float f = rd.ReadSingle(); if (q < 3) v[j * 3 + q] = f; }
                    var all = new float[m * 3]; for (int j = 0; j < m; j++) { int t = indexed ? rd.ReadUInt16() : j; for (int q = 0; q < 3; q++) all[j * 3 + q] = v[t * 3 + q]; } if (key == only) return all;
                }
            }
            return null;
        }
        static double Far(double[] a, double u, double w) => TerraMath.JsHypot(a[0] - u, a[a.Length - 1] - w);

        [TestCase("bld_teahouse"), TestCase("bld_teahouse2")]
        public void TablesAndStoolsStandThere(string key)
        {
            var walls = Walls(key); Assert.NotNull(walls, key); double Under(double u, double w, double from) { double d = SwallowNest.Ray(walls, u, from, w, 0, -1, 0, from + .1); return from - d; }
            foreach (var t in Teahouse.TABLE) Assert.AreEqual(Teahouse.TOP, Under(t[0] + .06, t[1] + .04, .42), .006, key + ": a table"); foreach (var s in Teahouse.SEAT) Assert.AreEqual(Teahouse.DECK + Teahouse.STOOL, Under(s[0] + .01, s[1], .28), .024, key + ": a stool");
            Assert.AreEqual(Teahouse.URNAT[1], Under(Teahouse.URNAT[0], Teahouse.URNAT[2], .42), .006, key + ": the counter"); Assert.AreEqual(Teahouse.TRAYAT[1], Under(Teahouse.TRAYAT[0], Teahouse.TRAYAT[2], .42) + .0055, .006, key + ": the tray on it"); foreach (var p in new[] { (.013, .607), (.613, .603), (-.460, .650), (.713, .011), (-.110, .680), (.670, .560) }) Assert.AreEqual(Teahouse.DECK, Under(p.Item1, p.Item2, .28), .012, key + ": the boards at " + p);
        }

        // everything they walk along: over the boards, past tables, stools and posts
        static IEnumerable<(string, double[][])> Ways()
        {
            for (int g = 0; g < Teahouse.GATES.Length; g++) { yield return ("in " + g, Teahouse.Inward(g)); for (int k = 0; k < Teahouse.SEATS; k++) yield return ("seat " + k + " by " + g, Teahouse.Way(k, g)); }
            for (int t = 0; t < Teahouse.TABLES; t++) yield return ("table " + t, new[] { Teahouse.COUNTER }.Concat(Teahouse.Round(t)).ToArray());
        }
        [Test]
        public void NobodyWalksThroughAnything()
        {
            double[][] posts = { new[] { -.660, .315 }, new[] { .087, .383 } }; foreach (var (name, way) in Ways()) for (int k = 1; k < way.Length; k++) for (double t = 0; t <= 1; t += .05)
            {
                double u = way[k - 1][0] + (way[k][0] - way[k - 1][0]) * t, w = way[k - 1][1] + (way[k][1] - way[k - 1][1]) * t; string at = $"{name} at {u:F2},{w:F2}"; foreach (var q in Teahouse.TABLE) Assert.Greater(Far(q, u, w), Teahouse.TOPR + .03, at + ": a table"); foreach (var q in posts) Assert.Greater(Far(q, u, w), .10, at + ": a post"); Assert.IsFalse(u < .20 && u > -.68 && w < .30, at + ": the kiosk");
                for (int s = 0; s < Teahouse.SEATS; s++) Assert.Greater(Far(Teahouse.SEAT[s], u, w), .085, at + ": stool " + s); Assert.That(Teahouse.Lift(u, w), Is.InRange(0, Teahouse.DECK)); if (k > 1) foreach (var (du, dw) in new[] { (.03, 0.0), (-.03, 0), (0, .02), (0, -.03) }) Assert.AreEqual(Teahouse.DECK, Teahouse.Lift(u + du, w + dw), 1e-9, at + ": both feet on the boards");
            }
            for (int k = 0; k < Teahouse.SEATS; k++) { var way = Teahouse.Way(k, 0); Assert.Less(Far(Teahouse.SEAT[k], way[way.Length - 1][0], way[way.Length - 1][1]), .20, "one step to the stool " + k); var p = Teahouse.Place(k); Assert.Less(TerraMath.JsHypot(p[0] - Teahouse.TABLE[Teahouse.TableOf(k)][0], p[2] - Teahouse.TABLE[Teahouse.TableOf(k)][1]) + .039, Teahouse.TOPR + .012, "the saucer lies on the table " + k); }
        }

        static SceneRig Village(out Tealife s, Action<SceneRig> before = null)
        {
            var rig = new SceneRig(); rig.sites.List.Add(new Building { T = Teahouse.KIND, I = 18, J = 13, Done = true, Prog = 1, Lvl = 1 }); rig.sites.IndexBuildings(); before?.Invoke(rig); s = new Tealife(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 78); return rig;
        }
        [TestCase(false), TestCase(true)]
        public void TeaIsServed(bool ledge)
        {
            // ledge: the ground before the steps is lower, so they come over the edge at the side
            var rig = Village(out var s, r => { if (ledge) for (int i = 14; i < 24; i++) r.land.Heights[r.land.Idx(i, 15)]++; }); Assert.IsTrue(s.Start(), s.Why); double t = 0, reach = 0, mouth = 9, high = 0; int most = 0, sips = 0; var keeper = new List<string>(); var drank = new HashSet<Folk.Person>(); string far = ""; var says = new HashSet<string>();
            for (int k = 0; k < 12000 && s.On; k++, t += .05)
            {
                rig.folk.Update(.05, t); s.Update(.05, t); if (!s.On) break; if (s.Keeper != null && (keeper.Count == 0 || keeper[keeper.Count - 1] != s.Keeper.St)) keeper.Add(s.Keeper.St); most = Math.Max(most, s.Actors.Count(a => a.Seat >= 0)); Assert.AreEqual(s.Actors.Count(a => a.Seat >= 0), s.Actors.Where(a => a.Seat >= 0).Select(a => a.Seat).Distinct().Count(), "a stool each");
                foreach (var a in s.Actors)
                {
                    says.Add(s.Says(a.F)); Assert.IsNotEmpty(s.Says(a.F)); if (a.St == "way") continue; s.Grasp(a.F, out var r, out var l); foreach (var (g, side) in new[] { (r, -1), (l, 1) }) if (g is Grips.At at) { double d = Math.Sqrt(Math.Pow(at.X - side * Grips.ARM_X, 2) + Math.Pow(at.Y - Grips.ARM_Y, 2) + at.Z * at.Z); if (d > reach) { reach = d; far = $"{(a.Keeps ? "keeper" : "guest")} {a.St} {a.T:F2} sip {a.Sip:F2} side {side} {at.X:F3},{at.Y:F3},{at.Z:F3}"; } }
                    if (a.St != "tea") continue; drank.Add(a.F); high = Math.Max(high, a.F.SitY); if (a.Sip > 1.3 && a.Sip < 1.8) { sips++; var cup = s.Parts.First(p => p.Mesh == "own_th_cup"); Folk.Drawn(a.F, out double x, out double y, out double z); double mx = x + Math.Sin(a.F.Rot) * Handwork.MOUTH_Z, mz = z + Math.Cos(a.F.Rot) * Handwork.MOUTH_Z; double near = 9; for (int c = 0; c < cup.N; c++) near = Math.Min(near, TerraMath.JsHypot(cup.M[c][12] - mx, cup.M[c][14] - mz)); mouth = Math.Min(mouth, near); Assert.Less(near, .05, "the cup is at the mouth"); }
                }
                foreach (var c in s.Cups) Assert.That(c.St, Is.InRange(0, 4));
            }
            Console.WriteLine($"ledge {ledge}: {t:F0} s, {s.Served} cups for {drank.Count}, at most {most} at once, {sips} at the mouth ({mouth:F3}), reach {reach:F3} ({far}), seat {high:F3}, {string.Join(" ", keeper.Take(12))} | {string.Join(" | ", says)}");
            CollectionAssert.AreEqual(new[] { "way", "in", "tidy", "brew", "bring", "serve", "back", "tidy" }, keeper.Take(8)); Assert.AreEqual("out", keeper[keeper.Count - 1]); Assert.IsFalse(s.On, "it is shut in the end"); Assert.Greater(s.Served, 1); Assert.Greater(most, 1); Assert.Greater(sips, 5); Assert.Less(reach, Grips.STRETCH, "no longer than an arm: " + far); Assert.That(high, Is.InRange(.15, .32), "on a stool on the boards");
            Assert.IsEmpty(s.Actors); foreach (var f in rig.folk.People) { Assert.AreEqual(0, f.SitY, 1e-9); Assert.IsFalse(s.Holds(f)); } foreach (var p in s.Parts) Assert.AreEqual(0, p.N, p.Mesh); Assert.AreEqual(1, rig.says, "and it is told once");
        }

        [Test]
        public void InTheRainItIsShut()
        {
            var rig = Village(out var s); double wet = 0; s.WetK = () => wet; Assert.IsTrue(s.Start(), s.Why); double t = 0; for (; t < 200 && !s.Actors.Exists(a => a.St == "tea"); t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } Assert.IsTrue(s.Actors.Exists(a => a.St == "tea")); wet = 1; double from = t; for (; t < from + 60 && s.On; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); }
            Assert.IsFalse(s.On, "all have gone after " + (t - from) + " s"); Assert.IsEmpty(s.Actors); StringAssert.Contains("дождь", s.Told(-1)); for (; t < from + 200; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); Assert.IsFalse(s.On); } wet = 0; for (; t < from + 260 && !s.On; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } Assert.IsTrue(s.On, "and it opens again: " + s.Why);
        }

        [Test]
        public void WhileOneLooksItStaysOpen()
        {
            var rig = Village(out var s); s.Watched = true; Assert.IsTrue(s.Start(), s.Why); double t = 0; var lines = new HashSet<string>(); for (; t < 600; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); Assert.IsTrue(s.On, "at " + t); for (int k = -1; k <= Teahouse.TABLES; k++) { string line = s.Told(k); Assert.IsNotEmpty(line); Assert.Less(line.Length, 90, line); lines.Add(line); } }
            Assert.Greater(s.Served, 6); Console.WriteLine(string.Join("\n", lines.Take(24))); s.Watched = false; for (; t < 1000 && s.On; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } Assert.IsFalse(s.On);
        }

        [Test]
        public void WithoutTheHouseNobodyStays()
        {
            var rig = Village(out var s); Assert.IsTrue(s.Start(), s.Why); double t = 0; for (; t < 200 && !s.Actors.Exists(a => a.St == "tea"); t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } rig.sites.List.Remove(s.House); s.Update(.05, t); Assert.IsFalse(s.On); foreach (var f in rig.folk.People) Assert.AreEqual(0, f.SitY, 1e-9); Assert.IsFalse(s.Start()); Assert.AreEqual("no tea house", s.Why);
        }

        [Test]
        public void TheThingsAreWholeAndShine()
        {
            foreach (string name in new[] { "own_th_tray", "own_th_saucer", "own_th_cup", "own_th_roll" }) { var m = new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>()); Assert.IsTrue(Herds.Shape(name, m.Pos, m.Nor, m.Col, m.Tri), name); Assert.Greater(m.Tri.Count, 150, name); Assert.Less(m.Tri.Count / 3, 1500, name); }
            // the lamps on the tables and on the cord: glass of the colour that shines in the evening
            List<double> pos = new List<double>(), nor = new List<double>(), col = new List<double>(); var tri = new List<int>(); var walls = Walls("bld_teahouse"); var paint = new float[walls.Length]; Cottages.Make("bld_teahouse", walls, Paint("bld_teahouse"), new List<int>(), pos, nor, col, tri); var glass = new List<double[]>(); for (int k = 0; k < pos.Count; k += 3) if (Teahouse.Lit(col[k], col[k + 1], col[k + 2])) glass.Add(new[] { pos[k], pos[k + 1], pos[k + 2] });
            foreach (var t in Teahouse.TABLE) Assert.IsTrue(glass.Exists(g => g[1] > Teahouse.TOP && g[1] < .40 && TerraMath.JsHypot(g[0] - t[0], g[2] - t[1]) < .10), "a lamp on each table"); Assert.Greater(glass.Count(g => g[1] > .55), 90, "the cord of lamps");
        }
        static float[] Paint(string only)
        {
            using (var rd = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("TerraMir/village455").bytes)))
            {
                bool indexed = Encoding.ASCII.GetString(rd.ReadBytes(4)) == "V451"; int models = rd.ReadInt32(); for (int k = 0; k < models; k++)
                {
                    string key = Encoding.UTF8.GetString(rd.ReadBytes(rd.ReadInt32())); int n = rd.ReadInt32(), m = indexed ? rd.ReadInt32() : n; var v = new float[n * 3]; for (int j = 0; j < n; j++) for (int q = 0; q < 11; q++) { float f = rd.ReadSingle(); if (q >= 8) v[j * 3 + q - 8] = f; }
                    var all = new float[m * 3]; for (int j = 0; j < m; j++) { int t = indexed ? rd.ReadUInt16() : j; for (int q = 0; q < 3; q++) all[j * 3 + q] = v[t * 3 + q]; } if (key == only) return all;
                }
            }
            return null;
        }
    }
}
