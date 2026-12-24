// A fork-tailed drongo by the meerkats (step U378), the prototype's updateDrg501 (DRG, drgSite, drgTrick): shown with the meerkats
// (their Ok(), its own fade). Its perch (looked for again when the burrows move): 12 ways round the burrows' middle at 1, 1.2 and
// 1.4, on the meerkats' good ground, .6 from each burrow and .8 from the leopard tortoise's home; the lowest hash wins. A dead stick
// (.5 tall, a side twig) stands there and the drongo (glossy black, red eye, a long forked tail) sits on top, flicks its tail and
// looks about; every 4–8 s it sallies out after an insect (a 1.2 s loop, a snap at the far end). Every 18–28 s (or on Trick()),
// while the meerkats are calm and one is digging within 2.2, it calls (.6 s, three sharp notes), the meerkats bolt (their Alarm()),
// a grub lies where that one dug; the drongo swoops down (.8 s), picks it up (.6 s), flies back (.9 s) and eats it on the stick
// (1.5 s). The chronicle and a message on the first theft seen near. Looks only.
using System;

namespace TerraMir.Core
{
    public sealed class Drongo
    {
        public const string CHRON = "drg501";       // «У норок сурикатов на Тёплой земле сидит хитрый дронго: когда сурикат выкопал жирную личинку, дронго крикнул «опасность!», сурикаты бросились в норы, а он слетел вниз и утащил добычу»
        public const string SEEN_T = "Дронго обманул сурикатов!";
        public const double SIZE = 1.6;             // DRG_S
        static readonly double[] RS = { 1.0, 1.2, 1.4 };
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.drgHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Perch, Sally, Call, Swoop, Pick, Return, Eat }

        // DRG
        public double K, X, Z, Y, Bx, By, Bz, H, T = 20, Ts = 5, U, Gx, Gz, MaxR, Wph, Tt;
        public readonly double[] Top = new double[3], Sd = { 1, 0 };
        public double[] Fr;
        public int Grub, Tricks, Steals, Sallies, Snaps;
        public bool Init, Said, HasKey;
        public double KeyAx, KeyAz, KeyBx, KeyBz;   // DRG.key: the burrows it was placed by
        public Doing St;
        // drawn while Shown: the drongo at BirdAt [x, y, z, turn about y, about z, about x, size] (Euler YZX); NWing wings moved
        // (0, .042, WingZ[k]) and turned WingA[k] about x; the grub on the ground at GrubAt (as BirdAt) when Grub is 1, in the bill
        // ((.072, .038, 0) on the bird, turned a quarter about y, sized GrubSh / SIZE) when 2; the stick at StickAt (as BirdAt)
        public bool Shown;
        public int NWing;
        public readonly double[] BirdAt = new double[7], GrubAt = new double[7], StickAt = new double[7], WingZ = new double[2], WingA = new double[2];
        public double GrubSh;
        readonly LandShape land; readonly Lands lands; readonly Meerkats srk; readonly LeopardTortoise ltr;

