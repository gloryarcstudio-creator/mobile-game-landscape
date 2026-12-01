// Checks the pottery wheel and the spinning wheel of step U54 against the running prototype: the places at a wheel at
// 14,16 (turned a quarter; one at a time), the potter bent over the disc and a jug every 30 s of work (four on the
// shelf, glazed in turn; the first told once), the disc turning, the clay rising, the disc and the shelf's last place as
// the prototype puts them; the spinner's skein, new each visit, growing in 16 s and told when it is done, the wheel
// speeding up and slowing down, the skein shrinking when left, its colour by the cell, the wheel and the skein's places.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class CraftTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; Crafts cr;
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
            cr = new Crafts(folk, lands);
            toasts = 0;
            cr.Toast += (msg, secs) => toasts++;
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        [Test]
        public void ThePotteryWheel()
        {
            int c = Put(14, 16, Folk.T_POTTER);
            Assert.IsTrue(Folk.RestKind(Folk.T_POTTER));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_POTTER));
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Potter);
            Assert.AreEqual(14.26, f.X, 1e-9); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI / 2, f.Rot, 1e-12);
            Assert.AreEqual(.11, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(14.0, 22.0));
            var q = cr.PotS[c];
            Assert.AreEqual(0, q.N); Assert.AreEqual(0.0, q.P, 1e-12);
            Assert.IsTrue(cr.PotBusy(c));
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsFalse(g.Rest, "one at a time");

            folk.Update(.01, 1.0);
            Assert.AreEqual(.15 + System.Math.Sin(1.6 + f.Ph) * .04, f.RotX, 1e-12, "bent over the wheel");
            Assert.AreEqual(.01 / 30, q.P, 1e-12);
            q.P = 0;
            int steps = 0;
            while (cr.PotN == 0 && steps++ < 40) cr.PotFolk(f, 1, steps);
            Assert.That(steps, Is.InRange(30, 31), "a jug in 30 s of work");
            Assert.AreEqual(1, q.N); Assert.AreEqual(1, q.K);
            Assert.That(q.P, Is.LessThan(.05));
            Assert.IsTrue(folk.ChronKeys.Contains("pot1"));
            Assert.AreEqual(1, toasts, "the first jug is told");
            for (int k = 0; k < 5; k++) { q.P = .999; cr.PotFolk(f, .1, 0); }
            Assert.AreEqual(4, q.N, "four on the shelf");
            Assert.AreEqual(6, q.K); Assert.AreEqual(6, cr.PotN);
            Assert.AreEqual((2 + 6 + c) % 6, Crafts.GlazeOf(q, 2, c));

            Assert.AreEqual(14.0, Crafts.DiscTurn(true, 2), 1e-12); Assert.AreEqual(0.0, Crafts.DiscTurn(false, 2), 1e-12);
            Assert.AreEqual(.25, Crafts.ClayG(0), 1e-12); Assert.AreEqual(.68125, Crafts.ClayG(.5), 1e-12); Assert.AreEqual(1.0, Crafts.ClayG(.95), 1e-12);
            // decW54 / decW57 at 14,16 in the prototype: the disc (0, .2, .08) and the shelf's last place POT_SLOT[3]
            decor.Local(c, 0, .2, .08, out double x, out double y, out double z);
            Assert.AreEqual(14.482911515872209, x, 1e-6); Assert.AreEqual(1.4000000476837158, y, 1e-6); Assert.AreEqual(16.459730736962246, z, 1e-6);
            var s = Crafts.POT_SLOT[3];
            decor.Local(c, s[0], s[1], s[2], out x, out y, out z);
            Assert.AreEqual(14.552911515872209, x, 1e-6); Assert.AreEqual(1.6100000476837157, y, 1e-6); Assert.AreEqual(16.129730736962248, z, 1e-6);
            folk.EndRest(f);
            Assert.IsFalse(f.Potter);
            Assert.IsFalse(cr.PotBusy(c));
        }

        [Test]
        public void TheSpinningWheel()
        {
            int c = Put(14, 16, Folk.T_SPIN);
            Assert.IsTrue(Folk.RestKind(Folk.T_SPIN));
            cr.UpdateSpin(.1);
            var S = cr.SpinS[c];
            Assert.AreEqual(0.0, S.V, 1e-12);
            var f = folk.People[0];
            S.Yarn = .7;
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Spin);
            Assert.IsFalse(f.YarnDone);
            Assert.AreEqual(0.0, S.Yarn, 1e-12, "a new skein each time");
            Assert.AreEqual(14.2, f.X, 1e-9); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI / 2, f.Rot, 1e-12);
            Assert.AreEqual(.1, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(18.0, 28.0));
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsFalse(g.Rest, "one at a time");

            cr.UpdateSpin(.1);
            Assert.AreEqual(.63, S.V, 1e-12, "speeding up");
            Assert.AreEqual(.063, S.A, 1e-12);
            f.Wait = 10;
            for (int k = 0; k < 80; k++) { f.Wait -= .1; cr.SpinFolk(f, .1, k * .1); }
            Assert.AreEqual(.5, S.Yarn, 1e-9, "half a skein in 8 s");
            Assert.AreEqual(.08 + System.Math.Sin(7.9 * 3 + f.Ph) * .02, f.RotX, 1e-12);
            Assert.AreEqual(0, toasts);
            for (int k = 0; k < 15; k++) { f.Wait -= .1; cr.SpinFolk(f, .1, 0); }
            Assert.IsTrue(f.YarnDone);
            Assert.AreEqual(1, cr.SpinN);
            Assert.IsTrue(folk.ChronKeys.Contains("spin1"));
            Assert.AreEqual(1, toasts, "the first skein is told");
            double yarn = S.Yarn;
            folk.EndRest(f);
            Assert.IsFalse(f.Spin);
            double v = S.V;
            cr.UpdateSpin(.5);
            Assert.AreEqual(v - v * .3, S.V, 1e-12, "slowing down");
            Assert.AreEqual(yarn - .5 / 90, S.Yarn, 1e-12, "the skein shrinks when left");

            Assert.AreEqual(0, Crafts.YarnOf(14, 16), "the prototype's (hash(14,16)*4|0)%4");
            Assert.AreEqual(.7, Crafts.YarnK(.5), 1e-12);
            // decW57 at 14,16 in the prototype: the wheel (.1, .34, .12) and the skein (.1, .28, -.14)
            decor.Local(c, .1, .34, .12, out double x, out double y, out double z);
            Assert.AreEqual(14.522911515872208, x, 1e-6); Assert.AreEqual(1.540000047683716, y, 1e-6); Assert.AreEqual(16.359730736962245, z, 1e-6);
            decor.Local(c, .1, .28, -.14, out x, out y, out z);
            Assert.AreEqual(14.262911515872208, x, 1e-6); Assert.AreEqual(1.4800000476837158, y, 1e-6); Assert.AreEqual(16.359730736962245, z, 1e-6);
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/craftmesh").bytes);
            CollectionAssert.AreEqual(new[] { "disc", "clay", "jug", "wheel", "yarn" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 180, 360, 360, 840, 240 }, list.Select(m => m.N).ToArray());
        }
    }
}
