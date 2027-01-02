// Step U1281: residents and children go round a statue, a well or a bed of flowers on their way, and come to a bench when that is where they go (Core/Footprints, Core/Elbows).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class FootprintsTests
    {
        const double DT = 1 / 30.0, WALK = 2.2; const int STATUE = 96, BENCH = 12;
        static LandShape Valley(int revision = 455) { var land = new SceneRig().land; land.ArtRevision = revision; return land; }
        static (double x, double z) Meadow(LandShape land)
        {
            for (int c = 0; c < land.N; c++)
            {
                int i = c % land.W, j = c / land.W; if (i < 2 || j < 3 || i > land.W - 9 || j > land.H - 4 || land.Heights[c] < 3) continue;
                for (int dj = -2; dj <= 2; dj++) for (int di = -1; di <= 6; di++) { int q = land.Idx(i + di, j + dj); land.Heights[q] = 3; land.CurY[q] = land.TgtY[q] = (float)LandShape.LevelY(3); land.Obj[q] = 0; land.Bld[q] = 0; } return (i + .5, j + .5);
            }
            Assert.Fail("no meadow"); return (0, 0);
        }
        static double From(LandShape land, int c, double x, double z) { double u = c % land.W + .5, v = c / land.W + .5; return TerraMath.JsHypot(x - u - TerraMath.Wdx(u, v), z - v - TerraMath.Wdz(u, v)); }

        // along the meadow, a decoration on the third cell: how near they come to its middle. goal: the way ends there. called: the walker is on the way to a scene
        static double Pass(LandShape land, int kind, bool goal, bool called, out double end)
        {
            var (x, z) = Meadow(land); int c = land.Idx((int)(x + 2), (int)z); land.Obj[c] = (byte)kind; var f = new Folk.Person { X = x, Z = z, Y = land.StandY(x, z), State = "walk", Path = new List<int> { c, goal ? c : c + 2 } }; var L = new List<Folk.Person> { f }; var e = new Elbows(land); double near = 9, step = 0;
            for (int k = 0; k < 4 / WALK / DT; k++) { double ox = f.DX, oz = f.DZ; f.X += WALK * DT; land.Around.Next(); e.Update(DT, L, q => called); Folk.Drawn(f, out double px, out _, out double pz); near = Math.Min(near, From(land, c, px, pz)); step = Math.Max(step, TerraMath.JsHypot(f.DX - ox, f.DZ - oz)); }
            Assert.LessOrEqual(step, Elbows.QUICK * DT + 1e-9, "without a jerk"); f.State = "idle"; for (int k = 0; k < 240; k++) { land.Around.Next(); e.Update(DT, L, q => false); } end = TerraMath.JsHypot(f.DX, f.DZ); return near;
        }

        [Test]
        public void TheWayLeadsRoundIt([Values(13, STATUE, Kerbs.BED, 130)] int kind, [Values(false, true)] bool called)
        {
            double wide = Footprints.Of(kind); Assert.Greater(wide, .2); Assert.Greater(Pass(Valley(), kind, false, called, out double end), wide - .03); Assert.Less(end, .06, "and back behind it"); Assert.Less(Pass(Valley(0), kind, false, called, out _), .1, "on the page through it");
        }
        [Test]
        public void WhoComesToABenchComesToIt() { Assert.Less(Pass(Valley(), BENCH, true, false, out _), .1); }

        [Test]
        public void AChildGoesRoundItToo()
        {
            var land = Valley(); var (x, z) = Meadow(land); int c = land.Idx((int)(x + 2), (int)z); land.Obj[c] = STATUE; var h = new Kids.Kid { X = x, Z = z, LX = x, LZ = z, St = "walk", Path = new List<int> { c, c + 2 } }; var e = new Elbows(land); double near = 9, step = 0;
            for (int k = 0; k < 4 / WALK / DT; k++) { double ox = h.DX, oz = h.DZ; h.X += WALK * DT; e.Child(h, DT); near = Math.Min(near, From(land, c, h.X + TerraMath.Wdx(h.X, h.Z) + h.DX, h.Z + TerraMath.Wdz(h.X, h.Z) + h.DZ)); step = Math.Max(step, TerraMath.JsHypot(h.DX - ox, h.DZ - oz)); }
            Assert.Greater(near, Footprints.Of(STATUE) - .03); Assert.Less(step, .1); h.St = "play"; for (int k = 0; k < 90; k++) e.Child(h, DT); Assert.AreEqual(0, h.DX); Assert.AreEqual(0, h.DZ);
        }

        // what one goes under or over, and nothing else, takes no ground; everything else leaves room for a walker in its own cell
        [Test]
        public void EveryDecorationHasItsPlace()
        {
            var open = new HashSet<string> { "fence", "arch", "jetty", "bunting", "goat", "gorodki", "waterwheel" }; var set = JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text); foreach (var d in set.kinds) { double r = Footprints.Of(d.t); Assert.AreEqual(!open.Contains(d.k), r > 0, d.k); Assert.LessOrEqual(r, Footprints.MOST, d.k); }
            foreach (var t in Statues.LIST.Select(q => q.T).Concat(Souvenirs.LIST.Select(q => q.T)).Concat(Trophies.LIST.Select(q => q.T))) Assert.That(Footprints.Of(t), Is.InRange(.2, Footprints.MOST)); foreach (int t in new[] { -1, 0, 1, 2, 3, 4, 5, 9, 200, 255, 300 }) Assert.AreEqual(0, Footprints.Of(t));
        }
    }
}
