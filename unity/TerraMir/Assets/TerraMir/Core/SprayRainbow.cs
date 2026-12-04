// The rainbow in the spray of the mountain brook (step U431), the prototype's updateSpr364 (SPR, sprPick, sprSun): every 1.5 s
// the falls of the trout (step U423) are laid out again if the brook changed, and of the falls whose bottom is within 10 of the
// view the one with the biggest drop is picked (none: nothing shown); its bottom B is a sample of the brook. With the camera
// under 30 and B within 10 of the view, eight puffs of mist rise .25 from B, growing and fading in 1.6 s loops (their share mk
// follows in about a second). The rainbow is half a ring, .15 + .6 of the drop across, in the bands of the big rainbow (step
// U82); it stands .12 toward the camera from B, facing the camera and leaning back .6 of its pitch. It needs the sun (eve under
// .35, no rain or storm over .3) and the view turned away from the sun (the horizontal view direction against the sun's over .15,
// full at .5), and fades in and out (k). The chronicle once k is over .7. Looks only: nothing is saved. Drawn: the puffs as
// three.js matrices, the ring at its matrix with its opacity.
using System;

namespace TerraMir.Core
{
    public sealed class SprayRainbow
    {
        public const string CHRON = "spr364";       // «В брызгах горного ручья появилась маленькая радуга»
        public const string SEEN_T = "В брызгах водопадика на горном ручье видна маленькая радуга";
        public const int PUFFS = 8;                 // sprMist
        public const int MIST_COL = 0xf4fbff;       // sprMist (MeshBasicMaterial at .28)
        public const double R0 = .7, R1 = 1;        // sprGeo: RingGeometry(.7, 1, 40, 5, 0, PI)
        public const int SEG = 40, RINGS = 5;
        // sprSun(): the sun at (W/2 - 16, 30, z + 12) looks at (W/2, 0, z), so across the ground it always comes from (-16, 12)
        public const double SUN_X = -16.0 / 20, SUN_Z = 12.0 / 20;

        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => 0, CamPitch = () => 0;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public bool ReducedMotion;

        // SPR
        public double K, Mk, Drop, Chk, Face;
        public double[] B;                          // the picked fall's bottom [x, y, z] (warped), or null
        public int Q = -1;                          // its bottom sample, or -1
        public string Why = "";                     // why none was picked: "nobrook", "nofall"
        public bool Said;
        // drawn: NMist puffs at MistM (sprMist); the ring at RingM while RingOn, see-through at Opacity (sprRb)
        public int NMist;
        public bool RingOn;
        public double Opacity;
        public readonly double[][] MistM = new double[PUFFS][];
        public readonly double[] RingM = new double[16];
        readonly Lands lands; readonly Brook brook; readonly Trout trout;

        public SprayRainbow(Lands lands, Brook brook, Trout trout)
        {
            this.lands = lands; this.brook = brook; this.trout = trout;
            for (int k = 0; k < PUFFS; k++) MistM[k] = new double[16];
        }

        // the colour (linear r, g, b) and alpha at (x, y) in the ring's plane, as sprGeo's colour attribute holds it
        public static double[] Color(double x, double y)
        {
            double u = TerraMath.Clamp((Math.Sqrt(x * x + y * y) - R0) / (R1 - R0), 0, 1), th = Math.Atan2(y, x), f = u * (Rainbow.BAND.Length - 1);
            int q = Math.Min(Rainbow.BAND.Length - 2, (int)Math.Floor(f));
            var c = Evening.Mix(Rainbow.BAND[q], Rainbow.BAND[q + 1], f - q);
            return new[] { c[0], c[1], c[2], Math.Sin(u * Math.PI) * Math.Min(1, Math.Sin(th) * 3) };
        }

