// The island's own houses as the scenes see them (step U680), read from the models themselves (village455.bytes): the chimney stands on the roof,
// the windows are where the glass is, the porch and the places for a nest are found, and the sweep's side comes from the ground beside the house.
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
    public class OwnHouseTests
    {
        // the models as HeadlandArt reads them, without the chimneys: the mesh, and of it the glass
        static Dictionary<string, (float[] all, float[] glass)> Read()
        {
            var L = new Dictionary<string, (float[], float[])>();
            using (var rd = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("TerraMir/village455").bytes)))
            {
                bool indexed = Encoding.ASCII.GetString(rd.ReadBytes(4)) == "V451"; int models = rd.ReadInt32();
                for (int k = 0; k < models; k++)
                {
                    string key = Encoding.UTF8.GetString(rd.ReadBytes(rd.ReadInt32())); int n = rd.ReadInt32(), m = indexed ? rd.ReadInt32() : n; var v = new float[n][];
                    for (int j = 0; j < n; j++) { v[j] = new float[11]; for (int q = 0; q < 11; q++) v[j][q] = rd.ReadSingle(); }
                    var all = new float[m * 3]; var glass = new List<float>(); var t = new int[m]; for (int j = 0; j < m; j++) t[j] = indexed ? rd.ReadUInt16() : j;
                    for (int j = 0; j < m; j++) for (int q = 0; q < 3; q++) all[j * 3 + q] = v[t[j]][q];
                    for (int j = 0; j < m; j += 3) { var c = v[t[j]]; if (Evening.Glass(c[8], c[9], c[10])) for (int q = 0; q < 9; q++) glass.Add(all[j * 3 + q]); }
                    L[key] = (all, glass.ToArray());
                }
            }
            return L;
        }

        // step U980: a sheaf on the open ring at the top of each straw roof
        [Test]
        public void NobodyLooksThroughTheStraw()
        {
            var models = Read(); foreach (string name in Topknot.Names)
            {
                var all = models[name].all; int ring = 0; for (int k = 0; k < all.Length; k += 3) if (Math.Abs(all[k + 1] - Topknot.Ring(name)) < .002) { double r = TerraMath.JsHypot(all[k] - Topknot.X, all[k + 2] - Topknot.Z); if (r < Topknot.HOLE + .003) { ring++; Assert.Greater(r, Topknot.HOLE - .003, name); } } Assert.GreaterOrEqual(ring, 24, name + ": the ring is there");
                var quads = Topknot.Build(name); Assert.AreEqual(Topknot.SIDES * 5 + Topknot.SIDES / 2, quads.Count); double low = quads.Min(q => q.P.Min(p => p[1])), wide = quads[0].P.Take(2).Min(p => TerraMath.JsHypot(p[0] - Topknot.X, p[2] - Topknot.Z)); Assert.Less(low, Topknot.Ring(name) - .02, "its skirt lies over the straw"); Assert.Greater(wide, Topknot.HOLE + .03);
                for (int k = 0; k < quads.Count; k++) { var q = quads[k]; Assert.AreEqual(1, Math.Sqrt(q.N.Sum(x => x * x)), 1e-9); foreach (var uv in q.Uv) { Assert.That(uv[0], Is.InRange(.25, .375)); Assert.That(uv[1], Is.InRange(.75, 1)); } double x0 = q.P.Average(p => p[0]) - Topknot.X, z0 = q.P.Average(p => p[2]) - Topknot.Z; if (k < Topknot.SIDES * 5) Assert.Greater(q.N[0] * x0 + q.N[2] * z0, 0, "looks out"); else Assert.Greater(q.N[1], 0, "looks up"); }
            }
            Assert.IsFalse(Topknot.Has("pass_small")); Assert.IsFalse(Topknot.Has(null));
        }

        [Test]
        public void EveryModelHasItsParts()
        {
            var models = Read(); int nests = 0;
            foreach (string name in Flues.Names)
            {
                string key = models.ContainsKey(name) ? name : "bld_" + name; Assert.IsTrue(models.ContainsKey(key), name); bool plain = key.StartsWith("bld_house");
                var h = new OwnHouse(key, models[key].all, models[key].glass);
                Assert.AreEqual(plain ? 3 : 1, h.Panes.Count, key + ": windows");
                foreach (var p in h.Panes)
                {
                    Assert.That(p[5], Is.InRange(.1, .12), key); Assert.That(p[6], Is.InRange(.1, .13), key); Assert.AreEqual(1, Math.Sqrt(p[3] * p[3] + p[4] * p[4]), 1e-6);
                    Assert.Greater(p[0] * p[3] + p[2] * p[4], .1, key + ": the way out of the house"); Assert.That(p[1], Is.InRange(.3, .6), key);
                }
                // the turn is the front's: a pane looks along the house's front or to its side
                foreach (var p in h.Panes) { double a = (Math.Atan2(p[3], p[4]) - h.Turn) / (Math.PI / 2); Assert.AreEqual(Math.Round(a), a, .02, key + ": turned as its windows are"); }
                if (plain) { var e = h.Porch(); Assert.IsNotNull(e, key + ": a porch"); Assert.That(e[0], Is.InRange(.45, .75), key); Assert.That(e[1], Is.InRange(.45, .9), key); }
                nests += h.Nests().Count > 0 ? 1 : 0;

                // the chimney: its foot is under the roof all round, its top well over it
                var q = Flues.Build(key); double low = q.Min(f => f.P.Min(c => c[1])), roof = 0; Assert.AreEqual(11, q.Count);
                for (int k = 0; k < 9; k++)
                {
                    double c = Math.Cos(h.Turn), s = Math.Sin(h.Turn), u = (k % 3 - 1) * Flues.HALF, w = (k / 3 - 1) * Flues.HALF, y = h.Height(h.Flue[0] + u * c + w * s, h.Flue[2] - u * s + w * c);
                    Assert.Greater(y, low, key + ": no gap under the chimney"); roof = Math.Max(roof, y);
                }
                Assert.That(h.Flue[1] - roof, Is.InRange(.15, .4), key);
                foreach (var f in q) foreach (var uv in f.Uv) Assert.IsTrue(uv.All(x => x > 0 && x < 1), "inside the picture");
            }
            Assert.Greater(nests, 20, "most models have a place for a nest");
            Assert.IsNull(Flues.Top("bld_palm_small"), "a hut has no chimney"); Assert.AreEqual(28, Flues.Names.Count);
        }

        // a ray looks only at the triangles it can meet, and finds what a look at all of them finds (step U955)
        [Test]
        public void ShortWayToARaysTriangle()
        {
            var models = Read(); int hit = 0;
            foreach (var m in models.Values)
            {
                var h = new OwnHouse("", m.all, m.glass);
                for (double x = -1.7; x <= 1.7; x += .31)
                    for (double z = -1.7; z <= 1.7; z += .29)
                    {
                        double far = SwallowNest.Ray(m.all, x, 4, z, 0, -1, 0, 5), low = SwallowNest.Ray(m.all, x, .35, z, 0, -1, 0, .35); if (far >= 0) hit++;
                        Assert.AreEqual(far < 0 ? -1 : 4 - far, h.Height(x, z)); Assert.AreEqual(low < 0 ? 0 : .35 - low, h.Floor(x, z));
                    }
                int asked = 1; while (!h.Searched()) asked++; Assert.AreEqual(8, asked, "a part of the walls at a time"); var nests = h.Nests(); Assert.IsTrue(h.Searched()); Assert.AreSame(nests, h.Nests());
                foreach (var q in nests)
                {
                    double far = SwallowNest.Ray(m.all, q[0] + q[3], q[1], q[2] + q[4], -q[3], 0, -q[4], 1.2);
                    Assert.AreEqual(1, far, 1e-4, "on the first wall from outside");
                }
            }
            Assert.Greater(hit, 1000);
        }

        [Test]
        public void TheFacesOfTheChimneyLookOutwards()
        {
            foreach (var f in Flues.Build("bld_house2_v1"))
            {
                double[] a = f.P[0], b = f.P[1], c = f.P[2], u = { b[0] - a[0], b[1] - a[1], b[2] - a[2] }, v = { c[0] - a[0], c[1] - a[1], c[2] - a[2] };
                double[] n = { u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0] };
                Assert.Greater(n[0] * f.N[0] + n[1] * f.N[1] + n[2] * f.N[2], 1e-4);
            }
        }

        [Test]
        public void SmokeComesFromTheHousesOwnChimney()
        {
            var rig = new SceneRig(new[] { 15, 13 }); var ch = new Chimneys(null, rig.sites, rig.land, rig.lands);
            Assert.AreEqual(0, ch.Sources().Count, "nothing in the table");
            ch.Own = b => b.T == "house" ? new[] { .1, 1.5, -.2 } : null; var s = ch.Sources(); Assert.AreEqual(1, s.Count);
            var m = Evening.Origin(rig.land, 15, 13); Assert.AreEqual(m[0] + .1, s[0][0], 1e-9); Assert.AreEqual(m[1] + 1.5, s[0][1], 1e-9); Assert.AreEqual(m[2] - .2, s[0][2], 1e-9);
            ch.Own = b => new double[0]; Assert.AreEqual(0, ch.Sources().Count, "a hut without a chimney");
        }

        // the sweep on a model of the island: up the side whose cell is free, over the roof beside the chimney, never in the air or under the tiles
        [TestCase("bld_house_v0"), TestCase("bld_house2_v1"), TestCase("bld_house_v2")]
        public void TheSweepWalksOnTheRoof(string key)
        {
            var model = Read()[key]; var rig = new SceneRig(new[] { 15, 13 }); var house = new OwnHouse(key, model.all, model.glass);
            var s = new ChimneySweep(rig.land, rig.lands, rig.sites, rig.folk) { Own = b => house }; rig.Wire(s, 94);
            Assert.IsTrue(s.Start(true)); var m = Evening.Origin(rig.land, 15, 13); int roof = 0;
            for (int k = 0; k < 4000 && s.St != "off"; k++)
            {
                rig.folk.Update(.05, k * .05); s.Update(.05, k * .05);
                if (s.St != "roof" || s.F == null) continue; roof++;
                rig.folk.Update(0, k * .05); Folk.Drawn(s.F, out double x, out double y, out double z); double h = house.Height(x - m[0], z - m[2]);
                Assert.AreEqual(h, y - m[1], .03, key + ": feet on the roof"); Assert.That(Math.Sqrt(Math.Pow(x - m[0] - house.Flue[0], 2) + Math.Pow(z - m[2] - house.Flue[2], 2)), Is.InRange(.15, .35), "an arm from the chimney");
            }
            Assert.Greater(roof, 100, key);
        }

        // step U681: the resident washes the glass itself, standing before it, and looks at it; the herbs hang under the edge of the porch
        [TestCase("bld_house_v0"), TestCase("bld_house2_v1"), TestCase("bld_house_v2")]
        public void TheWindowThatIsWashedIsTheHousesOwn(string key)
        {
            var model = Read()[key]; var rig = new SceneRig(new[] { 15, 13 }); var house = new OwnHouse(key, model.all, model.glass);
            var s = new WindowWasher(rig.land, rig.lands, rig.sites, rig.folk) { Own = b => house }; rig.Wire(s, 190); Assert.IsTrue(s.Start(true), key); int soap = 0;
            var m = Evening.Origin(rig.land, 15, 13); var pane = house.Panes.OrderBy(p => Math.Abs(p[0] + m[0] - s.Gx) + Math.Abs(p[2] + m[2] - s.Gz)).First();
            for (int k = 0; k < 4000 && s.St != "off"; k++)
            {
                rig.folk.Update(.05, k * .05); s.Update(.05, k * .05); if (s.St != "soap" && s.St != "wipe") continue; soap++;
                var r = s.Rag.M[0]; double x = r[12] - m[0] - pane[0], y = r[13] - m[1] - pane[1], z = r[14] - m[2] - pane[2], o = x * pane[3] + z * pane[4], a = x * pane[4] - z * pane[3];
                Assert.That(o, Is.InRange(.005, .07), key + ": on the glass"); Assert.Less(Math.Abs(a), pane[5] + .01, key + ": across it"); Assert.Less(Math.Abs(y), pane[6] + .01, key + ": up it");
                Folk.Drawn(s.F, out double fx, out _, out double fz); double dx = fx - m[0] - pane[0], dz = fz - m[2] - pane[2], away = dx * pane[3] + dz * pane[4]; Assert.That(away, Is.InRange(.12, .3), key + ": an arm before the wall");
                Assert.Greater(-Math.Sin(s.F.Rot) * pane[3] - Math.Cos(s.F.Rot) * pane[4], .99, key + ": looks at it");
            }
            Assert.Greater(soap, 100, key);
        }

        [TestCase("bld_house_v0"), TestCase("bld_house2_v1"), TestCase("bld_house_v2")]
        public void TheHerbsHangUnderThePorch(string key)
        {
            var model = Read()[key]; var rig = new SceneRig(new[] { 15, 13 }); var house = new OwnHouse(key, model.all, model.glass);
            var s = new Herbalist(rig.land, rig.lands, rig.sites, rig.folk) { Own = b => house }; rig.Wire(s, 193); Assert.IsTrue(s.Start(true), key); var m = Evening.Origin(rig.land, 15, 13);
            for (int k = 0; k < 6000 && s.St != "off"; k++) { rig.folk.Update(.05, k * .05); s.Update(.05, k * .05); }
            Assert.AreEqual(4, s.Hung, key); Assert.AreEqual(4, s.Bunch.N); var q = house.Porch();
            for (int k = 0; k < 4; k++)
            {
                var b = s.Bunch.M[k]; double x = b[12] - m[0], z = b[14] - m[2], c = Math.Cos(house.Turn), t = Math.Sin(house.Turn), u = x * c - z * t, w = x * t + z * c;
                Assert.AreEqual(q[1], w, .05, key + ": along the edge"); Assert.Less(Math.Abs(u), q[2], key + ": not past its corners"); Assert.That(q[0] - (b[13] - m[1]), Is.InRange(0, .08), key + ": right under it");
            }
        }
    }
}
