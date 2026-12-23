// Checks what hides a place from the camera (step U683, Core/ViewLine.cs): a crown, a rock, a building, a cliff; the plants of the headland garden; and
// that the scenes with residents begin where they are seen, take a hidden place only after five minutes in vain, and ask nothing as long as nobody
// tells them, as on the page.
using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class ViewLineTests
    {
        // a flat lawn, the camera to the south (z grows toward it) at 41 degrees
        static bool South(ViewLine v, double x, double z) => v.Seen(x, z, .3, 0, .87, 1);
        static double Wx(double x, double z) => x + TerraMath.Wdx(x, z);
        static double Wz(double x, double z) => z + TerraMath.Wdz(x, z);

        [Test]
        public void WhatHides()
        {
            var land = new SceneRig().land; var v = new ViewLine(land); v.Clear(); double y = land.StandY(17.5, 14.5);
            Assert.IsTrue(South(v, 17.5, 14.5), "nothing in the way");
            v.Add(Wx(17.5, 16), Wz(17.5, 16), .8, y + .6, y + 1.9); Assert.IsFalse(South(v, 17.5, 14.5), "a crown before it");
            Assert.IsTrue(v.Seen(17.5, 14.5, .3, 0, .87, -1), "not from the other side"); Assert.IsTrue(South(v, 17.5, 11.5), "nor three cells further: the camera looks over it");
            Assert.IsTrue(South(v, 17.5, 16), "somebody under the tree itself, at its trunk"); Assert.IsTrue(South(v, 19.5, 14.5), "two cells aside");
            v.Clear(); Assert.IsTrue(South(v, 17.5, 14.5)); v.Add(Wx(17.5, 15.4), Wz(17.5, 15.4), .3, y, y + .35); Assert.IsTrue(South(v, 17.5, 14.5), "a low stone hides nobody");
            v.Clear(); land.Bld[land.Idx(17, 15)] = land.Bld[land.Idx(16, 15)] = land.Bld[land.Idx(18, 15)] = 1; Assert.IsFalse(South(v, 17.5, 14.5), "a house");
        }

        [Test]
        public void ACliffHides()
        {
            var land = new SceneRig().land; var v = new ViewLine(land); int h = land.Heights[land.Idx(17, 14)];
            for (int j = 16; j < land.H; j++) for (int i = 14; i <= 21; i++) land.SetLevel(land.Idx(i, j), h + 5);
            for (int c = 0; c < land.N; c++) land.CurY[c] = land.TgtY[c];
            v.Clear(); Assert.IsFalse(South(v, 17.5, 14.5), "a wall of three metres south of it"); Assert.IsTrue(South(v, 17.5, 8.5), "far enough from it");
        }

        [Test]
        public void ThePlantsOfTheGarden()
        {
            var land = new SceneRig().land; var v = new ViewLine(land); v.Clear(); v.Plant(Wx(17.4, 14.6), Wz(17.4, 14.6), .3);
            Assert.IsTrue(v.Planted(land.Idx(17, 14))); Assert.IsFalse(v.Planted(land.Idx(18, 14))); v.Plant(Wx(12.9, 14.5), Wz(12.9, 14.5), 1);
            Assert.IsTrue(v.Planted(land.Idx(12, 14))); Assert.IsTrue(v.Planted(land.Idx(13, 14)), "a wide one covers the next cell too"); v.Clear(); Assert.IsFalse(v.Planted(land.Idx(17, 14)));
        }

        static int Begin(SceneRig rig, Scythe s) => s.Start(true) ? s.C : -1;

        [Test]
        public void ScenesBeginInView()
        {
            var rig = new SceneRig(); var s = new Scythe(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 278); int page = Begin(rig, s); Assert.GreaterOrEqual(page, 0);
            rig = new SceneRig(); s = new Scythe(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 278); double now = 0; int asked = 0; s.Clock = () => now;
            s.Shown = (x, z, up) => { asked++; return (int)Math.Floor(x) + (int)Math.Floor(z) * rig.land.W != page; };
            int other = Begin(rig, s); Assert.GreaterOrEqual(other, 0); Assert.AreNotEqual(page, other, "the best place is hidden: the next one"); Assert.Greater(asked, 0);
        }

        [Test]
        public void AHiddenPlaceWillDoInTheEnd()
        {
            var rig = new SceneRig(); var s = new Scythe(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 278); double now = 100; s.Clock = () => now; s.Shown = (x, z, up) => false;
            for (; now < 390; now += 25) Assert.AreEqual(-1, Begin(rig, s), "hidden, at " + now);
            now = 401; Assert.GreaterOrEqual(Begin(rig, s), 0, "five minutes in vain");
            rig = new SceneRig(); s = new Scythe(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 278); s.Clock = () => now; s.Shown = (x, z, up) => false; now = 100; Assert.AreEqual(-1, Begin(rig, s));
            now = 900; Assert.AreEqual(-1, Begin(rig, s), "asked long ago: the wait begins anew");
        }
    }
}
