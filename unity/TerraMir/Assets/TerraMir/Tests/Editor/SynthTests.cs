// Checks the synthesiser of step U628 against Web Audio: the prototype's tone() for each kind of wave and its music chain (musBus, the echo, the filter),
// rendered by an OfflineAudioContext at 44100 a second; how loud each 20 ms is, and how many times the wave crosses nought.
using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class SynthTests
    {
        const int RATE = 44100, WINDOW = 882;

        static float[] Run(Synth s, double seconds)
        {
            var all = new float[(int)Math.Round(RATE * seconds)]; int at = 0;
            while (at < all.Length)
            {
                int n = Math.Min(512, all.Length - at); var part = new float[n * 2]; s.Render(part, 2); bool same = true;
                for (int i = 0; i < n; i++) { all[at++] = part[2 * i]; same &= part[2 * i] == part[2 * i + 1]; }
                Assert.IsTrue(same, "both ears hear the same");
            }
            return all;
        }

        static double Loud(float[] a, int from) { double q = 0; for (int i = 0; i < WINDOW; i++) q += a[from + i] * a[from + i]; return Math.Sqrt(q / WINDOW); }
        static double Top(float[] a) { double q = 0; foreach (float v in a) { if (float.IsNaN(v)) return double.NaN; q = Math.Max(q, Math.Abs(v)); } return q; }

        [TestCase("sine", 440, .3, 0, .1, 145)]
        [TestCase("triangle", 660, .3, 330, .05, 153)]
        [TestCase("square", 150, .3, 110, 0, 42)]
        [TestCase("sawtooth", 95, .35, 80, 0, 33)]
        public void AsWebAudio(string type, double f, double dur, double to, double delay, int crossings)
        {
            var s = new Synth(RATE); s.Tone(f, dur, .5, type, to, delay); var a = Run(s, .5); Same(type, a);
            int n = 0; for (int i = 1; i < a.Length; i++) if (a[i - 1] < 0 && a[i] >= 0) n++; Assert.AreEqual(crossings, n, 3, "crossings");
        }

        [Test]
        public void MusicWithItsEcho()
        {
            var s = new Synth(RATE); s.Note(392, .1, 1.7, .4, "triangle", .012); s.Note(1568, .5, .4, .4, "triangle", .012); Same("music", Run(s, 2));
        }

        // scyNoise (step U629) in Web Audio at 44100, sixty times: the loudness of each quarter of the rustle
        [TestCase(2600, 1500, .5, .1, .8, 7.52e-3, 9.85e-3, 1.061e-3, 9.5e-5)]
        [TestCase(900, 300, .4, .1, 3, 6.78e-3, 9.02e-3, 9.66e-4, 8.92e-5)]
        [TestCase(1800, 2600, .3, .1, 1.2, 6.78e-3, 8.45e-3, 8.42e-4, 6.85e-5)]
        public void Rustles(double f, double to, double dur, double vol, double band, double a, double b, double c, double d)
        {
            var s = new Synth(RATE); var sum = new double[4]; int n = (int)(dur * RATE / 4);
            for (int k = 0; k < 40; k++)
            {
                s.Hiss(f, to, dur, vol, band); var part = Run(s, dur + .05); for (int i = 0; i < 4 * n; i++) sum[i / n] += part[i] * part[i];
                for (int i = 4 * n + 2205; i < part.Length; i++) Assert.AreEqual(0, part[i], "it ends");
            }
            double[] web = { a, b, c, d }; for (int i = 0; i < 4; i++) { double loud = Math.Sqrt(sum[i] / 40 / n); Assert.AreEqual(web[i] * .6, loud, web[i] * .6 * .15, "quarter " + i); }
        }

        // wfHowl, stmRumble (at .3) and shlSea in Web Audio (step U635): the loudness between the given moments, and how often the held howl swings in .8 s
        [TestCase("howl", new[] { 0, .5, 1, 1.5, 1.9, 2.3, 2.7 }, new[] { 2.043e-2, 3.536e-2, 3.535e-2, 3.536e-2, 1.417e-2, 6.337e-4 })]
        [TestCase("thunder", new[] { 0, .1, .6, 1, 1.4, 1.8, 2.3 }, new[] { 8.214e-2, 9.086e-2, 7.932e-2, 5.239e-2, 9.26e-3, 1.534e-3 })]
        [TestCase("shell", new[] { 0, .5, .9, 1.2, 1.5, 1.7 }, new[] { 3.802e-3, 9.378e-3, 1.027e-2, 6.939e-3, 6.242e-3 })]
        public void LongSounds(string kind, double[] w, double[] web)
        {
            var s = new Synth(RATE); var sum = new double[web.Length]; int runs = kind == "howl" ? 3 : 20;
            for (int r = 0; r < runs; r++)
            {
                if (kind == "howl") s.Howl(.05); else if (kind == "thunder") s.Rumble(.3); else s.Shell();
                var a = Run(s, 3.1); for (int i = (int)(3.02 * RATE); i < a.Length; i++) Assert.AreEqual(0, a[i], "it ends");
                for (int k = 0; k < web.Length; k++) for (int i = (int)(w[k] * RATE); i < w[k + 1] * RATE; i++) sum[k] += a[i] * a[i];
                if (kind != "howl") continue;
                int n = 0; for (int i = (int)(.8 * RATE); i < 1.6 * RATE; i++) if (a[i - 1] < 0 && a[i] >= 0) n++; Assert.AreEqual(401, n, 30, "crossings");
            }
            for (int k = 0; k < web.Length; k++) { double loud = Math.Sqrt(sum[k] / runs / ((w[k + 1] - w[k]) * RATE)); Assert.AreEqual(web[k] * .6, loud, web[k] * .6 * (kind == "howl" ? .02 : .2), kind + " " + k); }
        }

        static void Same(string name, float[] a) { var w = LOUD[name]; for (int k = 0; k < w.Length; k++) Assert.AreEqual(w[k], Loud(a, k * WINDOW), .004, name + " " + k); }

        [Test]
        public void SilenceWindAndManyTones()
        {
            var s = new Synth(RATE); Assert.AreEqual(0, Top(Run(s, .1)), "silence");
            s.Wind = .05f; Run(s, .5); double q = Loud(Run(s, .2), 0); Assert.Greater(q, .0005); Assert.Less(q, .02);
            for (int k = 0; k < 400; k++) s.Tone(300 + k, .2, .3, "square", 0, 0);   // more than there is room for: no error, and never past full loudness
            Assert.LessOrEqual(Top(Run(s, .3)), 1); Assert.AreEqual(1.1, s.Now, 1e-3);
            s.Wind = 0; Run(s, .5); Assert.Less(Top(Run(s, .1)), 1e-3, "silence again");
            s.Tone(0, .1, .1, "sine", 0, 0); s.Tone(200, 0, .1, "sine", -60, 0); Assert.Less(Top(Run(s, .2)), .1, "odd tones do no harm");
        }

        static readonly Dictionary<string, double[]> LOUD = new Dictionary<string, double[]>
        {
            { "sine", new[] { 0.000000, 0.000000, 0.000000, 0.000000, 0.000000, 0.156897, 0.120577, 0.068069, 0.037141, 0.020937, 0.011585, 0.006394, 0.003609, 0.001969, 0.001110, 0.000614, 0.000339, 0.000191, 0.000104, 0.000059, 0.000043, 0.000030, 0.000000, 0.000000, 0.000000 } },
            { "triangle", new[] { 0.000000, 0.000000, 0.072141, 0.132151, 0.073742, 0.041095, 0.022843, 0.012677, 0.007032, 0.003904, 0.002175, 0.001225, 0.000664, 0.000376, 0.000209, 0.000117, 0.000064, 0.000037, 0.000034, 0.000000, 0.000000, 0.000000, 0.000000, 0.000000, 0.000000 } },
            { "square", new[] { 0.187447, 0.145256, 0.080741, 0.044880, 0.024952, 0.013865, 0.007704, 0.004283, 0.002380, 0.001323, 0.000735, 0.000409, 0.000227, 0.000126, 0.000070, 0.000051, 0.000036, 0.000000, 0.000000, 0.000000, 0.000000, 0.000000, 0.000000, 0.000000, 0.000000 } },
            { "sawtooth", new[] { 0.109471, 0.088942, 0.051846, 0.030652, 0.020437, 0.013121, 0.007757, 0.004308, 0.002450, 0.001759, 0.001062, 0.000556, 0.000358, 0.000243, 0.000125, 0.000081, 0.000054, 0.000027, 0.000031, 0.000000, 0.000000, 0.000000, 0.000000, 0.000000, 0.000000 } },
            { "music", new[] { 0.000000, 0.000000, 0.000000, 0.000000, 0.000000, 0.087506, 0.103272, 0.095378, 0.086161, 0.076817, 0.070933, 0.064280, 0.057198, 0.052732, 0.047933, 0.042632, 0.039184, 0.035728, 0.031804, 0.029104, 0.026621, 0.023744, 0.021609, 0.025782, 0.041070, 0.106750, 0.101603, 0.069180, 0.049452, 0.036736, 0.028933, 0.023374, 0.020506, 0.017791, 0.015770, 0.014332, 0.012907, 0.011463, 0.010590, 0.009577, 0.008529, 0.007856, 0.009353, 0.014206, 0.027326, 0.018907, 0.013524, 0.010039, 0.007864, 0.006453, 0.005607, 0.004903, 0.004318, 0.003924, 0.003537, 0.003168, 0.002890, 0.002630, 0.002352, 0.002146, 0.001954, 0.002166, 0.005697, 0.006298, 0.004310, 0.002986, 0.002200, 0.001663, 0.001374, 0.001145, 0.000999, 0.000889, 0.000796, 0.000709, 0.000650, 0.000586, 0.000526, 0.000481, 0.000437, 0.000392, 0.000509, 0.001839, 0.001447, 0.000976, 0.000674, 0.000479, 0.000364, 0.000284, 0.000238, 0.000205, 0.000179, 0.000156, 0.000154, 0.000149, 0.000135, 0.000123, 0.000111, 0.000100, 0.000115, 0.000270 } }
        };
    }
}
