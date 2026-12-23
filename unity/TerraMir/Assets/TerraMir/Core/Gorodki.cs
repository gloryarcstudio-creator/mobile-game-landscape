// Gorodki (step U63), the prototype's gorGet, gorThrow, gorHit, gorUp, gorFolk and updateGorodki without their sound. A
// resident (one at a time, 15..21 s, not late in the evening; the rain comes with the weather) stands at the line with
// the bat, swings and throws it at the «town» of five skittles; the bat flies .5 s and knocks some of them flying (at
// least one), then lies where it fell. A round is 6.4 s: the throw, a little jump of joy when all are out, the walk to
// the town, setting the skittles up again one by one and picking up the bat, the walk back. Near the end of the visit
// (or once it is evening) the player stops at a round's start; a town left untidy is tidied first by the next one. All
// skittles out is told once (chronOnce gor1), and later near the camera now and then. The place is in Core/Folk.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Gorodki : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const string ALL_TOAST = "Житель играет в городки: все рюхи выбиты!", PLAY_TOAST = "Житель играет в городки";
        public const double GOR_CYC = 6.4;
        public static readonly double[][] GOR_SK = { new[] { 0, -.28 }, new[] { -.065, -.28 }, new[] { .065, -.28 }, new[] { 0, -.215 }, new[] { 0, -.345 } };

        // a skittle on the town's decoration: standing (St 0), flying (1) or lying (2)
        public sealed class Skittle { public double X, Z, Y = .0375, Vx, Vy, Vz, Rx, Ry, Wx; public int St; }
        // the bat: lying by the line (0), in the hand (1), flying (2), lying where it fell (3)
        public sealed class Bat { public int St; public double X = -.1, Y = .021, Z = .42, Ry = .3, T, X1, Z1 = -.2; }
        public sealed class Town { public readonly Skittle[] Sk = new Skittle[5]; public readonly Bat Bat = new Bat(); public bool On, All; public Folk.Person Hand; }

        public readonly Dictionary<int, Town> GorS = new Dictionary<int, Town>();
        public int Throws, Knock, Clean;
        public Func<int, bool> NearCam;                  // nearCam(c)
        public event Action<string, float> Toast;
        readonly Folk folk; readonly Lands lands; readonly Random rnd;

        public Gorodki(Folk folk, Lands lands, int seed = 37)
        {
            this.folk = folk; this.lands = lands; rnd = new Random(seed);
            folk.GorFolk = GorFolk; folk.GorDirty = Dirty;
        }

        double R() => rnd.NextDouble();
        bool Near(int c) => NearCam != null && NearCam(c);

        // gorGet(c)
        public Town Get(int c)
        {
            if (!GorS.TryGetValue(c, out var S))
            {
                S = new Town();
                for (int k = 0; k < 5; k++) S.Sk[k] = new Skittle { X = GOR_SK[k][0], Z = GOR_SK[k][1] };
                GorS[c] = S;
            }
            return S;
        }

        // a town left untidy: a skittle not standing, or the bat not picked up
        public bool Dirty(int c)
        {
            var S = Get(c);
            foreach (var q in S.Sk) if (q.St != 0) return true;
            return S.Bat.St == 3;
        }

        // gorThrow(c, S)
        void Throw(int c, Town S)
        {
            var B = S.Bat; B.St = 2; B.T = 0; B.X1 = (R() - .5) * .08; B.Z1 = -.21; Throws++; if (Near(c)) this.Beep(300, .18, .008, "triangle", 520);
        }

        // gorHit(c, S): each standing skittle flies off with odds .72 (the last one surely if none has), the bat lies down
        void Hit(int c, Town S)
        {
            var B = S.Bat; var up = new List<Skittle>();
            foreach (var q in S.Sk) if (q.St == 0) up.Add(q);
            int n = 0;
            for (int k = 0; k < up.Count; k++)
            {
                var q = up[k];
                if (R() < .72 || n == 0 && k == up.Count - 1)
                {
                    n++; q.St = 1;
                    double dx = q.X - B.X1, dz = q.Z - (B.Z1 + .07), d = Math.Sqrt(dx * dx + dz * dz), sp = .5 + R() * .5;
                    if (d == 0) d = .01;
                    q.Vx = dx / d * sp * .6 + (R() - .5) * .3; q.Vz = dz / d * sp * .6 - .2 - R() * .45; q.Vy = .7 + R() * .6;
                    q.Wx = (R() < .5 ? -1 : 1) * (7 + R() * 6); q.Ry = R() * 6.283;
                }
            }
            B.St = 3; B.X = Math.Max(-.4, Math.Min(.4, B.X1 + (R() - .5) * .24)); B.Z = Math.Max(-.47, B.Z1 - .12 - R() * .12); B.Y = .021; B.Ry = R() * 6.283;
            Knock += n;
            S.All = true; foreach (var q in S.Sk) if (q.St == 0) S.All = false;
            if (Near(c)) { this.Beep(620, .06, .03, "square", 260); this.Beep(480, .05, .02, "square", 200, .05); if (n > 2) this.Beep(380, .05, .015, "square", 180, .1); }
            if (S.All)
            {
                Clean++;
                if (folk.ChronOnce("gor1") || Near(c) && R() < .35) Toast?.Invoke(ALL_TOAST, 3.2f);
            }
            else if (Near(c) && R() < .08) Toast?.Invoke(PLAY_TOAST, 2.6f);
        }

        // gorUp(c, q, k): the skittle set up again at its place
        static void SetUp(Skittle q, int k)
        {
            q.St = 0; q.X = GOR_SK[k][0]; q.Z = GOR_SK[k][1]; q.Y = .0375; q.Rx = 0; q.Ry = 0; q.Vx = q.Vy = q.Vz = 0;
        }

        // gorFolk(f, dt, t): the round
        public void GorFolk(Folk.Person f, double dt, double t)
        {
            int c = f.RestC; var S = Get(c); var B = S.Bat; double r = folk.DecRot(c);
            S.On = true; S.Hand = f; f.GT += dt;
            double v = f.GT % GOR_CYC; int cyc = (int)Math.Floor(f.GT / GOR_CYC);
            f.SitY = 0; f.RotX = 0; f.Gw = 0;
            if (v < 1.15)   // at the line, the bat taken up and swung back
            {
                folk.BanLocal(c, 0, .42, out f.X, out f.Z); f.Rot = r + Math.PI;
                if (v < .3 && (f.Wait < 1.5 || !folk.GorOk()) && !f.GStop) { f.GStop = true; f.Wait = Math.Min(f.Wait, 1); }
                if (f.GStop) return;
                if (B.St == 0) B.St = 1;
                if (B.St != 1) { f.GT += 2.5 - v; return; }   // the town is untidy: to it first
                f.Gw = v > .45 ? Math.Min(1, (v - .45) / .5) : 0; f.RotX = -.14 * f.Gw; f.Wait = Math.Max(f.Wait, 5.6 - v);
                return;
            }
            if (v < 1.7)    // the throw
            {
                if (f.Gc != cyc && B.St == 1) { f.Gc = cyc; Throw(c, S); }
                folk.BanLocal(c, 0, .42, out f.X, out f.Z); f.Rot = r + Math.PI; f.RotX = .22 * Math.Max(0, 1 - (v - 1.15) * 2.5); f.Wait = Math.Max(f.Wait, 5 - v);
                return;
            }
            if (v < 2.5)    // watching; a jump of joy when all are out
            {
                folk.BanLocal(c, 0, .42, out f.X, out f.Z); f.Rot = r + Math.PI;
                if (S.All) f.SitY = Math.Abs(Math.Sin((v - 1.7) * 9)) * .06;
                f.Wait = Math.Max(f.Wait, 4.6 - v);
                return;
            }
            if (v < 3.5)    // to the town
            {
                double e = v - 2.5; folk.BanLocal(c, 0, .42 - .46 * e, out f.X, out f.Z); f.Rot = r + Math.PI;
                f.SitY = Math.Abs(Math.Sin(t * 10 + f.Ph)) * .02; f.Wait = Math.Max(f.Wait, 3);
                return;
            }
            if (v < 5)      // setting the skittles up, picking up the bat
            {
                folk.BanLocal(c, 0, -.04, out f.X, out f.Z); f.Rot = r + Math.PI; f.RotX = .42;
                if (v > 3.6 && (B.St == 3 || B.St == 0)) B.St = 1;
                for (int k = 0; k < 5; k++) if (S.Sk[k].St != 0 && v > 3.75 + k * .22) { SetUp(S.Sk[k], k); if (Near(c)) this.Beep(880 + k * 60, .04, .005, "triangle"); }
                S.All = false; f.Wait = Math.Max(f.Wait, 1.6);
                return;
            }
            if (v < 6.05)   // back to the line
            {
                double e = (v - 5) / 1.05; folk.BanLocal(c, 0, -.04 + .46 * e, out f.X, out f.Z); f.Rot = r;
                f.SitY = Math.Abs(Math.Sin(t * 10 + f.Ph)) * .02; f.Wait = Math.Max(f.Wait, .8);
                return;
            }
            folk.BanLocal(c, 0, .42, out f.X, out f.Z); f.Rot = r + Math.PI;
        }

        // the flying bat (updateGorodki): from the hand to where it strikes, a little arc, turning over
        public static void BatAt(Bat B, out double x, out double y, out double z, out double yaw)
        {
            double e = Math.Min(1, B.T / .5);
            x = .07 + (B.X1 - .07) * e; y = .3 + (.06 - .3) * e + Math.Sin(Math.PI * e) * .12; z = .36 + (B.Z1 - .36) * e; yaw = B.T * 22;
        }

        // updateGorodki: a bat no one holds is laid down by the line; the bat flies and strikes; the skittles fly and fall
        public void Update(double dt)
        {
            foreach (int c in folk.CellsOf(Folk.T_GORODKI))
            {
                if (lands.Hidden(c)) continue;
                var S = Get(c); var B = S.Bat;
                if (!S.On) { S.Hand = null; if (B.St == 1) { B.St = 0; B.X = -.1; B.Z = .42; B.Y = .021; B.Ry = .3; } }
                S.On = false;
                if (B.St == 2) { B.T += dt; if (B.T / .5 >= 1) Hit(c, S); }
                foreach (var q in S.Sk)
                {
                    if (q.St != 1) continue;
                    q.Vy -= 3.2 * dt; q.X += q.Vx * dt; q.Z += q.Vz * dt; q.Y += q.Vy * dt; q.Rx += q.Wx * dt;
                    if (Math.Abs(q.X) > .46) { q.X = Math.Sign(q.X) * .46; q.Vx = 0; }
                    if (q.Z < -.48) { q.Z = -.48; q.Vz = 0; }
                    if (q.Z > .3) { q.Z = .3; q.Vz = 0; }
                    if (q.Y <= .021 && q.Vy < 0) { q.Y = .021; q.St = 2; q.Rx = Math.PI / 2; }
                }
            }
        }
    }
}
