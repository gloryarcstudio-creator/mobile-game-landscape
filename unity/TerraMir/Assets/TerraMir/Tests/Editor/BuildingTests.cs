// Checks the buildings of a new game (step U6): the hall and 13 ruins from the prototype, the same ones drawn,
// and the ground under them kept.
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BuildingTests
    {
        WorldData w; LandShape land; Lands lands; List<BuildingMesh> list;

        [SetUp]
        public void SetUp()
        {
            w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w);
            lands = Lands.FromWorld(w, land);
            var bytes = Resources.Load<TextAsset>("TerraMir/buildings");
            Assert.IsNotNull(bytes, "Resources/TerraMir/buildings.bytes is missing");
            list = BuildingMesh.Read(bytes.bytes);
        }

        [Test]
        public void NewGameHasTheHallAndTheRuins()
        {
            Assert.AreEqual(14, list.Count);
            Assert.AreEqual("hall", list[0].Type);
            Assert.AreEqual(12, list[0].I); Assert.AreEqual(13, list[0].J);
            Assert.IsFalse(list[0].Ruin);
            for (int q = 1; q < list.Count; q++) Assert.IsTrue(list[q].Ruin, list[q].Type);
            foreach (var b in list)
            {
                Assert.Greater(b.N, 300, b.Type);
                Assert.AreEqual(0, b.N % 3, b.Type + " triangles");
                Assert.AreEqual(list.IndexOf(b) + 1, land.Bld[land.Idx(b.I, b.J)], b.Type + " covers its corner cell");
                b.World(0, out double x, out double y, out double z);
                Assert.That(x, Is.InRange(b.I - 2.0, b.I + 4.0), b.Type + " x"); Assert.That(z, Is.InRange(b.J - 2.0, b.J + 4.0), b.Type + " z");
            }
        }

        [Test]
        public void TheSameBuildingsAreDrawnAsInThePrototype()
        {
            foreach (var b in list) Assert.AreEqual(b.VisibleAtStart, BuildingMesh.Shown(land, lands, b), b.Type);
        }

        [Test]
        public void HarbourIsThePrototypes()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/harbour");
            Assert.IsNotNull(bytes, "Resources/TerraMir/harbour.bytes is missing");
            var bay = BuildingMesh.Read(bytes.bytes);
            Assert.AreEqual(11, bay.Count);
            int shown = 0, verts = 0;
            foreach (var b in bay)
            {
                Assert.AreEqual(-1, b.I); Assert.AreEqual(0, b.N % 3, b.Type);
                if (BuildingMesh.Shown(land, lands, b)) { shown++; verts += b.N; }
                // the harbour lies around the fishing cape and the home bay
                b.World(0, out double x, out double y, out double z);
                Assert.That(x, Is.InRange(0.0, 70.0), b.Type); Assert.That(z, Is.InRange(0.0, 60.0), b.Type);
            }
            Assert.AreEqual(8, shown);
            Assert.AreEqual(41997, verts);
        }

        [Test]
        public void GroundUnderABuildingIsKept()
        {
            var works = new Earthworks(land, lands, new LandSurface(land)) { Stone = 100, Mode = EarthMode.Raise };
            string last = null; works.Toast += (m, bad) => last = m;
            int c = land.Idx(list[0].I + 1, list[0].J);
            works.SaveCheckpoint(); works.BeginStroke(c); works.EndStroke();
            Assert.AreEqual("Здесь стоит постройка", last);
            Assert.IsNull(works.Op);
        }
    }
}
