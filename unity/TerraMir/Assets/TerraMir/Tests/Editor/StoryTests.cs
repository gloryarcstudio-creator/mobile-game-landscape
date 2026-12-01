// Checks the storyteller's bench of step U67 against the running prototype: the reader's place at 14,16 (on the bench,
// one at a time, 24..32 s); leaning over the book and swaying; a page turned every 5 s, flipping over in the last .6 s;
// the lamp lit in the evening, where decW58 puts it; the bench without its book, the book, page and lamp.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class StoryTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; Story st;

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
            st = new Story(folk);
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        [Test]
        public void TheReader()
        {
            int c = Put(14, 16, Folk.T_STORY);
            Assert.IsTrue(Folk.RestKind(Folk.T_STORY));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_STORY));
            Assert.IsNull(st.Reader(c));
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Story); Assert.AreSame(f, st.Reader(c));
            // banLocal(c, 0, -.29) in the prototype, on the bench, facing as it does
            Assert.AreEqual(14.21, f.X, 1e-9); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI / 2, f.Rot, 1e-12); Assert.AreEqual(.175, f.SitY, 1e-12);
            Assert.AreEqual(0.0, f.StT, 1e-12);
            Assert.That(f.Wait, Is.InRange(24.0, 32.0));
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsFalse(g.Rest, "one at a time");

            // reading: leaning over the book, swaying; a page every 5 s
            st.StoryFolk(f, 1, 2);
            Assert.AreEqual(1.0, f.StT, 1e-12); Assert.AreEqual(.08, f.RotX, 1e-12);
            Assert.AreEqual(System.Math.Sin(2 * .7 + f.Ph) * .04, f.RotZ, 1e-12);
            Assert.AreEqual(0, st.Pages);
            for (int k = 0; k < 3; k++) st.StoryFolk(f, 1, 2);
            Assert.AreEqual(0, st.Pages);
            st.StoryFolk(f, 1.2, 2);
            Assert.AreEqual(1, st.Pages, "the first page turned");
            for (int k = 0; k < 10; k++) st.StoryFolk(f, .5, 2);
            Assert.AreEqual(2, st.Pages);
            folk.EndRest(f);
            Assert.IsFalse(f.Story); Assert.IsNull(st.Reader(c));

            // the page flips over in the last .6 s of each 5 (half a second, then lies)
            Assert.AreEqual(0.0, Story.Flip(4.4), 1e-12);
            Assert.AreEqual(.4, Story.Flip(9.6), 1e-9);
            Assert.AreEqual(1.0, Story.Flip(4.95), 1e-12);
            Assert.AreEqual(0.0, Story.Flip(5.1), 1e-12);

            // the lamp: lit in the evening, at .42, .64, -.38 on the bench (decW58 at 14,16 in the prototype)
            Assert.IsFalse(Story.Lit(.45)); Assert.IsTrue(Story.Lit(.46));
            decor.Local(c, .42, .64, -.38, out double x, out double y, out double z);
            Assert.AreEqual(14.022911515872208, x, 1e-6); Assert.AreEqual(1.840000047683716, y, 1e-6); Assert.AreEqual(16.039730736962245, z, 1e-6);
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/storymesh").bytes);
            CollectionAssert.AreEqual(new[] { "book", "page", "lamp" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 144, 36, 36 }, list.Select(m => m.N).ToArray());
        }
    }
}
