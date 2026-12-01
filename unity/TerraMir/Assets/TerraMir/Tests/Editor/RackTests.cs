// Checks the fish racks and the wind chimes of step U53 against the running prototype: the place before a rack at 14,16
// (turned a quarter; one at a time), sought only while it has work (an empty hook or a dried fish), the fish hung every
// 2.2 s after the first 1.2 s (four a visit, reaching up before each) and the first one told once, a dried fish taken
// down first, the fish drying in 260 s, each hook's place as decW58 gives it and its sway with the wind; the chimes'
// five tubes (CHM_TUBE) and how far they swing.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class RackTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; FishRacks fr;
        int toasts;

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
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, sites) { Unseat = folk.Unseat };
            fr = new FishRacks(folk, lands, decor);
            toasts = 0;
            fr.Toast += (msg, secs) => { if (msg == FishRacks.RACK_TOAST) toasts++; };
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        // the prototype's frame for a resident at the rack: its wait runs down, then rackFolk
        void Tend(Folk.Person f, double secs) { for (int k = 0; k < (int)System.Math.Round(secs / .05); k++) { f.Wait -= .05; fr.Tend(f, .05); } }

        [Test]
        public void ThePlaceAndTheWork()
        {
            int c = Put(14, 16, Folk.T_RACK);
            Assert.IsTrue(Folk.RestKind(Folk.T_RACK));
            Assert.IsTrue(fr.Need(c), "a new rack has work");
            var f = folk.People[0];
            f.X = 14.5; f.Z = 14.5; f.State = "idle";
            Assert.IsTrue(folk.SeekRest(f));
            Assert.AreEqual(c, f.RestC);
            folk.EndRest(f);

            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Rack);
            Assert.AreEqual(14.2, f.X, 1e-9); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI / 2, f.Rot, 1e-12);
            Assert.AreEqual(0.0, f.SitY, 1e-12);
            Assert.AreEqual(1.2, f.Rk, 1e-12); Assert.AreEqual(0, f.RkN);
            Assert.That(f.Wait, Is.InRange(12.0, 17.0));
            CollectionAssert.AreEqual(Enumerable.Repeat(-1.0, 8).ToArray(), fr.S[c]);
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsFalse(g.Rest, "one at a time");

            // full of fresh fish: no work; one dried or one hook empty: work
            folk.EndRest(f);
            for (int q = 0; q < 8; q++) fr.S[c][q] = 10;
            Assert.IsFalse(fr.Need(c));
            f.X = 14.5; f.Z = 14.5; f.State = "idle";
            Assert.IsFalse(folk.SeekRest(f), "nothing to do there");
            fr.S[c][3] = 261; Assert.IsTrue(fr.Need(c));
            fr.S[c][3] = -1; Assert.IsTrue(fr.Need(c));
        }

        [Test]
        public void HangingAndTakingDown()
        {
            int c = Put(14, 16, Folk.T_RACK);
            var f = folk.People[0];
            SitAt(f, c);
            f.Wait = 10;
            Tend(f, 1.0);
            Assert.AreEqual(0, f.RkN, "the first fish after 1.2 s");
            Assert.AreEqual(-.18, f.RotX, 1e-12, "reaching up");
            Tend(f, .3);
            Assert.AreEqual(1, f.RkN);
            Assert.AreEqual(0.0, f.RotX, 1e-12);
            Assert.AreEqual(0.0, fr.S[c][0], 1e-12, "the first hook");
            Assert.AreEqual(0, toasts);
            Tend(f, 8.7);   // fish at 3.4, 5.6, 7.8 s; none after the wait falls under 1.5 s
            Assert.AreEqual(4, f.RkN, "four a visit");
            CollectionAssert.AreEqual(new[] { 0.0, 0, 0, 0, -1, -1, -1, -1 }, fr.S[c]);
            Assert.AreEqual(4, fr.RackN);
            Assert.IsTrue(f.RkDone);
            Assert.IsTrue(folk.ChronKeys.Contains("rack1"));
            Assert.AreEqual(1, toasts, "the first fish is told");
            folk.EndRest(f);
            Assert.IsFalse(f.Rack);

            // dried: taken down first, then the hook is used again
            fr.S[c][2] = 300;
            var g = folk.People[1];
            SitAt(g, c);
            g.Wait = 10;
            Tend(g, 1.3);
            Assert.AreEqual(-1.0, fr.S[c][2], 1e-12, "the dried fish taken down");
            Assert.AreEqual(1, fr.RackDry); Assert.AreEqual(0, g.RkN);
            Tend(g, 2.2);
            Assert.AreEqual(0.0, fr.S[c][2], 1e-12, "a fresh one on the first empty hook");
            Assert.AreEqual(1, g.RkN);
        }

        // step U79: in the rain (k >= .3) the fish do not dry
        [Test]
        public void NotDryingInTheRain()
        {
            int c = Put(14, 16, Folk.T_RACK);
            SitAt(folk.People[0], c);
            fr.S[c][0] = 0;
            var wea = new Weather { Cur = "rain", K = .3 };
            fr.Rain = () => wea.IsRain && wea.K >= .3;
            fr.Update(.5);
            Assert.AreEqual(0.0, fr.S[c][0], 1e-12);
            wea.K = .29; fr.Update(.5);
            Assert.AreEqual(.5, fr.S[c][0], 1e-12);
            wea.Cur = "fog"; wea.K = 1; fr.Update(.5);
            Assert.AreEqual(1.0, fr.S[c][0], 1e-12);
        }

        [Test]
        public void TheFishDryAndSway()
        {
            int c = Put(14, 16, Folk.T_RACK);
            SitAt(folk.People[0], c);
            fr.S[c][0] = 0; fr.S[c][5] = 100;
            for (int k = 0; k < 10; k++) fr.Update(.5);
            Assert.AreEqual(5.0, fr.S[c][0], 1e-9); Assert.AreEqual(105.0, fr.S[c][5], 1e-9);
            Assert.AreEqual(-1.0, fr.S[c][1], 1e-12, "an empty hook stays empty");
            Assert.AreEqual(.5, FishRacks.Dried(130), 1e-12); Assert.AreEqual(1.0, FishRacks.Dried(400), 1e-12); Assert.AreEqual(0.0, FishRacks.Dried(-1), 1e-12);

            // RACK_SLOT, and hooks 0 and 5 through decW58 at 14,16 in the prototype
            double[][] slot = { new[] { -.25, .575, -.07 }, new[] { -.09, .575, -.07 }, new[] { .07, .575, -.07 }, new[] { .23, .575, -.07 },
                                new[] { -.21, .575, .07 }, new[] { -0.049999999999999996, .575, .07 }, new[] { 0.11000000000000001, .575, .07 }, new[] { .27, .575, .07 } };
            for (int q = 0; q < 8; q++) for (int e = 0; e < 3; e++) Assert.AreEqual(slot[q][e], FishRacks.SLOT[q][e], 1e-15, "slot " + q);
            fr.Fish(c, 0, 2.0, out double x, out double y, out double z, out double sw);
            Assert.AreEqual(14.332911515872208, x, 1e-6); Assert.AreEqual(1.7750000476837158, y, 1e-6); Assert.AreEqual(16.709730736962246, z, 1e-6);
            Assert.AreEqual(System.Math.Sin(2.0 * 1.7 + c) * .13 * .75, sw, 1e-12, "swaying with the wind (.25 + s)");
            fr.Fish(c, 5, 2.0, out x, out y, out z, out sw);
            Assert.AreEqual(14.472911515872209, x, 1e-6); Assert.AreEqual(16.509730736962247, z, 1e-6);
            Assert.AreEqual(System.Math.Sin(2.0 * 1.7 + 5 * 1.3 + c) * .13 * .75, sw, 1e-12);
        }

        [Test]
        public void TheWindChimes()
        {
            int c = Put(14, 16, Folk.T_CHIMES);
            Assert.IsFalse(Folk.RestKind(Folk.T_CHIMES));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_CHIMES));
            // CHM_TUBE from the prototype
            double[][] tube = {
                new[] { 0.198, 0.549, 0, 0.09 },
                new[] { 0.17865346276711971, 0.549, 0.02662926176479688, 0.11 },
                new[] { 0.1473487441329948, 0.549, 0.016459666085539587, 0.13 },
                new[] { 0.1473456944276209, 0.549, -0.016455468362622617, 0.15 },
                new[] { 0.1786485280251813, 0.549, -0.026630864856358943, 0.16999999999999998 } };
            for (int k = 0; k < 5; k++) for (int e = 0; e < 4; e++) Assert.AreEqual(tube[k][e], FishRacks.TUBE[k][e], 1e-12, "tube " + k);
            Assert.AreEqual(.135, FishRacks.ChimeAmp(.5), 1e-12);
            Assert.AreEqual(.42, FishRacks.ChimeAmp(1), 1e-12);
            FishRacks.Chime(c, 2, 3.0, .135, out double ax, out double az);
            Assert.AreEqual(.135 * System.Math.Sin(3.0 * (2.1 + 2 * .37) + c + 2), ax, 1e-12);
            Assert.AreEqual(.135 * System.Math.Cos(3.0 * (1.7 + 2 * .29) + c * 1.3 + 4), az, 1e-12);
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/rackmesh").bytes);
            CollectionAssert.AreEqual(new[] { "fish", "fish_string", "chime" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 276, 36, 72 }, list.Select(m => m.N).ToArray());
        }
    }
}
