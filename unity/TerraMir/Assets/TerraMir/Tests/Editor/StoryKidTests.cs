// Checks the children's way to the story bench of step U116 against the running prototype: kidStory's refusals (no teller
// on the bench, late at night) and the bench reached from 3, 19 and 22 steps away (the playground's way goes 16).
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class StoryKidTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Kids kids; Building house;
        double eve;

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
            house = new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = 2, Style = "cottage" };
            sites.List.Add(house); sites.IndexBuildings();
            folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            sites.Folk = folk;
            folk.Spawn(1);
            eve = 0;
            kids = new Kids(folk, land, lands, sites) { Eve = () => eve, RainNow = () => false, Rain = over => false, StoryWalk = true };
        }

        Kids.Kid At(int k, double x, double z)
        {
            var h = kids.List[k]; h.B = house; h.Ok = true; h.X = x; h.Z = z; h.St = "home"; h.Grow = 1;
            return h;
        }

        [Test]
        public void ToTheTeller()
        {
            int c = land.Idx(14, 16); land.Obj[c] = Folk.T_STORY; land.ObjVersion++;
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_STORY));
            var h0 = At(0, 16.3, 15.6);
            Assert.IsFalse(kids.StoryBench(h0), "no teller on the bench");
            var f = folk.People[0]; f.Rest = true; f.Story = true; f.RestC = c;
            Assert.AreEqual(Folk.T_STORY, kids.PlayKind(c));
            eve = .81; Assert.IsFalse(kids.StoryBench(h0), "late at night"); eve = .8;
            Assert.IsTrue(kids.StoryBench(h0));
            Assert.AreEqual(c, h0.Play); Assert.AreEqual(3, h0.Path.Count); Assert.AreEqual(Folk.T_STORY, h0.Pk);
            eve = 0;
            var h1 = At(1, 16.5, 28.5);
            Assert.IsTrue(kids.StoryBench(h1), "22 steps away");
            Assert.AreEqual(c, h1.Play); Assert.AreEqual(22, h1.Path.Count);
            var h2 = At(2, 6.5, 27.5);
            Assert.IsTrue(kids.StoryBench(h2), "19 steps away");
            Assert.AreEqual(c, h2.Play); Assert.AreEqual(19, h2.Path.Count);
        }
    }
}
