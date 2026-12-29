// The ground mesh data: a port of the prototype's terrain block ("terrain mesh" and rebuild()).
// Every cell is split into S x S quads. Heights come from LandShape.SampleY at the unwarped grid point,
// x and z are shifted by the domain warp, and each vertex gets a normal, a colour (linear RGB, like the
// prototype's THREE.Color values) and a layer value for the terrace lines drawn by the shader.
// The bay's regions tint the ground (colorBayTerrain, U3): sand on the fishing cape, a green forest band in the
// south, grey stone in the north-west and north, snow on the mountain island. Paths and buried caches too.
// Not ported yet: paving (pavedCells284) and the per-vertex region mask the prototype's shader uses for plants.
using System;
using static TerraMir.Core.TerraMath;

namespace TerraMir.Core
{
    public sealed class LandSurface
    {
        public const int S = 7;
        public readonly LandShape Land;
        public readonly int NX, NZ, NV;
        public readonly float[] PosX, PosZ;   // warped grid position per vertex (fixed)
        public readonly float[] Hgt;          // ground height per vertex (Float32Array hgt)
        readonly float[] heightVelocity;
        public readonly float[] Paving;
        public readonly float[] Layer;        // height in levels (layerCoord121)
        public readonly float[] Rise;         // how many levels the ground climbs over one cell (step U892): with Layer the land shader knows a terrace's edge between the vertices too
        public readonly float[] Nor;          // normal, 3 per vertex
        public readonly float[] Col;          // colour, 3 per vertex, linear RGB; null: nobody wants it (step U864: the land shader has its own pictures of grass, sand and stone)
        public readonly float[] SelOK, SelBad, Flash; // per cell: brush preview and the red flash
        public readonly float[] Mark;         // per vertex: how much of cSel, cBad, cFlash to mix in (3 per vertex), for the land shader

        // Vertex rectangle changed by the last Rebuild (inclusive), for the view to refresh its chunks.
        public int ChangedA0, ChangedA1, ChangedB0, ChangedB1;

        public LandSurface(LandShape land, bool coloured = true)
        {
            Land = land;
            heightVelocity = new float[land.N];
            NX = land.W * S + 1; NZ = land.H * S + 1; NV = NX * NZ;
            PosX = new float[NV]; PosZ = new float[NV]; Hgt = new float[NV]; Layer = new float[NV]; Rise = new float[NV]; Paving = new float[NV];
            Nor = new float[NV * 3]; Col = coloured ? new float[NV * 3] : null; Mark = new float[NV * 3];
            SelOK = new float[land.N]; SelBad = new float[land.N]; Flash = new float[land.N];
            for (int b = 0; b < NZ; b++)
                for (int a = 0; a < NX; a++)
                {
                    int v = b * NX + a; double x = (double)a / S, z = (double)b / S;
                    PosX[v] = (float)(x + Wdx(x, z));
                    PosZ[v] = (float)(z + Wdz(x, z));
                }
        }

        static double[] C(int hex)
        {
            // THREE.Color(hex) converts sRGB to the linear working space; do the same.
            double Lin(double c) => c < 0.04045 ? c * 0.0773993808 : Math.Pow(c * 0.9478672986 + 0.0521327014, 2.4);
            return new[] { Lin(((hex >> 16) & 255) / 255.0), Lin(((hex >> 8) & 255) / 255.0), Lin((hex & 255) / 255.0) };
        }

        // The main game runs setBiome('meadow') at start, which replaces the first palette with BIOMES.meadow.land:
        // grass low/high, earth, dark earth, sand, (deep), path, rock top, rock side.
        static readonly double[] cGrassLo = C(0x73c653), cGrassHi = C(0xa4db65), cEarth = C(0xd6b48b), cEarthDk = C(0xad8a68), cSand = C(0xffdfa4),
            cPath = C(0xdfc291), cRockTop = C(0xbdc8cf), cRockSide = C(0x8799ad), cSel = C(0xffd866), cBad = C(0xff8f5e), cFlash = C(0xff4d3d),
            cWetSand119 = C(0xe4d2a4), cShoal119 = C(0x95d3c5), cShelf119 = C(0x4faab7), cBed119 = C(0x235c80),
            cCliff119 = C(0xb6a788), cCliffShade119 = C(0x788d88), cSnow = { .91, .95, .97 };

