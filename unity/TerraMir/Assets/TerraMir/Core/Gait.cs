// Step U800: animals walk. On the page an animal glides over the ground on four stiff legs. Here every leg swings about its hip as far as the animal goes: the foot that stands stays where it is while
// the body passes over it, the other one is lifted and carried forward, two that lie across from each other at nearly the same time. What moves the animal does not change, only how it is drawn: the
// corners of its legs know how far down they are and when their leg's turn is (Mark), and the drawing tells how far the animal has gone (Walker).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Gait
    {
        public sealed class Leg { public double X, Z, Wide, Deep, Hip, Foot, Turn; }     // its middle, half its width and depth, how high its hip and its foot are, when its turn is (0..2π)
        public Leg[] Legs; public double Long; public bool Side;                          // how long its legs are; the animal looks along x and not along z
        const double BEHIND = .10;                                                        // of a step: a hind leg follows the front one across from it
        // what stands on four legs and does not walk, or walks in another way: what hops, what is carried, furniture
        static readonly HashSet<string> NOT = new HashSet<string> { "bzr_pies", "bzr_toys", "bzr_honey" };

        // the walk of a four-legged animal whose feet stand x to each side and z before and behind its middle (step U990: for models that no page's one stands for)
        public static Gait Four(double x, double z, double wide, double hip)
        {
            var g = new Gait { Legs = new Leg[4], Long = hip }; for (int k = 0; k < 4; k++) { bool front = k < 2, left = k % 2 == 0; g.Legs[k] = new Leg { X = left ? x : -x, Z = front ? z : -z, Wide = wide, Deep = wide, Hip = hip, Turn = 2 * Math.PI * ((front == left ? 0 : .5) + (front ? 0 : BEHIND)) }; }
            return g;
        }

        // the walk of a model (its corners as it stands in the world, three for every triangle), or null
        public static Gait Of(string type, float[] pos)
        {
            if (NOT.Contains(type) || Rounding.Share(type, true) < Rounding.LIVING && type != "boar_pig") return null; int n = pos.Length / 3; double low = double.MaxValue; for (int k = 0; k < n; k++) low = Math.Min(low, pos[k * 3 + 1]);
            var all = new List<double[][]>(); for (int k = 0; k < n;) { var q = new[] { new double[3], new double[3], new double[3], new double[3] }; if (Rounding.Box(pos, k, q[0], q[1], q[2], q[3])) { all.Add(q); k += Rounding.CORNERS; } else k += 3; }
            if (all.Count < 4 || all.Count * Rounding.CORNERS == n && all.Count == 4) return null; var of = Limbs.Find(all, Rounding.Stand(all, Rounding.LIVING), low); var legs = new List<Leg>();
            for (int i = 0; i < all.Count; i++)
            {
                if (of[i] != i) continue; var q = all[i]; double up = Rounding.Up(q), foot = q[0][1] - up; if (foot - low > .5 * up) return null; legs.Add(new Leg { X = q[0][0], Z = q[0][2], Wide = Rounding.Wide(q, 0), Deep = Rounding.Wide(q, 2), Hip = q[0][1] + up, Foot = foot });
            }
            if (legs.Count != 4) return null; double mx = 0, mz = 0, dx = 0, dz = 0; foreach (var l in legs) { mx += l.X / 4; mz += l.Z / 4; } foreach (var l in legs) { dx += Math.Abs(l.X - mx); dz += Math.Abs(l.Z - mz); }
            var g = new Gait { Legs = legs.ToArray(), Side = dx > 1.15 * dz }; int seen = 0; foreach (var l in legs)
            {
                double along = g.Side ? l.X - mx : l.Z - mz, across = g.Side ? l.Z - mz : l.X - mx; bool front = along > 0, left = across > 0; seen |= 1 << ((front ? 2 : 0) + (left ? 1 : 0)); l.Turn = 2 * Math.PI * ((front == left ? 0 : .5) + (front ? 0 : BEHIND)); g.Long += (l.Hip - l.Foot) / 4;
            }
            return seen == 15 && Math.Min(dx, dz) > .02 * g.Long ? g : null;
        }

        // how far down its leg a corner of the model is (0: it belongs to none, 1: at the foot), and when that leg's turn is
        // (step U802: a hoof or a paw is wider than the leg above it, and there is nothing else so low)
        public double Mark(double x, double y, double z, out double turn)
        {
            double best = 0; turn = 0; foreach (var l in Legs)
            {
                double down = (l.Hip - y) / (l.Hip - l.Foot); if (down <= 0) continue; double off = Math.Max(Math.Abs(x - l.X) / l.Wide, Math.Abs(z - l.Z) / l.Deep), foot = 1 + .8 * TerraMath.SStep(.62, .85, down), near = Math.Max(0, Math.Min(1, (2.3 - off / foot) / .9)), w = Math.Min(1.1, down) * near * near * (3 - 2 * near); if (w > best) { best = w; turn = l.Turn; }
            }
            return best;
        }

        // one animal on its way: Turn is where it is in its step, Reach how far a foot goes before and behind the hip, Lift how high it is raised (both in the model's own size)
        public sealed class Walker
        {
            public double Turn, Reach, Lift; public double X => x; public double Z => z; double x, z, go; bool known;
            // at (px, pz), looking along (fx, fz), so large, dt later; leg: how long its legs are
            public void Step(double px, double pz, double fx, double fz, double size, double leg, double dt)
            {
                double dx = px - x, dz = pz - z; x = px; z = pz; double far = Math.Sqrt(dx * dx + dz * dz); if (!known || dt <= 0 || size < 1e-4 || far > size * leg * 6) { if (dt > 0 || !known) known = true; return; }
                double fl = Math.Sqrt(fx * fx + fz * fz), on = fl > 1e-6 ? (dx * fx + dz * fz) / fl / size : 0, pace = Math.Abs(on) / dt / leg;      // leg lengths a second
                double want = pace < .06 ? 0 : Math.Min(1, (pace - .06) / .2); go += (want - go) * Math.Min(1, dt * (want > go ? 7 : 4)); if (go < .004) go = 0;
                double reach = leg * Math.Min(.46, .20 + .10 * pace); Turn += on / reach; Turn -= 2 * Math.PI * Math.Floor(Turn / (2 * Math.PI)); Reach += (reach * go - Reach) * Math.Min(1, dt * 9); Lift = Reach * .55;
            }
        }
    }
}
