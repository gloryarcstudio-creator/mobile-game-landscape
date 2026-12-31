// The player and the horses of the stable (step U1221): three apples a day, a heart after every few of them, what is saved comes back; the apple flies to the lips, is eaten and the horse is glad; what it wears has no holes.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class BarnfriendsTests
    {
        [Test]
        public void ThreeApplesADayMakeAFriend()
        {
            var m = new Barnfriends(); Assert.AreEqual(0, m.Hearts(0)); Assert.IsTrue(m.Waits(100)); int day = 100, grown = 0; for (; m.Hearts(0) < Barnfriends.HEARTS; day++) { for (int n = 0; n < Barnfriends.ADAY; n++) { int next = m.Next(0), hearts = m.Hearts(0); Assert.IsTrue(m.Give(0, day, out bool grew)); Assert.AreEqual(next == 1, grew); Assert.AreEqual(hearts + (grew ? 1 : 0), m.Hearts(0)); if (grew) grown++; } Assert.AreEqual(0, m.Left(0, day)); Assert.IsFalse(m.Give(0, day, out _), "it has had enough"); Assert.AreEqual(3, m.Left(1, day), "the others have not"); Assert.AreEqual(3, m.Left(0, day + 1)); Assert.Less(day, 110); }
            Assert.AreEqual(5, day - 100, "five days"); Assert.AreEqual(5, grown); Assert.AreEqual(0, m.Next(0)); Assert.IsTrue(m.Waits(day - 1)); for (; m.Hearts(1) < 5 || m.Hearts(2) < 5; day++) for (int n = 0; n < 3; n++) { m.Give(1, day, out _); m.Give(2, day, out _); } Assert.IsFalse(m.Waits(day), "all are friends"); Assert.IsTrue(m.Give(0, day, out bool more)); Assert.IsFalse(more); Assert.IsFalse(m.Give(3, day, out _)); Assert.IsFalse(m.Give(-1, day, out _));
        }

        [Test]
        public void WhatIsSavedComesBack()
        {
            var m = new Barnfriends(); m.Give(1, 77, out _); m.Give(1, 77, out _); m.Give(2, 77, out _); m.Call(4); m.Call(99); var n = new Barnfriends(m.Saved); Assert.AreEqual(m.Saved, n.Saved); Assert.AreEqual(2, n.Apples(1)); Assert.AreEqual(1, n.Left(1, 77)); Assert.AreEqual(3, n.Left(1, 78)); Assert.AreEqual(Barnfriends.FOALS[4], n.Foalname);
            foreach (string s in new[] { null, "", ";;;", "a,b;c;d;e", "5", "-4,99999;-1;9,9,9;77", "1,2,3,4,5;6;1" }) { var q = new Barnfriends(s); for (int k = 0; k < 3; k++) { Assert.That(q.Hearts(k), Is.InRange(0, 5)); Assert.That(q.Left(k, q.Day), Is.InRange(0, 3)); } Assert.IsNotEmpty(q.Foalname); Assert.AreEqual(new Barnfriends(q.Saved).Saved, q.Saved, s); }
            Assert.AreEqual(Barnfriends.FOALS.Length, Barnfriends.FOALS.Distinct().Count()); Assert.IsTrue(Barnfriends.FOALS.All(f => f.Length <= 9), "it fits on its button"); m.Fresh = 1; Assert.AreEqual(m.Hearts(1) - 1, m.Shown(1)); Assert.AreEqual(m.Hearts(2), m.Shown(2));
        }

        [Test]
        public void AnAppleIsEatenAndTheHorseIsGlad([Values(0, 1, 2)] int k, [Values(false, true)] bool dusk)
        {
            var life = new HouseLife(Rooms.Sample(Rooms.HORSEBARN), 5, dusk); for (int n = 0; n < 30 * 20; n++) life.Update(1 / 30.0, o => true); var h = life.Barn.Horses[k]; Assert.IsFalse(life.Feed(3, 0)); Assert.IsTrue(life.Feed(k, 2)); Assert.IsFalse(life.Feed(k, 0), "one after another"); double left = 1, nod = 0; int bites = life.Crunched, glad = life.Glad; bool lifted = false; double[] was = null;
            for (int n = 0; n < 30 * 6; n++)
            {
                double pitch = h.Pitch, yaw = h.Yaw; life.Update(1 / 30.0, o => true); nod = Math.Max(nod, Math.Max(Math.Abs(h.Pitch - pitch), Math.Abs(h.Yaw - yaw))); if (h.Fed >= 0) { Assert.LessOrEqual(h.Left, left); left = h.Left; Assert.IsFalse(h.Eats); if (h.Fed < HouseLife.FLIES) Assert.AreEqual(1, h.Left); lifted |= h.Pitch < .1; }
                var lips = HouseLife.Mouth(h); Assert.That(lips[1], Is.InRange(.05, .75)); if (was != null) Assert.Less(Math.Sqrt(Enumerable.Range(0, 3).Sum(q => (lips[q] - was[q]) * (lips[q] - was[q]))), .06, "its head leaps"); was = lips;
            }
            Assert.Less(h.Fed, 0); Assert.AreEqual(0, left); Assert.AreEqual(bites + 3, life.Crunched); Assert.AreEqual(glad + 1, life.Glad); Assert.IsTrue(lifted, "it lifts its head"); Assert.Less(nod, .16);
        }

        // the lips are where the mesh of the head has them
        [Test]
        public void TheLipsAreOnTheHead()
        {
            var h = new HouseLife.Mount { U = .3, W = -.2, Rot = .7, Pitch = .5, Yaw = -.3 }; var lips = HouseLife.Mouth(h); List<double> pos = new List<double>(), nor = new List<double>(), col = new List<double>(); var tri = new List<int>(); Herds.Shape("own_brn_bayhead", pos, nor, col, tri); double cp = Math.Cos(h.Pitch), sp = Math.Sin(h.Pitch), cy = Math.Cos(h.Yaw), sy = Math.Sin(h.Yaw), cs = Math.Cos(h.Rot), sn = Math.Sin(h.Rot), best = 9;
            for (int q = 0; q < pos.Count; q += 3) { double x = pos[q], y = pos[q + 1] * cp - pos[q + 2] * sp, z = pos[q + 1] * sp + pos[q + 2] * cp, x1 = x * cy + z * sy + Stable.HEAD[0], z1 = -x * sy + z * cy + Stable.HEAD[2]; y += Stable.HEAD[1]; double u = h.U + (x1 * cs + z1 * sn) * h.Size, v = .004 + y * h.Size, w = h.W + (-x1 * sn + z1 * cs) * h.Size; best = Math.Min(best, Math.Sqrt((u - lips[0]) * (u - lips[0]) + (v - lips[1]) * (v - lips[1]) + (w - lips[2]) * (w - lips[2]))); }
            Assert.Less(best, .022);
        }

        [Test]
        public void BowsAndWreaths()
        {
            for (int k = 0; k < 3; k++) foreach (var (name, make, most) in new (string, Action<Sculpt, int>, double)[] { ("bows", Herds.Manebows, .13), ("wreath", Herds.Neckwreath, .12) }) { List<double> pos = new List<double>(), nor = new List<double>(), col = new List<double>(); var tri = new List<int>(); make(new Sculpt(pos, nor, col, tri), k); Assert.Greater(tri.Count, 300, name); Assert.Less(tri.Count / 3, 9000, name); Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), name); double left = -pos.Where((_, q) => q % 3 == 0).Min(), right = pos.Where((_, q) => q % 3 == 0).Max(); Assert.Less(Math.Max(left, right), most, name); Assert.Less(Math.Abs(left - right), .02, name + ": the same on both sides"); }
        }

        [Test]
        public void ItIsHeard()
        {
            var life = new HouseLife(Rooms.Sample(Rooms.HORSEBARN), 5, false); var said = new List<string>(); var heard = new Homely { Tone = (f, d, v, t, to, w) => { }, Rustle = (f, to, d, v, q) => { }, Say = (voice, high, loud) => said.Add(voice) }; for (int n = 0; n < 30; n++) { life.Update(1 / 30.0, o => true); heard.Update(1 / 30.0, life); } int before = heard.Crunches; life.Feed(2, 0); for (int n = 0; n < 30 * 6; n++) { life.Update(1 / 30.0, o => true); heard.Update(1 / 30.0, life); } Assert.AreEqual(before + 3, heard.Crunches); Assert.AreEqual(1, said.Count(s => s == "Neigh"));
        }
    }
}
