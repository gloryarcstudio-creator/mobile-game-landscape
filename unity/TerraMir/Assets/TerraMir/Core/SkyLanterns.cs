// Step U1177: the sky lanterns of the summer bonfire. On the page they came out of the air beside the fire, small boxes of one colour, rose for seventeen seconds and shrank to nothing. From ArtRevision 455 whoever
// stands at the fire unfolds one, holds it between the hands till the flame has filled it, lifts it and lets go; it rises more and more slowly, drifts with the wind and goes out far up, a small light by then.
// The model (own_lantern) is paper in eight gores over a hoop with a flame on a wire; Shaders/Lantern lights it from within.
using System;

namespace TerraMir.Core
{
    public sealed partial class SummerBonfire
    {
        public const double HOLD = 3.4, LIFT = .9, ALOFT = 52, CEILING = 11;      // how long it is held, the last of that lifting it; how long it flies, how high it can get
        const double LOW = .218, HIGH = .400, FORE = .182;                       // its middle over the feet while it is held, when it is let go; how far in front

        void Launch(double dt, double t)
        {
            bool calm = Shown && EveNow > .5 && !(RainK() > 0);
            if (calm && (Let -= dt) <= 0)
            {
                Goer who = null; int held = 0, n = 0; foreach (var q in Lanterns) if (q.By != null) held++;
                if (held < 2 && Lanterns.Count < LANTERNS) foreach (var g in Goers) if (g.There && !Lanterns.Exists(q => q.By == g.F) && Rand() * ++n < 1) who = g;
                Let = who == null ? .5 : 1.2 + Rand() * 1.8;
                if (who != null) { who.Stay = Math.Max(who.Stay, HOLD + 1.6); Lanterns.Add(new Lantern { By = who.F, Vy = .30 + Rand() * .10, Ph = who.F.Rot }); Tell("lant1", "Жители запускают в небо фонарики"); }
            }
            double wind = WindS != null ? WindS() : .2, wa = WindA();
            for (int k = Lanterns.Count - 1; k >= 0; k--)
            {
                var q = Lanterns[k]; q.Life += dt;
                if (q.By != null)
                {
                    var f = q.By; double up = Math.Max(0, Math.Min(1, (q.Life - HOLD + LIFT) / LIFT)); up = up * up * (3 - 2 * up); Folk.Drawn(f, out double gx, out double gy, out double gz);
                    bool gone = !Goers.Exists(g => g.There && g.F == f); if (gone && q.Life < HOLD - LIFT) { Lanterns.RemoveAt(k); continue; }      // called away: it is folded up again
                    if (!gone) { q.X = gx + Math.Sin(f.Rot) * FORE; q.Z = gz + Math.Cos(f.Rot) * FORE; q.Y = gy + LOW + (HIGH - LOW) * up; q.Ph = f.Rot; }
                    if (gone || q.Life >= HOLD) { q.By = null; q.From = q.Y; q.Life = HOLD; }
                    continue;
                }
                double since = q.Life - HOLD; if (since > ALOFT) { Lanterns.RemoveAt(k); continue; }
                double lift = q.Vy * Math.Min(1, .35 + since / 3) * Math.Max(.06, 1 - (q.Y - q.From) / CEILING), drift = Math.Min(1, since / 6) * (.05 + .14 * wind);
                q.Y += lift * dt; q.X += (Math.Cos(wa) * drift + Math.Sin(t * .5 + q.Ph) * .04) * dt; q.Z += (Math.Sin(wa) * drift + Math.Cos(t * .4 + q.Ph) * .04) * dt;
            }
            for (int k = 0; k < Lanterns.Count; k++)
            {
                var q = Lanterns[k]; double since = q.Life - HOLD, open = Math.Min(1, q.Life / .7), lean = q.By != null ? 0 : Math.Min(1, since / 2) * .09, s = Math.Max(.01, (.35 + .65 * open * (2 - open)) * Math.Min(1, (ALOFT - since) / 5));
                var m = M4.Xyz(q.X, q.Y, q.Z, Math.Cos(t * .9 + q.Ph) * lean, q.Ph, Math.Sin(t * 1.3 + q.Ph) * lean, s); Lit.Add(m);
                var l = Lights[2 + k]; l.On = true; l.X = q.X; l.Y = q.Y - .02; l.Z = q.Z; l.Size = 1.5 * s; l.Alpha = .26 * open; l.Walks = q.By != null; l.Far = q.By != null ? 1.5 : 0; l.Power = q.By != null ? .8 * open : 0;
            }
        }
    }

