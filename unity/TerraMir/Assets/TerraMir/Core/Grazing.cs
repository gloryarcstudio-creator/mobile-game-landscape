// Step U978: where a farm's animals stand. On the page they keep to the few cells next to their farm, and in a settlement that is built up only one of those may be free: three hens, a cock, a turkey, five
// geese, two sheep, a cow and her calf stood in one another on it. Here a yard that is too small grows ring by ring, and of a few free places an animal takes the one that has the most room round it; it goes only
// where the whole way is free, and not through a house. In the world of the page's tests there is none of this (null).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Grazing
    {
        public const int FAR = 4, TRIES = 6;             // rings round a farm at most; places that are looked at
        const double ROOM = .7, BED = 1;                // more room than this is as good as any; a way over a flower bed is taken only if there is no other
        readonly LandShape land; readonly int near, need; readonly Func<int, Building, bool> good; readonly List<int> free = new List<int>();

        // near: how many rings of cells round the farm the page has; need: how many free cells are enough; good: where these animals may stand
        Grazing(LandShape land, int near, int need, Func<int, Building, bool> good) { this.land = land; this.near = near; this.need = need; this.good = good; }
        public static Grazing Of(LandShape land, int near, int need, Func<int, Building, bool> good) => land.ArtRevision >= 455 ? new Grazing(land, near, need, good) : null;

        // the free cells of the farm b: out to the ring that brings them up to `need`. Where that is not enough the cells with flower beds come too (they stand beside the bed, see Best), and thorns only when there is nothing else
        public List<int> Cells(Building b)
        {
            free.Clear(); for (int pass = 0; pass < 3 && (pass < 2 ? free.Count < need : free.Count == 0); pass++) for (int r = 0; r <= FAR && (r <= near || free.Count < need); r++)
                for (int j = b.J - r; j <= b.J + 1 + r; j++) for (int i = b.I - r; i <= b.I + 1 + r; i++)
                {
                    if (r > 0 && i > b.I - r && i < b.I + 1 + r && j > b.J - r && j < b.J + 1 + r || !land.Inb(i, j)) continue; int c = land.Idx(i, j); if (good(c, b) && pass == (Bed(c) ? 1 : land.Planted(c) ? 2 : 0)) free.Add(c);
                }
            return free;
        }

        // a place to come out at; edge: how far from the edges of its cell; body (step U1133): how far a large one reaches from its middle, so that it does not stand beside a bed with its hind legs in the flowers
        public bool Spot(Building b, Func<double> rand, double edge, out double x, out double z, double body = 0) => Best(b, rand, edge, double.NaN, 0, 0, body, out x, out z);
        // the next place of one that stands at ax, az, no further than `far`
        public bool Next(Building b, Func<double> rand, double edge, double ax, double az, double far, out double x, out double z, double body = 0) => Best(b, rand, edge, ax, az, far, body, out x, out z);

        bool Best(Building b, Func<double> rand, double edge, double ax, double az, double far, double body, out double x, out double z)
        {
            x = z = 0; var cells = Cells(b); if (cells.Count == 0) return false; bool walks = !double.IsNaN(ax), found = false; double most = -9;
            for (int n = 0; n < TRIES * (walks ? 2 : 1) * (body > 0 ? 2 : 1); n++)
            {
                int c = cells[Math.Min(cells.Count - 1, (int)(rand() * cells.Count))]; double px = c % land.W + edge + rand() * (1 - 2 * edge), pz = c / land.W + edge + rand() * (1 - 2 * edge);
                if (Bed(c)) Beside(c, ref px, ref pz);
                if (walks && ((px - ax) * (px - ax) + (pz - az) * (pz - az) > far * far || !Open(b, ax, az, px, pz))) continue; double room = Room(px, pz, ax, az) - (walks && Beds(ax, az, px, pz) ? BED : 0) - (body > 0 ? Among(px, pz, body) : 0); if (room > most) { most = room; x = px; z = pz; found = true; }
            }
            return found;
        }

        // whether the whole way lies on such cells
        public bool Open(Building b, double ax, double az, double bx, double bz)
        {
            double l = Math.Sqrt((bx - ax) * (bx - ax) + (bz - az) * (bz - az)); int n = Math.Max(1, (int)Math.Ceiling(l / .2)); for (int k = 1; k <= n; k++) { int i = (int)Math.Floor(ax + (bx - ax) * k / n), j = (int)Math.Floor(az + (bz - az) * k / n); if (!land.Inb(i, j) || !good(land.Idx(i, j), b)) return false; } return true;
        }

        bool Bed(int c) => land.Kerbs != null && land.Obj[c] == Kerbs.BED;
        // a bed leaves a lane free on each side of its cell: the place moves out to the side that is nearest
        void Beside(int c, ref double x, ref double z) { double mx = c % land.W + .5, mz = c / land.W + .5; if (Math.Abs(x - mx) > Math.Abs(z - mz)) x = mx + (x > mx ? Kerbs.LANE : -Kerbs.LANE); else z = mz + (z > mz ? Kerbs.LANE : -Kerbs.LANE); }

        // how deep one that reaches so far from its middle stands in the beds round there
        double Among(double x, double z, double body)
        {
            if (land.Kerbs == null) return 0; double deep = 0; int i = (int)Math.Floor(x), j = (int)Math.Floor(z); for (int e = -1; e <= 1; e++) for (int a = -1; a <= 1; a++) if (land.Inb(i + a, j + e) && Bed(land.Idx(i + a, j + e))) deep = Math.Max(deep, body + Kerbs.HALF - Math.Max(Math.Abs(x - i - a - .5), Math.Abs(z - j - e - .5))); return deep * 3;
        }

        // whether the way leads over the earth of a bed or through thorns
        bool Beds(double ax, double az, double bx, double bz)
        {
            if (land.Kerbs == null) return false; for (int k = 1; k < 12; k++) { double x = ax + (bx - ax) * k / 12, z = az + (bz - az) * k / 12; if (land.Kerbs.Up(x, z) > Kerbs.HIGH * .7 || land.Thorny(land.Idx((int)Math.Floor(x), (int)Math.Floor(z)))) return true; } return false;
        }

        // how far it is from there to whoever stands nearest, but for the one at ax, az that asks
        double Room(double x, double z, double ax, double az)
        {
            double wx = x + TerraMath.Wdx(x, z), wz = z + TerraMath.Wdz(x, z), sx = ax + TerraMath.Wdx(ax, az), sz = az + TerraMath.Wdz(ax, az), room = ROOM; var round = land.Around;
            for (int k = 0; k < round.Count; k++) { ref readonly var o = ref round[k]; double dx = o.X - wx, dz = o.Z - wz; if (dx > 1.2 || dx < -1.2 || dz > 1.2 || dz < -1.2 || (o.X - sx) * (o.X - sx) + (o.Z - sz) * (o.Z - sz) < .0025) continue; double t = Math.Max(-o.Half, Math.Min(o.Half, -(dx * o.Sin + dz * o.Cos))), ex = dx + o.Sin * t, ez = dz + o.Cos * t; room = Math.Min(room, Math.Sqrt(ex * ex + ez * ez) - o.Thick / 2); }
            return Math.Max(0, room);
        }
    }
}
