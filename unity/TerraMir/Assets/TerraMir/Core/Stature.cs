// Step U1119: how large the animals are beside one another. The page drew each scene for itself, and on the map, where all of them stand together, a lioness lay there longer than an elephant, two hyenas were as
// large as hippos, a fox was longer than a cow and an anteater longer than a boat. Here those that were far too large are as large as they should be beside a resident (.42 high) and beside the animals of the
// village; whoever is small in life stays a little larger than life, or nobody would find him.
namespace TerraMir.Core
{
    public static class Stature
    {
        public const double LIONESS = .84, HYENA = 1.00, CHEETAH = 1.05, AARDVARK = 1.05, CARACAL = 1.20, EARS = 1.20, PANGOLIN = 1.15, SERVAL = 1.00, FOX = 1.05, HERON = 1.05, ANTEATER = .72, BEAR = 1.20, ELEPHANT = 1.72, CONDOR = .8;
        public static void Set(Lioness lioness, Hyenas hyenas, Cheetahs cheetahs, Aardvark aardvark, Caracal caracal, BatEaredFoxes ears, Pangolin pangolin, Serval serval, Fox fox, Heron heron, Anteaters anteaters, BrookBear bear, Elephants elephants, Condors condors)
        {
            if (lioness != null) lioness.Grown = LIONESS; if (hyenas != null) hyenas.Grown = HYENA; if (cheetahs != null) cheetahs.Grown = CHEETAH; if (aardvark != null) aardvark.Grown = AARDVARK; if (caracal != null) caracal.Grown = CARACAL; if (ears != null) ears.Grown = EARS;
            if (pangolin != null) pangolin.Grown = PANGOLIN; if (serval != null) serval.Grown = SERVAL; if (fox != null) fox.Grown = FOX; if (heron != null) heron.Grown = HERON; if (anteaters != null) anteaters.Grown = ANTEATER; if (bear != null) bear.Grown = BEAR;
            if (condors != null) condors.Grown = CONDOR; if (elephants != null) { elephants.M.S = ELEPHANT; elephants.C.S = ELEPHANT * .6; }
        }
    }
}
