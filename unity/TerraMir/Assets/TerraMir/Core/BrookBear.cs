// A brown bear fishing at a fall of the mountain brook (step U434), the prototype's updateBrf368 (BRF, brfOk, brfGround, brfStart,
// brfEnd, brfNear, brfTurn): with the Far land open, the brook shown, eve under .75, no storm over .3 and the camera under 34,
// every 90 to 150 s (the first after 35; a failed try again after 12) it takes the fall of the trout (step U423) nearest the view
// (within 12) whose drop is at most .7. The bear (the bear of v84, 1.5 times as big) stands just above the fall's lip, .5
// upstream and .1 to the side away from the view, its feet .22 under the water, facing downstream. It wades in 2.5 s from 8
// samples upstream when that water is level with the lip (else from the bank 1 out on its side when that is within .3 of the lip,
// else it grows in place). While it fishes, a trout that makes it is sent up its fall every 3.5 to 6 s; when such a leap is a
// fifth of the way the bear lunges, and 45 in 100 times it catches the trout at .6 of the way: the leap goes, a splash, and the
// trout hangs across its jaws while it eats 5 to 6.5 s (head down, nods, chomps); a miss sends the trout past its head, .4 to the
// other side. After two catches or 70 s it wades back out. It goes at once if the land closes, the brook changes or the view is
// over 26 away (or the camera over 50). The chronicle on the first catch near the view. Looks and sound only: nothing is saved.
// Drawn: the bear and the trout in its jaws as three.js matrices.
using System;

namespace TerraMir.Core
{
    public sealed class BrookBear
    {
        public const string CHRON = "brf368";       // «На горном ручье Дальней земли медведь ловил форель»
        public const string SEEN_T = "Медведь поймал форель прямо в прыжке";
        public const double SIZE = 1.5;             // BRF_S
        public double Grown = SIZE;                // step U1119 (Core/Stature): how large it is drawn
        public enum Doing { Off, In, Fish, Lunge, Eat, Out }

        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, StormK = () => 0;   // eve; weather.k while it storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => 0, CamPitch = () => 0;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double> Tone;   // tone(f, dur, vol, type, end f)
        public bool ReducedMotion;

        // BRF
        public Doing St = Doing.Off;
        public double Cool = 35, T, Ry, Yw, Vis, U, Lg, Pitch, Eat, Ch, LeapT = 3, Life, X, Y, Z;
        public int Catches, Misses, Tries, Lunges, N, Walk, C0;
        public bool FishOn, Said;
        public string Why = "";                     // why the last try did not start: busy, closed, nobrook, nofall
        public Trout.Spot Q;                        // its fall
        public double[] S, W, Side;                 // where it fishes, where it comes from, the side away from the view
        public Trout.Leap L;                        // the leap it lunges at
        // drawn while Shown: the bear at BM; while FishShown the trout in its jaws at FM
        public bool Shown, FishShown;
        public readonly double[] BM = new double[16], FM = new double[16];
        readonly double[] tm = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Brook brook; readonly Trout trout;

