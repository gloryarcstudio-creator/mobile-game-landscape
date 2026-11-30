// The village store: wood, stone, food and planks, with the amounts a new game starts with (startWorld:
// wood=10; stone=0; food=6; planks=0). Earthworks pay stone from here; residents bring what they gather.
namespace TerraMir.Core
{
    public sealed class Stock
    {
        public int Wood = 10, Stone = 0, Food = 6, Planks = 0;

        // addR(n,v)
        public void Add(string r, int n)
        {
            if (r == "wood") Wood += n; else if (r == "stone") Stone += n; else if (r == "food") Food += n; else Planks += n;
        }

        public int Get(string r) => r == "wood" ? Wood : r == "stone" ? Stone : r == "food" ? Food : Planks;
    }
}
