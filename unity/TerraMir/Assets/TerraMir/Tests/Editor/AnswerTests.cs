using System;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // step U874: what is touched moves for a second and stands as before; an animal has a voice; leaves come down and are gone
    public class AnswerTests
    {
        [Test] public void EverythingComesToRest()
        {
            foreach (Answer.How how in Enum.GetValues(typeof(Answer.How)))
            {
                if (how == Answer.How.None) continue; var a = new Answer(); a.Begin(how, 1, 2, 3, .5); double lean = a.Lean, lift = 0, tall = a.Tall, moved = 0, last = 0;
                Assert.AreEqual(0, a.Lean, 1e-9); Assert.AreEqual(0, a.Lift, 1e-9); Assert.AreEqual(1, a.Tall, 1e-9);
                while (a.On)
                {
                    a.Update(1 / 120.0); Assert.Less(Math.Abs(a.Lean - lean), .025, how + " leans in a jerk"); Assert.Less(Math.Abs(a.Lift - lift), .02, how + " jumps in a jerk"); Assert.Less(Math.Abs(a.Tall - tall), .03, how + " gives in a jerk");
                    lean = a.Lean; lift = a.Lift; tall = a.Tall; last = Math.Abs(lean) + lift + Math.Abs(tall - 1); moved = Math.Max(moved, last); Assert.GreaterOrEqual(a.Lift, 0); Assert.AreEqual(1, a.Tall * a.Wide * a.Wide, 1e-9);
                }
                Assert.Greater(moved, .03, how + " is not seen"); Assert.AreEqual(0, Math.Abs(a.Lean) + a.Lift + Math.Abs(a.Tall - 1), 1e-9);
            }
        }

        [Test] public void AnElephantHardlyHops()
        {
            double Highest(double size) { var a = new Answer(); a.Begin(Answer.How.Hop, 0, 0, 0, size); double h = 0; while (a.On) { a.Update(.01); h = Math.Max(h, a.Lift); } return h; }
            Assert.Greater(Highest(.4), .08); Assert.Less(Highest(1.6), .05); Assert.Less(Highest(.1), .04);
        }

        [Test] public void EveryKeyIsInTheNotebook()
        {
            string all = Resources.Load<TextAsset>("TerraMir/sights").text; int n = 0;
            foreach (string key in Calls.Keys) { n++; StringAssert.Contains("\"" + key + "\"", all, key); } Assert.Greater(n, 280);
        }

        // each voice sounds, not for long and not loudly
        [Test] public void EveryVoiceSounds()
        {
            foreach (string key in Calls.Keys)
            {
                double end = 0, loud = 0; int tones = 0; void Tone(double f, double dur, double vol, string type, double to, double delay) { tones++; Assert.That(f, Is.InRange(40, 9000), key); Assert.That(to, Is.InRange(40, 9000), key); end = Math.Max(end, delay + dur); loud = Math.Max(loud, vol); }
                Assert.IsTrue(Calls.Say(key, Tone, (f, to, dur, vol, q) => { tones++; end = Math.Max(end, dur); loud = Math.Max(loud, vol); })); Assert.Greater(tones, 0, key); Assert.Less(end, 1.7, key); Assert.That(loud, Is.InRange(.01, .07), key);
            }
            Assert.IsFalse(Calls.Say("rainbow", (a, b, c, d, e, f) => { }, (a, b, c, d, e) => { })); Assert.IsFalse(Calls.Has(null));
        }

        // the voices of the residents differ, a child's is higher
        [Test] public void ResidentsGreet()
        {
            double First(int who, bool child) { double f0 = 0; Calls.Greet(who, child, (f, dur, vol, type, to, delay) => { if (f0 == 0) f0 = f; }); return f0; }
            Assert.Greater(Enumerable.Range(0, 40).Select(k => Math.Round(First(k, false))).Distinct().Count(), 12); Assert.Greater(Enumerable.Range(0, 40).Average(k => First(k, true)), 1.4 * Enumerable.Range(0, 40).Average(k => First(k, false)));
        }

        [Test] public void LeavesComeDownAndAreGone()
        {
            var s = new Shedding(); Assert.AreEqual(0, s.Shed("sand", 5, 5, 1, 1.4, 9), "a palm keeps its fronds"); Assert.AreEqual(9, s.Shed("birch", 5, 5, 1, 1.4, 9)); for (int k = 0; k < 9; k++) s.Shed("fir", 5, 5, 1, 1.4, 9); Assert.AreEqual(Shedding.MAX, s.List.Count);
            double t = 0; for (; s.List.Count > 0 && t < 20; t += .05) { s.Update(.05, (x, z) => 1); foreach (var q in s.List) { Assert.GreaterOrEqual(q.Y, 1); Assert.Less(Math.Abs(q.X - 5) + Math.Abs(q.Z - 5), 1); Assert.That(q.Scale, Is.InRange(0, 1)); } }
            Assert.That(t, Is.InRange(1.5, 8));
        }
    }
}
