// The players of the game's music (step U925). The page's music was a triangle wave that walked at random over five tones; the campaign has tunes of its
// own (Core/Songbook), and these are the instruments they are played on, worked out as they sound, with no audio files: a guitar and a bass are strings
// that ring in a line of delay, a kalimba, a marimba and a celesta are bars with a few overtones that die away one by one, a flute, a concertina and a
// choir of strings hold their notes and tremble, a shaker, a hand drum and a tambourine keep time. All of them stand in one room (a net of eight echoes).
// Send may be called from the game at any time, Render is called by the audio thread and makes no garbage.
using System;

namespace TerraMir.Core
{
    public enum Instrument { Guitar, Bass, Kalimba, Marimba, Celesta, Flute, Reed, Strings, Shaker, Drum, Tambourine, Gusli }      // step U1244: the strings of the player's table harp

    // F: hertz; At and Long: seconds; Loud: 0…1; Side: −1 left … 1 right
    public struct Played { public Instrument By; public double At, F, Long; public float Loud, Side; }

    public sealed class Ensemble
    {
        const int VOICES = 56, WAITING = 1024, BLOCK = 256, BARS = 5, TABLE = 2048, ROOM = 8; const double MASTER = .36;

        // how loud a player is beside the others, and how much of it the room gives back
        static readonly float[] GAIN = { .54f, .40f, .28f, .34f, .15f, .19f, .165f, .068f, .20f, .34f, .30f, .50f };
        static readonly float[] WET = { .20f, .06f, .34f, .28f, .50f, .42f, .30f, .55f, .12f, .14f, .20f, .34f };

        // struck bars: overtone, its strength, how long it takes to fall to a third (seconds at 440 hertz)
        static readonly double[][] KALIMBA = { new[] { 1, 1, .62 }, new[] { 2.0, .16, .40 }, new[] { 3.01, .05, .22 }, new[] { 5.42, .11, .07 }, new[] { 8.9, .05, .03 } };
        static readonly double[][] MARIMBA = { new[] { 1, 1, .34 }, new[] { 2.01, .05, .20 }, new[] { 3.98, .24, .085 }, new[] { 9.4, .07, .03 }, new[] { 13.6, .03, .015 } };
        static readonly double[][] CELESTA = { new[] { 1, 1, .95 }, new[] { 2.0, .22, .60 }, new[] { 3.0, .10, .35 }, new[] { 4.07, .12, .18 }, new[] { 6.8, .04, .06 } };

        sealed class Voice
        {
            public bool On; public Instrument By; public double Start, F, Long, End; public float Left, Right, Wet, Loud;
            public readonly double[] C = new double[BARS], D = new double[BARS], Y1 = new double[BARS], Y2 = new double[BARS]; public int Bars;     // struck
            public float[] Line; public int Size, At; public double Keep, Soft, Was, Turn, InWas, OutWas, Fade;                                     // plucked
            public double P1, P2, Step1, Step2, Env, Low, Band, Tick;                                                                             // held, beaten
        }

        public readonly double Rate;
        public volatile float Level = 1;               // the level the game wants now
        readonly Voice[] voices = new Voice[VOICES]; readonly Played[] waiting = new Played[WAITING]; int nWaiting; readonly object gate = new object();
        readonly float[] one = new float[BLOCK], left = new float[BLOCK], right = new float[BLOCK], roomL = new float[BLOCK], roomR = new float[BLOCK], boxL = new float[BLOCK], boxR = new float[BLOCK], noise;
        readonly float[][] tables = new float[3][]; readonly Hall hall; readonly Box box; readonly Random dice; long done; int noiseAt; double still = 9; double level = 1;

        public Ensemble(double rate, int seed = 925)
        {
            Rate = rate; dice = new Random(seed); noise = new float[(int)(rate * 1.7)]; for (int i = 0; i < noise.Length; i++) noise[i] = (float)(dice.NextDouble() * 2 - 1);
            for (int k = 0; k < VOICES; k++) voices[k] = new Voice { Line = new float[(int)(rate / 30) + 4] };
            tables[0] = Table(1, .30, .16, .05, .03, .01); tables[1] = Table(1, .62, .55, .36, .40, .22, .20, .12, .08, .05); tables[2] = Table(1, .55, .34, .22, .13, .08, .05); hall = new Hall(rate, 1.9); box = new Box(rate);
        }

