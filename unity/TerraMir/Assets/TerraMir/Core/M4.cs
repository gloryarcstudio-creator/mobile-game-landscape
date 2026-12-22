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

        // Object3D with rotation.order 'XYZ': at x, y, z, turned (a, b, c), scaled s
        public static double[] Xyz(double x, double y, double z, double a, double b, double c, double s = 1) => Mul(T(x, y, z), RX(a), RY(b), RZ(c), S(s, s, s));
        // … with 'YXZ'
        public static double[] Yxz(double x, double y, double z, double a, double b, double c, double s = 1) => Mul(T(x, y, z), RY(b), RX(a), RZ(c), S(s, s, s));
    }
}
