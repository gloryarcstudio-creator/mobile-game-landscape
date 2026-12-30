// Meerkats on the warm land's meadow (step U305), the prototype's updateSrk428 (SRK, srkGood, srkFar, srkSite, srkOk, srkPick,
// srkAlarm, srkGo): every 6 s while calm the burrows are checked: the open flat cell of the warm land with the most such cells
// around it (at least 6 of 9), kept 3 from the zebras', elephants' and giraffes' spots, 2.5 from the warm spring, 6 from the smoking
// hill and 5 from the lake, and a second mound .8 from it. Five meerkats (1.6 times true size) forage .25 a second round their
// mound, dig (dirt flicking back) and now and then stand up to look about; one is the guard, upright on a mound for 10–20 s, then
// another takes over. Every 40–60 s an alarm: the guard chirps, all dash .8 a second to the nearest burrow and sink in, stay 3–5 s,
// pop up one by one, stand and look, and go back to foraging. Shown while land 7 is open, the view under 26 and the burrows within
// 12 of it; they fade in and out. The chronicle and a message when first seen near. Looks and sound only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Meerkats
    {
        public const string CHRON = "srk428";       // «На лугу Тёплой земли сурикаты стоят столбиком у норок»
        public const string SEEN_T = "У норок на лугу сурикаты стоят столбиком!";
        public const double SIZE = 1.6;             // SRK_S
        public const int NK = 5, ND = 30, PH3 = 100;   // the meerkats, srkD's count; the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.srkHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Mode { Calm, Run, Under, Pop }
        public enum Doing { Guard, Dig, Stand, Walk, Run, Pop, Look }
        // a meerkat: place, heading, target, what it does and its time, how upright, how far sunk, its burrow, the guard's look
        // about, the walk's phase, the height it was drawn at (-1 while under ground)
        public sealed class Kat { public double X, Z, H, Tx, Tz, T, Up, Sink, Lk, Wph, Y; public Doing St; public int Home; }
        public sealed class Dirt { public double X, Y, Z, Vx, Vy, Vz, Age; }
        static readonly double[][] NEAR4 = { new[] { .3, 0 }, new[] { -.3, 0 }, new[] { 0, .3 }, new[] { 0, -.3 } };

        // SRK
        public double K, Chk, T, An = 45, Gt = 12, Tt, Em;
        public int Sites, G, Alarms;
        public bool Init, Said;
        public Mode Md;
        public double[][] M = { new double[] { 0, 0 }, new double[] { 0, 0 } };   // the two burrows
        public readonly List<Kat> Mk = new List<Kat>();
        public readonly List<Dirt> D = new List<Dirt>();
        // drawn while Shown: the two mounds at MoundAt [x, y, z, size]; NShown meerkats (not those sunk in) at KatAt [x, y, z, turn
        // about y, 0, lean about z, size]; NDirt dirt bits at DirtAt [x, y, z, size]
        public bool Shown;
        public int NShown, NDirt;
        public readonly double[][] MoundAt = { new double[4], new double[4] }, KatAt = new double[NK][], DirtAt = new double[ND][];
        readonly LandShape land; readonly Lands lands; readonly Elephants ele; readonly Zebras zbr; readonly Giraffes grf; readonly WarmSpring spring;

        public Meerkats(LandShape land, Lands lands, Elephants ele, Zebras zbr, Giraffes grf, WarmSpring spring, int seed = 428)
        {
            this.land = land; this.lands = lands; this.ele = ele; this.zbr = zbr; this.grf = grf; this.spring = spring;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NK; k++) KatAt[k] = new double[7];
            for (int k = 0; k < ND; k++) DirtAt[k] = new double[4];
        }

        // lifeGround68(c, 7)
        bool Life(int c)
        {
            int o = land.Obj[c];
            return !land.Thorny(c) && land.Region[c] == 7 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0
                && (o == 0 || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY) && !lands.Hidden(c);
        }

        // srkGood(x, z): open ground, flat within .06
        public bool Good(double x, double z) => Good(x, z, 0, 1e9);
        // step U1083: and no more than so far from the height y0, which is asked first: the height of a point takes most of the time
        internal bool Good(double x, double z, double y0, double off)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            if (!Life(c) || land.Obj[c] != 0 || land.Drowned(x, z)) return false;      // step U1165: no guineafowl on the bottom of the sea
            double y = land.Underfoot(x, z); if (!(Math.Abs(y - y0) <= off)) return false;
            foreach (var o in NEAR4) if (Math.Abs(land.Underfoot(x + o[0], z + o[1]) - y) > .06) return false;
            return true;
        }

        // srkFar(x, z)
        public bool Far(double x, double z)
        {
            var P = new List<double[]>();
            if (zbr.Init) { P.Add(zbr.A); P.Add(zbr.B); }
            if (ele.Init) { P.Add(ele.Hp); P.Add(ele.Sp); }
            if (grf.Init) P.AddRange(grf.S);
            foreach (var p in P) if (TerraMath.JsHypot(x - p[0], z - p[1]) < 3) return false;
            double tx = spring.C != null ? spring.C[0] : 36.5, tz = spring.C != null ? spring.C[1] : 115.5;
            return TerraMath.JsHypot(x - tx, z - tz) > 2.5 && TerraMath.JsHypot(x - SmokingHill.X, z - SmokingHill.Z) > 6 && TerraMath.JsHypot(x - Elephants.LX, z - Elephants.LZ) > 5;
        }

        // srkSite()
        public bool Site()
        {
            Sites++;
            double[] a0 = null; double an = -1;
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 7) continue;
                    double x = i + .5, z = j + .5;
                    if (!Good(x, z) || !Far(x, z)) continue;
                    double n = .01 * TerraMath.Hash(i * 1.3, j * 2.7);
                    for (int b = -1; b <= 1; b++) for (int a = -1; a <= 1; a++) if (Good(x + a, z + b)) n++;
                    if (n > an) { an = n; a0 = new[] { x, z }; }
                }
            if (a0 == null || an < 6) { Init = false; return false; }
            double[] b0 = null; double ang = TerraMath.Hash(Math.Floor(a0[0]) * .7, Math.Floor(a0[1]) * 1.9) * 6.283;
            for (int q = 0; q < 8 && b0 == null; q++)
            {
                double a = ang + q * .785, x = a0[0] + Math.Cos(a) * .8, z = a0[1] + Math.Sin(a) * .8;
                if (Good(x, z)) b0 = new[] { x, z };
            }
            if (b0 == null) { Init = false; return false; }
            M = new[] { a0, b0 }; Md = Mode.Calm; G = 0; Gt = 12; D.Clear(); Mk.Clear();
            for (int q = 0; q < NK; q++)
            {
                var h = M[q % 2]; double a = q * 1.3;
                Mk.Add(new Kat { X = h[0] + Math.Cos(a) * .35, Z = h[1] + Math.Sin(a) * .35, H = a, Tx = 0, Tz = 0, St = q == 0 ? Doing.Guard : Doing.Dig, T = 1 + q * .7, Up = q == 0 ? 1 : 0, Sink = 0, Home = q % 2, Lk = 0, Wph = 0 });
            }
            Init = true;
            return true;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 26 && TerraMath.JsHypot(M[0][0] - CamX(), M[0][1] - CamZ()) < 12;   // srkOk

        // srkPick(m): a spot near its burrow to forage at
        void Pick(Kat m)
        {
            var h = M[m.Home];
            for (int n = 0; n < 6; n++)
            {
                double a = Rand() * 6.283, r = .2 + Rand() * .5, x = h[0] + Math.Cos(a) * r, z = h[1] + Math.Sin(a) * r;
                if (Good(x, z)) { m.Tx = x; m.Tz = z; return; }
            }
            m.Tx = h[0] + .25; m.Tz = h[1];
        }

        // srkAlarm(): the guard chirps and all dash for the burrows
        public bool Alarm()
        {
            if (!Init || Md != Mode.Calm) return false;
            Md = Mode.Run; T = 0; An = 40 + Rand() * 20; Alarms++;
            foreach (var m in Mk) { m.Home = TerraMath.JsHypot(m.X - M[0][0], m.Z - M[0][1]) < TerraMath.JsHypot(m.X - M[1][0], m.Z - M[1][1]) ? 0 : 1; m.St = Doing.Run; }
            if (CamDist() < 22 && TerraMath.JsHypot(M[0][0] - CamX(), M[0][1] - CamZ()) < 9) for (int q = 0; q < 3; q++) Tone?.Invoke(1500, .05, .025, "square", -300, q * .12);
            return true;
        }

        // srkGo(m, tx, tz, sp, d): true when there
        static bool Go(Kat m, double tx, double tz, double sp, double d)
        {
            double dx = tx - m.X, dz = tz - m.Z, L = TerraMath.JsHypot(dx, dz);
            if (L < .03) return true;
            double dh = Math.Atan2(dz, dx) - m.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); m.H += dh * Math.Min(1, d * 8);
            double v = Math.Min(L, sp * d); m.X += dx / L * v; m.Z += dz / L * v; m.Wph += v * 60;
            return false;
        }

        Berths room;

        // updateSrk428(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7))
            {
                if (Init) { Init = false; K = 0; D.Clear(); Shown = false; NShown = NDirt = 0; }
                return;
            }
            if ((Chk -= d) <= 0)
            {
                Chk = 6;
                if (!Init || (Md == Mode.Calm && (!Good(M[0][0], M[0][1]) || !Good(M[1][0], M[1][1])))) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; NShown = NDirt = 0; return; }
            double kk = K, mo = ReducedMotion ? 0 : 1;
            if (!Hold)
            {
                double dd = d * mo; Tt += dd;
                if (Md == Mode.Calm)
                {
                    if ((An -= d) <= 0) Alarm();
                    else if ((Gt -= d) <= 0)
                    {
                        var o = Mk[G]; o.St = Doing.Dig; o.T = 1;
                        G = (G + 1 + (int)Math.Floor(Rand() * 4)) % 5; Mk[G].St = Doing.Guard; Gt = 10 + Rand() * 10;
                    }
                }
                else if (Md == Mode.Run) { if (Mk.TrueForAll(m => m.Sink >= 1)) { Md = Mode.Under; T = 3 + Rand() * 2; } }
                else if (Md == Mode.Under)
                {
                    if ((T -= d) <= 0) { Md = Mode.Pop; T = 0; for (int q = 0; q < Mk.Count; q++) { Mk[q].St = Doing.Pop; Mk[q].T = q * .6; } }
                }
                else if (Md == Mode.Pop)
                {
                    if (Mk.TrueForAll(m => m.St != Doing.Pop && m.St != Doing.Look && m.Sink <= 0)) { Md = Mode.Calm; Mk[G].St = Doing.Guard; Gt = 10 + Rand() * 10; }
                }
                if (!Said && CamDist() < 22 && TerraMath.JsHypot(M[0][0] - CamX(), M[0][1] - CamZ()) < 9)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                }
                for (int q = 0; q < Mk.Count; q++)
                {
                    var m = Mk[q]; double up = 0; var h = M[m.Home];
                    if (m.St == Doing.Guard) { up = 1; Go(m, h[0] + .04, h[1], .25, dd); m.Lk += dd * (1.5 + Math.Sin(Tt * .5 + q)); m.H += Math.Sin(m.Lk) * dd * 1.2; }
                    else if (m.St == Doing.Dig)
                    {
                        if ((m.T -= d) <= 0) { if (Rand() < .3) { m.St = Doing.Stand; m.T = 1.2 + Rand(); } else { Pick(m); m.St = Doing.Walk; } }
                        else if (mo != 0)
                        {
                            Em += dd * 5;
                            while (Em >= 1)
                            {
                                Em--;
                                if (D.Count < ND)
                                {
                                    double c = Math.Cos(m.H), s = Math.Sin(m.H);
                                    var p = new Dirt { X = m.X + c * .07, Y = land.Underfoot(m.X, m.Z) + .02, Z = m.Z + s * .07 };
                                    p.Vx = -c * (.3 + Rand() * .3) + (Rand() - .5) * .2; p.Vy = .5 + Rand() * .4; p.Vz = -s * (.3 + Rand() * .3) + (Rand() - .5) * .2;
                                    D.Add(p);
                                }
                            }
                        }
                    }
                    else if (m.St == Doing.Stand) { up = 1; if ((m.T -= d) <= 0) { m.St = Doing.Dig; m.T = 1.5 + Rand() * 1.5; } }
                    else if (m.St == Doing.Walk) { if (Go(m, m.Tx, m.Tz, .25, dd)) { m.St = Doing.Dig; m.T = 1.5 + Rand() * 1.5; } }
                    else if (m.St == Doing.Run) { if (Go(m, h[0], h[1], .8, dd)) m.Sink = Math.Min(1, m.Sink + dd * 3.5); }
                    else if (m.St == Doing.Pop)
                    {
                        if ((m.T -= d) <= 0) { m.Sink = Math.Max(0, m.Sink - dd * 3); if (m.Sink <= 0) { m.St = Doing.Look; m.T = 1.5 + Rand(); } }
                        else m.Sink = 1;
                    }
                    else if (m.St == Doing.Look) { up = 1; if ((m.T -= d) <= 0) { Pick(m); m.St = Doing.Walk; } }
                    m.Up += (up - m.Up) * Math.Min(1, dd * 6);
                }
                foreach (var p in D) { p.Age += dd; p.Vy -= 3 * dd; p.X += p.Vx * dd; p.Y += p.Vy * dd; p.Z += p.Vz * dd; }
                D.RemoveAll(p => !(p.Age < .8 && p.Y > land.Underfoot(p.X, p.Z) - .01));
            }
            for (int k = 0; k < 2; k++) { var o = MoundAt[k]; o[0] = M[k][0]; o[1] = land.Underfoot(M[k][0], M[k][1]); o[2] = M[k][1]; o[3] = kk; }
            int n = 0, own = -1; room ??= new Berths(land, NK, .24, .11) { Seen = true };
            foreach (var m in Mk)
            {
                own++; if (m.Sink >= 1) { m.Y = -1; continue; }
                double S = SIZE * kk; var h = M[m.Home];
                double onM = Math.Max(0, 1 - TerraMath.JsHypot(m.X - h[0], m.Z - h[1]) / .21), bs = land.Underfoot(m.X, m.Z) + .05 * onM * kk - m.Sink * .3 * S;
                double lean = (1 - m.Up) * -1.2 + (m.St == Doing.Dig ? .15 * Math.Sin(Tt * 14 + n) : 0), bob = m.St == Doing.Walk || m.St == Doing.Run ? .006 * S * Math.Abs(Math.Sin(m.Wph)) : 0;
                double gx = m.X, gz = m.Z, by = room.At(own, ref gx, ref gz, Math.PI / 2 - m.H, m.Sink <= 0 && m.St != Doing.Run && m.St != Doing.Pop && onM < .5, m.St == Doing.Walk);   // step U981: beside each other
                var o = KatAt[n++]; o[0] = gx; o[1] = bs + by + bob; o[2] = gz; o[3] = -m.H; o[4] = 0; o[5] = lean; o[6] = S;
                m.Y = bs;
            }
            NShown = n; room.Part(Math.Max(0, dt));
            int nd = 0;
            foreach (var p in D) { var o = DirtAt[nd++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = kk; }
            NDirt = nd; Shown = true;
        }
    }
}
