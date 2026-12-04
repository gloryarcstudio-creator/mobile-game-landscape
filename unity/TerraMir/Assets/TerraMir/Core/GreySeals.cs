// Grey seals on the Bird Island (step U426), the prototype's updateGsl358 (GSL, gsls, gslShore, gslSites, gslSpawn, gslDiveNow):
// their places are the Bird Island's cells of height 2 or 3 next to water (four ways), free of objects, buildings and bridges and
// not under the clouds; of these the densest group within 2.3 cells (each scored by how many are within it, less 3 a level
// over 2, plus the cell's hash), lowest first, up to four. Each lies on its cell .18 toward the water, its water point 1.05 out;
// a pup (.6) lies .34 beside the first and never dives. A seal lies (head up now and then), dives in 1.4 s, swims 7 to 14 s
// within 2.2 of its water point, swims back, hauls out in 1.4 s and lies 10 to 24 s. A lying adult calls every 7 to 16 s near the
// view (head up 1.6 s, two long sliding tones). Shown while the Bird Island is open, the camera under 40 and the group within 16
// of the view (fading in and out at half a second); every 3 s the places are checked and a changed shore places them again. The
// chronicle once, near the view. Looks and sound only: nothing is saved. The prototype would stop the frame on a group that has
// lost all its places while still fading (GSL.C null); here it simply hides. Drawn: the seals (the v65 seal mesh, tinted by
// their place in the group, 1.55 times) as three.js matrices.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class GreySeals
    {
        public const string CHRON = "gsl358";       // «У Птичьего острова на камнях лежат серые тюлени»
        public const string SEEN_T = "На камнях Птичьего острова лежат тюлени";
        public const int N = 5;                     // GSL_N
        const int LAND = 6;
        // GSL_COL (linear): each seal's tint by its place in the group
        public static readonly double[][] COL = { new[] { .74, .74, .77 }, new[] { .95, .9, .85 }, new[] { .66, .68, .7 }, new[] { .86, .84, .82 }, new[] { 1.4, 1.4, 1.36 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<int, double> WaterRot;          // waterRot(c)
        public Action<double, double> Ripple;       // ripple(x, z)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)
        public bool ReducedMotion;

        public enum Doing { Lie, Dive, Swim, Back, Haul }
        // a seal (gsls): its cell, the heading to the water, its place on land and in the water, where it is, its turn, what it
        // does and its clock, the dive's or haul's progress, phase, swim heading, call clock, pup, size, the turn it dived from
        public sealed class Seal { public int C; public double A, Bx, Bz, Wx, Wz, X, Z, Rot, T, E, Ph, Hd, Call, Sc, R0; public Doing St; public bool Pup; }

        // GSL
        public double K, Chk, CallT = 6;
        public int Dives, Calls;
        public string Why = "";
        public double[] Cg;                         // GSL.C: the group's middle, or null
        public readonly List<Seal> S = new List<Seal>();
        // drawn while Shown: NB seals at SealM (Euler (pitch, rot, roll, 'YXZ'), size 1.55 · sc · K), tinted COL[k]
        public bool Shown;
        public int NB;
        public readonly double[][] SealM = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public GreySeals(LandShape land, Lands lands, Construction sites, int seed = 358)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) SealM[k] = new double[16];
        }

        // gslShore(c)
        public bool Shore(int c)
        {
            if (c < 0 || land.Region[c] != LAND || land.Heights[c] < 2 || land.Heights[c] > 3 || land.Obj[c] != 0 || land.Bld[c] != 0 || land.BridgeAt[c] != 0 || lands.Hidden(c)) return false;
            int i = c % land.W, j = c / land.W;
            return W(i, j + 1) || W(i + 1, j) || W(i, j - 1) || W(i - 1, j);
        }
        bool W(int i, int j) => land.Inb(i, j) && sites.WaterAt(land.Idx(i, j));

        // gslSites()
        public List<int> Sites()
        {
            var L = new List<int>();
            for (int c = 0; c < land.W * land.H; c++) if (land.Region[c] == LAND && Shore(c)) L.Add(c);
            var best = new List<int>(); double bs = -1e9;
            foreach (int c in L)
            {
                int i = c % land.W, j = c / land.W;
                var near = L.FindAll(e => TerraMath.JsHypot(e % land.W - i, Math.Floor((double)e / land.W) - j) <= 2.3);
                double sc = near.Count * 10 - (land.Heights[c] - 2) * 3 + TerraMath.Hash(i, j);
                if (sc > bs) { bs = sc; best = near; }
            }
            best.Sort((a, b) => land.Heights[a] != land.Heights[b] ? land.Heights[a].CompareTo(land.Heights[b]) : a.CompareTo(b));
            if (best.Count > N - 1) best.RemoveRange(N - 1, best.Count - (N - 1));
            return best;
        }

        void Hide() { Shown = false; NB = 0; }

        // gslSpawn()
        public void Spawn()
        {
            S.Clear(); var P = Sites();
            if (P.Count < 2) { Why = "nosite"; Cg = null; return; }
            Why = "";
            for (int k = 0; k < P.Count; k++)
            {
                int c = P[k]; double a = WaterRot(c); int i = c % land.W, j = c / land.W;
                double bx = i + .5 + Math.Sin(a) * .18, bz = j + .5 + Math.Cos(a) * .18;
                var q = new Seal { C = c, A = a, Bx = bx, Bz = bz, Wx = i + .5 + Math.Sin(a) * 1.05, Wz = j + .5 + Math.Cos(a) * 1.05, X = bx, Z = bz };
                q.Rot = a + Math.PI / 2 + (Rand() - .5) * .8; q.St = Doing.Lie; q.T = 4 + k * 3 + Rand() * 8; q.Ph = Rand() * 6; q.Sc = 1;
                S.Add(q);
            }
            var m = S[0]; double px = m.Bx + Math.Sin(m.Rot + Math.PI / 2) * .34, pz = m.Bz + Math.Cos(m.Rot + Math.PI / 2) * .34;
            var pup = new Seal { C = m.C, A = m.A, Bx = px, Bz = pz, Wx = px, Wz = pz, X = px, Z = pz, Rot = m.Rot + .5, St = Doing.Lie, T = 1e9, Pup = true, Sc = .6 };
            pup.Ph = Rand() * 6;
            S.Add(pup);
            double sx = 0, sz = 0;
            foreach (var q in S) sx += q.Bx;
            foreach (var q in S) sz += q.Bz;
            Cg = new[] { sx / S.Count, sz / S.Count };
        }

        // gslDiveNow(q)
        public bool DiveNow(Seal q)
        {
            if (q.Pup || q.St != Doing.Lie) return false;
            q.St = Doing.Dive; q.E = 0; q.R0 = q.Rot; return true;
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0;
            e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }

        // Object3D.updateMatrix with Euler (rx, ry, rz, 'YXZ') and scale sc
        static void PutYXZ(double[] e, double x, double y, double z, double rx, double ry, double rz, double sc)
        {
            double c1 = Math.Cos(rx / 2), c2 = Math.Cos(ry / 2), c3 = Math.Cos(rz / 2), s1 = Math.Sin(rx / 2), s2 = Math.Sin(ry / 2), s3 = Math.Sin(rz / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 - s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 + s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(e, (1 - (yy + zz)) * sc, (xy + wz) * sc, (xz - wy) * sc, (xy - wz) * sc, (1 - (xx + zz)) * sc, (yz + wx) * sc, (xz + wy) * sc, (yz - wx) * sc, (1 - (xx + yy)) * sc, x, y, z);
        }

        // updateGsl358(dt, t)
        public void Update(double dt, double t)
        {
            bool open = lands.LandOpen(LAND) && CamDist() < 40;
            if (open && S.Count == 0 && (Chk -= dt) <= 0) { Chk = 3; Spawn(); }
            if (open && S.Count > 0 && (Chk -= dt) <= 0) { Chk = 3; if (!S.TrueForAll(q => Shore(q.C))) Spawn(); }
            bool on = open && Cg != null && TerraMath.JsHypot(Cg[0] - CamX(), Cg[1] - CamZ()) < 16;
            K += ((on ? 1 : 0) - K) * Math.Min(1, dt * .5);
            if (K < .02) { Hide(); if (!lands.LandOpen(LAND)) S.Clear(); return; }
            if (Cg == null) { Hide(); return; }
            double WL = WaterY(); bool near = TerraMath.JsHypot(Cg[0] - CamX(), Cg[1] - CamZ()) < 10 && CamDist() < 32; int n = 0;
            if (near && (CallT -= dt) <= 0)
            {
                CallT = 7 + Rand() * 9;
                var L = S.FindAll(q => q.St == Doing.Lie && !q.Pup);
                if (L.Count > 0)
                {
                    var q = L[(int)Math.Floor(Rand() * L.Count)]; q.Call = 1.6; Calls++;
                    double f = 170 + Rand() * 50;
                    Tone?.Invoke(f, 1.2, .008, "sine", f * 1.65, 0); Tone?.Invoke(f * 1.6, .9, .006, "sine", f * 1.2, 1.15);
                }
            }
            foreach (var q in S)
            {
                double y = 0, pitch = 0, roll = 0;
                if (q.St == Doing.Lie)
                {
                    y = land.StandY(q.X, q.Z);
                    if (q.Call > 0) q.Call -= dt;
                    bool up = q.Call > 0 || !ReducedMotion && Math.Sin(t * .6 + q.Ph) > .55;
                    pitch = up ? (q.Call > 0 ? -.55 : -.35) : 0;
                    roll = !ReducedMotion && Math.Sin(t * .9 + q.Ph * 2) > .85 ? .25 : 0;
                    if (!q.Pup && (q.T -= dt) <= 0) DiveNow(q);
                }
                else if (q.St == Doing.Dive || q.St == Doing.Haul)
                {
                    q.E = Math.Min(1, q.E + dt / 1.4);
                    double e = q.E; bool d = q.St == Doing.Dive; double k = d ? e : 1 - e;
                    q.X = q.Bx + (q.Wx - q.Bx) * k; q.Z = q.Bz + (q.Wz - q.Bz) * k; q.Rot = d ? q.R0 + (q.A - q.R0) * Math.Min(1, e * 3) : q.A + Math.PI;
                    double gy = land.StandY(q.Bx, q.Bz);
                    y = gy + (WL - .05 - gy) * k; pitch = d ? .35 : -.35;
                    if (e >= 1)
                    {
                        if (d)
                        {
                            q.St = Doing.Swim; q.T = 7 + Rand() * 7; q.Hd = q.A; Dives++; Ripple?.Invoke(q.X, q.Z);
                            if (near) Tone?.Invoke(240, .25, .012, "sine", 90, 0);
                        }
                        else { q.St = Doing.Lie; q.T = 10 + Rand() * 14; q.Rot = q.A + Math.PI / 2 + (Rand() - .5) * .8; }
                    }
                }
                else
                {
                    bool back = q.St == Doing.Back; double hx = q.Hd;
                    if (back)
                    {
                        hx = Math.Atan2(q.Wx - q.X, q.Wz - q.Z);
                        if (TerraMath.JsHypot(q.Wx - q.X, q.Wz - q.Z) < .08) { q.St = Doing.Haul; q.E = 0; }
                    }
                    else
                    {
                        q.Hd += (Math.Sin(t * .7 + q.Ph) * .6) * dt;
                        double nx = q.X + Math.Sin(q.Hd) * .3, nz = q.Z + Math.Cos(q.Hd) * .3;
                        if (!land.Inb((int)Math.Floor(nx), (int)Math.Floor(nz)) || !sites.WaterAt(Guide.CellAt(land, nx, nz)) || TerraMath.JsHypot(nx - q.Wx, nz - q.Wz) > 2.2)
                            q.Hd += Math.PI * (.6 + Rand() * .8) * Math.Min(1, dt * 6);
                        hx = q.Hd;
                        if ((q.T -= dt) <= 0) q.St = Doing.Back;
                    }
                    if (q.St != Doing.Haul) { double sp = .24 * dt * (ReducedMotion ? .6 : 1); q.X += Math.Sin(hx) * sp; q.Z += Math.Cos(hx) * sp; q.Rot = hx; }
                    bool under = !back && !ReducedMotion && Math.Sin(t * .35 + q.Ph) > .75;
                    y = WL - (under ? .25 : .06) + (ReducedMotion ? 0 : Math.Sin(t * 2 + q.Ph) * .008); pitch = -.12;
                }
                PutYXZ(SealM[n++], q.X + TerraMath.Wdx(q.X, q.Z), y, q.Z + TerraMath.Wdz(q.X, q.Z), pitch, q.Rot, roll, 1.55 * q.Sc * K);
            }
            NB = n; Shown = n > 0;
            if (n > 0 && K > .7 && near && ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
        }
    }
}
