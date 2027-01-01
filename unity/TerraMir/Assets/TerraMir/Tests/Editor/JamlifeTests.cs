// Step U1265: cooking jam with a neighbour (Core/Jamming, Core/Jamlife, Core/Jamsurface, Core/Jamware).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class JamlifeTests
    {
        const double DT = .05;
        static bool Runs(Jamming j, double seconds, Func<bool> till, Action each = null) { for (double t = 0; t < seconds; t += DT) { if (till()) return true; each?.Invoke(); j.Update(DT); } return till(); }
        static void Sweetened(Jamming j) { Assert.IsTrue(j.Pour()); Assert.IsFalse(j.Pour(), "only once"); Assert.IsTrue(Runs(j, 6, () => j.St == "sugar"), "the berries are in the pan"); int n = 0; Assert.IsTrue(Runs(j, 9, () => j.St == "cook", () => { if (j.Scoop()) n++; }), "the sugar is in"); Assert.AreEqual(Jamming.SCOOPS, n); Assert.AreEqual(Jamming.SCOOPS, j.Scoops); }
        static Action Stirring(Jamming j, double quick = 3.4) { double a = 0; return () => { a += DT * quick; j.Stir(.56 * Math.Cos(a), .56 * Math.Sin(a)); }; }

        [Test]
        public void EveryJamGoesFromTheBasketToThreeJars()
        {
            var dice = new System.Random(5); for (int kind = 0; kind < Jamming.KINDS; kind++)
            {
                var j = new Jamming(kind, dice.NextDouble); string what = Jamming.NAMES[kind]; int splashes = 0, ready = 0, filled = 0, foamy = 0; j.Splash = x => splashes++; j.Ready = () => ready++; j.Filled = k => filled++; Assert.AreEqual(Jamming.BERRIES, j.All.Count); Assert.IsFalse(j.Scoop(), "the berries come first"); Assert.IsFalse(j.Fill(0)); Assert.AreEqual(-1, j.Cover(0)); Sweetened(j); Assert.AreEqual(Jamming.BERRIES, splashes, what);
                var light = j.Jam; var stir = Stirring(j); double began = 0; Assert.IsTrue(Runs(j, 60, () => j.St == "drop", () =>
                {
                    stir(); began += DT; foreach (var b in j.All) { Assert.LessOrEqual(Math.Sqrt(b.X * b.X + b.Z * b.Z), 1, "in the pan"); Assert.IsFalse(double.IsNaN(b.X)); } foamy = Math.Max(foamy, j.Foams.Count(f => f.St == 0)); for (int k = 0; k < j.Foams.Count; k++) if (j.Foams[k].Size > .12 && j.Skim(k)) Assert.IsFalse(j.Skim(k), "it is gone already");
                }), what + " is done"); Assert.That(began, Is.InRange(20, 40), what); Assert.Greater(foamy, 0); Assert.Greater(j.Skimmed, 2); Assert.LessOrEqual(j.Foams.Count, Jamming.MOST); Assert.AreEqual(0, j.Ups, "who stirs has nothing climb up"); var dark = j.Jam; Assert.Less(dark.Sum(), light.Sum(), "it gets darker"); Assert.Less(j.Girth(j.All[0]), j.All[0].R);
                Assert.IsTrue(Runs(j, 4, () => j.St == "fill")); double full = j.Level; for (int k = 0; k < Jamming.JARS; k++) { Assert.IsTrue(j.Fill(k)); int own = k; Assert.IsTrue(Runs(j, 4, () => j.Jars[own] >= 1)); Assert.IsFalse(j.Fill(k), "it is full"); } Assert.AreEqual(Jamming.JARS, filled); Assert.Less(j.Level, full, "there is less in the pan now"); Assert.IsTrue(Runs(j, 1, () => j.St == "cloth"));
                for (int k = 0; k < Jamming.JARS; k++) Assert.AreEqual(k, j.Cover((k + kind) % Jamming.CLOTHS)); Assert.AreEqual(-1, j.Cover(1), "there is no fourth jar"); Assert.IsTrue(Runs(j, 3, () => j.St == "done")); Assert.AreEqual(1, ready); Assert.IsFalse(string.IsNullOrEmpty(j.Tells()));
            }
        }

        [Test]
        public void WhoStirsIsQuickerAndNothingIsSpoiltByWaiting()
        {
            var dice = new System.Random(7); double[] took = new double[2]; for (int way = 0; way < 2; way++) { var j = new Jamming(Jamming.KINDS - 1, dice.NextDouble); Sweetened(j); int climbs = 0; j.Climbs = () => climbs++; var stir = Stirring(j); Assert.IsTrue(Runs(j, 200, () => j.St == "drop", () => { took[way] += DT; if (way == 0) stir(); else Assert.That(j.Level, Is.LessThan(1)); })); if (way == 1) Assert.Greater(climbs, 0, "it climbs up to the rim and stays there"); } Assert.Greater(took[1], took[0] * 2); Assert.Less(took[1], 150);
            var p = new Jamming(0, dice.NextDouble); Sweetened(p); var s = Stirring(p); Runs(p, 12, () => false, s); p.Leave(); Assert.Greater(p.Spin, .5, "it goes the way of the spoon"); Runs(p, 9, () => false); Assert.Less(p.Stirs, .1); Assert.Greater(p.Rise, .3); double up = p.Rise; Runs(p, 3, () => false, s); Assert.Less(p.Rise, up, "stirring brings it down"); var back = Stirring(p, -3.4); Runs(p, 5, () => false, back); Assert.Less(p.Spin, -.5, "and the other way round");
        }

        [Test]
        public void TheSpoonPushesTheBerriesAndStaysInThePan()
        {
            var dice = new System.Random(11); var j = new Jamming(0, dice.NextDouble); Sweetened(j); j.Stir(9, 0); Runs(j, 1, () => false); Assert.LessOrEqual(Math.Sqrt(j.Sx * j.Sx + j.Sz * j.Sz), 1); var stir = Stirring(j); Runs(j, 10, () => false, stir); foreach (var b in j.All) Assert.Greater(Math.Sqrt(Math.Pow(b.X - j.Sx, 2) + Math.Pow(b.Z - j.Sz, 2)), Jamming.WIDE * .7, "no berry in the spoon");
            int inside = 0; for (int a = 0; a < j.All.Count; a++) for (int b = 0; b < a; b++) if (Math.Sqrt(Math.Pow(j.All[a].X - j.All[b].X, 2) + Math.Pow(j.All[a].Z - j.All[b].Z, 2)) < (j.All[a].R + j.All[b].R) * .6) inside++; Assert.LessOrEqual(inside, 2, "berries lie side by side");
        }

        [Test]
        public void TheJamIsASheetThatLooksUp()
        {
            var dice = new System.Random(13); var j = new Jamming(1, dice.NextDouble); Sweetened(j); Runs(j, 9, () => false, Stirring(j)); var at = new float[Jamsurface.CORNERS * 3]; var n = new float[Jamsurface.CORNERS * 3]; var w = new float[Jamsurface.CORNERS * 2]; Jamsurface.Form(j, 3, false, at, n, w); foreach (float f in at.Concat(n).Concat(w)) Assert.IsFalse(float.IsNaN(f)); for (int k = 0; k < Jamsurface.CORNERS; k++) { Assert.Less(Math.Abs(at[k * 3 + 1]), Jamsurface.HIGH); Assert.Greater(n[k * 3 + 1], .5f); Assert.That(w[k * 2], Is.InRange(0f, 1f)); }
            var t = Jamsurface.Faces(); Assert.AreEqual(0, t.Length % 3); double all = 0; for (int k = 0; k < t.Length; k += 3) { double ax = at[t[k + 1] * 3] - at[t[k] * 3], az = at[t[k + 1] * 3 + 2] - at[t[k] * 3 + 2], bx = at[t[k + 2] * 3] - at[t[k] * 3], bz = at[t[k + 2] * 3 + 2] - at[t[k] * 3 + 2], up = az * bx - ax * bz; Assert.Greater(up, 0, "face " + k / 3); all += up / 2; } Assert.AreEqual(Math.PI, all, .03, "the whole pan");
            var px = Jamsurface.Paint(j.Jam, 1, .5, 32); Assert.AreEqual(32 * 32 * 4, px.Length); double red = 0, blue = 0; for (int k = 0; k < px.Length; k += 4) { red += px[k]; blue += px[k + 2]; } Assert.Greater(red, blue * 1.5, "sea buckthorn is orange");
        }

        static Jamlife Life(SceneRig rig) { rig.land.ArtRevision = 455; var s = new Jamlife(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 1265); return s; }

        [Test]
        public void TheNeighbourCooksWithThePlayerAndNoArmIsTooLong()
        {
            var rig = new SceneRig(); var s = Life(rig); Assert.IsTrue(s.Calls); Assert.IsFalse(s.On); Assert.IsFalse(s.Tip()); Assert.IsTrue(s.Start(rig.land.W / 2, 20, 0)); s.Watched = true; var f = s.Actors[0].F; Assert.IsTrue(f.Hw); Assert.IsNotNull(rig.land.Kept); int done = 0; s.Finished = p => done++; var j = s.Play; var seen = new HashSet<string>(); double a = 0, t0 = 0, longest = 0; string where = "";
            var berries = s.Parts.First(q => q.Mesh == "own_bp_berry"); var pan = s.Parts.First(q => q.Mesh == "own_jm_pan"); Assert.IsTrue(s.Change(2)); j = s.Play; Assert.AreEqual(2, j.Kind);
            for (double t = 0; t < 120 && j.St != "done"; t += DT)
            {
                switch (j.St) { case "pour": if (t > .5) s.Tip(); break; case "sugar": s.Strew(); break; case "cook": a += DT * 3.4; j.Stir(.8 * Math.Cos(a), .8 * Math.Sin(a)); for (int k = 0; k < j.Foams.Count; k++) s.Skim(k); break; case "fill": if (j.Empty >= 0) j.Fill(j.Empty); break; case "cloth": j.Cover(3); break; } s.Update(DT, t); f.Y = rig.land.StandY(f.X, f.Z) + f.SitY; seen.Add(j.St); Assert.AreEqual(1, pan.N); Assert.GreaterOrEqual(berries.N, Jamming.BERRIES);
                if (j.T < .8) continue; s.Grasp(f, out var right, out var left); foreach (var h in new[] { right, left }) if (h is Grips.At g) { double arm = Math.Sqrt(Math.Pow(Math.Abs(g.X) - Grips.ARM_X, 2) + Math.Pow(g.Y - Grips.ARM_Y, 2) + g.Z * g.Z); if (arm > longest) { longest = arm; where = j.St + " " + j.T.ToString("0.0") + " " + g.X.ToString("0.00") + " " + g.Y.ToString("0.00") + " " + g.Z.ToString("0.00"); } } t0 = t;
            }
            Assert.AreEqual("done", j.St, "after " + t0); Assert.AreEqual(1, done); CollectionAssert.IsSubsetOf(new[] { "pour", "sugar", "cook", "drop", "fill", "cloth" }, seen); Assert.Less(longest, .42, where); Assert.AreEqual(Jamming.JARS, s.Parts.First(q => q.Mesh == "own_jm_cloth3").N); Assert.IsFalse(s.Change(1), "it is in the jars"); Assert.IsTrue(s.Start(0, 0, 1), "once more"); Assert.AreSame(f, s.Actors[0].F, "with the same neighbour"); Assert.AreEqual("pour", s.Play.St);
            s.Stop(); Assert.IsFalse(s.On); Assert.IsFalse(f.Hw); Assert.AreEqual(0, f.RotX); Assert.IsNull(rig.land.Kept); Assert.AreEqual(0, pan.N); Assert.IsNull(s.Play);
        }

        [Test]
        public void WhatTheFingerPointsAtIsThereInThePan()
        {
            var rig = new SceneRig(); var s = Life(rig); Assert.IsTrue(s.Start(rig.land.W / 2, 20, 0)); foreach (var (x, z) in new[] { (0.0, 0.0), (.6, .2), (-.3, .8), (.1, -.9) }) { s.Panpoint(x, z, out double wx, out double wy, out double wz); double dx = .3, dy = -.8, dz = -.5; s.Inpan(wx - dx * 2, wy - dy * 2, wz - dz * 2, dx, dy, dz, out double gx, out double gz); Assert.AreEqual(x, gx, 1e-6); Assert.AreEqual(z, gz, 1e-6); }
            s.Look(0, out double px, out _, out double pz, out _); s.Panpoint(0, 0, out double qx, out _, out double qz); Assert.Less(Math.Sqrt((px - qx) * (px - qx) + (pz - qz) * (pz - qz)), .2, "one looks at the pan");
        }

        [Test]
        public void TheFireIsNotMadeAmongOtherPeople()
        {
            var rig = new SceneRig(); var s = Life(rig); Assert.IsTrue(s.Start(rig.land.W / 2, 20, 0)); double x = s.X, z = s.Z; s.Stop(); s.Crowd = (a, b) => Math.Abs(a - x) < 2.5 && Math.Abs(b - z) < 2.5; Assert.IsTrue(s.Start(rig.land.W / 2, 20, 0)); Assert.Greater(Math.Max(Math.Abs(s.X - x), Math.Abs(s.Z - z)), 1.5, "another place"); s.Stop(); s.Crowd = (a, b) => true; Assert.IsFalse(s.Start(rig.land.W / 2, 20, 0)); Assert.IsFalse(s.On);
        }

        [Test]
        public void InTheEveningALanternStandsByTheTable()
        {
            var rig = new SceneRig(); var s = Life(rig); double eve = 0; s.Eve = () => eve; Assert.IsTrue(s.Start(rig.land.W / 2, 20, 0)); s.Watched = true; s.Update(DT, 0); Assert.IsFalse(s.Lights.Any(l => l.On && l.Walks)); Assert.AreEqual(1, s.Lights.Count(l => l.On), "only the fire"); eve = 1; s.Update(DT, .1); Assert.IsTrue(s.Lights.Any(l => l.On && l.Meant && l.Walks && l.Power > 1)); Assert.AreEqual(1, s.Parts.First(p => p.Mesh == "own_stl_lamp").N); s.Stop(); Assert.IsFalse(s.Lights.Any(l => l.On));
        }

        [Test]
        public void WhatHasBeenCookedIsRemembered()
        {
            var b = new Jambook(); Assert.AreEqual(0, b.Jars); Assert.IsTrue(b.Add(2)); Assert.IsFalse(b.Add(2)); Assert.IsTrue(b.Add(0)); var c = Jambook.Read(b.Saved); CollectionAssert.AreEqual(b.Of, c.Of); Assert.AreEqual(3, c.Pans); Assert.AreEqual(9, c.Jars); Assert.AreEqual(0, Jambook.Read("").Jars); Assert.AreEqual(0, Jambook.Read("x:1.y.-3").Of[2]);
        }
    }
}
