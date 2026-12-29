// Checks the stilt houses of step U101 against the running prototype: B.bayStilt and B.bayStilt2, their locks (the
// fishers' plan for the boardwalk; a level-2 one once a stilt house was upgraded), placeCheck's stilt branch (a free low
// shore, the house's edge on the water and its door by the land) at every place of the start world, stiltShore117's
// turn there, the finished houses' piles and boardwalks (refreshStiltAccess117), and their windows and chimney turned
// with them (refreshWindows, updateSmoke).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class StiltHouseTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Bay bay;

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
            bay = new Bay(land, sites, works.Stock) { Folk = folk };
            folk.Bay = bay;
            works.Stock.Wood = 60;
        }

        static void Near(double[] want, double[] got, double tol, string what)
        {
            Assert.AreEqual(want.Length, got.Length, what);
            for (int q = 0; q < want.Length; q++) Assert.AreEqual(want[q], got[q], tol, what + " [" + q + "]");
        }

        // placeCheck(i, j, 'bayStilt') === '' in the prototype's start world, with stiltShore117({i, j}).angle
        const string PLACES = "1,1:1.2069 11,1:1.3919 12,1:-1.7938 13,1:-1.1126 14,1:-1.2085 15,1:-1.2883 18,1:1.8918 19,1:-1.7821 17,2:-2.7112 21,3:0.4819 22,3:-0.2724 19,4:0.4406 22,4:-2.657 22,5:-2.7287 21,6:-1.7682 22,6:-1.7908 21,7:-1.7495 21,8:-1.7535 21,9:-1.1749 1,10:0.2723 21,10:-1.2367 1,11:0.2529 21,11:-1.2878 1,12:-0.3354 21,12:-2.0389 1,13:-0.2467 20,13:-2.0251 20,14:-1.3936 19,15:2.7956 18,16:2.852 17,17:2.9134 10,19:-1.8332 11,19:1.8777 12,19:2.9647 10,20:-0.2633 10,21:-1.3659 10,22:1.2224 11,22:1.369 12,22:0.279 15,22:-1.2643 16,22:-1.2945 17,22:-0.2269";

        [Test]
        public void TheDesignsAndLocksAreThePrototypes()
        {
            var d = Construction.Kinds["bayStilt"];
            Assert.AreEqual("Дом на сваях|8|0|0|6|Два места. Ставится на границе берега и мелководья.", string.Join("|", d.Name, d.Wood, d.Planks, d.Stone, d.Time, d.Desc));
            d = Construction.Kinds["bayStilt2"];
            Assert.AreEqual("Дом с галереей|16|0|0|6|Готовый улучшенный дом на четверых.", string.Join("|", d.Name, d.Wood, d.Planks, d.Stone, d.Time, d.Desc));
            Assert.AreEqual(System.Array.IndexOf(Construction.Menu, "bayStone") + 1, System.Array.IndexOf(Construction.Menu, "bayStilt"), "PLACE's order");
            Assert.AreEqual(System.Array.IndexOf(Construction.Menu, "bayStone2") + 1, System.Array.IndexOf(Construction.Menu, "bayStilt2"));
            Assert.AreEqual("Чертёж подарят рыбаки за ремонт настила", sites.LockReason("bayStilt"));
            Assert.AreEqual("Сначала улучшите такой дом на карте", sites.LockReason("bayStilt2"));
            bay.StiltPlan = true;
            Assert.AreEqual("", sites.LockReason("bayStilt"));
            Assert.AreEqual("Сначала улучшите такой дом на карте", sites.LockReason("bayStilt2"));
            bay.Licensed.Add("stilt");
            Assert.AreEqual("", sites.LockReason("bayStilt2"));
            Assert.AreEqual("bld_house_stilt2_v0", Construction.MeshName("bayStilt2", 3, 3));
        }

        [Test]
        public void ThePlacesAndTurnsAreThePrototypes()
        {
            var want = new Dictionary<int, double>();
            foreach (var p in PLACES.Split(' '))
            {
                var v = p.Split(':'); var ij = v[0].Split(',');
                want[land.Idx(int.Parse(ij[0]), int.Parse(ij[1]))] = double.Parse(v[1], System.Globalization.CultureInfo.InvariantCulture);
            }
            var r = sites.Reach();
            int n = 0, low = 0, edge = 0, village = 0; string first = "";
            for (int j = 1; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    string why = sites.PlaceCheck(i, j, "bayStilt", r);
                    bool ok = why.Length == 0, should = want.ContainsKey(land.Idx(i, j));
                    if (ok) n++;
                    if (why == "Нужен свободный низкий берег с мелководьем") low++;
                    if (why == "Край дома должен стоять на воде, вход — у суши") edge++;
                    if (why == "Здесь стоят рыбацкие дома") village++;
                    if (ok != should && first.Length == 0) first = $"({i},{j}): prototype {(should ? "allows it" : "does not")}, here «{why}»";
                    if (ok && should) Assert.AreEqual(want[land.Idx(i, j)], sites.StiltRot(i, j, r), 2e-4, $"stiltShore117({i},{j}).angle");
                }
            Assert.AreEqual("", first);
            Assert.AreEqual(42, n);
            Assert.AreEqual(8358, low);
            Assert.AreEqual(269, edge);
            Assert.AreEqual(35, village);
        }

        static double[] Sums(DockMesh m)
        {
            double x = 0, y = 0, z = 0;
            foreach (var p in m.Pos) { x += p.X; y += p.Y; z += p.Z; }
            return new[] { (double)m.Pos.Count, x, y, z };
        }

        [Test]
        public void TheFinishedHousesGetPilesAndABoardwalk()
        {
            var r = sites.Reach();
            Assert.IsTrue(sites.StiltShore(1, 1, r, out var home, out var foot));
            Near(new[] { 2.0343, 1.1964, 1.7694 }, new[] { home.X, home.Y, home.Z }, 1e-4, "home");
            Near(new[] { 3.4798, 1.2, 2.32 }, new[] { foot.X, foot.Y, foot.Z }, 1e-4, "foot");
            var a = new Building { T = "house", Style = "stilt", I = 1, J = 1, Done = true, Prog = 1, Lvl = 1 };
            sites.List.Add(a);
            var m = DockMesh.StiltAccess(land, sites);
            Assert.AreEqual(1.20685, a.Rot, 1e-5);
            // the merged parts in the prototype: vertices and the sums of x, y and z
            Near(new[] { 1176.0, 3753.791, 1461.943, 2599.38 }, Sums(m), .05, "the access of one house");
            var o = Evening.Origin(land, a, out double ry);
            Near(new[] { 2.0343, .93, 1.7694 }, o, 1e-4, "m.position: on the water");
            Assert.AreEqual(a.Rot, ry);
            // a site gets none; a second, upgraded one at 1, 11
            var b2 = new Building { T = "house", Style = "stilt", I = 1, J = 11, Prog = .5, Lvl = 2 };
            sites.List.Add(b2);
            Assert.AreEqual(1176, DockMesh.StiltAccess(land, sites).Pos.Count);
            b2.Done = true; b2.Prog = 1;
            m = DockMesh.StiltAccess(land, sites);
            Assert.AreEqual(.25287, b2.Rot, 1e-5);
            Near(new[] { 2568.0, 7015.396, 3091.311, 20901.347 }, Sums(m), .05, "the access of both");
        }

        // step U1080: given a Sculpt it is shaped as the pier is (Core/Pierwork): only the rings on the water stay flat, and it is where the flat one is
        [Test]
        public void TheAccessIsShaped()
        {
            var b = new Building { T = "house", Style = "stilt", I = 1, J = 1, Done = true, Prog = 1, Lvl = 1 }; sites.List.Add(b); double[] pos, col; int tris; { List<double> p = new List<double>(), n = new List<double>(), c = new List<double>(); var t = new List<int>(); var d = DockMesh.StiltAccess(land, sites, new Sculpt(p, n, c, t)); pos = p.ToArray(); col = c.ToArray(); tris = t.Count / 3; Assert.IsTrue(d.Pos.All(q => Math.Abs(q.Y - LandShape.WATER - .014) < .001)); }
            Assert.That(tris, Is.InRange(1200, 9000)); Assert.IsFalse(pos.Concat(col).Any(double.IsNaN)); var flat = DockMesh.StiltAccess(land, sites); Func<V3, double>[] axis = { q => q.X, q => q.Y, q => q.Z }; for (int i = 0; i < 3; i++) { Assert.AreEqual(flat.Pos.Min(axis[i]), pos.Where((v, k) => k % 3 == i).Min(), .06); Assert.AreEqual(flat.Pos.Max(axis[i]), pos.Where((v, k) => k % 3 == i).Max(), .06); }
        }

        [Test]
        public void TheWindowsAndChimneyTurnWithTheHouse()
        {
            var set = JsonUtility.FromJson<EveningSet>(Resources.Load<TextAsset>("TerraMir/evening").text);
            var eve = new Evening(set);
            var h = new Building { T = "house", Style = "stilt", I = 1, J = 1, Done = true, Prog = 1, Lvl = 1 };
            h.Rot = sites.StiltRot(1, 1, sites.Reach());
            sites.List.Add(h);
            eve.Refresh(sites, land, lands);
            // refreshWindows' instance matrices in the prototype: the hall's two, then the stilt house's, and no door pool for it
            Assert.AreEqual(4, eve.Windows.Count);
            Near(new[] { 2.4748, 1.84, 2.3406 }, eve.Windows[2], 1e-4, "stilt window 1");
            Near(new[] { 2.7479, 1.84, 1.6238 }, eve.Windows[3], 1e-4, "stilt window 2");
            Assert.AreEqual(h.Rot, eve.WinTurn[2]); Assert.AreEqual(0.0, eve.WinTurn[0]);
            Assert.AreEqual(1, eve.Doors.Count);
            var ch = new Chimneys(set, sites, land, lands);
            var src = ch.Sources();
            Assert.AreEqual(1, src.Count);
            Near(new[] { 1.7066, 2.81, 2.048 }, src[0], 1e-4, "the chimney top");
        }

        [Test]
        public void PlacingTurnsItAndTheSaveTurnsItAgain()
        {
            bay.StiltPlan = true;
            var b = sites.Place(1, 11, "bayStilt");
            Assert.IsNotNull(b);
            Assert.AreEqual("house", b.T); Assert.AreEqual("stilt", b.Style); Assert.AreEqual(1, b.Lvl);
            Assert.AreEqual(52, works.Stock.Wood, "8 wood");
            Assert.AreEqual(.25287, b.Rot, 1e-4, "addBuildingMesh: stiltShore117(b).angle");
            Assert.AreNotEqual("", sites.PlaceCheck(1, 11, "bayStilt"), "the place is taken now");
            var s = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(SaveGame.Capture(land, lands, works, sites, folk)));
            b.Rot = 0;
            Assert.IsTrue(SaveGame.Apply(s, land, lands, works, sites, folk));
            var c = sites.List.Find(x => x.T == "house" && x.I == 1 && x.J == 11);
            Assert.AreEqual("stilt", c.Style);
            Assert.AreNotEqual(0.0, c.Rot, "turned again when loaded");
            Assert.AreEqual(sites.StiltRot(1, 11, sites.Reach()), c.Rot, 1e-12);
        }
    }
}
