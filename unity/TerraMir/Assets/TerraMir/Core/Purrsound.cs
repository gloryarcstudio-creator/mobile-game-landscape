// Step U1275: a cat's purr for as long as one likes, which follows the hand: some twenty-five soft knocks in a second, each of them a puff of breath in the cat's throat and breast; louder and a little slower as it breathes out. Level: how contented it is, 0 … 1.
// The audio thread asks for it (Runtime/SoundView), the game only sets the level.
using System;

namespace TerraMir.Core
{
    public sealed class Purrsound
    {
        public volatile float Level, Gain = 1; readonly double rate; double phase, breath, knock, level, beat = 1; uint seed = 1275; readonly double[] a1 = new double[4], a2 = new double[4], y1 = new double[4], y2 = new double[4]; static readonly double[] F = { 92, 208, 420, 880 }, Q = { 3.2, 2.6, 2.2, 1.8 }, LOUD = { .85, .95, .70, .28 };
        public Purrsound(double rate) { this.rate = rate; for (int k = 0; k < F.Length; k++) { double w = 2 * Math.PI * F[k] / rate, r = Math.Exp(-w / (2 * Q[k])); a1[k] = 2 * r * Math.Cos(w); a2[k] = -r * r; } }
        double Noise() { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; return seed / 2147483648.0 - 1; }
        // adds to data
        public void Render(float[] data, int channels)
        {
            channels = Math.Max(1, channels); if (level < .0005 && Level <= 0) { level = 0; return; } double slow = 1 - Math.Exp(-1 / (rate * .22)), die = Math.Exp(-1 / (rate * .0105)); for (int i = 0; i + channels <= data.Length; i += channels)
            {
                level += (Level - level) * slow; breath += 1 / (rate * 2.7); if (breath >= 1) breath -= 1; bool outward = breath > .44; double within = outward ? (breath - .44) / .56 : breath / .44, swell = Math.Min(1, Math.Sin(Math.PI * within) * 1.9) * (outward ? 1 : .68); phase += (outward ? 24.2 - 1.6 * within : 26.0 + .8 * within) * beat / rate; if (phase >= 1) { phase -= 1; knock = .75 + .25 * Noise(); beat = 1 + .035 * Noise(); }
                knock *= die; double puff = knock * (.25 + .75 * (Noise() * .5 + .5) * 2 - .6) + knock * knock * .5, sum = 0; for (int k = 0; k < F.Length; k++) { double y = puff * (1 - Math.Sqrt(-a2[k])) * 2 + a1[k] * y1[k] + a2[k] * y2[k]; y2[k] = y1[k]; y1[k] = y; sum += y * LOUD[k] * (outward || k < 2 ? 1 : 1.25); }
                float v = (float)(Math.Tanh(sum * 1.5) * swell * level * .34) * Gain; for (int c = 0; c < channels; c++) data[i + c] += v;
            }
        }
    }
}
