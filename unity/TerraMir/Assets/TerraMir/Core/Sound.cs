// What the game sounds like (step U628), the prototype's SFX, updateAudio, updateMusic and musicBar: every sound is a few synthesised tones, no audio
// files. The wind is always there, rain and the sea when they are near; birds call by day, crickets in the evening. The music composes itself: over two
// long soft notes a melody of five tones walks up and down, a bar of 4.8 s at a time, calmer in the evening and in rain, every eighth bar silent.
// Tone and Note hand the tones to the synthesiser (Core/Synth).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Sound
    {
        public const double BAR = 4.8;                 // MUS_BAR
        static readonly int[] SCALE = { 0, 2, 4, 7, 9 }, ROOTS = { 12, 9, 5, 7 }, STEPS = { -2, -1, -1, 1, 1, 2 };

        public Func<double> Rand, Now = () => 0;       // Math.random; the synthesiser's clock
        public Func<double> Eve = () => 0, WeatherK = () => 0, CamX = () => 0, CamZ = () => 0, CamDist = () => 35;
        public Func<bool> Raining = () => false, MusicOn = () => true;
        public Action<double, double, double, string, double, double> Tone;   // tone(f, dur, vol, type, end f, delay)
        public Action<double, double, double, double, string, double> Note;   // mNote: f, when, dur, vol, type, how long it swells

        public double Rain, Wind, Sea;                 // rainGain, windGain, seaGain
        public double Shore, BirdT = 6, CrickT = 3, NextBar;   // seaK, birdT, crickT, musNext
        public int Bar, Degree = 5;                    // musBar, musDeg
        public Minstrel Songs;                         // the campaign's tunes instead of the page's five tones (step U925)
        public Ambience Nature;                        // the campaign's sea, leaves, rain, birds and crickets instead of the page's (step U926)
        public Func<double, double, double> Side = (x, z) => 0;     // how far to the right of the view that way lies, −1 … 1
        public Action<Played> Ring;                    // the campaign's own signs: kalimba, marimba, celesta and drum in the key of the song (step U927)
        public const int LEVELS = 5; public static float Share(int step) => (float)Math.Pow(Math.Max(0, Math.Min(LEVELS, step)) / (double)LEVELS, 1.7);      // the steps of the menu's levels as the ear counts them (step U929)
        double shoreT, cellAt = -1, coinAt = -1, leafy, green, seaX, seaZ;
        readonly LandShape land; readonly Lands lands;

        public Sound(LandShape land, Lands lands, int seed = 630) { this.land = land; this.lands = lands; var r = new Random(seed); Rand = r.NextDouble; }

        void T(double f, double dur, double vol, string type, double to = 0, double delay = 0) => Tone?.Invoke(f, dur, vol, type, to, delay);

        // step U844: what the finger does is also felt where the phone can do it (Runtime/Phone.Push); what the valley does by itself is only heard
        public enum Feel { Cell, Tap, Firm, Bad }
        public Action<Feel> Felt; public int Pressed { get; private set; }      // Pressed: how many answers the finger has had
        public void Press(Feel f) => Felt?.Invoke(f);      // step U1282: what happens under the finger in the things to do: a blow, a bite, a purr
        void Push(Feel f) { if (f != Feel.Cell) Pressed++; Felt?.Invoke(f); }

        // the n-th of five tones up from the key's own, so that a sign never rubs against the song
        void R(Instrument by, int step, double loud, double after = 0, double lasts = .5)
        {
            int key = 67 + ((Songs != null ? Songs.Tonic : 0) + 5) % 12, five = (int)Math.Floor(step / 5.0); Ring(new Played { By = by, F = Songbook.Hertz(key + SCALE[step - 5 * five] + 12 * five), At = after, Long = lasts, Loud = (float)loud, Side = (float)(Rand() * .3 - .15) });
        }
        void Run(Instrument by, int[] steps, double loud, double apart, double after = 0) { for (int k = 0; k < steps.Length; k++) R(by, steps[k], loud * (k == steps.Length - 1 ? 1.1 : .9), after + k * apart); }
        void Thud(double f, double loud) => Ring(new Played { By = Instrument.Drum, F = f, Long = .3, Loud = (float)loud });

        // SFX
        public void Tap() { if (Ring != null) R(Instrument.Marimba, 2 + (int)(Rand() * 2), .30, 0, .1); else T(620, .05, .05, "triangle"); Push(Feel.Tap); }
        public void Set() { Ok(); Push(Feel.Firm); }      // the player has put something in its place or begun a work
        public void Shutter() { Push(Feel.Firm); T(2300, .02, .05, "square"); T(1250, .03, .06, "square", 0, .075); }      // step U842
        public void Pop() { if (Ring != null) { R(Instrument.Kalimba, 2, .4); R(Instrument.Kalimba, 4, .45, .06); } else T(420, .09, .09, "sine", 640); }
        public void Cell() { double n = Now(); if (cellAt >= 0 && n - cellAt < .055) return; cellAt = n; if (Ring != null) Thud(120 + Rand() * 40, .45); else T(170 + Rand() * 50, .08, .1, "sine", 110); Push(Feel.Cell); }
        public void Ok() { if (Ring != null) { Thud(82, 1); R(Instrument.Marimba, -5, .6, .01); return; } T(120, .2, .28, "sine", 52); T(240, .1, .06, "triangle", 160, .02); }
        public void Bad() { if (Ring != null) { R(Instrument.Marimba, -4, .55); R(Instrument.Marimba, -6, .6, .12); } else T(190, .13, .09, "triangle", 130); Push(Feel.Bad); }
        public void Coin() { double n = Now(); if (coinAt >= 0 && n - coinAt < .14) return; coinAt = n; if (Ring != null) { R(Instrument.Celesta, 5, .16); R(Instrument.Celesta, 7, .2, .055); } else T(880, .09, .035, "sine", 1250); }
        public void Done() { if (Ring != null) { Run(Instrument.Kalimba, new[] { 0, 2, 3 }, .75, .11); R(Instrument.Celesta, 5, .45, .33); return; } T(523, .2, .1, "triangle"); T(659, .2, .1, "triangle", 0, .11); T(784, .34, .1, "triangle", 0, .22); }
        public void Hello() { if (Ring != null) { R(Instrument.Kalimba, 3, .5); R(Instrument.Kalimba, 5, .6, .12); return; } T(587, .14, .07, "sine"); T(880, .2, .07, "sine", 0, .12); }
        public void Found() { if (Ring != null) { Run(Instrument.Celesta, new[] { 0, 2, 3, 5, 7 }, .6, .11); R(Instrument.Kalimba, -5, .7); R(Instrument.Kalimba, 5, .5, .33); return; } double[] f = { 523, 659, 784, 1047, 1319 }; for (int i = 0; i < f.Length; i++) T(f[i], .45, .09, "triangle", 0, i * .13); }
        public void Fanfare() { if (Ring != null) { Run(Instrument.Reed, new[] { 0, 2, 3, 5 }, .9, .16, .5); Run(Instrument.Marimba, new[] { 0, 2, 3, 5 }, .8, .16, .5); R(Instrument.Celesta, 7, .5, 1.14); return; } double[] f = { 784, 988, 1175, 1568 }; for (int i = 0; i < f.Length; i++) T(f[i], .5, .05, "sine", 0, .55 + i * .16); }   // startFest (step U636)
        public void Wish() { if (Ring != null) { Run(Instrument.Celesta, new[] { 5, 8, 10 }, .5, .12); return; } double[] f = { 1175, 1568, 2093 }; for (int i = 0; i < f.Length; i++) T(f[i], .6, .045, "sine", 0, i * .12); }   // starTap
        public void Cricket() { double b = 4000 + Rand() * 600; int n = 3 + (int)(Rand() * 4); for (int i = 0; i < n; i++) T(b, .03, .009, "sine", b * 1.015, i * .052); }
        public void Bird() { double b = 2300 + Rand() * 900; for (int i = 0; i < 2 + (int)(Rand() * 3); i++) T(b, .07, .018, "sine", b * 1.25, i * .11); }   // the page draws anew each time round

        static double Hz(double semi) => 130.81 * Math.Pow(2, semi / 12);

        // musicBar: one bar from `at` on
        void Compose(double at, int bar, bool calm)
        {
            int root = ROOTS[bar % 4]; Note?.Invoke(Hz(root), at, BAR * 1.2, .034, "triangle", 1.5); Note?.Invoke(Hz(root + 7), at + .35, BAR * 1.1, .022, "sine", 1.7);
            if (bar % 8 == 7) return;
            int want = calm ? 1 + (int)(Rand() * 2) : 2 + (int)(Rand() * 3); var slots = new List<int>();
            while (slots.Count < want) { int q = (int)(Rand() * 8); if (!slots.Contains(q)) slots.Add(q); }
            slots.Sort();
            foreach (int q in slots)
            {
                Degree = Math.Max(0, Math.Min(9, Degree + STEPS[(int)(Rand() * 6)])); int semi = SCALE[Degree % 5] + 12 * (Degree / 5) + 12;
                double when = at + q * BAR / 8 + Rand() * .03; Note?.Invoke(Hz(semi), when, 1.7, .04, "triangle", .012);
            }
        }

        // shoreNear: how much water is around the point the camera looks at, quieter from far away
        double Near()
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ()), w = 0, n = 0;
            for (int j = cj - 4; j <= cj + 4; j++)
                for (int i = ci - 4; i <= ci + 4; i++) { n++; if (!land.Inb(i, j)) { w++; continue; } int c = land.Idx(i, j); if (land.Heights[c] <= 1 && !lands.Hidden(c)) w++; }
            return Math.Max(0, Math.Min(1, ((double)w / n - .12) / .45)) * Math.Max(.2, Math.Min(1, (30 - CamDist()) / 16));
        }

        // what grows and where the sea lies round the point the camera looks at
        void Look()
        {
            const int R = 6; int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ()), trees = 0, grass = 0, wet = 0; double sx = 0, sz = 0;
            for (int j = cj - R; j <= cj + R; j++) for (int i = ci - R; i <= ci + R; i++)
                {
                    int c = land.Inb(i, j) ? land.Idx(i, j) : -1; if (c < 0 || land.Heights[c] <= 1 || lands.Hidden(c)) { wet++; sx += i - ci; sz += j - cj; continue; }
                    if (land.Green(c)) grass++; if (land.Obj[c] == Flora.T_TREE || land.Obj[c] == Flora.T_ORCHARD) trees++;
                }
            const double ALL = (2 * R + 1) * (2 * R + 1); leafy = Math.Min(1, trees / ALL / .14); green = Math.Min(1, grass / ALL / .4); seaX = wet > 0 ? sx / wet : 0; seaZ = wet > 0 ? sz / wet : 0;
        }

        // how much of everything is heard: near the ground its own sounds, from high above the wind and the sea all round
        void Listen(bool rain, double k, double eve)
        {
            double near = Math.Max(.2, Math.Min(1, (34 - CamDist()) / 18)), far = Math.Max(0, Math.Min(1, (CamDist() - 22) / 50)), dark = Math.Max(0, Math.Min(1, (eve - .3) / .35)), dry = rain ? Math.Max(0, 1 - 1.6 * k) : 1, r = Math.Sqrt(seaX * seaX + seaZ * seaZ);
            Nature.Surf = (float)Math.Max(Shore, .15 + .2 * far); Nature.SurfSide = (float)(r > .5 ? Side(seaX / r, seaZ / r) * Math.Min(1, r / 3) : 0); Nature.Leaves = (float)(leafy * near); Nature.Wind = (float)Math.Min(1, .25 + .6 * far + (rain ? .3 * k : 0)); Nature.Rain = (float)(rain ? k : 0);
            Nature.Birds = (float)((1 - dark) * dry * (.35 + .65 * leafy) * (.45 + .55 * near)); Nature.Crickets = (float)(dark * dry * (.3 + .7 * green) * (.4 + .6 * near));
        }

        public void Update(double dt)
        {
            bool rain = Raining(); double k = WeatherK(), eve = Eve(), now = Now(); Rain = rain ? k * .085 : 0; Wind = .03 + (rain ? k * .02 : 0);
            if (Songs != null) Songs.Update(MusicOn());
            else if (MusicOn())
            {
                if (NextBar < now - .5) NextBar = now + .6;
                if (now > NextBar - .35) { Compose(Math.Max(NextBar, now + .05), Bar++, eve > .4 || rain); NextBar += BAR; }
            }
            if (Nature != null) { if ((shoreT -= dt) <= 0) { shoreT = .5; Shore = Near(); Look(); } Listen(rain, k, eve); return; }
            if ((BirdT -= dt) <= 0) { BirdT = 5 + Rand() * 10; if (k < .3 && eve < .6) Bird(); }
            if (eve > .35 && !rain && (CrickT -= dt) <= 0) { CrickT = .7 + Rand() * 2.4; Cricket(); }
            if ((shoreT -= dt) <= 0) { shoreT = .5; Shore = Near(); }
            double swell = Math.Max(0, Math.Sin(now * .83) + Math.Sin(now * .31 + 1) * .6); Sea = Shore * (.006 + .02 * swell * swell);
        }
    }
}
