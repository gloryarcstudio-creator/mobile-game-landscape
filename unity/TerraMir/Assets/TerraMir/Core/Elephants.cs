// A cow elephant and her calf at the warm land's lake (step U301), the prototype's updateEle424 (ELE, eleFlat, eleFlatS, eleGround,
// eleSite, eleOk, eleGo, eleSpray, eleDrop, eleTurn, eleStep, elePose, eleDraw, eleSprayDrops): every 5 s while they graze (or until
// found) the site is checked: a shore cell next to the lake's water (cells under height 2 within 4.6 of its middle 24.5, 113.2) that
// is open ground, flat on its landward half, the easternmost first, with a home 3–5.5 away from the water reached by a clear walk
// both ways; the calf's spot is beside the cow at the shore. The cow (1.5 times true size) grazes at home 20–35 s (her trunk plucking
// grass), walks .28 a second to the shore, turns to the water, drinks 7 s (trunk to the water and to her mouth; a trumpet when near),
// sprays 2.6 s (trunk up and back, a fan of drops over her back), drinks 4 s, sprays again and walks home. The calf (.6 of her) follows
// behind, stands beside her at the shore and copies her. Shown while land 7 is open, the view under 32 and the site within 15 of it;
// they fade in and out. The chronicle and a message on the first spray near. Looks and sound only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Elephants
    {
        public const string CHRON = "ele424";       // «К озеру Тёплой земли пришли слониха и слонёнок: пьют и обливаются водой»
        public const string SEEN_T = "Слоны пришли к озеру на водопой!";
        public const double SIZE = 1.5, LX = 24.5, LZ = 113.2;   // ELE_S, ELE_LX, ELE_LZ
        public const int ND = 56;                   // eleD's count
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.eleHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Graze, Walk, Turn, Drink, Spray }
        const int P_WALK = 0, P_GRAZE = 1, P_DRINK = 2, P_SPRAY = 3, P_SPLASH = 4;   // elePose's st
        // an elephant: place, heading, size, the trunk's root angle and curl, the walk's phase, the tilt, the trunk's tip and its
        // last angle, the height
        public sealed class Beast { public double X, Z, H, S, A0 = -1.4, Cu = .1, Wph, Tilt, Tth, Y; public readonly double[] Tip = new double[3]; }
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, Age; }
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        static readonly double[][] FLAT = { new[] { .45, 0 }, new[] { -.45, 0 }, new[] { 0, .45 }, new[] { 0, -.45 }, new[] { .32, .32 }, new[] { -.32, .32 }, new[] { .32, -.32 }, new[] { -.32, -.32 } };
        static readonly double[][] FLAT_S = { new[] { -.42, 0 }, new[] { -.3, .3 }, new[] { -.3, -.3 }, new[] { 0, .3 }, new[] { 0, -.3 }, new[] { -.15, 0 } };
        // the legs' places on the body and which way each swings
        public static readonly double[][] LEGS = { new[] { .15, .09, 1 }, new[] { .15, -.09, -1 }, new[] { -.15, .09, -1 }, new[] { -.15, -.09, 1 } };

        // ELE
        public double K, Chk, Fh, T = 8, Tt, Em;
        public int Sites, N, Trips, Drinks, Sprays;
        public bool Init, Said, ToHome;             // ToHome: ELE.to is 'home'
        public Doing St;
        public double[] Hp = { 0, 0 }, Sp = { 0, 0 }, Cs = { 0, 0 };
        public readonly Beast M = new Beast { S = SIZE }, C = new Beast { S = SIZE * .6 };
        public readonly List<Drop> Dr = new List<Drop>();
        // drawn while Shown: the cow (0) and the calf (1) at BodyAt [x, y, z, turn about y, 0, tilt about z, size] (the cow's tusks
        // too), each ear on it moved (.24, .43, ±.12) and turned ±(.25 + EarFl) about its y, each leg moved (LEGS x, .24, z) and
        // swung LEGS sign × LegSw about its z, the trunk's 7 balls at TrunkAt[animal × 7 + ball] [x, y on it, turn about z, length,
        // width]; NDrop drops at DropAt [x, y, z, size]
        public bool Shown;
        public int NDrop;
        public readonly double[][] BodyAt = { new double[7], new double[7] }, TrunkAt = new double[14][], DropAt = new double[ND][];
        public readonly double[] EarFl = new double[2], LegSw = new double[2];
        readonly LandShape land; readonly Lands lands;

        public Elephants(LandShape land, Lands lands, int seed = 424)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 14; k++) TrunkAt[k] = new double[5];
            for (int k = 0; k < ND; k++) DropAt[k] = new double[4];
        }

        // lifeGround68(c, k, tr)
        bool Life(int c, int k, bool tr)
        {
            int o = land.Obj[c];
            return !land.Thorny(c) && land.Region[c] == k && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0
                && (o == 0 || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY || (tr && o == Flora.T_TREE)) && !lands.Hidden(c);
        }

        // cellAt(x, z)
        int CellAt(double x, double z) => Guide.CellAt(land, x, z);

        // walk68(k, x0, z0, x1, z1): a clear walk on land k, no step over 1
        public bool Walk68(int k, double x0, double z0, double x1, double z1)
        {
            double d = TerraMath.JsHypot(x1 - x0, z1 - z0); int n = (int)Math.Ceiling(d * 2), pc = CellAt(x0, z0);
            if (!land.Inb((int)Math.Floor(x1), (int)Math.Floor(z1))) return false;
            for (int q = 1; q <= n; q++)
            {
                int c = CellAt(x0 + (x1 - x0) * q / n, z0 + (z1 - z0) * q / n);
                if (!Life(c, k, false) || Math.Abs(land.Heights[c] - land.Heights[pc]) > 1) return false;
                pc = c;
            }
            return true;
        }

        // eleFlat(x, z)
        bool Flat(double x, double z)
        {
            double y = land.StandY(x, z);
            foreach (var o in FLAT) if (Math.Abs(land.StandY(x + o[0], z + o[1]) - y) > .08) return false;
            return true;
        }

        // eleFlatS(x, z, fx, fz): flat on the landward half
        bool FlatS(double x, double z, double fx, double fz)
        {
            double y = land.StandY(x, z), px = -fz, pz = fx;
            foreach (var o in FLAT_S) if (Math.Abs(land.StandY(x + fx * o[0] + px * o[1], z + fz * o[0] + pz * o[1]) - y) > .08) return false;
            return true;
        }

        // eleGround(x, z)
        public bool Ground(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            return Life(c, 7, false) && land.Obj[c] == 0;
        }

        // eleSite()
        public bool Site()
        {
            Sites++;
            var lake = new HashSet<int>();
            for (int j = (int)Math.Floor(LZ - 5); j <= (int)Math.Ceiling(LZ + 5); j++)
                for (int i = (int)Math.Floor(LX - 5); i <= (int)Math.Ceiling(LX + 5); i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Heights[c] < 2 && land.BridgeAt[c] == 0 && TerraMath.JsHypot(i + .5 - LX, j + .5 - LZ) < 4.6) lake.Add(c);
                }
            double[] bSp = null, bHp = null, bCs = null; double bFh = 0, bs = 1e9;
            for (int j = (int)Math.Floor(LZ - 6); j <= (int)Math.Ceiling(LZ + 6); j++)
                for (int i = (int)Math.Floor(LX - 6); i <= (int)Math.Ceiling(LX + 6); i++)
                {
                    if (!land.Inb(i, j)) continue;
                    double x = i + .5, z = j + .5;
                    if (!Ground(x, z)) continue;
                    int wx = 0, wz = 0;
                    foreach (var o in DIRS) if (land.Inb(i + o[0], j + o[1]) && lake.Contains(land.Idx(i + o[0], j + o[1]))) { wx += o[0]; wz += o[1]; }
                    if (wx == 0 && wz == 0) continue;
                    double sc = -x + .01 * TerraMath.Hash(i * 1.3, j * 2.1);
                    if (sc >= bs) continue;
                    double L = TerraMath.JsHypot(wx, wz), fx = wx / L, fz = wz / L;
                    if (!FlatS(x, z, fx, fz)) continue;
                    double[] home = null; double hs = 1e9;
                    for (int b = -6; b <= 6; b++)
                        for (int a = -6; a <= 6; a++)
                        {
                            double hx = x + a, hz = z + b, dd = TerraMath.JsHypot(a, b);
                            if (dd < 3 || dd > 5.5 || (a * fx + b * fz) > -.3 * dd) continue;
                            double q = Math.Abs(dd - 4) + (a * fx + b * fz) / dd;
                            if (q >= hs) continue;
                            if (!Ground(hx, hz) || !Flat(hx, hz) || !Walk68(7, x, z, hx, hz) || !Walk68(7, hx, hz, x, z)) continue;
                            hs = q; home = new[] { hx, hz };
                        }
                    if (home == null) continue;
                    double px = -fz, pz = fx; double[] cs = null;
                    foreach (int sg in new[] { 1, -1 })
                    {
                        double cx = x + px * .55 * sg - fx * .15, cz = z + pz * .55 * sg - fz * .15;
                        if (Ground(cx, cz)) { cs = new[] { cx, cz }; break; }
                    }
                    if (cs == null) cs = new[] { x - fx * .6, z - fz * .6 };
                    bs = sc; bSp = new[] { x + fx * .22, z + fz * .22 }; bHp = home; bCs = cs; bFh = Math.Atan2(fz, fx);
                }
            if (bSp == null) { Init = false; return false; }
            Sp = bSp; Hp = bHp; Cs = bCs; Fh = bFh; Init = true; St = Doing.Graze; T = 8; N = 0; Dr.Clear();
            M.X = Hp[0]; M.Z = Hp[1]; M.H = Math.Atan2(Sp[1] - M.Z, Sp[0] - M.X); C.X = M.X - Math.Cos(M.H) * .6; C.Z = M.Z - Math.Sin(M.H) * .6; C.H = M.H;
            return true;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 32 && TerraMath.JsHypot((Sp[0] + Hp[0]) / 2 - CamX(), (Sp[1] + Hp[1]) / 2 - CamZ()) < 15;   // eleOk

        // eleGo(): off to the water now
        public bool Go()
        {
            if (!Init || St != Doing.Graze) return false;
            St = Doing.Walk; ToHome = false;
            return true;
        }

        // eleSpray(): spray now
        public bool Spray()
        {
            if (!Init || St != Doing.Drink) return false;
            St = Doing.Spray; T = 2.6; Sprays++;
            return true;
        }

        // eleDrop(x, y, z, vx, vy, vz)
        void Add(double x, double y, double z, double vx, double vy, double vz)
        {
            if (Dr.Count >= ND) Dr.RemoveAt(0);
            Dr.Add(new Drop { X = x, Y = y, Z = z, Vx = vx, Vy = vy, Vz = vz, Age = 0 });
        }

        // eleTurn(E, th, d)
        static double Turn(Beast e, double th, double d)
        {
            double dh = th - e.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); e.H += dh * Math.Min(1, d * 2.5);
            return Math.Abs(dh);
        }

        // eleStep(E, tx, tz, sp, d): true when there
        static bool Step(Beast e, double tx, double tz, double sp, double d)
        {
            double dx = tx - e.X, dz = tz - e.Z, L = TerraMath.JsHypot(dx, dz);
            if (L < .05) return true;
            double dh = Turn(e, Math.Atan2(dz, dx), d);
            if (dh < .6) { double v = Math.Min(L, sp * d); e.X += dx / L * v; e.Z += dz / L * v; e.Wph += v * 13 / e.S; }
            return false;
        }

        // elePose(E, st, ph, d): the trunk and tilt ease toward the pose
        static void Pose(Beast e, int st, double ph, double d)
        {
            double a = -1.4 + .08 * Math.Sin(ph * 1.3), c = .1, tl = 0;
            if (st == P_GRAZE) { double u = ph % 3; if (u < 1.8) { a = -1.15; c = -.05; } else { a = -1.5; c = .55; } }
            else if (st == P_DRINK) { double u = ph % 2.3; tl = .2; if (u < 1.4) { a = -1.25; c = -.04; } else { a = -1.45; c = .62; } }
            else if (st == P_SPRAY) { a = .9; c = .24; tl = .04; }
            else if (st == P_SPLASH) { a = -1.15 + .35 * Math.Sin(ph * 4); c = .15 + .1 * Math.Sin(ph * 3); tl = .1; }
            double r = Math.Min(1, d * 4); e.A0 += (a - e.A0) * r; e.Cu += (c - e.Cu) * r; e.Tilt += (tl - e.Tilt) * Math.Min(1, d * 2);
        }

        // eleDraw(E, bi, K, walking, tusk)
        void Draw(Beast e, int bi, double kk, bool walking)
        {
            double s = e.S * kk, y = (land.ArtRevision >= 455 ? land.Underfoot(e.X + TerraMath.Wdx(e.X, e.Z) * .3, e.Z + TerraMath.Wdz(e.X, e.Z) * .3) : land.StandY(e.X, e.Z)) + (walking ? .01 * s * Math.Abs(Math.Sin(e.Wph)) : 0);
            double bx = e.X + TerraMath.Wdx(e.X, e.Z) * .3, bz = e.Z + TerraMath.Wdz(e.X, e.Z) * .3;
            var o = BodyAt[bi]; o[0] = bx; o[1] = y; o[2] = bz; o[3] = -e.H; o[4] = 0; o[5] = -e.Tilt; o[6] = s;
            EarFl[bi] = .2 + .35 * Math.Pow(.5 + .5 * Math.Sin(Tt * 2.1 + bi * 1.7), 3);
            LegSw[bi] = walking ? Math.Sin(e.Wph) * .35 : 0;
            double px = .38, py = .36, th = e.A0;
            for (int i = 0; i < 7; i++)
            {
                th = e.A0 + i * e.Cu; double len = .062, r = .05 - i * .0042, mx = px + Math.Cos(th) * len * .5, my = py + Math.Sin(th) * len * .5;
                var t = TrunkAt[bi * 7 + i]; t[0] = mx; t[1] = my; t[2] = th; t[3] = len * 1.3; t[4] = r * 2;
                px += Math.Cos(th) * len; py += Math.Sin(th) * len;
            }
            // the tip: (px, py, 0) through the body's matrix (turned -tilt about z, then -heading about y)
            double ca = Math.Cos(-e.Tilt), sa = Math.Sin(-e.Tilt), cb = Math.Cos(-e.H), sb = Math.Sin(-e.H), lx = px * s, ly = py * s,
                   rx = lx * ca - ly * sa, ry = lx * sa + ly * ca;
            e.Tip[0] = bx + rx * cb; e.Tip[1] = y + ry; e.Tip[2] = bz - rx * sb; e.Tth = th; e.Y = y;
        }

        // eleSprayDrops(E, rate, d, sp)
        void SprayDrops(Beast e, double rate, double d, double sp)
        {
            Em += rate * d;
            while (Em >= 1)
            {
                Em--;
                double c = Math.Cos(e.Tth), v = (.9 + .5 * Rand()) * sp, a = e.H + (Rand() - .5) * .6;
                Add(e.Tip[0], e.Tip[1], e.Tip[2], c * Math.Cos(a) * v, Math.Sin(e.Tth) * v + .6 * Rand(), c * Math.Sin(a) * v);
            }
        }

        // updateEle424(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7))
            {
                if (Init) { Init = false; K = 0; Dr.Clear(); Shown = false; NDrop = 0; }
                return;
            }
            if ((Chk -= d) <= 0) { Chk = 5; if (!Init || (St == Doing.Graze && (!Ground(Hp[0], Hp[1]) || !Ground(Sp[0], Sp[1])))) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; NDrop = 0; return; }
            double kk = K, m = ReducedMotion ? 0 : 1;
            bool near = CamDist() < 24 && TerraMath.JsHypot(Sp[0] - CamX(), Sp[1] - CamZ()) < 10, mw = false, cw = false;
            if (!Hold)
            {
                Tt += d * m; double dd = d * m;
                if (St == Doing.Graze) { if ((T -= d) <= 0) { St = Doing.Walk; ToHome = false; } }
                else if (St == Doing.Walk)
                {
                    var g = ToHome ? Hp : Sp; mw = true;
                    if (Step(M, g[0], g[1], .28, dd)) { if (!ToHome) St = Doing.Turn; else { St = Doing.Graze; T = 20 + Rand() * 15; } }
                }
                else if (St == Doing.Turn)
                {
                    if (Turn(M, Fh, dd) < .08 || m == 0)
                    {
                        St = Doing.Drink; T = 7; N = 0; Trips++; Drinks++;
                        if (near) { Tone?.Invoke(240, .5, .045, "sawtooth", 160, 0); Tone?.Invoke(320, .4, .035, "sawtooth", 140, .18); }
                    }
                }
                else if (St == Doing.Drink) { if ((T -= d) <= 0) { St = Doing.Spray; T = 2.6; Sprays++; } }
                else if (St == Doing.Spray)
                {
                    if ((T -= d) <= 0) { N++; if (N < 2) { St = Doing.Drink; T = 4; Drinks++; } else { St = Doing.Walk; ToHome = true; } }
                }
                // the calf
                bool atShore = St == Doing.Turn || St == Doing.Drink || St == Doing.Spray;
                double tx, tz;
                if (atShore) { tx = Cs[0]; tz = Cs[1]; }
                else if (St == Doing.Graze)
                {
                    tx = M.X - Math.Sin(M.H) * .55; tz = M.Z + Math.Cos(M.H) * .55;
                    if (!Ground(tx, tz)) { tx = M.X - Math.Cos(M.H) * .6; tz = M.Z - Math.Sin(M.H) * .6; }
                }
                else { tx = M.X - Math.Cos(M.H) * .62; tz = M.Z - Math.Sin(M.H) * .62; }
                if (!Ground(tx, tz)) { tx = C.X; tz = C.Z; }
                if (TerraMath.JsHypot(tx - C.X, tz - C.Z) > .06) { cw = true; Step(C, tx, tz, St == Doing.Walk ? .36 : .3, dd); } else Turn(C, atShore ? Fh : M.H, dd);
                Pose(M, St == Doing.Walk || St == Doing.Turn ? P_WALK : St == Doing.Graze ? P_GRAZE : St == Doing.Drink ? P_DRINK : P_SPRAY, Tt, dd);
                Pose(C, atShore && !cw ? (St == Doing.Spray ? P_SPRAY : P_SPLASH) : (St == Doing.Graze ? P_GRAZE : P_WALK), Tt + .7, dd);
                if (St == Doing.Spray && T < 2.1)
                {
                    SprayDrops(M, 26, dd, 1.2); if (!cw) SprayDrops(C, 10, dd, .8);
                    if (!Said && near)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                    }
                }
                if (St == Doing.Drink && Tt % 2.3 > 1.4 && Rand() < dd * 4) Add(M.Tip[0], M.Tip[1], M.Tip[2], 0, -.2, 0);
                foreach (var p in Dr) { p.Age += dd; p.Vy -= 3 * dd; p.X += p.Vx * dd; p.Y += p.Vy * dd; p.Z += p.Vz * dd; }
                Dr.RemoveAll(u => !(u.Age < 1.6 && u.Y > Math.Max(LandShape.WATER, land.SampleY(u.X, u.Z)) - .02));
            }
            else mw = St == Doing.Walk;
            Draw(M, 0, kk, mw); Draw(C, 1, kk, cw);
            Shown = true;
            int n = 0;
            foreach (var p in Dr) { var o = DropAt[n++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = kk; }
            NDrop = n;
        }
    }
}
