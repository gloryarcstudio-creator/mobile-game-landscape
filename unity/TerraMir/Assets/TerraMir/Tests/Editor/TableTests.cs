// Checks the checkers table and the samovar table of step U52 against the running prototype: the two places at each (a
// table at 14,16, turned a quarter; the third one turned away), how the players lean, the board at the start, a forced
// capture, a whole game played out to a win or a draw (only while both sit there) and the next one set up, a piece's
// place on the board as decW55 gives it; the samovar's first tea told once, a sip now and then, the heat, a steam puff
// starting at its chimney as decW58 gives it (only near the camera) and rising with the wind, and the puffs gone in time.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class TableTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; Tables tb;
        readonly List<string> toasts = new List<string>();

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w);
            lands = Lands.FromWorld(w, land);
            works = new Earthworks(land, lands, new LandSurface(land));
            sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            sites.Folk = folk;
            folk.Spawn(5);
            works.Stock.Wood = 40; works.Stock.Food = 0;
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, sites) { Unseat = folk.Unseat };
            tb = new Tables(folk, land, lands, decor);
            toasts.Clear();
            tb.Toast += (msg, secs) => toasts.Add(msg);
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        [Test]
        public void TwoAtTheCheckersTable()
        {
            int c = Put(14, 16, Folk.T_CHECKERS);
            Assert.IsTrue(Folk.RestKind(Folk.T_CHECKERS));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_CHECKERS));
            var a = folk.People[0]; var b = folk.People[1]; var e = folk.People[2];
            // x, z, rotation.y from the prototype's sit(f)
            SitAt(a, c);
            Assert.IsTrue(a.Rest && a.Chk);
            Assert.AreEqual(0, a.Chs);
            Assert.AreEqual(14.5, a.X, 1e-9); Assert.AreEqual(16.8, a.Z, 1e-9);
            Assert.AreEqual(System.Math.PI, a.Rot, 1e-12);
            Assert.AreEqual(.1, a.SitY, 1e-12);
            Assert.That(a.Wait, Is.InRange(26.0, 38.0));
            a.Wait = 5;
            SitAt(b, c);
            Assert.AreEqual(1, b.Chs, "across the table");
            Assert.AreEqual(14.5, b.X, 1e-9); Assert.AreEqual(16.2, b.Z, 1e-9);
            Assert.AreEqual(0, b.Rot, 1e-12);
            Assert.That(b.Wait, Is.InRange(26.0, 38.0));
            Assert.That(a.Wait, Is.InRange(22.0, 32.0), "the first one stays for the game");
            SitAt(e, c);
            Assert.IsFalse(e.Rest, "two at a table");
            Assert.AreEqual(.3, e.Wait, 1e-12);
            Assert.AreEqual(2, folk.Resting[c]);
            folk.EndRest(a);
            Assert.IsFalse(a.Chk); Assert.AreEqual(-1, a.Chs);
            SitAt(e, c);
            Assert.AreEqual(0, e.Chs, "the place that came free");

            // the leaning: white's player leans in while thinking, the other sits back a little
            tb.UpdateCheckers(.01);
            double t = 1.3;
            Assert.AreEqual(.14 + System.Math.Sin(t * 1.6 + e.Ph) * .04, tb.ChkFolk(e, t), 1e-12);
            Assert.AreEqual(.06 + System.Math.Sin(t * .8 + b.Ph) * .03, tb.ChkFolk(b, t), 1e-12);
            folk.Update(.01, t);
            Assert.AreEqual(tb.ChkFolk(b, t), b.RotX, 1e-12, "Folk.Update leans them");
        }

        [Test]
        public void TheBoardAndACapture()
        {
            var S = Tables.NewGame();
            Assert.AreEqual(12, S.P.Count);
            CollectionAssert.AreEqual(new[] { "1,0", "3,0", "5,0", "0,1", "2,1", "4,1" }, S.P.Where(p => p.W).Select(p => p.I + "," + p.J).ToArray());
            CollectionAssert.AreEqual(new[] { "1,4", "3,4", "5,4", "0,5", "2,5", "4,5" }, S.P.Where(p => !p.W).Select(p => p.I + "," + p.J).ToArray());
            Assert.AreEqual(2.0, S.Mt); Assert.AreEqual(-1, S.Win); Assert.AreEqual(0, S.Turn);

            // white at 2,1 with dark at 3,2 and 1,2 before it: a capture is a must, over either (5,0 could only step)
            S.P = new List<Tables.Piece> {
                new Tables.Piece { I = 2, J = 1, W = true }, new Tables.Piece { I = 5, J = 0, W = true },
                new Tables.Piece { I = 3, J = 2, W = false }, new Tables.Piece { I = 1, J = 2, W = false } };
            for (int k = 0; k < 20; k++)
            {
                S.Mv = null;
                Assert.IsTrue(tb.Step(S));
                Assert.IsNotNull(S.Mv.Cap, "captures first");
                Assert.AreEqual(2, S.Mv.Fi); Assert.AreEqual(1, S.Mv.Fj); Assert.AreEqual(3, S.Mv.Tj);
                Assert.AreEqual(S.Mv.Ti == 4 ? 3 : 1, S.Mv.Cap.I);
            }
            // dark to move with nothing left to move: no move
            S.Turn = 1; S.P = new List<Tables.Piece> { new Tables.Piece { I = 2, J = 0, W = false }, new Tables.Piece { I = 3, J = 3, W = true } };
            S.Mv = null;
            Assert.IsFalse(tb.Step(S));
        }

        [Test]
        public void AGameOfCheckers()
        {
            int c = Put(14, 16, Folk.T_CHECKERS);
            var a = folk.People[0]; var b = folk.People[1];
            SitAt(a, c);
            for (int k = 0; k < 20; k++) tb.UpdateCheckers(.25);
            var S = tb.Chk[c];
            Assert.IsNull(S.Mv, "no game with one player");
            Assert.AreEqual(2.0, S.Mt, "the clock waits too");
            SitAt(b, c);
            a.Wait = b.Wait = 1e9;

            // the first move comes after 2 s and takes .55 s
            for (int k = 0; k < 7; k++) tb.UpdateCheckers(.25);
            Assert.IsNull(S.Mv);
            tb.UpdateCheckers(.25);
            Assert.IsNotNull(S.Mv, "white moves at 2 s");
            Assert.IsTrue(S.Mv.P.W); Assert.AreEqual(1, S.Mv.Fj); Assert.AreEqual(2, S.Mv.Tj);
            Assert.AreEqual(.24, tb.ChkFolk(a, 0), 1e-12, "white's player reaches for the piece");
            var p = S.Mv.P; var mv = S.Mv;
            tb.UpdateCheckers(.275);   // e = .5
            tb.PieceAt(c, S, p, out double x, out double y, out double z);
            tb.Local(c, (mv.Fj + .5 * (mv.Tj - mv.Fj) - 2.5) * .042, .2535 + .04, (mv.Fi + .5 * (mv.Ti - mv.Fi) - 2.5) * .042, out double ex, out double ey, out double ez);
            Assert.AreEqual(ex, x, 1e-9); Assert.AreEqual(ey, y, 1e-9); Assert.AreEqual(ez, z, 1e-9);
            tb.UpdateCheckers(.3);
            Assert.IsNull(S.Mv);
            Assert.AreEqual(1, S.Turn); Assert.AreEqual(1, S.N); Assert.AreEqual(1, tb.ChkMoves);
            Assert.AreEqual(mv.Ti, p.I); Assert.AreEqual(mv.Tj, p.J);
            Assert.That(S.Mt, Is.InRange(1.8, 4.4));

            // played out: a win for the side that still can move, or a draw at 44 moves
            int steps = 0;
            while (tb.ChkGames == 0 && steps++ < 20000) tb.UpdateCheckers(.1);
            Assert.AreEqual(1, tb.ChkGames, "the game ends");
            Assert.IsTrue(folk.ChronKeys.Contains("chk1"));
            Assert.That(S.N, Is.LessThanOrEqualTo(44));
            Assert.AreEqual(S.N, tb.ChkMoves);
            Assert.IsTrue(S.Win == -2 ? S.N >= 44 : S.Win == (S.Turn ^ 1), "the side that cannot move loses");
            Assert.That(S.P.Count(q => q.On), Is.InRange(1, 12));
            Assert.That(S.End, Is.InRange(4.3, 4.5));
            if (S.Win >= 0)
            {
                var won = S.Win == 0 ? a : b;
                Assert.That(tb.ChkFolk(won, .2), Is.LessThanOrEqualTo(-.06), "the winner leans back laughing");
            }
            Assert.AreEqual(0, toasts.Count, "told only near the camera");
            for (int k = 0; k < 46; k++) tb.UpdateCheckers(.1);
            Assert.AreEqual(-1, S.Win, "a new game");
            Assert.AreEqual(12, S.P.Count(q => q.On)); Assert.AreEqual(0, S.N); Assert.AreEqual(0, S.Turn);
            Assert.That(S.Mt, Is.InRange(2.0, 2.5));
        }

        [Test]
        public void APieceOnTheBoard()
        {
            int c = Put(14, 16, Folk.T_CHECKERS);
            tb.UpdateCheckers(.01);
            var S = tb.Chk[c];
            var p = S.P.First(q => q.I == 1 && q.J == 0);
            tb.PieceAt(c, S, p, out double x, out double y, out double z);
            // decW55(c) applied to ((0 - 2.5) .042, .2535, (1 - 2.5) .042) in the prototype
            Assert.AreEqual(14.339911515872208, x, 1e-6); Assert.AreEqual(1.4535000476837159, y, 1e-6); Assert.AreEqual(16.564730736962247, z, 1e-6);
        }

        [Test]
        public void TeaAtTheSamovar()
        {
            int c = Put(14, 16, Folk.T_SAMOVAR);
            Assert.IsTrue(Folk.RestKind(Folk.T_SAMOVAR));
            var a = folk.People[0]; var b = folk.People[1]; var e = folk.People[2];
            SitAt(a, c);
            Assert.IsTrue(a.Rest && a.Tea);
            Assert.AreEqual(0, a.Teas);
            Assert.AreEqual(14.5, a.X, 1e-9); Assert.AreEqual(16.82, a.Z, 1e-9);
            Assert.AreEqual(System.Math.PI, a.Rot, 1e-12);
            Assert.AreEqual(.12, a.SitY, 1e-12);
            Assert.That(a.Wait, Is.InRange(24.0, 36.0));
            Assert.AreEqual(0, tb.TeaN);
            a.Wait = 5;
            SitAt(b, c);
            Assert.AreEqual(1, b.Teas);
            Assert.AreEqual(14.5, b.X, 1e-9); Assert.AreEqual(16.18, b.Z, 1e-9);
            Assert.AreEqual(0, b.Rot, 1e-12);
            Assert.That(a.Wait, Is.InRange(20.0, 30.0), "the first one stays for the tea");
            Assert.AreEqual(1, tb.TeaN);
            Assert.IsTrue(folk.ChronKeys.Contains("tea1"));
            CollectionAssert.AreEqual(new[] { Tables.TEA_TOAST }, toasts, "the first tea is told");
            SitAt(e, c);
            Assert.IsFalse(e.Rest, "two at a samovar");

            // a sip now and then: (t .16 + ph .3) mod 1 between .82 and .95
            Assert.AreEqual(.04, Tables.TeaLean(0, 2.396272876577301), 1e-12);
            Assert.AreEqual(-.16, Tables.TeaLean(1.132, 2.396272876577301), 1e-12);
            folk.Update(.01, 1.132);
            Assert.AreEqual(Tables.TeaLean(1.132, a.Ph), a.RotX, 1e-12);
        }

        [Test]
        public void SteamOverTheSamovar()
        {
            int c = Put(14, 16, Folk.T_SAMOVAR);
            var a = folk.People[0]; var b = folk.People[1];
            SitAt(a, c); SitAt(b, c);
            tb.Wind.A = 0; tb.Wind.S = .5;
            for (int k = 0; k < 4; k++) tb.UpdateTea(.5);
            Assert.AreEqual(1 / 3.0, tb.TeaS[c].H, 1e-9, "warm in 6 s");
            Assert.AreEqual(0, tb.Puffs.Count, "no steam far from the camera");
            tb.CamX = 14.5; tb.CamZ = 16.5; tb.CamDist = 30;
            tb.UpdateTea(.05);
            Assert.AreEqual(1, tb.Puffs.Count);
            var p = tb.Puffs[0];
            // decW58(c) applied to (0, .56, -.05) in the prototype, then one step of .05 s up and with the wind
            Assert.AreEqual(14.352911515872208, p.X, 1e-6);
            Assert.AreEqual(1.7600000476837159 + .05 * .16, p.Y, 1e-6);
            Assert.AreEqual(16.459730736962246 + .05 * .09, p.Z, 1e-6);
            Assert.That(p.L, Is.InRange(1.6, 2.4));
            Assert.AreEqual(.32 / tb.TeaS[c].H, tb.TeaS[c].E, 1e-12);
            Assert.AreEqual(.001, Tables.PuffScale(new Tables.Puff { T = 0, L = 2 }), 1e-12);
            Assert.AreEqual(1.14, Tables.PuffScale(new Tables.Puff { T = .8, L = 2 }), 1e-12);

            folk.EndRest(a); folk.EndRest(b);
            tb.CamDist = 99;
            for (int k = 0; k < 25; k++) tb.UpdateTea(.1);
            Assert.AreEqual(0, tb.Puffs.Count, "gone in 2.4 s");
            Assert.AreEqual(1 / 3.0 + .05 / 6 - 2.5 / 40, tb.TeaS[c].H, 1e-9, "cooling in 40 s");
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/tablemesh").bytes);
            CollectionAssert.AreEqual(new[] { "piece_w", "piece_b", "puff" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 96, 96, 240 }, list.Select(m => m.N).ToArray());
        }
    }
}
