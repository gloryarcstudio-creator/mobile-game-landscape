// A black heron in the warm land lake's shallows (step U340), the prototype's updateCpl463 (CPL, cplWet, cplBlock, cplSite, cplOk,
// cplUmbrella): every 8 s, until found or when its spot dried, the place is looked for: points of the hippo's lake cells (4×4 a
// cell) .03–.2 deep, 1.8 from the jacanas' pads, 2 from the elephants' shore spot and 1.6 from the hippo, with 4 or more of 8 points
// .3 out wet (in the lake, .02–.25 deep); more wet neighbours and a depth nearer .1 first. The hippo keeps 1.25 off it (Block,
// asked with the jacanas' in the hippo's way). The heron (slate black, yellow feet and eyes; the neck and head turn at the neck's
// base, the wings spread into a dome) wades .08/s to wet points within .5 of its spot and pauses; every 10–16 s (or on Umbrella())
// it spreads its wings into a dome over its head (.6 s), peers 3–5 s, strikes (the neck dips, a ripple spreads), comes up with a
// fish 7 times in 10 (always the first time), folds and swallows with its head up 1.2 s. Shown while land 7 is open, the view under
// 30 and the place within 14 of it; it fades in and out. The chronicle and a message on the first catch seen near. Looks and sound.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class BlackHeron
    {
        public const string CHRON = "cpl463";       // «На озере Тёплой земли чёрная цапля раскрыла крылья зонтиком над водой и поймала рыбку»
        public const string SEEN_T = "Цапля-зонтик поймала рыбку";
        public const double SIZE = 1.5;             // CPL_S
        public const int NR = 4;                    // cplR's count
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.cplHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Pause, Wade, Canopy, Swallow }
        public sealed class Ripple { public double X, Z, L; }

        // CPL
        public double K, Chk, X, Z, Px, Pz, H, T = 2, U, Um, Ut = 12, Neck, Fish, Tx, Tz, MaxOff, Tt;
        public int Sites, Canopies, Strikes, Catches, Steps, Dry;
        public bool Init, Said, CatchNow, Hit;
        public Doing St;
        public List<Ripple> Rp = new List<Ripple>();
        public readonly int[] Why = new int[5];     // CPL.why: lake cells, points, depth, far, wet ring
        // drawn while Shown: the body at BodyAt [x, y, z, turn about x, about y, about z, size] (Euler XYZ); on it the neck and head
        // moved (.06, .28, 0) and turned HeadZ about z; while FishShown the fish on the head moved (.115, .118, 0), turned 1.571 about
        // y and sized FishS; while CanopyShown the wings on the body moved (CanopyAt[0], CanopyAt[1], 0) and sized (CanopyAt[2],
        // CanopyAt[3], CanopyAt[2]); NRip ripples at RipAt [x, y, z, size]
        public bool Shown, FishShown, CanopyShown;
        public double HeadZ, FishS;
        public int NRip;
        public readonly double[] BodyAt = new double[7], CanopyAt = new double[4];
        public readonly double[][] RipAt = new double[NR][];
        readonly LandShape land; readonly Lands lands; readonly Hippo bgm; readonly Elephants ele; readonly Jacanas jcn;

        public BlackHeron(LandShape land, Lands lands, Hippo bgm, Elephants ele, Jacanas jcn, int seed = 463)
        {
            this.land = land; this.lands = lands; this.bgm = bgm; this.ele = ele; this.jcn = jcn;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NR; k++) RipAt[k] = new double[4];
        }

        public Func<LandShape, List<int>> Shallows;   // step U673: other shallows than the hippo's lake (IslandWaters)
        HashSet<int> own;
        bool In(double x, double z)
        {
            if (Shallows == null) return bgm.In(x, z);
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return own != null && land.Inb(i, j) && own.Contains(land.Idx(i, j));
        }

        // cplWet(x, z): in the lake, .02–.25 deep
        public bool Wet(double x, double z)
        {
            if (!In(x, z)) return false;
            double dp = LandShape.WATER - land.SampleY(x, z);
            return dp >= .02 && dp <= .25;
        }

        // cplBlock(x0, z0, x1, z1): the hippo may not swim at the heron (a step ending within 1.25 and closer is refused)
        public bool Block(double x0, double z0, double x1, double z1)
        {
            if (!Init) return false;
            double d1 = TerraMath.JsHypot(x1 - X, z1 - Z);
            return d1 < 1.25 && d1 < TerraMath.JsHypot(x0 - X, z0 - Z);
        }

        // cplSite()
        void Site()
        {
            Sites++;
            double[] best = null; double bs = 1e9;
            var cells = Shallows != null ? Shallows(land) : bgm.Cells; if (Shallows != null) own = new HashSet<int>(cells);
            Array.Clear(Why, 0, Why.Length); Why[0] = cells.Count;
            int w = land.W;
            foreach (int c in cells)
                for (int sb = 0; sb < 16; sb++)
                {
                    double x = c % w + .125 + .25 * (sb % 4), z = c / w + .125 + .25 * (sb / 4);
                    Why[1]++;
                    double dp = LandShape.WATER - land.SampleY(x, z);
                    if (dp < .03 || dp > .2) continue;
                    Why[2]++;
                    if (jcn.Init && TerraMath.JsHypot(x - jcn.X, z - jcn.Z) < 1.8 || ele.Init && TerraMath.JsHypot(x - ele.Sp[0], z - ele.Sp[1]) < 2 || bgm.Init && TerraMath.JsHypot(x - bgm.X, z - bgm.Z) < 1.6) continue;
                    Why[3]++;
                    int fr = 0;
                    for (int q = 0; q < 8; q++) { double a = q * .785; if (Wet(x + Math.Cos(a) * .3, z + Math.Sin(a) * .3)) fr++; }
                    if (fr < 4) continue;
                    Why[4]++;
                    double sc = -fr + 10 * Math.Abs(dp - .1) + .01 * TerraMath.Hash(x * 2.3, z * 1.1);
                    if (sc < bs) { bs = sc; best = new[] { x, z }; }
                }
            if (best == null) { Init = false; return; }   // «Нет мелководья для цапли»
            X = best[0]; Z = best[1]; Px = X; Pz = Z; H = TerraMath.Hash(X, Z) * 6.283; St = Doing.Pause; T = 2; Um = 0; Ut = 10 + Rand() * 6; Fish = 0; Rp = new List<Ripple>(); Init = true;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // cplOk

        // cplUmbrella() (G.cplUmbrella): false when there is no heron or it is already fishing or swallowing
        public bool Umbrella()
        {
            if (!Init) return false;                // «Нет цапли»
            if (St == Doing.Canopy || St == Doing.Swallow) return false;   // «Цапля занята»
            St = Doing.Canopy; U = 0; T = 3 + Rand() * 2; Hit = false; Canopies++;
            return true;
        }

        double Turn(double th, double r, double d)
        {
            double dh = th - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += dh * Math.Min(1, d * r);
            return Math.Abs(dh);
        }

        // updateCpl463(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Shown = false; return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || !Wet(X, Z)) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; return; }
            double S = SIZE * K;
            bool near = CamDist() < 22 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 9;
            if (!Hold)
            {
                Tt += d;
                if (St == Doing.Pause)
                {
                    Um = Math.Max(0, Um - d / .6); Neck = Math.Max(0, Neck - d * 3);
                    if ((T -= d) <= 0)
                    {
                        double[] to = null;
                        for (int q = 0; q < 10 && to == null; q++)
                        {
                            double a = Rand() * 6.283, r = Rand() * .5, x = X + Math.Cos(a) * r, z = Z + Math.Sin(a) * r;
                            if (Wet(x, z) && TerraMath.JsHypot(x - Px, z - Pz) > .12) to = new[] { x, z };
                        }
                        if (to != null) { Tx = to[0]; Tz = to[1]; St = Doing.Wade; } else T = 2;
                    }
                    if ((Ut -= d) <= 0) { Ut = 10 + Rand() * 6; Umbrella(); }
                }
                else if (St == Doing.Wade)
                {
                    Um = Math.Max(0, Um - d / .6);
                    double dx = Tx - Px, dz = Tz - Pz, L = TerraMath.JsHypot(dx, dz);
                    if (L < .02) { St = Doing.Pause; T = 2 + Rand() * 2; Steps++; }
                    else if (Turn(Math.Atan2(dz, dx), 3, d) < .5) { double v = Math.Min(L, .08 * d); Px += dx / L * v; Pz += dz / L * v; }
                    if ((Ut -= d) <= 0) { Ut = 10 + Rand() * 6; Umbrella(); }
                }
                else if (St == Doing.Canopy)
                {
                    U += d; Um = Math.Min(1, Um + d / .6); T -= d;
                    if (T <= .6 && !Hit)
                    {
                        Hit = true; Strikes++; CatchNow = Rand() < .7 || Catches == 0;
                        double bx = Px + Math.Cos(H) * .2 * SIZE, bz = Pz + Math.Sin(H) * .2 * SIZE;
                        Rp.Add(new Ripple { X = bx, Z = bz, L = 1.2 });
                        if (near) Tone?.Invoke(500, .06, .012, "sine", -200, 0);
                    }
                    Neck = Hit ? Math.Max(0, Math.Sin(Math.Min(1, (.6 - T) / .6) * Math.PI)) : Math.Min(.25, Neck + d);
                    if (T <= 0)
                    {
                        St = Doing.Swallow; T = 1.2;
                        if (CatchNow)
                        {
                            Fish = 1; Catches++;
                            if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                    }
                }
                else
                {
                    Um = Math.Max(0, Um - d / .6); Neck = -.6 * Math.Sin(Math.Min(1, (1.2 - T) / 1.2) * Math.PI); Fish = Math.Max(0, Fish - d * .6); T -= d;
                    if (T <= 0) { St = Doing.Pause; T = 1.5 + Rand() * 2; Fish = 0; Neck = 0; }
                }
                foreach (var r in Rp) r.L -= d;
                Rp = Rp.Where(r => r.L > 0).ToList(); if (Rp.Count > NR) Rp.RemoveRange(0, Rp.Count - NR);
                if (!Wet(Px, Pz)) Dry++;
                MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(Px - X, Pz - Z));
            }
            Shown = true;
            double gy = land.SampleY(Px, Pz), bob = St == Doing.Wade ? .006 * Math.Sin(Tt * 8) : 0, um = Um, nk = Neck;
            BodyAt[0] = Px; BodyAt[1] = gy + bob; BodyAt[2] = Pz; BodyAt[3] = 0; BodyAt[4] = -H; BodyAt[5] = -.25 * um; BodyAt[6] = S;
            HeadZ = nk > 0 ? -1.3 * nk - 1.0 * um : -nk * .9;
            FishShown = Fish > 0; FishS = Fish;
            CanopyShown = um > .02;
            if (CanopyShown) { double f = .35 + .65 * um; CanopyAt[0] = -.01 + .08 * um; CanopyAt[1] = .27 + .02 * um; CanopyAt[2] = f; CanopyAt[3] = .6 + .4 * um; }
            int n = 0;
            foreach (var r in Rp)
            {
                if (n >= NR) break;
                double g = 1.2 - r.L, f = K * (.3 + g * 1.2); var o = RipAt[n++];
                o[0] = r.X; o[1] = LandShape.WATER + .004; o[2] = r.Z; o[3] = f;
            }
            NRip = n;
        }
    }
}
