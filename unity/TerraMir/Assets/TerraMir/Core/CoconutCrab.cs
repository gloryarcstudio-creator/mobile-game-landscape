// A coconut crab on the coral atoll (step U313), the prototype's updateKkr436 (KKR, kkrGood, kkrPath, kkrSite, kkrTrunk, kkrOk, kkrGo,
// kkrStep): every 6 s while the crab is home the site is checked: a beach cell of the atoll (free ground above the water + .06) with
// water within 2 cells and the most good neighbours on its level (6 or more) gets a palm (shown while the atoll is open and within
// 40 of the view); its crevice (rocks) 1.4–2 away on the same level with a clear walk both ways. The crab (1.6 times true size)
// waits in the crevice 20–30 s (or Go()), walks .12 a second to the palm, climbs the trunk on the crevice side to the crown, snips
// 2.5 s and a coconut falls (a bounce, a thud), climbs down, walks to it, cracks it 5 s (husk bits fly), it opens in two halves, eats
// 4 s and goes home; the halves fade 10 s later. Three coconuts hang in the crown; one grows back every 40 s. The crab is shown while
// the view is under 26 and the palm within 12 of it; it fades in and out. The chronicle and a message on the first snip seen near.
// Looks and sound only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class CoconutCrab
    {
        public const string CHRON = "kkr436";       // «На Коралловом атолле кокосовый краб залез на пальму и срезал кокос»
        public const string SEEN_T = "Кокосовый краб срезал кокос!";
        public const double SIZE = 1.6;             // KKR_S
        public const int ND = 20, NB = 32, PH3 = 100;   // kkrD's count, room for the bits (more than ND can fly); the warm lands' first row
        public static readonly double[] HUSK = Evening.Lin(0x7a5a30), MEAT = Evening.Lin(0xf6f2e6);   // the bits' tints (linear)
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.kkrHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Home, Walk, Climb, Snip, Down, Walk2, Crack, Eat, Back }
        public enum Nut { Fall, Ground, Open }
        // the cut coconut: what it does, where, how fast, whether it bounced, how old and how far it has turned
        public sealed class Coco { public Nut St; public double X, Y, Z, Vx, Vy, Vz, Age, Rot; public int B; }
        public sealed class Bit { public double X, Y, Z, Vx, Vy, Vz, Age; public bool W; }

        // KKR
        public double K, Chk, Ry, T = 8, Tt, X, Y, Z, H, Pitch, U, Cl, Grow;
        public int Sites, Nuts = 3, Cuts, Cracks, Eats;
        public bool Init, Said;
        public Doing St;
        public double[] P = { 0, 0 }, B = { 0, 0 }, Side = { 1, 0 };   // the palm, the crevice, the way from the palm to the crevice
        public Coco Co;
        public List<Bit> Bits = new List<Bit>();
        // drawn while PalmShown: the palm at PalmAt [x, y, z, turn about y]. Drawn while Shown: the rocks at RockAt [x, y, z, turn
        // about y, 0, size]; the crab at BodyAt [x, y, z, turn about y, 0, pitch about z, size] (Euler YXZ); its claws moved (.05,
        // .035, ±.04), turned ClawY[q] about y and ClawZ about z (the second sized .8); NNut coconuts at NutAt [x, y, z, about x,
        // about z, size]; NHalf halves at HalfAt [x, y, z, size]; NBit bits at BitAt [x, y, z, age] turned 5·age about y then 7·age
        // about x, sized BitS, BitWhite telling the meat from the husk
        public bool PalmShown, Shown;
        public int NNut, NHalf, NBit;
        public double ClawZ, BitS;
        public readonly double[] PalmAt = new double[4], RockAt = new double[6], BodyAt = new double[7], ClawY = new double[2];
        public readonly double[][] NutAt = new double[4][], HalfAt = { new double[4], new double[4] }, BitAt = new double[NB][];
        public readonly bool[] BitWhite = new bool[NB];
        readonly LandShape land; readonly Lands lands;

        public CoconutCrab(LandShape land, Lands lands, int seed = 436)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 4; k++) NutAt[k] = new double[6];
            for (int k = 0; k < NB; k++) BitAt[k] = new double[4];
        }

        // lifeGround68(c, 8)
        bool Life(int c)
        {
            int o = land.Obj[c];
            return !land.Thorny(c) && land.Region[c] == 8 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0
                && (o == 0 || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY) && !lands.Hidden(c);
        }

        // kkrGood(x, z): free beach ground above the water
        public bool Good(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            return Life(c) && land.Obj[c] == 0 && land.Underfoot(x, z) > LandShape.WATER + .06;
        }

        // kkrPath(x0, z0, x1, z1): good ground on one level all the way, in steps of .12
        public bool Path(double x0, double z0, double x1, double z1)
        {
            int h0 = land.Heights[Guide.CellAt(land, x0, z0)], n = (int)Math.Ceiling(TerraMath.JsHypot(x1 - x0, z1 - z0) / .12);
            for (int q = 0; q <= n; q++)
            {
                double x = x0 + (x1 - x0) * q / n, z = z0 + (z1 - z0) * q / n;
                if (!Good(x, z) || land.Heights[Guide.CellAt(land, x, z)] != h0) return false;
            }
            return true;
        }

        // kkrSite()
        public bool Site()
        {
            Sites++;
            double[] best = null, bestB = null; double bs = 0;
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 8) continue;
                    double x = i + .5, z = j + .5;
                    if (!Good(x, z)) continue;
                    int n = 0; bool wet = false;
                    for (int b = -1; b <= 1; b++)
                        for (int a = -1; a <= 1; a++)
                            if ((a != 0 || b != 0) && Good(x + a, z + b) && land.Heights[land.Idx(i + a, j + b)] == land.Heights[c]) n++;
                    if (n < 6) continue;
                    for (int b = -2; b <= 2 && !wet; b++)
                        for (int a = -2; a <= 2; a++)
                            if (land.Inb(i + a, j + b) && land.Heights[land.Idx(i + a, j + b)] < 2) { wet = true; break; }
                    if (!wet) continue;
                    double[] bb = null; double bq = 1e9;
                    for (int b = -2; b <= 2; b++)
                        for (int a = -2; a <= 2; a++)
                        {
                            double dd = TerraMath.JsHypot(a, b);
                            if (dd < 1.4 || dd > 2.05) continue;
                            double bx = x + a, bz = z + b;
                            if (!Good(bx, bz) || land.Heights[Guide.CellAt(land, bx, bz)] != land.Heights[c]) continue;
                            double q = Math.Abs(dd - 1.6) + .01 * TerraMath.Hash(a + i, b + j);
                            if (q < bq && Path(x, z, bx, bz) && Path(bx, bz, x, z)) { bq = q; bb = new[] { bx, bz }; }
                        }
                    if (bb == null) continue;
                    double sc = n + .01 * TerraMath.Hash(i * 1.7, j * 2.9);
                    if (sc > bs) { bs = sc; best = new[] { x, z }; bestB = bb; }
                }
            if (best == null) { Init = false; return false; }
            P = best; B = bestB; Ry = TerraMath.Hash(best[0], best[1]) * 6.283;
            double dx = B[0] - P[0], dz = B[1] - P[1], L = TerraMath.JsHypot(dx, dz);
            Side = new[] { dx / L, dz / L }; St = Doing.Home; T = 8; X = B[0]; Z = B[1]; H = Math.Atan2(-dz, -dx); Co = null; Nuts = 3; Init = true;
            return true;
        }

        // kkrTrunk(t): the point at t up the palm's trunk (1 the crown)
        public double[] Trunk(double t)
        {
            double lx = (-.11 + .23 * t * t) * .91, ly = (-.06 + 1.48 * t) * .91, lz = (.05 - .10 * t) * .91, c = Math.Cos(Ry), s = Math.Sin(Ry);
            return new[] { P[0] + lx * c + lz * s, land.Underfoot(P[0], P[1]) + ly, P[1] - lx * s + lz * c };
        }

        public bool Ok() => lands.LandOpen(8) && Init && CamDist() < 26 && TerraMath.JsHypot(P[0] - CamX(), P[1] - CamZ()) < 12;   // kkrOk

        // kkrGo(): off to the palm now
        public bool Go()
        {
            if (!Init || St != Doing.Home || Nuts < 1) return false;
            T = 0;
            return true;
        }

        // kkrStep(tx, tz, sp, d): turn towards a point and walk to it; true when there
        bool Step(double tx, double tz, double sp, double d)
        {
            double dx = tx - X, dz = tz - Z, L = TerraMath.JsHypot(dx, dz);
            if (L < .03) return true;
            double dh = Math.Atan2(dz, dx) - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
            H += dh * Math.Min(1, d * 4);
            if (Math.Abs(dh) < .7) { double v = Math.Min(L, sp * d); X += dx / L * v; Z += dz / L * v; }
            return false;
        }

        void Hide() { Shown = false; NNut = NHalf = NBit = 0; }

        // updateKkr436(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(8)) { if (Init) { Init = false; K = 0; Bits.Clear(); } PalmShown = false; Hide(); return; }
            if ((Chk -= d) <= 0)
            {
                Chk = 6;
                if (!Init || (St == Doing.Home && (!Good(P[0], P[1]) || !Good(B[0], B[1])))) Site();
            }
            if (!Init) { PalmShown = false; Hide(); return; }
            double gy = land.Underfoot(P[0], P[1]);
            PalmShown = !(TerraMath.JsHypot(P[0] - CamX(), P[1] - CamZ()) > 40);
            PalmAt[0] = P[0]; PalmAt[1] = gy; PalmAt[2] = P[1]; PalmAt[3] = Ry;
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0)) { Hide(); return; }
            double kk = K, m = ReducedMotion ? 0 : 1, S = SIZE * kk;
            var sd = Side; bool near = CamDist() < 20 && TerraMath.JsHypot(P[0] - CamX(), P[1] - CamZ()) < 8; var crown = Trunk(1);
            double baseX = P[0] + sd[0] * (.1 + .06 * S), baseZ = P[1] + sd[1] * (.1 + .06 * S);
            if (!Hold)
            {
                double dd = d * m; Tt += dd; bool up = false;
                if (Nuts < 3 && (Grow += d) >= 40) { Grow = 0; Nuts++; }
                if (St == Doing.Home)
                {
                    X = B[0]; Z = B[1]; Y = land.Underfoot(X, Z) - .035 * S; Pitch = 0;
                    if (Co != null && Co.St == Nut.Open && (Co.Age += dd) > 10) Co = null;
                    if ((T -= d) <= 0) { if (Nuts > 0 && Co == null) St = Doing.Walk; else T = 5; }
                }
                else if (St == Doing.Walk)
                {
                    if (Step(baseX, baseZ, .12, dd)) { St = Doing.Climb; U = 0; }
                    Y = land.Underfoot(X, Z); Pitch = 0;
                }
                else if (St == Doing.Climb || St == Doing.Snip || St == Doing.Down)
                {
                    up = true;
                    if (St == Doing.Climb) { U = Math.Min(.86, U + dd * .1); if (U >= .86) { St = Doing.Snip; T = 2.5; } }
                    else if (St == Doing.Snip)
                    {
                        Cl += dd * 14;
                        if ((T -= d) <= 0)
                        {
                            Nuts--; Cuts++;
                            double a = Math.Atan2(sd[1], sd[0]) + (Rand() - .5) * 1.2, lx = P[0] + Math.Cos(a) * .42, lz = P[1] + Math.Sin(a) * .42;
                            if (!Good(lx, lz)) { lx = P[0] + sd[0] * .42; lz = P[1] + sd[1] * .42; }
                            Co = new Coco { St = Nut.Fall, X = crown[0], Y = crown[1] - .08, Z = crown[2], Vx = (lx - crown[0]) / 1.1, Vz = (lz - crown[2]) / 1.1 };
                            if (near) Tone?.Invoke(1400, .05, .02, "square", -600, 0);
                            if (!Said && near) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                            St = Doing.Down;
                        }
                    }
                    else { U = Math.Max(0, U - dd * .13); if (U <= 0) { St = Doing.Walk2; X = baseX; Z = baseZ; } }
                    var p = Trunk(U); double r = (.115 - .046 * U) * .91;
                    X = p[0] + sd[0] * (r + .03 * S); Z = p[2] + sd[1] * (r + .03 * S); Y = p[1]; H = Math.Atan2(-sd[1], -sd[0]); Pitch = Math.PI / 2;
                }
                else if (St == Doing.Walk2)
                {
                    var c = Co; Pitch = 0; Y = land.Underfoot(X, Z);
                    if (c != null && c.St != Nut.Fall)
                    {
                        double dx = X - c.X, dz = Z - c.Z, L0 = TerraMath.JsHypot(dx, dz), L = L0 != 0 ? L0 : 1, tx = c.X + dx / L * .09 * S, tz = c.Z + dz / L * .09 * S;
                        if (Step(tx, tz, .12, dd))
                        {
                            double ah = Math.Atan2(c.Z - Z, c.X - X) - H; ah = Math.Atan2(Math.Sin(ah), Math.Cos(ah)); H += ah * Math.Min(1, dd * 5);
                            if (Math.Abs(ah) < .1) { St = Doing.Crack; T = 5; Cracks++; }
                        }
                    }
                }
                else if (St == Doing.Crack)
                {
                    Cl += dd * 9; var c = Co;
                    if (Math.Sin(Cl) > .95 && Bits.Count < 20 && Rand() < dd * 30)
                    {
                        for (int q = 0; q < 2; q++)
                        {
                            double a = Rand() * 6.283;
                            var b = new Bit { X = c.X, Y = c.Y + .04, Z = c.Z, Vx = Math.Cos(a) * .3 };
                            b.Vy = .5 + Rand() * .4; b.Vz = Math.Sin(a) * .3; Bits.Add(b);
                        }
                        if (near && Rand() < .5) { double f = 380 + Rand() * 120; Tone?.Invoke(f, .04, .02, "square", -150, 0); }
                    }
                    c.Rot += dd * (Math.Sin(Cl) > .9 ? 2 : 0);
                    if ((T -= d) <= 0)
                    {
                        c.St = Nut.Open; c.Age = 0;
                        for (int q = 0; q < 5; q++) { double a = Rand() * 6.283; Bits.Add(new Bit { X = c.X, Y = c.Y + .03, Z = c.Z, Vx = Math.Cos(a) * .2, Vy = .4, Vz = Math.Sin(a) * .2, W = true }); }
                        St = Doing.Eat; T = 4;
                    }
                }
                else if (St == Doing.Eat) { Cl += dd * 5; if ((T -= d) <= 0) { Eats++; St = Doing.Back; } }
                else if (St == Doing.Back)
                {
                    Y = land.Underfoot(X, Z);
                    if (Step(B[0], B[1], .12, dd)) { St = Doing.Home; T = 20 + Rand() * 10; H = Math.Atan2(P[1] - B[1], P[0] - B[0]); }
                }
                if (!up && St != Doing.Home) Y = land.Underfoot(X, Z);
                var o = Co;
                if (o != null && o.St == Nut.Fall)
                {
                    o.Age += dd; o.Vy -= 5 * dd; o.X += o.Vx * dd; o.Z += o.Vz * dd; o.Y += o.Vy * dd; o.Rot += dd * 4;
                    double g = land.Underfoot(o.X, o.Z) + .045 * kk * 1.6;
                    if (o.Y <= g)
                    {
                        o.Y = g;
                        if (o.B == 0 && o.Vy < -.8) { o.B = 1; o.Vy = -o.Vy * .3; o.Vx *= .3; o.Vz *= .3; if (near) Tone?.Invoke(90, .14, .05, "sine", -30, 0); }
                        else { o.St = Nut.Ground; o.Vx = o.Vz = o.Vy = 0; }
                    }
                }
                foreach (var b in Bits) { b.Age += dd; b.Vy -= 3 * dd; b.X += b.Vx * dd; b.Y += b.Vy * dd; b.Z += b.Vz * dd; }
                Bits.RemoveAll(b => !(b.Age < 1.2 && b.Y > land.Underfoot(b.X, b.Z) - .01));
            }
            Shown = true;
            RockAt[0] = B[0]; RockAt[1] = land.Underfoot(B[0], B[1]); RockAt[2] = B[1]; RockAt[3] = Ry * 1.7; RockAt[4] = 0; RockAt[5] = kk;
            bool walking = St == Doing.Walk || St == Doing.Walk2 || St == Doing.Back || St == Doing.Climb || St == Doing.Down;
            double bob = walking ? .006 * S * Math.Abs(Math.Sin(Tt * 14)) : 0;
            BodyAt[0] = X; BodyAt[1] = Y + bob; BodyAt[2] = Z; BodyAt[3] = -H; BodyAt[4] = 0; BodyAt[5] = Pitch; BodyAt[6] = S;
            double cw = St == Doing.Snip ? .35 * Math.Sin(Cl) : St == Doing.Crack ? .5 * Math.Max(0, Math.Sin(Cl)) : St == Doing.Eat ? .25 * Math.Sin(Cl) : 0;
            for (int q = 0; q < 2; q++) { double sg = q == 1 ? -1 : 1; ClawY[q] = -sg * (.35 + cw * (q == 1 ? .6 : 1)); }
            ClawZ = St == Doing.Crack ? -.4 * Math.Max(0, Math.Sin(Cl)) : 0;
            int n = 0;
            for (int q = 0; q < Nuts; q++)
            {
                double a = q * 2.1 + Ry; var u = NutAt[n++];
                u[0] = crown[0] + Math.Cos(a) * .07; u[1] = crown[1] - .09 - .02 * q; u[2] = crown[2] + Math.Sin(a) * .07; u[3] = 0; u[4] = 0; u[5] = kk * 1.3;
            }
            NHalf = 0;
            var co = Co;
            if (co != null)
            {
                if (co.St != Nut.Open) { var u = NutAt[n++]; u[0] = co.X; u[1] = co.Y; u[2] = co.Z; u[3] = co.Rot; u[4] = co.Rot * .6; u[5] = kk * 1.6; }
                else
                {
                    double f = kk * 1.6 * (co.Age > 8 ? Math.Max(.01, (10 - co.Age) / 2) : 1);
                    for (int q = 0; q < 2; q++)
                    {
                        double sg = q == 1 ? -1 : 1; var u = HalfAt[NHalf++];
                        u[0] = co.X + sg * .06; u[1] = land.Underfoot(co.X, co.Z) + .04 * f; u[2] = co.Z + sg * .03; u[3] = f;
                    }
                }
            }
            NNut = n; n = 0;
            foreach (var b in Bits)
            {
                if (n >= NB) break;
                var u = BitAt[n]; u[0] = b.X; u[1] = b.Y; u[2] = b.Z; u[3] = b.Age; BitWhite[n] = b.W; n++;
            }
            NBit = n; BitS = kk;
        }
    }
}
