using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1035: the checkers table, the gorodki, the ring toss and the jam (Core/Yardgames), whoever sits at a decoration drawn where it stands (Folk.Drawn)
    public class YardgamesTests
    {
        static readonly BuildingMesh[] ALL = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).ToArray();
        sealed class Shape
        {
            public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>();
            public double Low(int i) => P.Where((v, k) => k % 3 == i).Min(); public double High(int i) => P.Where((v, k) => k % 3 == i).Max();
            public IEnumerable<int> In(double x0, double x1, double y0, double y1, double z0, double z1) => Enumerable.Range(0, P.Count / 3).Where(k => P[k * 3] >= x0 && P[k * 3] <= x1 && P[k * 3 + 1] >= y0 && P[k * 3 + 1] <= y1 && P[k * 3 + 2] >= z0 && P[k * 3 + 2] <= z1);
        }
        static Shape Of(string type)
        {
            var b = ALL.FirstOrDefault(q => q.Type == type); var s = new Shape(); Leafage.Listen(); Planks.Listen(); Assert.IsTrue(b == null ? Ornaments.Strip(type, new float[0], new float[0], s.Rest, s.P, s.N, s.C, s.T) : Ornaments.Strip(type, b.Pos, b.Col, s.Rest, s.P, s.N, s.C, s.T), type);
            Planks.Grain(s.P, .5); Leafage.Refine(s.P, s.N, s.C, s.T); return s;
        }

        [TestCase("dec_62", 9000)] [TestCase("bare_62", 6500)] [TestCase("dec_63", 17500)] [TestCase("bare_63", 11500)] [TestCase("dec_77", 8500)] [TestCase("bare_77", 6000)] [TestCase("dec_92", 9500)] [TestCase("bare_92", 8000)]
        [TestCase("checkerw", 210)] [TestCase("checkerb", 210)] [TestCase("skittlewood", 340)] [TestCase("batwood", 1000)] [TestCase("ropering0", 520)] [TestCase("ropering4", 520)]
        public void Shapes(string type, int most)
        {
            var s = Of(type); Assert.AreEqual(0, s.Rest.Count, "nothing of the page's is left"); int n = s.P.Count / 3; Assert.Greater(n, 0); Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.IsTrue(s.T.All(k => k >= 0 && k < n)); Assert.That(s.T.Count / 3, Is.InRange(1, most));
            Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(v => double.IsNaN(v) || double.IsInfinity(v))); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
            if (type[3] != '_' && type[4] != '_') return; Assert.That(s.Low(1), Is.InRange(-.05, .01), "on the ground"); Assert.Less(Math.Max(s.High(0), -s.Low(0)), .55); Assert.Less(Math.Max(s.High(2), -s.Low(2)), .55);
        }

        static double[] At(Shape s, int k) => new[] { s.P[k * 3], s.P[k * 3 + 1], s.P[k * 3 + 2] };

        [Test]
        public void ThePiecesStandOnTheirSquares()
        {
            var table = Of("bare_62"); double top = table.In(-.12, .12, .24, .30, -.12, .12).Max(k => table.P[k * 3 + 1]); Assert.AreEqual(Yardgames.BOARD, top, .001, "the squares lie on top, a hair under the pieces"); Assert.Less(top, Yardgames.BOARD);
            // every square has its own colour: dark where the pieces stand
            for (int i = 0; i < 6; i++) for (int j = 0; j < 6; j++) { double x = (j - 2.5) * Yardgames.CELL, z = (i - 2.5) * Yardgames.CELL; var on = table.In(x - .021, x + .021, top - 1e-6, .30, z - .021, z + .021).ToList(); Assert.AreEqual(4, on.Count); Assert.AreEqual((i + j) % 2 == 1, on.All(k => table.C[k * 3] < .35), i + " " + j); }
            var one = Of("checkerw"); Assert.AreEqual(0, one.Low(1), 1e-9); Assert.Less(one.High(0), Yardgames.CELL / 2); Assert.Greater(one.C.Where((v, k) => k % 3 == 1).Max(), Of("checkerb").C.Where((v, k) => k % 3 == 1).Max() * 2);
            foreach (int s in new[] { -1, 1 }) Assert.AreEqual(.1, table.In(s * .3 - .03, s * .3 + .03, 0, .2, -.03, .03).Max(k => table.P[k * 3 + 1]), .002, "a stool on each side");
        }

        [Test]
        public void TheRingsGoOverThePegs()
        {
            var board = Of("bare_92"); double inner = Yardgames.RING - Yardgames.ROPE; for (int k = 0; k < 5; k++)
            {
                double x = RingToss.RT_PEG[k][0], z = RingToss.RT_PEG[k][1]; var peg = board.In(x - .034, x + .034, .045, .30, z - .034, z + .034).ToList(); Assert.AreEqual(Yardgames.PEG, peg.Max(q => board.P[q * 3 + 1]), .001); foreach (int q in peg) Assert.Less(Math.Sqrt(Math.Pow(board.P[q * 3] - x, 2) + Math.Pow(board.P[q * 3 + 2] - z, 2)), inner - .01);
                var ring = Of("ropering" + k); Assert.AreEqual(.072, ring.High(0), .001, "as large as the page's"); Assert.AreEqual(Yardgames.ROPE, ring.High(1), .001);
                for (int q = 0; q < ring.P.Count / 3; q++) { double r = Math.Sqrt(ring.P[q * 3] * ring.P[q * 3] + ring.P[q * 3 + 2] * ring.P[q * 3 + 2]), dx = ring.N[q * 3] * ring.P[q * 3] / r + ring.N[q * 3 + 2] * ring.P[q * 3 + 2] / r; Assert.Greater(dx * (r - Yardgames.RING) + ring.N[q * 3 + 1] * ring.P[q * 3 + 1], .008, "it looks outwards"); }
            }
            var s = new RingToss.Board { N = 2, Turn = 1 }; Assert.IsTrue(Yardgames.Held(s)); Assert.AreEqual(0, Yardgames.Next(s), "the colour it will have in the air"); s.Flying = true; Assert.IsFalse(Yardgames.Held(s));
        }

        [Test]
        public void TheSkittlesAndTheBat()
        {
            var pin = Of("skittlewood"); Assert.AreEqual(.0375, pin.High(1), 1e-9); Assert.AreEqual(-.0375, pin.Low(1), 1e-9); Assert.Less(pin.High(0), .0205); var town = Of("bare_77"); Assert.Greater(town.In(-.16, .16, .003, .0075, -.42, -.14).Count(), 20, "they stand on its floor"); Assert.AreEqual(0, town.In(-.15, .15, .0075, .3, -.42, -.14).Count(), "and nothing is in their way");
            var bat = Of("batwood"); Assert.AreEqual(-.14, bat.Low(0), .003); Assert.AreEqual(.149, bat.High(0), .003); Assert.Less(bat.In(.105, .125, -1, 1, -1, 1).Max(k => bat.P[k * 3 + 1]), .016, "thin where the hand holds it"); Assert.Greater(bat.High(1), .02);
            Assert.AreEqual(0, town.In(-.15, .15, .02, 1, .36, .60).Count(), "room for whoever throws");
        }

        [Test]
        public void TheSpoonGoesRoundInTheJam()
        {
            var pot = Of("bare_63"); Assert.AreEqual(Yardgames.JAM_Y, pot.In(-.04, .04, .15, .185 + .002, -.04, .04).Max(k => pot.P[k * 3 + 1]), .002); double left = 9, right = -9, near = 9, far = -9;
            for (double w = 0; w < 6.3; w += .1)
            {
                var q = Handwork.Spoon(w); var bowl = q.Of(0, 0, .300); double z = bowl.Z - .36; Assert.Less(Math.Sqrt(bowl.X * bowl.X + z * z), Yardgames.JAM_R - .01, "within the copper"); Assert.Less(bowl.Y, Yardgames.JAM_Y, "in the jam"); Assert.Greater(bowl.Y, .110);
                foreach (var (hand, shoulder) in new[] { (q.Of(0, 0, .014), -Grips.ARM_X), (q.Of(0, 0, .080), Grips.ARM_X) }) Assert.Less(Math.Sqrt(Math.Pow(hand.X - shoulder, 2) + Math.Pow(hand.Y - Grips.ARM_Y, 2) + hand.Z * hand.Z), .21, "both hands reach it");
                left = Math.Min(left, bowl.X); right = Math.Max(right, bowl.X); near = Math.Min(near, z); far = Math.Max(far, z);
            }
            Assert.Greater(right - left, .1); Assert.Greater(far - near, .008);
            foreach (var p in new[] { new[] { .31, .06 }, new[] { .39, .06 }, new[] { .47, .06 }, new[] { .35, .14 } }) { var on = pot.In(p[0] - .025, p[0] + .025, .19, .30, p[1] - .025, p[1] + .025).ToList(); if (on.Count > 0) Assert.AreEqual(.21, on.Max(k => pot.P[k * 3 + 1]), .002, "nothing where a jar will stand"); }
        }

        // the ground is drawn bent: a decoration goes with its middle, and so does whoever is at it
        [TestCase(0)] [TestCase(455)]
        public void WhoeverSitsIsDrawnOnTheStool(int art)
        {
            var rig = new SceneRig(); rig.land.ArtRevision = art; int c = Enumerable.Range(0, rig.land.N).First(q => rig.land.Heights[q] >= 2 && rig.land.Obj[q] == 0 && rig.land.Bld[q] == 0 && q % rig.land.W > 2 && q % rig.land.W < rig.land.W - 2 && Bend(rig.land, q) > .03);
            rig.land.Obj[c] = Folk.T_CHECKERS; rig.land.ObjVersion++; var f = rig.folk.People[0]; f.RestC = c; rig.folk.Sit(f); Assert.IsTrue(f.Rest && f.Chk); double i = c % rig.land.W + .5, j = c / rig.land.W + .5, x, z; Folk.Drawn(f, out x, out _, out z);
            double off = Math.Sqrt(Math.Pow(x - (f.X + TerraMath.Wdx(i, j)), 2) + Math.Pow(z - (f.Z + TerraMath.Wdz(i, j)), 2)); if (art == 0) { Assert.Greater(off, .02); Assert.IsFalse(f.Set); return; }
            Assert.AreEqual(0, off, 1e-9); rig.folk.EndRest(f); Folk.Drawn(f, out double x1, out _, out double z1); Assert.IsFalse(f.Set); Assert.AreEqual(x, x1, .002, "no jump when it gets up"); Assert.AreEqual(z, z1, .002);
        }
        static double Bend(LandShape land, int c) { double i = c % land.W + .5, j = c / land.W + .5, m = 9; foreach (var d in new[] { new[] { .3, 0.0 }, new[] { -.3, 0.0 }, new[] { 0, .3 }, new[] { 0, -.3 } }) m = Math.Min(m, Math.Sqrt(Math.Pow(TerraMath.Wdx(i + d[0], j + d[1]) - TerraMath.Wdx(i, j), 2) + Math.Pow(TerraMath.Wdz(i + d[0], j + d[1]) - TerraMath.Wdz(i, j), 2))); return m; }

        [Test]
        public void TheHandGoesWithThePiece()
        {
            var rig = new SceneRig(); rig.land.ArtRevision = 455; int c = Enumerable.Range(0, rig.land.N).First(q => rig.land.Heights[q] >= 2 && rig.land.Obj[q] == 0 && rig.land.Bld[q] == 0 && !rig.lands.Hidden(q)); rig.land.Obj[c] = Folk.T_CHECKERS; rig.land.ObjVersion++;
            var decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), rig.land, rig.lands, rig.sites) { Unseat = rig.folk.Unseat }; var tables = new Tables(rig.folk, rig.land, rig.lands, decor); var hands = new Handwork(rig.land, decor) { Tables = tables }; var two = new[] { rig.folk.People[0], rig.folk.People[1] };
            foreach (var f in two) { f.RestC = c; rig.folk.Sit(f); f.Y = rig.land.StandY(f.X, f.Z) + f.SitY; } Assert.AreEqual(1, two[0].Chs + two[1].Chs); int moved = 0;
            for (int k = 0; k < 800 && moved < 40; k++)
            {
                tables.UpdateCheckers(.05); foreach (var f in two)
                {
                    Assert.IsTrue(hands.Find(f, k * .05, out var right, out var left)); Assert.IsTrue(right.HasValue && left.HasValue); if (!tables.Moves(c, f.Chs, out double x, out double y, out double z)) continue; moved++;
                    // from the board to the resident's space: whoever sits at -.3 looks along x, the other one against it
                    double s = f.Chs == 1 ? -1 : 1, fore = (x - s * -.3) * s, side = -z * s; var h = right.Value; if (Math.Sqrt(Math.Pow(side + Grips.ARM_X, 2) + Math.Pow(fore, 2)) < .26) { Assert.AreEqual(side, h.X, .012); Assert.AreEqual(fore, h.Z, .012); }
                }
            }
            Assert.AreEqual(40, moved);
        }
    }
}
