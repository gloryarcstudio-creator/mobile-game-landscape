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

        [Test]
        public void BesideOneThatStandsItStaysBeforeTheFace()
        {
            // it breathes and shifts from one leg to the other: that led the camera round behind it in half a minute
            x = z = rot = 0; s = new Stroll(); s.Begin(0, 1, 0, 0, .75); double yaw = s.Yaw; Assert.Less(Off(yaw, .75), .01);
            for (int k = 0; k < 40; k++) { x = k % 2 * .04; z = k % 3 * .03; Go(1, 0); Assert.Less(Off(s.Yaw, yaw), .05, "second " + k); }
            Go(12, 1); Assert.Less(Off(s.Yaw, Math.PI), .15, "it goes: the camera goes behind it");
            Begin(); Go(2, 0); Assert.Less(Off(s.Yaw, Math.PI), .01, "whoever is met from behind is followed as before");
        }

        [Test]
        public void TheCrownInWhichItSitsHidesNothing()
        {
            // a crown round it, as large as .9: from within one sees out, from without it is an obstacle; the trunk stands at one side, there the look back is free
            Func<double, double, double, double, double, double, double, double> crown = (px, py, pz, ux, uy, uz, far) => { double d = Math.Sqrt(px * px + pz * pz); return d < .9 || pz < -.3 ? far : Math.Min(far, d - .9); };
            foreach (bool bower in new[] { true, false })
            {
                x = z = rot = 0; s = new Stroll { Open = crown, Bower = bower }; s.Fit(0, 1.7, .1, 0, 12); s.Begin(0, 1, 0, 0, .75); Go(5, 0);
                if (bower) Assert.Less(Off(s.Yaw, .75), .05, "from outside, where it can be seen"); else Assert.Greater(Off(s.Yaw, .75), .3, "before: round to the trunk");
            }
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

        // step U974: a view of the roofs from high above only where nothing else is left
        [Test]
        public void RatherNearThanFromHighAbove()
        {
            Func<double, double, double, double, double, double, double, double> Hedge(double at) => (px, py, pz, ux, uy, uz, far) => uy < Math.Sin(.8) ? Math.Min(far, at) : far;
            Begin(Hedge(1.65)); Go(4, 0); Assert.Less(s.Pitch, .6, "over the hedge all round there would be a way"); Assert.Greater(s.Dist, 1.2); Begin(Hedge(.5)); Go(4, 0); Assert.Greater(s.Pitch, .8, "but not right behind the head");
        }

        // step U1017: trunks and tables close by on every side: the camera comes nearer, the sky stays in the picture
        [Test]
        public void ATrunkOnTheWayIsNoReasonToClimb()
        {
            Func<double, double, double, double, double, double, double, double> among = (px, py, pz, ux, uy, uz, far) => py < 3 && uy < Math.Sin(1.1) ? Math.Min(far, .8) : far;
            Begin(among); double most = 0; Go(4, 0, () => most = Math.Max(most, s.Pitch)); Assert.Less(most, .75);
        }

        // step U1097: down a ledge: the camera comes after them over its edge or stays before it, but never goes through the ground
        [TestCase(.5)] [TestCase(.9)] [TestCase(1.3)] [TestCase(2.6)]
        public void ItNeverGoesThroughTheGround(double drop)
        {
            double Land(double px, double pz) => pz < 4 ? 1 + drop : pz > 4.25 ? 1 : 1 + drop * (4.25 - pz) / .25; x = z = rot = 0; s = new Stroll { Ground = Land }; s.Begin(0, 1 + drop, 0, 0); s.Pose(eye, at); double was = eye[1], fast = 0, lifted = 0, nearest = 9; Assert.AreEqual(0, s.Lift, "level ground");
            for (double t = 0; t < 12; t += DT)
            {
                z += DT; s.Update(DT, x, Land(x, z), z, rot); s.Pose(eye, at); double l = Math.Sqrt((at[0] - eye[0]) * (at[0] - eye[0]) + (at[1] - eye[1]) * (at[1] - eye[1]) + (at[2] - eye[2]) * (at[2] - eye[2])), sink = (eye[1] - at[1]) / l * .2 + .085, fore = .2 * (at[2] - eye[2]) / l;
                foreach (double q in new[] { 0, .5, 1 }) Assert.Greater(eye[1] - sink * q, Land(eye[0], eye[2] + fore * q), "at " + t); fast = Math.Max(fast, Math.Abs(eye[1] - was) / DT); was = eye[1]; lifted = Math.Max(lifted, s.Lift); nearest = Math.Min(nearest, s.Dist);
            }
            if (drop < .6) Assert.AreEqual(0, lifted, "there is room enough"); if (drop == .9 || drop == 1.3) Assert.Greater(lifted, .02); if (drop > 2) Assert.Greater(lifted, 1.5, "it stays above and looks down after them"); Assert.Greater(nearest, 3, "not nearer"); Assert.Less(fast, 9); Assert.Less(s.Lift, .02, "down again"); Assert.AreEqual(Stroll.DIST, s.Dist, .3);
        }

        // step U1097: a high wall along the way, and the finger turns the camera into it: it comes nearer, it does not climb it
        [Test]
        public void TurnedIntoAWallItComesNearer()
        {
            double Land(double px, double pz) => px < 1.4 ? 1 : px > 1.7 ? 4 : 1 + 10 * (px - 1.4); x = z = rot = 0; s = new Stroll { Ground = Land }; s.Begin(0, 1, 0, 0); double was = s.Dist, leap = 0;
            Go(3, 0, () => { s.Turn(-DT * .6, 0); s.Pose(eye, at); Assert.Greater(eye[1] - .1, Land(eye[0], eye[2])); Assert.LessOrEqual(s.Lift, .61); leap = Math.Max(leap, Math.Abs(s.Dist - was)); was = s.Dist; });
            Assert.Less(s.Dist, 1.7); Assert.Greater(s.Dist, 1); Assert.Less(eye[0], 1.5); Assert.Less(leap, .3, "in no leap");
        }

        // step U1017: when a child has gone home the walk goes on with whoever is near
        [Test]
        public void WhoeverIsNearTakesTheirPlace()
        {
            Folk.Person far = new Folk.Person { X = 9, Z = 0 }, near = new Folk.Person { X = 3, Z = 0 }, swims = new Folk.Person { X = 1, Z = 0, Swim = true }, lies = new Folk.Person { X = 1, Z = 1, Ham = true }; var all = new[] { far, swims, near, lies };
            Assert.AreSame(near, Stroll.Near(all, 0, 0, 2)); Assert.AreSame(far, Stroll.Near(all, 0, 0, 2, 30, near), "not the one who has left"); Assert.IsNull(Stroll.Near(all, 0, 0, 2, 2), "nobody is so near");
            far.State = "walk"; far.Path = new System.Collections.Generic.List<int> { 1, 2, 3, 4, 5 }; Assert.AreSame(near, Stroll.Near(all, 0, 0, 2)); Assert.AreSame(far, Stroll.Near(all, 0, 0, 8), "one on the way counts as nearer"); far.Pi = 3; Assert.AreSame(near, Stroll.Near(all, 0, 0, 8), "who has almost arrived does not");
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

        // step U877: beside an animal (Core/Company)
        static Company Beside(double y, double size, double floor, double turn = 0, double pace = 0) { var c = new Company(); c.Set(3, y, 4, size, floor, turn, pace, 0); return c; }

        [Test]
        public void WhatIsDoneBesideAnAnimal()
        {
            double w = LandShape.WATER; var cow = Beside(2.4, .8, 2); Assert.AreEqual("Подойти", cow.Verb); Assert.AreEqual(2.6, cow.Dist, .01); Assert.AreEqual(Stroll.PITCH, cow.Pitch); Assert.Greater(cow.Y, 2.4); Assert.AreEqual(3, cow.X); Assert.AreEqual(4, cow.Z);
            var gull = Beside(4, .4, 2, 0, 1.2); Assert.AreEqual("Полететь", gull.Verb); Assert.Less(gull.Lowest, 0, "from below against the sky"); gull.Set(3, 4, 4, .4, 2, 0, 0, .1); Assert.AreEqual("Полететь", gull.Verb, "it hovers"); gull.Set(3, 2.2, 4, .4, 2, 0, 0, .1); Assert.AreEqual("Подойти", gull.Verb, "it has come down");
            Assert.AreEqual("Подойти", Beside(4, .4, 2).Verb, "a stork on its nest"); Assert.Less(Beside(4, .4, 2).Lowest, 0); var duck = Beside(w + .1, .5, w - .4, 0, .4); Assert.AreEqual("Поплыть", duck.Verb); Assert.IsFalse(duck.Under); Assert.Less(duck.Pitch, .3);
            var fish = Beside(w - .3, .4, w - .8, 0, .4); Assert.AreEqual("Поплыть", fish.Verb); Assert.IsTrue(fish.Under); Assert.Greater(fish.Pitch, .5, "from above through the water"); Assert.Greater(fish.Y, w, "the camera looks at the water over it");
            Assert.AreEqual("Полететь", Beside(9, 3.5, 2, 0, .5).Verb, "a balloon"); Assert.LessOrEqual(Beside(9, 3.5, 2).Dist, 9.4); Assert.Greater(Beside(9, 3.5, 2).Dist, 8); Assert.Less(Beside(2.05, .1, 2).Dist, 1.3, "a snail from near"); Assert.Greater(Beside(2.4, 0, 2).Dist, 2, "of unknown size");
            // one that goes is followed from behind, one that stands is seen from before, on the side the player looked from
            Assert.Less(Off(Beside(2.4, .8, 2, 1, .5).From(1), 1 + Math.PI), 1e-9); Assert.Less(Off(Beside(2.4, .8, 2, 1).From(1.4), 1.75), 1e-9); Assert.Less(Off(Beside(2.4, .8, 2, 1).From(.4), .25), 1e-9); Assert.AreEqual(.4, Beside(2.4, .8, 2, double.NaN).From(.4), "which way it faces is not known");
        }

        // step U916: one goes with what stays for a while, not with a fish that leaps once
        [TestCase("bear84", true)] [TestCase("gull", true)] [TestCase("fishjump", false)] [TestCase("rainbow", false)] [TestCase(null, false)]
        public void OneGoesWithWhatStays(string key, bool stays) => Assert.AreEqual(stays, Company.Stays(key));

        [Test]
        public void ItKeepsUpWithABirdAndMaySeeItFromBelow()
        {
            x = z = rot = 0; s = new Stroll(); s.Fit(0, 1.6, .12, -.5, 12); s.Begin(0, 1, 0, 0); s.Pose(eye, at); Assert.AreEqual(1, s.Y, 1e-9, "it looks at the bird itself"); Assert.AreEqual(1.6, s.Dist, .01);
            Go(3, 3); Assert.AreEqual(z, s.Z, .3, "three metres a second"); s.Turn(0, -9); Go(1.5, 3); Assert.AreEqual(-.5, s.Pitch, .03); Assert.Less(eye[1], .6, "from below"); s.Zoom(.01); Go(3, 3); Assert.AreEqual(.8, s.Dist, .05);
            // it comes down: the camera is no longer under the ground. Then a resident again
            s.Lowest = Stroll.LOWEST; Go(3, 0); Assert.GreaterOrEqual(s.Pitch, Stroll.LOWEST - .01); s.Fit(); s.Over(x, z, rot); Go(5); Assert.AreEqual(1 + Stroll.HEAD, s.Y, .02); Assert.AreEqual(Stroll.DIST, s.Dist, .05); Assert.AreEqual(Stroll.PITCH, s.Pitch, .02);
            // it begins on the side it is told to
            s = new Stroll(); s.Fit(0, 2, .2); s.Begin(0, 1, 0, 0, .75); Assert.AreEqual(.75, s.Yaw, 1e-9);
        }

        // step U1093: beside a bicycle, at five cells a second, it looked at the road two thirds of a cell behind the wheels; and one who is somewhere else at once draws it along no faster than before
        [Test]
        public void ItKeepsUpWithABicycle()
        {
            Begin(); Go(2); double slow = z - s.Z; Assert.Greater(slow, .08); Go(1.5, 5); for (int k = 0; k < 6; k++) { rot += k % 2 == 0 ? .8 : -.8; Go(.5, 5, () => Assert.Less(TerraMath.JsHypot(x - s.X, z - s.Z), .3)); }
            Go(3, 1); Assert.AreEqual(slow, TerraMath.JsHypot(x - s.X, z - s.Z), .02, "a walker again"); double was = s.X; x += 8; s.Update(DT, x, 1, z, rot); Assert.Less(s.X - was, 8 * .25, "a leap is glided over");
        }

        // step U923: one that flies stays in the middle of the picture; when it has sat down the ground ahead is seen again, softly
        [Test]
        public void TheEyeLooksAtTheBirdItself()
        {
            x = z = rot = 0; s = new Stroll { Ahead = 0 }; s.Fit(0, 1.6, .12, -.5, 12); s.Begin(0, 1, 0, 0); s.Pose(eye, at); Assert.AreEqual(s.Y, at[1], 1e-9); Go(3, 3); s.Pose(eye, at); Assert.AreEqual(s.Y, at[1], 1e-9);
            s.Ahead = 1; double was = 0; for (int k = 0; k < 40; k++) { Go(.1, 0); s.Pose(eye, at); double up = at[1] - s.Y; Assert.That(up - was, Is.InRange(-.01, .04), "softly"); was = up; } Assert.Greater(was, .12);
        }

        [Test]
        public void TheEyeGoesRoundTheStoneAnAnimalLiesAt()
        {
            // a stone round 0, -.5: the animal lies just inside its bounds, and the way from there to the other side of it counts as free
            double Stone(double px, double py, double pz, double ux, double uy, double uz, double far) { bool inside = px * px + (pz + .5) * (pz + .5) < .36; for (double t = 0; t <= far; t += .02) { double qx = px + ux * t, qz = pz + uz * t + .5; bool now = qx * qx + qz * qz < .36 && py + uy * t < 2; if (now && !(inside && t < .5)) return t; } return far; }
            x = z = rot = 0; s = new Stroll { Open = Stone }; s.Fit(0, 1.5, .2); s.Begin(0, 1, 0, 0); Go(4, 0); s.Pose(eye, at); Assert.Greater(eye[2], -.4, "not from behind the stone");
        }

        [Test]
        public void TheWayFromADuck()
        {
            var land = new SceneRig().land; for (int c = 0; c < land.N; c++) land.CurY[c] = land.TgtY[c]; var v = new ViewLine(land); v.Clear(); double gx = 17.5, gz = 14.5, X = gx + TerraMath.Wdx(gx, gz), Z = gz + TerraMath.Wdz(gx, gz), y = land.SampleY(gx, gz) + .1;
            double Open(double up) { double l = Math.Sqrt(1 + up * up); return v.Open(X, y, Z, -1 / l, up / l, 0, 2, .2, c => 0); }
            Assert.AreEqual(2, Open(.3), "a hen's back is lower than the camera may go, and the way begins there"); Assert.Less(Open(-.1), 1, "but not into the ground");
        }

        // step U894: somebody stands right between them and the camera
        [Test]
        public void ItLooksPastWhoeverStandsInTheWay()
        {
            var all = new Bystanders(); all.Tell(null, 0, 1, -1, 0, 1, 0, .2, true); all.Tell(null, 0, 1, 0, 0, 1, 0, .2, true); all.Next(); const double WAIST = 1.2;
            Assert.Greater(all.Hide(0, 1.7, -3, 0, WAIST, 0), .9, "right behind them"); Assert.AreEqual(0, all.Hide(1.6, 1.7, -2.6, 0, WAIST, 0), "from the side"); Assert.AreEqual(0, all.Hide(0, 4, -3, 0, WAIST, 0), "over the head"); Assert.AreEqual(0, all.Hide(0, 1.7, 3, 0, WAIST, 0), "from the front");
            Assert.AreEqual(0, all.Hide(0, 1.7, -.6, 0, WAIST, 0), "whoever stands behind the camera hides nothing");
            Begin(); s.Hidden = all.Hide; Go(6, 0); Assert.AreEqual(0, s.Hidden(eye[0], eye[1], eye[2], s.X, s.Y - .14, s.Z), 1e-9); Assert.Greater(s.Dist, 2.9);
        }

        // step U909: a post stands beside the camera, not in its way: it fills half of the picture all the same
        [Test]
        public void NothingLargeStandsRightBesideTheLens()
        {
            double Post(double px, double py, double pz, double ux, double uy, double uz, double far) { for (double t = 0; t <= far; t += .02) { double qx = px + ux * t - .46, qz = pz + uz * t + 2.9; if (qx * qx + qz * qz < .16) return t; } return far; }
            Begin(); Go(2, 0); s.Pose(eye, at); Assert.AreEqual(0, eye[0], .05, "without it the camera stands right behind");
            Begin(); s.Open = Post; Go(2.4, 0); s.Pose(eye, at); Assert.Less(eye[0], -.4, "it goes to the free side"); Assert.Greater(s.Dist, 3, "and no nearer");
        }
    }
}