        // sprPick()
        public bool Pick()
        {
            Why = ""; B = null; Q = -1;
            var P = brook.Pts;
            if (!lands.LandOpen(5) || !brook.Shown || P == null) { Why = "nobrook"; return false; }
            Trout.Spot best = null;
            foreach (var q in trout.Sp)
            {
                var b = P[q.Kb];
                if (TerraMath.JsHypot(b[0] - CamX(), b[2] - CamZ()) < 10 && (best == null || q.Drop > best.Drop)) best = q;
            }
            if (best == null) { Why = "nofall"; return false; }
            Q = best.Kb; Drop = best.Drop; B = (double[])P[best.Kb].Clone();
            return true;
        }

        // Matrix4.compose(position, quaternion (qx, qy, qz, qw), uniform scale s)
        static void Compose(double[] e, double x, double y, double z, double qx, double qy, double qz, double qw, double s)
        {
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            e[0] = (1 - (yy + zz)) * s; e[1] = (xy + wz) * s; e[2] = (xz - wy) * s; e[3] = 0;
            e[4] = (xy - wz) * s; e[5] = (1 - (xx + zz)) * s; e[6] = (yz + wx) * s; e[7] = 0;
            e[8] = (xz + wy) * s; e[9] = (yz - wx) * s; e[10] = (1 - (xx + yy)) * s; e[11] = 0;
            e[12] = x; e[13] = y; e[14] = z; e[15] = 1;
        }

        // Object3D.updateMatrix with Euler (rx, ry, rz, 'YXZ') and a uniform scale
        static void PutYXZ(double[] e, double x, double y, double z, double rx, double ry, double rz, double s)
        {
            double c1 = Math.Cos(rx / 2), c2 = Math.Cos(ry / 2), c3 = Math.Cos(rz / 2), s1 = Math.Sin(rx / 2), s2 = Math.Sin(ry / 2), s3 = Math.Sin(rz / 2);
            Compose(e, x, y, z, s1 * c2 * c3 + c1 * s2 * s3, c1 * s2 * c3 - s1 * c2 * s3, c1 * c2 * s3 - s1 * s2 * c3, c1 * c2 * c3 + s1 * s2 * s3, s);
        }

        // updateSpr364(dt, t)
        public void Update(double dt, double t)
        {
            if ((Chk -= dt) <= 0)
            {
                Chk = 1.5;
                if (trout.Key != brook.Builds || !ReferenceEquals(trout.Pref, brook.Pts)) trout.Spots();
                Pick();
            }
            var b = B;
            bool near = b != null && CamDist() < 30 && TerraMath.JsHypot(b[0] - CamX(), b[2] - CamZ()) < 10;
            Mk += ((near ? 1 : 0) - Mk) * Math.Min(1, dt * .8);
            double yaw = CamYaw(), fx = -Math.Sin(yaw), fz = -Math.Cos(yaw);
            Face = -(fx * SUN_X + fz * SUN_Z);
            bool sunny = Eve() < .35 && !(WetK() > .3), want = near && sunny && Face > .15;
            K += ((want ? TerraMath.SStep(.15, .5, Face) : 0) - K) * Math.Min(1, dt * .7);
            if (Mk < .02 || b == null) { NMist = 0; RingOn = false; return; }
            double m = ReducedMotion ? 0 : 1;
            int n = 0;
            for (int i = 0; i < PUFFS; i++)
            {
                double u = (t * .62 + i * .125) % 1, a = i * 2.4 + t * .15 * m, r = .06 + .14 * u;
                Compose(MistM[n++], b[0] + Math.Sin(a) * r, b[1] + .03 + .25 * u, b[2] + Math.Cos(a) * r, 0, 0, 0, 1, (.6 + 1.6 * u) * Math.Sin(Math.PI * u) * Mk);
            }
            NMist = n;
            RingOn = K > .02;
            if (!RingOn) return;
            PutYXZ(RingM, b[0] + Math.Sin(yaw) * .12, b[1] - .02, b[2] + Math.Cos(yaw) * .12, -CamPitch() * .6, yaw, 0, .15 + .6 * Drop);
            Opacity = K * Mk * (.72 + .12 * Math.Sin(t * 1.3) * m);
            if (K > .7 && !Said)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
        }
    }
}
