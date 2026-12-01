// Checks the jump rope of step U107 against the running prototype: kidRope's place (to a friend's rope, else a free cell
// of land of its own), its refusals (two already, late in the day, in the rain), kidPose's jrope branch (side by side
// across the cell's own turn, the rope over and under nine times in 5.6 s with a jump each time it passes the feet, a
// rest, the jumps counted and the twelfth told), and where updateJRope draws the rope.
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class RopeTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Kids kids;
        double eve, rainK; int toasts;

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
            eve = 0; rainK = 0; toasts = 0;
            kids = new Kids(folk, land, lands, sites) { Eve = () => eve, RainNow = () => false, Rain = over => rainK > over, Nets = new Nets() };
            kids.Toast += (msg, secs) => { if (msg == Kids.ROPE_TOAST) toasts++; };
        }

        string Cell(int c) => c % land.W + "," + c / land.W;

        Kids.Kid At(int k, Building b, double x, double z)
        {
            var h = kids.List[k]; h.B = b; h.Ok = true; h.X = x; h.Z = z; h.St = "home"; h.Grow = 1;
            return h;
        }

        [Test]
        public void ToAFriendsRopeOrAFreeCell()
        {
            var house = new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = 2, Style = "cottage" };
            sites.List.Add(house); sites.IndexBuildings();
            var h0 = At(0, house, 16.3, 15.6);
            Assert.IsTrue(kids.Rope(h0));
            Assert.AreEqual("16,15", Cell(h0.Play)); Assert.AreEqual(0, h0.Path.Count); Assert.AreEqual(Kids.PK_ROPE, h0.Pk);
            Assert.AreEqual(3.7699111843077517, h0.Jp, 1e-12); Assert.AreEqual(-1.0, h0.Lc);
            var h1 = At(1, house, 13.4, 15.2);
            Assert.IsTrue(kids.Rope(h1));
            Assert.AreEqual("16,15", Cell(h1.Play), "to its friend's rope"); Assert.AreEqual(3, h1.Path.Count);
            var h2 = At(2, house, 17.5, 16.5);
            Assert.IsFalse(kids.Rope(h2), "two already");
            h1.St = "home"; h1.Pk = 0;
            eve = .63; Assert.IsFalse(kids.Rope(h2), "late in the day"); eve = .61;
            rainK = .31; Assert.IsFalse(kids.Rope(h2), "in the rain"); rainK = 0; eve = 0;
            Assert.IsTrue(kids.Rope(h2));
            Assert.AreEqual("16,15", Cell(h2.Play)); Assert.AreEqual(2, h2.Path.Count);
            h0.St = "home"; h0.Pk = 0; h2.St = "home"; h2.Pk = 0;
            var h3 = At(3, house, 20.5, 14.5);
            Assert.IsTrue(kids.Rope(h3));
            Assert.AreEqual("20,14", Cell(h3.Play), "a free cell of its own"); Assert.AreEqual(0, h3.Path.Count);
        }

        // kidPose in the prototype at 16,15 (ph 1.3, t0 10), frames of .05, every 17th: t, x, z, rot, jp, hop, lc, jumps
        static readonly double[][] TRACE =
        {
            new[] { 10.85, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 12.353191112865701, 0.0, 1.0, 1.0 },
            new[] { 11.7, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 20.93647104142365, 0.009014557860959114, 2.0, 2.0 },
            new[] { 12.55, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 29.5197509699816, 0.0024499620818794407, 4.0, 4.0 },
            new[] { 13.4, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 38.10303089853955, 0.0, 5.0, 5.0 },
            new[] { 14.25, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 46.6863108270975, 0.055735225300270586, 6.0, 6.0 },
            new[] { 15.1, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 55.26959075565545, 0.0, 8.0, 8.0 },
            new[] { 15.95, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 3.7699111843077517, 0.0, 9.0, 9.0 },
            new[] { 16.8, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 3.7699111843077517, 0.0, 9.0, 9.0 },
            new[] { 17.65, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 4.274810003635785, 0.005706681239306431, 9.0, 9.0 },
            new[] { 18.5, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 12.858089932193733, 0.0, 21.0, 10.0 },
            new[] { 19.35, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 21.441369860751685, 0.04648990120013564, 22.0, 11.0 },
            new[] { 20.2, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 30.024649789309635, 0.0, 24.0, 13.0 },
            new[] { 21.05, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 38.607929717867584, 0.0, 25.0, 14.0 },
            new[] { 21.9, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 47.19120964642554, 0.07449150044177293, 27.0, 16.0 },
            new[] { 22.75, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 55.774489574983484, 0.0, 28.0, 17.0 },
            new[] { 23.6, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 3.7699111843077517, 0.0, 29.0, 18.0 },
            new[] { 24.45, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 3.7699111843077517, 0.0, 29.0, 18.0 },
            new[] { 25.3, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 4.7797088229638165, 0.0, 29.0, 18.0 },
            new[] { 26.15, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 13.362988751521767, 0.0, 41.0, 19.0 },
            new[] { 27.0, 16.33382410967999, 15.611290491401341, 0.5901100409029169, 21.946268680079715, 0.07477366802612236, 42.0, 20.0 },
        };

        [Test]
        public void JumpingTheRope()
        {
            var h = kids.List[4]; h.Play = land.Idx(16, 15); h.Pk = Kids.PK_ROPE; h.Slot = 0; h.Ph = 1.3; h.T0 = 10; h.St = "play"; h.Jp = 1.2 * System.Math.PI; h.Lc = -1;
            double t = 10; int e = 0;
            for (int q = 0; q < 340; q++)
            {
                t += .05;
                kids.Pose(h, t, out double lift, out double hop);
                if (q == 239) { Assert.IsTrue(folk.ChronKeys.Contains(Kids.ROPE_CHRON), "the twelfth jump"); Assert.AreEqual(1, toasts); }
                if (q % 17 != 16) continue;
                var p = TRACE[e++]; string at = " at " + p[0];
                Assert.AreEqual(p[1], h.X, 1e-9, "x" + at); Assert.AreEqual(p[2], h.Z, 1e-9, "z" + at); Assert.AreEqual(p[3], h.Rot, 1e-9, "rot" + at);
                Assert.AreEqual(p[4], h.Jp, 1e-9, "jp" + at); Assert.IsTrue(double.IsNaN(lift)); Assert.AreEqual(p[5], hop, 1e-9, "hop" + at);
                Assert.AreEqual(p[6], h.Lc, "lc" + at); Assert.AreEqual((int)p[7], kids.JrN, "jumps" + at);
                if (p[7] < 12) Assert.IsFalse(folk.ChronKeys.Contains(Kids.ROPE_CHRON), "not yet" + at);
            }
            Assert.AreEqual(20, e); Assert.AreEqual(20, kids.JrN); Assert.AreEqual(1, toasts, "told once");
            // the second child stands across from the first
            h.Slot = 1;
            kids.Pose(h, 13.3, out _, out double hp);
            Assert.AreEqual(16.66617589032001, h.X, 1e-9); Assert.AreEqual(15.388709508598659, h.Z, 1e-9); Assert.AreEqual(0.5901100409029169, h.Rot, 1e-9);
            Assert.AreEqual(54.25979311700087, h.Jp, 1e-9); Assert.AreEqual(0.021360804826833647, hp, 1e-9); Assert.AreEqual(8.0, h.Lc);
        }

        [Test]
        public void TheRopeInTheirHands()
        {
            // jrM in the prototype for a child drawn at y 1.3 at 16.4, 15.6, grown .9
            var h = kids.List[4]; h.Y = 1.3; h.Grow = .9; h.X = 16.4; h.Z = 15.6;
            Nets.RopeAt(h, out double x, out double y, out double z);
            Assert.AreEqual(16.274864196777344, x, 1e-5); Assert.AreEqual(1.434999942779541, y, 1e-5); Assert.AreEqual(15.629984855651855, z, 1e-5);
        }
    }
}
