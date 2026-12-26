// The synthesiser behind the game's sounds (step U628): what the prototype asks of Web Audio. Tones are sine, triangle, square or sawtooth waves that swell
// for a moment and die away (tone, mNote), the last two rounded at their edges so that they do not hiss; the wind, the rain and the sea are one noise
// through three filters; the music goes through a soft echo and a filter of its own (initAudio). Add may be called from the game at any time, Render is
// called by the audio thread and makes no garbage.
using System;

namespace TerraMir.Core
{
    public sealed class Synth
    {
        const int VOICES = 128, WAITING = 256; const double QUIET = .0001, MASTER = .6, EDGE = .8493;   // master.gain; Web Audio makes square and sawtooth so much softer
        struct Voice { public bool On, Music; public int Shape, Tick; public double Start, F, Step, Dur, Vol, Rise, Fall, Env, Phase, End, Q; public Filter Band; }
        const int RUSTLE = 4;                          // the shape of a noise whose band slides
        const int HOWL = 5, THUNDER = 6, SHELL = 7;    // the sounds with a course of their own (step U635)
        struct Filter
        {
            public double B0, B1, B2, A1, A2; double x1, x2, y1, y2;
            public void Slide(double f, double q, double rate) { double w = 2 * Math.PI * Math.Min(.45, f / rate), al = Math.Sin(w) / (2 * q), a0 = 1 + al; B0 = al / a0; B1 = 0; B2 = -B0; A1 = -2 * Math.Cos(w) / a0; A2 = (1 - al) / a0; }
            public double Run(double x) { double y = B0 * x + B1 * x1 + B2 * x2 - A1 * y1 - A2 * y2; x2 = x1; x1 = x; y2 = y1; y1 = y; return y; }
        }

        public readonly double Rate;
        public volatile float Wind, Rain, Sea, Music = .8f;   // windGain, rainGain, seaGain, musBus.gain: the levels the game wants now
        double wind, rain, sea, music = .8;            // the levels they have reached
        public float Gain = 1;                         // step U925: the whole is that much louder, and what is loudest is held back a little
        readonly Voice[] voices = new Voice[VOICES], waiting = new Voice[WAITING]; int nWaiting;
        readonly object gate = new object();
        long done;                                     // samples rendered
        readonly float[] noise, rumble; int noiseAt; readonly double[] echo; int echoAt; readonly Random dice;
        Filter fWind, fRain, fSea, fMusic;

        public Synth(double rate, int seed = 628)
        {
            Rate = rate; var r = new Random(seed); noise = new float[(int)(rate * 2)]; for (int i = 0; i < noise.Length; i++) noise[i] = (float)(r.NextDouble() * 2 - 1);
            rumble = new float[(int)(rate * 3)]; double low = 0; for (int i = 0; i < rumble.Length; i++) { low = low * .985 + (r.NextDouble() * 2 - 1) * .015; rumble[i] = (float)(low * 9); }   // stmBuf
            dice = r; echo = new double[(int)Math.Round(.37 * rate)]; fWind = Make(false, 380, .3); fRain = Make(true, 3000, .5); fSea = Make(true, 950, .7); fMusic = Make(false, 1900, 1);
        }

        // Web Audio's biquad: a low pass, its Q in decibels, or a band pass
        Filter Make(bool band, double f, double q)
        {
            double w = 2 * Math.PI * f / Rate, c = Math.Cos(w), s = Math.Sin(w), al = band ? s / (2 * q) : s / (2 * Math.Pow(10, q / 20)), a0 = 1 + al;
            return new Filter { B0 = (band ? al : (1 - c) / 2) / a0, B1 = (band ? 0 : 1 - c) / a0, B2 = (band ? -al : (1 - c) / 2) / a0, A1 = -2 * c / a0, A2 = (1 - al) / a0 };
        }

        public double Now => System.Threading.Interlocked.Read(ref done) / Rate;   // actx.currentTime

