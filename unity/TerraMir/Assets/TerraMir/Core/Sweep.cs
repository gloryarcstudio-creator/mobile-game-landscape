// The well sweep (step U58), the prototype's shGet, shTip, shdFolk and updateShadoofs without their sound. A resident
// (one at a time, 15..20 s, not late in the evening) pulls the long pole down over 2.2 s, leaning into it, so the bucket
// goes into the well; holds it there while it fills (.8 s, the pole trembling), lets it rise again over 2.4 s while the
// full bucket spills drops back, and rests at the top (1.6 s, straightening up); a draw every 7 s. Each draw is counted;
// the first is told once (chronOnce shd1), and now and then near the camera. Near the end of the visit the resident lets
// go only at the top. A pole no one holds swings back to the top on a spring. The place is in Core/Folk.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Sweep : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const string SHD_TOAST = "Житель набирает воду колодцем-журавлём";
        public const double SH_UP = .45, SH_DOWN = -.55, SH_LONG = .62;
        public static readonly double[] SH_PIV = { 0, .95, -.32 };   // where the pole turns on its post

        public sealed class Pole { public double Th = SH_UP, V; public bool Held; }   // shS: the pole's tilt, its swing, held this frame

        public readonly Dictionary<int, Pole> ShS = new Dictionary<int, Pole>();
        public int ShN;
        public Func<int, bool> NearCam;                  // nearCam(c)
        public Drops Drops;                              // rbDrop
        public event Action<string, float> Toast;
        readonly Folk folk; readonly LandShape land; readonly Lands lands; readonly Decor decor; readonly Random rnd;

        public Sweep(Folk folk, LandShape land, Lands lands, Decor decor, int seed = 29)
        {
            this.folk = folk; this.land = land; this.lands = lands; this.decor = decor; rnd = new Random(seed);
            folk.ShdFolk = ShdFolk;
        }

        double R() => rnd.NextDouble();

        // shGet(c)
        public Pole Get(int c)
        {
            if (!ShS.TryGetValue(c, out var S)) { S = new Pole(); ShS[c] = S; }
            return S;
        }

        // shTip(th): the end of the pole, where the rope hangs, on the decoration (x is 0)
        public static void Tip(double th, out double y, out double z) { y = SH_PIV[1] + SH_LONG * Math.Sin(th); z = SH_PIV[2] + SH_LONG * Math.Cos(th); }

        // shdFolk(f): pull down, hold while it fills, let it rise spilling, rest
        public void ShdFolk(Folk.Person f, double dt)
        {
            int c = f.RestC; var S = Get(c); f.ShT += dt;
            double v = f.ShT % 7, Rg = SH_UP - SH_DOWN, th; int cyc = (int)Math.Floor(f.ShT / 7);
            if (f.Wait < 1.2 && v < .3) { f.RotX = 0; return; }
            if (v < 2.2)
            {
                double e = v / 2.2; th = SH_UP - Rg * e * e * (3 - 2 * e); f.RotX = .1 + .16 * e;
                if (v - dt <= 0 && NearCam != null && NearCam(c)) this.Beep(150, .6, .007, "sawtooth", 118);   // the pole creaks
            }
            else if (v < 3)
            {
                th = SH_DOWN + Math.Sin((v - 2.2) * 9) * .015; f.RotX = .26;
                if (f.ShC != cyc)
                {
                    f.ShC = cyc; ShN++; if (NearCam != null && NearCam(c)) this.Beep(320, .25, .02, "sine", 120);
                    if (folk.ChronOnce("shd1") || NearCam != null && NearCam(c) && R() < .25) Toast?.Invoke(SHD_TOAST, 3.2f);
                }
            }
            else if (v < 5.4)
            {
                double e = (v - 3) / 2.4; th = SH_DOWN + Rg * e * e * (3 - 2 * e); f.RotX = .26 - .2 * e;
                if (R() < dt * 9)
                {
                    Tip(th, out double ty, out double tz);
                    double lx = (R() - .5) * .06, lz = tz + (R() - .5) * .06;
                    decor.Local(c, lx, ty - .47, lz, out double x, out double y, out double z);
                    Drops?.Add(x, y, z, 0, 0, land.CurY[c] + .2);
                }
            }
            else { th = SH_UP; f.RotX = v < 6.3 ? .34 : 0; }
            S.Th = th; S.V = 0; S.Held = true;
        }

        // updateShadoofs: a pole no one held this frame swings back to the top (a spring of 14, damped 3)
        public void Update(double dt)
        {
            foreach (int c in folk.CellsOf(Folk.T_SWEEP))
            {
                if (lands.Hidden(c)) continue;
                var S = Get(c);
                if (!S.Held) { S.V += (-14 * (S.Th - SH_UP) - 3 * S.V) * dt; S.Th += S.V * dt; }
                S.Held = false;
            }
        }

        // the rope's sway in the wind (updateShadoofs)
        public static double RopeSway(double t, int c, double windS) => Math.Sin(t * 1.3 + c) * .04 * (.3 + windS);
    }
}
