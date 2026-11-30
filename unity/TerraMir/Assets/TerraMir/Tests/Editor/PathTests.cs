// Checks the path tool (step U23) against the running prototype: the cells that pathCell() lays along four strokes
// (over trees, the hall, the shore and the clouds), a tap that lays nothing, a stroke that starts on a path and
// takes it away, and what the journal makes of a path (the goal, the deed of 40 cells, the neighbourhood).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class PathTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; PathStroke paths;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w);
            lands = Lands.FromWorld(w, land);
            var surface = new LandSurface(land);
            works = new Earthworks(land, lands, surface);
            sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            sites.Folk = folk;
            folk.Spawn(5);
            works.Stock.Wood = 40;
            paths = new PathStroke(land, lands, surface);
        }

        string Laid() => string.Join(" ", Enumerable.Range(0, land.N).Where(c => land.Path[c] != 0));

        string Stroke(int ai, int aj, int bi, int bj)
        {
            System.Array.Clear(land.Path, 0, land.N);
            paths.Begin(ai, aj);
            paths.Move(bi, bj, 10);
            paths.End();
            return Laid();
        }

        [Test]
        public void TheStrokesAreThePrototypes()
        {
            Assert.AreEqual("1133 1134 1135 1136 1137 1138 1139", Stroke(13, 16, 24, 16), "east to the shore");
            Assert.AreEqual("714 784 854 924 994 1064 1134 1694", Stroke(14, 10, 14, 24), "south over the water to the island");
            Assert.AreEqual("635 707 920 921 1063 1064 1135 1206 1207", Stroke(5, 9, 22, 21), "past trees and the hall");
            Assert.AreEqual("", Stroke(30, 5, 40, 30), "under the clouds");
        }

        [Test]
        public void ATapLaysNothing()
        {
            paths.Begin(13, 16);
            paths.Move(13, 16, 3);
            paths.Move(14, 16, 5);
            Assert.AreEqual("", Laid(), "the first cell waits for 6 dp");
            paths.Move(14, 16, 7);
            Assert.AreEqual("1133 1134", Laid());
            paths.End();
            paths.Move(16, 16, 20);
            Assert.AreEqual("1133 1134", Laid(), "nothing after the finger is up");
        }

        [Test]
        public void AStrokeFromAPathTakesPathsAway()
        {
            Stroke(13, 16, 24, 16);
            paths.Begin(15, 16);
            Assert.IsTrue(paths.Erase);
            paths.Move(18, 16, 10);
            paths.End();
            Assert.AreEqual("1133 1134 1139", Laid());
            paths.Begin(12, 16);
            Assert.IsFalse(paths.Erase, "a stroke from bare ground lays");
        }

        [Test]
        public void TheJournalSeesThePaths()
        {
            var jr = new Journal(land, lands, works, sites, folk);
            Assert.IsFalse(jr.Goals[5].D());
            var h = sites.Place(15, 13, "house"); Assert.IsNotNull(h); h.Prog = 1; sites.Finish(h);
            Stroke(13, 16, 24, 16);
            Assert.IsTrue(jr.Goals[5].D(), "«Проложите дорожку»");
            Assert.AreEqual(7, jr.Deeds[2].V(), "cells of path");
            Assert.AreEqual(6, jr.Deeds[29].V(), "neighbourhood284 round the house at 15, 13");
        }
    }
}
