// Checks the rain barrel of step U81 against the prototype's updateBarrels, waterFolk and the barrel in seekRest and sit:
// a third full at first, filling in the rain (k/55 a second while k > .1) to the brim; drops from the spout every .12 s
// in heavier rain near the camera (where decW58 puts the spout at 14,16 in the prototype); a resident coming only to a
// barrel more than a third full, not in the rain (k > .2) nor late in the evening, standing behind it (banLocal(c, 0,
// .32)), bending to fill the can for 2.2 s, then walking it round pouring with drops running, counted and told once.
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BarrelTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; Drops drops; RainBarrel rb; Weather wea;
        double eve; bool nearBy, nearCam; int toasts;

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
            wea = new Weather { Cur = "rain", K = 0 };
            eve = 0; nearBy = false; nearCam = false; toasts = 0;
            folk.Eve = () => eve;
            folk.Rain = wea.Rain;
            rb = new RainBarrel(folk, land, lands, decor) { RainK = () => wea.IsRain ? wea.K : 0, NearBy = (x, z, r) => nearBy, NearCam = c => nearCam, Drops = drops };
            rb.Toast += (msg, secs) => { if (msg == RainBarrel.WATER_TOAST) toasts++; };
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        void Idle(Folk.Person f, double x, double z) { f.X = x; f.Z = z; f.State = "idle"; f.Path = null; }

        [Test]
        public void ItFillsInTheRain()
        {
            int c = Put(14, 16, Folk.T_BARREL);
            Assert.IsTrue(Folk.RestKind(Folk.T_BARREL));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_BARREL));
            Assert.AreEqual(-1.0, rb.Lv(c), "not seen yet");
            rb.Update(.1);
            Assert.AreEqual(.3, rb.Lv(c), 1e-12, "a third full at first");
            wea.K = .1; rb.Update(1);
            Assert.AreEqual(.3, rb.Lv(c), 1e-12, "a drizzle does not fill it");
            wea.K = .5; rb.Update(1);
            Assert.AreEqual(.3 + .5 / 55, rb.Lv(c), 1e-12);
            for (int s = 0; s < 200; s++) rb.Update(1);
            Assert.AreEqual(1.0, rb.Lv(c), 1e-12, "to the brim");
            wea.Cur = "fog"; rb.S[c].Lv = .5; rb.Update(10);
            Assert.AreEqual(.5, rb.Lv(c), 1e-12, "the fog does not fill it");
            Assert.AreEqual(0, drops.List.Count, "no drops away from the camera");
            Assert.AreEqual(.04 + .3 * .27, RainBarrel.SurfaceY(.3), 1e-12);
        }

        [Test]
        public void DropsFromTheSpout()
        {
            int c = Put(14, 16, Folk.T_BARREL);
            nearBy = true; wea.K = .3;
            rb.Update(.05);
            Assert.AreEqual(0, drops.List.Count, "not in rain of .3");
            wea.K = .5;
            rb.Update(.05); rb.Update(.05);
            Assert.AreEqual(0, drops.List.Count, "every .12 s");
            rb.Update(.05);
            Assert.AreEqual(1, drops.List.Count);
            var d = drops.List[0];
            // decW58 at 14,16 applied to (-.03, .46, -.03) in the prototype
            Assert.AreEqual(14.37291151587221, d.X, 1e-6); Assert.AreEqual(1.6600000476837158, d.Y, 1e-6); Assert.AreEqual(16.489730736962247, d.Z, 1e-6);
            Assert.AreEqual(0.0, d.Vx); Assert.AreEqual(0.0, d.Vz);
            Assert.AreEqual(land.CurY[c] + RainBarrel.SurfaceY(rb.Lv(c)), d.Y0, 1e-12, "down to the water");
            nearBy = false;
            for (int s = 0; s < 6; s++) rb.Update(.05);
            Assert.AreEqual(1, drops.List.Count, "only near the camera");
        }

        [Test]
        public void WateringFromIt()
        {
            int c = Put(14, 16, Folk.T_BARREL);
            rb.Update(.1);
            var f = folk.People[0];
            // a third full: not enough
            Idle(f, 14.5, 16.5);
            if (folk.SeekRest(f)) Assert.AreNotEqual(c, f.RestC);
            folk.EndRest(f);
            rb.S[c].Lv = .5;
            wea.K = .21; Idle(f, 14.5, 16.5);
            if (folk.SeekRest(f)) Assert.AreNotEqual(c, f.RestC, "not in the rain");
            folk.EndRest(f);
            wea.K = .2; eve = .8; Idle(f, 14.5, 16.5);
            if (folk.SeekRest(f)) Assert.AreNotEqual(c, f.RestC, "not late in the evening");
            folk.EndRest(f);

            // behind the barrel, facing it
            eve = 0; Idle(f, 14.5, 16.5);
            Assert.IsTrue(folk.SeekRest(f)); Assert.AreEqual(c, f.RestC);
            Assert.IsTrue(f.Rest && f.Water); Assert.IsFalse(f.WDone); Assert.AreEqual(0.0, f.WtE);
            Assert.AreEqual(14.82, f.X, 1e-9); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI / 2 + System.Math.PI, f.Rot, 1e-12); Assert.That(f.Wait, Is.InRange(11.0, 15.0));

            // filling the can, bent over (2.2 s)
            f.Wait = 10;
            rb.WaterFolk(f, .1, 1);
            Assert.AreEqual(System.Math.PI / 2 + System.Math.PI, f.Rot, 1e-12); Assert.AreEqual(.32, f.RotX, 1e-12); Assert.IsFalse(f.Pour);
            Assert.AreEqual(.1, f.WtE, 1e-12); Assert.AreEqual(.5, rb.Lv(c), 1e-12); Assert.AreEqual(0, drops.List.Count);

            // then walking it round, pouring: the water goes down, drops run from the spout
            f.WtE = 2.2;
            rb.WaterFolk(f, .1, 1.5);
            double a = System.Math.PI / 2 + System.Math.Sin(1.5 * .7 + f.Ph) * .5;
            Assert.AreEqual(a, f.Rot, 1e-12); Assert.AreEqual(.06, f.RotX, 1e-12); Assert.IsTrue(f.Pour);
            Assert.AreEqual(.5 - .1 / 42, rb.Lv(c), 1e-12);
            Assert.AreEqual(1, drops.List.Count, "dt 14 > 1: a drop each time");
            var d = drops.List[0];
            Assert.AreEqual(f.X + System.Math.Sin(a) * .27, d.X, .0151); Assert.AreEqual(f.Z + System.Math.Cos(a) * .27, d.Z, .0151);
            Assert.AreEqual(land.StandY(f.X, f.Z) + .2, d.Y, 1e-12);
            Assert.AreEqual(System.Math.Sin(a) * .25, d.Vx, 1e-12); Assert.AreEqual(System.Math.Cos(a) * .25, d.Vz, 1e-12);
            Assert.AreEqual(0, rb.WaterN);

            // near the end it is counted and told once
            f.Wait = 1;
            rb.WaterFolk(f, .1, 2);
            Assert.IsTrue(f.WDone); Assert.AreEqual(1, rb.WaterN); Assert.IsTrue(folk.ChronKeys.Contains("water1")); Assert.AreEqual(1, toasts);
            Assert.IsFalse(f.Pour, "not pouring in the last second");
            rb.WaterFolk(f, .1, 2);
            Assert.AreEqual(1, rb.WaterN);
            // an empty barrel pours nothing
            f.Wait = 5; f.WDone = false; rb.S[c].Lv = .01;
            rb.WaterFolk(f, .1, 2);
            Assert.IsFalse(f.Pour); Assert.AreEqual(.01, rb.Lv(c), 1e-12);

            folk.EndRest(f);
            Assert.IsFalse(f.Water); Assert.IsFalse(f.Pour);
        }

        [Test]
        public void NotWhenItRainsOrIsDry()
        {
            int c = Put(14, 16, Folk.T_BARREL);
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsFalse(f.Rest, "a barrel not yet seen");
            rb.Update(.1); rb.S[c].Lv = .19;
            SitAt(f, c);
            Assert.IsFalse(f.Rest, "too little water");
            rb.S[c].Lv = .2; wea.K = .31;
            SitAt(f, c);
            Assert.IsFalse(f.Rest, "in the rain"); Assert.AreEqual(.3, f.Wait, 1e-12);
            wea.K = .3;
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Water);
            var o = folk.People[1];
            SitAt(o, c);
            Assert.IsFalse(o.Rest, "one at a time");
            // the barrel gone from the list: the visit ends soon
            rb.S.Remove(c); f.Wait = 9;
            rb.WaterFolk(f, .1, 1);
            Assert.AreEqual(.2, f.Wait, 1e-12);
        }
    }
}
