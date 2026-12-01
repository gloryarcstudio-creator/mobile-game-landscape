// Checks the anvil and the grindstone of step U55 against the running prototype: the places at 14,16 (turned a quarter;
// one at a time), a new horseshoe each visit, a blow each time the swing comes round with seven sparks from the anvil's
// top as decW57 gives it, the shoe beaten cooler, the forge heating and cooling, the hammer's swing (hamAngle), the first
// horseshoe told; the grinder leaning in while the blade is on the stone, three sparks every .09 s thrown away from the
// stone (from where decW58 puts the blade), the stone speeding up, the first sharp axe told; the sparks falling and gone.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class SmithTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; Smithy sm;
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
            sm = new Smithy(folk, lands, decor);
            toasts = 0;
            sm.Toast += (msg, secs) => toasts++;
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        [Test]
        public void TheAnvil()
        {
            int c = Put(14, 16, Folk.T_ANVIL);
            Assert.IsTrue(Folk.RestKind(Folk.T_ANVIL));
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Smith);
            Assert.AreEqual(14.2, f.X, 1e-9); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI / 2, f.Rot, 1e-12);
            Assert.AreEqual(0.0, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(14.0, 22.0));
            Assert.IsFalse(f.ShoeDone);
            var A = sm.AnvS[c];
            Assert.AreEqual(0.0, A.Shoe, 1e-12); Assert.AreEqual(0.0, A.Heat, 1e-12);
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsFalse(g.Rest, "one at a time");
            folk.EndRest(f);
            A.Shoe = .5;
            SitAt(f, c);
            Assert.AreEqual(0.0, A.Shoe, 1e-12, "a new horseshoe each visit");

            // with the phase 0 the swing comes round at t = 1/1.15 and 2/1.15
            f.Ph = 0; f.Wait = 10; f.HamP = 0;
            for (int k = 0; k <= 40; k++) { f.Wait -= .05; sm.SmithFolk(f, .05, k * .05); }
            Assert.AreEqual(2, sm.StrikeN, "a blow a swing");
            Assert.AreEqual(.16, A.Shoe, 1e-12);
            Assert.AreEqual(41 * .05 / 3, A.Heat, 1e-9, "the forge heats in 3 s");
            Assert.AreEqual(14, sm.Sparks.Count, "seven sparks a blow");
            foreach (var p in sm.Sparks)
            {
                // decW57(c) applied to (0, .31, 0) in the prototype
                Assert.AreEqual(14.402911515872209, p.X, 1e-6); Assert.AreEqual(1.5100000476837159, p.Y, 1e-6); Assert.AreEqual(16.459730736962246, p.Z, 1e-6);
                Assert.That(System.Math.Sqrt(p.Vx * p.Vx + p.Vz * p.Vz), Is.InRange(.35, .9));
                Assert.That(p.Vy, Is.InRange(.4, 1.2)); Assert.That(p.L, Is.InRange(.3, .65));
            }
            Assert.AreEqual(.05, f.RotX, 1e-12, "at .3 of the swing (t 2), not yet leaning in");
            Assert.AreEqual(0, toasts);
            f.Wait = 2.5;
            for (int k = 0; k < 40; k++) { f.Wait -= .05; sm.SmithFolk(f, .05, 2.05 + k * .05); }
            Assert.IsTrue(f.ShoeDone);
            Assert.AreEqual(1, sm.SmithN);
            Assert.IsTrue(folk.ChronKeys.Contains("smith1"));
            Assert.AreEqual(1, toasts, "the first horseshoe is told");
            Assert.IsTrue(sm.SmithBusy(c));

            // hamAngle at points of the swing, from the prototype
            double[] at = { 0, .35, .71, .85, .99 };
            double[] want = { .1, -0.6424621202458749, -0.9488333333333333, -0.6874999999999996, 0.031166666666666898 };
            for (int k = 0; k < at.Length; k++) Assert.AreEqual(want[k], Smithy.HamAngle(at[k]), 1e-9, "the hammer at " + at[k]);

            // left alone it cools; the sparks fall and are gone
            folk.EndRest(f);
            Assert.IsFalse(f.Smith);
            A.Heat = .6; A.Shoe = .5;
            var s0 = sm.Sparks[0]; double vy = s0.Vy, y0 = s0.Y, t0 = s0.T;
            sm.Update(.01);
            Assert.AreEqual(.6 - .01 / 30, A.Heat, 1e-12); Assert.AreEqual(.5 - .01 / 8, A.Shoe, 1e-12);
            if (sm.Sparks.Contains(s0)) { Assert.AreEqual(vy - .032, s0.Vy, 1e-12); Assert.AreEqual(y0 + s0.Vy * .01, s0.Y, 1e-12); Assert.AreEqual(t0 + .01, s0.T, 1e-12); }
            for (int k = 0; k < 70; k++) sm.Update(.01);
            Assert.AreEqual(0, sm.Sparks.Count, "gone in .65 s at most");

            Assert.AreEqual(.55 * (.8 + .2 * System.Math.Sin(c)), Smithy.GlowK(1, 0, 0, c), 1e-12);
            Assert.AreEqual(1.0, Smithy.ShoeHot(0), 1e-12); Assert.AreEqual(.7, Smithy.ShoeHot(.5), 1e-12); Assert.AreEqual(.4, Smithy.ShoeHot(1), 1e-12);
            // the forge's glow at decW57(c) (.4, .218, .14) in the prototype
            decor.Local(c, .4, .218, .14, out double x, out double y, out double z);
            Assert.AreEqual(14.542911515872209, x, 1e-6); Assert.AreEqual(1.4180000476837158, y, 1e-6); Assert.AreEqual(16.059730736962248, z, 1e-6);
        }

        [Test]
        public void TheGrindstone()
        {
            int c = Put(14, 16, Folk.T_GRIND);
            Assert.IsTrue(Folk.RestKind(Folk.T_GRIND));
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Grind);
            Assert.AreEqual(14.21, f.X, 1e-9); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI / 2, f.Rot, 1e-12);
            Assert.AreEqual(.17, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(12.0, 18.0));
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsFalse(g.Rest, "one at a time");
            Assert.AreSame(f, sm.Grinder(c));

            // with the phase 0 the blade is on the stone until t = .72/.45 = 1.6
            f.Ph = 0; f.Wait = 10;
            for (int k = 0; k < 20; k++) { f.Wait -= .05; sm.GrindFolk(f, .05, k * .05); }
            Assert.IsTrue(f.GrOn); Assert.AreEqual(.16, f.RotX, 1e-12, "leaning in");
            Assert.AreEqual(30, sm.GrSparks, "three every .09 s");
            Assert.AreEqual(30, sm.Sparks.Count);
            double rot = System.Math.PI / 2;
            foreach (var p in sm.Sparks)
            {
                // decW58(c) applied to (0, .3, -.1) in the prototype
                Assert.AreEqual(14.302911515872209, p.X, 1e-6); Assert.AreEqual(1.5000000476837159, p.Y, 1e-6); Assert.AreEqual(16.459730736962246, p.Z, 1e-6);
                double sp = System.Math.Sqrt(p.Vx * p.Vx + p.Vz * p.Vz), a = System.Math.Atan2(p.Vx, p.Vz);
                Assert.That(sp, Is.InRange(.3, .8));
                double off = a - (rot + System.Math.PI); off -= 2 * System.Math.PI * System.Math.Round(off / (2 * System.Math.PI));
                Assert.That(System.Math.Abs(off), Is.LessThanOrEqualTo(.8 + 1e-9), "away from the stone");
                Assert.That(p.Vy, Is.InRange(.2, .8)); Assert.That(p.L, Is.InRange(.25, .55));
            }
            sm.GrindFolk(f, .05, 1.7);
            Assert.IsFalse(f.GrOn); Assert.AreEqual(.04, f.RotX, 1e-12);

            sm.Update(.1);
            var S = sm.GrS[c];
            Assert.AreEqual(1.35, S.W, 1e-12, "the stone speeds up");
            f.Wait = 2.5;
            for (int k = 0; k < 40; k++) { f.Wait -= .05; sm.GrindFolk(f, .05, 2 + k * .05); }
            Assert.IsTrue(f.GrDone); Assert.AreEqual(1, sm.GrMade);
            Assert.IsTrue(folk.ChronKeys.Contains("grind1"));
            Assert.AreEqual(1, toasts, "the first sharp axe is told");
            folk.EndRest(f);
            Assert.IsFalse(f.Grind || f.GrDone);
            Assert.IsNull(sm.Grinder(c));
            double w0 = S.W;
            sm.Update(.1);
            Assert.AreEqual(w0 - w0 * .15, S.W, 1e-12, "and slows down");
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/smithmesh").bytes);
            CollectionAssert.AreEqual(new[] { "hammer", "shoe", "forge", "stone", "blade" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 72, 360, 36, 480, 72 }, list.Select(m => m.N).ToArray());
        }
    }
}
