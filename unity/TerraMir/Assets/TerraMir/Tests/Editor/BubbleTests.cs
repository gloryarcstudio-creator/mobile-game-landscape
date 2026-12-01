// Checks the soap bubbles of step U102 against the running prototype: kidBubble's place (a free cell of land, the one it
// stands on when that will do), its refusals (two already, late in the evening, in the rain), kidPose's bubble branch
// (dipping the wand, blowing six bubbles once a round, jumping after them, the second child's side), and updateBubbles'
// drift with the wind and the drawn bubble (bubM's matrix) until they pop.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BubbleTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Kids kids; Bubbles bubs; Wind wind;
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
            wind = new Wind { A = .7, S = .4 };
            bubs = new Bubbles { Wind = wind, ChronOnce = folk.ChronOnce };
            kids = new Kids(folk, land, lands, sites) { Eve = () => eve, RainNow = () => false, Rain = over => rainK > over, Bubbles = bubs, Wind = wind };
        }

        string Cell(int c) => c % land.W + "," + c / land.W;

        Kids.Kid At(int k, Building b, double x, double z)
        {
            var h = kids.List[k]; h.B = b; h.Ok = true; h.X = x; h.Z = z; h.St = "home"; h.Grow = 1;
            return h;
        }

        [Test]
        public void ToAFreeCellOfLand()
        {
            var house = new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = 2, Style = "cottage" };
            sites.List.Add(house); sites.IndexBuildings();
            var h = At(0, house, 16.3, 15.6);
            Assert.IsTrue(kids.Bubble(h));
            Assert.AreEqual("16,15", Cell(h.Play)); Assert.AreEqual(0, h.Path.Count, "it stands there already");
            Assert.AreEqual(Kids.PK_BUBBLE, h.Pk); Assert.AreEqual(-1.0, h.Lc); Assert.AreEqual("walk", h.St); Assert.AreEqual("play", h.Next);
            var h2 = At(1, house, 13.4, 15.2);
            Assert.IsTrue(kids.Bubble(h2));
            Assert.AreEqual("13,15", Cell(h2.Play)); Assert.AreEqual(0, h2.Path.Count);
            var h3 = At(2, house, 17.5, 16.5);
            Assert.IsFalse(kids.Bubble(h3), "two blow bubbles already");
            h2.St = "home"; h2.Pk = 0;
            eve = .61; Assert.IsFalse(kids.Bubble(h3), "late in the evening"); eve = .6;
            rainK = .41; Assert.IsFalse(kids.Bubble(h3), "in the rain"); rainK = .4;
            Assert.IsTrue(kids.Bubble(h3));
            Assert.AreEqual("17,16", Cell(h3.Play));
            // a cell with a path, a decoration or a building will not do
            int c = land.Idx(17, 16);
            land.Path[c] = 1; h3.St = "home"; h3.Pk = 0;
            Assert.IsTrue(kids.Bubble(h3)); Assert.AreEqual("18,16", Cell(h3.Play)); Assert.AreEqual(1, h3.Path.Count);
            land.Path[c] = 0;
        }

        [Test]
        public void BlowingBubbles()
        {
            // kidPose in the prototype by 14,16 (ph 1.3, t0 10, wind .7)
            var h = kids.List[3]; h.Play = land.Idx(14, 16); h.Pk = Kids.PK_BUBBLE; h.Slot = 0; h.Ph = 1.3; h.T0 = 10; h.Lc = -1; h.St = "play";
            kids.Pose(h, 10.5, out double lift, out double hop);
            Assert.AreEqual(14.32, h.X, 1e-9); Assert.AreEqual(16.4, h.Z, 1e-9); Assert.AreEqual(0.9798229714410671, h.Rot, 1e-9);
            Assert.AreEqual(1.17, lift, 1e-6, "the wand dips"); Assert.AreEqual(0, hop);
            kids.Pose(h, 11.05, out lift, out hop);
            Assert.IsTrue(double.IsNaN(lift)); Assert.AreEqual(0.851993215862756, h.Rot, 1e-9); Assert.AreEqual(-1.0, h.Lc); Assert.AreEqual(0, bubs.List.Count);
            kids.Pose(h, 11.5, out lift, out hop);
            Assert.AreEqual(0.7298833161558138, h.Rot, 1e-9); Assert.AreEqual(0.0, h.Lc); Assert.AreEqual(6, bubs.List.Count);
            for (int k = 0; k < 6; k++)
            {
                var b = bubs.List[k];
                Assert.AreEqual(14.406681748484537, b.X, 1e-9); Assert.AreEqual(1.46, b.Y, 1e-6); Assert.AreEqual(16.49688278732398, b.Z, 1e-9);
                Assert.AreEqual(.03, b.Vy); Assert.AreEqual(k * .2, b.D, 1e-12);
                Assert.That(b.L, Is.InRange(3.0, 6.5)); Assert.That(b.S, Is.InRange(.6, 1.4)); Assert.That(b.Ph, Is.InRange(0.0, 6.0)); Assert.That(b.Col, Is.InRange(0, 4));
            }
            Assert.AreEqual(1, bubs.N); Assert.IsFalse(folk.ChronKeys.Contains(Bubbles.CHRON));
            kids.Pose(h, 11.9, out lift, out hop);
            Assert.AreEqual(6, bubs.List.Count, "once a round"); Assert.AreEqual(0, hop);
            kids.Pose(h, 13.2, out lift, out hop);
            Assert.AreEqual(0.3407965990701521, h.Rot, 1e-9); Assert.AreEqual(0.03294965073773764, hop, 1e-9);
            kids.Pose(h, 14.3, out lift, out hop);
            Assert.AreEqual(1.17, lift, 1e-6, "the next round");
            // the second child stands on the other side
            h.Slot = 1;
            kids.Pose(h, 12.0, out lift, out hop);
            Assert.AreEqual(14.68, h.X, 1e-9); Assert.AreEqual(16.6, h.Z, 1e-9); Assert.AreEqual(0.591295749435623, h.Rot, 1e-9); Assert.IsTrue(double.IsNaN(lift));
            kids.Pose(h, 13.0, out lift, out hop);
            Assert.AreEqual(0.36886941236573845, h.Rot, 1e-9); Assert.AreEqual(1.17, lift, 1e-6);
            // the second round goes into the chronicle
            h.Slot = 0; kids.Pose(h, 15.5, out lift, out hop);
            Assert.AreEqual(1.0, h.Lc); Assert.AreEqual(12, bubs.List.Count); Assert.AreEqual(2, bubs.N);
            Assert.IsTrue(folk.ChronKeys.Contains(Bubbles.CHRON));
        }

        [Test]
        public void TheWindCarriesThemOff()
        {
            // updateBubbles in the prototype: one bubble, the wind a .7, s .4, 20 + .05 a frame
            bubs.List.Add(new Bubbles.Bubble { X = 14.5, Y = 1.5, Z = 16.5, Vy = .03, D = .1, L = 3.2, S = 1.1, Ph = 2, Col = 3 });
            double t = 20;
            for (int q = 0; q < 12; q++) { t += .05; bubs.Update(.05); }
            var b = bubs.List[0];
            Assert.AreEqual(.5, b.T, 1e-9); Assert.AreEqual(0, b.D, 1e-12);
            Assert.AreEqual(14.51537134174169, b.X, 1e-9); Assert.AreEqual(1.517553710426802, b.Y, 1e-9); Assert.AreEqual(16.518249499931642, b.Z, 1e-9);
            Assert.AreEqual(0.05229669473194954, b.Vx, 1e-9); Assert.AreEqual(0.038946815165742485, b.Vy, 1e-9); Assert.AreEqual(0.06208882366772944, b.Vz, 1e-9);
            // bubM's matrix: the scale on the diagonal, then the place
            Assert.IsTrue(Bubbles.Look(b, t, out double x, out double y, out double z, out double sx, out double s));
            Assert.AreEqual(1.0964984893798828, sx, 1e-6); Assert.AreEqual(1.1, s, 1e-6);
            Assert.AreEqual(14.492144584655762, x, 1e-5); Assert.AreEqual(1.5049916505813599, y, 1e-5); Assert.AreEqual(16.541475296020508, z, 1e-5);
            for (int q = 0; q < 70; q++) { t += .05; bubs.Update(.05); }
            Assert.AreEqual(0, bubs.List.Count, "popped");
            // a bubble waiting its turn is not drawn; sixty at most, the oldest going first
            var w = new Bubbles.Bubble { D = .2 };
            Assert.IsFalse(Bubbles.Look(w, t, out x, out y, out z, out sx, out s));
            for (int k = 0; k < 11; k++) bubs.Blow(k, 1, 1);
            Assert.AreEqual(Bubbles.MAX, bubs.List.Count);
            Assert.AreEqual(1.0, bubs.List[0].X, "the first blowing's bubbles are gone");
            Assert.IsTrue(bubs.List.All(q => q.L >= 3 && q.L <= 6.5));
        }
    }
}
