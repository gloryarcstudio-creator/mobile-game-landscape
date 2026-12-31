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

        // step U961: with room for one alone the calf looked for a mother who was not there
        [Test]
        public void WithoutRoomForAHerdThereIsNoneThatDay()
        {
            int n = 0; var s = Wire(new Reindeer(land, lands, town, folk)); s.Rand = () => .25; Assert.DoesNotThrow(() => Run(s, 6, () => { n = Math.Max(n, s.Bodies.N); })); Assert.AreEqual(0, n);
            s.Rand = dice.NextDouble; Run(s, 6); Assert.AreEqual(Reindeer.N, s.Bodies.N, "and when there is room they come");
        }

        [Test]
        public void ItIsAtTheHomeNearestToTheView()
        {
            var s = Wire(new Reindeer(land, lands, town, folk)); Run(s, 6); int home = s.Home; eve = .95; Run(s, 14); Assert.AreEqual(0, s.Bodies.N, "gone for the night"); eve = .1; Run(s, 6); Assert.AreEqual(Reindeer.N, s.Bodies.N); wet = .9; Run(s, 14); Assert.AreEqual(0, s.Bodies.N, "and from the rain"); wet = 0;
            cx = 59; cz = 150; Run(s, 10); Assert.AreNotEqual(home, s.Home); Assert.Greater(s.Home / land.W, 130); Assert.AreEqual(Reindeer.N, s.Bodies.N); cx = 12; cz = 14; Run(s, 14); Assert.AreEqual(0, s.Bodies.N, "none in the summer valley"); far = 60; cx = 9; cz = 59; Run(s, 6); Assert.AreEqual(0, s.Bodies.N, "too far off to be seen");
            for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = false; far = 14; var hidden = Wire(new Reindeer(land, lands, town, folk)); Run(hidden, 6); Assert.AreEqual(0, hidden.Bodies.N, "that land has not been found yet");
        }

        // the whole land is looked over only when something has changed on it (step U955)
        [Test]
        public void HomesAreLookedForAnewOnlyWhenTheLandHasChanged()
        {
            var s = Wire(new Reindeer(land, lands, town, folk)); Run(s, 6); var all = s.Homes.ToArray(); int gone = all.Last(h => h != s.Home); s.Homes.Remove(gone); far = 60;
            void Rest() { far = 60; Run(s, 6); far = 14; Run(s, 45); }                                                  // out of sight, then again in the view
            Rest(); CollectionAssert.DoesNotContain(s.Homes, gone); land.ObjVersion++; Rest(); CollectionAssert.AreEqual(all, s.Homes);
            int lost = all.First(h => h != s.Home); land.Rock[lost] = 1; Rest(); CollectionAssert.DoesNotContain(s.Homes, lost, "a home that is none any more");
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

        [Test]
        public void TheCaravanGoesInARowAndKneels()
        {
            var s = Wire(new CamelTrain(land, lands, town, folk)); cx = 34; cz = 116; Run(s, 6); Assert.Greater(s.Homes.Count, 0); foreach (int h in s.Homes) Assert.AreEqual(Dweller.SAND, land.Climate[h]);
            double px = s.X, pz = s.Z, went = 0, low = 9, high = 0; int prints = 0, lie = 0, tight = 0;
            Run(s, 420, () =>
            {
                int c = land.Idx((int)Math.Floor(s.X), (int)Math.Floor(s.Z)); Assert.AreEqual(Dweller.SAND, land.Climate[c]); Assert.AreEqual(0, land.Obj[c] + land.Bld[c] + land.Rock[c]); double on = TerraMath.JsHypot(s.X - px, s.Z - pz); Assert.LessOrEqual(on, .02, "no leaps"); went += on; px = s.X; pz = s.Z; prints = Math.Max(prints, s.Prints.Count);
                Assert.AreEqual(CamelTrain.N - 1, s.Bodies.N); Assert.AreEqual(1, s.Calf.N); Assert.AreEqual(CamelTrain.N - 1, s.Heads.N); Assert.AreEqual(2 * CamelTrain.N, s.UpFore.N); Assert.AreEqual(2 * CamelTrain.N, s.LowHind.N); Assert.AreEqual(1, s.Rug.N + s.Man.N - 1); Assert.AreEqual(2, s.Shoes.N); Assert.LessOrEqual(s.Ropes.N, 12);
                for (int k = 0; k < CamelTrain.N; k++) { Assert.That(s.Kneel[k], Is.InRange(0.0, 1.0)); if (s.Kneel[k] > 0) Assert.LessOrEqual(on, 1e-9, "who lies does not go"); } if (s.Kneel[0] >= 1) lie++;
                var a = s.Bodies.M[0]; double y = a[13] + a[5] * CamelTrain.HIP - land.StandY(s.X, s.Z); low = Math.Min(low, y); high = Math.Max(high, y); var b = s.Bodies.M[1]; double Hips(int i) => a[12 + i] - b[12 + i] + (a[4 + i] - b[4 + i]) * CamelTrain.HIP; double gap = TerraMath.JsHypot(Hips(0), Hips(2)); Assert.LessOrEqual(gap, 1.2, "one behind the other: .98 on the map, a little more or less where it is drawn"); if (gap < .55) tight++;
            });
            Assert.Less(tight, 8400 * .015, "they turn back in a wide bow, not through one another"); Assert.LessOrEqual(s.Astray, 1); Assert.Greater(went, 50); Assert.GreaterOrEqual(s.Rests, 2); Assert.Greater(lie, 100); Assert.Greater(prints, 60); Assert.LessOrEqual(prints, CamelTrain.PRINTS); Assert.Less(low, .16, "they come down to the ground"); Assert.Greater(high, .33); Assert.IsTrue(told.Contains("camel1"));
        }

        [Test]
        public void ALegReachesItsFoot()
        {
            for (int k = 0; k <= 20; k++) foreach (double z in new[] { -.08, 0, .08 })
            {
                double y = .045 + .32 * k / 20; CamelTrain.Bend(y, z, out double a, out double b); double kz = CamelTrain.UPPER * Math.Sin(a), ky = CamelTrain.UPPER * Math.Cos(a), fz = kz + CamelTrain.LOWER * Math.Sin(b), fy = ky + CamelTrain.LOWER * Math.Cos(b);
                Assert.AreEqual(z, fz, .004); Assert.AreEqual(y, fy, .006); Assert.GreaterOrEqual(kz, Math.Min(0, z) - .001, "the knee goes forward"); if (z == 0 || y > .3) Assert.Less(ky, y, "and stays over the ground");       // those who go down stand on their feet
            }
        }

        // step U945
        [Test]
        public void TheFlamingosWadeAndFly()
        {
            var s = Wire(new Flamingos(land, lands, town, folk)); cx = 34; cz = 116; s.Settle(); Assert.GreaterOrEqual(s.Homes.Count, 4); int rings = 0; s.Ripple = (x, z) => rings++; var h = s.Homes[0]; cx = h % land.W + .5; cz = h / land.W + .5; Run(s, 6); Assert.GreaterOrEqual(s.Flock.Count, Flamingos.N - 1); Assert.AreEqual(h, s.Home);
            var way = new HashSet<Flamingos.Way>(); double tight = 9, high = 0, went = 0; int steps = 0, open = 0; var was = s.Flock.Select(b => (b.X, b.Z)).ToArray(); int home = s.Home, moved = 0; var foot = new double[3];
            Run(s, 420, () =>
            {
                Assert.AreEqual(was.Length, s.Flock.Count); if (s.Home != home) { home = s.Home; moved++; cx = home % land.W + .5; cz = home / land.W + .5; } steps++; Assert.AreEqual(was.Length, s.Bodies.N + s.Flying.N); Assert.AreEqual(was.Length, s.Heads.N); Assert.AreEqual(was.Length * Flamingos.LINKS, s.Necks.N); Assert.AreEqual(2 * s.Flying.N, s.Wings.N); Assert.AreEqual(2 * was.Length, s.Shanks.N);
                for (int k = 0; k < was.Length; k++)
                {
                    var b = s.Flock[k]; way.Add(b.Way); double on = TerraMath.JsHypot(b.X - was[k].X, b.Z - was[k].Z); was[k] = (b.X, b.Z);
                    if (b.Does == Flamingos.Does.Flies) { Assert.LessOrEqual(on, .16); high = Math.Max(high, b.Y); if (b.E > .2 && b.E < .8) Assert.Greater(b.Y, Math.Max(LandShape.WATER, land.StandY(b.X, b.Z)) + .45, "over whatever is there"); continue; }
                    Assert.LessOrEqual(on, .03, "no leaps"); went += on; Assert.IsTrue(s.Wet(b.X, b.Z), "in the shallows"); if (b.Salute > 0) open++;
                    for (int l = 0; l < k; l++) if (s.Flock[l].Does != Flamingos.Does.Flies) tight = Math.Min(tight, TerraMath.JsHypot(b.X - s.Flock[l].X, b.Z - s.Flock[l].Z));
                    // the foot it stands on is on the bottom
                    double low = 9; for (int q = 0; q < 2; q++) { var m = s.Shanks.M[2 * k + q]; double fy = m[13] - m[5] * Flamingos.LOWER, down = fy - land.Below(m[12] - m[4] * Flamingos.LOWER, m[14] - m[6] * Flamingos.LOWER); if (Math.Abs(down) < Math.Abs(low)) low = down; } if (steps > 40) Assert.AreEqual(0, low, b.Go > .05 ? .06 : .02, b.Way + " " + b.Does);
                }
            });
            foreach (Flamingos.Way w in Enum.GetValues(typeof(Flamingos.Way))) Assert.IsTrue(way.Contains(w), w.ToString()); Assert.Greater(tight, .15); Assert.Greater(went, 6); Assert.GreaterOrEqual(s.Flights, 2); Assert.GreaterOrEqual(s.Marches, 2); Assert.GreaterOrEqual(s.Salutes, 2); Assert.Greater(open, 100); Assert.Greater(high, 2); Assert.Greater(rings, 30); Assert.GreaterOrEqual(moved, 1); Assert.IsTrue(told.Contains("flamingo1")); Assert.IsTrue(tones.Contains(520));
            for (int k = 0; k < 400 && s.Flock.Exists(b => b.Does == Flamingos.Does.Flies); k++) Run(s, .1); int before = s.Flights; double rx = s.Flock[0].X, rz = s.Flock[0].Z; s.Comes = (x, z, r) => TerraMath.JsHypot(x - rx, z - rz) < .1; Run(s, .1); Assert.AreEqual(before + 1, s.Flights, "off before the raft"); Assert.IsTrue(s.Flock.TrueForAll(b => b.Does == Flamingos.Does.Flies));
        }

        [Test]
        public void AFlamingosLegReachesItsFoot()
        {
            for (int k = 0; k <= 20; k++) foreach (double z in new[] { -.06, 0, .05 }) { double y = .05 + .20 * k / 20; Flamingos.Bend(y, z, out double a, out double b); double kz = Flamingos.UPPER * Math.Sin(a), ky = Flamingos.UPPER * Math.Cos(a); Assert.AreEqual(z, kz + Flamingos.LOWER * Math.Sin(b), .004); Assert.AreEqual(y, ky + Flamingos.LOWER * Math.Cos(b), .004); Assert.Less(kz * y - ky * z, 1e-9, "its joint goes back"); }
        }

        // step U946
        [Test]
        public void TheJerboasLeapAndHide()
        {
            var train = Wire(new CamelTrain(land, lands, town, folk)); train.Settle(); var s = Wire(new Jerboas(land, lands, town, folk) { Beside = new Dweller[] { train } }); s.Settle(); Assert.GreaterOrEqual(s.Homes.Count, 3); foreach (int c in s.Homes) foreach (int d in train.Homes) Assert.GreaterOrEqual(TerraMath.JsHypot(c % land.W - d % land.W, c / land.W - d / land.W), 7);
            folk.People.Clear(); var h = s.Homes[0]; double hx = h % land.W + .5, hz = h / land.W + .5; cx = hx; cz = hz; Run(s, 8); Assert.AreEqual(h, s.Home); int level = land.Heights[h], stands = 0, seen = 0, peeps = 0, tight = 0, steps = 0; var was = s.All.Select(o => (o.X, o.Z)).ToArray();
            Run(s, 240, () =>
            {
                int up = 0; steps++; for (int k = 0; k < Jerboas.N; k++)
                {
                    var o = s.All[k]; Assert.LessOrEqual(TerraMath.JsHypot(o.X - was[k].X, o.Z - was[k].Z), .12, "no leaps through the air"); was[k] = (o.X, o.Z); if (o.Does == Jerboas.Does.Hides) { Assert.AreEqual(hx, o.X, .03); continue; } up++; if (o.Does == Jerboas.Does.Stands) stands++; if (o.Does == Jerboas.Does.Peeps) peeps++;
                    Assert.LessOrEqual(TerraMath.JsHypot(o.X - hx, o.Z - hz), Jerboas.ROUND + .01); int c = land.Idx((int)Math.Floor(o.X), (int)Math.Floor(o.Z)); Assert.AreEqual(Dweller.SAND, land.Climate[c]); Assert.AreEqual(level, land.Heights[c]); Assert.AreEqual(0, land.Obj[c]); for (int l = 0; l < k; l++) if (s.All[l].Does == Jerboas.Does.Sits && o.Does == Jerboas.Does.Sits && TerraMath.JsHypot(o.X - s.All[l].X, o.Z - s.All[l].Z) < .18) tight++;
                }
                seen += up; Assert.AreEqual(up, s.Bodies.N); Assert.AreEqual(up, s.Heads.N); Assert.AreEqual(2 * up, s.Feet.N); Assert.AreEqual(up * Jerboas.LINKS, s.Tails.N); Assert.AreEqual(up, s.Brushes.N); Assert.AreEqual(1, s.Hole.N);
            });
            Assert.Greater(seen / (double)steps, 4, "nearly always out when nobody comes"); Assert.Greater(s.Leaps, 200); Assert.GreaterOrEqual(s.Pops, 1); Assert.Greater(stands, 200); Assert.AreEqual(0, s.Frights); Assert.AreEqual(0, tight); Assert.IsTrue(told.Contains("jerboa1"));
            // somebody comes: all are in the hole soon, and stay there while the guest is about
            double gx = hx + .6, gz = hz; s.KidsNear = (x, z, r) => TerraMath.JsHypot(x - gx, z - gz) < r ? 1 : 0; Run(s, 9); Assert.GreaterOrEqual(s.Frights, 1); Assert.IsTrue(tones.Contains(2350)); Assert.IsTrue(s.All.TrueForAll(o => o.Does == Jerboas.Does.Hides), "gone"); Run(s, 20); Assert.AreEqual(0, s.Bodies.N); s.KidsNear = null; Run(s, 40, () => { if (s.All.Exists(o => o.Does == Jerboas.Does.Peeps)) peeps++; }); Assert.Greater(peeps, 20, "they look out first"); Assert.GreaterOrEqual(s.Bodies.N, 4);
        }

        // step U947
        [Test]
        public void TheIbexesLeapFromLedgeToLedge()
        {
            var s = Wire(new Ibexes(land, lands, town, folk)); s.Settle(); Assert.GreaterOrEqual(s.Homes.Count, 2); var h = s.Homes[0]; double hx = h % land.W + .5, hz = h / land.W + .5; cx = hx; cz = hz; Run(s, 5); Assert.AreEqual(Ibexes.N, s.Herd.Count); Assert.AreEqual(h, s.Home);
            var was = s.Herd.Select(g => (g.X, g.Z, g.Y)).ToArray(); var does = new HashSet<Ibexes.Does>(); int up = 0, tight = 0, steps = 0; double low = 99, high = 0, far = 0, off = 0;
            Run(s, 300, () =>
            {
                steps++; Assert.AreEqual(Ibexes.N, s.Bodies.N); Assert.AreEqual(2, s.Billies.N); Assert.AreEqual(2, s.Nannies.N); Assert.AreEqual(2, s.Kids.N); Assert.AreEqual(2 * Ibexes.N, s.LowFore.N); Assert.AreEqual(2 * Ibexes.N, s.LowHind.N);
                for (int k = 0; k < Ibexes.N; k++)
                {
                    var g = s.Herd[k]; does.Add(g.Does); Assert.LessOrEqual(TerraMath.JsHypot(g.X - was[k].X, g.Z - was[k].Z), .26); was[k] = (g.X, g.Z, g.Y); int c = land.Idx((int)Math.Floor(g.X), (int)Math.Floor(g.Z)); far = Math.Max(far, TerraMath.JsHypot(g.X - hx, g.Z - hz)); double ground = land.StandY(g.X, g.Z);
                    if (g.Does == Ibexes.Does.Leaps) { up++; if (g.E > .1 && g.E < .9) Assert.Greater(g.Y, ground - .02, "over the edge, not through it"); continue; }
                    Assert.IsTrue(land.Climate[c] == Dweller.ROCK || land.Climate[c] == Dweller.SNOW && land.Region[c] == 2); Assert.AreEqual(0, land.Obj[c]); Assert.AreEqual(0, land.Bld[c]); Assert.AreEqual(0, land.Protected[c]); low = Math.Min(low, land.Heights[c]); high = Math.Max(high, land.Heights[c]); for (int l = 0; l < k; l++) if (s.Herd[l].Does != Ibexes.Does.Leaps && TerraMath.JsHypot(g.X - s.Herd[l].X, g.Z - s.Herd[l].Z) < .3) tight++;
                    // who stands has its feet on the ground
                    if (g.Does == Ibexes.Does.Stands && g.Go < .02 && g.Dip == 0 && g.T < .5) for (int q = 0; q < 2; q++) { var m = s.LowFore.M[2 * k + q]; off = Math.Max(off, Math.Abs(m[13] - m[5] * Ibexes.LOWER - land.Below(m[12] - m[4] * Ibexes.LOWER, m[14] - m[6] * Ibexes.LOWER))); }
                }
            });
            foreach (Ibexes.Does d in Enum.GetValues(typeof(Ibexes.Does))) Assert.IsTrue(does.Contains(d), d.ToString()); Assert.GreaterOrEqual(high - low, 2, "up and down the ledges"); Assert.Greater(s.Leaps, 40); Assert.Greater(s.Ups, 10); Assert.LessOrEqual(far, Ibexes.ROUND + .6); Assert.Less(tight / (double)steps, .02); Assert.Less(off, .06); Assert.GreaterOrEqual(s.Fights, 1); Assert.GreaterOrEqual(s.Clashes, 2); Assert.IsTrue(told.Contains("ibex1")); Assert.IsTrue(tones.Contains(760)); Assert.IsTrue(tones.Contains(560));
        }

        [Test]
        public void AnIbexLegBendsItsOwnWay()
        {
            foreach (bool hind in new[] { false, true }) for (int k = 0; k <= 20; k++) foreach (double z in new[] { -.07, 0, .06 }) { double y = .06 + .11 * k / 20; Ibexes.Bend(y, z, hind, out double a, out double b); double kz = Ibexes.UPPER * Math.Sin(a), ky = Ibexes.UPPER * Math.Cos(a); Assert.AreEqual(z, kz + Ibexes.LOWER * Math.Sin(b), .004); Assert.AreEqual(y, ky + Ibexes.LOWER * Math.Cos(b), .004); double side = kz * y - ky * z; if (hind) Assert.Less(side, 1e-9); else Assert.Greater(side, -1e-9); }
        }

        // step U948
        [Test]
        public void TheMarmotsWhistleAndHide()
        {
            var ibexes = new Ibexes(land, lands, town, folk); ibexes.Settle(); var s = Wire(new Marmots(land, lands, town, folk) { Beside = new Dweller[] { ibexes } }); s.Settle(); Assert.GreaterOrEqual(s.Homes.Count, 3); var h = s.Homes[0]; double hx = h % land.W + .5, hz = h / land.W + .5; cx = hx; cz = hz; Run(s, 8);
            Assert.AreEqual(Marmots.N, s.All.Count); Assert.GreaterOrEqual(s.Holes.Count, 2); Assert.IsTrue(s.Boulder); var does = new HashSet<Marmots.Does>(); var was = s.All.Select(o => (o.X, o.Z)).ToArray(); double far = 0, deep = 0; int empty = 0, basks = 0, on = 0;
            Run(s, 260, () =>
            {
                int shown = s.All.Count(o => o.Does != Marmots.Does.Hides); Assert.AreEqual(shown, s.Bodies.N); Assert.AreEqual(shown, s.Heads.N); Assert.AreEqual(2 * shown, s.Arms.N); Assert.AreEqual(2 * shown, s.Legs.N); Assert.AreEqual(shown, s.Tails.N); Assert.AreEqual(s.Holes.Count, s.Mouths.N); Assert.AreEqual(1, s.Stone.N); if (shown == 0) empty++; on = Math.Max(on, s.All.Count(o => o.High)); if (s.All.Exists(o => o.Does == Marmots.Does.Basks)) basks++;
                for (int k = 0; k < Marmots.N; k++)
                {
                    var o = s.All[k]; bool came = o.Does == Marmots.Does.Peeps && does.Contains(Marmots.Does.Peeps); does.Add(o.Does); if (o.Does != Marmots.Does.Peeps && o.Does != Marmots.Does.Hides) Assert.LessOrEqual(TerraMath.JsHypot(o.X - was[k].X, o.Z - was[k].Z), .16, o.Does.ToString()); was[k] = (o.X, o.Z); far = Math.Max(far, TerraMath.JsHypot(o.X - hx, o.Z - hz));
                    int c = land.Idx((int)Math.Floor(o.X), (int)Math.Floor(o.Z)); Assert.AreEqual(Dweller.ROCK, land.Climate[c]); Assert.AreEqual(land.Heights[h], land.Heights[c]); Assert.Less(Math.Abs(land.StandY(o.X, o.Z) - land.StandY(hx, hz)), .16, "on the level"); if (o.Does == Marmots.Does.Goes || o.Does == Marmots.Does.Grazes) deep = Math.Max(deep, Marmots.BOULDER - TerraMath.JsHypot(o.X - s.Bx, o.Z - s.Bz));
                }
            });
            foreach (Marmots.Does d in Enum.GetValues(typeof(Marmots.Does))) Assert.IsTrue(does.Contains(d), d.ToString()); Assert.LessOrEqual(far, Marmots.ROUND + .3); Assert.Less(deep, .03, "round the stone, not through it"); Assert.AreEqual(1, on); Assert.Greater(basks, 40); Assert.GreaterOrEqual(s.Whistles, 3); Assert.Greater(empty, 30, "all are gone after the whistle"); Assert.GreaterOrEqual(s.Bouts, 2); Assert.GreaterOrEqual(s.Dived, 10); Assert.IsTrue(told.Contains("marmot0")); Assert.IsTrue(told.Contains("marmot1")); Assert.IsTrue(tones.Contains(2300));
        }

        // step U949
        // step U951
        [Test]
        public void TheMorphosComeToTheFruit()
        {
            var s = Wire(new Morphos(land, lands, town, folk)); s.Settle(); Assert.GreaterOrEqual(s.Homes.Count, 5); Assert.IsTrue(s.Homes.Exists(h => land.Region[h] == 1), "one is on the land that opens first"); foreach (int h in s.Homes) { Assert.AreEqual(Dweller.JUNGLE, land.Climate[h]); Assert.GreaterOrEqual(land.Heights[h], 3); Assert.AreNotEqual(Flora.T_TREE, land.Obj[h + land.W]); }
            var home = s.Homes[0]; cx = home % land.W + .5; cz = home / land.W + .5; Run(s, 5); Assert.AreEqual(Morphos.N, s.All.Count); Assert.AreEqual(home, s.Home); var was = s.All.Select(q => (q.X, y: q.Y + q.Bob, q.Z)).ToArray(); int sits = 0, steps = 0, folded = 0, open = 0; double far = 0;
            Run(s, 240, () =>
            {
                steps++; Assert.AreEqual(Morphos.N, s.Bodies.N); Assert.AreEqual(Morphos.N, s.Rights.N); Assert.AreEqual(Morphos.N, s.Lefts.N); Assert.AreEqual(1, s.Fruit.N); int now = 0; var seats = new HashSet<int>();
                foreach (var q in s.All)
                {
                    var w = was[q.K]; Assert.LessOrEqual(Math.Sqrt((q.X - w.X) * (q.X - w.X) + (q.Y + q.Bob - w.y) * (q.Y + q.Bob - w.y) + (q.Z - w.Z) * (q.Z - w.Z)), .12); was[q.K] = (q.X, q.Y + q.Bob, q.Z); Assert.Greater(q.Y, land.StandY(q.X, q.Z) - .02, "over the ground"); far = Math.Max(far, TerraMath.JsHypot(q.X - cx, q.Z - cz));
                    if (q.Seat >= 0) Assert.IsTrue(seats.Add(q.Seat), "each has its own place"); if (q.Does != Morphos.Does.Sits) continue; now++; if (q.Wing > 1.3) folded++; if (q.Wing < .4) open++;
                }
                Assert.LessOrEqual(now, Morphos.MOST); sits += now;
            });
            Assert.Greater(s.Landings, 15); Assert.Greater(s.Opens, 10); Assert.Greater(folded, 3 * open); Assert.Greater(open, 60); Assert.Greater(sits / (double)steps, 1.2); Assert.Less(far, Morphos.ROUND + .8); Assert.IsTrue(told.Contains("morpho1"));
        }

        [Test]
        public void TheMorphosGoUpWhenSomebodyComes()
        {
            var s = Wire(new Morphos(land, lands, town, folk)); s.Settle(); var home = s.Homes[0]; cx = home % land.W + .5; cz = home / land.W + .5; for (int n = 0; n < 60 && s.All.Count(q => q.Does == Morphos.Does.Sits) < 2; n++) Run(s, 1); Assert.GreaterOrEqual(s.All.Count(q => q.Does == Morphos.Does.Sits), 2);
            bool here = true; s.KidsNear = (x, z, r) => here ? 1 : 0; Run(s, 1.2); Assert.AreEqual(1, s.Frights); Assert.AreEqual(0, s.All.Count(q => q.Does != Morphos.Does.Flies)); Run(s, 4); Assert.AreEqual(0, s.All.Count(q => q.Does == Morphos.Does.Sits)); here = false; Run(s, 40); Assert.Greater(s.All.Count(q => q.Does != Morphos.Does.Flies), 0, "they come back");
            eve = .9; Run(s, 12); Assert.AreEqual(0, s.Bodies.N, "asleep in the evening");
        }

        [Test]
        public void TheBirdIslandBelongsToItsBirds()
        {
            var climbers = Wire(new Climbers(land, lands, town, folk)); var ibexes = new Ibexes(land, lands, town, folk) { Guests = climbers }; var marmots = new Marmots(land, lands, town, folk) { Beside = new Dweller[] { ibexes } }; climbers.Settle(); ibexes.Settle(); marmots.Settle();
            foreach (var d in new Dweller[] { climbers, ibexes, marmots }) { Assert.GreaterOrEqual(d.Homes.Count, 2); foreach (int h in d.Homes) Assert.AreNotEqual(6, land.Region[h]); }
            Assert.IsTrue(climbers.Homes.Exists(h => land.Region[h] == 2 && land.Heights[h] >= 7), "somebody climbs the Mountain"); foreach (int h in climbers.Homes) Assert.IsTrue(climbers.Theirs(h)); foreach (int h in ibexes.Homes) Assert.IsFalse(climbers.Theirs(h));
        }

        [Test]
        public void TheGoatsLeaveTheWayToTheClimbers()
        {
            var climbers = Wire(new Climbers(land, lands, town, folk)); climbers.Settle(); int top = climbers.Homes.Find(h => land.Region[h] == 2); cx = top % land.W + .5; cz = top / land.W + .5; var goats = Wire(new Ibexes(land, lands, town, folk) { Guests = climbers }); Run(climbers, 5); double near = 9; int shared = 0;
            Run(goats, 240, () => { climbers.Update(.05, t); foreach (var g in goats.Herd) { if (g.Does < Ibexes.Does.Walks && climbers.Theirs(land.Idx((int)Math.Floor(g.X), (int)Math.Floor(g.Z)))) shared++; foreach (var o in climbers.Team) near = Math.Min(near, TerraMath.JsHypot(g.X + TerraMath.Wdx(g.X, g.Z) - o.X, g.Z + TerraMath.Wdz(g.X, g.Z) - o.Z)); } });
            Assert.AreEqual(Ibexes.N, goats.Herd.Count); Assert.AreEqual(2, climbers.Team.Count); Assert.AreEqual(0, shared); Assert.Greater(near, .25); Assert.Greater(goats.Leaps, 10); Assert.GreaterOrEqual(climbers.Tops, 1);
        }

        [Test]
        public void TheClimbersGoUpAndComeDown()
        {
            var s = Wire(new Climbers(land, lands, town, folk)); s.Settle(); Assert.GreaterOrEqual(s.Homes.Count, 2); var h = s.Homes[0]; cx = h % land.W + .5; cz = h / land.W + .5; Run(s, 4); Assert.AreEqual(2, s.Team.Count); Assert.GreaterOrEqual(s.Walls, Climbers.FEWEST);
            for (int k = 1; k < s.Stops.Count; k++) Assert.Greater(s.Stops[k], s.Stops[k - 1]); var was = s.Team.Select(o => (o.X, o.Y, o.Z)).ToArray(); int held = 0, climbed = 0, both = 0, waved = 0, flag = 0, starts = 0, before = s.First; double low = 99, high = 0, off = 0, apart = 9, stretch = 0;
            Run(s, 420, () =>
            {
                Assert.AreEqual(1, s.Leads.N); Assert.AreEqual(1, s.Mates.N); Assert.AreEqual(4, s.Hands.N); Assert.AreEqual(4, s.Boots.N); Assert.AreEqual(Climbers.ROPE, s.Rope.N); flag += s.Flags.N; if (s.First != before) { before = s.First; starts++; }
                int up = 0; for (int k = 0; k < 2; k++)
                {
                    var o = s.Team[k]; Assert.LessOrEqual(Math.Sqrt((o.X - was[k].X) * (o.X - was[k].X) + (o.Y - was[k].Y) * (o.Y - was[k].Y) + (o.Z - was[k].Z) * (o.Z - was[k].Z)), .035); was[k] = (o.X, o.Y, o.Z); if (o.Holds) held++; if (o.Waves) waved++; if (o.Hard > .6 && o.Does == Climbers.Does.Goes) { up++; climbed++; Assert.IsTrue(s.Team[1 - k].Holds, "the other one holds the rope"); } low = Math.Min(low, o.Y); high = Math.Max(high, o.Y);
                    // a boot on the ground is neither in it nor over it
                    for (int l = 0; l < 2; l++) { var m = s.Boots.M[2 * k + l]; double y = m[13] - Climbers.ANKLE - land.Below(m[12], m[14]); if (o.Go < .02) off = Math.Max(off, Math.Abs(y)); Assert.Greater(y, -.09); double rock = 0; for (int q = 0; q < 4; q++) rock = Math.Max(rock, land.Below(m[12] + (q == 0 ? .04 : q == 1 ? -.04 : 0), m[14] + (q == 2 ? .04 : q == 3 ? -.04 : 0))); Assert.Less(m[13] - Climbers.ANKLE - rock, .06, "on a wall the rock right before it counts"); }
                }
                if (up == 2) both++; apart = Math.Min(apart, TerraMath.JsHypot(s.Team[0].X - s.Team[1].X, s.Team[0].Z - s.Team[1].Z) + Math.Abs(s.Team[0].Y - s.Team[1].Y)); for (int k = 0; k < Climbers.ROPE; k++) { var m = s.Rope.M[k]; stretch = Math.Max(stretch, Math.Sqrt(m[4] * m[4] + m[5] * m[5] + m[6] * m[6])); }
            });
            Assert.GreaterOrEqual(s.Tops, 1); Assert.GreaterOrEqual(starts, 1, "down again, and they change places"); Assert.AreEqual(0, both); Assert.Greater(climbed, 200); Assert.Greater(held, climbed); Assert.Greater(waved, 60); Assert.Greater(flag, 100); Assert.GreaterOrEqual(high - low, .6 * Climbers.FEWEST - .1); Assert.Less(off, .05); Assert.Greater(apart, .12); Assert.Less(stretch, .4); Assert.IsTrue(told.Contains("climb1")); Assert.IsTrue(tones.Contains(988));
        }

        [Test]
        public void AClimbersLimbReachesItsHold()
        {
            double[] a = { .1, .3, .2 }, e = new double[3]; foreach (double far in new[] { .04, .08, .11 }) for (int k = 0; k < 12; k++) { double w = k * Math.PI / 6; var b = new[] { a[0] + far * Math.Sin(w), a[1] - far * .3, a[2] + far * Math.Cos(w) }; var to = (double[])b.Clone(); Climbers.Bend(a, b, .062, .062, 0, 1, .2, e); double D(double[] p, double[] q) => Math.Sqrt((p[0] - q[0]) * (p[0] - q[0]) + (p[1] - q[1]) * (p[1] - q[1]) + (p[2] - q[2]) * (p[2] - q[2])); Assert.AreEqual(.062, D(a, e), 1e-6); Assert.AreEqual(.062, D(e, b), 1e-6); Assert.Less(D(b, to), .006); Assert.Greater(e[1], (a[1] + b[1]) / 2 - 1e-6); }
        }

        // step U952: nobody of the warm meadows on the snow, nobody of the woods in the sands
        // Step U1165: the drawn coast is smooth and cuts the corners of the cells off; jerboas hopped there half a cell under the sea
        [Test]
        public void NobodyWalksOnTheBottomOfTheSea()
        {
            int corners = 0; for (int c = 0; c < land.N; c++) if (land.Heights[c] >= 2 && !land.Drowned(c)) foreach (double x in new[] { .02, .98 }) foreach (double z in new[] { .02, .98 }) if (land.Drowned(c % land.W + x, c / land.W + z))
                { corners++; Assert.IsFalse(land.DryWay(c % land.W + .5, c / land.W + .5, c % land.W + x, c / land.W + z)); }
            for (int k = 0; k < 60000; k++) { double x = dice.NextDouble() * land.W, z = dice.NextDouble() * land.H; Assert.AreEqual(land.StandY(x, z) < LandShape.WATER - LandShape.WADE, land.Drowned(x, z), "at " + x + " " + z); }
            Assert.Greater(corners, 40); Assert.IsTrue(land.DryWay(9.5, 59.5, 10.5, 59.5)); int seen = 0;
            void Dry(double x, double z) { seen++; Assert.IsFalse(land.Drowned(x, z), "at " + x + " " + z); }
            void At(Dweller s, double seconds, Action look) { s.Settle(); foreach (int h in s.Homes.ToArray()) { cx = h % land.W + .5; cz = h / land.W + .5; Run(s, seconds, look); } Assert.Greater(seen, 1000); seen = 0; }
            var train = Wire(new CamelTrain(land, lands, town, folk)); train.Settle(); var j = Wire(new Jerboas(land, lands, town, folk) { Beside = new Dweller[] { train } }); At(j, 30, () => { foreach (var o in j.All) if (o.Does != Jerboas.Does.Hides) Dry(o.X, o.Z); });
            var r = Wire(new Reindeer(land, lands, town, folk)); At(r, 30, () => { foreach (var o in r.Herd) Dry(o.X, o.Z); });
            var p = Wire(new Ptarmigans(land, lands, town, folk) { Beside = new Dweller[] { r } }); At(p, 30, () => { foreach (var o in p.Covey) if (o.Does != Ptarmigans.Does.Flies) Dry(o.X, o.Z); });
        }

        [Test]
        public void EveryoneKeepsToTheLandThatSuitsThem()
        {
            var bear = new Bear(land, lands); var ants = new Anthills(land, lands, town, folk, bear); int hills = 0, dens = 0; for (int c = 0; c < land.N; c++) { if (ants.Cell(c)) { hills++; Assert.That(land.Climate[c], Is.Not.EqualTo(Dweller.SNOW).And.Not.EqualTo(Dweller.SAND)); } if (bear.Cell(c)) { dens++; Assert.That(land.Climate[c], Is.Not.EqualTo(Dweller.SAND).And.Not.EqualTo(2), "a brown bear beside the giraffes"); } }
            Assert.Greater(hills, 30); Assert.Greater(dens, 200); Assert.IsTrue(Enumerable.Range(0, land.N).Any(c => bear.Cell(c) && land.Cold(c)), "the snow is no trouble to a bear");
            var old = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text)); Assert.IsFalse(Enumerable.Range(0, old.N).Any(c => old.Cold(c) || old.Hot(c) || old.Warm(c)), "the page's own world has no such lands");
        }

        [Test]
        public void AHareIsWhiteOnTheSnow()
        {
            var s = new Hares(land, lands, folk) { Rand = dice.NextDouble }; int snow = 0, green = 0, turned = 0;
            for (int n = 0; n < 20 * 600; n++)
            {
                s.Update(.05, t += .05);
                foreach (var h in s.List) if (h.Ok) { Assert.That(h.White, Is.InRange(0.0, 1.0)); bool cold = land.Cold((int)Math.Floor(h.X), (int)Math.Floor(h.Z)); if (h.White == 1 && cold) snow++; else if (h.White == 0 && !cold) green++; else turned++; }
            }
            Assert.Greater(snow, 500); Assert.Greater(green, 500); Assert.Less(turned, (snow + green) * .2, "a coat turns slowly, and hares seldom leave their land");
        }

        [TestCase("own_cat_curl")] [TestCase("own_cat_doze")] [TestCase("own_cat_wake")] [TestCase("own_lantern")] [TestCase("own_frg_he")] [TestCase("own_frg_show")] [TestCase("own_frg_head")] [TestCase("own_frg_pouch")] [TestCase("own_frg_right")] [TestCase("own_frg_left")] [TestCase("own_frg_she")] [TestCase("own_frg_fly")] [TestCase("own_rdr_body")] [TestCase("own_mph_body")] [TestCase("own_mph_right")] [TestCase("own_mph_left")] [TestCase("own_mph_fruit")] [TestCase("own_clm_lead")] [TestCase("own_clm_mate")] [TestCase("own_clm_leadhead")] [TestCase("own_clm_matehead")] [TestCase("own_clm_uparm")] [TestCase("own_clm_forearm")] [TestCase("own_clm_hand")] [TestCase("own_clm_thigh")] [TestCase("own_clm_shin")] [TestCase("own_clm_boot")] [TestCase("own_clm_rope")] [TestCase("own_clm_flag")] [TestCase("own_mrm_body")] [TestCase("own_mrm_head")] [TestCase("own_mrm_arm")] [TestCase("own_mrm_leg")] [TestCase("own_mrm_tail")] [TestCase("own_mrm_hole")] [TestCase("own_mrm_stone")] [TestCase("own_ibx_body")] [TestCase("own_ibx_billy")] [TestCase("own_ibx_nanny")] [TestCase("own_ibx_kid")] [TestCase("own_ibx_upfore")] [TestCase("own_ibx_lowfore")] [TestCase("own_ibx_uphind")] [TestCase("own_ibx_lowhind")] [TestCase("own_jrb_body")] [TestCase("own_jrb_head")] [TestCase("own_jrb_haunch")] [TestCase("own_jrb_shin")] [TestCase("own_jrb_foot")] [TestCase("own_jrb_tail")] [TestCase("own_jrb_brush")] [TestCase("own_jrb_hole")] [TestCase("own_flm_body")] [TestCase("own_flm_fly")] [TestCase("own_flm_neck")] [TestCase("own_flm_head")] [TestCase("own_flm_thigh")] [TestCase("own_flm_shank")] [TestCase("own_flm_wing")] [TestCase("own_flm_hand")] [TestCase("own_cml_body")] [TestCase("own_cml_calf")] [TestCase("own_cml_head")] [TestCase("own_cml_calfhead")] [TestCase("own_cml_upfore")] [TestCase("own_cml_lowfore")] [TestCase("own_cml_uphind")] [TestCase("own_cml_lowhind")] [TestCase("own_cml_rug")] [TestCase("own_cml_packs")] [TestCase("own_cml_jars")] [TestCase("own_cml_man")] [TestCase("own_cml_shoe")] [TestCase("own_cml_print")] [TestCase("own_dsg_grey")] [TestCase("own_dsg_red")] [TestCase("own_dsg_tail")] [TestCase("own_dsg_redtail")] [TestCase("own_dsg_fore")] [TestCase("own_dsg_hind")] [TestCase("own_dsg_sled")] [TestCase("own_dsg_man")] [TestCase("own_dsg_line")] [TestCase("own_rdr_bull")] [TestCase("own_rdr_cow")] [TestCase("own_rdr_calf")] [TestCase("own_rdr_fore")] [TestCase("own_rdr_hind")] [TestCase("own_pta_bird")] [TestCase("own_pta_fly")] [TestCase("own_pta_wing")]
        public void EachModelIsWhole(string type)
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Herds.Is(type)); Assert.IsTrue(Herds.Shape(type, p, n, c, tri)); int all = p.Count / 3; Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.LessOrEqual(tri.Count / 3, type.EndsWith("_man") ? 8600 : type.StartsWith("own_cml_") || type.StartsWith("own_rdr_") ? 8000 : 6000);
            Assert.IsTrue(p.Concat(n).All(v => !double.IsNaN(v) && !double.IsInfinity(v)) && c.All(v => v >= 0 && v <= 1) && tri.All(k => k >= 0 && k < all)); for (int k = 0; k < all; k++) Assert.AreEqual(1, n[k * 3] * n[k * 3] + n[k * 3 + 1] * n[k * 3 + 1] + n[k * 3 + 2] * n[k * 3 + 2], 1e-6); Assert.Less(p.Max(Math.Abs), type == "own_dsg_line" || type == "own_clm_rope" || type == "own_flm_neck" || type == "own_jrb_tail" || type == "own_jrb_brush" ? 1.03 : .75);     // the line, the links of a neck and a tail are one long and are drawn as long as it has to be
        }
    }
}
