using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U775: the doors and windows of the plain buildings
    public class JoineryTests
    {
        static Dictionary<string, (float[] p, float[] c)> all;
        static Dictionary<string, (float[] p, float[] c)> All()
        {
            if (all != null) return all; all = new Dictionary<string, (float[], float[])>();
            foreach (var m in MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes) if (m.name.StartsWith("bld_") && m.col != null && m.col.Length == m.pos.Length) all[m.name] = (m.pos, m.col);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes)) all[b.Type] = (b.Pos, b.Col); return all;
        }

        [TestCase("bld_bakery", 1, 1, 0)]
        [TestCase("bld_carpenter", 1, 0, 3)]
        [TestCase("bld_weaver", 1, 0, 3)]
        [TestCase("bld_museum", 1, 2, 0)]
        [TestCase("bld_sawmill", 0, 0, 0)]
        [TestCase("bld_office", 0, 0, 0)]      // its door and windows are made of several parts already
        [TestCase("bld_school", 1, 0, 0)]      // its windows have their bars
        [TestCase("mill", 1, 1, 0)]
        [TestCase("garden", 1, 0, 4)]
        [TestCase("light", 1, 1, 0)]
        [TestCase("tower", 1, 0, 0)]
        public void TheDoorsAndWindowsAreFound(string type, int doors, int windows, int added)
        {
            var (p, c) = All()[type]; var r = Joinery.Find(p, c); Assert.AreEqual((doors, windows, added), (r.Count(q => q.Door), r.Count(q => !q.Door && !q.New), r.Count(q => q.New)), type);
        }

        [Test]
        public void WhatIsLaidOverABuildingStaysOnItsWallsAndLooksOut()
        {
            foreach (var (type, (p, c)) in All().Select(q => (q.Key, q.Value)))
            {
                var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); bool made = Joinery.Make(p, c, pos, nor, col, tri); Assert.AreEqual(made, tri.Count > 0, type); if (!made) continue;
                Assert.AreEqual(pos.Count, nor.Count); Assert.AreEqual(pos.Count, col.Count); Assert.Less(tri.Count / 3, 5200, type); foreach (double v in pos) Assert.IsFalse(double.IsNaN(v)); foreach (double v in col) Assert.IsTrue(v >= 0 && v <= 1);
                for (int i = 0; i < 3; i++) { double lo = Enumerable.Range(0, p.Length / 3).Min(k => p[k * 3 + i]), hi = Enumerable.Range(0, p.Length / 3).Max(k => p[k * 3 + i]); for (int k = 0; k < pos.Count / 3; k++) Assert.IsTrue(pos[k * 3 + i] > lo - .09 && pos[k * 3 + i] < hi + .09, type); }
                var all = Joinery.Find(p, c); for (int k = 0; k < pos.Count; k += 3) Assert.IsTrue(all.Any(s => Enumerable.Range(0, 3).All(i => pos[k + i] > s.Of.Lo[i] - .11 && pos[k + i] < s.Of.Hi[i] + .11)), type + ": something hangs in the air");
            }
        }

        // step U1145: doors, frames and sills have fibres, every corner one
        [TestCase("tower", 150)]
        [TestCase("bld_museum", 300)]
        [TestCase("bld_weaver", 300)]
        public void TheFramesAreOfWood(string type, int least)
        {
            var (p, c) = All()[type]; var pos = new List<double>(); var tri = new List<int>(); Planks.Listen(); Assert.IsTrue(Joinery.Make(p, c, pos, new List<double>(), new List<double>(), tri)); var coat = Planks.Grain(pos, 1); Assert.IsNotNull(coat, type);
            Assert.Greater(coat.At.Count, least); Assert.AreEqual(coat.At.Count, coat.At.Distinct().Count(), "one grain a corner"); Assert.IsTrue(coat.At.All(k => k >= 0 && k < pos.Count / 3)); Assert.IsFalse(coat.U.Concat(coat.V).Any(double.IsNaN));
        }

        [TestCase("bld_sawmill")]
        [TestCase("bld_sawmill2")]
        [TestCase("bld_tools")]
        public void AHutWithoutADoorGetsOneAndWindows(string type)
        {
            var (p, c) = All()[type]; var r = Joinery.Find(p, c, type); Assert.AreEqual(1, r.Count(q => q.Door)); Assert.Greater(r.Count(q => !q.Door), 0); Assert.IsTrue(r.All(q => q.New));
        }

        [Test]
        public void ALitPaneStandsBeforeItsGlassAndLooksOut()
        {
            foreach (string type in new[] { "garden", "bld_carpenter", "bld_museum" })
            {
                var (p, c) = All()[type]; foreach (var s in Joinery.Find(p, c).Where(q => !q.Door)) { var g = Joinery.Glow(s); double[] way = { Math.Sin(g[3]), 0, Math.Cos(g[3]) }; Assert.AreEqual(s.Out, way[s.Thin], 1e-9, type); double front = s.Out > 0 ? s.Of.Hi[s.Thin] : s.Of.Lo[s.Thin]; Assert.AreEqual(.0026, (g[s.Thin] - front) * s.Out, 1e-6); Assert.AreEqual(s.Of.Mid(1), g[1], 1e-9); }
            }
        }

        [Test]
        public void ANewWindowCoversNothing()
        {
            foreach (string type in new[] { "garden", "bld_carpenter", "bld_weaver" })
            {
                var (p, c) = All()[type]; var parts = Sculpt.Split(p, c); foreach (var s in Joinery.Find(p, c).Where(q => q.New)) { int a = s.Thin, b = 2 - a; double face = s.Out > 0 ? s.On.Hi[a] : s.On.Lo[a]; foreach (var o in parts.Where(q => q != s.On && q.Lo[0] > s.On.Lo[0] - .3)) Assert.IsFalse(o.Mid(b) > s.Of.Lo[b] && o.Mid(b) < s.Of.Hi[b] && o.Mid(1) > s.Of.Lo[1] && o.Mid(1) < s.Of.Hi[1] && Math.Abs(o.Mid(a) - face) < .1, type); }
            }
        }
    }
}
