// How large the interface is drawn (step U848).
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class SizesTests
    {
        static float Millimetres(float unit, float dpi) => (float)(Sizes.TEXT * unit * 25.4 / dpi);

        [Test]
        public void AsBeforeWithoutTheLargeView()
        {
            Assert.AreEqual(2, Sizes.Unit(2340, 1080, false), 1e-6); Assert.AreEqual(2, Sizes.Unit(1920, 1080, false), 1e-6); Assert.AreEqual(1.0666667f, Sizes.Unit(1024, 768, false), 1e-6); Assert.AreEqual(.65f, Sizes.Unit(300, 200, false)); Assert.AreEqual(2.4f, Sizes.Unit(3200, 1440, false));
        }

        // width, height, dots in an inch: phones, then tablets and a monitor
        [TestCase(2340, 1080, 409, true)] [TestCase(2400, 1080, 393, true)] [TestCase(3200, 1440, 515, true)] [TestCase(1600, 720, 270, true)] [TestCase(1920, 1080, 401, true)] [TestCase(2000, 1200, 224, false)] [TestCase(2560, 1600, 276, false)] [TestCase(1920, 1080, 96, false)] [TestCase(2340, 1080, 0, false)]
        public void SmallLettersInTheHandGrow(int w, int h, int dpi, bool large)
        {
            float was = Sizes.Unit(w, h, false), now = Sizes.Unit(w, h, true); Assert.AreEqual(large, Sizes.Small(was, dpi), dpi > 0 ? Millimetres(was, dpi) + " mm" : ""); Assert.Greater(now, was); if (large) Assert.GreaterOrEqual(Millimetres(now, dpi), 1.95f);
            Assert.GreaterOrEqual(w / now, 899.9f, "the widest rows of buttons still fit"); Assert.GreaterOrEqual(h / now, 420, "and the sheets");
        }
    }
}
