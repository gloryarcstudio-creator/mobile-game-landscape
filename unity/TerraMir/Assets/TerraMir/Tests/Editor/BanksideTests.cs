// Step U1182: whoever stands at the foot of a bank or at the brink of a terrace is drawn on level ground.
using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class BanksideTests
    {
        const double HALF = .15, THICK = .16, DT = 1 / 30.0;
        static readonly LandShape land = Valley(); static LandShape Valley() { var l = new SceneRig().land; l.ArtRevision = 455; return l; }
        static (double x, double z) Seen(double gx, double gz) => (gx + TerraMath.Wdx(gx, gz), gz + TerraMath.Wdz(gx, gz));

        // free cells of the valley whose eastern neighbours rise (up 1) or fall (up -1) and whose others are as high as they; up 0: level all round
        static List<(int i, int j)> Walls(int up)
        {
            var l = new List<(int i, int j)>(); for (int c = 0; c < land.N && l.Count < 60; c++)
            {
                int i = c % land.W, j = c / land.W; if (i < 3 || j < 3 || i > land.W - 4 || j > land.H - 4 || land.Heights[c] < 2 || land.BridgeAt[c] != 0 || land.StairCell[c] != 0) continue; bool ok = true;
                for (int q = -1; q <= 1; q++) for (int p = -1; p <= 1; p++) { int d = land.Idx(i + p, j + q); ok &= land.Bld[d] == 0 && land.Obj[d] != Flora.T_TREE && land.BridgeAt[d] == 0 && land.StairCell[d] == 0 && (p == 1 ? Math.Sign(land.Heights[d] - land.Heights[c]) == up : land.Heights[d] == land.Heights[c]); } if (ok) l.Add((i, j));
            }
            Assert.Greater(l.Count, 3, "banks in the valley"); return l;
        }
        // how much of the body, a bar along a, does not stand on the level of the cell i, j
        static int Off(double x, double z, double a, int i, int j)
        {
            int n = 0; double flat = land.StandY(i + .5, j + .5), sin = Math.Sin(a), cos = Math.Cos(a); for (int k = 0; k < 8; k++) { double f = Math.Cos(k * Math.PI / 4) * (HALF + THICK / 2), s = Math.Sin(k * Math.PI / 4) * THICK / 2, y = land.Underfoot(x + f * sin + s * cos, z + f * cos - s * sin); if (Math.Abs(y - flat) > .16) n++; } return n;
        }

        [TestCase(1, .88)] [TestCase(1, .80)] [TestCase(-1, .86)] [TestCase(-1, .97)]
        public void ABodyGoesOutOfTheBankAndOffTheBrink(int up, double at)
        {
            int had = 0, left = 0; foreach (var (i, j) in Walls(up))
            {
                double a = Math.PI / 2; var (x, z) = Seen(i + at, j + .5); had += Off(x, z, a, i, j); double x0 = x, z0 = z; for (int k = 0; k < 6; k++) { Bankside.Away(land, x, z, a, HALF, THICK, out double dx, out double dz); x += dx; z += dz; }
                left += Off(x, z, a, i, j); Assert.Less(TerraMath.JsHypot(x - x0, z - z0), .75);
            }
            Assert.Greater(had, 10, "it stood in it"); Assert.Less(left, had * .12, "and does no more");
        }

        [Test]
        public void OnLevelGroundNobodyIsMoved()
        {
            int n = 0; foreach (var (i, j) in Walls(0)) for (double a = 0; a < 6; a += .7) { var (x, z) = Seen(i + .5, j + .4); Assert.AreEqual(0, Bankside.Away(land, x, z, a, HALF, THICK, out double dx, out double dz)); Assert.AreEqual((0.0, 0.0), (dx, dz)); n++; } Assert.Greater(n, 20);
            var (si, sj) = Walls(1)[0]; var (sx, sz) = Seen(si + .85, sj + .5); Assert.Greater(Bankside.Away(land, sx, sz, 1, HALF, THICK, out _, out _), 0); var other = Valley(); other.StairCell[other.Idx(si, sj)] = 1; Assert.AreEqual(0, Bankside.Away(other, sx, sz, 1, HALF, THICK, out _, out _), "stairs are no banks");
        }

        [TestCase(1, .86)] [TestCase(-1, .86)]
        public void AnAnimalOfTheYardStepsAwayAndThenStandsStill(int up, double at)
        {
            int moved = 0, all = 0; foreach (var (i, j) in Walls(up))
            {
                var room = new YardRoom(land.Underfoot) { Banks = land }; var page = new YardRoom(land.Underfoot); var (sx, sz) = Seen(i + at, j + .5); double sy = land.Underfoot(sx, sz), wx = 0, wz = 0, step = 0, late = 0, x = 0, z = 0;
                for (int k = 0; k < 240; k++)
                {
                    room.Step(DT); page.Step(DT); x = sx; double y = sy; z = sz; room.Of(1, ref x, ref y, ref z, .13, false, Math.PI / 2, HALF * 2 + THICK, THICK); double px = sx, py = sy, pz = sz; page.Of(1, ref px, ref py, ref pz, .13, false, Math.PI / 2, HALF * 2 + THICK, THICK); Assert.AreEqual((sx, sy, sz), (px, py, pz), "without the land it stays"); Assert.AreEqual(land.Underfoot(x, z), y, .02, "on the ground");
                    double s = TerraMath.JsHypot(x - wx, z - wz); if (k > 0) step = Math.Max(step, s); if (k > 180) late = Math.Max(late, s); wx = x; wz = z;
                }
                Assert.Less(step, YardRoom.HURRY * DT + 1e-6, "it goes, it does not jump"); Assert.Less(late, .004, "it does not tremble"); all++; if (Off(x, z, Math.PI / 2, i, j) < Off(sx, sz, Math.PI / 2, i, j)) moved++;
            }
            Assert.Greater(moved, all * .7);
        }

        [Test]
        public void AnAnimalOfASceneStepsAwayAsWell()
        {
            int moved = 0, all = 0; foreach (var (i, j) in Walls(1))
            {
                var r = new Berths(land, 1, HALF * 2 + THICK, THICK); double x = 0, z = 0, wx = 0, late = 0; for (int k = 0; k < 240; k++) { wx = x; x = i + .86; z = j + .5; r.At(0, ref x, ref z, Math.PI / 2); r.Part(DT); if (k > 180) late = Math.Max(late, Math.Abs(x - wx)); }
                Assert.Less(late, .004); all++; if (x < i + .84) moved++;
            }
            Assert.Greater(moved, all * .7); var page = new SceneRig().land; var (a, b) = Walls(1)[0]; var old = new Berths(page, 1, .46, .16); for (int k = 0; k < 60; k++) { double x = a + .86, z = b + .5; Assert.AreEqual(0, old.At(0, ref x, ref z, Math.PI / 2)); Assert.AreEqual((a + .86, b + .5), (x, z), "not in the world of the page"); old.Part(DT); }
        }

        [Test]
        public void ItMayGoTowardsTheLevelOfItsCellOnly()
        {
            var (i, j) = Walls(-1)[0]; Assert.IsTrue(Bankside.May(land, i + .5, j + .5, -.05)); Assert.IsFalse(Bankside.May(land, i + .5, j + .5, -.4), "not down over the brink"); Assert.IsFalse(Bankside.May(land, i + .5, j + .5, .5), "not up a wall");
            double low = land.StandY(i + .5, j + .5) - land.StandY(i + .99, j + .5); Assert.Greater(low, .1); Assert.IsTrue(Bankside.May(land, i + .99, j + .5, low), "back up from where it hung over"); Assert.IsFalse(Bankside.May(land, i + .99, j + .5, low + .5));
        }
    }
}