        // one swing of a wave of these overtones, as strong as a sine
        static float[] Table(params double[] over)
        {
            var t = new float[TABLE + 1]; double sum = 0; foreach (double v in over) sum += v * v; sum = 1 / Math.Sqrt(sum);
            for (int i = 0; i <= TABLE; i++) { double y = 0; for (int k = 0; k < over.Length; k++) y += over[k] * Math.Sin(2 * Math.PI * i * (k + 1) / TABLE + k * k * .7); t[i] = (float)(y * sum); }
            return t;
        }

        public double Now => System.Threading.Interlocked.Read(ref done) / Rate;
        public int Ringing { get { int n = 0; foreach (var v in voices) if (v.On) n++; return n; } }

        public void Send(in Played p) { if (!(p.F > 0) || !(p.Loud > 0)) return; lock (gate) if (nWaiting < WAITING) waiting[nWaiting++] = p; }

        // nothing more is played; what rings dies away with Level
        public void Hush() { lock (gate) nWaiting = 0; }

        // the notes that begin before `until`, each in a free place or in that of the one that has sounded longest
        void Take(double until)
        {
            lock (gate)
            {
                int left = 0;
                for (int k = 0; k < nWaiting; k++)
                {
                    if (waiting[k].At >= until) { waiting[left++] = waiting[k]; continue; }
                    int free = 0; for (int i = 0; i < VOICES; i++) { if (!voices[i].On) { free = i; break; } if (voices[i].Start < voices[free].Start) free = i; }
                    Begin(voices[free], waiting[k]);
                }
                nWaiting = left;
            }
        }

        void Begin(Voice v, in Played p)
        {
            int by = (int)p.By; double pan = (Math.Max(-1, Math.Min(1, p.Side)) + 1) * Math.PI / 4; float g = GAIN[by] * p.Loud;
            v.On = true; v.By = p.By; v.Start = Math.Max(p.At, done / Rate); v.F = p.F; v.Long = p.Long; v.Loud = p.Loud; v.Left = (float)Math.Cos(pan) * g; v.Right = (float)Math.Sin(pan) * g; v.Wet = WET[by];
            v.P1 = v.P2 = v.Env = v.Low = v.Band = v.Tick = v.Was = v.InWas = v.OutWas = 0; v.Fade = 1;
            if (p.By == Instrument.Kalimba) Strike(v, KALIMBA, .45); else if (p.By == Instrument.Marimba) Strike(v, MARIMBA, .7); else if (p.By == Instrument.Celesta) Strike(v, CELESTA, .5);
            else if (p.By == Instrument.Guitar || p.By == Instrument.Bass || p.By == Instrument.Gusli) Pluck(v);
            else if (p.By <= Instrument.Strings) { v.P2 = .37; v.End = p.Long + (p.By == Instrument.Strings ? 1.4 : .25); }
            else v.End = p.By == Instrument.Drum ? .9 : .4;
        }

        // a bar: every overtone is a ringing filter, the higher the shorter
        void Strike(Voice v, double[][] over, double shorter)
        {
            v.Bars = 0; double longest = 0;
            foreach (var o in over)
            {
                double f = v.F * o[0]; if (f > Rate * .42) continue; double w = 2 * Math.PI * f / Rate, tau = o[2] * Math.Pow(440 / v.F, shorter), r = Math.Exp(-1 / (tau * Rate)), loud = o[1] * (v.Bars == 0 ? 1 : .55 + .6 * v.Loud);
                v.C[v.Bars] = 2 * r * Math.Cos(w); v.D[v.Bars] = r * r; v.Y1[v.Bars] = 0; v.Y2[v.Bars] = -loud * Math.Sin(w) / r; v.Bars++; longest = Math.Max(longest, tau);
            }
            v.End = longest * 6.5;
        }

