// Step U983: fields of poppies and cornflowers on the meadows (Core/Turf). A field is some five cells wide and all of one kind; it thins out toward its edge and leaves the beach
// free. Core/Lawn sets the flowers, Land.shader lays their colour on the turf where the camera is too far for single ones, Core/ChartArt dots them on the map. Null hooks (the world of the page's tests): none.
namespace TerraMir.Core
{
    public static class Glades
    {
        public const double FROM = .57, FULL = .70;    // of the noise that says where the fields lie

        // how full of flowers a cell is, 0 to 1, and of which (Lawn.POPPY, Lawn.CORNFLOWER; 0: no field)
        public static double Rich(LandShape land, int c, out int kind)
        {
            kind = 0; if (land.Dry == null || land.Climate == null || land.Climate[c] != 0 || land.Heights[c] < 2 || !land.Green(c)) return 0; int i = c % land.W, j = c / land.W;
            double full = TerraMath.SStep(FROM, FULL, Lawn.Noise(i * .23 + 35, j * .23 + 61)); if (full <= 0) return 0; double dry = land.Heights[c] > 2 ? 1 : land.Dry(c); if (dry < .6) return 0;
            kind = Lawn.Noise(i * .10 + 57, j * .10 + 41) < .5 ? Lawn.POPPY : Lawn.CORNFLOWER; return full * dry;
        }

        // Step U985: on the plains of the sands stand fields of tall golden grass (Undergrowth.OATS). How thick it stands in a cell, 0 to 1
        public static double Golden(LandShape land, int c)
        {
            if (land.Dry == null || land.Climate == null || land.Climate[c] != Dweller.SAND || land.Heights[c] < 2) return 0; int i = c % land.W, j = c / land.W; double full = TerraMath.SStep(.54, .66, Lawn.Noise(i * .21 + 71, j * .21 + 15)); if (full <= 0) return 0;
            double dry = land.Heights[c] > 2 ? 1 : land.Dry(c); return dry < .6 || Volcano.On(land) && TerraMath.JsHypot(i + .5 - Volcano.X0, j + .5 - Volcano.Z0) < Volcano.BLEAK + 1.5 ? 0 : full * dry;
        }

        // Step U1011: on the open ground of the jungle stand fields of torch ginger, pink and cream (Undergrowth.TORCH). How thick they stand in a cell, 0 to 1
        public static double Torches(LandShape land, int c)
        {
            if (land.Dry == null || land.Climate == null || land.Climate[c] != Dweller.JUNGLE || land.Heights[c] < 2) return 0; int i = c % land.W, j = c / land.W; double full = TerraMath.SStep(.55, .67, Lawn.Noise(i * .24 + 23, j * .24 + 91)); if (full <= 0) return 0;
            double dry = land.Heights[c] > 2 ? 1 : land.Dry(c); return dry < .6 ? 0 : full * dry;
        }
    }
}
