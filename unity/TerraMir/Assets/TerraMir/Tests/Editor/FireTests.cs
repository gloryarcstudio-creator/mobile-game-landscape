// Checks the fire pit (step U50) against the running prototype: four places round a pit at 14,16 as sit(f) gives them
// in the evening (eve .5: 18..32 s), the fifth turned away; the evening's fire sought first (fireRest, 12 cells); the
// pit lighting up and going out (fpK); the player with the lowest place and the others swaying (fireFolk at t 3.7);
// the flames' matrix, the glow's colour and the four sparks of updateFirePits at t 3.7 with the pit fully lit; and the
// first accordion told once.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class FireTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; FirePits pits; double eve; List<string> said;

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
            eve = .5;
            folk.Eve = () => eve;
            pits = new FirePits(folk, land, lands);
            said = new List<string>();
            pits.Toast += m => said.Add(m);
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        // the four sit down one after another, as the probe sat them
        int SitFour()
        {
            int c = Put(14, 16, Folk.T_FIREPIT);
            for (int q = 0; q < 4; q++)
            {
                var f = folk.People[q];
                folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c;
                folk.Sit(f);
            }
            return c;
        }

        [Test]
        public void FourRoundThePit()
        {
            int c = SitFour();
            CollectionAssert.AreEqual(new[] { c }, folk.FireCells());
            // seat, x, z, rotation.y from the prototype's sit(f)
            double[][] want = {
                new[] { 0, 14.825269119345812, 16.174730880654188, 5.497787143782138 },
                new[] { 1, 14.174730880654188, 16.174730880654188, 7.0685834705770345 },
                new[] { 2, 14.174730880654188, 16.825269119345812, 8.63937979737193 },
                new[] { 3, 14.825269119345812, 16.825269119345812, 10.210176124166829 } };
            for (int q = 0; q < 4; q++)
            {
                var f = folk.People[q];
                Assert.IsTrue(f.Rest && f.Fpit, "sits " + q);
                Assert.AreEqual((int)want[q][0], f.Seat);
                Assert.AreEqual(want[q][1], f.X, 1e-9, "x " + q);
                Assert.AreEqual(want[q][2], f.Z, 1e-9, "z " + q);
                Assert.AreEqual(want[q][3], f.Rot, 1e-9, "rotation " + q);
                Assert.AreEqual(.09, f.SitY, 1e-12);
                Assert.That(f.Wait, Is.InRange(18.0, 32.0), "longer in the evening");
            }
            var e = folk.People[4];
            folk.Resting[c] = 5; e.RestC = c;
            folk.Sit(e);
            Assert.IsFalse(e.Rest, "no fifth place");
            Assert.AreEqual(-1, e.RestC); Assert.AreEqual(-1, e.Seat);
            Assert.AreEqual(.3, e.Wait, 1e-12);
            Assert.AreEqual(4, folk.Resting[c]);

            folk.EndRest(folk.People[1]);
            Assert.IsFalse(folk.People[1].Fpit); Assert.AreEqual(-1, folk.People[1].Seat);
            folk.Resting[c] = 4; e.RestC = c;
            folk.Sit(e);
            Assert.AreEqual(1, e.Seat, "the place that came free");
            eve = 0;
            var g = folk.People[1]; folk.Resting[c] = 5; g.RestC = c;
            folk.EndRest(e); folk.Resting[c] = 4; g.RestC = c;
            folk.Sit(g);
            Assert.That(g.Wait, Is.InRange(10.0, 18.0), "shorter by day");
        }

        [Test]
        public void TheEveningsFireFirst()
        {
            int pit = Put(14, 16, Folk.T_FIREPIT);
            int bench = Put(20, 13, Folk.T_BENCH);
            var f = folk.People[0]; f.X = 20.5; f.Z = 13.5; f.State = "idle";
            int fire = 0;
            for (int k = 0; k < 40; k++)
            {
                Assert.IsTrue(folk.SeekRest(f));
                if (f.RestC == pit) fire++; else Assert.AreEqual(bench, f.RestC);
                folk.EndRest(f); f.State = "idle"; f.Path = null;
            }
            Assert.That(fire, Is.InRange(20, 40), "three times in four to the fire, though the bench is right here");
            eve = .3;
            for (int k = 0; k < 10; k++) { Assert.IsTrue(folk.SeekRest(f)); Assert.AreEqual(bench, f.RestC, "not yet evening: the nearest"); folk.EndRest(f); }
            Assert.IsTrue(folk.FireRest(f), "fireRest itself reaches 12 cells");
            Put(14, 16, 0); int far = Put(8, 15, Folk.T_FIREPIT);
            Assert.IsTrue(folk.FireRest(f) && f.RestC == far, "12 cells away");
            folk.EndRest(f);
            Put(8, 15, 0); Put(7, 15, Folk.T_FIREPIT);
            Assert.IsFalse(folk.FireRest(f), "13 cells away");
        }

        // step U79: the rain (k > .45) puts it out slowly; the fog does not
        [Test]
        public void TheRainPutsItOut()
        {
            int c = SitFour();
            var wea = new Weather { Cur = "rain", K = .46 };
            pits.Rain = wea.Rain;
            pits.Update(.05, eve);
            Assert.AreEqual(0.0, pits.K[c], 1e-12, "not lit in the rain");
            wea.K = .45;
            pits.Update(.05, eve);
            Assert.AreEqual(.04, pits.K[c], 1e-12, "lit at k .45");
            wea.K = .8;
            pits.Update(.05, eve);
            Assert.AreEqual(.04 * .96, pits.K[c], 1e-12, "going out slowly");
            wea.Cur = "fog";
            pits.Update(.05, eve);
            Assert.AreEqual(.04 * .96 + (1 - .04 * .96) * .04, pits.K[c], 1e-12, "the fog does not put it out");
        }

        [Test]
        public void ItLightsUpAndOneOfThemPlays()
        {
            int c = SitFour();
            pits.Update(.05, eve);
            Assert.AreEqual(.04, pits.K[c], 1e-12, "lights up slowly");
            Assert.AreEqual(0, pits.Players.Count, "not yet a good fire");
            double k = .04;
            for (int s = 0; s < 40; s++) { pits.Update(.05, eve); k += (1 - k) * .04; }
            Assert.AreEqual(k, pits.K[c], 1e-12);
            Assert.AreEqual(1, pits.Players.Count);
            Assert.AreSame(folk.People[0], pits.Players[0], "the one in the lowest place plays");
            Assert.IsTrue(folk.People[0].Acc);
            Assert.IsFalse(folk.People.Skip(1).Any(f => f.Acc));
            CollectionAssert.AreEqual(new[] { FirePits.FIRE_TOAST }, said);
            Assert.IsTrue(folk.ChronKeys.Contains("fire1"));
            double t = 3.7;
            for (int q = 0; q < 4; q++) folk.FireFolk(folk.People[q], t);
            Assert.AreEqual(0.0, folk.People[0].RotZ, 1e-12, "the player does not sway");
            for (int q = 1; q < 4; q++) Assert.AreEqual(System.Math.Sin(t * 2.6 + folk.People[q].Ph) * .07, folk.People[q].RotZ, 1e-12);
            for (int s = 0; s < 40; s++) pits.Update(.05, eve);
            Assert.AreEqual(1, said.Count, "told once");

            folk.EndRest(folk.People[0]);
            pits.Update(.05, eve);
            Assert.AreSame(folk.People[1], pits.Players[0], "the next lowest takes over");
            Assert.IsFalse(folk.People[0].Acc);
            for (int q = 2; q < 4; q++) folk.EndRest(folk.People[q]);
            pits.Update(.05, eve);
            Assert.AreEqual(0, pits.Players.Count, "one alone does not play");

            eve = .2;
            double before = pits.K[c];
            pits.Update(.05, eve);
            Assert.AreEqual(before - before * .04, pits.K[c], 1e-12, "goes out slowly");
        }

        [Test]
        public void FlamesGlowAndSparksAsThePrototype()
        {
            double t = 3.7;
            FirePits.Flame(14, 16, 1, t, out double rot, out double sx, out double sy, out double sz);
            // FP_FL's matrix after updateFirePits(.05, 3.7): elements 0, 2, 5, 8, 10 (Float32)
            Assert.AreEqual(-0.42646524310112, sx * System.Math.Cos(rot), 2e-6);
            Assert.AreEqual(0.9371720552444458, -sx * System.Math.Sin(rot), 2e-6);
            Assert.AreEqual(1.0112836360931396, sy, 2e-6);
            Assert.AreEqual(-0.8321042656898499, sz * System.Math.Sin(rot), 2e-6);
            Assert.AreEqual(-0.3786535859107971, sz * System.Math.Cos(rot), 2e-6);
            Assert.AreEqual(0.6621949076652527, FirePits.Glow(14, 16, 1, t), 2e-6, "fpGCol's red");
            // fpSPos less the pit (14.402911186218262, 1.2000000476837158, 16.45973014831543), and fpSCol's red
            double px = 14.402911186218262, py = 1.2000000476837158, pz = 16.45973014831543;
            double[][] sp = {
                new[] { 14.382829666137695, 2.4463961124420166, 16.543140411376953, 0.004477300215512514 },
                new[] { 14.375784873962402, 1.6213961839675903, 16.450481414794922, 0.6673462390899658 },
                new[] { 14.400630950927734, 1.8963961601257324, 16.494539260864258, 0.32138994336128235 },
                new[] { 14.490899085998535, 2.171396255493164, 16.480091094970703, 0.10043361783027649 } };
            for (int q = 0; q < 4; q++)
            {
                FirePits.Spark(14, 16, q, 1, t, out double dx, out double dy, out double dz, out double e);
                Assert.AreEqual(sp[q][0] - px, dx, 4e-6, "spark x " + q);
                Assert.AreEqual(sp[q][1] - py, dy, 4e-6, "spark y " + q);
                Assert.AreEqual(sp[q][2] - pz, dz, 4e-6, "spark z " + q);
                Assert.AreEqual(sp[q][3], e, 2e-6, "spark brightness " + q);
            }
            int c = land.Idx(14, 16);
            Assert.AreEqual(py, land.CurY[c], 1e-6);
            Assert.AreEqual(px, 14.5 + TerraMath.Wdx(14.5, 16.5), 2e-6);
            Assert.AreEqual(pz, 16.5 + TerraMath.Wdz(14.5, 16.5), 2e-6);
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/firemesh").bytes);
            CollectionAssert.AreEqual(new[] { "flame", "accordion" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 153, 252 }, list.Select(m => m.N).ToArray());
        }
    }
}