        public void Tone(double f, double dur, double vol, string type, double to, double delay) => Add(f, Now + delay, dur, vol, type, .01, to, false);
        public void Note(double f, double at, double dur, double vol, string type, double rise) => Add(f, at, dur, vol, type, rise, 0, true);
        // scyNoise (step U629): a rustle, a splash or a blow, a dull noise played two and a half times as fast through a band that slides from f to `to`
        public void Hiss(double f, double to, double dur, double vol, double q) => Add(f, Now, dur, vol, "rustle", dur * .3, to, false, q);

        public void Howl(double vol) => Long(HOWL, vol, 2.75, 290 + dice.NextDouble() * 40, default);                                                    // wfHowl: a wolf far off
        public void Rumble(double vol) => Long(THUNDER, vol, 2.9, .8 + dice.NextDouble() * .4, Make(false, 190 + dice.NextDouble() * 80, 1));             // stmRumble: thunder
        public void Shell() => Long(SHELL, .05, 3, 1.7, Make(true, 520, .8));                                                                            // shlSea: the sea in a shell

        void Long(int shape, double vol, double end, double f, Filter band)   // f: the first pitch of the howl, how fast the noise is played for the others
        {
            if (!(vol > QUIET)) return;
            lock (gate) if (nWaiting < WAITING) waiting[nWaiting++] = new Voice { On = true, Shape = shape, Start = Now, F = f, Vol = vol, End = end, Band = band };
        }

        static double Line(double a, double b, double k) => a + (b - a) * k;
        static double Bend(double a, double b, double k) => a * Math.Pow(b / a, k);

        // the sample of a howl, a thunder or a shell t seconds after its start
        double Course(ref Voice v, double t)
        {
            double a = v.Vol, g;
            if (v.Shape == HOWL)   // up for .7 s, held for a second, down; trembling
            {
                double top = v.F * 1.62, f = t < .7 ? Bend(v.F, top, t / .7) : t < 1.7 ? top : Bend(top, v.F * 1.2, Math.Min(1, (t - 1.7) / .9));
                g = t < .5 ? Line(QUIET, a, t / .5) : t < 1.9 ? a : Bend(a, QUIET, Math.Min(1, (t - 1.9) / .8));
                double x = Math.Sin(2 * Math.PI * v.Phase) * g; v.Phase += (f + 6 * Math.Sin(2 * Math.PI * 5.5 * t)) / Rate; v.Phase -= Math.Floor(v.Phase);
                return x;
            }
            if (v.Shape == THUNDER) g = t < .09 ? Line(QUIET, a, t / .09) : t < .6 ? Bend(a, a * .45, (t - .09) / .51) : t < 1 ? Line(a * .45, a * .75, (t - .6) / .4) : Bend(a * .75, QUIET, Math.Min(1, (t - 1) / 1.8));
            else g = t < .9 ? Line(QUIET, .05, t / .9) : t < 1.5 ? Line(.05, .022, (t - .9) / .6) : t < 2.1 ? Line(.022, .045, (t - 1.5) / .6) : Bend(.045, QUIET, Math.Min(1, (t - 2.1) / .8));
            int k = (int)v.Phase; double p = rumble[k], q = rumble[k + 1 < rumble.Length ? k + 1 : 0], y = v.Band.Run(p + (q - p) * (v.Phase - k)) * g;
            v.Phase += v.F; if (v.Phase >= rumble.Length) v.Phase -= rumble.Length;
            return y;
        }

        void Add(double f, double at, double dur, double vol, string type, double rise, double to, bool song, double q = 3)
        {
            if (!(f > 0) || !(vol > QUIET)) return;
            dur = Math.Max(dur, rise + .002);
            var v = new Voice { On = true, Music = song, Shape = type == "triangle" ? 1 : type == "square" ? 2 : type == "sawtooth" ? 3 : type == "rustle" ? RUSTLE : 0, Q = q, Start = at, F = f, Dur = dur, Vol = vol, Rise = rise, Env = vol, End = dur + .03 };
            v.Step = to > 0 ? Math.Pow(to / f, 1 / (dur * Rate)) : 1; v.Fall = Math.Pow(QUIET / vol, 1 / ((dur - rise) * Rate));
            if (v.Shape == RUSTLE) v.Phase = Math.Floor(dice.NextDouble() * 2 * Rate);   // where in the noise it begins
            lock (gate) if (nWaiting < WAITING) waiting[nWaiting++] = v;
        }

