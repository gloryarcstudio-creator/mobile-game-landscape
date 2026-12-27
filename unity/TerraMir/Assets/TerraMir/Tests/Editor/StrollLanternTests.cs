using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U973: the lantern of an evening walk, and nobody stands in a tree
    public class StrollLanternTests
    {
        SceneRig rig; LandShape land; StrollLantern lamp; Folk.Person f; double eve, t, x0, z0; bool walks, engaged, lit;

        // level free ground, three cells about it
        static (double x, double z) Level(LandShape land)
        {
            for (int c = 0; c < land.N; c++)
            {
                int i = c % land.W, j = c / land.W; if (i < 3 || j < 3 || i > land.W - 4 || j > land.H - 4 || land.Heights[c] < 3) continue; bool ok = true;
                for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) { int o = land.Idx(i + di, j + dj); ok &= land.Heights[o] == land.Heights[c] && land.Bld[o] == 0; } if (ok) return (i + .5, j + .5);
            }
            Assert.Fail("no level ground"); return (0, 0);
        }

        [SetUp]
        public void SetUp()
        {
            rig = new SceneRig(); land = rig.land; land.ArtRevision = 455; (x0, z0) = Level(land); for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) land.Obj[land.Idx((int)x0 + i, (int)z0 + j)] = 0;
            f = new Folk.Person { X = x0, Z = z0, Y = land.StandY(x0, z0) }; eve = 1; t = 0; walks = true; engaged = lit = false;
            lamp = new StrollLantern(land, rig.lands, rig.sites, rig.folk) { Eve = () => eve, Walks = () => walks, Engaged = q => engaged, Lit = q => lit, Plays = h => h.St == "play", CamPX = () => x0, CamPZ = () => z0 + 4 };
        }
        void Run(double seconds, double vx = 0) { for (double s = 0; s < seconds - 1e-9; s += .05) { f.X += vx * .05; f.Y = land.StandY(f.X, f.Z); t += .05; lamp.Update(.05, t); } }
        double Foot => lamp.Lamp.M[0][13] - StrollLantern.FOOT;

        [Test]
        public void ItIsLitOnAWalkInTheEvening()
        {
            lamp.Update(.05, 0); Assert.IsFalse(lamp.Glow.On, "with nobody"); lamp.With(f, null, null); eve = .3; Run(1); Assert.AreEqual(0, lamp.Shown); Assert.AreEqual(0, lamp.Lamp.N, "by day");
            eve = .4; Run(1); Assert.AreEqual(1, lamp.Shown); Assert.AreEqual(1, lamp.Lamp.N); Assert.AreEqual(1, lamp.Flame.N); Assert.IsTrue(lamp.Glow.On); Assert.IsTrue(lamp.Glow.Walks); Assert.AreEqual(StrollLantern.POWER, lamp.Glow.Power, .05); eve = .32; Run(1); Assert.AreEqual(1, lamp.Shown, "it does not go on and off");
            walks = false; Run(1); Assert.AreEqual(0, lamp.Shown); Assert.AreEqual(0, lamp.Lamp.N); Assert.IsFalse(lamp.Glow.On); Assert.IsFalse(lamp.Carries(f));
        }

        [Test]
        public void TheHandHoldsItsRing()
        {
            lamp.With(f, null, null); Run(1); Assert.AreEqual(StrollLantern.Place.Hand, lamp.In); Assert.IsTrue(lamp.Carries(f)); Assert.IsFalse(lamp.Carries(new Folk.Person())); var g = lamp.Grip; var m = lamp.Lamp.M[0];
            Folk.Drawn(f, out double x, out double y, out double z); Assert.AreEqual(m[12], x + g.X, 1e-9); Assert.AreEqual(m[13] + StrollLantern.RAISED, y + g.Y, 1e-9); Assert.AreEqual(m[14], z + g.Z, 1e-9); Assert.Less(g.X, 0, "the right hand");
            double sx = g.X + Grips.ARM_X, sy = g.Y - Grips.ARM_Y; Assert.Less(Math.Sqrt(sx * sx + sy * sy + g.Z * g.Z), Grips.STRETCH, "no farther than an arm goes"); f.Rot = 1.1; Run(1); Assert.AreEqual(g.X, lamp.Grip.X, 1e-9); Assert.AreEqual(g.Z, lamp.Grip.Z, 1e-9);
        }

        [Test]
        public void WhoIsBusySetsItDownAndTakesItUpAgain()
        {
            lamp.With(f, null, null); Run(1); engaged = true; Run(2); Assert.AreEqual(StrollLantern.Place.Ground, lamp.In); Assert.IsFalse(lamp.Carries(f)); double px = lamp.Lamp.M[0][12], pz = lamp.Lamp.M[0][14]; Assert.AreEqual(land.StandY(f.X, f.Z), Foot, .1, "its foot stands on the ground");
            Folk.Drawn(f, out double x, out _, out double z); Assert.That(TerraMath.JsHypot(px - x, pz - z), Is.InRange(.2, .45)); f.Rot = 2; Run(1); Assert.AreEqual(px, lamp.Lamp.M[0][12], 1e-9, "it stays where it is"); Assert.AreEqual(pz, lamp.Lamp.M[0][14], 1e-9);
            Run(1.2, .9); Assert.AreEqual(StrollLantern.Place.Belt, lamp.In, "they go on with full hands"); engaged = false; Run(1); Assert.AreEqual(StrollLantern.Place.Hand, lamp.In);
        }

        [Test]
        public void ItNeverJumps()
        {
            lamp.With(f, null, null); Run(1); double[] was = null; double most = 0;
            void Look(double seconds, double v) { for (double s = 0; s < seconds; s += .05) { Run(.05, v); var m = lamp.Lamp.M[0]; if (was != null) most = Math.Max(most, Math.Sqrt((m[12] - was[0]) * (m[12] - was[0]) + (m[13] - was[1]) * (m[13] - was[1]) + (m[14] - was[2]) * (m[14] - was[2]))); was = new[] { m[12], m[13], m[14] }; } }
            Look(1, 0); engaged = true; Look(2, 0); engaged = false; Look(1, 0); f.State = "work"; Look(.3, 0); f.State = "idle"; Look(1, 0); Assert.Less(most, .12);
        }

        [Test]
        public void WhoHasALightOfTheirOwnNeedsNoSecondOne()
        {
            lamp.With(f, null, null); lit = true; Run(1); Assert.AreEqual(0, lamp.Lamp.N); Assert.IsFalse(lamp.Carries(f)); Assert.IsTrue(lamp.Glow.On); Assert.AreEqual(0, lamp.Glow.Alpha, "their own is seen"); Assert.Greater(lamp.Glow.Power, 1);
        }

        [Test]
        public void AChildHasASmallerOne()
        {
            var h = new Kids.Kid { X = x0, Z = z0, Y = land.StandY(x0, z0), Grow = 1 }; lamp.With(null, h, null); Run(1); Assert.IsTrue(lamp.Carries(h)); var m = lamp.Lamp.M[0]; Assert.AreEqual(StrollLantern.CHILD, Math.Sqrt(m[0] * m[0] + m[1] * m[1] + m[2] * m[2]), 1e-6);
            Assert.Greater(Foot, h.Y - .02, "it does not drag on the ground"); h.St = "play"; Run(2); Assert.IsFalse(lamp.Carries(h));
        }

        [Test]
        public void BesideAnAnimalOnlyTheLightIsThere()
        {
            var b = new Company(); b.Set(x0, 1.4, z0, .5, 1.2, 0, 0, .1); lamp.With(null, null, b); Run(1); Assert.AreEqual(0, lamp.Lamp.N); Assert.IsTrue(lamp.Glow.On); Assert.AreEqual(0, lamp.Glow.Alpha); Assert.Greater(lamp.Glow.Z, z0, "from the side of the one who looks"); double near = lamp.Glow.Power;
            for (int k = 0; k < 40; k++) b.Set(x0, 6, z0, .5, 1.2, 0, 2, .1); Run(.2); Assert.Less(lamp.Glow.Power, near * .1, "none high in the air");
        }

        [Test]
        public void NobodyStandsInATree()
        {
            int c = land.Idx((int)x0, (int)z0); var L = new List<Folk.Person> { f }; var e = new Elbows(land);
            foreach (int kind in new[] { Flora.T_TREE, Flora.T_BUSH, Flora.T_BUSH_EMPTY, Flora.T_ORCHARD })
            {
                land.Obj[c] = (byte)kind; var at = Flora.Place(land, c, 1); double r = (kind == Flora.T_BUSH || kind == Flora.T_BUSH_EMPTY ? Elbows.BUSH : Elbows.TRUNK) * at.Scale, far = 0, step = 0; TerraMath.Unwarp(at.X, at.Z, out double gx, out double gz);
                foreach (var (ox, oz) in new[] { (0.0, 0.0), (.1, 0.0), (-.05, .15) })
                {
                    f.X = gx + ox; f.Z = gz + oz; f.DX = f.DZ = 0; for (int k = 0; k < 90; k++) { double wx = f.DX, wz = f.DZ; e.Update(1 / 30.0, L, q => false); step = Math.Max(step, TerraMath.JsHypot(f.DX - wx, f.DZ - wz)); }
                    Folk.Drawn(f, out double x, out _, out double z); far = TerraMath.JsHypot(x - at.X, z - at.Z); Assert.Greater(far, r - .03, kind + " " + ox); Assert.Less(far, r + .1); double was = f.DX; e.Update(1 / 30.0, L, q => false); Assert.AreEqual(was, f.DX, 1e-3, "and stays there");
                }
                Assert.LessOrEqual(step, .0301, "without a jerk");
            }
            land.Obj[c] = Flora.T_TREE; f.X = x0; f.Z = z0; f.DX = f.DZ = 0; for (int k = 0; k < 60; k++) e.Update(1 / 30.0, L, q => true); Assert.AreEqual(0, f.DX, "a scene has them there"); land.ArtRevision = 0; for (int k = 0; k < 60; k++) e.Update(1 / 30.0, L, q => false); Assert.AreEqual(0, f.DX, "in the world of the page's tests");
        }

        [Test]
        public void TheNightWatchHasTheSameLanternAsBefore()
        {
            List<double> P(string s, List<int> tri) { var p = new List<double>(); Herds.Shape(s, p, new List<double>(), new List<double>(), tri); return p; }
            var ta = new List<int>(); var tb = new List<int>(); var arm = P("rs_wm_lamp", ta); var own = P("own_stl_lamp", tb); Assert.Less(own.Count, arm.Count); Assert.IsTrue(own.SequenceEqual(arm.Skip(arm.Count - own.Count))); Assert.Less(tb.Count, ta.Count);
            double low = 1, high = -1; for (int k = 1; k < own.Count; k += 3) { low = Math.Min(low, own[k]); high = Math.Max(high, own[k]); } Assert.AreEqual(-StrollLantern.FOOT, low, .002); Assert.That(high, Is.InRange(StrollLantern.RAISED, .02));
        }
    }
}
