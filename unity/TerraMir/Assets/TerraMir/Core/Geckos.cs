// Day geckos on the coconut crab's palm (step U374), the prototype's updateGko498 (GKO, gkoR, gkoPt, gkoInit, gkoMove, gkoFly,
// gkoAway): shown with the crab's palm (its Ok(), its own fade). Two geckos (bright green, red spots on the back, a blue-green tail,
// toe pads) cling to the trunk at (t, a): the trunk point at t pushed out by the trunk's radius (.115–.046t)·.91 along a, the body
// along the trunk (head up or down). They sit, nod and lick; every 2–5 s one scurries (.4 s) .08–.2 along and up to .7 round, t kept
// in .2–.78 and away from the other. Every 6–10 s (or on Fly()) a fly buzzes near one of them: it turns, darts (.25 s) and snaps it
// up. While the crab climbs, snips or comes down and passes within .2 in t on their side, a gecko scuttles round to the far side
// (.35 s) and .1–.15 further away. The chronicle and a message on the first catch seen near. Looks only.
using System;

namespace TerraMir.Core
{
    public sealed class Geckos
    {
        public const string CHRON = "gko498";       // «На пальме кокосового краба на атолле живут ярко-зелёные гекконы в красную крапинку: один метнулся по стволу и на лету слизнул муху»
        public const string SEEN_T = "Геккон поймал муху!";
        public const double SIZE = 2.4;             // GKO_S
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.gkoHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Sit, Move, Dart, Flee, Aim }
        public sealed class Gecko { public int Q, Hd; public Doing St; public double T, A, U, Tt, Nod, Lk, Dur; public double[] Fr, To; }
        public sealed class Bug { public double T, A, U, Ph; public int G; }

        // GKO
        public double K, Ft = 4, MaxGap, MinCrab = 9, Tt, KeyX, KeyZ;
        public int Catches, Moves, Dodges, Flies;
        public bool Init, Said;
        public Gecko[] G = new Gecko[0];
        public Bug F;                               // the fly or null
        // drawn while Shown: NBody geckos with three.js's matrices BodyM[k] (16 numbers, column by column, z not mirrored); NTongue
        // tongues on gecko TongueOf[k], moved (.06, .008, 0) in its frame; the fly (NFly 1) at FlyAt [x, y, z, turn about y, size]
        public bool Shown;
        public int NBody, NTongue, NFly;
        public readonly double[][] BodyM = { new double[16], new double[16] };
        public readonly int[] TongueOf = new int[2];
        public readonly double[] FlyAt = new double[5];
        readonly Lands lands; readonly CoconutCrab kkr;

        public Geckos(Lands lands, CoconutCrab kkr, int seed = 498)
        {
            this.lands = lands; this.kkr = kkr;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        public static double R(double t) => (.115 - .046 * t) * .91;   // gkoR(t): the trunk's radius at t

        // gkoPt(t, a, out, off): the point on the bark at (t, a), off further out
        public double[] Pt(double t, double a, double off)
        {
            var p = kkr.Trunk(t); double r = R(t) + off;
            p[0] += Math.Cos(a) * r; p[2] += Math.Sin(a) * r;
            return p;
        }

        // gkoInit()
        void Start()
        {
            G = new[] {
                new Gecko { Q = 0, T = .38, A = kkr.Ry + .6, Hd = 1, St = Doing.Sit, Tt = 2 },
                new Gecko { Q = 1, T = .62, A = kkr.Ry + 2.8, Hd = -1, St = Doing.Sit, Tt = 3.5 } };
            F = null; Ft = 4; Init = true; KeyX = kkr.P[0]; KeyZ = kkr.P[1];
        }

        // gkoMove(G, t2, a2, dur, st)
        static void Move(Gecko g, double t2, double a2, double dur, Doing st)
        {
            g.St = st; g.U = 0; g.Fr = new[] { g.T, g.A }; g.To = new[] { Math.Max(.2, Math.Min(.78, t2)), a2 }; g.Dur = dur; g.Hd = g.To[0] >= g.T ? 1 : -1;
        }

        // gkoFly() (G.gkoFly): false with no geckos («Нет гекконов»), a fly already about («Муха уже летает») or both busy («Гекконы
        // заняты»)
        public bool Fly()
        {
            if (!Init || F != null) return false;
            var g = G[(int)Math.Floor(Rand() * 2)];
            if (g.St != Doing.Sit) { var h = G[1 - g.Q]; if (h.St != Doing.Sit) return false; }
            var T = g.St == Doing.Sit ? g : G[1 - g.Q];
            double t = Math.Max(.2, Math.Min(.78, T.T + (Rand() < .5 ? -1 : 1) * (.08 + Rand() * .06))), a = T.A + (Rand() - .5) * .8;
            F = new Bug { T = t, A = a, U = 0, G = T.Q, Ph = Rand() * 6 }; Flies++; T.St = Doing.Aim; T.U = 0;
            return true;
        }

        // gkoAway(G, t2, a2): away from the other gecko
        bool Away(Gecko g, double t2, double a2)
        {
            var o = G[1 - g.Q];
            return Math.Abs(t2 - o.T) > .12 || Math.Abs(Math.Atan2(Math.Sin(a2 - o.A), Math.Cos(a2 - o.A))) > 1;
        }

        void Hide() { Shown = false; NBody = NTongue = NFly = 0; }

        // three.js's Vector3.normalize
        static void Unit(double[] v) { double l = Math.Sqrt(v[0] * v[0] + v[1] * v[1] + v[2] * v[2]), k = 1 / (l != 0 ? l : 1); v[0] *= k; v[1] *= k; v[2] *= k; }
        static double[] Cross(double[] a, double[] b) => new[] { a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0] };

