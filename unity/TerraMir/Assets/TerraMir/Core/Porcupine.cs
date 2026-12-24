// A crested porcupine in a forest clearing on the warm land (step U334), the prototype's updateDkb457 (DKB, dkbGood, dkbFar,
// dkbSite, dkbOk, dkbThreat, dkbPuff): every 8 s, until found or when its cell's ground went bad, the place is looked for: open flat
// ground of the warm land (as the sunbirds'), 2 from the other warm-land scenes (the agamas' list and the fish eagle's tree), 2 from
// the spring, 4 from the lake and 1.5 from the fiery brook, 2.5 from the agamas' rocks and the sunbirds' shrub, 4 or more of 8
// neighbours open, no tree within 1.2 and 2–5 trees within 2.2 (a clearing in the forest); open neighbours and trees near first.
// The burrow (an earth mound with a dark hole) .3 from the middle. The porcupine forages: walks .12/s to open spots on its step
// within 1.1 of the burrow and digs 2–4 s (head down, dirt puffs). Every 30–45 s (or on Threat()) a jackal trots in from 3 out to
// .65; the porcupine turns its back, raises its quills and rattles them, the jackal circles, lunges, the porcupine backs into it,
// the jackal yelps, leaps back and runs off; the quills go down after 2 s and one may drop by the burrow (up to 5 kept). Shown
// while land 7 is open, the view under 30 and the place within 14 of it; it fades in and out. The chronicle and a message on the
// first chase-off seen near. Looks and sound.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Porcupine
    {
        public const string CHRON = "dkb457";       // «В лесу Тёплой земли дикобраз поднял иглы, затрещал ими и прогнал шакала»
        public const string SEEN_T = "Дикобраз прогнал шакала";
        public const double SIZE = 1.6;             // DKB_S
        public const int PH3 = 100, ND = 16;        // the warm lands' first row; dkbD's count
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.dkbHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Walk, Dig, Calm, Guard }
        public enum Jackal { Off, Come, Circle, Lunge, Yelp, Flee }
        public sealed class Jack { public bool On; public double X, Z, H, T, A, U, Leg; public Jackal St; }
        public sealed class Puff { public double X, Y, Z, Vx, Vy, Vz, L = .8; }

        // DKB
        public double K, Chk, X, Z, Nx, Nz, Ny, Na, Px, Pz, H, T = 3, Tx, Tz, Raise, Digging, Shake, Back, T2, Jt = 35, MaxOff, Tt;
        public int Sites, Lv, Threats, Rattles, Flees, Digs;
        public bool Init, Said;
        public Doing St;
        public readonly Jack J = new Jack();
        public List<double[]> Drops = new List<double[]>();   // dropped quills [x, z, turn]
        public List<Puff> Puffs = new List<Puff>();
        public readonly int[] Why = new int[6];     // DKB.why: land 7, open, far, not near, neighbours, trees
        // drawn while Shown: the body at BodyAt [x, y, z, turn about x, about y, about z, size] (Euler XYZ); the quills on it, moved
        // (.05, .1, 0), turned QuillX about x, stretched (1 + .25 Raise, 1 + 1.3 Raise, 1 + .9 Raise) and moved back; the burrow at
        // BurrowAt [x, y, z, turn about y, size]; while JackalShown the jackal at JackalAt [x, y, z, turn about y, 0, tilt about z,
        // size] (Euler YXZ) and its four legs moved (±.09, .15, ±.035) and swung .45 Gait about z; NDust puffs and dropped quills at
        // DustAt [x, y, z, turn about y, size x, y, z]
        public bool Shown, JackalShown;
        public int NDust;
        public double QuillX, Gait;
        public readonly double[] BodyAt = new double[7], BurrowAt = new double[5], JackalAt = new double[7];
        public readonly double[][] DustAt = new double[ND][];
        public static readonly double[][] LEGS = { new[] { .09, .035, 1 }, new[] { .09, -.035, -1 }, new[] { -.09, .035, -1 }, new[] { -.09, -.035, 1 } };
        readonly LandShape land; readonly Lands lands; readonly Agamas agm; readonly Sunbirds nkt; readonly FishEagle orl; readonly WarmSpring spring; readonly FieryBrook lvr;

        public Porcupine(LandShape land, Lands lands, Agamas agm, Sunbirds nkt, FishEagle orl, WarmSpring spring, FieryBrook lvr, int seed = 457)
        {
            this.land = land; this.lands = lands; this.agm = agm; this.nkt = nkt; this.orl = orl; this.spring = spring; this.lvr = lvr;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < ND; k++) DustAt[k] = new double[7];
        }

        // dkbGood(x, z): open ground on the porcupine's step
        public bool Good(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return nkt.Good(x, z) && land.Heights[land.Idx(i, j)] == Lv;
        }

        // dkbFar(x, z)
        public bool Far(double x, double z)
        {
            var P = agm.Pts();
            if (orl.Init && orl.C >= 0) { var tr = orl.TrunkAt(orl.C); P.Add(new[] { tr[0], tr[1] }); }
            foreach (var p in P) if (TerraMath.JsHypot(x - p[0], z - p[1]) < 2) return false;
            double tx = spring.C != null ? spring.C[0] : 36.5, tz = spring.C != null ? spring.C[1] : 115.5;
            if (TerraMath.JsHypot(x - tx, z - tz) < 2 || TerraMath.JsHypot(x - Elephants.LX, z - Elephants.LZ) < 4) return false;
            foreach (var p in lvr.Pts) if (TerraMath.JsHypot(x - p[0], z - p[1]) < 1.5) return false;
            return true;
        }

        // dkbSite()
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
                    if (agm.Init && TerraMath.JsHypot(x - agm.X, z - agm.Z) < 2.5 || nkt.Init && TerraMath.JsHypot(x - nkt.X, z - nkt.Z) < 2.5) continue;
                    Why[3]++;
                    int op = 0;
                    for (int b = -1; b <= 1; b++) for (int a = -1; a <= 1; a++) if ((a != 0 || b != 0) && agm.Good(x + a, z + b)) op++;
                    if (op < 4) continue;
                    Why[4]++;
                    if (nkt.Trees(x, z, 1.2).Count > 0) continue;
                    int nt = nkt.Trees(x, z, 2.2).Count;
                    if (nt < 2 || nt > 5) continue;
                    Why[5]++;
                    double sc = op + Math.Min(nt, 4) + .01 * TerraMath.Hash(i * 2.7, j * 1.3);
                    if (sc > bs) { bs = sc; best = new[] { x, z }; }
                }
            if (best == null) { Init = false; return; }   // «Нет места для дикобраза»
            X = best[0]; Z = best[1]; Lv = land.Heights[land.Idx((int)Math.Floor(X), (int)Math.Floor(Z))];
            double an = TerraMath.Hash(X * 1.3, Z * 2.9) * 6.283;
            Nx = X + Math.Cos(an) * .3; Nz = Z + Math.Sin(an) * .3; Ny = land.Underfoot(Nx, Nz); Na = an;
            Px = X - Math.Cos(an) * .2; Pz = Z - Math.Sin(an) * .2; H = an; St = Doing.Walk; Tx = Px; Tz = Pz; Raise = 0;
            J.On = false; J.St = Jackal.Off; Jt = 30 + Rand() * 15; Drops = new List<double[]>(); Init = true;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // dkbOk

        // dkbThreat() (G.dkbThreat): false when there is no porcupine, the jackal is already here or it has no way in
        public bool Threat()
        {
            if (!Init) return false;                // «Нет дикобраза»
            if (J.On) return false;                 // «Шакал уже здесь»
            double a0 = TerraMath.Hash(X * 2, Z) * 6.283, a = double.NaN;
            for (int q = 0; q < 12 && double.IsNaN(a); q++)
            {
                double th = a0 + q * .5236; bool ok = true;
                foreach (double r in new[] { .8, 1.6, 2.4, 3 }) if (!agm.Good(Px + Math.Cos(th) * r, Pz + Math.Sin(th) * r)) ok = false;
                if (ok) a = th;
            }
            if (double.IsNaN(a)) return false;      // «Шакалу не подойти»
            J.On = true; J.X = Px + Math.Cos(a) * 3; J.Z = Pz + Math.Sin(a) * 3; J.A = a; J.St = Jackal.Come; J.T = 0; J.U = 0; J.H = a + Math.PI; Threats++;
            return true;
        }

        // dkbPuff(x, z, n)
        void Dust(double x, double z, int n)
        {
            for (int q = 0; q < n; q++)
            {
                double a = Rand() * 6.283;
                var p = new Puff { X = x, Y = land.Underfoot(x, z) + .02, Z = z, Vx = Math.Cos(a) * .15 };
                p.Vy = .25 + Rand() * .2; p.Vz = Math.Sin(a) * .15;
                Puffs.Add(p);
            }
        }

        // the turn toward th at rate r; the angle left
        double Turn(double th, double r, double d)
        {
            double dh = th - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += dh * Math.Min(1, d * r);
            return Math.Abs(dh);
        }

        // the jackal's step toward (tx, tz) at sp; true when there
        bool Trot(double tx, double tz, double sp, double d)
        {
            double dx = tx - J.X, dz = tz - J.Z, L = TerraMath.JsHypot(dx, dz);
            if (L < .01) return true;
            double v = Math.Min(L, sp * d); J.X += dx / L * v; J.Z += dz / L * v;
            double dh = Math.Atan2(dz, dx) - J.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); J.H += dh * Math.Min(1, d * 6); J.Leg += v * 28;
            return false;
        }

        void Blank() { Shown = JackalShown = false; NDust = 0; }

        // updateDkb457(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Blank(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || !nkt.Good(X, Z)) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Blank(); return; }
            double S = SIZE * K;
            bool near = CamDist() < 22 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 9;
            if (!Hold)
            {
                Tt += d; Shake = Math.Max(0, Shake - d);
                if (J.On)
                {
                    double jd = TerraMath.JsHypot(Px - J.X, Pz - J.Z); J.T += d;
                    if (J.St == Jackal.Come) { if (Trot(Px + Math.Cos(J.A) * .65, Pz + Math.Sin(J.A) * .65, .5, d)) { J.St = Jackal.Circle; J.U = 0; } }
                    else if (J.St == Jackal.Circle)
                    {
                        J.U += d; double ca = J.A + .5 * Math.Sin(J.U * 1.2);
                        Trot(Px + Math.Cos(ca) * .65, Pz + Math.Sin(ca) * .65, .35, d);
                        if (J.U > 3.2) { J.St = Jackal.Lunge; J.U = 0; }
                    }
                    else if (J.St == Jackal.Lunge)
                    {
                        J.U += d; double f = J.U < .3 ? J.U / .3 : Math.Max(0, 1 - (J.U - .3) / .3);
                        J.X = Px + Math.Cos(J.A) * (.65 - .2 * f); J.Z = Pz + Math.Sin(J.A) * (.65 - .2 * f);
                        double dh = (J.A + Math.PI) - J.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); J.H += dh * Math.Min(1, d * 8);
                        if (J.U >= .3 && Back == 0) Back = .01;
                        if (J.U >= .6) { J.St = Jackal.Yelp; J.U = 0; if (near) Tone?.Invoke(900, .18, .02, "triangle", 500, 0); }
                    }
                    else if (J.St == Jackal.Yelp)
                    {
                        J.U += d; J.X += Math.Cos(J.A) * d * 1.2; J.Z += Math.Sin(J.A) * d * 1.2;
                        if (J.U >= .4)
                        {
                            J.St = Jackal.Flee; Flees++;
                            if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                    }
                    else if (J.St == Jackal.Flee)
                    {
                        if (Trot(Px + Math.Cos(J.A) * 3.2, Pz + Math.Sin(J.A) * 3.2, 1.4, d)) { J.On = false; J.St = Jackal.Off; Jt = 30 + Rand() * 15; }
                    }
                    if (J.St != Jackal.Off && J.St != Jackal.Flee && jd < 1.5) { if (St != Doing.Guard) { St = Doing.Guard; T = 0; } }
                }
                else if ((Jt -= d) <= 0) { Jt = 30 + Rand() * 15; Threat(); }
                if (St == Doing.Guard)
                {
                    T += d; double ja = Math.Atan2(J.Z - Pz, J.X - Px); Turn(ja + Math.PI, 4, d); Raise = Math.Min(1, Raise + d * 3); Digging = 0;
                    if (J.On && (J.St == Jackal.Circle || J.St == Jackal.Lunge) && Raise > .9 && Math.Sin(Tt * 2.5) > .6 && Shake <= 0)
                    {
                        Shake = .6; Rattles++;
                        if (near) for (int q = 0; q < 6; q++) { double hz = 1800 + Rand() * 900; Tone?.Invoke(hz, .025, .007, "square", -300, q * .07); }   // drawn with or without sound
                    }
                    if (Back > 0)
                    {
                        Back += d; double bf = Math.Sin(Math.Min(1, Back / .5) * Math.PI) * .15 * d * 4;
                        Px += Math.Cos(ja) * bf * .5; Pz += Math.Sin(ja) * bf * .5;
                        if (Back > .5) Back = 0;
                    }
                    if (!J.On || J.St == Jackal.Flee)
                    {
                        if ((T2 = T2 + d) > 2)
                        {
                            St = Doing.Calm; T = 0; T2 = 0;
                            if (Rand() < .6 && Drops.Count < 5)
                            {
                                double a = Rand() * 6.283;
                                Drops.Add(new[] { Nx + Math.Cos(a) * (.25 + Rand() * .25), Nz + Math.Sin(a) * (.25 + Rand() * .25), Rand() * 6.283 });
                            }
                        }
                    }
                }
                else
                {
                    Raise = Math.Max(0, Raise - d * 1.2); Back = 0;
                    if (St == Doing.Calm || St == Doing.Dig)
                    {
                        T -= d;
                        if (St == Doing.Dig) { Digging = 1; if (Rand() < d * 4) Dust(Px + Math.Cos(H) * .12 * S / SIZE, Pz + Math.Sin(H) * .12 * S / SIZE, 2); }
                        else Digging = 0;
                        if (T <= 0)
                        {
                            if (St == Doing.Dig) Digs++;
                            double[] to = null;
                            for (int q = 0; q < 10 && to == null; q++)
                            {
                                double a = Rand() * 6.283, r = .25 + Rand() * .85, x = Nx + Math.Cos(a) * r, z = Nz + Math.Sin(a) * r;
                                if (Good(x, z) && TerraMath.JsHypot(x - Nx, z - Nz) > .2) to = new[] { x, z };
                            }
                            if (to != null) { Tx = to[0]; Tz = to[1]; St = Doing.Walk; } else T = 2;
                        }
                    }
                    else if (St == Doing.Walk)
                    {
                        Digging = 0;
                        double dx = Tx - Px, dz = Tz - Pz, L = TerraMath.JsHypot(dx, dz);
                        if (L < .02) { St = Rand() < .65 ? Doing.Dig : Doing.Calm; T = 2 + Rand() * 2; }
                        else if (Turn(Math.Atan2(dz, dx), 4, d) < .6) { double v = Math.Min(L, .12 * d); Px += dx / L * v; Pz += dz / L * v; }
                    }
                }
                foreach (var p in Puffs) { p.L -= d; p.X += p.Vx * d; p.Y += p.Vy * d; p.Z += p.Vz * d; p.Vy -= 1.2 * d; }
                Puffs.RemoveAll(p => !(p.L > 0));
                if (Puffs.Count > 14) Puffs.RemoveRange(0, Puffs.Count - 14);
                MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(Px - Nx, Pz - Nz));
            }
            double py = land.Underfoot(Px, Pz), sh = Shake > 0 ? .12 * Math.Sin(Tt * 60) : 0, wob = St == Doing.Walk ? .06 * Math.Sin(Tt * 14) : 0;
            Shown = true;
            BodyAt[0] = Px; BodyAt[1] = py; BodyAt[2] = Pz; BodyAt[3] = sh * .3; BodyAt[4] = -H;
            BodyAt[5] = -(Digging != 0 ? .18 + .06 * Math.Sin(Tt * 12) : 0) + wob * .3; BodyAt[6] = S;
            QuillX = sh;
            BurrowAt[0] = Nx; BurrowAt[1] = Ny - .01; BurrowAt[2] = Nz; BurrowAt[3] = -Na; BurrowAt[4] = S / SIZE * 1.4;
            JackalShown = J.On;
            if (J.On)
            {
                double jy = land.Underfoot(J.X, J.Z);
                JackalAt[0] = J.X; JackalAt[1] = jy + (J.St == Jackal.Yelp ? .12 * Math.Sin(Math.Min(1, J.U / .4) * Math.PI) : 0); JackalAt[2] = J.Z;
                JackalAt[3] = -J.H; JackalAt[4] = 0; JackalAt[5] = J.St == Jackal.Lunge ? -.15 : 0; JackalAt[6] = S;
                Gait = Math.Sin(J.Leg);
            }
            int n = 0;
            foreach (var p in Puffs)
            {
                if (n >= ND) break;
                double f = K * Math.Min(1, p.L * 1.6); var o = DustAt[n++];
                o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = 0; o[4] = f; o[5] = f; o[6] = f;
            }
            foreach (var q in Drops)
            {
                if (n >= ND) break;
                var o = DustAt[n++];
                o[0] = q[0]; o[1] = land.Underfoot(q[0], q[1]) + .006; o[2] = q[1]; o[3] = q[2]; o[4] = K * 2.6; o[5] = K * .2; o[6] = K * .2;
            }
            NDust = n;
        }
    }
}
