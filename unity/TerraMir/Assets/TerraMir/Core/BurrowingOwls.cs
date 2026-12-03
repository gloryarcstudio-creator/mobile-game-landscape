// Burrowing owls on the Far land meadow (step U287), the prototype's updateSyc408 (SYC, sycAway, sycFlat, sycClash, sycSpot, sycSite,
// sycDive, sycHop): while the Far land is open, the camera under 30 and no rain over .3, the burrows within 14 of the view; they fade
// in and out. The burrows (looked for every 3 s when there are none, the view is 14 away, the ground changed or another scene came
// within 1.8, and they have faded): 160 tries within 9 of the view for three burrows (a triangle 1.1 and 1.0 from the first) on
// dry, free, flat Far land meadow, clear of the other Far land scenes (the coatis' clear ground; 3.5 from the leafcutters', rheas',
// tortoise's, bustards' and feather grass places, 3 from the capybaras' rest, 2 from the sloth's tree and the coatis' route). The
// mounds' holes face the view. Four owls (.85): two places at each burrow, 2+1+1. Standing they turn their heads (now and then
// right round) and bow every 2–5 s; every 4–9 s one in four dives into the hole (.5 s, 2–5 s under, .5 s out), one in five hops
// to a burrow with a free place (.9 s, flapping). At night (eve over .8) all go under, out again by day. The chronicle and a
// message near. Looks and sound only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BurrowingOwls
    {
        public const string CHRON = "syc408";       // «На лугу Дальней земли у своих нор стоят кроличьи сычи: кланяются, вертят головами и ныряют под землю»
        public const string SEEN_T = "Кроличьи сычи у нор";
        public const int N = 4;
        public static readonly string[] STATES = { "stand", "dive", "in", "pop", "hop" };
        static readonly int[][] SEATS = { new[] { 0, 0 }, new[] { 0, 1 }, new[] { 1, 0 }, new[] { 2, 0 } };
        static readonly double[][] FLAT = { new[] { 0.0, 0 }, new[] { .25, 0 }, new[] { -.25, 0 }, new[] { 0, .25 }, new[] { 0, -.25 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => 0, CamPitch = () => .7;   // cam.tx, .tz, .dist, .yaw, .pitch
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        // the other scenes: LCT.C, RHA.C, TTS.C, DRF.C, KVL.C (each [x, z] or null), ATR.C and ARM.C, CPB.site.R, the sloth's trunk
        public Func<double[][]> PlacesAt = () => null, DiggersAt = () => null;
        public Func<double[]> CapyRestAt = () => null, SlothAt = () => null;
        public bool ReducedMotion, Hold;            // Hold: frozen (G.sycHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        // a burrow: place, ground, cell, the hole's heading [x, z] and turn
        public sealed class Burrow { public double X, Z, Y, Ry; public int C; public double[] H; }
        // an owl: its number, burrow and place (0, 1), state, time, how long, the next bow, the bow, the look (now, target, time to
        // the next), turn, place, where a dive or hop started and where a hop ends
        public sealed class Owl { public int N, Bi, Sl; public string St = "stand"; public double T, Dur, Bt, Bob, La, Lt, Lk, Ry, X, Z, Y; public double[] F, G; }

        // SYC
        public double K, Chk;
        public double[] C;                          // the burrows' middle [x, z], or null
        public readonly List<Burrow> B = new List<Burrow>();
        public readonly List<Owl> A = new List<Owl>();
        public int Sites, Dives, Pops, Hops, Bobs, Turns, Clashes, Bad, MaxIn;
        public string Why = "";
        public bool Said, Fade;
        // drawn (YXZ): NMound mounds at MoundAt [x, y, z, turn about y, 0, size]; NBody owls, each a body at BodyAt [.., bow] and a head
        // at HeadAt [.., pitch]; NWing flapping wings at WingAt [x, y, z, turn, 0, flap about z, size]
        public int NMound, NBody, NWing;
        public readonly double[][] MoundAt = new double[3][], BodyAt = new double[N][], HeadAt = new double[N][], WingAt = new double[N * 2][];
        readonly LandShape land; readonly Lands lands; readonly Coatis nsh;

        public BurrowingOwls(LandShape land, Lands lands, Coatis nsh, int seed = 408)
        {
            this.land = land; this.lands = lands; this.nsh = nsh;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 3; k++) MoundAt[k] = new double[6];
            for (int k = 0; k < N; k++) { BodyAt[k] = new double[6]; HeadAt[k] = new double[6]; }
            for (int k = 0; k < N * 2; k++) WingAt[k] = new double[7];
        }

        public bool Ok() => lands.LandOpen(5) && CamDist() < 30 && !(WetK() > .3);   // sycOk

        static bool Near(double[] p, double x, double z, double r) => p != null && TerraMath.JsHypot(x - p[0], z - p[1]) < r;

        // sycAway(x, z): clear of the other Far land scenes
        public bool Away(double x, double z)
        {
            if (!nsh.Clear(x, z)) return false;
            var ps = PlacesAt?.Invoke();
            if (ps != null) foreach (var p in ps) if (Near(p, x, z, 3.5)) return false;
            if (Near(CapyRestAt?.Invoke(), x, z, 3)) return false;
            if (Near(SlothAt?.Invoke(), x, z, 2)) return false;
            if (nsh.R != null && Array.Exists(nsh.R, p => TerraMath.JsHypot(x - p[0], z - p[1]) < 2)) return false;
            return true;
        }

        // sycFlat(x, z): free meadow round it, within .12 in height
        bool Flat(double x, double z)
        {
            double lo = 9, hi = -9;
            foreach (var o in FLAT)
            {
                if (!nsh.OkCell(x + o[0], z + o[1])) return false;
                double y = land.StandY(x + o[0], z + o[1]); lo = Math.Min(lo, y); hi = Math.Max(hi, y);
            }
            return hi - lo < .12;
        }

        // sycClash(): another scene came within 1.8
        public bool Clash()
        {
            if (C == null) return false;
            var ps = PlacesAt?.Invoke();
            if (ps != null) foreach (var p in ps) if (p != null && TerraMath.JsHypot(C[0] - p[0], C[1] - p[1]) < 1.8) return true;
            var dg = DiggersAt?.Invoke();
            if (dg != null) foreach (var p in dg) if (p != null && TerraMath.JsHypot(C[0] - p[0], C[1] - p[1]) < 1.8) return true;
            return false;
        }

        // sycSpot(q): the owl's place at its burrow
        double[] Spot(Owl q)
        {
            var b = B[q.Bi]; double px = -b.H[1], pz = b.H[0], o = q.Sl != 0 ? .1 : -.1;
            return new[] { b.X + px * o + b.H[0] * .02, b.Z + pz * o + b.H[1] * .02 };
        }

        // sycSite()
        public bool Site()
        {
            Why = ""; Fade = false; C = null; B.Clear(); A.Clear();
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            double ci = Math.Floor(CamX()), cj = Math.Floor(CamZ());
            double[][] best = null; double[] bestC = null; double bs = -1e9;
            double vx = CamX() + Math.Sin(CamYaw()) * CamDist() * Math.Cos(CamPitch()), vz = CamZ() + Math.Cos(CamYaw()) * CamDist() * Math.Cos(CamPitch());
            for (int tries = 0; tries < 160; tries++)
            {
                double ax = ci + .5 + (Rand() * 2 - 1) * 9, az = cj + .5 + (Rand() * 2 - 1) * 9, a = Rand() * 6.283;
                var P = new[] { new[] { ax, az }, new[] { ax + Math.Sin(a) * 1.1, az + Math.Cos(a) * 1.1 }, new[] { ax + Math.Sin(a + 1.1) * 1.0, az + Math.Cos(a + 1.1) * 1.0 } };
                bool ok = true; double y0 = 0; bool first = true;
                foreach (var p in P)
                {
                    if (!Flat(p[0], p[1]) || !Away(p[0], p[1])) { ok = false; break; }
                    double y = land.StandY(p[0], p[1]);
                    if (first) { y0 = y; first = false; }
                    else if (Math.Abs(y - y0) > .25) { ok = false; break; }
                }
                if (!ok) continue;
                double mx = (P[0][0] + P[1][0] + P[2][0]) / 3, mz = (P[0][1] + P[1][1] + P[2][1]) / 3;
                if (!Away(mx, mz)) continue;
                bool onScr = false;
                if (Project != null) { var v = Project(mx, land.StandY(mx, mz), mz); onScr = v[2] < 1 && Math.Abs(v[0]) < .75 && Math.Abs(v[1]) < .7; }
                double sc = -TerraMath.JsHypot(mx - CamX(), mz - CamZ()) * .4 + (onScr ? 4 : 0) + Rand() * .3;
                if (sc > bs) { bs = sc; best = P; bestC = new[] { mx, mz }; }
            }
            if (best == null) { Why = "noground"; return false; }
            C = bestC;
            foreach (var p in best)
            {
                double ha = Math.Atan2(vx - p[0], vz - p[1]) + (Rand() - .5) * 1.6;
                B.Add(new Burrow { X = p[0], Z = p[1], Y = land.StandY(p[0], p[1]), C = Guide.CellAt(land, p[0], p[1]), H = new[] { Math.Sin(ha), Math.Cos(ha) }, Ry = ha });
            }
            for (int n = 0; n < SEATS.Length; n++)
            {
                int bi = SEATS[n][0], sl = SEATS[n][1];
                var q = new Owl { N = n, Bi = bi, Sl = sl };
                q.Dur = 2 + Rand() * 5; q.Bt = 1 + Rand() * 3; q.Lk = Rand() * 2;
                var sp = Spot(q); q.X = sp[0]; q.Z = sp[1]; q.Ry = B[bi].Ry + (sl != 0 ? .4 : -.4);
                A.Add(q);
            }
            K = 0; Sites++;
            return true;
        }

        // sycDive(n): into the hole
        public bool Dive(int n)
        {
            if (n < 0 || n >= A.Count || A[n].St != "stand") return false;
            var q = A[n]; q.St = "dive"; q.T = 0; q.F = new[] { q.X, q.Z }; Dives++;
            return true;
        }

        // sycHop(n): to a free place at another burrow
        public bool Hop(int n)
        {
            if (n < 0 || n >= A.Count || A[n].St != "stand") return false;
            var q = A[n]; var L = new List<int[]>();
            for (int b = 0; b < 3; b++)
            {
                if (b == q.Bi) continue;
                for (int sl = 0; sl <= 1; sl++) if (!A.Exists(o => o.Bi == b && o.Sl == sl)) L.Add(new[] { b, sl });
            }
            if (L.Count == 0) return false;
            var to = L[(int)Math.Floor(Rand() * L.Count)];
            q.F = new[] { q.X, q.Z }; q.Bi = to[0]; q.Sl = to[1];
            var p = Spot(q); q.G = p; q.St = "hop"; q.T = 0; q.Ry = Math.Atan2(p[0] - q.F[0], p[1] - q.F[1]); Hops++;
            return true;
        }

        // updateSyc408(dt, t)
        public void Update(double dt, double t)
        {
            double d = Hold ? 0 : Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok())
                {
                    bool far = C == null || TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) > 14, gone = B.Exists(o => !nsh.OkCell(o.X, o.Z)), cl = Clash();
                    if (cl) Clashes++;
                    if ((far || gone || cl || Fade) && K < .01) Site();
                    else if ((gone || cl) && K >= .01) Fade = true;
                }
            }
            bool show = Ok() && C != null && !Fade && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 14;
            K = C == null ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0)) { NMound = NBody = NWing = 0; return; }
            double m = ReducedMotion ? 0 : 1, kk = K, S = .85 * kk;
            bool night = Eve() > .8, near = CamDist() < 26 && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 12;
            for (int b = 0; b < 3; b++)
            {
                var bu = B[b]; var mo = MoundAt[b];
                mo[0] = bu.X + TerraMath.Wdx(bu.X, bu.Z); mo[1] = bu.Y - .012; mo[2] = bu.Z + TerraMath.Wdz(bu.X, bu.Z); mo[3] = bu.Ry; mo[4] = 0; mo[5] = kk;
            }
            NMound = 3;
            int n = 0, w = 0, inN = 0;
            foreach (var q in A)
            {
                q.T += d;
                var bw = B[q.Bi]; double hx0 = bw.X + bw.H[0] * .13, hz0 = bw.Z + bw.H[1] * .13; var sp = Spot(q);
                double x = q.X, z = q.Z, y = bw.Y + .03, ry = q.Ry, flap = -1, rx = 0; bool vis = true;
                if (q.St == "stand")
                {
                    x = q.X = sp[0]; z = q.Z = sp[1];
                    if (night && q.T > .3 * q.N) Dive(q.N);
                    else if (q.T >= q.Dur)
                    {
                        q.T = 0; q.Dur = 4 + Rand() * 5; double r = Rand();
                        if (r < .25) Dive(q.N); else if (r < .45) Hop(q.N);
                    }
                    if ((q.Bt -= d) <= 0)
                    {
                        q.Bt = 2 + Rand() * 3; q.Bob = .35; Bobs++;
                        if (near && q.N == 0 && Rand() < .3) { Tone?.Invoke(520, .09, .005, "sine", 440, 0); Tone?.Invoke(470, .12, .005, "sine", 400, .16); }
                    }
                    if ((q.Lk -= d) <= 0)
                    {
                        q.Lk = 1.2 + Rand() * 2.8; double r = Rand();
                        if (r < .15) q.Lt = Rand() < .5 ? -2.6 : 2.6; else q.Lt = (Rand() - .5) * 2.2;
                        if (Math.Abs(q.Lt) > 2) Turns++;
                    }
                    q.La += (q.Lt - q.La) * Math.Min(1, d * 4);
                    if (q.Bob > 0) { q.Bob = Math.Max(0, q.Bob - d); rx = .55 * Math.Sin(Math.PI * (1 - q.Bob / .35)); }
                    double toC = Math.Atan2(CamX() + Math.Sin(CamYaw()) * CamDist() - x, CamZ() + Math.Cos(CamYaw()) * CamDist() - z), dy = toC - bw.Ry;
                    dy = Math.Atan2(Math.Sin(dy), Math.Cos(dy));
                    ry = q.Ry = bw.Ry + (q.Sl != 0 ? .4 : -.4) + dy * .3;
                }
                else if (q.St == "dive")
                {
                    double f = Math.Min(1, q.T / .5);
                    x = q.F[0] + (hx0 - q.F[0]) * Math.Min(1, f * 2); z = q.F[1] + (hz0 - q.F[1]) * Math.Min(1, f * 2); y = bw.Y + .03 - Math.Max(0, f - .4) / .6 * .32;
                    rx = .6 * Math.Min(1, f * 2); ry = Math.Atan2(hx0 - q.F[0], hz0 - q.F[1]);
                    if (f >= 1) { q.St = "in"; q.T = 0; q.Dur = 2 + Rand() * 3; }
                }
                else if (q.St == "in")
                {
                    vis = false; inN++;
                    if (q.T >= q.Dur && !night) { q.St = "pop"; q.T = 0; Pops++; }
                }
                else if (q.St == "pop")
                {
                    double f = Math.Min(1, q.T / .5);
                    x = hx0 + (sp[0] - hx0) * Math.Max(0, f - .5) * 2; z = hz0 + (sp[1] - hz0) * Math.Max(0, f - .5) * 2; y = bw.Y + .03 - Math.Max(0, .6 - f) / .6 * .32; ry = bw.Ry;
                    if (f >= 1) { q.St = "stand"; q.T = 0; q.Dur = 3 + Rand() * 4; q.X = sp[0]; q.Z = sp[1]; }
                }
                else if (q.St == "hop")
                {
                    double f = Math.Min(1, q.T / .9); var g = q.G;
                    x = q.F[0] + (g[0] - q.F[0]) * f; z = q.F[1] + (g[1] - q.F[1]) * f; y = land.StandY(x, z) + .03 + Math.Sin(Math.PI * f) * .28; flap = Math.Sin(t * 28) * .9 * m; rx = -.25;
                    if (f >= 1) { q.St = "stand"; q.T = 0; q.Dur = 3 + Rand() * 4; q.X = g[0]; q.Z = g[1]; }
                }
                if (!vis) continue;
                if (q.St == "stand" && !nsh.OkCell(x, z)) Bad++;
                double wx = TerraMath.Wdx(x, z), wz = TerraMath.Wdz(x, z), bx = x + wx, bz = z + wz;
                var bo = BodyAt[n]; bo[0] = bx; bo[1] = y; bo[2] = bz; bo[3] = ry; bo[4] = rx; bo[5] = S;
                // sycV: (0, .155, 0) on the body
                double uy = .155 * S, y2 = uy * Math.Cos(rx), z2 = uy * Math.Sin(rx);
                var he = HeadAt[n]; he[0] = bx + z2 * Math.Sin(ry); he[1] = y + y2; he[2] = bz + z2 * Math.Cos(ry); he[3] = ry + (q.St == "stand" ? q.La : 0); he[4] = rx * .8; he[5] = S;
                n++;
                if (flap > -1)
                {
                    double cr = Math.Cos(ry), sr = Math.Sin(ry);
                    for (int sd = 1; sd >= -1; sd -= 2)
                    {
                        var wi = WingAt[w++]; wi[0] = x + wx + cr * .04 * S * sd; wi[1] = y + .13 * S; wi[2] = z + wz - sr * .04 * S * sd; wi[3] = sd > 0 ? ry : ry + Math.PI; wi[4] = 0; wi[5] = flap; wi[6] = S;
                    }
                }
            }
            MaxIn = Math.Max(MaxIn, inN);
            NBody = n; NWing = w;
            if (near && !Said && K > .8 && !night && n >= 3)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
        }
    }
}
