// Two bat-eared foxes at the aardvark's burrow (step U382), the prototype's updateOtc505 (OTC, otcInit, otcWake, otcGo, otcFace):
// shown with the aardvark (its Ok(), their own fade). Rest spots (looked for again when the burrow changes): the aardvark's good
// ground .4–.65 out to either side of the hole (angles 1.1–2.2 from its heading). In the day (the aardvark in or going home) they
// lie there, ears twitching; every 15–25 s (or on Wake()) one gets up (.8 s), trots to a forage point, listens with its head cocked
// (1.5 s), pounces (.4 s), snaps up a beetle (1 s) and goes back to lie. While the aardvark is out foraging (dusk) both trot after
// it (.45 a second) to spots .48 behind it to either side; while it digs or licks they snap up the termites in its dirt, otherwise
// they stand and watch it. The chronicle and a message on the first pounce or snap seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BatEaredFoxes
    {
        public const string CHRON = "otc505";       // «У норы трубкозуба живут ушастые лисицы: огромными ушами они слышат жуков под землёй и прыгают на них, а в сумерках ходят за трубкозубом и подбирают термитов из разрытого муравейника»
        public const string SEEN_T = "Ушастые лисицы охотятся";
        public const double SIZE = 1.6;             // OTC_S
        public double Grown = SIZE;                // step U1119 (Core/Stature): how large it is drawn
        public const int N = 2;
        static readonly double[] ANG = { 1.6, 1.3, 1.9, 1.1, 2.2 }, RAD = { .5, .45, .58, .65, .4 };
        static readonly double[][] LEGS = { new[] { .065, .035, 1 }, new[] { .065, -.035, -1 }, new[] { -.065, .035, -1 }, new[] { -.065, -.035, 1 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.otcHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Lie, Up, Walk, Listen, Pounce, Bite, Back, Trot, Snap, Watch }
        public sealed class Animal
        {
            public int I; public Doing St; public double X, Z, Y, H, T, U, Tx, Tz, Hp = -.25, Hr, Hy, Wph, Et, Tw, Drop = 1, Hop, Px, Pz;
        }

        // OTC
        public double K, Wt = 18, Tt, MaxGap, MaxFar, MinSep = 9;
        public int Snaps, Pounces, Follows, Rests, Wakes;
        public bool Init, Said, HasKey;
        public double KeyX, KeyZ;                   // OTC.key: the burrow they were placed by
        public readonly List<double[]> R = new List<double[]>();   // the rest spots [x, z]
        public readonly List<Animal> A = new List<Animal>();
        // drawn while Shown: NFox foxes at BodyAt [x, y, z, turn about y, about z, about x, size] (Euler YZX), each head on its body
        // turned HeadAt [about y, about z, about x] in that order at (.085, .135, 0); NLeg legs on fox LegOf[k] at LegAt [x, z, turn about
        // z] (y .08)
        public bool Shown;
        public int NFox, NLeg;
        public readonly double[][] BodyAt = new double[N][], HeadAt = new double[N][], LegAt = new double[4 * N][];
        public readonly int[] LegOf = new int[4 * N];
        readonly LandShape land; readonly Lands lands; readonly Aardvark ory;

        public BatEaredFoxes(LandShape land, Lands lands, Aardvark ory, int seed = 505)
        {
            this.land = land; this.lands = lands; this.ory = ory;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { BodyAt[k] = new double[7]; HeadAt[k] = new double[3]; }
            for (int k = 0; k < 4 * N; k++) LegAt[k] = new double[3];
        }

        bool KeyIs() => HasKey && KeyX == ory.X && KeyZ == ory.Z;

        // otcInit()
        public void Site()
        {
            KeyX = ory.X; KeyZ = ory.Z; HasKey = true; R.Clear();
            foreach (double sd in new[] { 1.0, -1.0 })
            {
                double[] got = null;
                foreach (var a in ANG)
                {
                    foreach (var r in RAD)
                    {
                        double x = ory.X + Math.Cos(ory.H + sd * a) * r, z = ory.Z + Math.Sin(ory.H + sd * a) * r;
                        if (ory.Good(x, z)) { got = new[] { x, z }; break; }
                    }
                    if (got != null) break;
                }
                if (got == null) got = R.Count < ory.F.Count ? (double[])ory.F[R.Count].Clone() : new[] { ory.X + sd * .5, ory.Z };
                R.Add(got);
            }
            A.Clear();
            for (int i = 0; i < R.Count; i++)
            {
                var p = R[i];
                A.Add(new Animal { I = i, X = p[0], Z = p[1], H = ory.H + (i != 0 ? -1 : 1) * .9, St = Doing.Lie, T = 0, U = 0, Tx = p[0], Tz = p[1], Hp = -.25, Hr = 0, Hy = 0, Wph = i * 1.7, Et = 1 + i,
                    Drop = 1, Y = land.Underfoot(p[0], p[1]) });
            }
            Wt = 15 + Rand() * 10; Init = true;
        }

        // otcWake() (G.otcWake): false with no foxes («Нет лисиц») or none lying («Лисицы не спят»)
        public bool Wake()
        {
            if (!Init) return false;
            var L = A.FindAll(f => f.St == Doing.Lie);
            if (L.Count == 0) return false;
            var o = L[(int)Math.Floor(Rand() * L.Count)]; o.St = Doing.Up; o.U = 0; Wakes++; Wt = 15 + Rand() * 10;
            return true;
        }

        // otcGo(f, x, z, d, v): true when there (or arriving this step)
        static bool Go(Animal f, double x, double z, double d, double v)
        {
            double dx = x - f.X, dz = z - f.Z, L = TerraMath.JsHypot(dx, dz);
            if (L < .005) return true;
            double dh = Math.Atan2(dz, dx) - f.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); f.H += dh * Math.Min(1, d * 6);
            if (Math.Abs(dh) < 1.2) { double s = Math.Min(L, v * d); f.X += dx / L * s; f.Z += dz / L * s; f.Wph += s * 45; }
            return L <= v * d;
        }

        // otcFace(f, x, z, d)
        static void Face(Animal f, double x, double z, double d)
        {
            double dh = Math.Atan2(z - f.Z, x - f.X) - f.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); f.H += dh * Math.Min(1, d * 3);
        }

        void Seen(bool near, double Kk)
        {
            if (!Said && near && Kk > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
        }

        // updateOtc505(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7) || !ory.Init) { if (Init) Init = false; K = 0; Shown = false; return; }
            if (!Init || !KeyIs()) Site();
            bool on = ory.Ok(); K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0)) { Shown = false; return; }
            double Kk = K, S = Grown * Kk;
            bool near = CamDist() < 24 && TerraMath.JsHypot(ory.X - CamX(), ory.Z - CamZ()) < 10;
            var os = ory.St;
            bool dusk = os == Aardvark.Doing.Out || os == Aardvark.Doing.Sniff || os == Aardvark.Doing.Walk || os == Aardvark.Doing.Dig || os == Aardvark.Doing.Lick,
                feed = os == Aardvark.Doing.Dig || os == Aardvark.Doing.Lick;
            if (!Hold)
            {
                Tt += d;
                if (!dusk && (Wt -= d) <= 0) { if (!Wake()) Wt = 4; }
                foreach (var f in A)
                {
                    var Rp = R[f.I]; double thp = 0, thr = 0, thy = 0, drop = 0; f.U += d;
                    bool follow = f.St == Doing.Trot || f.St == Doing.Snap || f.St == Doing.Watch;
                    if (dusk && !follow) { if (f.St == Doing.Lie) { f.St = Doing.Up; f.U = 0; } else if (f.St != Doing.Up) { f.St = Doing.Trot; Follows++; } }
                    if (!dusk && (f.St == Doing.Trot || f.St == Doing.Snap || f.St == Doing.Watch)) f.St = Doing.Back;
                    if (f.St == Doing.Lie)
                    {
                        drop = 1; thp = -.3; f.Et -= d;
                        if (f.Et <= 0) { f.Et = 1.5 + Rand() * 3; f.Tw = .25; }
                        if (f.Tw > 0) { f.Tw -= d; thr = .25 * Math.Sin(f.Tw * 40); }
                        Face(f, ory.X + Math.Cos(ory.H) * .5, ory.Z + Math.Sin(ory.H) * .5, d * .2);
                    }
                    else if (f.St == Doing.Up)
                    {
                        drop = Math.Max(0, 1 - f.U / .8); thp = -.1;
                        if (f.U >= .8)
                        {
                            f.U = 0;
                            if (dusk) { f.St = Doing.Trot; Follows++; }
                            else
                            {
                                double[] p;
                                if (ory.F.Count > 0) p = ory.F[(int)Math.Floor(Rand() * ory.F.Count)]; else { Rand(); p = Rp; }
                                f.Tx = p[0]; f.Tz = p[1]; f.St = Doing.Walk;
                            }
                        }
                    }
                    else if (f.St == Doing.Walk) { thp = -.05; if (Go(f, f.Tx, f.Tz, d, .3)) { f.St = Doing.Listen; f.U = 0; } }
                    else if (f.St == Doing.Listen)
                    {
                        thp = -.45; thr = .3 * Math.Sin(Math.Min(1, f.U / .4) * Math.PI / 2) * (f.I != 0 ? -1 : 1); thy = .2 * Math.Sin(f.U * 2);
                        if (f.U >= 1.5) { f.St = Doing.Pounce; f.U = 0; f.Px = f.X; f.Pz = f.Z; }
                    }
                    else if (f.St == Doing.Pounce)
                    {
                        double e = Math.Min(1, f.U / .4), nx = f.Px + Math.Cos(f.H) * .25 * e, nz = f.Pz + Math.Sin(f.H) * .25 * e;
                        if (ory.Good(nx, nz) || e < .05) { f.X = nx; f.Z = nz; }
                        f.Hop = .07 * Math.Sin(Math.PI * e); thp = -.3 - .3 * e;
                        if (e >= 1) { f.Hop = 0; f.St = Doing.Bite; f.U = 0; Pounces++; Seen(near, Kk); }
                    }
                    else if (f.St == Doing.Bite) { thp = -.6 + .25 * Math.Max(0, Math.Sin(f.U * 22)); if (f.U >= 1) f.St = Doing.Back; }
                    else if (f.St == Doing.Back) { thp = -.05; if (Go(f, Rp[0], Rp[1], d, .3)) { f.St = Doing.Lie; f.U = 0; Rests++; } }
                    else
                    {
                        double sd = f.I != 0 ? -1 : 1, ba = ory.Ah + Math.PI + sd * .75, tx = ory.Ax + Math.Cos(ba) * .48, tz = ory.Az + Math.Sin(ba) * .48;
                        if (!ory.Good(tx, tz)) { tx = ory.Ax + Math.Cos(ba) * .36; tz = ory.Az + Math.Sin(ba) * .36; if (!ory.Good(tx, tz)) { tx = f.X; tz = f.Z; } }
                        double L = TerraMath.JsHypot(tx - f.X, tz - f.Z);
                        if (f.St == Doing.Trot) { thp = 0; if (L < .06 || Go(f, tx, tz, d, .45)) { f.St = feed ? Doing.Snap : Doing.Watch; f.U = 0; if (feed) Snaps++; } }
                        else
                        {
                            if (L > .15) { f.St = Doing.Trot; Follows++; }
                            else
                            {
                                Face(f, ory.Ax + Math.Cos(ory.Ah + Math.PI) * .15, ory.Az + Math.Sin(ory.Ah + Math.PI) * .15, d);
                                if (f.St == Doing.Watch) { thp = -.05; thy = .15 * Math.Sin(f.U * 1.3); if (feed) { f.St = Doing.Snap; f.U = 0; Snaps++; } }
                                else
                                {
                                    thp = -.55 + .25 * Math.Max(0, Math.Sin(f.U * 20));
                                    if (!feed) { f.St = Doing.Watch; f.U = 0; }
                                    if (f.U > .5) Seen(near, Kk);
                                }
                            }
                        }
                        if (f.St == Doing.Snap || f.St == Doing.Watch) MaxFar = Math.Max(MaxFar, TerraMath.JsHypot(f.X - ory.Ax, f.Z - ory.Az));
                    }
                    f.Hp += (thp - f.Hp) * Math.Min(1, d * 8); f.Hr += (thr - f.Hr) * Math.Min(1, d * 10); f.Hy += (thy - f.Hy) * Math.Min(1, d * 4); f.Drop += (drop - f.Drop) * Math.Min(1, d * 5);
                    if (f.St != Doing.Pounce) f.Hop = 0;
                    f.Y = land.Underfoot(f.X, f.Z);
                }
                if (A.Count > 1)
                {
                    Animal A0 = A[0], A1 = A[1]; double dx = A1.X - A0.X, dz = A1.Z - A0.Z, L = TerraMath.JsHypot(dx, dz);
                    if (L < .24 && A0.St != Doing.Lie && A1.St != Doing.Lie)
                    {
                        double ux = L > 1e-4 ? dx / L : Math.Cos(A0.H + 1.571), uz = L > 1e-4 ? dz / L : Math.Sin(A0.H + 1.571), m = Math.Min(.24 - L, .6 * d);
                        for (int w = 0; w < 2; w++)
                        {
                            var F = w == 0 ? A0 : A1; double sg = w == 0 ? -1 : 1, nx = F.X + ux * m * sg, nz = F.Z + uz * m * sg;
                            if (ory.Good(nx, nz)) { F.X = nx; F.Z = nz; }
                        }
                    }
                    MinSep = Math.Min(MinSep, TerraMath.JsHypot(A[0].X - A[1].X, A[0].Z - A[1].Z));
                }
            }
            Shown = true; NFox = 0; NLeg = 0;
            foreach (var f in A)
            {
                bool moving = f.St == Doing.Trot || f.St == Doing.Walk || f.St == Doing.Back;
                double sw = moving ? Math.Sin(f.Wph) * .6 : 0, by = (moving ? .008 * Math.Abs(Math.Sin(f.Wph)) : 0) + f.Hop - .062 * f.Drop, gy = land.Underfoot(f.X, f.Z);
                if (f.Drop < .05) MaxGap = Math.Max(MaxGap, Math.Abs(f.Y - gy));
                var b = BodyAt[NFox]; b[0] = f.X; b[1] = f.Y + by * S; b[2] = f.Z; b[3] = -f.H; b[4] = f.St == Doing.Pounce ? .25 * Math.Cos(Math.PI * Math.Min(1, f.U / .4)) : 0; b[5] = 0; b[6] = S;
                if (f.Drop < .6)
                    foreach (var Lg in LEGS)
                    {
                        LegOf[NLeg] = NFox; var l = LegAt[NLeg++];
                        l[0] = Lg[0]; l[1] = Lg[1]; l[2] = Lg[2] * sw + (f.Drop > .05 ? 1.2 * f.Drop * (Lg[0] > 0 ? -1 : 1) : 0);
                    }
                var h = HeadAt[NFox]; h[0] = -f.Hy; h[1] = f.Hp; h[2] = f.Hr;
                NFox++;
            }
        }
    }
}
