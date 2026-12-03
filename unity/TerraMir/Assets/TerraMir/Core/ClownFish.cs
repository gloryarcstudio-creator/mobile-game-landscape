// Clownfish in a sea anemone in the atoll's lagoon (step U304), the prototype's updateAmf427 (AMF, AMF_TIP, amfSite, amfHide, amfOk):
// the anemone stands on the lagoon cell of the coral reef whose depth is nearest .5 (at least .3), 1.5 or more from the moray's rock,
// chosen again whenever the lagoon list is made anew. Its column and 26 tentacles on two rings lean out and sway with the current;
// two clownfish (orange with white bands) circle above it, now and then turning the other way. When the reef shark (shown over half)
// comes within 1.5, or by itself every 30–50 s for 3–5 s, the tentacles half close and the fish nestle down into them. Drawn 2.1
// times true size. Shown with the reef fish (CoralReef.Ok); it fades in and out. The chronicle and a message when first seen near.
// Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class ClownFish
    {
        public const string CHRON = "amf427";       // «В лагуне атолла рыбки-клоуны живут в щупальцах актинии»
        public const string SEEN_T = "Рыбки-клоуны в актинии!";
        public const double SIZE = 2.1;             // AMF_S
        public const int NT = 26;                   // amfT's count
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.amfHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // a fish: its angle round the anemone, radius, height, turning speed, phase, and where it was drawn (x, height, z)
        public sealed class Fish { public double A, R, Y, W, Ph, X, Yy, Z; }
        // AMF_TIP: each tentacle's ring radius, angle and phase
        public static readonly double[] TIP_R = new double[NT], TIP_A = new double[NT], TIP_PH = new double[NT];
        static ClownFish()
        {
            for (int q = 0; q < NT; q++) { TIP_R[q] = q < 9 ? .022 : .046; TIP_A[q] = q < 9 ? q / 9.0 * 6.283 : (q - 9) / 17.0 * 6.283 + .2; TIP_PH[q] = q * 1.7; }
        }

        // AMF
        public double K, X, Z, Fy, Dep, T, Hn = 35, Close, Tt;
        public bool Init, Said, Hidden;             // Hidden: AMF.st is 'hide'
        public int Hides, ByShark;
        public readonly Fish[] F = { new Fish { A = 0, R = .1, Y = .13, W = 1, Ph = 0 }, new Fish { A = 3, R = .08, Y = .12, W = -1.2, Ph = 2 } };
        List<int> seen;                             // AMF.ref: the lagoon list the anemone was placed from
        // drawn while Shown: the column at BodyAt [x, y, z, size]; the tentacles at TentAt [x, y, z, turn about y, tilt about z,
        // size, height] (turned about y, then about z); the fish at FishAt [x, y, z, turn about y, 0, roll about z, size]
        public bool Shown;
        public readonly double[] BodyAt = new double[4];
        public readonly double[][] TentAt = new double[NT][], FishAt = { new double[7], new double[7] };
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark; readonly MorayEel moray;

        public ClownFish(LandShape land, CoralReef reef, ReefShark shark, MorayEel moray, int seed = 427)
        {
            this.land = land; this.reef = reef; this.shark = shark; this.moray = moray;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NT; k++) TentAt[k] = new double[7];
        }

        // amfSite()
        public void Site()
        {
            int best = -1, w = land.W; double bd = 1e9;
            foreach (int c in reef.Cells)
            {
                int i = c % w, j = c / w; double x = i + .5, z = j + .5, dp = LandShape.WATER - land.SampleY(x, z);
                double sc = (dp < .3 ? 10 : 0) + Math.Abs(dp - .5) + (moray.Init && TerraMath.JsHypot(x - moray.Rx, z - moray.Rz) < 1.5 ? 10 : 0) + .002 * TerraMath.Hash(i * 2.1, j * 1.3);
                if (sc < bd) { bd = sc; best = c; }
            }
            if (best < 0) { Init = false; return; }
            int bi = best % w, bj = best / w;
            X = bi + .35 + .3 * TerraMath.Hash(bi * 1.1, bj * 3.7); Z = bj + .35 + .3 * TerraMath.Hash(bi * 4.3, bj * .9); Fy = land.SampleY(X, Z); Dep = LandShape.WATER - Fy; Init = true;
        }

        // amfHide(sec): sec 0 for 3–5 s
        public bool Hide(double sec = 0)
        {
            if (!Init) return false;
            if (!Hidden) Hides++;
            Hidden = true; T = Math.Max(T, sec != 0 ? sec : 3 + Rand() * 2); Hn = 30 + Rand() * 20;
            return true;
        }

        public bool Ok() => Init && reef.Ok();   // amfOk

        // G.amfShark(): put the shark .7 from the anemone, in the lagoon
        public bool SharkNear()
        {
            if (!shark.Init || !Init) return false;
            for (int q = 0; q < 16; q++)
            {
                double a = q / 16.0 * 6.283, x = X + Math.Cos(a) * .7, z = Z + Math.Sin(a) * .7;
                if (shark.In(x, z)) { shark.X = x; shark.Z = z; return true; }
            }
            return false;
        }

        // updateAmf427(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!ReferenceEquals(reef.Cells, seen)) { seen = reef.Cells; if (seen.Count == 0) Init = false; else Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; return; }
            double kk = K, m = ReducedMotion ? 0 : 1, S = SIZE * kk, top = LandShape.WATER - .04;
            if (!Hold)
            {
                double dd = d * m; Tt += dd;
                if (shark.Init && shark.K > .5 && TerraMath.JsHypot(shark.X - X, shark.Z - Z) < 1.5) { if (!Hidden) ByShark++; Hide(2); }
                if (Hidden) { if ((T -= d) <= 0) Hidden = false; }
                else if ((Hn -= d) <= 0) Hide();
                bool hid = Hidden; Close += ((hid ? .55 : 0) - Close) * Math.Min(1, d * (hid ? 5 : 1.2));
                foreach (var f in F)
                {
                    if (Rand() < dd * .25) f.W = -Math.Sign(f.W) * (.6 + Rand() * .9);
                    f.A += f.W * dd * (hid ? .4 : 1);
                    double tr = hid ? .02 : .09 + .04 * Math.Sin(Tt * .7 + f.Ph), ty = hid ? .065 : .13 + .025 * Math.Sin(Tt * 1.3 + f.Ph);
                    f.R += (tr - f.R) * Math.Min(1, dd * (hid ? 6 : 1.5)); f.Y += (ty - f.Y) * Math.Min(1, dd * (hid ? 6 : 1.5));
                }
                if (!Said && !Hidden && CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                }
            }
            double bx = X + TerraMath.Wdx(X, Z), bz = Z + TerraMath.Wdz(X, Z), by = Fy - .005;
            BodyAt[0] = bx; BodyAt[1] = by; BodyAt[2] = bz; BodyAt[3] = S;
            double cl = Close;
            for (int n = 0; n < NT; n++)
            {
                double tilt = (.4 + .14 * Math.Sin(Tt * 1.3 + TIP_PH[n])) * (1 - .75 * cl) + .15 * Math.Sin(Tt * .9) * Math.Cos(TIP_A[n]), len = 1 - .55 * cl;
                var o = TentAt[n]; o[0] = bx + Math.Cos(TIP_A[n]) * TIP_R[n] * S; o[1] = by + .064 * S; o[2] = bz + Math.Sin(TIP_A[n]) * TIP_R[n] * S; o[3] = -TIP_A[n]; o[4] = -tilt; o[5] = S; o[6] = S * len;
            }
            for (int n = 0; n < 2; n++)
            {
                var f = F[n]; double x = bx + Math.Cos(f.A) * f.R * S, z = bz + Math.Sin(f.A) * f.R * S, y = Math.Min(top, by + f.Y * S), h = f.A + Math.Sign(f.W) * Math.PI / 2;
                var o = FishAt[n]; o[0] = x; o[1] = y; o[2] = z; o[3] = -h; o[4] = 0; o[5] = .12 * Math.Sin(Tt * 6 + f.Ph); o[6] = S;
                f.X = x; f.Yy = y; f.Z = z;
            }
            Shown = true;
        }
    }
}
