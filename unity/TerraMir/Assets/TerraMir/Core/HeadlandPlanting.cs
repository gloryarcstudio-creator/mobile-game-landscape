using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class HeadlandPlanting
    {
        public struct Detail { public string Kind; public double X,Y,Z,Turn,Size; }

        // Step U686: a cell the residents must pass, such as a lane between two houses or the foot of a stair: the cells one can go to from it are
        // not joined round it. Nothing is planted there, or everyone would walk through the bush.
        static readonly int[] RI = { 1, 1, 0, -1, -1, -1, 0, 1 }, RJ = { 0, 1, 1, 1, 0, -1, -1, -1 };
        public static bool Narrow(LandShape land, Lands lands, int c)
        {
            int i=c%land.W, j=c/land.W;
            Span<int> ring=stackalloc int[8];
            for (int k=0;k<8;k++)
            {
                int n=land.Inb(i+RI[k],j+RJ[k]) ? land.Idx(i+RI[k],j+RJ[k]) : -1;
                ring[k]=n>=0 && land.Bld[n]==0 && !land.NeighbourAt(n) && !lands.Hidden(n) && (land.Heights[n]>=2 || land.BridgeAt[n]!=0) ? n : -1;
            }
            bool Step(int a, int b) => Math.Abs(land.Lvl(a)-land.Lvl(b))<=1.01 || land.StairJoins(a,b);
            int ways=0, joined=0;
            for (int k=0;k<8;k+=2)
            {
                if (ring[k]<0 || !Step(c,ring[k])) continue;
                ways++;
                int corner=ring[k+1], next=ring[(k+2)%8];
                if (next>=0 && Step(c,next) && corner>=0 && Step(ring[k],corner) && Step(corner,next)) joined++;
            }
            return ways>1 && joined<ways-1;
        }

        // step U938: which of the cells it asks about are taken, as one number: whatever else changes on the land, the garden stays as it is
        public static int Taken(LandShape land)
        {
            int h = 17; void Block(int i0, int i1, int j0, int j1) { for (int j=j0; j<Math.Min(j1,land.H); j++) for (int i=i0; i<Math.Min(i1,land.W); i++) unchecked { h = h*31 + (land.Obj[land.Idx(i,j)]!=0 ? 1 : 0); } }
            Block(1,25,1,30); if (land.Neighbours.Length>0) { Block(6,24,79,95); Block(36,49,51,64); if (land.ArtRevision>=455) Block(12,27,50,62); } return h;
        }

        // step U970: the cells something stands on, for the scenes that look for a place before the garden is drawn
        public static bool[] Cells(LandShape land, Lands lands)
        {
            var r = new bool[land.N]; var yards = new bool[land.N]; foreach (var d in Sample(land, lands, yards)) { TerraMath.Unwarp(d.X, d.Z, out double x, out double z); int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (land.Inb(i, j)) r[land.Idx(i, j)] = true; } if (land.ArtRevision >= 455) { land.Yards = yards; for (int c = 0; c < land.N; c++) r[c] |= yards[c]; } return r;
        }

        public static List<Detail> Sample(LandShape land, Lands lands, bool[] yard = null)      // yard: the cells of the neighbours' things (step U987)
        {
            yard ??= new bool[land.N];
            var result = new List<Detail>();
            string[] rocks = { "cragA", "cragB", "cragC" };
            for (int j=1; j<Math.Min(30,land.H-1); j++)
                for (int i=1; i<Math.Min(25,land.W-1); i++)
                {
                    int c=land.Idx(i,j);
                    if (land.Bld[c]!=0 || land.Path[c]!=0 || land.BridgeAt[c]!=0 || land.BridgeEnd[c]!=0 ||
                        land.StairCell[c]!=0 || land.Obj[c]!=0 || lands.Hidden(c)) continue;
                    if (land.Heights[c]>=2 && Narrow(land,lands,c)) continue;
                    double x=i+.21+.58*TerraMath.Hash(i+29,j+31), z=j+.20+.60*TerraMath.Hash(i+167,j+81);
                    if (land.Roomy) { x=i+.5+Elbowroom.X(land,i,j,x-i-.5); z=j+.5+Elbowroom.Z(land,i,j,z-j-.5); }      // step U970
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
            Homesteads.Furnish(land, lands, result, yard);
            if (land.Neighbours.Length > 0)
            {
                for (int j=79; j<=94 && j<land.H; j++)
                    for (int i=6; i<=23 && i<land.W; i++)
                    {
                        int c=land.Idx(i,j);
                        if (lands.Hidden(c) || land.Heights[c]<2 || land.NeighbourAt(c) || yard[c] ||
                            land.Obj[c]!=0 || land.Bld[c]!=0 || land.Path[c]!=0 ||
                            land.BridgeAt[c]!=0 || land.BridgeEnd[c]!=0 || land.StairCell[c]!=0) continue;
                        double sample=TerraMath.Hash(i+77,j+91);
                        if (sample>.30 || Narrow(land,lands,c)) continue;
                        double x=i+.5, z=j+.5;
                        if (land.Roomy) { x+=Elbowroom.X(land,i,j,0); z+=Elbowroom.Z(land,i,j,0); }
                        result.Add(new Detail { Kind=sample<.11 ? "palmFan" : "hibiscus", X=x+TerraMath.Wdx(x,z), Z=z+TerraMath.Wdz(x,z),
                            Y=land.SampleY(x,z)-.06, Size=.80+.47*TerraMath.Hash(i+53,j+18), Turn=6.28*TerraMath.Hash(i+23,j+45) });
                    }
            }
            if (land.Neighbours.Length>0)
                for (int j=51; j<64 && j<land.H; j++)
                    for (int i=36; i<49 && i<land.W; i++)
                    {
                        int c=land.Idx(i,j);
                        if (lands.Hidden(c) || land.Heights[c]<3 || land.NeighbourAt(c) || yard[c] || land.Obj[c]!=0 ||
                            land.Bld[c]!=0 || land.Path[c]!=0 || land.BridgeAt[c]!=0 ||
                            land.BridgeEnd[c]!=0 || land.StairCell[c]!=0 || TerraMath.Hash(i+17,j+89)>.27 || Narrow(land,lands,c)) continue;
                        double x=i+.47, z=j+.53, size=.65+TerraMath.Hash(i+31,j+16);
                        if (land.Roomy && Elbowroom.Beside(land,i,j)) { x=i+.5+Elbowroom.X(land,i,j,-.03); z=j+.5+Elbowroom.Z(land,i,j,.03); size=Math.Min(size,.95); }      // step U970: the largest are wider than their cell
                        result.Add(new Detail { Kind="rockGroup", X=x+TerraMath.Wdx(x,z), Z=z+TerraMath.Wdz(x,z),
                            Y=land.SampleY(x,z)-.06, Size=size, Turn=6.28*TerraMath.Hash(i+87,j+53) });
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
