// Agamas on boulders at the foot of the smoking hill (step U330), the prototype's updateAgm453 (AGM, agmGood, agmFar, agmLvl,
// agmSite, agmRock, agmY, agmOk, agmRival, agmBob, agmTurn, agmRun): every 8 s, until found or when the middle is no longer open
// ground, the place is looked for: open ground of the warm land (no object) 4.5–9.5 from the crater, flat on its terrace step,
// with 3 or more flat neighbours on the same step, 3 from the other warm-land scenes' spots (the secretary bird's list, its
// ground, the bee-eaters' tree and the baboons' rock), 2.5 from the warm spring, 5 from the lake and 1.5 from the fiery brook;
// the score |from the crater - 7| - .4 a neighbour. Three dark rocks (the middle and two neighbours; seven-sided with a low dome,
// sunk .04); the male (blue body, orange head; dull brown at dusk, brightest while nodding) basks on the big rock and every 8–14 s
// does four push-ups with nods (2.4 s); three brown females on the small rocks and the ground, every 5–12 s one runs to a free
// spot (.7 a second, the body wiggling); a fly circles and every 6–12 s lands by a basking female, who darts and snaps it (back in
// 3 s). Every 35–55 s (or Rival()) a rival male runs in to .75 from the middle, they face, the male nods, the rival nods once, the
// male nods and lunges .1, and the rival runs off and fades. Shown while land 7 is open, the view under 30 and the rocks within 14
// of it; they fade in and out. The chronicle and a message on the first duel seen near. Looks only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Agamas
    {
        public const string CHRON = "agm453";       // «На камнях у Дымной горы самец агамы кивал головой и прогнал соперника»
        public const string SEEN_T = "Агамы спорят кивками";
        public const double SIZE = 1.3;             // AGM_S
        public const int NL = 5, NR = 3, PH3 = 100; // lizards, rocks; the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0;          // eve
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.agmHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Role { M, R, F }                // the male, the rival, a female (AGM_COL's rows m, r, f)
        public enum Doing { Bask, Run, Dart, Snap, Bob, Duel, Face, Flee, Gone }
        public enum Flying { Fly, Down, Land, Gone }
        // AGM_COL: body and head for m, r, f, then the dull dusk colours
        public static readonly int[][] COL = { new[] { 0x2f52e0, 0xf27022 }, new[] { 0x4a66b8, 0xd08048 }, new[] { 0x8a7650, 0x9c8660 } };
        public static readonly int[] DULL = { 0x6a5c4c, 0x76604a };
        // a rock: its place, size across (r), height over the ground (Up), base (sunk .04), height from the base and turn
        public sealed class Rock { public double X, Z, R, Up, Y0, H, Ry; }
        public sealed class Lizard { public Role Role; public double X, Z, H, T, Tx, Tz, Lift, Pitch, Nod, Wig, Sc, Vis = 1, Ph, Bx, Bz; public int Spot = -1; public Doing St; }
        public sealed class Fly { public double X, Y, Z, A, T = 8, Back, Tx, Tz; public int F = -1; public Flying St; }
        public sealed class Fight { public double T, A, Ph; }

        // AGM
        public double K, Chk, X, Z, Rt = 40, Warm = 1, MinAbove = 9, MaxOff, Tt;
        public int Lv, Nb, Sites, Bobs, Duels, Snaps, Runs;
        public bool Init, Said;
        public double[] Rv;                         // the rival's start [x, z, angle from the middle, distance] or null
        public readonly List<Rock> R = new List<Rock>();
        public readonly List<double[]> Spots = new List<double[]>();
        public readonly Lizard[] L = new Lizard[NL];   // 0 the male, 1–3 the females, 4 the rival
        public readonly Fly Fl = new Fly();
        public Fight Du;                            // AGM.duel or null
        // AGM.why from the last look: land 7 cells, open, in the ring, flat, far, then too near a scene, the spring, the lake,
        // the brook, and with 3 neighbours
        public readonly int[] Why = new int[10];
        // drawn while Shown: NRock rocks at RockAt [x, y, z, turn about y, size across, size up]; NLiz lizards at LizAt [x, y, z,
        // turn about y, size, lift, pitch, wiggle]: the body moved (0, lift, 0), turned pitch about z and wiggle about y, the head
        // moved (.036, .024, 0) on from it and turned Nod about z; each in BodyCol and HeadCol (linear). While FlyShown the fly at
        // FlyAt [x, y, z, turn about y, size across, size up]
        public bool Shown, FlyShown;
        public int NRock, NLiz;
        public readonly double[][] RockAt = new double[NR][], LizAt = new double[NL][], BodyCol = new double[NL][], HeadCol = new double[NL][];
        public readonly double[] Nod = new double[NL], FlyAt = new double[6];
        readonly LandShape land; readonly Lands lands; readonly SecretaryBird skt; readonly BeeEaters shk; readonly Baboons bbn; readonly WarmSpring spring; readonly FieryBrook lvr;

        static readonly int[][] NB8 = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 }, new[] { 1, 1 }, new[] { -1, 1 }, new[] { 1, -1 }, new[] { -1, -1 } };
        static readonly double[][] OFF5 = { new[] { 0.0, 0 }, new[] { .26, .26 }, new[] { -.26, .26 }, new[] { .26, -.26 }, new[] { -.26, -.26 } };
        static readonly double[] RVF = { .2, .35, .5, .65, .8 };

        public Agamas(LandShape land, Lands lands, SecretaryBird skt, BeeEaters shk, Baboons bbn, WarmSpring spring, FieryBrook lvr, int seed = 453)
        {
            this.land = land; this.lands = lands; this.skt = skt; this.shk = shk; this.bbn = bbn; this.spring = spring; this.lvr = lvr;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < NR; q++) RockAt[q] = new double[6];
            for (int q = 0; q < NL; q++) { L[q] = new Lizard(); LizAt[q] = new double[8]; BodyCol[q] = new double[3]; HeadCol[q] = new double[3]; }
        }

        // lifeGround68(c, 7) with no object
        bool Life(int c)
        {
            return !land.Thorny(c) && land.Region[c] == 7 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0
                && land.Obj[c] == 0 && !lands.Hidden(c);
        }

        // agmGood(x, z)
        public bool Good(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            return Life(land.Idx(i, j)) && !land.Drowned(x, z);
        }

        // agmFar's list of the other warm-land scenes' spots (the porcupine's dkbFar adds to it)
        public List<double[]> Pts()
        {
            var P = skt.FarPts();
            if (skt.Init) P.Add(skt.C);
            if (shk.Init) P.Add(new[] { shk.X, shk.Z });
            if (bbn.Init) P.Add(new[] { bbn.X, bbn.Z });
            return P;
        }

        // agmFar(x, z): 0 when far enough, else what is too near (5 a scene, 6 the spring, 7 the lake, 8 the brook; Why's places)
        public int Far(double x, double z)
        {
            var P = Pts();
            foreach (var p in P) if (TerraMath.JsHypot(x - p[0], z - p[1]) < 3) return 5;
            double tx = spring.C != null ? spring.C[0] : 36.5, tz = spring.C != null ? spring.C[1] : 115.5;
            if (TerraMath.JsHypot(x - tx, z - tz) < 2.5) return 6;
            if (TerraMath.JsHypot(x - Elephants.LX, z - Elephants.LZ) < 5) return 7;
            foreach (var p in lvr.Pts) if (TerraMath.JsHypot(x - p[0], z - p[1]) < 1.5) return 8;
            return 0;
        }

        // agmLvl(x, z, lv, rr): open, on step lv and flat within .04 at four points rr out (the hyraxes' too)
        public bool Lvl(double x, double z, int lv, double rr = .14)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!Good(x, z) || land.Heights[land.Idx(i, j)] != lv) return false;
            double y = land.Underfoot(x, z), q = rr;
            if (Math.Abs(land.Underfoot(x + q, z) - y) > .04 || Math.Abs(land.Underfoot(x - q, z) - y) > .04) return false;
            if (Math.Abs(land.Underfoot(x, z + q) - y) > .04 || Math.Abs(land.Underfoot(x, z - q) - y) > .04) return false;
            return true;
        }

        // agmSite()
        public bool Site()
        {
            Sites++; Array.Clear(Why, 0, Why.Length);
            double[] best = null; List<int[]> bestN = null; double bs = 1e9;
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7) continue;
                    Why[0]++;
                    double x = i + .5, z = j + .5;
                    if (!Good(x, z)) continue;
                    Why[1]++;
                    double dc = TerraMath.JsHypot(x - SmokingHill.X, z - SmokingHill.Z);
                    if (dc < 4.5 || dc > 9.5) continue;
                    Why[2]++;
                    int lv = land.Heights[c];
                    if (!Lvl(x, z, lv)) continue;
                    Why[3]++;
                    int fr = Far(x, z);
                    if (fr != 0) { Why[fr]++; continue; }
                    Why[4]++;
                    var N = new List<int[]>();
                    foreach (var ab in NB8) if (Lvl(x + ab[0], z + ab[1], lv)) N.Add(ab);
                    if (N.Count < 3) continue;
                    Why[9]++;
                    double sc = Math.Abs(dc - 7) - .4 * N.Count + .01 * TerraMath.Hash(i * 2.3, j * 1.7);
                    if (sc < bs) { bs = sc; best = new[] { x, z, lv }; bestN = N; }
                }
            if (best == null) { Init = false; return false; }
            double bx = best[0], bz = best[1];
            X = bx; Z = bz; Lv = (int)best[2]; Nb = bestN.Count;
            var RR = new[] { new[] { bx, bz, .27, .17 }, new[] { bx + bestN[0][0], bz + bestN[0][1], .19, .11 }, new[] { bx + bestN[1][0], bz + bestN[1][1], .15, .08 } };
            R.Clear();
            foreach (var e in RR)
            {
                double yc = land.Underfoot(e[0], e[1]), y0 = yc - .04;
                R.Add(new Rock { X = e[0], Z = e[1], R = e[2], Up = e[3], Y0 = y0, H = yc + e[3] - y0, Ry = TerraMath.Hash(e[0] * 3.3, e[1] * 1.1) * 6.283 });
            }
            Spots.Clear(); Spots.Add(new[] { R[1].X, R[1].Z }); Spots.Add(new[] { R[2].X, R[2].Z });
            var C = new List<double[]>();
            for (int b = -2; b <= 2; b++)
                for (int a = -2; a <= 2; a++)
                    foreach (var uv in OFF5)
                    {
                        double px = bx + a + uv[0], pz = bz + b + uv[1], dd = TerraMath.JsHypot(px - bx, pz - bz);
                        if (dd < .45 || dd > 1.5 || !Lvl(px, pz, Lv) || !R.All(rk => TerraMath.JsHypot(px - rk.X, pz - rk.Z) > rk.R + .08)) continue;
                        C.Add(new[] { px, pz, dd + .3 * TerraMath.Hash(px * 7.1, pz * 3.3) });
                    }
            foreach (var p in C.OrderBy(o => o[2]))   // a stable sort, as the prototype's
            {
                if (Spots.Count >= 9) break;
                if (Spots.All(o => TerraMath.JsHypot(o[0] - p[0], o[1] - p[1]) > .3)) Spots.Add(new[] { p[0], p[1] });
            }
            Rv = null; double rq = 1e9;
            for (int b = -3; b <= 3; b++)
                for (int a = -3; a <= 3; a++)
                {
                    double px = bx + a, pz = bz + b, dd = TerraMath.JsHypot(a, b);
                    if (dd < 1.4 || dd > 3.2 || !Lvl(px, pz, Lv)) continue;
                    bool okp = true;
                    foreach (double f in RVF)
                    {
                        double qx = bx + a * f, qz = bz + b * f;
                        if (!Good(qx, qz) || land.Heights[Guide.CellAt(land, qx, qz)] != Lv) okp = false;
                    }
                    if (!okp) continue;
                    double rs = Math.Abs(dd - 2.2) + .01 * TerraMath.Hash(a + bx, b + bz);
                    if (rs < rq) { rq = rs; Rv = new[] { px, pz, Math.Atan2(b, a), dd }; }
                }
            var R0 = R[0];
            L[0] = Mk(Role.M, new[] { R0.X + .04, R0.Z }, 1);
            L[1] = Mk(Role.F, Spots[0], .82);
            L[2] = Mk(Role.F, Spots[1], .8);
            L[3] = Mk(Role.F, Spots.Count > 2 ? Spots[2] : Spots[0], .84);
            L[4] = Mk(Role.R, new[] { bx + 2, bz }, .94);
            L[0].Bx = L[0].X; L[0].Bz = L[0].Z; L[1].Spot = 0; L[2].Spot = 1; L[3].Spot = 2; L[4].Vis = 0; L[4].St = Doing.Gone;
            Du = null; Rt = 35 + Rand() * 20;
            Fl.St = Flying.Fly; Fl.T = 6 + Rand() * 6; Fl.F = -1; Fl.Back = 0; Fl.A = 0;
            Init = true; return true;
        }

        // agmSite's mk(role, sp, sc)
        Lizard Mk(Role role, double[] at, double size) =>
            new Lizard { Role = role, X = at[0], Z = at[1], H = TerraMath.Hash(at[0] * 5.1, at[1] * 2.3) * 6.283, St = Doing.Bask, T = 3 + Rand() * 6, Sc = size, Vis = 1, Spot = -1 };

        // agmRock(i, j): a rock on cell i, j (the dandelions keep off)
        public bool OnRock(int i, int j) => Init && R.Any(rk => TerraMath.JsHypot(i + .5 - rk.X, j + .5 - rk.Z) < .5 + rk.R);

        // agmY(x, z): the rock top, its sloped side or the ground
        public double TopY(double x, double z)
        {
            double y = land.Underfoot(x, z);
            foreach (var rk in R)
            {
                double d = TerraMath.JsHypot(x - rk.X, z - rk.Z);
                if (d >= rk.R) continue;
                double u = d / (.72 * rk.R);
                double top = d < .72 * rk.R ? rk.Y0 + rk.H + .18 * rk.H * Math.Sqrt(Math.Max(0, 1 - u * u)) : rk.Y0 + rk.H * (rk.R - d) / (.28 * rk.R);
                y = Math.Max(y, top);
            }
            return y;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // agmOk

        // agmRival(): a rival runs in; false when there are no agamas, they are fighting already or there is no way in
        public bool Rival()
        {
            if (!Init || Du != null) return false;
            Lizard m = L[0], r = L[4];
            if (Rv == null) return false;
            double a = Rv[2], D0 = Rv[3];
            r.X = X + Math.Cos(a) * D0; r.Z = Z + Math.Sin(a) * D0; r.St = Doing.Run; r.Tx = X + Math.Cos(a) * .75; r.Tz = Z + Math.Sin(a) * .75;
            r.Vis = 1; r.Lift = 0; r.Pitch = 0; r.Nod = 0;
            r.H = Math.Atan2(r.Tz - r.Z, r.Tx - r.X); Du = new Fight { T = 0, A = a, Ph = 0 };
            if (m.St == Doing.Bob) { m.St = Doing.Bask; m.T = 9; }
            return true;
        }

        // agmBob(L, dur, u): four push-ups with nods over dur
        static void Bob(Lizard o, double dur, double u)
        {
            double ph = u / dur * 4, s = Math.Max(0, Math.Sin(ph * Math.PI * 2));
            o.Lift = .013 * s; o.Pitch = .38 * s; o.Nod = -.45 * Math.Max(0, Math.Sin(ph * Math.PI * 4));
        }

        // agmTurn(L, th, d)
        static void Turn(Lizard o, double th, double d)
        {
            double dh = th - o.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); o.H += dh * Math.Min(1, d * 6);
        }

        // agmRun(L, sp, d): true when there
        bool Run(Lizard o, double sp, double d)
        {
            double dx = o.Tx - o.X, dz = o.Tz - o.Z, D = TerraMath.JsHypot(dx, dz);
            if (D < .02) return true;
            Turn(o, Math.Atan2(dz, dx), d * 2);
            double v = Math.Min(D, sp * d); o.X += dx / D * v; o.Z += dz / D * v; o.Wig = .35 * Math.Sin(Tt * 26);
            return false;
        }

        void Blank() { Shown = FlyShown = false; NRock = NLiz = 0; }

        // updateAgm453(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Blank(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || !Good(X, Z)) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Blank(); return; }
            double kk = K, S = SIZE * kk;
            Lizard m = L[0], rv = L[4]; var F = Fl;
            bool near = CamDist() < 22 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 9;
            Warm = 1 - TerraMath.SStep(.3, .8, Eve());
            if (!Hold)
            {
                Tt += d;
                foreach (var o in L) { o.Lift *= Math.Max(0, 1 - d * 10); o.Pitch *= Math.Max(0, 1 - d * 10); o.Nod *= Math.Max(0, 1 - d * 10); o.Wig *= Math.Max(0, 1 - d * 12); }
                var D = Du;
                if (D != null)
                {
                    D.T += d; double tm = Math.Atan2(rv.Z - m.Z, rv.X - m.X);
                    if (rv.St == Doing.Run) { if (Run(rv, .8, d)) { rv.St = Doing.Face; D.T = 0; } }
                    else if (rv.St == Doing.Face)
                    {
                        Turn(rv, tm + Math.PI, d); Turn(m, tm, d); m.St = Doing.Duel;
                        if (D.T < 2.4) Bob(m, 2.4, D.T);
                        else if (D.T < 3.6) Bob(rv, 1.2 * 2, D.T - 2.4);
                        else if (D.T < 6)
                        {
                            Bob(m, 2.4, D.T - 3.6);
                            double lu = Math.Sin(Math.Min(1, (D.T - 3.6) / 2.4) * Math.PI) * .1;
                            m.X = L[0].Bx + Math.Cos(tm) * lu; m.Z = L[0].Bz + Math.Sin(tm) * lu;
                        }
                        else
                        {
                            rv.St = Doing.Flee; rv.Tx = X + Math.Cos(D.A) * Rv[3]; rv.Tz = Z + Math.Sin(D.A) * Rv[3]; m.X = m.Bx; m.Z = m.Bz; Duels++; Bobs++;
                            if (!Said && near && kk > .5)
                            {
                                Said = true;
                                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                            }
                        }
                    }
                    else if (rv.St == Doing.Flee)
                    {
                        bool done = Run(rv, 1, d); double away = TerraMath.JsHypot(rv.X - X, rv.Z - Z);
                        if (away > Rv[3] - .5) rv.Vis = Math.Max(0, rv.Vis - d * 2.5);
                        if (done || rv.Vis <= 0) { rv.St = Doing.Gone; rv.Vis = 0; Du = null; m.St = Doing.Bask; m.T = 6 + Rand() * 6; Rt = 35 + Rand() * 20; }
                    }
                }
                else if ((Rt -= d) <= 0) { Rt = 35 + Rand() * 20; Rival(); }
                if (m.St == Doing.Bask) { if ((m.T -= d) <= 0) { m.St = Doing.Bob; m.Ph = 0; } }
                else if (m.St == Doing.Bob) { m.Ph += d; Bob(m, 2.4, m.Ph); if (m.Ph >= 2.4) { m.St = Doing.Bask; m.T = 8 + Rand() * 6; Bobs++; } }
                for (int q = 1; q < 4; q++)
                {
                    var o = L[q];
                    if (o.St == Doing.Bask)
                    {
                        if ((o.T -= d) <= 0)
                        {
                            var busy = new HashSet<int> { L[1].Spot, L[2].Spot, L[3].Spot };
                            var fr = new List<int>();
                            for (int k = 0; k < Spots.Count; k++) if (!busy.Contains(k)) fr.Add(k);
                            if (fr.Count > 0)
                            {
                                int pick = fr[(int)Math.Floor(Rand() * fr.Count)];
                                o.Spot = pick; o.Tx = Spots[pick][0]; o.Tz = Spots[pick][1]; o.St = Doing.Run; Runs++;
                            }
                            else o.T = 3;
                        }
                    }
                    else if (o.St == Doing.Run) { if (Run(o, .7, d)) { o.St = Doing.Bask; o.T = 5 + Rand() * 7; } }
                    else if (o.St == Doing.Dart) { if (Run(o, 1.2, d) || TerraMath.JsHypot(o.Tx - o.X, o.Tz - o.Z) < .07) { o.St = Doing.Snap; o.Ph = 0; } }
                    else if (o.St == Doing.Snap)
                    {
                        o.Ph += d;
                        double u = Math.Sin(Math.Min(1, o.Ph / .3) * Math.PI);
                        o.Pitch = -.25 * u; o.Nod = -.3 * u;
                        if (o.Ph > .15 && F.St == Flying.Land && F.F == q) { F.St = Flying.Gone; F.Back = 3; Snaps++; }
                        if (o.Ph >= .5)
                        {
                            o.St = Doing.Bask; o.T = 4 + Rand() * 6;
                            int bst = 0;
                            for (int k = 0; k < Spots.Count; k++)
                                if (TerraMath.JsHypot(Spots[k][0] - o.X, Spots[k][1] - o.Z) < TerraMath.JsHypot(Spots[bst][0] - o.X, Spots[bst][1] - o.Z)) bst = k;
                            o.Spot = bst;
                        }
                    }
                }
                if (F.St == Flying.Fly)
                {
                    F.A += d * 1.7;
                    F.X = X + Math.Cos(F.A) * .6 + .15 * Math.Sin(F.A * 3.1); F.Z = Z + Math.Sin(F.A * 1.3) * .55; F.Y = TopY(F.X, F.Z) + .22 + .06 * Math.Sin(F.A * 4.3);
                    if ((F.T -= d) <= 0)
                    {
                        var cand = new List<int>();
                        for (int k = 1; k < 4; k++) if (L[k].St == Doing.Bask) cand.Add(k);
                        if (cand.Count > 0)
                        {
                            int who = cand[(int)Math.Floor(Rand() * cand.Count)]; var to = L[who];
                            F.F = who; F.Tx = to.X + Math.Cos(to.H) * .2; F.Tz = to.Z + Math.Sin(to.H) * .2; F.St = Flying.Down;
                        }
                        else F.T = 2;
                    }
                }
                else if (F.St == Flying.Down)
                {
                    double ty = TopY(F.Tx, F.Tz) + .015, dx = F.Tx - F.X, dy = ty - F.Y, dz = F.Tz - F.Z, Dd = TerraMath.JsHypot(dx, dy, dz), v = Math.Min(Dd, .8 * d);
                    if (Dd > .005) { F.X += dx / Dd * v; F.Y += dy / Dd * v; F.Z += dz / Dd * v; }
                    else { F.St = Flying.Land; F.T = .6; }
                }
                else if (F.St == Flying.Land)
                {
                    var at = L[F.F];
                    if (at.St == Doing.Bask && (F.T -= d) <= 0) { at.Tx = F.X; at.Tz = F.Z; at.St = Doing.Dart; }
                    else if (at.St != Doing.Bask && at.St != Doing.Dart && at.St != Doing.Snap) { F.St = Flying.Fly; F.T = 4; }
                }
                else if (F.St == Flying.Gone) { if ((F.Back -= d) <= 0) { F.St = Flying.Fly; F.T = 6 + Rand() * 6; } }
                foreach (var o in L)
                    if (o.Vis > 0)
                    {
                        MinAbove = Math.Min(MinAbove, TopY(o.X, o.Z) - land.Underfoot(o.X, o.Z) + .001);
                        MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(o.X - X, o.Z - Z) * (o.Role == Role.R ? 0 : 1));
                    }
            }
            Shown = true; NRock = R.Count;
            for (int k = 0; k < R.Count; k++) { var ra = RockAt[k]; var rk = R[k]; ra[0] = rk.X; ra[1] = rk.Y0; ra[2] = rk.Z; ra[3] = rk.Ry; ra[4] = rk.R; ra[5] = rk.H * kk; }
            int n = 0; double W0 = Warm;
            var dull0 = Evening.Lin(DULL[0]); var dull1 = Evening.Lin(DULL[1]);
            foreach (var o in L)
            {
                if (!(o.Vis > 0)) continue;
                double sc = S * o.Sc * (o.Role == Role.R ? Math.Max(.05, o.Vis) : 1), y = TopY(o.X, o.Z);
                var a = LizAt[n]; a[0] = o.X; a[1] = y; a[2] = o.Z; a[3] = -o.H; a[4] = sc; a[5] = o.Lift; a[6] = o.Pitch; a[7] = o.Wig; Nod[n] = o.Nod;
                var cs = COL[(int)o.Role];
                int disp = o.Role != Role.F && (o.St == Doing.Bob || o.St == Doing.Duel || o.St == Doing.Face) ? 1 : 0;
                double w = o.Role == Role.F ? 1 : Math.Min(1, W0 * (.78 + .22 * disp));
                var cb = Evening.Lin(cs[0]); var ch = Evening.Lin(cs[1]);
                for (int c = 0; c < 3; c++) { BodyCol[n][c] = dull0[c] + (cb[c] - dull0[c]) * w; HeadCol[n][c] = dull1[c] + (ch[c] - dull1[c]) * w; }
                n++;
            }
            NLiz = n;
            FlyShown = F.St != Flying.Gone;
            if (FlyShown)
            {
                double fl = F.St == Flying.Land ? 0 : 1;
                FlyAt[0] = F.X; FlyAt[1] = F.Y; FlyAt[2] = F.Z; FlyAt[3] = Tt * 20 * fl; FlyAt[4] = kk * 1.3; FlyAt[5] = kk * 1.3 * (fl != 0 ? .7 + .3 * Math.Abs(Math.Sin(Tt * 60)) : 1);
            }
        }
    }
}
