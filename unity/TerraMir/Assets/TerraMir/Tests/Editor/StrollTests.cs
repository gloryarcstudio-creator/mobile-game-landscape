// The camera of a walk beside a resident (step U875, Core/Stroll) and how far it can go from a place (Core/ViewLine.Open).
using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class StrollTests
    {
        const double DT = 1 / 30.0;
        // somebody who walks from 0, 0 to the north (z grows), as fast as the residents
        double x, z, rot; Stroll s; readonly double[] eye = new double[3], at = new double[3];
        Stroll Begin(Func<double, double, double, double, double, double, double, double> open = null) { x = z = rot = 0; s = new Stroll(); if (open != null) s.Open = open; s.Begin(0, 1, 0, 0); return s; }
        void Go(double seconds, double speed = 1, Action each = null) { for (double t = 0; t < seconds; t += DT) { x += Math.Sin(rot) * speed * DT; z += Math.Cos(rot) * speed * DT; s.Update(DT, x, 1, z, rot); s.Pose(eye, at); each?.Invoke(); } }
        static double Off(double a, double b) => Math.Abs(Stroll.Wrap(a - b));

        [Test]
        public void ItStaysBehindAndComesRoundToTheFace()
        {
            Begin(); s.Pose(eye, at); Assert.AreEqual(0, eye[0], 1e-9); Assert.Less(eye[2], -3, "behind them"); Assert.Greater(eye[1], 1 + Stroll.HEAD, "above the head"); Assert.Greater(at[1], 1 + Stroll.HEAD, "it looks a little over the head");
            Go(6, 1, () => { Assert.Less(Off(s.Yaw, Math.PI), .01); Assert.AreEqual(Stroll.DIST, s.Dist, .01); }); Assert.AreEqual(z, at[2], .25, "it keeps up");
            Go(2.3, 0); Assert.Less(Off(s.Yaw, Math.PI), .01, "a short stop turns nothing"); Go(9, 0); Assert.Less(Off(s.Yaw, 0), .8, "the face is seen, a little from the side"); Assert.Greater(Off(s.Yaw, 0), .6);
        }

        [Test]
        public void ItTurnsAfterThemSoftly()
        {
            Begin(); Go(2); rot = Math.PI / 2; double yaw = s.Yaw, turn = 0, first = 1;
            Go(8, 1, () => { double now = Off(s.Yaw, yaw) / DT; Assert.Less(now, .81, "a second"); Assert.Less(Math.Abs(now - turn), .16, "no jerk"); first = Math.Min(first, now); turn = now; yaw = s.Yaw; }); Assert.Less(Off(s.Yaw, -Math.PI / 2), .12, "behind them again");
            Go(3, 0); for (int k = 0; k < 6; k++) { double was = s.Yaw; rot += Math.PI; Go(.6, 1); if (k > 0) Assert.Less(Off(s.Yaw, was), .7); } Assert.Less(Math.Abs(s.Pitch - Stroll.PITCH), .02);
        }

        [Test]
        public void StepsToAndFroTurnNothing()
        {
            Begin(); Go(12, 0); double yaw = s.Yaw; for (int k = 0; k < 20; k++) { rot += Math.PI; Go(.7, 1); Assert.Less(Off(s.Yaw, yaw), .01, "still at the same side after " + k); }
        }

        // a wall across the way at z = -1.5 from the west to the east, so high over the feet
        static Func<double, double, double, double, double, double, double, double> Wall(double high, double half = 1e9, double back = 1.5) => (px, py, pz, ux, uy, uz, far) =>
        {
            for (double t = 0; t <= far; t += .02) if (pz + uz * t < -back && pz + uz * t > -back - .5 && Math.Abs(px + ux * t) < half && py + uy * t < 1 + high) return t; return far;
        };

        [Test]
        public void ItGoesRoundAWallOrOverIt()
        {
            Begin(Wall(.9)); Go(3, 0); Assert.Greater(s.Dist, 2.9, "over a low wall or beside it"); Assert.AreEqual(s.Dist, s.Open(s.X, s.Y, s.Z, (eye[0] - s.X) / s.Dist, (eye[1] - s.Y) / s.Dist, (eye[2] - s.Z) / s.Dist, s.Dist), .03, "the way to the eye is free");
            Begin(Wall(9)); Go(4, 0, () => Assert.Greater(eye[2], -1.5, "never behind the wall")); Assert.Greater(s.Dist, 2.4, "along the high wall"); Assert.Greater(Off(s.Yaw, Math.PI), .6);
            // a post of a gate behind them, met from the side as they pass: it is nearer for a moment and goes back
            Begin(Wall(3, .4)); Go(3, 0); Assert.Greater(s.Dist, 2.9); Assert.Less(Math.Abs(s.Pitch - Stroll.PITCH), .3, "beside the post, not from high up");
            // nothing is free: as near as it may be
            Begin((px, py, pz, ux, uy, uz, far) => .3); Go(4, 0); Assert.AreEqual(.7, s.Dist, .05); Assert.LessOrEqual(s.Pitch, Stroll.HIGHEST);
        }

        [Test]
        public void MoreThanTheHeadIsSeen()
        {
            // a ridge right behind them up to their shoulders, a step wide: the head is over it for a low camera, the body is not
            Begin(Wall(.36, 2, .5)); Go(4, 0); double dx = eye[0] - s.X, dy = eye[1] - s.Y + .14, dz = eye[2] - s.Z, l = Math.Sqrt(dx * dx + dy * dy + dz * dz); Assert.GreaterOrEqual(s.Open(s.X, s.Y - .14, s.Z, dx / l, dy / l, dz / l, l), l - .25);
        }

        [Test]
        public void TheFingerLooksRound()
        {
            Begin(); Go(1); s.Turn(1.2, .4); Go(1); Assert.AreEqual(1.2, Off(s.Yaw, Math.PI), .01); Assert.AreEqual(Stroll.PITCH + .4, s.Pitch, .02); Go(2.5); Assert.AreEqual(1.2, Off(s.Yaw, Math.PI), .01, "it stays as the finger left it");
            Go(8); Assert.Less(Off(s.Yaw, Math.PI), .1, "then behind them again"); Assert.AreEqual(Stroll.PITCH + .4, s.Pitch, .05, "as high as the player likes it");
            s.Turn(0, 9); Go(1); Assert.LessOrEqual(s.Pitch, Stroll.HIGHEST + 1e-9); s.Turn(0, -9); Go(1); Assert.GreaterOrEqual(s.Pitch, Stroll.LOWEST - 1e-9);
            s.Zoom(100); Go(5); Assert.AreEqual(Stroll.FARTHEST, s.Dist, .1); s.Zoom(.001); Go(3); Assert.AreEqual(Stroll.NEAREST, s.Dist, .05);
        }

        [Test]
        public void SomebodyElse()
        {
            Begin(); Go(2); x = 5; z = -3; rot = 2; s.Over(x, z, rot); double was = s.X; Go(DT / 2, 0); Assert.Less(Math.Abs(s.X - was), 1.5, "it goes over, it does not jump"); Go(6, .8); Assert.AreEqual(x, s.X, .25); Assert.Less(Off(s.Yaw, rot + Math.PI), .15);
        }

        [Test]
        public void HowFarItCanGo()
        {
            var land = new SceneRig().land; for (int c = 0; c < land.N; c++) land.CurY[c] = land.TgtY[c]; var v = new ViewLine(land); v.Clear(); double gx = 17.5, gz = 14.5, y = land.SampleY(gx, gz) + .5, X = gx + TerraMath.Wdx(gx, gz), Z = gz + TerraMath.Wdz(gx, gz); int own = land.Idx(17, 14);
            double Open(double ux, double uy, double uz, double far = 4, Func<int, double> high = null) => v.Open(X, y, Z, ux, uy, uz, far, .2, high ?? (c => land.Bld[c] > 0 ? 1.5 : 0));
            Assert.AreEqual(4, Open(0, 1, 0)); Assert.AreEqual(.3, Open(0, -1, 0), .13, "the ground"); Assert.AreEqual(4, Open(0, .3, .95), "over the lawn");
            land.Bld[land.Idx(17, 16)] = 1; Assert.Less(Open(0, 0, 1), 1.9, "a house"); Assert.Greater(Open(0, 0, 1), .9); Assert.AreEqual(4, Open(0, .8, .6), "over its roof"); land.Bld[own] = land.Bld[land.Idx(17, 15)] = 1; Assert.AreEqual(4, Open(0, .05, 1), "they are at this very house: it does not count");
            land.Bld[own] = land.Bld[land.Idx(17, 15)] = land.Bld[land.Idx(17, 16)] = 0; double tx = X + 1.6; v.Add(tx, Z, .4, y - .6, y + 1); Assert.AreEqual(1.6 - .4 - .08, Open(1, 0, 0), .14, "a crown"); Assert.Greater(Open(-1, 0, 0), 3, "not on the other side"); Assert.AreEqual(4, Open(.6, .8, 0), "over the crown");
            v.Clear(); v.Add(X + .2, Z, .7, y - .1, y + 1.4); Assert.AreEqual(3, Open(-1, .02, 0, 3), "out from under the leaves they stand among");
        }
    }
}
