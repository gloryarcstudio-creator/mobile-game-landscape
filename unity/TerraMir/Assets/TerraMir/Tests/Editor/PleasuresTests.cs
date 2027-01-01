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
    // Step U788: drums, rings and tables of the island's own squares, on their models (village455.bytes)
    public class PleasuresTests
    {
        static Dictionary<string, (float[] p, float[] c)> all;
        static (float[] p, float[] c) Of(string want)
        {
            if (all == null)
            {
                all = new Dictionary<string, (float[], float[])>(); using (var rd = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("TerraMir/village455").bytes)))
                {
                    bool indexed = Encoding.ASCII.GetString(rd.ReadBytes(4)) == "V451"; int models = rd.ReadInt32();
                    for (int m = 0; m < models; m++)
                    {
                        string key = Encoding.UTF8.GetString(rd.ReadBytes(rd.ReadInt32())); int n = rd.ReadInt32(), ni = indexed ? rd.ReadInt32() : n; var v = new float[n][]; for (int k = 0; k < n; k++) { v[k] = new float[11]; for (int i = 0; i < 11; i++) v[k][i] = rd.ReadSingle(); }
                        var p = new List<float>(); var c = new List<float>(); for (int k = 0; k < ni; k++) { var q = v[indexed ? rd.ReadUInt16() : k]; for (int i = 0; i < 3; i++) { p.Add(q[i]); c.Add((float)Evening.ToLinear(q[8 + i])); } } if (Fittings.Own(key)) all[key] = (p.ToArray(), c.ToArray());
                    }
                }
            }
            return all[want];
        }

        // gone: the triangles of the old things, since U1063 also the floor, the stage and the benches, since U1065 the awnings with their poles, since U1069 the two planks of the yard for rings; since U1249 the storytellers have a painted screen
        [TestCase("bld_songcourt", 4 * 30 + 8 * 12 + 126, 13200)]
        [TestCase("bld_songcourt2", 4 * 30 + 8 * 12 + 126 + 4 * 24 + 2, 16700)]
        [TestCase("bld_ringyard", 6 * 36 + 48 * 12 + 4 * 12 + 126, 16500)]
        [TestCase("bld_ringyard2", 6 * 36 + 48 * 12 + 4 * 12 + 126 + 4 * 24 + 2, 20000)]
        [TestCase("bld_teahouse", 3 * 36 + 3 * 24 + 6 * 12, 7600)]
        [TestCase("bld_teahouse2", 3 * 36 + 2 * 24 + 6 * 12, 7600)]
        public void TheThingsAreMadeAnewWhereTheyStood(string type, int gone, int most)
        {
            var (p, c) = Of(type); var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Fittings.Strip(type, p, c, rest, pos, nor, col, tri)); Assert.AreEqual(gone, p.Length / 9 - rest.Count / 3, type); Assert.Less(tri.Count / 3, most, type); Assert.Greater(tri.Count / 3, 1000);
            Assert.IsTrue(pos.Concat(nor).All(v => !double.IsNaN(v)) && col.All(v => v >= 0 && v <= 1) && tri.All(k => k >= 0 && k < pos.Count / 3)); double Lim(int i, bool top) { var a = Enumerable.Range(0, p.Length / 3).Select(k => p[k * 3 + i]); return top ? a.Max() : a.Min(); }
            bool square = Festivities.Rise(type) > 0; for (int i = 0; i < 3; i++) { double lo = Lim(i, false) - (square ? i == 1 ? .70 : .12 : .06), hi = Lim(i, true) + (square ? .12 : .06);      // the frame of logs under a square (step U789)
                for (int k = i; k < pos.Count; k += 3) Assert.IsTrue(pos[k] > lo && pos[k] < hi, type + " stays within its walls " + pos[k]); }
        }

        // a parasol's pole stands in the middle of a table: the pot is beside it
        [Test]
        public void NothingStandsWhereTheParasolDoes()
        {
            var (p, c) = Of("bld_teahouse"); var pos = new List<double>(); Fittings.Strip("bld_teahouse", p, c, new List<int>(), pos, new List<double>(), new List<double>(), new List<int>());
            for (int k = 0; k < pos.Count; k += 3) if (pos[k + 1] > .318) foreach (var t in new[] { (.351, .361), (.427, -.272), (-.472, .469) }) Assert.Greater(Math.Sqrt(Math.Pow(pos[k] - t.Item1, 2) + Math.Pow(pos[k + 2] - t.Item2, 2)), .010, "the middle of the table is free");
        }
    }
}
