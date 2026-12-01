// Checks the puppet theatre of step U64 against the running prototype: the places at 14,16 (the first in the booth,
// then two watchers before it, one on each side, turned a little toward the middle; three at most; not late in the
// evening); the show: the puppets rising while someone plays, scenes of 2.8 s, the first show told; the jokes making the
// watchers laugh (bobbing, leaning back); each scene's poses as updatePuppets gives them; the watchers leaving soon when
// the player is gone, the puppets sinking and the show starting over; the puppets where decW58 puts them.
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class PuppetTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; Puppets pp;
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
            pp = new Puppets(folk, lands);
            toasts = 0;
            pp.Toast += (msg, secs) => toasts++;
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        [Test]
        public void TheShow()
        {
            int c = Put(14, 16, Folk.T_PUPPETS);
            Assert.IsTrue(Folk.RestKind(Folk.T_PUPPETS));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_PUPPETS));
            // the first goes into the booth: banLocal(c, 0, -.15)
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsTrue(f.Rest); Assert.AreEqual(1, f.Pup);
            Assert.AreEqual(14.35, f.X, 1e-9); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI / 2, f.Rot, 1e-12); Assert.AreEqual(0.0, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(28.0, 38.0));
            Assert.AreSame(f, pp.Master(c));
            // two watch before it: banLocal(c, ∓.2, .44), turned a little toward the middle
            var g = folk.People[1]; var h = folk.People[2];
            f.Wait = 2;
            SitAt(g, c);
            Assert.IsTrue(g.Rest); Assert.AreEqual(2, g.Pup); Assert.AreEqual(0, g.Pus);
            Assert.AreEqual(14.94, g.X, 1e-9); Assert.AreEqual(16.7, g.Z, 1e-9);
            Assert.AreEqual(System.Math.PI * 1.5 - .25, g.Rot, 1e-12);
            Assert.That(g.Wait, Is.InRange(12.0, 18.0));
            Assert.AreEqual(8.0, f.Wait, 1e-12, "the player stays for the watcher");
            SitAt(h, c);
            Assert.IsTrue(h.Rest); Assert.AreEqual(2, h.Pup); Assert.AreEqual(1, h.Pus);
            Assert.AreEqual(14.94, h.X, 1e-9); Assert.AreEqual(16.3, h.Z, 1e-9);
            Assert.AreEqual(System.Math.PI * 1.5 + .25, h.Rot, 1e-12);
            var k4 = folk.People[3];
            SitAt(k4, c);
            Assert.IsFalse(k4.Rest, "three at most");
            folk.EndRest(h);
            Assert.AreEqual(0, h.Pup);
            eve = .8;
            SitAt(k4, c);
            Assert.IsFalse(k4.Rest, "not late in the evening");
            eve = 0;

            // the show: the puppets rise, the first scene, told once
            foreach (var p in folk.People) p.Wait = 100;
            pp.PupFolk(f, .1, 0);
            pp.Update(.1);
            var S = pp.PupS[c];
            Assert.AreEqual(.16, S.Up, 1e-12); Assert.AreEqual(.1, S.T, 1e-12);
            Assert.AreEqual(0, S.Beat); Assert.AreEqual(0, S.Kind); Assert.AreEqual(1, pp.Shows); Assert.AreEqual(1, pp.Beats);
            Assert.AreEqual(1, toasts); Assert.IsTrue(folk.ChronKeys.Contains("pup1"));
            Puppets.Pose(S, 0, out _, out _, out _, out _, out _, out _, out _, out _, out double lift);
            Assert.AreEqual(.28 + .22 * .16 * .16 * (3 - 2 * .16), lift, 1e-12);
            for (int k = 0; k < 30; k++) { pp.PupFolk(f, .1, 0); pp.Update(.1); }
            Assert.AreEqual(1.0, S.Up, 1e-12); Assert.AreEqual(1, S.Beat, "the next scene");
            Assert.That(S.Kind, Is.InRange(0, 3)); Assert.AreEqual(2, pp.Beats); Assert.AreEqual(1, pp.Shows); Assert.AreEqual(1, toasts);
            Puppets.Pose(S, 0, out _, out _, out _, out _, out _, out _, out _, out _, out lift);
            Assert.AreEqual(.5, lift, 1e-12, "risen over the screen");

            // a joke: Petrushka's stick on the bear; the watcher laughs
            S.Beat = 5; S.T = 5 * 2.8 + 1; S.Kind = 1; S.Hit = false;
            pp.PupFolk(f, .1, 0); pp.Update(.1);
            Assert.AreEqual(5, S.Beat); Assert.IsTrue(S.Hit); Assert.AreEqual(1.6, S.Laugh, 1e-12); Assert.AreEqual(1, pp.Laughs);
            pp.PupFolk(f, .1, 0); pp.Update(.1);
            Assert.AreEqual(1, pp.Laughs, "once a scene"); Assert.AreEqual(1.5, S.Laugh, 1e-12);
            pp.PupFolk(g, .1, 2);
            Assert.AreEqual(System.Math.Abs(System.Math.Sin(2 * 11 + g.Ph)) * .035, g.SitY, 1e-12); Assert.AreEqual(-.08, g.RotX, 1e-12);
            Assert.AreEqual(System.Math.PI * 1.5 - .25, g.Rot, 1e-12);
            S.Laugh = 0;
            pp.PupFolk(g, .1, 2);
            Assert.AreEqual(0.0, g.SitY, 1e-12); Assert.AreEqual(.04, g.RotX, 1e-12, "leaning in");
            // the bear found
            S.Beat = 7; S.T = 7 * 2.8 + 1.55; S.Kind = 2; S.Hit = false;
            pp.PupFolk(f, .1, 0); pp.Update(.1);
            Assert.IsTrue(S.Hit); Assert.AreEqual(1.3, S.Laugh, 1e-12); Assert.AreEqual(2, pp.Laughs);

            // the late evening: the player leaves soon
            eve = .85;
            pp.PupFolk(f, .1, 0);
            Assert.AreEqual(1.0, f.Wait, 1e-12);
            eve = 0;
            // the player gone: the watchers leave soon, the puppets sink, the show starts over
            folk.EndRest(f);
            Assert.IsNull(pp.Master(c));
            pp.PupFolk(g, .1, 2);
            Assert.AreEqual(.5, g.Wait, 1e-12);
            for (int k = 0; k < 4; k++) pp.Update(.1);
            Assert.AreEqual(.4, S.Up, 1e-9, "played this frame still, then sinking");
            for (int k = 0; k < 3; k++) pp.Update(.1);
            Assert.AreEqual(0.0, S.Up, 1e-12); Assert.AreEqual(0.0, S.T, 1e-12); Assert.AreEqual(-1, S.Beat);
            SitAt(k4, c);
            Assert.IsFalse(k4.Rest, "no one to watch yet: the booth waits for its player first");
            folk.EndRest(g);
            SitAt(k4, c);
            Assert.AreEqual(1, k4.Pup);
            pp.PupFolk(k4, .1, 0); pp.Update(.1);
            Assert.AreEqual(2, pp.Shows); Assert.AreEqual(1, toasts, "not told far from the camera");

            // decW58 at 14,16 in the prototype: Petrushka and the bear risen over the screen
            decor.Local(c, -.13, .5, 0, out double x, out double y, out double z);
            Assert.AreEqual(14.402911515872209, x, 1e-6); Assert.AreEqual(1.7000000476837158, y, 1e-6); Assert.AreEqual(16.589730736962245, z, 1e-6);
            decor.Local(c, .13, .5, 0, out x, out y, out z);
            Assert.AreEqual(16.329730736962247, z, 1e-6);
        }

        [Test]
        public void TheScenes()
        {
            double xa, ya, ra, pa, xb, yb, rb, pb, lift;
            // the chatter: Petrushka in the first .7 s, the bear in the next
            Puppets.Pose(new Puppets.Show { T = .1, Kind = 0, Up = .5 }, 2, out xa, out ya, out ra, out pa, out xb, out yb, out rb, out pb, out lift);
            Assert.AreEqual(System.Math.Abs(System.Math.Sin(28)) * .025, ya, 1e-12); Assert.AreEqual(System.Math.Sin(18) * .15, pa, 1e-12);
            Assert.AreEqual(0.0, yb, 1e-12); Assert.AreEqual(0.0, pb, 1e-12);
            Assert.AreEqual(-.13, xa, 1e-12); Assert.AreEqual(.13, xb, 1e-12); Assert.AreEqual(.45, ra, 1e-12); Assert.AreEqual(-.45, rb, 1e-12);
            Assert.AreEqual(.39, lift, 1e-12);
            Puppets.Pose(new Puppets.Show { T = .9, Kind = 0, Up = 1 }, 2, out xa, out ya, out ra, out pa, out xb, out yb, out rb, out pb, out lift);
            Assert.AreEqual(0.0, ya, 1e-12); Assert.AreEqual(System.Math.Abs(System.Math.Sin(24)) * .025, yb, 1e-12); Assert.AreEqual(System.Math.Sin(16) * .12, pb, 1e-12);
            // the stick: the lunge at its height, the bear knocked back
            Puppets.Pose(new Puppets.Show { T = 2.8 * 3 + 1.05, Kind = 1, Up = 1 }, 0, out xa, out ya, out ra, out pa, out xb, out yb, out rb, out pb, out lift);
            Assert.AreEqual(-.13 + .09, xa, 1e-9); Assert.AreEqual(.6, pa, 1e-9); Assert.AreEqual(.45 + .9, ra, 1e-9);
            Puppets.Pose(new Puppets.Show { T = 2.8 * 3 + 1.6, Kind = 1, Up = 1 }, 0, out xa, out ya, out ra, out pa, out xb, out yb, out rb, out pb, out lift);
            Assert.AreEqual(-.13, xa, 1e-12); Assert.AreEqual(-1.1, pb, 1e-9); Assert.AreEqual(-.05, yb, 1e-9);
            // the bear hidden, Petrushka looking round
            Puppets.Pose(new Puppets.Show { T = 1, Kind = 2, Up = 1 }, 0, out xa, out ya, out ra, out pa, out xb, out yb, out rb, out pb, out lift);
            Assert.AreEqual(-.17, yb, 1e-12); Assert.AreEqual(.45 + System.Math.Sin(3) * 1.2, ra, 1e-12); Assert.AreEqual(0.0, ya, 1e-12);
            Puppets.Pose(new Puppets.Show { T = 1.8, Kind = 2, Up = 1 }, 0, out xa, out ya, out ra, out pa, out xb, out yb, out rb, out pb, out lift);
            Assert.AreEqual(0.0, yb, 1e-12); Assert.AreEqual(.45, ra, 1e-12); Assert.AreEqual(System.Math.Sin(.5 * System.Math.PI) * .07, ya, 1e-9, "the bear pops up");
            // the dance together
            Puppets.Pose(new Puppets.Show { T = .2, Kind = 3, Up = 1 }, 0, out xa, out ya, out ra, out pa, out xb, out yb, out rb, out pb, out lift);
            Assert.AreEqual(.03, ya, 1e-12); Assert.AreEqual(.95, ra, 1e-12); Assert.AreEqual(.05, rb, 1e-12);
            Assert.AreEqual(-.11, xa, 1e-12); Assert.AreEqual(.15, xb, 1e-12);
            Assert.AreEqual(System.Math.Abs(System.Math.Sin(System.Math.PI / 2 + 1.6)) * .03, yb, 1e-12);
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/puppetmesh").bytes);
            CollectionAssert.AreEqual(new[] { "petrushka", "bear" }, System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(list, m => m.Type)));
            CollectionAssert.AreEqual(new[] { 1218, 1227 }, System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(list, m => m.N)));
        }
    }
}
