// three.js matrices as 16 numbers, column by column (step U556): what Matrix4.makeTranslation, makeRotationX … and multiply give.
using System;

namespace TerraMir.Core
{
    public static class M4
    {
        public static double[] T(double x, double y, double z) => new double[] { 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, x, y, z, 1 };
        public static double[] S(double x, double y, double z) => new double[] { x, 0, 0, 0, 0, y, 0, 0, 0, 0, z, 0, 0, 0, 0, 1 };
        public static double[] RX(double a) { double c = Math.Cos(a), s = Math.Sin(a); return new double[] { 1, 0, 0, 0, 0, c, s, 0, 0, -s, c, 0, 0, 0, 0, 1 }; }
        public static double[] RY(double a) { double c = Math.Cos(a), s = Math.Sin(a); return new double[] { c, 0, -s, 0, 0, 1, 0, 0, s, 0, c, 0, 0, 0, 0, 1 }; }
        public static double[] RZ(double a) { double c = Math.Cos(a), s = Math.Sin(a); return new double[] { c, s, 0, 0, -s, c, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1 }; }

        public static double[] Mul(double[] a, double[] b)
        {
            var r = new double[16];
            for (int c = 0; c < 4; c++)
                for (int q = 0; q < 4; q++)
                    r[c * 4 + q] = a[q] * b[c * 4] + a[4 + q] * b[c * 4 + 1] + a[8 + q] * b[c * 4 + 2] + a[12 + q] * b[c * 4 + 3];
            return r;
        }
        public static double[] Mul(double[] a, params double[][] b) { foreach (var m in b) a = Mul(a, m); return a; }

        // Object3D with rotation.order 'XYZ': at x, y, z, turned (a, b, c), scaled s; into r where it is given (step U669: nothing new each frame)
        public static double[] Xyz(double x, double y, double z, double a, double b, double c, double s = 1, double[] r = null)
        {
            double ca = Math.Cos(a), sa = Math.Sin(a), cb = Math.Cos(b), sb = Math.Sin(b), cc = Math.Cos(c), sc = Math.Sin(c), x1 = sb * sa, x2 = -sb * ca; r ??= new double[16];
            r[0] = cb * cc * s; r[1] = (x1 * cc + ca * sc) * s; r[2] = (x2 * cc + sa * sc) * s; r[3] = 0; r[4] = -cb * sc * s; r[5] = (-x1 * sc + ca * cc) * s; r[6] = (-x2 * sc + sa * cc) * s; r[7] = 0;
            r[8] = sb * s; r[9] = -sa * cb * s; r[10] = ca * cb * s; r[11] = 0; r[12] = x; r[13] = y; r[14] = z; r[15] = 1; return r;
        }
        // … with 'YXZ'
        public static double[] Yxz(double x, double y, double z, double a, double b, double c, double s = 1, double[] r = null)
        {
            double ca = Math.Cos(a), sa = Math.Sin(a), cb = Math.Cos(b), sb = Math.Sin(b), cc = Math.Cos(c), sc = Math.Sin(c), x1 = sb * sa, z1 = cb * sa; r ??= new double[16];
            r[0] = (cb * cc + x1 * sc) * s; r[1] = ca * sc * s; r[2] = (-sb * cc + z1 * sc) * s; r[3] = 0; r[4] = (-cb * sc + x1 * cc) * s; r[5] = ca * cc * s; r[6] = (sb * sc + z1 * cc) * s; r[7] = 0;
            r[8] = sb * ca * s; r[9] = -sa * s; r[10] = cb * ca * s; r[11] = 0; r[12] = x; r[13] = y; r[14] = z; r[15] = 1; return r;
        }
        // m with its columns scaled by x, y, z: Mul(m, S(x, y, z)), into r
        public static double[] Scaled(double[] m, double x, double y, double z, double[] r)
        {
            for (int q = 0; q < 4; q++) { r[q] = m[q] * x; r[4 + q] = m[4 + q] * y; r[8 + q] = m[8 + q] * z; r[12 + q] = m[12 + q]; } return r;
        }

