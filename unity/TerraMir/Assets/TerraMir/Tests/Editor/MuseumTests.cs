// Checks the museum of step U88 against the prototype's B.museum, lockReason, finishBuilding, comfort, the panel's
// text, seekRest and sit, and the journal's row: four finds first; the place suggestSpot gives in the start world
// (golden); a festival and a toast when it opens; one comfort a finished collection; idle residents walk to a free
// cell round it, three at most, and stand there looking at its middle (golden goals from the running prototype);
// the journal says what it still needs until it is placed.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class MuseumTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Journal jr;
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
            folk.Spawn(5);
            jr = new Journal(land, lands, works, sites, folk);
            folk.Journal = jr;
            works.Stock.Wood = 40; works.Stock.Planks = 40; works.Stock.Stone = 40;
            toasts.Clear();
            sites.Toast += (m, bad) => toasts.Add(m);
        }

        Building Museum()
        {
            jr.Finds[0] = 15;   // four finds: one whole collection
            var b = sites.Place(15, 13, "museum");
            Assert.IsNotNull(b, string.Join(" / ", toasts));
            b.Prog = 1; sites.Finish(b);
            return b;
        }

        [Test]
        public void TheLockAndThePlace()
        {
            var d = Construction.Kinds["museum"];
            Assert.AreEqual("Кабинет находок", d.Name); Assert.AreEqual(8, d.Wood); Assert.AreEqual(8, d.Planks); Assert.AreEqual(6, d.Stone); Assert.AreEqual(7, d.Time);
            Assert.IsTrue(d.One); Assert.IsFalse(Construction.Big("museum")); Assert.AreEqual(0, d.Max);
            CollectionAssert.Contains(Construction.Menu, "museum");
            Assert.AreEqual(System.Array.IndexOf(Construction.Menu, "explorer") + 1, System.Array.IndexOf(Construction.Menu, "museum"), "PLACE's order");
            Assert.AreEqual("Нужно 4 находки, сейчас 0. Они записаны в журнале", sites.LockReason("museum"));
            jr.Finds[2] = 1 | 4; jr.Finds[4] = 8;
            Assert.AreEqual("Нужно 4 находки, сейчас 3. Они записаны в журнале", sites.LockReason("museum"));
            jr.Finds[0] = 2;
            Assert.AreEqual("", sites.LockReason("museum"));
            // suggestSpot(museum) and placeCheck in the prototype's start world
            Assert.IsTrue(sites.SuggestSpot("museum", out int i, out int j));
            Assert.AreEqual("15,13", i + "," + j);
            Assert.AreEqual("Место занято", sites.PlaceCheck(12, 14, "museum"));
        }

        [Test]
        public void OpeningAndComfort()
        {
            jr.Finds[0] = 15; jr.Finds[1] = 15;
            var b = sites.Place(15, 13, "museum");   // where suggestSpot puts a house too
            Assert.IsNotNull(b, string.Join(" / ", toasts));
            Assert.IsTrue(sites.SuggestSpot("house", out int hi, out int hj));
            var h = sites.Place(hi, hj, "house"); Assert.IsNotNull(h); h.Prog = 1; sites.Finish(h);
            int before = sites.Comfort();
            toasts.Clear();
            b.Prog = 1; sites.Finish(b);
            Assert.IsTrue(sites.WorksAs("museum"));
            CollectionAssert.Contains(toasts, "Кабинет находок открыт: жители приходят посмотреть на коллекции. Каждая собранная коллекция добавляет 1 уют");
            Assert.AreEqual(10, folk.FestT, 1e-9, "startFest(10)");
            Assert.AreEqual(before + 2, sites.Comfort(), "two whole collections");
            Assert.AreEqual("Находок 8 из 20, собрано коллекций 2 из 5 · уют +2", sites.Info(b));
            Assert.AreEqual("Уже построено", sites.LockReason("museum"));
        }

        [Test]
        public void VisitorsComeToLook()
        {
            var b = Museum();
            var f = folk.People[0];
            // seekRest from these cells in the prototype: the cell it goes to and the length of the way there
            string[] want = { "13,16>14,15/2", "18,18>17,15/4", "14,10>14,12/2", "20,13>17,13/3", "10,13>14,12/5" };
            foreach (string s in want)
            {
                var v = s.Split('>', '/'); var st = v[0].Split(',').Select(x => int.Parse(x)).ToArray();
                folk.Resting.Clear(); foreach (var o in folk.People) { o.RestC = -1; o.Rest = false; o.State = "idle"; }
                f.X = st[0] + .5; f.Z = st[1] + .5;
                Assert.IsTrue(folk.SeekRest(f), s);
                Assert.AreEqual(v[1], f.RestC % land.W + "," + f.RestC / land.W, s);
                Assert.AreEqual(int.Parse(v[2]), f.Path.Count, s);
            }
            // three at most round it
            folk.Resting.Clear(); foreach (var o in folk.People) { o.RestC = -1; o.Rest = false; o.State = "idle"; }
            var got = new List<string>();
            for (int q = 0; q < 4; q++)
            {
                var h = folk.People[q]; h.X = 13.5; h.Z = 16.5;
                got.Add(folk.SeekRest(h) ? h.RestC % land.W + "," + h.RestC / land.W : "no");
            }
            Assert.AreEqual("14,15 14,14 15,15 no", string.Join(" ", got));
            // standing there, facing the middle
            var g = folk.People[0];
            folk.Sit(g);
            Assert.IsTrue(g.Rest);
            Assert.AreEqual(14.5, g.X, 1e-12); Assert.AreEqual(15.5, g.Z, 1e-12); Assert.AreEqual(0, g.SitY, 1e-12);
            Assert.AreEqual(System.Math.Atan2(b.I + 1 - 14.5, b.J + 1 - 15.5), g.Rot, 1e-12);
            Assert.IsTrue(g.Wait >= 6 && g.Wait <= 14);
            // a cell that is not round it: no rest there
            var e = folk.People[4]; e.RestC = land.Idx(10, 10); folk.Resting[e.RestC] = 1;
            folk.Sit(e);
            Assert.IsFalse(e.Rest);
        }

        [Test]
        public void TheJournalsRow()
        {
            jr.Finds[3] = 1;
            Assert.AreEqual("Кабинет находок: Нужно 4 находки, сейчас 1. Они записаны в журнале", jr.Rows(false).Last().Text);
            jr.Finds[3] = 15;
            Assert.AreEqual("Кабинет находок: можно построить, он в списке «Здания»", jr.Rows(false).Last().Text);
            Assert.IsNotNull(sites.Place(15, 13, "museum"));
            Assert.IsFalse(jr.Rows(false).Any(r => r.Text.StartsWith("Кабинет находок")), "placed, even before it is finished");
        }
    }
}
