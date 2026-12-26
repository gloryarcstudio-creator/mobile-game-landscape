// What is heard under the feet (step U931): a step whenever the legs are apart, only from near by and only of those who walk; each ground has its own sound.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class FootfallsTests
    {
        LandShape land; Folk.Person man; List<Folk.Person> all; Footfalls feet; double t, far; readonly List<(double at, double f, double vol)> heard = new List<(double, double, double)>();
        [SetUp]
        public void Begin()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); land.ArtRevision = 455; land.Turf = new Turf(land).Green; man = new Folk.Person { X = 20, Z = 20 }; all = new List<Folk.Person> { man }; t = 0; far = 6; heard.Clear();
            feet = new Footfalls(land, () => all) { CamX = () => man.X, CamZ = () => man.Z, CamDist = () => far, Tone = (f, dur, vol, wave, to, delay) => { }, Rustle = (f, to, dur, vol, q) => heard.Add((t, f, vol)) };
        }
        void Walk(double seconds, double speed) { for (int n = 0; n < seconds * 30; n++) { t += 1 / 30.0; foreach (var f in all) f.X += speed / 30; feet.Update(1 / 30.0, t); } }

        [Test]
        public void AStepWhenTheLegsAreApart()
        {
            Walk(4, 0); Assert.AreEqual(0, feet.Steps, "who stands is not heard"); Walk(6, .6); Assert.That(feet.Steps, Is.InRange(18, 22)); foreach (var q in heard) Assert.Greater(Math.Abs(Math.Cos(q.at * Footfalls.BEAT + man.Ph)), .92, "at " + q.at);
            int was = feet.Steps; man.State = "work"; Walk(2, .6); man.State = "walk"; man.Swim = true; Walk(2, .6); Assert.AreEqual(was, feet.Steps); man.Swim = false; far = 30; Walk(2, .6); Assert.AreEqual(was, feet.Steps, "nothing from afar");
        }

        [Test]
        public void OnlyTheNearestOfACrowd()
        {
            for (int k = 0; k < 20; k++) all.Add(new Folk.Person { X = 20 + .1 * k, Z = 20.5, Ph = .4 * k }); Walk(3, .6); Assert.LessOrEqual(feet.Steps, (3 * Footfalls.BEAT / Math.PI + 1) * Footfalls.MOST); double near = heard.Max(q => q.vol); all.RemoveRange(1, 20); heard.Clear(); feet.CamX = () => man.X + 5; Walk(3, .6); Assert.Less(heard.Max(q => q.vol), near * .3);
        }

        [Test]
        public void TheGroundIsKnown()
        {
            double Y(int c) => land.StandY(c % land.W + .5, c / land.W + .5); Footfalls.Ground Of(int c) => feet.Under(c % land.W + .5, c / land.W + .5, Y(c)); var kinds = new Dictionary<Footfalls.Ground, int>(); for (int c = 0; c < land.N; c++) if (land.Bld[c] == 0) { var g = Of(c); kinds.TryGetValue(g, out int n); kinds[g] = n + 1; }
            foreach (var g in new[] { Footfalls.Ground.Grass, Footfalls.Ground.Sand, Footfalls.Ground.Snow, Footfalls.Ground.Rock, Footfalls.Ground.Water }) { Assert.IsTrue(kinds.TryGetValue(g, out int n), g.ToString()); Assert.Greater(n, 60, g.ToString()); }
            int at = Enumerable.Range(0, land.N).First(c => Of(c) == Footfalls.Ground.Grass && land.StairCell[c] == 0); land.Path[at] = 1; foreach (var (lane, g) in new[] { (Lanes.FLAGS, Footfalls.Ground.Stone), (Lanes.PLANKS, Footfalls.Ground.Boards), (Lanes.GRAVEL, Footfalls.Ground.Gravel), (Lanes.COBBLES, Footfalls.Ground.Stone) }) { land.Lane[at] = (byte)lane; Assert.AreEqual(g, Of(at)); }
            land.Path[at] = 0; land.StairCell[at] = 1; Assert.AreEqual(Footfalls.Ground.Boards, Of(at)); land.StairCell[at] = 0; Assert.AreEqual(Footfalls.Ground.Boards, feet.Under(at % land.W + .5, at / land.W + .5, Y(at) + .3), "a floor above the ground");
        }
    }
}
