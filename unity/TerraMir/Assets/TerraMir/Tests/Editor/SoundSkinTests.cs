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
    // Step U1099: a closed part of a model shows its outside all round. A triangle that looks inwards is not drawn from outside: from close by, on a walk, there was a hole
    public class SoundSkinTests
    {
        // how many triangles of closed parts look inwards: corners in one place are one, triangles that share an edge with just one other belong together
        static int Inwards(List<double> pos, List<int> tri)
        {
            int all = tri.Count / 3, wrong = 0; var ids = new Dictionary<(long, long, long), int>(); var id = new int[pos.Count / 3]; for (int k = 0; k < id.Length; k++) { long At(int i) => (long)Math.Round(pos[k * 3 + i] * 2e5); var key = (At(0), At(1), At(2)); if (!ids.TryGetValue(key, out id[k])) ids[key] = id[k] = ids.Count; }
            var edges = new Dictionary<long, (int a, int b, int n)>(all * 2); var none = new bool[all];      // the first two triangles at an edge (which way each runs along it is its sign) and how many there are
            for (int t = 0; t < all; t++) { int x = id[tri[t * 3]], y = id[tri[t * 3 + 1]], z = id[tri[t * 3 + 2]]; if (none[t] = x == y || y == z || x == z) continue; for (int e = 0; e < 3; e++) { int p = e == 0 ? x : e == 1 ? y : z, q = e == 0 ? y : e == 1 ? z : x, way = p < q ? t + 1 : -t - 1; long key = Math.Min(p, q) * 4000037L + Math.Max(p, q); edges.TryGetValue(key, out var l); edges[key] = (l.n == 0 ? way : l.a, l.n == 1 ? way : l.b, l.n + 1); } }
            var near = new int[all * 3]; var count = new int[all]; var rim = new bool[all];
            foreach (var l in edges.Values) { int s = Math.Abs(l.a) - 1, t = Math.Abs(l.b) - 1; if (l.n != 2) { rim[s] = true; if (t >= 0) rim[t] = true; continue; } int same = l.a > 0 != l.b > 0 ? 1 : -1; near[s * 3 + count[s]++] = same * (t + 1); near[t * 3 + count[t]++] = same * (s + 1); }
            var turn = new int[all]; var part = new List<int>(); for (int t0 = 0; t0 < all; t0++)
            {
                if (none[t0] || turn[t0] != 0) continue; part.Clear(); part.Add(t0); turn[t0] = 1; bool closed = true; for (int k = 0; k < part.Count; k++) { int t = part[k]; closed &= !rim[t] && count[t] == 3; for (int i = 0; i < count[t]; i++) { int o = Math.Abs(near[t * 3 + i]) - 1, w = near[t * 3 + i] > 0 ? turn[t] : -turn[t]; if (turn[o] == 0) { turn[o] = w; part.Add(o); } else closed &= turn[o] == w; } } if (!closed) continue;
                double room = 0; foreach (int t in part) { double V(int k, int i) => pos[tri[t * 3 + k] * 3 + i]; room += turn[t] * (V(0, 0) * (V(1, 1) * V(2, 2) - V(1, 2) * V(2, 1)) + V(0, 1) * (V(1, 2) * V(2, 0) - V(1, 0) * V(2, 2)) + V(0, 2) * (V(1, 0) * V(2, 1) - V(1, 1) * V(2, 0))); } int right = room >= 0 ? 1 : -1; foreach (int t in part) if (turn[t] != right) wrong++;
            }
            return wrong;
        }
        static int Inwards(Action<List<double>, List<double>, List<double>, List<int>, List<int>> make) { var pos = new List<double>(); var tri = new List<int>(); make(pos, new List<double>(), new List<double>(), tri, new List<int>()); return Inwards(pos, tri); }

        [Test]
        public void AHoleIsFound()
        {
            var pos = new List<double> { 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 1 }; Assert.AreEqual(0, Inwards(pos, new List<int> { 0, 2, 1, 0, 1, 3, 1, 2, 3, 0, 3, 2 })); Assert.AreEqual(1, Inwards(pos, new List<int> { 0, 2, 1, 0, 3, 1, 1, 2, 3, 0, 3, 2 })); Assert.AreEqual(4, Inwards(pos, new List<int> { 0, 1, 2, 0, 3, 1, 1, 3, 2, 0, 2, 3 })); Assert.AreEqual(0, Inwards(pos, new List<int> { 0, 2, 1, 0, 3, 1 }), "a sheet has no inside");
        }

        [Test]
        public void AnimalsAndThingsHaveNoHoles()
        {
            var names = Herds.Names.ToList(); Assert.Greater(names.Count, 800); foreach (string name in names) Assert.LessOrEqual(Inwards((p, n, c, t, r) => Herds.Shape(name, p, n, c, t)), 1, name);
        }

        [Test]
        public void BuildingsHaveNoHoles()
        {
            var pages = new Dictionary<string, (float[] p, float[] c)>(); foreach (var m in MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes) if (m.name.StartsWith("bld_") || m.name.StartsWith("wm_")) pages[m.name] = (m.pos, m.col); foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes)) pages[b.Type] = (b.Pos, b.Col);
            Assert.Greater(pages.Count, 30); foreach (var q in pages) Assert.AreEqual(0, Inwards((p, n, c, t, r) => Fittings.Strip(q.Key, q.Value.p, q.Value.c, r, p, n, c, t)), q.Key);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (Tumbledown.Has(b)) Assert.LessOrEqual(Inwards((p, n, c, t, r) => Tumbledown.Strip(b, r, p, n, c, t)), 8, b.Type + ", a ruin");
            foreach (string key in Mysteries.LIST.Select(m => m.Key)) foreach (Monuments.Of part in Enum.GetValues(typeof(Monuments.Of))) Assert.AreEqual(0, Inwards((p, n, c, t, r) => Monuments.Make(key, part, p, n, c, t)), key + part);
        }
    }
}
