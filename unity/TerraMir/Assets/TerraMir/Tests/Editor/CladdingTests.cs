// What the plain buildings are faced with on the U455 island (step U692).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class CladdingTests
    {
        static int Of(int rgb, double up, double wide = 1, double high = .6) => Cladding.Of((rgb >> 16 & 255) / 255.0, (rgb >> 8 & 255) / 255.0, (rgb & 255) / 255.0, up, wide, high);

        // the page's own colours: the weaver's, the store's, the carpenter's, the fort's roofs; walls of boards, plaster and stone; a field; a lighthouse
        [TestCase(0x7d6aa8, .7, Cladding.TILES)] [TestCase(0x6f7f86, .7, Cladding.TILES)] [TestCase(0x7f5a3c, .7, Cladding.TILES)] [TestCase(0x5a6370, .6, Cladding.TILES)] [TestCase(0x4f7d5a, .7, Cladding.TILES)] [TestCase(0x6f9a62, .7, Cladding.TILES)]
        [TestCase(0xd9b65a, .7, Cladding.THATCH)] [TestCase(0xc2a462, .7, Cladding.THATCH)] [TestCase(0xa07a55, 0, Cladding.BOARDS)] [TestCase(0xa5503a, 0, Cladding.BOARDS)] [TestCase(0x8f5f36, .8, Cladding.BOARDS)] [TestCase(0xe6ca93, 0, Cladding.BOARDS)]
        [TestCase(0xefe4cf, 0, Cladding.PLASTER)] [TestCase(0xf3efe6, 0, Cladding.PAINTED)] [TestCase(0xc8553d, 0, Cladding.PAINTED)] [TestCase(0xb7bcb6, 0, Cladding.STONE)] [TestCase(0xaaa597, 0, Cladding.STONE)] [TestCase(0x8f8a7e, 1, Cladding.FLAGS)] [TestCase(0xb9b4a4, .5, Cladding.FLAGS)]
        [TestCase(0x9cbfcc, 0, Cladding.SIDING)] [TestCase(0x8fbf5a, 0, Cladding.LEAVES)] [TestCase(0xd9c25a, 0, Cladding.THATCH)] [TestCase(0x86b552, .5, Cladding.LEAVES)] [TestCase(0x4f86c6, 0, Cladding.CLOTH)] [TestCase(0xe8e2f0, 0, Cladding.CLOTH)] [TestCase(0xe8dcc0, .6, Cladding.CLOTH)] [TestCase(0x7f5a3c, .3, Cladding.BOARDS)]
        public void EachColourHasItsStuff(int rgb, double up, int want)
        {
            if (rgb == 0xe8dcc0) Assert.AreEqual(Cladding.NONE, Of(rgb, up, .4, .3), "a clay oven, not a tent");
            Assert.AreEqual(want, Of(rgb, up)); Assert.AreEqual(Cladding.NONE, Of(rgb, up, .1, .1), "too small"); Assert.AreEqual(Cladding.NONE, Of(rgb, up, 1, .03), "too thin"); Assert.AreEqual(Cladding.NONE, Of(rgb, -.9), "from below");
        }

        [Test]
        public void TheStuffsAreOnThePicture()
        {
            Assert.AreEqual(Cladding.CLOTH + 1, Cladding.STUFF.Length); Assert.AreEqual(0, Cladding.STUFF[Cladding.NONE].Strength);
            Assert.AreEqual(Cladding.STUFF.Length, new System.Collections.Generic.HashSet<(int, int)>(System.Linq.Enumerable.Select(Cladding.STUFF, s => (s.Col, s.Row))).Count, "each has a cell of its own (tools/textures/cladding.py)");
            for (int k = 1; k < Cladding.STUFF.Length; k++) { var s = Cladding.STUFF[k]; Assert.That(s.Col, Is.InRange(0, 3)); Assert.That(s.Row, Is.InRange(0, 3)); Assert.That(s.Size, Is.InRange(.3, 2)); Assert.That(s.Strength, Is.InRange(.1, 1)); }
        }

        // a decoration is smaller, and so are its boards and stones; its greens are crowns, its whites paper and linen (step U695)
        [TestCase(0x3f8f4a, .4, Cladding.LEAVES)] [TestCase(0x2f7f4f, -.5, Cladding.LEAVES)] [TestCase(0x8a5a34, 0, Cladding.BOARDS)] [TestCase(0xc84f38, .7, Cladding.TILES)] [TestCase(0xe2b23a, .6, Cladding.THATCH)] [TestCase(0xf2efe8, .3, Cladding.NONE)] [TestCase(0x9a9a96, 0, Cladding.STONE)]
        public void ADecorationIsFaced(int rgb, double up, int want)
        {
            double r = (rgb >> 16 & 255) / 255.0, g = (rgb >> 8 & 255) / 255.0, b = (rgb & 255) / 255.0; Assert.AreEqual(want, Cladding.Of(r, g, b, up, .6, .5, true));
            double q = Math.Sqrt(1 - up * up); double[] At(double x, double y) => new[] { x, y * q, -y * up }; var uv = new double[6]; var p = At(0, 0).Concat(At(.4, 0)).Concat(At(.4, .3)).ToArray();
            Assert.AreEqual(want, Cladding.Face(p, r, g, b, uv, .5)); if (want != Cladding.NONE) Assert.AreEqual(.4 / (.5 * Cladding.STUFF[want].Size), Math.Abs(uv[2] - uv[0]), 1e-9);
        }

        // the two triangles of a wall or a roof agree where they meet, the picture is level and upright, and as large as it should be
        [TestCase(0, 0, 1, 0, 1, 0)] [TestCase(1, 0, 0, 0, 1, 0)] [TestCase(-.6, 0, -.8, 0, 1, 0)] [TestCase(0, .6, .8, 0, .8, -.6)] [TestCase(.8, .6, 0, -.6, .8, 0)]
        public void ThePictureLiesStraight(double nx, double ny, double nz, double ux, double uy, double uz)
        {
            double rx = uy * nz - uz * ny, ry = uz * nx - ux * nz, rz = ux * ny - uy * nx;   // to the right of who looks at it
            double[] At(double a, double b) => new[] { 3 + rx * a + ux * b, 1 + ry * a + uy * b, 2 + rz * a + uz * b }; double[] A = At(0, 0), B = At(1.2, 0), C = At(1.2, .7), D = At(0, .7), p = new double[6], q = new double[6];
            int one = Cladding.Face(A.Concat(B).Concat(C).ToArray(), .49, .416, .659, p), two = Cladding.Face(A.Concat(C).Concat(D).ToArray(), .49, .416, .659, q); Assert.AreEqual(one, two); double size = Cladding.STUFF[one].Size;
            Assert.AreEqual(p[0], q[0], 1e-9); Assert.AreEqual(p[1], q[1], 1e-9); Assert.AreEqual(p[4], q[2], 1e-9); Assert.AreEqual(p[5], q[3], 1e-9);
            Assert.AreEqual(1.2 / size, p[2] - p[0], 1e-9, "not mirrored"); Assert.AreEqual(p[1], p[3], 1e-9, "level"); Assert.AreEqual(.7 / size, p[5] - p[3], 1e-9, "upright"); Assert.Greater(p.Concat(q).Min(), 0);
        }

        // step U915: a post, a brace or a board is one piece of timber: its grain runs along it, however it stands, and both its triangles lie on one plank of the tile
        [TestCase(.075, .8, 0, 0, true)] [TestCase(.12, .5, 1.1, 0, true)] [TestCase(.0645, 1.5, .4, 1.2, true)] [TestCase(.05, .4, .3, .7, true)] [TestCase(.3, .8, 0, 0, false)] [TestCase(.15, .25, 0, 0, false)]
        public void APostIsOnePieceOfTimber(double wide, double high, double turn, double lean, bool post)
        {
            double r = 0xa0 / 255.0, g = 0x7a / 255.0, b = 0x55 / 255.0, size = Cladding.STUFF[Cladding.BOARDS].Size; double[] p = new double[6], q = new double[6];
            double[] At(double x, double y) { double z = -y * Math.Sin(lean); return new[] { 2 + x * Math.Cos(turn) + z * Math.Sin(turn), 1 + y * Math.Cos(lean), 3 - x * Math.Sin(turn) + z * Math.Cos(turn) }; }
            double[] A = At(0, 0), B = At(wide, 0), C = At(wide, high), D = At(0, high); Assert.AreEqual(Cladding.BOARDS, Cladding.Face(A.Concat(B).Concat(C).ToArray(), r, g, b, p)); Assert.AreEqual(Cladding.BOARDS, Cladding.Face(A.Concat(C).Concat(D).ToArray(), r, g, b, q));
            Assert.AreEqual(p[0], q[0], 1e-9); Assert.AreEqual(p[1], q[1], 1e-9); Assert.AreEqual(p[4], q[2], 1e-9); Assert.AreEqual(p[5], q[3], 1e-9); Assert.Greater(p.Concat(q).Min(), 0);
            Assert.AreEqual((post ? high : wide) / size, Math.Abs(p[4] - p[0]), 1e-9); Assert.AreEqual((post ? wide : high) / size, Math.Abs(p[5] - p[1]), 1e-9); if (post) Assert.Less(Cladding.PLANKS.Min(x => Math.Abs((p[1] + p[5]) / 2 % 1 - x)), 1e-9, "in the middle of a plank");
        }

        // every building the player can build: most of what is seen of it is faced
        [Test]
        public void TheBuildingsAreFaced()
        {
            var uv = new double[6]; int of = 0; var bare = new List<string>();
            foreach (var d in MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes)
            {
                if (!d.name.StartsWith("bld_") || d.name.StartsWith("bld_house")) continue; of++; double all = 0, faced = 0; double S(float c) => c <= .0031308 ? 12.92 * c : 1.055 * Math.Pow(c, 1 / 2.4) - .055;
                for (int t = 0; t + 8 < d.pos.Length; t += 9)
                {
                    var p = new double[9]; for (int k = 0; k < 9; k++) p[k] = d.pos[t + k]; double ax = p[3] - p[0], ay = p[4] - p[1], az = p[5] - p[2], bx = p[6] - p[0], by = p[7] - p[1], bz = p[8] - p[2], x = ay * bz - az * by, y = az * bx - ax * bz, z = ax * by - ay * bx, l = Math.Sqrt(x * x + y * y + z * z);
                    if (l < 1e-9 || y / l < -.25) continue; all += l; if (Cladding.Face(p, S(d.col[t]), S(d.col[t + 1]), S(d.col[t + 2]), uv) != Cladding.NONE) faced += l; Assert.That(uv, Is.All.InRange(0.0, 20.0));
                }
                if (faced < all * .6) bare.Add($"{d.name} {faced / all:0.00}");
            }
            Assert.Greater(of, 25); Assert.LessOrEqual(bare.Count, 4, string.Join(", ", bare));
        }
    }
}
