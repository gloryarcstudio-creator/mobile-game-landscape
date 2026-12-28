using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1030: the potter's wheel, the oven and the smithy (Core/Craftworks) and the light of their fires (Core/Nooks)
    public class CraftworksTests
    {
        static readonly BuildingMesh[] ALL = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).ToArray();
        sealed class Shape
        {
            public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>();
            public double Low(int i) => P.Where((v, k) => k % 3 == i).Min(); public double High(int i) => P.Where((v, k) => k % 3 == i).Max();
            // the corners within a box
            public int In(double x0, double x1, double y0, double y1, double z0, double z1) { int n = 0; for (int k = 0; k < P.Count; k += 3) if (P[k] >= x0 && P[k] <= x1 && P[k + 1] >= y0 && P[k + 1] <= y1 && P[k + 2] >= z0 && P[k + 2] <= z1) n++; return n; }
        }
        static Shape Of(string type)
        {
            var b = ALL.FirstOrDefault(q => q.Type == type); var s = new Shape(); Leafage.Listen(); Planks.Listen(); Assert.IsTrue(b == null ? Ornaments.Strip(type, new float[0], new float[0], s.Rest, s.P, s.N, s.C, s.T) : Ornaments.Strip(type, b.Pos, b.Col, s.Rest, s.P, s.N, s.C, s.T), type);
            Planks.Grain(s.P, .5); Leafage.Refine(s.P, s.N, s.C, s.T); return s;
        }

        [TestCase("dec_59", 11000)] [TestCase("bare_59", 6500)] [TestCase("dec_60", 11000)] [TestCase("bare_60", 10000)] [TestCase("dec_68", 9800)] [TestCase("potdisc", 1200)] [TestCase("potclay", 1000)] [TestCase("ovenloaf", 700)] [TestCase("breadpeel", 400)] [TestCase("ovenglow", 200)]
        [TestCase("forgecoals", 1200)] [TestCase("forgehammer", 400)] [TestCase("horseshoe", 700)] [TestCase("potjug0", 900)] [TestCase("potjug1", 900)] [TestCase("potjug2", 900)] [TestCase("potjug5", 900)]
        public void Shapes(string type, int most)
        {
            var s = Of(type); Assert.AreEqual(0, s.Rest.Count, "nothing of the page's is left"); int n = s.P.Count / 3; Assert.Greater(n, 0); Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.IsTrue(s.T.All(k => k >= 0 && k < n)); Assert.LessOrEqual(s.T.Count / 3, most, type);
            Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(v => double.IsNaN(v) || double.IsInfinity(v))); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02, type);
            if (type[3] != '_' && type[4] != '_') return; Assert.GreaterOrEqual(s.Low(1), -.03, "on the ground"); Assert.Less(Math.Max(s.High(0), -s.Low(0)), .56); Assert.Less(Math.Max(s.High(2), -s.Low(2)), .46);
        }

        [Test]
        public void ThePotsStandOnTheShelf()
        {
            var bare = Of("bare_59"); foreach (var s in Crafts.POT_SLOT)
            {
                Assert.Greater(bare.In(s[0] - .06, s[0] + .06, s[1] - .004, s[1] + .001, s[2] - .20, s[2] + .20), 0, "a board under it"); Assert.AreEqual(0, bare.In(s[0] - .030, s[0] + .030, s[1] + .030, s[1] + .130, s[2] - .055, s[2] + .055), "and room for it");
            }
            Assert.AreEqual(Crafts.GLAZE.Length, Herds.POTS); var all = Enumerable.Range(0, Herds.POTS).Select(k => Of("potjug" + k)).ToArray(); foreach (var p in all) { Assert.Less(p.High(1), .160); Assert.GreaterOrEqual(p.Low(1), -.001); Assert.Less(Math.Max(p.High(2), -p.Low(2)), .062, "two of them stand .17 apart"); }
            for (int a = 0; a < Herds.POTS; a++) for (int b = 0; b < a; b++) Assert.Greater(Enumerable.Range(0, 3).Sum(i => Math.Abs(all[a].C.Where((v, k) => k % 3 == i).Average() - all[b].C.Where((v, k) => k % 3 == i).Average())), .01, "six glazes to tell apart");
            Assert.Greater(Of("dec_59").P.Count, bare.P.Count, "the catalogue shows the pots, on the island they are made one by one");
        }

        [Test]
        public void TheWheelTurnsFreely()
        {
            const double Z = .08; var bare = Of("bare_59"); var disc = Of("potdisc"); double far = disc.High(0), low = .2 + disc.Low(1); Assert.Greater(low, 0, "over the ground");
            for (int k = 0; k < bare.P.Count; k += 3) { double x = bare.P[k], y = bare.P[k + 1], z = bare.P[k + 2] - Z, r = Math.Sqrt(x * x + z * z); if (y < .0495 && y > low) Assert.Greater(r, .118, "nothing in the way of the lower wheel"); if (y > .188) Assert.Greater(r, .100, "nor of the clay"); }
        }

        [Test]
        public void TheOvenIsOpenInFront()
        {
            var s = Of("bare_60"); for (int k = 0; k < s.P.Count; k += 3) { double x = s.P[k], y = s.P[k + 1], z = s.P[k + 2]; if (z > Herds.MOUTH_Z - .004 && y > .200 && y < .50) Assert.IsFalse(y < .235 ? Math.Abs(x) < .072 : Math.Sqrt(x * x + (y - .235) * (y - .235)) < .072, $"a way in for the shovel: {x:F3} {y:F3} {z:F3}"); } var glow = Of("ovenglow"); Assert.Less(Math.Max(glow.High(0), -glow.Low(0)), .0735, "the light stays within the bricks"); Assert.Less(glow.High(1), .310);
            for (int k = 0; k < glow.P.Count; k += 3) if (glow.P[k + 1] > .3075) Assert.Less(glow.C[k], .001, "dark at the top"); Assert.Greater(glow.C.Max(), .9);
            foreach (var at in Oven.LOAF_SLOT) { Assert.Greater(s.In(at[0] - .10, at[0] + .10, at[1] - .006, at[1] + .001, at[2] - .10, at[2] + .10), 0, "the table under a loaf"); Assert.AreEqual(0, s.In(at[0] - .055, at[0] + .055, at[1] + .012, at[1] + .20, at[2] - .035, at[2] + .035), "and room for it"); }
        }

        [Test]
        public void TheSmithHasAnAnvilAndAForge()
        {
            var s = Of("dec_68"); double top = 0; for (int k = 0; k < s.P.Count; k += 3) if (Math.Abs(s.P[k]) < .05 && Math.Abs(s.P[k + 2]) < .03) top = Math.Max(top, s.P[k + 1]); Assert.AreEqual(.305, top, .002, "its face where the page has it"); Assert.Greater(s.In(.18, .22, .29, .31, -.02, .02), 0, "a horn");
            var coals = Of("forgecoals"); for (int k = 0; k < coals.P.Count; k += 3) { Assert.Less(Math.Abs(coals.P[k]), .125); Assert.Less(Math.Abs(coals.P[k + 2]), .115); Assert.That(coals.P[k + 1] + .218, Is.InRange(.165, .250)); }
            double Bright(bool up) => Enumerable.Range(0, coals.P.Count / 3).Where(k => coals.P[k * 3 + 1] + .218 > .222 == up).Average(k => coals.C[k * 3]); Assert.Greater(Bright(false), 3 * Bright(true), "they glow from below");
            var hammer = Of("forgehammer"); Assert.That(hammer.High(2), Is.InRange(.21, .23)); Assert.Less(hammer.Low(2), 0); var shoe = Of("horseshoe"); Assert.That(shoe.High(2) - shoe.Low(2), Is.InRange(.070, .090)); Assert.AreEqual(0, shoe.In(-.05, .020, -.02, .02, -.012, .012), "open on one side");
        }

        [Test]
        public void TheirFiresLightTheEvening()
        {
            var rig = new SceneRig(); var land = rig.land; land.ArtRevision = 455; int cell = Enumerable.Range(0, land.N).First(c => land.Heights[c] >= 2 && land.Obj[c] == 0 && !rig.lands.Hidden(c)); land.Obj[cell] = Folk.T_ANVIL; land.ObjVersion++; var folk = rig.folk;
            var decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, rig.lands, rig.sites) { Unseat = folk.Unseat }; var into = new List<double[]>(); double heat = 1;
            void Look(double eve) { into.Clear(); Nooks.Hearths(land, decor, folk, rig.lands.Hidden, eve, c => 0, c => heat, into); }
            Look(.9); Assert.AreEqual(1, into.Count); Assert.AreEqual(1, into[0][3], 1e-9); decor.Local(cell, Herds.FORGE_X, Herds.FORGE_Y, Herds.FORGE_Z, out double x, out double y, out double z); Assert.Less(Math.Abs(into[0][0] - x) + Math.Abs(into[0][2] - z), .1, "over the coals"); Assert.Greater(into[0][1], y); Look(.2); Assert.AreEqual(0, into.Count, "not by day"); heat = 0; Look(.9); Assert.AreEqual(0, into.Count, "a cold forge is dark"); heat = 1; land.ArtRevision = 0; Look(.9); Assert.AreEqual(0, into.Count, "the page has no such light");
        }
    }
}