        // a string: a breath of noise runs round a line as long as one swing, and loses its edges at every turn
        void Pluck(Voice v)
        {
            bool bass = v.By == Instrument.Bass, wire = v.By == Instrument.Gusli; double soft = .5 * Math.Min(1, Math.Pow((bass ? 90 : wire ? 130 : 210) / v.F, .6)), period = Rate / v.F, whole = period - soft; int n = Math.Min(v.Line.Length, Math.Max(4, (int)(whole - .2)));
            double rest = whole - n; v.Turn = (1 - rest) / (1 + rest); v.Size = n; v.At = 0; v.Soft = soft; double t60 = bass ? 3.2 : wire ? 5.6 * Math.Pow(220 / v.F, .5) : 4.2 * Math.Pow(110 / v.F, .45); v.Keep = Math.Pow(10, -3 * period / (Rate * t60)); v.End = Math.Min(t60, v.Long + .8);
            double dull = Math.Exp(-2 * Math.PI * (bass ? 700 : wire ? 2600 + 2600 * v.Loud : 1700 + 2300 * v.Loud) / Rate), a = 0, b = 0, mean = 0; int from = dice.Next(noise.Length - n - 1), pick = Math.Max(1, (int)(n * (bass ? .31 : wire ? .14 : .22)));
            for (int i = 0; i < n; i++) { a = a * dull + noise[from + i] * (1 - dull); b = b * dull + a * (1 - dull); v.Line[i] = (float)b; mean += b; }
            mean /= n; for (int i = n - 1; i >= 0; i--) v.Line[i] -= (float)mean + .85f * (i >= pick ? v.Line[i - pick] - (float)mean : 0);      // not where the finger plucks
            double power = 0; for (int i = 0; i < n; i++) power += v.Line[i] * v.Line[i]; float up = (float)(.5 / Math.Sqrt(power / n + 1e-12)); for (int i = 0; i < n; i++) v.Line[i] *= up;
        }

        // fills `one` from `from` on
        void Sound(Voice v, int from, int n, double t)
        {
            double step = 1 / Rate;
            if (v.By == Instrument.Kalimba || v.By == Instrument.Marimba || v.By == Instrument.Celesta)
            {
                for (int b = 0; b < v.Bars; b++) { double c = v.C[b], d = v.D[b], y1 = v.Y1[b], y2 = v.Y2[b]; for (int i = from; i < n; i++) { double y = c * y1 - d * y2; y2 = y1; y1 = y; one[i] += (float)y; } v.Y1[b] = y1; v.Y2[b] = y2; }
                if (t < .02) { double k = v.By == Instrument.Marimba ? .30 : v.By == Instrument.Kalimba ? .16 : .05; for (int i = from; i < n; i++, t += step) { v.Low += .22 * (Hiss() - v.Low); one[i] += (float)(v.Low * k * Math.Exp(-t / .0035)); } }      // the mallet, the thumb
            }
            else if (v.By <= Instrument.Bass || v.By == Instrument.Gusli)
            {
                var line = v.Line; int at = v.At, size = v.Size; double soft = v.Soft, keep = v.Keep, turn = v.Turn, was = v.Was, inWas = v.InWas, outWas = v.OutWas, fade = v.Fade, off = Math.Exp(-step / .09);
                for (int i = from; i < n; i++, t += step)
                {
                    double x = line[at], y = (1 - soft) * x + soft * was; was = x; double z = turn * (y - outWas) + inWas; inWas = y; outWas = z; line[at] = (float)(z * keep); if (++at == size) at = 0;
                    if (t > v.Long) fade *= off; one[i] = (float)(x * fade);
                }
                v.At = at; v.Was = was; v.InWas = inWas; v.OutWas = outWas; v.Fade = fade;
            }
            else if (v.By <= Instrument.Strings) Hold(v, from, n, t);
            else for (int i = from; i < n; i++, t += step)
                {
                    double x = Hiss();
                    if (v.By == Instrument.Drum) { v.P1 += v.F * (1 + .7 * Math.Exp(-t / .028)) * step; v.Low += .12 * (x - v.Low); one[i] = (float)(Math.Sin(2 * Math.PI * v.P1) * Math.Exp(-t / .15) * Math.Min(1, t / .002) + v.Low * .9 * Math.Exp(-t / .018)); }
                    else
                    {
                        bool ring = v.By == Instrument.Tambourine; double f = ring ? .92 : .62; v.Low += f * (x - v.Low); double high = x - v.Low; v.Band += .7 * (high - v.Band);
                        one[i] = (float)((ring ? high * 2.2 : v.Band * 2) * (ring ? Math.Min(1, t / .003) * Math.Exp(-t / .07) * (1 + .5 * Math.Sin(2 * Math.PI * 31 * t)) : t < .022 ? t / .022 : Math.Exp(-(t - .022) / .035)));
                    }
                }
        }

