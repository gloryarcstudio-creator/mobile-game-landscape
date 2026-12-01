// Checks the windmill of step U89 against the prototype's B.windmill, lockReason, placeCheck, finishBuilding and
// updateWindmill: a farm and 16 residents first; every 4×4 place in the start world where the prototype allows it
// (golden); a festival and a toast when it is ready, its panel line after; the cap turning toward the wind and the
// sails spinning, frame by frame as the running prototype has them (golden), drawn from the building's origin; nothing
// while the windmill is unfinished or under the clouds; the strong wind told in the chronicle once.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class WindmillTests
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

        // placeCheck(i, j, 'windmill') === '' in the prototype's start world (all on level 2)
        const string PLACES = "3,2 4,2 5,2 6,2 2,3 3,3 4,3 5,3 6,3 2,4 3,4 4,4 5,4 2,5 3,5 4,5 2,6 3,6 16,10 17,10 18,10 19,10 16,11 17,11 18,11 19,11 15,12 16,12 17,12 18,12 15,13 16,13 17,13 18,13 15,14 16,14 17,14 9,15 2,16 9,16 10,16 11,16 2,17 9,17 10,17 11,17 2,18 3,18 8,18 2,19 3,19 4,19 5,19 6,19 7,19 8,19 2,20 3,20 4,20 5,20 6,20 7,20 8,20 2,21 3,21 4,21 5,21 6,21 7,21 8,21 2,22 3,22 4,22 5,22 6,22 7,22 8,22 2,23 3,23 4,23 5,23 6,23 7,23 8,23 2,24 3,24 4,24 5,24 6,24 7,24 8,24 9,24 10,24 11,24 12,24 13,24 14,24 15,24 3,25 4,25 5,25 6,25 7,25 8,25 9,25 10,25 11,25 12,25 13,25 14,25 15,25 5,26 6,26 7,26 8,26 9,26 10,26 11,26 12,26 13,26 14,26";

        [Test]
        public void TheLock()
        {
            var d = Construction.Kinds["windmill"];
            Assert.AreEqual("Ветряная мельница", d.Name); Assert.AreEqual(20, d.Wood); Assert.AreEqual(16, d.Planks); Assert.AreEqual(12, d.Stone); Assert.AreEqual(12, d.Time);
            Assert.IsTrue(d.One); Assert.IsTrue(Construction.Big("windmill")); Assert.AreEqual(0, d.Max);
            Assert.AreEqual(System.Array.IndexOf(Construction.Menu, "shipyard") + 1, System.Array.IndexOf(Construction.Menu, "windmill"), "PLACE's order (the school comes between them later)");
            const string LOCK = "Нужны ферма и 16 жителей";
            Assert.AreEqual(LOCK, sites.LockReason("windmill"));
            folk.Spawn(16);
            Assert.AreEqual(LOCK, sites.LockReason("windmill"), "no farm");
            Assert.IsTrue(sites.SuggestSpot("farm", out int fi, out int fj));
            var farm = sites.Place(fi, fj, "farm"); Assert.IsNotNull(farm);
            Assert.AreEqual(LOCK, sites.LockReason("windmill"), "the farm still being built");
            farm.Prog = 1; sites.Finish(farm);
            Assert.AreEqual("", sites.LockReason("windmill"));
            folk.People.RemoveAt(0);
            Assert.AreEqual(LOCK, sites.LockReason("windmill"), "15 residents");
        }

        [Test]
        public void ThePlacesAreThePrototypes()
        {
            var want = new HashSet<int>(PLACES.Split(' ').Select(p => { var v = p.Split(','); return land.Idx(int.Parse(v[0]), int.Parse(v[1])); }));
            var r = sites.Reach();
            int n = 0; string first = "";
            for (int j = 1; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    string why = sites.PlaceCheck(i, j, "windmill", r);
                    bool ok = why.Length == 0, should = want.Contains(land.Idx(i, j));
                    if (ok) n++;
                    if (ok != should && first.Length == 0) first = $"({i},{j}): prototype {(should ? "allows it" : "does not")}, here «{why}»";
                }
            Assert.AreEqual("", first);
            Assert.AreEqual(121, n);
            Assert.AreEqual("Нужна ровная площадка 4×4: выровняйте землю", sites.PlaceCheck(10, 10, "windmill", r));
            Assert.AreEqual("Место занято", sites.PlaceCheck(12, 14, "windmill", r));
            Assert.AreEqual("Эта земля ещё скрыта облаками", sites.PlaceCheck(30, 30, "windmill", r));
            Assert.AreEqual("Вся площадка 4×4 должна быть на суше", sites.PlaceCheck(3, 1, "windmill", r));
        }

        [Test]
        public void ReadyAndTurningToTheWind()
        {
            var wm = new Windmill(land, lands, sites) { ChronOnce = folk.ChronOnce };
            folk.Spawn(16);
            sites.List.Add(new Building { T = "farm", I = 30, J = 30, Done = true, Prog = 1 });   // a finished farm, out of the way under the clouds
            Assert.AreEqual("", sites.LockReason("windmill"));
            var b = sites.Place(16, 10, "windmill");
            Assert.IsNotNull(b, string.Join(" / ", toasts));
            Assert.IsNull(wm.Update(.1), "not while it is being built");
            Assert.IsTrue(double.IsNaN(wm.Yaw));

            toasts.Clear();
            b.Prog = 1; sites.Finish(b);
            CollectionAssert.Contains(toasts, Windmill.READY);
            Assert.AreEqual(10, folk.FestT, 1e-9, "startFest(10)");
            Assert.AreEqual("Мельница мелет зерно с ферм: каждая доставка еды с ферм даёт на 1 больше", sites.Info(b));
            Assert.AreEqual("Уже построено", sites.LockReason("windmill"));

            // updateWindmill in the prototype: [wmYaw, wmSpin] after each group of frames
            var got = new List<string>();
            void Note() => got.Add(wm.Yaw.ToString("F9", System.Globalization.CultureInfo.InvariantCulture) + "," + wm.Spin.ToString("F9", System.Globalization.CultureInfo.InvariantCulture));
            wm.Wind.A = 1; wm.Wind.S = .8;
            Assert.AreSame(b, wm.Update(.1)); Note();
            for (int q = 0; q < 4; q++) wm.Update(.1);
            Note();
            wm.Wind.A = -2.5; wm.Wind.S = .2;
            for (int q = 0; q < 3; q++) { wm.Update(.5); Note(); }
            wm.Wind.A = 2.9; wm.Update(2); Note();
            Assert.AreEqual("4.141592654,0.166000000 4.141592654,0.830000000 4.489467654,1.150000000 4.793858279,1.470000000 5.060200075,1.790000000 5.550896365,3.070000000", string.Join(" ", got));
            Assert.IsTrue(folk.ChronKeys.Contains("windmill69"), "the strong wind");

            // the cap and the hub from the building's origin (the prototype's mesh position for 16,10)
            var o = Evening.Origin(land, 16, 10);
            Assert.AreEqual(16.977818703909602, o[0], 1e-6); Assert.AreEqual(1.2, o[1], 1e-6); Assert.AreEqual(11.170958205265313, o[2], 1e-6);
            wm.Cap(o, out double cx, out double cy, out double cz);
            Assert.AreEqual(o[0] - .3, cx, 1e-12); Assert.AreEqual(o[1] + 2.1, cy, 1e-12); Assert.AreEqual(o[2] - .4, cz, 1e-12);
            wm.Hub(o, out double hx, out double hy, out double hz);
            Assert.AreEqual(cx + System.Math.Sin(wm.Yaw) * .66, hx, 1e-12); Assert.AreEqual(cy + .22, hy, 1e-12); Assert.AreEqual(cz + System.Math.Cos(wm.Yaw) * .66, hz, 1e-12);
        }

        [Test]
        public void HigherUpFasterAndHiddenUnderTheClouds()
        {
            var wm = new Windmill(land, lands, sites);
            var b = new Building { T = "windmill", I = 16, J = 10, Done = true, Prog = 1 };
            sites.List.Add(b);
            int c = land.Idx(16, 10), h0 = land.Heights[c];
            wm.Wind.S = .5;
            wm.Update(1);
            Assert.AreEqual((.3 + 1.7 * .5) * (1 + .12 * System.Math.Max(0, h0 - 2)), wm.Spin, 1e-12);
            land.Heights[c] = 5;
            double s0 = wm.Spin; wm.Update(1);
            Assert.AreEqual((.3 + 1.7 * .5) * 1.36, wm.Spin - s0, 1e-12, "three levels above 2");
            land.Heights[c] = h0;
            Assert.IsFalse(folk.ChronKeys.Contains("windmill69"), "no chronicle hook here, and a light wind");
            // on a land under the clouds it is not drawn
            int k = -1;
            for (int q = 0; q < land.N && k < 0; q++) if (land.Region[q] != 0 && !lands.LandOpen(land.Region[q])) k = q;
            Assert.GreaterOrEqual(k, 0);
            b.I = k % land.W; b.J = k / land.W;
            Assert.IsNull(wm.Update(.1));
            lands.Open[land.Region[k]] = true;
            Assert.AreSame(b, wm.Update(.1));
        }
    }
}
