// Pikas making hay on the Far land (step U438), the prototype's updatePka374 (PKA, pkaOk, pkaSite, pkaPerch, pkaGo, pkaNext): shown
// while the Far land is open, eve under .8, no rain or storm over .3, the camera under 30 and a site within 14 of the view, fading
// in and out (PKA.k, as the scale). The site (looked for every 3 s when there is none or it is 14 away and faded): a rock cell R
// of the Far land (not the geyser's) within 12 of the view next to 1 to 3 meadow cells G (lifeGround68, no bush, 0 to 2 levels
// below the rock), scored by nearness, on screen (+8), meadows and few trees round it. The hay H lies on the first G, .28 from its
// middle toward R, and grows from 3 tufts to 14 (scale .35 to 1); it starts again when the site changes. Two pikas (1.7 times)
// loop: run (.7 a second, hopping) to within .3 of a G's middle, nibble 1 to 1.6 s, carry a tuft to H, drop it (.5 s, the hay
// grows), hop up to the rock (.18 to either side of R), sit 2 to 4 s and four times in ten whistle (rise up, two high notes). The
// chronicle once the hay has grown twice near the view. Looks and sound only: nothing is saved. Drawn: the pikas, the tufts they
// carry and the hay as three.js matrices.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Pikas
    {
        public const string CHRON = "pka374";       // «На Дальней земле сеноставки сушат сено под камнем»
        public const string SEEN_T = "Сеноставки носят травинки и складывают маленький стожок под камнем";
        public const int N = 2, HAY_MAX = 14;
        const int LAND = 5;
        static readonly int[][] AROUND = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 }, new[] { 1, 1 }, new[] { 1, -1 }, new[] { -1, 1 }, new[] { -1, -1 } };

        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => .19;   // cam.tx, cam.tz, cam.dist, cam.yaw
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<int> GeyC = () => -1;           // GEY.c: the geyser's vent
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;   // tone(f, dur, vol, type, end f, delay)
        public bool ReducedMotion;

        public enum Doing { Go, ToGr, Eat, ToHay, Drop, ToRock, Sit }
        // one pika (PKA.p): what it does, where it is, its clock and how long, where it runs to and from, its heading, hop phase,
        // whether it carries a tuft, when it whistles while it sits (wh, -1 none) and its number
        public sealed class Pika { public Doing St; public double X, Z, T, Dur, Tx, Tz, Fx, Fz, Ry, Hop, Wh = -1; public bool Carry; public int N; }

        // PKA
        public double K, Chk;
        public int R = -1, Hay = 3, Grown, Whistles, Sites;
        public int[] G = new int[0];
        public double[] H;
        public bool Said;
        public string Why = "";                     // why the last look for a site failed (closed, norock)
        public readonly List<Pika> P = new List<Pika>();
        // drawn (pkaB.count NB 2, pkaG.count NG 2, pkaH.count NH 1, while PKA.k is over 0): the pikas at BodyM, the tufts at TuftM (a
        // zero scale when not carried) and the hay at HayM
        public int NB, NG, NH;
        public readonly double[][] BodyM = { new double[16], new double[16] }, TuftM = { new double[16], new double[16] };
        public readonly double[] HayM = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;
        readonly double[] w1 = new double[16];

        public Pikas(LandShape land, Lands lands, Construction sites, int seed = 374)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // pkaOk()
        bool Okay() => lands.LandOpen(LAND) && Eve() < .8 && !(WetK() > .3) && CamDist() < 30;

        // lifeGround68(c, 5)
        bool Life(int c)
        {
            int o = land.Obj[c];
            return !land.Thorny(c) && land.Region[c] == LAND && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0
                && (o == 0 || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY) && !lands.Hidden(c);
        }

        double RX => R % land.W + .5;
        double RZ => Math.Floor((double)R / land.W) + .5;

        // pkaSite(): 1, or 0 with Why
        public int Site()
        {
            Why = "";
            if (!lands.LandOpen(LAND)) { Why = "closed"; return 0; }
            int best = -1; double bs = -1e9; List<int> bG = null; double cx = CamX(), cz = CamZ(); int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz), gey = GeyC();
            for (int j = cj - 12; j <= cj + 12; j++)
                for (int i = ci - 12; i <= ci + 12; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Region[c] != LAND || land.Rock[c] == 0 || lands.Hidden(c) || sites.WaterAt(c) || land.Bld[c] != 0 || land.BridgeAt[c] != 0 || c == gey) continue;
                    double d = TerraMath.JsHypot(i + .5 - cx, j + .5 - cz);
                    if (d > 12) continue;
                    var g = new List<int>();
                    foreach (var q in AROUND)
                    {
                        int a = i + q[0], b = j + q[1];
                        if (!land.Inb(a, b)) continue;
                        int e = land.Idx(a, b), dh = land.Heights[c] - land.Heights[e];
                        if (Life(e) && dh >= 0 && dh <= 2 && land.Obj[e] == 0) g.Add(e);
                    }
                    if (g.Count == 0) continue;
                    var v = Project(i + .5, land.SampleY(i + .5, j + .5), j + .5); bool on = v[2] < 1 && Math.Abs(v[0]) < .8 && Math.Abs(v[1]) < .75;
                    int tr = 0;
                    for (int b = j - 1; b <= j + 1; b++) for (int a = i - 1; a <= i + 1; a++) if (land.Inb(a, b) && land.Obj[land.Idx(a, b)] == Flora.T_TREE) tr++;
                    double sc = -d + (on ? 8 : 0) + Math.Min(3, g.Count) * .8 - tr * 1.5 + TerraMath.Hash(i + 374, j) * .3;
                    if (sc > bs) { bs = sc; best = c; bG = g; }
                }
            if (best < 0) { Why = "norock"; return 0; }
            if (best != R)
            {
                double ri = best % land.W + .5, rj = Math.Floor((double)best / land.W) + .5; int g0 = bG[0];
                double gx = g0 % land.W + .5, gz = Math.Floor((double)g0 / land.W) + .5, dl = TerraMath.JsHypot(ri - gx, rj - gz);
                R = best; G = bG.GetRange(0, Math.Min(3, bG.Count)).ToArray(); H = new[] { gx + (ri - gx) / dl * .28, gz + (rj - gz) / dl * .28 };
                Hay = 3; Grown = 0; K = 0; Sites++;
                P.Clear();
                for (int n = 0; n < N; n++) P.Add(new Pika { St = Doing.Go, X = H[0] + (n != 0 ? .15 : -.15), Z = H[1], Hop = Rand() * 6, N = n });
                foreach (var p in P) Next(p);
            }
            return 1;
        }

        // G.pkaSite(): a site afresh (R cleared first); 1, or why not
        public string SiteNow() { R = -1; return Site() != 0 ? "1" : Why; }

        // pkaPerch(p): .18 to the pika's side of the rock, across the way from the hay
        double[] Perch(Pika p)
        {
            double ri = RX, rj = RZ, dx = ri - H[0], dz = rj - H[1], dl = TerraMath.JsHypot(dx, dz), sd = p.N != 0 ? 1 : -1;
            if (dl == 0) dl = 1;
            return new[] { ri + (-dz / dl) * .18 * sd, rj + (dx / dl) * .18 * sd };
        }

        // pkaGo(p, x, z, st)
        static void Go(Pika p, double x, double z, Doing st)
        {
            p.Fx = p.X; p.Fz = p.Z; p.Tx = x; p.Tz = z; p.St = st; p.T = 0; p.Dur = Math.Max(.2, TerraMath.JsHypot(x - p.X, z - p.Z) / .7);
            if (TerraMath.JsHypot(x - p.X, z - p.Z) > .01) p.Ry = Math.Atan2(x - p.X, z - p.Z);
        }

        // pkaNext(p)
        void Next(Pika p)
        {
            switch (p.St)
            {
                case Doing.Go:
                    {
                        int g = G[(int)Math.Floor(Rand() * G.Length)]; double a = Rand() * 6.283, r = Rand() * .3;
                        Go(p, g % land.W + .5 + Math.Sin(a) * r, Math.Floor((double)g / land.W) + .5 + Math.Cos(a) * r, Doing.ToGr); return;
                    }
                case Doing.ToGr: p.St = Doing.Eat; p.T = 0; p.Dur = 1 + Rand() * .6; return;
                case Doing.Eat: p.Carry = true; Go(p, H[0] + (p.N != 0 ? .06 : -.06), H[1] + (p.N != 0 ? .04 : -.04), Doing.ToHay); return;
                case Doing.ToHay: p.St = Doing.Drop; p.T = 0; p.Dur = .5; return;
                case Doing.Drop:
                    {
                        p.Carry = false;
                        if (Hay < HAY_MAX) { Hay++; Grown++; }
                        var q = Perch(p); Go(p, q[0], q[1], Doing.ToRock); return;
                    }
                case Doing.ToRock:
                    p.St = Doing.Sit; p.T = 0; p.Dur = 2 + Rand() * 2; p.Wh = Rand() < .4 ? .4 + Rand() * (p.Dur - 1) : -1;
                    p.Ry = Math.Atan2(CamX() + Math.Sin(CamYaw()) * 30 - p.X, CamZ() + Math.Cos(CamYaw()) * 30 - p.Z) + (Rand() - .5) * 1.2; return;
                default: p.St = Doing.Go; Next(p); return;
            }
        }

        // put68: compose((x, y, z), the quaternion of Euler (rx, ry, rz, 'YXZ'), (sc, sc, sc))
        static void Put(double[] e, double x, double y, double z, double ry, double rx, double rz, double sc)
        {
            double c1 = Math.Cos(rx / 2), c2 = Math.Cos(ry / 2), c3 = Math.Cos(rz / 2), s1 = Math.Sin(rx / 2), s2 = Math.Sin(ry / 2), s3 = Math.Sin(rz / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 - s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 + s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Make(e, (1 - (yy + zz)) * sc, (xy + wz) * sc, (xz - wy) * sc, (xy - wz) * sc, (1 - (xx + zz)) * sc, (yz + wx) * sc, (xz + wy) * sc, (yz - wx) * sc, (1 - (xx + yy)) * sc, x, y, z);
        }
        static void Make(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0;
            e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }
        // a = b · c as Matrix4.multiplyMatrices
        static void Mul(double[] a, double[] b, double[] c)
        {
            for (int j = 0; j < 4; j++)
                for (int r = 0; r < 4; r++)
                    a[j * 4 + r] = b[r] * c[j * 4] + b[4 + r] * c[j * 4 + 1] + b[8 + r] * c[j * 4 + 2] + b[12 + r] * c[j * 4 + 3];
        }

        // updatePka374(dt, t)
        public void Update(double dt, double t)
        {
            if ((Chk -= dt) <= 0)
            {
                Chk = 3;
                if (Okay())
                {
                    bool far = R < 0 || R == GeyC() || TerraMath.JsHypot(CamX() - RX, CamZ() - RZ) > 14;
                    if (far && K < .01) Site();
                }
            }
            bool show = Okay() && R >= 0 && R != GeyC() && TerraMath.JsHypot(CamX() - RX, CamZ() - RZ) < 14 && land.Region[R] == LAND && land.Rock[R] != 0;
            K = R < 0 || H == null ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * Math.Max(0, dt)));
            if (!(K > 0)) { NB = NG = NH = 0; return; }
            double S = 1.7 * K, m = ReducedMotion ? 0 : 1; bool near = CamDist() < 24 && TerraMath.JsHypot(CamX() - H[0], CamZ() - H[1]) < 10;
            foreach (var p in P)
            {
                p.T += dt; bool mv = p.St == Doing.ToGr || p.St == Doing.ToHay || p.St == Doing.ToRock;
                double x = p.X, z = p.Z, hop = 0, pitch = 0, rise = 0;
                if (mv)
                {
                    double k = Math.Min(1, p.T / p.Dur); x = p.Fx + (p.Tx - p.Fx) * k; z = p.Fz + (p.Tz - p.Fz) * k;
                    hop = Math.Abs(Math.Sin(p.T * 11 + p.Hop)) * .035 * m; pitch = -.15 * Math.Cos(p.T * 22 + p.Hop) * m; p.X = x; p.Z = z;
                }
                else if (p.St == Doing.Eat) pitch = .35 + .12 * Math.Sin(t * 9 + p.Hop) * m;
                else if (p.St == Doing.Drop) pitch = .4 * Math.Sin(Math.PI * Math.Min(1, p.T / p.Dur));
                else if (p.St == Doing.Sit && p.Wh > 0 && p.T > p.Wh && p.T < p.Wh + .7)
                {
                    rise = Math.Sin(Math.PI * (p.T - p.Wh) / .7); pitch = -.4 * rise;
                    if (p.T - dt <= p.Wh)
                    {
                        Whistles++;
                        if (near) { Tone?.Invoke(3300, .08, .006, "sine", 3000, 0); Tone?.Invoke(3250, .08, .005, "sine", 2950, .16); }
                    }
                }
                if (p.T >= p.Dur) Next(p);
                double y = land.StandY(x, z) + hop + rise * .03, wx = x + TerraMath.Wdx(x, z), wz = z + TerraMath.Wdz(x, z);
                var mm = BodyM[p.N];
                Put(mm, wx, y, wz, p.Ry, pitch, 0, S);
                if (p.Carry) { Make(w1, 1, 0, 0, 0, 1, 0, 0, 0, 1, 0, .055, .1); Mul(TuftM[p.N], mm, w1); }
                else Make(TuftM[p.N], 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);   // pkaZ: makeScale(0, 0, 0)
            }
            NB = NG = 2;
            double hs = (.35 + .65 * Math.Min(1, Hay / 14.0)) * 1.7 * K, hx = H[0], hz = H[1];
            Put(HayM, hx + TerraMath.Wdx(hx, hz), land.StandY(hx, hz) - .01, hz + TerraMath.Wdz(hx, hz), TerraMath.Hash(R, 7) * 6, 0, 0, hs); NH = 1;
            if (!Said && near && Grown >= 2)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.4f);
            }
        }
    }
}
