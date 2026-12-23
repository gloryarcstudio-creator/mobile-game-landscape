// Step U684: how deep the water is under each point of the sea, as a picture for Water.shader: PER pixels a cell, in the coordinates of the drawn world
// (the ground's bends undone), 0 on land, 255 at RANGE metres. The shader knows the depth only along the view: behind a bank that falls away from the
// camera it jumped from the bank to the bottom of the sea, and the bank stood in the water like a sail of glass with a sharp edge. The picture goes PAD
// cells beyond the map, where the shallows of its edge run out into the open sea.
using System;

namespace TerraMir.Core
{
    public sealed class SeaFloor
    {
        public const int PER = 2, PAD = 8; public const double RANGE = 4;
        public readonly int W, H; public readonly byte[] Depth;
        readonly LandSurface ground;

        public SeaFloor(LandSurface ground) { this.ground = ground; W = (ground.Land.W + 2 * PAD) * PER; H = (ground.Land.H + 2 * PAD) * PER; Depth = new byte[W * H]; Fill(0, W - 1, 0, H - 1); }

        // after LandSurface.Rebuild: the pixels over the vertices that changed
        public void Changed()
        {
            // the ground is bent by less than a cell; what the map's edge changes, the sea beyond it follows
            int Low(int v) { int p = (int)((double)v / LandSurface.S - 1); return p <= 0 ? 0 : (p + PAD) * PER; }
            int High(int v, int cells) { int p = (int)((double)v / LandSurface.S + 2); return p >= cells ? (cells + 2 * PAD) * PER : (p + PAD) * PER; }
            Fill(Low(ground.ChangedA0), High(ground.ChangedA1, ground.Land.W), Low(ground.ChangedB0), High(ground.ChangedB1, ground.Land.H));
        }

        void Fill(int a0, int a1, int b0, int b1)
        {
            for (int b = Math.Max(0, b0); b <= Math.Min(H - 1, b1); b++)
                for (int a = Math.Max(0, a0); a <= Math.Min(W - 1, a1); a++)
                {
                    double wx = (a + .5) / PER - PAD, wz = (b + .5) / PER - PAD, px = Math.Max(0, Math.Min(ground.Land.W, wx)), pz = Math.Max(0, Math.Min(ground.Land.H, wz)), x = px, z = pz;
                    for (int q = 0; q < 2; q++) { double nx = px - TerraMath.Wdx(x, z); z = pz - TerraMath.Wdz(x, z); x = nx; }
                    double deep = (LandShape.WATER - Height(x * LandSurface.S, z * LandSurface.S)) / RANGE, away = TerraMath.SStep(0, PAD - 1, TerraMath.JsHypot(wx - px, wz - pz));
                    Depth[b * W + a] = (byte)Math.Round(255 * Math.Max(0, Math.Min(1, deep + (1 - deep) * away)));
                }
        }

        double Height(double u, double v)
        {
            u = Math.Max(0, Math.Min(ground.NX - 1.001, u)); v = Math.Max(0, Math.Min(ground.NZ - 1.001, v)); int a = (int)u, b = (int)v, k = b * ground.NX + a; double s = u - a, t = v - b; var h = ground.Hgt;
            return (h[k] * (1 - s) + h[k + 1] * s) * (1 - t) + (h[k + ground.NX] * (1 - s) + h[k + ground.NX + 1] * s) * t;
        }
    }
}
