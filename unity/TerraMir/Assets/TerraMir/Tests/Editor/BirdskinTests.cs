// Step U1180: a bird's body, neck and head are of one skin (Core/Birdskin), its eyes lie on that skin, and the marks on its head keep their edges (Flesh, Sharpen).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class BirdskinTests
    {
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(); public int Count => P.Count / 3; }
        static Shape Of(string type) { var s = new Shape(); Assert.IsTrue(Herds.Shape(type, s.P, s.N, s.C, s.T), type); return s; }

        // the triangles that hang together with the most others
        static List<int> Largest(Shape s)
        {
            var root = Enumerable.Range(0, s.Count).ToArray(); int Find(int k) { while (root[k] != k) k = root[k] = root[root[k]]; return k; }
            var at = new Dictionary<(long, long, long), int>(); for (int k = 0; k < s.Count; k++) { var key = ((long)Math.Round(s.P[k * 3] * 1e7), (long)Math.Round(s.P[k * 3 + 1] * 1e7), (long)Math.Round(s.P[k * 3 + 2] * 1e7)); if (at.TryGetValue(key, out int q)) root[Find(k)] = Find(q); else at[key] = k; }      // (corners in one place are one)
            for (int t = 0; t < s.T.Count; t += 3) { root[Find(s.T[t])] = Find(s.T[t + 1]); root[Find(s.T[t + 1])] = Find(s.T[t + 2]); }
            var by = new Dictionary<int, List<int>>(); for (int t = 0; t < s.T.Count; t += 3) { int r = Find(s.T[t]); if (!by.TryGetValue(r, out var l)) by[r] = l = new List<int>(); l.Add(t); } return by.Values.OrderByDescending(l => l.Count).First();
        }

        [TestCase("sparrow")] [TestCase("jy_body")] [TestCase("gull")] [TestCase("bustard")] [TestCase("coot")] [TestCase("rs_og_parrot")] [TestCase("lvb_body")] [TestCase("olp_body")]
        [TestCase("hen")] [TestCase("rooster")] [TestCase("turkey")] [TestCase("duck")] [TestCase("rs_gs_goose")] [TestCase("swan")] [TestCase("heron")] [TestCase("stork")] [TestCase("peacock")] [TestCase("pheasant")]      // step U1183
        [TestCase("rhea")] [TestCase("cygnet")] [TestCase("duckling")] [TestCase("nh_chick")] [TestCase("krn_chick")] [TestCase("eid_duckling")] [TestCase("ggl_duckling")] [TestCase("ftn_chick")]      // step U1184
        public void HeadAndBodyAreOneSkin(string type)
        {
            var s = Of(type); var skin = Largest(s); double Lo(int i, IEnumerable<int> of) => of.Min(k => s.P[k * 3 + i]); double Hi(int i, IEnumerable<int> of) => of.Max(k => s.P[k * 3 + i]);
            var own = skin.SelectMany(t => new[] { s.T[t], s.T[t + 1], s.T[t + 2] }).Distinct().ToList(); var eyes = Enumerable.Range(0, s.Count).Where(k => s.C[k * 3] < .0125 && s.C[k * 3 + 1] < .0095 && s.C[k * 3 + 2] < .0085).ToList();
            Assert.Greater(eyes.Count, 0, type + " has eyes"); Assert.Greater(Hi(1, own), Hi(1, eyes), type + ": it goes over its eyes"); double off = new[] { 0, 2 }.Max(f => Math.Abs(Lo(f, eyes) + Hi(f, eyes) - Lo(f, own) - Hi(f, own)) / 2 / (Hi(f, own) - Lo(f, own))); Assert.Greater(off, .12, type + ": and far behind them");      // (some look along x)
            // closed: every edge is passed once each way (corners in one place are one)
            var place = new Dictionary<(long, long, long), int>(); int At(int k) { var key = ((long)Math.Round(s.P[k * 3] * 1e7), (long)Math.Round(s.P[k * 3 + 1] * 1e7), (long)Math.Round(s.P[k * 3 + 2] * 1e7)); if (!place.TryGetValue(key, out int q)) place[key] = q = k; return q; }
            var all = new HashSet<int>(own.Select(At)); var edges = new HashSet<(int, int)>(); for (int t = 0; t < s.T.Count; t += 3) if (all.Contains(At(s.T[t])) && all.Contains(At(s.T[t + 1])) && all.Contains(At(s.T[t + 2]))) for (int k = 0; k < 3; k++) edges.Add((At(s.T[t + k]), At(s.T[t + (k + 1) % 3])));
            foreach (var (a, b) in edges) Assert.IsTrue(edges.Contains((b, a)), type + ": a hole in its skin");
        }

        // step U1183: the breast of these is smooth, without a ruff of coarse feathers and without the edges of the spine's pieces
        [TestCase("rs_gs_goose", .02, .15)] [TestCase("swan", .02, .11)] [TestCase("stork", .02, .24)]
        public void NeckGrowsOutOfASmoothBreast(string type, double front, double top)
        {
            var s = Of(type); var skin = new HashSet<int>(Largest(s)); double ahead = Enumerable.Range(0, s.Count).Where(k => s.P[k * 3 + 1] < top).Max(k => s.P[k * 3 + 2]) - front; bool There(int t) => Enumerable.Range(0, 3).All(k => s.P[s.T[t + k] * 3 + 2] > ahead && s.P[s.T[t + k] * 3 + 1] < top && s.P[s.T[t + k] * 3 + 1] > .3 * top);
            int own = 0, other = 0; double worst = 1; for (int t = 0; t < s.T.Count; t += 3)
            {
                if (!There(t)) continue; if (!skin.Contains(t)) { other++; continue; } own++;
                for (int k = 0; k < 3; k++) { int a = s.T[t + k], b = s.T[t + (k + 1) % 3]; worst = Math.Min(worst, Enumerable.Range(0, 3).Sum(i => s.N[a * 3 + i] * s.N[b * 3 + i])); }
            }
            Assert.Greater(own, 20, type); Assert.LessOrEqual(other, type == "stork" ? 120 : 0, "feathers hang before its breast"); Assert.Greater(worst, .80, "it is smooth");
        }

        // step U1184: the necks of these turn on their own; the breast rises to the root of the neck (ahead, up: where it turns) and does not end before it in a bare ball
        [TestCase("ibs_body", 2, .100, .290, .042)] [TestCase("rs_crn_body", 2, .090, .400, .034)] [TestCase("peahen", 2, .052, .210, .046)] [TestCase("ost_body_m", 0, .170, .660, .075)] [TestCase("ost_body_f", 0, .170, .660, .075)]
        public void BreastRisesToTheNeck(string type, int along, double ahead, double up, double most)
        {
            var s = Of(type); var own = Largest(s).SelectMany(t => new[] { s.T[t], s.T[t + 1], s.T[t + 2] }).Distinct().ToList(); int top = own.Where(k => s.P[k * 3 + along] > .4 * ahead).OrderByDescending(k => s.P[k * 3 + 1]).First(); double front = own.Max(k => s.P[k * 3 + along]);
            Assert.Greater(s.P[top * 3 + 1], up, type + ": as high as the joint"); Assert.Less(Math.Abs(s.P[top * 3 + along] - ahead), .15 * up, type + ": and right there"); Assert.Less(front - ahead, most, type + ": nothing sticks out before it");
        }

        [Test]
        public void EyesLieOnTheSkin()
        {
            foreach (string type in new[] { "sparrow", "jy_body", "gull", "bustard", "coot", "rs_og_parrot", "lvb_body", "olp_body", "kkn_chick", "eid_duck", "krn_father", "tt_hen", "albatross", "goldfinch", "wagtail", "hen", "rooster", "turkey", "duck", "rs_gs_goose", "swan", "heron", "stork", "peacock", "pheasant", "rhea", "cygnet", "duckling", "nh_chick", "krn_chick", "eid_duckling", "ggl_duckling" })
            {
                var s = Of(type); int glint = -1; for (int k = 0; k < s.Count; k++) if (Math.Abs(s.C[k * 3] - s.C[k * 3 + 1]) < 1e-9 && s.C[k * 3] > .5 && Math.Abs(s.C[k * 3 + 2] / s.C[k * 3] - .88 / .90) < 1e-6 && (glint < 0 || s.P[k * 3] > s.P[glint * 3])) glint = k; Assert.GreaterOrEqual(glint, 0, type);
                double x = s.P[glint * 3] + 1e-5, y = s.P[glint * 3 + 1], z = s.P[glint * 3 + 2]; for (int t = 0; t < s.T.Count; t += 3)
                {
                    double[] A(int k) => new[] { s.P[s.T[t + k] * 3], s.P[s.T[t + k] * 3 + 1] - y, s.P[s.T[t + k] * 3 + 2] - z }; double[] a = A(0), b = A(1), c = A(2); double u = b[1] * c[2] - b[2] * c[1], v = c[1] * a[2] - c[2] * a[1], w = a[1] * b[2] - a[2] * b[1], all = u + v + w; if (Math.Abs(all) < 1e-12 || u / all < 0 || v / all < 0 || w / all < 0) continue;
                    Assert.Less((a[0] * u + b[0] * v + c[0] * w) / all, x + .0008, type + ": its eye is under its feathers");
                }
            }
        }

        // the stripe through a nuthatch's eye: where black meets white there are corners close together
        [Test]
        public void MarksKeepTheirEdges()
        {
            var s = Of("ppz_body"); var skin = Largest(s); double Bright(int k) => s.C[k * 3] + s.C[k * 3 + 1] + s.C[k * 3 + 2]; double sum = 0, rest = 0; int n = 0, m = 0;
            foreach (int t in skin) for (int k = 0; k < 3; k++) { int a = s.T[t + k], b = s.T[t + (k + 1) % 3]; double d = Math.Sqrt(Enumerable.Range(0, 3).Sum(i => Math.Pow(s.P[a * 3 + i] - s.P[b * 3 + i], 2))); if (Math.Abs(Bright(a) - Bright(b)) > .9) { sum += d; n++; } else { rest += d; m++; } }
            Assert.Greater(n, 10); Assert.Less(sum / n, .75 * rest / m);
        }

        // step U1181: how deep the hollow behind a bird's head is, in parts of its length: below the straight line from the crown to a place on its back
        static double Hollow(string name)
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Herds.Shape(name, p, n, c, t); double lo = 9, hi = -9, wide = 0; for (int k = 0; k < p.Count; k += 3) { lo = Math.Min(lo, p[k + 2]); hi = Math.Max(hi, p[k + 2]); wide = Math.Max(wide, Math.Abs(p[k])); }
            const int B = 60; var top = new double[B]; for (int k = 0; k < B; k++) top[k] = -9; double l = hi - lo; for (int i = 0; i < t.Count; i += 3) for (int a = 0; a <= 4; a++) for (int b = 0; a + b <= 4; b++)
            {
                double u = a / 4.0, v = b / 4.0, w = 1 - u - v, x = p[t[i] * 3] * u + p[t[i + 1] * 3] * v + p[t[i + 2] * 3] * w; if (Math.Abs(x) > .12 * wide) continue; double y = p[t[i] * 3 + 1] * u + p[t[i + 1] * 3 + 1] * v + p[t[i + 2] * 3 + 1] * w, z = p[t[i] * 3 + 2] * u + p[t[i + 1] * 3 + 2] * v + p[t[i + 2] * 3 + 2] * w; int at = Math.Min(B - 1, (int)((z - lo) / l * B)); top[at] = Math.Max(top[at], y);
            }
            int crown = 0; for (int k = 0; k < B; k++) if (top[k] > top[crown]) crown = k; double worst = 0; for (int back = 0; back < crown; back++) for (int z = back + 1; z < crown; z++) if (top[z] > -8 && top[back] > -8) worst = Math.Max(worst, (top[back] + (top[crown] - top[back]) * (z - back) / (crown - back) - top[z]) / l); return worst;
        }
        [TestCase("gr_body", .072), TestCase("rs_pg_rook", .072), TestCase("kestrel", .038), TestCase("gull", .036)]
        public void NoHollowBehindTheHead(string name, double most) => Assert.Less(Hollow(name), most);
    }
}