        double Hiss() { double x = noise[noiseAt]; if (++noiseAt == noise.Length) noiseAt = 0; return x; }

        // a note that is held: two of the same wave a little apart, slow to come, trembling once it stands
        void Hold(Voice v, int from, int n, double t)
        {
            bool flute = v.By == Instrument.Flute, reed = v.By == Instrument.Reed; var wave = tables[flute ? 0 : reed ? 1 : 2]; double step = 1 / Rate, rise = flute ? .055 : reed ? .045 : .9, fall = flute ? .07 : reed ? .06 : .55, apart = flute ? 1.0006 : reed ? 1.0042 : 1.0055;
            double up = 1 - Math.Exp(-step / (rise * .5)), down = 1 - Math.Exp(-step / (fall * .5)), breath = 2 * Math.Sin(Math.PI * Math.Min(.2, v.F * 1.02 / Rate));
            for (int i = from; i < n; i++, t += step)
            {
                if (((i - from) & 15) == 0)
                {
                    double tremble = Math.Min(1, Math.Max(0, (t - .22) / .4)) * (flute ? .0042 : reed ? .0012 : .0022) * Math.Sin(2 * Math.PI * (flute ? 5.1 : reed ? 5.6 : 4.4) * t + v.F), scoop = flute ? -.010 * Math.Exp(-t / .03) : 0; v.Step1 = v.F * (1 + tremble + scoop) * step; v.Step2 = v.Step1 * apart;
                }
                bool on = t < v.Long; v.Env += on ? up * (1 - v.Env) : -down * v.Env; double p = v.P1 * TABLE, q = v.P2 * TABLE; int a = (int)p, b = (int)q;
                double x = wave[a] + (wave[a + 1] - wave[a]) * (p - a), y = wave[b] + (wave[b + 1] - wave[b]) * (q - b); v.P1 += v.Step1; if (v.P1 >= 1) v.P1 -= 1; v.P2 += v.Step2; if (v.P2 >= 1) v.P2 -= 1;
                double s = flute ? x * .85 + y * .15 : (x + y) * .6;
                if (flute) { v.Low += breath * v.Band; double high = Hiss() - v.Low - .5 * v.Band; v.Band += breath * high; s = s * (1 + .10 * Math.Sin(2 * Math.PI * 5.1 * t + v.F) * Math.Min(1, t)) + v.Band * (.05 + .35 * Math.Exp(-t / .04)); }
                one[i] = (float)(s * v.Env);
            }
        }

        // adds to data
        public void Render(float[] data, int channels)
        {
            channels = Math.Max(1, channels); int all = data.Length / channels;
            for (int at = 0; at < all; at += BLOCK)
            {
                int n = Math.Min(BLOCK, all - at); double now = done / Rate, end = now + n / Rate; Take(end); Array.Clear(left, 0, n); Array.Clear(right, 0, n); Array.Clear(roomL, 0, n); Array.Clear(roomR, 0, n); Array.Clear(boxL, 0, n); Array.Clear(boxR, 0, n); bool some = false;
                foreach (var v in voices)
                {
                    if (!v.On) continue; double t = now - v.Start; if (t >= v.End) { v.On = false; continue; }
                    some = true; int from = t < 0 ? Math.Min(n, (int)Math.Ceiling(-t * Rate)) : 0; Array.Clear(one, 0, n); Sound(v, from, n, Math.Max(0, t + from / Rate)); float l = v.Left, r = v.Right, w = v.Wet; bool wood = v.By == Instrument.Guitar; var toL = wood ? boxL : left; var toR = wood ? boxR : right;
                    for (int i = from; i < n; i++) { float x = one[i], a = x * l, b = x * r; toL[i] += a; toR[i] += b; roomL[i] += a * w; roomR[i] += b * w; }
                }
                if (some) still = 0; else if ((still += n / Rate) > 5) { System.Threading.Interlocked.Add(ref done, n); continue; }      // the last echo is gone: nothing to work out
                box.Run(boxL, boxR, left, right, n); hall.Run(roomL, roomR, left, right, n); double want = Level, ease = 1 / (.9 * Rate);
                for (int i = 0; i < n; i++)
                {
                    level += Math.Max(-ease, Math.Min(ease, want - level)); float k = (float)(level * MASTER), l = left[i] * k, r = right[i] * k; int o = (at + i) * channels;
                    if (channels == 1) data[o] = Clip(data[o] + (l + r) * .7f); else { data[o] = Clip(data[o] + l); data[o + 1] = Clip(data[o + 1] + r); }
                }
                System.Threading.Interlocked.Add(ref done, n);
            }
        }
        static float Clip(float x) => x > 1 ? 1 : x < -1 ? -1 : x;

