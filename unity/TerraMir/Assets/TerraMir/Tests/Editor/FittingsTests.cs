using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U776: telescope, ladder, saw, scarecrow, lamp room, oven
    public class FittingsTests
    {
        static Dictionary<string, (float[] p, float[] c)> all;
        static (float[] p, float[] c) Of(string type)
        {
            if (all == null) { all = new Dictionary<string, (float[], float[])>(); foreach (var m in MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes) if (m.name.StartsWith("bld_") || m.name.StartsWith("wm_")) all[m.name] = (m.pos, m.col); foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes)) all[b.Type] = (b.Pos, b.Col); } return all[type];
        }

        // how many corners give way: a telescope and three legs, a board, a saw, a head and a hat; the lighthouse and the bakery only get more
        [TestCase("bld_explorer", (32 + 3 * 12 + 12 + 9) * 3)]
        [TestCase("tower", (2 + 15) * 12 * 3)]      // step U1043: all but the footing and the door
        [TestCase("mill", 0)]
        [TestCase("wm_sails", 1248)]
        [TestCase("blades", 180)]
        [TestCase("bld_shipyard", (2 * 12 + 6 * 12 + 3 * 80 + 2 * 32 + 100 + 3 * 28 + 204) * 3)]      // the flag; from step U993 the ship, the casks, the rope; U998 the logs; U1053 the roof, the gate and the crane
        [TestCase("bld_sawmill", (88 + 6 * 12) * 3)]
        [TestCase("bld_sawmill2", (88 + 6 * 12 + 3 * 12 + 24) * 3)]      // step U1131: the pole, its flag, the post of the lamp and its roof
        [TestCase("bld_farm", (20 + 18 + 5 * 12) * 3)]           // step U1055: the bed and its posts
        [TestCase("bld_farm2", (20 + 18 + 5 * 12 + 3 * 12 + 24 + 56) * 3)]      // the pole with its pennant, the shed, the stack
        [TestCase("light", 0)]
        [TestCase("bld_bakery", (10 * 12 + 80 + 3 * 20 - 3 * 12) * 3)]             // step U780: its loaves
        [TestCase("bld_weaver", (14 * 12 + 2 * 32 - 2 * 12) * 3)]
        [TestCase("bld_tools", (15 * 12 - 12 + 32 + 48 - 12) * 3)]
        [TestCase("bld_museum", (80 + 20 + 9 * 12 + 4 * 32 + 132 + 24 - 12) * 3)]      // step U1042: all but its walls, platform, door and windows
        [TestCase("garden", (12 + 4 * 12 + 80 + 2 * 20) * 3)]
        [TestCase("bld_carpenter", (19 - 3) * 12 * 3)]
        [TestCase("obs", (210 + 32 + 5 * 12) * 3)]                    // steps U785, U1044: its walls, the ring on them, the door and the lamp stay
        [TestCase("pavil", (12 + 24 + 48 + 6 * 24) * 3)]
        [TestCase("oldq", 12 * 12 * 3)]
        [TestCase("bld_quarry", 5 * 12 * 3)]
        [TestCase("bld_quarry2", (5 * 12 + 3 * 12 + 24) * 3)]
        [TestCase("lodge", (12 * 80 + 808) * 3)]                     // step U1051: roofs, porch, chimney, shed, stump and tower are built anew (Core/Rangers)
        public void TheOldPartsGiveWayToTheNew(string type, int gone)
        {
            var (p, c) = Of(type); var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Fittings.Strip(type, p, c, rest, pos, nor, col, tri), type);
            Assert.AreEqual(gone, p.Length / 3 - rest.Count, type); Assert.AreEqual(pos.Count, nor.Count); Assert.AreEqual(pos.Count, col.Count); Assert.Less(tri.Count / 3, type == "bld_shipyard" ? 31000 : type == "bld_sawmill2" ? 18500 : type == "bld_quarry2" ? 13000 : Workshops.Roof(type) >= 0 || new[] { "garden", "tower", "mill", "light", "obs", "pavil", "oldq", "bld_farm", "bld_farm2" }.Contains(type) ? 17500 : type == "manor" || type == "terem" || type == "lodge" ? 27500 : type.StartsWith("bld_quarry") ? 8300 : type == "bld_explorer" ? 13500 : 2300, type);   // step U1040: the workshops have roofs laid tile by tile
            foreach (int k in tri) Assert.IsTrue(k >= 0 && k < pos.Count / 3); foreach (double v in pos) Assert.IsFalse(double.IsNaN(v)); foreach (double v in col) Assert.IsTrue(v >= 0 && v <= 1);
            for (int k = 0; k < pos.Count; k += 3) { if (type == "wm_sails" || type == "blades") { Assert.Less(Math.Sqrt(pos[k] * pos[k] + pos[k + 1] * pos[k + 1]), type == "blades" ? 1.05 : 1.45); Assert.Less(Math.Abs(pos[k + 2]), .18); continue; } double most = type == "bld_shipyard" ? 2.07 : type == "lodge" || type == "manor" || type == "terem" ? 2 : 1.05; Assert.IsTrue(Math.Abs(pos[k]) < most && Math.Abs(pos[k + 2]) < most, type + " stays on its place"); Assert.Greater(pos[k + 1], type == "bld_shipyard" || Upgraded.Is(type) ? -.17 : -.05, type); }        // step U1112: the kerb of the shipyard goes down into the slope
        }

        [Test]
        public void OtherBuildingsStayAsTheyAre()
        {
            var (p, c) = Of("bld_store"); var rest = new List<int>(); var none = new List<double>(); Assert.IsFalse(Fittings.Strip("bld_store", p, c, rest, none, none, none, new List<int>())); Assert.IsEmpty(none);
        }

        // step U785: the second level has a pavement; the yard's things stand on it, not in it
        [TestCase("bld_quarry", 0.0)]
        [TestCase("bld_quarry2", .07)]
        public void TheStonesOfTheQuarryLieOnItsGround(string type, double ground)
        {
            var (p, c) = Of(type); var pos = new List<double>(); Fittings.Strip(type, p, c, new List<int>(), pos, new List<double>(), new List<double>(), new List<int>()); var y = Enumerable.Range(0, pos.Count / 3).Select(k => pos[k * 3 + 1]).ToArray();
            Assert.AreEqual(ground, Enumerable.Range(0, y.Length).Where(k => Math.Abs(pos[k * 3]) < .74 && Math.Abs(pos[k * 3 + 2]) < .66).Min(k => y[k]), .03, "but for its kerb, whose stones stand in the ground (step U1131)"); Assert.AreEqual(1.25 + ground, y.Max(), .1);
            for (int k = 0; k < y.Length; k++) if (pos[k * 3] > -.8 && pos[k * 3] < .24 && pos[k * 3 + 2] > -.55 && pos[k * 3 + 2] < .3) Assert.Less(y[k], .85 - .225 * (pos[k * 3 + 2] + .5) - .08, "under the roof");
        }

        [Test]
        public void TheLadderStandsOnTheGroundAndReachesThePlatform()
        {
            var (p, c) = Of("tower"); var pos = new List<double>(); var none = new List<double>(); Fittings.Strip("tower", p, c, new List<int>(), pos, new List<double>(), new List<double>(), new List<int>()); var y = Enumerable.Range(0, pos.Count / 3).Where(k => pos[k * 3 + 2] > .58 && pos[k * 3] > .16 && pos[k * 3] < .45 && pos[k * 3 + 1] < 1.95).Select(k => pos[k * 3 + 1]).ToArray(); Assert.AreEqual(0, y.Min(), .05); Assert.That(y.Max(), Is.InRange(1.7, 1.94)); Assert.Greater(y.Length, 150);
            Assert.IsFalse(Enumerable.Range(0, pos.Count / 3).Any(k => Math.Abs(pos[k * 3]) < .11 && pos[k * 3 + 2] > .56 && pos[k * 3 + 1] > .06 && pos[k * 3 + 1] < .42), "the way to the door is free");
        }

        // step U777
        [Test]
        public void TheLumpsOnTheCounterBecomeFruit()
        {
            // a lump of the market (18 triangles) and the board it lies on
            var p = new List<float>(); var c = new List<float>(); void Tri(double[] rgb, params double[][] q) { foreach (var v in q) { foreach (double x in v) p.Add((float)x); foreach (double x in rgb) c.Add((float)x); } }
            void Lump(double x, double z, double[] rgb) { const int N = 9; double[] On(int k, double y) => new[] { x + (Math.Abs(Math.Cos(2 * Math.PI * k / N)) > .99 ? .043 : .043 * Math.Cos(2 * Math.PI * (k % N) / N)), y, z + .043 * Math.Sin(2 * Math.PI * (k % N) / N) }; for (int k = 0; k < N; k++) { Tri(rgb, new[] { x, .48, z }, On(k, .515), On(k + 1, .515)); Tri(rgb, new[] { x, .55, z }, On(k + 1, .515), On(k, .515)); } }
            // (step U1255: every kind has its place on the counters, and the middle is left to the scales)
            double[] Raw(double u) { double a = Marketstall.SLANT; return new[] { u * Math.Cos(a) + .1 * Math.Sin(a), .1 * Math.Cos(a) - u * Math.Sin(a) }; } double[] apples = Raw(.49), roots = Raw(.26), heads = Raw(-.26), round = Raw(-.49), none = Raw(.14); foreach (var q in new[] { apples, roots, heads, round, none }) Lump(q[0], q[1], new[] { .7, .09, .1 }); int lumps = p.Count / 3; Tri(new[] { .9, .7, .4 }, new[] { -.5, .47, -.5 }, new[] { -.5, .47, .5 }, new[] { -.4, .47, .5 });
            var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Fittings.Strip("bld_market2", p, c, rest, pos, nor, col, tri)); Assert.AreEqual(3, rest.Count, "the board stays"); Assert.IsTrue(rest.All(k => k >= lumps));
            for (int k = 0; k < pos.Count; k += 3) { Assert.Greater(pos[k + 1], .465); Assert.Less(pos[k + 1], .62); Assert.IsTrue(new[] { apples, roots, heads, round }.Any(q => Math.Abs(pos[k] - q[0]) < .095 && Math.Abs(pos[k + 2] - q[1]) < .085), pos[k] + " " + pos[k + 2]); }
            double[] Mean(double[] q) { var at = Enumerable.Range(0, pos.Count / 3).Where(k => Math.Abs(pos[k * 3] - q[0]) < .095).ToArray(); return new[] { at.Average(k => col[k * 3]), at.Average(k => col[k * 3 + 1]) }; }
            Assert.Greater(Mean(apples)[0], 2 * Mean(apples)[1], "red apples"); Assert.Greater(Mean(heads)[1], Mean(heads)[0], "a green cabbage"); Assert.Greater(Mean(round)[0], Mean(round)[1], "a pumpkin"); Assert.Greater(Mean(roots)[0], Mean(roots)[1] * 1.1, "carrots");
        }

        [Test]
        public void OnlyTheLooseEndOfAFlagMoves()
        {
            Assert.AreEqual(0, Fittings.Sway("bld_tower", .012, 3.08, 0)); Assert.Greater(Fittings.Sway("bld_tower", .33, 3.08, 0), Fittings.Sway("bld_tower", .15, 3.08, 0)); Assert.AreEqual(0, Fittings.Sway("bld_tower", .30, 1.0, .9), "not the ladder"); Assert.AreEqual(0, Fittings.Sway("bld_farm", .33, 3.08, 0));
        }

        [Test]
        public void TheStonesRoundTheFireStayWhereTheyAre()
        {
            var b = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(x => x.Type == "rs_dec_fire"); var p = new float[b.N * 3]; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); p[k * 3] = (float)x; p[k * 3 + 1] = (float)y; p[k * 3 + 2] = (float)z; }
            Assert.IsTrue(Fittings.Is("rs_dec_fire")); var rest = new List<int>(); var pos = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Fittings.Strip("rs_dec_fire", p, b.Col, rest, pos, new List<double>(), new List<double>(), tri)); Assert.AreEqual((96 + 32) * 3, rest.Count, "the logs and the ashes stay");
            for (int k = 0; k < pos.Count; k += 3) { double r = Math.Sqrt(pos[k] * pos[k] + pos[k + 2] * pos[k + 2]); Assert.IsTrue(r > .17 && r < .33); Assert.IsTrue(pos[k + 1] > -.04 && pos[k + 1] < .11); }
        }

        [Test]
        public void TheLampRoomIsLitAllRound()
        {
            var panes = Fittings.LampPanes(); Assert.AreEqual(8, panes.Count); foreach (var q in panes) { Assert.AreEqual(6, q.Length); Assert.AreEqual(Math.Sin(q[3]) * .211, q[0], 1e-9); Assert.AreEqual(Math.Cos(q[3]) * .211, q[2], 1e-9); }
        }
    }
}
