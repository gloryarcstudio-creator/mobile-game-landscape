// A pufferfish in the atoll's lagoon (step U298), the prototype's updateFgu421 (FGU, fguTarget, fguPuff): it keeps to the lagoon
// cells of the coral reef (looked at again whenever that list is made anew; in the lagoon as the reef shark's set says) and potters
// .14 a second to random lagoon spots, resting 1–3 s at each, its fins fluttering, .1–.16 over the floor. It puffs up when the reef
// shark (shown over half) comes within 1.2 or by itself every 30–50 s: .35 s to swell (its body 1.9 times as big, its spikes growing
// out), 3.5 s round, turning slowly and rising .1 toward the surface, then 1.5 s to go down again. Drawn 1.5 times true size. Shown
// with the reef fish (CoralReef.Ok); it fades in and out. The chronicle and a message on the first puff near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Pufferfish
    {
        public const string CHRON = "fgu421";       // «В лагуне атолла рыба-ёж раздулась в колючий шар»
        public const string SEEN_T = "Рыба-ёж раздулась в колючий шарик!";
        public const double SIZE = 1.5;             // FGU_S
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.fguHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // FGU
        public double K, X, Z, H, Tx, Tz, W = 1, P, Pn = 40, Tt, Sw, Y;
        public int Puffs, ByShark;
        public bool Init, Said;
        List<int> seen;                             // FGU.ref: the lagoon list it last looked at
        // drawn while Shown: the body at BodyAt and, while SpikesShown, the spikes at SpikesAt [x, y, z, turn, 0, width, height, depth]
        public bool Shown, SpikesShown;
        public readonly double[] BodyAt = new double[8], SpikesAt = new double[8];
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark;

        public Pufferfish(LandShape land, CoralReef reef, ReefShark shark, int seed = 421)
        {
            this.land = land; this.reef = reef; this.shark = shark;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // fguTarget(): a random lagoon spot to potter to
        void Target()
        {
            int c = reef.Pick(); if (c < 0) return;
            int w = land.W;
            Tx = c % w + .2 + .6 * Rand(); Tz = Math.Floor((double)c / w) + .2 + .6 * Rand();
        }

        // fguPuff()
        public bool Puff()
        {
            if (!Init || P > 0) return false;
            P = 5.35; Pn = 30 + Rand() * 20; Puffs++;
            return true;
        }

        // G.fguShark(): put the shark .6 from the pufferfish, in the lagoon
        public bool SharkNear()
        {
            if (!shark.Init || !Init) return false;
            for (int q = 0; q < 16; q++)
            {
                double a = q / 16.0 * 6.283, x = X + Math.Cos(a) * .6, z = Z + Math.Sin(a) * .6;
                if (shark.In(x, z)) { shark.X = x; shark.Z = z; return true; }
            }
            return false;
        }

        // updateFgu421(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt); int w = land.W;
            if (!ReferenceEquals(reef.Cells, seen))
            {
                seen = reef.Cells;
                if (seen.Count == 0) Init = false;
                else if (!Init || !shark.In(X, Z))
                {
                    int c = reef.Pick(); X = c % w + .5; Z = Math.Floor((double)c / w) + .5; H = Rand() * 6.28; Target(); Init = true;
                }
            }
            bool on = Init && reef.Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = SpikesShown = false; return; }
            double kk = K, m = ReducedMotion ? 0 : 1;
            if (!Hold)
            {
                Tt += d * m;
                if (P > 0) P = Math.Max(0, P - d);
                else
                {
                    if ((Pn -= d) <= 0) Puff();
                    else if (shark.Init && shark.K > .5 && TerraMath.JsHypot(shark.X - X, shark.Z - Z) < 1.2) { Puff(); ByShark++; }
                }
                if (!(P > 0))
                {
                    if (W > 0) W -= d;
                    else
                    {
                        double dx = Tx - X, dz = Tz - Z, L = TerraMath.JsHypot(dx, dz);
                        if (L < .08) { W = 1 + Rand() * 2; Target(); }
                        else
                        {
                            double v = Math.Min(L, .14 * d * m), nx = X + dx / L * v, nz = Z + dz / L * v;
                            if (shark.In(nx, nz)) { X = nx; Z = nz; } else Target();
                            double dh = Math.Atan2(dz, dx) - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += dh * Math.Min(1, d * 3);
                        }
                    }
                }
                if (P > 0 && !Said && CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                }
            }
            // swell: 5.35 -> 5.0 grow, 5.0 -> 1.5 round, 1.5 -> 0 shrink
            double p = P, sw = p <= 0 ? 0 : p > 5 ? (5.35 - p) / .35 : p > 1.5 ? 1 : p / 1.5, rise = sw * .1, fl = land.SampleY(X, Z), top = LandShape.WATER - .05,
                   bs = Math.Min(top - .08 * SIZE, fl + .1 + .03 * Math.Sin(Tt * .8)), y = Math.Max(fl + .06, Math.Min(top - .1 * SIZE * (1 + .9 * sw), bs + rise));
            double px = X + TerraMath.Wdx(X, Z), pz = Z + TerraMath.Wdz(X, Z), ry = -H + (p > 0 ? 0 : Math.Sin(Tt * 3) * .08 * m), S = kk * SIZE,
                   gx = 1 + .9 * sw * .75, gy = 1 + .9 * sw * 1.25, gz = 1 + .9 * sw * 1.25, turn = ry + (p > 0 ? Tt * .4 : 0);
            BodyAt[0] = px; BodyAt[1] = y; BodyAt[2] = pz; BodyAt[3] = turn; BodyAt[4] = 0; BodyAt[5] = S * gx; BodyAt[6] = S * gy; BodyAt[7] = S * gz;
            Shown = true;
            SpikesShown = sw > .05;
            if (SpikesShown)
            {
                double ss = S * (.6 + .9 * sw);
                SpikesAt[0] = px; SpikesAt[1] = y; SpikesAt[2] = pz; SpikesAt[3] = turn; SpikesAt[4] = 0; SpikesAt[5] = SpikesAt[6] = SpikesAt[7] = ss;
            }
            Sw = sw; Y = y;
        }
    }
}
