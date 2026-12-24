using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U760: the ground under a point of the picture (LandShape.Underfoot, Below)
    public class UnderfootTests
    {
        static LandShape Hill(int art) { var l = new LandShape(12, 12) { ArtRevision = art }; for (int c = 0; c < l.N; c++) l.SetLevel(c, 2 + c % 12 / 3); for (int c = 0; c < l.N; c++) l.CurY[c] = l.TgtY[c]; return l; }

        [Test]
        public void OnGlorysIslandItIsTheDrawnGround()
        {
            var land = Hill(455); double most = 0; for (double x = 1.1; x < 11; x += .37) for (double z = 1.1; z < 11; z += .41)
            {
                double X = x + TerraMath.Wdx(x, z), Z = z + TerraMath.Wdz(x, z);           // where the ground of (x, z) is drawn
                TerraMath.Unwarp(X, Z, out double ux, out double uz); Assert.AreEqual(x, ux, .02); Assert.AreEqual(z, uz, .02); Assert.AreEqual(land.StandY(ux, uz), land.Underfoot(X, Z), 1e-9); Assert.AreEqual(land.SampleY(ux, uz), land.Below(X, Z), 1e-9); most = Math.Max(most, Math.Abs(land.StandY(X, Z) - land.Underfoot(X, Z)));
            }
            Assert.Greater(most, .1, "beside it the ground has another height");
        }

        [Test]
        public void OnThePagesOwnIslandNothingChanges()
        {
            var land = Hill(0); for (double x = 1.1; x < 11; x += .37) for (double z = 1.1; z < 11; z += .41) { Assert.AreEqual(land.StandY(x, z), land.Underfoot(x, z)); Assert.AreEqual(land.SampleY(x, z), land.Below(x, z)); }
        }
    }
}
