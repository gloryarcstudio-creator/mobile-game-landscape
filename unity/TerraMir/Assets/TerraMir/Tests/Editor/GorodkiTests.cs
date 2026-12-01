// Checks gorodki of step U63 against the running prototype: not late in the evening; the place at 14,16 (at the line
// facing the town; one at a time); a round: the bat taken up and swung back, the throw (the bat flying .5 s in an arc),
// the strike knocking at least one skittle flying and laying the bat down, the skittles falling and lying, a jump of
// joy when all are out (told the first time), the walk to the town, the skittles set up one by one and the bat picked
// up, the walk back; the next round; stopping at a round's start near the end; an untidy town tidied first by the next
// player; a bat no one holds laid by the line; the skittles and the bat where decW58 puts them.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class GorodkiTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; Gorodki gor;
        double eve; int toasts;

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
            eve = 0;
            folk.Eve = () => eve;
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, sites) { Unseat = folk.Unseat };
            gor = new Gorodki(folk, lands);
            toasts = 0;
            gor.Toast += (msg, secs) => toasts++;
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        [Test]
        public void TheGame()
        {
            int c = Put(14, 16, Folk.T_GORODKI);
            Assert.IsTrue(Folk.RestKind(Folk.T_GORODKI));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_GORODKI));
            var f = folk.People[0];
            eve = .75;
            SitAt(f, c);
            Assert.IsFalse(f.Rest, "not late in the evening");
            eve = 0;
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Gor);
            // banLocal(c, 0, .42) in the prototype, facing the town
            Assert.AreEqual(14.92, f.X, 1e-9); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI * 1.5, f.Rot, 1e-12); Assert.AreEqual(0.0, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(15.0, 21.0));
            Assert.AreEqual(0.0, f.GT, 1e-12); Assert.AreEqual(-1, f.Gc); Assert.IsFalse(f.GStop);
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsFalse(g.Rest, "one at a time");

            f.Wait = 100;
            void Step() => gor.GorFolk(f, .1, 0);
            void Until(System.Func<bool> done) { for (int k = 0; k < 200 && !done(); k++) Step(); }
            double V() => f.GT % Gorodki.GOR_CYC;

            // the bat taken up and swung back
            Step();
            var S = gor.GorS[c]; var B = S.Bat;
            Assert.AreEqual(1, B.St); Assert.AreEqual(0.0, f.Gw, 1e-12); Assert.AreEqual(100.0, f.Wait, 1e-12);
            Until(() => V() > .65);
            Assert.AreEqual(System.Math.Min(1, (V() - .45) / .5), f.Gw, 1e-12); Assert.AreEqual(-.14 * f.Gw, f.RotX, 1e-12);
            Assert.That(f.Gw, Is.InRange(.3, .6));
            // the throw
            Until(() => V() >= 1.15);
            Assert.AreEqual(1, gor.Throws); Assert.AreEqual(0, f.Gc);
            Assert.AreEqual(2, B.St); Assert.AreEqual(0.0, B.T, 1e-12);
            Assert.That(System.Math.Abs(B.X1), Is.LessThanOrEqualTo(.04)); Assert.AreEqual(-.21, B.Z1, 1e-12);
            Assert.AreEqual(.22 * System.Math.Max(0, 1 - (V() - 1.15) * 2.5), f.RotX, 1e-12);
            Step();
            Assert.AreEqual(1, gor.Throws, "one throw a round");
            // the bat flies .5 s in a little arc
            gor.Update(.25);
            Assert.AreSame(f, S.Hand);
            Gorodki.BatAt(B, out double x, out double y, out double z, out double yaw);
            Assert.AreEqual(.07 + (B.X1 - .07) * .5, x, 1e-12); Assert.AreEqual(.3, y, 1e-12); Assert.AreEqual(.36 + (-.21 - .36) * .5, z, 1e-12);
            Assert.AreEqual(5.5, yaw, 1e-12);
            Assert.IsTrue(S.Sk.All(s => s.St == 0));
            // the strike: at least one flies, the bat lies down
            gor.Update(.25);
            Assert.AreEqual(3, B.St);
            int hit = S.Sk.Count(s => s.St != 0);
            Assert.That(hit, Is.GreaterThanOrEqualTo(1)); Assert.AreEqual(hit, gor.Knock);
            Assert.That(B.X, Is.InRange(-.4, .4)); Assert.That(B.Z, Is.InRange(-.47, -.33)); Assert.AreEqual(.021, B.Y, 1e-12);
            Assert.AreEqual(hit == 5, S.All);
            Assert.AreEqual(hit == 5 ? 1 : 0, toasts, "all out is told");
            Assert.AreEqual(hit == 5, folk.ChronKeys.Contains("gor1"));
            for (int k = 0; k < 200 && S.Sk.Any(s => s.St == 1); k++) gor.Update(.05);
            foreach (var q in S.Sk.Where(s => s.St != 0))
            {
                Assert.AreEqual(2, q.St, "fallen"); Assert.AreEqual(.021, q.Y, 1e-12); Assert.AreEqual(System.Math.PI / 2, q.Rx, 1e-12);
                Assert.That(q.X, Is.InRange(-.46, .46)); Assert.That(q.Z, Is.InRange(-.48, .3));
            }
            for (int k = 0; k < 5; k++)
                if (S.Sk[k].St == 0) { Assert.AreEqual(Gorodki.GOR_SK[k][0], S.Sk[k].X, 1e-12); Assert.AreEqual(Gorodki.GOR_SK[k][1], S.Sk[k].Z, 1e-12); }

            // watching (a jump of joy when all are out), then to the town
            Until(() => V() >= 1.9);
            Assert.AreEqual(S.All ? System.Math.Abs(System.Math.Sin((V() - 1.7) * 9)) * .06 : 0, f.SitY, 1e-12);
            Until(() => V() >= 2.9);
            Assert.AreEqual(14.5 + .42 - .46 * (V() - 2.5), f.X, 1e-9, "walking to the town"); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI * 1.5, f.Rot, 1e-12);
            Assert.That(f.Wait, Is.GreaterThanOrEqualTo(3.0));
            // setting them up one by one, picking up the bat
            Until(() => V() >= 3.7);
            Assert.AreEqual(14.46, f.X, 1e-9); Assert.AreEqual(.42, f.RotX, 1e-12);
            Assert.AreEqual(1, B.St, "the bat picked up");
            Until(() => V() >= 4.2);
            for (int k = 0; k < 2; k++) Assert.AreEqual(0, S.Sk[k].St);
            Until(() => V() >= 4.7);
            Assert.IsTrue(S.Sk.All(s => s.St == 0 && s.Y == .0375 && s.Rx == 0)); Assert.IsFalse(S.All);
            for (int k = 0; k < 5; k++) { Assert.AreEqual(Gorodki.GOR_SK[k][0], S.Sk[k].X, 1e-12); Assert.AreEqual(Gorodki.GOR_SK[k][1], S.Sk[k].Z, 1e-12); }
            // back to the line
            Until(() => V() >= 5.5);
            Assert.AreEqual(14.46 + .46 * (V() - 5) / 1.05, f.X, 1e-9); Assert.AreEqual(System.Math.PI / 2, f.Rot, 1e-12, "walking back");
            Until(() => V() >= 6.1);
            Assert.AreEqual(14.92, f.X, 1e-9); Assert.AreEqual(System.Math.PI * 1.5, f.Rot, 1e-12);
            // the next round
            Until(() => f.GT >= 6.4 + 1.15);
            Assert.AreEqual(2, gor.Throws); Assert.AreEqual(1, f.Gc);
            gor.Update(.5);
            Assert.AreEqual(3, B.St);

            // the town is untidy now: the player leaves, the next tidies it first
            folk.EndRest(f);
            Assert.IsFalse(f.Gor);
            gor.Update(.1);
            Assert.IsNull(S.Hand); Assert.AreEqual(3, B.St, "left where it fell");
            Assert.IsTrue(gor.Dirty(c));
            SitAt(g, c);
            Assert.IsTrue(g.Rest && g.Gor);
            Assert.AreEqual(2.5, g.GT, 1e-12);
            g.Wait = 100;
            gor.GorFolk(g, .1, 0);
            Assert.AreEqual(14.5 + .42 - .46 * .1, g.X, 1e-9, "to the town first");

            // near the end of the visit: stops at a round's start; the bat laid down by the line
            for (int k = 0; k < 80 && !(g.GT % Gorodki.GOR_CYC < .25 && g.GT > 6); k++) gor.GorFolk(g, .1, 0);
            Assert.AreEqual(1, B.St);
            g.Wait = 1.2;
            gor.GorFolk(g, .1, 0);
            Assert.IsTrue(g.GStop); Assert.AreEqual(1.0, g.Wait, 1e-12);
            folk.EndRest(g);
            gor.Update(.1);
            Assert.AreEqual(1, B.St, "still held this frame");
            gor.Update(.1);
            Assert.AreEqual(0, B.St); Assert.AreEqual(-.1, B.X, 1e-12); Assert.AreEqual(.42, B.Z, 1e-12); Assert.AreEqual(.3, B.Ry, 1e-12);
            Assert.IsFalse(gor.Dirty(c));

            // decW58 at 14,16 in the prototype: the first and the last skittle, the bat by the line
            decor.Local(c, 0, .0375, -.28, out x, out y, out z);
            Assert.AreEqual(14.12291151587221, x, 1e-6); Assert.AreEqual(1.237500047683716, y, 1e-6); Assert.AreEqual(16.459730736962246, z, 1e-6);
            decor.Local(c, 0, .0375, -.345, out x, out y, out z);
            Assert.AreEqual(14.057911515872208, x, 1e-6);
            decor.Local(c, -.1, .021, .42, out x, out y, out z);
            Assert.AreEqual(14.822911515872208, x, 1e-6); Assert.AreEqual(1.2210000476837157, y, 1e-6); Assert.AreEqual(16.559730736962248, z, 1e-6);
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/gorodkimesh").bytes);
            CollectionAssert.AreEqual(new[] { "skittle", "bat" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 252, 144 }, list.Select(m => m.N).ToArray());
        }
    }
}
