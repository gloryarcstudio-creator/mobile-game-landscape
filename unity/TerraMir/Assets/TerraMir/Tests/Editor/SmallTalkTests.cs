using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U936: what residents who stand together say to each other
    public class SmallTalkTests
    {
        sealed class Heard { public string Voice; public double High, Loud, After, T; }

        // three who stand in a row; the first speaks; how far the view is
        static (SmallTalk talk, List<Heard> heard, Action<double, double> run) Group(double dist, double x = 0, int speaker = 0)
        {
            var folk = Enumerable.Range(0, 3).Select(k => new Folk.Person { X = 10 + k * .6, Z = 10 }).ToList(); var heard = new List<Heard>(); double now = 0;
            var talk = new SmallTalk(() => folk) { Speaks = k => k == speaker, With = k => k < 2 ? 1 : 0, CamX = () => 10 + x, CamZ = () => 10, CamDist = () => dist, Say = (v, h, l, a) => heard.Add(new Heard { Voice = v, High = h, Loud = l, After = a, T = now }) };
            return (talk, heard, (from, to) => { for (double t = from; t < to; t += .1) { now = t; talk.Update(t); } });
        }

        [Test]
        public void APhraseFitsItsTurnAndAQuestionRises()
        {
            int asked = 0, all = 0; var lengths = new HashSet<int>(); for (int k = 0; k < 40; k++) for (int turn = 1; turn < 30; turn++)
            {
                var p = Babble.Phrase(k, turn, out bool asks, out double lasts); all++; if (asks) asked++; lengths.Add(p.Count); Assert.That(p.Count, Is.InRange(3, 8)); Assert.Less(lasts, 2.6, "the next one waits"); double at = -1; foreach (var (sound, when, high) in p) { Assert.IsTrue(Throats.Has(sound)); Assert.Greater(when, at + .1); at = when; Assert.That(high, Is.InRange(.8, 1.5)); }
                if (asks) Assert.Greater(p[p.Count - 1].high, 1.2); else Assert.Less(p[p.Count - 1].high, 1.06); CollectionAssert.AreEqual(p, Babble.Phrase(k, turn, out _, out _), "the same again");
            }
            Assert.That(asked / (double)all, Is.InRange(.2, .4)); Assert.GreaterOrEqual(lengths.Count, 5);
        }

        [Test]
        public void EachTurnHasOnePhraseInTheSpeakersOwnVoice()
        {
            var (talk, heard, run) = Group(8); run(0, Manners.TURN * 10); Assert.AreEqual(10, talk.Said); Throats.Greeting(0, false, out double own); foreach (var h in heard.Where(h => Babble.SOUNDS.Contains(h.Voice))) Assert.That(h.High / own, Is.InRange(.8, 1.5));
            foreach (var h in heard) { Assert.LessOrEqual(h.Loud, SmallTalk.LOUD); Assert.Greater(h.Loud, .1); } Throats.Greeting(1, false, out double theirs); var hums = heard.Where(h => !Babble.SOUNDS.Contains(h.Voice)).ToList(); Assert.That(hums.Count, Is.InRange(1, 8), "now and then the other one answers"); foreach (var h in hums) Assert.AreEqual(theirs, h.High, "the one beside, not the third");
        }

        [Test]
        public void FromAfarNobodyIsHeard()
        {
            var (_, high, look) = Group(SmallTalk.FROM); look(0, 20); Assert.IsEmpty(high, "from high above"); var (_, aside, go) = Group(8, SmallTalk.REACH + 1); go(0, 20); Assert.IsEmpty(aside, "far from the middle"); var (_, none, wait) = Group(8, 0, 9); wait(0, 20); Assert.IsEmpty(none, "nobody speaks");
            var (_, near, a) = Group(8); a(0, 20); var (_, far, b) = Group(8, -3); b(0, 20); Assert.Greater(near.Max(h => h.Loud), far.Max(h => h.Loud) * 1.5);
        }
    }
}