        // regionColors and regionSoil283, in bayWeights283 order: sand, jungle (forest), rock, snow
        static readonly double[][] regionColor = { C(0xf0ce8f), C(0x48a66d), C(0xaebfc3), C(0xf1f8fb) },
            regionSoil = { C(0xb69b76), C(0x738868), C(0x838f90), C(0xa9bfd0) };

        // v283: curved borders between the bay's regions (bayWeights283). a = sand, jungle, rock, snow, each 0..1;
        // what is left is meadow.
        // art: the world's ArtRevision. The southern bands (z > 42) belong to the U445+ worlds only; the frozen
        // v540 world (art 0) keeps the prototype's regions, which its golden tests check.
        public static void BayWeights(double x, double z, double[] a, int art = 0)
        {
            double xx = x + 1.15 * Math.Sin(z * .30 + x * .11) + .48 * Math.Sin(z * .79 - x * .23);
            double zz = z + .92 * Math.Sin(x * .31 - z * .13) + .42 * Math.Sin(x * .72 + z * .26);
            double snow = SStep(-1.4, 2.5, Math.Min(xx - 53, 23 - zz));
            double forestBand = Math.Min(Math.Min(zz - 29, 43 - zz), 47 - xx);
            double westernGrove = (1 - Hypot((xx - 13) / 12, (zz - 54) / 10)) * 5;
            double easternGrove = (1 - Hypot((xx - 61) / 7, (zz - 35) / 7)) * 4;
            double jungle = SStep(-1.3, 2.7, Math.Max(forestBand, Math.Max(westernGrove, easternGrove))) * (1 - snow);
            double sand = SStep(-.8, 1.8, Math.Min(Math.Min(xx - 23, 34 - xx), Math.Min(zz - 11, 23 - zz))) * (1 - snow) * (1 - jungle);
            double rocky = Math.Max((1 - Math.Sqrt((xx - 7) * (xx - 7) / 37 + (zz - 7) * (zz - 7) / 23)) * 4, Math.Min(Math.Min(xx - 38, 49 - xx), 19 - zz));
            double rock = SStep(-.7, 1.8, rocky) * (1 - snow) * (1 - jungle) * (1 - sand);
            if (art >= 445 && z > 42)
            {
                double middle = SStep(42, 48, zz) * (1 - SStep(68, 75, zz));
                double northSnow = middle * (1 - SStep(29, 38, xx));
                double highland = middle * SStep(31, 40, xx);
                double tropical = SStep(74, 81, zz) * (1 - SStep(96, 102, zz)) * (1 - SStep(48, 55, xx));
                double southern = SStep(128, 136, zz);
                snow = Math.Max(snow, Math.Max(northSnow, southern * SStep(40, 48, xx)));
                jungle = Math.Max(jungle, Math.Max(tropical, southern * (1 - SStep(35, 44, xx)))) * (1 - snow);
                rock = Math.Max(rock, Math.Max(highland, SStep(77, 84, zz) * SStep(51, 57, xx) * (1 - SStep(96, 103, zz)))) * (1 - snow) * (1 - jungle);
                double lagoon = SStep(98,106,zz)*(1-SStep(126,131,zz))*SStep(40,49,xx);
                sand = Math.Max(sand,lagoon*.86);
                sand = Math.Max(sand, SStep(103, 109, zz) * (1 - SStep(121, 127, zz)) * .62) * (1 - snow) * (1 - jungle) * (1 - rock);
            }
            a[0] = sand; a[1] = jungle; a[2] = rock; a[3] = snow;
        }

        static double Hypot(double a, double b) => Math.Sqrt(a * a + b * b);

        // bayRegion(x,z): the region that wins at a point, if any wins clearly
        public static string BayRegion(double x, double z, int art = 0)
        {
            var a = new double[4]; BayWeights(x, z, a, art);
            double best = .44; string kind = "meadow"; string[] keys = { "sand", "jungle", "rock", "snow" };
            for (int k = 0; k < 4; k++) if (a[k] > best) { best = a[k]; kind = keys[k]; }
            return kind;
        }

