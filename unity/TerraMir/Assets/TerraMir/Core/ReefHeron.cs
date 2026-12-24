// A reef heron in the shallows by the mudskippers (step U381), the prototype's updateRfh504 (RFH, rfhWet, rfhClear, rfhInit,
// rfhHunt, rfhTip): shown with the mudskippers (their Ok(), its own fade). Its shallows (looked for again when the mudskippers' site
// changes): the .1 grid .6–1.6 from their site standing .03–.12 under the water (at least 6); it wades only on clear straight steps
// (every .06 standing .01–.14 under). The heron (slate grey, white chin, yellow bill and legs; the neck and the head on their own
// pivots, so the neck can coil and lunge) stands with its neck up 2–4 s and wades .07 a second to another spot .2–.7 off. Every
// 6–10 s (or on Hunt()) it stirs the bottom with one foot (1.2 s): two or three little fish dart off, it aims (.4 s), strikes
// (.25 s, a splash ring) and either swallows a fish held in its bill (1.3 s; six in ten) or comes up empty (.6 s). The chronicle and
// a message on the first catch seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class ReefHeron
    {
        public const string CHRON = "rfh504";       // «На мелководье у атолла тёмно-серая рифовая цапля переступала лапой по дну, вспугнула рыбок и молниеносным ударом клюва поймала одну»
        public const string SEEN_T = "Рифовая цапля поймала рыбку";
        public const double SIZE = 2.2;             // RFH_S
        public const int NF = 4, NR = 2, RING = 0xf4fbff;   // fish and splash rings drawn; the rings' colour (at .65, see-through)
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.rfhHold)
        public Func<string, bool> ChronOnce;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)
        public event Action<string, float> Toast;

        public enum Doing { Stand, Walk, Stir, Aim, Strike, Swallow, Miss }
        public sealed class Dart { public double X, Z, H, T; }     // a little fish darting off
        public sealed class Splash { public double X, Z, T; }      // a splash ring

        // RFH
        public double K, X, Z, Y, H, T = 2, U, Ht = 7, A = 1.25, Hp, Leg, Wph, MinDep = 9, MaxDep, MaxOff, Tt;
        public readonly List<double[]> P = new List<double[]>();
        public double[] To;
        public readonly List<Dart> F = new List<Dart>();
        public readonly List<Splash> R = new List<Splash>();
        public int NP, Stirs, Strikes, Catches, Misses, Walks, Darts, Off;
        public bool Init, Said, Fish, HasKey;
        public double KeyX, KeyZ;                   // RFH.key: the mudskippers' site it was placed by
        public Doing St;
        // drawn while Shown: the body at BodyAt [x, y, z, turn about y, about z, about x, size] (Euler YZX); on it the two legs swung
        // LegA[q] about z, the neck turned NeckA about z and on it the head HeadA about z; FishHeld: a fish in the bill; NDart darting
        // fish at DartAt (as BodyAt); NRing splash rings at RingAt [x, y, z, size, squashed size in y]
        public bool Shown, FishHeld;
        public int NDart, NRing;
        public double NeckA, HeadA;
        public readonly double[] BodyAt = new double[7], LegA = new double[2];
        public readonly double[][] DartAt = new double[NF][], RingAt = new double[NR][];
        readonly LandShape land; readonly Lands lands; readonly Mudskippers mdk;

        public ReefHeron(LandShape land, Lands lands, Mudskippers mdk, int seed = 504)
        {
            this.land = land; this.lands = lands; this.mdk = mdk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NF; k++) DartAt[k] = new double[7];
            for (int k = 0; k < NR; k++) RingAt[k] = new double[5];
        }

        // rfhWet(x, z)
        public bool Wet(double x, double z)
        {
            if (!land.Inb((int)Math.Floor(x), (int)Math.Floor(z))) return false;
            double y = land.Underfoot(x, z);
            return y >= LandShape.WATER - .12 && y <= LandShape.WATER - .03;
        }

        // rfhClear(x0, z0, x1, z1): every .06 along the way standing .01–.14 under the water
        public bool Clear(double x0, double z0, double x1, double z1)
        {
            double L = TerraMath.JsHypot(x1 - x0, z1 - z0); int n = Math.Max(1, (int)Math.Ceiling(L / .06));
            for (int q = 1; q <= n; q++)
            {
                double f = (double)q / n, x = x0 + (x1 - x0) * f, z = z0 + (z1 - z0) * f;
                if (!land.Inb((int)Math.Floor(x), (int)Math.Floor(z))) return false;
                double y = land.Underfoot(x, z);
                if (y < LandShape.WATER - .14 || y > LandShape.WATER - .01) return false;
            }
            return true;
        }

        bool KeyIs() => HasKey && KeyX == mdk.X && KeyZ == mdk.Z;

        // rfhInit(): false when the shallows are too small («Мало мелководья для цапли»)
        public bool Site()
        {
            KeyX = mdk.X; KeyZ = mdk.Z; HasKey = true; P.Clear();
            for (int b = -16; b <= 16; b++)
                for (int a = -16; a <= 16; a++)
                {
                    double r = TerraMath.JsHypot(a, b) * .1;
                    if (r > 1.6 || r < .6) continue;
                    double x = mdk.X + a * .1, z = mdk.Z + b * .1;
                    if (Wet(x, z)) P.Add(new[] { x, z });
                }
            NP = P.Count;
            if (P.Count < 6) { Init = false; return false; }
            var p = P[P.Count / 2]; X = p[0]; Z = p[1]; Y = land.Underfoot(p[0], p[1]); H = Math.Atan2(mdk.Z - Z, mdk.X - X) + Math.PI;
            St = Doing.Stand; T = 2; Ht = 6 + Rand() * 4; F.Clear(); R.Clear(); Fish = false; Init = true;
            return true;
        }

        // rfhHunt() (G.rfhHunt): false with no heron («Нет цапли») or busy («Цапля занята»)
        public bool Hunt()
        {
            if (!Init) return false;
            if (St != Doing.Stand && St != Doing.Walk) return false;
            St = Doing.Stir; U = 0; Stirs++; Ht = 6 + Rand() * 4;
            return true;
        }

        // rfhTip(): the bill's tip, at full size
        double TipX() => X + Math.Cos(H) * .15 * SIZE;
        double TipZ() => Z + Math.Sin(H) * .15 * SIZE;

        // updateRfh504(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(8) || !mdk.Init) { if (Init) Init = false; K = 0; Shown = false; return; }
            if (!Init || !KeyIs()) { if (!Site()) { Shown = false; return; } }
            bool on = mdk.Ok(); K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0)) { Shown = false; return; }
            double Kk = K, S = SIZE * Kk, ta = 1.25, thp = 0, leg = 0; bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d; U += d;
                if (St == Doing.Stand)
                {
                    ta = 1.25; thp = .15 * Math.Sin(Tt * .9);
                    if ((Ht -= d) <= 0) Hunt();
                    else if ((T -= d) <= 0)
                    {
                        var C = new List<double[]>();
                        foreach (var q in P) { double dd = TerraMath.JsHypot(q[0] - X, q[1] - Z); if (dd > .2 && dd < .7 && Clear(X, Z, q[0], q[1])) C.Add(q); }
                        if (C.Count > 0) { To = C[(int)Math.Floor(Rand() * C.Count)]; St = Doing.Walk; Walks++; } else T = 1.5;
                    }
                }
                else if (St == Doing.Walk)
                {
                    ta = 1.0;
                    if ((Ht -= d) <= 0) Hunt();
                    else
                    {
                        double dx = To[0] - X, dz = To[1] - Z, L = TerraMath.JsHypot(dx, dz), dh = Math.Atan2(dz, dx) - H;
                        dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += dh * Math.Min(1, d * 4);
                        if (Math.Abs(dh) < .5)
                        {
                            double v = Math.Min(L, .07 * d), Ld = L != 0 ? L : 1; X += dx / Ld * v; Z += dz / Ld * v; Wph += v * 60;
                            if (L <= .005) { St = Doing.Stand; T = 2 + Rand() * 2; }
                        }
                    }
                }
                else if (St == Doing.Stir)
                {
                    ta = .4; thp = -.5; leg = .4 * Math.Sin(U * 18);
                    if (U >= 1.2)
                    {
                        double tx = TipX(), tz = TipZ(); int n = 2 + (int)Math.Floor(Rand() * 2);
                        for (int q = 0; q < n; q++) { double a = H + (Rand() - .5) * 2.4; F.Add(new Dart { X = tx, Z = tz, H = a, T = 0 }); }
                        Darts += n; St = Doing.Aim; U = 0;
                    }
                }
                else if (St == Doing.Aim) { ta = .4 - .3 * Math.Min(1, U / .4); thp = -.6; if (U >= .4) { St = Doing.Strike; U = 0; } }
                else if (St == Doing.Strike)
                {
                    double f = Math.Min(1, U / .25); ta = .1 - 1.05 * f; thp = -.6 - .35 * f;
                    if (U >= .25)
                    {
                        Strikes++; R.Add(new Splash { X = TipX(), Z = TipZ(), T = 0 });
                        if (near) Tone?.Invoke(700, .06, .012, "sine", -300, 0);
                        if (Rand() < .6)
                        {
                            St = Doing.Swallow; Fish = true; Catches++;
                            if (!Said && near && Kk > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                        else { St = Doing.Miss; Misses++; }
                        U = 0;
                    }
                }
                else if (St == Doing.Swallow)
                {
                    ta = 1.1; thp = .7 * Math.Min(1, U / .3);
                    if (U >= 1 && Fish) Fish = false;
                    if (U >= 1.3) { St = Doing.Stand; T = 2 + Rand(); }
                }
                else if (St == Doing.Miss) { ta = -.85 + 1.25 * Math.Min(1, U / .6); thp = -.5; if (U >= .6) { St = Doing.Stand; T = 1.5 + Rand(); } }
                if (St != Doing.Stand && St != Doing.Walk && U > 8) { St = Doing.Stand; T = 1; }
                double rate = Math.Min(1, d * (St == Doing.Strike ? 40 : 6));
                A += (ta - A) * rate; Hp += (thp - Hp) * rate; Leg = leg;
                Y = land.Underfoot(X, Z); double dep = LandShape.WATER - Y; MinDep = Math.Min(MinDep, dep); MaxDep = Math.Max(MaxDep, dep);
                if (!Wet(X, Z) && !(dep >= .01 && dep <= .14)) Off++;
                MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(X - mdk.X, Z - mdk.Z));
                foreach (var o in F) { o.T += d; o.X += Math.Cos(o.H) * .6 * d; o.Z += Math.Sin(o.H) * .6 * d; }
                F.RemoveAll(o => !(o.T < .7));
                foreach (var o in R) o.T += d;
                R.RemoveAll(o => !(o.T < .9));
            }
            bool walk = St == Doing.Walk;
            double bob = walk ? .003 * Math.Sin(Wph) : 0, wa = walk ? .35 * Math.Sin(Wph) : 0;
            Shown = true;
            BodyAt[0] = X; BodyAt[1] = Y + bob * S; BodyAt[2] = Z; BodyAt[3] = -H; BodyAt[4] = 0; BodyAt[5] = 0; BodyAt[6] = S;
            LegA[0] = Leg + wa; LegA[1] = -wa;
            NeckA = A + (walk ? .08 * Math.Sin(Wph * 2) : 0); HeadA = -NeckA + Hp;
            FishHeld = Fish;
            int nf = Fish ? 1 : 0; NDart = 0;
            foreach (var o in F)
            {
                if (nf >= NF) break;
                var m = DartAt[NDart++]; nf++;
                m[0] = o.X; m[1] = LandShape.WATER - .012; m[2] = o.Z; m[3] = -o.H; m[4] = 0; m[5] = 0; m[6] = S;
            }
            NRing = 0;
            foreach (var o in R)
            {
                if (NRing >= NR) break;
                double sc = (.05 + .25 * o.T) * Kk, th = Math.Max(.2, 1 - o.T);
                var m = RingAt[NRing++]; m[0] = o.X; m[1] = LandShape.WATER + .004; m[2] = o.Z; m[3] = sc; m[4] = sc * th;
            }
        }
    }
}
