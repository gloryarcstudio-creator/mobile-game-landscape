using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U786: the round walls of towers
    public class MasonryTests
    {
        [Serializable] public class M { public string name; public float[] pos, col; }
        [Serializable] public class S { public M[] meshes; }
        static Dictionary<string, (float[] p, float[] c)> all;
        static (float[] p, float[] c) Of(string type)
        {
            if (all == null) { all = new Dictionary<string, (float[], float[])>(); foreach (var m in JsonUtility.FromJson<S>(Resources.Load<TextAsset>("TerraMir/meshes").text).meshes) all[m.name] = (m.pos, m.col); foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes)) all[b.Type] = (b.Pos, b.Col); }
            var (p, c) = all[type]; return (p, c.Select(v => (float)(v <= .0031308 ? v * 12.92 : 1.055 * Math.Pow(v, 1 / 2.4) - .055)).ToArray());
        }

        static double Dot(double[] a, double[] b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
        static double[] Cross(double[] a, double[] b) => new[] { a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0] };

        [TestCase("light")]
        [TestCase("mill")]
        [TestCase("obs")]
        [TestCase("fort")]
        [TestCase("pavil")]
        public void TheWallsAreRoundAndTheStoneRunsRoundThem(string type)
        {
            var (p, c) = Of(type); var w = Masonry.Of(type, p, c); Assert.IsNotNull(w, type); int n = w.From.Count; Assert.AreEqual(n * 9, w.Pos.Count); Assert.AreEqual(n * 9, w.Nor.Count); Assert.AreEqual(n * 6, w.Uv.Count); Assert.AreEqual(n, w.What.Count); Assert.Less(n, type == "fort" ? 6000 : 2400, type);
            Assert.IsTrue(w.From.All(f => w.Gone.Contains(f)) && w.Gone.All(f => f >= 0 && f < p.Length / 9)); Assert.AreEqual(w.Gone.Count, w.From.Distinct().Count(), "nothing goes without something in its place"); Assert.IsTrue(w.Pos.Concat(w.Nor).Concat(w.Uv).All(v => !double.IsNaN(v)));
            var seen = new Dictionary<(int, int, int, int), double>(); int walls = 0;
            for (int f = 0; f < n; f++)
            {
                double[] P(int k) => new[] { w.Pos[(f * 3 + k) * 3], w.Pos[(f * 3 + k) * 3 + 1], w.Pos[(f * 3 + k) * 3 + 2] }; var g = Cross(Sculpt.Less(P(1), P(0)), Sculpt.Less(P(2), P(0))); Assert.Greater(Dot(g, g), 1e-14);
                bool flat = Math.Abs(P(0)[1] - P(1)[1]) < 1e-6 && Math.Abs(P(0)[1] - P(2)[1]) < 1e-6; for (int k = 0; k < 3; k++)
                {
                    int e = f * 3 + k; double[] at = P(k), l = { w.Nor[e * 3], w.Nor[e * 3 + 1], w.Nor[e * 3 + 2] }; Assert.AreEqual(1, Dot(l, l), 1e-6); Assert.Greater(Dot(l, Sculpt.Unit(g)), .98, "a side looks where its light looks"); if (flat) continue;
                    // the same corner of two strips lies on the same place of the picture
                    double u = w.Uv[e * 2]; var key = ((int)Math.Round(at[0] * 2000), (int)Math.Round(at[1] * 2000), (int)Math.Round(at[2] * 2000), w.What[f] * 100000 + (int)Math.Round(w.Uv[e * 2 + 1] * 500)); if (!seen.TryGetValue(key, out double was)) seen[key] = u; else Assert.AreEqual(0, Math.Abs(u - was - Math.Round(u - was)), 1e-6, type + ": the courses go on");
                }
                if (!flat) { walls++; var us = Enumerable.Range(0, 3).Select(k => w.Uv[(f * 3 + k) * 2]).ToArray(); Assert.Less(us.Max() - us.Min(), .5, "no strip has the whole picture in it"); }
            }
            Assert.Greater(walls, 60, type);
        }

        // the mill's wall and its foot were one closed thing: still every edge belongs to two sides
        [Test]
        public void NoGapsOpen()
        {
            var (p, c) = Of("mill"); var w = Masonry.Of("mill", p, c); var part = Sculpt.Split(p, c).First(q => q.Faces == 80); Assert.AreEqual(80, part.At.Count(k => w.Gone.Contains(k / 3)) / 3); var edges = new Dictionary<string, int>();
            string At(int k) => Math.Round(w.Pos[k * 3], 4) + 0 + " " + (Math.Round(w.Pos[k * 3 + 1], 4) + 0) + " " + (Math.Round(w.Pos[k * 3 + 2], 4) + 0);
            for (int f = 0; f < w.From.Count; f++) for (int k = 0; k < 3; k++) { string a = At(f * 3 + k), b = At(f * 3 + (k + 1) % 3), key = string.CompareOrdinal(a, b) < 0 ? a + "|" + b : b + "|" + a; edges.TryGetValue(key, out int m); edges[key] = m + 1; }
            Assert.IsEmpty(edges.Where(e => e.Value % 2 != 0).Take(5).Select(e => e.Key + ":" + e.Value).ToArray());
        }

        [TestCase("tower")]
        [TestCase("lodge")]
        public void WhatHasCornersKeepsThem(string type) { var (p, c) = Of(type); Assert.IsNull(Masonry.Of(type, p, c)); }

        [Test]
        public void ConesStayAsTheyAre()
        {
            var (p, c) = Of("mill"); var w = Masonry.Of("mill", p, c); foreach (var q in Sculpt.Split(p, c)) if (q.Faces == 30) foreach (int k in q.At) Assert.IsFalse(w.Gone.Contains(k / 3), "the roof");
        }
    }
}
