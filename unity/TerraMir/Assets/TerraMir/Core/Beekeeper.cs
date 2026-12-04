// The beekeeper of the restored apiary on the Far land (step U421), the prototype's updateBk349 (BKR, bkP, bkOff, bkFW, bkRoofPos,
// bkPose, bkStep, bkPuff, bkArmTo, bkDraw): while the old apiary is restored and finished and not under the clouds, its six hive
// roofs stand on the hives. By day (eve under .5), not in rain over .4, with the camera within 40 and the view within 20 of the
// building, the beekeeper (in a white suit, veiled hat and gloves) waits inside the hut 1.5 to 3.5 s, then walks .5 a second
// from the door down the aisle to a hive (the first at random, then one to three hives on), works it 8.6 s (three puffs of smoke
// from his smoker, the roof lifted aside, a honey frame drawn up, turned and looked at, put back, the roof back on), carries a
// frame back to the door and waits inside 3 to 6 s. In the building's frame, which never turns; the figure leans forward about
// its feet. The chronicle notes him at work. Looks and sound only: nothing is saved. Drawn as three.js matrices: the roofs, the
// smoke puffs, the figure, arms reaching from the shoulders to the hands (turned to look at them), gloves, smoker and frame.
using System;

namespace TerraMir.Core
{
    public sealed class Beekeeper
    {
        public const string CHRON = "bk349";        // «На пасеке Дальней земли работает пасечник»
        public const int PN = 12;                   // BK_PN
        public enum Doing { Off, In, Go, Work, Back }
        static readonly double[] ROW = { -.62, .3 }, DOOR = { -1.1, -.5 }, PUFF = { .35, .95, 1.55 };   // BK_ROW, BK_DOOR, BK_PUFF
        const double AISLE = -.3;                   // BK_AISLE
        public static readonly int PUFF_COL = 0xe4e4de;   // the smoke (at .6, see-through Lambert)
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, RainK = () => 0;   // eve; weather.k while it rains (not a storm), else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<string, bool> ChronOnce;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Puff { public double A = 9, L = 1, X, Y, Z, Vx, Vy, Vz; }

