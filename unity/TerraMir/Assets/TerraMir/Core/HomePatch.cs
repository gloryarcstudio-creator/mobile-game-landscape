// The resident scenes on a level patch by a house (step U660): what the prototype's vkStart, kpStart and wtlStart share. The finished houses within 12 of
// the view by their distance; for each the free open cells of its ring that are not on the shore, with neighbours as high, and nothing tall within 3.2
// toward the camera; scored by the distance to the camera, +4 a tree around and what the scene adds. The first one the nearest free resident (within
// 25) reaches in at most 40 steps is taken. On the page the place may be before the house's door, here not.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public abstract class HomePatch : ResidentScene
    {
        protected Building Home;                       // the house it is by

        protected HomePatch(LandShape land, Lands lands, Construction sites, Folk folk, int seed) : base(land, lands, sites, folk, seed) { }

        public abstract bool Ok();
        protected virtual bool Spare(int c) => true;   // the scene can use the cell
        protected virtual double Beyond(int i, int j, double[] u) => 0;   // what stands toward the camera
        protected abstract void Taken(double[] u);     // X, Z, Gy and Home are set, the resident is about to be called

        double Score(int c, double[] u)
        {
            int i = c % land.W, j = c / land.W; double k = Hyp(i + .5 - CamPX(), j + .5 - CamPZ());
            for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) if (land.Inb(i + di, j + dj) && land.Obj[land.Idx(i + di, j + dj)] == Flora.T_TREE) k += 4;
            return k + Beyond(i, j, u);
        }
        // +8 a building, +3 a tree within 3 steps along a direction
        protected double Behind(int i, int j, double ux, double uz)
        {
            double k = 0; for (int st = 1; st <= 3; st++) { int q = CellAt(i + .5 + ux * st, j + .5 + uz * st); if (land.Bld[q] != 0) k += 8; else if (land.Obj[q] == Flora.T_TREE) k += 3; }
            return k;
        }

        bool Flat(int c)
        {
            foreach (var d in DIRS) { int i = c % land.W + d[0], j = c / land.W + d[1]; if (land.Inb(i, j) && land.Heights[land.Idx(i, j)] != land.Heights[c]) return false; }
            return true;
        }

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            double tx = CamX(), tz = CamZ(); var u = ToCam(); double Off(Building b) => Hyp(b.I + 1 - tx, b.J + 1 - tz);
            var homes = sites.List.FindAll(b => b.T == "house" && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J)) && Off(b) < 12); Sort(homes, (a, b) => Off(a) - Off(b));
            foreach (var b in homes)
            {
                var L = new List<int>();
                for (int j = b.J - 1; j <= b.J + 2; j++)
                    for (int i = b.I - 1; i <= b.I + 2; i++)
                    {
                        if (!land.Inb(i, j) || j == b.J + 2 && (i == b.I || i == b.I + 1)) continue;
                        int c = land.Idx(i, j); if (sites.InRing(c, b) && PlCell(c) && !folk.IsShore(c) && Flat(c) && Spare(c) && Seen(c, u[0], u[1])) L.Add(c);
                    }
                Sort(L, (p, q) => Score(p, u) - Score(q, u));
                foreach (int c in L)
                {
                    double cx = c % land.W + .5, cz = c / land.W + .5; var f = Nearest(cx, cz); if (f == null) return false;
                    var way = WayTo(f, c); if (way == null) continue;
                    X = cx; Z = cz; Gy = land.StandY(cx, cz); C = c; Home = b; Taken(u); Call(f, way, c); return true;
                }
            }
            return false;
        }

        // the frame of the two that dig: x away from the camera, so that the resident, who faces +z, is seen from the side
        protected double Aside() => Math.Atan2(CamPZ() - CamZ(), CamX() - CamPX()) + (Rand() - .5) * .4;
        // the tool in the hands of the one who digs (vkMat): so far ahead, its tip so high, leaning, turned about its shaft
        protected double[] Tool(Folk.Person f, double ahead, double tip, double tilt, double roll) =>
            M4.Mul(M4.T(f.X + TerraMath.Wdx(f.X, f.Z), land.StandY(f.X, f.Z), f.Z + TerraMath.Wdz(f.X, f.Z)), M4.RY(Ry), M4.T(-.08, tip, .17 + ahead), M4.RX(tilt), M4.RY(roll));

        public Action<double, double, double, double, double, double, double, double, int> Chip;   // a clod: x, y, z, its speed, life, size and colour (Core/Clods)
        const int SOIL = 0x6b4a30;
        // vkPuff: three clods of earth
        protected void Puff(double x, double y, double z)
        {
            for (int q = 0; q < 3; q++)
            {
                double a = Rand() * 6.28, sp = .08 + Rand() * .14, up = .3 + Rand() * .4, life = .35 + Rand() * .2, size = .14 + Rand() * .1;
                Chip?.Invoke(x, y, z, Math.Cos(a) * sp, up, Math.Sin(a) * sp, life, size, SOIL);
            }
        }
    }
}
