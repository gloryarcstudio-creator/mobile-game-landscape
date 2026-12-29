// A ground pangolin at a termite mound in a warm-land forest clearing (step U336), the prototype's updatePgl459 (PGL, pglGood,
// pglFar, pglSite, pglOk, pglTo, pglBadger): every 8 s, until found or when its cell's ground went bad, the place is looked for: open
// flat ground of the warm land (as the sunbirds') away from the other scenes (as the porcupine, and 2.5 from its burrow, the agamas'
// rocks and the sunbirds' shrub), 5 or more of 8 neighbours open on the same step, no tree within 1.2 and 2–6 trees within 2.4;
// open neighbours and trees near first. The termite mound (a clay cone with spires) on the cell's middle. The pangolin walks on its
// hind legs (pitched up) .14/s to spots .8 from the mound (the path keeps .58 from its middle), digs 5–8 s (termites crawl out and
// its tongue licks them up), then sniffs about .95–1.5 out and comes back. Every 35–50 s (or on Badger()) a honey badger (black,
// a silver back) trots in from 3.2 out; within 1.3 the pangolin curls into a ball, the badger sniffs, pats the ball 3 times (it
// rolls .1 if the ground is good), gives up and leaves; 2.5 s later the pangolin unrolls. Shown while land 7 is open, the view
// under 30 and the place within 14 of it; it fades in and out. The chronicle and a message on the first give-up seen near. Looks
// and sound.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Pangolin
    {
        public const string CHRON = "pgl459";       // «В лесу Тёплой земли панголин свернулся в чешуйчатый шар, и медоед ушёл ни с чем»
        public const string SEEN_T = "Панголин свернулся в шар";
        public const double SIZE = 1.6;             // PGL_S
        public double Grown = SIZE;                // step U1119 (Core/Stature): how large it is drawn
        public const int PH3 = 100, ND = 24;        // the warm lands' first row; pglD's count
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.pglHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Walk, Dig, Sniff, Ball }
        public enum Badgering { Off, Come, Sniff, Paw, Give, Leave }
        public sealed class Badger { public bool On, Hit; public double X, Z, H, U, A, Leg; public int N; public Badgering St; }
        public sealed class Termite { public double X, Z, A, L; }

        // PGL
        public double K, Chk, X, Z, My, Px, Pz, H, T = 2, T2, Tx, Tz, Pitch = .45, Lick, Lk, BallK, Rx, Rd, Bt = 40, MaxOff, Tt;
        public int Sites, Lv, Badgers, Visits, Licks, Balls, Leaves, Paws, Rolls;
        public bool Init, Said, ToWander;           // ToWander: PGL.goal is 'wander' (else 'mound')
        public Doing St;
        public readonly Badger B = new Badger();
        public List<Termite> Ter = new List<Termite>();
        public readonly int[] Why = new int[5];     // PGL.why: land 7, open, far, neighbours, trees
        // drawn while Shown: while BodyShown the body at BodyAt [x, y, z, turn about x, about y, about z, size] (Euler XYZ) and, while
        // TongueShown, the tongue on it moved (.245, .06, 0) and stretched Lick in x; while BallShown the ball at BallAt [x, y, z,
        // roll's heading, roll, turn about y, size] (turned about (sin rd, 0, -cos rd) by the roll after the turn); the mound at
        // MoundAt [x, y, z, turn about y, size]; while BadgerShown the badger at BadgerAt [x, y, z, turn about y, 0, tilt about z,
        // size] (Euler YXZ) and its four legs moved (±.08, .09, ±.04) and swung LegZ[q] about z; NTer termites at TerAt [x, y, z, size]
        // (squashed .7 in y)
        public bool Shown, BodyShown, TongueShown, BallShown, BadgerShown;
        public int NTer;
        public readonly double[] BodyAt = new double[7], BallAt = new double[7], MoundAt = new double[5], BadgerAt = new double[7], LegZ = new double[4];
        public readonly double[][] TerAt = new double[ND][];
        public static readonly double[][] LEGS = { new[] { .08, .04, 1 }, new[] { .08, -.04, -1 }, new[] { -.08, .04, -1 }, new[] { -.08, -.04, 1 } };
        readonly LandShape land; readonly Lands lands; readonly Agamas agm; readonly Sunbirds nkt; readonly Porcupine dkb;

        public Pangolin(LandShape land, Lands lands, Agamas agm, Sunbirds nkt, Porcupine dkb, int seed = 459)
        {
            this.land = land; this.lands = lands; this.agm = agm; this.nkt = nkt; this.dkb = dkb;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < ND; k++) TerAt[k] = new double[4];
        }

        // pglGood(x, z): open ground on the mound's step
        public bool Good(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return nkt.Good(x, z) && land.Heights[land.Idx(i, j)] == Lv;
        }

        // pglFar(x, z)
        public bool Far(double x, double z)
        {
            if (!dkb.Far(x, z)) return false;
            return !(dkb.Init && TerraMath.JsHypot(x - dkb.X, z - dkb.Z) < 2.5 || agm.Init && TerraMath.JsHypot(x - agm.X, z - agm.Z) < 2.5 || nkt.Init && TerraMath.JsHypot(x - nkt.X, z - nkt.Z) < 2.5);
        }

        // pglSite()
        void Site()
        {
            Sites++;
            double[] best = null; double bs = -1e9;
            Array.Clear(Why, 0, Why.Length);
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 7) continue;
                    Why[0]++;
                    double x = i + .5, z = j + .5;
                    if (!nkt.Good(x, z)) continue;
                    Why[1]++;
                    if (!Far(x, z)) continue;
                    Why[2]++;
                    int lv = land.Heights[land.Idx(i, j)], op = 0;
                    for (int b = -1; b <= 1; b++) for (int a = -1; a <= 1; a++) if ((a != 0 || b != 0) && agm.Good(x + a, z + b) && land.Heights[land.Idx(i + a, j + b)] == lv) op++;
                    if (op < 5) continue;
                    Why[3]++;
                    if (nkt.Trees(x, z, 1.2).Count > 0) continue;
                    int nt = nkt.Trees(x, z, 2.4).Count;
                    if (nt < 2 || nt > 6) continue;
                    Why[4]++;
                    double sc = op + Math.Min(nt, 4) + .01 * TerraMath.Hash(i * 1.9, j * 3.1);
                    if (sc > bs) { bs = sc; best = new[] { x, z }; }
                }
            if (best == null) { Init = false; return; }   // «Нет места для панголина»
            X = best[0]; Z = best[1]; Lv = land.Heights[land.Idx((int)Math.Floor(X), (int)Math.Floor(Z))]; My = land.Underfoot(X, Z);
            double an = TerraMath.Hash(X * 2.1, Z * 1.7) * 6.283;
            Px = X + Math.Cos(an) * 1.1; Pz = Z + Math.Sin(an) * 1.1;
            if (!Good(Px, Pz)) { Px = X + Math.Cos(an) * .8; Pz = Z + Math.Sin(an) * .8; }
            H = an + Math.PI; St = Doing.Sniff; T = 1; BallK = 0; Rx = 0; B.On = false; B.St = Badgering.Off; Bt = 35 + Rand() * 15; Ter = new List<Termite>(); Init = true;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // pglOk

        // pglTo(kind): a spot .8 from the mound (or .95–1.5 out to wander) within reach whose path keeps off the mound
        bool To(bool wander)
        {
            double cur = Math.Atan2(Pz - Z, Px - X);
            for (int q = 0; q < 14; q++)
            {
                double a = cur + (Rand() - .5) * (wander ? 2 : 2.4), r = wander ? .95 + Rand() * .55 : .8, x = X + Math.Cos(a) * r, z = Z + Math.Sin(a) * r;
                if (!Good(x, z)) continue;
                double dx = x - Px, dz = z - Pz, L2 = dx * dx + dz * dz; if (L2 == 0) L2 = 1e-6;
                double u = Math.Max(0, Math.Min(1, ((X - Px) * dx + (Z - Pz) * dz) / L2));
                if (TerraMath.JsHypot(Px + dx * u - X, Pz + dz * u - Z) < .58) continue;
                if (TerraMath.JsHypot(dx, dz) < .15) continue;
                Tx = x; Tz = z; ToWander = wander; St = Doing.Walk;
                return true;
            }
            return false;
        }

        // pglBadger() (G.pglBadger): false when there is no pangolin, the badger is already here or it has no way in
        public bool Badge()
        {
            if (!Init) return false;                // «Нет панголина»
            if (B.On) return false;                 // «Медоед уже здесь»
            double a0 = TerraMath.Hash(X * 1.7, Z * 2.3) * 6.283, a = double.NaN;
            for (int q = 0; q < 12 && double.IsNaN(a); q++)
            {
                double th = a0 + q * .5236; bool ok = true;
                foreach (double r in new[] { .6, 1.2, 1.9, 2.6, 3.2 })
                {
                    double x = Px + Math.Cos(th) * r, z = Pz + Math.Sin(th) * r;
                    if (!agm.Good(x, z) || TerraMath.JsHypot(x - X, z - Z) < .7) ok = false;
                }
                if (ok) a = th;
            }
            if (double.IsNaN(a)) return false;      // «Медоеду не подойти»
            B.On = true; B.X = Px + Math.Cos(a) * 3.2; B.Z = Pz + Math.Sin(a) * 3.2; B.A = a; B.St = Badgering.Come; B.U = 0; B.N = 0; B.Hit = false; B.H = a + Math.PI; Badgers++;
            return true;
        }

        double Turn(double th, double r, double d)
        {
            double dh = th - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += dh * Math.Min(1, d * r);
            return Math.Abs(dh);
        }

        // the badger's step toward (tx, tz) at sp; true when there
        bool Trot(double tx, double tz, double sp, double d)
        {
            double dx = tx - B.X, dz = tz - B.Z, L = TerraMath.JsHypot(dx, dz);
            if (L < .01) return true;
            double v = Math.Min(L, sp * d); B.X += dx / L * v; B.Z += dz / L * v;
            double dh = Math.Atan2(dz, dx) - B.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); B.H += dh * Math.Min(1, d * 6); B.Leg += v * 26;
            return false;
        }

        void Face(double th, double d) { double dh = th - B.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); B.H += dh * Math.Min(1, d * 6); }

        void Blank() { Shown = BodyShown = TongueShown = BallShown = BadgerShown = false; NTer = 0; }

        // updatePgl459(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Blank(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || !nkt.Good(X, Z)) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Blank(); return; }
            double S = Grown * K;
            bool near = CamDist() < 22 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 9;
            if (!Hold)
            {
                Tt += d;
                if (B.On)
                {
                    double bd = TerraMath.JsHypot(Px - B.X, Pz - B.Z);
                    if (B.St == Badgering.Come)
                    {
                        if (Trot(Px + Math.Cos(B.A) * .42, Pz + Math.Sin(B.A) * .42, .55, d)) { B.St = Badgering.Sniff; B.U = 0; if (near) Tone?.Invoke(140, .22, .03, "sawtooth", -40, 0); }
                    }
                    else if (B.St == Badgering.Sniff)
                    {
                        B.U += d; B.X = Px + Math.Cos(B.A) * .42; B.Z = Pz + Math.Sin(B.A) * .42; Face(B.A + Math.PI, d);
                        if (B.U > 2) { B.St = Badgering.Paw; B.U = 0; B.N = 0; B.Hit = false; }
                    }
                    else if (B.St == Badgering.Paw)
                    {
                        B.U += d; double f = Math.Sin(Math.Min(1, B.U / .7) * Math.PI);
                        B.X = Px + Math.Cos(B.A) * (.42 - .1 * f); B.Z = Pz + Math.Sin(B.A) * (.42 - .1 * f); Face(B.A + Math.PI, d);
                        if (B.U >= .35 && !B.Hit)
                        {
                            B.Hit = true; Paws++;
                            double nx = Px - Math.Cos(B.A) * .1, nz = Pz - Math.Sin(B.A) * .1;
                            if (BallK > .9 && Good(nx, nz) && TerraMath.JsHypot(nx - X, nz - Z) > .7) { Px = nx; Pz = nz; Rd = B.A + Math.PI; Rx += .1 / (.085 * Grown); Rolls++; }
                            if (near) Tone?.Invoke(320, .05, .02, "triangle", -80, 0);
                        }
                        if (B.U >= .7) { B.N++; B.U = 0; B.Hit = false; if (B.N >= 3) { B.St = Badgering.Give; B.U = 0; } }
                    }
                    else if (B.St == Badgering.Give)
                    {
                        B.U += d; Face(B.A, d);
                        if (B.U > 1.2)
                        {
                            B.St = Badgering.Leave; Leaves++;
                            if (!Said && near && K > .5 && BallK > .9) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                    }
                    else if (B.St == Badgering.Leave)
                    {
                        if (Trot(Px + Math.Cos(B.A) * 3.4, Pz + Math.Sin(B.A) * 3.4, .7, d)) { B.On = false; B.St = Badgering.Off; Bt = 35 + Rand() * 15; }
                    }
                    if (B.St != Badgering.Leave && B.St != Badgering.Off && bd < 1.3 && St != Doing.Ball) { St = Doing.Ball; T2 = 0; Lick = 0; Ter.Clear(); Balls++; }
                }
                else if (St != Doing.Ball && (Bt -= d) <= 0) { if (!Badge()) Bt = 10; }
                if (St == Doing.Ball)
                {
                    Lick = 0;
                    if (B.On && B.St != Badgering.Leave) { BallK = Math.Min(1, BallK + d * 2.5); T2 = 0; }
                    else if ((T2 += d) < 2.5) BallK = Math.Min(1, BallK + d * 2.5);
                    else { BallK = Math.Max(0, BallK - d * 1.5); if (BallK == 0) { St = Doing.Sniff; T = 1.5; } }
                }
                else
                {
                    BallK = 0;
                    if (St == Doing.Walk)
                    {
                        Pitch += (.45 - Pitch) * Math.Min(1, d * 4);
                        double dx = Tx - Px, dz = Tz - Pz, L = TerraMath.JsHypot(dx, dz);
                        if (L < .02)
                        {
                            if (!ToWander) { St = Doing.Dig; T = 5 + Rand() * 3; Lk = .6; }
                            else { St = Doing.Sniff; T = 1.5 + Rand() * 1.5; }
                        }
                        else if (Turn(Math.Atan2(dz, dx), 4, d) < .6) { double v = Math.Min(L, .14 * d); Px += dx / L * v; Pz += dz / L * v; }
                    }
                    else if (St == Doing.Dig)
                    {
                        Pitch += (-.15 - Pitch) * Math.Min(1, d * 4); Turn(Math.Atan2(Z - Pz, X - Px), 4, d); T -= d;
                        double sx = Px + Math.Cos(H) * .36 * Grown / 1.6, sz = Pz + Math.Sin(H) * .36 * Grown / 1.6;
                        if (Ter.Count < 18 && Rand() < d * 9)
                        {
                            double a = Rand() * 6.283, r = Rand() * .14;
                            var p = new Termite { X = sx + Math.Cos(a) * r, Z = sz + Math.Sin(a) * r, A = Rand() * 6.283 };
                            p.L = 2 + Rand() * 2; Ter.Add(p);
                        }
                        if ((Lk -= d) <= 0)
                        {
                            Lk = .9; Licks++;
                            Ter = Ter.OrderBy(p => TerraMath.JsHypot(p.X - sx, p.Z - sz)).ToList();
                            Ter.RemoveRange(0, Math.Min(2, Ter.Count));
                            if (near) Tone?.Invoke(1500, .03, .006, "sine", 300, 0);
                        }
                        Lick = Lk > .55 ? Math.Sin((.9 - Lk) / .35 * Math.PI) : 0;
                        if (T <= 0)
                        {
                            Visits++; Lick = 0;
                            if (!To(Rand() < .55) && !To(true)) { St = Doing.Sniff; T = 1; }
                        }
                    }
                    else
                    {
                        Pitch += (.1 - Pitch) * Math.Min(1, d * 3); Lick = 0; T -= d;
                        if (T <= 0 && !To(false) && !To(true)) T = 1;
                    }
                }
                foreach (var p in Ter) { p.L -= d; p.A += (Rand() - .5) * d * 8; p.X += Math.Cos(p.A) * .05 * d; p.Z += Math.Sin(p.A) * .05 * d; }
                Ter.RemoveAll(p => !(p.L > 0));
                if (St != Doing.Dig) Ter.RemoveAll(p => !((p.L -= d * 2) > 0));
                MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(Px - X, Pz - Z));
            }
            double py = land.Underfoot(Px, Pz), bl = BallK, wob = St == Doing.Walk ? .012 * Math.Abs(Math.Sin(Tt * 9)) : 0, dig = St == Doing.Dig ? .04 * Math.Sin(Tt * 14) : 0;
            Shown = true;
            BodyShown = bl < .55; TongueShown = false;
            if (BodyShown)
            {
                double bs = S * (1 - .5 * bl);
                BodyAt[0] = Px; BodyAt[1] = py + wob; BodyAt[2] = Pz; BodyAt[3] = .05 * Math.Sin(Tt * 9) * (St == Doing.Walk ? 1 : 0); BodyAt[4] = -H;
                BodyAt[5] = Pitch + dig - 1.1 * bl; BodyAt[6] = bs;
                TongueShown = Lick > .02;
            }
            BallShown = bl > .35;
            if (BallShown)
            {
                double rs = S * (.55 + .45 * bl);
                BallAt[0] = Px; BallAt[1] = py + .085 * rs; BallAt[2] = Pz; BallAt[3] = Rd; BallAt[4] = Rx; BallAt[5] = -H; BallAt[6] = rs;
            }
            MoundAt[0] = X; MoundAt[1] = My - .02; MoundAt[2] = Z; MoundAt[3] = TerraMath.Hash(X, Z) * 6.283; MoundAt[4] = S;
            BadgerShown = B.On;
            if (B.On)
            {
                double by = land.Underfoot(B.X, B.Z), gait = Math.Sin(B.Leg), nod = B.St == Badgering.Sniff ? .15 * Math.Sin(Tt * 7) : B.St == Badgering.Paw ? -.12 : 0;
                BadgerAt[0] = B.X; BadgerAt[1] = by; BadgerAt[2] = B.Z; BadgerAt[3] = -B.H; BadgerAt[4] = 0; BadgerAt[5] = -nod; BadgerAt[6] = S;
                for (int q = 0; q < 4; q++) LegZ[q] = B.St == Badgering.Paw && q == 0 ? -1.1 * Math.Sin(Math.Min(1, B.U / .7) * Math.PI) : .45 * gait * LEGS[q][2];
            }
            int n = 0;
            foreach (var p in Ter)
            {
                if (n >= ND) break;
                double f = K * Math.Min(1, p.L * 2); var o = TerAt[n++];
                o[0] = p.X; o[1] = Math.Max(land.Underfoot(p.X, p.Z), My + .06 * Math.Max(0, 1 - TerraMath.JsHypot(p.X - X, p.Z - Z) / .6)) + .008; o[2] = p.Z; o[3] = f;
            }
            NTer = n;
        }
    }
}
