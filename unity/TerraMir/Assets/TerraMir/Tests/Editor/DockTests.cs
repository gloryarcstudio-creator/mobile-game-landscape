// Checks the pier's dock (step U19) against the running prototype: makeHomeDock(pierLayout) for a pier at 12, 17
// in a new game has the same pieces (46 boxes, 31 posts and caps, 4 ripples: 1656 triangles), the same surface
// per colour, the same area-weighted centre and the same bounds; every triangle faces outward the way three.js
// winds it (the boxes and posts are closed, so their signed volumes are positive).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class DockTests
    {
        LandShape land; Construction sites;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w);
            var lands = Lands.FromWorld(w, land);
            var works = new Earthworks(land, lands, new LandSurface(land));
            sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
        }

        static double Area(V3 a, V3 b, V3 c, out V3 n)
        {
            V3 u = b - a, v = c - a;
            n = new V3(u.Y * v.Z - u.Z * v.Y, u.Z * v.X - u.X * v.Z, u.X * v.Y - u.Y * v.X);
            return System.Math.Sqrt(n.X * n.X + n.Y * n.Y + n.Z * n.Z) / 2;
        }

        [Test]
        public void TheDockIsThePrototypes()
        {
            var d = DockMesh.Build(land, sites, 12, 17);
            Assert.IsNotNull(d);
            Assert.AreEqual(1656, d.Tris);
            double A = 0, cx = 0, cy = 0, cz = 0;
            double[] mn = { 1e9, 1e9, 1e9 }, mx = { -1e9, -1e9, -1e9 };
            var byCol = new Dictionary<int, (int n, double a)>();
            for (int t = 0; t < d.Tris; t++)
            {
                V3 a = d.Pos[3 * t], b = d.Pos[3 * t + 1], c = d.Pos[3 * t + 2];
                double ar = Area(a, b, c, out _);
                A += ar; cx += ar * (a.X + b.X + c.X) / 3; cy += ar * (a.Y + b.Y + c.Y) / 3; cz += ar * (a.Z + b.Z + c.Z) / 3;
                foreach (var q in new[] { a, b, c })
                {
                    mn[0] = System.Math.Min(mn[0], q.X); mn[1] = System.Math.Min(mn[1], q.Y); mn[2] = System.Math.Min(mn[2], q.Z);
                    mx[0] = System.Math.Max(mx[0], q.X); mx[1] = System.Math.Max(mx[1], q.Y); mx[2] = System.Math.Max(mx[2], q.Z);
                }
                byCol.TryGetValue(d.Col[t], out var e);
                byCol[d.Col[t]] = (e.n + 1, e.a + ar);
            }
            Assert.AreEqual(28.85956, A, 2e-3, "area");
            Assert.AreEqual(13.9666, cx / A, 1e-3); Assert.AreEqual(1.17683, cy / A, 1e-3); Assert.AreEqual(18.34778, cz / A, 1e-3);
            CollectionAssert.AreEqual(new[] { 11.9252, -0.1477, 16.9263 }, mn, new Near(1e-3));
            CollectionAssert.AreEqual(new[] { 15.9902, 2.175, 19.8759 }, mx, new Near(1e-3));

            const string proto = "655849:12:0.2008 ccbda4:36:2.0612 d9cdb4:36:2.0612 b6b0a3:36:2.0612 e0cfaf:36:2.0612 b5ad98:36:2.3908 c2bfaa:36:2.1277 " +
                "a6aca0:24:1.5226 d0c6ae:24:1.4727 be8c62:36:1.2406 cba172:36:1.2406 bc895e:36:1.2406 d2a775:36:1.2406 bf9166:24:0.7985 d2a273:24:0.7985 " +
                "81583d:48:2.7945 82573d:320:1.7806 485b5c:320:0.3950 6d9285:256:0.5913 91c3b7:96:0.4898 9bd5c3:112:0.0174 34494a:12:0.0748 f8cf79:12:0.0872 38545a:12:0.1102";
            var want = proto.Split(' ').Select(x => x.Split(':')).ToDictionary(x => System.Convert.ToInt32(x[0], 16), x => (int.Parse(x[1]), double.Parse(x[2], System.Globalization.CultureInfo.InvariantCulture)));
            CollectionAssert.AreEquivalent(want.Keys, byCol.Keys, "the colours");
            foreach (var k in want.Keys)
            {
                Assert.AreEqual(want[k].Item1, byCol[k].n, k.ToString("x6") + " triangles");
                Assert.AreEqual(want[k].Item2, byCol[k].a, 2e-4, k.ToString("x6") + " area");
            }
        }

        [Test]
        public void ItFacesOutward()
        {
            // a box (12 triangles) and a post (32) are closed: the sum of a · (b × c) / 6 is their volume, positive
            // when every triangle is wound counter-clockwise seen from outside, as three.js winds them
            var d = DockMesh.Build(land, sites, 12, 17);
            int t = 0, pieces = 0;
            while (t < d.Tris)
            {
                int col = d.Col[t], n = col == 0x9bd5c3 ? 28 : IsPost(col) ? 32 : 12;   // a ripple, a post, a box
                if (col != 0x9bd5c3)
                {
                    double vol = 0;
                    for (int k = t; k < t + n; k++)
                    {
                        V3 a = d.Pos[3 * k], b = d.Pos[3 * k + 1], c = d.Pos[3 * k + 2];
                        vol += (a.X * (b.Y * c.Z - b.Z * c.Y) - a.Y * (b.X * c.Z - b.Z * c.X) + a.Z * (b.X * c.Y - b.Y * c.X)) / 6;
                    }
                    Assert.Greater(vol, 0, "piece " + pieces + " (" + col.ToString("x6") + ")");
                }
                else for (int k = t; k < t + n; k++) { Area(d.Pos[3 * k], d.Pos[3 * k + 1], d.Pos[3 * k + 2], out V3 nn); Assert.Greater(nn.Y, 0, "a ripple faces up"); }
                t += n; pieces++;
            }
            Assert.AreEqual(81, pieces);
        }

        static bool IsPost(int col) => col == 0x91c3b7 || col == 0x6d9285 || col == 0x82573d || col == 0x485b5c;

        [Test]
        public void NoOpenWaterNoDock()
        {
            Assert.IsNull(DockMesh.Build(land, sites, 15, 13));
        }

        sealed class Near : System.Collections.IComparer
        {
            readonly double eps; public Near(double e) { eps = e; }
            public int Compare(object a, object b) { double x = (double)a, y = (double)b; return System.Math.Abs(x - y) <= eps ? 0 : x < y ? -1 : 1; }
        }
    }
}
