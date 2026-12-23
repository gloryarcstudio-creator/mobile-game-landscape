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
    // Step U750: hewn stones in place of the heptagons (Core/Boulders)
    public class BouldersTests
    {
        static IEnumerable<(string, List<double>, List<int>)> Exported()
        {
            using (var rd = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("TerraMir/village455").bytes)))
            {
                bool indexed = Encoding.ASCII.GetString(rd.ReadBytes(4)) == "V451"; int models = rd.ReadInt32();
                for (int m = 0; m < models; m++)
                {
                    string key = Encoding.UTF8.GetString(rd.ReadBytes(rd.ReadInt32())); int n = rd.ReadInt32(), ni = indexed ? rd.ReadInt32() : n; var p = new List<double>(); var t = new List<int>();
                    for (int k = 0; k < n; k++) { for (int i = 0; i < 3; i++) p.Add(rd.ReadSingle()); for (int i = 0; i < 8; i++) rd.ReadSingle(); } for (int k = 0; k < ni; k++) t.Add(indexed ? rd.ReadUInt16() : k);
                    if (Boulders.Is(key)) yield return (key, p, t);
                }
            }
        }

        [Test]
        public void TheStonesStandWhereTheyStoodAndAreAsLarge()
        {
            int seen = 0;
            foreach (var (key, p, t) in Exported())
            {
                seen++; var r = Boulders.Make(p, t, seen); int n = r.Shade.Count; Assert.AreEqual(n * 3, r.Pos.Count); Assert.AreEqual(n * 3, r.Nor.Count); Assert.AreEqual(n, r.Of.Count); Assert.LessOrEqual(r.Tri.Count / 3, 1500, key); Assert.GreaterOrEqual(r.Tri.Count / 3, 250, key);
                for (int i = 0; i < 3; i++) { double lo = Enumerable.Range(0, p.Count / 3).Min(k => p[k * 3 + i]), hi = Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3 + i]); Assert.AreEqual(lo, Enumerable.Range(0, n).Min(k => r.Pos[k * 3 + i]), .04, key + i); Assert.AreEqual(hi, Enumerable.Range(0, n).Max(k => r.Pos[k * 3 + i]), .04, key + i); }
                Assert.IsTrue(r.Shade.All(s => s > .3 && s < 1.13)); Assert.IsTrue(r.Of.All(v => v >= 0 && v < p.Count / 3));
                var again = Boulders.Make(p, t, seen); Assert.AreEqual(r.Pos, again.Pos);
            }
            Assert.AreEqual(5, seen);
        }

        [Test]
        public void TheirTrianglesLookOutAndTheirTopIsWhole()
        {
            int seed = 0;
            foreach (var (key, p, t) in Exported())
            {
                var r = Boulders.Make(p, t, ++seed); double area = 0, was = 0;
                for (int k = 0; k < r.Tri.Count; k += 3)
                {
                    int a = r.Tri[k] * 3, b = r.Tri[k + 1] * 3, c = r.Tri[k + 2] * 3; double[] u = { r.Pos[b] - r.Pos[a], r.Pos[b + 1] - r.Pos[a + 1], r.Pos[b + 2] - r.Pos[a + 2] }, v = { r.Pos[c] - r.Pos[a], r.Pos[c + 1] - r.Pos[a + 1], r.Pos[c + 2] - r.Pos[a + 2] };
                    double x = u[1] * v[2] - u[2] * v[1], y = u[2] * v[0] - u[0] * v[2], z = u[0] * v[1] - u[1] * v[0], dot = 0; for (int i = 0; i < 3; i++) dot += (i == 0 ? x : i == 1 ? y : z) * (r.Nor[a + i] + r.Nor[b + i] + r.Nor[c + i]); Assert.Greater(dot, 0, key + " " + k); area += Math.Max(0, y) / 2;
                }
                // seen from above it covers about what the exported stones cover (the stones of the tall crag stand in each other: more is left out)
                for (int k = 0; k < t.Count; k += 3) { int a = t[k] * 3, b = t[k + 1] * 3, c = t[k + 2] * 3; was += Math.Max(0, (p[b + 2] - p[a + 2]) * (p[c] - p[a]) - (p[b] - p[a]) * (p[c + 2] - p[a + 2])) / 2; }
                Assert.Greater(area, (key == "bluff" ? .55 : .7) * was, key); Assert.Less(area, 1.3 * was, key);
            }
        }
    }
}