        void Take()   // the new voices, each in a free place or in that of the oldest
        {
            lock (gate)
            {
                for (int k = 0; k < nWaiting; k++)
                {
                    int free = 0; for (int i = 0; i < VOICES; i++) { if (!voices[i].On) { free = i; break; } if (voices[i].Start < voices[free].Start) free = i; }
                    voices[free] = waiting[k];
                }
                nWaiting = 0;
            }
        }

        static double Edge(double p, double d)   // PolyBLEP: a corner of a square or a sawtooth, rounded
        {
            if (p < d) { p /= d; return p + p - p * p - 1; }
            if (p > 1 - d) { p = (p - 1) / d; return p * p + p + p + 1; }
            return 0;
        }

        static double Wave(int shape, double p, double d)
        {
            if (shape == 0) return Math.Sin(2 * Math.PI * p);
            if (shape == 1) { double q = p + .25; if (q >= 1) q -= 1; return q < .5 ? 4 * q - 1 : 3 - 4 * q; }
            double h = p + .5; if (h >= 1) h -= 1;
            return EDGE * (shape == 2 ? (p < .5 ? 1 : -1) + Edge(p, d) - Edge(h, d) : 2 * h - 1 - Edge(h, d));
        }

        double Rustle(ref Voice v)
        {
            if (v.Tick++ % 32 == 0) v.Band.Slide(v.F, v.Q, Rate);
            int k = (int)v.Phase; double a = rumble[k], b = rumble[k + 1 < rumble.Length ? k + 1 : 0], x = v.Band.Run(a + (b - a) * (v.Phase - k)); v.Phase += 2.5; if (v.Phase >= rumble.Length) v.Phase -= rumble.Length;
            return x;
        }

        // adds to data, the same in every channel
        public void Render(float[] data, int channels)
        {
            Take(); int used = VOICES; while (used > 0 && !voices[used - 1].On) used--;      // step U926: mostly few or none sound
            int n = data.Length / Math.Max(1, channels); double now = done / Rate, one = 1 / Rate, ease = Math.Min(1, 1 / (.03 * Rate));
            for (int i = 0; i < n; i++)
            {
                double at = now + i * one, dry = 0, song = 0;
                for (int k = 0; k < used; k++)
                {
                    if (!voices[k].On) continue;
                    double t = at - voices[k].Start; if (t < 0) continue;
                    if (t >= voices[k].End) { voices[k].On = false; continue; }
                    if (voices[k].Shape > RUSTLE) { dry += Course(ref voices[k], t); continue; }
                    double a = QUIET, d = voices[k].F * one; if (t < voices[k].Rise) a += (voices[k].Vol - QUIET) * t / voices[k].Rise; else if (t < voices[k].Dur) { a = voices[k].Env; voices[k].Env *= voices[k].Fall; }
                    bool rustle = voices[k].Shape == RUSTLE; double x = (rustle ? Rustle(ref voices[k]) : Wave(voices[k].Shape, voices[k].Phase, d)) * a; if (voices[k].Music) song += x; else dry += x;
                    if (!rustle) { voices[k].Phase += d; if (voices[k].Phase >= 1) voices[k].Phase -= 1; }
                    if (t < voices[k].Dur) voices[k].F *= voices[k].Step;
                }
                wind += (Wind - wind) * ease; rain += (Rain - rain) * ease; sea += (Sea - sea) * ease; music += (Music - music) * ease * .12;
                double hiss = noise[noiseAt]; if (++noiseAt == noise.Length) noiseAt = 0;
                double bus = song * music, back = echo[echoAt]; echo[echoAt] = bus + back * .27; if (++echoAt == echo.Length) echoAt = 0;
                double y = (dry + fWind.Run(hiss) * wind + fRain.Run(hiss) * rain + fSea.Run(hiss) * sea + fMusic.Run(bus + back * .22)) * MASTER; if (Gain != 1) { y *= Gain; y /= 1 + .5 * Math.Abs(y); }
                float to = (float)Math.Max(-1, Math.Min(1, y)); for (int c = 0; c < channels; c++) data[i * channels + c] += to;
            }
            System.Threading.Interlocked.Add(ref done, n);
        }
    }
}
