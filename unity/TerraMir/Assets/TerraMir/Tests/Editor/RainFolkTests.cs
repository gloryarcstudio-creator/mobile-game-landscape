// Checks the residents in the rain (step U80) against the prototype's updateUmbrellas, seekGaz, gazFolk and the rain in
// seekRest and sit: the umbrellas opening at 1.8 a second in the rain (k > .3) and folding at 2.2 a second, folded in the
// gazebo, the first time in the chronicle; the decorations not taken in the rain, each at its own strength of rain (the
// samovar, the rack, the anvil, the spinning wheel, the workbench, the loom, the easel and the chopping block over .4,
// the oven over .5, the picnic table, the hammock, the archery target and gorodki over .3, the puppets over .4, the
// telescope over .3); the workbench, the rack and the anvil left at once in the rain, the grindstone not; idle residents
// going to the gazebo six times in ten in the rain and staying there while it rains (70 s at most).
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class RainFolkTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Gazebo gz; Weather wea; double eve;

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
            works.Stock.Wood = 40; works.Stock.Food = 0;
            eve = 0;
            folk.Eve = () => eve;
            gz = new Gazebo(folk);
            wea = new Weather { Cur = "rain", K = 0 };
            folk.Rain = wea.Rain;
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        void Idle(Folk.Person f, double x, double z) { f.X = x; f.Z = z; f.State = "idle"; f.Path = null; }

        [Test]
        public void TheUmbrellas()
        {
            var ub = new Umbrellas(folk);
            ub.Update(.1, false);
            Assert.AreEqual(0, ub.Shown); Assert.IsFalse(folk.ChronKeys.Contains("umb1"));

            // the rain: open at 1.8 a second, to the full
            ub.Update(.1, true);
            foreach (var f in folk.People) Assert.AreEqual(.18, f.Umb, 1e-12);
            Assert.AreEqual(folk.People.Count, ub.Shown); Assert.IsTrue(folk.ChronKeys.Contains("umb1"));
            for (int s = 0; s < 5; s++) ub.Update(.1, true);
            foreach (var f in folk.People) Assert.AreEqual(1.0, f.Umb, 1e-12);

            // in the gazebo it is folded, at 2.2 a second
            var f0 = folk.People[0];
            int c = Put(14, 16, Folk.T_GAZEBO);
            SitAt(f0, c);
            Assert.IsTrue(f0.Rest && f0.Gz);
            ub.Update(.1, true);
            Assert.AreEqual(.78, f0.Umb, 1e-12); Assert.AreEqual(1.0, folk.People[1].Umb, 1e-12);

            // the rain over: all folded, none shown
            ub.Update(.1, false);
            Assert.AreEqual(.56, f0.Umb, 1e-12); Assert.AreEqual(.78, folk.People[1].Umb, 1e-12);
            for (int s = 0; s < 5; s++) ub.Update(.1, false);
            foreach (var f in folk.People) Assert.AreEqual(0.0, f.Umb, 1e-12);
            Assert.AreEqual(0, ub.Shown);

            Assert.AreEqual(.4, Umbrellas.Rise(0), 1e-12); Assert.AreEqual(1.0, Umbrellas.Rise(1), 1e-12); Assert.AreEqual(.7, Umbrellas.Rise(.5), 1e-12);
            Assert.AreEqual(7, Umbrellas.UMB_COL.Length); Assert.AreEqual(0xd9453c, Umbrellas.UMB_COL[0]); Assert.AreEqual(0x5fc7b5, Umbrellas.UMB_COL[6]);
        }

        [Test]
        public void TheOkRules()
        {
            wea.K = .3;
            Assert.IsTrue(folk.PicOk()); Assert.IsTrue(folk.HamOk()); Assert.IsTrue(folk.GorOk()); Assert.IsTrue(folk.ArcOk()); Assert.IsTrue(folk.PupOk());
            wea.K = .31;
            Assert.IsFalse(folk.PicOk()); Assert.IsFalse(folk.HamOk()); Assert.IsFalse(folk.GorOk()); Assert.IsFalse(folk.ArcOk()); Assert.IsTrue(folk.PupOk());
            wea.K = .41;
            Assert.IsFalse(folk.PupOk());
            wea.Cur = "fog"; wea.K = 1;
            Assert.IsTrue(folk.PicOk()); Assert.IsTrue(folk.HamOk()); Assert.IsTrue(folk.GorOk()); Assert.IsTrue(folk.ArcOk()); Assert.IsTrue(folk.PupOk());
            Assert.IsFalse(folk.Wet(0), "the fog is not rain");
            eve = .75; Assert.IsFalse(folk.HamOk()); Assert.IsFalse(folk.ArcOk());
        }

        [Test]
        public void NotTakenInTheRain()
        {
            var f = folk.People[0];
            (int k, double over)[] kinds =
            {
                (Folk.T_SAMOVAR, .4), (Folk.T_RACK, .4), (Folk.T_ANVIL, .4), (Folk.T_SPIN, .4), (Folk.T_BENCHWORK, .4), (Folk.T_LOOM, .4),
                (Folk.T_EASEL, .4), (Folk.T_CHOP, .4), (Folk.T_OVEN, .5), (Folk.T_PICNIC, .3), (Folk.T_HAMMOCK, .3), (Folk.T_ARCHERY, .3), (Folk.T_GORODKI, .3)
            };
            foreach (var (k, over) in kinds)
            {
                int c = Put(20, 13, k);
                wea.K = over;
                Idle(f, 20.5, 13.5);
                Assert.IsTrue(folk.SeekRest(f), "kind " + k);
                Assert.AreEqual(c, f.RestC, "kind " + k + " at k " + over); Assert.IsTrue(f.Rest, "kind " + k + " sat down");
                folk.EndRest(f);
                wea.K = over + .01;
                Idle(f, 20.5, 13.5);
                if (folk.SeekRest(f)) Assert.AreNotEqual(c, f.RestC, "kind " + k + " in the rain");
                folk.EndRest(f);
                Put(20, 13, 0);
            }
            // the telescope: in the evening, not in the rain over .3
            eve = .5;
            int tc = Put(20, 13, Folk.T_TELESCOPE);
            wea.K = .3; Idle(f, 20.5, 13.5);
            Assert.IsTrue(folk.SeekRest(f)); Assert.AreEqual(tc, f.RestC);
            folk.EndRest(f);
            wea.K = .31; Idle(f, 20.5, 13.5);
            if (folk.SeekRest(f)) Assert.AreNotEqual(tc, f.RestC);
            folk.EndRest(f);
            // the checkers, the pottery wheel and the grindstone do not mind it
            eve = 0; wea.K = 1;
            foreach (int k in new[] { Folk.T_CHECKERS, Folk.T_POTTER, Folk.T_GRIND })
            {
                int c = Put(20, 13, k);
                Idle(f, 20.5, 13.5);
                Assert.IsTrue(folk.SeekRest(f), "kind " + k); Assert.AreEqual(c, f.RestC, "kind " + k);
                folk.EndRest(f);
                Put(20, 13, 0);
            }
        }

        [Test]
        public void LeftAtOnceInTheRain()
        {
            var f = folk.People[0];
            foreach (int k in new[] { Folk.T_BENCHWORK, Folk.T_RACK, Folk.T_ANVIL })
            {
                int c = Put(14, 16, k);
                wea.K = .41;
                SitAt(f, c);
                Assert.IsFalse(f.Rest, "kind " + k); Assert.AreEqual(-1, f.RestC); Assert.AreEqual(.3, f.Wait, 1e-12);
                wea.K = .4;
                SitAt(f, c);
                Assert.IsTrue(f.Rest, "kind " + k + " at k .4");
                folk.EndRest(f);
                Put(14, 16, 0);
            }
            int g = Put(14, 16, Folk.T_GRIND);
            wea.K = 1;
            SitAt(f, g);
            Assert.IsTrue(f.Rest && f.Grind, "the grindstone has a roof of its own");
        }

        [Test]
        public void ToTheGazebo()
        {
            int c = Put(14, 16, Folk.T_GAZEBO);
            var f = folk.People[0];
            wea.K = .3;
            for (int s = 0; s < 10; s++) { Idle(f, 14.5, 16.5); Assert.IsFalse(folk.SeekGaz(f), "not in a drizzle"); }

            // in the rain six times in ten, held at once; sitting down on the spot
            wea.K = .5;
            int went = 0;
            for (int s = 0; s < 60; s++)
            {
                Idle(f, 14.5, 16.5);
                if (folk.SeekGaz(f)) { went++; Assert.AreEqual(c, f.RestC); Assert.IsTrue(f.Rest && f.Gz); folk.EndRest(f); }
                else Assert.AreEqual(-1, f.RestC);
            }
            Assert.That(went, Is.InRange(24, 48));
            Assert.IsFalse(folk.Resting.ContainsKey(c), "every place given back");

            // a full gazebo is not sought
            folk.Resting[c] = 4;
            for (int s = 0; s < 10; s++) { Idle(f, 14.5, 16.5); Assert.IsFalse(folk.SeekGaz(f)); }
            folk.Resting.Remove(c);

            // no gazebo, no seeking
            Put(14, 16, 0);
            for (int s = 0; s < 10; s++) { Idle(f, 14.5, 16.5); Assert.IsFalse(folk.SeekGaz(f)); }
        }

        [Test]
        public void SittingOutTheRain()
        {
            int c = Put(14, 16, Folk.T_GAZEBO);
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Gz);
            wea.K = .5; f.Wait = .2;
            gz.GazFolk(f, .1, 1);
            Assert.AreEqual(1.2, f.Wait, 1e-12, "stays while it rains"); Assert.AreEqual(.1, f.GzT, 1e-12);
            f.Wait = 3; gz.GazFolk(f, .1, 1);
            Assert.AreEqual(3.0, f.Wait, 1e-12, "a longer wait is kept");
            f.GzT = 70; f.Wait = .2; gz.GazFolk(f, .1, 1);
            Assert.AreEqual(.2, f.Wait, 1e-12, "70 s at most");
            f.GzT = 0; wea.K = .3; gz.GazFolk(f, .1, 1);
            Assert.AreEqual(.2, f.Wait, 1e-12, "a drizzle does not keep them");
        }
    }
}
