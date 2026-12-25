using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U747: the parts of an animal flow together (Core/Skins)
    public class SkinsTests
    {
        const int S = 9;
        static void Ball(List<float> c, double x, double y, double z, double r, double red)
        {
            const int AROUND = 16, UP = 10; void At(int i, int j) { double a = Math.PI * 2 * i / AROUND, b = Math.PI * j / UP, nx = Math.Cos(a) * Math.Sin(b), ny = Math.Cos(b), nz = Math.Sin(a) * Math.Sin(b); foreach (double v in new[] { x + nx * r, y + ny * r, z + nz * r, nx, ny, nz, red, .5, .5 }) c.Add((float)v); }
            for (int j = 0; j < UP; j++) for (int i = 0; i < AROUND; i++) { if (j > 0) { At(i, j); At(i + 1, j); At(i, j + 1); } if (j + 1 < UP) { At(i + 1, j); At(i + 1, j + 1); At(i, j + 1); } }
        }
        static void Box(List<float> c, double[] o, double[] h, double red)
        {
            for (int f = 0; f < 6; f++) { int n = f / 2, u = (n + 1) % 3, v = (n + 2) % 3; double s = f % 2 == 0 ? 1 : -1; foreach (var (i, j) in s > 0 ? new[] { (-1, -1), (1, -1), (1, 1), (-1, -1), (1, 1), (-1, 1) } : new[] { (-1, -1), (1, 1), (1, -1), (-1, -1), (-1, 1), (1, 1) }) { var p = new double[S]; p[n] = o[n] + h[n] * s; p[u] = o[u] + h[u] * i; p[v] = o[v] + h[v] * j; p[3 + n] = s; p[6] = red; p[7] = p[8] = .5; foreach (double q in p) c.Add((float)q); } }
        }
        static (List<float>, List<int>) Skin(List<float> c, double skin) { var into = new List<float>(); var tri = new List<int>(); Curves.Shape(new List<float>(c), S, Rounding.LIVING, -1, into, tri, -1, skin); return (into, tri); }
        static double Far(List<float> c, int k, double x, double y, double z) => Math.Sqrt(Math.Pow(c[k * S] - x, 2) + Math.Pow(c[k * S + 1] - y, 2) + Math.Pow(c[k * S + 2] - z, 2));
        static void Whole(List<float> c, List<int> tri, string what)
        {
            foreach (int t in tri) Assert.IsTrue(t >= 0 && t < c.Count / S, what); foreach (float v in c) Assert.IsFalse(float.IsNaN(v), what); for (int k = 0; k < c.Count; k += S) Assert.AreEqual(1, Math.Sqrt(c[k + 3] * c[k + 3] + c[k + 4] * c[k + 4] + c[k + 5] * c[k + 5]), .02, what + ": light");
        }

        [Test]
        public void TwoBallsHaveOneSkin()
        {
            var c = new List<float>(); Ball(c, 0, 0, 0, .1, .2); Ball(c, .13, 0, 0, .07, .8); var (was, old) = Skin(c, 0); var (now, tri) = Skin(c, 1); Whole(now, tri, "two balls"); double Bend(List<float> m) { double most = 0; for (int k = 0; k < m.Count / S; k++) for (int o = 0; o < k; o++) if (Far(m, k, m[o * S], m[o * S + 1], m[o * S + 2]) < .012 && Seen(m, k) && Seen(m, o)) most = Math.Max(most, 1 - m[k * S + 3] * m[o * S + 3] - m[k * S + 4] * m[o * S + 4] - m[k * S + 5] * m[o * S + 5]); return most; }
            bool Seen(List<float> m, int k) => Far(m, k, 0, 0, 0) > .0985 && Far(m, k, .13, 0, 0) > .0685;
            Assert.Greater(Bend(was), .7, "the seam that was"); Assert.Less(Bend(now), .3, "the light runs over it"); bool between = false; for (int k = 0; k < now.Count / S; k++) { double r = now[k * S + 6]; Assert.IsTrue(r > .199 && r < .801); if (r > .4 && r < .6) between = true; } Assert.IsTrue(between, "the colours run into each other");
            // the far ends stay where they were, and what lies inside is gone
            Assert.AreEqual(-.1, Enumerable.Range(0, now.Count / S).Min(k => now[k * S]), 1e-4); Assert.AreEqual(.2, Enumerable.Range(0, now.Count / S).Max(k => now[k * S]), 1e-4); Assert.IsFalse(Enumerable.Range(0, now.Count / S).Any(k => Far(now, k, .13, 0, 0) < .02));
        }

        [Test]
        public void ApartTheyStayAsTheyAre()
        {
            var c = new List<float>(); Ball(c, 0, 0, 0, .1, .2); Ball(c, .19, 0, 0, .07, .8); var (was, old) = Skin(c, 0); var (now, tri) = Skin(c, 1); CollectionAssert.AreEqual(was, now); CollectionAssert.AreEqual(old, tri);
        }

        [Test]
        public void APatchKeepsItsColour()
        {
            var c = new List<float>(); Box(c, new[] { 0, .2, 0 }, new[] { .1, .09, .17 }, .9); Box(c, new[] { 0, .2, .05 }, new[] { .103, .05, .04 }, .1); var (now, tri) = Skin(c, 1); Whole(now, tri, "a cow"); for (int k = 0; k < now.Count / S; k++) Assert.IsTrue(now[k * S + 6] < .11 || now[k * S + 6] > .89);
        }

        [Test]
        public void ABoxOnTheBackIsAHump()
        {
            var c = new List<float>(); Box(c, new[] { 0, .2, 0 }, new[] { .1, .09, .17 }, .5); Box(c, new[] { 0, .305, .06 }, new[] { .085, .03, .065 }, .5); var (now, tri) = Skin(c, 1); Whole(now, tri, "a bear"); double top = 0; for (int k = 0; k < now.Count / S; k++) top = Math.Max(top, now[k * S + 1]); Assert.AreEqual(.341, top, .006);
            for (int t = 0; t < tri.Count; t += 3)                              // all one sees of it looks outward
            {
                int a = tri[t] * S, b = tri[t + 1] * S, d = tri[t + 2] * S; double ux = now[b] - now[a], uy = now[b + 1] - now[a + 1], uz = now[b + 2] - now[a + 2], vx = now[d] - now[a], vy = now[d + 1] - now[a + 1], vz = now[d + 2] - now[a + 2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx, l = Math.Sqrt(x * x + y * y + z * z);
                if (l > 1e-6 && now[a + 1] + now[b + 1] + now[d + 1] > .9) Assert.Greater((x * (now[a + 3] + now[b + 3] + now[d + 3]) + y * (now[a + 4] + now[b + 4] + now[d + 4]) + z * (now[a + 5] + now[b + 5] + now[d + 5])) / l, .5);
            }
        }

        [Test]
        public void OnlyAnimalsHaveASkin()
        {
            foreach (var type in new[] { "kry_rock", "hpy_nest", "tch_cloud", "sb_hull", "rs_bzr_table", "thistle_head", "lotus_petal" }) Assert.AreEqual(0, Skins.Of(type), type); foreach (var type in new[] { "cow", "fox", "rs_bis_body", "roe_doe", "hen" }) Assert.AreEqual(1, Skins.Of(type), type); Assert.Less(Skins.Of("sheep"), 1, "its wool has curls");
        }

        [Test]
        public void TheModelsStayLight()
        {
            int all = 0, plain = 0, n = 0; foreach (var m in BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes))
            {
                if (Skins.Of(m.Type) == 0 || m.N > 9000) continue; var c = new List<float>(); for (int t = 0; t + 2 < m.N; t += 3) { double ux = m.Pos[t * 3 + 3] - m.Pos[t * 3], uy = m.Pos[t * 3 + 4] - m.Pos[t * 3 + 1], uz = m.Pos[t * 3 + 5] - m.Pos[t * 3 + 2], vx = m.Pos[t * 3 + 6] - m.Pos[t * 3], vy = m.Pos[t * 3 + 7] - m.Pos[t * 3 + 1], vz = m.Pos[t * 3 + 8] - m.Pos[t * 3 + 2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx, l = Math.Max(1e-12, Math.Sqrt(x * x + y * y + z * z)); for (int k = t; k < t + 3; k++) { for (int i = 0; i < 3; i++) c.Add(m.Pos[k * 3 + i]); c.Add((float)(x / l)); c.Add((float)(y / l)); c.Add((float)(z / l)); for (int i = 0; i < 3; i++) c.Add(m.Col[k * 3 + i]); } }
                var p = new float[m.N * 3]; var q = new float[m.N * 3]; for (int k = 0; k < m.N; k++) for (int i = 0; i < 3; i++) { p[k * 3 + i] = c[k * S + i]; q[k * 3 + i] = c[k * S + 3 + i]; } Creases.Soften(p, q, Creases.LIVE); for (int k = 0; k < m.N; k++) for (int i = 0; i < 3; i++) c[k * S + 3 + i] = q[k * 3 + i];
                var (was, old) = Skin(c, 0); var (now, tri) = Skin(c, Skins.Of(m.Type)); foreach (int t in tri) Assert.IsTrue(t >= 0 && t < now.Count / S, m.Type); foreach (float v in now) Assert.IsFalse(float.IsNaN(v), m.Type); Assert.Less(tri.Count / 3, 10000, m.Type); all += tri.Count / 3; plain += old.Count / 3; n++;
                for (int i = 0; i < 3; i++) { double a = Enumerable.Range(0, was.Count / S).Max(k => was[k * S + i]), b = Enumerable.Range(0, now.Count / S).Max(k => now[k * S + i]), low = Enumerable.Range(0, was.Count / S).Min(k => was[k * S + i]); Assert.AreEqual(a, b, .02 + .12 * (a - low), m.Type + ": as large as it was"); }
            }
            Assert.Greater(n, 300); Assert.Less(all, 3 * plain);
        }

        static List<float> Model(BuildingMesh b)
        {
            var c = new List<float>(); var p = new double[9]; for (int k = 0; k + 2 < b.N; k += 3)
            {
                for (int i = 0; i < 3; i++) { b.World(k + i, out double x, out double y, out double z); p[i * 3] = x; p[i * 3 + 1] = y; p[i * 3 + 2] = z; } double ux = p[3] - p[0], uy = p[4] - p[1], uz = p[5] - p[2], vx = p[6] - p[0], vy = p[7] - p[1], vz = p[8] - p[2], nx = uy * vz - uz * vy, ny = uz * vx - ux * vz, nz = ux * vy - uy * vx, l = Math.Sqrt(nx * nx + ny * ny + nz * nz) + 1e-12;
                for (int i = 0; i < 3; i++) foreach (double v in new[] { p[i * 3], p[i * 3 + 1], p[i * 3 + 2], nx / l, ny / l, nz / l, b.Col[(k + i) * 3], b.Col[(k + i) * 3 + 1], b.Col[(k + i) * 3 + 2] }) c.Add((float)v);
            }
            return c;
        }

        // Step U758: the spots of spotted animals lie on the skin, as many as there were, round and seen from outside; what has none stays without
        [Test]
        public void SpotsLieFlatOnTheSkin()
        {
            var with = new List<string>(); foreach (var b in BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes))
            {
                double soft = Skins.Of(b.Type); if (soft <= 0) continue; var c = Model(b); var into = new List<float>(); var tri = new List<int>(); Curves.Shape(c, S, Rounding.Share(b.Type, true), -1, into, tri, -1, soft); int spots = 0;
                for (int t = 0; t + 2 < tri.Count; t++)          // a spot begins with a fan about its middle
                {
                    if (t % 3 != 0) continue; int m = tri[t]; bool fan = tri[t + 1] == m + 1 && tri[t + 2] == m + 2 && m + 36 < into.Count / S; if (!fan) continue; for (int k = 1; k <= 36 && fan; k++) for (int i = 6; i < 9; i++) if (into[(m + k) * S + i] != into[m * S + i]) fan = false; if (!fan || tri.Count(q => q == m) != 12) continue; spots++; for (int k = m; k <= m + 36; k++) Assert.AreEqual(1, Math.Sqrt(into[k * S + 3] * into[k * S + 3] + into[k * S + 4] * into[k * S + 4] + into[k * S + 5] * into[k * S + 5]), .02, b.Type + ": light");
                    for (int k = 1; k <= 12; k++) { double inner = Far(into, m + k, into[m * S], into[m * S + 1], into[m * S + 2]), outer = Far(into, m + 24 + k, into[m * S], into[m * S + 1], into[m * S + 2]); Assert.Greater(outer, inner, b.Type); }
                    double wide = Enumerable.Range(m + 25, 12).Max(k => Far(into, k, into[m * S], into[m * S + 1], into[m * S + 2])), up = Enumerable.Range(m, 37).Max(k => (into[k * S] - into[m * S]) * into[m * S + 3] + (into[k * S + 1] - into[m * S + 1]) * into[m * S + 4] + (into[k * S + 2] - into[m * S + 2]) * (double)into[m * S + 5]); Assert.Less(up, .35 * wide, b.Type + ": flat");
                    int a = tri[t] * S, d = tri[t + 1] * S, e = tri[t + 2] * S; double ux = into[d] - into[a], uy = into[d + 1] - into[a + 1], uz = into[d + 2] - into[a + 2], vx = into[e] - into[a], vy = into[e + 1] - into[a + 1], vz = into[e + 2] - into[a + 2]; Assert.Greater((uy * vz - uz * vy) * into[a + 3] + (uz * vx - ux * vz) * into[a + 4] + (ux * vy - uy * vx) * into[a + 5], 0, b.Type + ": seen from outside");
                }
                if (spots > 0) { with.Add(b.Type + ":" + spots); foreach (float v in into) Assert.IsFalse(float.IsNaN(v), b.Type); foreach (int q in tri) Assert.Less(q, into.Count / S); }
            }
            string all = string.Join(" ", with); foreach (string s in new[] { "roe_fawn:14", "jgr_body:16", "leo_body:24", "cht_body:11", "ltr_body:12", "gko_body:4", "chs_grouper:14", "rs_pik_body:14", "srv_body:9" }) Assert.IsTrue((all + " ").Contains(s + " "), s + " of " + all); foreach (string s in new[] { "zbr_head", "cow", "fox", "octopus" }) Assert.IsFalse(all.Contains(s + ":"), s); Assert.LessOrEqual(with.Count, 30, all);
        }
    }
}
