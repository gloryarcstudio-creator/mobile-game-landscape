using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U800: the animals walk on their legs (Core/Gait)
    public class GaitTests
    {
        static float[] World(BuildingMesh b) { var w = new float[b.N * 3]; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); w[k * 3] = (float)x; w[k * 3 + 1] = (float)y; w[k * 3 + 2] = (float)z; } return w; }
        static List<BuildingMesh> Read(string file) => BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/" + file).bytes);

        [Test]
        public void WhatHasFourLegsWalksAndNothingElse()
        {
            var walks = Read("critters").Concat(Read("penmesh")).Where(b => Gait.Of(b.Type, World(b)) != null).Select(b => b.Type).ToHashSet();
            foreach (var t in new[] { "cow", "sheep", "goatbody", "dog", "cat", "bear", "deer", "fox", "badger", "boar_sow", "capybara", "rs_hrs_body", "rs_bis_body", "rs_elk_body", "rs_sh_sheep", "srv_body", "cht_body" }) Assert.IsTrue(walks.Contains(t), t);
            foreach (var t in new[] { "hen", "hare", "frog", "bzr_pies", "bzr_toys", "rs_vz_stool", "rs_rzb_stool", "rs_smb_trestle", "ltr_legs", "zbr_leg", "rs_bis_head", "turtle" }) Assert.IsFalse(walks.Contains(t), t);
        }

        [Test]
        public void ALegKnowsItsCornersAndItsTurn()
        {
            var b = Read("critters").First(x => x.Type == "rs_bis_body"); var g = Gait.Of(b.Type, World(b)); Assert.IsFalse(g.Side, "it looks along z"); Assert.AreEqual(4, g.Legs.Length); Assert.AreEqual(.3, g.Long, .06);
            foreach (var l in g.Legs)
            {
                Assert.AreEqual(1, g.Mark(l.X, l.Foot, l.Z, out double turn), 1e-9); Assert.AreEqual(l.Turn, turn); Assert.AreEqual(0, g.Mark(l.X, l.Hip + .01, l.Z, out _)); double half = g.Mark(l.X, (l.Hip + l.Foot) / 2, l.Z, out _); Assert.AreEqual(.5, half, 1e-9);
                // the ones across from it go with it, the ones beside it against it
                foreach (var o in g.Legs) { double apart = Math.Abs(Math.Sin((o.Turn - l.Turn) / 2)); bool front = l.Z > 0 == o.Z > 0, side = l.X > 0 == o.X > 0; if (front == side) Assert.Less(apart, .35); else Assert.Greater(apart, .9); }
            }
            Assert.AreEqual(0, g.Mark(0, .1, 0, out _), "under its belly"); Assert.IsTrue(Gait.Of("cht_body", World(Read("critters").First(x => x.Type == "cht_body"))).Side, "this one looks along x");
        }

        [Test]
        public void TheFootThatStandsStaysWhereItIs()
        {
            const double LEG = .3, SIZE = 1.2, DT = 1 / 60.0; foreach (double v in new[] { .25, .6, 1.5 })
            {
                var w = new Gait.Walker(); double z = 0; for (int k = 0; k < 240; k++) { w.Step(5, z += v * DT, 0, 1, SIZE, LEG, DT); }
                Assert.Greater(w.Reach, .15 * LEG); Assert.Less(w.Reach, .5 * LEG); double most = 0, sway = 0, was = double.NaN; int stood = 0;
                for (int k = 0; k < 600; k++)
                {
                    w.Step(5, z += v * DT, 0, 1, SIZE, LEG, DT); double foot = z + SIZE * w.Reach * Math.Sin(w.Turn), lift = Math.Max(0, Math.Cos(w.Turn)) * w.Lift; if (lift > 0) { was = double.NaN; most = Math.Max(most, lift); continue; }
                    if (Math.Cos(w.Turn) < -.9) { if (!double.IsNaN(was)) { sway = Math.Max(sway, Math.Abs(foot - was) / DT / v); stood++; } was = foot; } else was = double.NaN;
                }
                Assert.Greater(stood, 10); Assert.Less(sway, .12, "the foot slides at " + v); Assert.Greater(most, .3 * w.Reach);
            }
        }

        [Test]
        public void WhoStandsHasItsLegsStraight()
        {
            var w = new Gait.Walker(); double x = 0; for (int k = 0; k < 120; k++) w.Step(x += .01, 0, 1, 0, 1, .2, 1 / 60.0); Assert.Greater(w.Reach, .02); for (int k = 0; k < 240; k++) w.Step(x, 0, 1, 0, 1, .2, 1 / 60.0); Assert.AreEqual(0, w.Reach, .002);
            // it goes backward: the step goes backward too; somebody else is drawn in its place: no step at all; time stands still: nothing changes
            double turn = w.Turn; w.Step(x -= .001, 0, 1, 0, 1, .2, 1 / 60.0); Assert.Greater((turn - w.Turn + 2 * Math.PI) % (2 * Math.PI), 0); Assert.Less((turn - w.Turn + 2 * Math.PI) % (2 * Math.PI), 1); turn = w.Turn; w.Step(x + 30, 4, 1, 0, 1, .2, 1 / 60.0); Assert.AreEqual(turn, w.Turn); double reach = w.Reach; w.Step(x + 30.01, 4, 1, 0, 1, .2, 0); Assert.AreEqual(reach, w.Reach); Assert.AreEqual(turn, w.Turn);
        }
    }
}
