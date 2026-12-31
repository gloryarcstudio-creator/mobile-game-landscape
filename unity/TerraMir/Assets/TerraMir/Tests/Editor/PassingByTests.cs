// Residents who walk go round what is in their way in time, and animals leave the way of one who comes along (step U1100).
using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class PassingByTests
    {
        const double DT = 1 / 30.0, WALK = 2.6;
        // a level meadow eight cells long and five wide with nothing on it: a place near its western end
        static (double x, double z) Meadow(LandShape land)
        {
            for (int c = 0; c < land.N; c++)
            {
                int i = c % land.W, j = c / land.W; if (i < 2 || j < 3 || i > land.W - 9 || j > land.H - 4 || land.Heights[c] < 3) continue;
                for (int dj = -2; dj <= 2; dj++) for (int di = -1; di <= 6; di++) { int q = land.Idx(i + di, j + dj); land.Heights[q] = 3; land.CurY[q] = land.TgtY[q] = (float)LandShape.LevelY(3); land.Obj[q] = 0; land.Bld[q] = 0; } return (i + .5, j + .5);
            }
            Assert.Fail("no meadow"); return (0, 0);
        }
        static LandShape Valley() { var land = new SceneRig().land; land.ArtRevision = 455; return land; }
        static Folk.Person At(LandShape land, double x, double z, string state = "walk") => new Folk.Person { X = x, Z = z, Y = land.StandY(x, z), State = state };
        static double Apart(Folk.Person a, Folk.Person b) => TerraMath.JsHypot(a.X + a.DX - b.X - b.DX, a.Z + a.DZ - b.Z - b.DZ);
        static void Drawn(LandShape land, double x, double z, double sin, double cos, double half, double thick) => land.Around.Tell(null, x + TerraMath.Wdx(x, z), land.StandY(x, z), z + TerraMath.Wdz(x, z), sin, cos, half, thick);

        [Test]
        public void TwoWhoMeetPassEachOther()
        {
            var land = Valley(); var (x, z) = Meadow(land); var f = At(land, x, z); var g = At(land, x + 4, z + .02); var L = new List<Folk.Person> { f, g }; var e = new Elbows(land); double near = 9, side = 0, step = 0;
            for (int k = 0; k < 46; k++)
            {
                double was = f.DZ; f.X += WALK * DT; g.X -= WALK * DT; land.Around.Next(); e.Update(DT, L, q => false); near = Math.Min(near, Apart(f, g)); side = Math.Max(side, TerraMath.JsHypot(f.DX, f.DZ)); step = Math.Max(step, Math.Abs(f.DZ - was));
            }
            Assert.Greater(near, .17, "beside each other, not through each other"); Assert.LessOrEqual(side, Elbows.WIDE + 1e-9); Assert.LessOrEqual(step, Elbows.QUICK * DT + 1e-9, "without a jerk"); Assert.Greater(f.X, g.X, "they have met");
            Assert.Greater(f.DZ, .05, "each keeps to its right"); Assert.Less(g.DZ, -.05);
        }

        [Test]
        public void ACowIsGoneRoundAndWhoStandsAsWell([Values(0, 1, 2)] int what)
        {
            var land = Valley(); var (x, z) = Meadow(land); var f = At(land, x, z); var L = new List<Folk.Person> { f }; if (what == 0) L.Add(At(land, x + 2, z - .05, "idle")); var e = new Elbows(land); double near = 9, back = 9;
            for (int k = 0; k < 46; k++)
            {
                f.X += WALK * DT; land.Around.Next(); if (what > 0) Drawn(land, x + 2, z + .04, what == 1 ? 1 : 0, what == 1 ? 0 : 1, what == 1 ? .2 : .08, .2); e.Update(DT, L, q => q == 1);
                double dx = f.X + f.DX - x - 2, dz = f.Z + f.DZ - z - (what == 0 ? -.05 : .04); if (what == 1) dx = Math.Max(0, Math.Abs(dx) - .2); if (what == 2) dz = Math.Max(0, Math.Abs(dz) - .08); near = Math.Min(near, TerraMath.JsHypot(dx, dz)); if (f.X < x + .4) back = Math.Min(back, f.DX);
            }
            Assert.Greater(near, .15); Assert.AreEqual(0, back, 1e-9, "it isn't held up"); if (what == 0) Assert.AreEqual(0, L[1].DZ, 1e-9, "who works stays");
        }

        [Test]
        public void HensLeaveTheWayOfABicycle()
        {
            var land = Valley(); var (x, z) = Meadow(land); var yard = new YardRoom(land.Underfoot, land.Around); var f = At(land, x, z); var L = new List<Folk.Person> { f }; var e = new Elbows(land); double near = 9; double wx = x + 2.4 + TerraMath.Wdx(x + 2.4, z), wz = z + .03 + TerraMath.Wdz(x + 2.4, z);
            for (int k = 0; k < 60; k++)
            {
                f.X += 1.7 * DT; land.Around.Next(); yard.Step(DT); double hx = wx, hz = wz, hy = land.Underfoot(wx, wz); yard.Of(1, ref hx, ref hy, ref hz, .08); e.Update(DT, L, q => true); Folk.Drawn(f, out double fx, out _, out double fz); near = Math.Min(near, TerraMath.JsHypot(fx - hx, fz - hz));
            }
            Assert.AreEqual(0, f.DZ, 1e-9, "the rider keeps the way"); Assert.Greater(near, .11, "and the hen is beside it");
        }

        [Test]
        public void OnlyWhatIsInTheWayCounts()
        {
            Assert.AreEqual(0, Elbows.Pass(1, 0, 1, 2, 0, 0, 1, 0, .2, out _), "too far"); Assert.AreEqual(0, Elbows.Pass(1, 0, 1, -.1, 0, 0, 1, 0, .2, out _), "behind"); Assert.AreEqual(0, Elbows.Pass(1, 0, 1, .5, .3, 0, 1, 0, .2, out _), "to the side");
            Assert.AreEqual(.2, Elbows.Pass(1, 0, 1, .5, 0, 0, 1, 0, .2, out double at), 1e-9, "straight ahead: to the right"); Assert.AreEqual(.3, at, 1e-9); Assert.AreEqual(-.1, Elbows.Pass(1, 0, 1, .5, .1, 0, 1, 0, .2, out _), 1e-9, "a little to the right of it: to the left");
            Assert.AreEqual(.5, Elbows.Pass(1, 0, 1, .5, 0, 0, 1, .3, .2, out _), 1e-9, "one that lies across is longer"); Assert.AreEqual(.2, Elbows.Pass(1, 0, 1, .5, 0, 1, 0, .3, .2, out _), 1e-9, "one that lies along isn't");
        }

        [Test]
        public void NobodyStepsOffABankOrIntoAWallForIt()
        {
            var land = Valley(); int tried = 0; var e = new Elbows(land);
            for (int c = 0; c < land.N && tried < 60; c++)
            {
                int i = c % land.W, j = c / land.W; if (i < 2 || j < 2 || i > land.W - 3 || j > land.H - 3 || land.Heights[c] < 3 || land.Bld[c] != 0 || land.Obj[c] != 0) continue; int d = land.Idx(i, j + 1), u = land.Idx(i, j - 1); if (land.Heights[d] == land.Heights[c] && land.Bld[d] == 0 && land.Obj[d] == 0) continue; bool grown = false; for (int q = 0; q < 25; q++) grown |= land.Obj[land.Idx(i + q % 5 - 2, j + q / 5 - 2)] != 0; if (grown) continue; tried++;      // (step U1185: past a tree they may step up a slope, PastPlantsTests)
                var f = At(land, i + .1, j + .8); var L = new List<Folk.Person> { f, At(land, i + .9, j + .78, "idle") }; e = new Elbows(land);
                for (int k = 0; k < 9; k++) { f.X += WALK * DT; f.Y = land.StandY(f.X, f.Z); land.Around.Next(); e.Update(DT, L, q => q == 1); int q2 = land.Idx((int)Math.Floor(f.X + f.DX), (int)Math.Floor(f.Z + f.DZ)); Assert.Less(Math.Abs(land.StandY(f.X + f.DX, f.Z + f.DZ) - land.StandY(f.X, f.Z)), .0901); if (q2 != c) Assert.IsTrue(land.Bld[q2] == 0 && land.Obj[q2] == 0, "in a wall or a tree"); }
            }
            Assert.Greater(tried, 10);
        }
    }
}
