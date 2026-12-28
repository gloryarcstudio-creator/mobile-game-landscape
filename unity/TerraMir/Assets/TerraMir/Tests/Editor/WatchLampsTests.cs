// Checks the lanterns of step U1010 (Core/WatchLamps): the restored places have as many as they should, where one looks for them, in the colour that is lit in the evening; the tree house has one under its
// eaves, and it burns there whichever way the house is turned, but not in a world of the page.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class WatchLampsTests
    {
        static readonly double[] GLASS = Evening.Lin(Herds.GLOWS);

        // the lights that Quayside finds in what was made: every triangle of the glass's colour, and nothing else has it
        static List<Quayside.Light> Lit(List<double> pos, List<double> col, List<int> tri)
        {
            var at = new List<double>(); var kind = new List<int>(); for (int k = 0; k < tri.Count; k++) { for (int i = 0; i < 3; i++) at.Add(pos[tri[k] * 3 + i]); if (k % 3 == 0) kind.Add(Quayside.Near(Herds.GLOWS, Srgb(tri[k], 0), Srgb(tri[k], 1), Srgb(tri[k], 2)) ? Quayside.LANTERN : Quayside.NONE); }
            return Quayside.Find(at, kind); double Srgb(int v, int i) => Evening.ToSrgb(col[v * 3 + i]);
        }

        [TestCase("explorer", 1)] [TestCase("tower", 1)] [TestCase("birdst", 2)] [TestCase("pavil", 1)] [TestCase("lodge", 2)]
        public void TheirLanternsBurn(string type, int many)
        {
            Assert.AreEqual(Herds.GLOWS, Quayside.Lamp(type)); Assert.AreEqual(Herds.GLOWS, Quayside.Lamp("bld_" + type));
            string name; float[] p, c; if (type == "explorer") { var m = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(q => q.name == "bld_explorer"); name = m.name; p = m.pos; c = m.col; } else { var b = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes).First(q => q.Type == type && !q.Ruin); name = b.Type; p = b.Pos; c = b.Col; }
            var pos = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Fittings.Strip(name, p, c, new List<int>(), pos, new List<double>(), col, tri)); var lit = Lit(pos, col, tri); Assert.AreEqual(many, lit.Count);
            foreach (var l in lit) { Assert.That(l.Size, Is.InRange(.03, .08)); Assert.That(l.Y, Is.InRange(.2, 2.5)); }
            if (type == "tower") { Assert.That(lit[0].Y, Is.InRange(1.95, 2.25), "under its roof, over the rail"); Assert.Less(TerraMath.JsHypot(lit[0].X, lit[0].Z), .5); }
            if (type == "pavil") { Assert.That(lit[0].Y, Is.InRange(.62, .86), "over the table, under the eaves"); Assert.Less(TerraMath.JsHypot(lit[0].X, lit[0].Z), .01); }
            if (type == "birdst") Assert.IsTrue(lit.Any(l => l.Y < .5 && Math.Abs(l.X - .76) < .02 && Math.Abs(l.Z - .18) < .02), "on the table");
        }

        [Test]
        public void ARuinHasNone()
        {
            foreach (string type in new[] { "tower", "birdst" })
            {
                var b = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes).First(q => q.Type == type && q.Ruin); var pos = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Fittings.Strip(b.Type, b.Pos, b.Col, new List<int>(), pos, new List<double>(), col, tri); Assert.IsEmpty(Lit(pos, col, tri), type);
            }
        }

        [Test]
        public void TheTreeHouseHasOneUnderItsEaves()
        {
            var b = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).First(q => q.Type == "dec_" + Boughs.HUT); var pos = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Crowns.Strip(b.Type, b.Pos, b.Col, new List<int>(), pos, new List<double>(), col, tri));
            var l = Lit(pos, col, tri).Single(); Assert.AreEqual(0, l.X, .01); Assert.AreEqual(Boughs.HUT_Y, l.Y, .01); Assert.AreEqual(Boughs.HUT_Z, l.Z, .01);
            var land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text)); int c = Enumerable.Range(0, land.N).First(k => land.Heights[k] >= 2 && land.Obj[k] == 0); land.Obj[c] = Boughs.HUT; land.ArtRevision = 0; Assert.IsEmpty(Evening.Lamps(land, -1), "the page's has none");
            land.ArtRevision = 455; var lamp = Evening.Lamps(land, -1).Single(); double x = c % land.W + .5, z = c / land.W + .5, wx = x + TerraMath.Wdx(x, z), wz = z + TerraMath.Wdz(x, z), turn = land.DecorTurn(c) * Math.PI / 2;
            Assert.AreEqual(wx + Math.Sin(turn) * Boughs.HUT_Z, lamp[0], 1e-9); Assert.AreEqual(land.CurY[c] + Boughs.HUT_Y, lamp[1], 1e-9); Assert.AreEqual(wz + Math.Cos(turn) * Boughs.HUT_Z, lamp[2], 1e-9); Assert.IsEmpty(Evening.Lamps(land, c), "the one being moved is dark");
        }
    }
}
