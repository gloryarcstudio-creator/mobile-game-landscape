// The spring at the source of the mountain brook (step U425), the prototype's updateRdn357 (RDN, rdnBuild, rdnHide): laid out
// again with the brook (step U261): the flow d from its first sample toward its fourth (on the ground), the pool's middle C .12
// behind the first sample, the ground .035 under it. A round pool (.24 across the middle, the brook's streaks, scrolling with it)
// .03 over the ground; ten stones on a ring of .3 with a gap toward the flow; a wooden trough from .2 to .54 down the flow with
// water in it and a peg with a ladle at its left (turned to the flow). With the view within 12 of it (camera under 34), small
// rings widen at random spots of the pool, one every .25 to .75 s, at most six; the chronicle once with the view within 4.5
// (camera under 26). Looks only: nothing is saved. Drawn: the pool at C, the stones and the trough as three.js matrices, the
// rings the same.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BrookSpring
    {
        public const string CHRON = "rdn357";       // «У истока горного ручья нашли родник»
        public const string SEEN_T = "Горный ручей начинается с родника";
        public const int STONES = 10, BUBS = 6;     // rdnStone, rdnBub
        public const int STONE_COL = 0x8b8d86, BUB_COL = 0xf4fbff;   // rdnStone (Lambert), rdnBub (MeshBasicMaterial at .6)
        public const double POOL_R = .24;           // rdnPool: CircleGeometry(.24, 22), the brook's texture at .92
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public bool ReducedMotion;

        sealed class Bub { public double X, Z, T; }

        // RDN
        public int Key = -1;
        public List<double[]> Pref;
        public double[] C;                          // the pool's middle (x, z), or null: nothing shown
        public double Y, Yaw, Bt;
        public bool Said;
        readonly List<Bub> bub = new List<Bub>();
        // drawn while C: the pool at (C[0], Y + .03, C[1]); the stones at StoneM; the trough at WoodM; NB rings at BubM
        public readonly double[][] StoneM = new double[STONES][], BubM = new double[BUBS][];
        public readonly double[] WoodM = new double[16];
        public int NStone, NB;
        readonly Brook brook;

        public BrookSpring(Brook brook, int seed = 357)
        {
            this.brook = brook;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < STONES; k++) StoneM[k] = new double[16];
            for (int k = 0; k < BUBS; k++) BubM[k] = new double[16];
        }

        // rdnHide()
        void Hide() { NStone = NB = 0; C = null; bub.Clear(); }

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

        // Object3D.updateMatrix with Euler (rx, ry, rz, 'XYZ')
        static void PutXYZ(double[] e, double x, double y, double z, double rx, double ry, double rz, double sx, double sy, double sz)
        {
            double c1 = Math.Cos(rx / 2), c2 = Math.Cos(ry / 2), c3 = Math.Cos(rz / 2), s1 = Math.Sin(rx / 2), s2 = Math.Sin(ry / 2), s3 = Math.Sin(rz / 2);
            Compose(e, x, y, z, s1 * c2 * c3 + c1 * s2 * s3, c1 * s2 * c3 - s1 * c2 * s3, c1 * c2 * s3 + s1 * s2 * c3, c1 * c2 * c3 - s1 * s2 * s3, sx, sy, sz);
        }

        // rdnBuild()
        public void Build()
        {
            var P = brook.Pts; Key = brook.Builds; Pref = P;
            if (P == null || P.Count < 4) { Hide(); return; }
            double dx = P[3][0] - P[0][0], dz = P[3][2] - P[0][2], d = TerraMath.JsHypot(dx, dz);
            if (d == 0) d = 1;
            dx /= d; dz /= d;
            var c = new[] { P[0][0] - dx * .12, P[0][2] - dz * .12 }; double y = P[0][1] - .035;
            C = c; Y = y; Yaw = Math.Atan2(dx, dz);
            PutXYZ(WoodM, c[0], y, c[1], 0, Yaw, 0, 1, 1, 1);
            int n = 0;
            for (int k = 0; k < STONES; k++)
            {
                double a = Yaw + .5 + k * (6.283 - 1) / 9, r = .3 + .02 * Math.Sin(k * 2.3), sc = .055 + .02 * TerraMath.Hash(k, 11);
                PutXYZ(StoneM[n++], c[0] + Math.Sin(a) * r, y + .025, c[1] + Math.Cos(a) * r, TerraMath.Hash(k, 7) * 1.2, TerraMath.Hash(k, 3) * 6.28, TerraMath.Hash(k, 5) * .8, sc * 1.2, sc * .85, sc);
            }
            NStone = n;
        }

        // updateRdn357(dt, t)
        public void Update(double dt, double t)
        {
            if (!brook.Shown || brook.Pts == null) { if (C != null) Hide(); Key = -1; Pref = null; return; }
            if (Key != brook.Builds || !ReferenceEquals(Pref, brook.Pts)) Build();
            if (C == null) return;
            var c = C; bool near = TerraMath.JsHypot(c[0] - CamX(), c[1] - CamZ()) < 12 && CamDist() < 34;
            if (near && !ReducedMotion && (Bt -= dt) <= 0)
            {
                Bt = .25 + Rand() * .5;
                if (bub.Count < BUBS) { double a = Rand() * 6.283, r = Rand() * .15; bub.Add(new Bub { X = c[0] + Math.Sin(a) * r, Z = c[1] + Math.Cos(a) * r, T = 0 }); }
            }
            int n = 0;
            for (int q = bub.Count - 1; q >= 0; q--) { var b = bub[q]; b.T += dt; if (b.T > 1.1) bub.RemoveAt(q); }
            foreach (var b in bub) { double s = .5 + b.T * 1.6; Set(BubM[n++], s, 0, 0, 0, s, 0, 0, 0, s, b.X, Y + .034, b.Z); }
            NB = n;
            if (TerraMath.JsHypot(c[0] - CamX(), c[1] - CamZ()) < 4.5 && CamDist() < 26 && !Said)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
        }
    }
}
