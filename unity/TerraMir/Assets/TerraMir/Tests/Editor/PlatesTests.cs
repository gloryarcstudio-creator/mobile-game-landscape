// The plates of the interface (step U828): corners stay, the middle stretches, and what lies outside of a plate's place is only its frame, edge and shadow.
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class PlatesTests
    {
        static readonly (string Name, Plates.Look Of)[] ALL = { ("paper", Plates.Paper), ("green", Plates.Green), ("teal", Plates.Teal), ("pressed", Plates.Pressed), ("gold", Plates.Gold), ("card", Plates.Card), ("note", Plates.Note), ("brick", Plates.Brick), ("sheet", Plates.Sheet), ("halo", Plates.Halo), ("rim", Plates.Rim), ("groove", Plates.Groove), ("fill", Plates.Fill), ("full", Plates.Full), ("thumb", Plates.Thumb) };
        static int Alpha(Plates.Picture p, int x, int fromTop) => p.Px[((p.H - 1 - fromTop) * p.W + x) * 4 + 3];
        static int Light(Plates.Picture p, int x, int fromTop) { int o = ((p.H - 1 - fromTop) * p.W + x) * 4; return p.Px[o] + p.Px[o + 1] + p.Px[o + 2]; }

        [Test]
        public void EveryPlateIsWholeInTheMiddleAndRoundAtTheCorners([Values(.65f, 1f, 2f, 2.4f)] float u)
        {
            foreach (var (name, look) in ALL)
            {
                var p = Plates.Draw(look, u); Assert.AreEqual(p.W * p.H * 4, p.Px.Length); Assert.Less(p.W * p.H, 40000, name + " is small"); Assert.Greater(p.W, 2 * p.Side, name); Assert.Greater(p.H, p.Up + p.Low, name);
                if (look.Open) Assert.AreEqual(0, Alpha(p, p.W / 2, p.H / 2), "the frame is empty"); else Assert.AreEqual(255, Alpha(p, p.W / 2, p.H / 2), name); Assert.Less(Alpha(p, 0, 0), 40, name + "'s corner");
                if (!look.Open) for (int x = p.Side; x < p.W - p.Side; x++) Assert.AreEqual(255, Alpha(p, x, p.OutUp + 1 + (look.Down ? (int)System.Math.Ceiling(look.Thick * u) : 0)), name + " from edge to edge");
            }
        }

        // a plate no higher than its round corners would be crushed: the lowest things of the interface are bars of four points
        [Test]
        public void ALowBarHasRoomForItsCorners()
        {
            const float u = 2; foreach (var look in new[] { Plates.Groove, Plates.Fill, Plates.Full }) { var p = Plates.Draw(look, u); Assert.LessOrEqual(p.Up + p.Low - p.OutUp - p.OutLow, 4 * u + 4, "corners"); }
            var button = Plates.Draw(Plates.Paper, u); Assert.LessOrEqual(button.Up + button.Low - button.OutUp - button.OutLow, 19 * u);
        }

        // the pressed one lies on the same place, lower and without its edge
        [Test]
        public void AButtonGoesDownInItsPlace()
        {
            var up = Plates.Draw(Plates.Teal, 2); var down = Plates.Draw(Plates.Pressed, 2); Assert.AreEqual((up.W, up.H, up.Side, up.Up, up.Low, up.OutLow), (down.W, down.H, down.Side, down.Up, down.Low, down.OutLow));
            Assert.AreEqual(255, Alpha(up, up.W / 2, up.OutUp + 1)); Assert.Less(Alpha(down, up.W / 2, up.OutUp + 1), 200, "its upper rim has gone down"); int edge = up.H - up.OutLow + 1; Assert.AreEqual(255, Alpha(up, up.W / 2, edge), "the edge under it"); Assert.Less(Light(up, up.W / 2, edge), Light(up, up.W / 2, up.H / 2), "is darker");
        }
    }
}
