// Step U887: residents who cannot get where they belong. Whoever shapes the ground round them leaves some on a ledge or in a pit of a few cells:
// they walked about there for ever, and one who had a workplace elsewhere never came to it. In the campaign such a resident now climbs over the
// steps that are too high for an ordinary way; where water lies between, a boat brings it over while the camera looks elsewhere. The free ones of
// the lands without a bridge come over in the same way when a site at home waits and nobody there is free.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Folk
    {
        public bool Climbs;                            // off: as on the page
        const double PATIENCE = 6, UNSEEN = 14, LATEST = 45, LEDGE = 14, SLOWLY = .4;      // UNSEEN: cells from the middle of the view; LATEST: the boat waits no longer than that
        const int HOMELY = 60;                         // a piece of land smaller than that round the hall is no home for everybody
        int[] room = new int[0]; int homeZone; double needAt = -1e9; readonly List<int> needs = new List<int>();

        // the pieces of land as they are now, how many cells each has, and the one everybody belongs to
        void Survey()
        {
            Zoned(); if (homeZone >= 0 && room.Length > 0) return;
            int most = 0; foreach (int z in zone) if (z > most) most = z;
            room = new int[most + 1]; foreach (int z in zone) if (z > 0) room[z]++;
            homeZone = 0; int hall = land.Idx(HallI, HallJ);
            for (int j = HallJ - 1; j <= HallJ + 2; j++) for (int i = HallI - 1; i <= HallI + 2; i++) if (land.Inb(i, j)) { int z = zone[land.Idx(i, j)]; if (z != 0 && (homeZone == 0 || room[z] > room[homeZone])) homeZone = z; }
            if (homeZone == 0 || room[homeZone] < HOMELY) homeZone = Largest(land.Region[hall]);
        }
        int Largest(int region) { int best = 0; for (int c = 0; c < land.N; c++) if (zone[c] != 0 && land.Region[c] == region && (best == 0 || room[zone[c]] > room[best])) best = zone[c]; return best; }
        // the largest piece that touches the building; 0 when none does
        int ZoneOf(Building b)
        {
            int best = 0; for (int j = b.J - RING; j <= b.J + RING; j++) for (int i = b.I - RING; i <= b.I + RING; i++)
                if (land.Inb(i, j)) { int c = land.Idx(i, j), z = zone[c]; if (z != 0 && z != best && (best == 0 || room[z] > room[best]) && Sites.InRing(c, b)) best = z; }
            return best;
        }
        bool Beside(Building b, int z)
        {
            for (int j = b.J - RING; j <= b.J + RING; j++) for (int i = b.I - RING; i <= b.I + RING; i++) if (land.Inb(i, j) && zone[land.Idx(i, j)] == z && Sites.InRing(land.Idx(i, j), b)) return true;
            return false;
        }

        // where somebody is needed: the pieces with a site nobody has begun and no free resident
        void Lacking()
        {
            if (clock - needAt < 3) return; needAt = clock; needs.Clear();
            foreach (var b in Sites.List) if (!b.Done && !b.Ruin && !b.LocalCrew && b.Nb == 0 && !Going(b)) { int z = ZoneOf(b); if (z != 0 && !needs.Contains(z)) needs.Add(z); }
            if (needs.Count > 0) foreach (var f in People) if (f.Role == null) needs.Remove(zone[CellOf(f)]);
        }

        // the piece of land this resident belongs to; 0 when it is where it should be
        int Belongs(Person f, int here)
        {
            if (f.Role != null) return Beside(f.Role, here) ? 0 : ZoneOf(f.Role);
            if (here == homeZone) return 0; Lacking(); if (needs.Count > 0) return needs[0];
            int region = land.Region[CellOf(f)], own = region == land.Region[land.Idx(HallI, HallJ)] ? homeZone : Largest(region); return own == here ? 0 : own;
        }

        // for one with nothing to do: true when it has set off
        bool GoHome(Person f)
        {
            if (!Climbs || Sites == null || f.CarryR != null || SceneHolds != null && SceneHolds(f)) return false;
            Survey(); int s = CellOf(f), z = zone[s], to = z == 0 ? 0 : Belongs(f, z); if (to == 0) { f.Lost = -1; return false; }
            if (f.Lost < 0) f.Lost = clock; double since = clock - f.Lost; if (since < PATIENCE * (1 + f.Ph % 1)) return false;
            var way = Climbing(s, to); if (way != null) { f.Lost = -1; Go(f, way); f.Path = way; f.Climb = true; needAt = -1e9; return true; }
            int land0 = Ashore(f, to); if (land0 < 0 || since < LATEST && (Seen(s) || Seen(land0))) return false;
            f.Lost = -1; f.X = land0 % land.W + .5 + f.OX; f.Z = land0 / land.W + .5 + f.OZ; f.Wait = .5; needAt = -1e9; return true;
        }
        bool Seen(int c) { int e = Eye != null ? Eye() : -1; return e >= 0 && Math.Abs(e % land.W - c % land.W) < UNSEEN && Math.Abs(e / land.W - c / land.W) < UNSEEN; }
        // the cell of that piece nearest to its workplace, or to where it stands
        int Ashore(Person f, int z)
        {
            double x = f.Role != null ? f.Role.I + 1 : f.X, y = f.Role != null ? f.Role.J + 1 : f.Z, least = 1e9; int at = -1;
            for (int c = 0; c < land.N; c++) if (zone[c] == z) { double dx = c % land.W + .5 - x, dz = c / land.W + .5 - y, d = dx * dx + dz * dz; if (d < least) { least = d; at = c; } }
            return at;
        }

        // the way over ledges: like BfsPath, but a step may be as high as it likes, and costs the more the higher it is
        List<int> Climbing(int s, int z)
        {
            int n = land.N; if (parA == null || parA.Length != n) { parA = new int[n]; distA = new double[n]; }
            for (int c = 0; c < n; c++) { parA[c] = -2; distA[c] = 1e9; }
            heapD.Clear(); heapC.Clear(); parA[s] = -1; distA[s] = 0; HPush(0, s); int g = -1;
            while (heapD.Count > 0)
            {
                HPop(out double d, out int c); if (d > distA[c]) continue; if (zone[c] == z) { g = c; break; }
                for (int q = 0; q < 4; q++)
                {
                    int ni = c % land.W + DX[q], nj = c / land.W + DZ[q]; if (!land.Inb(ni, nj)) continue; int nc = land.Idx(ni, nj); if (!Enters(nc)) continue;
                    double nd = d + 5 + (CanStep(c, nc) ? 0 : LEDGE * Math.Abs(land.Lvl(nc) - land.Lvl(c))); if (nd < distA[nc]) { distA[nc] = nd; parA[nc] = c; HPush(nd, nc); }
                }
            }
            if (g < 0) return null; var p = new List<int>(); for (int c = g; c != s; c = parA[c]) p.Add(c); p.Reverse(); return p;
        }

        // changeWorkers(+1) in the campaign: the nearest of those who can walk there, those who carry nothing first
        Person Handiest(Building b)
        {
            Survey(); int z = ZoneOf(b); Person best = null; double least = 1e9;
            foreach (var f in People)
            {
                if (f.Role != null) continue; double d = Math.Abs(f.X - b.I - 1) + Math.Abs(f.Z - b.J - 1) + (f.JobKind != null || f.CarryR != null ? 200 : 0) + (z != 0 && !Beside(b, zone[CellOf(f)]) ? 2000 : 0);
                if (d < least) { least = d; best = f; }
            }
            return best;
        }
    }
}
