using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U775: the farm's animals are drawn beside each other
    public class YardRoomTests
    {
        static (double x, double y, double z) At(YardRoom r, int key, double x, double z, double size, Func<double, double, double> ground) { double y = ground(x, z); r.Of(key, ref x, ref y, ref z, size); return (x, y, z); }

        [Test]
        public void TwoSheepInOnePlacePartAndComeBack()
        {
            Func<double, double, double> flat = (x, z) => 2; var r = new YardRoom(flat); (double x, double y, double z) a = default, b = default, c = default; double ax = 5, step = 0;
            for (int k = 0; k < 200; k++) { r.Step(.033); var was = a; a = At(r, 1, ax, 5, .16, flat); b = At(r, 2, 5.02, 5, .16, flat); c = At(r, 3, 7, 5, .16, flat); if (k > 0) step = Math.Max(step, Math.Sqrt((a.x - was.x) * (a.x - was.x) + (a.z - was.z) * (a.z - was.z))); }
            Assert.Greater(Math.Sqrt((a.x - b.x) * (a.x - b.x) + (a.z - b.z) * (a.z - b.z)), .29, "beside each other"); Assert.Less(step, .02, "gently"); Assert.AreEqual(7, c.x, 1e-9, "the one apart stays"); Assert.AreEqual(5, c.z, 1e-9);
            for (int k = 0; k < 900; k++) { r.Step(.033); a = At(r, 1, 9, 9, .16, flat); b = At(r, 2, 5.02, 5, .16, flat); } Assert.AreEqual(9, a.x, .01, "back to its own place"); Assert.AreEqual(5.02, b.x, .01);
        }

        [Test]
        public void TheSmallOneGivesWayAndNobodyStepsOffTheBank()
        {
            Func<double, double, double> bank = (x, z) => x > 5.05 ? 1 : 2; var r = new YardRoom(bank); (double x, double y, double z) hen = default, sheep = default;
            for (int k = 0; k < 300; k++) { r.Step(.033); hen = At(r, 1, 5, 5, .085, bank); sheep = At(r, 2, 4.95, 5, .16, bank); Assert.LessOrEqual(hen.x, 5.05 + 1e-9); Assert.AreEqual(2, hen.y, 1e-9); }
            Assert.Less(Math.Abs(sheep.x - 4.95) + Math.Abs(sheep.z - 5), .3);
            Func<double, double, double> flat = (x, z) => 2; r = new YardRoom(flat); for (int k = 0; k < 300; k++) { r.Step(.033); hen = At(r, 1, 5, 5, .085, flat); sheep = At(r, 2, 4.95, 5, .16, flat); } Assert.Greater(Math.Abs(hen.x - 5), Math.Abs(sheep.x - 4.95));
        }

        [Test]
        public void ASheepBeingShornKeepsItsPlace()
        {
            var r = new YardRoom((x, z) => 2); double bx = 0; for (int k = 0; k < 300; k++) { r.Step(.033); double x = 5, y = 2, z = 5; r.Of(1, ref x, ref y, ref z, .16, true); Assert.AreEqual(5, x, 1e-9); bx = 5.05; y = 2; z = 5; r.Of(2, ref bx, ref y, ref z, .16); } Assert.Greater(bx, 5.29);
        }

        [Test]
        public void WhoIsAloneIsDrawnWhereItIs()
        {
            Func<double, double, double> flat = (x, z) => 2; var r = new YardRoom(flat); for (int k = 0; k < 20; k++) { r.Step(.1); Assert.AreEqual((3.0 + k * .1, 2.0, 4.0), At(r, 1, 3 + k * .1, 4, .1, flat)); }
        }
    }
}
