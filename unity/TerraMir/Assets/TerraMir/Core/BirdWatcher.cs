// The bird watcher of the restored bird station on the Bird Island (step U422), the prototype's updateOr351 (OR, orOff, orFW,
// orLadZ, orAim, orGo, orStep, orArmTo, orDraw): while the old bird station is restored and finished and not under the clouds, its
// telescope stands on the tower's platform. By day and evening (eve under .6), not in rain over .4, with the camera within 40 and
// the view within 22 of the station, the watcher (in green, with a cap) looks through it 14 to 34 s (later 16 to 38 s): every 5 to
// 9 s (or when the bird is down) it picks a bird of the colony (step U418) in the middle of its flight and follows it, else rests
// looking over the sea. Then he walks to the ladder, climbs down .42 a second, walks to the bench, writes in the logbook 8 to 14 s,
// walks back, climbs up and looks again. In the building's frame (front +z), which never turns; the figure leans about its feet.
// The chronicle notes him on watch. Looks only: nothing is saved. Drawn as three.js matrices: the telescope, the figure, arms
// reaching from the shoulders to the hands (turned to look at them) and the hands.
using System;

namespace TerraMir.Core
{
    public sealed class BirdWatcher
    {
        public const string CHRON = "or351";        // «На вышке птичьей станции дежурит наблюдатель»
        public enum Doing { Off, Look, Walk, Down, Up, Write }
        static readonly double[] PIV = { -1.05, 2.31, -.06 }, TOP = { -1.05, .3 }, BOT = { -1.05, .9 }, SIT = { .6, .8 };   // OR_PIV, OR_TOP, OR_BOT, OR_SIT
        const double PLAT = 2.03;                   // OR_PLAT
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, RainK = () => 0;   // eve; weather.k while it rains (not a storm), else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<string, bool> ChronOnce;

        // OR
        public Doing St;
        public Doing? Next;                         // OR.next (kept after he goes off, as in the page)
        public double T, Dur, X = PIV[0], Y = PLAT, Fy = PLAT, Z = PIV[2] - .24, Ry, Lean, Yaw, Pitch = .35, TgtT, WalkT, Sc = 1, TrackSum;
        public int Tgt = -1, Pi, Looks, Climbs, Writes, Tracked, TrackN;
        public double[][] Path;
        public double[] P = new double[3];
        // drawn: while TelShown the telescope at TelM; while FigShown the figure at FigM, the arms at ArmM and the hands at HandM
        public bool TelShown, FigShown;
        public readonly double[] TelM = new double[16], FigM = new double[16];
        public readonly double[][] ArmM = { new double[16], new double[16] }, HandM = { new double[16], new double[16] };
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly SeabirdColony bcl;

        public BirdWatcher(LandShape land, Lands lands, Construction sites, SeabirdColony bcl, int seed = 351)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.bcl = bcl;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // orOff()
        public void Off() { St = Doing.Off; Path = null; FigShown = false; }

        // orFW(v, lean): the figure's frame to the world
        double[] FW(double v0, double v1, double v2, double lean)
        {
            double c = Math.Cos(lean), s = Math.Sin(lean), y = v1 * c - v2 * s, z = v2 * c + v1 * s, cr = Math.Cos(Ry), sr = Math.Sin(Ry);
            return new[] { P[0] + (X + v0 * cr + z * sr) * Sc, P[1] + (Fy + y) * Sc, P[2] + (Z - v0 * sr + z * cr) * Sc };
        }

        static double LadZ(double y) => .75 - .24 * y + .13;   // orLadZ(y)

        static bool Tracks(SeabirdColony.Bird b) => b != null && b.Fly && b.HasPy;   // b && b.st === 'fly' && b.py != null

