using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U963: sea buckthorn on the sands, barberry on the rocks
    public class LandBushesTests
    {
        static bool Ripe(string kind) => kind == LandBushes.SANDS || kind == LandBushes.ROCKS;
        static bool Berry(MeshData m, int v) => m.name.StartsWith("rock") ? m.col[v * 3] > .33 && m.col[v * 3 + 1] < m.col[v * 3] * .1 : m.col[v * 3] > .6 && m.col[v * 3 + 2] < .06;
        static LandShape Land() { var land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text)); land.ArtRevision = 455; return land; }

        [Test]
        public void TheyAreSoundAndAsLargeAsTheBushOfTheMeadow()
        {
            foreach (string kind in LandBushes.Kinds) foreach (bool far in new[] { false, true })
            {
                var m = LandBushes.Make(kind, far); string what = kind + (far ? " far" : ""); Assert.AreEqual(m.n * 3, m.pos.Length); Assert.AreEqual(m.n * 3, m.nor.Length); Assert.AreEqual(m.n * 3, m.col.Length); Assert.AreEqual(m.n * 3, m.twig.Length); Assert.AreEqual(0, m.idx.Length % 3); foreach (int k in m.idx) Assert.That(k, Is.InRange(0, m.n - 1)); foreach (float f in m.pos) Assert.IsFalse(float.IsNaN(f), what);
                double high = Enumerable.Range(0, m.n).Max(v => m.pos[v * 3 + 1]), low = Enumerable.Range(0, m.n).Min(v => m.pos[v * 3 + 1]), wide = Enumerable.Range(0, m.n).Max(v => TerraMath.JsHypot(m.pos[v * 3], m.pos[v * 3 + 2])); Assert.That(high, Is.InRange(.50, .70), what); Assert.That(wide, Is.InRange(.33, .50), what); Assert.That(low, Is.InRange(-.03, .02), what + " stands on the ground"); Assert.LessOrEqual(m.idx.Length / 3, far ? 800 : 3300, what);
            }
        }

        [Test]
        public void OneSeesWhichHasBerries()
        {
            foreach (string kind in LandBushes.Kinds) foreach (bool far in new[] { false, true })
            {
                var m = LandBushes.Make(kind, far); int red = Enumerable.Range(0, m.n).Count(v => Berry(m, v)); if (!Ripe(kind)) { Assert.AreEqual(0, red, kind); continue; } Assert.Greater(red, far ? 90 : 500, kind);
                for (int side = 0; side < 4; side++) { double a = Math.PI * .5 * side; Assert.Greater(Enumerable.Range(0, m.n).Count(v => Berry(m, v) && m.pos[v * 3] * Math.Cos(a) + m.pos[v * 3 + 2] * Math.Sin(a) > .06), far ? 12 : 60, kind + " from every side"); }
            }
        }

        // the same shape near and far, or the bush would change as the camera comes nearer
        [Test]
        public void FromAfarItIsTheSameBush()
        {
            foreach (string kind in LandBushes.Kinds)
            {
                var a = LandBushes.Make(kind, false); var b = LandBushes.Make(kind, true); double Size(MeshData m, Func<int, double> of) { var all = Enumerable.Range(0, m.n).Select(of).OrderBy(x => x).ToList(); return all[(int)(all.Count * .95)]; }
                Assert.AreEqual(Size(a, v => a.pos[v * 3 + 1]), Size(b, v => b.pos[v * 3 + 1]), .07, kind); Assert.AreEqual(Size(a, v => TerraMath.JsHypot(a.pos[v * 3], a.pos[v * 3 + 2])), Size(b, v => TerraMath.JsHypot(b.pos[v * 3], b.pos[v * 3 + 2])), .07, kind);
                double[] Mean(MeshData m) { var c = new double[3]; double all = 0; for (int t = 0; t < m.idx.Length; t += 3) { double[] P(int k) => new double[] { m.pos[m.idx[t + k] * 3], m.pos[m.idx[t + k] * 3 + 1], m.pos[m.idx[t + k] * 3 + 2] }; double[] p = P(0), q = P(1), r = P(2), u = { q[0] - p[0], q[1] - p[1], q[2] - p[2] }, w = { r[0] - p[0], r[1] - p[1], r[2] - p[2] }; double x = u[1] * w[2] - u[2] * w[1], y = u[2] * w[0] - u[0] * w[2], z = u[0] * w[1] - u[1] * w[0], area = Math.Sqrt(x * x + y * y + z * z); all += area; for (int i = 0; i < 3; i++) for (int k = 0; k < 3; k++) c[i] += m.col[m.idx[t + k] * 3 + i] * area / 3; } return c.Select(x => x / all).ToArray(); }
                double[] ca = Mean(a), cb = Mean(b); for (int i = 0; i < 3; i++) Assert.AreEqual(ca[i], cb[i], .07, kind + ": its colour");
            }
        }

        [Test]
        public void EveryLandHasItsOwn()
        {
            var land = Land(); int sands = 0, rocks = 0, others = 0; for (int c = 0; c < land.N; c++) { string kind = LandBushes.At(land, c, true), bare = LandBushes.At(land, c, false); if (kind == LandBushes.SANDS) { sands++; Assert.AreEqual(LandBushes.SANDS_BARE, bare); } else if (kind == LandBushes.ROCKS) { rocks++; Assert.AreEqual(LandBushes.ROCKS_BARE, bare); } else { others++; Assert.IsNull(kind); Assert.IsNull(bare); } }
            Assert.Greater(sands, 200); Assert.Greater(rocks, 200); Assert.Greater(others, 2000); Assert.IsNull(LandBushes.At(land, land.Idx(12, 14), true), "the first valley");
        }

        // each bush of the land is drawn once, whatever kind it is; on the page's world all are as they were
        [Test]
        public void EveryBushIsDrawnOnce()
        {
            foreach (string world in new[] { "world-u455", "world" })
            {
                var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/" + world).text); var land = LandShape.FromWorld(w); if (world != "world") land.ArtRevision = 455; var lands = Lands.FromWorld(w, land); int full = 0, bare = 0; for (int c = 0; c < land.N; c++) if (land.Obj[c] == Flora.T_BUSH) { if (++full % 3 == 0) { land.Obj[c] = Flora.T_BUSH_EMPTY; full--; bare++; } }
                var o = Flora.Build(land, lands); int Of(params string[] kinds) => kinds.Sum(k => o.TryGetValue(k, out var l) ? l.Count : 0); Assert.AreEqual(full, Of("bush", "winterBush", LandBushes.SANDS, LandBushes.ROCKS), world); Assert.AreEqual(bare, Of("bushEmpty", BerryBush.COLD_BARE, LandBushes.SANDS_BARE, LandBushes.ROCKS_BARE), world); int own = Of(LandBushes.Kinds); if (world == "world") Assert.AreEqual(0, own); else Assert.Greater(own, 10);
            }
        }

        [Test]
        public void TheCardCallsItByItsName()
        {
            var land = Land(); int sand = -1, rock = -1; for (int c = 0; c < land.N; c++) { string k = LandBushes.At(land, c, true); if (k == LandBushes.SANDS) sand = c; else if (k == LandBushes.ROCKS) rock = c; } Assert.AreEqual("Облепиха", LandBushes.Name(land, sand)); Assert.AreEqual("Барбарис", LandBushes.Name(land, rock)); Assert.IsNull(LandBushes.Name(land, land.Idx(12, 14)));
        }
    }
}
