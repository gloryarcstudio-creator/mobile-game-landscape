// «Лягушка-путешественница» (step U220), the prototype's updateLgk321, after Garshin's tale: two ducks fly side by side holding a
// twig in their beaks, a frog hanging from its middle by her mouth; over a pond she boasts «Это я придумала!» (a speech bubble),
// lets go and drops into the water, swims to the bank, sits and croaks, and hops off. In summer, by day (eve under .55), with no
// rain or storm over .2, no ice, wind under .8 and the camera within 44: 240 s in (each try 40 to 70 s apart; 380 to 620 s after
// a start) of 200 random water points 1.5 to 8 from the view, on the screen, with water all round within .8 and a low bank within
// 3.2 (24 rays; the bank cell level 2 with nothing on it), the heading of 16 whose 9-cell legs keep the ground under the water
// plus 2.3 and that crosses the screen best (nearest .65 along the view), near and with a near bank, wins. The pair flies 18
// cells at 1.5 a second, growing in and out over the first and last cell; the frog lets go .5 before the point (the bubble from
// 1.6 s before to .9 s after, larger when zoomed out), falls (g 4) to it, turning flat, splashes (3 rings, 9 drops), surfaces for
// .8 s, swims to the bank at .4 a second (a ring every .7 s), hops .45 s onto it, sits 3.2 s (croaking twice with her throat sac)
// and hops off, fading in .8 s. The first pass near the view goes to the chronicle, with a message (once). Looks only: the quacks,
// the boast, the splash and the croaks are not ported, nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class FrogTraveller : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "lgk1";         // «Над деревней пролетела лягушка-путешественница»
        public const string FROG_T = "Утки несут на прутике лягушку-путешественницу";
        public const string BOAST = "Это я придумала!";
        public const double V = 1.5, L = 18, G = 4;  // LGK_V, LGK_L, LGK_G
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // late spring, summer or early autumn, no winter, not the snow look
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<bool> Iced = () => false;       // the ice shown and over .3
        public Func<double> WindS = () => 0;
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<int, bool> NearCam;             // nearCam(c)
        public Action<double, double> Ripple;       // ripple(x, z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // LGK
        public string St = "off", Ph = "off";
        public double Cool = 240, T, A, Phi, YF = 2, Ly = 1.2, Tr, Tf = .85, Tl, Ts, Tsw = 1, Th, Te;
        public double[] P = new double[2], S = new double[2], Dir = { 0, 1 }, B = new double[2], Lp = new double[2], R = new double[3];
        public readonly double[][] Dr = new double[9][];   // the splash drops: heading, reach, rise
        public bool Said;
        public int Visits;
        // drawn: the ducks while DucksShown at DuckAt [x, y, z (warped), pitch, turn, size] (YXZ) with their wings at (±.05, .025, 0)
        // on them turned ±WingTh about z; the beaks' points Q; the twig at TwigAt [x, y, z] turned A, sized [length, thickness]; the frog
        // while FrogShown at FrogAt [x, y, z, pitch, turn, roll, size x, y, z] (YXZ, then the roll), her throat sac while Sac > 0 at
        // (0, -.042, -.032) on her sized .6 + .9 × Sac; NDrops drops at DropAt [x, y, z, size]; the bubble while BubShown at Bub, its
        // opacity BubAlpha, sized BubK × (1.25, .366)
        public bool DucksShown, FrogShown, BubShown;
        public readonly double[][] DuckAt = { new double[6], new double[6] }, Q = { new double[3], new double[3] };
        public readonly double[] WingTh = new double[2], TwigAt = new double[5], FrogAt = new double[9], Bub = new double[3];
        public readonly double[][] DropAt = new double[9][];
        public double Sac, BubAlpha, BubK = 1;
        public int NDrops;
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public FrogTraveller(LandShape land, Lands lands, Construction sites, int seed = 220)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 9; k++) { Dr[k] = new double[3]; DropAt[k] = new double[4]; }
        }

        // lgkOk()
        bool Ok() => Season() && (Eve != null ? Eve() : 0) < .55 && !((WetK != null ? WetK() : 0) > .2) && !Iced() && WindS() < .8 && CamDist() < 44;

        void Hide() { DucksShown = FrogShown = BubShown = false; Sac = 0; NDrops = 0; }

        // lgkWet(x, z)
        bool Wet(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            return sites.WaterAt(c) && !lands.Hidden(c) && land.BridgeAt[c] == 0;
        }

        static bool Cross(double t0, double t1, double te) => t0 < te && t1 >= te;   // lgkX

        // lgkStart(false)
        bool Start()
        {
            double R0 = 8, px = CamPX(), pz = CamPZ(), vx = CamX() - px, vz = CamZ() - pz, vl = TerraMath.JsHypot(vx, vz), WL = LandShape.WATER;
            if (vl == 0) vl = 1;
            double[] best = null; double bestK = 0; double[] bestBk = null;
            for (int tr = 0; tr < 200; tr++)
            {
                double a0 = Rand() * 6.283, r0 = 1.5 + Rand() * (R0 - 1.5), x = CamX() + Math.Sin(a0) * r0, z = CamZ() + Math.Cos(a0) * r0;
                if (!Wet(x, z)) continue;
                bool ok = true;
                for (int q = 0; q < 8 && ok; q++) if (!Wet(x + Math.Sin(q * .785) * .8, z + Math.Cos(q * .785) * .8)) ok = false;
                if (!ok) continue;
                var v = Project(x, WL, z);
                if (v[2] >= 1 || Math.Abs(v[0]) > .7 || Math.Abs(v[1]) > .65) continue;
                double[] bk = null;
                for (int q = 0; q < 24; q++)
                {
                    double b = q * .2618, sx = Math.Sin(b), sz = Math.Cos(b), d = .8;
                    while (d <= 3.2 && Wet(x + sx * d, z + sz * d)) d += .1;
                    if (d > 3.2) continue;
                    double lx = x + sx * (d + .3), lz = z + sz * (d + .3);
                    int i = (int)Math.Floor(lx), j = (int)Math.Floor(lz);
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (sites.WaterAt(c) || lands.Hidden(c) || land.Heights[c] != 2 || land.Bld[c] != 0 || land.Obj[c] != 0 || land.Rock[c] != 0 || land.StairCell[c] != 0 || land.BridgeAt[c] != 0) continue;
                    if (bk == null || d < bk[0]) bk = new[] { d, x + sx * (d - .08), z + sz * (d - .08), lx, lz };
                }
                if (bk == null) continue;
                for (int h = 0; h < 16; h++)
                {
                    double a = h * .3927, dx = Math.Sin(a), dz = Math.Cos(a), g = -9;
                    for (double u = -9; u <= 9; u += .5)
                        foreach (double w in new[] { -.5, 0, .5 })
                        {
                            int i = (int)Math.Floor(x + dx * u - dz * w), j = (int)Math.Floor(z + dz * u + dx * w);
                            if (land.Inb(i, j)) { int c = land.Idx(i, j); g = Math.Max(g, land.StandY(i + .5, j + .5) + (land.Obj[c] == Flora.T_TREE ? .8 : 0)); }
                        }
                    if (g > WL + 2.3) continue;
                    double yF = Math.Max(WL + 1.45, g + .95);
                    var v2 = Project(x, yF, z);
                    if (v2[2] >= 1 || Math.Abs(v2[1]) > .85) continue;
                    double k = Math.Abs(Math.Abs((dx * vx + dz * vz) / vl) - .65) * 4 + TerraMath.JsHypot(x - CamX(), z - CamZ()) * .4 + bk[0] * .3 + (yF - WL - 1.45) * 2;
                    if (best == null || k < bestK) { bestK = k; best = new[] { x, z, a, yF }; bestBk = bk; }
                }
            }
            if (best == null) return false;
            double bx = best[0], bz = best[1], ba = best[2], bdx = Math.Sin(ba), bdz = Math.Cos(ba);
            St = "on"; T = 0; P = new[] { bx, bz }; A = ba; Dir = new[] { bdx, bdz }; S = new[] { bx - bdx * 9, bz - bdz * 9 }; YF = best[3];
            B = new[] { bestBk[1], bestBk[2] }; Lp = new[] { bestBk[3], bestBk[4] }; Ly = land.StandY(Lp[0], Lp[1]); Ph = "hang";
            Phi = Math.Atan2(-(B[0] - bx), -(B[1] - bz)); Tr = 8.5 / V;
            double bob = Math.Sin(Tr * 2.4) * .025 * (ReducedMotion ? .4 : 1);
            R = new[] { bx - bdx * .5 + bdx * .33, YF + bob + .031, bz - bdz * .5 + bdz * .33 };
            Tf = Math.Sqrt(2 * Math.Max(.3, R[1] - WL) / G); Tl = Tr + Tf; Ts = Tl + .8;
            Tsw = Math.Max(.6, TerraMath.JsHypot(B[0] - bx, B[1] - bz) / .4); Th = Ts + Tsw; Te = Th + .45 + 3.2 + .8;
            for (int q = 0; q < 9; q++) { Dr[q][0] = q * .698 + Rand() * .4; Dr[q][1] = .25 + Rand() * .35; Dr[q][2] = 1.3 + Rand() * .8; }
            Visits++;
            return true;
        }

        // updateLgk321(dt, t)
        public void Update(double dt, double time)
        {
            if (St == "off")
            {
                if (dt > 0 && (Cool -= dt) <= 0) { Cool = 40 + Rand() * 30; if (Ok() && Start()) Cool = 380 + Rand() * 240; }
                Hide();
                return;
            }
            double t0 = T, t = T += dt, m = ReducedMotion ? .4 : 1, WL = LandShape.WATER, dx = Dir[0], dz = Dir[1], s = Math.Min(L, V * t),
                   gp = Math.Max(0, Math.Min(1, Math.Min(s, L - s))), g = gp * gp * (3 - 2 * gp);
            if (t >= Te && s >= L) { St = "off"; Ph = "off"; Hide(); return; }
            // the pair: two ducks .36 either side of the line, beaks holding the twig
            double cx = S[0] + dx * s, cz = S[1] + dz * s, cy = YF + Math.Sin(t * 2.4) * .025 * m + .3 * TerraMath.SStep(Tr, Tr + 2, t), vx = -dz, vz = dx;
            if (s < L && g > .002)
            {
                double rx = -.12 * TerraMath.SStep(Tr, Tr + .6, t) * (1 - TerraMath.SStep(Tr + 1.4, Tr + 2, t)), sc = g * 1.2;
                for (int k = 0; k < 2; k++)
                {
                    double sd = k != 0 ? -1 : 1, x = cx + vx * .36 * sd, z = cz + vz * .36 * sd;
                    var d = DuckAt[k];
                    d[0] = x + TerraMath.Wdx(x, z); d[1] = cy; d[2] = z + TerraMath.Wdz(x, z); d[3] = rx; d[4] = A; d[5] = sc;
                    WingTh[k] = (.2 + .65 * Math.Sin(t * 18.8 + k * .8)) * (ReducedMotion ? .5 : 1);
                    // (0, .026, .275) on the duck: sized, pitched about x, turned about y
                    double oy = .026 * sc, oz = .275 * sc, cr = Math.Cos(rx), sr = Math.Sin(rx), y1 = oy * cr - oz * sr, z1 = oy * sr + oz * cr;
                    Q[k][0] = d[0] + z1 * Math.Sin(A); Q[k][1] = d[1] + y1; Q[k][2] = d[2] + z1 * Math.Cos(A);
                }
                double ex = Q[0][0] - Q[1][0], ey = Q[0][1] - Q[1][1], ez = Q[0][2] - Q[1][2];
                TwigAt[0] = (Q[0][0] + Q[1][0]) * .5; TwigAt[1] = (Q[0][1] + Q[1][1]) * .5; TwigAt[2] = (Q[0][2] + Q[1][2]) * .5;
                TwigAt[3] = Math.Sqrt(ex * ex + ey * ey + ez * ez) + .19 * g; TwigAt[4] = g * 1.2;
                DucksShown = true;
            }
            else DucksShown = false;
            if (!Said && s > 4 && s < 14 && NearCam != null && NearCam(Guide.CellAt(land, cx, cz)) && CamDist() < 40)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(FROG_T, 3.4f);
            }
            // the frog: hang -> fall -> surface -> swim -> hop -> sit -> off
            double fx = 0, fy = 0, fz = 0, frx = 0, fry = A, frz = 0, fs = .95 * g, fsx = 1, fsy = 1, sac = 0;
            if (t < Tr)
            {
                Ph = "hang"; fx = (Q[0][0] + Q[1][0]) / 2; fy = (Q[0][1] + Q[1][1]) / 2; fz = (Q[0][2] + Q[1][2]) / 2; frx = .22 + .15 * Math.Sin(t * 1.9) * m; frz = .08 * Math.Sin(t * 1.3) * m;
                if (g <= .002) fs = 0;
            }
            else if (t < Tl)
            {
                Ph = "fall"; double tau = t - Tr, u = Math.Min(1, tau / Tf);
                fx = R[0] + (P[0] - R[0]) * u; fz = R[2] + (P[1] - R[2]) * u; fy = Math.Max(WL, R[1] - .5 * G * tau * tau);
                double da = Phi - A; da = Math.Atan2(Math.Sin(da), Math.Cos(da));
                frx = .22 + (-Math.PI / 2 - .22) * u; fry = A + da * u; frz = 1.2 * Math.Sin(u * Math.PI) * m; fs = .95;
            }
            else if (t < Ts) { Ph = "surface"; fx = P[0]; fz = P[1]; fy = WL - .06 + .045 * TerraMath.SStep(Tl, Ts, t); frx = -Math.PI / 2; fry = Phi; fs = .95; }
            else if (t < Th)
            {
                Ph = "swim"; double u = (t - Ts) / Tsw;
                fx = P[0] + (B[0] - P[0]) * u; fz = P[1] + (B[1] - P[1]) * u; fy = WL - .015 + .008 * Math.Sin(t * 5) * m; frx = -Math.PI / 2; fry = Phi; fs = .95;
                fsy = 1 + .1 * Math.Sin(t * 7) * m; fsx = 1 - .05 * Math.Sin(t * 7) * m;
                if (Math.Floor((t - Ts) / .7) != Math.Floor((t0 - Ts) / .7) && dt > 0) Ripple?.Invoke(fx, fz);
            }
            else if (t < Th + .45)
            {
                Ph = "hop"; double u = (t - Th) / .45;
                fx = B[0] + (Lp[0] - B[0]) * u; fz = B[1] + (Lp[1] - B[1]) * u; fy = WL - .015 + (Ly + .03 - WL + .015) * u + .22 * 4 * u * (1 - u); frx = -Math.PI / 2 + .3; fry = Phi; fs = .95;
            }
            else if (t < Th + 3.65)
            {
                Ph = "sit"; double u = t - Th - .45;
                fx = Lp[0]; fz = Lp[1]; fy = Ly + .03; frx = -Math.PI / 2 + .38; fry = Phi; fs = .95;
                foreach (double c0 in new[] { 1, 1.6 }) if (u > c0 && u < c0 + .5) sac = Math.Sin((u - c0) / .5 * Math.PI);
            }
            else if (t < Te)
            {
                Ph = "off"; double u = (t - Th - 3.65) / .8, nx = Lp[0] - B[0], nz = Lp[1] - B[1], nl = TerraMath.JsHypot(nx, nz);
                if (nl == 0) nl = 1;
                fx = Lp[0] + nx / nl * .4 * u; fz = Lp[1] + nz / nl * .4 * u; fy = land.StandY(fx, fz) + .03 + .2 * 4 * u * (1 - u); frx = -Math.PI / 2 + .3; fry = Phi; fs = .95 * (1 - u);
            }
            else { Ph = "gone"; fs = 0; }
            if (NearCam != null && NearCam(Guide.CellAt(land, P[0], P[1])))   // lgkSnd
            {
                if (Cross(t0, t, 3 / V) || Cross(t0, t, Tr + .35)) { this.Beep(560, .1, .035, "sawtooth", 380); this.Beep(530, .12, .033, "sawtooth", 360, .17); }
                if (Cross(t0, t, Tr - 1.5)) { this.Beep(880, .08, .025, "triangle", 1180); this.Beep(940, .1, .025, "triangle", 1320, .12); this.Beep(1000, .14, .022, "triangle", 760, .26); }
                if (Cross(t0, t, Tl)) { this.Hiss(2400, 420, .42, .07, .7); this.Beep(300, .12, .03, "sine", 120); }
                if (Cross(t0, t, Th + .45 + 1)) { this.Beep(150, .2, .06, "sawtooth", 118); this.Beep(140, .18, .05, "sawtooth", 110, .24); }
            }
            if (Cross(t0, t, Tl)) Ripple?.Invoke(P[0], P[1]);
            if (Cross(t0, t, Tl + .22)) Ripple?.Invoke(P[0] + .05, P[1]);
            if (Cross(t0, t, Tl + .5)) Ripple?.Invoke(P[0], P[1] + .05);
            if (fs > .002)
            {
                FrogAt[0] = fx + TerraMath.Wdx(fx, fz); FrogAt[1] = fy; FrogAt[2] = fz + TerraMath.Wdz(fx, fz); FrogAt[3] = frx; FrogAt[4] = fry; FrogAt[5] = frz;
                FrogAt[6] = fs * fsx; FrogAt[7] = fs * fsy; FrogAt[8] = fs;
                FrogShown = true; Sac = sac;
            }
            else { FrogShown = false; Sac = 0; }
            // splash drops
            double tau2 = t - Tl; int n = 0;
            if (tau2 >= 0 && tau2 < .6)
                foreach (var d in Dr)
                {
                    double x = P[0] + Math.Sin(d[0]) * d[1] * tau2 / .6, z = P[1] + Math.Cos(d[0]) * d[1] * tau2 / .6, y = WL + d[2] * tau2 - 3.6 * tau2 * tau2;
                    if (y < WL - .01) continue;
                    var o = DropAt[n++];
                    o[0] = x + TerraMath.Wdx(x, z); o[1] = y; o[2] = z + TerraMath.Wdz(x, z); o[3] = 1 - tau2 / .9;
                }
            NDrops = n;
            // the boast
            double bu = t - (Tr - 1.6);
            if (bu >= 0 && bu < 2.5)
            {
                double bx = t < Tr ? fx : R[0], bz = t < Tr ? fz : R[2], by = (t < Tr ? fy : R[1]) + .3;
                Bub[0] = bx + TerraMath.Wdx(bx, bz); Bub[1] = by; Bub[2] = bz + TerraMath.Wdz(bx, bz);
                BubAlpha = Math.Min(1, Math.Min(bu / .2, (2.5 - bu) / .3));
                BubK = Math.Max(1, Math.Min(3.2, CamDist() / 10));
                BubShown = true;
            }
            else BubShown = false;
        }
    }
}
