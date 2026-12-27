using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U998: the windows and lanterns that stayed dark in the evening
    public class WindowLightsTests
    {
        static List<(string name, float[] p, float[] c)> all;
        static (string name, float[] p, float[] c) Of(string type)
        {
            if (all == null) { all = new List<(string, float[], float[])>(); foreach (var m in MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes) if (m.name.StartsWith("bld_")) all.Add((m.name, m.pos, m.col)); foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes)) all.Add((b.Type, b.Pos, b.Col)); }
            return all.First(q => q.name == type);
        }
        static double Paint(double c) => c <= .0031308 ? c * 12.92 : 1.055 * Math.Pow(c, 1 / 2.4) - .055;

        // every one of their windows is found, with its wall behind it, and looks out of the house
        [TestCase("bld_inn", 18)]
        [TestCase("bld_stable", 6)]
        [TestCase("lodge", 2)]
        public void TheirWindowsLightUp(string type, int windows)
        {
            var q = Of(type); var found = Joinery.Find(q.p, q.c, type).Where(s => !s.Door).ToList(); Assert.AreEqual(windows, found.Count, type); foreach (var s in found) { var g = Joinery.Glow(s); Assert.AreEqual(6, g.Length); double nx = Math.Sin(g[3]), nz = Math.Cos(g[3]); Assert.Greater((g[0] - s.On.Mid(0)) * nx + (g[2] - s.On.Mid(2)) * nz, 0, type); }
        }

        // one lantern of its colour stands in each of these yards
        [TestCase("obs")]
        [TestCase("bld_inn")]
        [TestCase("bld_nhall")]
        [TestCase("bld_shipyard")]
        [TestCase("bld_lumber2")]
        [TestCase("bld_gather2")]
        [TestCase("bld_sawmill2")]
        [TestCase("bld_quarry2")]
        [TestCase("bld_fisher2")]
        [TestCase("bld_store2")]
        [TestCase("bld_market2")]
        public void OneLanternInEach(string type)
        {
            int lamp = Quayside.Lamp(type); Assert.AreNotEqual(0, lamp); Assert.AreEqual(lamp, Quayside.Lamp(type.Replace("bld_", ""))); var q = Of(type); var glass = Sculpt.Split(q.p, q.c).Where(s => Quayside.Near(lamp, Paint(s.Col[0]), Paint(s.Col[1]), Paint(s.Col[2]))).ToList(); Assert.AreEqual(1, glass.Count, type); Assert.Less(glass[0].Half(0), .08); Assert.Greater(glass[0].Mid(1), .4);
        }
        [Test]
        public void TheOthersHaveNone() { foreach (string type in new[] { "bld_market", "bld_house_v0", "hall", "fort", "lodge", "bld_pier" }) Assert.AreEqual(0, Quayside.Lamp(type), type); }

        // the light of a slit stands just before the dark stone that is painted there
        [TestCase("fort", "fort", 4)]
        [TestCase("windmill", "bld_windmill", 1)]
        public void ALightBehindEverySlit(string type, string model, int n)
        {
            var q = Of(model); var dark = Sculpt.Split(q.p, q.c).Where(s => s.Faces == 12 && s.Col.Max() < .06).ToList(); var slits = Fittings.Slits(type); Assert.AreEqual(n, slits.Count); foreach (var g in slits)
            {
                double nx = Math.Round(Math.Sin(g[3])), nz = Math.Round(Math.Cos(g[3])); Assert.AreEqual(1, dark.Count(s => { double face = nx != 0 ? (g[0] - s.Mid(0)) * nx - s.Half(0) : (g[2] - s.Mid(2)) * nz - s.Half(2); return face > 0 && face < .02 && Math.Abs(g[1] - s.Mid(1)) < .02 && Math.Abs(nx != 0 ? g[2] - s.Mid(2) : g[0] - s.Mid(0)) < .02; }), type + " at " + string.Join(" ", g));
            }
            Assert.AreEqual(0, Fittings.Slits("house").Count);
        }
    }
}
