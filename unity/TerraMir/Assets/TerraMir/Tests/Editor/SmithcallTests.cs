// Step U1227: what the smithy forges goes to the houses. The places for the horseshoe, the lantern and the weathercock are found on every house model, somebody can get to them, does so on the roof
// and not in the air, holds in the hands what is nailed and hung there, and from then on it belongs to the house.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class SmithcallTests
    {
        // the models of the houses that people live in, as HeadlandArt reads them, and of each the glass
        static Dictionary<string, OwnHouse> Read(params string[] only)
        {
            var L = new Dictionary<string, OwnHouse>();
            using (var rd = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("TerraMir/village455").bytes)))
            {
                bool indexed = Encoding.ASCII.GetString(rd.ReadBytes(4)) == "V451"; int models = rd.ReadInt32();
                for (int k = 0; k < models; k++)
                {
                    string key = Encoding.UTF8.GetString(rd.ReadBytes(rd.ReadInt32())); int n = rd.ReadInt32(), m = indexed ? rd.ReadInt32() : n; var v = new float[n][];
                    for (int j = 0; j < n; j++) { v[j] = new float[11]; for (int q = 0; q < 11; q++) v[j][q] = rd.ReadSingle(); }
                    var all = new float[m * 3]; var glass = new List<float>(); var t = new int[m]; for (int j = 0; j < m; j++) t[j] = indexed ? rd.ReadUInt16() : j;
                    if (only.Length > 0 ? !only.Contains(key) : !(key.StartsWith("bld_house") || key.EndsWith("_small") || key.EndsWith("_large"))) continue;
                    for (int j = 0; j < m; j++) for (int q = 0; q < 3; q++) all[j * 3 + q] = v[t[j]][q];
                    for (int j = 0; j < m; j += 3) { var c = v[t[j]]; if (Evening.Glass(c[8], c[9], c[10])) for (int q = 0; q < 9; q++) glass.Add(all[j * 3 + q]); }
                    L[key] = new OwnHouse(key, all, glass.ToArray());
                }
            }
            return L;
        }
        static Sculpt Made() => new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>());
        static double Far(double[] a, double[] b) => Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1]) + (a[2] - b[2]) * (a[2] - b[2]));

        [Test]
        public void EveryHouseHasAPlaceForThem()
        {
            var models = Read(); Assert.Greater(models.Count, 25); foreach (var (key, h) in models.Select(p => (p.Key, p.Value)))
            {
                var f = Ironfits.Of(h, key); for (int k = 0; k < Ironfits.KINDS; k++) { Assert.NotNull(f[k], key + ": " + k); Assert.AreEqual(k, f[k].Kind); }
                // over a head, not so high that nobody sees it, over the steps
                var shoe = f[Ironfits.SHOE]; Assert.That(shoe.At[1] - shoe.Under, Is.InRange(.38, .80), key + ": the horseshoe over the entrance"); Assert.AreEqual(Ironfits.ENTRY, shoe.U, 1e-9);
                double[] n = { Math.Sin(shoe.Yaw), Math.Cos(shoe.Yaw) }; double d = SwallowNest.Ray(h.Walls, shoe.At[0] + n[0] * .3, shoe.At[1], shoe.At[2] + n[1] * .3, -n[0], 0, -n[1], .6); Assert.AreEqual(.3, d, .012, key + ": it lies on the wall");
                // the lantern hangs free, its chain up to something
                var lamp = f[Ironfits.LAMP]; Assert.That(lamp.At[1] - lamp.Under, Is.InRange(.30, .48), key + ": hands reach the lantern"); Assert.That(lamp.Hang, Is.InRange(0, .30), key); Assert.Greater(Math.Abs(lamp.U - Ironfits.ENTRY), .2, key + ": beside the way in");
                // the weathercock stands on the top of the roof and not in the smoke
                var vane = f[Ironfits.VANE]; if (!Topknot.Has(key)) Assert.AreEqual(h.Height(vane.At[0], vane.At[2]), vane.At[1], .012, key + ": on the roof"); if (h.Flue != null) Assert.Greater(TerraMath.JsHypot(vane.At[0] - h.Flue[0], vane.At[2] - h.Flue[2]), .17, key + ": away from the chimney");
            }
        }

        [Test]
        public void SomebodyGetsThere()
        {
            foreach (var (key, h) in Read().Select(p => (p.Key, p.Value)))
            {
                var fits = Ironfits.Of(h, key); foreach (var f in fits)
                {
                    var ways = Enumerable.Range(0, f.Kind == Ironfits.VANE ? 4 : 1).Select(s => Ironfits.Reach(h, f, s)).Where(c => c != null).ToList(); if (key.Contains("stilt")) continue; Assert.IsNotEmpty(ways, key + ": a way to " + f.Kind);      // (who lives over the water gets nothing)
                    foreach (var c in ways)
                    {
                        var end = c.Way[c.Way.Count - 1]; double near = TerraMath.JsHypot(end[0] - f.At[0], end[2] - f.At[2]); Assert.That(near, Is.InRange(.08, .24), key + ": an arm from " + f.Kind); Assert.That(f.At[1] - end[1], Is.InRange(f.Kind == Ironfits.VANE ? -.05 : .30, .47), key + ": at the height of the hands, " + f.Kind);
                        for (int k = 1; k < c.Way.Count; k++) Assert.Less(Far(c.Way[k - 1], c.Way[k]), 1.7, key);
                        if (f.Kind != Ironfits.VANE) continue; Assert.NotNull(c.Ladder); for (int k = 3; k < c.Way.Count; k++) Assert.AreEqual(h.Height(c.Way[k][0], c.Way[k][2]), c.Way[k][1], 1e-6, key + ": on the roof"); Assert.Greater(c.Ladder[4], c.Way[2][1], key + ": the ladder stands out over the edge");
                    }
                }
            }
        }

        // a smithy and a house of the island
        static SceneRig Village(string key, out Smithcall s, out Building house, out OwnHouse model)
        {
            var rig = new SceneRig(new[] { 15, 13 }); house = rig.sites.List.Find(b => b.I == 15 && b.J == 13); rig.sites.List.Add(new Building { T = "tools", I = 18, J = 13, Done = true, Prog = 1, Lvl = 1 }); rig.sites.IndexBuildings();
            var h = model = Read(key)[key]; var fits = Ironfits.Of(h, key); s = new Smithcall(rig.land, rig.lands, rig.sites, rig.folk) { Own = b => h, Fits = b => fits }; rig.Wire(s, 77); return rig;
        }

        [TestCase("bld_house_v0", 0), TestCase("bld_house_v0", 1), TestCase("bld_house_v0", 2), TestCase("bld_house2_v1", 1), TestCase("bld_house_v2", 1), TestCase("palm_small", 0), TestCase("palm_small", 1), TestCase("pass_large", 2)]
        public void TheSmithsWorkComesToTheHouse(string key, int kind)
        {
            var rig = Village(key, out var s, out var b, out var h); Assert.IsTrue(s.Start(b, kind), s.Why); var m = Evening.Origin(rig.land, b.I, b.J); var seen = new List<string>(); double reach = 0, hit = 9, off = 0; string card = null; int k = 0;
            for (; k < 6000 && s.St != "off"; k++)
            {
                rig.folk.Update(.05, k * .05); s.Update(.05, k * .05); if (s.St == "off") break; if (seen.Count == 0 || seen[seen.Count - 1] != s.St) seen.Add(s.St); if (s.St == "fix") card = s.Says(s.F); Assert.AreEqual(s.St == "down" || s.St == "look", Smithcall.Has(b, kind), s.St);
                s.Grasp(out var r, out var l); foreach (var (g, side) in new[] { (r, -1), (l, 1) }) if (g is Grips.At at) reach = Math.Max(reach, Math.Sqrt(Math.Pow(at.X - side * Grips.ARM_X, 2) + Math.Pow(at.Y - Grips.ARM_Y, 2) + at.Z * at.Z));
                if (s.St != "up" && s.St != "fix" && s.St != "down") continue; Folk.Drawn(s.F, out double x, out double y, out double z); double floor = h.Height(x - m[0], z - m[2]);
                if (s.St == "fix" && kind == Ironfits.VANE) off = Math.Max(off, Math.Abs(y - m[1] - floor));
                if (s.St == "fix" && kind == Ironfits.SHOE) { var a = s.Parts.First(p => p.Mesh == "own_if_hammer").M[0]; for (int side = -1; side < 2; side += 2) { var n = Herds.Shoenail(side); double c = Math.Cos(s.To.Yaw), q = Math.Sin(s.To.Yaw); double[] nail = { m[0] + s.To.At[0] + c * n[0] + q * n[2], m[1] + s.To.At[1] + n[1], m[2] + s.To.At[2] - q * n[0] + c * n[2] }, face = { -Herds.HAMMERFACE, Herds.HAMMERLONG }; hit = Math.Min(hit, Far(nail, new[] { a[12] + a[4] * face[0] + a[8] * face[1], a[13] + a[5] * face[0] + a[9] * face[1], a[14] + a[6] * face[0] + a[10] * face[1] })); } }
            }
            Console.WriteLine($"{key} {kind}: {k * .05:F0} s, reach {reach:F3}, hit {hit:F4}, off {off:F4}, {string.Join(" ", seen)} | {card}");
            CollectionAssert.AreEqual(new[] { "go", "take", "carry", "up", "fix", "down", "look" }, seen); Assert.AreEqual(1 << kind, b.Iron); Assert.AreEqual(1, rig.says, "and it is told once"); Assert.IsNotNull(card);
            Assert.Less(reach, Grips.STRETCH, "no longer than an arm"); if (kind == Ironfits.SHOE) Assert.Less(hit, .004, "the hammer meets the nail"); Assert.Less(off, .03, "feet on the roof");
        }

        [Test]
        public void WhatIsOrderedIsMadeFirst()
        {
            for (int asked = 0; asked < 4; asked++)
            {
                var rig = Village("bld_house_v0", out var s, out var b, out _); var smithy = s.Smithy; Assert.NotNull(smithy); smithy.Taste = asked; Assert.IsTrue(s.Start(), s.Why); Assert.AreSame(b, s.B); Assert.AreEqual(asked == 0 ? Ironfits.SHOE : asked - 1, s.Kind);
            }
            // a house that has it already gets the next one; without a smithy nobody brings anything
            { var rig = Village("bld_house_v0", out var s, out var b, out _); b.Iron = 1 << Ironfits.SHOE; Assert.IsTrue(s.Start(), s.Why); Assert.AreEqual(Ironfits.VANE, s.Kind); }
            { var rig = Village("bld_house_v0", out var s, out var b, out _); b.Iron = 7; Assert.IsFalse(s.Start()); b.Iron = 0; b.Style = "stilt"; Assert.IsFalse(s.Start()); b.Style = "cottage"; rig.sites.List.Remove(s.Smithy); Assert.IsFalse(s.Start()); }
        }

        [Test]
        public void TheForgedThingsAreWhole()
        {
            foreach (string name in new[] { "own_if_shoe", "own_if_lamp", "own_if_pole", "own_if_cock", "own_if_hammer" }) { var m = Made(); Assert.IsTrue(Herds.Shape(name, m.Pos, m.Nor, m.Col, m.Tri), name); Assert.Greater(m.Tri.Count, 180, name); }
            var h = Read("bld_house_v0")["bld_house_v0"]; var fits = Ironfits.Of(h, "bld_house_v0"); int[] n = new int[8]; for (int bits = 0; bits < 8; bits++) { var m = Made(); Herds.Fitted(m, fits, bits); n[bits] = m.Count; } Assert.AreEqual(0, n[0]); Assert.AreEqual(n[7], n[1] + n[2] + n[4]); Assert.Greater(n[1], 0); Assert.Greater(n[2], 0); Assert.Greater(n[4], 0);
        }
    }
}