        // orAim(dt, time): the telescope follows a flying bird of the colony, or rests looking over the sea
        void Aim(double dt, double time)
        {
            double px = P[0] + PIV[0] * Sc, py = P[1] + PIV[1] * Sc, pz = P[2] + PIV[2] * Sc, ty = .35, tw = Yaw;
            if ((TgtT -= dt) <= 0 || Tgt < 0 || Tgt >= SeabirdColony.N || !bcl.Birds[Tgt].Fly)
            {
                TgtT = 5 + Rand() * 4;
                var fl = new System.Collections.Generic.List<int>();
                if (bcl.K > .5)
                    for (int k = 0; k < SeabirdColony.N; k++) { var bk = bcl.Birds[k]; if (bk.Fly && bk.U > .15 && bk.U < .85 && bk.HasPy) fl.Add(k); }
                int nt = fl.Count > 0 ? fl[(int)Math.Floor(Rand() * fl.Count)] : -1;
                if (nt >= 0 && nt != Tgt) Tracked++;
                Tgt = nt;
            }
            var b = Tgt >= 0 ? bcl.Birds[Tgt] : null;
            if (Tracks(b))
            {
                double dx = b.Px - px, dz = b.Pz - pz, d = TerraMath.JsHypot(dx, dz);
                tw = Math.Atan2(dx, dz); ty = TerraMath.Clamp(Math.Atan2(b.Py - py, Math.Max(.5, d)), -.3, .9);
            }
            else { tw = Yaw + Math.Sin(time * .13) * dt * .15; ty = .12; }
            double dy = tw - Yaw; dy = Math.Atan2(Math.Sin(dy), Math.Cos(dy));
            Yaw += dy * Math.Min(1, dt * 2.2); Pitch += (ty - Pitch) * Math.Min(1, dt * 2.2);
            if (Tracks(b)) { TrackSum += Math.Abs(Math.Atan2(Math.Sin(tw - Yaw), Math.Cos(tw - Yaw))); TrackN++; }
        }

        void Go(double[][] path, Doing next) { Path = path; Pi = 0; St = Doing.Walk; Next = next; }   // orGo