        // the wooden box of the guitar: three hollow tones of its own, and nothing shrill
        sealed class Box
        {
            struct Tone { public double B, A1, A2, X1, X2, Y1, Y2; public double Run(double x) { double y = B * (x - X2) - A1 * Y1 - A2 * Y2; X2 = X1; X1 = x; Y2 = Y1; Y1 = y; return y; } }
            static readonly double[][] TONES = { new[] { 108, 3.2, .55 }, new[] { 212, 3.5, .50 }, new[] { 405, 2.6, .30 } }; readonly Tone[] l = new Tone[3], r = new Tone[3]; readonly double dull; double lowL, lowR;
            public Box(double rate)
            {
                dull = 1 - Math.Exp(-2 * Math.PI * 5200 / rate);
                for (int k = 0; k < 3; k++) { double w = 2 * Math.PI * TONES[k][0] / rate, al = Math.Sin(w) / (2 * TONES[k][1]), a0 = 1 + al; l[k] = r[k] = new Tone { B = al / a0 * TONES[k][2], A1 = -2 * Math.Cos(w) / a0, A2 = (1 - al) / a0 }; }
            }
            public void Run(float[] inL, float[] inR, float[] outL, float[] outR, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    double x = inL[i] + 1e-20, y = inR[i] + 1e-20, a = x * .8, b = y * .8; for (int k = 0; k < 3; k++) { a += l[k].Run(x); b += r[k].Run(y); }
                    lowL += dull * (a - lowL); lowR += dull * (b - lowR); outL[i] += (float)lowL; outR[i] += (float)lowR;
                }
            }
        }

        // the room: what comes in is scattered twice, then runs round eight lines of different lengths that feed one another, duller at every turn
        internal sealed class Hall
        {
            static readonly double[] LONG = { .0297, .0347, .0393, .0441, .0503, .0557, .0613, .0679 }; static readonly double[] FIRST = { .0047, .0083, .0052, .0091 };
            readonly float[][] line = new float[ROOM][], scatter = new float[4][]; readonly int[] at = new int[ROOM], where = new int[4]; readonly double[] keep = new double[ROOM], low = new double[ROOM], v = new double[ROOM]; readonly double dull;
            public Hall(double rate, double t60)
            {
                for (int k = 0; k < ROOM; k++) { int n = (int)(LONG[k] * rate) | 1; line[k] = new float[n]; keep[k] = Math.Pow(10, -3 * n / (rate * t60)); }
                for (int k = 0; k < 4; k++) scatter[k] = new float[(int)(FIRST[k] * rate) | 1]; dull = 1 - Math.Exp(-2 * Math.PI * 4200 / rate);
            }
            double Scatter(int k, double x) { var s = scatter[k]; double was = s[where[k]], y = was - .6 * x; s[where[k]] = (float)(x + .6 * y); if (++where[k] == s.Length) where[k] = 0; return y; }
            public void Run(float[] inL, float[] inR, float[] outL, float[] outR, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    double l = Scatter(1, Scatter(0, inL[i] + 1e-20)), r = Scatter(3, Scatter(2, inR[i] + 1e-20)), sum = 0;
                    for (int k = 0; k < ROOM; k++) { low[k] += dull * (line[k][at[k]] - low[k]); v[k] = low[k] * keep[k]; sum += v[k]; }
                    outL[i] += (float)((v[0] - v[2] + v[4] - v[6]) * .7); outR[i] += (float)((v[1] - v[3] + v[5] - v[7]) * .7); sum *= 2.0 / ROOM;
                    for (int k = 0; k < ROOM; k++) { line[k][at[k]] = (float)((k & 1) == 0 ? l + v[k] - sum : r + v[k] - sum); if (++at[k] == line[k].Length) at[k] = 0; }
                }
            }
        }
    }
}
