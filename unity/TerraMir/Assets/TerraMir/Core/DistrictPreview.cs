using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    // Called only by the editor's unsaved district scene.
    public static class DistrictPreview
    {
        public static void Populate(Construction sites)
        {
            string[] kinds = { "house", "teahouse", "house", "house", "portbank", "house", "house",
                               "house", "house", "house", "house", "house", "house", "house" };
            string[] styles = { "cottage", "forest", "stone" };
            if (sites.Land.ArtRevision >= 448)
                kinds = new[] { "house", "teahouse", "house", "house", "portbank", "house", "house", "house", "house",
                    "house", "house", "house", "house", "house", "house", "house", "house", "house", "house", "house" };
            int homes = 0, first = sites.List.Count;
            for (int k = 0; k < kinds.Length; k++)
            {
                string kind = kinds[k];
                int pad = sites.Land.ArtRevision >= 448 && k >= 17 ? k + 5 : k;
                int x = sites.HomeLots[pad, 0], z = sites.HomeLots[pad, 1];
                if (sites.PlaceCheck(x, z, kind).Length > 0) continue;
                sites.AddStart(kind, x, z, false);
                var b = sites.List[sites.List.Count - 1];
                if (kind == "house")
                {
                    b.Style = styles[homes % styles.Length];
                    b.Lvl = homes % 4 == 2 ? 2 : 1;
                    homes++;
                }
                sites.IndexBuildings();
            }
            if (sites.Land.ArtRevision >= 448)
            {
                bool placed = false;
                for (int z=13; z<=21 && !placed; z++)
                    for (int x=22; x>=17 && !placed; x--)
                        if (sites.PlaceCheck(x,z,"pier").Length==0)
                        {
                            sites.AddStart("pier",x,z,false);
                            sites.IndexBuildings();
                            placed=true;
                        }
            }
            sites.BankSince = sites.NowSeconds() - 2 * Construction.SealInterval;
            LayLanes(sites, first);
        }

        static void LayLanes(Construction sites, int first)
        {
            var land = sites.Land;
            int start = land.Idx(sites.Hall.I + 1, sites.Hall.J + 2);
            if (!PathStroke.CanLay(land, sites.Lands, start)) return;
            land.Path[start]=1;
            int[] dx={1,0,-1,0}, dz={0,1,0,-1};
            // Each door joins the nearest existing lane, so neighbours share a street.
            for (int k=first;k<sites.List.Count;k++)
            {
                var b=sites.List[k];
                int door=land.Idx(b.I+1,b.J+2);
                bool Legal(int c) => land.Path[c]!=0 || PathStroke.CanLay(land,sites.Lands,c);
                if (!Legal(door))
                {
                    bool found=sites.Ring(b.T,b.I,b.J,c=>{if(!Legal(c))return false; door=c; return true;});
                    if (!found) continue;
                }
                if(land.Path[door]!=0) continue;
                var parent=new int[land.N];
                var queue=new Queue<int>();
                queue.Enqueue(door);parent[door]=door+1;
                int end=-1;
                while(queue.Count>0 && end<0)
                {
                    int here=queue.Dequeue();
                    for(int d=0;d<4;d++)
                    {
                        int x=here%land.W+dx[d],z=here/land.W+dz[d];
                        if(!land.Inb(x,z)) continue;
                        int c=land.Idx(x,z);
                        if(parent[c]!=0 || !Legal(c) || Math.Abs(land.Heights[here]-land.Heights[c])>1) continue;
                        parent[c]=here+1;
                        if(land.Path[c]!=0) {end=c;break;}
                        queue.Enqueue(c);
                    }
                }
                if(end<0) continue;
                while(end!=door) {land.Path[end]=1;end=parent[end]-1;}
                land.Path[door]=1;
            }
        }
    }
}
