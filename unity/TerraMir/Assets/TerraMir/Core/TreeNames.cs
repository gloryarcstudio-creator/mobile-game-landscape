// Step U1004: a touched tree was «Дерево» wherever it stood. Now its card says what grows there: an oak or a linden of the meadows, a fir of the rocks or of the snow, a palm with coconuts or with dates (Core/Palms), a tree of the
// jungle by what blossoms on it (Core/WildTrees).
namespace TerraMir.Core
{
    public static class TreeNames
    {
        public const string PLAIN = "Дерево";
        static readonly string[] PALMS = { "Кокосовая пальма", "Финиковая пальма", "Старая пальма" }, WILD = { "Дерево джунглей", "Замшелое дерево", "Коралловое дерево", "Жакаранда" };

        // the name of the tree on cell c; golden: it is one of the golden trees, which have blossoms of their own
        public static string Of(LandShape land, int c, bool golden = false)
        {
            if (land.ArtRevision < 455) return PLAIN; int i = c % land.W, j = c / land.W;
            return Flora.TreeZone(c, land.W, land.ArtRevision) switch { "meadow" => "Дуб", "birch" => "Липа", "fir" => "Ель", "rock" => "Ель", "snow" => "Ель в снегу", Palms.TREE => Acacias.On(land, c) ? Acacias.NAME : PALMS[Palms.Look(i, j)], Lianas.TREE => WILD[WildTrees.Look(i, j, golden)], _ => PLAIN };
        }
        // «срубит его», «срубит её»
        public static bool She(string name) => name.EndsWith("пальма") || name.StartsWith("Ель") || name == "Липа" || name == "Жакаранда" || name == Acacias.NAME;
    }
}
