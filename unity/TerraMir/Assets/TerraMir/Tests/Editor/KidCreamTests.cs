// Checks the children's ice cream of step U105 against the running prototype: kidCream's place (a cell beside a cart
// with a seller), its refusals (no seller, three already, late in the day, in the rain), kidPose's cream branch (beside
// the cart facing it, side by side, the cone after 2.6 s, turning about with it, the first one told), the seller bending
// over the cart for a waiting child, and where updateCarts draws the child's cone.
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class KidCreamTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; IceCream ic; Kids kids;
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
            folk.Spawn(5);
            eve = 0; rainK = 0;
            folk.Eve = () => eve; folk.Rain = over => rainK > over;
            ic = new IceCream(folk, lands);
            toasts = 0;
            ic.Toast += (msg, secs) => toasts++;
            kids = new Kids(folk, land, lands, sites) { Eve = () => eve, RainNow = () => false, Rain = over => rainK > over, IceCream = ic };
            ic.KidWaits = kids.ConeWait;
        }

        string Cell(int c) => c % land.W + "," + c / land.W;

        int Cart()
        {
            int c = land.Idx(14, 16); land.Obj[c] = (byte)Folk.T_ICECART; land.ObjVersion++;
            return c;
        }

        Building House()
        {
            var house = new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = 2, Style = "cottage" };
            sites.List.Add(house); sites.IndexBuildings();
            return house;
        }

        Folk.Person Seller(int c)
        {
            var v = folk.People[0];
            folk.Resting[c] = 1; v.RestC = c; folk.Sit(v);
            return v;
        }

        Kids.Kid At(int k, Building b, double x, double z)
        {
            var h = kids.List[k]; h.B = b; h.Ok = true; h.X = x; h.Z = z; h.St = "home"; h.Grow = 1;
            return h;
        }

        [Test]
        public void ToACartWithASeller()
        {
            int c = Cart();
            var house = House();
            var h0 = At(0, house, 16.3, 15.6);
            Assert.IsFalse(kids.Cream(h0), "no seller yet");
            var v = Seller(c);
            Assert.AreEqual(1, v.Icv);
            Assert.IsTrue(kids.Cream(h0));
            Assert.AreEqual("14,15", Cell(h0.Play)); Assert.AreEqual(2, h0.Path.Count); Assert.AreEqual("15,15", Cell(h0.Path[0]));
            Assert.AreEqual(c, h0.Cart); Assert.AreEqual(Kids.PK_CREAM, h0.Pk); Assert.AreEqual(0, h0.Cone);
            var h1 = At(1, house, 13.4, 15.2);
            Assert.IsTrue(kids.Cream(h1));
            Assert.AreEqual("14,15", Cell(h1.Play), "two to a cell"); Assert.AreEqual(1, h1.Path.Count);
            var h2 = At(2, house, 17.5, 16.5);
            Assert.IsTrue(kids.Cream(h2));
            Assert.AreEqual("15,16", Cell(h2.Play)); Assert.AreEqual(2, h2.Path.Count);
            var h3 = At(3, house, 15.5, 17.5);
            Assert.IsFalse(kids.Cream(h3), "three already");
            h2.St = "home"; h2.Pk = 0;
            eve = .61; Assert.IsFalse(kids.Cream(h3), "late in the day"); eve = 0;
            rainK = .31; Assert.IsFalse(kids.Cream(h3), "in the rain"); rainK = 0;
            Assert.IsTrue(kids.Cream(h3));
            Assert.AreEqual("15,16", Cell(h3.Play)); Assert.AreEqual(1, h3.Path.Count);
        }

        [Test]
        public void TheConeAndThePose()
        {
            int c = Cart();
            var house = House();
            var v = Seller(c);
            // kidPose in the prototype at 13,16 (west of the cart), ph 1.3, t0 10, the fifth child
            var h = kids.List[4]; h.B = house; h.Ok = true; h.Play = land.Idx(13, 16); h.Cart = c; h.Pk = Kids.PK_CREAM; h.Cone = 0; h.Slot = 0; h.Ph = 1.3; h.T0 = 10; h.St = "play";
            Assert.AreEqual(4, h.K);
            double[][] want =
            {
                new[] { 11, 13.7, 16.3, 1.3258176636680334, 0.006152823016796658, 0 },     // waiting, hopping from foot to foot
                new[] { 12.5, 13.7, 16.3, 1.3258176636680334, 0.020595918926092943, 0 },
                new[] { 12.7, 13.7, 16.3, 1.3258176636680334, 0, 2 },                       // the cone
                new[] { 13.5, 13.7, 16.3, 1.408135841677227, 0, 2 },                        // turning about with it
                new[] { 14.2, 13.7, 16.3, 1.0958306718438857, 0.048661940069390834, 2 },
            };
            foreach (var p in want)
            {
                kids.Pose(h, p[0], out double lift, out double hop);
                Assert.AreEqual(p[1], h.X, 1e-9, "x at " + p[0]); Assert.AreEqual(p[2], h.Z, 1e-9, "z at " + p[0]);
                Assert.AreEqual(p[3], h.Rot, 1e-9, "rot at " + p[0]); Assert.AreEqual(p[4], hop, 1e-9, "hop at " + p[0]);
                Assert.AreEqual((int)p[5], h.Cone, "cone at " + p[0]); Assert.IsTrue(double.IsNaN(lift));
            }
            Assert.AreEqual(1, ic.CreamN); Assert.AreEqual(1, ic.CreamKid); Assert.IsTrue(folk.ChronKeys.Contains(IceCream.CHRON_KID)); Assert.AreEqual(1, toasts);
            // side by side, and on the other sides of the cart
            h.Slot = 1; kids.Pose(h, 14.2, out _, out _);
            Assert.AreEqual(13.7, h.X, 1e-9); Assert.AreEqual(16.5, h.Z, 1e-9); Assert.AreEqual(1.3408093349707488, h.Rot, 1e-9);
            h.Slot = 2; kids.Pose(h, 14.2, out _, out _);
            Assert.AreEqual(13.7, h.X, 1e-9); Assert.AreEqual(16.7, h.Z, 1e-9); Assert.AreEqual(1.585787998097612, h.Rot, 1e-9);
            h.Play = land.Idx(14, 15); kids.Pose(h, 14.2, out _, out _);
            Assert.AreEqual(14.7, h.X, 1e-9); Assert.AreEqual(15.7, h.Z, 1e-9); Assert.AreEqual(-0.47496565495101084, h.Rot, 1e-9);
            h.Play = land.Idx(14, 17); h.Slot = 0; kids.Pose(h, 11, out _, out double hp);
            Assert.AreEqual(14.3, h.X, 1e-9); Assert.AreEqual(17.3, h.Z, 1e-9); Assert.AreEqual(2.89661399046293, h.Rot, 1e-9); Assert.AreEqual(0, hp);
            Assert.AreEqual(1, ic.CreamN, "one cone each");
            // the seller bends over the cart while a child waits for its cone (after 1.2 s there)
            h.Play = land.Idx(13, 16); h.Cone = 0; h.T0 = 10; v.Ph = .4;
            ic.IcFolk(v, .05, 11.0); Assert.AreEqual(.03, v.RotX, 1e-12);
            ic.IcFolk(v, .05, 11.5); Assert.AreEqual(0.36640213904746755, v.RotX, 1e-9);
            h.Cone = 2; ic.IcFolk(v, .05, 11.5); Assert.AreEqual(.03, v.RotX, 1e-12);
        }

        [Test]
        public void TheConeInTheHand()
        {
            // coneM in the prototype for a child at 13.62, 16.4 (drawn at y 1.31, turned .7), its cone 2
            IceCream.KidConeAt(13.62, 16.4, 1.31, .7, out double x, out double y, out double z);
            Assert.AreEqual(13.700453758239746, x, 1e-5); Assert.AreEqual(1.4800000190734863, y, 1e-5); Assert.AreEqual(16.259807586669922, z, 1e-5);
            Assert.AreEqual(0xfaf4e6, IceCream.CONE_COL[(2 - 1) % 3], "the scoop: vanilla");
        }
    }
}
