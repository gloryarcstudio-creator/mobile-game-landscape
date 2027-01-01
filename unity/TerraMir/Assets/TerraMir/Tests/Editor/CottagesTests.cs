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
        internal sealed class House { public string Key; public float[] P, C, Uv; public bool[] Glass; public List<int> Rest = new List<int>(), Tri = new List<int>(); public List<double> Pos = new List<double>(), Nor = new List<double>(), Col = new List<double>(); public float[] New; public int Faces => Tri.Count / 3; }
        static Dictionary<string, House> all;
        static Dictionary<string, House> All() => all ??= Load(k => k.StartsWith("bld_house") ? k : null);
        // named: what a model of the file is called in the game, or null: it is not wanted
        internal static Dictionary<string, House> Load(Func<string, string> named)
        {
            var read = new Dictionary<string, House>(); using var rd = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("TerraMir/village455").bytes)); bool indexed = Encoding.ASCII.GetString(rd.ReadBytes(4)) == "V451"; int models = rd.ReadInt32();
            for (int k = 0; k < models; k++)
            {
                string key = Encoding.UTF8.GetString(rd.ReadBytes(rd.ReadInt32())); int n = rd.ReadInt32(), m = indexed ? rd.ReadInt32() : n; var v = new float[n][]; for (int j = 0; j < n; j++) { v[j] = new float[11]; for (int q = 0; q < 11; q++) v[j][q] = rd.ReadSingle(); } var at = new int[m]; for (int j = 0; j < m; j++) at[j] = indexed ? rd.ReadUInt16() : j; key = named(key); if (key == null) continue;
                var p = new List<float>(); var c = new List<float>(); var uv = new List<float>(); var glass = new List<bool>(); void Corner(double x, double y, double z, double r, double g, double b, double s, double t) { p.AddRange(new[] { (float)x, (float)y, (float)z }); foreach (double q in new[] { r, g, b }) c.Add((float)Evening.ToLinear(q)); uv.Add((float)s); uv.Add((float)t); }
                if (HutWindows.Is(key)) for (int j = 0; j + 2 < at.Length; j += 3) (at[j + 1], at[j + 2]) = (at[j + 2], at[j + 1]);      // Unity's triangles are turned the other way, and the windows of a hut ask its walls
                foreach (int j in at) { var q = v[j]; if (p.Count % 9 == 0) glass.Add(Evening.Glass(q[8], q[9], q[10])); Corner(q[0], q[1], q[2], q[8], q[9], q[10], q[6], q[7]); } if (Flues.Has(key)) foreach (var f in Flues.Build(key)) foreach (int e in new[] { 0, 1, 2, 0, 2, 3 }) { if (p.Count % 9 == 0) glass.Add(false); Corner(f.P[e][0], f.P[e][1], f.P[e][2], f.C[0], f.C[1], f.C[2], f.Uv[e][0], f.Uv[e][1]); }
                var h = new House { Key = key, P = p.ToArray(), C = c.ToArray(), Uv = uv.ToArray(), Glass = glass.ToArray() }; Cottages.Make(key, h.P, h.C, h.Rest, h.Pos, h.Nor, h.Col, h.Tri); h.New = h.Tri.SelectMany(i => new[] { (float)h.Pos[i * 3], (float)h.Pos[i * 3 + 1], (float)h.Pos[i * 3 + 2] }).ToArray(); read[key] = h;
            }
            return read;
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
            foreach (string key in Keys()) { if (key.EndsWith("v2")) continue; int bare = Bare(All()[key], out int seen); Assert.Greater(seen, 170, key); Assert.Less(bare, seen * .04, key + ": " + bare + " of " + seen + " places without a tile"); }
        }
        // places on the slopes of its roofs, and how many of them have no tile over them
        internal static int Bare(House h, out int seen)
        {
            seen = 0; int bare = 0; foreach (var q in Sculpt.Split(h.P, h.C)) foreach (var s in Cottages.Slopes(h.P, h.C, q))
                    {
                        if (s.Cloth || q.Mid(1) < .5 || s.Wide < .2 || q.Faces != 104 && q.Faces != 14 && q.Faces != 10) continue; for (int i = 1; i < 12; i++) for (int j = 1; j < 9; j++)
                            {
                                double u = (i + .7 * Sculpt.Dice(i, j) - .35) / 12, t = (j + .7 * Sculpt.Dice(j, i + 50) - .35) / 9; double[] a = new double[3], b = new double[3], p = new double[3]; for (int k = 0; k < 3; k++) { a[k] = s.A[k] + (s.C[k] - s.A[k]) * t; b[k] = s.B[k] + (s.D[k] - s.B[k]) * t; p[k] = a[k] + (b[k] - a[k]) * u + s.Up[k] * .20; }
                                double far = SwallowNest.Ray(h.New, p[0], p[1], p[2], -s.Up[0], -s.Up[1], -s.Up[2], .60); seen++; if (far < 0 || far > .1995) bare++;
                            }
                    }
            return bare;
        }

        // a brush still finds the colours of the wall and the roof, and paints the tiles and the boards with them
        [Test]
        public void TheyCanBePainted()
        {
            foreach (string key in Keys()) { var plan = Painted(All()[key], out int walls, out int roofs); Assert.GreaterOrEqual(plan.Wall, 0, key); Assert.GreaterOrEqual(plan.Roof, 0, key); Assert.AreEqual(key.EndsWith("v2"), plan.Trim, key); Assert.Greater(walls, 400, key + ": its boards"); Assert.Greater(roofs, key.EndsWith("v2") ? 600 : 6000, key + (key.EndsWith("v2") ? ": its shutters" : ": its tiles")); }
        }
        // what a brush would paint of its new parts
        internal static Paintwork.Plan Painted(House h, out int walls, out int roofs)
        {
            var rgb = new List<float>(); var tri = new List<int>(); var stuff = new List<Paintwork.Stuff>(); var area = new List<double>(); void Face(Func<int, double[]> at, Func<int, double[]> c, Paintwork.Stuff what)
                {
                    double[] p = at(0), q = at(1), r = at(2); double ux = q[0] - p[0], uy = q[1] - p[1], uz = q[2] - p[2], vx = r[0] - p[0], vy = r[1] - p[1], vz = r[2] - p[2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx; area.Add(Math.Sqrt(x * x + y * y + z * z) / 2); stuff.Add(what); for (int k = 0; k < 3; k++) { tri.Add(rgb.Count / 3); foreach (double v in c(k)) rgb.Add((float)Evening.ToSrgb(v)); }
                }
                for (int t = 0; t < h.Rest.Count; t += 3) { int o = t; double[] V(float[] from, int k) => new double[] { from[h.Rest[o + k] * 3], from[h.Rest[o + k] * 3 + 1], from[h.Rest[o + k] * 3 + 2] }; double u = 0, v = 0; for (int k = 0; k < 3; k++) { u += h.Uv[h.Rest[o + k] * 2] / 3; v += h.Uv[h.Rest[o + k] * 2 + 1] / 3; } Face(k => V(h.P, k), k => V(h.C, k), Paintwork.At(u, v)); }
                int first = rgb.Count / 3; for (int t = 0; t < h.Tri.Count; t += 3) { int o = t; double[] V(List<double> from, int k) => new[] { from[h.Tri[o + k] * 3], from[h.Tri[o + k] * 3 + 1], from[h.Tri[o + k] * 3 + 2] }; Face(k => V(h.Pos, k), k => V(h.Col, k), Paintwork.At(0, 0)); }
                var plan = Paintwork.Of(rgb, tri, stuff, area, true); walls = roofs = 0; for (int k = first; k < rgb.Count / 3; k++) { if (Paintwork.New(plan, k, 1, 0, out _, out _, out _)) walls++; else if (Paintwork.New(plan, k, 0, 1, out _, out _, out _)) roofs++; } return plan;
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

    // Step U1062: the town hall, the store, the bank at the port and the houses of the lumberjacks, gatherers and fishers, on their models (village455.bytes)
    public class WorkplacesTests
    {
        // step U1141 (Core/Planks): painted boards are of wood too
        [Test]
        public void FibresShowThroughThePaint()
        {
            foreach (var c in new[] { new[] { .04, .30, .31 }, new[] { .75, .09, .05 }, new[] { .85, .66, .10 } }) Assert.IsTrue(Planks.Painted(c), string.Join(" ", c)); foreach (var c in new[] { new[] { .30, .16, .07 }, new[] { .05, .048, .054 }, new[] { .30, .29, .27 }, new[] { .80, .735, .61 } }) Assert.IsFalse(Planks.Painted(c), "bare wood, iron, stone, marble " + string.Join(" ", c));
            foreach (string key in new[] { "bld_house_v0", "bld_house2_v1", "bld_house_forest1_v2" })
            {
                var h = CottagesTests.Load(k => k == key ? k : null)[key]; var pos = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Planks.Listen(); Cottages.Make(key, h.P, h.C, new List<int>(), pos, new List<double>(), col, tri); var coat = Planks.Grain(pos, 1); Assert.IsNotNull(coat, key);
                var kind = new int[pos.Count / 3]; var u = new double[kind.Length]; var v = new double[kind.Length]; for (int k = 0; k < coat.At.Count; k++) { int at = coat.At[k]; kind[at] = coat.Pale[k] ? 2 : 1; u[at] = coat.U[k]; v[at] = coat.V[k]; }
                int paint = kind.Count(k => k == 2), wood = kind.Count(k => k == 1), white = 0; Assert.Greater(paint, 800, key); Assert.Greater(wood, 300, key + ": the porch"); for (int k = 0; k < kind.Length; k++) if (kind[k] == 2 && col[k * 3 + 2] > .45 && col[k * 3] > .8) white++; Assert.Greater(white, 100, key + ": the trims");
                for (int t = 0; t < tri.Count; t += 3)
                {
                    int a = tri[t], b = tri[t + 1], c = tri[t + 2]; Assert.IsTrue(kind[a] == kind[b] && kind[a] == kind[c], key + ": a face is of one stuff"); if (kind[a] == 0) continue;
                    foreach (var (p, q) in new[] { (a, b), (b, c), (c, a) }) { double x = pos[p * 3] - pos[q * 3], y = pos[p * 3 + 1] - pos[q * 3 + 1], z = pos[p * 3 + 2] - pos[q * 3 + 2]; Assert.LessOrEqual(Math.Abs(u[p] - u[q]) * Cladding.STUFF[Cladding.BOARDS].Size, Math.Sqrt(x * x + y * y + z * z) * 1.05 + 1e-6, key + ": the grain is not drawn together"); Assert.LessOrEqual(Math.Abs(v[p] - v[q]), .2, key + ": it stays on its plank"); }
                }
            }
        }

        static readonly string[] KEYS = { "bld_hall", "bld_lumber", "bld_lumber2", "bld_gather", "bld_gather2", "bld_fisher", "bld_fisher2", "bld_store", "bld_store2", "bld_portbank", "bld_teahouse", "bld_teahouse2" };
        static Dictionary<string, CottagesTests.House> all; static CottagesTests.House Of(string key) => (all ??= CottagesTests.Load(k => k == "hall" ? "bld_hall" : Workplaces.Kind(k) != null ? k : null))[key];
        // how many corners of its new parts have this colour (linear), within reach
        static int Many(CottagesTests.House h, double r, double g, double b, double y0 = -9, double y1 = 9) { int n = 0; for (int k = 0; k < h.Pos.Count; k += 3) if (h.Pos[k + 1] >= y0 && h.Pos[k + 1] <= y1) { double s = h.Col[k + 1] / g; if (s > .5 && s < 1.4 && Math.Abs(h.Col[k] - r * s) < .012 && Math.Abs(h.Col[k + 2] - b * s) < .012) n++; } return n; }

        // step U1185: the boxes behind the hall were turned to the wall: their brackets stuck out of it by themselves, and the flowers were inside (counted: the yellow petals)
        [Test]
        public void FlowersOfTheHallLookOutOnBothSides()
        {
            // (as the game does it: the windows of its back wall are copies of one of its own)
            var h = Of("bld_hall"); var p = h.P.ToList(); var c = h.C.ToList(); foreach (var w in Backs.Find(h.P, h.Glass, Backs.Of(h.P, h.Glass))) foreach (int k in w.Corners) { p.AddRange(Backs.Set(w, h.P[k * 3], h.P[k * 3 + 1], h.P[k * 3 + 2]).Select(v => (float)v)); for (int i = 0; i < 3; i++) c.Add(h.C[k * 3 + i]); }
            var pos = new List<double>(); var col = new List<double>(); Cottages.Make("bld_hall", p, c, new List<int>(), pos, new List<double>(), col, new List<int>()); double back = 0, front = 0; int nb = 0, nf = 0;
            for (int k = 0; k < pos.Count / 3; k++) { double r = col[k * 3], g = col[k * 3 + 1], b = col[k * 3 + 2], y = pos[k * 3 + 1], z = pos[k * 3 + 2]; if (r < .6 || g < .60 * r || g > .72 * r || b > .1 * r || y < .40 || y > .62 || Math.Abs(z) < .33) continue; if (z < 0) { back += z; nb++; } else { front += z; nf++; } }
            Assert.Greater(Math.Min(nb, nf), 20, $"{nb} behind, {nf} before"); Assert.Less(back / nb, -.56 - .010, "behind"); Assert.Greater(front / nf, .36 + .010, "before");
        }

        [Test]
        public void EveryWorkplace()
        {
            Assert.IsNull(Workplaces.Kind("hall")); Assert.IsNull(Workplaces.Kind("bld_pier")); Assert.AreEqual("store", Workplaces.Kind("bld_store2")); foreach (string key in KEYS)
            {
                var h = Of(key); Assert.IsTrue(Cottages.Is(key), key); Assert.IsTrue(Fittings.Own(key), key); int n = h.Pos.Count / 3; Assert.AreEqual(h.Pos.Count, h.Nor.Count, key); Assert.AreEqual(h.Pos.Count, h.Col.Count, key); Assert.IsTrue(h.Tri.All(i => i >= 0 && i < n), key); Assert.IsFalse(h.Pos.Concat(h.Nor).Concat(h.Col).Any(double.IsNaN), key); Assert.That(h.Faces, Is.InRange(4000, 17500), key);
                for (int i = 0; i < 3; i++) { double At(IEnumerable<float> p, bool top) { var q = p.Where((v, k) => k % 3 == i); return top ? q.Max() : q.Min(); } double over = i != 1 ? .06 : key == "bld_hall" ? .38 : .12; Assert.Greater(At(h.New, false), At(h.P, false) - .06, key + i); Assert.Less(At(h.New, true), At(h.P, true) + over, key + i); }
                var stay = new HashSet<int>(h.Rest); for (int t = 0; t < h.Glass.Length; t++) if (h.Glass[t] && h.P[t * 9 + 1] < 1.15) for (int k = 0; k < 3; k++) Assert.IsTrue(stay.Contains(t * 3 + k), key + $": its glass at {h.P[t * 9]:0.00} {h.P[t * 9 + 1]:0.00} {h.P[t * 9 + 2]:0.00}, colour {Cottages.Rgb(h.C[t * 9], h.C[t * 9 + 1], h.C[t * 9 + 2]):x6}");
            }
        }

        [Test]
        public void TilesCoverTheirRoofs() { foreach (string key in KEYS) { int bare = CottagesTests.Bare(Of(key), out int seen); Assert.Greater(seen, 100, key); Assert.Less(bare, seen * .04, key + ": " + bare + " of " + seen + " places without a tile"); } }

        [Test]
        public void TheyCanBePainted()
        {
            foreach (string key in KEYS) { var plan = CottagesTests.Painted(Of(key), out int walls, out int roofs); Assert.GreaterOrEqual(plan.Wall, 0, key); Assert.GreaterOrEqual(plan.Roof, 0, key); Assert.IsFalse(plan.Trim, key); Assert.Greater(walls, 200, key + ": its boards"); Assert.Greater(roofs, 2000, key + ": its tiles"); }
        }

        // from the steps to the door nothing stands in the way (above the nets one ducks under)
        [Test]
        public void TheWayToTheDoorIsFree()
        {
            foreach (string key in KEYS)
            {
                if (key.Contains("store") || key.Contains("portbank") || key.Contains("teahouse")) continue; var h = Of(key); double turn = Workplaces.Turn(Workplaces.Kind(key)), cos = Math.Cos(turn), sin = Math.Sin(turn); double[] door = null; foreach (var q in Sculpt.Split(h.P, h.C)) if (q.Faces == 12 && Cottages.Rgb(q.Col[0], q.Col[1], q.Col[2]) == 0x9A6948) door = new[] { q.Mid(0) * cos - q.Mid(2) * sin, q.Lo[1], q.Mid(0) * sin + q.Mid(2) * cos }; Assert.IsNotNull(door, key);
                foreach (double aside in new[] { -.05, 0, .05 }) foreach (double up in new[] { .06, .14, .22 }) { double x = door[0] + aside, z = .74; double free = z - door[2] - .05, far = SwallowNest.Ray(h.New, x * cos + z * sin, door[1] + up, z * cos - x * sin, -sin, 0, -cos, free); Assert.Less(far, 0, key + ": something in the way after " + far + " of " + free); }
            }
        }

        // the clock looks to three sides, over the ridge of the hall's roof; the cock stands above the tower
        [Test]
        public void TheHallHasItsClock()
        {
            var h = Of("bld_hall"); double turn = Workplaces.Turn("hall"), cos = Math.Cos(turn), sin = Math.Sin(turn), x = .344, z = -.252; foreach (var g in new[] { (0.0, 1.0), (1.0, 0.0), (0.0, -1.0) }) foreach (double aside in new[] { -.05, .05 }) foreach (double up in new[] { -.08, .08 })
                    {
                        double px = x + g.Item1 * .7 + g.Item2 * aside, pz = z + g.Item2 * .7 + g.Item1 * aside, dx = -g.Item1, dz = -g.Item2, far = SwallowNest.Ray(h.New, px * cos + pz * sin, 1.385 + up, pz * cos - px * sin, dx * cos + dz * sin, 0, dz * cos - dx * sin, 1); Assert.AreEqual(.7 - .206 - .021, far, .012, g + " " + aside + " " + up);
                    }
            Assert.Greater(Many(h, .86, .55, .12, 2.05), 0, "the cock"); Assert.Greater(h.New.Where((v, k) => k % 3 == 1).Max(), 2.2);
        }

        // each has the things of its trade: apples and berries, split logs, a net with corks, crates, a coin on the bank's door
        [Test]
        public void EachHasItsTrade()
        {
            foreach (string key in new[] { "bld_fisher", "bld_fisher2" }) { Assert.Greater(Many(Of(key), .600, .500, .300), 500, key + ": the net"); Assert.Greater(Many(Of(key), .840, .240, .060), 100, key + ": its corks"); }
            foreach (string key in new[] { "bld_gather", "bld_gather2" }) { int red = 0; var h = Of(key); for (int k = 0; k < h.Pos.Count; k += 3) if (h.Pos[k + 1] < .35 && h.Col[k] > .2 && h.Col[k + 1] < h.Col[k] * .35 && h.Col[k + 2] < h.Col[k] * .35) red++; Assert.Greater(red, 400, key + ": its fruit"); }
            foreach (string key in new[] { "bld_lumber", "bld_lumber2" }) Assert.Greater(Many(Of(key), .680, .450, .210, 0, .34), 200, key + ": the ends of its logs"); Assert.Greater(Of("bld_store2").Faces, Of("bld_store").Faces - 3000);
        }

        // the market keeps its awning, its counters are boarded; what Core/Fittings drew before (fruit on the counters, tables of the tea house) is still there
        [Test]
        public void TheMarketAndTheTeaHouse()
        {
            foreach (string key in new[] { "bld_market", "bld_market2" })
            {
                var h = Of(key); Assert.IsTrue(Fittings.Own(key), key); Assert.That(h.Faces, Is.InRange(4000, 27000), key); Assert.IsFalse(h.Pos.Concat(h.Nor).Concat(h.Col).Any(double.IsNaN), key); Assert.AreEqual(h.Rest.Count, h.Rest.Distinct().Count(), key); Assert.AreEqual(0, h.Rest.Count % 3, key);
                Assert.Greater(Many(h, Evening.ToLinear(0xED / 255.0), Evening.ToLinear(0x72 / 255.0), Evening.ToLinear(0x56 / 255.0), .85, 1.25), 100, key + ": the red stripes of its awning");
                Assert.Greater(Many(h, .900, .330, .040, .3, 1.1), 7, key + ": the carrot of its sign"); double top = 0; for (int k = 0; k < h.Pos.Count; k += 3) if (Math.Abs(h.Pos[k + 1] - .49) < .02 && Math.Abs(h.Pos[k]) < .6) top = Math.Max(top, h.Pos[k + 1]); Assert.Greater(top, .47, key + ": the top of its counter");
            }
            foreach (string key in new[] { "bld_teahouse", "bld_teahouse2" }) { var h = Of(key); int high = 0; for (int k = 0; k < h.Pos.Count; k += 3) if (h.Pos[k] > .15 && h.Pos[k + 1] > .78 && h.Pos[k + 1] < 1.2) high++; Assert.Greater(high, 300, key + ": its parasol"); }
        }

        // the awnings (Core/Awnings): cloth everywhere where the old sheet was, close to it, seen from above and from below; every stripe has its colour; a ribbon hangs at the edge; the cloth wears its picture
        [Test]
        public void TheAwningsAreOfCloth()
        {
            foreach (var (key, faces, many) in new[] { ("bld_market", 49, 1), ("bld_market2", 49, 1), ("bld_teahouse2", 49, 1), ("bld_store2", 49, 1), ("bld_songcourt", 126, 1), ("bld_ringyard2", 126, 1), ("bld_feastgrove", 126, 1), ("bld_dyefair", 126, 2) })
            {
                var h = CottagesTests.Load(k => k == key ? k : null)[key]; string kind = Workplaces.Kind(key); double turn = kind != null ? Workplaces.Turn(kind) : 0, cos = Math.Cos(turn), sin = Math.Sin(turn); var own = new float[h.P.Length]; for (int k = 0; k < own.Length; k += 3) { own[k] = (float)(h.P[k] * cos - h.P[k + 2] * sin); own[k + 1] = h.P[k + 1]; own[k + 2] = (float)(h.P[k] * sin + h.P[k + 2] * cos); }
                int found = 0; foreach (var q in Sculpt.Split(own, h.C)) if (q.Faces == faces)
                    {
                        found++; var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Hamlets.Listen(); Assert.IsTrue(Herds.Sailcloth(new Sculpt(pos, nor, col, tri), own, h.C, q, 3), key); var laid = Hamlets.Laid(pos); Assert.Greater(laid.Count, 400, key); foreach (var (_, u, v) in laid) Assert.AreEqual(Paintwork.Stuff.Cloth, Paintwork.At(u, v), key); Assert.That(tri.Count / 3, Is.InRange(700, 3200), key); Assert.IsFalse(pos.Concat(nor).Concat(col).Any(double.IsNaN), key);
                        var made = tri.SelectMany(i => new[] { (float)pos[i * 3], (float)pos[i * 3 + 1], (float)pos[i * 3 + 2] }).ToArray(); var old = q.At.Where((k, i) => true).SelectMany(k => new[] { own[k * 3], own[k * 3 + 1], own[k * 3 + 2] }).ToArray(); int seen = 0, bare = 0;
                        for (int i = 1; i < 20; i++) for (int j = 1; j < 10; j++) { double x = q.Lo[0] + 2 * q.Half(0) * i / 20, z = q.Lo[2] + 2 * q.Half(2) * j / 10, was = Down(old, x, z); if (was < 0) continue; seen++; double now = Down(made, x, z); if (now < 0 || Math.Abs(now - was) > .06) bare++; } Assert.Greater(seen, 100, key); Assert.Less(bare, seen * .10, key + ": " + bare + " of " + seen + " places without cloth");
                    }
                Assert.AreEqual(many, found, key);
            }
        }
        // how far under a height of 2 a ray from above meets it; less than 0: nowhere; both ways round
        static double Down(float[] of, double x, double z) { double a = SwallowNest.Ray(of, x, 2, z, 0, -1, 0, 2.2); if (a >= 0) return a; var w = new float[of.Length]; for (int k = 0; k < of.Length / 3; k++) { int from = k % 3 == 0 ? k : k % 3 == 1 ? k + 1 : k - 1; for (int i = 0; i < 3; i++) w[k * 3 + i] = of[from * 3 + i]; } return SwallowNest.Ray(w, x, 2, z, 0, -1, 0, 2.2); }

        // the festival grounds: the stage, benches and counters are put together out of boards as high as they were
        [Test]
        public void TheFestivalGroundsAreOfBoards()
        {
            foreach (string kind in new[] { "songcourt", "feastgrove", "dyefair", "ringyard" }) foreach (string level in new[] { "", "2" })
            {
                string key = "bld_" + kind + level; var h = CottagesTests.Load(k => k == key ? k : null)[key]; var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Fittings.Strip(key, h.P, h.C, rest, pos, nor, col, tri), key);
                var stay = new HashSet<int>(rest); int boards = 0; var left = Sculpt.Split(rest.SelectMany(k => new[] { h.P[k * 3], h.P[k * 3 + 1], h.P[k * 3 + 2] }).ToArray(), rest.SelectMany(k => new[] { h.C[k * 3], h.C[k * 3 + 1], h.C[k * 3 + 2] }).ToArray()); foreach (var q in left) if (q.Faces == 12) Assert.AreNotEqual(0xAE7954, Cottages.Rgb(q.Col[0], q.Col[1], q.Col[2]), key + ": a box that stayed");
                foreach (var q in Sculpt.Split(h.P, h.C)) if (q.Faces == 12 && Cottages.Rgb(q.Col[0], q.Col[1], q.Col[2]) == 0xAE7954) { boards++; double top = -9; for (int k = 0; k < pos.Count; k += 3) if (Math.Abs(pos[k] - q.Mid(0)) < q.Half(0) && Math.Abs(pos[k + 2] - q.Mid(2)) < q.Half(2) && Math.Abs(pos[k + 1] - q.Hi[1]) < .004) top = Math.Max(top, pos[k + 1]); Assert.Greater(top, q.Hi[1] - .003, key + $": the board at {q.Mid(0):0.00} {q.Mid(2):0.00}"); }
                Assert.AreEqual(kind == "songcourt" ? 7 : kind == "ringyard" ? 0 : 2, boards, key);
            }
        }
    }

    // Step U1064 (Core/Hamlets): the houses of the neighbours' three villages.
    public class HamletsTests
    {
        static readonly string[] HILLS = { "pass_small", "pass_large", "pass_hall", "snow_small", "snow_large", "snow_hall" }, HUTS = { "palm_small", "palm_large", "palm_hall" };
        static Dictionary<string, CottagesTests.House> all; static CottagesTests.House Of(string key) => (all ??= CottagesTests.Load(k => Hamlets.Of(k) != null ? k : null))[key];
        // its new corners in this place that have this colour (linear), lighter or darker
        static int Many(string key, double r, double g, double b, Func<double, double, double, bool> where = null) { var h = Of(key); int n = 0; for (int k = 0; k < h.Pos.Count; k += 3) if (where == null || where(h.Pos[k], h.Pos[k + 1], h.Pos[k + 2])) { double s = h.Col[k + 1] / g; if (s > .5 && s < 1.4 && Math.Abs(h.Col[k] - r * s) < .012 && Math.Abs(h.Col[k + 2] - b * s) < .012) n++; } return n; }

        [Test]
        public void EveryHouseOfTheThreeVillages()
        {
            Assert.AreEqual("pass", Hamlets.Of("bld_pass_large")); Assert.AreEqual("palm", Hamlets.Of("palm_hall")); Assert.IsNull(Hamlets.Of("bld_house_v0")); Assert.IsNull(Hamlets.Of("palmTree")); Assert.IsNull(Hamlets.Of(null)); Assert.IsTrue(Hamlets.Hall("snow_hall")); Assert.IsFalse(Hamlets.Hall("bld_hall"));
            foreach (string key in HILLS.Concat(HUTS))
            {
                var h = Of(key); Assert.IsTrue(Cottages.Is(key) && Cottages.Is("bld_" + key) && Fittings.Own("bld_" + key), key); int n = h.Pos.Count / 3; Assert.AreEqual(h.Pos.Count, h.Nor.Count, key); Assert.AreEqual(h.Pos.Count, h.Col.Count, key); Assert.IsTrue(h.Tri.All(i => i >= 0 && i < n), key); Assert.IsFalse(h.Pos.Concat(h.Nor).Concat(h.Col).Any(double.IsNaN), key); Assert.That(h.Faces, Is.InRange(4000, 15500), key); Assert.AreEqual(h.Rest.Count, h.Rest.Distinct().Count(), key);
                for (int i = 0; i < 3; i++) { double At(IEnumerable<float> p, bool top) { var q = p.Where((v, k) => k % 3 == i); return top ? q.Max() : q.Min(); } Assert.Greater(At(h.New, false), At(h.P, false) - .07, key + i); Assert.Less(At(h.New, true), At(h.P, true) + (i != 1 ? .07 : Hamlets.Hall(key) ? .36 : .14), key + i); }
                var stay = new HashSet<int>(h.Rest); for (int t = 0; t < h.Glass.Length; t++) if (h.Glass[t]) for (int k = 0; k < 3; k++) Assert.IsTrue(stay.Contains(t * 3 + k), key + ": its glass");
            }
        }

        // tiles in the mountains and in the snow; bundles of straw, whose places in the picture are those of the old roof, on the huts
        [Test]
        public void TheirRoofsAreCovered()
        {
            foreach (string key in HILLS) { int none = CottagesTests.Bare(Of(key), out int seen); Assert.Greater(seen, 170, key); Assert.Less(none, seen * .04, key + ": " + none + " of " + seen + " places without a tile"); }
            foreach (string key in HUTS)
            {
                var h = Of(key); double up = key == "palm_small" ? 0 : .10; double[] r = { .790, .550, .260, .100 }, y = { .790, .930, 1.230, 1.364 }; int none = 0, seen = 0; for (int k = 0; k < 3; k++) for (int i = 0; i < 9; i++) for (int j = 0; j < 23; j++)
                        {
                            double t = (i + .5) / 9, w = 2 * Math.PI * (j + .3 * Sculpt.Dice(i, k)) / 23, at = r[k] + (r[k + 1] - r[k]) * t, high = y[k] + (y[k + 1] - y[k]) * t + up, dr = r[k + 1] - r[k], dy = y[k + 1] - y[k], l = Math.Sqrt(dr * dr + dy * dy), nr = dy / l, ny = -dr / l; seen++;
                            double far = SwallowNest.Ray(h.New, Math.Sin(w) * (at + nr * .2), high + ny * .2, -.11 + Math.Cos(w) * (at + nr * .2), -Math.Sin(w) * nr, -ny, -Math.Cos(w) * nr, .3); if (far < 0 || far > .1985) none++;
                        }
                Assert.Less(none, seen * .03, key + ": " + none + " of " + seen + " places without straw");
                var pos = new List<double>(); Hamlets.Listen(); Cottages.Make(key, h.P, h.C, new List<int>(), pos, new List<double>(), new List<double>(), new List<int>()); var laid = Hamlets.Laid(pos); Assert.Greater(laid.Count, 3000, key); foreach (var (corner, u, v) in laid) { Assert.IsTrue(corner >= 0 && corner < pos.Count / 3); Assert.AreEqual(Paintwork.Stuff.Roof, Paintwork.At(u, v), key + " " + u + " " + v); } Assert.AreEqual(0, Hamlets.Laid(pos).Count);
            }
        }

        [Test]
        public void TheSettlersPaintTheirs()
        {
            foreach (string key in HILLS.Concat(HUTS)) { if (Hamlets.Hall(key)) continue; var plan = CottagesTests.Painted(Of(key), out int walls, out int roofs); Assert.GreaterOrEqual(plan.Wall, 0, key); Assert.GreaterOrEqual(plan.Roof, 0, key); Assert.IsFalse(plan.Trim, key); Assert.Greater(walls, 300, key + ": its walls"); Assert.Greater(roofs, 2500, key + ": its roof"); }
        }

        // nothing hangs before a window, nothing stands before the door
        [Test]
        public void WindowsAndDoors()
        {
            foreach (string key in HILLS)
            {
                var h = Of(key); var glass = new List<float>(); for (int t = 0; t < h.Glass.Length; t++) if (h.Glass[t]) for (int q = 0; q < 9; q++) glass.Add(h.P[t * 9 + q]); var panes = OwnHouse.Glass(glass.ToArray()); Assert.GreaterOrEqual(panes.Count, 1, key);
                foreach (var g in panes) foreach (double aside in new[] { -.5, .5 }) { double x = g[0] + g[4] * g[5] * aside, z = g[2] - g[3] * g[5] * aside, far = SwallowNest.Ray(h.New, x + g[3] * .10, g[1] + g[6] * .45, z + g[4] * .10, -g[3], 0, -g[4], .095); Assert.IsTrue(far < 0 || far >= .094, key + ": something hangs before a window, " + far); }
            }
            foreach (string key in HUTS) foreach (double d in HutWindows.WALLS) foreach (double aside in new[] { -.03, .03 })
                    {
                        double a = d * Math.PI / 180, nx = Math.Sin(a), nz = Math.Cos(a), y = HutWindows.LEVEL - .035, wall = HutWindows.Out(Turned(Of(key).P), nx, nz, y); Assert.IsFalse(double.IsNaN(wall), key); double o = wall + .05, far = SwallowNest.Ray(Of(key).New, nx * o + nz * aside, y, HutWindows.MIDDLE + nz * o - nx * aside, -nx, 0, -nz, .09); Assert.AreEqual(.046, far, .003, key + ": the glass of the window at " + d);
                    }
            foreach (string key in HILLS.Concat(HUTS))
            {
                var h = Of(key); double[] door = null; foreach (var q in Sculpt.Split(h.P, h.C)) if (q.Faces == 12 && Cottages.Rgb(q.Col[0], q.Col[1], q.Col[2]) == 0x9A6948) door = new[] { q.Mid(0), q.Lo[1], q.Mid(2) }; Assert.IsNotNull(door, key);
                foreach (double aside in new[] { -.05, 0, .05 }) foreach (double up in new[] { .06, .14, .22, .30 }) { double free = .74 - door[2] - .05, far = SwallowNest.Ray(h.New, door[0] + aside, door[1] + up, .74, 0, 0, -1, free); Assert.Less(far, 0, key + ": something in the way after " + far + " of " + free); }
            }
        }
        static float[] Turned(float[] p) { var w = new float[p.Length]; for (int k = 0; k < p.Length / 3; k++) { int from = k % 3 == 0 ? k : k % 3 == 1 ? k + 1 : k - 1; for (int i = 0; i < 3; i++) w[k * 3 + i] = p[from * 3 + i]; } return w; }

        // each village in its way: the ends of the logs at the corners, skis, poles of bamboo; bells in the towers of the halls, whose openings are not behind the roof
        [Test]
        public void EachVillageInItsWay()
        {
            foreach (string key in HILLS)
            {
                bool pass = key.StartsWith("pass"); int ends = Many(key, .660, .440, .220, (x, y, z) => Math.Abs(x) > .53 && y > .15), skis = Many(key, .620, .110, .060, (x, y, z) => x > .35 && x < .50 && z > .37); if (pass) Assert.AreEqual(0, skis, key); else Assert.Greater(skis, 30, key); if (!pass) Assert.AreEqual(0, ends, key);
                double beyond = 0; var h = Of(key); for (int k = 0; k < h.Pos.Count; k += 3) if (h.Pos[k + 1] > .25 && h.Pos[k + 1] < .5) beyond = Math.Max(beyond, Math.Abs(h.Pos[k])); if (pass) Assert.That(beyond, Is.InRange(.54, .60), key + ": the ends of its logs"); else Assert.Less(beyond, .57, key);
                if (!Hamlets.Hall(key)) continue; int seen = 0; foreach (double x in new[] { .34, .37, .40 }) { double far = SwallowNest.Ray(h.New.Concat(h.Rest.SelectMany(k => new[] { h.P[k * 3], h.P[k * 3 + 1], h.P[k * 3 + 2] })).ToArray(), x, 1.29, .60, 0, 0, -1, .60); if (far > .45 && far < .58) seen++; } Assert.AreEqual(3, seen, key + ": its bell from before the house");
            }
            foreach (string key in HUTS) Assert.Greater(Many(key, .640, .430, .170), 400, key + ": its bamboo");
        }
    }
}
