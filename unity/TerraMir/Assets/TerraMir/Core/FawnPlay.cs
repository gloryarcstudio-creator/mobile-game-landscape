// The fawn plays round its mother (step U433), the prototype's FWN (fwnSide, fwnStart, fwnEnd, fwnTick), hooked into the red deer
// of step U419 (RedDeer.Fawn): when the fawn is idle near its mother and the herd is not running, with Cool spent (60 to 120 s
// after a game, the first after 30) it may (four times in ten) start: 1.5 to 2.5 laps round her at .6 to .9, either way, at run
// speed (if no more than two of twelve points on that circle are off the wild ground or more than a level off hers, and the fawn
// is within 1.2 of her); its run target stays .35 rad ahead on the circle, and a step it cannot take for .4 s ends the laps (so
// do 20 s). She stands and watches (listening). Then it walks to her side (.2 out, .05 back) and suckles 4 to 6 s facing her
// tail, head up, while she grazes in place. A fright ends the game at once. The chronicle the first time it suckles near the
// view. Looks only: nothing is saved; the deer draw it.
using System;

namespace TerraMir.Core
{
    public sealed class FawnPlay
    {
        public const string CHRON = "fwn366";       // «Оленёнок набегался вокруг мамы и пьёт молоко»
        public const string SEEN_T = "Оленёнок набегался вокруг мамы и пьёт молоко";

        public enum Stage { Run, Go, Nurse }
        // m.play: the stage, the angle on the circle, the way round (1 or -1), the circle's radius, the turn left (rad), the
        // stage's clock, how long the run has been stuck, how long it suckles
        public sealed class Game { public Stage St; public double Ang, Dir, R, Left, T, Stuck, Dur; }

        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // FWN
        public double Cool = 30;
        public int N, Laps, Nurses, Ground, Tries;
        public string Why = "";                     // why the last try did not start: "busy", "far", "ground"
        public bool Said;
        readonly LandShape land; readonly RedDeer deer;

        public FawnPlay(LandShape land, RedDeer deer, int seed = 366)
        {
            this.land = land; this.deer = deer;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);

        // fwnSide(mom): the fawn's place at her side, .2 out and .05 back
        public static double[] Side(RedDeer.Animal mom)
        {
            double sx = Math.Cos(mom.A), sz = -Math.Sin(mom.A), bx = -Math.Sin(mom.A), bz = -Math.Cos(mom.A);
            return new[] { mom.X + sx * .2 + bx * .05, mom.Z + sz * .2 + bz * .05 };
        }

        // the try in updateDeer347: (++FWN.tries, fwnStart(m, mom))
        public bool Try(RedDeer.Animal m, RedDeer.Animal mom) { Tries++; return Start(m, mom); }

        // fwnStart(m, mom)
        public bool Start(RedDeer.Animal m, RedDeer.Animal mom)
        {
            Why = "";
            if (m == null || mom == null || deer.RunT > 0 || m.Run || mom.Run || mom.Drink != null || m.Play != null) { Why = "busy"; return false; }
            if (TerraMath.JsHypot(m.X - mom.X, m.Z - mom.Z) > 1.2) { Why = "far"; return false; }
            double r = .6 + Rand() * .3, dir = Rand() < .5 ? 1 : -1, a0 = Math.Atan2(m.X - mom.X, m.Z - mom.Z);
            int bad = 0;
            for (int q = 0; q < 12; q++)
            {
                double a = a0 + dir * q * .524, x = mom.X + Math.Sin(a) * r, z = mom.Z + Math.Cos(a) * r;
                if (!deer.Life(CellAt(x, z), true) || Math.Abs(land.Heights[CellAt(x, z)] - land.Heights[CellAt(mom.X, mom.Z)]) > 1) bad++;
            }
            if (bad > 2) { Why = "ground"; Ground++; return false; }
            m.Play = new Game { St = Stage.Run, Ang = a0, Dir = dir, R = r, Left = (1.5 + Rand()) * 6.283, T = 0, Stuck = 0 };
            m.T = 99; mom.Tx = mom.X; mom.Tz = mom.Z; mom.Br = 3; mom.T = 99;
            N++;
            return true;
        }

        // fwnEnd(m, mom)
        void End(RedDeer.Animal m, RedDeer.Animal mom)
        {
            m.Play = null; m.T = 1 + Rand() * 2; m.Run = false; m.Tx = m.X; m.Tz = m.Z;
            if (mom != null) { mom.T = 1 + Rand() * 3; if (mom.Br == 3 || mom.Br == 2) mom.Br = 2; }
            Cool = 60 + Rand() * 60;
        }

        // fwnTick(m, mom, dt)
        public void Tick(RedDeer.Animal m, RedDeer.Animal mom, double dt)
        {
            var P = m.Play;
            if (mom == null || deer.RunT > 0) { m.Play = null; m.T = 1; if (mom != null && mom.T > 50) mom.T = 1; Cool = 40; return; }
            P.T += dt;
            if (P.St == Stage.Run)
            {
                double w = 1.49 / P.R;
                P.Ang += P.Dir * w * dt * Math.Min(1, TerraMath.JsHypot(m.X - mom.X - Math.Sin(P.Ang) * P.R, m.Z - mom.Z - Math.Cos(P.Ang) * P.R) < .3 ? 1 : .3);
                P.Left -= w * dt;
                double a = P.Ang + P.Dir * .35, x = mom.X + Math.Sin(a) * P.R, z = mom.Z + Math.Cos(a) * P.R;
                int c = CellAt(x, z);
                if (!deer.Life(c, true) || Math.Abs(land.Heights[c] - land.Heights[CellAt(m.X, m.Z)]) > 1) P.Stuck += dt;
                else { m.Tx = x; m.Tz = z; m.Run = true; }
                mom.Tx = mom.X; mom.Tz = mom.Z; mom.Br = 3; mom.T = 99;
                if (P.Left <= 0 || P.Stuck > .4 || P.T > 20)
                {
                    Laps++; P.St = Stage.Go; P.T = 0; m.Run = false;
                    var s0 = Side(mom); m.Tx = s0[0]; m.Tz = s0[1];
                }
                return;
            }
            if (P.St == Stage.Go)
            {
                var s1 = Side(mom); m.Tx = s1[0]; m.Tz = s1[1]; m.Run = false; mom.Tx = mom.X; mom.Tz = mom.Z; mom.T = 99;
                if (TerraMath.JsHypot(s1[0] - m.X, s1[1] - m.Z) < .05 || P.T > 6) { P.St = Stage.Nurse; P.T = 0; P.Dur = 4 + Rand() * 2; Nurses++; }
                return;
            }
            // nursing: beside her, facing her tail, head up under her belly
            var s2 = Side(mom);
            m.Tx = m.X; m.Tz = m.Z;
            m.X += (s2[0] - m.X) * Math.Min(1, dt * 3); m.Z += (s2[1] - m.Z) * Math.Min(1, dt * 3);
            double da = mom.A + Math.PI - m.A;
            while (da > Math.PI) da -= 6.283;
            while (da < -Math.PI) da += 6.283;
            m.A += da * Math.Min(1, dt * 3);
            m.Br = 3; m.T = 99; mom.Tx = mom.X; mom.Tz = mom.Z; mom.Br = 2; mom.T = 99;
            if (!Said && TerraMath.JsHypot(m.X - CamX(), m.Z - CamZ()) < 12 && CamDist() < 34)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
            if (P.T >= P.Dur) End(m, mom);
        }
    }
}
