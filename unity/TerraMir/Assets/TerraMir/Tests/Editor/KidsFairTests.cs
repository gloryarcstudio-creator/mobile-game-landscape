// Step U674: the children's games in turn (Core/KidsFair). The game's own rule, not the page's: with Fair on many kinds are played and
// the playground decorations are used; games of several children are joined; off, the page's order stays. And a festival that
// begins while a child plays where the hall cannot be reached ends its game without an error.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class KidsFairTests
    {
        LandShape land; Construction sites; Folk folk; Kids kids;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land);
            var works = new Earthworks(land, lands, new LandSurface(land));
            sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            sites.IndexBuildings();
            folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites }; sites.Folk = folk;
            kids = new Kids(folk, land, lands, sites)
            {
                Eve = () => 0, RainNow = () => false, Rain = over => false, Leapfrog = true, RollHoops = true, PaperPlanes = true, Balls = true, PlayTag = true,
                PlayBlind = true, PlaySack = true, PlayMor = true, PlayRez = true, PlayKar = true, PlayRuc = true, PlayGus = true, PlayTel = true, PlaySht = true, PlayUdo = true,
                PlayKosh = true, PlayGrl = true, PlayVyb = true, PlayMel = true, PlayHut = true, PlayLsh = true
            };
        }

        // three houses with two children each and a sandbox, a slide and a haystack among them; how often each kind was played
        Dictionary<int, int> Play(bool fair, double seconds)
        {
            foreach (var p in new[] { (15, 13), (12, 13), (15, 16) })
                sites.List.Add(new Building { T = "house", I = p.Item1, J = p.Item2, Done = true, Prog = 1, Lvl = 3, Style = "cottage" });
            sites.IndexBuildings();
            int put = 0;
            for (int r = 2; r < 7 && put < 3; r++)
                for (int k = 0; k < 8 && put < 3; k++)
                {
                    int c = land.Idx(14 + (int)System.Math.Round(r * System.Math.Cos(k * .785)), 15 + (int)System.Math.Round(r * System.Math.Sin(k * .785)));
                    if (land.Obj[c] == 0 && land.Bld[c] == 0 && land.Heights[c] >= 2 && land.Path[c] == 0) { land.Obj[c] = (byte)(27 + put); put++; }
                }
            Assert.AreEqual(3, put);
            kids.Fair = fair;
            var n = new Dictionary<int, int>(); var t0 = new Dictionary<Kids.Kid, double>();
            for (int q = 0; q < seconds * 10; q++)
            {
                kids.Update(.1, 100 + q * .1);
                foreach (var h in kids.List)
                    if (h.St == "play" && (!t0.TryGetValue(h, out double was) || was != h.T0)) { t0[h] = h.T0; n.TryGetValue(h.Pk, out int m); n[h.Pk] = m + 1; }
            }
            return n;
        }

        [Test]
        public void EveryGameHasItsTurn()
        {
            var n = Play(true, 1500);
            Assert.GreaterOrEqual(n.Count, 15, "kinds: " + string.Join(" ", n.Select(p => p.Key + ":" + p.Value)));
            for (int k = 27; k <= 29; k++) { n.TryGetValue(k, out int m); Assert.GreaterOrEqual(m, 3, "decoration " + k); }
            Assert.Less(n.Values.Max(), n.Values.Sum() / 4, "no game takes most of the time");
        }

        [Test]
        public void OffTheOrderIsThePages()
        {
            var n = Play(false, 600); n.TryGetValue(Kids.PK_LEAP, out int leap);
            Assert.Greater(leap, n.Values.Sum() / 8, "leapfrog is asked first here");
        }

        [Test]
        public void AFestivalEndsAGameTooFarAway()
        {
            var house = new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = 2, Style = "cottage" };
            sites.List.Add(house); sites.IndexBuildings();
            kids.Update(.05, 100);
            var h = kids.List[0]; Assert.AreSame(house, h.B);
            int far = -1; for (int c = 0; c < land.N && far < 0; c++) if (land.Heights[c] >= 2 && land.Obj[c] == 0 && land.Bld[c] == 0 && folk.BfsPath(c, x => x == land.Idx(16, 15)) == null) far = c;
            Assert.GreaterOrEqual(far, 0);
            h.X = far % land.W + .5; h.Z = far / land.W + .5; h.Play = far; h.Pk = Kids.PK_HOOP; h.St = "play"; h.Pt = 20; h.T0 = 100; h.Grow = 1; h.Think = 0; h.Ok = true;
            folk.FestT = 30;
            Assert.DoesNotThrow(() => kids.Update(.05, 100.05));
            Assert.IsFalse(h.St == "play" && h.Play == far, "its game is over");
        }
    }
}
