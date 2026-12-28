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
    // Step U1061: the settlers' houses with tiles, clapboards, shutters and turned posts, on their models (village455.bytes)
    public class CottagesTests
    {
        // a model as Runtime/HeadlandArt reads it, chimney included; three corners a triangle, colours linear; Made: what Core/Cottages puts in the place of the parts that do not stay
        sealed class House { public string Key; public float[] P, C, Uv; public bool[] Glass; public List<int> Rest = new List<int>(), Tri = new List<int>(); public List<double> Pos = new List<double>(), Nor = new List<double>(), Col = new List<double>(); public float[] New; public int Faces => Tri.Count / 3; }
        static Dictionary<string, House> all;
        static Dictionary<string, House> All()
        {
            if (all != null) return all; var read = new Dictionary<string, House>(); using var rd = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("TerraMir/village455").bytes)); bool indexed = Encoding.ASCII.GetString(rd.ReadBytes(4)) == "V451"; int models = rd.ReadInt32();
            for (int k = 0; k < models; k++)
            {
                string key = Encoding.UTF8.GetString(rd.ReadBytes(rd.ReadInt32())); int n = rd.ReadInt32(), m = indexed ? rd.ReadInt32() : n; var v = new float[n][]; for (int j = 0; j < n; j++) { v[j] = new float[11]; for (int q = 0; q < 11; q++) v[j][q] = rd.ReadSingle(); } var at = new int[m]; for (int j = 0; j < m; j++) at[j] = indexed ? rd.ReadUInt16() : j; if (!Cottages.Is(key)) continue;
                var p = new List<float>(); var c = new List<float>(); var uv = new List<float>(); var glass = new List<bool>(); void Corner(double x, double y, double z, double r, double g, double b, double s, double t) { p.AddRange(new[] { (float)x, (float)y, (float)z }); foreach (double q in new[] { r, g, b }) c.Add((float)Evening.ToLinear(q)); uv.Add((float)s); uv.Add((float)t); }
                foreach (int j in at) { var q = v[j]; if (p.Count % 9 == 0) glass.Add(Evening.Glass(q[8], q[9], q[10])); Corner(q[0], q[1], q[2], q[8], q[9], q[10], q[6], q[7]); } foreach (var f in Flues.Build(key)) foreach (int e in new[] { 0, 1, 2, 0, 2, 3 }) { if (p.Count % 9 == 0) glass.Add(false); Corner(f.P[e][0], f.P[e][1], f.P[e][2], f.C[0], f.C[1], f.C[2], f.Uv[e][0], f.Uv[e][1]); }
                var h = new House { Key = key, P = p.ToArray(), C = c.ToArray(), Uv = uv.ToArray(), Glass = glass.ToArray() }; Assert.IsTrue(Fittings.Strip(key, h.P, h.C, h.Rest, h.Pos, h.Nor, h.Col, h.Tri)); h.New = h.Tri.SelectMany(i => new[] { (float)h.Pos[i * 3], (float)h.Pos[i * 3 + 1], (float)h.Pos[i * 3 + 2] }).ToArray(); read[key] = h;
            }
            return all = read;
        }
        static IEnumerable<string> Keys() { foreach (string s in new[] { "", "_forest", "_stone", "_stilt" }) foreach (string l in s == "" ? new[] { "", "2" } : new[] { "1", "2" }) for (int v = 0; v < 3; v++) yield return "bld_house" + s + l + "_v" + v; }

        internal static (List<double> pos, List<double> col, List<int> tri) Give(string key) { var h = All()[key]; return (h.Pos, h.Col, h.Tri); }

        [Test]
        public void EveryHouse()
        {
            Assert.AreEqual(24, All().Count); foreach (string key in Keys())
            {
                var h = All()[key]; int n = h.Pos.Count / 3; Assert.AreEqual(h.Pos.Count, h.Nor.Count, key); Assert.AreEqual(h.Pos.Count, h.Col.Count, key); Assert.IsTrue(h.Tri.All(i => i >= 0 && i < n), key); Assert.IsFalse(h.Pos.Concat(h.Nor).Concat(h.Col).Any(double.IsNaN), key); Assert.That(h.Faces, Is.InRange(6000, 13000), key);
                // on the same ground, no higher and no wider than it was; the windows keep their glass, for the light in the evening
                for (int i = 0; i < 3; i++) { double At(IEnumerable<float> p, bool top) { var q = p.Where((v, k) => k % 3 == i); return top ? q.Max() : q.Min(); } if (i != 1) { Assert.Greater(At(h.New, false), At(h.P, false) - .04, key + i); Assert.Less(At(h.New, true), At(h.P, true) + .04, key + i); } else { Assert.Greater(At(h.New, false), At(h.P, false) - .03, key); Assert.Less(At(h.New, true), At(h.P, true) + .12, key); } }
                var stay = new HashSet<int>(h.Rest); for (int t = 0; t < h.Glass.Length; t++) if (h.Glass[t]) for (int k = 0; k < 3; k++) Assert.IsTrue(stay.Contains(t * 3 + k), key + ": its glass");
            }
        }

        // tiles lie everywhere on the slopes that stay under them, close to them
        [Test]
        public void TilesCoverTheRoofs()
        {
            foreach (string key in Keys())
            {
                var h = All()[key]; int seen = 0, bare = 0; foreach (var q in Sculpt.Split(h.P, h.C)) foreach (var s in Cottages.Slopes(h.P, h.C, q))
                    {
                        if (s.Cloth || q.Mid(1) < .5 || s.Wide < .2 || q.Faces != 104 && q.Faces != 14 && q.Faces != 10) continue; for (int i = 1; i < 12; i++) for (int j = 1; j < 9; j++)
                            {
                                double u = (i + .7 * Sculpt.Dice(i, j) - .35) / 12, t = (j + .7 * Sculpt.Dice(j, i + 50) - .35) / 9; double[] a = new double[3], b = new double[3], p = new double[3]; for (int k = 0; k < 3; k++) { a[k] = s.A[k] + (s.C[k] - s.A[k]) * t; b[k] = s.B[k] + (s.D[k] - s.B[k]) * t; p[k] = a[k] + (b[k] - a[k]) * u + s.Up[k] * .20; }
                                double far = SwallowNest.Ray(h.New, p[0], p[1], p[2], -s.Up[0], -s.Up[1], -s.Up[2], .60); seen++; if (far < 0 || far > .1995) bare++;
                            }
                    }
                if (key.EndsWith("v2")) continue; Assert.Greater(seen, 170, key); Assert.Less(bare, seen * .04, key + ": " + bare + " of " + seen + " places without a tile");
            }
        }

        // a brush still finds the colours of the wall and the roof, and paints the tiles and the boards with them
        [Test]
        public void TheyCanBePainted()
        {
            foreach (string key in Keys())
            {
                var h = All()[key]; var rgb = new List<float>(); var tri = new List<int>(); var stuff = new List<Paintwork.Stuff>(); var area = new List<double>(); void Face(Func<int, double[]> at, Func<int, double[]> c, Paintwork.Stuff what)
                {
                    double[] p = at(0), q = at(1), r = at(2); double ux = q[0] - p[0], uy = q[1] - p[1], uz = q[2] - p[2], vx = r[0] - p[0], vy = r[1] - p[1], vz = r[2] - p[2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx; area.Add(Math.Sqrt(x * x + y * y + z * z) / 2); stuff.Add(what); for (int k = 0; k < 3; k++) { tri.Add(rgb.Count / 3); foreach (double v in c(k)) rgb.Add((float)Evening.ToSrgb(v)); }
                }
                for (int t = 0; t < h.Rest.Count; t += 3) { int o = t; double[] V(float[] from, int k) => new double[] { from[h.Rest[o + k] * 3], from[h.Rest[o + k] * 3 + 1], from[h.Rest[o + k] * 3 + 2] }; double u = 0, v = 0; for (int k = 0; k < 3; k++) { u += h.Uv[h.Rest[o + k] * 2] / 3; v += h.Uv[h.Rest[o + k] * 2 + 1] / 3; } Face(k => V(h.P, k), k => V(h.C, k), Paintwork.At(u, v)); }
                int first = rgb.Count / 3; for (int t = 0; t < h.Tri.Count; t += 3) { int o = t; double[] V(List<double> from, int k) => new[] { from[h.Tri[o + k] * 3], from[h.Tri[o + k] * 3 + 1], from[h.Tri[o + k] * 3 + 2] }; Face(k => V(h.Pos, k), k => V(h.Col, k), Paintwork.At(0, 0)); }
                var plan = Paintwork.Of(rgb, tri, stuff, area, true); Assert.GreaterOrEqual(plan.Wall, 0, key); Assert.GreaterOrEqual(plan.Roof, 0, key); Assert.AreEqual(key.EndsWith("v2"), plan.Trim, key); int[] made = new int[3]; for (int k = first; k < rgb.Count / 3; k++) { if (Paintwork.New(plan, k, 1, 0, out _, out _, out _)) made[1]++; else if (Paintwork.New(plan, k, 0, 1, out _, out _, out _)) made[2]++; }
                Assert.Greater(made[1], 400, key + ": its boards"); Assert.Greater(made[2], key.EndsWith("v2") ? 600 : 6000, key + (key.EndsWith("v2") ? ": its shutters" : ": its tiles"));
            }
        }

        // one can look out of every window, walk in at the door, and the smoke comes out of the chimney's pot
        [Test]
        public void WindowsDoorsAndChimneys()
        {
            foreach (string key in Keys())
            {
                var h = All()[key]; var glass = new List<float>(); for (int t = 0; t < h.Glass.Length; t++) if (h.Glass[t]) for (int q = 0; q < 9; q++) glass.Add(h.P[t * 9 + q]); var panes = OwnHouse.Glass(glass.ToArray()); Assert.GreaterOrEqual(panes.Count, 3, key);
                foreach (var g in panes) foreach (double aside in new[] { -.5, .5 }) { double x = g[0] + g[4] * g[5] * aside, z = g[2] - g[3] * g[5] * aside, far = SwallowNest.Ray(h.New, x + g[3] * .10, g[1] + g[6] * .45, z + g[4] * .10, -g[3], 0, -g[4], .095); Assert.IsTrue(far < 0 || far >= .094, key + ": something hangs before a window, " + far); }
                var f = Flues.Top(key); double top = -9; for (int k = 0; k < h.New.Length; k += 3) if (Math.Abs(h.New[k] - f[0]) < .05 && Math.Abs(h.New[k + 2] - f[2]) < .05) top = Math.Max(top, h.New[k + 1]); Assert.AreEqual(f[1], top, .03, key);
            }
        }

        // a flat roof has its bower with a vine, the others have their finials
        [Test]
        public void WhatIsOnTheRoof()
        {
            foreach (string key in Keys())
            {
                var h = All()[key]; int leaves = 0, cream = 0; double roof = h.P.Where((v, k) => k % 3 == 1).Max() - .45; for (int k = 0; k < h.Pos.Count; k += 3) if (h.Pos[k + 1] > roof) { double r = h.Col[k], g = h.Col[k + 1], b = h.Col[k + 2]; if (g > r * 1.3 && g > b * 1.6) leaves++; if (r > .75 && g > .6 && b > .35) cream++; } if (key.EndsWith("v2")) Assert.Greater(leaves, 200, key); else Assert.Greater(cream, 60, key);
            }
        }
    }
}
