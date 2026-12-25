// People at the old places (step U843): who is there and when, that they walk on free ground and not through one another, and what they hold.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class RestorersTests
    {
        long now = 1000000; Mysteries old; Lands lands; Restorers men;
        [SetUp]
        public void Places()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = LandShape.FromWorld(w); land.ArtRevision = 455; lands = Lands.FromWorld(w, land); lands.Found = true; for (int k = 1; k < lands.Open.Length; k++) lands.Open[k] = true;
            var town = new Construction(land, lands, new Earthworks(land, lands, new LandSurface(land))) { NowSeconds = () => now }; old = town.Campaign.Places = new Mysteries(town); old.Settle(); men = new Restorers(old);
        }
        void All(int stage) { for (int k = 0; k < old.Stage.Length; k++) { old.Stage[k] = stage; old.Ends[k] = now + 100000; } }

        [Test]
        public void TheyComeWithTheWork()
        {
            men.Update(.05, 0); Assert.AreEqual(0, men.Men.Count); All(Mysteries.KNOWN); men.Update(.05, 0); Assert.AreEqual(0, men.Men.Count);
            old.Stage[1] = Mysteries.WORK; men.Update(.05, 0); Assert.AreEqual(Restorers.EACH, men.Men.Count); Assert.IsTrue(men.Men.All(m => m.Place == 1)); var first = men.Men[0]; old.Stage[2] = Mysteries.WORK; men.Update(.05, 0); Assert.AreEqual(6, men.Men.Count); Assert.AreSame(first, men.Men[0], "those at another place go on with their work");
            old.Stage[1] = Mysteries.READY; men.Update(.05, 0); Assert.AreEqual(1, men.Men.Count(m => m.Place == 1)); old.Stage[1] = Mysteries.DONE; var guest = men.Men.Find(m => m.Place == 1); men.Update(.05, 0); Assert.AreSame(guest, men.Men.Find(m => m.Place == 1)); lands.Open[4] = false; men.Update(.05, 0); Assert.AreEqual(0, men.Men.Count(m => m.Place == 1), "nobody under the clouds");
            All(Mysteries.WORK); lands.Open[4] = true; men.Update(.05, 0); Assert.AreEqual(21, men.Men.Select(m => m.Look).Distinct().Count()); Assert.IsTrue(men.Men.All(m => m.Look >= Restorers.FIRST));
        }

        // how high the things of a place are over each tenth of its ground, up to a person's head
        static double[,] Heights(int place, bool work)
        {
            var h = new double[33, 33]; void Part(Func<List<double>, List<double>, List<double>, List<int>, bool> make)
            {
                var a = new List<double>(); var t = new List<int>(); make(a, new List<double>(), new List<double>(), t);
                for (int k = 0; k < t.Count; k += 3) for (int u = 0; u <= 4; u++) for (int v = 0; u + v <= 4; v++) { double P(int q) => (a[t[k] * 3 + q] * u + a[t[k + 1] * 3 + q] * v + a[t[k + 2] * 3 + q] * (4 - u - v)) / 4; int i = (int)Math.Round(P(0) * 10) + 16, j = (int)Math.Round(P(2) * 10) + 16; double y = P(1); if (i >= 0 && j >= 0 && i < 33 && j < 33 && y < .5) h[i, j] = Math.Max(h[i, j], y); }
            }
            string key = Mysteries.LIST[place].Key; foreach (var part in work ? new[] { Monuments.Of.Stone, Monuments.Of.Fallen } : new[] { Monuments.Of.Stone, Monuments.Of.Raised }) Part((a, b, c, t) => Monuments.Make(key, part, a, b, c, t)); if (work) Part(Monuments.Camp); return h;
        }

        [Test]
        public void TheyWalkOnFreeGround([Values(true, false)] bool work)
        {
            All(work ? Mysteries.WORK : Mysteries.DONE); var free = Enumerable.Range(0, 7).Select(k => Heights(k, work)).ToArray(); var seen = new HashSet<string>(); double t = 0; var last = new Dictionary<int, (double, double)>();
            for (int n = 0; n < 6000; n++)
            {
                men.Update(.05, t += .05);
                foreach (var m in men.Men)
                {
                    Assert.IsTrue(Math.Abs(m.X) < 1.5 && Math.Abs(m.Z) < 1.5, $"{m.Place}/{m.Q} at {m.X:0.00},{m.Z:0.00}"); if (m.Up == 0) Assert.Less(free[m.Place][(int)Math.Round(m.X * 10) + 16, (int)Math.Round(m.Z * 10) + 16], .24, $"{m.Place}/{m.Q} stands in something at {m.X:0.00},{m.Z:0.00}");
                    if (last.TryGetValue(m.Look, out var was)) Assert.Less(Math.Sqrt((m.X - was.Item1) * (m.X - was.Item1) + (m.Z - was.Item2) * (m.Z - was.Item2)), .03); last[m.Look] = (m.X, m.Z); seen.Add(m.Place + ":" + m.Tool);
                    foreach (var o in men.Men) if (o != m && o.Place == m.Place) Assert.Greater(Math.Sqrt((m.X - o.X) * (m.X - o.X) + (m.Z - o.Z) * (m.Z - o.Z)), .13, $"{m.Place}: {m.Q} and {o.Q} at {m.X:0.00},{m.Z:0.00}");
                }
            }
            if (!work) { Assert.AreEqual(9, men.Men.Count); return; }
            for (int k = 0; k < 7; k++) { Assert.IsTrue(seen.Contains(k + ":hammer") && seen.Contains(k + ":saw") && seen.Contains(k + ":") && (seen.Contains(k + ":board") || seen.Contains(k + ":stone")), Mysteries.LIST[k].Key); }
            Assert.IsTrue(seen.Contains("5:stone") && seen.Contains("6:board"), "stones for the terraces, boards for the ship");
        }

        [Test]
        public void WhatTheyHold()
        {
            foreach (string key in Monuments.TOOLS)
            {
                var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Assert.IsTrue(Monuments.Tool(key, p, n, c, t), key); Assert.IsTrue(p.All(v => Math.Abs(v) < .42), key); Assert.Less(t.Count / 3, 700, key); int wrong = 0;
                for (int k = 0; k < t.Count; k += 3) { double[] P(int q) => new[] { p[t[k + q] * 3], p[t[k + q] * 3 + 1], p[t[k + q] * 3 + 2] }; var a = P(0); var b = P(1); var d = P(2); for (int i = 0; i < 3; i++) { b[i] -= a[i]; d[i] -= a[i]; } double dot = 0; for (int q = 0; q < 3; q++) dot += (b[1] * d[2] - b[2] * d[1]) * n[t[k + q] * 3] + (b[2] * d[0] - b[0] * d[2]) * n[t[k + q] * 3 + 1] + (b[0] * d[1] - b[1] * d[0]) * n[t[k + q] * 3 + 2]; if (dot < 0) wrong++; }
                Assert.AreEqual(0, wrong, key);
            }
            Assert.IsFalse(Monuments.Tool("spoon", new List<double>(), new List<double>(), new List<double>(), new List<int>()));
        }
    }
}
