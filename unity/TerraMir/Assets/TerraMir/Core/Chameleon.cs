// A chameleon on the warm land (step U294), the prototype's updateChm417 (CHM, chmFlat, chmGood, chmSite, chmOk, chmFly, chmL2W):
// looked for every 3 s when there is none, or it is over 12 from the view and faded, or its cell went bad: of the warm land's free
// flat cells within 12 of the view with no tree in the eight cells around but one two cells away (the open side of a forest edge,
// so crowns do not hide it), the one closest to the view. There a crooked branch, turned by a hashed angle, holds the chameleon:
// its colour cycles green, teal, yellow-orange (brighter for a moment after a catch); one eye follows the fly, the other wanders.
// It creeps .03 a second along the branch with a rocking step and stops for 2–6 s. The fly waits 6–12 s, circles the branch 4–8 s,
// hovers in front of the head 1–1.6 s; the tongue shoots out (.12 s) and pulls the fly back (.2 s). All drawn 1.6 times true size.
// Shown while land 7 is open, the camera under 26 and the branch within 10 of the view; it fades in and out (by size). The
// chronicle and a message on the first catch near. Looks only, nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class Chameleon
    {
        public const string CHRON = "chm417";       // «На опушке Тёплой земли хамелеон метко поймал языком муху»
        public const string SEEN_T = "Хамелеон выстрелил языком и поймал муху";
        public const int PH3 = 100;                 // the warm lands' first row
        public const double SIZE = 1.6;             // CHM_S
        public static readonly double[][] COL = { Evening.Lin(0x5cc84a), Evening.Lin(0x3fbfa0), Evening.Lin(0xe8b030), Evening.Lin(0x5cc84a) };   // CHM_C (linear)
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double[]> RhinoPool = () => null, WarthogNest = () => null;   // RHN.P and WTG.N once they are set (RHN.init, WTG.init)
        public Func<double, double, bool> Room;     // step U986: whether nobody and nothing else has that place already (null: not asked)
        public bool ReducedMotion, Hold;            // Hold: frozen (G.chmHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Wait, Buzz, Near, Shoot, Pull }

        // CHM
        public double K, Ry, Chk, U = .15, Du = 1, Mv, Rest = 3, T = 4, Fa, Flash, Tt, Tl;
        public double[] C;                          // the branch's cell centre or null
        public Doing St = Doing.Wait;
        public int Catches, Sites;
        public bool Said;
        // drawn while Shown: the branch at BranchAt and the body at BodyAt [x, y, z, turn, pitch, size] in BodyCol (linear); the eyes
        // and pupils at EyeAt, PupilAt [x, y, z, size]; the fly while FlyShown at FlyAt [x, y, z, turn, 0, width, height, depth];
        // the tongue while TongueShown at TongueAt [x, y, z, its direction (unit, x, y, z), width, length, depth]
        public bool Shown, FlyShown, TongueShown;
        public readonly double[] BranchAt = new double[6], BodyAt = new double[6], BodyCol = new double[3], FlyAt = new double[8], TongueAt = new double[9];
        public readonly double[][] EyeAt = { new double[4], new double[4] }, PupilAt = { new double[4], new double[4] };
        readonly LandShape land; readonly Lands lands;
        double wx, wy, wz, ws;                      // chmW: where the branch stands and its size

        public Chameleon(LandShape land, Lands lands, int seed = 417)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // chmFlat(x, z)
        public bool Flat(double x, double z)
        {
            double y = land.StandY(x, z);
            return !(Math.Abs(land.StandY(x + .3, z) - y) > .1 || Math.Abs(land.StandY(x - .3, z) - y) > .1 || Math.Abs(land.StandY(x, z + .3) - y) > .1 || Math.Abs(land.StandY(x, z - .3) - y) > .1);
        }

        // chmGood(x, z)
        public bool Good(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            bool ground = !land.Thorny(c) && land.Region[c] == 7 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0
                && land.Path[c] == 0 && !lands.Hidden(c);
            if (!ground || land.Obj[c] != 0 || !Flat(x, z)) return false;
            var rp = RhinoPool(); if (rp != null && TerraMath.JsHypot(x - rp[0], z - rp[1]) < 1.3) return false;
            var wn = WarthogNest(); if (wn != null && TerraMath.JsHypot(x - wn[0], z - wn[1]) < 1.3) return false;
            int near = 0, edge = 0;
            for (int b = -2; b <= 2; b++)
                for (int a = -2; a <= 2; a++)
                {
                    if (!land.Inb(i + a, j + b) || land.Obj[land.Idx(i + a, j + b)] != Flora.T_TREE) continue;
                    if (Math.Abs(a) <= 1 && Math.Abs(b) <= 1) near++; else edge++;
                }
            return near == 0 && edge >= 1;
        }

        // chmSite(): true when a place was found
        public bool Site()
        {
            double[] best = null; double bd = 1e9, cx = CamX(), cz = CamZ();
            int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz);
            for (int j = Math.Max(PH3, cj - 12); j <= Math.Min(land.H - 2, cj + 12); j++)
                for (int i = Math.Max(1, ci - 12); i <= Math.Min(land.W - 2, ci + 12); i++)
                {
                    double x = i + .5, z = j + .5, dd = TerraMath.JsHypot(x - cx, z - cz);
                    if (dd > 12 || dd >= bd || !Good(x, z) || Room != null && !Room(x, z)) continue;
                    bd = dd; best = new[] { x, z };
                }
            Sites++; C = best; St = Doing.Wait; T = 3 + Rand() * 3; U = .15;
            if (best == null) return false;
            Ry = TerraMath.Hash(Math.Floor(best[0]) * 1.7, Math.Floor(best[1]) * 2.3) * 6.283;
            return true;
        }

        public bool Ok() => lands.LandOpen(7) && C != null && CamDist() < 26 && TerraMath.JsHypot(C[0] - CamX(), C[1] - CamZ()) < 10;   // chmOk

        // chmFly(): the fly comes
        public bool Fly()
        {
            if (C == null) return false;
            St = Doing.Buzz; T = 4 + Rand() * 4; Fa = Rand() * 6.283;
            return true;
        }

        // chmL2W(x, y, z): a point on the branch into the world (chmW: placed, turned Ry, sized)
        void L2W(double x, double y, double z, double[] o, int at)
        {
            double cr = Math.Cos(Ry), sr = Math.Sin(Ry);
            o[at] = wx + ws * (cr * x + sr * z); o[at + 1] = wy + ws * y; o[at + 2] = wz + ws * (-sr * x + cr * z);
        }

        // updateChm417(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7))
            {
                if (C != null) { C = null; K = 0; Shown = FlyShown = TongueShown = false; }
                return;
            }
            if ((Chk -= d) <= 0)
            {
                Chk = 3; var c0 = C;
                if (c0 == null || (K == 0 && TerraMath.JsHypot(c0[0] - CamX(), c0[1] - CamZ()) > 12) || !Good(c0[0], c0[1]))
                    if (CamDist() < 26) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || C == null) { Shown = FlyShown = TongueShown = false; return; }
            double kk = K, m = ReducedMotion ? 0 : 1, x = C[0], z = C[1], y = land.StandY(x, z);
            wx = x + TerraMath.Wdx(x, z); wy = y; wz = z + TerraMath.Wdz(x, z); ws = kk * SIZE;
            bool sitting = St == Doing.Near || St == Doing.Shoot || St == Doing.Pull;
            if (!Hold)
            {
                Tt += d;
                if (!sitting)
                {
                    if (Mv > 0)
                    {
                        Mv -= d; U += Du * .03 * d * m;
                        if (U > .3) { U = .3; Du = -1; }
                        if (U < .06) { U = .06; Du = 1; }
                    }
                    else if ((Rest -= d) <= 0) { Mv = 2 + Rand() * 3; Rest = 2 + Rand() * 4; if (Rand() < .4) Du *= -1; }
                }
                T -= d; Flash = Math.Max(0, Flash - d * .6);
                if (St == Doing.Wait && T <= 0) Fly();
                else if (St == Doing.Buzz) { Fa += d * 1.6; if (T <= 0) { St = Doing.Near; T = 1 + Rand() * .6; } }
                else if (St == Doing.Near && T <= 0) { St = Doing.Shoot; T = .12; }
                else if (St == Doing.Shoot && T <= 0) { St = Doing.Pull; T = .2; }
                else if (St == Doing.Pull && T <= 0)
                {
                    St = Doing.Wait; T = 6 + Rand() * 6; Catches++; Flash = 1;
                    if (!Said && CamDist() < 20 && TerraMath.JsHypot(x - CamX(), z - CamZ()) < 8)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                    }
                }
            }
            double rock = sitting ? 0 : Math.Sin(Tt * 5) * (Mv > 0 ? .05 : .015) * m, by = .465, hy = by + .045;
            L2W(U, by, 0, BodyAt, 0); BodyAt[3] = Ry; BodyAt[4] = rock; BodyAt[5] = ws;
            double ph = (Tt * .05) % 1 * 3; int k0 = (int)Math.Floor(ph);
            for (int q = 0; q < 3; q++) { double v = COL[k0][q] + (COL[k0 + 1][q] - COL[k0][q]) * (ph - k0); BodyCol[q] = v + (COL[2][q] - v) * (Flash * .6); }
            // the fly (on the branch)
            double[] fl = null; double mx = U + .125, my = hy - .005;
            if (St == Doing.Buzz) { double r = .35 + .25 * (.5 + .5 * Math.Sin(Fa * .7)); fl = new[] { .2 + Math.Cos(Fa) * r, .55 + .12 * Math.Sin(Fa * 2.3), Math.Sin(Fa) * r }; }
            else if (St == Doing.Near || St == Doing.Shoot) fl = new[] { mx + .22, my + .03 + .01 * Math.Sin(t * 20) * m, .02 };
            else if (St == Doing.Pull) { double u = 1 - T / .2; fl = new[] { mx + .22 * (1 - u), my + .03 * (1 - u), .02 * (1 - u) }; }
            FlyShown = fl != null;
            if (FlyShown) { L2W(fl[0], fl[1], fl[2], FlyAt, 0); FlyAt[3] = Ry + Fa; FlyAt[4] = 0; FlyAt[5] = kk; FlyAt[6] = kk * (.8 + .2 * Math.Sin(t * 60) * m); FlyAt[7] = kk; }
            // the tongue
            double tl = 0;
            if (St == Doing.Shoot) tl = 1 - T / .12; else if (St == Doing.Pull) tl = T / .2;
            Tl = tl;
            TongueShown = tl > 0 && fl != null;
            if (TongueShown)
            {
                var mo = new double[3]; L2W(mx, my, 0, mo, 0);
                double dx = FlyAt[0] - mo[0], dy = FlyAt[1] - mo[1], dz = FlyAt[2] - mo[2], L = Math.Sqrt(dx * dx + dy * dy + dz * dz), LL = St == Doing.Shoot ? L * tl : L, nl = L == 0 ? 1 : L;
                TongueAt[0] = mo[0]; TongueAt[1] = mo[1]; TongueAt[2] = mo[2]; TongueAt[3] = dx / nl; TongueAt[4] = dy / nl; TongueAt[5] = dz / nl;
                TongueAt[6] = kk; TongueAt[7] = Math.Max(.001, LL); TongueAt[8] = kk;
            }
            // the eyes: the left follows the fly (or looks about), the right wanders
            for (int e = 0; e < 2; e++)
            {
                int sd = e == 1 ? -1 : 1; double ex = U + .075, ey = hy + .012, ez = .026 * sd;
                L2W(ex, ey, ez, EyeAt[e], 0); EyeAt[e][3] = kk;
                double lx, ly, lz;
                if (e == 0 && fl != null) { lx = fl[0] - ex; ly = fl[1] - ey; lz = fl[2] - ez; }
                else { double a = Tt * (.7 + e * .4) + e * 2; lx = Math.Cos(a) * .6; ly = Math.Sin(a * 1.3) * .3; lz = sd * (.6 + .4 * Math.Sin(a)); }
                double n = TerraMath.JsHypot(lx, ly, lz); if (n == 0) n = 1;
                L2W(ex + lx / n * .012, ey + ly / n * .012, ez + lz / n * .012, PupilAt[e], 0); PupilAt[e][3] = kk;
            }
            BranchAt[0] = wx; BranchAt[1] = wy; BranchAt[2] = wz; BranchAt[3] = Ry; BranchAt[4] = 0; BranchAt[5] = ws;
            Shown = true;
        }
    }
}
