// A brass band in the yard (step U567), the prototype's updateOrk316 (ORK, orkStart, orkEv): a yard scene for three residents in a row across
// the view, trumpet, tuba and drum, facing the camera, the trumpeter turned aside. States: go → set 1.2 s (each to its spot, the
// instruments come up) → play 16 s (a march at 120 beats a minute: they sway, the sticks strike, a note rises from the trumpet or the tuba
// on every beat) → bow 2 s (the instruments go down and shrink away) → off. The notes face the camera. After a second of the march near the
// view it goes in the chronicle, with a message. The march itself is not ported, the notes' random is kept. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BrassBand : CompanyScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "play", "bow" };
        public static readonly double[] SX = { -.36, 0, .36 }, SZ = { -.03, .07, -.03 };
        const double BEAT = .5;
        static readonly double[] INK = Evening.Lin(0x2c2433);
        protected override string Hook => "ork316";
        public readonly Part Trumpet, Tuba, Drum, Sticks, Notes;
        sealed class Note { public double X, Y, Z, T, Ph, S; }
        readonly List<Note> notes = new List<Note>();
        public int Rising => notes.Count;
        public int Hb = -1;                            // the half-beat of the march, 0..63
        double[] bell, horn;                           // where the trumpet's and the tuba's notes come out

        public BrassBand(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 316) : base(land, lands, sites, folk, seed)
        {
            Cool = 150; Trumpet = NewPart("rs_ork_trumpet", 1, true); Tuba = NewPart("rs_ork_tuba", 1, true); Drum = NewPart("rs_ork_drum", 1, true); Sticks = NewPart("rs_ork_stick", 2, false); Notes = NewSheet("rs_ork_note", 12);
        }

        protected override double LookY => .2;
        protected override double Again => 25;
        static readonly double[] LX = Row(), LZ = { -.5, -.2, .2 };
        static double[] Row() { var L = new List<double>(); for (double lx = -.6; lx <= .61; lx += .3) L.Add(lx); return L.ToArray(); }
        public override bool Start(bool any)
        {
            if (St != "off" || !any && !Ok() || !Muster(any, LX, LZ, SX, SZ, 3, 8)) return false;
            Hb = -1; bell = horn = null; notes.Clear(); return true;
        }
        protected override void End() { Dismiss(.5, .8); St = "off"; Cool = 320 + Rand() * 160; notes.Clear(); Hide(); }

        // ORK_MEL: when in the sixteen beats a note of the trumpet comes, how high it is and how many beats it lasts; ORK_CH: the tuba's chords
        static readonly double[] MEL = { 0, 523, .45, .5, 659, .45, 1, 784, .9, 2, 659, .45, 2.5, 523, .45, 3, 587, .9, 4, 494, .45, 4.5, 587, .45, 5, 698, .9, 6, 659, .45, 6.5, 587, .45, 7, 523, .9, 8, 523, .45,
            8.5, 659, .45, 9, 784, .9, 10, 880, .45, 10.5, 784, .45, 11, 659, .9, 12, 698, .45, 12.5, 587, .45, 13, 494, .45, 13.5, 587, .45, 14, 523, 1.4 };
        static readonly int[] CH = { 0, 0, 1, 0, 0, 0, 1, 0 };
        void Play(int hb)                              // the trumpet's tune, the tuba on the beats, the drum on every half-beat (step U629)
        {
            double mb = hb / 2.0 % 16; int ch = CH[(int)(mb / 2)];
            for (int k = 0; k < MEL.Length; k += 3) if (MEL[k] == mb) { double d = MEL[k + 2] * BEAT; Beep(MEL[k + 1], d, .006, "square"); Beep(MEL[k + 1], d * 1.1, .009, "triangle"); }
            if (hb % 2 == 0) { double low = hb % 4 == 0 ? ch != 0 ? 98 : 131 : ch != 0 ? 147 : 98; Beep(low, .34, .018, "triangle"); Beep(low * 2, .2, .004, "sine"); }
            Hiss(2600, 1500, hb % 2 != 0 ? .05 : .08, hb % 2 != 0 ? .012 : .026, .8); if (hb % 2 == 0) Beep(185, .06, .008, "triangle", 125);
        }

        // orkEv: a note rises on each beat, from the trumpet and the tuba by turns
        void Beat(int hb)
        {
            var B = hb % 4 == 0 ? bell : hb % 2 == 0 ? horn : null;
            if (B != null && notes.Count < 12 && !Reduced) { var n = new Note { X = B[0], Y = B[1], Z = B[2], Ph = Rand() * 6.28 }; n.S = .8 + Rand() * .35; notes.Add(n); }
        }

        static double Lift(double x) => Math.Pow(Math.Sin(Math.PI * (x % 1)), 1.4);

        public override void Update(double dt, double t)
        {
            if (Meeting(dt, "set", 1.2)) return;
            if (Broken) { End(); return; }
            foreach (var f in Band) f.Wait = 99;
            var hand = new double[3][]; for (int q = 0; q < 3; q++) hand[q] = Body(Band[q], true);   // the instruments follow the residents as they were last drawn
            U += dt; string st = St; double e = Math.Min(1, U / Dur), m = Reduced ? .4 : 1, b = st == "play" ? U / BEAT : 0, up = 1, g = 1, bow = 0, slide = 0; bool play = st == "play", near = NearCam(C) && CamDist() < 38;
            if (st == "set") { slide = SStep(0, .6, e); up = SStep(.45, 1, e); g = SStep(0, .35, e); }
            else if (st == "bow") { up = 1 - SStep(0, .25, e); bow = Math.Sin(Math.PI * SStep(.12, .7, e)); g = 1 - SStep(.75, 1, e); }

            // the residents: to their spots, facing the view, swaying on the beat, bowing at the end
            for (int q = 0; q < 3; q++)
            {
                var f = Band[q]; if (st == "set") { var p = In(SX[q], SZ[q]); f.X = Ax[q] + (p[0] - Ax[q]) * slide; f.Z = Az[q] + (p[1] - Az[q]) * slide; }
                var fw = KnW(q != 0 ? -SX[q] * .35 : -.7, -1, 0, 0, Ry); f.Rot += Wrap(Math.Atan2(fw[0], fw[1]) - f.Rot) * Math.Min(1, dt * 8);
                double rx = (q == 0 ? -.06 + .03 * Math.Sin(Math.PI * b * .25) : q == 1 ? .03 : .14) * up * m * (1 - bow) + .5 * bow, rz = play ? Math.Sin(Math.PI * b * .5 + q * 1.2) * .05 * m : 0;
                f.RotX += (rx - f.RotX) * Math.Min(1, dt * 10); f.RotZ += (rz - f.RotZ) * Math.Min(1, dt * 10); f.SitY = play ? -.008 * m * (1 - Math.Abs(Math.Cos(Math.PI * b))) : 0;
            }
            if (st == "set" && e >= 1) { Next("play", 32 * BEAT); Hb = -1; } else if (play && e >= 1) Next("bow", 2); else if (st == "bow" && e >= 1) { End(); return; }

            // the trumpet at the lips (hanging down while they do not play), the tuba at the chest, the drum on its strap with two sticks
            Hide(); g = Math.Max(.001, g); var S = M4.S(g, g, g);
            var M = M4.Mul(hand[0], M4.T(.07 - .07 * up, .19 + (.355 - .19) * up, .07 + (.075 - .07) * up), M4.RX(1.15 + (-.22 + .05 * Math.Sin(Math.PI * b * .5) - 1.15) * up), S); Trumpet.Add(M); bell = At(M, 0, 0, .19); bell[1] += .02;
            M = M4.Mul(hand[1], M4.T(0, .15 + .05 * up, .15), M4.RZ(-.18 * up), S); Tuba.Add(M); horn = At(M, -.1, .16, -.035);
            Drum.Add(M4.Mul(hand[2], M4.T(0, .16, .145), M4.RX(.35), S));
            for (int k = 0; k < 2; k++)
            {
                double a = play ? .72 - (k != 0 ? .6 : .78) * Lift(b + (k != 0 ? .5 : 0)) * m : 1.1 + (.72 - .25 - 1.1) * up;
                Sticks.Add(M4.Mul(hand[2], M4.T(k != 0 ? -.042 : .042, .25, .08), M4.RY(k != 0 ? .12 : -.12), M4.RX(a), S));
            }
            if (play)
            {
                int to = (int)Math.Floor(U / (BEAT / 2)); while (Hb < to && Hb < 63) { Beat(++Hb); if (near) Play(Hb); }
                if (!Said && near && U > 1) { Said = true; Tell("ork1", "Жители играют марш на трубе, тубе и барабане"); }   // «Во дворе впервые играл духовой оркестр»
            }
            for (int k = notes.Count - 1; k >= 0; k--) { var n = notes[k]; n.T += dt; if (n.T > 1.9) notes.RemoveAt(k); }
            var cam = CamQ();
            foreach (var n in notes)
                Notes.Add(M4.Bill(n.X + Math.Sin(n.T * 2.6 + n.Ph) * .035, n.Y + .03 + n.T * .14, n.Z, cam, .25 * Math.Sin(n.T * 3 + n.Ph), Math.Max(.001, n.S * SStep(0, .2, n.T) * (1 - SStep(1.4, 1.9, n.T)))), INK);
        }
    }
}
