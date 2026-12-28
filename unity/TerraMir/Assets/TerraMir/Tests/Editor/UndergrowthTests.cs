using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Steps U956, U958: the plants of the jungle, the sands, the rocks and the snow
    public class UndergrowthTests
    {
        static LandShape Land() { var land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text)); land.ArtRevision = 455; var turf = new Turf(land); land.Turf = turf.Green; land.Dry = turf.Dry; land.Under = new Undergrowth(land); return land; }
        static Lawn Meadow(LandShape land, Func<int, bool> hidden = null) { hidden ??= c => false; return new Lawn(land, land.Turf, hidden) { Bare = new Strewn(land, land.Turf, hidden), Under = land.Under }; }
        static List<Lawn.Sprig> All(Lawn lawn) { var all = new List<Lawn.Sprig>(); var one = new List<Lawn.Sprig>(); for (int k = 0; k < lawn.Wide * lawn.Deep; k++) { lawn.Fill(k, one); all.AddRange(one); } return all; }
        static int[] Kinds => Enumerable.Range(Undergrowth.FERN, Undergrowth.TORCH - Undergrowth.FERN + 1).ToArray();
        static int Home(int kind) => kind < Undergrowth.AGAVE || kind == Undergrowth.TORCH ? Dweller.JUNGLE : kind < Undergrowth.HEATHER || kind == Undergrowth.OATS ? Dweller.SAND : kind < Undergrowth.COWBERRY ? Dweller.ROCK : Dweller.SNOW;
        static bool Hard(int kind) => kind >= Undergrowth.AGAVE && kind < Undergrowth.HEATHER || kind == Undergrowth.DOGWOOD;       // nobody walks through it
        static int Cell(LandShape land, Lawn.Sprig s) { TerraMath.Unwarp(s.X, s.Z, out double x, out double z); return land.Idx((int)Math.Floor(x), (int)Math.Floor(z)); }

        [Test]
        public void EveryModelIsSoundAndMadeOnce()
        {
            foreach (int kind in Kinds) for (int which = 0; which < Undergrowth.MODELS; which++)
            {
                var m = Undergrowth.Model(kind, which); string what = "kind " + kind + "/" + which; Assert.AreSame(m, Undergrowth.Model(kind, which + Undergrowth.MODELS)); Assert.That(m.Tri.Count / 3, Is.InRange(120, 920), what); foreach (int k in m.Tri) Assert.IsTrue(k >= 0 && k < m.Count, what);
                foreach (double x in m.Pos.Concat(m.Nor).Concat(m.Col)) Assert.IsFalse(double.IsNaN(x) || double.IsInfinity(x), what); foreach (double c in m.Col) Assert.IsTrue(c >= 0 && c <= 1, what);
                double low = 9, high = -9, far = 0; for (int k = 0; k < m.Pos.Count; k += 3) { low = Math.Min(low, m.Pos[k + 1]); high = Math.Max(high, m.Pos[k + 1]); far = Math.Max(far, TerraMath.JsHypot(m.Pos[k], m.Pos[k + 2])); Assert.AreEqual(1, Math.Sqrt(m.Nor[k] * m.Nor[k] + m.Nor[k + 1] * m.Nor[k + 1] + m.Nor[k + 2] * m.Nor[k + 2]), 1e-6, what); }
                Assert.That(low, Is.InRange(-.15, .001), what + " stands on the ground"); Assert.That(high, Is.InRange(kind == Undergrowth.HOUSELEEK ? .04 : .09, .46), what); Assert.That(far, Is.InRange(.09, .40), what);
            }
            Assert.IsNull(Undergrowth.Model(Strewn.LONE, 0)); Assert.IsNull(Undergrowth.Model(Undergrowth.TORCH + 1, 0)); Assert.IsNull(Strewn.Model(Undergrowth.FERN, 0));
        }

        [Test]
        public void EachPlantIsInItsOwnLand()
        {
            var land = Land(); var all = All(Meadow(land)); foreach (int kind in Kinds) Assert.Greater(all.Count(s => s.Kind == kind), 9, "kind " + kind);      // (step U980: none in the houses of the neighbours any more)
            Assert.That(all.Count(s => s.Kind >= Undergrowth.FERN && s.Kind < Undergrowth.AGAVE), Is.InRange(400, 1500));
            foreach (var s in all)
            {
                if (s.Kind < Undergrowth.FERN) { if (s.Kind != Lawn.GRASS && s.Kind < Strewn.MARRAM) Assert.IsFalse(land.Under.Jungle(Cell(land, s)), "no clover in the jungle"); continue; }
                int c = Cell(land, s); Assert.AreEqual(Home(s.Kind), land.Climate[c], "kind " + s.Kind); Assert.AreEqual(0, land.Bld[c]); Assert.AreEqual(0, land.Path[c]); Assert.AreEqual(0, land.Rock[c]); Assert.IsTrue(land.Obj[c] == 0 || land.Obj[c] == Flora.T_TREE);
                Assert.AreEqual(Hard(s.Kind), land.Thorny(c), "kind " + s.Kind); Assert.Greater(s.Y, LandShape.WATER + .15);
                TerraMath.Unwarp(s.X, s.Z, out double x, out double z); for (int k = 0; k < 6; k++) Assert.AreEqual(s.Y, land.SampleY(x + Math.Cos(k * Math.PI / 3) * .16, z + Math.Sin(k * Math.PI / 3) * .16), .2, "on level ground");
            }
            Assert.IsEmpty(All(Meadow(land, c => true)), "a land under the clouds");
        }

        [Test]
        public void TheCushionsKeepApartAndHeatherGrowsInCarpets()
        {
            var land = Land(); var all = All(Meadow(land)).Where(s => s.Kind >= Undergrowth.HEATHER && s.Kind < Undergrowth.DOGWOOD).ToList(); Assert.That(all.Count, Is.InRange(130, 1500)); var heather = all.Where(s => s.Kind == Undergrowth.HEATHER).ToList(); int near = 0;
            foreach (var a in all) foreach (var b in all) if (a.Kind < b.Kind || a.X < b.X) if (Cell(land, a) == Cell(land, b)) Assert.GreaterOrEqual(TerraMath.JsHypot(a.X - b.X, a.Z - b.Z), .30 - 1e-9);
            foreach (var a in heather) if (heather.Any(b => (a.X != b.X || a.Z != b.Z) && TerraMath.JsHypot(a.X - b.X, a.Z - b.Z) < 1.5)) near++; Assert.Greater(near, heather.Count * 2 / 3, "a carpet");
        }

        // step U1011
        [Test]
        public void TorchGingerStandsInFieldsInTheJungle()
        {
            var land = Land(); var lawn = Meadow(land); var all = All(lawn); var torches = all.Where(s => s.Kind == Undergrowth.TORCH).ToList(); Assert.That(torches.Count, Is.InRange(120, 900)); int jungle = 0, fields = 0, near = 0;
            for (int c = 0; c < land.N; c++) { double full = Glades.Torches(land, c); Assert.That(full, Is.InRange(0, 1)); if (land.Climate[c] == Dweller.JUNGLE && land.Heights[c] > 1) jungle++; else Assert.AreEqual(0, full); if (full > .3) fields++; } Assert.That((double)fields / jungle, Is.InRange(.05, .30), "most of the jungle is as it was");
            foreach (var a in torches) { int c = Cell(land, a); Assert.Greater(Glades.Torches(land, c), 0); Assert.AreEqual(0, land.Obj[c]); if (land.Heights[c] == 2) Assert.GreaterOrEqual(land.Dry(c), .6, "not on the beach"); foreach (var b in torches) if (a.X < b.X && Cell(land, b) == c) Assert.GreaterOrEqual(TerraMath.JsHypot(a.X - b.X, a.Z - b.Z), .22 - 1e-9); if (torches.Any(b => (a.X != b.X || a.Z != b.Z) && TerraMath.JsHypot(a.X - b.X, a.Z - b.Z) < 1)) near++; }
            Assert.Greater(near, torches.Count * 3 / 4, "one beside another"); foreach (var s in all) if (s.Kind >= Undergrowth.FERN && s.Kind < Undergrowth.AGAVE && land.Obj[Cell(land, s)] == 0) Assert.LessOrEqual(Glades.Torches(land, Cell(land, s)), .45, "nothing else in a full field");
            int at = Cell(land, torches.First(a => land.Heights[Cell(land, a)] == 2)), patch = at / land.W / Lawn.SIDE * lawn.Wide + at % land.W / Lawn.SIDE; var now = new int[Lawn.SIDE * Lawn.SIDE]; lawn.State(patch, now); Assert.IsFalse(lawn.State(patch, now)); land.SetLevel(at, 1); Assert.IsTrue(lawn.State(patch, now)); Assert.AreEqual(0, Glades.Torches(land, at));
            land.Dry = null; Assert.AreEqual(0, Enumerable.Range(0, land.N).Sum(c => Glades.Torches(land, c)), "none in the world of the page's tests");
        }

        // step U985
        [Test]
        public void GoldenGrassStandsInFieldsOnThePlainsOfTheSands()
        {
            var land = Land(); var lawn = Meadow(land); var all = All(lawn).Where(s => s.Kind == Undergrowth.OATS).ToList(); Assert.That(all.Count, Is.InRange(250, 1200)); int near = 0, sands = 0, fields = 0;
            for (int c = 0; c < land.N; c++) { double full = Glades.Golden(land, c); Assert.That(full, Is.InRange(0, 1)); if (land.Climate[c] == Dweller.SAND && land.Heights[c] > 1) sands++; else Assert.AreEqual(0, full); if (full > .3) fields++; }
            Assert.That((double)fields / sands, Is.InRange(.08, .35), "most of the plain stays open for the beasts");
            foreach (var a in all)
            {
                int c = Cell(land, a); Assert.Greater(Glades.Golden(land, c), 0); if (land.Heights[c] == 2) Assert.GreaterOrEqual(land.Dry(c), .6, "not on the beach"); Assert.Greater(TerraMath.JsHypot(c % land.W + .5 - Volcano.X0, c / land.W + .5 - Volcano.Z0), Volcano.BLEAK);
                if (all.Any(b => (a.X != b.X || a.Z != b.Z) && TerraMath.JsHypot(a.X - b.X, a.Z - b.Z) < 1)) near++;
            }
            Assert.Greater(near, all.Count * 4 / 5, "tufts beside tufts");
            // somebody digs a pond in a field: the grass gives way
            int at = land.Idx((int)Math.Floor(all[0].X), (int)Math.Floor(all[0].Z)); foreach (var a in all) { int c = Cell(land, a); if (land.Heights[c] == 2 && land.Obj[c] == 0) { at = c; break; } }
            int patch = at / land.W / Lawn.SIDE * lawn.Wide + at % land.W / Lawn.SIDE; var now = new int[Lawn.SIDE * Lawn.SIDE]; lawn.State(patch, now); Assert.IsFalse(lawn.State(patch, now)); land.SetLevel(at, 1); Assert.IsTrue(lawn.State(patch, now)); Assert.AreEqual(0, Glades.Golden(land, at));
            land.Dry = null; Assert.AreEqual(0, Enumerable.Range(0, land.N).Sum(c => Glades.Golden(land, c)), "none in the world of the page's tests");
        }

        // step U968
        [Test]
        public void AFieldInTheJungleIsClearedOfItsWildPlants()
        {
            var land = Land(); var lawn = Meadow(land); var one = new List<Lawn.Sprig>(); var before = All(lawn); int patch = -1, cell = -1; bool Wild(Lawn.Sprig s) => s.Kind >= Undergrowth.FERN && s.Kind < Undergrowth.AGAVE;
            for (int k = 0; k < lawn.Wide * lawn.Deep && patch < 0; k++) { lawn.Fill(k, one); foreach (var s in one) if (Wild(s) && land.Obj[Cell(land, s)] == 0 && one.Any(g => g.Cell == s.Cell && g.Kind == Lawn.GRASS)) { patch = k; cell = s.Cell; break; } }
            Assert.GreaterOrEqual(patch, 0); var now = new int[Lawn.SIDE * Lawn.SIDE]; lawn.State(patch, now); Assert.IsFalse(lawn.State(patch, now)); int c = land.Idx(patch % lawn.Wide * Lawn.SIDE + cell % Lawn.SIDE, patch / lawn.Wide * Lawn.SIDE + cell / Lawn.SIDE);
            land.Acre = new HashSet<int> { c }; Assert.IsTrue(lawn.State(patch, now), "the meadow is planted anew"); lawn.Fill(patch, one); Assert.IsFalse(one.Any(s => s.Cell == cell && Wild(s))); Assert.IsTrue(one.Any(s => s.Cell == cell && s.Kind == Lawn.GRASS), "the grass gives way by itself, where a furrow is");
            land.Acre = null; Assert.IsTrue(lawn.State(patch, now)); Assert.AreEqual(before.Count, All(lawn).Count, "and all of it comes back");
        }

        [Test]
        public void ThePatchesStaySmall()
        {
            var land = Land(); var lawn = Meadow(land); var one = new List<Lawn.Sprig>(); int most = 0;
            for (int k = 0; k < lawn.Wide * lawn.Deep; k++) { lawn.Fill(k, one); most = Math.Max(most, one.Sum(s => s.Kind >= Undergrowth.FERN ? Undergrowth.Model(s.Kind, (int)(s.Turn * 9)).Count : s.Kind >= Strewn.MARRAM ? Strewn.Model(s.Kind, (int)(s.Turn * 9)).Count : s.Kind == Lawn.GRASS ? 15 : 110)); }
            Assert.Less(most, 40000, "corners in one mesh: 65535 are the end");
        }

        [Test]
        public void NobodyWalksThroughThorns()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = Land(); var lands = Lands.FromWorld(w, land); var ways = new Wayfinder(land, lands); int n = 0;
            for (int c = 0; c < land.N; c++)
            {
                if (!land.Thorny(c)) continue; n++; Assert.IsFalse(ways.Free(c)); Assert.IsTrue(land.Planted(c)); Assert.AreEqual(0, land.Obj[c]);
                land.Obj[c] = Flora.T_BUSH; Assert.IsFalse(land.Thorny(c), "it goes when something is put there"); land.Obj[c] = 0; land.Path[c] = 1; Assert.IsFalse(land.Thorny(c)); land.Path[c] = 0;
            }
            Assert.That(n, Is.InRange(50, 200)); land.Under = null; for (int c = 0; c < land.N; c++) Assert.IsFalse(land.Thorny(c));
        }

        [Test]
        public void ThornsMakeRoomForWhoNeedsIt()
        {
            var land = Land(); var lawn = Meadow(land); int c = Enumerable.Range(0, land.N).First(k => land.Thorny(k)); double x = c % land.W + .5, z = c / land.W + .5; int patch = (int)z / Lawn.SIDE * lawn.Wide + (int)x / Lawn.SIDE; var was = new int[Lawn.SIDE * Lawn.SIDE];
            lawn.State(patch, was); Assert.IsFalse(lawn.State(patch, was)); land.Under.Spare(x, z, 3); Assert.IsFalse(land.Thorny(c)); Assert.IsTrue(lawn.State(patch, was), "the lawn is made anew"); for (int k = 0; k < land.N; k++) if (land.Thorny(k)) Assert.GreaterOrEqual(TerraMath.JsHypot(k % land.W + .5 - x, k / land.W + .5 - z), 3);
        }

        [Test]
        public void ThePageKnowsNoneOfThem()
        {
            var land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text)); var u = new Undergrowth(land); var L = new List<Lawn.Sprig>(); for (int c = 0; c < land.N; c++) { Assert.IsFalse(u.Thorny(c)); u.Fill(c, 0, L); } Assert.IsEmpty(L);
        }

        [Test]
        public void OnlyWhatIsSoftGivesWayToTheWind()
        {
            foreach (int kind in Kinds) { Assert.AreEqual(0, Undergrowth.Sway(kind, 0)); Assert.AreEqual(kind != Undergrowth.HOUSELEEK && !(kind >= Undergrowth.AGAVE && kind < Undergrowth.HEATHER), Undergrowth.Sway(kind, .3) > 0); Assert.LessOrEqual(Undergrowth.Sway(kind, 5), 1); }
        }
    }
}
