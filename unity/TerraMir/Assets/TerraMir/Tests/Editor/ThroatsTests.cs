// Checks the voices of the animals (step U928): each call is as loud and as high as it is meant to be and ends in silence, a young one is higher, and of a
// scene's tones only those of its animal become a call, once for each time it is heard.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class ThroatsTests
    {
        const int RATE = 24000;
        static float[] Run(Throats w, double seconds, int block = 512) { var all = new float[(int)(RATE * seconds) / 1024 * 1024 * 2]; var part = new float[block * 2]; for (int at = 0; at < all.Length; at += part.Length) { Array.Clear(part, 0, part.Length); w.Render(part, 2); Array.Copy(part, 0, all, at, part.Length); } return all; }
        static double Loud(float[] a, double from = 0, double to = 1e9, int ear = -1) { double q = 0; int n = 0; for (int i = (int)(from * RATE) * 2; i < Math.Min(a.Length, to * RATE * 2); i++) if (ear < 0 || i % 2 == ear) { q += a[i] * a[i]; n++; } return Math.Sqrt(q / Math.Max(1, n)); }
        static IEnumerable<string> Names => Throats.Names;

        [TestCaseSource(nameof(Names))]
        public void ACallIsHeardAndEnds(string name)
        {
            double lasts = Throats.Lasts(name); Assert.That(lasts, Is.InRange(Babble.SOUNDS.Contains(name) ? .15 : .2, 2.8)); var w = new Throats(RATE); Assert.IsTrue(w.Say(name)); var s = Run(w, lasts + 4.5);
            Assert.IsFalse(s.Any(float.IsNaN)); Assert.That(s.Max(x => Math.Abs(x)), Is.InRange(.05, .6)); Assert.That(Loud(s, 0, lasts), Is.InRange(.01, .2)); Assert.Less(Loud(s, lasts + 3.2), 1e-3, "it goes away again");
        }

        [Test] public void NobodyCallsUnasked() { var w = new Throats(RATE); Assert.AreEqual(0, Loud(Run(w, 1))); Assert.IsFalse(w.Say("Whisper")); Assert.AreEqual(0, Loud(Run(w, 1))); }

        // how often a second the wave comes round again, by the shift at which it is most like itself
        static double High(float[] s, double at, double low, double high)
        {
            int from = (int)(at * RATE), n = (int)(.08 * RATE), best = 0; double top = double.MinValue; for (int lag = (int)(RATE / high); lag <= RATE / low; lag++) { double q = 0, p = 1e-12; for (int i = 0; i < n; i++) { double a = s[2 * (from + i)], b = s[2 * (from + i + lag)]; q += a * b; p += b * b; } q /= Math.Sqrt(p); if (q > top) { top = q; best = lag; } }
            return RATE / (double)best;
        }

        [TestCase("Moo", .7, 1.0, 168)] [TestCase("Howl", 1.0, 1.0, 537)] [TestCase("Coo", .5, 1.0, 525)] [TestCase("Crow", 1.0, 1.0, 890)] [TestCase("Moo", .7, 1.5, 252)] [TestCase("Hoot", 1.2, .8, 289)]
        public void TheVoiceIsAsHighAsItShouldBe(string name, double at, double high, double hertz) { var w = new Throats(RATE); w.Say(name, high); Assert.That(High(Run(w, at + 1), at, hertz * .75, hertz * 1.35), Is.EqualTo(hertz).Within(hertz * .07)); }

        [Test]
        public void ACallMayComeLaterAndFromASide()
        {
            var w = new Throats(RATE); w.Say("Moo", 1, 1, 1, .5); var s = Run(w, 3); Assert.Less(Loud(s, 0, .45), 1e-9); Assert.Greater(Loud(s, .5, 2.5, 1), 2 * Loud(s, .5, 2.5, 0)); var soft = new Throats(RATE); soft.Say("Moo", 1, .3); var loud = new Throats(RATE); loud.Say("Moo"); Assert.That(Loud(Run(soft, 2)) / Loud(Run(loud, 2)), Is.EqualTo(.3).Within(.01));
        }

        [Test]
        public void ThePlayerMaySilenceThem()
        {
            var w = new Throats(RATE) { Level = 0 }; Run(w, .5); w.Say("Moo"); Assert.Less(Loud(Run(w, 2)), 1e-4); w.Level = 1; Run(w, .5); w.Say("Moo"); Assert.Greater(Loud(Run(w, 2)), .01);
            Assert.AreEqual(0, Sound.Share(0)); Assert.AreEqual(1, Sound.Share(Sound.LEVELS), 1e-6); for (int k = 1; k <= Sound.LEVELS; k++) Assert.Greater(Sound.Share(k), Sound.Share(k - 1) * 1.3 + .01); Assert.AreEqual(1, Sound.Share(99), 1e-6);
        }

        [Test]
        public void EachGreetsInTheirOwnWay()
        {
            var ways = new HashSet<string>(); for (int k = 0; k < 90; k++) foreach (bool child in new[] { false, true }) { string call = Throats.Greeting(k, child, out double high); Assert.IsTrue(Throats.Has(call)); ways.Add(call); Assert.AreEqual(call, Throats.Greeting(k, child, out double again)); Assert.AreEqual(high, again); bool her = Figure.Born(k, child).Dress; Assert.That(high, child ? Is.InRange(1.4, 2.1) : her ? Is.InRange(1.1, 1.5) : Is.InRange(.6, .9)); }
            Assert.AreEqual(4, ways.Count);
        }

        [Test]
        public void ACrowdIsStillBearable()
        {
            var w = new Throats(RATE); for (int k = 0; k < 40; k++) w.Say(Throats.Names.ElementAt(k % Throats.Names.Count())); var s = Run(w, 3); Assert.IsFalse(s.Any(float.IsNaN)); Assert.LessOrEqual(s.Max(x => Math.Abs(x)), 1); Assert.Less(Loud(Run(w, 1.5)) + Loud(Run(w, 3), 2), 1);
        }

        [Test]
        public void TheBlockDoesNotMatter() { float[] Of(int block) { var w = new Throats(RATE, 4); w.Say("Neigh"); w.Say("Snort", .8, .6, -.5, .3); return Run(w, 2, block); } var a = Of(256); var b = Of(1024); for (int i = 0; i < a.Length; i++) Assert.AreEqual(a[i], b[i]); }

        [Test]
        public void EverySceneIsThereAndSoIsItsVoice() { foreach (string scene in Cries.Scenes) { Assert.IsNotNull(typeof(Cries).Assembly.GetType("TerraMir.Core." + scene), scene); foreach (string voice in Cries.Voices(scene)) Assert.IsTrue(Throats.Has(voice), scene + " " + voice); } }

        [Test]
        public void MostOfTheNotebooksAnimalsHaveAThroat() { int some = 0, all = 0; foreach (string key in Calls.Keys) { all++; Assert.IsTrue(Calls.Of(key, out string voice, out double high), key); Assert.That(high, Is.InRange(.4, 2)); if (Throats.Has(voice)) some++; } Assert.Greater(some, all * .7); Assert.IsFalse(Calls.Of("rainbow", out _, out _)); }

        [Test]
        public void ACowsTonesAreOneCall()
        {
            var said = new List<string>(); var c = new Cries("Cows"); void Say(string voice, double high, double loud, double after) => said.Add(voice); bool Moo(double now) => c.Takes(150, .013, "sawtooth", 0, now, Say) & c.Takes(180, .015, "sawtooth", .26, now, Say) & c.Takes(90, .012, "triangle", .2, now, Say);
            Assert.IsTrue(Moo(10)); Assert.AreEqual(1, said.Count); Assert.AreEqual("Moo", said[0]); Assert.IsTrue(Moo(20)); Assert.AreEqual(2, said.Count); Assert.IsFalse(c.Takes(900, .01, "sine", 0, 30, Say), "a splash is not a cow");
        }

        [Test]
        public void ABoarHasTwoVoicesAndAHoofIsNone()
        {
            var said = new List<string>(); var c = new Cries("Boar"); void Say(string voice, double high, double loud, double after) => said.Add(voice); c.Takes(880, .03, "sawtooth", 0, 5, Say); c.Takes(1040, .02, "sawtooth", .12, 5, Say); c.Takes(150, .03, "square", 0, 5.1, Say); CollectionAssert.AreEqual(new[] { "Squeal", "Grunt" }, said);
            Assert.IsFalse(new Cries("GoatKids").Takes(1250, .02, "square", 0, 5, Say)); Assert.IsFalse(new Cries("Windmill").Takes(150, .02, "sawtooth", 0, 5, Say)); Assert.Less(Cries.Loud(.005), Cries.Loud(.03)); Assert.LessOrEqual(Cries.Loud(1), 1);
        }
    }
}