        // orStep(dt, time)
        void Step(double dt, double time)
        {
            T += dt;
            if (St == Doing.Off) { St = Doing.Look; T = 0; Dur = 14 + Rand() * 20; Y = PLAT; }
            if (St == Doing.Look)
            {
                Aim(dt, time);
                double cr = Math.Sin(Yaw), cz = Math.Cos(Yaw);
                X = TerraMath.Clamp(PIV[0] - cr * .26, -1.4, -.7); Z = TerraMath.Clamp(PIV[2] - cz * .26, -.52, .2); Ry = Yaw; Lean = .18;
                if (T >= Dur) { Looks++; Go(new[] { new[] { TOP[0], TOP[1] } }, Doing.Down); }
                return;
            }
            if (St == Doing.Walk)
            {
                double r = .45 * dt; WalkT += dt; Lean = .05;
                while (r > 0 && Pi < Path.Length)
                {
                    var p = Path[Pi]; double dx = p[0] - X, dz = p[1] - Z, d = TerraMath.JsHypot(dx, dz);
                    if (d > 1e-4) Ry = Math.Atan2(dx, dz);
                    if (d <= r) { X = p[0]; Z = p[1]; r -= d; Pi++; } else { X += dx / d * r; Z += dz / d * r; r = 0; }
                }
                if (Pi >= Path.Length)
                {
                    St = Next ?? Doing.Off; T = 0;
                    if (St == Doing.Down || St == Doing.Up) { Ry = Math.PI; Climbs++; }
                    if (St == Doing.Write) { Ry = Math.PI; Dur = 8 + Rand() * 6; Writes++; }
                    if (St == Doing.Look) { Dur = 16 + Rand() * 22; TgtT = 0; }
                }
                return;
            }
            if (St == Doing.Down || St == Doing.Up)
            {
                Lean = .2; WalkT += dt; Y = TerraMath.Clamp(Y + (St == Doing.Up ? 1 : -1) * .42 * dt, 0, PLAT); X = TOP[0];
                Z = Y >= PLAT - .01 && St == Doing.Up ? TOP[1] : LadZ(Y);
                if (St == Doing.Down && Y <= 0) { Y = 0; Go(new[] { new[] { BOT[0], BOT[1] }, new[] { SIT[0], SIT[1] + .15 }, new[] { SIT[0], SIT[1] } }, Doing.Write); }
                else if (St == Doing.Up && Y >= PLAT) { Y = PLAT; Z = TOP[1]; Go(new[] { new[] { PIV[0], PIV[2] - .26 } }, Doing.Look); }
                return;
            }
            if (St == Doing.Write)
            {
                Lean = .22;
                if (T >= Dur) { Y = 0; Go(new[] { new[] { SIT[0], SIT[1] + .15 }, new[] { BOT[0], BOT[1] }, new[] { BOT[0], LadZ(0) } }, Doing.Up); }
            }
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

        // Object3D.updateMatrix with Euler (rx, ry, 0, 'YXZ')
        static void PutYXZ(double[] e, double x, double y, double z, double rx, double ry, double sc)
        {
            double c1 = Math.Cos(rx / 2), c2 = Math.Cos(ry / 2), c3 = Math.Cos(0 / 2.0), s1 = Math.Sin(rx / 2), s2 = Math.Sin(ry / 2), s3 = Math.Sin(0 / 2.0);
            Compose(e, x, y, z, s1 * c2 * c3 + c1 * s2 * s3, c1 * s2 * c3 - s1 * c2 * s3, c1 * c2 * s3 - s1 * s2 * c3, c1 * c2 * c3 + s1 * s2 * s3, sc, sc, sc);
        }

        // Vector3.normalize: times 1 / length (or 1)
        static void Norm(ref double x, ref double y, ref double z)
        {
            double l = Math.Sqrt(x * x + y * y + z * z), f = 1 / (l != 0 ? l : 1);
            x *= f; y *= f; z *= f;
        }

        // orArmTo(arm, hand, shoulder, hand point): the arm halfway between, its z turned to the hand (Object3D.lookAt: Matrix4.lookAt
        // (hand, middle, up y) made a quaternion), stretched to the length; the hand at the point, unturned
        void ArmTo(double[] am, double[] gm, double[] sh, double[] h)
        {
            double d = Math.Max(.02, TerraMath.JsHypot(h[0] - sh[0], h[1] - sh[1], h[2] - sh[2]));
            double mx = (sh[0] + h[0]) / 2, my = (sh[1] + h[1]) / 2, mz = (sh[2] + h[2]) / 2;
            double zx = h[0] - mx, zy = h[1] - my, zz = h[2] - mz;
            if (zx * zx + zy * zy + zz * zz == 0) zz = 1;
            Norm(ref zx, ref zy, ref zz);
            double xx = 1 * zz - 0 * zy, xy = 0 * zx - 0 * zz, xz = 0 * zy - 1 * zx;   // up (0, 1, 0) × z
            if (xx * xx + xy * xy + xz * xz == 0) { zz += .0001; Norm(ref zx, ref zy, ref zz); xx = 1 * zz - 0 * zy; xy = 0 * zx - 0 * zz; xz = 0 * zy - 1 * zx; }
            Norm(ref xx, ref xy, ref xz);
            double yx = zy * xz - zz * xy, yy = zz * xx - zx * xz, yz = zx * xy - zy * xx;   // z × x
            double m11 = xx, m12 = yx, m13 = zx, m21 = xy, m22 = yy, m23 = zy, m31 = xz, m32 = yz, m33 = zz, tr = m11 + m22 + m33, qx, qy, qz, qw;
            if (tr > 0) { double s = .5 / Math.Sqrt(tr + 1.0); qw = .25 / s; qx = (m32 - m23) * s; qy = (m13 - m31) * s; qz = (m21 - m12) * s; }
            else if (m11 > m22 && m11 > m33) { double s = 2.0 * Math.Sqrt(1.0 + m11 - m22 - m33); qw = (m32 - m23) / s; qx = .25 * s; qy = (m12 + m21) / s; qz = (m13 + m31) / s; }
            else if (m22 > m33) { double s = 2.0 * Math.Sqrt(1.0 + m22 - m11 - m33); qw = (m13 - m31) / s; qx = (m12 + m21) / s; qy = .25 * s; qz = (m23 + m32) / s; }
            else { double s = 2.0 * Math.Sqrt(1.0 + m33 - m11 - m22); qw = (m21 - m12) / s; qx = (m13 + m31) / s; qy = (m23 + m32) / s; qz = .25 * s; }
            Compose(am, mx, my, mz, qx, qy, qz, qw, Sc, Sc, d);
            Set(gm, Sc, 0, 0, 0, Sc, 0, 0, 0, Sc, h[0], h[1], h[2]);
        }

        // orDraw(time)
        void Draw(double time)
        {
            PutYXZ(TelM, P[0] + PIV[0] * Sc, P[1] + PIV[1] * Sc, P[2] + PIV[2] * Sc, -Pitch, Yaw, Sc); TelShown = true;
            if (St == Doing.Off) { FigShown = false; return; }
            bool walk = St == Doing.Walk;
            double bob = walk ? Math.Abs(Math.Sin(WalkT * 7)) * .016 : 0, sw = walk ? Math.Sin(WalkT * 7) * .05 : 0, sit = St == Doing.Write ? -.04 : 0;
            Fy = Y + .05 * (1 - Y / PLAT) + bob + sit;
            PutYXZ(FigM, P[0] + X * Sc, P[1] + Fy * Sc, P[2] + Z * Sc, Lean, Ry, Sc); FigShown = true;
            double[] L = FW(-.12, .14, .03 + sw, Lean), R = FW(.12, .14, .03 - sw, Lean);
            if (St == Doing.Look)
            {
                double cy = Math.Cos(Pitch), e0 = Math.Sin(Yaw) * cy, e1 = Math.Sin(Pitch), e2 = Math.Cos(Yaw) * cy;
                double pv0 = P[0] + PIV[0] * Sc, pv1 = P[1] + PIV[1] * Sc, pv2 = P[2] + PIV[2] * Sc;
                L = new[] { pv0 + e0 * .14 * Sc, pv1 + e1 * .14 * Sc - .01 * Sc, pv2 + e2 * .14 * Sc };
                R = new[] { pv0 - e0 * .06 * Sc, pv1 - e1 * .06 * Sc - .02 * Sc, pv2 - e2 * .06 * Sc };
            }
            else if (St == Doing.Down || St == Doing.Up) { double ph = Math.Sin(WalkT * 5) * .06; L = FW(-.1, .42 + ph, .12, Lean); R = FW(.1, .42 - ph, .12, Lean); }
            else if (St == Doing.Write) { double w = Math.Sin(time * 9) * .02; R = FW(.06 + w, .27, .24, Lean); L = FW(-.1, .26, .2, Lean); }
            ArmTo(ArmM[0], HandM[0], FW(-.1, .29, 0, Lean), L); ArmTo(ArmM[1], HandM[1], FW(.1, .29, 0, Lean), R);
        }

        // updateOr351(dt, t)
        public void Update(double dt, double t)
        {
            var b = sites.List.Find(x => x.T == "birdst" && x.Done && !x.Ruin);
            if (b == null || lands.Hidden(land.Idx(b.I, b.J))) { TelShown = false; if (St != Doing.Off) Off(); return; }
            P = Evening.Origin(land, b, out _); Sc = 1;   // the building mesh's scale: 1 (it grows in only with the build animations)
            bool on = Eve() < .6 && !(RainK() > .4) && CamDist() < 40 && TerraMath.JsHypot(P[0] - CamX(), P[2] - CamZ()) < 22;
            if (!on) { if (St != Doing.Off) { Off(); X = PIV[0]; Z = PIV[2] - .26; Y = PLAT; } }
            else { Step(dt, t); if (St == Doing.Look) ChronOnce?.Invoke(CHRON); }
            Draw(t);
        }
    }
}