        // BKR
        public Doing St;
        public double T, Dur, X, Z, Ry, WalkT, Sc = 1;
        public int Q = -1, Pi, Pn, Cyc, Puffs, Lifts, Frames;
        public bool Carry;
        public double[][] Path;
        public double[] P = new double[3];
        public readonly Puff[] Pf = new Puff[PN];
        // drawn: NRoof roofs at RoofM; NPuff puffs at PuffM; while FigShown the figure at FigM, the arms at ArmM, the gloves at
        // GloveM, the smoker at SmokerM, and while FrameShown the honey frame at FrameM
        public int NRoof, NPuff;
        public bool FigShown, FrameShown;
        public readonly double[][] RoofM = new double[6][], PuffM = new double[PN][], ArmM = { new double[16], new double[16] }, GloveM = { new double[16], new double[16] };
        public readonly double[] FigM = new double[16], SmokerM = new double[16], FrameM = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Beekeeper(LandShape land, Lands lands, Construction sites, int seed = 349)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < PN; k++) { Pf[k] = new Puff(); PuffM[k] = new double[16]; }
            for (int k = 0; k < 6; k++) RoofM[k] = new double[16];
        }

        // bkOff()
        public void Off()
        {
            St = Doing.Off; T = 0; Carry = false; Path = null; FigShown = FrameShown = false;
            foreach (var p in Pf) p.A = 9;
            NPuff = 0;
        }

        // bkFW(v, lean): the figure's frame to the world
        double[] FW(double v0, double v1, double v2, double lean)
        {
            double c = Math.Cos(lean), s = Math.Sin(lean), y = v1 * c - v2 * s, z = v2 * c + v1 * s, cr = Math.Cos(Ry), sr = Math.Sin(Ry);
            return new[] { P[0] + (X + v0 * cr + z * sr) * Sc, P[1] + (.05 + y) * Sc, P[2] + (Z - v0 * sr + z * cr) * Sc };
        }

        // bkRoofPos(q, a): the roof of hive q in the building's frame, on the hive (a 0) or on the ground in the aisle (a 1), and its turn
        static double[] RoofPos(int q, double a)
        {
            var h = ApiaryBees.HV[q]; double zr = ROW[q < 3 ? 0 : 1], sd = q % 3 == 2 ? -1 : 1, u = TerraMath.SStep(0, 1, a);
            return new[] { h[0] + sd * .34 * u, .45 + (.06 - .45) * u + Math.Sin(Math.PI * a) * .22, h[1] + (zr + .06 - h[1]) * u, sd * .5 * u };
        }

        sealed class Pose { public double Lean, Fr, Ra; public double[] L, R, F; }

        // bkPose(): the lean, the hands (world), the frame and the roof of the hive being worked
        Pose GetPose()
        {
            double W = T; bool work = St == Doing.Work;
            double ra = work ? TerraMath.SStep(1.8, 2.8, W) * (1 - TerraMath.SStep(6.9, 7.9, W)) : 0;
            bool mov = work && (W > 1.75 && W < 2.85 || W > 6.85 && W < 7.95);
            double lean = work ? .12 + .25 * (TerraMath.SStep(1.6, 1.9, W) - TerraMath.SStep(2.7, 3.0, W)) + .2 * (TerraMath.SStep(2.9, 3.1, W) - TerraMath.SStep(3.7, 3.9, W))
                + .25 * (TerraMath.SStep(6.7, 7.0, W) - TerraMath.SStep(7.8, 8.1, W)) : .05;
            var s = new Pose { Lean = lean, Ra = ra, L = FW(-.12, .14, .03, lean), R = FW(.12, .15, .05, lean) };
            if (work)
            {
                if (W < 1.8)
                {
                    double sq = 0;
                    foreach (var p in PUFF) if (W > p - .15 && W < p + .1) { sq = .03; break; }
                    s.R = FW(.07, .27 - sq, .2, lean);
                }
                if (mov)
                {
                    var r = RoofPos(Q, ra); double cr = Math.Cos(Ry), sr = Math.Sin(Ry), wx = P[0] + r[0] * Sc, wy = P[1] + (r[1] + .06) * Sc, wz = P[2] + r[2] * Sc;
                    s.L = new[] { wx - cr * .19 * Sc, wy, wz + sr * .19 * Sc }; s.R = new[] { wx + cr * .19 * Sc, wy, wz - sr * .19 * Sc };
                }
                if (W >= 3.0)
                {
                    var h = ApiaryBees.HV[Q]; double[] hold = FW(-.03, .42, .22, lean), low = FW(-.13, .2, .08, lean);
                    double d = TerraMath.SStep(6.4, 6.8, W), hx = P[0] + h[0] * Sc, hy = P[1] + (.42 + .22 * TerraMath.SStep(3.0, 3.4, W)) * Sc, hz = P[2] + h[1] * Sc, k = TerraMath.SStep(3.3, 3.8, W);
                    double[] hv = { hx * 1 + hy * 0 + hz * 0, hx * 0 + hy * 1 + hz * 0, hx * 0 + hy * 0 + hz * 1 };   // (hx*(i===0)+hy*(i===1)+hz*(i===2))
                    var F = new double[3];
                    for (int i = 0; i < 3; i++) { F[i] = hv[i] * (1 - k) + hold[i] * k; F[i] = F[i] * (1 - d) + low[i] * d; }
                    s.F = F; s.Fr = Math.Sin((W - 3.8) * 1.6) * .6 * TerraMath.SStep(3.8, 4.2, W) * (1 - d);
                    if (W < 6.85 || W > 7.95) s.L = (double[])F.Clone();
                    if (W > 3.3 && W < 6.6) s.R = FW(.08, .34, .2, lean);
                }
            }
            else if (Carry) { s.F = FW(-.13, .2, .08, lean); s.L = (double[])s.F.Clone(); }
            return s;
        }

        double[][] PathTo(int q, bool back)
        {
            var h = ApiaryBees.HV[q]; double zr = ROW[q < 3 ? 0 : 1];
            return back ? new[] { new[] { h[0], zr }, new[] { AISLE, zr }, new[] { DOOR[0], DOOR[1] } } : new[] { new[] { DOOR[0], DOOR[1] }, new[] { AISLE, zr }, new[] { h[0], zr } };
        }

        // bkStep(dt)
        void Step(double dt)
        {
            T += dt;
            if (St == Doing.Off) { St = Doing.In; T = 0; Dur = 1.5 + Rand() * 2; }
            if (St == Doing.In && T >= Dur)
            {
                Q = Q < 0 ? (int)Math.Floor(Rand() * 6) : (Q + 1 + (int)Math.Floor(Rand() * 3)) % 6;
                Path = PathTo(Q, false); Pi = 1; X = DOOR[0]; Z = DOOR[1]; St = Doing.Go; T = 0; Carry = false;
            }
            if (St == Doing.Go || St == Doing.Back)
            {
                double r = .5 * dt; WalkT += dt;
                while (r > 0 && Pi < Path.Length)
                {
                    var p = Path[Pi]; double dx = p[0] - X, dz = p[1] - Z, d = TerraMath.JsHypot(dx, dz);
                    if (d > 1e-4) Ry = Math.Atan2(dx, dz);
                    if (d <= r) { X = p[0]; Z = p[1]; r -= d; Pi++; } else { X += dx / d * r; Z += dz / d * r; r = 0; }
                }
                if (Pi >= Path.Length)
                {
                    if (St == Doing.Go) { St = Doing.Work; T = 0; Pn = 0; Ry = Math.PI; }
                    else { St = Doing.In; T = 0; Dur = 3 + Rand() * 3; Carry = false; Cyc++; }
                }
            }
            if (St == Doing.Work)
            {
                while (Pn < PUFF.Length && T >= PUFF[Pn]) { Pn++; DoPuff(); }
                if (T >= 1.8 && T - dt < 1.8) Lifts++;
                if (T >= 3.0 && T - dt < 3.0) Frames++;
                if (T >= 8.6) { Path = PathTo(Q, true); Pi = 1; St = Doing.Back; T = 0; Carry = true; }
            }
        }

        // bkPuff(): three puffs from the smoker's nozzle, each taking the oldest slot
        void DoPuff()
        {
            Puffs++; var s = GetPose(); var n = FW(.07, .36, .24, s.Lean); double cr = Math.Cos(Ry), sr = Math.Sin(Ry);
            for (int e = 0; e < 3; e++)
            {
                var p = Pf[0];
                for (int i = 1; i < PN; i++) if (Pf[i].A / Pf[i].L > p.A / p.L) p = Pf[i];
                p.A = 0; p.L = 1.8 + Rand() * .7; p.X = n[0]; p.Y = n[1]; p.Z = n[2];
                p.Vx = sr * (.22 + e * .05) + (Rand() - .5) * .06; p.Vz = cr * (.22 + e * .05) + (Rand() - .5) * .06; p.Vy = .08 + e * .03;
            }
            if (TerraMath.JsHypot(n[0] - CamX(), n[2] - CamZ()) < 6 && CamDist() < 45 && CamDist() < 18) Tone?.Invoke(110, .3, .006, "triangle", 70, 0);
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0;
            e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }

        // Matrix4.compose(position, quaternion (qx, qy, qz, qw), scale)
        static void Compose(double[] e, double x, double y, double z, double qx, double qy, double qz, double qw, double sx, double sy, double sz)
        {
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(e, (1 - (yy + zz)) * sx, (xy + wz) * sx, (xz - wy) * sx, (xy - wz) * sy, (1 - (xx + zz)) * sy, (yz + wx) * sy, (xz + wy) * sz, (yz - wx) * sz, (1 - (xx + yy)) * sz, x, y, z);
        }

        // Object3D.updateMatrix with Euler (rx, ry, rz) in the order 'XYZ' (yxz false) or 'YXZ' (yxz true)
        static void PutE(double[] e, double x, double y, double z, double rx, double ry, double rz, bool yxz, double sc)
        {
            double c1 = Math.Cos(rx / 2), c2 = Math.Cos(ry / 2), c3 = Math.Cos(rz / 2), s1 = Math.Sin(rx / 2), s2 = Math.Sin(ry / 2), s3 = Math.Sin(rz / 2);
            double qx, qy, qz, qw;
            if (yxz) { qx = s1 * c2 * c3 + c1 * s2 * s3; qy = c1 * s2 * c3 - s1 * c2 * s3; qz = c1 * c2 * s3 - s1 * s2 * c3; qw = c1 * c2 * c3 + s1 * s2 * s3; }
            else { qx = s1 * c2 * c3 + c1 * s2 * s3; qy = c1 * s2 * c3 - s1 * c2 * s3; qz = c1 * c2 * s3 + s1 * s2 * c3; qw = c1 * c2 * c3 - s1 * s2 * s3; }
            Compose(e, x, y, z, qx, qy, qz, qw, sc, sc, sc);
        }

        // bkArmTo(arm, glove, shoulder, hand): the arm halfway between, its z turned to the hand (Object3D.lookAt: Matrix4.lookAt
        // (hand, middle, up y) made a quaternion), stretched to the length; the glove at the hand turned ry
        void ArmTo(double[] am, double[] gm, double[] sh, double[] h)
        {
            double dx = h[0] - sh[0], dy = h[1] - sh[1], dz = h[2] - sh[2], d = Math.Max(.02, TerraMath.JsHypot(dx, dy, dz));
            double mx = (sh[0] + h[0]) / 2, my = (sh[1] + h[1]) / 2, mz = (sh[2] + h[2]) / 2;
            double zx = h[0] - mx, zy = h[1] - my, zz = h[2] - mz;
            if (zx * zx + zy * zy + zz * zz == 0) zz = 1;
            Norm(ref zx, ref zy, ref zz);
            double xx = 1 * zz - 0 * zy, xy = 0 * zx - 0 * zz, xz = 0 * zy - 1 * zx;   // up (0, 1, 0) × z
            if (xx * xx + xy * xy + xz * xz == 0) { zz += .0001; Norm(ref zx, ref zy, ref zz); xx = 1 * zz - 0 * zy; xy = 0 * zx - 0 * zz; xz = 0 * zy - 1 * zx; }
            Norm(ref xx, ref xy, ref xz);
            double yx = zy * xz - zz * xy, yy = zz * xx - zx * xz, yz = zx * xy - zy * xx;   // z × x
            // Quaternion.setFromRotationMatrix: m11 xx, m12 yx, m13 zx; m21 xy, m22 yy, m23 zy; m31 xz, m32 yz, m33 zz
            double m11 = xx, m12 = yx, m13 = zx, m21 = xy, m22 = yy, m23 = zy, m31 = xz, m32 = yz, m33 = zz, tr = m11 + m22 + m33, qx, qy, qz, qw;
            if (tr > 0) { double s = .5 / Math.Sqrt(tr + 1.0); qw = .25 / s; qx = (m32 - m23) * s; qy = (m13 - m31) * s; qz = (m21 - m12) * s; }
            else if (m11 > m22 && m11 > m33) { double s = 2.0 * Math.Sqrt(1.0 + m11 - m22 - m33); qw = (m32 - m23) / s; qx = .25 * s; qy = (m12 + m21) / s; qz = (m13 + m31) / s; }
            else if (m22 > m33) { double s = 2.0 * Math.Sqrt(1.0 + m22 - m11 - m33); qw = (m13 - m31) / s; qx = (m12 + m21) / s; qy = .25 * s; qz = (m23 + m32) / s; }
            else { double s = 2.0 * Math.Sqrt(1.0 + m33 - m11 - m22); qw = (m21 - m12) / s; qx = (m13 + m31) / s; qy = (m23 + m32) / s; qz = .25 * s; }
            Compose(am, mx, my, mz, qx, qy, qz, qw, Sc, Sc, d);
            PutE(gm, h[0], h[1], h[2], 0, Ry, 0, false, Sc);
        }

        // Vector3.normalize: times 1 / length (or 1)
        static void Norm(ref double x, ref double y, ref double z)
        {
            double l = Math.Sqrt(x * x + y * y + z * z), f = 1 / (l != 0 ? l : 1);
            x *= f; y *= f; z *= f;
        }

        // bkDraw(dt)
        void Draw(double dt)
        {
            bool show = St == Doing.Go || St == Doing.Work || St == Doing.Back; var s = show ? GetPose() : null;
            for (int q = 0; q < 6; q++)
            {
                var r = RoofPos(q, s != null && q == Q ? s.Ra : 0);
                PutE(RoofM[q], P[0] + r[0] * Sc, P[1] + r[1] * Sc, P[2] + r[2] * Sc, 0, r[3], 0, false, Sc);
            }
            NRoof = 6;
            int n = 0;
            foreach (var p in Pf)
            {
                if (p.A >= p.L) continue;
                p.A += dt; p.X += p.Vx * dt; p.Y += p.Vy * dt; p.Z += p.Vz * dt; p.Vx *= .97; p.Vz *= .97;
                double u = p.A / p.L;
                if (u >= 1) continue;
                PutE(PuffM[n++], p.X, p.Y, p.Z, p.A, p.A * .7, 0, false, (.6 + u * 1.6) * (1 - TerraMath.SStep(.7, 1, u)) * Sc);
            }
            NPuff = n;
            if (!show) { FigShown = FrameShown = false; return; }
            bool walk = St != Doing.Work;
            double bob = walk ? Math.Abs(Math.Sin(WalkT * 7)) * .018 : 0, sw = walk ? Math.Sin(WalkT * 7) * .05 : 0;
            PutE(FigM, P[0] + X * Sc, P[1] + (.05 + bob) * Sc, P[2] + Z * Sc, s.Lean, Ry, 0, true, Sc); FigShown = true;
            double[] L = walk && !Carry ? FW(-.12, .14, .03 + sw, s.Lean) : s.L, R = walk ? FW(.12, .15, .05 - sw, s.Lean) : s.R;
            L[1] += bob * Sc; R[1] += bob * Sc;
            ArmTo(ArmM[0], GloveM[0], FW(-.1, .29 + bob, 0, s.Lean), L); ArmTo(ArmM[1], GloveM[1], FW(.1, .29 + bob, 0, s.Lean), R);
            PutE(SmokerM, R[0], R[1] - .01 * Sc, R[2], St == Doing.Work && T < 1.8 ? .5 : 0, Ry, 0, false, Sc);
            FrameShown = s.F != null;
            if (FrameShown) PutE(FrameM, s.F[0], s.F[1] + bob * Sc, s.F[2], 0, Ry + s.Fr, 0, false, Sc);
        }

        // updateBk349(dt, t)
        public void Update(double dt, double t)
        {
            var b = sites.List.Find(x => x.T == "apiary" && x.Done && !x.Ruin);   // APB.k
            if (b == null || lands.Hidden(land.Idx(b.I, b.J))) { NRoof = 0; if (St != Doing.Off) Off(); return; }
            P = Evening.Origin(land, b, out _); Sc = 1;   // the building mesh's scale: 1 (it grows in only with the build animations)
            bool on = Eve() < .5 && !(RainK() > .4) && CamDist() < 40 && TerraMath.JsHypot(P[0] - CamX(), P[2] - CamZ()) < 20;
            if (!on) { if (St != Doing.Off) Off(); }
            else { Step(dt); if (St == Doing.Work) ChronOnce?.Invoke(CHRON); }
            Draw(dt);
        }
    }
}