        public BrookBear(LandShape land, Lands lands, Brook brook, Trout trout, int seed = 368)
        {
            this.land = land; this.lands = lands; this.brook = brook; this.trout = trout;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // brfOk()
        public bool Ok() => lands.LandOpen(5) && brook.Shown && brook.Pts != null && Eve() < .75 && !(StormK() > .3) && CamDist() < 34;

        // brfGround(x, z): the ground under a warped point, -9 off the map
        public double Ground(double x, double z)
        {
            double gx = x - TerraMath.Wdx(x, z), gz = z - TerraMath.Wdz(x, z);
            return land.Inb((int)Math.Floor(gx), (int)Math.Floor(gz)) ? land.StandY(gx, gz) : -9;
        }

        // brfStart()
        public bool Start()
        {
            Why = "";
            if (St != Doing.Off) { Why = "busy"; return false; }
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            if (!brook.Shown || brook.Pts == null) { Why = "nobrook"; return false; }
            if (trout.Key != brook.Builds || !ReferenceEquals(trout.Pref, brook.Pts)) trout.Spots();
            var P = brook.Pts; Trout.Spot best = null; double bd = 12, camX = CamX(), camZ = CamZ();
            foreach (var q in trout.Sp)
            {
                if (q.Drop > .7 || brook.Under(Math.Max(0, q.Kt - 8))) continue;
                var p = P[q.Kt]; double d = TerraMath.JsHypot(p[0] - camX, p[2] - camZ);
                if (d < bd) { bd = d; best = q; }
            }
            if (best == null) { Why = "nofall"; return false; }
            var K = P[best.Kt]; var D = P[best.Kb];
            double fx = D[0] - K[0], fz = D[2] - K[2], fl = TerraMath.JsHypot(fx, fz);
            if (fl == 0) fl = 1;
            fx /= fl; fz /= fl;
            double yaw = CamYaw(), dist = CamDist(), pitch = CamPitch();
            double cx = camX + Math.Sin(yaw) * dist * Math.Cos(pitch), cz = camZ + Math.Cos(yaw) * dist * Math.Cos(pitch);
            double sx = fz, sz = -fx;
            if (sx * (cx - K[0]) + sz * (cz - K[2]) > 0) { sx = -sx; sz = -sz; }
            var s = new[] { K[0] - fx * .5 + sx * .1, K[1] - .22, K[2] - fz * .5 + sz * .1 };
            var Up = P[Math.Max(0, best.Kt - 8)];
            double[] w; int walk = 0;
            bool lev = best.Kt >= 8;
            for (int k = Math.Max(0, best.Kt - 8); k < best.Kt && lev; k++) if (Math.Abs(P[k][1] - K[1]) > .06) lev = false;
            if (lev && TerraMath.JsHypot(Up[0] - s[0], Up[2] - s[2]) > .8) { w = new[] { Up[0] + sx * .1, Up[1] - .22, Up[2] + sz * .1 }; walk = 1; }
            else
            {
                var b = new[] { s[0] + sx, 0, s[2] + sz };
                b[1] = Ground(b[0], b[2]);
                if (Math.Abs(b[1] - K[1]) < .3) { w = b; walk = 2; } else w = (double[])s.Clone();
            }
            St = Doing.In; T = 0; Q = best; S = s; W = w; Side = new[] { sx, sz }; Ry = Math.Atan2(fx, fz); Yw = Math.Atan2(s[0] - w[0], s[2] - w[2]);
            Vis = 0; U = 0; Lg = 0; Pitch = 0; FishOn = false; Eat = 0; Ch = 0; LeapT = 2.5; L = null; Said = false; Life = 0; Walk = walk; C0 = Catches;
            X = w[0]; Y = w[1]; Z = w[2];
            if (walk == 0) Yw = Ry;
            N++;
            return true;
        }

        // brfEnd()
        void End() { St = Doing.Off; Cool = 90 + Rand() * 60; L = null; Shown = FishShown = false; }

        // brfNear()
        bool Near() => TerraMath.JsHypot(S[0] - CamX(), S[2] - CamZ()) < 12 && CamDist() < 32;

        // brfTurn(a, b, k)
        static double Turn(double a, double b, double k)
        {
            double d = b - a;
            while (d > Math.PI) d -= 2 * Math.PI;
            while (d < -Math.PI) d += 2 * Math.PI;
            return a + d * k;
        }

        // three.js Matrix4 helpers (column-major): a = a · b as Matrix4.multiply; the make* setters
        static void Mul(double[] a, double[] b)
        {
            double a11 = a[0], a12 = a[4], a13 = a[8], a14 = a[12], a21 = a[1], a22 = a[5], a23 = a[9], a24 = a[13];
            double a31 = a[2], a32 = a[6], a33 = a[10], a34 = a[14], a41 = a[3], a42 = a[7], a43 = a[11], a44 = a[15];
            double b11 = b[0], b12 = b[4], b13 = b[8], b14 = b[12], b21 = b[1], b22 = b[5], b23 = b[9], b24 = b[13];
            double b31 = b[2], b32 = b[6], b33 = b[10], b34 = b[14], b41 = b[3], b42 = b[7], b43 = b[11], b44 = b[15];
            a[0] = a11 * b11 + a12 * b21 + a13 * b31 + a14 * b41; a[4] = a11 * b12 + a12 * b22 + a13 * b32 + a14 * b42;
            a[8] = a11 * b13 + a12 * b23 + a13 * b33 + a14 * b43; a[12] = a11 * b14 + a12 * b24 + a13 * b34 + a14 * b44;
            a[1] = a21 * b11 + a22 * b21 + a23 * b31 + a24 * b41; a[5] = a21 * b12 + a22 * b22 + a23 * b32 + a24 * b42;
            a[9] = a21 * b13 + a22 * b23 + a23 * b33 + a24 * b43; a[13] = a21 * b14 + a22 * b24 + a23 * b34 + a24 * b44;
            a[2] = a31 * b11 + a32 * b21 + a33 * b31 + a34 * b41; a[6] = a31 * b12 + a32 * b22 + a33 * b32 + a34 * b42;
            a[10] = a31 * b13 + a32 * b23 + a33 * b33 + a34 * b43; a[14] = a31 * b14 + a32 * b24 + a33 * b34 + a34 * b44;
            a[3] = a41 * b11 + a42 * b21 + a43 * b31 + a44 * b41; a[7] = a41 * b12 + a42 * b22 + a43 * b32 + a44 * b42;
            a[11] = a41 * b13 + a42 * b23 + a43 * b33 + a44 * b43; a[15] = a41 * b14 + a42 * b24 + a43 * b34 + a44 * b44;
        }
        static void Make(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0;
            e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }
        static void Move(double[] e, double x, double y, double z) => Make(e, 1, 0, 0, 0, 1, 0, 0, 0, 1, x, y, z);
        static void Size(double[] e, double s) => Make(e, s, 0, 0, 0, s, 0, 0, 0, s, 0, 0, 0);
        static void RotY(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, c, 0, -s, 0, 1, 0, s, 0, c, 0, 0, 0); }
        static void RotX(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, 1, 0, 0, 0, c, s, 0, -s, c, 0, 0, 0); }
        static void RotZ(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, c, s, 0, -s, c, 0, 0, 0, 1, 0, 0, 0); }

        // updateBrf368(dt, t)
        public void Update(double dt, double t)
        {
            if (St == Doing.Off)
            {
                if ((Cool -= dt) <= 0) { Cool = 12; if (Ok() && Start()) Cool = 0; }
                return;
            }
            if (!lands.LandOpen(5) || !brook.Shown || brook.Pts == null || !ReferenceEquals(trout.Pref, brook.Pts) || TerraMath.JsHypot(S[0] - CamX(), S[2] - CamZ()) > 26 || CamDist() > 50) { End(); return; }
            double h = dt, m = ReducedMotion ? 0 : 1; var q = Q;
            T += h;
            double bob = 0, ry = Ry, pt = 0;
            if (St == Doing.In || St == Doing.Out)
            {
                bool inn = St == Doing.In;
                U = Math.Min(1, U + h / 2.5);
                double k = inn ? U : 1 - U, e = TerraMath.SStep(0, 1, k);
                X = W[0] + (S[0] - W[0]) * e; Y = W[1] + (S[1] - W[1]) * e; Z = W[2] + (S[2] - W[2]) * e;
                Vis = Walk != 0 ? Math.Min(1, k * 3) : k;
                ry = Walk != 0 ? (inn ? Turn(Yw, Ry, TerraMath.SStep(.75, 1, k)) : Turn(Ry, Yw + Math.PI, TerraMath.SStep(.75, 1, 1 - k))) : Ry;
                bob = Walk != 0 && U < 1 ? Math.Abs(Math.Sin(t * 9)) * .012 * m : 0;
                if (U >= 1)
                {
                    if (inn) { St = Doing.Fish; U = 0; }
                    else { End(); return; }
                }
            }
            else { X = S[0]; Y = S[1]; Z = S[2]; Vis = 1; Life += h; }
            if (St == Doing.Fish)
            {
                pt = .06 + .03 * Math.Sin(t * 1.3) * m;
                if ((LeapT -= h) <= 0)
                {
                    LeapT = 3.5 + Rand() * 2.5;
                    if (!trout.Leaps.Exists(l => l.Q == q) && trout.Leaps.Count < 2) { trout.LeapAt(q, true); Tries++; }
                }
                var lp = trout.Leaps.Find(l => l.Q == q && l.Ok && l.Brf == null && l.U >= .2 * l.Dur);
                if (lp != null)
                {
                    lp.Brf = Rand() < .45 ? "catch" : "miss";
                    if (lp.Brf == "miss") { lp.B[0] -= Side[0] * .4; lp.B[2] -= Side[1] * .4; }
                    L = lp; St = Doing.Lunge; Lg = 0; Lunges++;
                }
                else if (Life > 70 || Catches - C0 >= 2) { St = Doing.Out; U = 0; }
            }
            if (St == Doing.Lunge)
            {
                Lg += h;
                var lp = L; bool alive = lp != null && trout.Leaps.Contains(lp);
                pt = .3 * Math.Min(1, Lg / .3) * (Lg < .6 ? 1 : Math.Max(0, 1 - (Lg - .6) / .4));
                if (lp != null && lp.Brf == "catch" && alive && lp.U >= .6 * lp.Dur)
                {
                    trout.Leaps.Remove(lp); Catches++; FishOn = true; St = Doing.Eat; Eat = 5 + Rand() * 1.5; Ch = .3; L = null; Pitch = .3;
                    var p = Trout.Pos(lp); trout.Splash(new[] { p[0], S[1] + .07, p[2] }, 6);
                    bool near = Near();
                    if (near) Tone?.Invoke(110, .35, .02, "sawtooth", 80);
                    if (near && !Said)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                    }
                }
                else if (Lg >= 1 || !alive && Lg >= .6)
                {
                    if (lp != null && lp.Brf == "catch" && !alive) Misses++;
                    else if (lp != null && lp.Brf == "miss") Misses++;
                    St = Doing.Fish; L = null; LeapT = 2 + Rand() * 2.5;
                }
            }
            if (St == Doing.Eat)
            {
                Eat -= h; pt = .34 + .08 * Math.Sin(t * 7) * m;
                if ((Ch -= h) <= 0) { Ch = .5 + Rand() * .3; if (Near()) Tone?.Invoke(260, .05, .006, "square", 180); }
                if (Eat <= 0) { FishOn = false; St = Doing.Fish; LeapT = 2 + Rand() * 2.5; }
            }
            if (St == Doing.Lunge || St == Doing.Eat) Pitch = pt; else Pitch += (pt - Pitch) * Math.Min(1, h * 5);
            if (Vis <= 0) { Shown = FishShown = false; return; }
            double sc = Grown * Math.Max(.01, Vis);
            Move(BM, X, Y + bob, Z); RotY(tm, ry); Mul(BM, tm); Size(tm, sc); Mul(BM, tm);
            if (Pitch != 0) { Move(tm, 0, .1, .11); Mul(BM, tm); RotX(tm, Pitch); Mul(BM, tm); Move(tm, 0, -.1, -.11); Mul(BM, tm); }
            Shown = true;
            if (FishOn)
            {
                double f = .55 + .45 * Math.Max(0, Math.Min(1, Eat / 5));
                Array.Copy(BM, FM, 16); Move(tm, 0, .235, .355); Mul(FM, tm); RotY(tm, Math.PI / 2); Mul(FM, tm); RotZ(tm, .25); Mul(FM, tm);
                Size(tm, f / sc * 1.05); Mul(FM, tm);
                FishShown = true;
            }
            else FishShown = false;
        }
    }
}
