// A Nile monitor at the mongooses' termite mound (step U386), the prototype's updateVrn509 (VRN, vrnPath, vrnInit, vrnCome, vrnGo):
// shown with the mongooses (their Ok(), its own fade). Its spots (found again when the mound changes): for each gap between the
// mound's three holes (the mongooses' turn + 1.05 + k 2.1, then .25 either side) a dig spot .68 from the mound's middle and a
// basking spot 1.9, 1.6 or 2.2 out on the same line, both on the mongooses' good ground with the straight way between them good
// too; the first that works. It basks there (flat, flicking its tongue, turning its head) 25–40 s, then (or on Come()) waddles
// .16 a second to the dig spot, its body and tail swaying; within 1.2 of the mound, if the mongooses are foraging, they take alarm
// and hide. At the spot it scratches at the mound (its front legs, flying dirt) until the mongooses peep out again (or 2 s once
// they forage, or 8 s), rears up and hisses with a tail lash (.9 s) and waddles back to bask. The chronicle and a message on the
// first dig seen near, the hiss heard near. Looks and sound.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class NileMonitor
    {
        public const string CHRON = "vrn509";       // «К термитнику карликовых мангустов приполз нильский варан и стал разрывать его лапами — вараны откладывают яйца в термитники; мангусты попрятались в норки, а когда выглянули, варан зашипел и уполз»
        public const string SEEN_T = "Варан роет термитник мангустов";
        public const double SIZE = 1.3;             // VRN_S
        public const int ND = 16;                   // the most dirt flying
        // the legs' places on the body (x, z) and which way each swings as it walks
        public static readonly double[][] LEGS = { new[] { .085, .055 }, new[] { .085, -.055 }, new[] { -.085, .055 }, new[] { -.085, -.055 } };
        static readonly double[] SWING = { 1, -1, -1, 1 };
        static readonly double[] DJ = { 0, .25, -.25 }, RS = { 1.9, 1.6, 2.2 };
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.vrnHold holds the mongooses too)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, slide, delay)

        public enum Doing { Bask, Go, Dig, Hiss, Back }
        public sealed class Clod { public double X, Y, Z, Vx, Vy, Vz; }

        // VRN
        public double K, X, Z, Y, H, T = 30, U, Wph, Tg, MinMound = 9, MaxGap, Tt;
        public int Visits, Alarms, Digs, Hisses, Backs, Off;
        public bool Init, Said, Alarmed, Seen, HasKey;
        public double KeyX, KeyZ;                   // VRN.key: the mound it was placed by
        public double[] B, D;                       // where it basks and where it digs
        public Doing St;
        public List<Clod> D2 = new List<Clod>();
        // its pose kept from the last frame it moved (VRN.low, lift, hp, hy, ty, dig)
        public double Low, Lift, Hp, Hy, Ty;
        public bool Dug;
        // drawn while Shown: the body at BodyAt [x, y, z, turn about y, about z, about x, size] (Euler YZX); on it the head at
        // (.13, .06, 0) turned HeadY about y, then HeadZ about z; the tongue (while TongueShown) on the head at (.15, -.006, 0)
        // stretched TongueS along x; the tail at (-.13, .045, 0) turned TailY about y; the legs at (LEGS[q][0], .05, LEGS[q][1]) turned
        // LegAt[q][0] about y, then LegAt[q][1] about x; NDirt clods at DirtAt [x, y, z, size]
        public bool Shown, TongueShown;
        public double HeadY, HeadZ, TongueS, TailY;
        public int NDirt;
        public readonly double[] BodyAt = new double[7];
        public readonly double[][] LegAt = new double[4][];
        public readonly double[][] DirtAt = new double[ND][];
        readonly LandShape land; readonly Lands lands; readonly Mongooses mg;

        public NileMonitor(LandShape land, Lands lands, Mongooses mg, int seed = 509)
        {
            this.land = land; this.lands = lands; this.mg = mg;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < 4; q++) LegAt[q] = new double[2];
            for (int k = 0; k < ND; k++) DirtAt[k] = new double[4];
        }

        // vrnPath(x0, z0, x1, z1): the straight way on the mongooses' good ground, every .1
        bool Path(double x0, double z0, double x1, double z1)
        {
            double L = TerraMath.JsHypot(x1 - x0, z1 - z0); int n = Math.Max(1, (int)Math.Ceiling(L / .1));
            for (int q = 0; q <= n; q++) { double f = (double)q / n; if (!mg.Good(x0 + (x1 - x0) * f, z0 + (z1 - z0) * f)) return false; }
            return true;
        }

        // vrnInit(): false when there is no place («Нет места для варана»)
        bool Site()
        {
            KeyX = mg.X; KeyZ = mg.Z; HasKey = true; Init = false;
            for (int k = 0; k < 3; k++)
                foreach (var dj in DJ)
                {
                    double a = mg.H + 1.05 + k * 2.1 + dj, dx = Math.Cos(a), dz = Math.Sin(a);
                    var d = new[] { mg.X + dx * .68, mg.Z + dz * .68 };
                    if (!mg.Good(d[0], d[1])) continue;
                    foreach (var r in RS)
                    {
                        var b = new[] { mg.X + dx * r, mg.Z + dz * r };
                        if (!mg.Good(b[0], b[1]) || !Path(b[0], b[1], d[0], d[1])) continue;
                        B = b; D = d; X = b[0]; Z = b[1]; Y = land.Underfoot(b[0], b[1]); H = a + Math.PI + .4; St = Doing.Bask; T = 25 + Rand() * 15; D2 = new List<Clod>(); Init = true;
                        return true;
                    }
                }
            return false;
        }

        // vrnCome() (G.vrnCome): false when there is no monitor («Нет варана») or it is not basking («Варан уже идёт»)
        public bool Come()
        {
            if (!Init) return false;
            if (St != Doing.Bask) return false;
            St = Doing.Go; U = 0; Visits++; Alarmed = false;
            return true;
        }

        // vrnGo(tx, tz, d): turn toward the spot and waddle there once facing it; true when it was already there
        bool Walk(double tx, double tz, double d)
        {
            double dx = tx - X, dz = tz - Z, L = TerraMath.JsHypot(dx, dz), dh = Math.Atan2(dz, dx) - H;
            dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += dh * Math.Min(1, d * 2.5);
            if (Math.Abs(dh) < .6)
            {
                double v = Math.Min(L, .16 * d);
                if (L > 1e-6) { X += dx / L * v; Z += dz / L * v; }
                Wph += v * 38;
            }
            else Wph += d * 3;
            return L <= .01;
        }

        bool Peeking()
        {
            foreach (var a in mg.A) if (a.St == Mongooses.Doing.Peek) return true;
            return false;
        }

        // updateVrn509(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7) || !mg.Init) { if (Init) Init = false; K = 0; Shown = false; return; }
            if (!HasKey || KeyX != mg.X || KeyZ != mg.Z) { if (!Site()) { Shown = false; return; } }
            if (!Init) { Shown = false; return; }
            bool on = mg.Ok(); K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0)) { Shown = false; return; }
            double Kk = K, S = SIZE * Kk;
            bool near = CamDist() < 24 && TerraMath.JsHypot(mg.X - CamX(), mg.Z - CamZ()) < 10;
            double hp = 0, hy = 0, ty = 0, lift = 0, low = 0; bool dig = false;
            if (!Hold)
            {
                Tt += d; U += d;
                if (Tg > 0) Tg -= d; else if (Rand() < d * (St == Doing.Bask ? .35 : .8)) Tg = .45;
                if (St == Doing.Bask)
                {
                    low = 1; hy = .35 * Math.Sin(Tt * .4); ty = .15 * Math.Sin(Tt * .3);
                    if ((T -= d) <= 0) Come();
                }
                else if (St == Doing.Go)
                {
                    ty = -.45 * Math.Sin(Wph);
                    if (!Alarmed && TerraMath.JsHypot(X - mg.X, Z - mg.Z) < 1.2) { Alarmed = true; if (mg.St == Mongooses.Phase.Forage && mg.Alarm()) Alarms++; }
                    if (Walk(D[0], D[1], d))
                    {
                        St = Doing.Dig; U = 0; Digs++; Seen = false;
                        if (!Said && near && Kk > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                }
                else if (St == Doing.Dig)
                {
                    dig = true; hp = -.25;
                    double a = Math.Atan2(mg.Z - Z, mg.X - X), dh = a - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += dh * Math.Min(1, d * 3); ty = .2 * Math.Sin(Tt * 2);
                    if (Rand() < d * 12 && D2.Count < ND)
                    {
                        double b = H + Math.PI + (Rand() - .5) * 1.2, hx = X + Math.Cos(H) * .2 * S, hz = Z + Math.Sin(H) * .2 * S;
                        D2.Add(new Clod { X = hx, Y = land.Underfoot(hx, hz) + .03, Z = hz, Vx = Math.Cos(b) * .5, Vy = .6 + Rand() * .4, Vz = Math.Sin(b) * .5 });
                    }
                    if (mg.St == Mongooses.Phase.Emerge && Peeking()) Seen = true;
                    if (Seen || mg.St == Mongooses.Phase.Forage && U > 2 || U > 8)
                    {
                        St = Doing.Hiss; U = 0; Hisses++;
                        if (near) Tone?.Invoke(180, .5, .02, "sawtooth", -40, 0);
                    }
                }
                else if (St == Doing.Hiss)
                {
                    lift = Math.Sin(Math.PI * Math.Min(1, U / .9)); hp = .35 * lift; ty = .75 * Math.Sin(U * 16); Tg = .3;
                    if (U >= .9) { St = Doing.Back; U = 0; }
                }
                else
                {
                    ty = -.45 * Math.Sin(Wph);
                    if (Walk(B[0], B[1], d)) { St = Doing.Bask; T = 25 + Rand() * 15; Backs++; }
                }
                Y = land.Underfoot(X, Z); MinMound = Math.Min(MinMound, TerraMath.JsHypot(X - mg.X, Z - mg.Z));
                if (!mg.Good(X, Z)) Off++;
                foreach (var p in D2) { p.Vy -= 3 * d; p.X += p.Vx * d; p.Y += p.Vy * d; p.Z += p.Vz * d; }
                D2.RemoveAll(p => !(p.Y > land.Underfoot(p.X, p.Z)));
                Low = low; Lift = lift; Hp = hp; Hy = hy; Ty = ty; Dug = dig;
            }
            bool moving = St == Doing.Go || St == Doing.Back;
            double sway = moving ? .16 * Math.Sin(Wph) : 0, by = -.012 * Low + .02 * Lift;
            Shown = true;
            BodyAt[0] = X; BodyAt[1] = Y + by * S; BodyAt[2] = Z; BodyAt[3] = -(H + sway); BodyAt[4] = .12 * Lift; BodyAt[5] = 0; BodyAt[6] = S;
            HeadY = -Hy + sway * 1.2; HeadZ = Hp;
            TongueShown = Tg > 0; TongueS = 1 + .4 * Math.Sin(Tt * 30);
            TailY = -Ty - sway * 1.5;
            for (int q = 0; q < 4; q++)
            {
                var L = LEGS[q];
                double sp = (Low != 0 ? 1.0 : .55) * (L[1] > 0 ? 1 : -1), sw = moving ? SWING[q] * .55 * Math.Sin(Wph) : 0;
                if (Dug && L[0] > 0) sw = .8 * Math.Sin(Tt * 14 + (L[1] > 0 ? 0 : Math.PI));
                LegAt[q][0] = sw; LegAt[q][1] = sp;
            }
            NDirt = 0;
            foreach (var p in D2) { var o = DirtAt[NDirt++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = Kk; }
            if (!Hold && St != Doing.Hiss) MaxGap = Math.Max(MaxGap, Math.Abs(Y - land.Underfoot(X, Z)));
        }
    }
}
