// A caracal by the guineafowl (step U373), the prototype's updateKrk497 (KRK, krkHide, krkHunt, krkTurn): shown with the
// guineafowl (its own fade on their Ok()). The hide (looked for again when the flock's place changes): 16 ways round the flock's
// middle at 1, 1.2 and 1.4 on the agamas' good ground within .5 in height of the middle, the way to the middle good all along (6
// points); 1.2 out first. The cat (tawny, a pale belly, a white muzzle, black ear tufts) lies low in the grass 18–26 s, then (or on
// Hunt(), only while the flock pecks) creeps .1 a second toward the nearest bird until .42 from it (at most 3.5 s), crouches .45 s
// while the flock bursts away (their Run()), and leaps (.7 s, .45 high) at a fluttering bird; it misses, sits looking after them
// 1.5 s, washes a paw 3 s and walks back (.25 a second) to its hide. The chronicle and a message on the first leap seen near. Looks
// only.
using System;

namespace TerraMir.Core
{
    public sealed class Caracal
    {
        public const string CHRON = "krk497";       // «У стайки цесарок на склоне Дымной горы в траве затаился каракал — рыжая кошка с чёрными кисточками на ушах. Он подкрался, и когда птицы бросились врассыпную, высоко подпрыгнул за взлетевшей цесаркой, но промахнулся»
        public const string SEEN_T = "Каракал прыгнул за цесаркой!";
        public const double SIZE = 1.6;             // KRK_S
        public double Grown = SIZE;                // step U1119 (Core/Stature): how large it is drawn
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.krkHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Hide, Stalk, Crouch, Leap, Sit, Groom, Back }

        // KRK
        public double K, Hx, Hz, Hh, X, Z, Y, H, T = 20, U, MaxUp, MinBird = 9, Tt, KeyX, KeyZ;
        public int Tq = -1, Hunts, Leaps, Grooms, Off;
        public bool Init, Said, Keyed;              // Keyed: KRK.key holds the flock's place
        public Doing St;
        public double[] Fr, To;
        // drawn while Shown: the cat at BodyAt [x, y, z, turn about y, about z, about x, size] (Euler YZX)
        public bool Shown;
        public readonly double[] BodyAt = new double[7];
        readonly LandShape land; readonly Lands lands; readonly Guineafowl csr; readonly Agamas agm;

