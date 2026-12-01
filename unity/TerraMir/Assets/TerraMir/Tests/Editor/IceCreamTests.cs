// Checks the ice-cream cart of step U104 against the running prototype: the places at 14,16 (the first behind the cart
// selling, then two buyers before it, one on each side; three at most; not late in the day nor in the rain), icFolk (the
// seller bending over the cart while a buyer waits, the cone after 2.4 s, the first one told, the buyer turning about with
// it, everyone leaving soon when there is no seller or the cart closes) and updateCarts' umbrella opening and folding.
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class IceCreamTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; IceCream ic;
        double eve, rainK; int toasts;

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
            eve = 0; rainK = 0;
            folk.Eve = () => eve; folk.Rain = over => rainK > over;
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, sites) { Unseat = folk.Unseat };
            ic = new IceCream(folk, lands);
            toasts = 0;
            ic.Toast += (msg, secs) => toasts++;
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        [Test]
        public void TheSellerAndTheBuyers()
        {
            int c = Put(14, 16, Folk.T_ICECART);
            Assert.IsTrue(Folk.RestKind(Folk.T_ICECART));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_ICECART));
            // the first sells behind the cart: banLocal(c, 0, -.36)
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsTrue(f.Rest); Assert.AreEqual(1, f.Icv);
            Assert.AreEqual(14.14, f.X, 1e-9); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI / 2, f.Rot, 1e-12); Assert.AreEqual(0.0, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(30.0, 44.0));
            // two buy before it: banLocal(c, ∓.2, .44), facing the cart
            var g = folk.People[1]; var h = folk.People[2];
            f.Wait = 2;
            SitAt(g, c);
            Assert.IsTrue(g.Rest); Assert.AreEqual(2, g.Icv); Assert.AreEqual(0, g.Ics);
            Assert.AreEqual(14.94, g.X, 1e-9); Assert.AreEqual(16.7, g.Z, 1e-9);
            Assert.AreEqual(4.71238898038469, g.Rot, 1e-12); Assert.AreEqual(0.0, g.IcT); Assert.IsFalse(g.Cone);
            Assert.That(g.ConeC, Is.InRange(0, 2)); Assert.That(g.Wait, Is.InRange(11.0, 15.0));
            Assert.AreEqual(8.0, f.Wait, 1e-12, "the seller stays for the buyer");
            SitAt(h, c);
            Assert.IsTrue(h.Rest); Assert.AreEqual(2, h.Icv); Assert.AreEqual(1, h.Ics);
            Assert.AreEqual(14.94, h.X, 1e-9); Assert.AreEqual(16.3, h.Z, 1e-9);
            var k4 = folk.People[3];
            SitAt(k4, c);
            Assert.IsFalse(k4.Rest, "three at most");
            folk.EndRest(h);
            Assert.AreEqual(0, h.Icv); Assert.IsFalse(h.Cone);
            eve = .61; SitAt(k4, c); Assert.IsFalse(k4.Rest, "not late in the day"); eve = 0;
            rainK = .31; SitAt(k4, c); Assert.IsFalse(k4.Rest, "not in the rain"); rainK = 0;
            SitAt(k4, c);
            Assert.IsTrue(k4.Rest); Assert.AreEqual(2, k4.Icv); Assert.AreEqual(1, k4.Ics);
        }

        [Test]
        public void SellingACone()
        {
            int c = Put(14, 16, Folk.T_ICECART);
            var v = folk.People[0]; var b = folk.People[1];
            SitAt(v, c); SitAt(b, c);
            v.Ph = .4; b.Ph = 1.1; b.IcT = 0; b.Cone = false; v.Wait = 30; b.Wait = 12;
            // icFolk in the prototype, 20 + .05 a frame: the buyer's time, its cone, its lean, the seller's lean
            double t = 20;
            for (int q = 0; q < 60; q++)
            {
                t += .05; ic.IcFolk(b, .05, t); ic.IcFolk(v, .05, t);
                if (q == 11) { Assert.AreEqual(.6, b.IcT, 1e-9); Assert.IsFalse(b.Cone); Assert.AreEqual(0.0, b.RotX); Assert.AreEqual(.03, v.RotX, 1e-12, "upright while no one waits"); }
                if (q == 19) Assert.AreEqual(0.36816340997315883, v.RotX, 1e-9, "bending over the cart");
                if (q == 39) Assert.AreEqual(0.2844680851161023, v.RotX, 1e-9);
                if (q == 46) { Assert.IsFalse(b.Cone); Assert.AreEqual(0, ic.CreamN); }
                if (q == 51) { Assert.IsTrue(b.Cone); Assert.AreEqual(-.12, b.RotX, 1e-12, "licking it"); Assert.AreEqual(.03, v.RotX, 1e-12); }
            }
            Assert.AreEqual(1, ic.CreamN); Assert.IsTrue(folk.ChronKeys.Contains(IceCream.CHRON)); Assert.AreEqual(1, toasts);
            Assert.AreEqual(4.71238898038469, b.Rot, 1e-12);
            for (int q = 0; q < 40; q++) { t += .05; ic.IcFolk(b, .05, t); }
            Assert.AreEqual(4.99999999999999, b.IcT, 1e-9); Assert.AreEqual(4.512739594709366, b.Rot, 1e-9, "turning about with it"); Assert.AreEqual(0.0, b.RotX);
            // no seller: the buyer leaves soon; the cart closes: the seller packs up within a second, the buyers within two
            v.Rest = false; b.Cone = false; b.Wait = 9; ic.IcFolk(b, .05, t);
            Assert.AreEqual(.3, b.Wait, 1e-12); v.Rest = true;
            eve = .61; v.Wait = 30; ic.IcFolk(v, .05, t); Assert.AreEqual(1.0, v.Wait, 1e-12);
            b.Cone = true; b.Wait = 9; ic.IcFolk(b, .05, t); Assert.AreEqual(2.0, b.Wait, 1e-12);
            Assert.AreEqual(1, ic.CreamN, "one cone");
        }

        [Test]
        public void TheUmbrellaOpensAndFolds()
        {
            int c = Put(14, 16, Folk.T_ICECART);
            ic.Update(.1);
            Assert.AreEqual(1.0, ic.Umb(c, out double sx, out double sy));
            Assert.AreEqual(1.0, sx, 1e-12); Assert.AreEqual(1.0, sy, 1e-12);
            // decW58 for the umbrella: the cart's place, the umbrella .05 along it and 1.09 up (umbM in the prototype)
            decor.Pose(c, out double x, out double y, out double z, out double rot);
            Assert.AreEqual(System.Math.PI / 2, rot, 1e-9);
            Assert.AreEqual(14.402911186218262, x + .05 * System.Math.Cos(rot), 1e-5); Assert.AreEqual(2.2899999618530273, y + 1.09, 1e-5);
            Assert.AreEqual(16.409730911254883, z - .05 * System.Math.Sin(rot), 1e-5);
            eve = .61;
            for (int q = 0; q < 10; q++) ic.Update(.1);
            Assert.AreEqual(0.1999999999999995, ic.Umb(c, out sx, out sy), 1e-12, "folding when the cart closes");
            Assert.AreEqual(0.2473600059747696, sx, 1e-6); Assert.AreEqual(1.806399941444397, sy, 1e-6);
            eve = 0;
            ic.Update(.5);
            Assert.AreEqual(.6, ic.Umb(c, out sx, out sy), 1e-12);
        }
    }
}
