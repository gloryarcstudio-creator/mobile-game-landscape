// The notebook's album (step U715): from where a sight is photographed, which one of those seen, and that without an album the notebook works as before.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class AlbumTests
    {
        static double Dist(Album.Pose p, double x, double y, double z) => Math.Sqrt((p.X - x) * (p.X - x) + (p.Y - y) * (p.Y - y) + (p.Z - z) * (p.Z - z));
        static double Across(Album.Pose p, double at) => 2 * at * Math.Tan(p.Angle * Math.PI / 360);

        [Test]
        public void FromWhereItIsTaken()
        {
            var hen = Album.Of(10, 12, 20, 10, 0, 4, .4, false, false); double at = Dist(hen, 10, 0, 4);
            Assert.AreEqual(6.4, at, 1e-9, "a few steps from it"); Assert.AreEqual(12.0 / 16, hen.Y / (hen.Z - 4), 1e-9, "on the way the player looks"); Assert.AreEqual(10, hen.X, 1e-9);
            Assert.AreEqual(1.05, Across(hen, at), 1e-9); Assert.AreEqual(.75, Album.Of(10, 12, 20, 10, 0, 4, .05, false, false).Wide, 1e-9); Assert.Greater(hen.Far, at + 20);
            var man = Album.Of(10, 12, 20, 10, 0, 4, .1, false, true); Assert.AreEqual(1.9, man.Wide, 1e-9, "a resident with a small thing is in it whole");
            var elk = Album.Of(10, 12, 20, 10, 0, 4, 2, false, false); Assert.AreEqual(3.45, elk.Wide, 1e-9); Assert.AreEqual(8, Dist(elk, 10, 0, 4), 1e-9);
            var near = Album.Of(10, 3, 6, 10, 0, 4, 2, false, false); Assert.AreEqual(3, near.Y, 1e-9, "never from behind the player"); Assert.LessOrEqual(near.Angle, 60);
            var moon = Album.Of(10, 12, 20, 10, 0, -40, 0, true, false); Assert.AreEqual(12, moon.Y); Assert.AreEqual(20, moon.Z); Assert.AreEqual(15, moon.Angle, "what is far from the player's own place"); Assert.AreEqual(300, moon.Far);
            Assert.AreEqual(46, Album.Of(0, 5, 5, 0, 0, 0, 0, true, false).Angle);
            var spout = Album.Of(10, 12, 20, 10, 0, 4, .4, false, false, 9); Assert.AreEqual(9, spout.Wide); Assert.AreEqual(14.4, Dist(spout, 10, 0, 4), 1e-9);
            Assert.AreEqual(1.1 + 6, Dist(Album.Of(0, 30, 30, 0, 0, 0, 0, false, false), 0, 0, 0), 1e-9, "a thing nobody has measured");
        }

        // step U1173: from close by, at the height of somebody who stands there
        static Stroll Walker(Func<double, double, double, double, double, double, double, double> open = null) => new Stroll { Open = open ?? ((x, y, z, ux, uy, uz, far) => far), Ground = (x, z) => 2 };
        [Test]
        public void BeforeTheFace()
        {
            foreach (double size in new[] { .06, .12, .3, .5, .8, 1.5, 3, 4 }) foreach (double turn in new[] { 0, 1.2, -2.5, 3.1 })
            {
                double y = 2 + size * .4; Assert.IsTrue(Album.Close(Walker(), .7, 5, y, 9, size, turn, 2, double.NaN, out var p), "size " + size); Assert.IsTrue(p.Near); double d = Dist(p, 5, y, 9), down = Math.Asin((p.Y - y) / d);
                double before = ((p.X - 5) * Math.Sin(turn) + (p.Z - 9) * Math.Cos(turn)) / d; Assert.Greater(before, .4, "its face is seen, size " + size); Assert.Less(before, .9, "not quite from the front");
                Assert.Less(down, .75, "not from above"); Assert.Greater(down - p.Angle * Math.PI / 360, .02, "no sky in the picture"); Assert.Greater(Across(p, d), size * 1.1, "it is in the picture whole"); Assert.Less(Across(p, d), size * 2 + 1.1); Assert.Less(d, 9.5);
            }
            Album.Close(Walker(), .7, 5, 2.1, 9, .3, double.NaN, 2, double.NaN, out var any); Assert.AreEqual(.7, Math.Atan2(any.X - 5, any.Z - 9), .2, "which way it faces is not known: from where the player looks");
            Album.Close(Walker(), Math.PI, 0, 2.28, 0, .1, 0, 2, 2, out var man); double off = Dist(man, 0, 2.28, 0); Assert.AreEqual(1.9, Across(man, off), .35, "a resident whole, whatever they hold"); Assert.AreEqual(3.3, off, .5); Assert.Greater(man.Z, 1.5, "they look at the camera, also when the player is behind them");
            double deep = LandShape.WATER - .6; var sea = Walker(); sea.Ground = (x, z) => LandShape.WATER; Album.Close(sea, 0, 0, deep, 0, .4, 0, deep - 1, double.NaN, out var fish); Assert.Greater(Math.Asin((fish.Y - deep) / Dist(fish, 0, deep, 0)), .6, "a fish through the water from higher up");
        }

        [Test]
        public void WhereThereIsNoRoom()
        {
            double Wall(double x, double y, double z, double ux, double uy, double uz, double far) => uz > .05 ? Math.Min(far, Math.Max(0, (.3 - z) / uz)) : far;      // right before its face
            Assert.IsTrue(Album.Close(Walker(Wall), 0, 0, 2.2, 0, .5, 0, 2, double.NaN, out var p)); Assert.Less(p.Z, .35, "round the wall"); Assert.Greater(Dist(p, 0, 2.2, 0), 1);
            Assert.IsFalse(Album.Close(Walker((x, y, z, ux, uy, uz, far) => Math.Min(far, .4)), 0, 0, 2.2, 0, .5, 0, 2, double.NaN, out _), "in a hollow: as the player sees it");
            Assert.IsTrue(Album.Near("hen", false, .4)); Assert.IsFalse(Album.Near("hen", true, .4)); Assert.IsFalse(Album.Near("windmill", false, 0), "what is known to be wide"); Assert.IsFalse(Album.Near("cloudsh245", false, 0)); Assert.IsFalse(Album.Near("whale", false, 6));
        }

        [Test]
        public void TheKeysAreFileNames()
        {
            var set = JsonUtility.FromJson<SightSet>(Resources.Load<TextAsset>("TerraMir/sights").text); var keys = new HashSet<string>(); int wide = 0;
            foreach (var s in set.list) { StringAssert.IsMatch("^[A-Za-z0-9_-]+$", s.k); Assert.IsTrue(keys.Add(s.k.ToLowerInvariant()), s.k); if (Album.WideOf(s.k) > 0) wide++; }
            Assert.AreEqual(Album.Wides, wide, "a key of the album's table is not in the list");
        }

        static Notebook Book(out SceneRig rig)
        {
            rig = new SceneRig(); var set = new SightSet { groups = new[] { "Звери", "Жители" }, list = new[]
            {
                new Sight { k = "stork", n = "Аисты", h = "", m = new[] { "stork" } }, new Sight { k = "hen", n = "Куры", h = "", m = new[] { "hen" } },
                new Sight { k = "ship", n = "Корабль", h = "", f = 1, at = 1 }, new Sight { k = "painter", n = "Художник", h = "", g = 1, man = "Paint" },
            } };
            return new Notebook(set) { Folk = rig.folk, CamX = 10, CamY = 5, CamZ = 10, OnScreen = (x, y, z) => new[] { (x - 10) / 20, (y - 5) / 20, 0.0 } };
        }

        [Test]
        public void WithoutAnAlbum()
        {
            var b = Book(out var rig); Assert.IsTrue(b.Look(b.Of("hen"), 12, 5, 12, 1)); Assert.AreEqual(-1, b.Shot); Assert.IsFalse(b.Wanted(b.Of("hen"))); Assert.IsFalse(b.Wants("hen")); Assert.IsTrue(b.Wants("ship"));
        }

        [Test]
        public void WhichIsTakenNext()
        {
            var b = Book(out var rig); double t = 100; b.PlayT = () => t; b.Bare = new[] { true, true, true, true }; var hen = b.Of("hen");
            b.Middle(12, 5.2, 12, .5); Assert.IsFalse(b.Look(hen, 12, 5, 12, 1), "noted, but the photograph is still to be taken"); Assert.AreEqual(1, b.Count); Assert.AreEqual(1, b.Shot); Assert.AreEqual(5.2, b.ShotY); Assert.AreEqual(.5, b.ShotS);
            b.Middle(10.5, 5.2, 12, .5); b.Look(hen, 10.5, 5, 12, 1); Assert.AreEqual(10.5, b.ShotX, "the one nearer to the middle of the picture"); b.Middle(14, 5.2, 12, .5); b.Look(hen, 14, 5, 12, 1); Assert.AreEqual(10.5, b.ShotX);
            b.Middle(11, 5, 12, 40); b.Look(b.Of("stork"), 16, 5, 12, 1); Assert.AreEqual(1, b.Shot, "of two noted together the one in the middle");
            t = 105; b.See("ship", 18, 5, 60); Assert.AreEqual(2, b.Shot, "what has been noted last goes first"); Assert.AreEqual(0, b.ShotS); Assert.AreEqual(3, b.Count);
            b.Bare[2] = false; b.Shot = -1; b.See("ship", 18, 5, 60); Assert.AreEqual(-1, b.Shot); Assert.IsFalse(b.Wants("ship"));
            b.Middle(16, 5, 12, 40); b.Look(b.Of("stork"), 16, 5, 12, 1); Assert.AreEqual(0, b.Shot); Assert.AreEqual(0, b.ShotS, "too large for one thing: by its place"); Assert.AreEqual(16, b.ShotX); Assert.AreEqual(3, b.Count, "nothing is noted twice");
            b.Shot = -1; b.Hidden = (k, x, y, z, s) => x > 11; b.Middle(12, 5, 12, .5); b.Look(hen, 12, 5, 12, 1); Assert.AreEqual(-1, b.Shot, "a tree stands before it: it waits"); b.Middle(10, 5, 12, .5); b.Look(hen, 10, 5, 12, 1); Assert.AreEqual(1, b.Shot);
            foreach (var f in rig.folk.People) { f.X = 10; f.Z = 12; f.Y = 3; } rig.folk.People[2].Paint = rig.folk.People[2].Rest = true; b.Shot = -1; t = 110; b.Scan(); Assert.AreEqual(3, b.Shot); Assert.AreEqual(3.3, b.ShotY, 1e-9); Assert.AreEqual(4, b.Count);
            Assert.AreEqual(1.9, b.Pose(3, 10, 3.3, 12, 0).Wide, 0.3);
        }

        // step U1173: between the look and the picture the thing has gone on
        [Test]
        public void WhereItIsByThen()
        {
            var b = Book(out var rig); b.PlayT = () => 100; b.Bare = new[] { true, true, true, true }; var hen = b.Of("hen"); b.Middle(12, 5.2, 12, .5, .8); b.Look(hen, 12, 5, 12, 1); Assert.AreEqual(.8, b.ShotTurn); b.Follow(1, b.ShotX, b.ShotY, b.ShotZ); Assert.AreEqual(12, b.NowX);
            b.Shot = -1; b.Middle(13.6, 5.2, 12, .5); b.Look(hen, 13.6, 5, 12, 1); Assert.AreEqual(12, b.NowX, "that is another one"); b.Middle(12.4, 5.3, 12.1, .5); b.Look(hen, 12.4, 5, 12.1, 1); b.Middle(12.9, 5.3, 12.1, .5); b.Look(hen, 12.9, 5, 12.1, 1); Assert.AreEqual(12.4, b.NowX, "the nearest to where it was"); Assert.AreEqual(5.3, b.NowY); Assert.AreEqual(12.1, b.NowZ);
            b.Middle(12.05, 5.2, 12, .5); b.Look(b.Of("stork"), 12.05, 5, 12, 1); Assert.AreEqual(12.4, b.NowX, "and no other entry");
            foreach (var f in rig.folk.People) { f.X = 40; f.Z = 40; } var man = rig.folk.People[1]; man.X = 10; man.Z = 12; man.Y = 3; man.Rot = 1.4; Folk.Drawn(man, out double mx, out double my, out double mz);
            Assert.IsTrue(b.Whom(mx + .5, my + .2, mz, out double x, out double feet, out double z, out double turn)); Assert.AreEqual(mx, x, 1e-9); Assert.AreEqual(3, feet, 1e-9); Assert.AreEqual(1.4, turn); Assert.IsFalse(b.Whom(mx + 1.5, my, mz, out _, out _, out _, out _)); Assert.IsFalse(b.Whom(mx, my + 2, mz, out _, out _, out _, out _), "on the roof over them");
        }

        [Test]
        public void WhatStandsBefore()
        {
            var land = new SceneRig().land; var v = new ViewLine(land); v.Clear(); double y = land.StandY(17.5, 14.5), x = 17.5 + TerraMath.Wdx(17.5, 14.5), z = 14.5 + TerraMath.Wdz(17.5, 14.5);
            bool South(double up) => v.Between(x, y + up, z, x, y + up + 4, z + 5, .15);
            Assert.IsTrue(South(.3)); v.Add(x, z + 1.5, .7, y + .6, y + 2); Assert.IsFalse(South(.3), "a crown between"); Assert.IsTrue(v.Between(x, y + .3, z, x, y + 4.3, z - 5, .15)); Assert.IsTrue(v.Between(x, y + .3, z, x, y + .8, z + .6, .15), "behind the camera it hides nothing");
            v.Clear(); v.Add(x, z + .1, .9, y + .6, y + 2.2); Assert.IsFalse(South(1.1), "deep in the crown of its own tree"); Assert.IsTrue(South(2), "at its top");
            v.Clear(); land.Bld[land.Idx(17, 14)] = 1; Assert.IsTrue(South(1), "on the roof of a house"); land.Bld[land.Idx(17, 14)] = 0; land.Bld[land.Idx(17, 16)] = 1; Assert.IsFalse(v.Between(x, y + .1, z, x, y + 1.6, z + 5, .15), "behind a house");
        }
    }
}
