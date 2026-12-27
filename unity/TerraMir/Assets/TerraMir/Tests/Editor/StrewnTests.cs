using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U783: what lies on sand, bare hills and snow
    public class StrewnTests
    {
        static LandShape Land() { var land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text)); land.Turf = new Turf(land).Green; return land; }
        static List<Lawn.Sprig> All(LandShape land, Func<int, bool> hidden) { var s = new Strewn(land, land.Green, hidden); var all = new List<Lawn.Sprig>(); for (int c = 0; c < land.N; c++) s.Fill(c, c, all); return all; }
        static int[] Kinds => Enumerable.Range(Strewn.MARRAM, Strewn.LONE - Strewn.MARRAM + 1).ToArray();

        [Test]
        public void EveryModelIsSmallSoundAndMadeOnce()
        {
            foreach (int kind in Kinds) for (int which = 0; which < Strewn.MODELS; which++)
            {
                var m = Strewn.Model(kind, which); string what = "kind " + kind + "/" + which; Assert.AreSame(m, Strewn.Model(kind, which)); Assert.AreSame(m, Strewn.Model(kind, which + Strewn.MODELS)); Assert.IsTrue(m.Tri.Count > 0 && m.Tri.Count / 3 <= (kind >= Strewn.CAPPED ? 720 : 180), what + ": " + m.Tri.Count / 3);
                foreach (int k in m.Tri) Assert.IsTrue(k >= 0 && k < m.Count, what); foreach (double x in m.Pos.Concat(m.Nor).Concat(m.Col)) Assert.IsFalse(double.IsNaN(x) || double.IsInfinity(x), what); foreach (double c in m.Col) Assert.IsTrue(c >= 0 && c <= 1, what);
                double low = 9, high = -9, far = 0; for (int k = 0; k < m.Pos.Count; k += 3) { low = Math.Min(low, m.Pos[k + 1]); high = Math.Max(high, m.Pos[k + 1]); far = Math.Max(far, Math.Sqrt(m.Pos[k] * m.Pos[k] + m.Pos[k + 2] * m.Pos[k + 2])); Assert.AreEqual(1, Math.Sqrt(m.Nor[k] * m.Nor[k] + m.Nor[k + 1] * m.Nor[k + 1] + m.Nor[k + 2] * m.Nor[k + 2]), .001, what); }
                Assert.IsTrue(low > -.06 && low < .02, what + " stands on the ground: " + low); Assert.Less(high, .42, what); Assert.Less(far, .48, what);
            }
            Assert.IsNull(Strewn.Model(Lawn.GRASS, 0)); Assert.IsNull(Strewn.Model(Lawn.BELL, 1)); Assert.IsNull(Strewn.Model(Strewn.LONE + 1, 0));
        }

        [Test]
        public void OnlyThePlantsGiveWayToTheWind()
        {
            foreach (int kind in Kinds) { bool plant = kind == Strewn.MARRAM || kind == Strewn.STALKS; Assert.AreEqual(0, Strewn.Sway(kind, 0)); Assert.AreEqual(plant, Strewn.Sway(kind, .2) > 0, "kind " + kind); Assert.LessOrEqual(Strewn.Sway(kind, 3), 1); }
        }

        [Test]
        public void EachThingLiesWhereItBelongs()
        {
            var land = Land(); var all = All(land, c => false); var w = new double[4]; foreach (int kind in Kinds) Assert.IsTrue(all.Count(s => s.Kind == kind) > 5, "kind " + kind + ": " + all.Count(s => s.Kind == kind));
            foreach (var s in all)
            {
                int i = s.Cell % land.W, j = s.Cell / land.W; Assert.IsFalse(land.Green(s.Cell)); Assert.AreEqual(0, land.Bld[s.Cell]); Assert.AreEqual(0, land.Path[s.Cell]); Assert.Greater(s.Y, LandShape.WATER + .1); Assert.AreEqual(i + .5, s.X, .5 + .28); Assert.AreEqual(j + .5, s.Z, .5 + .28); Assert.IsTrue(s.Size > .7 && s.Size < 1.3);
                LandSurface.BayWeights(i + .5, j + .5, w, land.ArtRevision); bool cold = s.Kind == Strewn.STALKS || s.Kind >= Strewn.CAPPED; Assert.AreEqual(w[3] > .5, cold, "kind " + s.Kind); if (s.Kind >= Strewn.CAPPED) Assert.AreEqual(land.Heights[s.Cell] > 2, s.Kind == Strewn.CAPPED, "a drift of snow on the shore");
                if (s.Kind == Strewn.SHELL || s.Kind == Strewn.WHELK || s.Kind == Strewn.DRIFT) { bool sea = false; for (int b = -2; b <= 2; b++) for (int a = -2; a <= 2; a++) sea |= !land.Inb(i + a, j + b) || LandShape.LevelY(land.Heights[land.Idx(i + a, j + b)]) < LandShape.WATER; Assert.IsTrue(sea, "a shell far from the sea"); }
            }
            Assert.IsTrue(all.Count > 800 && all.Count < 6000, "" + all.Count); Assert.IsEmpty(All(land, c => true), "a land under the clouds");
        }

        // step U953: a stone, a branch or a heap of pebbles as wide as it is has level ground under all of it, and no stalk grows through a stone
        [Test]
        public void NothingWideHangsOverALedge()
        {
            var land = Land(); int stones = 0; var byCell = All(land, c => false).GroupBy(s => s.Cell);
            foreach (var cell in byCell) foreach (var s in cell)
            {
                if (s.Kind >= Strewn.CAPPED) { stones++; foreach (var o in cell) if (o.Kind == Strewn.STALKS) Assert.Greater(Math.Max(Math.Abs(o.X - s.X), Math.Abs(o.Z - s.Z)), .2, "a stalk out of a stone"); }
                double wide = s.Kind >= Strewn.CAPPED ? .26 : s.Kind == Strewn.PEBBLES ? .16 : 0; for (int k = 0; k < 8 && wide > 0; k++) { double w = Math.PI * k / 4; Assert.AreEqual(s.Y, land.Below(s.X + Math.Cos(w) * wide, s.Z + Math.Sin(w) * wide), .16, "kind " + s.Kind + " at " + s.X + ", " + s.Z); }
            }
            Assert.Greater(stones, 60);
        }

        // step U977: they lay half in the porches of the snowy village
        [Test]
        public void NoStoneLiesInAWall()
        {
            var land = Land(); int near = 0; foreach (var s in All(land, c => false)) if (s.Kind >= Strewn.CAPPED)
            {
                double x = s.X - TerraMath.Wdx(s.X, s.Z), z = s.Z - TerraMath.Wdz(s.X, s.Z); Assert.IsFalse(Elbowroom.Touches(land, x, z, .38), "at " + s.X + " " + s.Z); if (Elbowroom.Beside(land, (int)Math.Floor(x), (int)Math.Floor(z))) near++;
            }
            Assert.Greater(near, 0, "beside a house there are some");
        }

        [Test]
        public void ItComesWithTheLawnOnlyWhenAsked()
        {
            var land = Land(); var plain = new Lawn(land, land.Green, c => false); var full = new Lawn(land, land.Green, c => false) { Bare = new Strewn(land, land.Green, c => false) }; var a = new List<Lawn.Sprig>(); var b = new List<Lawn.Sprig>(); int more = 0;
            for (int k = 0; k < plain.Wide * plain.Deep; k++) { plain.Fill(k, a); full.Fill(k, b); Assert.IsFalse(a.Any(s => s.Kind >= Strewn.MARRAM)); Assert.AreEqual(a.Count, b.Count(s => s.Kind < Strewn.MARRAM)); more += b.Count - a.Count; } Assert.AreEqual(All(land, c => false).Count, more);
        }

        [Test]
        public void ItGoesWhenAHouseIsBuilt()
        {
            var land = Land(); var lawn = new Lawn(land, land.Green, c => false) { Bare = new Strewn(land, land.Green, c => false) }; var one = new List<Lawn.Sprig>(); int k = 0; for (; ; k++) { lawn.Fill(k, one); if (one.Count(s => s.Kind == Strewn.MARRAM) > 3) break; }
            var was = new int[Lawn.SIDE * Lawn.SIDE]; lawn.State(k, was); Assert.IsFalse(lawn.State(k, was)); int cell = one.First(s => s.Kind == Strewn.MARRAM).Cell; Assert.AreNotEqual(0, was[cell]);
            land.Bld[land.Idx(k % lawn.Wide * Lawn.SIDE + cell % Lawn.SIDE, k / lawn.Wide * Lawn.SIDE + cell / Lawn.SIDE)] = 1; Assert.IsTrue(lawn.State(k, was)); Assert.AreEqual(0, was[cell]); lawn.Fill(k, one); Assert.IsFalse(one.Any(s => s.Cell == cell), "nothing under a house");
        }

        [Test]
        public void APatchFullOfThemFitsInOneMesh()
        {
            int most = Kinds.Where(k => k < Strewn.CAPPED).Max(k => Enumerable.Range(0, Strewn.MODELS).Max(w => Strewn.Model(k, w).Count)), worst = 0; var land = Land(); var lawn = new Lawn(land, c => false, c => false) { Bare = new Strewn(land, c => false, c => false) }; var one = new List<Lawn.Sprig>();
            for (int k = 0; k < lawn.Wide * lawn.Deep; k++) { lawn.Fill(k, one); worst = Math.Max(worst, one.Sum(s => Strewn.Model(s.Kind, (int)(s.Turn * 9)).Count)); } Assert.Less(worst, 20000); Assert.Less((most * 7 + Enumerable.Range(0, Strewn.MODELS).Max(w => Strewn.Model(Strewn.CAPPED, w).Count)) * Lawn.SIDE * Lawn.SIDE, 65000 * 1.0);
        }
    }
}