        // turned by a quaternion q = x, y, z, w, then by c about its own z, scaled s: what faces the camera when q is the camera's (step U566)
        public static double[] Bill(double x, double y, double z, double[] q, double c, double s)
        {
            double qx = q[0], qy = q[1], qz = q[2], qw = q[3], x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            var r = new double[] { 1 - (yy + zz), xy + wz, xz - wy, 0, xy - wz, 1 - (xx + zz), yz + wx, 0, xz + wy, yz - wx, 1 - (xx + yy), 0, x, y, z, 1 };
            return Mul(r, RZ(c), S(s, s, s));
        }

        // a unit stick along y laid from a to b, its near end `back` before a, as Quaternion.setFromUnitVectors(up, b − a) turns it (step U562)
        public static double[] Stick(double[] a, double[] b, double back = 0)
        {
            double dx = b[0] - a[0], dy = b[1] - a[1], dz = b[2] - a[2], l = Math.Sqrt(dx * dx + dy * dy + dz * dz); if (l == 0) l = .01; dx *= 1 / l; dy *= 1 / l; dz *= 1 / l;
            double w = dy + 1, x, z; if (w < 2.220446049250313e-16) { w = 0; x = 0; z = 1; } else { x = dz; z = -dx; }
            double n = 1 / Math.Sqrt(x * x + z * z + w * w); x *= n; z *= n; w *= n; double h = l + back;
            return new double[] { 1 - 2 * z * z, 2 * w * z, 2 * x * z, 0, -2 * w * z * h, (1 - 2 * (x * x + z * z)) * h, 2 * w * x * h, 0, 2 * x * z, -2 * w * x, 1 - 2 * x * x, 0, a[0] - dx * back, a[1] - dy * back, a[2] - dz * back, 1 };
        }

        // a turn about a level axis (x, 0, z), a unit long, as Quaternion.setFromAxisAngle gives it (step U592)
        public static double[] Roll(double x, double z, double a) { double n = Math.Sin(a / 2), w = Math.Cos(a / 2); x *= n; z *= n; return new double[] { 1 - 2 * z * z, 2 * w * z, 2 * x * z, 0, -2 * w * z, 1 - 2 * (x * x + z * z), 2 * w * x, 0, 2 * x * z, -2 * w * x, 1 - 2 * x * x, 0, 0, 0, 0, 1 }; }

        // Object3D.lookAt: at a point, its z toward another (step U590)
        public static double[] Look(double[] at, double[] to)
        {
            double zx = to[0] - at[0], zy = to[1] - at[1], zz = to[2] - at[2], l = Math.Sqrt(zx * zx + zy * zy + zz * zz); if (l == 0) { zz = 1; l = 1; } zx /= l; zy /= l; zz /= l;
            double xx = zz, xz = -zx, n = Math.Sqrt(xx * xx + xz * xz); if (n == 0) { xx = 1; n = 1; } xx /= n; xz /= n;   // up × z
            return new double[] { xx, 0, xz, 0, zy * xz, zz * xx - zx * xz, -zy * xx, 0, zx, zy, zz, 0, at[0], at[1], at[2], 1 };
        }

        // a unit beam along z laid with its middle between a and b, w thick, as Quaternion.setFromUnitVectors(z, b − a) turns it (step U586)
        public static double[] Beam(double[] a, double[] b, double w)
        {
            double dx = b[0] - a[0], dy = b[1] - a[1], dz = b[2] - a[2], l = Math.Sqrt(dx * dx + dy * dy + dz * dz), i = 1 / (l == 0 ? 1 : l); dx *= i; dy *= i; dz *= i; if (l == 0) l = .001;
            double x = -dy, y = dx, r = dz + 1; if (r < 2.220446049250313e-16) { x = 0; y = -1; r = 0; }
            double n = 1 / Math.Sqrt(x * x + y * y + r * r); x *= n; y *= n; r *= n;
            return new double[] { (1 - 2 * y * y) * w, 2 * x * y * w, -2 * r * y * w, 0, 2 * x * y * w, (1 - 2 * x * x) * w, 2 * r * x * w, 0, 2 * r * y * l, -2 * r * x * l, (1 - 2 * (x * x + y * y)) * l, 0, (a[0] + b[0]) / 2, (a[1] + b[1]) / 2, (a[2] + b[2]) / 2, 1 };
        }