    public static partial class Herds
    {
        const double HOOP = -.1040, FULLEST = .1080;
        // the paper of a gore: between two seams it swells, along a seam it is drawn in
        static double Gore(double w) { double u = w / (2 * Math.PI) * 8; u -= Math.Floor(u); return 1 - .055 * Math.Pow(Math.Abs(2 * u - 1), 2.2); }
        static double PaperWide(double y) { double u = Math.Max(0, Math.Min(1, (y - HOOP) / (.045 - HOOP))); return .0600 + (FULLEST - .0600) * Math.Pow(Math.Sin(u * Math.PI / 2), .85); }
        static double[] Rice(double y, double w) { double u = w / (2 * Math.PI) * 8; u -= Math.Floor(u); double seam = Math.Min(u, 1 - u); double[] c = C(1, .93, .82); return Lit(c, (seam < .035 ? .62 : 1) * (.96 + .04 * Math.Sin(w * 5 + y * 60))); }

        internal static void PaperLantern(Sculpt m)
        {
            const int ROWS = 12, ROUND = 48; var row = new double[ROWS + 1, 2]; for (int k = 0; k <= ROWS; k++) { double y = HOOP + (.0900 - HOOP) * k / ROWS; row[k, 0] = y <= .045 ? PaperWide(y) : Math.Sqrt(Math.Max(0, 1 - Math.Pow((y - .045) / .1120, 2))) * FULLEST; row[k, 1] = y; }
            Turn(m, row, ROUND, (k, w) => Rice(row[k, 1], w), (k, w) => 1 + (Gore(w) - 1) * Math.Min(1, k / 3.0));
            double[] cane = C(.34, .200, .085); int around = 24; for (int k = 0; k < around; k++) { double a = 2 * Math.PI * k / around, b = 2 * Math.PI * (k + 1) / around; m.Stick(new[] { C(.0605 * Math.Cos(a), HOOP, .0605 * Math.Sin(a)), C(.0605 * Math.Cos(b), HOOP, .0605 * Math.Sin(b)) }, new[] { .0032, .0032 }, cane, _ => 1, 5); }
            foreach (double a in new[] { .4, .4 + Math.PI / 2 }) m.Stick(new[] { C(-.0600 * Math.Cos(a), HOOP, -.0600 * Math.Sin(a)), C(.0600 * Math.Cos(a), HOOP, .0600 * Math.Sin(a)) }, new[] { .0011, .0011 }, C(.20, .18, .16), _ => 1, 4);
            Orb(m, C(0, HOOP + .0050, 0), .0120, .0060, .0120, v => C(.42, .20, .06), 8, 5);                                                                                          // what burns
            Turn(m, new[,] { { 0.0, HOOP + .0060 }, { .0100, HOOP + .0100 }, { .0125, HOOP + .0190 }, { .0090, HOOP + .0330 }, { .0040, HOOP + .0470 }, { 0, HOOP + .0580 } }, 10, (k, w) => C(1, .98, .90));      // its flame
            const int TOP = 8; var dome = new double[TOP + 1, 2]; for (int k = 0; k <= TOP; k++) { double a = Math.Asin((.0900 - .045) / .1120), b = a + (Math.PI / 2 - a) * k / TOP; dome[k, 0] = k == TOP ? 0 : Math.Cos(b) * FULLEST; dome[k, 1] = .045 + .1120 * Math.Sin(b); }
            Turn(m, dome, ROUND, (k, w) => Rice(dome[k, 1], w), (k, w) => Gore(w));
        }
    }
}
