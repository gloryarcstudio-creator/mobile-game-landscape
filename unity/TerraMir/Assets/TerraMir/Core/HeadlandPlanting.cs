using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class HeadlandPlanting
    {
        public struct Detail { public string Kind; public double X,Y,Z,Turn,Size; }

        public static List<Detail> Sample(LandShape land, Lands lands)
        {
            var result = new List<Detail>();
            string[] rocks = { "cragA", "cragB", "cragC" };
            for (int j=1; j<Math.Min(30,land.H-1); j++)
                for (int i=1; i<Math.Min(25,land.W-1); i++)
                {
                    int c=land.Idx(i,j);
                    if (land.Bld[c]!=0 || land.Path[c]!=0 || land.BridgeAt[c]!=0 || land.BridgeEnd[c]!=0 ||
                        land.StairCell[c]!=0 || land.Obj[c]!=0 || lands.Hidden(c)) continue;
                    double x=i+.21+.58*TerraMath.Hash(i+29,j+31), z=j+.20+.60*TerraMath.Hash(i+167,j+81);
                    double y=land.SampleY(x,z), rand=TerraMath.Hash(i+41,j+211);
                    int minNeighbour = Math.Min(Math.Min(land.Heights[c-1], land.Heights[c+1]),
                        Math.Min(land.Heights[c-land.W],land.Heights[c+land.W]));
                    bool coast = minNeighbour <= 1;
                    bool ledge = land.Heights[c] > minNeighbour;
                    bool surf=coast && y>LandShape.WATER-.57 && y<LandShape.WATER+.47;
                    bool flowers=!surf && ledge && y>1.33 && land.Heights[c]>=2 && land.Rock[c]==0 && rand<.31;
                    bool ridge = !surf && !flowers && i<15 && j<11 && land.Heights[c]>=7 && ledge && rand<.68;
                    // Coastal gardens grow in the space between occupied plots. The normal land
                    // occupancy checks above also release them when a player builds or lays a road.
                    if (!surf && !flowers && !ridge && land.Heights[c]>=2 && land.Rock[c]==0 && y>1.3)
                    {
                        double proximity = TerraMath.Hash(i+908,j+503);
                        bool onOuterSlope = i < 9 || j > 17 || j < 6;
                        bool grove = onOuterSlope ? proximity < .22 : !ledge && minNeighbour >= 3 && proximity < .095;
                        bool garden = !grove && proximity<.11 && minNeighbour>=2;
                        if (grove || garden)
                        {
                            string kind = grove ? (j>16 || i>17 ? "coastFan453" : (rand<.65 ? "coastOlive" : "coastCypress")) :
                                (rand<.47 ? "bougainvillea" : "sageGarden");
                            result.Add(new Detail {
                                Kind=kind, X=x+TerraMath.Wdx(x,z), Z=z+TerraMath.Wdz(x,z), Y=y-.045,
                                Turn=TerraMath.Hash(i+57,j+641)*Math.PI*2,
                                Size=(grove && onOuterSlope ? .82 : .62)+.30*TerraMath.Hash(i+424,j+99)
                            });
                        }
                    }
                    if ((!surf || rand>.67) && !flowers && !ridge) continue;
                    result.Add(new Detail {
                        Kind=ridge?"bluff":flowers?"lavender":rocks[(int)(rand*997)%3],
                        X=x+TerraMath.Wdx(x,z), Z=z+TerraMath.Wdz(x,z), Y=y-.045,
                        Size=(ridge ? .82 : flowers ? .64 : .43)+TerraMath.Hash(i+201,j+6)*.57,
                        Turn=TerraMath.Hash(i+20,j+515)*Math.PI*2
                    });
                }
            foreach (var house in land.Neighbours)
            {
                int cell = land.Idx(house.i, house.j);
                if (lands.Hidden(cell)) continue;
                double x = house.i + 1, z = house.j + 1;
                result.Add(new Detail {
                    Kind = house.mesh, X = x + TerraMath.Wdx(x,z), Z = z + TerraMath.Wdz(x,z),
                    Y = land.SampleY(x,z), Turn = house.angle * Math.PI / 180, Size = 1
                });
            }
            if (land.Neighbours.Length > 0)
            {
                for (int j=79; j<=94 && j<land.H; j++)
                    for (int i=6; i<=23 && i<land.W; i++)
                    {
                        int c=land.Idx(i,j);
                        if (lands.Hidden(c) || land.Heights[c]<2 || land.NeighbourAt(c) ||
                            land.Obj[c]!=0 || land.Bld[c]!=0 || land.Path[c]!=0 ||
                            land.BridgeAt[c]!=0 || land.BridgeEnd[c]!=0 || land.StairCell[c]!=0) continue;
                        double sample=TerraMath.Hash(i+77,j+91);
                        if (sample>.30) continue;
                        double x=i+.5, z=j+.5;
                        result.Add(new Detail { Kind=sample<.11 ? "palmFan" : "hibiscus", X=x+TerraMath.Wdx(x,z), Z=z+TerraMath.Wdz(x,z),
                            Y=land.SampleY(x,z)-.06, Size=.80+.47*TerraMath.Hash(i+53,j+18), Turn=6.28*TerraMath.Hash(i+23,j+45) });
                    }
            }
            if (land.Neighbours.Length>0)
                for (int j=51; j<64 && j<land.H; j++)
                    for (int i=36; i<49 && i<land.W; i++)
                    {
                        int c=land.Idx(i,j);
                        if (lands.Hidden(c) || land.Heights[c]<3 || land.NeighbourAt(c) || land.Obj[c]!=0 ||
                            land.Bld[c]!=0 || land.Path[c]!=0 || land.BridgeAt[c]!=0 ||
                            land.BridgeEnd[c]!=0 || land.StairCell[c]!=0 || TerraMath.Hash(i+17,j+89)>.27) continue;
                        double x=i+.47, z=j+.53;
                        result.Add(new Detail { Kind="rockGroup", X=x+TerraMath.Wdx(x,z), Z=z+TerraMath.Wdz(x,z),
                            Y=land.SampleY(x,z)-.06, Size=.65+TerraMath.Hash(i+31,j+16), Turn=6.28*TerraMath.Hash(i+87,j+53) });
                    }
            if(land.ArtRevision>=455)
                foreach(var site in IslandCampaign.Wonders)
                {
                    if(!lands.LandOpen(site.Region)) continue;
                    double x=site.X+.5,z=site.Z+.5;
                    result.Add(new Detail {Kind=site.Key,X=x+TerraMath.Wdx(x,z),Z=z+TerraMath.Wdz(x,z),Y=land.SampleY(x,z)-.018,Turn=0,Size=1});
                }
            return result;
        }
    }
}
