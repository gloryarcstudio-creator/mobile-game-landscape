// Checks the outdoor oven and the smoke of step U65 against the running prototype: the baker's place at 14,16 (before
// the mouth; one at a time); the oven heating while he works (4 s to full) and cooling after (30 s); the loaf out near
// the end of the work, once a visit, three at most on the table, the first told; one eaten every 60..90 s; a hot oven
// puffing smoke every .6 s from where the prototype puts it, a cool one not; the glow's colour; the smoke rising,
// drifting with the wind, growing and fading; the mouth and the table where decW58 puts them.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class OvenTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; Oven ov; Smoke sm;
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
            sm = new Smoke { Wind = new Wind { A = 0, S = .5 } };
            ov = new Oven(folk, land, lands) { Smoke = sm };
            toasts = 0;
            ov.Toast += (msg, secs) => toasts++;
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        int Puffs() => sm.List.Count(p => p.L == 2.2);

        [Test]
        public void TheOven()
        {
            int c = Put(14, 16, Folk.T_OVEN);
            Assert.IsTrue(Folk.RestKind(Folk.T_OVEN));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_OVEN));
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Oven); Assert.IsFalse(f.Baked);
            // banLocal(c, -.04, .46) in the prototype, facing the oven
            Assert.AreEqual(14.96, f.X, 1e-9); Assert.AreEqual(16.54, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI * 1.5, f.Rot, 1e-12); Assert.AreEqual(0.0, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(12.0, 18.0));
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsFalse(g.Rest, "one at a time");

            // heating up while he works, leaning to the oven
            f.Wait = 100;
            ov.OvenFolk(f, 1, 2);
            Assert.AreEqual(.25, ov.Heat(c), 1e-12);
            Assert.AreEqual(.08 + System.Math.Max(0, System.Math.Sin(2.4 + f.Ph)) * .12, f.RotX, 1e-12);
            for (int k = 0; k < 4; k++) ov.OvenFolk(f, 1, 2);
            Assert.AreEqual(1.0, ov.Heat(c), 1e-12, "full");
            Assert.AreEqual(0, ov.Loaves(c));

            // hot: smoke every .6 s from banLocal(c, -.08, -.1), warped, .5 over the ground
            ov.Update(.1);
            Assert.AreEqual(1, Puffs());
            var p = sm.List[1];
            Assert.AreEqual(14.303204394172019, p.X, 1e-6); Assert.AreEqual(1.7000000476837158, p.Y, 1e-6); Assert.AreEqual(16.53348035074816, p.Z, 1e-6);
            Assert.AreEqual(0.0, p.A, 1e-12);
            Assert.AreEqual(1.0, ov.Heat(c), 1e-12, "kept hot while he works");
            for (int k = 0; k < 2; k++) ov.Update(.25);
            Assert.AreEqual(1, Puffs());
            ov.Update(.25);
            Assert.AreEqual(2, Puffs());

            // near the end of the work the loaf comes out, once
            f.Wait = 1.1;
            ov.OvenFolk(f, .1, 2);
            Assert.IsTrue(f.Baked); Assert.AreEqual(1, ov.Loaves(c)); Assert.AreEqual(1, ov.BreadN);
            Assert.AreEqual(1, toasts); Assert.IsTrue(folk.ChronKeys.Contains("bread1"));
            ov.OvenFolk(f, .1, 2);
            Assert.AreEqual(1, ov.Loaves(c)); Assert.AreEqual(1, ov.BreadN);
            folk.EndRest(f);
            Assert.IsFalse(f.Oven);

            // cooling (30 s from full), smoke only while it is well hot
            ov.Update(3);
            Assert.AreEqual(.9, ov.Heat(c), 1e-12);
            ov.OvenH[c] = .25; ov.OvenST[c] = 0;
            int n0 = Puffs();
            ov.Update(.1);
            Assert.AreEqual(n0, Puffs(), "no smoke from a cool oven");

            // three loaves at most, the next visit's not told far from the camera
            for (int v = 0; v < 3; v++)
            {
                SitAt(f, c);
                Assert.IsFalse(f.Baked);
                f.Wait = 1;
                ov.OvenFolk(f, .1, 0);
                folk.EndRest(f);
            }
            Assert.AreEqual(3, ov.Loaves(c)); Assert.AreEqual(4, ov.BreadN); Assert.AreEqual(1, toasts);
            // one eaten every 60..90 s
            ov.LoafT = .05;
            ov.Update(.1);
            Assert.AreEqual(2, ov.Loaves(c)); Assert.That(ov.LoafT, Is.InRange(60.0, 90.0));

            // the glow: linear, flickering, brighter in the evening
            Oven.Glow(1, 0, 0, c, out double r, out double gg, out double bb);
            double kk = .55 * (.85 + .15 * System.Math.Sin(c));
            Assert.AreEqual(kk, r, 1e-12); Assert.AreEqual(kk * .45, gg, 1e-12); Assert.AreEqual(kk * .12, bb, 1e-12);
            Oven.Glow(.5, 1, 0, c, out r, out gg, out bb);
            Assert.AreEqual(.5 * (.85 + .15 * System.Math.Sin(c)), r, 1e-12);
            Assert.AreEqual(System.Math.Max(0, System.Math.Sin(1.2 + .3)) * .1, Oven.PeelIn(1, .3), 1e-12);

            // decW58 at 14,16 in the prototype: the glowing mouth and the first loaf's place
            decor.Local(c, 0, .235, .205, out double x, out double y, out double z);
            Assert.AreEqual(14.607911515872209, x, 1e-6); Assert.AreEqual(1.4350000476837157, y, 1e-6); Assert.AreEqual(16.459730736962246, z, 1e-6);
            decor.Local(c, Oven.LOAF_SLOT[0][0], Oven.LOAF_SLOT[0][1], Oven.LOAF_SLOT[0][2], out x, out y, out z);
            Assert.AreEqual(14.53291151587221, x, 1e-6); Assert.AreEqual(1.5150000476837158, y, 1e-6); Assert.AreEqual(16.169730736962247, z, 1e-6);
        }

        [Test]
        public void TheSmoke()
        {
            sm.At(1, 2, 3);
            var p = sm.List[1];
            Assert.AreEqual(2.2, p.L, 1e-12); Assert.AreEqual(0.0, p.A, 1e-12);
            Assert.AreEqual(.5, Smoke.Scale(p), 1e-12);
            // rising .34 a second, drifting with the wind (and a little east)
            sm.Update(1);
            Assert.AreEqual(1.0, p.A, 1e-12); Assert.AreEqual(2.34, p.Y, 1e-12);
            Assert.AreEqual(1.03, p.X, 1e-12); Assert.AreEqual(3.11, p.Z, 1e-12);
            double u = 1 / 2.2;
            Assert.AreEqual((.5 + u * 1.3) * System.Math.Min(1, (1 - u) * 2.4), Smoke.Scale(p), 1e-12);
            sm.Update(1.5);
            Assert.AreEqual(0.0, Smoke.Scale(p), 1e-12, "gone");
            double y0 = p.Y;
            sm.Update(1);
            Assert.AreEqual(y0, p.Y, 1e-12, "a spent puff stays put");
            Assert.AreEqual(0.0, Smoke.Scale(sm.List[5]), 1e-12, "never started");
            // forty at most: the oldest start again
            for (int k = 0; k < Smoke.SMOKE_N; k++) sm.At(k, 0, 0, 3);
            Assert.AreEqual(Smoke.SMOKE_N - 1, sm.List[1].X, 1e-12);
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/ovenmesh").bytes);
            CollectionAssert.AreEqual(new[] { "peel", "glow", "loaf", "smoke" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 72, 36, 276, 240 }, list.Select(m => m.N).ToArray());
        }
    }
}