        public Drongo(LandShape land, Lands lands, Meerkats srk, LeopardTortoise ltr, int seed = 501)
        {
            this.land = land; this.lands = lands; this.srk = srk; this.ltr = ltr;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        bool KeyIs() => HasKey && KeyAx == srk.M[0][0] && KeyAz == srk.M[0][1] && KeyBx == srk.M[1][0] && KeyBz == srk.M[1][1];

        // drgSite(): false when no place («Нет места для дронго»)
        public bool Site()
        {
            var Mb = srk.M; double mx = (Mb[0][0] + Mb[1][0]) / 2, mz = (Mb[0][1] + Mb[1][1]) / 2;
            KeyAx = Mb[0][0]; KeyAz = Mb[0][1]; KeyBx = Mb[1][0]; KeyBz = Mb[1][1]; HasKey = true;
            bool found = false; double bx = 0, bz = 0, bs = 1e9;
            for (int q = 0; q < 12; q++)
            {
                double a = q * .5236;
                foreach (var r in RS)
                {
                    double x = mx + Math.Cos(a) * r, z = mz + Math.Sin(a) * r;
                    if (!srk.Good(x, z) || TerraMath.JsHypot(Mb[0][0] - x, Mb[0][1] - z) < .6 || TerraMath.JsHypot(Mb[1][0] - x, Mb[1][1] - z) < .6) continue;
                    if (ltr.Init && TerraMath.JsHypot(ltr.Hx - x, ltr.Hz - z) < .8) continue;
                    double sc = TerraMath.Hash(x * 1.3, z * .7);
                    if (sc < bs) { bs = sc; bx = x; bz = z; found = true; }
                }
            }
            if (!found) { Init = false; return false; }
            X = bx; Z = bz; Y = land.Underfoot(X, Z); H = Math.Atan2(mz - Z, mx - X); St = Doing.Perch; T = 18 + Rand() * 10; Ts = 4 + Rand() * 4; Grub = 0; Init = true;
            return true;
        }

        // drgTrick() (G.drgTrick): false with no drongo («Нет дронго»), busy («Дронго занят»), the meerkats not calm («Сурикаты не
        // спокойны») or none digging within 2.2 («Никто не копает»)
        public bool Trick()
        {
            if (!Init || St != Doing.Perch || srk.Md != Meerkats.Mode.Calm) return false;
            Meerkats.Kat m = null; double md = 1e9;
            foreach (var o in srk.Mk) { if (o.St != Meerkats.Doing.Dig) continue; double dd = TerraMath.JsHypot(o.X - X, o.Z - Z); if (dd < 2.2 && dd < md) { md = dd; m = o; } }
            if (m == null) return false;
            Gx = m.X + Math.Cos(m.H) * .07; Gz = m.Z + Math.Sin(m.H) * .07; St = Doing.Call; U = 0; Tricks++; H = Math.Atan2(Gz - Z, Gx - X);
            return true;
        }

        void Blank() { Shown = false; NWing = 0; }

        // updateDrg501(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7) || !srk.Init) { if (Init) Init = false; K = 0; Blank(); return; }
            if (!Init || !KeyIs()) { if (!Site()) { Blank(); return; } }
            bool on = srk.Ok(); K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0)) { Blank(); return; }
            double Kk = K, S = SIZE * Kk; bool near = CamDist() < 22 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 9;
            Top[0] = X; Top[1] = Y + .5 * Kk; Top[2] = Z;
            if (!Hold)
            {
                Tt += d;
                if (St == Doing.Perch)
                {
                    Bx = Top[0]; By = Top[1]; Bz = Top[2]; H += Math.Sin(Tt * .7) * d * .8;
                    if ((T -= d) <= 0) { if (!Trick()) T = 3; else T = 18 + Rand() * 10; }
                    else if ((Ts -= d) <= 0) { Ts = 4 + Rand() * 4; St = Doing.Sally; U = 0; double a = Rand() * 6.283; Sd[0] = Math.Cos(a); Sd[1] = Math.Sin(a); Sallies++; }
                }
                else if (St == Doing.Sally)
                {
                    U = Math.Min(1, U + d / 1.2); double u = U, s1 = Math.Sin(Math.PI * u), s2 = Math.Sin(2 * Math.PI * u), px = -Sd[1], pz = Sd[0], ox = Bx, oz = Bz;
                    Bx = Top[0] + Sd[0] * .45 * s1 + px * .15 * s2; Bz = Top[2] + Sd[1] * .45 * s1 + pz * .15 * s2; By = Top[1] + .2 * s1; if (TerraMath.JsHypot(Bx - ox, Bz - oz) > 1e-5) H = Math.Atan2(Bz - oz, Bx - ox);
                    if (u >= .5 && u - d / 1.2 < .5) Snaps++;
                    if (u >= 1) { St = Doing.Perch; Bx = Top[0]; By = Top[1]; Bz = Top[2]; }
                }
                else if (St == Doing.Call)
                {
                    U += d;
                    if (U - d <= 0 && near) for (int q = 0; q < 3; q++) Tone?.Invoke(1800 - q * 120, .05, .03, "square", -400, q * .1);
                    if (U >= .6) { srk.Alarm(); Grub = 1; St = Doing.Swoop; U = 0; Fr = new[] { Bx, By, Bz }; }
                }
                else if (St == Doing.Swoop || St == Doing.Return)
                {
                    bool sw = St == Doing.Swoop; double dur = sw ? .8 : .9; U = Math.Min(1, U + d / dur); double u = U, e = u * u * (3 - 2 * u), ox = Bx, oz = Bz;
                    double g0, g1, g2;
                    if (sw) { g0 = Gx - Math.Cos(H) * .03; g1 = land.Underfoot(Gx, Gz); g2 = Gz - Math.Sin(H) * .03; } else { g0 = Top[0]; g1 = Top[1]; g2 = Top[2]; }
                    Bx = Fr[0] + (g0 - Fr[0]) * e; Bz = Fr[2] + (g2 - Fr[2]) * e; By = Fr[1] + (g1 - Fr[1]) * e + .12 * Math.Sin(Math.PI * u); if (TerraMath.JsHypot(Bx - ox, Bz - oz) > 1e-5) H = Math.Atan2(Bz - oz, Bx - ox);
                    if (u >= 1)
                    {
                        if (sw) { St = Doing.Pick; U = 0; H = Math.Atan2(Gz - Bz, Gx - Bx); }
                        else { St = Doing.Eat; U = 0; H = Math.Atan2(srk.M[0][1] - Z, srk.M[0][0] - X); }
                    }
                }
                else if (St == Doing.Pick)
                {
                    U += d;
                    if (U >= .35 && Grub == 1)
                    {
                        Grub = 2; Steals++;
                        if (!Said && near && Kk > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                    if (U >= .6) { St = Doing.Return; U = 0; Fr = new[] { Bx, By, Bz }; }
                }
                else if (St == Doing.Eat)
                {
                    U += d; Bx = Top[0]; By = Top[1]; Bz = Top[2];
                    if (U >= 1.5) { Grub = 0; St = Doing.Perch; Ts = 3 + Rand() * 4; }
                }
                MaxR = Math.Max(MaxR, TerraMath.JsHypot(Bx - X, Bz - Z));
            }
            bool fl = St == Doing.Sally || St == Doing.Swoop || St == Doing.Return; if (fl) Wph += d * 26;
            double pitch = St == Doing.Pick ? .7 * Math.Sin(Math.PI * Math.Min(1, U / .6)) : (St == Doing.Call ? .25 * Math.Sin(U * 30) : (St == Doing.Eat ? .15 * Math.Sin(U * 12) : 0));
            double tail = St == Doing.Perch ? .25 * Math.Max(0, Math.Sin(Tt * 3.1)) * Math.Max(0, Math.Sin(Tt * .9)) : 0;
            Shown = true;
            BirdAt[0] = Bx; BirdAt[1] = By; BirdAt[2] = Bz; BirdAt[3] = -H; BirdAt[4] = fl ? .05 : -pitch + tail * .3; BirdAt[5] = 0; BirdAt[6] = S;
            NWing = 0;
            if (fl)
            {
                double ph = .2 + .75 * Math.Sin(Wph);
                WingZ[0] = .014; WingA[0] = -ph; WingZ[1] = -.014; WingA[1] = Math.PI + ph; NWing = 2;
            }
            if (Grub == 1) { GrubAt[0] = Gx; GrubAt[1] = land.Underfoot(Gx, Gz); GrubAt[2] = Gz; GrubAt[3] = Tt * .5; GrubAt[4] = 0; GrubAt[5] = 0; GrubAt[6] = Kk; }
            else if (Grub == 2) GrubSh = St == Doing.Eat ? Math.Max(.2, 1 - U / 1.5) : 1;
            StickAt[0] = X; StickAt[1] = Y; StickAt[2] = Z; StickAt[3] = 1.1; StickAt[4] = 0; StickAt[5] = 0; StickAt[6] = Kk;
        }
    }
}
