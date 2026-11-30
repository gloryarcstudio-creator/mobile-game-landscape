// What a tap in the «Убрать» mode aims at (clearAt in the prototype): every tree, bush, boulder and orchard tree
// outside the clouds, and every building, each as one point a little above the ground. The view projects these
// points onto the screen and takes the nearest one within 40 dp; if a building is nearer than any object, the tap
// is about the building. The hall and the old places stay; the player's buildings may be taken down (step U27,
// Construction.Demolish).
using System;
using System.Collections.Generic;
using static TerraMir.Core.TerraMath;

namespace TerraMir.Core
{
    public static class Clearing
    {
        public const double MaxDp = 40;   // nearestOnScreen(sx,sy,40,...)
        public const string Hint = "Отметьте дерево, валун или куст: житель расчистит его и принесёт ресурс. Нажмите на здание, чтобы разобрать его и вернуть половину цены.";
        static readonly HashSet<string> Big = new HashSet<string> { "manor", "fort", "lodge", "terem", "apiary", "birdst" };   // bigB(t)

        // put(c, x, y, z): the drawn point of each object, as clearAt aims at it
        public static void ObjectPoints(LandShape land, Lands lands, Action<int, double, double, double> put)
        {
            for (int c = 0; c < land.N; c++)
            {
                int k = land.Obj[c];
                if (k == 0 || lands.Hidden(c)) continue;
                double x = c % land.W + .5, z = c / land.W + .5;
                double y = land.CurY[c] + (k == Flora.T_TREE || k == Flora.T_ORCHARD || k == Flora.T_FRUIT ? .6 : .15);
                put(c, x + Wdx(x, z), y, z + Wdz(x, z));
            }
        }

        // putB(put,q,b) for every building that is not under the clouds; the harbour pieces are not buildings
        public static void BuildingPoints(LandShape land, Lands lands, IList<BuildingMesh> bs, Action<int, double, double, double> put)
        {
            for (int q = 0; q < bs.Count; q++)
            {
                var b = bs[q];
                if (b.I < 0 || lands.Hidden(land.Idx(b.I, b.J))) continue;
                double y = LandShape.LevelY(land.Heights[land.Idx(b.I, b.J)]) + .5;
                Put(put, q, b.I + 1, y, b.J + 1);
                if (Big.Contains(b.Type))
                {
                    double[] d = { -1.1, -1.1, 1.1, -1.1, -1.1, 1.1, 1.1, 1.1, 0, -1.2, 0, 1.2, -1.2, 0, 1.2, 0 };
                    for (int k = 0; k < d.Length; k += 2) Put(put, q, b.I + 1 + d[k], y + .3, b.J + 1 + d[k + 1]);
                }
            }
        }

        // the same points for the buildings[] list (the hall, the ruins and the player's buildings)
        public static void BuildingPoints(LandShape land, Lands lands, IList<Building> bs, Action<int, double, double, double> put)
        {
            var tmp = new List<BuildingMesh>(bs.Count);
            foreach (var b in bs) tmp.Add(new BuildingMesh { Type = b.T, I = b.I, J = b.J, Ruin = b.Ruin });
            BuildingPoints(land, lands, tmp, put);
        }

        public const double SelectDp = 46;   // selectAt: nearestOnScreen(sx,sy,46,...) for buildings

        static void Put(Action<int, double, double, double> put, int q, double x, double y, double z) => put(q, x + Wdx(x, z), y, z + Wdz(x, z));

        // demolishAsk(k) for the buildings a new game has
        public static string BuildingRefusal(BuildingMesh b) => b.Type == "hall" ? "Дом управления разобрать нельзя" : "Старые места разбирать нельзя";
    }
}