        public Caracal(LandShape land, Lands lands, Guineafowl csr, Agamas agm, int seed = 497)
        {
            this.land = land; this.lands = lands; this.csr = csr; this.agm = agm;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // krkHide(): the hide round the flock
        public bool Place()
        {
            double yc = land.Underfoot(csr.X, csr.Z); double[] best = null; double bs = 1e9;
            for (int q = 0; q < 16; q++)
            {
                double a = q * .3927;
                foreach (var r in new[] { 1.0, 1.2, 1.4 })
                {
                    double x = csr.X + Math.Cos(a) * r, z = csr.Z + Math.Sin(a) * r;
                    if (!agm.Good(x, z) || Math.Abs(land.Underfoot(x, z) - yc) > .5) continue;
                    bool ok = true;
                    for (int k = 1; k <= 6 && ok; k++) { double f = k / 7.0; if (!agm.Good(x + (csr.X - x) * f, z + (csr.Z - z) * f)) ok = false; }
                    if (!ok) continue;
                    double sc = Math.Abs(r - 1.2) + .3 * TerraMath.Hash(q * 1.3, r * 2.7);
                    if (sc < bs) { bs = sc; best = new[] { x, z, a + Math.PI }; }
                }
            }
            if (best == null) { Init = false; return false; }   // «Нет укрытия для каракала»
            Hx = best[0]; Hz = best[1]; Hh = best[2]; X = Hx; Z = Hz; H = Hh; Y = land.Underfoot(X, Z); St = Doing.Hide; T = 18 + Rand() * 8; Init = true;
            KeyX = csr.X; KeyZ = csr.Z; Keyed = true;
            return true;
        }

        // krkHunt() (G.krkHunt): false with no caracal («Нет каракала»), with the cat busy («Каракал занят») or with the flock already
        // running («Цесарки уже бегут»)
        public bool Hunt()
        {
            if (!Init || St != Doing.Hide || csr.Running) return false;
            int tq = -1; double bd = 1e9;
            foreach (var b in csr.B) { double dd = TerraMath.JsHypot(b.X - X, b.Z - Z); if (dd < bd) { bd = dd; tq = b.Q; } }
            Tq = tq; St = Doing.Stalk; U = 0; Hunts++;
            return true;
        }

        // krkTurn(th, d, r)
        void Turn(double th, double d, double r) { double dh = th - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += dh * Math.Min(1, d * r); }

        // the flock bursts away when the cat gives itself away (csrRun while they peck)
        void Spring() { St = Doing.Crouch; U = 0; if (!csr.Running) csr.Run(); }

        // updateKrk497(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7) || !csr.Init) { if (Init) Init = false; K = 0; Shown = false; return; }
            if (!Init || !Keyed || KeyX != csr.X || KeyZ != csr.Z) { if (!Place()) { Shown = false; return; } }
            bool on = csr.Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0)) { Shown = false; return; }
            double Kk = K, S = Grown * Kk;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            double low = 0, pitch = 0;
            if (!Hold)
            {
                Tt += d;
                if (St == Doing.Hide) { Turn(Math.Atan2(csr.Z - Z, csr.X - X), d, 2); if ((T -= d) <= 0) { if (!Hunt()) T = 2; } }
                else if (St == Doing.Stalk)
                {
                    U += d; var A = csr.B[Tq]; double dx = A.X - X, dz = A.Z - Z, L = TerraMath.JsHypot(dx, dz); Turn(Math.Atan2(dz, dx), d, 4); MinBird = Math.Min(MinBird, L);
                    if (L <= .42 || U >= 3.5 || csr.Running) Spring();
                    else { double v = .1 * d, nx = X + dx / L * v, nz = Z + dz / L * v; if (agm.Good(nx, nz)) { X = nx; Z = nz; } else Spring(); }
                }
                else if (St == Doing.Crouch)
                {
                    U += d;
                    if (U >= .45)
                    {
                        Guineafowl.Bird T0 = null; foreach (var b in csr.B) if (b.Fl) { T0 = b; break; }
                        if (T0 == null) T0 = csr.B[Math.Max(0, Tq)];
                        double tx = T0.X + Math.Cos(T0.H) * .15, tz = T0.Z + Math.Sin(T0.H) * .15, dx = tx - X, dz = tz - Z, L = TerraMath.JsHypot(dx, dz);
                        if (L > .7) { tx = X + dx / L * .7; tz = Z + dz / L * .7; }
                        if (!agm.Good(tx, tz)) { tx = X + dx / Math.Max(L, .01) * .2; tz = Z + dz / Math.Max(L, .01) * .2; if (!agm.Good(tx, tz)) { tx = X; tz = Z; } }
                        Fr = new[] { X, Y, Z }; To = new[] { tx, land.Underfoot(tx, tz), tz }; H = Math.Atan2(tz - Z, tx - X); St = Doing.Leap; U = 0; Leaps++;
                        if (!Said && near && Kk > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                }
                else if (St == Doing.Leap)
                {
                    U = Math.Min(1, U + d / .7); double g = U;
                    X = Fr[0] + (To[0] - Fr[0]) * g; Z = Fr[2] + (To[2] - Fr[2]) * g; double up = .45 * 4 * g * (1 - g); Y = Fr[1] + (To[1] - Fr[1]) * g + up; MaxUp = Math.Max(MaxUp, up);
                    if (g >= 1) { X = To[0]; Z = To[2]; Y = To[1]; St = Doing.Sit; U = 0; }
                }
                else if (St == Doing.Sit) { U += d; Turn(csr.A, d, 2); if (U >= 1.5) { St = Doing.Groom; U = 0; Grooms++; } }
                else if (St == Doing.Groom) { U += d; if (U >= 3) St = Doing.Back; }
                else if (St == Doing.Back)
                {
                    double dx = Hx - X, dz = Hz - Z, L = TerraMath.JsHypot(dx, dz); Turn(Math.Atan2(dz, dx), d, 4); double v = .25 * d;
                    if (L <= v) { X = Hx; Z = Hz; St = Doing.Hide; T = 18 + Rand() * 8; } else { X += dx / L * v; Z += dz / L * v; }
                }
                if (St != Doing.Leap) { Y = land.Underfoot(X, Z); if (!agm.Good(X, Z)) Off++; }
            }
            if (St == Doing.Hide) low = .05;
            else if (St == Doing.Stalk) low = .045;
            else if (St == Doing.Crouch) { low = .06; pitch = .04 * Math.Sin(U * 40); }
            else if (St == Doing.Leap) pitch = .6 - 1.1 * U;
            else if (St == Doing.Sit || St == Doing.Groom) { low = .02; pitch = .35 + (St == Doing.Groom ? .08 * Math.Sin(Tt * 7) : 0); }
            Shown = true;
            BodyAt[0] = X; BodyAt[1] = Y - low * S; BodyAt[2] = Z; BodyAt[3] = -H; BodyAt[4] = pitch; BodyAt[5] = 0; BodyAt[6] = S;
        }
    }
}
