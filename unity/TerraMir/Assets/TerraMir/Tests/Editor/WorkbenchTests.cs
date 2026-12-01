// Checks the workbench of step U56 against the running prototype: the place at 14,16 (turned a quarter; one at a time),
// the push along the board and the step with it (banLocal), the lean, the lift on the way back, two shavings at the end
// of each push from where decW58 puts the plane's end, thrown sideways from the bench, the second stroke told once; the
// plane put back in the last second and sliding back when left, the plane's place; the shavings falling, landing and
// lying (16 at most under a bench), and gone with the bench.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class WorkbenchTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; Workbench wb;
        int toasts;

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
            folk.Spawn(5);
            works.Stock.Wood = 40; works.Stock.Food = 0;
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, sites) { Unseat = folk.Unseat };
            wb = new Workbench(folk, land, lands, decor);
            toasts = 0;
            wb.Toast += (msg, secs) => toasts++;
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        [Test]
        public void TheWorkbench()
        {
            int c = Put(14, 16, Folk.T_BENCHWORK);
            Assert.IsTrue(Folk.RestKind(Folk.T_BENCHWORK));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_BENCHWORK));
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Wb);
            Assert.AreEqual(14.16, f.X, 1e-9); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI / 2, f.Rot, 1e-12);
            Assert.AreEqual(0.0, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(13.0, 19.0));
            Assert.AreEqual(0.0, f.WbT, 1e-12); Assert.IsFalse(f.WbS);
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsFalse(g.Rest, "one at a time");

            // pushing the plane: at .1 s, .08 of the stroke
            f.Wait = 10;
            wb.WbFolk(f, .1);
            var P = wb.Get(c);
            double px = -.2 + .38 * (.08 / .6);
            Assert.AreEqual(px, P.Px, 1e-9); Assert.AreEqual(0.0, P.Py, 1e-12);
            Assert.AreEqual(.12 + .18 * (.08 / .6), f.RotX, 1e-9, "leaning into it");
            Assert.IsTrue(f.WbS);
            Assert.AreEqual(14.16, f.X, 1e-9); Assert.AreEqual(16.5 - px * .55, f.Z, 1e-9, "stepping along with it");
            for (int k = 0; k < 6; k++) wb.WbFolk(f, .1);
            Assert.AreEqual(0, wb.Shav.Count, "not yet at the end of the push");
            // at .8 s the plane is drawn back: two shavings
            wb.WbFolk(f, .1);
            Assert.IsFalse(f.WbS);
            Assert.AreEqual(1, wb.WbN);
            Assert.AreEqual(.142, P.Px, 1e-9); Assert.AreEqual(.025 * System.Math.Sin(System.Math.PI * .1), P.Py, 1e-9);
            Assert.AreEqual(.282, f.RotX, 1e-9);
            Assert.AreEqual(16.4219, f.Z, 1e-9, "banLocal(c, .142*.55, -.34) in the prototype");
            Assert.AreEqual(2, wb.Shav.Count);
            Assert.AreEqual(0, toasts);
            int steps = 0;
            while (wb.WbN < 2 && steps++ < 30) wb.WbFolk(f, .1);
            Assert.That(steps, Is.InRange(12, 13), "a stroke each 1.25 s");
            Assert.IsTrue(folk.ChronKeys.Contains("wb1"));
            Assert.AreEqual(1, toasts, "the second stroke is told");
            Assert.AreEqual(4, wb.Shav.Count);
            double rot = System.Math.PI / 2;
            foreach (var p in wb.Shav)
            {
                // decW58(c) applied to (.25, .52, .02) in the prototype
                Assert.AreEqual(14.422911515872208, p.X, 1e-6); Assert.AreEqual(1.7200000476837158, p.Y, 1e-6); Assert.AreEqual(16.209730736962246, p.Z, 1e-6);
                double sp = System.Math.Sqrt(p.Vx * p.Vx + p.Vz * p.Vz), a = System.Math.Atan2(p.Vx, p.Vz);
                Assert.That(sp, Is.InRange(.35, .75));
                double off = a - (rot + System.Math.PI / 2); off -= 2 * System.Math.PI * System.Math.Round(off / (2 * System.Math.PI));
                Assert.That(System.Math.Abs(off), Is.LessThanOrEqualTo(.8 + 1e-9), "sideways from the bench");
                Assert.That(p.Vy, Is.InRange(.5, 1.1));
                Assert.AreEqual(c, p.C); Assert.AreEqual(1.2000000476837158, p.Gy, 1e-9); Assert.IsFalse(p.Land);
            }

            // the shavings fly
            var s0 = wb.Shav[0]; double vy = s0.Vy, x0 = s0.X, y0 = s0.Y, z0 = s0.Z, ry = s0.Ry, rx = s0.Rx;
            wb.Update(.01);
            Assert.AreEqual(vy - .032, s0.Vy, 1e-12);
            Assert.AreEqual(x0 + s0.Vx * .01, s0.X, 1e-12); Assert.AreEqual(y0 + s0.Vy * .01, s0.Y, 1e-12); Assert.AreEqual(z0 + s0.Vz * .01, s0.Z, 1e-12);
            Assert.AreEqual(ry + .07, s0.Ry, 1e-12); Assert.AreEqual(rx + .05, s0.Rx, 1e-12); Assert.AreEqual(.01, s0.Age, 1e-12);

            // in the last second the plane is put back and the resident straightens up
            f.Wait = .5;
            double px0 = P.Px;
            wb.WbFolk(f, .1);
            Assert.AreEqual(px0 + (.16 - px0) * .4, P.Px, 1e-12);
            Assert.AreEqual(0.0, P.Py, 1e-12); Assert.AreEqual(0.0, f.RotX, 1e-12);
            folk.EndRest(f);
            Assert.IsFalse(f.Wb);
            double px1 = P.Px;
            wb.Update(.01);
            Assert.AreEqual(px1, P.Px, 1e-12, "held this frame");
            wb.Update(.01);
            Assert.AreEqual(px1 + (.16 - px1) * .03, P.Px, 1e-12, "left, it slides back");

            // they land and lie under the bench
            for (int k = 0; k < 300; k++) wb.Update(.01);
            Assert.AreEqual(4, wb.Shav.Count);
            foreach (var p in wb.Shav)
            {
                Assert.IsTrue(p.Land);
                Assert.AreEqual(System.Math.Max(p.Gy, land.StandY(p.X, p.Z)) + .006, p.Y, 1e-9);
                Assert.AreEqual(System.Math.PI / 2, p.Rx, 1e-12);
            }
            // sixteen at most under a bench
            double gy = land.CurY[c], g0 = System.Math.Max(gy, land.StandY(14.3, 16.2)) + .006;
            for (int k = 0; k < 18; k++) wb.Shav.Add(new Workbench.Shaving { X = 14.3, Y = g0 + .001, Z = 16.2, Vy = -1, C = c, Gy = gy });
            wb.Update(.01);
            Assert.AreEqual(16, wb.Shav.Count(p => p.Land && p.C == c));
            Assert.AreEqual(16, wb.Shav.Count);
            // and gone with the bench
            land.Obj[c] = 0; land.ObjVersion++;
            wb.Update(.01);
            Assert.AreEqual(0, wb.Shav.Count);

            // the plane on the bench at rest: decW58(c) applied to (.16, .4925, .02) in the prototype
            decor.Local(c, .16, .4925, .02, out double x, out double y, out double z);
            Assert.AreEqual(14.422911515872208, x, 1e-6); Assert.AreEqual(1.6925000476837158, y, 1e-6); Assert.AreEqual(16.299730736962246, z, 1e-6);
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/benchmesh").bytes);
            CollectionAssert.AreEqual(new[] { "plane", "shaving" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 180, 144 }, list.Select(m => m.N).ToArray());
        }
    }
}
