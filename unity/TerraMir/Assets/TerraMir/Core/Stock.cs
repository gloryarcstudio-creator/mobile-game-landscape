// The village store: wood, stone, food and planks, with the amounts a new game starts with (startWorld:
// wood=10; stone=0; food=6; planks=0), and the goods the workshops make: furniture and cloth (furn, cloth; step U41).
// Earthworks pay stone from here; residents bring what they gather.
namespace TerraMir.Core
{
    public sealed class Stock
    {
        public int Wood = 10, Stone = 0, Food = 6, Planks = 0, Furn = 0, Cloth = 0;

        public int Coins=18;
        public int Seals;
        public int Amber = AmberShop.StartAmber;   // step U509: the premium currency
        public bool StarterBought;                 // step U510: the one-time starter pack
        public int GiftDay;                        // step U512: the day the merchant's gift was last taken

        // addR(n,v)
        public void Add(string r, int n)
        {
            if (r == "wood") Wood += n; else if (r == "stone") Stone += n; else if (r == "food") Food += n;
            else if (r == "furn") Furn += n; else if (r == "cloth") Cloth += n; else Planks += n;
        }

        // getR(n)
        public int Get(string r) => r == "wood" ? Wood : r == "stone" ? Stone : r == "food" ? Food : r == "furn" ? Furn : r == "cloth" ? Cloth : Planks;
    }
}