        // What colours the rows of the ground: each thread that helps has a hand of its own (step U863).
        sealed class Hand
        {
            readonly LandShape Land; readonly int NX, NZ;
            readonly float[] PosX, PosZ, Hgt, Layer, Rise, Nor, Col, Mark, Paving, SelOK, SelBad, Flash;
            public Hand(LandSurface s) { Land = s.Land; NX = s.NX; NZ = s.NZ; PosX = s.PosX; PosZ = s.PosZ; Hgt = s.Hgt; Layer = s.Layer; Rise = s.Rise; Nor = s.Nor; Col = s.Col; Mark = s.Mark; Paving = s.Paving; SelOK = s.SelOK; SelBad = s.SelBad; Flash = s.Flash; }

            readonly double[] bayW = new double[4];

            // colorBayTerrain(x,z,y,side,path,v) for the meadow biome of the main game
            void ColorBayTerrain(double x, double z, double y, double side, double path)
            {
                double WATER = LandShape.WATER;
                if (path > .55 || y < WATER + .08) return;
                BayWeights(x, z, bayW, Land.ArtRevision);
                double dry = SStep(WATER - .10, WATER + .25, y), clear = 1 - SStep(.18, .55, path);
                double patch = .5 + .5 * Math.Sin(x * .47 + z * .38 + Math.Sin(z * .61));
                for (int k = 0; k < 4; k++)
                {
                    double weight = bayW[k] * dry * clear;
                    if (k == 2 && Land.ArtRevision >= 447 && x < 20 && z < 17)
                    {
                        // The grass-capped home ridge exposes limestone on its face.
                        double home = (1 - SStep(15, 20, x)) * (1 - SStep(13, 17, z));
                        weight *= 1 - home * (.75 - .35 * side);
                    }
                    if (weight < .001) continue;
                    // Snow meets mineral soil, never a lime-green strip from the meadow base.
                    if (k == 3) MixIn(regionColor[2], SStep(.02, .38, weight) * (1 - weight) * .85);
                    MixIn(regionColor[k], weight * (k == 2 ? .90 : k == 1 ? .88 : 1.0));
                    MixIn(regionSoil[k], weight * side * (k == 3 ? .64 : .55));
                    if (k == 1) MixIn(regionSoil[1], weight * (.025 + .045 * patch) * (1 - side));
                }
            }

            double o0, o1, o2; // the prototype's shared "out" colour
            void Mix3(double[] a, double[] b, double t) { o0 = a[0] + (b[0] - a[0]) * t; o1 = a[1] + (b[1] - a[1]) * t; o2 = a[2] + (b[2] - a[2]) * t; }
            void MixIn(double[] b, double t) { o0 += (b[0] - o0) * t; o1 += (b[1] - o1) * t; o2 += (b[2] - o2) * t; }

