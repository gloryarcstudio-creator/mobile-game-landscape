// Step U690: the shapes of the residents and children on the U455 island. The page draws each as a capsule with a ball for a head; here the same
// height and width (so that every hat, pack and tool of the scenes still fits) is a small person. Prototype coordinates: y up, the face toward +z.
// Colours are linear and are multiplied by a colour for each person where a corner's Own is 0 (Shaders/Person). Step U819: drawn anew in Core/Townsfolk.
namespace TerraMir.Core
{
    public static class FigureShape
    {
        public const double HIP_X = .036, HIP_Y = .098, ARM_X = .079, ARM_Y = .268, ARM = .112;   // where the legs and the arms turn, how long an arm is to the hand

        // the bodies with their clothes: 0 to 3 a shirt to the hips (sash, vest, braces, neckerchief), 4 to 7 a dress (apron, shawl, sarafan, apron with a bib)
        public const int BODIES = Herds.GARBS, DRESS = 4, SARAFAN = Herds.SARAFAN, BRACES = Herds.BRACES;
        public static MeshData Body(int kind) => Herds.Garb(kind);
        public static MeshData Leg() => Herds.Trouser();
        public static MeshData Arm() => Herds.Sleeve();
        public static MeshData Hand() => Herds.Palm();
        public static MeshData Head(bool shut = false) => Herds.Visage(shut);

        // the heads of hair: 0 short, 1 short with a beard, 2 a bald crown with a beard, 3 long, 4 a bun, 5 plaits, 6 a kerchief
        public const int HAIRS = 7, BEARD = 1, BALD = 2, LONG = 3, BUN = 4, PLAITS = 5, KERCHIEF = 6;
        public static MeshData Hair(int kind) => Herds.Locks(kind);
    }
}
