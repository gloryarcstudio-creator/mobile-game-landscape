using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U1244: the player's table harp (Core/Guslitune, Core/Songlawn, Core/Guslipaint)
    public class GuslituneTests
    {
        static Gusliplay With(int tune, List<Played> heard) => new Gusliplay(tune < 0 ? null : Guslitune.ALL[tune]) { Send = p => heard.Add(p) };
        // at the pace of the song, so many notes
        static void Plays(Gusliplay p, int notes, double slower = 1, Action<double> each = null)
        {
            double pace = 60 / p.Tune.Song.Tempo * slower; for (int k = 0; k < notes && !p.Ended; k++)
            {
                double wait = p.At == 0 ? .3 : (p.Tune.Steps[p.At].At - p.Tune.Steps[p.At - 1].At) * pace; for (double s = 0; s < wait; s += .02) { p.Update(.02); each?.Invoke(.02); } Assert.IsTrue(p.Pluck(p.Next));
            }
        }

        [Test]
        public void EveryTuneLiesOnItsStrings()
        {
            Assert.AreEqual(Songbook.ALL.Length, Guslitune.ALL.Length); var kinds = new HashSet<Guslitune.Kind>(); var moods = new HashSet<string>();
            foreach (var t in Guslitune.ALL)
            {
                kinds.Add(t.Dance); Assert.IsTrue(moods.Add(t.Mood)); Assert.That(t.Strings.Length, Is.InRange(Guslitune.LEAST, 14), t.Name); for (int k = 1; k < t.Strings.Length; k++) Assert.Greater(t.Strings[k], t.Strings[k - 1]); Assert.That(t.Steps.Length, Is.InRange(24, 110), t.Name);
                double at = -1; foreach (var s in t.Steps) { Assert.That(s.String, Is.InRange(0, t.Strings.Length - 1)); Assert.AreEqual(t.Strings[s.String], s.Midi); Assert.Greater(s.At, at); at = s.At; } Assert.Less(at, t.Beats); Assert.AreEqual(0, t.Chords[0].At, 1e-9); Assert.LessOrEqual(t.Sounding(t.Beats).At, t.Beats);
            }
            Assert.AreEqual(3, kinds.Count, "a waltz, a ring and a jig");
        }

        [Test]
        public void TheTuneWaitsForTheFinger()
        {
            var heard = new List<Played>(); var p = With(0, heard); Assert.AreEqual(0, p.At); Assert.IsFalse(p.Goes); int next = p.Next; for (int k = 0; k < 200; k++) p.Update(.05); Assert.AreEqual(next, p.Next); Assert.AreEqual(0, p.Beat); Assert.AreEqual(0, heard.Count);
            // a wrong string sounds, and the tune stays where it is; brushed in passing it is no slip
            int wrong = next == 0 ? 1 : next - 1; Assert.IsFalse(p.Pluck(wrong)); Assert.AreEqual(1, heard.Count); Assert.AreEqual(Instrument.Gusli, heard[0].By); Assert.AreEqual(1, p.Slips); Assert.AreEqual(wrong, p.Wrong); Assert.AreEqual(0, p.At); p.Update(.2); Assert.IsFalse(p.Pluck(wrong, true)); Assert.AreEqual(1, p.Slips);
            Assert.IsFalse(p.Pluck(-1)); Assert.IsFalse(p.Pluck(99)); heard.Clear(); Assert.IsTrue(p.Pluck(next)); Assert.AreEqual(1, p.At); Assert.IsTrue(p.Goes); Assert.Greater(p.Rings[next], .9); Assert.Greater(heard.Count, 1, "a guitar goes along"); Assert.AreEqual(Songbook.Hertz(p.Tune.Steps[0].Midi), heard[0].F, 1e-3);
            foreach (var h in heard) Assert.That(h.At, Is.InRange(0, 4)); for (int k = 0; k < 400; k++) p.Update(.05); Assert.IsFalse(p.Goes, "nobody dances to silence"); Assert.AreEqual(p.Tune.Steps[1].At, p.Beat, 1e-6, "the dancers wait at the note that is to come"); Assert.AreEqual(0, p.Rings[next]);
        }

        [Test]
        public void AllOfThemCanBePlayedToTheEnd()
        {
            for (int t = 0; t < Guslitune.ALL.Length; t++)
            {
                var heard = new List<Played>(); var p = With(t, heard); double was = 0; Plays(p, 999, 1.2, dt => { Assert.GreaterOrEqual(p.Beat, was); was = p.Beat; if (p.At < p.Tune.Steps.Length) Assert.LessOrEqual(p.Beat, p.Tune.Steps[p.At].At + 1e-6); });
                Assert.IsTrue(p.Ended); Assert.IsTrue(p.Clean); Assert.AreEqual(1, p.Part); Assert.AreEqual(-1, p.Next); Assert.Greater(p.Mood, .8); Assert.AreEqual(60 / p.Tune.Song.Tempo * 1.2, p.Pace, .12 * p.Pace, p.Tune.Name); Assert.AreEqual(p.Tune.Steps.Length, heard.Count(h => h.By == Instrument.Gusli)); Assert.Greater(heard.Count(h => h.By == Instrument.Guitar), 20);
                Assert.IsTrue(heard.Any(h => h.By == Instrument.Bass)); Assert.AreEqual(p.Tune.Song.Beat, heard.Any(h => h.By == Instrument.Drum)); Assert.IsTrue(heard.All(h => h.F > 30 && h.F < 2600 && h.Loud > 0 && h.Loud <= 1.05 && h.Long > 0)); Assert.IsFalse(p.Pluck(0)); Assert.IsTrue(p.Goes); for (int k = 0; k < 200; k++) p.Update(.05); Assert.IsFalse(p.Goes);
            }
        }

        [Test]
        public void TheOthersGoAtThePaceOfThePlayer()
        {
            var p = With(2, new List<Played>()); double own = 60 / p.Tune.Song.Tempo; Plays(p, 20, 1.6); double slow = p.Pace; Plays(p, 20, .9); Assert.Greater(slow, own * 1.25); Assert.Less(p.Pace, own * 1.1); for (int k = 0; k < 100; k++) p.Update(.1); double rest = p.Pace; Assert.IsTrue(p.Pluck(p.Next)); Assert.AreEqual(rest, p.Pace, 1e-9, "a rest is no slow tune");
        }

        [Test]
        public void WithoutATuneEverythingGoesTogether()
        {
            var heard = new List<Played>(); var p = With(-1, heard); Assert.IsTrue(p.Free); Assert.AreEqual(-1, p.Next); Assert.AreEqual(5, Gusliplay.FREE.Select(m => m % 12).Distinct().Count()); for (int k = 0; k < 60; k++) { Assert.IsTrue(p.Pluck(k % p.Strings.Length)); for (int q = 0; q < 8; q++) p.Update(.05); }
            Assert.AreEqual(60, p.Plucks); Assert.AreEqual(0, p.Slips); Assert.IsFalse(p.Ended); Assert.IsTrue(p.Goes); Assert.Greater(p.Mood, .7); Assert.Greater(p.Beat, 10); Assert.IsTrue(heard.Any(h => h.By == Instrument.Drum)); Assert.IsFalse(p.Pluck(p.Strings.Length));
        }

        [Test]
        public void WhatHasBeenPlayedIsKept()
        {
            var b = new Tunebook(); Assert.AreEqual(0, b.Next()); Assert.AreEqual(3, b.Next(k => k == 3)); Assert.IsTrue(b.Note(0, false)); Assert.IsFalse(b.Note(0, false)); Assert.AreEqual(1, b.Next()); Assert.IsFalse(b.Star(0)); Assert.IsTrue(b.Note(0, true)); Assert.IsTrue(b.Star(0)); for (int k = 1; k < Guslitune.ALL.Length; k++) b.Note(k, k != 4);
            Assert.AreEqual(Guslitune.ALL.Length, b.Count); Assert.AreEqual(Guslitune.ALL.Length - 1, b.Stars); Assert.AreEqual(4, b.Next(), "the one with a slip"); var c = Tunebook.Read(b.Saved); Assert.AreEqual(b.Played, c.Played); Assert.AreEqual(b.Clean, c.Clean);
            foreach (string junk in new[] { null, "", "x", "1", "a,2" }) Assert.AreEqual(0, Tunebook.Read(junk).Count); Assert.AreEqual(Guslitune.ALL.Length, Tunebook.Read("65535,1").Count);
        }

        [Test]
        public void ItIsOffered()
        {
            Assert.AreEqual(13, (int)Freetime.What.Harp, "kept as bits: new ones only at the end"); Assert.AreEqual(Herds.TOYS.Length, Enum.GetValues(typeof(Freetime.What)).Length); var r = new SceneRig(); var free = new Freetime(r.sites); Assert.AreEqual(Freetime.Way.Go, free.Of(Freetime.What.Harp).Way); free.Dry = () => false; Assert.AreNotEqual(Freetime.Way.Go, free.Of(Freetime.What.Harp).Way);
        }

        [Test]
        public void ItSoundsLikeAString()
        {
            var band = new Ensemble(22050); band.Send(new Played { By = Instrument.Gusli, F = 440, Long = 3.5, Loud = .9f }); var sound = new float[22050 * 2]; band.Render(sound, 2); double Loud(int from, int to) { double s = 0; for (int k = from; k < to; k++) { Assert.IsFalse(float.IsNaN(sound[k])); s += sound[k] * sound[k]; } return Math.Sqrt(s / (to - from)); }
            double first = Loud(0, 8000), last = Loud(36000, 44000); Assert.Greater(first, .01); Assert.Less(last, first * .8); Assert.Greater(last, first * .01, "it rings on"); Assert.Less(sound.Max(v => Math.Abs(v)), 1.2);
        }

        [Test]
        public void TheBoardIsPainted()
        {
            const int W = 320; int h = (int)(W * Guslipaint.HIGH); var p = Guslipaint.Board(W, h); Assert.AreEqual(W * h * 4, p.Length); var seen = new HashSet<int>(); int clear = 0; for (int k = 0; k < p.Length; k += 4) { if (p[k + 3] == 0) clear++; else seen.Add(p[k] << 16 | p[k + 1] << 8 | p[k + 2]); } Assert.Greater(seen.Count, 400); Assert.That(clear / (double)(W * h), Is.InRange(.005, .25), "a slanting back");
            foreach (var (q, n) in new[] { (Guslipaint.Peg(32), 32), (Guslipaint.Bead(32), 32), (Guslipaint.Glow(32), 32) }) { Assert.AreEqual(n * n * 4, q.Length); Assert.AreEqual(0, q[3]); Assert.Greater(q[(n / 2 * n + n / 2) * 4 + 3], 60); } for (int n = 9; n < 14; n++) for (int k = 1; k < n; k++) { Assert.Greater(Guslipaint.StringX(k, n), Guslipaint.StringX(k - 1, n) + .03); Assert.That(Guslipaint.PegY(Guslipaint.StringX(k, n)), Is.InRange(0, Guslipaint.HIGH)); }
        }

        // ---- on the lawn
        SceneRig rig; Songlawn lawn; double t, eve;
        void Settlement() { rig = new SceneRig(new[] { 16, 20 }, new[] { 12, 20 }); rig.folk.Sites = rig.sites; t = eve = 0; lawn = new Songlawn(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(lawn, 5); lawn.Eve = () => eve; rig.folk.Update(.05, 0); foreach (var f in rig.folk.People) { f.State = "idle"; f.Path = null; f.Wait = 99; } }
        void Frame(double dt) { t += dt; rig.folk.Update(dt, t); lawn.Update(dt, t); }

        [Test]
        public void NeighboursDanceToIt()
        {
            Settlement(); var land = rig.land; int flat = 0; lawn.Flat = (x, z, c, s, deep, wide, round) => { flat++; Assert.AreEqual(1, c * c + s * s, 1e-9); }; var heard = new List<Played>(); var p = With(6, heard); Assert.AreEqual(Guslitune.Kind.Jig, p.Tune.Dance); Assert.IsFalse(lawn.On); Assert.IsFalse(land.Taken(lawn.C < 0 ? 0 : lawn.C)); Assert.IsTrue(lawn.Begin(p)); Assert.IsTrue(lawn.On); Assert.AreEqual(5, lawn.Actors.Count);
            var g = new double[8]; lawn.Eye(g); Assert.IsTrue(g.All(v => !double.IsNaN(v))); Assert.IsTrue(land.Taken(lawn.C)); Assert.AreEqual(0, land.Bld[lawn.C]); Assert.AreEqual(0, land.Path[lawn.C]); Frame(.05); Assert.AreEqual(0, lawn.Dancing); Assert.AreEqual(2, flat);
            foreach (var a in lawn.Actors) { double to = Math.Atan2(lawn.X - a.F.X, lawn.Z - a.F.Z); Assert.Greater(Math.Cos(to - a.F.Rot), .9, "they look at the player"); Assert.IsNotNull(lawn.Says(a.F)); }
            var way = new Dictionary<Folk.Person, double>(); foreach (var a in lawn.Actors) way[a.F] = 0; Plays(p, 40, 1.1, dt => { var was = lawn.Actors.Select(a => (a.F, a.F.X, a.F.Z)).ToList(); Frame(dt); foreach (var (f, x, z) in was) { double d = TerraMath.JsHypot(f.X - x, f.Z - z); Assert.Less(d, .12, "nobody jumps"); way[f] += d; } });
            Assert.AreEqual(3, lawn.Dancing); foreach (var a in lawn.Actors) { if (a.Does == Songlawn.Part0.Dances) Assert.Greater(way[a.F], .5); else Assert.Less(way[a.F], .2); Assert.AreEqual(0, land.Bld[land.Idx((int)a.F.X, (int)a.F.Z)]); var stance = Figure.Stance.Lie; var hands = Figure.Hands.Down; lawn.Pose(a.F, ref stance, ref hands); Assert.AreEqual(a.Does == Songlawn.Part0.Strings ? Figure.Stance.Sit : Figure.Stance.Stand, stance); lawn.Grasp(a.F, out var right, out var left); if (a.Does != Songlawn.Part0.Dances) { Assert.IsTrue(right.HasValue); Assert.IsTrue(left.HasValue); } }
            // silence: they stand; then all go their ways
            for (int k = 0; k < 200; k++) { p.Update(.05); Frame(.05); } Assert.AreEqual(0, lawn.Dancing); var them = lawn.Actors.Select(a => a.F).ToList(); lawn.End(); Assert.IsFalse(lawn.On); Assert.IsNull(land.Kept); foreach (var f in them) { Assert.AreEqual(0, f.SitY); Assert.Less(f.Wait, 10); Assert.IsNull(lawn.Says(f)); } lawn.End();
        }

        [Test]
        public void ASlowTuneIsARing()
        {
            Settlement(); int ring = Array.FindIndex(Guslitune.ALL, q => q.Dance == Guslitune.Kind.Ring), waltz = Array.FindIndex(Guslitune.ALL, q => q.Dance == Guslitune.Kind.Waltz); var p = With(ring, new List<Played>()); Assert.IsTrue(lawn.Begin(p)); Plays(p, 30, 1, Frame); var line = lawn.Actors.Where(a => a.Does == Songlawn.Part0.Dances).ToList(); Assert.AreEqual(3, line.Count); Assert.IsTrue(line.All(a => a.Joined));
            foreach (var a in line) foreach (var b in line) if (a != b) Assert.That(TerraMath.JsHypot(a.L - b.L, a.D - b.D), Is.InRange(.3, .6)); foreach (var a in line) { lawn.Grasp(a.F, out var right, out var left); Assert.IsTrue(right.HasValue && left.HasValue, "hand in hand"); }
            // another tune: two of them waltz, face to face
            var w = With(waltz, new List<Played>()); lawn.Change(w); Plays(w, 30, 1, Frame); var two = lawn.Actors.Where(a => a.Mate >= 0).ToList(); Assert.AreEqual(2, two.Count); Assert.Less(TerraMath.JsHypot(two[0].L - two[1].L, two[0].D - two[1].D), .42); Assert.Less(Math.Cos(two[0].F.Rot - two[1].F.Rot), -.7);
            // to the end: they clap and jump
            Plays(w, 999, 1, Frame); for (int k = 0; k < 40; k++) { w.Update(.05); Frame(.05); } Assert.IsTrue(lawn.Actors.Any(a => a.Hop > .005)); for (int k = 0; k < 70; k++) { w.Update(.05); Frame(.05); } foreach (var a in lawn.Actors) if (a.Does == Songlawn.Part0.Dances) { lawn.Grasp(a.F, out var right, out _); Assert.IsTrue(right.HasValue, "they clap for a while"); } lawn.End();
        }

        [Test]
        public void WhoIsAtWorkComesToo()
        {
            Settlement(); var hall = rig.sites.Hall; foreach (var f in rig.folk.People) f.Role = hall; var p = With(0, new List<Played>()); Assert.IsTrue(lawn.Begin(p)); Assert.AreEqual(Songlawn.FEW, lawn.Actors.Count, "most of them leave their work for it"); lawn.End(); Settlement(); rig.folk.People.Clear(); Assert.IsTrue(lawn.Begin(p)); Assert.AreEqual(0, lawn.Actors.Count); Frame(.05); lawn.End();
        }

        [Test]
        public void TheHorsesKeepAway()
        {
            Settlement(); var land = rig.land; land.Kept = new[] { 20.5, 20.5, 3.0 }; Assert.IsTrue(land.Taken(land.Idx(20, 20))); Assert.IsTrue(land.Taken(land.Idx(22, 21))); Assert.IsFalse(land.Taken(land.Idx(24, 20))); land.Kept = null; Assert.IsFalse(land.Taken(land.Idx(20, 20)));
            // a lair in the middle of the best lawn: another one is taken
            var p = With(0, new List<Played>()); lawn.Begin(p); int first = lawn.C; double face = lawn.Face; lawn.End(); lawn.Begin(p); Assert.AreEqual(first, lawn.C); lawn.End(); int lair = land.Idx((int)(first % land.W + .5 + Math.Sin(face) * 2), (int)(first / land.W + .5 + Math.Cos(face) * 2)); lawn.Lairs = () => Enumerable.Repeat(lair, 5); lawn.Begin(p); Assert.IsTrue(lawn.C != first || Math.Abs(lawn.Face - face) > .5); lawn.End();
        }
    }
}
