// Step U915: who builds a house walks about its site, carries boards, knocks, climbs the scaffold and comes down before the shift is over (Core/Builders).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BuildersTests
    {
        LandShape land; Construction town; Folk folk; Builders builders; Building site; Worksite model; double t, part; long now;

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); land.ArtRevision = 455; var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin); town.IndexBuildings(); t = 0; now = 1000000; town.NowSeconds = () => now;
            folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town, Zones = true, Shifts = true }; town.Folk = folk; folk.Spawn(3); town.Stock.Wood = town.Stock.Stone = town.Stock.Planks = 60;
            Assert.IsTrue(town.SuggestSpot("house", out int i, out int j)); foreach (int c in Enumerable.Range(0, land.N)) if (Math.Abs(c % land.W - i) < 5 && Math.Abs(c / land.W - j) < 5 && land.Bld[c] == 0) land.Obj[c] = 0; site = town.Place(i, j, "house"); Assert.IsNotNull(site); model = House("bld_house_stone1_v0"); builders = new Builders(land, Finds);
        }
        static Worksite House(string name) => new Worksite(BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/housemesh").bytes).First(m => m.Type == name).Pos);
        bool Finds(Building b, out Builders.Place p)
        {
            p = default; if (b != site) return false; double x = b.I + 1, z = b.J + 1; x += TerraMath.Wdx(b.I + 1, b.J + 1); z += TerraMath.Wdz(b.I + 1, b.J + 1); p = new Builders.Place { Of = model, Now = model.At(part, false), X = x, Y = LandShape.LevelY(land.Heights[land.Idx(b.I, b.J)]), Z = z, Cos = Math.Cos(model.Turned), Sin = Math.Sin(model.Turned) }; return true;
        }
        // one frame; f.X, f.Z are the game's, what is drawn is Drawn's
        void Frame(double dt = .05) { t += dt; folk.Update(dt, t); builders.Update(dt, t, folk.People); }
        Folk.Person Worker() { for (int k = 0; k < 2400; k++) { Frame(); var f = folk.People.Find(q => q.State == "work" && q.JobKind == "build"); if (f != null) return f; } Assert.Fail("nobody came"); return null; }

        [Test]
        public void ABoardIsFetchedAndKnockedToAPost([Values(.05, .16, .24)] double at)
        {
            part = at; var f = Worker(); var had = new HashSet<string>(); double least = 9; for (int k = 0; k < 100 && f.JobKind == "build"; k++)
            {
                Frame(); var h = builders.Of(f); if (h == null) continue; had.Add(h.Tool + (f.Builds == 2 ? "!" : "")); Folk.Drawn(f, out double x, out double y, out double z); Finds(site, out var p); p.In(x, z, out x, out z); least = Math.Min(least, Math.Max(Math.Abs(x), Math.Abs(z))); Assert.IsFalse(h.Aloft); Assert.Less(y, p.Y + .3);
            }
            Assert.Less(least, .5, "one works on the plot, not beside it"); Assert.IsTrue(had.Contains("board"));
        }

        [Test]
        public void TheScaffoldIsClimbedAndNobodyLeavesFromUpThere()
        {
            part = .6; folk.Aloft = builders.Aloft; var f = Worker(); f.Role = null; double top = 0, px = 0, py = 0, pz = 0; bool first = true, knocks = false, up = false; double hx = f.X, hz = f.Z; Finds(site, out var p); int climbs = 0;
            for (int k = 0; k < 3000 && f.JobKind == "build"; k++)
            {
                Frame(); if (f.JobKind != "build") break; var h = builders.Of(f); Folk.Drawn(f, out double x, out double y, out double z); if (!first) Assert.Less(Math.Sqrt((x - px) * (x - px) + (y - py) * (y - py) + (z - pz) * (z - pz)), .12, "no leap"); first = false; px = x; py = y; pz = z;
                top = Math.Max(top, y - p.Y); if (h.Aloft && !up) climbs++; up = h.Aloft; if (f.Builds == 2 && y - p.Y > .5) knocks = true; p.In(x, z, out double lx, out double lz); Assert.IsFalse(lx > model.Wx0 && lx < model.Wx1 && lz > model.Wz0 && lz < model.Wz1 && h.Aloft, "not through the walls"); Assert.AreEqual(hx, f.X, 1e-9, "where it is stays"); Assert.AreEqual(hz, f.Z, 1e-9);
            }
            Assert.That(top, Is.InRange(Worksite.STOREY - .02, Worksite.STOREY + .1)); Assert.IsTrue(knocks); Assert.GreaterOrEqual(climbs, 1); Assert.AreNotEqual("build", f.JobKind, "the shift ends"); Assert.Less(py - p.Y, .3, "and on the ground");
            for (int k = 0; k < 200 && f.Builds != 0; k++) Frame(); Assert.AreEqual(0, f.Builds); Assert.AreEqual(0, f.DX, 1e-9); Assert.AreEqual(0, f.DY, 1e-9); Assert.IsNull(builders.Of(f));
        }

        [Test]
        public void WhoHasAWorkplaceOnlyLendsAHandAndAFinishedHouseIsLeft()
        {
            part = .6; var hut = new Building { T = "lumber", I = 2, J = 5, Done = true, Lvl = 1 }; town.List.Add(hut); foreach (var q in folk.People) q.Role = hut; var f = Worker(); for (int k = 0; k < 100 && f.JobKind == "build"; k++) { Frame(); if (builders.Of(f) is Builders.Hand h) Assert.IsFalse(h.Aloft); }
            foreach (var q in folk.People) q.Role = null; town.List.Remove(hut); folk.Aloft = builders.Aloft; bool up = false; for (int k = 0; k < 8000 && !up; k++) { Frame(); up = folk.People.Any(q => q.Builds == 2 && builders.Aloft(q)); } Assert.IsTrue(up);
            town.Finish(site); for (int k = 0; k < 200; k++) Frame(); Assert.IsTrue(folk.People.All(q => q.Builds == 0 && Math.Abs(q.DY) < .3), "down they come");
        }

        // two at one house: a post and a place for each, and one at a time on the scaffold
        [Test]
        public void TwoDoNotStandInOneAnother([Values(.16, .4, .6)] double at)
        {
            part = at; var f = Worker(); var two = folk.People.Where(q => q != f).Take(1).Append(f).ToList(); foreach (var q in two) { q.Role = null; q.X = f.X; q.Z = f.Z; q.Path = null; q.State = "work"; q.JobKind = "build"; q.JobB = site; }
            int close = 0, both = 0, knocks = 0; const int FRAMES = 2400; for (int k = 0; k < FRAMES; k++)
            {
                t += .05; builders.Update(.05, t, two); Folk.Drawn(two[0], out double x, out double y, out double z); Folk.Drawn(two[1], out double px, out double py, out double pz); if (k < 60) continue;
                if (Math.Sqrt((x - px) * (x - px) + (z - pz) * (z - pz)) < .2 && Math.Abs(y - py) < .4) close++; if (two.All(builders.Aloft)) both++; if (two.All(q => q.Builds == 2)) knocks++;
            }
            Assert.AreEqual(0, both); Assert.Less(close, FRAMES * .06); Assert.Greater(knocks, 100);
        }

        [Test]
        public void WhereTheWayIsTakenOneWorksFromTheGrass()
        {
            part = .6; model = House("bld_house_forest1_v0"); for (int c = 0; c < land.N; c++) { int di = c % land.W - site.I, dj = c / land.W - site.J; if (di >= -1 && di <= 2 && dj >= -1 && dj <= 2 && land.Bld[c] == 0 && !(di == -1 && dj == 0)) land.Obj[c] = 11; }
            var f = Worker(); for (int k = 0; k < 400 && f.JobKind == "build"; k++) { Frame(); var h = builders.Of(f); if (h == null) continue; Assert.IsFalse(h.Aloft); Folk.Drawn(f, out double x, out _, out double z); TerraMath.Unwarp(x, z, out x, out z); int c = land.Idx((int)x, (int)z); Assert.IsTrue(land.Obj[c] == 0 || c == folk.CellOf(f), "nobody walks through the flowers"); }
        }
    }
}
