// Step U684: how deep the water is under each point of the sea, as a picture for Water.shader: PER pixels a cell, in the coordinates of the drawn world
// (the ground's bends undone), 0 on land, 255 at RANGE metres. The shader knows the depth only along the view: behind a bank that falls away from the
// camera it jumped from the bank to the bottom of the sea, and the bank stood in the water like a sail of glass with a sharp edge. The picture goes PAD
// cells beyond the map, where the shallows of its edge run out into the open sea. Step U798: the bank's edge still stood in the water as a line, for on this side of it the pale sand is seen and on the other the dark
// bottom. Two more pictures tell the shader where a bank falls away: Wide is the depth over the water around, Steep how much it differs there; the water grows denser over such an edge and takes the colour of Wide.
using System;

namespace TerraMir.Core
{
    public sealed class SeaFloor
    {
        public const int PER = 2, PAD = 8; public const double RANGE = 4;
        public readonly int W, H; public readonly byte[] Depth, Wide, Steep; public const int AROUND = 3;      // so many pixels to each side
        readonly LandSurface ground;

        public SeaFloor(LandSurface ground) { this.ground = ground; W = (ground.Land.W + 2 * PAD) * PER; H = (ground.Land.H + 2 * PAD) * PER; Depth = new byte[W * H]; Wide = new byte[W * H]; Steep = new byte[W * H]; Fill(0, W - 1, 0, H - 1); }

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
                    // step U773: back on the map, or beyond it to where the ground of SeaRim goes on
                    double wx = (a + .5) / PER - PAD, wz = (b + .5) / PER - PAD, x = wx, z = wz; for (int q = 0; q < 2; q++) { double nx = wx - TerraMath.Wdx(x, z); z = wz - TerraMath.Wdz(x, z); x = nx; }
                    double deep = (LandShape.WATER - SeaRim.Height(ground, x, z)) / RANGE;
                    Depth[b * W + a] = (byte)Math.Round(255 * Math.Max(0, Math.Min(1, deep)));
                }
            Spread(a0 - AROUND, a1 + AROUND, b0 - AROUND, b1 + AROUND);
        }

        void Spread(int a0, int a1, int b0, int b1)
        {
            const int R = AROUND; for (int b = Math.Max(0, b0); b <= Math.Min(H - 1, b1); b++) for (int a = Math.Max(0, a0); a <= Math.Min(W - 1, a1); a++)
            {
                double sum = 0, all = 0, least = 255, most = 0; for (int j = Math.Max(0, b - R); j <= Math.Min(H - 1, b + R); j++) for (int i = Math.Max(0, a - R); i <= Math.Min(W - 1, a + R); i++)
                {
                    double much = 1 - ((i - a) * (i - a) + (j - b) * (j - b)) / (double)((R + 1) * (R + 1)); if (much <= 0) continue; int d = Depth[j * W + i]; sum += d * much; all += much; double off = d - Depth[b * W + a]; least = Math.Min(least, Depth[b * W + a] + off * Math.Min(1, much * 1.8)); most = Math.Max(most, Depth[b * W + a] + off * Math.Min(1, much * 1.8));
                }
                Wide[b * W + a] = (byte)Math.Round(sum / all); Steep[b * W + a] = (byte)Math.Round(Math.Max(0, most - least));
            }
        }
    }
}