            public void Row(int b, int A0, int A1, double deepFloor)
            {
                int W = Land.W, H = Land.H;
                double WATER = LandShape.WATER, STEP = LandShape.STEP;
                for (int a = A0; a <= A1; a++)
                {
                    int v = b * NX + a; double y = Hgt[v];
                    int aL = Math.Max(a - 1, 0), aR = Math.Min(a + 1, NX - 1), bU = Math.Max(b - 1, 0), bD = Math.Min(b + 1, NZ - 1);
                    // Normals follow the actual warped mesh, including both horizontal tangents.
                    int vl = b * NX + aL, vr = b * NX + aR, vu = bU * NX + a, vd = bD * NX + a;
                    double ax = PosX[vr] - PosX[vl], ay = Hgt[vr] - Hgt[vl], az = PosZ[vr] - PosZ[vl];
                    double bx = PosX[vd] - PosX[vu], by = Hgt[vd] - Hgt[vu], bz = PosZ[vd] - PosZ[vu];
                    double nx = by * az - bz * ay, ny = bz * ax - bx * az, nz = bx * ay - by * ax;
                    double inv = 1 / Math.Max(1e-12, Math.Sqrt(nx * nx + ny * ny + nz * nz));
                    nx *= inv; ny *= inv; nz *= inv;
                    Nor[v * 3] = (float)nx; Nor[v * 3 + 1] = (float)ny; Nor[v * 3 + 2] = (float)nz;
                    double la = Layer[vr] - Layer[vl], lb = Layer[vd] - Layer[vu], turn = 1 / Math.Max(1e-9, Math.Abs(ax * bz - az * bx));
                    Rise[v] = (float)(Hypot(la * bz - lb * az, lb * ax - la * bx) * turn);
                    // per-cell quantities, sampled with the same soft edge as the height
                    double x = (double)a / S, z = (double)b / S, u = x - .5, w = z - .5;
                    int ci = (int)Math.Floor(u), cj = (int)Math.Floor(w); double tx = u - ci, tz = w - cj;
                    int ci1 = Clamp(ci + 1, 0, W - 1), cj1 = Clamp(cj + 1, 0, H - 1); ci = Clamp(ci, 0, W - 1); cj = Clamp(cj, 0, H - 1);
                    double w00 = (1 - tx) * (1 - tz), w10 = tx * (1 - tz), w01 = (1 - tx) * tz, w11 = tx * tz;
                    int c00 = cj * W + ci, c10 = cj * W + ci1, c01 = cj1 * W + ci, c11 = cj1 * W + ci1;
                    double so = SelOK[c00] * w00 + SelOK[c10] * w10 + SelOK[c01] * w01 + SelOK[c11] * w11;
                    double sb = SelBad[c00] * w00 + SelBad[c10] * w10 + SelBad[c01] * w01 + SelBad[c11] * w11;
                    double fl = Flash[c00] * w00 + Flash[c10] * w10 + Flash[c01] * w01 + Flash[c11] * w11;
                    double pth = Land.Path[c00] * w00 + Land.Path[c10] * w10 + Land.Path[c01] * w01 + Land.Path[c11] * w11;
                    Paving[v] = (float)pth;
                    double mSel = so > .01 ? SStep(.3, .62, so) * .14 : 0, mBad = sb > .01 ? SStep(.3, .62, sb) * .20 : 0, mFl = fl > .01 ? Math.Min(1, fl) * .22 : 0;
                    Mark[v * 3] = (float)mSel; Mark[v * 3 + 1] = (float)mBad; Mark[v * 3 + 2] = (float)mFl;
                    if (Col == null) continue;
                    double rk = Land.Rock[c00] * w00 + Land.Rock[c10] * w10 + Land.Rock[c01] * w01 + Land.Rock[c11] * w11;
                    double scr = Land.Secret[c00] * w00 + Land.Secret[c10] * w10 + Land.Secret[c01] * w01 + Land.Secret[c11] * w11;
                    double patch = (VNoise(x * .65 + 3, z * .65 + 8) - .5) * .14;
                    double meadowVar = .09 + .27 * VNoise(x * .24 + 9, z * .24 - 4) + .21 * (VNoise(x * .81, z * .81) - .5);
                    Mix3(cGrassLo, cGrassHi, Clamp((y - 1.2) / (8 * STEP - 1.2) * .84 + patch + meadowVar, 0, 1));
                    if (scr > .3) MixIn(cEarthDk, SStep(.42, .7, scr) * .62);
                    if (pth > .3) MixIn(cPath, SStep(.36, .56, pth) * (.82 + patch * 1.5));
                    double k = SStep(.06, .26, 1 - ny);
                    if (k > 0)
                    {
                        double band = .5 + .5 * Math.Cos((y / STEP + .16 * (VNoise(x * 1.2, z * 1.2) - .5)) * Math.PI * 2);
                        MixIn(cEarth, k); MixIn(cEarthDk, k * band * .45);
                    }
                    double scarp = k * SStep(WATER + .44, WATER + 1.48, y);
                    if (scarp > .01) { MixIn(cCliff119, scarp * .74); MixIn(cCliffShade119, scarp * SStep(.36, .69, 1 - ny) * .52); }
                    if (rk > 0.02) { MixIn(cRockTop, SStep(.35, .6, rk) * (1 - k)); MixIn(cRockSide, SStep(.35, .6, rk) * k); }
                    double alpine = SStep(4.2, 6.6, y), snow = SStep(6.6, 8.2, y + (VNoise(x * .6, z * .6) - .5) * .5);
                    if (alpine > 0) MixIn(cRockTop, alpine * (.4 + .4 * k));
                    if (snow > 0) MixIn(cSnow, snow * (1 - k * .7));
                    ColorBayTerrain(x, z, y, k, pth);
                    double coastal = w00 * (Land.Heights[c00] < 2 ? 1 : 0) + w10 * (Land.Heights[c10] < 2 ? 1 : 0) + w01 * (Land.Heights[c01] < 2 ? 1 : 0) + w11 * (Land.Heights[c11] < 2 ? 1 : 0);
                    if (y < WATER + .25 && coastal > .015) MixIn(cSand, SStep(.035, .45, coastal) * (1 - SStep(WATER + .13, WATER + .25, y)));
                    if (y < WATER)
                    {
                        double depth = WATER - y, shoal = SStep(.54, 1.57, depth);
                        Mix3(cWetSand119, cShoal119, shoal * .78);
                        MixIn(cShelf119, SStep(1.43, 3.05, depth));
                        MixIn(cBed119, SStep(2.58, 4.65, depth));
                        MixIn(cShelf119, k * SStep(.32, 1.12, depth) * .26);
                    }
                    // soft contact shade at the foot of cliffs
                    int a3L = Math.Max(a - 3, 0), a3R = Math.Min(a + 3, NX - 1), b3U = Math.Max(b - 3, 0), b3D = Math.Min(b + 3, NZ - 1);
                    double ao = Clamp(((Hgt[b * NX + a3L] + Hgt[b * NX + a3R] + Hgt[b3U * NX + a] + Hgt[b3D * NX + a]) * .25 - y) * .825, 0, .42);
                    if (y > deepFloor) { o0 *= 1 - ao; o1 *= 1 - ao; o2 *= 1 - ao * .85; }
                    if (so > .01) MixIn(cSel, mSel);
                    if (sb > .01) MixIn(cBad, mBad);
                    if (fl > .01) MixIn(cFlash, mFl);
                    Col[v * 3] = (float)o0; Col[v * 3 + 1] = (float)o1; Col[v * 3 + 2] = (float)o2;
                }
            }
        }
        Hand hand;

