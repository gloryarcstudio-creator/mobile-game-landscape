// Step U913: the round track the children tread at the giant strides and at the stilts' stand. In the page it is a flat ring of the decoration's model: beside a ledge it hung in the air, and it went on under
// decks and into the hill. Here it lies on the ground as it is drawn, point by point, and is not there where the ground is steep, under water or taken by something else (Runtime/StridesView, Shaders/Trodden).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Trodden
    {
        public const int ROUND = 72, ACROSS = 7; public const double HALF = .16, OVER = .012, STEEP = .5;      // points round it and across; from the middle to where nothing is left of it; over the ground; how steep the ground may be
        public static double Radius(int type) => type == Strides.T_GIANT ? .55 : type == Strides.T_STILTS ? .62 : type == Folk.T_SWING || type == Rides.T_SWINGBOAT ? .15 : 0;       // under a swing (step U1024) the grass is worn off

        // how much of it there is at a place of the picture, 0 to 1: c is the cell of the decoration
        public static double Holds(LandShape land, int c, double x, double z)
        {
            TerraMath.Unwarp(x, z, out double gx, out double gz); int i = (int)Math.Floor(gx), j = (int)Math.Floor(gz); if (!land.Inb(i, j)) return 0; int q = land.Idx(i, j);
            if (q != c && (land.Bld[q] != 0 || land.Obj[q] != 0 || land.StairCell[q] != 0 || land.BridgeAt[q] != 0)) return 0; double y = land.Below(x, z); if (y < LandShape.WATER + .04) return 0;
            const double E = .06; double sx = (land.Below(x + E, z) - land.Below(x - E, z)) / (2 * E), sz = (land.Below(x, z + E) - land.Below(x, z - E)) / (2 * E); return Math.Max(0, Math.Min(1, 2 - Math.Sqrt(sx * sx + sz * sz) / STEEP));
        }

        // step U914: the bare ground of a building site: a plate with round corners round x, z of the picture, and what is left of it on the grass beside it; own: which cells are the site's
        public static void Plot(LandShape land, Func<int, bool> own, double x, double z, double left, double right, double back, double front, List<double> pos, List<double> there, List<int> tri)
        {
            const double EDGE = .34, STEP = .12; int nx = (int)Math.Ceiling((right - left + 2 * EDGE) / STEP), nz = (int)Math.Ceiling((front - back + 2 * EDGE) / STEP), first = pos.Count / 3;
            for (int i = 0; i <= nx; i++) for (int j = 0; j <= nz; j++)
                {
                    double dx = left - EDGE + (right - left + 2 * EDGE) * i / nx, dz = back - EDGE + (front - back + 2 * EDGE) * j / nz, ox = Math.Max(0, Math.Max(left - dx, dx - right)), oz = Math.Max(0, Math.Max(back - dz, dz - front)), px = x + dx, pz = z + dz; pos.Add(px); pos.Add(land.Below(px, pz) + OVER); pos.Add(pz);
                    TerraMath.Unwarp(px, pz, out double gx, out double gz); int a = (int)Math.Floor(gx), b = (int)Math.Floor(gz); bool here = land.Inb(a, b) && own(land.Idx(a, b)); there.Add(Math.Max(0, 1 - Math.Sqrt(ox * ox + oz * oz) / EDGE) * (here ? 1 : Holds(land, -1, px, pz)));
                    if (i == nx || j == nz) continue; int o = first + i * (nz + 1) + j, n = o + nz + 1; tri.Add(o); tri.Add(n); tri.Add(o + 1); tri.Add(o + 1); tri.Add(n); tri.Add(n + 1);
                }
        }

        // the track round the decoration in the cell c: the places of the picture and how much of it is there
        public static void Ring(LandShape land, int c, List<double> pos, List<double> there, List<int> tri)
        {
            double r = Radius(land.Obj[c]); if (r <= 0) return; double cx = c % land.W + .5, cz = c / land.W + .5; cx += TerraMath.Wdx(c % land.W + .5, cz); cz += TerraMath.Wdz(c % land.W + .5, c / land.W + .5); int first = pos.Count / 3;
            for (int k = 0; k < ROUND; k++)
            {
                double a = k * 2 * Math.PI / ROUND, sin = Math.Sin(a), cos = Math.Cos(a);
                for (int q = 0; q < ACROSS; q++)
                {
                    double off = 2.0 * q / (ACROSS - 1) - 1, far = r + off * HALF, fade = 1 - off * off; if (r <= HALF) { double f = (off + 1) / 2; far = (r + HALF) * f; fade = 1 - f * f; } double x = cx + sin * far, z = cz + cos * far;      // a patch is whole in its middle
                    pos.Add(x); pos.Add(land.Below(x, z) + OVER); pos.Add(z); there.Add(fade * Holds(land, c, x, z));
                    if (q == ACROSS - 1) continue; int o = first + k * ACROSS + q, n = first + (k + 1) % ROUND * ACROSS + q; tri.Add(o); tri.Add(n); tri.Add(o + 1); tri.Add(o + 1); tri.Add(n); tri.Add(n + 1);
                }
            }
        }
    }
}
