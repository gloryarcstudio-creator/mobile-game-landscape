// Step U884: with a full store the gatherers rest, but those whose collection of finds still lacks something go out now and then to look for it
// alone. On the page (without Shifts) they only rest, and the pieces they bring could never be found any more.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class SeekersTests
    {
        LandShape land; Construction town; Folk folk; Journal jr; Doings says; double t;

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); t = 0;
            folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town, Zones = true, Shifts = true }; town.Folk = folk; folk.Spawn(3); jr = new Journal(land, lands, works, town, folk); folk.Journal = jr;
            says = new Doings(land, town, folk, null); town.Stock.Wood = town.Stock.Food = town.Stock.Stone = 500;
        }

        // a workplace on free ground in reach of the hall, with everybody at work there
        Building Crew(string kind) { Assert.IsTrue(town.SuggestSpot(kind, out int i, out int j), kind); var b = new Building { T = kind, I = i, J = j, Lvl = 1, Done = true, Prog = 1 }; town.List.Add(b); town.IndexBuildings(); foreach (var f in folk.People) f.Role = b; town.Stock.Wood = town.Stock.Food = town.Stock.Stone = 500; return b; }
        void Run(double seconds, System.Action each = null) { for (double s = 0; s < seconds; s += .1) { t += .1; folk.Update(.1, t); each?.Invoke(); } }

        [Test]
        public void AFullStoreDoesNotEndACollection([Values("fisher", "lumber", "quarry")] string kind)
        {
            Crew(kind); int s = Folk.FindsOf(kind), trees = land.Obj.Count(o => o == Flora.T_TREE), out_ = 0, frames = 0; bool said = false;
            Run(900, () => { frames++; foreach (var f in folk.People) { if (f.JobKind != null) { out_++; said |= says.Now(f).Contains("для коллекции"); } Assert.IsNull(f.CarryR, "nothing goes to a full store"); } });
            Assert.GreaterOrEqual(land.Obj.Count(o => o == Flora.T_TREE), trees, "the trees stay"); Assert.LessOrEqual(town.Stock.Get(Folk.RES_OF[kind]) - (jr.Finds[s] == 15 ? Journal.FINDS[s].RN : 0), 500);
            Assert.IsTrue(said); Assert.Greater(jr.FindCount(s), 0); Assert.Less(out_ / (3.0 * frames), .8, "most of the time they still rest");
            jr.Finds[s] = 15; Run(60); int busy = 0; Run(60, () => busy += folk.People.Count(f => f.JobKind != null)); Assert.AreEqual(0, busy, "nothing more to look for");
        }

        [Test]
        public void OnThePageTheyRest() { Crew("fisher"); folk.Shifts = false; int busy = 0; Run(120, () => busy += folk.People.Count(f => f.JobKind != null)); Assert.AreEqual(0, busy); Assert.AreEqual(0, jr.FindsN()); }

        [Test]
        public void ThoseWithoutAFindRestAsBefore() { foreach (string kind in new[] { "farm", "gather", "sawmill", "bakery" }) { Assert.AreEqual(-1, Folk.FindsOf(kind)); Assert.IsFalse(folk.Seeks(kind), kind); } }
    }
}
