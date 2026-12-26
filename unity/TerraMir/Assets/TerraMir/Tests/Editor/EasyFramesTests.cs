using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U938: less is made anew in every frame, and what is drawn stays the same
    public class EasyFramesTests
    {
        [Test]
        public void APartsOwnMatricesAreTheOnesOfBefore()
        {
            M4.Turn a = M4.T(3.2, .7, -1.4), b = M4.RY(.83), c = M4.RX(-.31), d = M4.S(.6, 1.2, .9), e = M4.RZ(1.7), f = M4.T(.1, .2, .3); var p = new ResidentScene.Part { Mesh = "x", M = new double[7][] };
            p.Put(a, b); p.Put(a, b, c); p.Put(a, b, c, d); p.Put(a, b, c, d, e); p.Put(a, b, c, d, e, f); p.Put(M4.Mul(a, b), c); Assert.AreEqual(6, p.N);
            var want = new[] { M4.Mul(a, b), M4.Mul(a, b, c), M4.Mul(a, b, c, d), M4.Mul(a, b, c, d, e), M4.Mul(a, b, c, d, e, f), M4.Mul(M4.Mul(a, b), c) }; for (int k = 0; k < want.Length; k++) CollectionAssert.AreEqual(want[k], p.M[k], "with " + (k + 2)); var first = p.M[0];
            p.N = 0; p.Put(b, a); Assert.AreSame(first, p.M[0], "the same matrix, written again"); CollectionAssert.AreEqual(M4.Mul(b, a), p.M[0]); for (int k = 0; k < 20; k++) p.Put(a, b); Assert.AreEqual(7, p.N, "no more than there is room for");
        }

        [Test]
        public void AColourGoesWithItsThing()
        {
            var p = new ResidentScene.Part { Mesh = "x", M = new double[2][], Tint = new double[2][] }; double[] red = { 1, 0, 0 }, blue = { 0, 0, 1 }, green = { 0, 1, 0 }; p.In(red).Put(M4.T(1, 0, 0), M4.RY(1)); p.In(blue).Put(M4.T(2, 0, 0), M4.RY(1)); p.In(green).Put(M4.T(3, 0, 0), M4.RY(1)); Assert.AreEqual(2, p.N); Assert.AreSame(red, p.Tint[0]); Assert.AreSame(blue, p.Tint[1]);
        }

        [Test]
        public void AStickIsLaidAsBefore()
        {
            var r = new double[16]; double[] a = { 1, 2, 3 }, b = { 1.4, .6, 3.9 }; Assert.AreSame(r, M4.Stick(a[0], a[1], a[2], b[0], b[1], b[2], .25, r)); CollectionAssert.AreEqual(M4.Stick(a, b, .25), r); double l = Math.Sqrt(.16 + 1.96 + .81);
            for (int q = 0; q < 3; q++) { Assert.AreEqual(a[q] - (b[q] - a[q]) / l * .25, r[12 + q], 1e-12); Assert.AreEqual(b[q], r[12 + q] + r[4 + q], 1e-12); }
        }

        // whoever plants the garden again only when this number changes misses nothing
        [Test]
        public void TheGardenIsTheSameWhileItsCellsAreTakenAlike()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var rand = new System.Random(938); int same = 0, other = 0;
            string Garden() => string.Join(";", HeadlandPlanting.Sample(land, lands).Select(p => p.Kind + " " + p.X.ToString("R") + " " + p.Y.ToString("R") + " " + p.Z.ToString("R") + " " + p.Size.ToString("R") + " " + p.Turn.ToString("R")));
            string was = Garden(); int taken = HeadlandPlanting.Taken(land); for (int n = 0; n < 160; n++)
            {
                int c = n % 2 == 0 ? land.Idx(1 + rand.Next(24), 1 + rand.Next(29)) : rand.Next(land.N); byte old = land.Obj[c]; land.Obj[c] = (byte)(old == 0 ? Flora.T_BUSH : rand.Next(2) == 0 ? 0 : Flora.T_BUSH_EMPTY); string now = Garden(); int then = HeadlandPlanting.Taken(land); if (then == taken) { Assert.AreEqual(was, now, "cell " + c); same++; } else if (now != was) other++; land.Obj[c] = old; Assert.AreEqual(taken, HeadlandPlanting.Taken(land));
            }
            Assert.Greater(same, 30); Assert.Greater(other, 5);
        }

        [Test]
        public void ABushThatIsRipeAgainIsNoDecoration()
        {
            var rig = new SceneRig(); var land = rig.land; int c = Enumerable.Range(0, land.N).First(q => land.Obj[q] == Flora.T_BUSH); land.Obj[c] = Flora.T_BUSH_EMPTY; rig.folk.BushT[c] = .4f; int all = land.ObjVersion, set = land.SetVersion;
            for (int k = 0; k < 40 && land.Obj[c] != Flora.T_BUSH; k++) rig.folk.Update(.05, k * .05); Assert.AreEqual(Flora.T_BUSH, land.Obj[c]); Assert.Greater(land.ObjVersion, all, "it is drawn anew"); Assert.AreEqual(set, land.SetVersion, "the decorations are not"); land.ObjVersion++; Assert.AreEqual(set + 1, land.SetVersion);
        }
    }
}
