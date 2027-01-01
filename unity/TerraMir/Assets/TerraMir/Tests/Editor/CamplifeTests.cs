// Step U1229: the explorers' camp. The map on the travellers' board is as large as the world, its threads do not cross, what was brought home fits into its hole; one gets from place to place without walking through
// the tent, the table or the telescope; residents gather there, tell of the lands, take a find down and put it back; the player can ask for a story; in the rain all go home.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class CamplifeTests
    {
        static Sculpt Model(string name) { var m = new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>()); Assert.IsTrue(Herds.Shape(name, m.Pos, m.Nor, m.Col, m.Tri), name); return m; }
        static double[] Span(Sculpt m) { var b = new[] { 9.0, 9, 9, -9, -9, -9 }; for (int k = 0; k < m.Pos.Count; k++) { b[k % 3] = Math.Min(b[k % 3], m.Pos[k]); b[k % 3 + 3] = Math.Max(b[k % 3 + 3], m.Pos[k]); } return b; }
        // everything that stands in the camp, as points not further apart than a finger is wide
        static List<double[]> camp; static List<double[]> Stands()
        {
            if (camp != null) return camp; var m = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(q => q.name == "bld_explorer"); var rest = new List<int>(); var pos = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Fittings.Strip(m.name, m.pos, m.col, rest, pos, new List<double>(), new List<double>(), tri)); var all = new List<double[]>();
            double[] Old(int k) => new double[] { m.pos[k * 3], m.pos[k * 3 + 1], m.pos[k * 3 + 2] }; double[] New(int k) => new[] { pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2] }; void Face(double[] a, double[] b, double[] c)
            {
                double D(double[] p, double[] q) => Math.Sqrt((p[0] - q[0]) * (p[0] - q[0]) + (p[1] - q[1]) * (p[1] - q[1]) + (p[2] - q[2]) * (p[2] - q[2])); int n = 1 + (int)(Math.Max(D(a, b), Math.Max(D(b, c), D(c, a))) / .03); for (int i = 0; i <= n; i++) for (int j = 0; j + i <= n; j++) { double u = i / (double)n, v = j / (double)n, w = 1 - u - v; all.Add(new[] { a[0] * w + b[0] * u + c[0] * v, a[1] * w + b[1] * u + c[1] * v, a[2] * w + b[2] * u + c[2] * v }); }
            }
            for (int k = 0; k + 2 < rest.Count; k += 3) Face(Old(rest[k]), Old(rest[k + 1]), Old(rest[k + 2])); for (int k = 0; k + 2 < tri.Count; k += 3) Face(New(tri[k]), New(tri[k + 1]), New(tri[k + 2])); return camp = all;
        }

        [Test]
        public void TheMapIsTheWorld()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); Assert.AreEqual(w.w, Wayboard.ACROSS); Assert.AreEqual(w.h, Wayboard.DOWN); Assert.AreEqual(Voyage.LANDS.Length - 1, Wayboard.LANDS); Assert.AreEqual((Wayboard.HIGH - Wayboard.LOW) / Wayboard.DOWN, 2 * Wayboard.HALF / Wayboard.ACROSS, 2e-5, "it is not drawn out of shape");
            var ends = new List<(double[] A, double[] B, bool West)>(); for (int k = 0; k <= Wayboard.LANDS; k++)
            {
                Wayboard.Pin(k, out double s, out double y); Assert.Less(Math.Abs(s), Wayboard.HALF - .004, "on the map: " + k); Assert.That(y, Is.InRange(Wayboard.LOW + .004, Wayboard.HIGH - .004)); if (k == 0) continue; var h = Wayboard.Hole(k); ends.Add((new[] { s, y }, new[] { h[0] - Wayboard.U, h[1] + .066 }, Wayboard.West(k))); Assert.AreEqual(Wayboard.West(k), h[0] < Wayboard.U);
                Assert.IsNotEmpty(Wayboard.FINDS[k]); Assert.That(Wayboard.TELLS[k].Length, Is.InRange(30, 92), Wayboard.TELLS[k]); StringAssert.EndsWith(".", Wayboard.TELLS[k]);
            }
            Assert.AreEqual(4, ends.Count(e => e.West)); double Side(double[] p, double[] a, double[] b) => (b[0] - a[0]) * (p[1] - a[1]) - (b[1] - a[1]) * (p[0] - a[0]);
            for (int i = 0; i < ends.Count; i++) for (int j = i + 1; j < ends.Count; j++) { var (a, b, _) = ends[i]; var (c, d, _) = ends[j]; Assert.IsFalse(Side(a, c, d) * Side(b, c, d) < 0 && Side(c, a, b) * Side(d, a, b) < 0, $"the threads of {i + 1} and {j + 1} cross"); if (ends[i].West == ends[j].West) Assert.Greater(Math.Abs(b[1] - d[1]), .1, "a hole each"); }
        }

        [Test]
        public void WhatWasBroughtFitsIntoItsHole()
        {
            for (int k = 1; k <= Wayboard.LANDS; k++)
            {
                var m = Model("own_ex_find" + k); var b = Span(m); Assert.Less(Math.Max(-b[0], b[3]), .049, Wayboard.FINDS[k]); Assert.That(b[1], Is.InRange(-.0075, .004), Wayboard.FINDS[k] + " stands"); Assert.That(b[4], Is.InRange(.035, Wayboard.CELL - .012), Wayboard.FINDS[k]); Assert.Less(b[5] - b[2], .085, Wayboard.FINDS[k]); Console.WriteLine($"{Wayboard.FINDS[k]}: {m.Tri.Count / 3}"); Assert.Less(m.Tri.Count / 3, 5000, Wayboard.FINDS[k]); Assert.Greater(Model("own_ex_pin" + k).Tri.Count, 60);
            }
            var rod = Span(Model("own_ex_rod")); Assert.AreEqual(.200, rod[5], .012, "the pointer is as long as Camplife takes it to be"); foreach (string name in new[] { "own_ex_diary", "own_ex_pencil", "own_ex_ship", "own_ex_dot" }) Model(name);
        }

        // nothing stands in the way between knee and head, wherever they walk
        [Test]
        public void NobodyWalksThroughAnything()
        {
            var all = Stands().Where(p => p[1] > .10 && p[1] < .46).ToList(); var ways = new List<(string, double[], double[])>(); for (int a = 0; a < Wayboard.POINT.Length; a++) for (int b = 0; b < Wayboard.POSTS; b++) { int at = a; foreach (int k in Wayboard.Path(a, b)) { ways.Add(($"{at} to {k}", Wayboard.POINT[at], Wayboard.POINT[k])); at = k; } Assert.AreEqual(b, at, "one gets there"); }
            for (int g = 0; g < Wayboard.GATE.Length; g++) ways.Add(("gate " + g, Wayboard.GATE[g], Wayboard.POINT[Wayboard.FIRST[g]])); double least = 9; string where = "";
            foreach (var (name, a, b) in ways.GroupBy(q => q.Item1).Select(q => q.First())) for (double t = 0; t <= 1; t += .1) { double u = a[0] + (b[0] - a[0]) * t, w = a[1] + (b[1] - a[1]) * t; foreach (var p in all) { double d = TerraMath.JsHypot(p[0] - u, p[2] - w); if (d < least) { least = d; where = $"{name} at {u:F2},{w:F2}: {p[0]:F2},{p[1]:F2},{p[2]:F2}"; } } }
            Console.WriteLine($"nearest {least:F3}: {where}"); Assert.Greater(least, .055, where);
            // the box behind the telescope and the log are where the scene takes them to be; one looks into the telescope from there
            double Top(double u, double w) => Stands().Where(p => Math.Abs(p[0] - u) < .035 && Math.Abs(p[2] - w) < .035 && p[1] < .3).Max(p => p[1]); Assert.AreEqual(Wayboard.STEP, Top(Wayboard.BOXU, Wayboard.BOXW), .006); Assert.AreEqual(Wayboard.SEAT, Top(Wayboard.SITS[0], Wayboard.SITS[1]), .008); Assert.AreEqual(Wayboard.STEP, Wayboard.Lift(Wayboard.POINT[2][0], Wayboard.POINT[2][1])); foreach (int k in new[] { 0, 1, 3 }) Assert.AreEqual(0, Wayboard.Lift(Wayboard.POINT[k][0], Wayboard.POINT[k][1]));
        }

        static SceneRig Village(out Camplife s, params int[] found)
        {
            var rig = new SceneRig(); rig.sites.List.Add(new Building { T = Wayboard.KIND, I = 18, J = 13, Done = true, Prog = 1, Lvl = 1 }); rig.sites.IndexBuildings(); s = new Camplife(rig.land, rig.lands, rig.sites, rig.folk) { Mapped = true, Found = k => found.Contains(k) }; rig.Wire(s, 78); return rig;
        }
        static void Run(SceneRig rig, Camplife s, ref double t, double seconds, Action each = null, Func<bool> until = null) { for (double end = t + seconds; t < end && (until == null || !until()); t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); each?.Invoke(); } }

        [Test]
        public void TheyTellOfTheLands()
        {
            var rig = Village(out var s, 1, 2, 3); var free = rig.folk.People.ToList(); double t = 0, reach = 0, tip = 9, away = 0; string far = ""; int most = 0; var told = new List<int>(); var says = new HashSet<string>(); var states = new HashSet<string>(); var posts = new Dictionary<Folk.Person, HashSet<int>>();
            s.Update(.05, 0); Assert.AreEqual(3, s.Parts.Count(p => p.Mesh.StartsWith("own_ex_find") && p.N == 1), "what was brought stands there before anybody comes"); Assert.IsTrue(s.Start(), s.Why);
            Run(rig, s, ref t, 900, () =>
            {
                most = Math.Max(most, s.Actors.Count(a => a.St is "at" or "write")); if (s.Teller != null && s.Told == 0) told.Add(s.Land); var here = s.Actors.Where(a => a.St is "at" or "write").Select(a => a.Post).ToList(); Assert.AreEqual(here.Count, here.Distinct().Count(), "a place each"); for (int k = -1; k < 3; k++) { Assert.IsNotEmpty(s.Says(k)); Assert.Less(s.Says(k).Length, 70, s.Says(k)); }
                if (s.On) for (int k = 1; k <= Wayboard.LANDS; k++) Assert.AreEqual(k <= 3 ? 1 : 0, s.Parts.First(p => p.Mesh == "own_ex_find" + k).N, "find " + k);
                foreach (var a in s.Actors)
                {
                    says.Add(s.Says(a.F)); states.Add(a.St); if (a.St == "way") continue; if (a.St is "at" or "write") { if (!posts.TryGetValue(a.F, out var set)) posts[a.F] = set = new HashSet<int>(); set.Add(a.Post); } s.Grasp(a.F, out var r, out var l);
                    foreach (var (g, side) in new[] { (r, -1), (l, 1) }) if (g is Grips.At at) { double d = Math.Sqrt(Math.Pow(at.X - side * Grips.ARM_X, 2) + Math.Pow(at.Y - Grips.ARM_Y, 2) + at.Z * at.Z); if (d > reach) { reach = d; far = $"{a.St} {a.Post} told {s.Told:F1} side {side} {at.X:F3},{at.Y:F3},{at.Z:F3}"; } }
                }
                // the tip of the pointer is at the pin
                if (s.Teller != null && s.Told > Camplife.POINT + .2 && s.Told < Camplife.HANG) { var rod = s.Parts.First(p => p.Mesh == "own_ex_rod").M[s.Teller.Post == Wayboard.LEFT ? 0 : 1]; Wayboard.Pin(s.Land, out double u, out double y); var hall = Evening.Origin(rig.land, 18, 13); double x = rod[12] + rod[8] * .2 - hall[0] - Wayboard.U - u, h = rod[13] + rod[9] * .2 - hall[1] - y; Assert.Less(TerraMath.JsHypot(x, h), .012, "at the pin of land " + s.Land); tip = Math.Min(tip, TerraMath.JsHypot(x, h)); }
                if (s.Shown > .99) { var m = s.Parts.First(p => p.Mesh == "own_ex_find" + s.Land).M[0]; var o = Evening.Origin(rig.land, 18, 13); var hole = Wayboard.Hole(s.Land); away = Math.Max(away, TerraMath.JsHypot(m[12] - o[0] - hole[0], m[14] - o[2] - hole[2])); }
            }, () => !s.On);
            Console.WriteLine($"{t:F0} s, at most {most}, told of {string.Join(",", told)}; tip {tip:F3}, shown {away:F2} from the hole, reach {reach:F3} ({far}); {string.Join(" ", states)} | {string.Join(" | ", says)}");
            Assert.IsFalse(s.On, "they go home"); Assert.GreaterOrEqual(most, 2); Assert.GreaterOrEqual(told.Count, 4); Assert.Greater(told.Count(k => k <= 3) * 2, told.Count, "more of what has been found than of what is behind the clouds"); for (int k = 1; k < told.Count; k++) Assert.AreNotEqual(told[k - 1], told[k], "not the same one twice"); Assert.Greater(away, .1); Assert.Less(reach, Grips.STRETCH, far); Assert.IsTrue(posts.Values.Any(q => q.Count > 1), "they change places");
            foreach (string st in new[] { "way", "go", "at", "out" }) CollectionAssert.Contains(states, st); Assert.IsEmpty(s.Actors); foreach (var f in rig.folk.People) { Assert.AreEqual(0, f.SitY, 1e-9); Assert.IsFalse(s.Holds(f)); Assert.IsNull(s.Says(f)); } Assert.AreEqual(1, rig.says, "it is told once");
            foreach (int k in new[] { 1, 2, 3 }) { var o = Evening.Origin(rig.land, 18, 13); s.Update(.05, t); var m = s.Parts.First(p => p.Mesh == "own_ex_find" + k).M[0]; var hole = Wayboard.Hole(k); Assert.AreEqual(o[0] + hole[0], m[12], 1e-6, "back in its hole"); Assert.AreEqual(o[1] + hole[1], m[13], 1e-6); }
        }

        [Test]
        public void TheOneWhoIsAskedTells()
        {
            var rig = Village(out var s, 1, 2, 3, 4, 5, 6, 7, 8); double t = 0; s.Watched = true; Assert.IsTrue(s.Start(), s.Why); Run(rig, s, ref t, 120, null, () => s.Actors.Exists(a => a.St == "at" && a.Post < 2)); foreach (int k in new[] { 5, 2, 8, 1 }) { s.Wish = k; double from = t; Run(rig, s, ref t, 60, null, () => s.Teller != null && s.Land == k); Assert.AreEqual(k, s.Land); Assert.AreEqual(Wayboard.West(k) ? Wayboard.LEFT : Wayboard.RIGHT, s.Teller.Post); Assert.AreEqual(0, s.Wish); Console.WriteLine($"land {k}: {t - from:F1} s"); }
            Run(rig, s, ref t, 500, () => Assert.IsTrue(s.On, "while one looks they stay")); s.Watched = false; Run(rig, s, ref t, 400, null, () => !s.On); Assert.IsFalse(s.On);
        }

        // step U1246: where no cell before the camp can be walked on nobody would come: the game offers another place
        [Test]
        public void AWalledInPlaceIsNotReached()
        {
            var rig = Village(out var s, 1); Assert.IsTrue(s.Reached(18, 13)); for (int dj = -3; dj < 5; dj++) for (int di = -3; di < 5; di++) { int c = rig.land.Idx(18 + di, 13 + dj); if (rig.land.Bld[c] == 0) rig.land.Obj[c] = 2; } Assert.IsFalse(s.Reached(18, 13)); Assert.IsFalse(s.Start()); Assert.AreEqual("no way", s.Why);
        }

        [Test]
        public void AShipGoesOverTheMap()
        {
            var rig = Village(out var s, 1); double part = 0; s.Trip = () => (4, part); s.Update(.05, 0); var o = Evening.Origin(rig.land, 18, 13); Wayboard.Pin(4, out double u, out double y); double Off() { var m = s.Parts.First(p => p.Mesh == "own_ex_ship").M[0]; return TerraMath.JsHypot(m[12] - o[0] - Wayboard.U - u, m[13] - o[1] - y); } double home = Off(); part = .5; s.Update(.05, .05); double there = Off(); part = 1; s.Update(.05, .1); Assert.Less(there, .03, "half-way through the time it is there"); Assert.Greater(home, there + .04); Assert.AreEqual(home, Off(), .004, "and back at the end"); Assert.AreEqual(9, s.Parts.First(p => p.Mesh == "own_ex_dot").N);
            s.Trip = () => (1, .5); s.Update(.05, .15); Assert.AreEqual(0, s.Parts.First(p => p.Mesh == "own_ex_ship").N, "found: no expedition"); s.Trip = null; s.Update(.05, .2); Assert.AreEqual(0, s.Parts.First(p => p.Mesh == "own_ex_dot").N);
        }

        [Test]
        public void InTheRainTheyGoHome()
        {
            var rig = Village(out var s, 1); double wet = 0, t = 0; s.WetK = () => wet; Assert.IsTrue(s.Start(), s.Why); Run(rig, s, ref t, 200, null, () => s.Actors.Exists(a => a.St == "at")); Assert.IsTrue(s.Actors.Exists(a => a.St == "at")); wet = 1; double from = t; Run(rig, s, ref t, 60, null, () => !s.On); Assert.IsFalse(s.On, "after " + (t - from) + " s"); Assert.IsEmpty(s.Actors); StringAssert.Contains("дождь", s.Says(-1)); Run(rig, s, ref t, 150, () => Assert.IsFalse(s.On)); wet = 0; Run(rig, s, ref t, 60, null, () => s.On); Assert.IsTrue(s.On, "and they come again: " + s.Why);
        }

        [Test]
        public void WithoutTheTentNobodyStays()
        {
            var rig = Village(out var s, 1); double t = 0; Assert.IsTrue(s.Start(), s.Why); Run(rig, s, ref t, 200, null, () => s.Actors.Exists(a => a.St == "at")); rig.sites.List.Remove(s.Camp); s.Update(.05, t); Assert.IsFalse(s.On); foreach (var p in s.Parts) Assert.AreEqual(0, p.N, p.Mesh); foreach (var f in rig.folk.People) Assert.AreEqual(0, f.SitY, 1e-9); Assert.IsFalse(s.Start()); Assert.AreEqual("no camp", s.Why);
        }
    }
}
