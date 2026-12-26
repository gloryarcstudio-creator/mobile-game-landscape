using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U942: the animals of the snowy land (Core/Dweller, Core/Reindeer, Core/Ptarmigans)
    public class DwellerTests
    {
        LandShape land; Lands lands; Construction town; Folk folk; double t, cx, cz, far, eve, wet; readonly List<double> tones = new List<double>(); readonly HashSet<string> told = new HashSet<string>(); System.Random dice;

        [SetUp]
        public void World()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); land.ArtRevision = 455; lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works);
            foreach (var q in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (q.I >= 0) town.AddStart(q.Type, q.I, q.J, q.Ruin); town.IndexBuildings(); folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town };
            for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = true; t = 0; cx = 9; cz = 59; far = 14; eve = .1; wet = 0; tones.Clear(); told.Clear(); dice = new System.Random(5);
        }
        T Wire<T>(T s) where T : ResidentScene
        {
            s.Rand = dice.NextDouble; s.Eve = () => eve; s.WetK = () => wet; s.WindS = () => .4; s.CamX = () => cx; s.CamZ = () => cz; s.CamDist = () => far; s.Tone = (f, dur, vol, wave, to, delay) => tones.Add(f); s.Rustle = (f, to, dur, vol, q) => { }; s.ChronOnce = k => told.Add(k); return s;
        }
        void Run(ResidentScene s, double seconds, Action each = null) { for (int n = 0; n < seconds * 20; n++) { s.Update(.05, t += .05); each?.Invoke(); } }
        bool Snow(double x, double z) { int c = land.Idx((int)Math.Floor(x), (int)Math.Floor(z)); return land.Climate[c] == Dweller.SNOW && land.Heights[c] >= 2 && land.Obj[c] == 0 && land.Bld[c] == 0 && land.Rock[c] == 0; }

        [Test]
        public void TheLandKnowsWhereItIsSnowy()
        {
            Assert.AreEqual(Dweller.SNOW, land.Climate[land.Idx(15, 56)]); Assert.AreEqual(Dweller.SNOW, land.Climate[land.Idx(59, 10)]); Assert.AreEqual(Dweller.SAND, land.Climate[land.Idx(20, 115)]); Assert.AreEqual(Dweller.ROCK, land.Climate[land.Idx(50, 57)]); Assert.AreEqual(Dweller.JUNGLE, land.Climate[land.Idx(18, 86)]); Assert.AreEqual(0, land.Climate[land.Idx(12, 14)]);
            var old = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text)); Assert.IsNull(old.Climate, "the page's own world has no such lands");
        }

        [Test]
        public void TheHerdKeepsToTheSnow()
        {
            var s = Wire(new Reindeer(land, lands, town, folk)); Run(s, 6); Assert.AreEqual(Reindeer.N, s.Herd.Count); Assert.GreaterOrEqual(s.Homes.Count, 3); foreach (int a in s.Homes) foreach (int b in s.Homes) if (a != b) Assert.GreaterOrEqual(TerraMath.JsHypot(a % land.W - b % land.W, a / land.W - b / land.W), 13);
            double hx = s.Home % land.W + .5, hz = s.Home / land.W + .5, went = 0, low = 0; var was = s.Herd.Select(d => (d.X, d.Z)).ToArray(); int walks = 0, steps = 0, tight = 0;
            Run(s, 240, () =>
            {
                for (int k = 0; k < s.Herd.Count; k++)
                {
                    var d = s.Herd[k]; Assert.IsTrue(Snow(d.X, d.Z), "on the snow"); Assert.LessOrEqual(TerraMath.JsHypot(d.X - hx, d.Z - hz), 9); double on = TerraMath.JsHypot(d.X - was[k].X, d.Z - was[k].Z); Assert.LessOrEqual(on, .03, "no leaps"); went += on; was[k] = (d.X, d.Z); steps++; if (d.Walks) walks++;
                    for (int l = 0; l < k; l++) if (k != Reindeer.CALF && TerraMath.JsHypot(d.X - s.Herd[l].X, d.Z - s.Herd[l].Z) < .3) tight++; low = Math.Max(low, Math.Abs(d.Y - land.StandY(d.X, d.Z)));
                }
                var mom = s.Herd[1]; var calf = s.Herd[Reindeer.CALF]; Assert.Less(TerraMath.JsHypot(mom.X - calf.X, mom.Z - calf.Z), 5.5, "the calf keeps to its mother");
            });
            Assert.Greater(went / Reindeer.N, 6, "they go about"); Assert.That(walks / (double)steps, Is.InRange(.05, .6)); Assert.Greater(s.Digs, 4); Assert.Less(tight / (double)steps, .02, "seldom through one another (and then Core/Berths draws them aside)"); Assert.Less(low, LandShape.STEP * 1.6); Assert.IsTrue(told.Contains("reindeer1")); Assert.IsTrue(tones.Contains(130));
            Assert.AreEqual(Reindeer.N, s.Bodies.N); Assert.AreEqual(1, s.Bull.N); Assert.AreEqual(3, s.Cows.N); Assert.AreEqual(1, s.Calf.N); Assert.AreEqual(2 * Reindeer.N, s.Fore.N); Assert.AreEqual(2 * Reindeer.N, s.Hind.N);
        }

        [Test]
        public void ItIsAtTheHomeNearestToTheView()
        {
            var s = Wire(new Reindeer(land, lands, town, folk)); Run(s, 6); int home = s.Home; eve = .95; Run(s, 14); Assert.AreEqual(0, s.Bodies.N, "gone for the night"); eve = .1; Run(s, 6); Assert.AreEqual(Reindeer.N, s.Bodies.N); wet = .9; Run(s, 14); Assert.AreEqual(0, s.Bodies.N, "and from the rain"); wet = 0;
            cx = 59; cz = 150; Run(s, 10); Assert.AreNotEqual(home, s.Home); Assert.Greater(s.Home / land.W, 130); Assert.AreEqual(Reindeer.N, s.Bodies.N); cx = 12; cz = 14; Run(s, 14); Assert.AreEqual(0, s.Bodies.N, "none in the summer valley"); far = 60; cx = 9; cz = 59; Run(s, 6); Assert.AreEqual(0, s.Bodies.N, "too far off to be seen");
            for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = false; far = 14; var hidden = Wire(new Reindeer(land, lands, town, folk)); Run(hidden, 6); Assert.AreEqual(0, hidden.Bodies.N, "that land has not been found yet");
        }

        [Test]
        public void TheCoveyWhirsUpAndComesDownElsewhere()
        {
            var deer = Wire(new Reindeer(land, lands, town, folk)); Run(deer, 1); var s = Wire(new Ptarmigans(land, lands, town, folk) { Beside = new Dweller[] { deer } }); cx = 18; cz = 64; Run(s, 8); Assert.AreEqual(Ptarmigans.N, s.Covey.Count); foreach (int a in s.Homes) foreach (int b in deer.Homes) Assert.GreaterOrEqual(TerraMath.JsHypot(a % land.W - b % land.W, a / land.W - b / land.W), 9);
            double high = 0, near = 9; int beats = 0, down = 0;
            Run(s, 200, () =>
            {
                Assert.AreEqual(Ptarmigans.N, s.Down.N + s.Up.N); Assert.AreEqual(2 * s.Up.N, s.Wings.N); beats += s.Wings.N; for (int k = 0; k < s.Up.N; k++) high = Math.Max(high, s.Up.M[k][13]);
                foreach (var b in s.Covey) { if (b.Does == Ptarmigans.Does.Flies) continue; down++; Assert.IsTrue(Snow(b.X, b.Z)); foreach (var o in s.Covey) if (o != b && o.Does != Ptarmigans.Does.Flies) near = Math.Min(near, TerraMath.JsHypot(b.X - o.X, b.Z - o.Z)); }
            });
            Assert.That(s.Flights, Is.InRange(4, 10)); Assert.Greater(beats, 300); Assert.Greater(down, 20000); Assert.Greater(near, .10); Assert.Greater(high, land.StandY(s.Covey[0].X, s.Covey[0].Z) + .25); Assert.IsTrue(told.Contains("ptarmigan1"));
        }

        [Test]
        public void TheTeamRunsOverTheOpenSnow()
        {
            var s = Wire(new DogTeam(land, lands, town, folk)); var deer = Wire(new Reindeer(land, lands, town, folk) { Beside = new Dweller[] { s } }); s.Round = new Dweller[] { deer }; cx = 15; cz = 61; Run(s, 6); Assert.Greater(s.Homes.Count, 0, "a field wide enough"); foreach (int a in s.Homes) foreach (int b in deer.Homes) Assert.GreaterOrEqual(TerraMath.JsHypot(a % land.W - b % land.W, a / land.W - b / land.W), 7);
            double px = s.X, pz = s.Z, went = 0, fast = 0, still = 0, longest = 0; int marks = 0;
            Run(s, 240, () =>
            {
                int c = land.Idx((int)Math.Floor(s.X), (int)Math.Floor(s.Z)); Assert.AreEqual(Dweller.SNOW, land.Climate[c]); Assert.AreEqual(0, land.Obj[c] + land.Bld[c]); Assert.AreEqual(0, land.Rock[c]); double on = TerraMath.JsHypot(s.X - px, s.Z - pz); Assert.LessOrEqual(on, .075, "no leaps"); went += on; px = s.X; pz = s.Z; fast = Math.Max(fast, s.V); marks = Math.Max(marks, s.Tracks.Count);
                still = on > 1e-6 ? 0 : still + .05; longest = Math.Max(longest, still); Assert.AreEqual(DogTeam.DOGS, s.Grey.N + s.Red.N); Assert.AreEqual(DogTeam.DOGS, s.Tails.N + s.RedTails.N); Assert.AreEqual(2 * DogTeam.DOGS, s.Fore.N); Assert.AreEqual(2 * DogTeam.DOGS, s.Hind.N); Assert.AreEqual(1, s.Sled.N); Assert.AreEqual(1, s.Man.N);
            });
            Assert.Greater(went, 60); Assert.Greater(fast, 1.1); Assert.Less(longest, 22, "they rest but do not stay for good"); Assert.Greater(marks, 60); Assert.LessOrEqual(marks, DogTeam.TRACKS); Assert.IsTrue(told.Contains("dogsled1"));
        }

        [Test]
        public void TheTeamWaitsForWhoeverStandsInItsWay()
        {
            var s = Wire(new DogTeam(land, lands, town, folk)); cx = 15; cz = 61; Run(s, 6); for (int n = 0; n < 1200 && s.V < 1; n++) Run(s, .05); Assert.GreaterOrEqual(s.V, 1);
            double x = s.X + Math.Sin(s.A) * .9, z = s.Z + Math.Cos(s.A) * .9; land.Around.Tell(null, x + TerraMath.Wdx(x, z), land.StandY(x, z), z + TerraMath.Wdz(x, z), 0, 1, .1, .2); land.Around.Next(); Run(s, 3); Assert.AreEqual(0, s.V, 1e-9); Assert.Greater(TerraMath.JsHypot(s.X - x, s.Z - z), .25); double px = s.X, pz = s.Z; land.Around.Next(); Run(s, 20); Assert.Greater(TerraMath.JsHypot(s.X - px, s.Z - pz), 1, "and runs on");
        }

        [TestCase("own_rdr_body")] [TestCase("own_dsg_grey")] [TestCase("own_dsg_red")] [TestCase("own_dsg_tail")] [TestCase("own_dsg_redtail")] [TestCase("own_dsg_fore")] [TestCase("own_dsg_hind")] [TestCase("own_dsg_sled")] [TestCase("own_dsg_man")] [TestCase("own_dsg_line")] [TestCase("own_rdr_bull")] [TestCase("own_rdr_cow")] [TestCase("own_rdr_calf")] [TestCase("own_rdr_fore")] [TestCase("own_rdr_hind")] [TestCase("own_pta_bird")] [TestCase("own_pta_fly")] [TestCase("own_pta_wing")]
        public void EachModelIsWhole(string type)
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Herds.Is(type)); Assert.IsTrue(Herds.Shape(type, p, n, c, tri)); int all = p.Count / 3; Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.LessOrEqual(tri.Count / 3, 6000);
            Assert.IsTrue(p.Concat(n).All(v => !double.IsNaN(v) && !double.IsInfinity(v)) && c.All(v => v >= 0 && v <= 1) && tri.All(k => k >= 0 && k < all)); for (int k = 0; k < all; k++) Assert.AreEqual(1, n[k * 3] * n[k * 3] + n[k * 3 + 1] * n[k * 3 + 1] + n[k * 3 + 2] * n[k * 3 + 2], 1e-6); Assert.Less(p.Max(Math.Abs), type == "own_dsg_line" ? 1.01 : .75);     // the line is one long and is drawn as long as it has to be
        }
    }
}
