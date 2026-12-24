// A frigatebird robs the tropicbirds over the atoll (step U393), the prototype's updateFrb516 (FRB, frbLoop, frbReset, frbRob,
// frbBill): shown with the tropicbirds (their Ok, the view within 30 and 14 of their loop's centre; fades). The frigate (black, long
// bent wings, deep forked tail, hooked grey bill, small red throat pouch) soars round the atoll (r 4.2, the water +3.6, banked). When
// a tropicbird sets off to dive and the frigate is rested (30–45 s after each try), it goes with chance .6 (always after Rob()): it
// stoops to a waiting spot 1 beyond the dive point (the water +1.4, away from the nest) and circles there; when the tropicbird comes
// up with the fish it chases it (3.4/s), hangs .42 behind and .2 above it .8 s tugging at its tail (shrill calls), and the
// tropicbird drops the fish and goes back to dive again. The fish falls (g 4); the frigate swerves back .4 s, then grabs it in the
// air or off the surface, climbs back to its loop and swallows it 1.5 s later. If the tropicbird reaches the nest first, the try is
// a miss. The chronicle and a message on the first catch seen near.
using System;

namespace TerraMir.Core
{
    public sealed class FrigateRobber
    {
        public const string CHRON = "frb516";       // «Над Коралловым атоллом парил фрегат…»
        public const string SEEN_T = "Фрегат отнял рыбу у фаэтона!";
        public const double SIZE = 1.6, R = 4.2;    // FRB_S, FRB_R
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.frbHold holds the tropicbirds too)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Soar, Stoop, Wait, Chase, Tug, Grab, Climb }
        public sealed class Prey { public double X, Y, Z, Vx, Vy, Vz, H, Sp; }   // the dropped fish

        // FRB
        public double K, A, U, Cd = 20, Sw, Flap, Fold, MinUp = 9, Tt;
        public int Tries, Drops, Caught, Misses;
        public bool Want, PrevToSea, Held, Said, On;    // PrevToSea: FRB.prev was 'toSea'
        public Doing St = Doing.Soar;
        public readonly Tropicbirds.Bird F = new Tropicbirds.Bird();   // the frigate (x, y, z, h, pitch, bank)
        public double[] Wp = { 0, 0, 0 };           // FRB.W: the waiting spot
        public Prey Fish;                           // FRB.fish: the dropped fish while it falls
        // drawn while Shown: the three.js matrices (16 numbers, column by column) of the body and the two wings; the fish while FishShown
        public bool Shown, FishShown;
        public readonly double[] BodyM = new double[16], WingRM = new double[16], WingLM = new double[16], FishM = new double[16];
        readonly double[] m = new double[16], x4 = new double[16];
        readonly LandShape land; readonly Tropicbirds ftn;

        public FrigateRobber(LandShape land, Tropicbirds ftn, int seed = 516)
        {
            this.land = land; this.ftn = ftn;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // three.js's Matrix4.multiply (a = a · b), column by column
        static void Mul(double[] a, double[] b)
        {
            var c = (double[])a.Clone();
            for (int j = 0; j < 4; j++)
                for (int r = 0; r < 4; r++)
                    a[j * 4 + r] = c[r] * b[j * 4] + c[4 + r] * b[j * 4 + 1] + c[8 + r] * b[j * 4 + 2] + c[12 + r] * b[j * 4 + 3];
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0; e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }
        void Move(double x, double y, double z) { Set(x4, 1, 0, 0, 0, 1, 0, 0, 0, 1, x, y, z); Mul(m, x4); }
        void TurnX(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, 1, 0, 0, 0, c, s, 0, -s, c, 0, 0, 0); Mul(m, x4); }
        void TurnY(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, c, 0, -s, 0, 1, 0, s, 0, c, 0, 0, 0); Mul(m, x4); }
        void TurnZ(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, c, s, 0, -s, c, 0, 0, 0, 1, 0, 0, 0); Mul(m, x4); }
        void Scale(double s) { Set(x4, s, 0, 0, 0, s, 0, 0, 0, s, 0, 0, 0); Mul(m, x4); }

        // compose(position, the quaternion of Euler (ex, ey, ez, 'XYZ'), (s, s, s)) into m
        void Compose(double px, double py, double pz, double ex, double ey, double ez, double s)
        {
            double c1 = Math.Cos(ex / 2), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(ex / 2), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 - s1 * c2 * s3, qz = c1 * c2 * s3 + s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(m, (1 - (yy + zz)) * s, (xy + wz) * s, (xz - wy) * s, (xy - wz) * s, (1 - (xx + zz)) * s, (yz + wx) * s, (xz + wy) * s, (yz - wx) * s, (1 - (xx + yy)) * s, px, py, pz);
        }

        // frbLoop(): the point of the soaring loop now
        double[] Loop() => new[] { ftn.Cx + Math.Cos(A) * R, LandShape.WATER + 3.6 + .1 * Math.Sin(Tt * .5), ftn.Cz + Math.Sin(A) * R };

        // frbReset()
        void Reset()
        {
            St = Doing.Soar; Fish = null; Held = false; Sw = 0;
            var p = Loop(); F.X = p[0]; F.Y = p[1]; F.Z = p[2]; F.H = A + Math.PI / 2; F.Pitch = 0; F.Bank = -.3;
        }

        // frbRob() (G.frbRob): false with no tropicbirds («Нет фаэтонов») or out hunting already («Фрегат уже охотится»)
        public bool Rob()
        {
            if (!ftn.Init || St != Doing.Soar) return false;
            Want = true; Cd = 0;
            if (ftn.St == Tropicbirds.Doing.Loop) ftn.Dive();
            return true;
        }

        // frbBill(F): the bill's tip
        double[] Bill(Tropicbirds.Bird b)
        {
            double c = Math.Cos(b.H), s2 = Math.Sin(b.H), L = .17 * SIZE * K;
            return new[] { b.X + c * L, b.Y + .005, b.Z + s2 * L };
        }

        // quit(miss): back up to the loop, rested 30–45 s
        void Quit(bool miss)
        {
            St = Doing.Climb; Cd = 30 + Rand() * 15; Want = false;
            if (miss) Misses++;
        }

        void Hide() { Shown = FishShown = false; }

        // updateFrb516(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt), WA = LandShape.WATER;
            if (!ftn.Init) { if (On) { On = false; K = 0; Reset(); } Hide(); return; }
            if (!On) { On = true; A = TerraMath.Hash(ftn.Cx, ftn.Cz) * 6.283; Reset(); }
            bool on = ftn.Ok() && CamDist() < 30 && TerraMath.JsHypot(ftn.Cx - CamX(), ftn.Cz - CamZ()) < 14;
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0)) { Hide(); return; }
            double kk = K, S = SIZE * kk;
            var B = ftn.B[1];
            bool near = CamDist() < 26 && TerraMath.JsHypot(ftn.Cx - CamX(), ftn.Cz - CamZ()) < 12;
            if (!Hold)
            {
                Tt += d; A += d * 1.2 / R;
                if (Cd > 0) Cd -= d;
                if (Sw > 0 && (Sw -= d) <= 0) Held = false;
                var fs = ftn.St; bool hov = fs == Tropicbirds.Doing.ToSea && !PrevToSea; PrevToSea = fs == Tropicbirds.Doing.ToSea;
                if (St == Doing.Soar)
                {
                    var p = Loop(); Tropicbirds.Fly(F, p[0], p[1], p[2], 1.35, d);
                    Flap = .12 * Math.Sin(Tt * 2.2) * (Math.Sin(Tt * .37) > .6 ? 1 : 0); Fold = 0;
                    if (hov && Cd <= 0 && !Held && (Want || Rand() < .6))
                    {
                        double ux = ftn.Sx - ftn.X, uz = ftn.Sz - ftn.Z, L = TerraMath.JsHypot(ux, uz);
                        if (L == 0 || double.IsNaN(L)) L = 1;   // ||1
                        Wp = new[] { ftn.Sx + ux / L, WA + 1.4, ftn.Sz + uz / L }; St = Doing.Stoop; Tries++; Want = false;
                    }
                }
                else if (St == Doing.Stoop || St == Doing.Wait)
                {
                    if (St == Doing.Stoop)
                    {
                        Fold = .7; Flap = 0;
                        if (Tropicbirds.Fly(F, Wp[0], Wp[1], Wp[2], 3, d)) { St = Doing.Wait; U = 0; }
                    }
                    else
                    {
                        U += d; Fold = 0; Flap = .25 * Math.Sin(Tt * 5);
                        double a = U * 2.4; Tropicbirds.Fly(F, Wp[0] + Math.Cos(a) * .35, Wp[1], Wp[2] + Math.Sin(a) * .35, 1.3, d);
                    }
                    if ((fs == Tropicbirds.Doing.Up || fs == Tropicbirds.Doing.ToNest) && ftn.Fish > 0) { St = Doing.Chase; U = 0; }
                    else if (fs == Tropicbirds.Doing.Loop || fs == Tropicbirds.Doing.Feed || U > 12) Quit(true);
                }
                else if (St == Doing.Chase || St == Doing.Tug)
                {
                    double c = Math.Cos(B.H), s2 = Math.Sin(B.H);
                    double px = B.X - c * .42, py = B.Y + .2, pz = B.Z - s2 * .42;
                    if (fs == Tropicbirds.Doing.Feed || !(ftn.Fish > 0)) Quit(true);
                    else if (St == Doing.Chase)
                    {
                        Fold = .3; Flap = .5 * Math.Sin(Tt * 9); U += d;
                        if (Tropicbirds.Fly(F, px, py, pz, 3.4, d) || TerraMath.JsHypot(F.X - px, F.Y - py, F.Z - pz) < .1) { St = Doing.Tug; U = 0; }
                        else if (U > 5) Quit(true);
                    }
                    else
                    {
                        U += d; F.X = px; F.Y = py; F.Z = pz; F.H = B.H; F.Pitch = -.22; F.Bank = .15 * Math.Sin(Tt * 7); Fold = 0; Flap = .6 * Math.Sin(Tt * 13);
                        if (near && Rand() < d * 3) Tone?.Invoke(2500, .05, .01, "square", -700, 0);
                        if (U >= .8)
                        {
                            double bl = .14 * Tropicbirds.SIZE * ftn.K;
                            Fish = new Prey { X = B.X + c * bl, Y = B.Y + .01, Z = B.Z + s2 * bl, Vx = c * .8, Vy = .25, Vz = s2 * .8, H = B.H, Sp = 0 };
                            ftn.Fish = 0; ftn.St = Tropicbirds.Doing.ToSea; ftn.U = 0; Drops++; St = Doing.Grab; U = 0;
                            if (near) Tone?.Invoke(2200, .09, .02, "square", -400, 0);
                        }
                    }
                }
                else if (St == Doing.Grab)
                {
                    var f = Fish; U += d;
                    if (f.Y > WA + .12)
                    {
                        f.Vy -= 4 * d; f.X += f.Vx * d; f.Y += f.Vy * d; f.Z += f.Vz * d; f.Sp += d * 9;
                        if (f.Y < WA + .12) f.Y = WA + .12;
                    }
                    if (U < .4)
                    {
                        Fold = 0; Flap = .7 * Math.Sin(Tt * 12);
                        Tropicbirds.Fly(F, F.X - Math.Cos(F.H) * .5, F.Y + .25, F.Z - Math.Sin(F.H) * .5, 1.2, d);
                    }
                    else
                    {
                        Fold = .6; Flap = .3 * Math.Sin(Tt * 10);
                        var bl = Bill(F); Tropicbirds.Fly(F, F.X + (f.X - bl[0]), Math.Max(WA + .2, F.Y + (f.Y - bl[1])), F.Z + (f.Z - bl[2]), 3.8, d);
                    }
                    var b2 = Bill(F);
                    if (U >= .4 && TerraMath.JsHypot(b2[0] - f.X, b2[1] - f.Y, b2[2] - f.Z) < .14 || U > 3)
                    {
                        Held = true; Fish = null; Caught++; Quit(false);
                        if (!Said && near && kk > .5)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                    }
                }
                else if (St == Doing.Climb)
                {
                    var p = Loop(); Fold = 0; Flap = .5 * Math.Sin(Tt * 6);
                    if (Tropicbirds.Fly(F, p[0], p[1], p[2], 1.7, d) || F.Y > WA + 3.3) { St = Doing.Soar; if (Held) Sw = 1.5; }
                }
                MinUp = Math.Min(MinUp, F.Y - Math.Max(WA, land.Underfoot(F.X, F.Z)));
            }
            Shown = true;
            Compose(F.X, F.Y, F.Z, 0, -F.H, 0, 1); TurnX(-F.Bank); TurnZ(F.Pitch); Scale(S); Array.Copy(m, BodyM, 16);
            double fl = Flap, fo = Fold;
            Move(.015, .015, 0); TurnY(-.7 * fo); TurnX(-fl - .06); Array.Copy(m, WingRM, 16);
            Array.Copy(BodyM, m, 16); Move(.015, .015, 0); TurnY(.7 * fo); TurnX(fl + .06); Array.Copy(m, WingLM, 16);
            if (Held) { Array.Copy(BodyM, m, 16); Move(.17, 0, 0); TurnY(1.4); TurnZ(.2 * Math.Sin(Tt * 16)); Array.Copy(m, FishM, 16); FishShown = true; }
            else if (Fish != null) { var f = Fish; Compose(f.X, f.Y, f.Z, f.Sp, -f.H, 0, Tropicbirds.SIZE * kk); Array.Copy(m, FishM, 16); FishShown = true; }
            else FishShown = false;
        }
    }
}
