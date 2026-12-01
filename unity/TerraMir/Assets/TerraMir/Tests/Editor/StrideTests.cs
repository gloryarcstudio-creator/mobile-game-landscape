// Checks the giant strides and the stilts of step U77 against the prototype's updateGiantSteps, updateStilts and kidPose
// (golden values from the running prototype at 14,16): the cap speeding up with one child and more with two, slowing
// when they let go, each turn with children counted, two flying fast in the chronicle; a child's place on its rope and
// how high it flies; a child on stilts striding round the stand, swaying, and its two stilts; the first time near the
// camera in the chronicle.
using System;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class StrideTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Kids kids; Strides st;
        bool near;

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
            near = false;
            st = new Strides(folk, land, lands) { NearCam = c => near };
            kids = new Kids(folk, land, lands, sites) { Strides = st };
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void Play(Kids.Kid h, int c, int kind, int slot) { h.St = "play"; h.Play = c; h.Pk = kind; h.Slot = slot; h.Ph = 1.3; h.T0 = 10; }

        [Test]
        public void TheGiantStrides()
        {
            int c = Put(14, 16, Strides.T_GIANT);
            Assert.AreEqual(87, kids.PlayKind(c));
            var s = st.GiantAt(c); s.Ang = 2.3; s.W = 1.2;
            Assert.AreEqual(0.06467158516080161, Strides.Lift(s, 1), 1e-12);
            var h = kids.List[0]; Play(h, c, 87, 1);
            kids.Pose(h, 12.3, out double l, out double hp);
            Assert.AreEqual(14.136300818354172, h.X, 1e-9); Assert.AreEqual(16.09294291441445, h.Z, 1e-9); Assert.AreEqual(-0.8415926535897935, h.Rot, 1e-9);
            Assert.AreEqual(1.2646716328445173, l, 1e-6); Assert.AreEqual(0.0, hp, 1e-12);

            // one child: up to 1.1 (.8 a second), turning on; each turn with children counted
            double a0 = s.Ang;
            st.Update(.1, kids);
            Assert.AreEqual(1.2 + (1.1 - 1.2) * .08, s.W, 1e-12); Assert.AreEqual(a0 + s.W * .1, s.Ang, 1e-12); Assert.AreEqual(1, s.N);
            for (int k = 0; k < 300; k++) st.Update(.1, kids);
            Assert.AreEqual(1.1, s.W, 1e-6); Assert.IsFalse(folk.ChronKeys.Contains("gs1"));
            Assert.AreEqual((int)(Math.Floor(s.Ang / 6.283) - Math.Floor(a0 / 6.283)), st.Laps);
            Assert.That(st.Max, Is.InRange(.15, .26), "flies up to .26·w/1.5");
            // two: up to 1.5, told
            Play(kids.List[1], c, 87, 3);
            for (int k = 0; k < 300; k++) st.Update(.1, kids);
            Assert.AreEqual(1.5, s.W, 1e-6); Assert.IsTrue(folk.ChronKeys.Contains("gs1"));
            // let go: it slows to a stop and no more turns count
            kids.List[0].St = "home"; kids.List[1].St = "home"; int n0 = st.Laps;
            for (int k = 0; k < 300; k++) st.Update(.1, kids);
            Assert.That(s.W, Is.LessThan(1e-6)); Assert.AreEqual(n0, st.Laps); Assert.AreEqual(0, s.N);

            // the ropes: from the cap's rim to the hands, or down to the pole
            double cx = 14.5, cz = 16.5, wx = TerraMath.Wdx(cx, cz), wz = TerraMath.Wdz(cx, cz), a = s.Ang + Math.PI / 2;
            h.X = 14.2; h.Z = 16.1; h.Y = 1.3;
            st.Rope(c, 1, h, out double x0, out double y0, out double z0, out double x1, out double y1, out double z1);
            Assert.AreEqual(cx + wx + Math.Sin(a) * .09, x0, 1e-12); Assert.AreEqual(land.CurY[c] + 1.46, y0, 1e-6); Assert.AreEqual(cz + wz + Math.Cos(a) * .09, z0, 1e-12);
            Assert.AreEqual(14.2 + wx - Math.Sin(a) * .05, x1, 1e-12); Assert.AreEqual(1.5, y1, 1e-12); Assert.AreEqual(16.1 + wz - Math.Cos(a) * .05, z1, 1e-12);
            st.Rope(c, 1, null, out x0, out y0, out z0, out x1, out y1, out z1);
            Assert.AreEqual(cx + wx + Math.Sin(a) * .16, x1, 1e-12); Assert.AreEqual(land.CurY[c] + .32, y1, 1e-6);
        }

        [Test]
        public void TheStilts()
        {
            int c = Put(14, 16, Strides.T_STILTS);
            Assert.AreEqual(90, kids.PlayKind(c));
            var h = kids.List[0]; Play(h, c, 90, 1);
            kids.Pose(h, 12.3, out double l, out double hp);
            Assert.AreEqual(14.690076491557784, h.X, 1e-9); Assert.AreEqual(15.90985516408505, h.Z, 1e-9); Assert.AreEqual(4.400796326794897, h.Rot, 1e-9);
            Assert.AreEqual(-0.05467652240432121, h.Tilt, 1e-12); Assert.AreEqual(11.420000000000005, h.StlPh, 1e-9);
            Assert.AreEqual(1.4182255551518228, l, 1e-6); Assert.AreEqual(0.0, hp, 1e-12);

            // the two stilts as the prototype drew them for that child (y at its feet)
            h.Y = l;
            st.Stilt(h, 0, out double x0, out double y0, out double z0, out double x1, out double y1, out double z1);
            Assert.AreEqual(14.647088050842285, x0, 1e-5); Assert.AreEqual(1.190000057220459, y0, 1e-5); Assert.AreEqual(15.850239753723145, z0, 1e-5);
            Assert.AreEqual(-0.009518465027213097, x1 - x0, 1e-5); Assert.AreEqual(0.4282255172729492, y1 - y0, 1e-5); Assert.AreEqual(-0.0030657497700303793, z1 - z0, 1e-5);
            st.Stilt(h, 1, out x0, out y0, out z0, out x1, out y1, out z1);
            Assert.AreEqual(14.538887977600098, x0, 1e-5); Assert.AreEqual(1.190000057220459, y0, 1e-5); Assert.AreEqual(15.888932228088379, z0, 1e-5);

            // the first time near the camera is told
            st.Update(.1, kids);
            Assert.IsFalse(folk.ChronKeys.Contains("stl1")); Assert.AreEqual(.1, st.Steps, 1e-12);
            near = true;
            st.Update(.1, kids);
            Assert.IsTrue(folk.ChronKeys.Contains("stl1"));
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/stridemesh").bytes);
            CollectionAssert.AreEqual(new[] { "gscap", "gsrope", "stilt" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 624, 36, 36 }, list.Select(m => m.N).ToArray());
        }
    }
}
