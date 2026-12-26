// The rooster fight (step U524), the prototype's updatePtb305, any season: by day (the evening short of .55), not in rain or a
// storm, with the camera closer than 44, every 40 s (700-1000 s after a fight) a black rooster with a golden neck comes to a farm
// rooster near the view (within 9, no resident within 1.2, not crowing). The fight spot is in its yard, on screen, not hidden
// toward the camera (2.5), on an axis across the view (turned up to ±.6) so both birds are seen side-on, with level free land
// round both spots and no turkey, cow or sheep near; the farm rooster may dash up to 1.8 to it. One clock: come 3.2 (the
// stranger walks in when there is land, else flutters down), face 2.4 (they circle by ±.35 and feint), jump 3.6 (three leaps of
// 1.2, clashing at .45 of each, four feathers each time), flee 2.6 (the stranger runs off, or runs .35 and flies away over the
// roofs; the winner chases .7 when it can) and crow 2.6 (the winner crows). The farm rooster leaves its usual walk (Roosters
// .Fighting) and goes back where the fight left it. A bear within 3.5 ends it. The first fight near the view goes into the
// chronicle, with a message. Looks only: the sounds are not ported (their random pitches are still drawn), nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class FightPose
    {
        public double X, Z, Ry, Pitch, Hop, Wing, Size, Puff;   // pitch + is head down; wing: the spread angle; puff: the hackles up
    }

    public sealed class FightFeather
    {
        public double X, Y, Z, Rx, Ry, Rz;   // drawn place (warped) and rotation (YXZ), 1.15 times the size
    }

    public sealed class RoosterFight : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "ptb1";              // «У фермы впервые подрались петухи»
        public const string SAY = "Петухи дерутся у фермы";
        public static readonly string[] SEQ = { "come", "face", "jump", "flee", "crow" };
        public static readonly double[] DUR = { 3.2, 2.4, 3.6, 2.6, 2.6 };
        public static readonly double[] T0 = { 0, 3.2, 5.6, 9.2, 11.8 };   // PTB_T
        public const double S = 1.15, R = .25, JT = 1.2, W0 = .06;
        public const int BLACK = 0x2c2c33, DARK = 0x2a2a31, RED = 0xb4472a;   // the stranger's wings; the feathers (odd ones dark)
        static readonly double[][] MV = { new[] { 0.0, 0 }, new[] { .2, 0 }, new[] { -.2, 0 }, new[] { 0, .2 }, new[] { 0, -.2 }, new[] { .3, .3 }, new[] { -.3, .3 }, new[] { .3, -.3 }, new[] { -.3, -.3 } };

        public Func<double> Rand;                         // Math.random
        public Func<double> Eve, WetK;                    // eve; weather.k in rain or a storm, else 0
        public Func<double> CamX, CamZ, CamDist;          // cam.tx, cam.tz, cam.dist
        public Func<double> CamPX, CamPZ;                 // camera.position x and z (prototype z)
        public Func<double, double, double, double[]> Project;   // a point to the screen
        public Func<double, double, bool> FolkNear;       // a resident within 1.2
        public Func<double, double, bool> Crowded;        // a turkey within .8, a cow within 1.1 or a sheep within .9
        public Func<double, double, bool> BearNear;       // the bear out within 3.5
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // PTB
        public string St = "off", Why = "";
        public int I = -1, K = -1, N, Says;
        public double Cool = 300, U, Dur = 1, Hx, Hz, D0x, D0z, Mx, Mz, Phi = .5, R0, Ua, Y0, Chase, Cw, Fw, Off, Ch;
        public Building B;
        public bool Said, HasLast;
        public double Lx, Lz, Lry;
        public readonly FightPose[] Poses = { new FightPose(), new FightPose() };   // this frame: 0 the farm's, 1 the stranger
        public readonly bool[] Shown = new bool[2];
        public readonly FightFeather[] Feathers = new FightFeather[12];
        public int Nf;

        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Hens hens; readonly Roosters roos;

        public RoosterFight(LandShape land, Lands lands, Construction sites, Hens hens, Roosters roos, int seed = 305)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.hens = hens; this.roos = roos;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < Feathers.Length; q++) Feathers[q] = new FightFeather();
        }

        public bool Fighting(int k) => St != "off" && K == k;

        double Cx() => CamX != null ? CamX() : 0;
        double Cz() => CamZ != null ? CamZ() : 0;
        double Cd() => CamDist != null ? CamDist() : 99;
        int CellAt(double x, double z) => Guide.CellAt(land, x, z);
        static double Hyp(double a, double b) => TerraMath.JsHypot(a, b);
        static double Sstep(double a, double b, double x) { double t = TerraMath.Clamp((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t); }
        static double Lerp(double a, double b, double k) => a + Math.Atan2(Math.Sin(b - a), Math.Cos(b - a)) * k;   // glhL
        static void Dir(double dx, double dz, double f, out double rx, out double rz) { double c = Math.Cos(f), s = Math.Sin(f); rx = dx * c - dz * s; rz = dx * s + dz * c; }

        // ptbOk()
        public bool Want() => (Eve != null ? Eve() : 0) < .55 && !((WetK != null ? WetK() : 0) > .1) && Cd() < 44;

        // kdrLand(x, z, y0)
        bool Dry(double x, double z, double y0)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j), o = land.Obj[c];
            return land.Heights[c] >= 2 && !sites.WaterAt(c) && land.Bld[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c)
                   && o != Flora.T_TREE && o != Flora.T_BOULDER && o != Flora.T_ORCHARD && o != Flora.T_FRUIT && o != Flora.T_ARCH && Math.Abs(land.StandY(x, z) - y0) < .35;
        }

        // ptbSeen(x, z, u): nothing tall 2.5 toward the camera
        bool Seen(double x, double z, double ux, double uz)
        {
            for (double q = .5; q <= (Eager ? 1.51 : 2.51); q += .5)
            {
                int c = CellAt(x + ux * q, z + uz * q), o = land.Obj[c];
                if (land.Bld[c] != 0 || o == Flora.T_TREE || o == Flora.T_BOULDER || o == Flora.T_ORCHARD || o == Flora.T_FRUIT || o == Flora.T_ARCH) return false;
            }
            return true;
        }

        // step U901: on the campaign's island the farm stands close among houses, with people and other animals about, and in an hour of play there was not one fight; so it asks for less room there
        public bool Eager;
        sealed class Site { public double D0x, D0z, Mx, Mz, Dex, Dez, Off, Mv, Cw, Fw, D; }

        // ptbStart(any)
        public bool Start(bool any)
        {
            Why = "";
            if (St != "off") { Why = "busy"; return false; }
            if (!any && !Want()) { Why = "notok"; return false; }
            double pdx = (CamPX != null ? CamPX() : Cx()) - Cx(), pdz = (CamPZ != null ? CamPZ() : Cz() + 1) - Cz(), pl = Hyp(pdx, pdz);
            if (pl == 0) pl = 1;
            double ux = pdx / pl, uz = pdz / pl, Rr = any ? 14 : 9, bk = 1e9;
            Site best = null; int bestK = -1; double bestPh = 0, bestY0 = 0;
            for (int k = 0; k < Roosters.N; k++)
            {
                var h = roos.List[k];
                if (h.B == null || !h.Ok || roos.Crow == k) continue;
                if (Hyp(h.X - Cx(), h.Z - Cz()) > Rr + 2) continue;
                if (FolkNear != null && FolkNear(h.X, h.Z)) continue;
                double y0 = land.StandY(Math.Floor(h.X) + .5, Math.Floor(h.Z) + .5), ph = Rand() < .5 ? .35 : -.35;
                int[] sgs = Rand() < .5 ? new[] { 1, -1 } : new[] { -1, 1 };
                var b = h.B;
                Func<double, double, bool> L = (lx, lz) => Dry(lx, lz, y0);
                Func<double, double, bool> HL = (lx, lz) => hens.Land(hens.CellAt(lx, lz), b);
                Func<double, double, bool> F = (lx, lz) => L(lx, lz) && Math.Abs(land.StandY(lx, lz) - y0) < (Eager ? .14 : .05);
                Func<double, double, bool> L2 = (lx, lz) => F(lx, lz) && F(lx + .15, lz) && F(lx - .15, lz) && F(lx, lz + .15) && F(lx, lz - .15);
                Func<double, double, double, double, double, double> run = (rx, rz, rdx, rdz, rmx) =>
                {
                    double rl = 0;
                    for (double rq = .1; rq <= rmx + .001; rq += .1) { if (!L(rx + rdx * rq, rz + rdz * rq)) break; rl = rq; }
                    return rl;
                };
                var C = new List<double[]> { new[] { h.X, h.Z, 0, 1 } };
                int over = Eager ? 1 : 0;      // a step out of the yard too
                for (int i = b.I - 1 - over; i <= b.I + 2 + over; i++)
                    for (int j = b.J - 1 - over; j <= b.J + 2 + over; j++)
                    {
                        if (!land.Inb(i, j) || !hens.Land(land.Idx(i, j), b)) continue;
                        double x = i + .5, z = j + .5, dd = Hyp(x - h.X, z - h.Z);
                        if (dd > .3 && dd < (Eager ? 3 : 1.8)) C.Add(new[] { x, z, dd, 0 });
                    }
                Site got = null; double gk = 1e9;
                foreach (var c in C)
                {
                    double cx = c[0], cz = c[1]; bool here = c[3] == 1;
                    double d = Hyp(cx - Cx(), cz - Cz());
                    if (d > Rr) continue;
                    if (!any && Project != null)
                    {
                        var v = Project(cx, y0 + .2, cz);
                        if (v[2] >= 1 || Math.Abs(v[0]) > (Eager ? .85 : .6) || Math.Abs(v[1]) > (Eager ? .75 : .55)) continue;
                    }
                    if (!Seen(cx, cz, ux, uz)) continue;
                    Site one = null;
                    foreach (double off in new[] { 0, .3, -.3, .6, -.6 })
                    {
                        foreach (int sg in sgs)
                        {
                            Dir(uz * sg, -ux * sg, off, out double d0x, out double d0z);
                            Dir(d0x, d0z, ph, out double dex, out double dez);
                            foreach (var v in MV)
                            {
                                double mx = here ? cx + d0x * R + v[0] : cx + v[0], mz = here ? cz + d0z * R + v[1] : cz + v[1];
                                if (Crowded != null && Crowded(mx, mz)) continue;
                                double hx = mx - d0x * R, hz = mz - d0z * R, wl = Hyp(hx - h.X, hz - h.Z);
                                bool ok = true;
                                for (double q = .2; q < wl && ok; q += .2) ok = L(h.X + (hx - h.X) * q / wl, h.Z + (hz - h.Z) * q / wl);
                                for (double q = 0; q <= 1.01 && ok; q += .25)
                                {
                                    Dir(d0x, d0z, ph * q, out double ex, out double ez);
                                    ok = L2(mx - ex * R, mz - ez * R) && L2(mx + ex * R, mz + ez * R) && HL(mx - ex * R, mz - ez * R) && L(mx - ex * (R + .15), mz - ez * (R + .15)) && L(mx + ex * (R + .15), mz + ez * (R + .15));
                                }
                                if (ok) ok = L(mx + dex * (R + .45), mz + dez * (R + .45));
                                if (!ok) continue;
                                double cw = run(mx + d0x * R, mz + d0z * R, d0x, d0z, 2.2), fw = run(mx + dex * R, mz + dez * R, dex, dez, 2.6);
                                one = new Site { D0x = d0x, D0z = d0z, Mx = mx, Mz = mz, Dex = dex, Dez = dez, Off = off, Mv = here ? Hyp(v[0], v[1]) : wl, Cw = cw >= 1.4 ? cw : 0, Fw = fw >= 2.2 ? fw : 0, D = d };
                                break;
                            }
                            if (one != null) break;
                        }
                        if (one != null) break;
                    }
                    if (one == null) continue;
                    double kk = one.D + Math.Abs(one.Off) * 2 + one.Mv * 1.5;
                    if (kk < gk) { gk = kk; got = one; }
                }
                if (got == null) continue;
                double k2 = gk + Rand() * .5;
                if (k2 < bk) { bk = k2; best = got; bestK = k; bestPh = ph; bestY0 = y0; }
            }
            if (best == null) { Why = "nosite"; return false; }
            var hb = roos.List[bestK];
            double hcx = best.Mx + best.Dex * (.7 - R), hcz = best.Mz + best.Dez * (.7 - R);
            bool chase = hens.Land(hens.CellAt(hcx, hcz), hb.B);
            for (int m = 0; m < 5 && chase; m++) chase = Dry(hcx + MV[m][0], hcz + MV[m][1], bestY0);
            K = bestK; B = hb.B; Hx = hb.X; Hz = hb.Z; D0x = best.D0x; D0z = best.D0z; Mx = best.Mx; Mz = best.Mz; Phi = bestPh; R0 = hb.Rot;
            Ua = Math.Atan2(ux, uz); Y0 = bestY0; Cw = best.Cw; Fw = best.Fw; Off = best.Off; Chase = chase ? .7 : 0;
            HasLast = false; Said = false; Ch = .6; I = -1;
            N++; Next();
            return true;
        }

        void Next()
        {
            I++;
            if (I >= SEQ.Length) { End(); return; }
            St = SEQ[I]; U = 0; Dur = DUR[I];
        }

        public void End()
        {
            var h = K >= 0 ? roos.List[K] : null;
            if (h != null && h.B != null && h.B == B && HasLast) { h.X = h.Tx = Lx; h.Z = h.Tz = Lz; h.Rot = Lry; h.Wait = 2 + Rand() * 2; }
            St = "off"; I = -1; K = -1; B = null; HasLast = false; Cool = 700 + Rand() * 300;
            Shown[0] = Shown[1] = false; Nf = 0;
        }

        public double Clock() => T0[Math.Max(0, I)] + U;

        static FightPose P(FightPose o, double x, double z, double ry, double pitch, double hop, double wing, double size, double puff)
        {
            o.X = x; o.Z = z; o.Ry = ry; o.Pitch = pitch; o.Hop = hop; o.Wing = wing; o.Size = size; o.Puff = puff;
            return o;
        }

        // ptbAt(k, st, u, dur, t): rooster k (0 the farm's, 1 the stranger)
        public FightPose At(int k, string st, double u, double dur, double t, FightPose o)
        {
            double e = Math.Min(1, u / dur); bool m = !ReducedMotion; int sd = k != 0 ? 1 : -1;
            double bob = m ? .07 * Math.Sin(t * 9 + k * 1.3) : 0;
            Func<double, double, double, double> flap = (fa, fb, fs) => m ? fa + fb * Math.Sin(t * fs + k * 2) : fa;
            void At2(double af, double aoff, out double ax0, out double az0, out double ary)
            {
                Dir(D0x, D0z, af, out double adx, out double adz);
                ax0 = Mx + adx * (sd * R + aoff); az0 = Mz + adz * (sd * R + aoff); ary = Math.Atan2(-sd * adx, -sd * adz);
            }
            if (st == "come")
            {
                double lo = Sstep(.7, 1, e);
                if (k == 0)
                {
                    At2(0, 0, out double px, out double pz, out double pr);
                    double wl = Hyp(px - Hx, pz - Hz), w = Sstep(.1, .6, e), fy = pr; bool go = e > .1 && e < .6 && wl > .03;
                    px = Hx + (px - Hx) * w; pz = Hz + (pz - Hz) * w;
                    if (wl > .4)
                    {
                        double ax = px - Hx; if (ax == 0) ax = 1e-6;
                        double wy = Math.Atan2(ax, pz - Hz);
                        pr = e < .5 ? Lerp(R0, wy, Sstep(0, .12, e)) : Lerp(wy, fy, Sstep(.5, .66, e));
                    }
                    else pr = Lerp(R0, fy, Sstep(0, .5, e));
                    return P(o, px, pz, pr, .38 * lo + bob * lo + (go && wl > .4 ? .2 : 0), go && m ? Math.Abs(Math.Sin(t * (wl > .4 ? 15 : 10))) * (wl > .4 ? .03 : .015) : 0, go && wl > .6 ? flap(.35, .25, 26) : W0, 1, lo);
                }
                if (Cw != 0)
                {
                    double f = Math.Min(1, e / .85), g = 1 - (1 - f) * (1 - f); bool walk = f < 1 && m;
                    At2(0, Cw * (1 - g), out double x, out double z, out double ry);
                    return P(o, x, z, ry, .38 * lo + (walk ? .12 * Math.Max(0, Math.Sin(t * 10)) : 0), walk ? Math.Abs(Math.Sin(t * 10)) * .02 : 0, W0, 1, lo);
                }
                {
                    double f = Math.Min(1, e / .6);
                    At2(0, 1.8 * (1 - f), out double x, out double z, out double ry);
                    return P(o, x, z, ry, f < 1 ? -.15 : .38 * lo, 1.1 * (1 - Sstep(0, 1, f)), f < 1 ? flap(1.1, .4, 30) : W0 + .6 * (1 - Sstep(.6, .68, e)), Sstep(0, .08, e), lo);
                }
            }
            if (st == "face")
            {
                double f = Phi * Sstep(0, 1, e), a = k != 0 ? .68 : .4, l = e > a && e < a + .18 ? .07 * Math.Sin(Math.PI * (e - a) / .18) : 0;
                At2(f, -sd * l, out double x, out double z, out double ry);
                return P(o, x, z, ry, .4 + bob + l * 2, m ? .012 * Math.Abs(Math.Sin(t * 5 + k)) : 0, W0 + l * 4, 1, 1);
            }
            if (st == "jump")
            {
                double q = Math.Min(2, Math.Floor(u / JT)), g = u / JT - q, air = Sstep(.05, .15, g) * (1 - Sstep(.72, .84, g)), arc = Math.Sin(Math.PI * TerraMath.Clamp((g - .1) / .66, 0, 1));
                At2(Phi, -sd * .1 * arc, out double x, out double z, out double ry);
                ry += air * (m ? .15 * Math.Sin(t * 7 + k) : 0);
                return P(o, x, z, ry, .4 * (1 - air) - .6 * air, (k != 0 && q == 2 ? .13 : .17) * arc, W0 * (1 - air) + air * flap(1, .45, 30), 1, 1);
            }
            if (st == "flee")
            {
                Dir(D0x, D0z, Phi, out double dx, out double dz);
                if (k != 0)
                {
                    if (e < .14)
                    {
                        At2(Phi, 0, out double x0, out double z0, out double r0);
                        return P(o, x0, z0, Lerp(r0, r0 + Math.PI, Sstep(0, .14, e)), -.25, 0, flap(.5, .3, 26), 1, 0);
                    }
                    double s = (e - .14) / .86, ry = Math.Atan2(dx, dz), sz = 1 - Sstep(.82, 1, e);
                    if (Fw != 0)
                    {
                        At2(Phi, Fw * s * (.6 + .4 * s), out double x1, out double z1, out double _);
                        return P(o, x1, z1, ry, .2, m ? Math.Abs(Math.Sin(t * 14)) * .03 : 0, flap(.5, .35, 28), sz, 0);
                    }
                    double rr = Math.Min(1, s / .25), fl = Math.Max(0, (s - .25) / .75);
                    At2(Phi, .35 * rr + 2.3 * fl, out double x2, out double z2, out double __);
                    return fl > 0 ? P(o, x2, z2, ry, -.25, 1.4 * (1 - (1 - fl) * (1 - fl)), flap(1.1, .45, 30), sz, 0)
                                  : P(o, x2, z2, ry, .2, m ? Math.Abs(Math.Sin(t * 14)) * .03 : 0, flap(.5, .35, 28), sz, 0);
                }
                bool runs = e > .12 && e < .6 && Chase > 0;
                At2(Phi, Chase * Sstep(.12, .6, e), out double x3, out double z3, out double r3);
                return P(o, x3, z3, r3, .1 + (runs ? .15 : 0) * (1 - Sstep(.5, .6, e)), runs && m ? Math.Abs(Math.Sin(t * 13)) * .025 * (1 - Sstep(.5, .6, e)) : 0, runs ? flap(.3, .2, 24) : W0, 1, 1 - Sstep(.6, 1, e));
            }
            if (st == "crow")
            {
                if (k != 0) return P(o, 0, 0, 0, 0, 0, W0, 0, 0);
                At2(Phi, Chase, out double x, out double z, out double ry);
                ry = Lerp(ry, Ua, .35 * Sstep(0, .2, e));
                double c = u, pitch = c < .35 ? -.5 * c / .35 : c < 2 ? -.5 - (m ? Math.Sin(c * 26) * .04 : 0) : -.5 * Math.Max(0, 1 - (c - 2) / .5);
                bool fl = c > .08 && c < 1.05;
                return P(o, x, z, ry, pitch * .6, fl ? Math.Sin(Math.PI * (c - .08) / .97) * .035 : 0, fl ? (m ? .75 + .55 * Math.Sin((c - .08) * 32) : .6) : W0, 1, 0);
            }
            return P(o, 0, 0, 0, 0, 0, W0, 0, 0);
        }

        // updatePtb305(dt, t), after the roosters
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                Shown[0] = Shown[1] = false; Nf = 0;
                if ((Cool -= dt) <= 0) { Cool = 40; if (Want() && Start(false)) Cool = 700; }
                return;
            }
            var h = roos.List[K];
            if (h.B == null || h.B != B) { Why = "farm"; End(); return; }
            if (BearNear != null && BearNear(Mx, Mz)) { Why = "bear"; End(); return; }
            double u0 = U; U += dt;
            if (U >= Dur) { Next(); if (St == "off") return; }
            string st = St; double u = U, dur = Dur;
            for (int k = 0; k < 2; k++)
            {
                var r = At(k, st, u, dur, t, Poses[k]);
                Shown[k] = r.Size >= .01;
                if (Shown[k] && k == 0) { HasLast = true; Lx = r.X; Lz = r.Z; Lry = r.Ry; }
            }
            double T = Clock(); int nf = 0;
            for (int j = 0; j < 3; j++)
            {
                double tau = T - (T0[2] + (j + .45) * JT);
                if (tau < 0) break;
                for (int q = 0; q < 4; q++)
                {
                    int n = j * 4 + q;
                    double a = n * 2.39996 + N * .7, vr = .2 + .07 * (n % 3), D = .55 * (1 - Math.Exp(-2 * tau)), g = Y0;
                    double y = Math.Max(g + .006, g + .3 + .03 * q + .1 * (1 - Math.Exp(-6 * tau)) - .1 * tau), Lk = Math.Min(1, (y - g - .006) / .06);
                    double x = Mx + Math.Cos(a) * vr * D + .03 * Math.Sin(tau * 4 + a) * Math.Min(1, (y - g) / .15), z = Mz + Math.Sin(a) * vr * D;
                    var f = Feathers[nf++];
                    f.X = x + TerraMath.Wdx(x, z); f.Y = Math.Max(y, land.StandY(x, z) + .006); f.Z = z + TerraMath.Wdz(x, z);
                    f.Rx = Lk * .9 * Math.Sin(tau * 3 + a); f.Ry = a; f.Rz = Lk * .6 * Math.Sin(tau * 5 + a * 1.7);
                }
            }
            Nf = nf;
            bool near = Hyp(Mx - Cx(), Mz - Cz()) < 16 && Cd() < 45;
            if (near)
            {
                if (st == "come" && u0 < 1 && u >= 1) { this.Beep(400, .09, .011, "square", 300); this.Beep(380, .12, .011, "square", 280, .14); }
                if (st == "face" && (Ch -= dt) <= 0) { Ch = .5 + Rand() * .5; this.Beep(300 + Rand() * 50, .07, .009, "square", 230); }
                if (st == "jump")
                    for (int j = 0; j < 3; j++)
                    {
                        double uc = (j + .45) * JT; if (!(u0 < uc && u >= uc)) continue;
                        this.Hiss(1300, 500, .25, .035, 1.2); this.Beep(560, .06, .012, "square", 400); this.Beep(480, .05, .01, "square", 360, .08);
                    }
                if (st == "crow" && u0 < .35 && u >= .35)
                {
                    const double v = .011;
                    this.Beep(560, .13, v, "sawtooth", 640); this.Beep(720, .13, v, "sawtooth", 780, .15); this.Beep(850, .2, v * 1.1, "sawtooth", 940, .3);
                    this.Beep(990, .75, v, "sawtooth", 600, .52); this.Beep(1980, .7, v * .25, "square", 1200, .54);
                }
                if (st == "flee" && u < 1.8 && (Ch -= dt) <= 0) { Ch = .16 + Rand() * .12; this.Beep(720 + Rand() * 120, .06, .01, "square", 540); }
            }
            if (!Said && st == "jump" && u > .6 && near)
            {
                Said = true;
                if (ChronOnce == null || ChronOnce(CHRON)) { Says++; Toast?.Invoke(SAY, 3.2f); }
            }
        }
    }
}
