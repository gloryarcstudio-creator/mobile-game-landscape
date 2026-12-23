// Builders in the campaign come and go (step U701): the site is built by the clock, so one that nobody has begun goes first, a worker lent to a site
// goes back to work, and now and then somebody comes to build. Without Shifts two stand at it to the end, as on the page.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class ShiftsTests
    {
        long now; Construction town; Folk folk; double t;

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); now = 1000000; t = 0; town.NowSeconds = () => now;
            folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town, Zones = true, Shifts = true }; town.Folk = folk; folk.Spawn(5); town.Stock.Wood = 90; town.Stock.Food = 0;
            town.List.Add(new Building { T = "house", I = 1, J = 1, Lvl = 1, Done = true });   // so that the next house takes its twenty minutes
        }

        Building Site(string kind) { Assert.IsTrue(town.SuggestSpot(kind, out int i, out int j)); var b = town.Place(i, j, kind); Assert.IsNotNull(b); return b; }
        void Run(double seconds, System.Action each = null) { for (double s = 0; s < seconds; s += .1) { t += .1; if ((long)t > (long)(t - .1)) now++; folk.Update(.1, t); town.TickClocks(); each?.Invoke(); } }

        [Test]
        public void ThreeSitesAreBegunByFive([Values(true, false)] bool shifts)
        {
            folk.Shifts = shifts; var L = new[] { Site("house"), Site("house"), Site("house"), Site("house") }; Run(60);
            Assert.AreEqual(shifts ? 4 : 3, L.Count(b => b.BuildSince > 0));
        }

        [Test]
        public void TheyComeAndGo()
        {
            var b = Site("house"); int frames = 0, at = 0, most = 0; Run(600, () => { frames++; if (b.Nb > 0) at++; most = System.Math.Max(most, b.Nb); });
            Assert.IsFalse(b.Done); Assert.AreEqual(2, most); double part = at / (double)frames; Assert.Greater(part, .15, "somebody is seen at work"); Assert.Less(part, .7, "and not all the time");
            Run(700); Assert.IsTrue(b.Done, "the clock goes on all the same"); Assert.IsFalse(folk.People.Exists(f => f.JobKind == "build")); Assert.AreEqual(0, b.Nb);
        }

        // nobody is free: a worker begins the site and goes back to work
        [Test]
        public void ALentWorkerComesBack()
        {
            var hut = new Building { T = "lumber", I = 2, J = 5, Done = true }; town.List.Add(hut); foreach (var f in folk.People) f.Role = hut;
            var b = Site("house"); Run(120); Assert.Greater(b.BuildSince, 0); Assert.IsFalse(b.Done); int n = 0; Run(60, () => { if (folk.People.Exists(f => f.JobKind == "build")) n++; }); Assert.AreEqual(0, n);
        }
    }
}
