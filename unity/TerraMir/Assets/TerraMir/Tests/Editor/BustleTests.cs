// What is heard of work, fire and brook near the view (step U846): the strokes fall with the arms, come nearer with the view and rest in between; nothing sounds far away.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BustleTests
    {
        LandShape land; Lands lands; Construction town; Folk folk; Bustle b; double cx, cz, far = 20, t; readonly List<(double at, double f, double vol)> tones = new List<(double, double, double)>(), hisses = new List<(double, double, double)>();
        [SetUp]
        public void World()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); land.ArtRevision = 455; lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works) { NowSeconds = () => 1000 };
            foreach (var q in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (q.I >= 0) town.AddStart(q.Type, q.I, q.J, q.Ruin); town.IndexBuildings(); folk = town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; folk.Spawn(5);
            cx = town.Hall.I; cz = town.Hall.J; t = 0; far = 20; tones.Clear(); hisses.Clear();
            b = new Bustle(folk, land, lands, town) { CamX = () => cx, CamZ = () => cz, CamDist = () => far, Tone = (f, dur, vol, wave, to, delay) => tones.Add((t, f, vol)), Rustle = (f, to, dur, vol, q) => hisses.Add((t, f, vol)) };
            foreach (var f in folk.People) { f.State = "idle"; f.JobKind = null; f.X = cx; f.Z = cz; }
        }
        void Run(double seconds) { for (int n = 0; n < seconds * 30; n++) b.Update(1 / 30.0, t += 1 / 30.0); }

        [Test]
        public void ABuilderIsHeardWithTheArm()
        {
            Run(20); Assert.AreEqual(0, tones.Count + hisses.Count, "nobody works"); var man = folk.People[2]; man.State = "work"; man.JobKind = "build"; Run(60); Assert.That(b.Strokes, Is.InRange(30, 58), "a stroke now and then, and rests between"); Assert.AreEqual(b.Strokes, tones.Count);
            foreach (var q in tones) { double beat = q.at * 9 + man.Ph; Assert.Less(Math.Abs(Math.Sin(beat)), .31, "the arm is down at " + q.at); } double gap = 0; for (int k = 1; k < tones.Count; k++) gap = Math.Max(gap, tones[k].at - tones[k - 1].at); Assert.Greater(gap, 4, "a rest");
            double near = tones.Max(q => q.vol); tones.Clear(); cx += 6; Run(30); Assert.Less(tones.Max(q => q.vol), near * .6, "farther off it is quieter"); cx += 9; int was = b.Strokes; Run(30); cx -= 15; far = 45; Run(30); Assert.AreEqual(was, b.Strokes, "out of hearing"); far = 20; b.Tone = null; Run(30); Assert.AreEqual(was, b.Strokes);
        }

        [Test]
        public void EveryWorkHasItsOwnSound()
        {
            var man = folk.People[0]; man.State = "work"; var first = new HashSet<string>();
            foreach (string job in new[] { "build", "chop", "mine", "farm", "saw" }) { man.JobKind = job; tones.Clear(); hisses.Clear(); Run(30); Assert.Greater(hisses.Count, 5, job); Assert.IsTrue(first.Add((int)hisses[0].f + "/" + (tones.Count > 0)), job); }
            Assert.Greater(b.Saws, 5); foreach (string job in new[] { "bake", "weave", "pick", "fish" }) { man.JobKind = job; hisses.Clear(); Run(20); Assert.AreEqual(0, hisses.Count, job + ": quiet work"); }
            foreach (var f in folk.People) { f.State = "work"; f.JobKind = "build"; f.Ph = 0; } tones.Clear(); Run(20); Assert.LessOrEqual(tones.GroupBy(q => q.at).Max(g => g.Count()), (int)Bustle.HANDS, "no more than three at once");
        }

        [Test]
        public void TheMasonAndTheCarpenterAtAnOldPlace()
        {
            var old = town.Campaign.Places = new Mysteries(town); lands.Found = true; for (int k = 1; k < lands.Open.Length; k++) lands.Open[k] = true; old.Settle(); old.Stage[3] = Mysteries.WORK; old.Ends[3] = 100000; var men = new Restorers(old); b.Men = () => men.Men; cx = old.Cell[3] % land.W + .5; cz = old.Cell[3] / land.W + .5;
            for (int n = 0; n < 1800; n++) { men.Update(1 / 30.0, t + 1 / 30.0); b.Update(1 / 30.0, t += 1 / 30.0); } Assert.Greater(b.Strokes, 40); Assert.Greater(b.Saws, 25); int was = b.Strokes + b.Saws; old.Stage[3] = Mysteries.DONE; for (int n = 0; n < 600; n++) { men.Update(1 / 30.0, t + 1 / 30.0); b.Update(1 / 30.0, t += 1 / 30.0); } Assert.AreEqual(was, b.Strokes + b.Saws, "the work is done"); Assert.AreEqual(0, b.Crackles, "the tower has no fire");
            old.Stage[0] = Mysteries.DONE; cx = old.Cell[0] % land.W + .5; cz = old.Cell[0] / land.W + .5; Run(10); Assert.Greater(b.Crackles, 20, "the bowl of the circle burns"); lands.Found = false; Run(1); was = b.Crackles; Run(10); if (!old.Open(0)) Assert.AreEqual(was, b.Crackles, "nothing is heard from under the clouds");
        }

        [Test]
        public void FireAndBrook()
        {
            var pits = new Dictionary<int, double> { [land.Idx((int)cx, (int)cz)] = 0 }; b.Pits = () => pits; Run(5); Assert.AreEqual(0, hisses.Count, "it is out"); pits[land.Idx((int)cx, (int)cz)] = 1; Run(20); Assert.That(b.Crackles, Is.InRange(60, 160)); Assert.Less(hisses.Max(q => q.vol), .035);
            cx += 20; Run(1); int was = b.Crackles; Run(10); Assert.AreEqual(was, b.Crackles); var way = new List<double[]>(); for (int k = 0; k < 40; k++) way.Add(new[] { cx + k * .1, 1.0, cz }); b.Stream = () => way; hisses.Clear(); Run(10); Assert.That(b.Ripples, Is.InRange(25, 45)); Assert.Less(hisses.Max(q => q.vol), .017);
        }
    }
}
