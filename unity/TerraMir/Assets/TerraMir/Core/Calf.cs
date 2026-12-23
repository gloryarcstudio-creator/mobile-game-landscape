// The calf at a farm (step U417), the prototype's updateCalf219, in late spring or early summer (the page's spring past .15 or
// summer before .35; the Unity world is always summer, so summer before .35), by day (eve under .7), with the camera within 40.
// Every 4 s while it is off it looks for a mother: the placed cow (Core/Cows) nearest the view within 14 that shows on the
// screen (calfNow() takes any placed cow). The calf, red-pied with long legs and no horns, grows in .3 behind her (beside her
// when that is not her meadow's level ground). follow: it trots (.6 a second when over .5 away, else .45) to a spot .3 behind
// her and .17 to her camera side (the other side, straight behind, or where it stands when those are not her level meadow),
// and when there faces her way; frolic (when its clock runs out, every 7 to 12 s, within .4 of the spot): three bucks of .45 s,
// each a hop of .14 to her level meadow within 1.1 of her (not nearer than .22), its rump kicked up, and three times in five
// a thin moo near the view; nurse (every 16 to 24 s, within .25 of the spot, when her flank on either side is her level
// meadow): 4.5 s at her flank on that side, head up under the udder, butting, its tail wagging fast; she is held still (her
// aim is where she stands, her wait at least 1 s). It fades out over .8 s when the season, the hour or the view no longer
// fit, the view is over 25 from her or she is gone, and looks again 8 s later. The first time it is near the view the
// chronicle notes it, with a message. Milking (v122) is not ported, so she is never milked. Looks and sound only: not saved.
// Positions are on the grid; the drawing adds the ground's warp. Drawn: the calf and its tail at their three.js matrices.
using System;

namespace TerraMir.Core
{
    public sealed class Calf
    {
        public const string CHRON = "calf1";       // «Весной у коровы на ферме появился телёнок»
        public const string SEEN_T = "У коровы на ферме появился телёнок";
        public enum Doing { Follow, Frolic, Nurse }
        public Func<double> Rand;                  // Math.random
        public Func<double> Eve;                   // eve
        public Func<double> Phase;                 // seasonPos() % 1 in summer (summerPhase325)
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;   // tone(f, dur, vol, type, end f, delay)

        // CLF
        public bool On, Said, Force;
        public Cow Mum;
        public Doing St = Doing.Follow;
        public double G, X, Z, Rot, U, Dur = 1, NxF = 8, NxN = 14, Hx, Hz, Tx, Tz, Pitch, Lift, Wag = .4, Cool;
        public int Hop, Bucks, Nurses, Side;
        public string Why = "";
        // drawn while Shown: the calf (aniD: Euler YXZ (pitch, turn, 0), the size) and its tail (hung at (0, .26, -.125), Euler
        // (.25, 0, wag)) as three.js matrices
        public bool Shown;
        public readonly double[] BodyM = new double[16], TailM = new double[16];
        readonly double[] x4 = new double[16], t4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Cows cows; readonly Flock flock;

        public Calf(LandShape land, Lands lands, Cows cows, Flock flock, int seed = 219)
        {
            this.land = land; this.lands = lands; this.cows = cows; this.flock = flock;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // the new world's reset: off, looked for 6 s on
        public void Reset() { On = false; Mum = null; G = 0; Cool = 6; Shown = false; }

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);
        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        // clfWant()
        public bool Want() => (Phase != null ? Phase() : 0) < .35 && (Eve != null ? Eve() : 0) < .7 && CamDist() < 40;

        // clfLand(x, z, h): her level meadow
        bool OnLand(double x, double z, Cow h)
        {
            int c = CellAt(x, z);
            return c >= 0 && flock.Land(c, h.B) && Math.Abs(land.StandY(x, z) - land.StandY(h.X, h.Z)) < .06;
        }

