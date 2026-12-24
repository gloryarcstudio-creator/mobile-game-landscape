// A crab plover by the ghost crabs (step U379), the prototype's updateDrm502 (DRM, drmGround, drmClear, drmInit, drmHunt, drmTurn):
// shown with the ghost crabs (their Ok(), its own fade). Its ground (looked for again when the crabs' site changes): points on a
// .25 grid within 1.9 of the crab site on the atoll's dry bank (.03–.6 over the water, free), joined to the point nearest the site
// by clear straight steps (a flood fill), .3 from the burrows (at least 8). The plover (white, black back and wing tips, a heavy
// black bill, long blue-grey legs) strolls .15 a second between them and stands looking about 1–3 s. Every 12–18 s (or on Hunt()),
// while the crabs are out, it runs (.9 a second) at the nearest crab; .3 s in they all race to their burrows (their Scare()), it
// follows that crab to its burrow, probes it three times (1.5 s), shakes its head (.6 s) and walks off to a beach point .6 from the
// burrows. The chronicle and a message on the first probe seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class CrabPlover
    {
        public const string CHRON = "drm502";       // «На пляже атолла чёрно-белая ржанка-крабоед бросилась за крабом-привидением, но краб успел юркнуть в норку, и птица долго тыкала в неё своим толстым клювом»
        public const string SEEN_T = "Ржанка-крабоед охотится на крабов";
        public const double SIZE = 1.8;             // DRM_S
        const int GN = 17;                          // the grid's side: -8..8
        static readonly int[][] STEPS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 }, new[] { 1, 1 }, new[] { 1, -1 }, new[] { -1, 1 }, new[] { -1, -1 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.drmHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Stand, Walk, Run, Probe, Shake }

        // DRM
        public double K, X, Z, Y, H, T = 2, Ht = 14, U, Hx, Hz, MinHole = 9, MaxOff, Wph, Tt;
        public readonly List<double[]> P = new List<double[]>();
        public double[] To;
        public int NP, Ci = -1, Hunts, Probes, Walks, Off;
        public bool Init, Said, HasKey;
        public double KeyX, KeyZ;                   // DRM.key: the crab site it was placed by
        public Doing St;
        // drawn while Shown: the plover at BirdAt [x, y, z, turn about y, about z, about x, size] (Euler YZX)
        public bool Shown;
        public readonly double[] BirdAt = new double[7];
        readonly LandShape land; readonly Lands lands; readonly GhostCrabs ghc;

        public CrabPlover(LandShape land, Lands lands, GhostCrabs ghc, int seed = 502)
        {
            this.land = land; this.lands = lands; this.ghc = ghc;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // drmGround(x, z): the atoll's dry bank, free
        public bool Ground(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            if (land.Region[c] != 8 || land.Bld[c] != 0 || land.BridgeAt[c] != 0 || land.StairCell[c] != 0 || land.Rock[c] != 0 || land.Path[c] != 0
                || land.Obj[c] != 0 || lands.Hidden(c)) return false;
            double y = land.Underfoot(x, z);
            return y >= LandShape.WATER + .03 && y <= LandShape.WATER + .6;
        }

        // drmClear(x0, z0, x1, z1): every .08 along the way on the bank
        public bool Clear(double x0, double z0, double x1, double z1)
        {
            double L = TerraMath.JsHypot(x1 - x0, z1 - z0); int n = Math.Max(1, (int)Math.Ceiling(L / .08));
            for (int q = 1; q <= n; q++) { double f = (double)q / n; if (!Ground(x0 + (x1 - x0) * f, z0 + (z1 - z0) * f)) return false; }
            return true;
        }

        // the nearest burrow to (x, z): Math.min(...GHC.H.map(...))
        double HoleD(double x, double z)
        {
            double m = double.PositiveInfinity;
            foreach (var h in ghc.H) m = Math.Min(m, TerraMath.JsHypot(h[0] - x, h[1] - z));
            return m;
        }

        bool KeyIs() => HasKey && KeyX == ghc.X && KeyZ == ghc.Z;

        // drmInit(): false when the bank is too small («Мало пляжа для ржанки»)
        public bool Site()
        {
            KeyX = ghc.X; KeyZ = ghc.Z; HasKey = true; P.Clear();
            var G = new double[GN * GN][]; var order = new List<int>();
            for (int b = -8; b <= 8; b++)
                for (int a = -8; a <= 8; a++)
                {
                    double x = ghc.X + a * .25, z = ghc.Z + b * .25;
                    if (TerraMath.JsHypot(a, b) * .25 > 1.9 || !Ground(x, z)) continue;
                    int k = (b + 8) * GN + (a + 8); G[k] = new[] { x, z }; order.Add(k);
                }
            int st = -1; double sd = 1e9;
            foreach (var k in order) { var v = G[k]; double dd = TerraMath.JsHypot(v[0] - ghc.X, v[1] - ghc.Z); if (dd < sd) { sd = dd; st = k; } }
            var seen = new bool[GN * GN]; var seenOrder = new List<int>(); var Q = new List<int>();
            if (st >= 0) { seen[st] = true; seenOrder.Add(st); Q.Add(st); }
            while (Q.Count > 0)
            {
                int cur = Q[Q.Count - 1]; Q.RemoveAt(Q.Count - 1);
                int a = cur % GN - 8, b = cur / GN - 8;
                foreach (var s in STEPS)
                {
                    int a2 = a + s[0], b2 = b + s[1];
                    if (a2 < -8 || a2 > 8 || b2 < -8 || b2 > 8) continue;
                    int kk = (b2 + 8) * GN + (a2 + 8);
                    if (G[kk] != null && !seen[kk])
                    {
                        double[] p = G[cur], q = G[kk];
                        if (Clear(p[0], p[1], q[0], q[1])) { seen[kk] = true; seenOrder.Add(kk); Q.Add(kk); }
                    }
                }
            }
            foreach (var k in seenOrder)
            {
                double x = G[k][0], z = G[k][1]; bool nearHole = false;
                foreach (var h in ghc.H) if (TerraMath.JsHypot(h[0] - x, h[1] - z) < .3) { nearHole = true; break; }
                if (nearHole) continue;
                P.Add(new[] { x, z });
            }
            NP = P.Count;
            if (P.Count < 8) { Init = false; return false; }
            double[] best = P[0]; double pd = -1;
            foreach (var q in P) { double dd = HoleD(q[0], q[1]); if (dd > pd) { pd = dd; best = q; } }
            X = best[0]; Z = best[1]; Y = land.Underfoot(X, Z); H = Math.Atan2(ghc.Z - Z, ghc.X - X); St = Doing.Stand; T = 2; Ht = 12 + Rand() * 6; Init = true;
            return true;
        }

        // drmHunt() (G.drmHunt): false with no plover («Нет ржанки»), busy («Ржанка занята»), the crabs in («Крабы в норах») or none
        // («Нет крабов»)
        public bool Hunt()
        {
            if (!Init || (St != Doing.Stand && St != Doing.Walk) || ghc.St != GhostCrabs.Mood.Out) return false;
            int ci = -1; double cd = 1e9;
            foreach (var c in ghc.C) { double dd = TerraMath.JsHypot(c.X - X, c.Z - Z); if (dd < cd) { cd = dd; ci = c.Q; } }
            if (ci < 0) return false;
            Ci = ci; St = Doing.Run; U = 0; Hunts++;
            return true;
        }

        // drmTurn(th, d, r): the turn left before this step
        double Turn(double th, double d, double r)
        {
            double dh = th - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += dh * Math.Min(1, d * r);
            return Math.Abs(dh);
        }

        // updateDrm502(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(8) || !ghc.Init) { if (Init) Init = false; K = 0; Shown = false; return; }
            if (!Init || !KeyIs()) { if (!Site()) { Shown = false; return; } }
            bool on = ghc.Ok(); K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0)) { Shown = false; return; }
            double Kk = K, S = SIZE * Kk; bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10; double pitch = 0, bob = 0;
            if (!Hold)
            {
                Tt += d;
                if ((St == Doing.Stand || St == Doing.Walk) && (Ht -= d) <= 0) { if (!Hunt()) Ht = 3; else Ht = 12 + Rand() * 6; }
                if (St == Doing.Stand)
                {
                    H += Math.Sin(Tt * 1.3) * d * .9;
                    if ((T -= d) <= 0)
                    {
                        var C = new List<double[]>();
                        foreach (var q in P) { double dd = TerraMath.JsHypot(q[0] - X, q[1] - Z); if (dd > .25 && dd < .8 && Clear(X, Z, q[0], q[1])) C.Add(q); }
                        if (C.Count > 0) { To = C[(int)Math.Floor(Rand() * C.Count)]; St = Doing.Walk; Walks++; } else T = 1;
                    }
                }
                else if (St == Doing.Walk)
                {
                    double dx = To[0] - X, dz = To[1] - Z, L = TerraMath.JsHypot(dx, dz);
                    if (Turn(Math.Atan2(dz, dx), d, 6) < .5)
                    {
                        double v = .15 * d; Wph += v * 50;
                        if (L <= v) { X = To[0]; Z = To[1]; St = Doing.Stand; T = 1 + Rand() * 2; } else { X += dx / L * v; Z += dz / L * v; }
                    }
                }
                else if (St == Doing.Run)
                {
                    U += d;
                    if (U >= .3 && ghc.St == GhostCrabs.Mood.Out) ghc.Scare();
                    var Hh = ghc.H[Ci]; GhostCrabs.Crab c = null; foreach (var o in ghc.C) if (o.Q == Ci) { c = o; break; }
                    double tx, tz; if (U < .3 && c != null) { tx = c.X; tz = c.Z; } else { tx = Hh[0]; tz = Hh[1]; }
                    double dx = tx - X, dz = tz - Z, L = TerraMath.JsHypot(dx, dz); if (L == 0) L = 1e-6;
                    Turn(Math.Atan2(dz, dx), d, 10);
                    double stop = U >= .3 ? .1 : 0, v = Math.Min(Math.Max(0, L - stop), .9 * d), nx = X + dx / L * v, nz = Z + dz / L * v;
                    if (Ground(nx, nz)) { X = nx; Z = nz; }
                    else if (Ground(X + Math.Sign(dx) * v, Z)) X += Math.Sign(dx) * v;
                    else if (Ground(X, Z + Math.Sign(dz) * v)) Z += Math.Sign(dz) * v;
                    Wph += v * 60;
                    if (U >= .3 && (L <= stop + .005 || U >= 3)) { St = Doing.Probe; U = 0; Hx = Hh[0]; Hz = Hh[1]; H = Math.Atan2(Hh[1] - Z, Hh[0] - X); MinHole = Math.Min(MinHole, TerraMath.JsHypot(Hh[0] - X, Hh[1] - Z)); }
                }
                else if (St == Doing.Probe)
                {
                    U += d;
                    if (U - d <= 0)
                    {
                        Probes++;
                        if (!Said && near && Kk > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                    if (U >= 1.5) { St = Doing.Shake; U = 0; }
                }
                else if (St == Doing.Shake)
                {
                    U += d;
                    if (U >= .6)
                    {
                        double[] best = null; double bd = -1;
                        foreach (var q in P)
                        {
                            double dd = HoleD(q[0], q[1]), dm = TerraMath.JsHypot(q[0] - X, q[1] - Z);
                            if (dd >= .6 && dm < 1.6 && Clear(X, Z, q[0], q[1])) { double sc = -dm + .3 * Rand(); if (sc > bd) { bd = sc; best = q; } }
                        }
                        if (best == null)
                        {
                            double dd0 = -1;
                            foreach (var q in P) { double dd = HoleD(q[0], q[1]); if (dd > dd0 && Clear(X, Z, q[0], q[1])) { dd0 = dd; best = q; } }
                        }
                        if (best != null) { To = best; St = Doing.Walk; Walks++; } else { St = Doing.Stand; T = 1; }
                    }
                }
                Y = land.Underfoot(X, Z); if (!Ground(X, Z)) Off++; MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(X - ghc.X, Z - ghc.Z));
            }
            if (St == Doing.Probe) { double ph = (U % .5) / .5; pitch = .9 * Math.Sin(Math.PI * Math.Min(1, ph * 1.6)); }
            else if (St == Doing.Shake) pitch = .2;
            else if (St == Doing.Run || St == Doing.Walk) { bob = .004 * Math.Abs(Math.Sin(Wph)); pitch = St == Doing.Run ? .15 : .04 * Math.Sin(Wph * .5); }
            Shown = true;
            BirdAt[0] = X; BirdAt[1] = Y + bob * S; BirdAt[2] = Z; BirdAt[3] = -H; BirdAt[4] = -pitch; BirdAt[5] = St == Doing.Shake ? .35 * Math.Sin(U * 30) : 0; BirdAt[6] = S;
        }
    }
}
