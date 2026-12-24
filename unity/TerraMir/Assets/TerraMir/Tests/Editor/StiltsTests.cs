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
    // Step U791: the piles under the floors and the lowest steps, on the island's own models (village455.bytes)
    public class StiltsTests
    {
        static Dictionary<string, float[]> all;
        static Dictionary<string, float[]> All()
        {
            if (all != null) return all; all = new Dictionary<string, float[]>(); using (var rd = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("TerraMir/village455").bytes)))
            {
                bool indexed = Encoding.ASCII.GetString(rd.ReadBytes(4)) == "V451"; int models = rd.ReadInt32();
                for (int m = 0; m < models; m++)
                {
                    string key = Encoding.UTF8.GetString(rd.ReadBytes(rd.ReadInt32())); int n = rd.ReadInt32(), ni = indexed ? rd.ReadInt32() : n; var v = new float[n][]; for (int k = 0; k < n; k++) { v[k] = new float[11]; for (int i = 0; i < 11; i++) v[k][i] = rd.ReadSingle(); }
                    var p = new List<float>(); for (int k = 0; k < ni; k++) { var q = v[indexed ? rd.ReadUInt16() : k]; for (int i = 0; i < 3; i++) p.Add(q[i]); } if (Stilts.Own(key)) all[key] = p.ToArray();
                }
            }
            return all;
        }
        static (List<(int corner, double up)> move, List<double[]> feet) Find(string key) { var move = new List<(int corner, double up)>(); var feet = new List<double[]>(); Stilts.Find(All()[key], move, feet); return (move, feet); }

        // the hall and the houses that carry a pot stand on four piles, two of them at the front
        [Test]
        public void TheHeadsOfThePilesEndInsideTheFloor()
        {
            int pots = 0; foreach (var key in All().Keys)
            {
                var (move, feet) = Find(key); Assert.IsTrue(feet.Count == 0 || feet.Count == 4, key + ": " + feet.Count); if (Stilts.Pots(key)) { pots++; Assert.AreEqual(4, feet.Count, key); Assert.AreEqual(2, feet.Count(f => f[2] > 0), key); }
                // the highest corner of a pile was above the floor and is below it now
                double floor = feet.Count == 0 ? 0 : feet.Average(f => f[1]); foreach (var (k, up) in move.Where(q => q.up < 0)) { double y = All()[key][k * 3 + 1]; Assert.IsTrue(y > floor - .02 && y + up < floor - .005, key + " " + y + " floor " + floor); }
            }
            Assert.GreaterOrEqual(pots, 4); Assert.AreEqual(4, Find("hall").feet.Count);
        }

        [TestCase("hall", 1)]
        [TestCase("bld_portbank", 1)]
        [TestCase("bld_market", 1)]
        [TestCase("bld_market2", 1)]
        [TestCase("pass_small", 1)]
        [TestCase("bld_teahouse", 0)]
        public void TheLowestStepLiesOnTheGrass(string key, int steps)
        {
            var up = Find(key).move.Where(q => q.up > 0).ToList(); Assert.AreEqual(steps * 36, up.Count, key); if (steps == 0) return; double top = up.Max(q => All()[key][q.corner * 3 + 1] + q.up); Assert.AreEqual(.016, top, 1e-4, key); Assert.IsTrue(up.All(q => q.up < .045), key);
        }

        [Test]
        public void APotIsWholeAndSmall()
        {
            for (int seed = 0; seed < 8; seed++)
            {
                var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Stilts.Pot(pos, nor, col, tri, .5, .13, .6, seed); Assert.Less(tri.Count / 3, 1500); Assert.Greater(tri.Count / 3, 200); Assert.IsTrue(tri.All(k => k >= 0 && k < pos.Count / 3) && pos.Concat(nor).All(v => !double.IsNaN(v)) && col.All(v => v >= 0 && v <= 1));
                for (int k = 0; k < pos.Count; k += 3) Assert.IsTrue(Math.Abs(pos[k] - .5) < .16 && Math.Abs(pos[k + 2] - .6) < .16 && pos[k + 1] > .129 && pos[k + 1] < .36, pos[k] + " " + pos[k + 1] + " " + pos[k + 2]);
            }
        }
    }
}