        // clfMum(any)
        Cow FindMum(bool any)
        {
            Cow best = null; double bd = 1e9;
            foreach (var h in cows.List)
            {
                if (h.B == null || !h.Ok || lands.Hidden(CellAt(h.X, h.Z))) continue;
                double d = TerraMath.JsHypot(h.X - CamX(), h.Z - CamZ());
                if (!any)
                {
                    if (d > 14) continue;
                    var v = Project != null ? Project(h.X + TerraMath.Wdx(h.X, h.Z), land.StandY(h.X, h.Z) + .2, h.Z + TerraMath.Wdz(h.X, h.Z)) : new double[3];
                    if (v[2] >= 1 || Math.Abs(v[0]) > .9 || Math.Abs(v[1]) > .9) continue;
                }
                if (d < bd) { bd = d; best = h; }
            }
            return best;
        }

        // clfStart(any): 1 when it starts, else Why says why not
        public bool Start(bool any)
        {
            Why = "";
            if (On) { Why = "busy"; return false; }
            if (!any && !Want()) { Why = "want"; return false; }
            var h = FindMum(any);
            if (h == null) { Why = "nocow"; return false; }
            double fx = Math.Sin(h.Rot), fz = Math.Cos(h.Rot), x = h.X - fx * .3, z = h.Z - fz * .3;
            if (!OnLand(x, z, h)) { x = h.X; z = h.Z; }
            On = true; G = 0; Mum = h; X = x; Z = z; Rot = h.Rot; St = Doing.Follow; U = 0;
            Dur = 1 + Rand(); NxF = 3 + Rand() * 3; NxN = 9 + Rand() * 5;
            Hop = 0; Pitch = 0; Lift = 0; Force = any; Said = false;
            return true;
        }

        void Next(Doing st, double dur) { St = st; U = 0; Dur = dur; }

        // clfMoo()
        void Moo()
        {
            if (NearCam(CellAt(X, Z)) && CamDist() < 34 && !ReducedMotion)
            {
                Tone?.Invoke(300, .4, .009, "sawtooth", 250, 0);
                Tone?.Invoke(150, .45, .007, "triangle", 120, .05);
            }
        }

        static void TurnTo(Calf h, double dx, double dz, double k)
        {
            double da = Math.Atan2(dx, dz) - h.Rot;
            while (da > Math.PI) da -= 2 * Math.PI;
            while (da < -Math.PI) da += 2 * Math.PI;
            h.Rot += da * Math.Min(1, k);
        }

        // nbU(): the way from the camera's target to the camera, on the ground
        void NbU(out double ux, out double uz)
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            ux = dx / l; uz = dz / l;
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0;
            e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }

        // three.js's Matrix4.multiply (a = a · b), column by column
        void Mul(double[] a, double[] b)
        {
            var c = t4; Array.Copy(a, c, 16);
            for (int j = 0; j < 4; j++)
                for (int r = 0; r < 4; r++)
                    a[j * 4 + r] = c[r] * b[j * 4] + c[4 + r] * b[j * 4 + 1] + c[8 + r] * b[j * 4 + 2] + c[12 + r] * b[j * 4 + 3];
        }

