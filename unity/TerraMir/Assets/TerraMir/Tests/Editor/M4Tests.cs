// Step U675: M4's steps are numbers now and Mul writes one array: the products have to be what the matrices of each step give, to the last bit.
using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class M4Tests
    {
        static double[] Plain(double[] a, double[] b)
        {
            var r = new double[16];
            for (int c = 0; c < 4; c++) for (int q = 0; q < 4; q++) r[c * 4 + q] = a[q] * b[c * 4] + a[4 + q] * b[c * 4 + 1] + a[8 + q] * b[c * 4 + 2] + a[12 + q] * b[c * 4 + 3];
            return r;
        }

        [Test]
        public void TheStepsAsMatrices()
        {
            double c = Math.Cos(.7), s = Math.Sin(.7);
            CollectionAssert.AreEqual(new double[] { 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 2, -3, 4, 1 }, (double[])M4.T(2, -3, 4));
            CollectionAssert.AreEqual(new double[] { 2, 0, 0, 0, 0, -3, 0, 0, 0, 0, 4, 0, 0, 0, 0, 1 }, (double[])M4.S(2, -3, 4));
            CollectionAssert.AreEqual(new double[] { 1, 0, 0, 0, 0, c, s, 0, 0, -s, c, 0, 0, 0, 0, 1 }, (double[])M4.RX(.7));
            CollectionAssert.AreEqual(new double[] { c, 0, -s, 0, 0, 1, 0, 0, s, 0, c, 0, 0, 0, 0, 1 }, (double[])M4.RY(.7));
            CollectionAssert.AreEqual(new double[] { c, s, 0, 0, -s, c, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1 }, (double[])M4.RZ(.7));
            double[] m = M4.T(1, 2, 3); M4.Turn t = m; Assert.AreSame(m, (double[])t);   // a matrix stays itself
        }

        [Test]
        public void TheProducts()
        {
            var r = new Random(675); double N() => r.NextDouble() * 6 - 3;
            for (int n = 0; n < 200; n++)
            {
                var steps = new M4.Turn[7]; double[] want = null;
                for (int k = 0; k < 7; k++)
                {
                    int kind = r.Next(6); double a = N(), b = N(), c = N();
                    steps[k] = kind == 0 ? M4.T(a, b, c) : kind == 1 ? M4.S(a, b, c) : kind == 2 ? M4.RX(a) : kind == 3 ? M4.RY(a) : kind == 4 ? M4.RZ(a) : (M4.Turn)M4.Xyz(a, b, c, N(), N(), N(), N());
                    want = k == 0 ? (double[])steps[0] : Plain(want, steps[k]);
                    var got = k == 1 ? M4.Mul(steps[0], steps[1]) : k == 2 ? M4.Mul(steps[0], steps[1], steps[2]) : k == 3 ? M4.Mul(steps[0], steps[1], steps[2], steps[3]) : k == 4 ? M4.Mul(steps[0], steps[1], steps[2], steps[3], steps[4])
                        : k == 5 ? M4.Mul(steps[0], steps[1], steps[2], steps[3], steps[4], steps[5]) : k == 6 ? M4.Mul(steps[0], steps[1], steps[2], steps[3], steps[4], steps[5], steps[6]) : want;
                    for (int q = 0; q < 16; q++) Assert.AreEqual(want[q], got[q], 0.0, n + ": " + k + ", " + q);
                }
            }
            double[] m = M4.Xyz(1, 2, 3, .4, .5, .6), kept = (double[])m.Clone(); M4.Mul(m, M4.RX(1)); M4.Mul(M4.RX(1), m); CollectionAssert.AreEqual(kept, m);   // its factors stay as they are
            CollectionAssert.AreEqual(Plain(m, m), M4.Mul(m, m));
        }

        [Test]
        public void TheNamesOfTheBuildings()
        {
            for (int n = 0; n < 2; n++)
            {
                Assert.AreEqual("bld_house_v" + Construction.HouseVariant(30, 20), Construction.MeshName("house", 30, 20)); Assert.AreEqual("bld_house2_v" + Construction.HouseVariant(31, 20), Construction.MeshName("house", 31, 20, 2, "cottage"));
                Assert.AreEqual("bld_store", Construction.MeshName("store", 3, 4)); Assert.AreEqual("bld_store2", Construction.MeshName("store", 3, 4, 2));
                Assert.AreEqual("bld_house_stilt1_v" + Construction.HouseVariant(5, 6), Construction.MeshName("house", 5, 6, 1, "stilt"));
            }
        }
    }
}
