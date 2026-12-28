// Checks fishing from the jetty of step U70 against the running prototype: the fisher's place at the end of the jetty
// at 2,1 (facing the water, at the deck's height over it; not on a jetty off the low shore); a bite
// after fishT, the fish leaping from .62 ahead to his hands with one splash ring, the next bite 7..17 s later; the first
// catch in the chronicle; the rod only while he fishes.
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class JettyTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; FishJumps fj; Jetty jt;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w);
            lands = Lands.FromWorld(w, land);
            works = new Earthworks(land, lands, new LandSurface(land));
            sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            sites.Folk = folk;
            folk.Spawn(5);
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, sites) { Unseat = folk.Unseat };
            folk.ShoreRot = decor.WaterRot; folk.LowShore = decor.LowShore;
            fj = new FishJumps(land, lands, sites);
            jt = new Jetty(folk, fj);
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        // step U1034: whoever is over the water on purpose was brought back to the hall in the next frame
        [TestCase(true, 0)] [TestCase(false, 0)] [TestCase(true, 455)] [TestCase(false, 455)]
        public void NobodyIsTakenAwayFromTheWater(bool fishes, int art)
        {
            land.ArtRevision = art; int c = Put(2, 1, Folk.T_JETTY); var f = folk.People[0]; SitAt(f, c); Assert.IsTrue(f.Fishing); double x = f.X, z = f.Z, a = decor.WaterRot(c);
            Assert.AreEqual(art >= 455 ? Jetty.SEAT : .66, System.Math.Sqrt((x - 2.5) * (x - 2.5) + (z - 1.5) * (z - 1.5)), 1e-9); Assert.AreEqual(art >= 455, f.Edge); Assert.AreEqual(land.CurY[c] + (art >= 455 ? Jetty.HIGH : -.035), land.StandY(f.X, f.Z) + f.SitY, 1e-9);
            Figure.Of(f, null, false, false, 1, out var stance, out var hands, out _); Assert.AreEqual(art >= 455 ? Figure.Stance.Sit : Figure.Stance.Stand, stance); Assert.AreEqual(Figure.Hands.Hold, hands);
            if (!fishes) { f.Fishing = false; f.Swim = true; }
            for (int k = 0; k < 60; k++) { folk.Update(.05, k * .05); Assert.IsTrue(f.Rest && f.RestC == c && f.X == x && f.Z == z, "taken away in frame " + k); }
            folk.EndRest(f); Assert.IsFalse(f.Edge || f.Fishing || f.Swim); Assert.AreEqual(2.5, f.X, 1e-9, "back on the jetty"); Assert.AreEqual(1.5, f.Z, 1e-9);
        }

        [Test]
        public void TheFisher()
        {
            int c = Put(2, 1, Folk.T_JETTY);
            Assert.IsTrue(Folk.RestKind(Folk.T_JETTY));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_JETTY));
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Fishing);
            // .66 out toward the water (waterRot π), the deck's height over the water
            Assert.AreEqual(2.5, f.X, 1e-9); Assert.AreEqual(.84, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI, f.Rot, 1e-12);
            Assert.AreEqual(0.32883396524341957, f.SitY, 1e-6);
            Assert.That(f.FishT, Is.InRange(4.0, 11.0)); Assert.That(f.Wait, Is.InRange(16.0, 30.0));
            var g = folk.People[1];   // (one at a time comes from the goal: the prototype's sit does not turn a second away)
            var L = new List<Folk.Person>();
            jt.Fishers(L);
            CollectionAssert.AreEqual(new[] { f }, L, "the rod in his hands");

            // waiting for a bite
            f.FishT = 1.5; f.Y = 1.3;
            jt.FishFolk(f, 1, 2);
            Assert.AreEqual(.5, f.FishT, 1e-12); Assert.AreEqual(0, fj.Jumps);
            // a bite: the fish from the water .62 ahead to his hands, one ring
            jt.FishFolk(f, 1, 2);
            Assert.AreEqual(1, fj.Jumps); Assert.AreEqual(1, fj.Rings); Assert.AreEqual(1, jt.Caught);
            Assert.That(f.FishT, Is.InRange(7.0, 17.0));
            var q = fj.FishJ[0];
            Assert.AreEqual(2.5, q.X0, 1e-9); Assert.AreEqual(.84 - .62, q.Z0, 1e-9); Assert.AreEqual(2.5, q.X1, 1e-9); Assert.AreEqual(.84 - .12, q.Z1, 1e-9);
            Assert.AreEqual(Waterwheel.WaterY(2), q.Y0, 1e-12); Assert.AreEqual(1.6, q.Y1, 1e-12);
            Assert.AreEqual(.8, q.Dur, 1e-12); Assert.AreEqual(.35, q.H, 1e-12); Assert.IsTrue(q.C);
            Assert.IsTrue(folk.ChronKeys.Contains("fish1"));
            fj.Update(.9, 3);
            Assert.AreEqual(1, fj.Rings, "caught: no ring where it lands");

            folk.EndRest(f);
            Assert.IsFalse(f.Fishing);
            jt.Fishers(L);
            Assert.AreEqual(0, L.Count);

            // a jetty off the low shore is no place to fish
            int e = Put(20, 20, Folk.T_JETTY);
            Assert.IsFalse(decor.LowShore(e));
            SitAt(g, e);
            Assert.IsFalse(g.Rest);
        }
    }
}
