// Morning exercises in the yard (step U575), the prototype's updateExercise186 (ZY, zyStart, zyPose): once a morning. When the night goes
// (eve falls under .35) a clock of 8–20 s starts, then a place is looked for every 12 s for 70 s: by day (eve under .3), not in rain or a
// storm over .15, the camera within 44, a level patch (x ±1.1, z −1.05…+.2) within 7 of the view, slanting across it by .45. The leader
// stands at z −.8 facing the row of three (or two) at z 0. States: go → set 1 s → ex (six exercises of .7 s rest and four counts of 1.2 s,
// the jumps six of .55 s; the row lags .1–.25 s behind and swings .8–1.1 as far) → end 1.2 s (one hop together) → off. The first time near
// the view goes in the chronicle, with a message. The sounds are not ported. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class MorningExercise : CompanyScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "ex", "end" };
        static readonly string[] MOVES = { "stretch", "bend", "twist", "side", "squat", "jump" };
        static readonly double[] LZ = { -1.05, -.5, 0, .2 }, LX = Line();
        static double[] Line() { var L = new List<double>(); for (double lx = -1.1; lx <= 1.11; lx += .275) L.Add(lx); return L.ToArray(); }
        protected override string Hook => "exercise186";
        public double Pe, Dawn = -1, Morning;          // the evening a frame ago, the clock to the morning, how long a place is still looked for
        public int Ex, Beat = -1, Reps; public bool Did;       // the exercise and its count, all counts, done this morning
        double[] lag = new double[0], amp = new double[0];

        public MorningExercise(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 186) : base(land, lands, sites, folk, seed) { Cool = 60; }

        public override bool Ok() => EveNow < .3 && base.Ok();   // zyOk
        protected override bool Choosy => false;
        protected override double Heading(double cx, double cz) => base.Heading(cx, cz) + .45;
        protected override double Patience => 60;

        public override bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var L = Patches(any, LX, LZ, .3);
            for (int s = 0; s < Math.Min(4, L.Count); s++)
                for (int n = 3; n >= 2; n--)
                {
                    if (!Take(L[s], n == 3 ? new[] { 0, -.6, 0, .6 } : new[] { 0, -.35, .35 }, n == 3 ? new[] { -.8, 0, 0, 0 } : new[] { -.8, 0, 0 }, n + 1, 10)) continue;
                    lag = new double[n + 1]; amp = new double[n + 1]; amp[0] = 1; for (int k = 1; k <= n; k++) lag[k] = .1 + Rand() * .15; for (int k = 1; k <= n; k++) amp[k] = .8 + Rand() * .3;
                    Ex = 0; Beat = -1; Reps = 0; return true;
                }
            return false;
        }
        protected override void End() { Dismiss(.5, 1); St = "off"; }

        // a move at ph counts, the swing amp: the lean forward and aside, the turn, the height
        static void Move(string name, double ph, double amp, out double rx, out double rz, out double ry, out double y)
        {
            double s = Math.Sin(2 * Math.PI * ph), half = (1 - Math.Cos(2 * Math.PI * ph)) / 2; rx = rz = ry = y = 0;
            if (name == "stretch") { double k = Math.Max(0, Math.Sin(Math.PI * (ph % 1))); y = .03 * k * amp; rx = -.2 * k * amp; }
            else if (name == "bend") rx = .75 * half * amp;
            else if (name == "twist") ry = .7 * s * amp;
            else if (name == "side") rz = .35 * s * amp;
            else if (name == "squat") { y = -.07 * half * amp; rx = .2 * half * amp; }
            else { y = .1 * Math.Abs(Math.Sin(Math.PI * ph)) * amp; rz = .06 * s * amp; }
        }

        public override void Update(double dt, double t)
        {
            double eve = EveNow; if (Pe > .35 && eve <= .35 && eve < Pe) { Dawn = 8 + Rand() * 12; Did = false; } Pe = eve;
            if (St == "off")
            {
                if (Dawn >= 0 && (Dawn -= dt) < 0) { Dawn = -1; Morning = 70; Cool = 0; }
                if (Morning > 0) { Morning -= dt; if ((Cool -= dt) <= 0) { Cool = 12; if (!Did && Start(false)) { Did = true; Morning = 0; } } }
                return;
            }
            if (Meeting(dt, "set", 1)) return;
            if (Broken) { End(); return; }
            foreach (var f in Band) f.Wait = 99;
            U += dt; bool near = NearCam(C) && CamDist() < 36, rest = false; string name = null; double ph = 0, per = 1;
            if (St == "set") { if (near && Due(.2, dt)) { Beep(2200, .12, .007, "sine", 2600); Beep(2200, .18, .007, "sine", 1900, .16); } if (U >= 1) { Next("ex", 1); Ex = 0; Beat = -1; } }
            else if (St == "ex")
            {
                bool jump = Ex == MOVES.Length - 1; int counts = jump ? 6 : 4; per = jump ? .55 : 1.2;
                if (U < .7) rest = true; else { name = MOVES[Ex]; ph = (U - .7) / per; int b = (int)Math.Floor(ph); if (b != Beat && b < counts) { Beat = b; Reps++; if (near) { bool odd = b % 2 != 0; Beep(odd ? 330 : 440, .07, .007, "square", odd ? 300 : 400); } } }
                if (!Said && near && U > 1.5) { Said = true; Tell("exercise1", "Утренняя зарядка: раз-два, раз-два!"); }   // «Жители впервые делали утреннюю зарядку»
                if (U >= .7 + counts * per) { Ex++; U = 0; Beat = -1; if (Ex >= MOVES.Length) { Next("end", 1); if (near) { Beep(523, .12, .01, "triangle", 660); Beep(784, .18, .01, "triangle", 988, .14); } } }
            }
            else if (St == "end" && U >= 1.2) { End(); Cool = 240 + Rand() * 120; return; }

            double k = Math.Min(1, dt * (rest ? 5 : 14)); var fw = KnW(0, 1, 0, 0, Ry);
            for (int q = 0; q < Band.Count; q++)
            {
                var f = Band[q]; int row = Band.Count - 1; var p = q == 0 ? In(0, -.8) : In(row == 3 ? (q - 2) * .6 : q == 1 ? -.35 : .35, 0); f.X += (p[0] - f.X) * .25; f.Z += (p[1] - f.Z) * .25;
                double rx = 0, rz = 0, ry = 0, y = 0;
                if (name != null) { Move(name, Math.Max(0, ph - lag[q] / per), amp[q], out rx, out rz, out ry, out y); if (Reduced) { rx *= .5; rz *= .5; ry *= .5; y *= .5; } }
                else if (St == "end") { double u = U - lag[q]; y = u > 0 && u < .5 ? .12 * Math.Sin(Math.PI * u / .5) : 0; }
                f.Rot = Math.Atan2(fw[0], fw[1]) + (q == 0 ? 0 : Math.PI) + ry; f.RotX += (rx - f.RotX) * k; f.RotZ += (rz - f.RotZ) * k; f.SitY += (y - f.SitY) * Math.Min(1, dt * 20);
            }
        }
    }
}
