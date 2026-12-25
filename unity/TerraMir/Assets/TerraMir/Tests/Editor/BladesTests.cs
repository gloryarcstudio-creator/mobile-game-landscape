using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // step U734: tails and fins instead of flat boards
    public sealed class BladesTests
    {
        readonly List<int> rest = new List<int>(), tri = new List<int>(); readonly List<double> pos = new List<double>(), nor = new List<double>(), col = new List<double>();
        static List<BuildingMesh> all; static IEnumerable<BuildingMesh> All => all ??= BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).Where(b => Blades.Is(b.Type)).ToList();
        static float[] Points(BuildingMesh b) { var p = new float[b.N * 3]; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); p[k * 3] = (float)x; p[k * 3 + 1] = (float)y; p[k * 3 + 2] = (float)z; } return p; }
        bool Shape(string type, float[] p, float[] c) { rest.Clear(); tri.Clear(); pos.Clear(); nor.Clear(); col.Clear(); return Blades.Shape(type, p, c, rest, pos, nor, col, tri); }
        static BuildingMesh One(string type) => All.First(b => b.Type == type);

        [Test]
        public void EveryBladeStaysWhereItsBoardWas()
        {
            int shaped = 0; foreach (var b in All)
            {
                var p = Points(b); if (!Shape(b.Type, p, b.Col)) continue; shaped++; Assert.AreEqual(pos.Count, nor.Count, b.Type); Assert.AreEqual(pos.Count, col.Count, b.Type); Assert.AreEqual(0, rest.Count % 3, b.Type); Assert.Less(rest.Count, b.N, b.Type);
                double lo(int x) => Enumerable.Range(0, b.N).Min(k => p[k * 3 + x]); double hi(int x) => Enumerable.Range(0, b.N).Max(k => p[k * 3 + x]); double size = Math.Max(hi(0) - lo(0), hi(2) - lo(2));
                for (int x = 0; x < 3; x++) { double l = lo(x), h = hi(x); for (int k = x; k < pos.Count; k += 3) { Assert.IsFalse(double.IsNaN(pos[k]) || double.IsNaN(nor[k]), b.Type); Assert.Greater(pos[k], l - size * .12, b.Type); Assert.Less(pos[k], h + size * .12, b.Type); } }
            }
            Assert.Greater(shaped, 70);
        }

        [Test]
        public void EveryTriangleLooksOutwards()
        {
            foreach (var b in All) if (Shape(b.Type, Points(b), b.Col)) for (int t = 0; t < tri.Count; t += 3)
            {
                int i = tri[t] * 3, j = tri[t + 1] * 3, q = tri[t + 2] * 3; var u = new double[3]; var v = new double[3]; for (int x = 0; x < 3; x++) { u[x] = pos[j + x] - pos[i + x]; v[x] = pos[q + x] - pos[i + x]; }
                var f = new[] { u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0] }; double size = Math.Sqrt(f.Sum(x => x * x)), dot = 0; if (size < 1e-9) continue; for (int x = 0; x < 3; x++) dot += f[x] / size * (nor[i + x] + nor[j + x] + nor[q + x]) / 3; Assert.Greater(dot, 0, b.Type + " " + t);
            }
        }

        [Test]
        public void FlukesHaveTwoLobesDrawnBack()
        {
            var b = One("dolphin"); Assert.IsTrue(Shape("dolphin", Points(b), b.Col)); var end = Enumerable.Range(0, pos.Count / 3).Where(k => pos[k * 3 + 2] < -.24).ToList(); Assert.AreEqual(.1, end.Max(k => pos[k * 3]), .002); Assert.AreEqual(-.1, end.Min(k => pos[k * 3]), .002);
            double tip = end.Where(k => Math.Abs(pos[k * 3]) > .09).Average(k => pos[k * 3 + 2]), front = end.Where(k => Math.Abs(pos[k * 3]) < .01).Max(k => pos[k * 3 + 2]); Assert.Less(tip, front - .03);
        }

        [Test]
        public void ATailOfSeveralBoardsKeepsItsColours()
        {
            var b = One("cuckoo"); Assert.IsTrue(Shape("cuckoo", Points(b), b.Col)); double back = Enumerable.Range(0, pos.Count / 3).Min(k => pos[k * 3 + 2]); double Light(double from, double to) => Enumerable.Range(0, pos.Count / 3).Where(k => pos[k * 3 + 2] >= back + from && pos[k * 3 + 2] < back + to).Average(k => col[k * 3]);
            Assert.Greater(Light(0, .008), Light(.06, .1) + .2);                  // its white end
        }

        [Test]
        public void WhatIsNoTailStaysAsItIs()
        {
            foreach (var type in new[] { "cow", "bee", "monarch", "rgt_boat", "kkn_gape", "rs_gs_goose", "gull_wings", "boar_pig" }) Assert.IsFalse(Blades.Is(type), type);
            var b = One("gsl_seal"); Assert.IsTrue(Shape("gsl_seal", Points(b), b.Col)); Assert.AreEqual(b.N - 4 * Rounding.CORNERS, rest.Count);       // four flippers; eyes, nose and spots are left
        }
    }
}
