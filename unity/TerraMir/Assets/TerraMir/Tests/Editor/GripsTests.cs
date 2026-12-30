// Where the residents of the scenes hold their things (step U726).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class GripsTests
    {
        sealed class Probe : ResidentScene
        {
            public Probe(SceneRig r) : base(r.land, r.lands, r.sites, r.folk, 1) { St = "work"; }
            protected override string Hook => "probe";
            public override void Update(double dt, double t) { }
            public Part Thing(string mesh, params double[][] at) { Parts.Clear(); var p = NewPart(mesh, 8, false); foreach (var m in at) p.Add(m); return p; }
        }

        static double[] Before(Folk.Person f, double x, double y, double z)
        {
            Folk.Drawn(f, out double gx, out double gy, out double gz); return M4.Mul(M4.T(gx, gy, gz), M4.RY(f.Rot), M4.RX(f.RotX), M4.T(x, y, z));
        }
        static void Is(double x, double y, double z, Grips.At? at) { Assert.IsTrue(at.HasValue, "the hand is free"); Assert.AreEqual(x, at.Value.X, 1e-9); Assert.AreEqual(y, at.Value.Y, 1e-9); Assert.AreEqual(z, at.Value.Z, 1e-9); }

        [Test]
        public void EveryThingIsAMeshOfTheGame()
        {
            var known = new HashSet<string>(BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).Select(b => b.Type));
            Assert.AreEqual("", string.Join(" ", Grips.OF.Keys.Concat(new[] { "rs_slc_arm", "rs_jg_arm", "rs_hf_arm" }).Where(k => !known.Contains(k) && !(k.StartsWith("own_") && Herds.Is(k)))));
            foreach (var kv in Grips.OF) for (var g = kv.Value; g != null; g = g.Or) Assert.IsTrue(g.How == Grips.Kind.Each ? g.R.HasValue || g.L.HasValue : g.R.HasValue && (g.How == Grips.Kind.One || g.L.HasValue), kv.Key);
        }

        [Test]
        public void TheHandsGoToTheThing()
        {
            var r = new SceneRig(); var q = new Probe(r); var f = r.folk.People[0]; f.Rot = 1.1; f.RotX = .2;
            q.Thing("rs_vk_spade", Before(f, -.05, .05, .1)); Grips.Find(q, f, out var right, out var left); Is(-.05, .25, .1, right); Is(-.05, .35, .1, left);
            q.Thing("rs_ku_bowl", Before(f, 0, .2, .1)); Grips.Find(q, f, out right, out left); Is(-.055, .23, .1, right); Is(.055, .23, .1, left);
            q.Thing("rs_ku_bowl", M4.Mul(Before(f, 0, .2, .1), M4.RY(Math.PI))); Grips.Find(q, f, out right, out left); Is(-.055, .23, .1, right); Is(.055, .23, .1, left);   // turned round: still one hand on each side
            q.Thing("rs_by_basket", Before(f, .1, .03, .05)); Grips.Find(q, f, out right, out left); Is(.1, .15, .05, left); Assert.IsFalse(right.HasValue, "one hand is enough");
        }

        [Test]
        public void AThingTooFarIsLeftAlone()
        {
            var r = new SceneRig(); var q = new Probe(r); var f = r.folk.People[0];
            q.Thing("rs_vk_spade", Before(f, 0, 0, .6)); Grips.Find(q, f, out var right, out var left); Assert.IsFalse(right.HasValue || left.HasValue);
            q.Thing("rs_by_basket", Before(f, .1, .03, .6), Before(f, .1, .03, .05)); Grips.Find(q, f, out right, out left); Is(.1, .15, .05, left);   // the nearer of two
            q.St = "off"; Grips.Find(q, f, out right, out left); Assert.IsFalse(right.HasValue || left.HasValue); Grips.Find(null, f, out right, out left); Assert.IsFalse(right.HasValue || left.HasValue);
        }

        [Test]
        public void TheArmsOfAScene()
        {
            var r = new SceneRig(); var q = new Probe(r); var f = r.folk.People[0]; f.Rot = -.7; double[] At(double x, double y, double z) { var m = Before(f, x, y, z); return new[] { m[12], m[13], m[14] }; }
            q.Thing("rs_slc_arm", M4.Stick(At(-.075, .27, .02), At(-.1, .5, .05)), M4.Stick(At(.075, .27, .02), At(.2, .27, .02))); Grips.Find(q, f, out var right, out var left); Is(-.1, .5, .05, right); Is(.2, .27, .02, left);
            q.Thing("rs_slc_arm", M4.Stick(At(-.075, .27, .02), At(-.075, 1.2, .02))); Grips.Find(q, f, out right, out left);
            Assert.AreEqual(Grips.STRETCH, Math.Sqrt((right.Value.X + Grips.ARM_X) * (right.Value.X + Grips.ARM_X) + (right.Value.Y - Grips.ARM_Y) * (right.Value.Y - Grips.ARM_Y) + right.Value.Z * right.Value.Z), 1e-9, "an arm is not longer than that"); Assert.IsFalse(left.HasValue);
        }
    }
}
