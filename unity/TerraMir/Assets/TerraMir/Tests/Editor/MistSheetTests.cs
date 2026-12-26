// Step U919: the sheet of the evening's mist lies over the water, thins out to the shore and ends far from what one looks at; the picture of its wisps has no seam.
using System;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class MistSheetTests
    {
        static bool Sea(LandShape land, int i, int j, int far) { for (int b = -far; b <= far; b++) for (int a = -far; a <= far; a++) if (!land.Inb(i + a, j + b) || land.Heights[land.Idx(i + a, j + b)] > 1) return false; return true; }

        [Test]
        public void ItLiesOverTheWaterOnly()
        {
            var land = new SceneRig().land; var sheet = new MistSheet(land); int sea = 0, dry = 0;
            for (int j = 3; j < land.H - 3; j++) for (int i = 3; i < land.W - 3; i++) { double m = sheet.Over(i + .5, j + .5); Assert.That(m, Is.InRange(0, 1)); if (Sea(land, i, j, 1)) { sea++; Assert.Greater(m, .99); } if (land.Below(i + .5, j + .5) >= LandShape.WATER) { dry++; Assert.AreEqual(0, m); } }
            Assert.Greater(sea, 100); Assert.Greater(dry, 100);
        }

        [Test]
        public void ItGoesWithTheViewAndEndsSoftly()
        {
            var land = new SceneRig().land; var sheet = new MistSheet(land); Assert.IsTrue(sheet.Lay(20.4, 20.6)); Assert.IsFalse(sheet.Lay(20.9, 20.1), "the same cell"); double Of(int a, int b) => sheet.Alpha[b * MistSheet.WIDE + a];
            for (int a = 0; a < MistSheet.WIDE; a++) { Assert.AreEqual(0, Of(a, 0)); Assert.AreEqual(0, Of(a, MistSheet.LONG - 1)); } for (int b = 0; b < MistSheet.LONG; b++) { Assert.AreEqual(0, Of(0, b)); Assert.AreEqual(0, Of(MistSheet.WIDE - 1, b)); }
            for (int b = 0; b < MistSheet.LONG; b++) for (int a = 0; a < MistSheet.WIDE; a++) { double x = 20 - MistSheet.HX + (double)a / MistSheet.PER, z = 20 - MistSheet.HZ + (double)b / MistSheet.PER; if (x >= 0 && z >= 0 && x <= land.W && z <= land.H) Assert.LessOrEqual(Of(a, b), sheet.Over(x, z) + 1e-6); }
            Assert.Greater(sheet.Alpha.Max(), .9); Assert.IsTrue(sheet.Lay(21.1, 20.1));
        }

        [Test]
        public void NewLandDrivesItAway()
        {
            var land = new SceneRig().land; int at = -1; for (int c = 0; c < land.N && at < 0; c++) if (Sea(land, c % land.W, c / land.W, 2)) at = c; Assert.GreaterOrEqual(at, 0); int i = at % land.W, j = at / land.W; var sheet = new MistSheet(land); sheet.Lay(i, j); int middle = MistSheet.HZ * MistSheet.PER * MistSheet.WIDE + MistSheet.HX * MistSheet.PER + MistSheet.WIDE + 1;
            Assert.Greater(sheet.Alpha[middle], .9); for (int b = -2; b <= 2; b++) for (int a = -2; a <= 2; a++) { int c = land.Idx(i + a, j + b); land.Heights[c] = 3; land.CurY[c] = land.TgtY[c] = (float)LandShape.LevelY(3); }
            Assert.IsFalse(sheet.Lay(i, j)); sheet.Forget(); Assert.IsTrue(sheet.Lay(i, j)); Assert.AreEqual(0, sheet.Alpha[middle]);
        }

        [Test]
        public void ThePictureHasNoSeam()
        {
            const int S = MistSheet.SIDE; var w = MistSheet.Wisps(); Assert.AreEqual(S * S, w.Length); Assert.AreEqual(0, w.Min()); Assert.AreEqual(1, w.Max()); Assert.That(w.Average(), Is.InRange(.35, .65)); double inside = 0, seam = 0;
            for (int k = 0; k < S; k++) { for (int q = 0; q + 1 < S; q++) inside = Math.Max(inside, Math.Max(Math.Abs(w[k * S + q] - w[k * S + q + 1]), Math.Abs(w[q * S + k] - w[(q + 1) * S + k]))); seam = Math.Max(seam, Math.Max(Math.Abs(w[k * S] - w[k * S + S - 1]), Math.Abs(w[k] - w[(S - 1) * S + k]))); }
            Assert.LessOrEqual(seam, inside * 1.05); Assert.Less(inside, .2);
        }
    }
}
