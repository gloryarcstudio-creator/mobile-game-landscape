// Checks the gazebo and the stage of step U62 against the running prototype: the gazebo's four places at 14,16 (two on
// each bench facing in), the fifth turned away, a freed place taken again, the first talk in the chronicle, the
// sitters swaying, the lantern lit late in the evening where updateGazebos puts it. The stage: the first to come plays
// the balalaika on the stool, the next two dance before it (the places and facings as banLocal gives them), the fourth
// turned away; the player sways; a dancer stamps, spins and squats in turn and hops while dancing; the first dance told,
// later ones near the camera every 80 s at most; a dancer with no music stops soon; the balalaika on the stool.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class StageTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; Gazebo gz; Stage st;
        readonly System.Collections.Generic.List<string> told = new System.Collections.Generic.List<string>();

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
            gz = new Gazebo(folk);
            st = new Stage(folk, lands);
            told.Clear();
            st.Toast += (msg, secs) => told.Add(msg);
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        [Test]
        public void TheGazebo()
        {
            int c = Put(14, 16, Folk.T_GAZEBO);
            Assert.IsTrue(Folk.RestKind(Folk.T_GAZEBO));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_GAZEBO));
            // banLocal(c, ±.27, .13 or -.15) at 14,16 in the prototype
            double[][] want = { new[] { 14.35, 16.77, System.Math.PI }, new[] { 14.63, 16.77, System.Math.PI }, new[] { 14.35, 16.23, 0 }, new[] { 14.63, 16.23, 0 } };
            for (int q = 0; q < 4; q++)
            {
                var f = folk.People[q];
                SitAt(f, c);
                Assert.IsTrue(f.Rest && f.Gz); Assert.AreEqual(q, f.Seat);
                Assert.AreEqual(want[q][0], f.X, 1e-9); Assert.AreEqual(want[q][1], f.Z, 1e-9);
                Assert.AreEqual(want[q][2], f.Rot, 1e-12, "facing in");
                Assert.AreEqual(.17, f.SitY, 1e-12); Assert.AreEqual(0.0, f.GzT, 1e-12);
                Assert.That(f.Wait, Is.InRange(10.0, 19.0));
                Assert.AreEqual(q > 0, folk.ChronKeys.Contains("gaz1"), "the first talk, once two are there");
            }
            var e = folk.People[4];
            SitAt(e, c);
            Assert.IsFalse(e.Rest, "four at most");
            folk.EndRest(folk.People[1]);
            SitAt(e, c);
            Assert.IsTrue(e.Rest && e.Gz); Assert.AreEqual(1, e.Seat, "the freed place");
            Assert.AreEqual(14.63, e.X, 1e-9); Assert.AreEqual(16.77, e.Z, 1e-9);

            // talking, swaying a little
            foreach (var f in folk.People) f.Wait = 100;
            folk.Update(.5, 2);
            foreach (var f in folk.People.Where(o => o.Gz))
            {
                Assert.AreEqual(System.Math.Sin(2 * 1.3 + f.Ph) * .05, f.RotX, 1e-12);
                Assert.AreEqual(.5, f.GzT, 1e-12);
            }
            gz.GazFolk(e, .25, 3);
            Assert.AreEqual(.75, e.GzT, 1e-12); Assert.AreEqual(System.Math.Sin(3 * 1.3 + e.Ph) * .05, e.RotX, 1e-12);
            folk.EndRest(e);
            Assert.IsFalse(e.Gz); Assert.AreEqual(0.0, e.RotX, 1e-12);

            // the lantern, lit once eve > .45, under the roof: decW58 at 14,16 applied to (0, .576, 0) in the prototype
            Assert.IsFalse(Gazebo.Lit(.45)); Assert.IsTrue(Gazebo.Lit(.46));
            decor.Local(c, 0, Gazebo.LAMP_Y, 0, out double x, out double y, out double z);
            Assert.AreEqual(14.402911515872209, x, 1e-6); Assert.AreEqual(1.7760000476837159, y, 1e-6); Assert.AreEqual(16.459730736962246, z, 1e-6);
        }

        [Test]
        public void TheStage()
        {
            int c = Put(14, 16, Folk.T_STAGE);
            Assert.IsTrue(Folk.RestKind(Folk.T_STAGE));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_STAGE));
            // the first plays on the stool: banLocal(c, 0, -.27)
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Bal); Assert.IsFalse(f.BDn);
            Assert.AreEqual(14.23, f.X, 1e-9); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI / 2, f.Rot, 1e-12); Assert.AreEqual(.215, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(22.0, 32.0));
            Assert.AreSame(f, st.Player(c));
            // the next two dance before it: banLocal(c, ∓.2, .27), facing the stage
            var g = folk.People[1]; var h = folk.People[2];
            SitAt(g, c); SitAt(h, c);
            Assert.IsTrue(g.Rest && g.BDn && !g.Bal); Assert.AreEqual(0, g.Seat);
            Assert.AreEqual(14.77, g.X, 1e-9); Assert.AreEqual(16.7, g.Z, 1e-9);
            Assert.IsTrue(h.Rest && h.BDn); Assert.AreEqual(1, h.Seat);
            Assert.AreEqual(14.77, h.X, 1e-9); Assert.AreEqual(16.3, h.Z, 1e-9);
            Assert.AreEqual(System.Math.PI * 1.5, g.BBase, 1e-12); Assert.AreEqual(g.BBase, g.Rot, 1e-12);
            Assert.AreEqual(0.0, g.SitY, 1e-12);
            Assert.That(g.Wait, Is.InRange(9.0, 16.0));
            var k4 = folk.People[3];
            SitAt(k4, c);
            Assert.IsFalse(k4.Rest, "three at most");

            // the player sways to the tune
            foreach (var p in folk.People) { p.Wait = 100; p.State = "idle"; }
            st.BalFolk(f, .1, 2);
            Assert.AreEqual(System.Math.Sin(2 * 2.4 + f.Ph) * .06, f.RotZ, 1e-12); Assert.AreEqual(.06, f.RotX, 1e-12);

            // the dance: stamping, spinning, squatting in turn (u = .45 t + .3 ph, by its whole part mod 3)
            double At(Folk.Person who, double phase) => (phase - who.Ph * .3) / .45;
            double t = At(g, 6.5);
            st.DanceFolk(g, .1, t);
            Assert.IsTrue(g.Dance); Assert.AreEqual(g.BBase + System.Math.Sin(t * 3 + g.Ph) * .35, g.Rot, 1e-9, "stamping, turning");
            Assert.AreEqual(0.0, g.SitY, 1e-12); Assert.AreEqual(0.0, g.RotX, 1e-12);
            t = At(g, 7.25);
            st.DanceFolk(g, .1, t);
            double u = t * .45 + g.Ph * .3;
            Assert.IsTrue(g.Dance); Assert.AreEqual(g.BBase + (u % 1) * 12.566, g.Rot, 1e-9, "spinning");
            Assert.AreEqual(.25 * 12.566, g.Rot - g.BBase, 1e-6);
            t = At(g, 8.5);
            st.DanceFolk(g, .1, t);
            Assert.IsFalse(g.Dance, "squatting");
            Assert.AreEqual(-.05 + System.Math.Abs(System.Math.Sin(t * 8 + g.Ph)) * .05, g.SitY, 1e-12);
            Assert.AreEqual(System.Math.Sin(t * 8 + g.Ph) * .14, g.RotX, 1e-12); Assert.AreEqual(g.BBase, g.Rot, 1e-12);
            Assert.AreEqual(.3, st.BalDance, 1e-12);
            // hopping while dancing
            t = At(g, 6.5);
            folk.Update(.05, t);
            Assert.IsTrue(g.Dance);
            Assert.AreEqual(land.StandY(g.X, g.Z) + System.Math.Abs(System.Math.Sin(t * 6 + g.Ph)) * .12, g.Y, 1e-9);

            // the first dance is told; later ones near the camera, every 80 s at most
            st.Update(.1);
            Assert.IsTrue(folk.ChronKeys.Contains("bal1"));
            CollectionAssert.AreEqual(new[] { Stage.TOAST }, told);
            Assert.AreEqual(79.9, st.BalSay, 1e-9);
            st.Update(.1);
            Assert.AreEqual(1, told.Count, "far from the camera");
            st.NearCam = x => x == c;
            st.Update(.1);
            Assert.AreEqual(1, told.Count, "not again so soon");
            st.BalSay = 0;
            st.Update(.1);
            Assert.AreEqual(2, told.Count);

            // no music: the dancers stop soon
            folk.EndRest(f);
            Assert.IsFalse(f.Bal);
            Assert.IsNull(st.Player(c));
            st.DanceFolk(g, .1, At(g, 7.25));
            Assert.IsFalse(g.Dance); Assert.AreEqual(g.BBase, g.Rot, 1e-12); Assert.AreEqual(1.5, g.Wait, 1e-12);
            st.BalSay = 0;
            st.Update(.1);
            Assert.AreEqual(2, told.Count, "no music, no toast");
            // the next to come plays
            SitAt(k4, c);
            Assert.IsTrue(k4.Rest && k4.Bal);
            folk.EndRest(g);
            Assert.IsFalse(g.BDn || g.Dance);

            // the balalaika on the stool: decW58 at 14,16 applied to (.31, .16, -.39) in the prototype
            decor.Local(c, .31, .16, -.39, out double x, out double y, out double z);
            Assert.AreEqual(14.012911515872208, x, 1e-6); Assert.AreEqual(1.3600000476837157, y, 1e-6); Assert.AreEqual(16.149730736962248, z, 1e-6);
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/stagemesh").bytes);
            CollectionAssert.AreEqual(new[] { "bal", "lamp" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 384, 36 }, list.Select(m => m.N).ToArray());
        }
    }
}