        // updateCalf219(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                if ((Cool -= dt) <= 0) { Cool = 4; if (Want()) Start(false); }
                if (G > 0) G = 0;
                Shown = false; return;
            }
            var h = Mum;
            bool gone = h == null || h.B == null || !h.Ok || !Force && (!Want() || TerraMath.JsHypot(h.X - CamX(), h.Z - CamZ()) > 25);
            if (gone)
            {
                G -= dt / .8;
                if (G <= 0) { On = false; Mum = null; Cool = 8; Shown = false; return; }
            }
            else G = Math.Min(1, G + dt);
            double m = ReducedMotion ? .4 : 1, bob = 0, pitch = 0, lift = 0, wag = .4;
            if (h != null && !gone)
            {
                double fx = Math.Sin(h.Rot), fz = Math.Cos(h.Rot);
                NbU(out double cu0, out double cu1);
                double sg = Math.Cos(h.Rot) * cu0 - Math.Sin(h.Rot) * cu1 >= 0 ? 1 : -1, rx = Math.Cos(h.Rot) * sg, rz = -Math.Sin(h.Rot) * sg;
                U += dt;
                if (St == Doing.Follow)
                {
                    NxF -= dt; NxN -= dt; Side = 0;
                    double tx = h.X - fx * .3 + rx * .17, tz = h.Z - fz * .3 + rz * .17;
                    if (!OnLand(tx, tz, h))
                    {
                        tx = h.X - fx * .3 - rx * .17; tz = h.Z - fz * .3 - rz * .17;
                        if (!OnLand(tx, tz, h))
                        {
                            tx = h.X - fx * .3; tz = h.Z - fz * .3;
                            if (!OnLand(tx, tz, h)) { tx = X; tz = Z; }
                        }
                    }
                    double dx = tx - X, dz = tz - Z, d = TerraMath.JsHypot(dx, dz);
                    if (d > .1)
                    {
                        double sp = Math.Min(d, (d > .5 ? .6 : .45) * dt), nx = X + dx / d * sp, nz = Z + dz / d * sp;
                        if (OnLand(nx, nz, h) || !OnLand(X, Z, h)) { X = nx; Z = nz; }
                        TurnTo(this, dx, dz, dt * 6); bob = Math.Abs(Math.Sin(t * 12)) * .014 * m;
                    }
                    else { double da = h.Rot - Rot; da = Math.Atan2(Math.Sin(da), Math.Cos(da)); Rot += da * Math.Min(1, dt * 1.5); }
                    if (NxN <= 0 && d < .25 && h.Milk == 0 && (OnLand(h.X + fx * .04 + rx * .15, h.Z + fz * .04 + rz * .15, h) || OnLand(h.X + fx * .04 - rx * .15, h.Z + fz * .04 - rz * .15, h)))
                    {
                        Side = OnLand(h.X + fx * .04 + rx * .15, h.Z + fz * .04 + rz * .15, h) ? 1 : -1;
                        Next(Doing.Nurse, 4.5); Nurses++; NxN = 16 + Rand() * 8; NxF = Math.Max(NxF, 5);
                    }
                    else if (NxF <= 0 && d < .4)
                    {
                        Next(Doing.Frolic, 3 * .45); Hop = -1; Bucks++; NxF = 7 + Rand() * 5;
                        if (Rand() < .6) Moo();
                    }
                }
                else if (St == Doing.Frolic)
                {
                    int k = (int)Math.Min(2, Math.Floor(U / .45)); double e = Math.Min(1, (U - k * .45) / .45);
                    if (Hop != k)
                    {
                        Hop = k; Hx = X; Hz = Z; bool found = false; double bx = 0, bz = 0;
                        for (int q = 0; q < 8; q++)
                        {
                            double a = Rot + (Rand() - .5) * 2.2 + (TerraMath.JsHypot(X - h.X, Z - h.Z) > .8 ? Math.PI : 0), x = X + Math.Sin(a) * .14, z = Z + Math.Cos(a) * .14;
                            if (OnLand(x, z, h) && TerraMath.JsHypot(x - h.X, z - h.Z) < 1.1 && TerraMath.JsHypot(x - h.X, z - h.Z) > .22) { bx = x; bz = z; found = true; break; }
                        }
                        if (!found) { bx = X; bz = Z; }
                        Tx = bx; Tz = bz;
                        if (TerraMath.JsHypot(Tx - X, Tz - Z) > .01) Rot = Math.Atan2(Tx - X, Tz - Z);
                    }
                    double s2 = e * e * (3 - 2 * e); X = Hx + (Tx - Hx) * s2; Z = Hz + (Tz - Hz) * s2;
                    lift = Math.Sin(Math.PI * e) * .065 * m; pitch = (e < .4 ? -.22 * Math.Sin(Math.PI * e / .4) : .38 * Math.Sin(Math.PI * (e - .4) / .6)) * m; wag = 1;
                    if (U >= Dur) Next(Doing.Follow, 1);
                }
                else if (h.Milk != 0) Next(Doing.Follow, 1);   // she is milked (step U595)
                else
                {
                    h.Tx = h.X; h.Tz = h.Z; h.Wait = Math.Max(h.Wait, 1);
                    int sd = Side != 0 ? Side : 1;
                    double tx = h.X + fx * .04 + rx * .15 * sd, tz = h.Z + fz * .04 + rz * .15 * sd, dx = tx - X, dz = tz - Z, d = TerraMath.JsHypot(dx, dz);
                    if (d > .03 && U < 1.2)
                    {
                        double sp = Math.Min(d, .45 * dt); X += dx / d * sp; Z += dz / d * sp; TurnTo(this, dx, dz, dt * 6);
                        bob = Math.Abs(Math.Sin(t * 12)) * .012 * m;
                    }
                    else
                    {
                        TurnTo(this, -fx - rx * .55 * sd, -fz - rz * .55 * sd, dt * 5); pitch = -.13; wag = 1.2;
                        double bt = Math.Sin(t * 9) * .006 * m;
                        X += (tx + Math.Sin(Rot) * bt - X) * Math.Min(1, dt * 6); Z += (tz + Math.Cos(Rot) * bt - Z) * Math.Min(1, dt * 6);
                    }
                    if (U >= Dur) Next(Doing.Follow, 1);
                }
            }
            if (!Said && G >= 1 && !gone && NearCam(CellAt(X, Z)) && CamDist() < 36)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
            Pitch += (pitch - Pitch) * Math.Min(1, dt * (St == Doing.Frolic ? 30 : 6)); Lift = lift; Wag += (wag - Wag) * Math.Min(1, dt * 4);
            double g = Math.Max(.01, G) * .9;
            // compose(position, the quaternion of Euler (pitch, turn, 0, 'YXZ'), (g, g, g))
            double c1 = Math.Cos(Pitch / 2), c2 = Math.Cos(Rot / 2), c3 = Math.Cos(0 / 2.0), s1 = Math.Sin(Pitch / 2), s2q = Math.Sin(Rot / 2), s3 = Math.Sin(0 / 2.0);
            double qx = s1 * c2 * c3 + c1 * s2q * s3, qy = c1 * s2q * c3 - s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2q * c3, qw = c1 * c2 * c3 + s1 * s2q * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(BodyM, (1 - (yy + zz)) * g, (xy + wz) * g, (xz - wy) * g, (xy - wz) * g, (1 - (xx + zz)) * g, (yz + wx) * g, (xz + wy) * g, (yz - wx) * g, (1 - (xx + yy)) * g,
                X + TerraMath.Wdx(X, Z), land.StandY(X, Z) + bob + Lift, Z + TerraMath.Wdz(X, Z));
            // the tail: body · translation (0, .26, -.125) · rotation of Euler (.25, 0, swing, 'XYZ')
            Array.Copy(BodyM, TailM, 16);
            Set(x4, 1, 0, 0, 0, 1, 0, 0, 0, 1, 0, .26, -.125); Mul(TailM, x4);
            double ez = ReducedMotion ? 0 : Math.Sin(t * (Wag > .8 ? 16 : 5)) * (.15 + .4 * Wag);
            double a1 = Math.Cos(.25), b1 = Math.Sin(.25), c = Math.Cos(0.0), d1 = Math.Sin(0.0), e1 = Math.Cos(ez), f1 = Math.Sin(ez);
            double ae = a1 * e1, af = a1 * f1, be = b1 * e1, bf = b1 * f1;
            Set(x4, c * e1, af + be * d1, bf - ae * d1, -c * f1, ae - bf * d1, be + af * d1, d1, -b1 * c, a1 * c, 0, 0, 0); Mul(TailM, x4);
            Shown = true;
        }
    }
}
