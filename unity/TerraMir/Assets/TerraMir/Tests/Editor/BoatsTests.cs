// Checks the boat station of step U98 against the prototype's B.boats, lockReason, placeCheck, yardRot, finishBuilding
// and comfort: a shipyard and 18 residents first; a 4×4 place on the low shore, level with the water, whose middle 2×2 is
// dry while its ring may stand in the water, beside open water that is not a little pond (not counting its own wet cells);
// every place in the start world where the prototype allows it, with the side its jetty looks to, and every place with
// the South land open (goldens); a festival, the deed's toast first and its own 5.4 s later, and +2 comfort.
using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BoatsTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk;
        readonly List<string> toasts = new List<string>();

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
            works.Stock.Wood = 60; works.Stock.Planks = 60; works.Stock.Stone = 60;
            toasts.Clear();
            sites.Toast += (m, bad) => toasts.Add(m);
        }

        // placeCheck(i, j, 'boats') === '' in the prototype's start world, with round(yardRot(i, j) / (π/2))
        const string PLACES = "2,1,-1 3,1,-1 4,1,-1 5,1,2 6,1,2 7,1,2 8,1,1 9,1,1 17,1,1 1,2,2 2,2,2 3,2,2 4,2,2 5,2,2 6,2,2 1,3,2 2,3,-1 3,3,2 1,4,2 2,4,-1 1,5,-1 2,5,-1 21,5,1 1,6,-1 2,6,-1 1,7,0 20,9,1 19,10,1 20,10,1 18,11,1 19,11,1 20,11,1 18,12,1 19,12,1 20,12,1 17,13,1 18,13,1 19,13,1 16,14,0 17,14,0 18,14,1 19,14,1 1,15,2 17,15,0 18,15,0 1,16,2 2,16,-1 11,16,0 17,16,0 1,17,-1 2,17,-1 9,17,0 10,17,0 11,17,0 1,18,-1 2,18,-1 8,18,1 9,18,1 10,18,0 11,18,0 1,19,-1 2,19,-1 8,19,1 9,19,1 1,20,-1 2,20,-1 8,20,1 9,20,1 1,21,-1 2,21,-1 8,21,1 9,21,1 1,22,-1 2,22,-1 8,22,1 9,22,1 1,23,0 2,23,-1 8,23,1 9,23,1 10,23,2 11,23,2 12,23,2 13,23,2 14,23,2 15,23,2 1,24,0 2,24,0 8,24,0 9,24,0 10,24,2 11,24,2 12,24,2 13,24,2 14,24,2 15,24,2";
        // and with the South land open (foundX |= 2)
        const string PLACES1 = "2,1 3,1 4,1 5,1 6,1 7,1 8,1 9,1 17,1 1,2 2,2 3,2 4,2 5,2 6,2 1,3 2,3 3,3 1,4 2,4 1,5 2,5 21,5 1,6 2,6 1,7 20,9 19,10 20,10 18,11 19,11 20,11 18,12 19,12 20,12 17,13 18,13 19,13 16,14 17,14 18,14 19,14 1,15 17,15 18,15 1,16 2,16 11,16 17,16 1,17 2,17 9,17 10,17 11,17 1,18 2,18 8,18 9,18 10,18 11,18 1,19 2,19 8,19 9,19 1,20 2,20 8,20 9,20 1,21 2,21 8,21 9,21 1,22 2,22 8,22 9,22 1,23 2,23 8,23 9,23 10,23 11,23 12,23 13,23 14,23 15,23 16,23 1,24 2,24 3,24 8,24 9,24 10,24 11,24 12,24 13,24 14,24 15,24 16,24 1,25 2,25 3,25 4,25 5,25 15,25 16,25 17,25 18,25 19,25 20,25 21,25 22,25 2,26 3,26 4,26 5,26 6,26 7,26 8,26 9,26 10,26 11,26 12,26 13,26 14,26 4,27 5,27 6,27 7,27 8,27 9,27 10,27 11,27 12,27 13,27 14,27 15,27 16,27 17,27 18,27 19,27 20,27 37,27 38,27 38,28 39,28 39,29 40,30 41,31 3,32 18,32 26,32 41,32 2,33 3,33 41,33 42,33 2,34 3,34 41,34 2,35 3,35 26,35 40,35 41,35 3,36 4,36 23,36 24,36 25,36 26,36 27,36 40,36 4,37 5,37 19,37 20,37 21,37 22,37 23,37 24,37 25,37 26,37 27,37 19,38 20,38 25,38 26,38 27,38 35,38 36,38 19,39 20,39 21,39 22,39 23,39 24,39 25,39 26,39 27,39 28,39 29,39 30,39 31,39 32,39 17,40 18,40 19,40 20,40 21,40 22,40";
        const string LOCK = "Нужны верфь и 18 жителей";

        [Test]
        public void TheLock()
        {
            var d = Construction.Kinds["boats"];
            Assert.AreEqual("Лодочная станция", d.Name); Assert.AreEqual(18, d.Wood); Assert.AreEqual(20, d.Planks); Assert.AreEqual(6, d.Stone); Assert.AreEqual(10, d.Time);
            Assert.IsTrue(d.One); Assert.IsTrue(Construction.Big("boats")); Assert.AreEqual(0, d.Max);
            Assert.AreEqual(Array.IndexOf(Construction.Menu, "nhall") + 1, Array.IndexOf(Construction.Menu, "boats"), "PLACE's order");
            Assert.AreEqual(Construction.Menu.Length - 1, Array.IndexOf(Construction.Menu, "boats"));
            folk.Spawn(18);
            Assert.AreEqual(LOCK, sites.LockReason("boats"), "no shipyard");
            var y = new Building { T = "shipyard", I = 5, J = 1 };
            sites.List.Add(y);
            Assert.AreEqual(LOCK, sites.LockReason("boats"), "the shipyard is still being built");
            y.Done = true; y.Prog = 1;
            Assert.AreEqual("", sites.LockReason("boats"));
            folk.People.RemoveAt(0);
            Assert.AreEqual(LOCK, sites.LockReason("boats"), "17 residents");
        }

        [Test]
        public void ThePlacesAreThePrototypes()
        {
            var want = new Dictionary<int, int>();
            foreach (var p in PLACES.Split(' ')) { var v = p.Split(','); want[land.Idx(int.Parse(v[0]), int.Parse(v[1]))] = int.Parse(v[2]); }
            var r = sites.Reach();
            int n = 0, low = 0, shore = 0; string first = "";
            for (int j = 1; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    string why = sites.PlaceCheck(i, j, "boats", r);
                    bool ok = why.Length == 0, should = want.ContainsKey(land.Idx(i, j));
                    if (ok) n++;
                    if (why == "Лодочную станцию ставят на низком берегу, вровень с водой") low++;
                    if (why == "Лодочную станцию ставят у самой воды") shore++;
                    if (ok != should && first.Length == 0) first = $"({i},{j}): prototype {(should ? "allows it" : "does not")}, here «{why}»";
                }
            Assert.AreEqual("", first);
            Assert.AreEqual(96, n);
            Assert.AreEqual(106, low, "too high above the water");
            Assert.AreEqual(83, shore, "not by the water");
            foreach (var kv in want)
                Assert.AreEqual(kv.Value * Math.PI / 2, sites.YardRot(kv.Key % land.W, kv.Key / land.W), 1e-12, "yardRot at " + kv.Key % land.W + "," + kv.Key / land.W);
        }

        [Test]
        public void ThePlacesWithTheSouthLandOpen()
        {
            lands.Open[1] = true;
            var want = new HashSet<int>();
            foreach (var p in PLACES1.Split(' ')) { var v = p.Split(','); want.Add(land.Idx(int.Parse(v[0]), int.Parse(v[1]))); }
            var r = sites.Reach();
            int n = 0; string first = "";
            for (int j = 1; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    string why = sites.PlaceCheck(i, j, "boats", r);
                    bool ok = why.Length == 0, should = want.Contains(land.Idx(i, j));
                    if (ok) n++;
                    if (ok != should && first.Length == 0) first = $"({i},{j}): prototype {(should ? "allows it" : "does not")}, here «{why}»";
                }
            Assert.AreEqual("", first);
            Assert.AreEqual(211, n);
        }

        [Test]
        public void OpeningTheDeedFirstAndComfort()
        {
            folk.Spawn(18);
            sites.List.Add(new Building { T = "shipyard", I = 40, J = 40, Done = true, Prog = 1 });   // out of the way under the clouds
            var jr = new Journal(land, lands, works, sites, folk);
            folk.Journal = jr;
            var later = new List<string>(); double at = 0;
            jr.Later += (m, secs, delay, queued) => { later.Add(m); at = delay; };
            sites.List.Add(new Building { T = "house", I = 2, J = 20, Done = true, Prog = 1, Lvl = 1 });
            int c0 = sites.Comfort();
            var b = sites.Place(5, 1, "boats");
            Assert.IsNotNull(b, string.Join(" / ", toasts));
            Assert.AreEqual(Math.PI, b.Rot, 1e-12, "its jetty looks to the water: yardRot");
            toasts.Clear();
            b.Prog = 1; sites.Finish(b);
            Assert.AreEqual(10, folk.FestT, 1e-9, "startFest(10)");
            CollectionAssert.DoesNotContain(toasts, Construction.BOATS_OPEN, "the deed is not done yet: its toast goes first");
            CollectionAssert.AreEqual(new[] { Construction.BOATS_OPEN }, later);
            Assert.AreEqual(5.4, at, 1e-9);
            Assert.AreEqual(c0 + 2, sites.Comfort(), "comfort + 2");
            Assert.AreEqual(Construction.Kinds["boats"].Ok, sites.Info(b));
            jr.CheckDeeds();
            int k73 = Array.FindIndex(jr.Deeds, x => x.T.Contains("лодочную станцию"));
            Assert.IsTrue(jr.DDone[k73]);
            b.Done = false; later.Clear(); toasts.Clear();
            sites.Finish(b);
            CollectionAssert.Contains(toasts, Construction.BOATS_OPEN);
            Assert.AreEqual(0, later.Count);
        }
    }
}
