// The kingfisher (step U188), the prototype's updateKingfisher130 in summer: by day, not in heavy rain, with the camera within
// 40, a kingfisher comes (50 s in, then 100 to 170 s after each visit; 20 s when there is no bank) to a low free bank within 8
// of the view with at least two cells of water in front (one of the three best, its own twig's bank first). The bank gets a
// twig from its edge out over the water (it stays after the visit, until something is put on the bank). The bird flies in
// low, sits on the twig's tip bobbing, dives two or three times (rings on the water; 65% bring a fish), beats a fish on the
// twig and swallows it, then flies off. A resident near the bank or the end of the day sends it away. The first time it sits
// near the view, and the first fish, go into the chronicle with a message. Looks only: its calls are not ported (the sit's
// chance of a call still draws the page's Math.random), nothing is saved. Positions are on the grid; the drawing adds the
// ground's warp (wdx, wdz).
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Kingfisher : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const string CHRON_SIT = "kgf1";     // «У воды впервые показался зимородок»
        public const string CHRON_FISH = "kgf2";    // «Зимородок поймал рыбку и разбил её о ветку»
        public const string SIT_T = "У воды сидит зимородок", FISH_T = "Зимородок поймал рыбку";
        public const double SCALE = 1.5;
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Action<double, double> Ripple;       // ripple(x, z)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public sealed class Twig { public int C; public int[] Q; public double[] B, T; }
        // KG
        public string St = "off";                   // off, in, sit, dive, under, up, beat, out
        public int C = -1, Left, Fish, Bk = -1, Dives, Catches, Visits;
        public int[] Q = { 1, 0 };
        public double Cool = 50, U, D = 1, X, Y, Z, Fx, Fy, Fz, Tx, Ty, Tz, Ry, P;
        public bool Said;
        public Twig Tw;
        // drawn: kgD (YXZ: pitch, yaw) at the warped place, 1.5; the fish on the same matrix; the wings while it flies,
        // 1.5 × flick wide; the twig from TwigB to TwigT (warped; a unit box along z, TwigLen long, turned to look at the tip)
        public bool Shown, Flap, FishShown, TwigShown;
        public double Flick, TwigLen;
        public double[] TwigB = new double[3], TwigT = new double[3];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };

        public Kingfisher(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 188)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // kgOk(): by day, not in heavy rain
        bool Ok() => (Eve != null ? Eve() : 0) < .55 && !((RainK != null ? RainK() : 0) > .3);

        // wsBank(c) with the water's height wy
        bool Bank(int c, double wy)
        {
            if (land.Obj[c] != 0 || land.Bld[c] != 0 || land.StairCell[c] != 0 || land.BridgeAt[c] != 0 || lands.Hidden(c) || !folk.IsShore(c)) return false;
            return land.StandY(c % land.W + .5, c / land.W + .5) - wy < .5;
        }

        // nearCam(c)
        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        // kgCall(): a thin whistle, twice
        void Call()
        {
            if (!NearCam(C)) return;
            this.Beep(3900, .09, .003, "sine", 3500); this.Beep(3900, .07, .0025, "sine", 3500, .14);
        }

        // kgFly(x, y, z, d, st)
        void Fly(double x, double y, double z, double d, string st)
        {
            Fx = X; Fy = Y; Fz = Z; Tx = x; Ty = y; Tz = z; D = d; U = 0; St = st;
        }

        // kgOut(): off to one side, 8 away along the bank and 2 out
        void Out(double wy)
        {
            int a = Rand() < .5 ? 1 : -1;
            Fish = 0;
            Fly(X + Q[1] * a * 8 + Q[0] * 2, wy + 1.2, Z - Q[0] * a * 8 + Q[1] * 2, 2.8, "out");
        }

        // kgStart()
        bool Start(double wy)
        {
            if (St != "off") return false;
            const int R = 8;
            double cx = CamX(), cz = CamZ();
            var L = new List<KeyValuePair<double, int[]>>();   // score; bank, direction
            for (int j = (int)Math.Floor(cz) - R; j <= (int)Math.Floor(cz) + R; j++)
                for (int i = (int)Math.Floor(cx) - R; i <= (int)Math.Floor(cx) + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Bank(c, wy) || folk.People.Exists(f => TerraMath.JsHypot(f.X - i - .5, f.Z - j - .5) < 1.6)) continue;
                    for (int d = 0; d < 4; d++)
                    {
                        int qi = DIRS[d][0], qj = DIRS[d][1], wi = i + qi, wj = j + qj;
                        if (!land.Inb(wi, wj) || !sites.WaterAt(land.Idx(wi, wj))) continue;
                        int n = 1;
                        while (n < 3 && land.Inb(wi + qi * n, wj + qj * n) && sites.WaterAt(land.Idx(wi + qi * n, wj + qj * n))) n++;
                        if (n < 2) continue;
                        L.Add(new KeyValuePair<double, int[]>(TerraMath.JsHypot(i + .5 - cx, j + .5 - cz) - n * .5 - (Tw != null && Tw.C == c ? 6 : 0), new[] { c, d }));
                    }
                }
            if (L.Count == 0) return false;
            L = L.OrderBy(e => e.Key).ToList();   // a stable sort, as the page's
            var pick = L[Tw != null && L[0].Value[0] == Tw.C ? 0 : (int)Math.Floor(Rand() * Math.Min(3, L.Count))].Value;
            int cc = pick[0];
            int[] q = DIRS[pick[1]];
            int si = cc % land.W, sj = cc / land.W;
            if (Tw == null || Tw.C != cc)
            {
                double bx = si + .5 + q[0] * .28, bz = sj + .5 + q[1] * .28, by = land.StandY(bx, bz) - .02, tx = si + .5 + q[0] * .82, tz = sj + .5 + q[1] * .82;
                Tw = new Twig { C = cc, Q = q, B = new[] { bx, by, bz }, T = new[] { tx, Math.Max(wy + .3, by + .12), tz } };
            }
            int a = Rand() < .5 ? 1 : -1;
            var T = Tw.T;
            double sx = T[0] + q[1] * a * 7 + q[0] * 2, sz = T[2] - q[0] * a * 7 + q[1] * 2;
            C = cc; Q = q; X = sx; Y = wy + 1.1; Z = sz; Left = 2 + (int)Math.Floor(Rand() * 2); Fish = 0;
            Fly(T[0], T[1], T[2], 2.6, "in"); Visits++;
            return true;
        }

        void Hide() { Shown = Flap = FishShown = false; }

        // updateKingfisher130(dt, t) with the water's height wy
        public void Update(double dt, double t, double wy)
        {
            var tw = Tw;
            if (tw != null)
            {
                if (!Bank(tw.C, wy) && !(St != "off" && C == tw.C)) { Tw = null; TwigShown = false; }
                else
                {
                    double[] B = tw.B, T = tw.T;
                    TwigB = new[] { B[0] + TerraMath.Wdx(B[0], B[2]), B[1], B[2] + TerraMath.Wdz(B[0], B[2]) };
                    TwigT = new[] { T[0] + TerraMath.Wdx(T[0], T[2]), T[1], T[2] + TerraMath.Wdz(T[0], T[2]) };
                    double ex = T[0] - B[0], ey = T[1] - B[1], ez = T[2] - B[2];
                    TwigLen = Math.Sqrt(ex * ex + ey * ey + ez * ez) + .04;
                    TwigShown = !lands.Hidden(tw.C);
                }
            }
            if (St == "off")
            {
                Hide();
                if (!Ok() || CamDist() > 40 || (Cool -= dt) > 0) return;
                Cool = Start(wy) ? 100 + Rand() * 70 : 20;
                return;
            }
            double[] Tp = Tw != null ? Tw.T : new[] { X, Y, Z };
            double[] Bp = Tw != null ? Tw.B : Tp;
            U += dt;
            bool fly = false, show = true;
            if (Tw == null || (St == "sit" || St == "beat") && (folk.People.Exists(f => TerraMath.JsHypot(f.X - Bp[0], f.Z - Bp[2]) < 1.3) || !Ok())) Out(wy);
            if (St == "in" || St == "out" || St == "up" || St == "dive")
            {
                double e = Math.Min(1, U / D), s3 = St == "dive" ? e * e : e * e * (3 - 2 * e), dd = TerraMath.JsHypot(Tx - Fx, Tz - Fz);
                X = Fx + (Tx - Fx) * s3; Z = Fz + (Tz - Fz) * s3; Y = Fy + (Ty - Fy) * s3 + (St == "dive" ? 0 : Math.Sin(Math.PI * e) * Math.Min(.5, .05 + dd * .06));
                if (dd > .01) Ry = Math.Atan2(Tx - Fx, Tz - Fz);
                P = St == "dive" ? 1.2 : St == "up" ? -.4 : 0; fly = St != "dive";
                if (e >= 1)
                {
                    if (St == "in")
                    {
                        St = "sit"; U = 0; D = 2.5 + Rand() * 2.5; Call();
                        if (!Said && NearCam(C))
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON_SIT)) Toast?.Invoke(SIT_T, 3.2f);
                        }
                    }
                    else if (St == "dive") { St = "under"; U = 0; Ripple?.Invoke(X, Z); if (NearCam(C)) this.Beep(520, .09, .008, "triangle", 180); Dives++; }
                    else if (St == "up") { St = Fish != 0 ? "beat" : "sit"; U = 0; Bk = -1; D = Fish != 0 ? 2.1 : 2 + Rand() * 2; }
                    else { St = "off"; Cool = Math.Max(Cool, 100 + Rand() * 70); Hide(); return; }
                }
            }
            else if (St == "sit")
            {
                X = Tp[0]; Y = Tp[1]; Z = Tp[2]; Ry = Math.Atan2(Q[0], Q[1]) + Math.Sin(t * .9) * .35; P = Math.Sin(t * 2.3) > .75 ? .35 : 0;
                if (Rand() < dt * .12) Call();
                if (U > D)
                {
                    if (Left <= 0) Out(wy);
                    else
                    {
                        Left--;
                        double lat = (Rand() - .5) * .6, fw = .45 + Rand() * .4;
                        Fly(Tp[0] + Q[0] * fw + Q[1] * lat, wy - .02, Tp[2] + Q[1] * fw - Q[0] * lat, .45, "dive");
                    }
                }
            }
            else if (St == "under")
            {
                show = false;
                if (U > .35)
                {
                    Fish = Rand() < .65 ? 1 : 0; if (Fish != 0) Catches++;
                    Y = wy; Ripple?.Invoke(X, Z); Fly(Tp[0], Tp[1], Tp[2], .65, "up");
                }
            }
            else if (St == "beat")
            {
                X = Tp[0]; Y = Tp[1]; Z = Tp[2];
                bool bt = U < 1.4;
                Ry = Math.Atan2(Q[0], Q[1]) + Math.PI / 2 + (bt ? Math.Sin(U * 9) * 1.1 : 0); P = .15;
                int k = (int)Math.Floor(U * 9 / Math.PI);
                if (bt && k != Bk) { Bk = k; if (NearCam(C)) this.Beep(1100, .03, .004, "square"); }
                if (U > D)
                {
                    Fish = 0; St = "sit"; U = 0; D = 2 + Rand() * 2.5;
                    if (ChronOnce != null && ChronOnce(CHRON_FISH)) Toast?.Invoke(FISH_T, 2.8f);
                }
            }
            if (show)
            {
                Shown = true; FishShown = Fish != 0 && (St != "beat" || U < 1.6);
                Flap = fly; Flick = fly ? .3 + .7 * Math.Abs(Math.Sin(t * 26)) : 0;
            }
            else Hide();
        }
    }
}
