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