        // the same for a stick with its middle at the origin (step U564)
        public static double[] Rod(double[] a, double[] b) { var m = Stick(a, b); for (int i = 0; i < 3; i++) m[12 + i] = (a[i] + b[i]) * .5; return m; }

        // from a to b by k, as Matrix4.decompose, lerp, slerp and compose give it (step U558); neither is mirrored
        public static double[] Blend(double[] a, double[] b, double k)
        {
            var s = new double[3]; var u = new double[3]; double[] q = Quat(a, s), v = Quat(b, u), r = new double[4]; Glider.Slerp(q, v, k, r);
            double x = r[0], y = r[1], z = r[2], w = r[3], x2 = x + x, y2 = y + y, z2 = z + z, xx = x * x2, xy = x * y2, xz = x * z2, yy = y * y2, yz = y * z2, zz = z * z2, wx = w * x2, wy = w * y2, wz = w * z2;
            double sx = s[0] + (u[0] - s[0]) * k, sy = s[1] + (u[1] - s[1]) * k, sz = s[2] + (u[2] - s[2]) * k;
            return new double[]
            {
                (1 - (yy + zz)) * sx, (xy + wz) * sx, (xz - wy) * sx, 0, (xy - wz) * sy, (1 - (xx + zz)) * sy, (yz + wx) * sy, 0, (xz + wy) * sz, (yz - wx) * sz, (1 - (xx + yy)) * sz, 0,
                a[12] + (b[12] - a[12]) * k, a[13] + (b[13] - a[13]) * k, a[14] + (b[14] - a[14]) * k, 1
            };
        }
        // the turn of a matrix as a quaternion x, y, z, w (setFromRotationMatrix), its scales into s
        static double[] Quat(double[] m, double[] s)
        {
            for (int i = 0; i < 3; i++) s[i] = Math.Sqrt(m[i * 4] * m[i * 4] + m[i * 4 + 1] * m[i * 4 + 1] + m[i * 4 + 2] * m[i * 4 + 2]);
            double ax = 1 / s[0], ay = 1 / s[1], az = 1 / s[2], m11 = m[0] * ax, m21 = m[1] * ax, m31 = m[2] * ax, m12 = m[4] * ay, m22 = m[5] * ay, m32 = m[6] * ay, m13 = m[8] * az, m23 = m[9] * az, m33 = m[10] * az;
            double trace = m11 + m22 + m33, n;
            if (trace > 0) { n = .5 / Math.Sqrt(trace + 1.0); return new[] { (m32 - m23) * n, (m13 - m31) * n, (m21 - m12) * n, .25 / n }; }
            if (m11 > m22 && m11 > m33) { n = 2.0 * Math.Sqrt(1.0 + m11 - m22 - m33); return new[] { .25 * n, (m12 + m21) / n, (m13 + m31) / n, (m32 - m23) / n }; }
            if (m22 > m33) { n = 2.0 * Math.Sqrt(1.0 + m22 - m11 - m33); return new[] { (m12 + m21) / n, .25 * n, (m23 + m32) / n, (m13 - m31) / n }; }
            n = 2.0 * Math.Sqrt(1.0 + m33 - m11 - m22); return new[] { (m13 + m31) / n, (m23 + m32) / n, .25 * n, (m21 - m12) / n };
        }
    }
}
