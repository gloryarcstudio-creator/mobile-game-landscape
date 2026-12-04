// Gannets diving for fish off the Bird Island (step U428), the prototype's updateGnt361 (GNT, gntOk, gntSea, gntStart, gntEnd,
// gntCirc, gntPos, gntGo, gntBird): every 70 to 120 s (the first after 25; tried again every 15 s), while the Bird Island is open,
// eve under .75, no rain or storm over .3, the camera under 45 and the view within 18 of the island's middle: along a way toward
// the camera's side (±.6, after five tries any side) the shore is at R (the first of three water samples every .5); the shoal P lies
// 4 to 2.5 beyond it, with water all round it within 1.2 (deep water preferred). Five gannets fly in from the sea (6 out, 4.4 up)
// and circle P (1 to 1.6 across, 3.3 to 3.8 up, .45 to .65 rad/s). Every 1 to 2.6 s, until 36 s, a circling bird dives (at most two
// at a time): it tips .3 s, falls .62 s to a point ahead of it pulled toward P, splashes, stays under 1.1 to 1.8 s, sits .7 to 1.3 s
// and climbs back 2.2 s. The shoal's water boils every 1 to 2.2 s. After 36 s, once all circle (or at 56 s), they fly out to sea
// and fade (3.5 s); they go at once when the island closes or the view goes more than 26 off. Calls near the view; the chronicle
// once, on a splash near the view. Looks and sound only: nothing is saved. Drawn: the birds (2 times, no warp), their wings and
// the splash columns as three.js matrices; a bird under water or gone, and a splash not shown, are scaled to nothing.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Gannets
    {
        public const string CHRON = "gnt361";       // «У Птичьего острова олуши ныряли за рыбой с высоты»
        public const string SEEN_T = "Олуши ныряют за рыбой: складывают крылья и камнем падают в море";
        public const int N = 5;                     // GNT_N
        public const double TT = 36;                // GNT_T
        public const int SPLASH_COL = 0xf3f8fa;     // gntS (MeshBasicMaterial at .85, see-through, both sides)
        const int LAND = 6;
        const double CX = 61.4, CZ = 87;            // LANDS[6]: the Bird Island's middle (skuC)
        static readonly double[] OUT = { 4, 3.5, 3, 2.5 };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => .19, CamPitch = () => .72;   // cam
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Action<double, double> Ripple;       // ripple(x, z)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double> Tone;   // tone(f, dur, vol, type, end f)
        public bool ReducedMotion;

        public enum Doing { In, Circ, Tip, Fall, Under, Sit, Up, Leave, Gone }
        public enum Stage { Off, On, Leave }
        // a gannet (GNT.b): what it does, its clock U and the length Dur of what it does, its angle A round the shoal and speed Spd
        // (b.w), circle R and height H, where it flies in from (E), the dive's start S, tip end S1, heading F (x, z) and water point
        // Wt (x, z: b.W), the climb's start Up (b.U), the leave's start L0, its place P, heading Yaw, the tip's start heading Y0, the
        // fall's pitch Pd, and the splash clock Sp (-1: none)
        public sealed class Bird
        {
            public Doing St; public double U, Dur, A, Spd, R, H, Yaw, Y0, Pd, Sp = -1;
            public double[] E, S, S1, F, Wt, Up, L0, P;
        }

        // GNT
        public Stage St;
        public double Cool = 25, T, Next = 2, Shoal, Call = 2, EndT;
        public double[] P, D;                       // the shoal (x, z) and the way out to sea (x, z)
        public int Count, Dives, Splashes;          // GNT.n, dives, splashes
        public bool Said;
        public string Why = "";
        public readonly List<Bird> B = new List<Bird>();
        // drawn (gntB.count NB 5, gntW.count NW 10, gntS.count NS 5, from the first frame after a start): the birds at BodyM, the
        // wings at WingM (bird i's at 2i and 2i + 1), the splash columns at SplM; BirdOn and SplOn say which are not scaled to nothing
        public int NB, NW, NS;
        public readonly double[][] BodyM = new double[N][], WingM = new double[N * 2][], SplM = new double[N][];
        public readonly bool[] BirdOn = new bool[N], SplOn = new bool[N];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;
        readonly double[] w1 = new double[16], w2 = new double[16];

        public Gannets(LandShape land, Lands lands, Construction sites, int seed = 361)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { BodyM[k] = new double[16]; SplM[k] = new double[16]; WingM[k * 2] = new double[16]; WingM[k * 2 + 1] = new double[16]; }
        }

        // gntOk()
        bool Okay() => lands.LandOpen(LAND) && Eve() < .75 && !(WetK() > .3) && CamDist() < 45 && TerraMath.JsHypot(CamX() - CX, CamZ() - CZ) < 18;

        // gntSea(x, z)
        bool Sea(double x, double z) => land.Inb((int)Math.Floor(x), (int)Math.Floor(z)) && sites.WaterAt(Guide.CellAt(land, x, z));

        int Hgt(double x, double z) => land.Heights[Guide.CellAt(land, x, z)];

        // gntStart(): 1 when the gannets fly in, else 0 (Why: busy, closed, nosea)
        public int Start()
        {
            Why = "";
            if (St != Stage.Off) { Why = "busy"; return 0; }
            if (!lands.LandOpen(LAND)) { Why = "closed"; return 0; }
            double cp = Math.Cos(CamPitch()), a0 = Math.Atan2(CamX() - CX + Math.Sin(CamYaw()) * CamDist() * cp, CamZ() - CZ + Math.Cos(CamYaw()) * CamDist() * cp);
            double[] best = null, fb = null;
            for (int q = 0; q < 10 && best == null; q++)
            {
                double a = a0 + (Rand() - .5) * (q < 5 ? 1.2 : 6.28), dx = Math.Sin(a), dz = Math.Cos(a), R = 0; int wn = 0;
                for (double r = 1; r < 16 && wn < 3; r += .5)
                {
                    if (Sea(CX + dx * r, CZ + dz * r)) { if (wn == 0) R = r; wn++; }
                    else wn = 0;
                }
                if (wn < 3) continue;
                foreach (double e in OUT)
                {
                    double px = CX + dx * (R + e), pz = CZ + dz * (R + e); bool ok = Sea(px, pz);
                    for (int k = 0; k < 8 && ok; k++) ok = Sea(px + Math.Sin(k * .785) * 1.2, pz + Math.Cos(k * .785) * 1.2);
                    if (ok && (best == null || Hgt(px, pz) < 1 && Hgt(best[0], best[1]) >= 1)) best = new[] { px, pz, dx, dz };
                }
                if (best != null && Hgt(best[0], best[1]) >= 1) { if (fb == null) fb = best; best = null; }
            }
            if (best == null) best = fb;
            if (best == null) { Why = "nosea"; return 0; }
            double bx = best[0], bz = best[1], ux = best[2], uz = best[3];
            St = Stage.On; T = 0; P = new[] { bx, bz }; D = new[] { ux, uz }; Next = 3; Shoal = 0; Call = 1.5; EndT = 0; Said = false; B.Clear(); Count++;
            for (int k = 0; k < N; k++)
                B.Add(new Bird
                {
                    St = Doing.In, U = 0, Dur = 2.6 + k * .35 + Rand() * .4, A = k * 1.257 + Rand() * .5, Spd = .45 + Rand() * .2, R = 1 + Rand() * .6, H = 3.3 + Rand() * .5,
                    E = new[] { bx + ux * 6 + (Rand() - .5) * 3, 4.4 + Rand() * .4, bz + uz * 6 + (Rand() - .5) * 3 }, P = new[] { bx, 4, bz }, Yaw = 0, Y0 = 0, Pd = 0, Sp = -1
                });
            return 1;
        }

        // gntEnd()
        void End() { St = Stage.Off; Cool = 70 + Rand() * 50; NB = NW = NS = 0; }

        // gntCirc(b, a)
        double[] Circ(Bird b, double a) => new[] { P[0] + Math.Cos(a) * b.R, b.H + .08 * Math.Sin(a * 2 + b.R * 5), P[1] + Math.Sin(a) * b.R };

        // gntPos(b, u, a)
        double[] Pos(Bird b, double u, double a)
        {
            double WL = WaterY();
            switch (b.St)
            {
                case Doing.Circ: return Circ(b, a);
                case Doing.In:
                {
                    double k = TerraMath.SStep(0, 1, Math.Min(1, u / b.Dur)); var c = Circ(b, a); var E = b.E;
                    return new[] { E[0] + (c[0] - E[0]) * k, E[1] + (c[1] - E[1]) * k, E[2] + (c[2] - E[2]) * k };
                }
                case Doing.Tip:
                {
                    double k = Math.Min(1, u / .3); var S = b.S; var F = b.F;
                    return new[] { S[0] + F[0] * .25 * k, S[1] + .14 * Math.Sin(Math.PI * .5 * k), S[2] + F[1] * .25 * k };
                }
                case Doing.Fall:
                {
                    double e = Math.Min(1, u / b.Dur); e *= e; var S = b.S1; var W = b.Wt;
                    return new[] { S[0] + (W[0] - S[0]) * e, S[1] + (WL - .05 - S[1]) * e, S[2] + (W[1] - S[2]) * e };
                }
                case Doing.Under:
                case Doing.Sit:
                {
                    double k = b.St == Doing.Sit ? Math.Min(1, u) : 0;
                    return new[] { b.Wt[0] + b.F[0] * .15 * k, WL + .03, b.Wt[1] + b.F[1] * .15 * k };
                }
                case Doing.Up:
                {
                    double k = Math.Min(1, u / b.Dur), kh = TerraMath.SStep(0, 1, k); var c = Circ(b, a); var U = b.Up;
                    return new[] { U[0] + (c[0] - U[0]) * kh, U[1] + (c[1] - U[1]) * k * k, U[2] + (c[2] - U[2]) * kh };
                }
                default:
                {
                    var L = b.L0;
                    return new[] { L[0] + D[0] * 1.3 * u, L[1] + .25 * u, L[2] + D[1] * 1.3 * u };   // leave
                }
            }
        }

        // gntGo(b): a circling bird starts its dive; the water point lies ahead of it, pulled toward the shoal
        public void Go(Bird b)
        {
            double WL = WaterY(); var S = Circ(b, b.A); var q = Circ(b, b.A + b.Spd * .05);
            double hx = q[0] - S[0], hz = q[2] - S[2], hl = TerraMath.JsHypot(hx, hz);
            if (hl == 0) hl = 1;
            var F = new[] { hx / hl, hz / hl };
            var S1 = new[] { S[0] + F[0] * .25, S[1] + .14, S[2] + F[1] * .25 };
            double w0 = S[0] + F[0] * .8, w1z = S[2] + F[1] * .8;
            double wx = w0 + (P[0] - w0) * .35 + (Rand() - .5) * .3, wz = w1z + (P[1] - w1z) * .35 + (Rand() - .5) * .3;
            var W = Sea(wx, wz) ? new[] { wx, wz } : new[] { P[0], P[1] };
            double dx = W[0] - S1[0], dz = W[1] - S1[2], hd = TerraMath.JsHypot(dx, dz);
            if (hd == 0) hd = 1e-3;
            b.St = Doing.Tip; b.U = 0; b.S = S; b.S1 = S1; b.F = F; b.Wt = W;
            b.Y0 = Math.Atan2(F[0], F[1]); b.Yaw = Math.Atan2(dx, dz); b.Pd = Math.Atan2(S1[1] - (WL - .05), hd);
            Dives++;
        }

        // three.js Matrix4 helpers (column-major): a = a · b as Matrix4.multiply; the make* setters
        static void Mul(double[] a, double[] b)
        {
            double a11 = a[0], a12 = a[4], a13 = a[8], a14 = a[12], a21 = a[1], a22 = a[5], a23 = a[9], a24 = a[13];
            double a31 = a[2], a32 = a[6], a33 = a[10], a34 = a[14], a41 = a[3], a42 = a[7], a43 = a[11], a44 = a[15];
            double b11 = b[0], b12 = b[4], b13 = b[8], b14 = b[12], b21 = b[1], b22 = b[5], b23 = b[9], b24 = b[13];
            double b31 = b[2], b32 = b[6], b33 = b[10], b34 = b[14], b41 = b[3], b42 = b[7], b43 = b[11], b44 = b[15];
            a[0] = a11 * b11 + a12 * b21 + a13 * b31 + a14 * b41; a[4] = a11 * b12 + a12 * b22 + a13 * b32 + a14 * b42;
            a[8] = a11 * b13 + a12 * b23 + a13 * b33 + a14 * b43; a[12] = a11 * b14 + a12 * b24 + a13 * b34 + a14 * b44;
            a[1] = a21 * b11 + a22 * b21 + a23 * b31 + a24 * b41; a[5] = a21 * b12 + a22 * b22 + a23 * b32 + a24 * b42;
            a[9] = a21 * b13 + a22 * b23 + a23 * b33 + a24 * b43; a[13] = a21 * b14 + a22 * b24 + a23 * b34 + a24 * b44;
            a[2] = a31 * b11 + a32 * b21 + a33 * b31 + a34 * b41; a[6] = a31 * b12 + a32 * b22 + a33 * b32 + a34 * b42;
            a[10] = a31 * b13 + a32 * b23 + a33 * b33 + a34 * b43; a[14] = a31 * b14 + a32 * b24 + a33 * b34 + a34 * b44;
            a[3] = a41 * b11 + a42 * b21 + a43 * b31 + a44 * b41; a[7] = a41 * b12 + a42 * b22 + a43 * b32 + a44 * b42;
            a[11] = a41 * b13 + a42 * b23 + a43 * b33 + a44 * b43; a[15] = a41 * b14 + a42 * b24 + a43 * b34 + a44 * b44;
        }
        static void Make(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0;
            e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }
        static void Move(double[] e, double x, double y, double z) => Make(e, 1, 0, 0, 0, 1, 0, 0, 0, 1, x, y, z);
        static void Scale(double[] e, double x, double y, double z) => Make(e, x, 0, 0, 0, y, 0, 0, 0, z, 0, 0, 0);
        static void Size(double[] e, double s) => Scale(e, s, s, s);
        static void RotY(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, c, 0, -s, 0, 1, 0, s, 0, c, 0, 0, 0); }
        static void RotX(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, 1, 0, 0, 0, c, s, 0, -s, c, 0, 0, 0); }
        static void RotZ(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, c, s, 0, -s, c, 0, 0, 0, 1, 0, 0, 0); }

        // gntBird(i, p, yaw, pitch, sw, fz, fade): the body turned and tilted, drawn 2 times (by fade); each wing at its shoulder,
        // swept back by sw, flapped by fz and narrowed as it sweeps
        void BirdAt(int i, double[] p, double yaw, double pitch, double sw, double fz, double fade)
        {
            double S = 2 * fade; var m = BodyM[i];
            Move(m, p[0], p[1], p[2]); RotY(w1, yaw); Mul(m, w1); RotX(w1, pitch); Mul(m, w1); Size(w1, S); Mul(m, w1);
            foreach (int sd in new[] { -1, 1 })
            {
                var n = WingM[i * 2 + (sd > 0 ? 1 : 0)];
                Array.Copy(m, n, 16); Move(w2, sd * .022, .022, .01); Mul(n, w2); RotY(w2, sd > 0 ? sw : Math.PI - sw); Mul(n, w2);
                RotZ(w2, fz); Mul(n, w2); Scale(w2, 1 - .3 * Math.Min(1, sw / 1.5), 1, 1); Mul(n, w2);
            }
        }

        // updateGnt361(dt, t)
        public void Update(double dt, double t)
        {
            if (St == Stage.Off)
            {
                if ((Cool -= dt) <= 0) { Cool = 15; if (Okay() && Start() != 0) Cool = 0; }
                return;
            }
            if (!lands.LandOpen(LAND) || TerraMath.JsHypot(CamX() - CX, CamZ() - CZ) > 26) { End(); return; }
            double h = dt, WL = WaterY(); var P0 = P; bool near = TerraMath.JsHypot(CamX() - P0[0], CamZ() - P0[1]) < 16 && CamDist() < 40;
            T += h; double tt = T;
            if (tt < TT && (Shoal -= h) <= 0)
            {
                Shoal = 1 + Rand() * 1.2; double a = Rand() * 6.283, r = Rand() * .7;
                Ripple?.Invoke(P0[0] + Math.Sin(a) * r, P0[1] + Math.Cos(a) * r);
            }
            if (tt < TT && (Next -= h) <= 0)
            {
                Next = 1 + Rand() * 1.6;
                if (B.FindAll(b => b.St == Doing.Tip || b.St == Doing.Fall).Count < 2)
                {
                    var c = B.FindAll(b => b.St == Doing.Circ);
                    if (c.Count > 0) Go(c[(int)Math.Floor(Rand() * c.Count)]);
                }
            }
            if (near && h > 0 && (Call -= h) <= 0) { Call = 2 + Rand() * 2.5; double f = 240 + Rand() * 70; Tone?.Invoke(f, .12, .005, "sawtooth", f * .75); }
            if (St == Stage.On && (tt >= TT && B.TrueForAll(b => b.St == Doing.Circ || b.St == Doing.In) || tt > TT + 20))
            {
                St = Stage.Leave; EndT = tt + 3.5;
                foreach (var b in B) { b.L0 = b.St == Doing.Under ? null : Pos(b, b.U, b.A); b.St = b.L0 != null ? Doing.Leave : Doing.Gone; b.U = 0; }
            }
            if (St == Stage.Leave && tt >= EndT) { End(); return; }
            double mo = ReducedMotion ? 0 : 1;
            for (int i = 0; i < B.Count; i++)
            {
                var b = B[i];
                b.A += b.Spd * h; b.U += h;
                if (b.Sp >= 0) { b.Sp += h; if (b.Sp > .8) b.Sp = -1; }
                if (b.St == Doing.In && b.U >= b.Dur) { b.St = Doing.Circ; b.U = 0; }
                else if (b.St == Doing.Tip && b.U >= .3) { b.St = Doing.Fall; b.U = 0; b.Dur = .62; }
                else if (b.St == Doing.Fall && b.U >= b.Dur)
                {
                    b.St = Doing.Under; b.U = 0; b.Dur = 1.1 + Rand() * .7; b.Sp = 0; Splashes++; Ripple?.Invoke(b.Wt[0], b.Wt[1]);
                    if (near)
                    {
                        Tone?.Invoke(430, .1, .012, "sine", 140); Tone?.Invoke(950, .05, .004, "triangle", 320);
                        if (!Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                }
                else if (b.St == Doing.Under && b.U >= b.Dur) { b.St = Doing.Sit; b.U = 0; b.Dur = .7 + Rand() * .6; Ripple?.Invoke(b.Wt[0], b.Wt[1]); }
                else if (b.St == Doing.Sit && b.U >= b.Dur) { b.Up = Pos(b, b.U, b.A); b.St = Doing.Up; b.U = 0; b.Dur = 2.2; }
                else if (b.St == Doing.Up && b.U >= b.Dur) { b.St = Doing.Circ; b.U = 0; }
                var W2 = b.Wt ?? P0;
                if (b.Sp >= 0)
                {
                    double k = b.Sp / .8; Move(SplM[i], W2[0], WL - .02, W2[1]); Scale(w1, .07 + .16 * k, .65 * Math.Sin(Math.PI * k) + .01, .07 + .16 * k); Mul(SplM[i], w1);
                    SplOn[i] = true;
                }
                else { Size(SplM[i], 0); SplOn[i] = false; }
                if (b.St == Doing.Under || b.St == Doing.Gone) { Size(BodyM[i], 0); Size(WingM[i * 2], 0); Size(WingM[i * 2 + 1], 0); BirdOn[i] = false; continue; }
                var p = Pos(b, b.U, b.A); b.P = p; BirdOn[i] = true;
                double fade = b.St == Doing.In ? Math.Min(1, b.U / .6) : b.St == Doing.Leave ? Math.Max(0, 1 - b.U / 3.5) : 1;
                if (b.St == Doing.Tip)
                {
                    double k = Math.Min(1, b.U / .3), da = b.Yaw - b.Y0;
                    while (da > Math.PI) da -= 2 * Math.PI;
                    while (da < -Math.PI) da += 2 * Math.PI;
                    BirdAt(i, p, b.Y0 + da * k, b.Pd * k * k, 1.3 * k, .15, 1);
                }
                else if (b.St == Doing.Fall) BirdAt(i, p, b.Yaw, b.Pd, 1.38, .08, 1);
                else if (b.St == Doing.Sit) BirdAt(i, p, b.Yaw, -.05, 1.5, .02 + .03 * Math.Sin(t * 3 + i) * mo, 1);
                else
                {
                    var q = Pos(b, b.U + .04, b.A + b.Spd * .04); double vx = q[0] - p[0], vy = q[1] - p[1], vz = q[2] - p[2], hs = TerraMath.JsHypot(vx, vz);
                    if (hs == 0) hs = 1e-4;
                    b.Yaw = Math.Atan2(vx, vz);
                    double fz = b.St == Doing.Up || b.St == Doing.In ? .12 + .5 * Math.Sin(t * 15 + i) * mo : .12 + (Math.Sin(t * .9 + i * 2) > .4 ? .45 * Math.Sin(t * 13 + i) : .04 * Math.Sin(t * 2 + i)) * mo;
                    BirdAt(i, p, b.Yaw, -Math.Atan2(vy, hs) * .8, 0, fz, fade);
                }
            }
            NB = N; NW = N * 2; NS = N;
        }
    }
}
