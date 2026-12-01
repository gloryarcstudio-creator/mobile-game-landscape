// Checks the hopscotch of step U103 against the running prototype: hopCell's cells (level land with its neighbours along
// the squares on its level), kidHop's place (a friend's squares first, else a path cell fit for them, else any), its
// refusals (two already, late in the evening, in the rain), kidPose's hop branch (hopping square by square, turning at the
// half-moon, hopping back, waiting aside), hopDraw's turn, and updateHops' chalk (showing while hopped on, the rain and age
// washing it off, a decoration rubbing it out) with hopM's matrix and colour.
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class HopTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Kids kids; Hops hops;
        double eve, rainK;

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
            sites.IndexBuildings();
            folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            sites.Folk = folk;
            eve = 0; rainK = 0;
            hops = new Hops(land, lands) { ChronOnce = folk.ChronOnce, Rain = over => rainK > over };
            kids = new Kids(folk, land, lands, sites) { Eve = () => eve, RainNow = () => false, Rain = over => rainK > over, Hops = hops };
        }

        string Cell(int c) => c % land.W + "," + c / land.W;

        Building House()
        {
            var house = new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = 2, Style = "cottage" };
            sites.List.Add(house); sites.IndexBuildings();
            return house;
        }

        Kids.Kid At(int k, Building b, double x, double z)
        {
            var h = kids.List[k]; h.B = b; h.Ok = true; h.X = x; h.Z = z; h.St = "home"; h.Grow = 1;
            return h;
        }

        [Test]
        public void TheCellsAndPlacesAreThePrototypes()
        {
            int n = 0; string first = "";
            for (int c = 0; c < land.N; c++) if (kids.HopCell(c)) { n++; if (n <= 3) first += Cell(c) + " "; }
            Assert.AreEqual(310, n, "hopCell over the start world");
            Assert.AreEqual("2,2 3,2 4,2 ", first);
            string[] grid = { ".ooooooo", ".ooooooo", "ooooooo.", "oooooo..", "o..o....", "o......." };
            for (int j = 13; j <= 18; j++)
            {
                var s = "";
                for (int i = 13; i <= 20; i++) s += kids.HopCell(land.Idx(i, j)) ? "o" : ".";
                Assert.AreEqual(grid[j - 13], s, "row " + j);
            }
            var house = House();
            var h = At(0, house, 16.3, 15.6);
            Assert.IsTrue(kids.Hop(h));
            Assert.AreEqual("16,15", Cell(h.Play)); Assert.AreEqual(0, h.Path.Count, "it stands there already");
            Assert.AreEqual(Kids.PK_HOP, h.Pk);
            var h2 = At(1, house, 13.4, 15.2);
            Assert.IsTrue(kids.Hop(h2));
            Assert.AreEqual("16,15", Cell(h2.Play), "to its friend's squares"); Assert.AreEqual(3, h2.Path.Count);
            var h3 = At(2, house, 17.5, 16.5);
            Assert.IsFalse(kids.Hop(h3), "two hop already");
            h2.St = "home"; h2.Pk = 0;
            eve = .61; Assert.IsFalse(kids.Hop(h3), "late in the evening"); eve = .6;
            rainK = .31; Assert.IsFalse(kids.Hop(h3), "in the rain"); rainK = .3;
            Assert.IsTrue(kids.Hop(h3));
            Assert.AreEqual("16,15", Cell(h3.Play));
        }

        [Test]
        public void APathCellComesFirst()
        {
            var house = House();
            land.Path[land.Idx(18, 16)] = 1; land.Path[land.Idx(17, 17)] = 1;   // 17,17 has no room for the squares
            var h = At(0, house, 16.3, 15.6);
            Assert.IsTrue(kids.Hop(h));
            Assert.AreEqual("18,16", Cell(h.Play)); Assert.AreEqual(3, h.Path.Count);
            Assert.AreEqual("18,16", Cell(h.Path[2])); Assert.AreEqual("walk", h.St); Assert.AreEqual("play", h.Next);
        }

        [Test]
        public void HoppingTheSquares()
        {
            // kidPose in the prototype by 16,15 (ph 1.3, t0 10): its squares turned a quarter
            var h = kids.List[3]; h.Play = land.Idx(16, 15); h.Pk = Kids.PK_HOP; h.Slot = 0; h.Ph = 1.3; h.T0 = 10; h.St = "play";
            double[][] want =
            {
                new[] { 10.7, 15.94, 15.5, 1.5707963267948966, 0.03 },                                       // waiting at the start, a little jump
                new[] { 12.0, 16.238222222222223, 15.5, 1.5707963267948966, 0.07713451316238469 },          // hopping on
                new[] { 13.85, 16.86311111111111, 15.5, 1.5707963267948966, 0.04104241719908076 },          // into the sixth square
                new[] { 14.1, 16.88, 15.5, 3.1415926535897913, 0 },                                          // turning at the half-moon
                new[] { 15.3, 16.609777777777776, 15.5, 4.71238898038469, 0.07713451316238427 },           // hopping back
                new[] { 17.0, 16.02, 15.5, 4.71238898038469, 0.11817693036146497 },                         // out past the first
                new[] { 19.0, 16.26, 15.2, 0, 0 },                                                            // waiting aside
            };
            foreach (var p in want)
            {
                kids.Pose(h, p[0], out double lift, out double hop);
                Assert.AreEqual(p[1], h.X, 1e-9, "x at " + p[0]); Assert.AreEqual(p[2], h.Z, 1e-9, "z at " + p[0]);
                Assert.AreEqual(p[3], h.Rot, 1e-9, "rot at " + p[0]); Assert.AreEqual(p[4], hop, 1e-9, "hop at " + p[0]);
                Assert.IsTrue(double.IsNaN(lift));
            }
            Assert.AreEqual(1, hops.List.Count); Assert.AreEqual(System.Math.PI / 2, hops.List[0].A, 1e-12); Assert.AreEqual(1, hops.N);
            Assert.IsTrue(folk.ChronKeys.Contains(Hops.CHRON), "the first squares go into the chronicle");
            // the second child is half a round behind
            h.Slot = 1;
            kids.Pose(h, 12.0, out _, out double hp);
            Assert.AreEqual(16.54, h.X, 1e-9); Assert.AreEqual(15.2, h.Z, 1e-9); Assert.AreEqual(0, h.Rot, 1e-9); Assert.AreEqual(0, hp);
            kids.Pose(h, 17.0, out _, out hp);
            Assert.AreEqual(15.94, h.X, 1e-9); Assert.AreEqual(15.5, h.Z, 1e-9); Assert.AreEqual(System.Math.PI / 2, h.Rot, 1e-9);
            Assert.AreEqual(1, hops.List.Count, "the same squares");
            // hopDraw's turn: Math.round(hash(i+2, j+7)*4) quarters
            int[][] turns = { new[] { 2, 2, 2 }, new[] { 3, 5, 3 }, new[] { 10, 4, 3 }, new[] { 16, 15, 1 }, new[] { 20, 13, 1 }, new[] { 6, 9, 2 }, new[] { 12, 20, 4 }, new[] { 30, 40, 0 } };
            foreach (var q in turns) Assert.AreEqual(q[2] * System.Math.PI / 2, hops.Draw(land.Idx(q[0], q[1])).A, 1e-12, q[0] + "," + q[1]);
        }

        [Test]
        public void TheChalkShowsAndWashesOff()
        {
            int c = land.Idx(16, 15);
            var h = kids.List[3]; h.Play = c; h.Pk = Kids.PK_HOP; h.St = "play";
            var d = hops.Draw(c);
            for (int q = 0; q < 5; q++) hops.Update(.1, kids.Hopping);
            Assert.AreEqual(.4, d.K, 1e-12, "showing while hopped on"); Assert.AreEqual(.5, d.Age, 1e-12);
            // hopM's matrix and colour in the prototype
            Assert.IsTrue(hops.Look(d, out double x, out double y, out double z, out double b));
            Assert.AreEqual(16.38580894470215, x, 1e-5); Assert.AreEqual(1.2140001058578491, y, 1e-5); Assert.AreEqual(15.533341407775879, z, 1e-5);
            Assert.AreEqual(.34, b, 1e-6); Assert.AreEqual(0.3332000076770782, b * .98, 1e-6);
            h.St = "home";
            hops.Update(.5, kids.Hopping); Assert.AreEqual(.4, d.K, 1e-12, "fresh chalk stays");
            d.Age = 250; hops.Update(.5, kids.Hopping); Assert.AreEqual(.3875, d.K, 1e-12, "old chalk fades");
            rainK = .31; hops.Update(.5, kids.Hopping); Assert.AreEqual(.3375, d.K, 1e-12, "the rain washes it off"); rainK = 0;
            land.Obj[c] = 3; hops.Update(.1, kids.Hopping); Assert.AreEqual(.235, d.K, 1e-12, "a decoration rubs it out"); land.Obj[c] = 0;
            Assert.AreEqual(1, hops.List.Count);
            // a new one stays its first two seconds, unseen; eight at most, the oldest going first
            var e = hops.Draw(land.Idx(5, 2));
            hops.Update(.5, kids.Hopping);
            Assert.AreEqual(0, e.K); Assert.AreEqual(2, hops.List.Count);
            Assert.IsFalse(hops.Look(e, out x, out y, out z, out b));
            for (int q = 0; q < 4; q++) hops.Update(.5, kids.Hopping);
            Assert.AreEqual(1, hops.List.Count);
            for (int q = 0; q < 10; q++) hops.Draw(land.Idx(2 + q, 2));
            Assert.AreEqual(Hops.MAX, hops.List.Count); Assert.AreEqual(4, hops.List[0].C % land.W);
        }
    }
}