        // three.js's Matrix4.multiply (m = m · b), column by column
        static void Mul(double[] m, double[] b)
        {
            var a = (double[])m.Clone();
            for (int c = 0; c < 4; c++)
                for (int r = 0; r < 4; r++)
                    m[c * 4 + r] = a[r] * b[c * 4] + a[4 + r] * b[c * 4 + 1] + a[8 + r] * b[c * 4 + 2] + a[12 + r] * b[c * 4 + 3];
        }

        // updateGko498(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(8) || !kkr.Init) { if (Init) Init = false; K = 0; Hide(); return; }
            if (!Init || KeyX != kkr.P[0] || KeyZ != kkr.P[1]) Start();
            bool on = kkr.Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0)) { Hide(); return; }
            double Kk = K, S = SIZE * Kk;
            bool near = CamDist() < 24 && TerraMath.JsHypot(kkr.P[0] - CamX(), kkr.P[1] - CamZ()) < 10;
            bool crabUp = kkr.St == CoconutCrab.Doing.Climb || kkr.St == CoconutCrab.Doing.Snip || kkr.St == CoconutCrab.Doing.Down;
            double ca = Math.Atan2(kkr.Side[1], kkr.Side[0]);
            if (!Hold)
            {
                Tt += d;
                if (F == null && (Ft -= d) <= 0) { Ft = 6 + Rand() * 4; if (!crabUp) Fly(); }
                if (F != null) { F.U += d; F.Ph += d * 9; }
                foreach (var g in G)
                {
                    g.Nod = Math.Max(0, g.Nod - d); g.Lk = Math.Max(0, g.Lk - d);
                    if (crabUp && g.St != Doing.Flee)
                    {
                        double dt2 = Math.Abs(kkr.U - g.T), da = Math.Abs(Math.Atan2(Math.Sin(g.A - ca), Math.Cos(g.A - ca)));
                        if (dt2 < .2 && da < 1.4)
                        {
                            double t2 = g.T + (g.T >= kkr.U ? 1 : -1) * (.1 + Rand() * .05);
                            Move(g, t2 > .78 ? g.T - .2 : (t2 < .2 ? g.T + .2 : t2), ca + Math.PI + (g.Q != 0 ? .4 : -.4), .35, Doing.Flee); Dodges++;
                            if (F != null && F.G == g.Q) F = null;
                        }
                    }
                    if (g.St == Doing.Sit)
                    {
                        if ((g.Tt -= d) <= 0)
                        {
                            g.Tt = 2 + Rand() * 3;
                            if (Rand() < .35) { g.Nod = .5; g.Lk = .2; }
                            else
                                for (int q = 0; q < 6; q++)
                                {
                                    double t2 = g.T + (Rand() < .5 ? -1 : 1) * (.08 + Rand() * .12), a2 = g.A + (Rand() - .5) * 1.4;
                                    if (t2 >= .2 && t2 <= .78 && Away(g, t2, a2)) { Move(g, t2, a2, .4, Doing.Move); Moves++; break; }
                                }
                        }
                    }
                    else if (g.St == Doing.Aim)
                    {
                        g.U += d;
                        if (F == null) g.St = Doing.Sit;
                        else if (g.U >= .35) { double df = F.T - g.T; Move(g, F.T - .025 * Math.Sign(df != 0 ? df : 1), F.A, .25, Doing.Dart); }
                    }
                    else if (g.St == Doing.Move || g.St == Doing.Dart || g.St == Doing.Flee)
                    {
                        g.U = Math.Min(1, g.U + d / g.Dur); double e = g.U * g.U * (3 - 2 * g.U);
                        g.T = g.Fr[0] + (g.To[0] - g.Fr[0]) * e; double da = g.To[1] - g.Fr[1]; da = Math.Atan2(Math.Sin(da), Math.Cos(da)); g.A = g.Fr[1] + da * e;
                        if (g.U >= 1)
                        {
                            if (g.St == Doing.Dart && F != null && F.G == g.Q)
                            {
                                F = null; Catches++; g.Lk = .3; g.Nod = .3;
                                if (!Said && near && Kk > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                            }
                            g.St = Doing.Sit; g.Tt = 1.5 + Rand() * 3;
                        }
                    }
                    var p = Pt(g.T, g.A, 0); var p2 = kkr.Trunk(g.T);
                    MaxGap = Math.Max(MaxGap, Math.Abs(TerraMath.JsHypot(p[0] - p2[0], p[2] - p2[2]) - R(g.T)));
                    if (crabUp) MinCrab = Math.Min(MinCrab, TerraMath.JsHypot(p[0] - kkr.X, p[1] - kkr.Y, p[2] - kkr.Z));
                }
            }
            Shown = true;
            int n = 0, nt = 0;
            foreach (var g in G)
            {
                var P = Pt(g.T, g.A, .004);
                var tv = kkr.Trunk(Math.Min(1, g.T + .02)); var bv = kkr.Trunk(Math.Max(0, g.T - .02));
                tv[0] -= bv[0]; tv[1] -= bv[1]; tv[2] -= bv[2]; Unit(tv);
                if (g.Hd < 0) { tv[0] = -tv[0]; tv[1] = -tv[1]; tv[2] = -tv[2]; }
                var nv = new[] { Math.Cos(g.A), 0, Math.Sin(g.A) };
                double dot = nv[0] * tv[0] + nv[1] * tv[1] + nv[2] * tv[2];
                nv[0] += tv[0] * -dot; nv[1] += tv[1] * -dot; nv[2] += tv[2] * -dot; Unit(nv);
                bv = Cross(tv, nv);
                if (g.St == Doing.Aim && F != null)
                {
                    double w = Math.Sin(Math.Min(1, g.U / .35) * 1.2) * .5 * ((F.T > g.T) == (g.Hd > 0) ? 0 : 1);
                    // tv.applyAxisAngle(nv, w): the quaternion (nv sin w/2, cos w/2) applied as three.js does
                    double hs = Math.Sin(w / 2), qx = nv[0] * hs, qy = nv[1] * hs, qz = nv[2] * hs, qw = Math.Cos(w / 2), vx = tv[0], vy = tv[1], vz = tv[2];
                    double tx = 2 * (qy * vz - qz * vy), ty = 2 * (qz * vx - qx * vz), tz = 2 * (qx * vy - qy * vx);
                    tv[0] = vx + qw * tx + qy * tz - qz * ty; tv[1] = vy + qw * ty + qz * tx - qx * tz; tv[2] = vz + qw * tz + qx * ty - qy * tx;
                    bv = Cross(tv, nv);
                }
                var m = BodyM[n];
                m[0] = tv[0]; m[1] = tv[1]; m[2] = tv[2]; m[3] = 0; m[4] = nv[0]; m[5] = nv[1]; m[6] = nv[2]; m[7] = 0;
                m[8] = bv[0]; m[9] = bv[1]; m[10] = bv[2]; m[11] = 0; m[12] = 0; m[13] = 0; m[14] = 0; m[15] = 1;
                if (g.Nod > 0) { double c = Math.Cos(.25 * Math.Sin(g.Nod * 25)), s = Math.Sin(.25 * Math.Sin(g.Nod * 25)); Mul(m, new double[] { c, s, 0, 0, -s, c, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1 }); }
                for (int k = 0; k < 12; k++) if (k % 4 != 3) m[k] *= S;
                m[12] = P[0]; m[13] = P[1]; m[14] = P[2];
                if (g.Lk > 0) TongueOf[nt++] = n;
                n++;
            }
            NBody = n; NTongue = nt;
            if (F != null)
            {
                var p = Pt(F.T + .02 * Math.Sin(F.Ph), F.A + .15 * Math.Sin(F.Ph * .7), .05 + .02 * Math.Sin(F.Ph * 1.3));
                FlyAt[0] = p[0]; FlyAt[1] = p[1]; FlyAt[2] = p[2]; FlyAt[3] = F.Ph; FlyAt[4] = Kk; NFly = 1;
            }
            else NFly = 0;
        }
    }
}
