// Which parts of the map are open: the nine lands (regionX and foundX in the prototype), the old-garden island
// (regionB, found), the east land (regionC, foundC) and the far shore (regionD, foundD), and the distance to the
// natural coast that limits where new islands may be raised (coastIndex73 / nearCoast73).
// Bridges also uncover regionC/regionD cells in the prototype; they arrive with buildings in stage 3.
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Lands
    {
        public readonly LandShape Land;
        public readonly byte[] RegionB, RegionC, RegionD;
        public readonly int[] BaseH;            // the land before the player reshaped it (baseH)
        public readonly bool[] Open = new bool[9];
        public bool Found, FoundC, FoundD;
        public readonly byte[] CoastDist;       // coastDist73: 0 on natural land, up to 6, 255 further away
        public readonly int[] CoastSource;      // coastSource73: the nearest natural land cell, or -1

        public Lands(LandShape land)
        {
            Land = land;
            int n = land.N;
            RegionB = new byte[n]; RegionC = new byte[n]; RegionD = new byte[n];
            BaseH = new int[n]; CoastDist = new byte[n]; CoastSource = new int[n];
            Open[0] = true;
        }

        public static Lands FromWorld(WorldData d, LandShape land)
        {
            var s = new Lands(land);
            for (int c = 0; c < land.N; c++)
            {
                s.RegionB[c] = (byte)At(d.rb, c); s.RegionC[c] = (byte)At(d.rc, c); s.RegionD[c] = (byte)At(d.rd, c);
                s.BaseH[c] = d.baseH != null && c < d.baseH.Length ? d.baseH[c] : land.Heights[c];
            }
            for (int k = 0; k < 9; k++) s.Open[k] = k == 0 || At(d.open, k) != 0;
            s.Found = d.found != 0; s.FoundC = d.foundC != 0; s.FoundD = d.foundD != 0;
            s.CoastIndex(s.BaseH); // startWorld: coastIndex73(baseH)
            return s;
        }

        public int VisibilityMask()
        {
            int mask = (Found ? 1 << 9 : 0) | (FoundC ? 1 << 10 : 0) | (FoundD ? 1 << 11 : 0);
            for (int k = 0; k < Open.Length; k++) if (Open[k]) mask |= 1 << k;
            return mask;
        }

        static int At(int[] a, int i) => a != null && i < a.Length ? a[i] : 0;

        // const landOpen=k=>!!(foundX>>k&1);
        public bool LandOpen(int k) => k >= 0 && k < Open.Length && Open[k];

        // const hidden=c=>(regionX[c]!==0&&!(foundX>>regionX[c]&1))||(regionD[c]===1&&!foundD&&!bridgeAt[c])
        //                 ||(regionB[c]===1&&!found)||(regionC[c]===1&&!foundC&&!bridgeAt[c]);
        public bool Hidden(int c)
        {
            int k = Land.Region[c];
            return (k != 0 && !LandOpen(k)) || (RegionD[c] == 1 && !FoundD && Land.BridgeAt[c] == 0) || (RegionB[c] == 1 && !Found) || (RegionC[c] == 1 && !FoundC && Land.BridgeAt[c] == 0);
        }

        // function coastIndex73(src): distance (up to 6) from the nearest natural land cell, and that cell
        public void CoastIndex(int[] src)
        {
            int n = Land.N, w = Land.W;
            for (int c = 0; c < n; c++) { CoastDist[c] = 255; CoastSource[c] = -1; }
            var q = new List<int>();
            for (int c = 0; c < n; c++) if (src[c] >= 2) { CoastDist[c] = 0; CoastSource[c] = c; q.Add(c); }
            int[] dx = { 1, -1, 0, 0 }, dz = { 0, 0, 1, -1 };
            for (int k = 0; k < q.Count; k++)
            {
                int c = q[k], i = c % w, j = (c - i) / w;
                if (CoastDist[c] >= 6) continue;
                for (int d = 0; d < 4; d++)
                {
                    int x = i + dx[d], z = j + dz[d];
                    if (x < 0 || z < 0 || x >= w || z * w >= n) continue;
                    int e = z * w + x;
                    if (CoastDist[e] <= CoastDist[c] + 1) continue;
                    CoastDist[e] = (byte)(CoastDist[c] + 1); CoastSource[e] = CoastSource[c]; q.Add(e);
                }
            }
        }

        // function nearCoast73(c){ const src=coastSource73[c]; return coastDist73[c]<=5&&src>=0&&!hidden(src)&&!hidden(c); }
        public bool NearCoast(int c)
        {
            int src = CoastSource[c];
            return CoastDist[c] <= 5 && src >= 0 && !Hidden(src) && !Hidden(c);
        }
    }
}
