// Checks the green ground of step U682 (Core/Turf.cs): on the U455 island the lowest terrace, the sand, the rocks and the snow are not a meadow; the
// scenes and plants that need grass keep to it once LandShape.Turf is set, and take any open ground, as on the page, while it is not.
using System;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class TurfTests
    {
        static LandShape World()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            return LandShape.FromWorld(w);
        }

        // a cell of the lowest terrace by the water, high enough to stand on
        static int Beach(LandShape land, Turf turf)
        {
            for (int c = 0; c < land.N; c++) if (land.Heights[c] == 2 && land.Climate[c] == 0 && turf.Dry(c) == 0 && land.StandY(c % land.W + .5, c / land.W + .5) > LandShape.WATER + .2) return c; return -1;
        }

        // how many of the eight cells round it are land
        static int Lands(LandShape land, int c, int far) { int n = 0; for (int b = -far; b <= far; b++) for (int a = -far; a <= far; a++) if ((a != 0 || b != 0) && land.Inb(c % land.W + a, c / land.W + b) && land.Heights[c + b * land.W + a] >= 2) n++; return n; }

        [Test]
        public void TheBeachIsNotAMeadow()
        {
            var land = World(); Assert.GreaterOrEqual(land.ArtRevision, 455);
            Assert.IsTrue(land.Green(land.Idx(30, 4)), "without the rule any ground is green");
            var turf = new Turf(land); land.Turf = turf.Green; int green = 0, low = 0;
            for (int c = 0; c < land.N; c++) if (land.Green(c)) { green++; if (land.Heights[c] < 3) { low++; Assert.AreEqual(2, land.Heights[c]); Assert.AreEqual(8, Lands(land, c, 1), "no water beside it"); } }
            Assert.Greater(low, 400, "step U982: the lowlands are green as well");
            Assert.Greater(green, 1200, "there is grass left");
            Assert.IsFalse(land.Green(Beach(land, turf)), "the beach");
            Assert.IsTrue(land.Green(land.Idx(15, 12)), "the home meadow");
            Assert.IsFalse(land.Green(land.Idx(12, 56)), "the snow");
            int h = land.Idx(15, 12), was = land.Heights[h]; land.SetLevel(h, 2); Assert.IsTrue(land.Green(h), "a dell far from the sea"); land.SetLevel(h + 1, 1); Assert.IsFalse(land.Green(h), "with a pond beside it"); land.SetLevel(h, was); Assert.IsTrue(land.Green(h));
        }

        [Test]
        public void BerriesGrowOnGrassOrAtLeastOnDryLand()
        {
            var land = World(); var turf = new Turf(land); int grass = land.Idx(15, 12), beach = Beach(land, turf), wet = -1;
            for (int c = 0; c < land.N && wet < 0; c++) if (land.Heights[c] == 2 && land.StandY(c % land.W + .5, c / land.W + .5) < LandShape.WATER) wet = c;
            Assert.GreaterOrEqual(wet, 0, "some shore cells slope into the sea");
            int Of(params int[] spots) { int k = 0; return turf.Edge(() => k < spots.Length ? spots[k++] : -1); }
            Assert.AreEqual(grass, Of(beach, grass)); Assert.AreEqual(beach, Of(wet, beach)); Assert.AreEqual(-1, Of(wet, wet, wet)); Assert.AreEqual(-1, Of());
            Assert.AreEqual(beach, Of(wet, beach, wet, grass), "three tries");
        }

        // the rig's lawn, green only east of a line, or nowhere
        static readonly Func<SceneRig, ResidentScene>[] SCENES =
        {
            r => new Scythe(r.land, r.lands, r.sites, r.folk), r => new WreathMakers(r.land, r.lands, r.sites, r.folk), r => new Ploughing(r.land, r.lands, r.sites, r.folk),
        };

        [TestCase(0), TestCase(1), TestCase(2)]
        public void ScenesKeepToTheGrass(int which)
        {
            int Go(Func<int, int, bool> green)
            {
                var rig = new SceneRig(); var s = SCENES[which](rig); rig.Wire(s, 7); s.Phase = () => .4;
                if (green != null) rig.land.Turf = c => green(c % rig.land.W, c / rig.land.W);
                bool on = s is Scythe a ? a.Start(true) : s is WreathMakers b ? b.Start(true) : ((Ploughing)s).Start(true);
                if (!on) return -1;
                if (s is Ploughing p) { foreach (int c in p.Cells) Assert.IsTrue(rig.land.Green(c)); return p.Cells[0]; }
                Assert.IsTrue(rig.land.Green(s.C)); return s.C;
            }
            int page = Go(null); Assert.GreaterOrEqual(page, 0, "the page's place");
            int x = page % new SceneRig().land.W;
            Assert.GreaterOrEqual(Go((i, j) => i > x + 1 || i < x - 1), 0, "another place"); Assert.AreEqual(-1, Go((i, j) => false), "no grass, no scene");
        }

        [Test]
        public void MowersAndMoles()
        {
            var rig = new SceneRig(); var hay = new Haymaking(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(hay, 56); hay.Rand = () => 0;
            for (int j = 11; j <= 17; j++) for (int i = 10; i <= 16; i++) rig.land.Path[rig.land.Idx(i, j)] = 1;   // as in HaymakingTests
            rig.land.Turf = c => false; Assert.IsFalse(hay.Wander(rig.folk.People[0]), "nothing to mow on sand");
            rig.land.Turf = null; Assert.IsTrue(hay.Wander(rig.folk.People[0]));

            var moles = new Moles(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(moles, 55); moles.Phase = () => .4;
            rig.land.Turf = c => c % rig.land.W > 14; for (int k = 0; k < 1200; k++) moles.Update(.05, 20 + k * .05);
            Assert.Greater(moles.Heaps.Count, 2); foreach (var h in moles.Heaps) Assert.IsTrue(rig.land.Green(h.C));
        }

        [Test]
        public void DandelionsAndGrasshoppers()
        {
            var rig = new SceneRig(); var d = new Dandelions(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(d, 103); d.Phase = () => .1; d.CamDist = () => 20;
            int Count(Func<int, bool> green) { rig.land.Turf = green; for (int k = 0; k < 100; k++) d.Update(.05, 20 + k * .05); return d.Stem.N; }
            int all = Count(null), some = Count(c => c % rig.land.W > 14), none = Count(c => false);
            Assert.Greater(all, some); Assert.Greater(some, 0); Assert.AreEqual(0, none);
        }
    }
}
