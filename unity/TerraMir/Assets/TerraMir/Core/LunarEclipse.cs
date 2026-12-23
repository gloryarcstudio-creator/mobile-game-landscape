// The lunar eclipse (step U549), the prototype's updateEclipse243 (ECL, eclDraw, eclEnd): on a full-moon evening (the moon path's
// phase 4, its k over .6, before .75 of the day unless the evening is forced) of days with hash(day·1.7 + .3, 9.2) under .35 the
// Earth's shadow (a disc 1.6× the moon, its centre .15 low) slides across the moon in 64 s: x from −2.6 to 2.6 moon radii. The
// moon picture is drawn again every .12 s: the lit part as at full moon, the umbra copper red (deeper in the middle), a soft edge
// of .14. Cov (0..1) dims and reddens the glints and the glow (MoonPath.Cover). At totality (cov over .97), with the moon seen, the
// first time goes in the chronicle with a message (the low tone is not ported). After it the full moon picture comes back. Looks
// only, nothing is saved. Update it right after the moon path.
using System;

namespace TerraMir.Core
{
    public sealed class LunarEclipse : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U635
        public const string CHRON = "eclipse1";       // «В полнолуние было лунное затмение: луна стала медно-красной»
        public const string SAY = "Лунное затмение: луна ушла в тень Земли и покраснела";
        public Func<bool> EveForced;                  // eveForce >= 0 (null: no)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // ECL
        public bool On, Said, Force;
        public double Q, Q0, Cov, X = -9, Dt, Tot;
        public int Day = -1, N;
        public bool Redraw;                           // draw the moon picture again with Picture(X, …)
        readonly MoonPath moon;

        public LunarEclipse(MoonPath moon) { this.moon = moon; }

        // eclEnd
        void End()
        {
            On = false; Cov = 0; X = -9; Force = false;
            if (moon.Ph == 4) moon.Changed = true;     // moonDraw(.5)
        }

        public void Update(double dt, double t)
        {
            int day = (int)Math.Floor(t / Evening.DAY_LEN);
            if (!On)
            {
                if (moon.Ph == 4 && moon.K > .6 && Day != day && (Force || TerraMath.Hash(day * 1.7 + .3, 9.2) < .35)
                    && (EveForced != null && EveForced() || t % Evening.DAY_LEN / Evening.DAY_LEN < .75))
                { On = true; Day = day; Q = Q0; Q0 = 0; N++; Dt = 0; Said = false; }
                else return;
            }
            if (moon.Ph != 4 || moon.K < .05) { End(); return; }
            Q += dt / 64; if (Q >= 1) { End(); return; }
            double sx = -2.6 + 5.2 * Q; X = sx; Cov = TerraMath.Clamp((2.6 - Math.Abs(sx)) / 2, 0, 1); if (Cov > .97) Tot += dt;
            if ((Dt -= dt) <= 0) { Dt = .12; Redraw = true; }
            if (!Said && Cov > .97 && moon.Vis)
            {
                Said = true; this.Beep(196, .9, .05, "sine", 180);
                if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.8f);
            }
        }

        // eclDraw: the full moon in the Earth's shadow at x = sx, as RGBA 0..255 at pixel (i, y) of 64 × 64 (before the canvas rounds)
        public static void Picture(double sx, double i, double y, double[] o)
        {
            const double R = 1.6;
            double nx = (i - 31.5) / 30, ny = (y - 31.5) / 30, r = TerraMath.JsHypot(nx, ny);
            if (r > 1.02) { o[0] = o[1] = o[2] = o[3] = 0; return; }
            double edge = TerraMath.Clamp((1.02 - r) * 14, 0, 1), m = 1;
            foreach (var q in MARIA) if (TerraMath.JsHypot(nx - q[0], ny - q[1]) < q[2]) m *= .86;
            double lit = TerraMath.Clamp((Math.Sqrt(Math.Max(0, 1 - ny * ny)) - nx) / .1 + .5, 0, 1), ds = TerraMath.JsHypot(nx - sx, ny - .15);
            double f = TerraMath.Clamp((R + .07 - ds) / .14, 0, 1), dp = TerraMath.Clamp((R - ds) / .9, 0, 1);
            double lr = Lerp(110, 255 * m, lit), lg = Lerp(128, 246 * m, lit), lb = Lerp(160, 214 * m, lit);
            double ur = Lerp(196, 128, dp) * m, ug = Lerp(92, 40, dp) * m, ub = Lerp(52, 30, dp) * m;
            o[0] = Lerp(lr, ur, f); o[1] = Lerp(lg, ug, f); o[2] = Lerp(lb, ub, f); o[3] = 255 * edge * Lerp(.16 + .84 * lit, .82, f);
        }
        static double Lerp(double a, double b, double k) => a + (b - a) * k;
        static readonly double[][] MARIA = { new[] { -.3, -.22, .3 }, new[] { .22, .05, .26 }, new[] { -.05, .38, .2 }, new[] { .35, -.35, .14 } };
    }
}