        void Heights(int b, int a0, int a1)
        {
            for (int a = a0; a <= a1; a++)
            {
                double y = Land.SampleY((double)a / S, (double)b / S, out double layer);
                Layer[b * NX + a] = (float)layer; Hgt[b * NX + a] = (float)y;
            }
        }

        // Step U892: a square of the net is drawn as two triangles; which way is it cut? True: from this corner to the opposite one, false: between the other two. The cut goes along the slope, not up and down it:
        // cut one way everywhere, a terrace that runs from corner to corner had an edge of teeth.
        public bool CutAcross(int v) => Land.ArtRevision >= 455 && Math.Abs(Layer[v] - Layer[v + NX + 1]) + .004 < Math.Abs(Layer[v + 1] - Layer[v + NX]);

        // step U1101: the height of the net itself under a point of the picture. In a narrow crease the ground as it is reckoned (LandShape.Below) lies up to a twentieth of a cell under the triangles that are drawn
        public double Drawn(double x, double z)
        {
            TerraMath.Unwarp(x, z, out double gx, out double gz); for (int k = 0; k < 3; k++) (gx, gz) = (x - Wdx(gx, gz), z - Wdz(gx, gz)); double u = Math.Max(0, Math.Min(NX - 1.001, gx * S)), w = Math.Max(0, Math.Min(NZ - 1.001, gz * S)); int a = (int)u, b = (int)w, v = b * NX + a; u -= a; w -= b; double h = Hgt[v], e = Hgt[v + 1], s = Hgt[v + NX], o = Hgt[v + NX + 1];
            if (CutAcross(v)) return u >= w ? h + u * (e - h) + w * (o - e) : h + w * (s - h) + u * (o - s); return u + w <= 1 ? h + u * (e - h) + w * (s - h) : o + (1 - u) * (s - o) + (1 - w) * (e - o);
        }

        // A few rows are done by the one who asks, the whole land by every core: no row looks at what another one writes.
        const int MANY = 60000;
        void HeightsByAll(int a0, int a1, int b0, int b1) => System.Threading.Tasks.Parallel.For(b0, b1 + 1, b => Heights(b, a0, a1));
        void RowsByAll(int a0, int a1, int b0, int b1, double deepFloor) =>
            System.Threading.Tasks.Parallel.For(b0, b1 + 1, () => new Hand(this), (b, _, mine) => { mine.Row(b, a0, a1, deepFloor); return mine; }, _ => { });

