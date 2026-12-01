// Checks the rocking horse and the swing boat of step U76 against the prototype's updateRockHorses, updateSwingBoats
// and kidPose (golden values from the running prototype at 14,16): the horse settling when empty and rocking higher and
// faster with a rider, counting each half rock, the first ride in the chronicle; the saddle where the rider sits, tipped
// with the horse; the swing boat settling, swinging higher with one child and higher still with two, two swinging high
// in the chronicle; the children at its two ends facing each other.
using System;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class RideTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Kids kids; Rides rides;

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
            rides = new Rides(folk, land, lands);
            kids = new Kids(folk, land, lands, sites) { Rides = rides };
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void Ride(Kids.Kid h, int c, int kind, int slot) { h.St = "play"; h.Play = c; h.Pk = kind; h.Slot = slot; h.Ph = 1.3; h.T0 = 10; }

        [Test]
        public void TheRockingHorse()
        {
            int c = Put(14, 16, Rides.T_HORSE);
            Assert.AreEqual(82, kids.PlayKind(c));
            var s = rides.HorseAt(c); s.A = .2; s.P = 1.1;
            rides.Update(.1, kids);
            Assert.AreEqual(.184, s.A, 1e-12); Assert.AreEqual(1.36, s.P, 1e-12); Assert.AreEqual(0.1799270868480982, s.Ang, 1e-12);
            Assert.AreEqual(14.462460454152268, s.Sx, 1e-6); Assert.AreEqual(1.6445477998128208, s.Sy, 1e-6); Assert.AreEqual(16.459730736962246, s.Sz, 1e-6);
            Assert.IsTrue(s.Ok); Assert.AreEqual(0, rides.Rocks);

            // the rider in the saddle, tipped with the horse
            var h = kids.List[0]; Ride(h, c, 82, 0);
            kids.Pose(h, 12.3, out double l, out double hp);
            Assert.AreEqual(14.55954893828006, h.X, 1e-6); Assert.AreEqual(16.5, h.Z, 1e-6); Assert.AreEqual(Math.PI / 2, h.Rot, 1e-9);
            Assert.AreEqual(0.1799270868480982, h.Tilt, 1e-12); Assert.AreEqual(1.5745477998128208, l, 1e-6); Assert.AreEqual(0.0, hp, 1e-12);

            // ridden: higher (.2) and faster (3.4 a second), each half rock counted, the first ride told
            double p0 = s.P;
            rides.Update(.1, kids);
            Assert.AreEqual(.184 + (.2 - .184) * .15, s.A, 1e-12); Assert.AreEqual(p0 + .34, s.P, 1e-12);
            Assert.IsTrue(folk.ChronKeys.Contains("rh1"));
            for (int k = 0; k < 100; k++) rides.Update(.1, kids);
            Assert.AreEqual(.2, s.A, 1e-6);
            Assert.AreEqual((int)(Math.Floor(s.P / Math.PI) - Math.Floor(p0 / Math.PI)), rides.Rocks);
            // empty again: it settles (.8 a second), the rocks no longer counted
            h.St = "home"; int n0 = rides.Rocks;
            for (int k = 0; k < 100; k++) rides.Update(.1, kids);
            Assert.That(s.A, Is.LessThan(.001)); Assert.AreEqual(n0, rides.Rocks);

            // with no rides at all, the rider sits where the saddle stands still
            var bare = new Kids(folk, land, lands, sites);
            Ride(bare.List[0], c, 82, 0);
            bare.Pose(bare.List[0], 12.3, out l, out hp);
            Assert.AreEqual(14.5, bare.List[0].X, 1e-12); Assert.AreEqual(16.5, bare.List[0].Z, 1e-12); Assert.AreEqual(land.CurY[c] + .37, l, 1e-12);
        }

        [Test]
        public void TheSwingBoat()
        {
            int c = Put(14, 16, Rides.T_SWINGBOAT);
            Assert.AreEqual(83, kids.PlayKind(c));
            var s = rides.BoatAt(c); s.A = .3; s.P = 2;
            rides.Update(.1, kids);
            Assert.AreEqual(.2865, s.A, 1e-12); Assert.AreEqual(2.26, s.P, 1e-12); Assert.AreEqual(0.22110713766876605, s.Ang, 1e-12);
            Assert.AreEqual(14.412078693339119, s.Pts[0][0], 1e-6); Assert.AreEqual(1.471221445477397, s.Pts[0][1], 1e-6); Assert.AreEqual(16.459730736962246, s.Pts[0][2], 1e-6);
            Assert.AreEqual(14.099869016206684, s.Pts[1][0], 1e-6); Assert.AreEqual(1.5414006268979619, s.Pts[1][1], 1e-6); Assert.AreEqual(16.459730736962246, s.Pts[1][2], 1e-6);

            // the two children at its ends, facing each other, tipped with it
            var a = kids.List[0]; var b = kids.List[1];
            Ride(a, c, 83, 0); Ride(b, c, 83, 1);
            kids.Pose(a, 12.3, out double l, out double hp);
            Assert.AreEqual(14.50916717746691, a.X, 1e-6); Assert.AreEqual(16.5, a.Z, 1e-6); Assert.AreEqual(4.71238898038469, a.Rot, 1e-9);
            Assert.AreEqual(-0.22110713766876605, a.Tilt, 1e-12); Assert.AreEqual(1.471221445477397, l, 1e-6); Assert.AreEqual(0.0, hp, 1e-12);
            kids.Pose(b, 12.3, out l, out hp);
            Assert.AreEqual(14.196957500334475, b.X, 1e-6); Assert.AreEqual(16.5, b.Z, 1e-6); Assert.AreEqual(1.5707963267948966, b.Rot, 1e-9);
            Assert.AreEqual(0.22110713766876605, b.Tilt, 1e-12); Assert.AreEqual(1.5414006268979619, l, 1e-6);

            // one child: up to .28, two: .5 (.6 a second going up, .45 coming down); two swinging high are told
            b.St = "home";
            double a0 = s.A;
            rides.Update(.1, kids);
            Assert.AreEqual(a0 + (.28 - a0) * .045, s.A, 1e-12, "coming down to .28 (it was a little higher)");
            for (int k = 0; k < 300; k++) rides.Update(.1, kids);
            Assert.AreEqual(.28, s.A, 1e-6); Assert.IsFalse(folk.ChronKeys.Contains("swb1"));
            int n0 = rides.Swings; Assert.That(n0, Is.GreaterThan(0));
            b.St = "play";
            for (int k = 0; k < 300; k++) rides.Update(.1, kids);
            Assert.AreEqual(.5, s.A, 1e-6); Assert.IsTrue(folk.ChronKeys.Contains("swb1"));
            a.St = "home"; b.St = "home"; int n1 = rides.Swings;
            rides.Update(.1, kids);
            Assert.AreEqual(.5 - .5 * .045, s.A, 1e-6, "settling when empty");
            for (int k = 0; k < 300; k++) rides.Update(.1, kids);
            Assert.AreEqual(n1, rides.Swings, "only swings with children count");
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/ridemesh").bytes);
            CollectionAssert.AreEqual(new[] { "horse", "boat" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 1584, 816 }, list.Select(m => m.N).ToArray());
        }
    }
}
