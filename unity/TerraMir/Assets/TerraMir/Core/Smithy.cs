// The anvil and the grindstone (step U55), the prototype's smithFolk, hamAngle, updateSmith, grindFolk and updateGrind
// without their sound. At the anvil a resident (one at a time, 14..22 s; the rain comes with the weather) hammers a
// horseshoe: the hammer is raised slowly and brought down once a turn (1.15 a second), each blow throws seven sparks and
// cools the shoe from glowing orange toward iron grey; the coals in the forge glow while it is hot (heating in 3 s,
// cooling in 30 s, brighter in the evening). The first horseshoe is told once (chronOnce smith1). At the grindstone a
// resident (one at a time, 12..18 s) turns the stone and holds an axe to it for most of each turn, throwing sparks
// away from the stone; the first axe is told once (chronOnce grind1). Both tell it now and then near the camera. The
// sparks (80 at most) fall and fade. The places are in Core/Folk.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Smithy : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const string SMITH_TOAST = "У наковальни выковали подкову", GRIND_TOAST = "Житель наточил топор на точильном круге";
        public const int SPK = 80;                                   // sparks at most
        public const int SHOE_HOT = 0xff8a30, SHOE_COLD = 0x4a4a4e;

        public sealed class Anvil { public double Heat, Shoe; }      // anvS: the forge's heat, how far the shoe is beaten
        public sealed class Stone { public double A, W; }            // grS: the stone's turn and speed
        public sealed class Spark { public double X, Y, Z, Vx, Vy, Vz, T, L; }

        public readonly Dictionary<int, Anvil> AnvS = new Dictionary<int, Anvil>();
        public readonly Dictionary<int, Stone> GrS = new Dictionary<int, Stone>();
        public readonly List<Spark> Sparks = new List<Spark>();
        public int SmithN, StrikeN, GrSparks, GrMade;
        double grTone;                                   // till the grindstone is next heard
        public Func<int, bool> NearCam;                  // nearCam(c)
        public event Action<string, float> Toast;
        readonly Folk folk; readonly Lands lands; readonly Decor decor; readonly Random rnd;

        public Smithy(Folk folk, Lands lands, Decor decor, int seed = 17)
        {
            this.folk = folk; this.lands = lands; this.decor = decor; rnd = new Random(seed);
            folk.AnvSat = AnvSat; folk.SmithFolk = SmithFolk; folk.GrindFolk = GrindFolk;
        }

        double R() => rnd.NextDouble();
        bool Near(int c) => NearCam != null && NearCam(c);
        static double Frac(double v) => v - Math.Floor(v);

        // ---------- the anvil ----------

        // sit(f) at the anvil: a new horseshoe
        void AnvSat(int c)
        {
            if (!AnvS.TryGetValue(c, out var A)) { A = new Anvil(); AnvS[c] = A; }
            A.Shoe = 0;
        }

        // smithFolk(f): the forge heats up; a blow each time the swing comes round (once the hammer is down, while more
        // than 1.2 s are left), leaning into it at the end of the swing
        public void SmithFolk(Folk.Person f, double dt, double t)
        {
            int c = f.RestC;
            if (!AnvS.TryGetValue(c, out var A)) { f.Wait = Math.Min(f.Wait, .2); return; }
            A.Heat = Math.Min(1, A.Heat + dt / 3);
            double p = Frac(t * 1.15 + f.Ph);
            f.RotX = .05 + (p > .7 ? .06 : 0);
            if (p < f.HamP && f.Wait > 1.2)
            {
                StrikeN++; A.Shoe = Math.Min(1, A.Shoe + .08);
                decor.Local(c, 0, .31, 0, out double x, out double y, out double z);
                for (int k = 0; k < 7 && Sparks.Count < SPK; k++)
                {
                    double a = R() * 6.283, sp = .35 + R() * .55;
                    Sparks.Add(new Spark { X = x, Y = y, Z = z, Vx = Math.Cos(a) * sp, Vz = Math.Sin(a) * sp, Vy = .4 + R() * .8, L = .3 + R() * .35 });
                }
                if (Near(c)) { double q = Voice.Luck() * .06; this.Beep(1320 * (1 + q), .16, .016, "triangle"); this.Beep(2640 * (1 + q), .09, .006); }
            }
            f.HamP = p;
            if (f.Wait < 1.2 && !f.ShoeDone)
            {
                f.ShoeDone = true; SmithN++;
                if (folk.ChronOnce("smith1") || Near(c) && R() < .35) Toast?.Invoke(SMITH_TOAST, 3.2f);
            }
        }

        // hamAngle(f, t): the hammer's turn about x in the hand, raised over .7 of the swing and brought down in the rest
        public static double HamAngle(double p) => p < .7 ? .1 - 1.05 * Math.Sin(Math.PI * .5 * p / .7) : -.95 + 1.05 * Math.Pow((p - .7) / .3, 2);
        public static double HamAngle(Folk.Person f, double t) => HamAngle(Frac(t * 1.15 + f.Ph));

        public bool SmithBusy(int c) => folk.People.Exists(f => f.Rest && f.Smith && f.RestC == c);

        // the forge's glow (anvGlow's colour, red .38 green .08 blue of it) and the shoe's colour (1 hot .. 0 cold)
        public static double GlowK(double heat, double eve, double t, int c) => heat * (.55 + .45 * eve) * (.8 + .2 * Math.Sin(t * 9 + c));
        public static double ShoeHot(double shoe) => Math.Max(0, Math.Min(1, 1 - shoe * .6));

        // ---------- the grindstone ----------

        // grindFolk(f): the blade on the stone for .72 of each turn (.45 a second), leaning in, and three sparks every
        // .09 s thrown away from the stone
        public void GrindFolk(Folk.Person f, double dt, double t)
        {
            int c = f.RestC;
            double p = Frac(t * .45 + f.Ph); bool on = p < .72;
            f.RotX = on ? .16 : .04; f.GrOn = on;
            if (on && (f.GrSp -= dt) <= 0)
            {
                f.GrSp = .09;
                bool held = Handwork.On(lands.Land); decor.Local(c, 0, held ? Toolyard.TouchY : .3, held ? Toolyard.TouchZ : -.1, out double x, out double y, out double z);
                decor.Pose(c, out _, out _, out _, out double r);
                for (int k = 0; k < 3 && Sparks.Count < SPK; k++)
                {
                    double a = r + Math.PI + (R() - .5) * 1.6, sp = .3 + R() * .5;
                    Sparks.Add(new Spark { X = x, Y = y, Z = z, Vx = Math.Sin(a) * sp, Vz = Math.Cos(a) * sp, Vy = .2 + R() * .6, L = .25 + R() * .3 });
                    GrSparks++;
                }
                if (Near(c) && (grTone -= .09) <= 0) { grTone = .18; this.Beep(1700 + Voice.Luck() * 500, .1, .003, "sawtooth", 1500); }   // the blade sings
            }
            if (f.Wait < 1.2 && !f.GrDone)
            {
                f.GrDone = true; GrMade++;
                if (folk.ChronOnce("grind1") || Near(c) && R() < .3) Toast?.Invoke(GRIND_TOAST, 3.2f);
            }
        }

        // ---------- each frame ----------

        // updateSmith and updateGrind: an anvil left alone cools (30 s) and its shoe goes back (8 s); each grindstone (60
        // at most) eases to 9 a second while turned (1.5 a second); the sparks fall (3.2) and are gone in their time
        public void Update(double dt)
        {
            foreach (int c in folk.CellsOf(Folk.T_ANVIL))
            {
                if (lands.Hidden(c) || !AnvS.TryGetValue(c, out var A)) continue;
                if (!SmithBusy(c)) { A.Heat = Math.Max(0, A.Heat - dt / 30); A.Shoe = Math.Max(0, A.Shoe - dt / 8); }
            }
            int n = 0;
            foreach (int c in folk.CellsOf(Folk.T_GRIND))
            {
                if (lands.Hidden(c) || n >= 60) continue;
                if (!GrS.TryGetValue(c, out var S)) { S = new Stone { A = R() * 6 }; GrS[c] = S; }
                var P = Grinder(c);
                S.W += ((P != null ? 9 : 0) - S.W) * Math.Min(1, dt * 1.5); S.A += S.W * dt; n++;
            }
            for (int q = Sparks.Count - 1; q >= 0; q--)
            {
                var p = Sparks[q]; p.T += dt;
                if (p.T >= p.L) { Sparks.RemoveAt(q); continue; }
                p.Vy -= 3.2 * dt; p.X += p.Vx * dt; p.Y += p.Vy * dt; p.Z += p.Vz * dt;
            }
        }

        // the resident at the grindstone on cell c, if any
        public Folk.Person Grinder(int c) => folk.People.Find(o => o.Rest && o.Grind && o.RestC == c);
    }
}
