// A moray eel in the atoll's reef (step U300), the prototype's updateMrn423 (MRN, mrnSite, mrnPt, mrnSnap, mrnHide, mrnOk): its rock is
// on the lagoon cell whose depth is nearest .6 (at least .38, so the rock stays under water), chosen again whenever the lagoon list
// is made anew, with its dark hole facing the lagoon's middle. The eel leans out of the hole (8 olive neck balls and a head with a
// jaw hinged at its back), sways and slowly opens and closes its mouth as morays breathe. It hides (pulls back in) when the reef
// shark comes within 1.6 of the rock, or by itself every 30–50 s for 4–7 s; it snaps (a .6 s lunge with a wide bite and a click when
// near) when a reef fish passes within .35 of its head (then not for 6 s; that school scatters) or every 18–30 s. Drawn 1.4 times
// true size. Shown with the reef fish (CoralReef.Ok); it fades in and out. The chronicle and a message when first seen out near.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class MorayEel
    {
        public const string CHRON = "mrn423";       // «В рифе атолла из норки в камне выглядывает мурена»
        public const string SEEN_T = "Из камня в бухте выглянула мурена!";
        public const double SIZE = 1.4;             // MRN_S
        public const int NN = 8;                    // mrnN's neck balls
        public static readonly int[] COL = { 0x5e7a2e, 0x748c34, 0x4c6624, 0x6a8030, 0x56702a, 0x80963c, 0x506a26, 0x6a8030 };   // MRN_COL
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.mrnHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Out, Hide, Snap }

        // MRN
        public double K, Rx, Rz, Fy, Hd, Dep, L, T, Hn = 40, Sn = 22, Cd, Tt, B, Hx, Hz, Hy, H;
        public Doing St;
        public int Snaps, ByFish, Hides, ByShark, Segs;
        public bool Init, Said, Clk;
        List<int> seen;                             // MRN.ref: the lagoon list the rock was chosen from
        // drawn while Shown: the rock at RockAt [x, y, z, turn, 0, size]; NSeg neck balls at NeckAt [x, y, z, turn, 0, width,
        // height, depth] in COL's colours; while HeadShown the head at HeadAt [x, y, z, turn about y, 0, tilt about z, size] and
        // the jaw on it turned B down about its z
        public bool Shown, HeadShown;
        public int NSeg;
        public readonly double[] RockAt = new double[6], HeadAt = new double[7];
        public readonly double[][] NeckAt = new double[NN][];
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark;

        public MorayEel(LandShape land, CoralReef reef, ReefShark shark, int seed = 423)
        {
            this.land = land; this.reef = reef; this.shark = shark;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NN; k++) NeckAt[k] = new double[8];
        }

        // mrnSite()
        public void Site()
        {
            int best = -1, w = land.W; double bd = 1e9;
            foreach (int c in reef.Cells)
            {
                int i = c % w, j = c / w;
                double dp = LandShape.WATER - land.SampleY(i + .5, j + .5), sc = (dp < .38 ? 10 : 0) + Math.Abs(dp - .6) + .002 * TerraMath.Hash(i * 1.7, j * 2.9);
                if (sc < bd) { bd = sc; best = c; }
            }
            if (best < 0) { Init = false; return; }
            Rx = best % w + .5; Rz = Math.Floor((double)best / w) + .5; Fy = land.SampleY(Rx, Rz); Dep = LandShape.WATER - Fy;
            double dx = reef.Lc[0] - Rx, dz = reef.Lc[1] - Rz;
            Hd = TerraMath.JsHypot(dx, dz) > .5 ? Math.Atan2(dz, dx) : TerraMath.Hash(best % w, (double)best / w) * 6.283;
            if (reef.Beds) Hd = Reefbeds.Clear(land, reef.Heads, Rx, Rz, .60 * SIZE, Hd);      // step U1105: it looks out past the heads of the reef
            Init = true;
        }

        // mrnPt(dist): the point dist out from the hole, swaying
        double[] Pt(double dist)
        {
            double c = Math.Cos(Hd), sn = Math.Sin(Hd), sw = .05 * SIZE * Math.Sin(Tt * 1.4 - dist / SIZE * 9) * Math.Min(1, Math.Max(0, dist) / (.12 * SIZE)), hx = .168 * SIZE + dist;
            return new[] { Rx + c * hx - sn * sw, Rz + sn * hx + c * sw };
        }

        // mrnSnap()
        public bool Snap()
        {
            if (!Init || St != Doing.Out || L < .6) return false;
            St = Doing.Snap; T = .6; Cd = 6; Sn = 18 + Rand() * 12; Snaps++;
            return true;
        }

        // mrnHide(sec): sec 0 for 4–7 s
        public bool Hide(double sec = 0)
        {
            if (!Init) return false;
            if (St != Doing.Hide) Hides++;
            St = Doing.Hide; T = Math.Max(T, sec != 0 ? sec : 4 + Rand() * 3); Hn = 30 + Rand() * 20;
            return true;
        }

        public bool Ok() => Init && reef.Ok();   // mrnOk

        // G.mrnShark(): put the shark .8 from the rock, in the lagoon
        public bool SharkNear()
        {
            if (!shark.Init || !Init) return false;
            for (int q = 0; q < 16; q++)
            {
                double a = q / 16.0 * 6.283, x = Rx + Math.Cos(a) * .8, z = Rz + Math.Sin(a) * .8;
                if (shark.In(x, z)) { shark.X = x; shark.Z = z; return true; }
            }
            return false;
        }

        // updateMrn423(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!ReferenceEquals(reef.Cells, seen)) { seen = reef.Cells; if (seen.Count == 0) Init = false; else Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = HeadShown = false; NSeg = 0; return; }
            double kk = K, m = ReducedMotion ? 0 : 1, S = SIZE;
            if (!Hold)
            {
                Tt += d * m; Cd = Math.Max(0, Cd - d);
                bool near = shark.Init && shark.K > .5 && TerraMath.JsHypot(shark.X - Rx, shark.Z - Rz) < 1.6;
                if (near) { if (St != Doing.Hide) ByShark++; Hide(2.5); }
                if (St == Doing.Hide) { if ((T -= d) <= 0) St = Doing.Out; }
                else if (St == Doing.Snap) { if ((T -= d) <= 0) St = Doing.Out; }
                else
                {
                    if ((Hn -= d) <= 0) Hide();
                    else if ((Sn -= d) <= 0) Snap();
                    else if (Cd <= 0 && L > .85)
                    {
                        foreach (var sc in reef.S)
                        {
                            bool hit = false;
                            foreach (var f in sc.F) if (TerraMath.JsHypot(f.X - Hx, f.Z - Hz) < .35) { hit = true; break; }
                            if (hit) { if (Snap()) { ByFish++; sc.Sc = 1; } break; }
                        }
                    }
                }
                double tg = St == Doing.Hide ? 0 : 1; L += Math.Max(-3 * d, Math.Min(1.2 * d, tg - L));
                if (St == Doing.Out && L > .8 && !Said && CamDist() < 24 && TerraMath.JsHypot(Rx - CamX(), Rz - CamZ()) < 10)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                }
            }
            // mouth and lunge
            double b = (.1 + .14 * (.5 + .5 * Math.Sin(Tt * 2.2))) * L, ext = 0;
            if (St == Doing.Snap)
            {
                double u = 1 - T / .6; ext = .14 * S * Math.Sin(Math.PI * Math.Min(1, u)); b = u < .4 ? b + (.8 - b) * u / .4 : u < .55 ? .8 * (1 - (u - .4) / .15) : 0;
                if (u >= .55 && !Clk) { Clk = true; if (CamDist() < 24 && TerraMath.JsHypot(Rx - CamX(), Rz - CamZ()) < 10) Tone?.Invoke(190, .06, .035, "square", -60, 0); }
            }
            else Clk = false;
            B = b;
            double Lout = L * .3 * S + ext, ox = TerraMath.Wdx(Rx, Rz), oz = TerraMath.Wdz(Rx, Rz), hy0 = Fy + .058 * S - .01, top = LandShape.WATER - .05;
            RockAt[0] = Rx + ox; RockAt[1] = Fy - .01; RockAt[2] = Rz + oz; RockAt[3] = -Hd; RockAt[4] = 0; RockAt[5] = kk * S;
            Shown = true;
            // the neck balls from the head back into the hole
            double[] p1 = Pt(Lout), p0 = Pt(Lout - .03 * S); int n = 0;
            for (int q = 0; q < NN; q++)
            {
                double dist = Lout - (q + .6) * .034 * S; if (dist < -.03 * S) break;
                var p = Pt(dist); double y = Math.Min(top, hy0 + .02 * S * Math.Min(1, Math.Max(0, dist) / (.2 * S)));
                var o = NeckAt[n++]; o[0] = p[0] + ox; o[1] = y; o[2] = p[1] + oz; o[3] = -Hd; o[4] = 0; o[5] = kk * S * (1 - q * .03); o[6] = kk * S * .85; o[7] = kk * S * (1 - q * .03);
            }
            NSeg = n; Segs = n;
            double h = Math.Atan2(p1[1] - p0[1], p1[0] - p0[0]), hy = Math.Min(top - .03, hy0 + .02 * S * Math.Min(1, Math.Max(0, Lout) / (.2 * S)) + .006 * Math.Sin(Tt * 1.1));
            Hx = p1[0]; Hz = p1[1]; Hy = hy; H = h;
            HeadShown = Lout > -.02 * S;
            if (HeadShown) { HeadAt[0] = p1[0] + ox; HeadAt[1] = hy; HeadAt[2] = p1[1] + oz; HeadAt[3] = -h; HeadAt[4] = 0; HeadAt[5] = .12 + (St == Doing.Snap ? .1 : 0); HeadAt[6] = kk * S; }
        }
    }
}
