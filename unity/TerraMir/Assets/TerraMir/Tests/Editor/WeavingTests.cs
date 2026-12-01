// Checks the loom and the basket maker's bench of step U57 against the running prototype: the places at 14,16 (turned a
// quarter, facing the work; one at a time); at the loom the shuttle across and back (eased, swaying with it), the
// beater and the row counted once a pass, twelve rows rolled up into a runner laid by (two at most, for 10 minutes) and
// a new palette, the first runner told, the weaver not stopping in the middle of a pass, the beater falling back when
// left, the beater, the shuttle and the rows where updateLooms puts them; at the basket the rod going round, a row a
// pass, ten rows lifted off into a basket set by (three at most), the first told, and where it stands.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class WeavingTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; Weaving wv;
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
            wv = new Weaving(folk, lands);
            toasts = 0;
            wv.Toast += (msg, secs) => toasts++;
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        [Test]
        public void TheLoom()
        {
            int c = Put(14, 16, Folk.T_LOOM);
            Assert.IsTrue(Folk.RestKind(Folk.T_LOOM));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_LOOM));
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Loom);
            Assert.AreEqual(14.87, f.X, 1e-9); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI * 1.5, f.Rot, 1e-12, "facing the loom");
            Assert.AreEqual(.14, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(18.0, 26.0));
            Assert.AreEqual(0.0, f.LT, 1e-12); Assert.AreEqual(-1, f.Lc); Assert.IsFalse(f.LStop);
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsFalse(g.Rest, "one at a time");

            // the shuttle across: at .1 s of the first pass, from the left
            f.Wait = 100;
            wv.LoomFolk(f, .1);
            var S = wv.LoomS[c];
            double e = .01 * (3 - .2);
            Assert.AreEqual(-.28 + .56 * e, S.Sh, 1e-9);
            Assert.AreEqual(.28 * .5 - .56 * e * .5, f.RotZ, 1e-9, "swaying with it");
            Assert.AreEqual(.12, f.RotX, 1e-12); Assert.AreEqual(0.0, S.Bt, 1e-12);
            Assert.AreEqual(100.0, f.Wait, 1e-12);
            // then the beater, the row counted half way
            for (int k = 0; k < 11; k++) wv.LoomFolk(f, .1);
            Assert.AreEqual(0, S.N, "not yet");
            wv.LoomFolk(f, .1);
            Assert.AreEqual(1, S.N); Assert.AreEqual(1, wv.LoomRows); Assert.AreEqual(0, f.Lc);
            Assert.AreEqual(System.Math.Sin(System.Math.PI * .6), S.Bt, 1e-9);
            Assert.AreEqual(.12 + .14 * S.Bt, f.RotX, 1e-12);
            wv.LoomFolk(f, .1);
            Assert.AreEqual(1, S.N, "once a pass");
            // the second pass the other way
            wv.LoomFolk(f, .1); wv.LoomFolk(f, .1);
            Assert.AreEqual(.28 - .56 * e, S.Sh, 1e-9);
            Assert.AreEqual(1, (int)System.Math.Floor(f.LT / Weaving.LOOM_PASS));

            // twelve rows: the runner is rolled up and laid by
            int pal0 = S.Pal;
            S.N = 11;
            int steps = 0;
            while (S.Done <= 0 && steps++ < 20) wv.LoomFolk(f, .1);
            Assert.AreEqual(12, S.N); Assert.AreEqual(2.2, S.Done, 1e-12);
            Assert.AreEqual(0.0, Weaving.RollK(S), 1e-12);
            Assert.AreEqual(.5, Weaving.RollK(new Weaving.Loom { Done = 1.2 }), 1e-12);
            Assert.AreEqual(1.0, Weaving.RollK(new Weaving.Loom { Done = .1 }), 1e-12);
            Assert.AreEqual(0.0, Weaving.RollK(new Weaving.Loom()), 1e-12);
            wv.LoomFolk(f, .1);
            Assert.AreEqual(.3, f.RotX, 1e-12, "leaning over it"); Assert.AreEqual(0.0, f.RotZ, 1e-12);
            steps = 0;
            while (wv.LoomRugs == 0 && steps++ < 30) wv.LoomFolk(f, .1);
            Assert.That(steps, Is.InRange(20, 22));
            Assert.AreEqual(0.0, S.Done, 1e-12); Assert.AreEqual(0, S.N);
            Assert.AreEqual(1, S.Rolls.Count); Assert.AreEqual(pal0, S.Rolls[0].P);
            Assert.AreNotEqual(pal0, S.Pal, "the next one in another palette");
            Assert.IsTrue(folk.ChronKeys.Contains("loom1"));
            Assert.AreEqual(1, toasts, "the first runner is told");

            // near the end of the visit: stops only at the start of a pass
            f.Wait = 1;
            steps = 0;
            while (!f.LStop && steps++ < 20) wv.LoomFolk(f, .1);
            Assert.IsTrue(f.LStop);
            Assert.That(f.LT % Weaving.LOOM_PASS, Is.LessThan(.2 + 1e-9));
            Assert.AreEqual(0.0, f.RotZ, 1e-12); Assert.AreEqual(0.0, S.Bt, 1e-12);

            // left alone: the beater falls back, a runner being rolled is finished, two laid by at most, for 10 minutes
            wv.Update(.1);
            Assert.IsTrue(S.Held, "worked this frame");
            folk.EndRest(f);
            Assert.IsFalse(f.Loom);
            S.Bt = .9;
            wv.Update(.1);
            Assert.IsFalse(S.Held); Assert.AreEqual(.6, S.Bt, 1e-12);
            S.Done = .05; wv.Update(.1);
            Assert.AreEqual(2, wv.LoomRugs); Assert.AreEqual(2, S.Rolls.Count);
            S.Done = .05; wv.Update(.1);
            Assert.AreEqual(2, S.Rolls.Count, "two at most");
            S.Rolls[0].Age = 599.95; wv.Update(.1);
            Assert.AreEqual(1, S.Rolls.Count);

            // where the parts stand
            Assert.AreEqual(.44916999999999996, Weaving.LoomY(.02), 1e-12);
            var L = new Weaving.Loom();
            Assert.AreEqual(.02, Weaving.BeaterZ(L), 1e-12); Assert.AreEqual(.08, Weaving.ShuttleZ(L), 1e-12);
            L.N = 3; L.Bt = .5;
            Assert.AreEqual(.12 - .057 - .1 + .05, Weaving.BeaterZ(L), 1e-12);
            Assert.AreEqual(.1105, Weaving.RowZ(0, 0), 1e-12);
            Assert.AreEqual(.12 - (.0095 + 3 * .019) * (1 - .5 * .95), Weaving.RowZ(3, .5), 1e-12);
            // decW58 at 14,16 in the prototype: the beater of an empty loom (0, loomY(.02), .02), the shuttle at rest (.18, .457, .12)
            decor.Local(c, 0, Weaving.LoomY(.02), .02, out double x, out double y, out double z);
            Assert.AreEqual(14.422911515872208, x, 1e-6); Assert.AreEqual(1.649170047683716, y, 1e-6); Assert.AreEqual(16.459730736962246, z, 1e-6);
            decor.Local(c, .18, .457, .12, out x, out y, out z);
            Assert.AreEqual(14.522911515872208, x, 1e-6); Assert.AreEqual(1.657000047683716, y, 1e-6); Assert.AreEqual(16.279730736962247, z, 1e-6);
        }

        [Test]
        public void TheBasket()
        {
            int c = Put(14, 16, Folk.T_BASKET);
            Assert.IsTrue(Folk.RestKind(Folk.T_BASKET));
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Bask);
            Assert.AreEqual(14.8, f.X, 1e-9); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI * 1.5, f.Rot, 1e-12);
            Assert.AreEqual(.1, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(18.0, 26.0));
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsFalse(g.Rest, "one at a time");

            // the rod goes round, a row at the end of each pass
            f.Wait = 100;
            wv.BaskFolk(f, .1);
            var S = wv.BskS[c];
            Assert.IsTrue(S.W);
            Assert.AreEqual(.1 / 1.6 * 6.283, S.Ang, 1e-9);
            Assert.AreEqual(System.Math.Sin(S.Ang) * .08, f.RotZ, 1e-12); Assert.AreEqual(.3, f.RotX, 1e-12);
            for (int k = 0; k < 13; k++) wv.BaskFolk(f, .1);
            Assert.AreEqual(0, S.N, "not yet");
            wv.BaskFolk(f, .1);
            Assert.AreEqual(1, S.N); Assert.AreEqual(1, wv.BskRows);
            wv.BaskFolk(f, .1);
            Assert.AreEqual(1, S.N, "once a pass");

            // ten rows: the basket is lifted off and set by
            S.N = 9;
            int steps = 0;
            while (S.Done <= 0 && steps++ < 20) wv.BaskFolk(f, .1);
            Assert.AreEqual(10, S.N); Assert.AreEqual(1.8, S.Done, 1e-12);
            Assert.AreEqual(.012, Weaving.LiftY(S), 1e-12);
            Assert.AreEqual(.052, Weaving.LiftY(new Weaving.Basket { Done = 1.2 }), 1e-12);
            wv.BaskFolk(f, .1);
            Assert.AreEqual(.12, f.RotX, 1e-12, "straightening up"); Assert.AreEqual(0.0, f.RotZ, 1e-12);
            steps = 0;
            while (wv.BskMade == 0 && steps++ < 30) wv.BaskFolk(f, .1);
            Assert.That(steps, Is.InRange(16, 18));
            Assert.AreEqual(0, S.N); Assert.AreEqual(1, S.Made.Count);
            Assert.AreEqual(-1, S.Made[0].F, "the seasons are off: nothing in it");
            Assert.That(S.Made[0].Yw, Is.InRange(0.0, 6.283));
            Assert.IsTrue(folk.ChronKeys.Contains("bask1"));
            Assert.AreEqual(1, toasts, "the first basket is told");

            // near the end of the visit: stops only at the start of a pass
            f.Wait = 1;
            steps = 0;
            while (!f.BStop && steps++ < 20) wv.BaskFolk(f, .1);
            Assert.IsTrue(f.BStop);
            Assert.That(f.BT % Weaving.BSK_PASS, Is.LessThan(.2 + 1e-9));
            Assert.AreEqual(0.0, f.RotZ, 1e-12);
            wv.Update(.1);
            Assert.IsTrue(S.Held); Assert.IsFalse(S.Weave, "the rod is put down");
            folk.EndRest(f);
            Assert.IsFalse(f.Bask);
            wv.Update(.1);
            Assert.IsFalse(S.Held);
            // left alone: a basket being lifted off is set by; three at most, for 10 minutes
            for (int k = 0; k < 3; k++) { S.Done = .05; wv.Update(.1); }
            Assert.AreEqual(4, wv.BskMade); Assert.AreEqual(3, S.Made.Count, "three at most");
            S.Made[0].Age = 599.95; wv.Update(.1);
            Assert.AreEqual(2, S.Made.Count);

            // decW58 at 14,16 in the prototype: the first basket's place BSK_SPOT[0]
            var P = Weaving.BSK_SPOT[0];
            decor.Local(c, P[0], 0, P[1], out double x, out double y, out double z);
            Assert.AreEqual(14.232911515872209, x, 1e-6); Assert.AreEqual(1.2000000476837158, y, 1e-6); Assert.AreEqual(16.769730736962245, z, 1e-6);
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/weavemesh").bytes);
            CollectionAssert.AreEqual(new[] { "beater", "shuttle", "strip", "roll", "stakes", "row", "rod", "basket" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 468, 198, 36, 120, 504, 384, 36, 1968 }, list.Select(m => m.N).ToArray());
        }
    }
}
