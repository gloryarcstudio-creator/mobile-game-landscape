// Checks the earthworks port: hidden lands, the coast strip and the stone cost against the prototype's own
// answers (exported in world.json), and the tools, brush, undo, rollback, confirm and cancel on the start world.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class EarthTests
    {
        WorldData w;
        LandShape land;
        Lands lands;
        LandSurface surf;
        Earthworks works;
        readonly List<string> toasts = new List<string>();

        [SetUp]
        public void SetUp()
        {
            var json = Resources.Load<TextAsset>("TerraMir/world");
            Assert.IsNotNull(json, "Resources/TerraMir/world.json is missing");
            w = JsonUtility.FromJson<WorldData>(json.text);
            land = LandShape.FromWorld(w);
            lands = Lands.FromWorld(w, land);
            surf = new LandSurface(land);
            works = new Earthworks(land, lands, surf) { Stone = 100 };
            toasts.Clear();
            works.Toast += (m, bad) => toasts.Add(m);
        }

        [Test]
        public void HiddenMatchesPrototype()
        {
            Assert.AreEqual(land.N, w.goldenHidden.Length);
            int bad = 0;
            for (int c = 0; c < land.N; c++) if (lands.Hidden(c) != (w.goldenHidden[c] != 0)) bad++;
            Assert.AreEqual(0, bad, "cells where hidden() differs");
        }

        [Test]
        public void CoastStripMatchesPrototype()
        {
            Assert.AreEqual(land.N, w.goldenNear.Length);
            int bad = 0;
            for (int c = 0; c < land.N; c++) if (lands.NearCoast(c) != (w.goldenNear[c] != 0)) bad++;
            Assert.AreEqual(0, bad, "cells where nearCoast73() differs");
        }

        [Test]
        public void StoneCostMatchesPrototype()
        {
            int n = LandShape.MAXL - LandShape.MINL + 1;
            Assert.AreEqual(n * n, w.goldenCost.Length);
            for (int a = 0; a < n; a++)
                for (int b = 0; b < n; b++)
                    Assert.AreEqual(w.goldenCost[a * n + b], Earthworks.Cost73(a + LandShape.MINL, b + LandShape.MINL), $"earthCost73({a + LandShape.MINL},{b + LandShape.MINL})");
        }

        // an open, plain land cell at level h whose 3x3 neighbourhood can all be changed
        int FreeCell(int h)
        {
            for (int j = 2; j < land.H - 2; j++)
                for (int i = 2; i < land.W - 2; i++)
                {
                    bool ok = true;
                    for (int dz = -1; dz <= 1 && ok; dz++)
                        for (int dx = -1; dx <= 1 && ok; dx++)
                        {
                            int c = land.Idx(i + dx, j + dz);
                            if (land.Heights[c] != h || land.Rock[c] != 0 || land.Obj[c] != 0 || lands.Hidden(c) || works.VillageCell(c)) ok = false;
                        }
                    if (ok) return land.Idx(i, j);
                }
            Assert.Fail("no free 3x3 patch at level " + h);
            return -1;
        }

        void Tap(int c) { works.SaveCheckpoint(); works.BeginStroke(c); works.EndStroke(); }

        [Test]
        public void RaiseUndoConfirm()
        {
            int c = FreeCell(2);
            works.Mode = EarthMode.Raise;
            Tap(c);
            Assert.IsNotNull(works.Op);
            Assert.AreEqual(3, works.Op.Cells[c]);
            Assert.AreEqual(2, land.Heights[c], "the rules keep the old level until «Готово»");
            Assert.AreEqual((float)LandShape.LevelY(3), land.TgtY[c], 1e-6, "the ground moves to the preview");
            Assert.AreEqual(1, works.UndoCount);
            Assert.AreEqual("Бесплатно", works.CostText);
            Assert.AreEqual("Слой 0 → +1", works.NoteText);

            Tap(c);
            Assert.AreEqual(4, works.Op.Cells[c]);
            Assert.AreEqual(2, works.UndoCount);
            Assert.AreEqual("Камень: 1 / 100", works.CostText);

            Assert.IsTrue(works.Undo());
            Assert.AreEqual(3, works.Op.Cells[c]);
            Assert.AreEqual(1, works.UndoCount);

            Tap(c);
            Assert.IsTrue(works.Confirm());
            Assert.AreEqual(4, land.Heights[c]);
            Assert.AreEqual(99, works.Stone);
            Assert.IsNull(works.Op);
            Assert.AreEqual(0, works.UndoCount);
            Assert.IsTrue(works.DidEarth);
            Assert.AreEqual(0f, surf.SelOK[c]);
        }

        [Test]
        public void WideBrushChangesNineCells()
        {
            int c = FreeCell(2);
            works.Mode = EarthMode.Lower; works.Brush = 3;
            Tap(c);
            Assert.AreEqual(9, works.Op.Cells.Count);
            foreach (var kv in works.Op.Cells) Assert.AreEqual(1, kv.Value);
            Assert.AreEqual("9 клеток · уровень −1", works.NoteText);
        }

        [Test]
        public void SecondFingerRollsBackTheStroke()
        {
            int c = FreeCell(2);
            works.Mode = EarthMode.Raise;
            Tap(c);
            works.SaveCheckpoint(); works.BeginStroke(c);
            works.MoveStroke(c % land.W + 1, c / land.W, 20);   // a drag paints the first cell and its neighbour
            Assert.AreEqual(2, works.Op.Cells.Count);
            works.Rollback();
            Assert.AreEqual(1, works.Op.Cells.Count);
            Assert.AreEqual(3, works.Op.Cells[c]);
            Assert.AreEqual((float)LandShape.LevelY(2), land.TgtY[c + 1], 1e-6);
            Assert.AreEqual(1, works.UndoCount);
        }

        [Test]
        public void ExtendCarriesTheLevel()
        {
            int c = FreeCell(2), right = c + 1;
            land.Heights[right] = 4; land.SetTarget(right, 4);   // a terrace to pull the level from
            works.Mode = EarthMode.Extend;
            works.SaveCheckpoint(); works.BeginStroke(right);
            works.MoveStroke(c % land.W - 1, c / land.W, 30);    // drag two cells to the left
            works.EndStroke();
            Assert.AreEqual(4, works.Op.Cells[c]);
            Assert.AreEqual(4, works.Op.Cells[c - 1]);
            Assert.IsFalse(works.Op.Cells.ContainsKey(right), "the start cell keeps its level");
        }

        [Test]
        public void EdgeRockAndCloudsAreRefused()
        {
            works.Mode = EarthMode.Raise;
            Tap(land.Idx(0, 5));
            Assert.IsNull(works.Op);
            Assert.AreEqual("Это край карты", toasts[toasts.Count - 1]);

            int rockCell = -1, hiddenCell = -1;
            for (int c = 0; c < land.N; c++)
            {
                int i = c % land.W, j = c / land.W;
                if (i == 0 || j == 0 || i == land.W - 1 || j == land.H - 1) continue;
                if (rockCell < 0 && land.Rock[c] != 0 && !lands.Hidden(c)) rockCell = c;
                if (hiddenCell < 0 && lands.Hidden(c)) hiddenCell = c;
            }
            Assert.GreaterOrEqual(rockCell, 0); Assert.GreaterOrEqual(hiddenCell, 0);
            Tap(rockCell);
            Assert.AreEqual("Скала защищена, её нельзя менять", toasts[toasts.Count - 1]);
            Tap(hiddenCell);
            Assert.AreEqual("Эта земля ещё скрыта облаками", toasts[toasts.Count - 1]);
            Assert.IsNull(works.Op);
            Assert.AreEqual(0, works.UndoCount);
        }

        [Test]
        public void TreesBouldersAndTheVillageAreKept()
        {
            works.Mode = EarthMode.Raise;
            int tree = -1, boulder = -1, bush = -1;
            for (int c = 0; c < land.N; c++)
            {
                if (lands.Hidden(c) || land.Rock[c] != 0 || works.VillageCell(c)) continue;
                int i = c % land.W, j = c / land.W;
                if (i == 0 || j == 0 || i == land.W - 1 || j == land.H - 1) continue;
                if (tree < 0 && land.Obj[c] == Flora.T_TREE) tree = c;
                if (boulder < 0 && land.Obj[c] == Flora.T_BOULDER) boulder = c;
                if (bush < 0 && land.Obj[c] == Flora.T_BUSH) bush = c;
            }
            Assert.GreaterOrEqual(tree, 0); Assert.GreaterOrEqual(boulder, 0); Assert.GreaterOrEqual(bush, 0);
            Tap(tree); Assert.AreEqual("Сначала расчистите дерево: Стройка, затем Убрать", toasts[toasts.Count - 1]);
            Tap(boulder); Assert.AreEqual("Сначала расчистите валун: Стройка, затем Убрать", toasts[toasts.Count - 1]);
            Tap(bush); Assert.AreEqual("Сначала расчистите куст: Стройка, затем Убрать", toasts[toasts.Count - 1]);
            int village = land.Idx(27, 17);   // on the old-garden island, which is under clouds in a new game
            Tap(village); Assert.AreEqual("Эта земля ещё скрыта облаками", toasts[toasts.Count - 1]);
            lands.Found = true;
            Tap(village); Assert.AreEqual("На этом месте стоит настил или дом", toasts[toasts.Count - 1]);
            Assert.IsNull(works.Op);
        }

        [Test]
        public void FirstShoreCellsAreFree()
        {
            // shallow water (level 1) next to open land: the very first change of up to 4 such cells costs nothing
            int target = -1;
            for (int c = 0; c < land.N && target < 0; c++)
            {
                int i = c % land.W, j = c / land.W;
                if (i == 0 || j == 0 || i == land.W - 1 || j == land.H - 1) continue;
                if (land.Heights[c] == 1 && land.Rock[c] == 0 && land.Obj[c] == 0 && !lands.Hidden(c) && !works.VillageCell(c) && lands.NearCoast(c)) target = c;
            }
            Assert.GreaterOrEqual(target, 0);
            works.Mode = EarthMode.Raise;
            Tap(target);
            Assert.AreEqual(2, works.Op.Cells[target]);
            Assert.AreEqual(0, works.Op.Stone);
            works.DidEarth = true; works.Recompute();
            Assert.AreEqual(1, works.Op.Stone, "after the first change, water to land costs a stone");
        }

        [Test]
        public void CancelPutsTheGroundBack()
        {
            int c = FreeCell(2);
            works.Mode = EarthMode.Raise; works.Brush = 3;
            Tap(c);
            works.Cancel();
            Assert.IsNull(works.Op);
            Assert.AreEqual(2, land.Heights[c]);
            Assert.AreEqual((float)LandShape.LevelY(2), land.TgtY[c], 1e-6);
            Assert.AreEqual(0, works.UndoCount);
            for (int k = 0; k < land.N; k++) Assert.AreEqual(0f, surf.SelOK[k]);
        }

        // step U84: after «Готово» the new ground drops .11 and springs back, the clods flying up from it
        [Test]
        public void TheGroundSettles()
        {
            var cl = new Clods(); works.Clods = cl;
            int c = FreeCell(2);
            works.Mode = EarthMode.Raise;
            Tap(c);
            Assert.AreEqual(0, works.ThumpsLeft);
            Assert.IsTrue(works.Confirm());
            Assert.AreEqual(1, works.ThumpsLeft);
            float y = land.CurY[c];
            works.UpdateThumps(.001);
            Assert.AreEqual(0, works.ThumpsLeft, "the first cell at once");
            Assert.AreEqual(y - .11f, land.CurY[c], 1e-6);
            Assert.AreEqual((float)LandShape.LevelY(3), land.TgtY[c], 1e-6, "and back up to its new level");
            var five = cl.P.Where(q => q.A == 0).ToList();
            Assert.AreEqual(5, five.Count);
            foreach (var q in five) CollectionAssert.Contains(Clods.CLOD_COLS, q.Col);
            Assert.AreEqual(1.2, cl.Live, 1e-12);
            works.UpdateThumps(1);
            Assert.AreEqual(y - .11f, land.CurY[c], 1e-6, "once only");
        }

        [Test]
        public void StoneShortageBlocksConfirm()
        {
            int c = FreeCell(2);
            works.Stone = 0; works.Mode = EarthMode.Raise;
            Tap(c); Tap(c);   // 2 -> 4 costs one stone
            Assert.IsTrue(works.Short);
            Assert.IsFalse(works.Confirm());
            Assert.AreEqual(2, land.Heights[c]);
            StringAssert.StartsWith("Не хватает камня", toasts[toasts.Count - 1]);
        }
    }
}
