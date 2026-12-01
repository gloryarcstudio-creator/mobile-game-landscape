// Checks the well sweep of step U58 against the running prototype: the place at 14,16 (beside the post, facing along
// the pole; one at a time); the pole pulled down (eased, leaning into it), held while the bucket fills (trembling), the
// draw counted once and the first told, the full bucket rising and spilling drops from under the pole's end, the rest
// at the top; letting go only at the top near the end; a pole no one holds swinging back to the top; the pole's pivot
// and end as decW58 and shTip give them; the drops falling and gone at their floor, 90 at most.
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class SweepTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; Sweep sw; Drops drops;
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
            drops = new Drops();
            sw = new Sweep(folk, land, lands, decor) { Drops = drops };
            toasts = 0;
            sw.Toast += (msg, secs) => toasts++;
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        [Test]
        public void TheWellSweep()
        {
            int c = Put(14, 16, Folk.T_SWEEP);
            Assert.IsTrue(Folk.RestKind(Folk.T_SWEEP));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_SWEEP));
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Shd);
            Assert.AreEqual(14.735, f.X, 1e-9); Assert.AreEqual(16.23, f.Z, 1e-9);
            Assert.AreEqual(0.0, f.Rot, 1e-12, "facing along the pole");
            Assert.AreEqual(0.0, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(15.0, 20.0));
            Assert.AreEqual(0.0, f.ShT, 1e-12); Assert.AreEqual(-1, f.ShC);
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsFalse(g.Rest, "one at a time");

            // pulling it down
            f.Wait = 100;
            sw.ShdFolk(f, .1);
            var S = sw.ShS[c];
            double e = .1 / 2.2;
            Assert.AreEqual(Sweep.SH_UP - e * e * (3 - 2 * e), S.Th, 1e-12);
            Assert.AreEqual(.1 + .16 * e, f.RotX, 1e-12, "leaning into it");
            Assert.IsTrue(S.Held); Assert.AreEqual(0.0, S.V, 1e-12);
            // the bucket in the well: held while it fills, the draw counted once, the first told
            for (int k = 0; k < 24; k++) sw.ShdFolk(f, .1);
            Assert.AreEqual(Sweep.SH_DOWN + System.Math.Sin(.3 * 9) * .015, S.Th, 1e-9, "trembling");
            Assert.AreEqual(.26, f.RotX, 1e-12);
            Assert.AreEqual(1, sw.ShN); Assert.AreEqual(0, f.ShC);
            Assert.IsTrue(folk.ChronKeys.Contains("shd1"));
            Assert.AreEqual(1, toasts, "the first draw is told");
            Assert.AreEqual(0, drops.List.Count, "nothing spilt yet");
            // rising, full: drops from under the pole's end
            int spilt = 0;
            for (int k = 0; k < 25; k++)
            {
                int n0 = drops.List.Count;
                sw.ShdFolk(f, .1);
                if (drops.List.Count == n0) continue;
                spilt++;
                var p = drops.List[drops.List.Count - 1];
                Sweep.Tip(S.Th, out double ty, out double tz);
                decor.Local(c, 0, ty - .47, tz, out double x, out double y, out double z);
                Assert.AreEqual(y, p.Y, 1e-9);
                Assert.That(System.Math.Abs(p.X - x), Is.LessThanOrEqualTo(.03 + 1e-9)); Assert.That(System.Math.Abs(p.Z - z), Is.LessThanOrEqualTo(.03 + 1e-9));
                Assert.AreEqual(0.0, p.Vx, 1e-12); Assert.AreEqual(0.0, p.Vz, 1e-12); Assert.AreEqual(0.0, p.Vy, 1e-12);
                Assert.AreEqual(land.CurY[c] + .2, p.Y0, 1e-9);
            }
            Assert.That(spilt, Is.GreaterThan(5), "about nine a second");
            e = (5 - 3) / 2.4;
            Assert.AreEqual(Sweep.SH_DOWN + e * e * (3 - 2 * e), S.Th, 1e-9);
            Assert.AreEqual(.26 - .2 * e, f.RotX, 1e-9);
            // resting at the top, straightening up
            for (int k = 0; k < 5; k++) sw.ShdFolk(f, .1);
            Assert.AreEqual(Sweep.SH_UP, S.Th, 1e-12); Assert.AreEqual(.34, f.RotX, 1e-12);
            for (int k = 0; k < 10; k++) sw.ShdFolk(f, .1);
            Assert.AreEqual(0.0, f.RotX, 1e-12);
            int steps = 0;
            while (sw.ShN < 2 && steps++ < 40) sw.ShdFolk(f, .1);
            Assert.That(steps, Is.InRange(27, 29), "a draw every 7 s");
            Assert.AreEqual(1, toasts);

            // near the end of the visit: lets go only at the top
            f.Wait = 1;
            steps = 0;
            while (f.ShT % 7 >= .3 - 1e-9 && steps++ < 80) sw.ShdFolk(f, .1);
            S.Held = false;
            sw.ShdFolk(f, .1);
            Assert.AreEqual(0.0, f.RotX, 1e-12);
            Assert.IsFalse(S.Held, "not held");

            // a pole no one holds swings back to the top
            folk.EndRest(f);
            S.Th = Sweep.SH_DOWN; S.V = 0; S.Held = false;
            sw.Update(.01);
            Assert.AreEqual(.14, S.V, 1e-12); Assert.AreEqual(Sweep.SH_DOWN + .0014, S.Th, 1e-12);
            for (int k = 0; k < 1000; k++) sw.Update(.01);
            Assert.AreEqual(Sweep.SH_UP, S.Th, 1e-4);
            S.Th = 0; S.Held = true;
            sw.Update(.01);
            Assert.AreEqual(0.0, S.Th, 1e-12, "held this frame");
            Assert.IsFalse(S.Held);

            Assert.AreEqual(System.Math.Sin(2 * 1.3 + c) * .04 * .8, Sweep.RopeSway(2, c, .5), 1e-12);
            // decW58 at 14,16 in the prototype: the pole's pivot SH_PIV, and its end shTip(SH_UP)
            decor.Local(c, Sweep.SH_PIV[0], Sweep.SH_PIV[1], Sweep.SH_PIV[2], out double px, out double py, out double pz);
            Assert.AreEqual(14.082911515872208, px, 1e-6); Assert.AreEqual(2.150000047683716, py, 1e-6); Assert.AreEqual(16.459730736962246, pz, 1e-6);
            Sweep.Tip(Sweep.SH_UP, out double uy, out double uz);
            Assert.AreEqual(1.2196786311489627, uy, 1e-12); Assert.AreEqual(.23827720345865971, uz, 1e-12);
            decor.Local(c, 0, uy, uz, out px, out py, out pz);
            Assert.AreEqual(14.641188719330868, px, 1e-6); Assert.AreEqual(2.4196786788326783, py, 1e-6); Assert.AreEqual(16.459730736962246, pz, 1e-6);
        }

        [Test]
        public void TheDrops()
        {
            drops.Add(1, 2, 3, .25, -.25, 1.5);
            var p = drops.List[0];
            drops.Update(.1);
            Assert.AreEqual(-.4, p.Vy, 1e-12);
            Assert.AreEqual(1.025, p.X, 1e-12); Assert.AreEqual(2.975, p.Z, 1e-12); Assert.AreEqual(1.96, p.Y, 1e-12);
            for (int k = 0; k < 5; k++) drops.Update(.1);
            Assert.AreEqual(0, drops.List.Count, "gone at its floor");
            for (int k = 0; k < 100; k++) drops.Add(k, 2, 0, 0, 0, 0);
            Assert.AreEqual(Drops.RBD, drops.List.Count);
            Assert.AreEqual(10.0, drops.List[0].X, 1e-12, "the oldest give way");
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/sweepmesh").bytes);
            CollectionAssert.AreEqual(new[] { "pole", "rope" }, System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(list, m => m.Type)));
            CollectionAssert.AreEqual(new[] { 144, 372 }, System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(list, m => m.N)));
        }
    }
}
