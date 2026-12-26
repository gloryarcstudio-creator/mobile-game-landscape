// Checks the valley's own voice (step U926): nothing is heard of what is not there, each part is as loud as it should be beside the music, the sea is on its
// side, and over a shore, a wood, by day and in the evening the right things are asked for.
using System;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class AmbienceTests
    {
        const int RATE = 24000;
        static float[] Run(Ambience a, double seconds, int block = 512) { var all = new float[(int)(RATE * seconds) / 1024 * 1024 * 2]; var part = new float[block * 2]; for (int at = 0; at < all.Length; at += part.Length) { Array.Clear(part, 0, part.Length); a.Render(part, 2); Array.Copy(part, 0, all, at, part.Length); } return all; }
        static double Loud(float[] a, int ear = -1) { double q = 0; int n = 0; for (int i = 0; i < a.Length; i++) if (ear < 0 || i % 2 == ear) { q += a[i] * a[i]; n++; } return Math.Sqrt(q / n); }

        [Test] public void NothingIsHeardOfWhatIsNotThere() { Assert.Less(Loud(Run(new Ambience(RATE), 3)), 1e-9); }

        [TestCase("surf", .006, .05)] [TestCase("leaves", .002, .02)] [TestCase("wind", .0008, .02)] [TestCase("rain", .008, .05)] [TestCase("crickets", .0008, .012)] [TestCase("birds", .0012, .02)]
        public void EachIsAsLoudAsItShouldBe(string what, double least, double most)
        {
            var a = new Ambience(RATE) { Surf = what == "surf" ? 1 : 0, Leaves = what == "leaves" ? 1 : 0, Wind = what == "wind" ? 1 : 0, Rain = what == "rain" ? 1 : 0, Crickets = what == "crickets" ? 1 : 0, Birds = what == "birds" ? 1 : 0 };
            var s = Run(a, 30); Assert.That(Loud(s), Is.InRange(least, most)); Assert.Less(s.Max(x => Math.Abs(x)), .4); Assert.IsFalse(s.Any(float.IsNaN));
            a.Surf = a.Leaves = a.Wind = a.Rain = a.Crickets = a.Birds = 0; Run(a, 6); Assert.Less(Loud(Run(a, 1)), 1e-4, "it goes away again");
        }

        [Test]
        public void TheSeaIsOnItsSide()
        {
            var right = Run(new Ambience(RATE) { Surf = 1, SurfSide = 1 }, 20); Assert.Greater(Loud(right, 1), Loud(right, 0) * 1.3); var left = Run(new Ambience(RATE) { Surf = 1, SurfSide = -1 }, 20); Assert.Greater(Loud(left, 0), Loud(left, 1) * 1.3);
        }

        [Test]
        public void TheBlockDoesNotMatter()
        {
            float[] Of(int block) => Run(new Ambience(RATE, 4) { Surf = 1, Leaves = 1, Wind = 1, Rain = 1, Crickets = 1, Birds = 1 }, 4, block); var a = Of(256); var b = Of(1024); for (int i = 0; i < a.Length; i++) Assert.AreEqual(a[i], b[i]);
        }

        [Test]
        public void TheGameAsksForWhatIsThere()
        {
            var rig = new SceneRig(); var land = rig.land; var lands = rig.lands; double eve = 0, k = 0, x = 0, z = 0, dist = 16; bool rain = false; var n = new Ambience(RATE);
            var s = new Sound(land, lands) { Nature = n, Songs = new Minstrel(), MusicOn = () => false, Eve = () => eve, WeatherK = () => k, Raining = () => rain, CamX = () => x, CamZ = () => z, CamDist = () => dist, Side = (a, b) => a, Tone = (f, d, v, t, to, w) => Assert.Fail("the page's birds are silent") };
            int Near(Func<int, bool> of, int r) { int best = -1, most = -1; for (int c = 0; c < land.N; c++) { int i = c % land.W, j = c / land.W, q = 0; if (land.Heights[c] < 2 || lands.Hidden(c) || i < r || j < r || i >= land.W - r || j >= land.H - r) continue; for (int b = j - r; b <= j + r; b++) for (int a = i - r; a <= i + r; a++) if (of(land.Idx(a, b))) q++; if (q > most) { most = q; best = c; } } return best; }
            void Go(int c) { x = c % land.W + .5; z = c / land.W + .5; for (int q = 0; q < 8; q++) s.Update(.1); }
            Go(Near(c => land.Obj[c] == Flora.T_TREE, 5)); Assert.Greater(n.Leaves, .5f); Assert.Greater(n.Birds, .5f); Assert.AreEqual(0, n.Crickets); Assert.AreEqual(0, n.Rain); float wood = n.Surf;
            Go(Near(c => land.Heights[c] <= 1, 4)); Assert.Greater(n.Surf, wood + .2f); Assert.Greater(Math.Abs(n.SurfSide), 0);
            eve = 1; Go(Near(c => land.Green(c), 5)); Assert.AreEqual(0, n.Birds); Assert.Greater(n.Crickets, .5f); rain = true; k = 1; s.Update(.1); Assert.AreEqual(0, n.Crickets); Assert.AreEqual(1, n.Rain); float low = n.Wind; dist = 80; rain = false; s.Update(.1); Assert.Greater(n.Wind, low * .9f);
        }
    }
}
