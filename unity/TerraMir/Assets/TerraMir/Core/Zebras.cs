// A herd of zebras on the warm land's meadow (step U302), the prototype's updateZbr425 (ZBR, zbrGood, zbrCount, zbrFar, zbrSite, zbrOk,
// zbrPick, zbrRoll, zbrRun, zbrStep): every 6 s while calm (and not rolling) the two meadow spots are checked: A is the open flat
// ground cell of the warm land with the most such cells within 1.6 (at least 6), kept 3 from the elephants' home and shore, 2.5 from
// the warm spring, 6 from the smoking hill and 5 from the lake; B is the best such spot 3–4.5 from A (at least 5) with a clear walk
// both ways. Five zebras (1.15 times true size) graze 4–10 s, then stroll .14 a second to a spot within 1.5 of the herd's middle.
// Every 40–70 s one lies down and rolls in the dust for 6 s (dust puffs rising); every 70–110 s the herd gallops .95 a second to the
// other spot (a bark when near), then stands alert 3 s, heads up. Shown while land 7 is open, the view under 30 and the first zebra
// within 14 of it; they fade in and out. The chronicle and a message when first seen near. Looks and sound only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Zebras
    {
        public const string CHRON = "zbr425";       // «На лугу Тёплой земли пасётся табун зебр»
        public const string SEEN_T = "На лугу пасутся зебры!";
        public const double SIZE = 1.15;            // ZBR_S
        public const int NZ = 5, ND = 24, PH3 = 100;   // the herd, zbrD's count; the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, bool> Busy = (x, z) => false;   // the ostriches (Ostriches.Busy) standing or heading within .55
        public bool ReducedMotion, Hold;            // Hold: frozen (G.zbrHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Graze, Walk, Run, Roll }
        public sealed class Zebra { public double X, Z, H, Tx, Tz, T, Wph, Hd, R, Drop, Sw, Mz, By, Dx, Dz; public Doing St; }    // Dx, Dz: how far it is drawn beside its place (step U1003)
        public sealed class Dust { public double X, Y, Z, Vx, Vz, Age; }
        static readonly double[][] NEAR4 = { new[] { .3, 0 }, new[] { -.3, 0 }, new[] { 0, .3 }, new[] { 0, -.3 } };
        static readonly double[][] START = { new[] { 0.0, 0 }, new[] { .6, .3 }, new[] { -.5, .4 }, new[] { .3, -.6 }, new[] { -.45, -.45 } };
        // the legs' places on the body and which way each swings
        public static readonly double[][] LEGS = { new[] { .12, .055, 1 }, new[] { .12, -.055, -1 }, new[] { -.12, .055, -1 }, new[] { -.12, -.055, 1 } };

        // ZBR
        public double K, Chk, Rn = 55, RunT = 90, Al, Em, Tt;
        public int Sites, Rolls, Runs;
        public bool Init, Said, AtB, Running;       // AtB: ZBR.at is 'B'; Running: ZBR.mode is 'run'
        public double[] A = { 0, 0 }, B = { 0, 0 };
        public readonly List<Zebra> Z = new List<Zebra>();
        public readonly List<Dust> D = new List<Dust>();
        // drawn while Shown: NShown zebras at ZebraAt [x, y, z, turn about y, size, drop, roll about x, the head's turn about z]: the
        // body, when rolled moved (0, .33 - drop, 0), turned roll about x and moved back (0, -.33, 0); on it the head and neck moved
        // (.15, .33, 0) and turned about z, the tail moved (-.19, .36, 0), swished TailA about x and turned -.35 about z, each leg
        // moved (LEGS x, .25, z) and swung LEGS sign × LegSw about z; NDust puffs at DustAt [x, y, z, size] (flattened .7)
        public bool Shown;
        public int NShown, NDust;
        public readonly double[][] ZebraAt = new double[NZ][], DustAt = new double[ND][];
        public readonly double[] TailA = new double[NZ], LegSw = new double[NZ];
        readonly LandShape land; readonly Lands lands; readonly Elephants ele; readonly WarmSpring spring;

        public Zebras(LandShape land, Lands lands, Elephants ele, WarmSpring spring, int seed = 425)
        {
            this.land = land; this.lands = lands; this.ele = ele; this.spring = spring;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NZ; k++) ZebraAt[k] = new double[8];
            for (int k = 0; k < ND; k++) DustAt[k] = new double[4];
        }

        // lifeGround68(c, 7)
        bool Life(int c)
        {
            int o = land.Obj[c];
            return !land.Thorny(c) && land.Region[c] == 7 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0
                && (o == 0 || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY) && !lands.Hidden(c);
        }

        // walk68(7, x0, z0, x1, z1)
        public bool Walk(double x0, double z0, double x1, double z1)
        {
            double d = TerraMath.JsHypot(x1 - x0, z1 - z0); int n = (int)Math.Ceiling(d * 2), pc = Guide.CellAt(land, x0, z0);
            if (!land.Inb((int)Math.Floor(x1), (int)Math.Floor(z1))) return false;
            for (int q = 1; q <= n; q++)
            {
                int c = Guide.CellAt(land, x0 + (x1 - x0) * q / n, z0 + (z1 - z0) * q / n);
                if (!Life(c) || Math.Abs(land.Heights[c] - land.Heights[pc]) > 1) return false;
                pc = c;
            }
            return true;
        }

        // zbrGood(x, z): open flat ground
        public bool Good(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            if (!Life(c) || land.Obj[c] != 0) return false;
            double y = land.Underfoot(x, z);
            foreach (var o in NEAR4) if (Math.Abs(land.Underfoot(x + o[0], z + o[1]) - y) > .08) return false;
            return true;
        }

        // zbrCount(x, z)
        int Count(double x, double z)
        {
            int n = 0;
            for (int b = -2; b <= 2; b++)
                for (int a = -2; a <= 2; a++)
                {
                    if (TerraMath.JsHypot(a, b) > 1.6) continue;
                    if (Good(x + a, z + b)) n++;
                }
            return n;
        }

        // zbrFar(x, z)
        public bool Far(double x, double z)
        {
            if (ele.Init && (TerraMath.JsHypot(x - ele.Hp[0], z - ele.Hp[1]) < 3 || TerraMath.JsHypot(x - ele.Sp[0], z - ele.Sp[1]) < 3)) return false;
            double tx = spring.C != null ? spring.C[0] : 36.5, tz = spring.C != null ? spring.C[1] : 115.5;
            return TerraMath.JsHypot(x - tx, z - tz) > 2.5 && TerraMath.JsHypot(x - SmokingHill.X, z - SmokingHill.Z) > 6 && TerraMath.JsHypot(x - Elephants.LX, z - Elephants.LZ) > 5;
        }

        // zbrSite()
        public bool Site()
        {
            Sites++;
            double[] a0 = null; double an = -1; int w = land.W;
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < w - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7) continue;
                    double x = i + .5, z = j + .5;
                    if (!Good(x, z) || !Far(x, z)) continue;
                    double n = Count(x, z) + .01 * TerraMath.Hash(i * 1.9, j * .7);
                    if (n > an) { an = n; a0 = new[] { x, z }; }
                }
            if (a0 == null || an < 6) { Init = false; return false; }
            double[] b0 = null; double bn = -1;
            for (int b = -5; b <= 5; b++)
                for (int a = -5; a <= 5; a++)
                {
                    double dd = TerraMath.JsHypot(a, b);
                    if (dd < 3 || dd > 4.5) continue;
                    double x = a0[0] + a, z = a0[1] + b;
                    if (!Good(x, z) || !Far(x, z) || !Walk(a0[0], a0[1], x, z) || !Walk(x, z, a0[0], a0[1])) continue;
                    double n = Count(x, z) + .01 * TerraMath.Hash(a + 7.1, b + 3.3);
                    if (n > bn) { bn = n; b0 = new[] { x, z }; }
                }
            if (b0 == null || bn < 5) { Init = false; return false; }
            A = a0; B = b0; AtB = false; Running = false; D.Clear(); Z.Clear();
            for (int q = 0; q < NZ; q++)
            {
                double x = A[0] + START[q][0], z = A[1] + START[q][1];
                if (!Good(x, z)) { x = A[0]; z = A[1]; }
                Z.Add(new Zebra { X = x, Z = z, H = TerraMath.Hash(q * 3.1, 7) * 6.283, Tx = x, Tz = z, St = Doing.Graze, T = 2 + q * 1.3, Wph = q, Hd = -1.35, R = 0, Drop = 0, Sw = q });
            }
            Init = true;
            return true;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(Z[0].X - CamX(), Z[0].Z - CamZ()) < 14;   // zbrOk

        // zbrPick(Z, cx, cz, r): a spot within r of (cx, cz) to walk to, clear of the others
        bool Pick(Zebra e, double cx, double cz, double r)
        {
            for (int n = 0; n < 8; n++)
            {
                double a = Rand() * 6.283, d = Math.Sqrt(Rand()) * r, x = cx + Math.Cos(a) * d, z = cz + Math.Sin(a) * d;
                if (!Good(x, z) || !Walk(e.X, e.Z, x, z)) continue;
                bool ok = true;
                foreach (var o in Z) if (o != e && TerraMath.JsHypot(o.Tx - x, o.Tz - z) < .45) { ok = false; break; }
                if (ok && Busy(x, z)) ok = false;
                if (ok) { e.Tx = x; e.Tz = z; return true; }
            }
            e.Tx = e.X; e.Tz = e.Z;
            return false;
        }

        // zbrRoll(): one grazing or strolling zebra rolls in the dust
        public bool Roll()
        {
            if (!Init || Running) return false;
            var L = Z.FindAll(e => e.St == Doing.Graze || e.St == Doing.Walk);
            if (L.Count == 0) return false;
            var z = L[(int)Math.Floor(Rand() * L.Count)];
            z.St = Doing.Roll; z.T = 6; Rn = 40 + Rand() * 30; Rolls++;
            return true;
        }

        // zbrRun(): the herd gallops to the other spot
        public bool Run()
        {
            if (!Init || Running) return false;
            Running = true; AtB = !AtB; var c = AtB ? B : A; RunT = 70 + Rand() * 40; Runs++;
            foreach (var e in Z) { e.St = Doing.Run; e.R = 0; e.Drop = 0; Pick(e, c[0], c[1], 1.3); }
            if (CamDist() < 24 && TerraMath.JsHypot(Z[0].X - CamX(), Z[0].Z - CamZ()) < 10) { Tone?.Invoke(520, .12, .03, "square", -180, 0); Tone?.Invoke(480, .12, .03, "square", -160, .2); }
            return true;
        }

        // zbrStep(Z, sp, d): true when there
        static bool Step(Zebra e, double sp, double d)
        {
            double dx = e.Tx - e.X, dz = e.Tz - e.Z, L = TerraMath.JsHypot(dx, dz);
            if (L < .04) return true;
            double dh = Math.Atan2(dz, dx) - e.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); e.H += dh * Math.Min(1, d * 4);
            if (Math.Abs(dh) < .7) { double v = Math.Min(L, sp * d); e.X += dx / L * v; e.Z += dz / L * v; e.Wph += v * (sp > .5 ? 16 : 24); }
            return false;
        }

        Berths room;                                // step U1003: they graze beside each other

        // updateZbr425(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7))
            {
                if (Init) { Init = false; K = 0; D.Clear(); Shown = false; NShown = NDust = 0; }
                return;
            }
            if ((Chk -= d) <= 0)
            {
                Chk = 6;
                if (!Init || (!Running && !Z.Exists(e => e.St == Doing.Roll) && (!Good(A[0], A[1]) || !Good(B[0], B[1])))) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; NShown = NDust = 0; return; }
            double kk = K, m = ReducedMotion ? 0 : 1;
            bool near = CamDist() < 24 && TerraMath.JsHypot(Z[0].X - CamX(), Z[0].Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d * m; double dd = d * m; var c = AtB ? B : A;
                if (!Running) { if ((Rn -= d) <= 0) Roll(); if ((RunT -= d) <= 0) Run(); }
                else if (Z.TrueForAll(e => e.St != Doing.Run)) { Running = false; Al = 3; }
                if (Al > 0) Al -= d;
                if (near && !Said)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                }
                foreach (var e in Z)
                {
                    double hd = -1.35;
                    if (e.St == Doing.Graze) { if (Al > 0) hd = .15; if ((e.T -= d) <= 0) { Pick(e, c[0], c[1], 1.5); e.St = Doing.Walk; } }
                    else if (e.St == Doing.Walk) { hd = -.25; if (Step(e, .14, dd)) { e.St = Doing.Graze; e.T = 4 + Rand() * 6; } }
                    else if (e.St == Doing.Run) { hd = .05; if (Step(e, .95, dd)) { e.St = Doing.Graze; e.T = 3 + Rand() * 3; } }
                    else if (e.St == Doing.Roll)
                    {
                        hd = -.3; double u = 6 - e.T; e.T -= d;
                        double down = Math.Min(1, u) * Math.Min(1, Math.Max(0, e.T));
                        e.Drop = .23 * down; e.R = down * (1.4 + 1.0 * (.5 - .5 * Math.Cos(Math.Max(0, u - 1) * 2.6)));
                        if (e.R > 1.2)
                        {
                            Em += dd * 6;
                            while (Em >= 1)
                            {
                                Em--;
                                if (D.Count >= ND) D.RemoveAt(0);
                                var p = new Dust { X = e.X + (Rand() - .5) * .3, Y = land.Underfoot(e.X, e.Z) + .05 };
                                p.Z = e.Z + (Rand() - .5) * .3; p.Vx = (Rand() - .5) * .15; p.Vz = (Rand() - .5) * .15;
                                D.Add(p);
                            }
                        }
                        if (e.T <= 0) { e.St = Doing.Graze; e.T = 3; e.R = 0; e.Drop = 0; }
                    }
                    e.Hd += (hd - e.Hd) * Math.Min(1, dd * 3); e.Sw += dd * (2 + Math.Sin(Tt * .7 + e.Wph) * 1.5);
                }
                foreach (var p in D) { p.Age += dd; p.X += p.Vx * dd; p.Z += p.Vz * dd; p.Y += .12 * dd; }
                D.RemoveAll(p => !(p.Age < 1.8));
            }
            int n = 0; room ??= new Berths(land, Z.Count, .48, .19) { Seen = true };
            foreach (var e in Z)
            {
                double gx = e.X, gz = e.Z; room.At(n, ref gx, ref gz, Math.PI / 2 - e.H, true, e.St == Doing.Walk || e.St == Doing.Run); e.Dx = gx - e.X; e.Dz = gz - e.Z;
                double s = SIZE * kk, gy = land.Underfoot(gx, gz), amp = e.St == Doing.Run ? .6 : e.St == Doing.Walk ? .3 : e.St == Doing.Roll ? .4 : 0,
                       y = gy + (e.St == Doing.Run ? .03 * s * Math.Abs(Math.Sin(e.Wph)) : 0);
                bool moving = e.St == Doing.Walk || e.St == Doing.Run;
                var o = ZebraAt[n]; o[0] = gx; o[1] = y; o[2] = gz; o[3] = -e.H; o[4] = s; o[5] = e.Drop; o[6] = e.R; o[7] = e.Hd;
                TailA[n] = Math.Sin(e.Sw) * .45;
                LegSw[n] = e.St == Doing.Roll ? Math.Sin(Tt * 7 + n) * amp : moving ? Math.Sin(e.Wph) * amp : 0;
                // the muzzle's height over the ground: (.343, .128, 0) on the head, through the roll
                double ch = Math.Cos(e.Hd), sh = Math.Sin(e.Hd), hy = .343 * sh + .128 * ch + .33;
                if (e.R > 0 || e.Drop > 0) hy = (hy - .33) * Math.Cos(e.R) + .33 - e.Drop;
                e.Mz = y + s * hy - gy; e.By = y;
                n++;
            }
            NShown = n; Shown = true; room.Part(d);
            int k = 0;
            foreach (var p in D) { double f = p.Age / 1.8, sc = kk * (.6 + 1.6 * f) * (1 - f * .6); var o = DustAt[k++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = sc; }
            NDust = k;
        }
    }
}