        public void RebuildAll() => Rebuild(0, Land.W - 1, 0, Land.H - 1);

        // function rebuild(i0,i1,j0,j1): cells i0..i1, j0..j1 changed.
        public void Rebuild(int i0, int i1, int j0, int j1)
        {
            if (Land.Sound(i0 - LandShape.SOUND, i1 + LandShape.SOUND, j0 - LandShape.SOUND, j1 + LandShape.SOUND)) { i0 -= LandShape.SOUND; i1 += LandShape.SOUND; j0 -= LandShape.SOUND; j1 += LandShape.SOUND; }      // step U897
            int a0 = Clamp((i0 - 1) * S, 0, NX - 1), a1 = Clamp((i1 + 2) * S, 0, NX - 1), b0 = Clamp((j0 - 1) * S, 0, NZ - 1), b1 = Clamp((j1 + 2) * S, 0, NZ - 1);
            if ((long)(b1 - b0 + 1) * (a1 - a0 + 1) < MANY) for (int b = b0; b <= b1; b++) Heights(b, a0, a1); else HeightsByAll(a0, a1, b0, b1);
            int A0 = Math.Max(0, a0 - 3), A1 = Math.Min(NX - 1, a1 + 3), B0 = Math.Max(0, b0 - 3), B1 = Math.Min(NZ - 1, b1 + 3);
            double deepFloor = LandShape.ShoreLevel119(LandShape.DEEP_Y);
            if ((long)(B1 - B0 + 1) * (A1 - A0 + 1) < MANY) { hand ??= new Hand(this); for (int b = B0; b <= B1; b++) hand.Row(b, A0, A1, deepFloor); }
            else RowsByAll(A0, A1, B0, B1, deepFloor);
            ChangedA0 = A0; ChangedA1 = A1; ChangedB0 = B0; ChangedB1 = B1;
        }

        // The part of the prototype's frame loop that moves the ground: drawn heights ease toward their
        // targets (13 per second) and the red flash fades. Returns true when something changed and
        // Rebuild was called.
        readonly System.Collections.Generic.HashSet<int> active = new System.Collections.Generic.HashSet<int>();
        readonly System.Collections.Generic.List<int> done = new System.Collections.Generic.List<int>();
        public void Activate(int c) => active.Add(c);
        public bool Moving => active.Count > 0;

        public bool Step(double dt)
        {
            if (active.Count == 0) return false;
            dt = Math.Max(0, dt);
            const double frequency = 19;
            double decay = Math.Exp(-frequency * dt);
            double legacyBlend = 1 - Math.Exp(-dt * 13);
            int dI0 = int.MaxValue, dI1 = -1, dJ0 = int.MaxValue, dJ1 = -1;
            done.Clear();
            foreach (int c in active)
            {
                bool keep = false; double d = Land.TgtY[c] - Land.CurY[c];
                if (Math.Abs(d) > .003)
                {
                    if (Land.ArtRevision >= 447)
                    {
                        // Analytic critically damped spring. Stop the old momentum when the stroke reverses.
                        double velocity = heightVelocity[c] * d > 0 ? heightVelocity[c] : 0;
                        double spring = velocity - frequency * d;
                        double delta = d + (-d + spring * dt) * decay;
                        Land.CurY[c] += (float)(Math.Sign(d) * Math.Min(Math.Abs(d), Math.Abs(delta)));
                        heightVelocity[c] = (float)((velocity - frequency * spring * dt) * decay);
                    }
                    else Land.CurY[c] += (float)(d * legacyBlend);
                    keep = true;
                }
                else { Land.CurY[c] = Land.TgtY[c]; heightVelocity[c] = 0; }
                if (Flash[c] > 0) { Flash[c] = (float)Math.Max(0, Flash[c] - dt * 2.6); keep = keep || Flash[c] > 0; }
                int i = c % Land.W, j = c / Land.W;
                if (i < dI0) dI0 = i; if (i > dI1) dI1 = i; if (j < dJ0) dJ0 = j; if (j > dJ1) dJ1 = j;
                if (!keep) done.Add(c);
            }
            foreach (int c in done) active.Remove(c);
            Rebuild(dI0, dI1, dJ0, dJ1);
            return true;
        }
    }
}
