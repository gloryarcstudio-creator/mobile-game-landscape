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
    // Step U789: the festive grove and the weavers' fair, the frame of logs under the island's four squares, on their models (village455.bytes)
    public class FestivitiesTests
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
        sealed class Made { public List<int> Rest = new List<int>(), Tri = new List<int>(); public List<double> Pos = new List<double>(), Nor = new List<double>(), Col = new List<double>(); public int Gone; }
        static Made Make(string type) { var (p, c) = Of(type); var m = new Made(); Assert.IsTrue(Fittings.Strip(type, p, c, m.Rest, m.Pos, m.Nor, m.Col, m.Tri)); m.Gone = p.Length / 9 - m.Rest.Count / 3; return m; }

        // gone: the trees, table tops and dishes of the grove; the cloths and tubs of the fair; since U1063 also the floors, tables and counters, since U1065 the awnings with their poles
        [TestCase("bld_feastgrove", 2 * 21 + 2 * 72 + 6 * 36 + 5 * 12 + 126, 27000)]
        [TestCase("bld_feastgrove2", 2 * 21 + 2 * 72 + 6 * 36 + 5 * 12 + 126 + 4 * 24 + 2, 31000)]
        [TestCase("bld_dyefair", 2 * 126 + 11 * 12 + 6 * 30, 25500)]
        [TestCase("bld_dyefair2", 2 * 126 + 11 * 12 + 6 * 30 + 4 * 24 + 2, 29000)]
        public void TheThingsAreMadeAnewWhereTheyStood(string type, int gone, int most)
        {
            var m = Make(type); Assert.AreEqual(gone, m.Gone, type); Assert.Less(m.Tri.Count / 3, most, type); Assert.Greater(m.Tri.Count / 3, 6000);
            Assert.IsTrue(m.Pos.Concat(m.Nor).All(v => !double.IsNaN(v) && !double.IsInfinity(v)) && m.Col.All(v => v >= 0 && v <= 1) && m.Tri.All(k => k >= 0 && k < m.Pos.Count / 3));
            for (int k = 0; k < m.Pos.Count; k += 3) Assert.IsTrue(Math.Abs(m.Pos[k]) < 1 && Math.Abs(m.Pos[k + 2]) < .95 && m.Pos[k + 1] > -.70 && m.Pos[k + 1] < 1.62, type + " stays on its cell " + m.Pos[k] + " " + m.Pos[k + 1] + " " + m.Pos[k + 2]);
        }

        // the lanterns, and nothing else, are lit in the evening
        [Test]
        public void OnlyTheLanternsAreLit()
        {
            var m = Make("bld_feastgrove"); int lit = 0; for (int k = 0; k < m.Col.Count; k += 3) if (Festivities.Lit(m.Col[k], m.Col[k + 1], m.Col[k + 2])) { lit++; Assert.Greater(m.Pos[k + 1], .5, "a lantern hangs"); Assert.Greater(Math.Max(Math.Abs(m.Pos[k]) - .55, m.Pos[k + 2] - .25), 0, "round the awning, not over the tables"); }
            Assert.AreEqual(12 * 9 * 14, lit, "twelve lanterns"); var f = Make("bld_dyefair"); for (int k = 0; k < f.Col.Count; k += 3) Assert.IsFalse(Festivities.Lit(f.Col[k], f.Col[k + 1], f.Col[k + 2]));
        }

        // the crowns no longer go through the awning, whose back edge is .94 high at z -.41 … -.35
        [Test]
        public void TheCrownsAreAboveTheAwning()
        {
            var m = Make("bld_feastgrove"); int green = 0; for (int k = 0; k < m.Pos.Count; k += 3) { double x = m.Pos[k], y = m.Pos[k + 1], z = m.Pos[k + 2]; if (y < .5 || m.Col[k + 1] < 1.2 * m.Col[k]) continue; green++; if (z > -.40 && Math.Abs(x) < .68) Assert.Greater(y, .945, "a leaf in the awning " + x + " " + y + " " + z); } Assert.Greater(green, 1000);
        }

        [Test]
        public void TheFourSquaresStandAboveTheGrass()
        {
            foreach (var key in new[] { "bld_songcourt", "bld_ringyard2", "bld_feastgrove", "bld_dyefair2" })
            {
                Assert.Greater(Festivities.Rise(key), .03); var (p, c) = Of(key); Assert.AreEqual(1, Sculpt.Split(p, c).Count(Festivities.Floor), key + " has one floor"); var m = Make(key);
                Assert.IsTrue(Enumerable.Range(0, m.Pos.Count / 3).Any(k => m.Pos[k * 3 + 1] < -.35), key + " has posts under it");
            }
            Assert.AreEqual(0, Festivities.Rise("bld_market")); Assert.AreEqual(0, Festivities.Rise("bld_teahouse2"));
        }
    }
}
