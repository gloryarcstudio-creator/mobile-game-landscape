// Animals of different scenes and residents go round each other (step U890).
using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BystandersTests
    {
        const double DT = 1 / 30.0;
        static (double x, double z) Level(LandShape land)
        {
            for (int c = 0; c < land.N; c++)
            {
                int i = c % land.W, j = c / land.W; if (i < 3 || j < 3 || i > land.W - 4 || j > land.H - 4 || land.Heights[c] < 3) continue; bool ok = true;
                for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) { int q = land.Idx(i + di, j + dj); ok &= land.Heights[q] == land.Heights[c] && land.Obj[q] != Flora.T_TREE && land.Bld[q] == 0; } if (ok) return (i + .5, j + .5);
            }
            Assert.Fail("no level ground"); return (0, 0);
        }
        static LandShape Valley(int art) { var land = new SceneRig().land; land.ArtRevision = art; return land; }
        static void Drawn(LandShape land, double x, double z, double half, double thick) => land.Around.Tell(null, x + TerraMath.Wdx(x, z), land.StandY(x, z), z + TerraMath.Wdz(x, z), 0, 1, half, thick);

        [Test]
        public void AnimalsOfTwoScenesPartAndTheSmallerGoesFurther()
        {
            var land = Valley(455); var (x, z) = Level(land); Berths large = new Berths(land, 1, .5, .3), small = new Berths(land, 1, .2, .1); double ax = 0, az = 0, bx = 0, bz = 0;
            for (int k = 0; k < 240; k++) { land.Around.Next(); ax = x; az = z; large.At(0, ref ax, ref az, 0); large.Part(DT); bx = x + .03; bz = z; small.At(0, ref bx, ref bz, 0); small.Part(DT); }
            Assert.Greater(Math.Abs(ax - bx), .16, "side by side"); Assert.Greater(Math.Abs(small.DX[0]), Math.Abs(large.DX[0]) * 2);
            for (int k = 0; k < 900; k++) { land.Around.Next(); bx = x + .03; bz = z; small.At(0, ref bx, ref bz, 0); small.Part(DT); } Assert.AreEqual(x + .03, bx, 1e-9, "the other scene is over");
        }

        [Test]
        public void ACowThatIsOnlyDrawnIsGoneRound()
        {
            var land = Valley(455); var (x, z) = Level(land); var hens = new YardRoom(land.Underfoot, land.Around); double hx = 0, hy = 0, hz = 0, x0 = x + .05 + TerraMath.Wdx(x, z), z0 = z + TerraMath.Wdz(x, z);
            for (int k = 0; k < 240; k++) { land.Around.Next(); hens.Step(DT); hx = x0; hz = z0; hy = land.Underfoot(hx, hz); hens.Of(1, ref hx, ref hy, ref hz, .08); Drawn(land, x, z, .2, .2); }
            Assert.Greater(hx - x - TerraMath.Wdx(x, z), .14, "the hen is beside the cow"); Assert.AreEqual(land.Underfoot(hx, hz), hy, 1e-6);
        }

        [Test]
        public void AResidentStepsAsideUnlessAtWork()
        {
            var land = Valley(455); var (x, z) = Level(land); var f = new Folk.Person { X = x + .04, Z = z, Y = land.StandY(x + .04, z) }; var g = new Folk.Person { X = x - .04, Z = z, Y = land.StandY(x - .04, z) }; var L = new List<Folk.Person> { f, g }; var e = new Elbows(land);
            for (int k = 0; k < 120; k++) { land.Around.Next(); Drawn(land, x, z, .2, .2); e.Update(DT, L, q => q == 1); } Assert.Greater(f.X + f.DX - x, .12); Assert.AreEqual(0, g.DX, 1e-9, "who works stays");
            int told = 0; land.Around.Next(); for (int k = 0; k < land.Around.Count; k++) if (land.Around[k].Person) told++; Assert.AreEqual(2, told, "and the animals know of both");
        }

        [Test]
        public void AnAnimalIsNotInItsOwnWay()
        {
            var land = Valley(455); var (x, z) = Level(land); var r = new Berths(land, 1, .4, .16); double ax = 0, az = 0; for (int k = 0; k < 60; k++) { land.Around.Next(); ax = x; az = z; r.At(0, ref ax, ref az, 0); r.Part(DT); }
            Assert.AreEqual(x, ax); Assert.AreEqual(z, az); land.Around.Next(); Assert.AreEqual(1, land.Around.Count); Assert.IsTrue(Bystanders.Told("hen"), "Runtime/Draws leaves out whom the scenes tell of"); Assert.IsFalse(Bystanders.Told("cow"));
        }

        // step U1007: Runtime/Draws tells of it once more where it is drawn. Impalas and reindeer gave way to that; and those whose scene reckons in the picture told of a place a quarter of a cell away
        [Test]
        public void NorIsItsOwnLikeness([Values(false, true)] bool seen)
        {
            var land = Valley(455); var (x, z) = Level(land); double wx = seen ? 0 : TerraMath.Wdx(x, z), wz = seen ? 0 : TerraMath.Wdz(x, z); if (seen) { double gx = x, gz = z; x = gx + TerraMath.Wdx(gx, gz); z = gz + TerraMath.Wdz(gx, gz); } var r = new Berths(land, 1, .5, .18) { Seen = seen }; double ax = 0, az = 0, far = 0;
            void Likeness(double sin, double cos) => land.Around.Tell(null, ax + wx + .03, land.Underfoot(ax + wx, az + wz), az + wz, sin, cos, .16, .18);
            for (int k = 0; k < 120; k++) { land.Around.Next(); ax = x; az = z; r.At(0, ref ax, ref az, 0); far = Math.Max(far, TerraMath.JsHypot(ax - x, az - z)); r.Part(DT); Likeness(0, k % 2 == 0 ? 1 : -1); } Assert.AreEqual(0, far, 1e-9); Assert.AreEqual(1, land.Around.Count);
            for (int k = 0; k < 120; k++) { land.Around.Next(); ax = x; az = z; r.At(0, ref ax, ref az, 0); r.Part(DT); land.Around.Tell(null, x + wx + .03, land.Underfoot(x + wx, z + wz), z + wz, 1, 0, .16, .18); } Assert.Greater(TerraMath.JsHypot(ax - x, az - z), .1, "but another that lies across it is in its way");
        }

        [Test]
        public void HigherUpAndInThePagesWorldNobodyIsInTheWay()
        {
            var land = Valley(455); var (x, z) = Level(land); var a = land.Around; a.Tell(null, x, 5, z, 0, 1, .2, .2); a.Next(); Assert.AreEqual(0, a.In(0, this, x, 5.5, z, 0, 1, 0, .1, out _, out _, out _)); Assert.Greater(a.In(0, this, x, 5.1, z, 0, 1, 0, .1, out _, out _, out double share), .1); Assert.AreEqual(1, share);
            land = Valley(0); var r = new Berths(land, 1, .4, .16); double ax = x, az = z; r.At(0, ref ax, ref az, 0); r.Part(DT); new Elbows(land).Update(DT, new List<Folk.Person> { new Folk.Person { X = x, Z = z } }, q => false); land.Around.Next(); Assert.AreEqual(0, land.Around.Count);
        }

        // step U981: a bird comes down where nobody is
        [Test]
        public void WhereNobodyIs()
        {
            var a = new Bystanders(); a.Tell(null, 5, 1, 5, 1, 0, .2, .2); a.Next(); Assert.IsFalse(a.Free(5.5, 5, .3)); Assert.IsTrue(a.Free(5.7, 5, .3)); a.Next(); Assert.IsTrue(a.Free(5, 5, .3));
        }

        // step U1143: what a scene of the residents has put on the ground is in the way, however much it lies like an animal there
        [Test]
        public void ThingsOfTheScenesAreGoneRound()
        {
            var a = new Bystanders(); a.Tell(this, 5, 1, 5, 1, 0, .3, .2); a.Tell(null, 5.05, 1, 5, 1, 0, .3, .2); a.Next(); Assert.AreEqual(1, a.Count, "the animal's own likeness"); a.Tell(this, 5, 1, 5, 1, 0, .3, .2); a.Tell(null, 5.05, 1, 5, 1, 0, .3, .2, thing: true); a.Next(); Assert.AreEqual(2, a.Count, "the sawhorse beside it");
            Assert.IsTrue(Bystanders.Laid("rs_pl_horse")); Assert.IsFalse(Bystanders.Laid("cat")); foreach (var n in Bystanders.Things) Assert.IsFalse(Bystanders.Told(n), n);
        }

        // Step U1179: a flock of bustards does not settle where other animals graze already
        [TestCase(455)] [TestCase(454)]
        public void ANewFlockLooksForAnotherMeadow(int art)
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = true; land.ArtRevision = art;
            var flock = new Bustards(land, lands); Assert.IsTrue(flock.Search(20.5, 92.5, null, 12, 378, false, 0, 0, out double x, out double z, out _)); Drawn(land, x, z, .2, .13); land.Around.Next();
            Assert.IsTrue(flock.Search(20.5, 92.5, null, 12, 378, false, 0, 0, out double x2, out double z2, out _)); double far = TerraMath.JsHypot(x2 - x, z2 - z); if (art < 455) Assert.AreEqual(0, far, "as the page has it"); else Assert.Greater(far, 1.8);
        }
    }
}
