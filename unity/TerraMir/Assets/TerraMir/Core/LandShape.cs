// Height of the ground anywhere on the map: a one-to-one port of sampleY() and its helpers
// (terrace121, shoreLevel119, smoothBed121) from the HTML5 prototype.
// Coordinates are the prototype's: x along the 70 columns, z along the 130 rows, one unit per cell.
using System;
using System.Collections.Generic;
using static TerraMir.Core.TerraMath;

namespace TerraMir.Core
{
    public sealed class LandShape
    {
        public const double STEP = 0.6;     // height of one level
        public const double WATER = 0.93;   // sea level
        public const double DEEP_Y = -2.4;  // deep sea floor
        public const int MINL = -4, MAXL = 14;

        public readonly int W, H, N;
        public int ArtRevision;
        public HashSet<int> Acre;                      // step U900: the cells of the ploughed field (Core/Ploughing), or null: no dandelions there
        public BrookBed.Wets Stream;                   // step U891: where the mountain brook runs, or null
        public double[] Alone;      // step U1264: x, z and how far round: animals that stood here as somebody came to look closely at something are not in the picture until then (Runtime/HenView); null: nowhere
        public double[] Kept;                                   // step U1244: x, z and how far round: wild herds and other scenes keep away from here while neighbours dance (Core/Songlawn); null: nowhere
        public Func<int, bool> Swept;                           // step U1259: nothing but grass lies or grows in this cell: a chest is buried there (Core/Hoards); null: nowhere
        public bool Taken(int c) => Kept != null && TerraMath.JsHypot(c % W + .5 - Kept[0], c / W + .5 - Kept[1]) <= Kept[2];
        public readonly Bystanders Around = new Bystanders();   // step U890: where every animal and resident is drawn
        public int[] PreviousCells = Array.Empty<int>(), CoastObjects = Array.Empty<int>();
        public NeighbourSite[] Neighbours = Array.Empty<NeighbourSite>();
        public Func<int, bool> Turf;                   // step U682: the cells drawn as grass (Core/Turf.cs); null, as on the page: all of them
        public bool Green(int c) => Turf == null || Turf(c);
        public Func<int, double> Dry;                  // step U982: how far inland a cell lies, 0 the beach, 1 beyond it (Core/Turf.Dry); null: the whole lowest terrace is beach
        public const byte THEIRS = 255;      // in Bld: a house of the neighbours (step U980)
        public bool NeighbourAt(int c) => Protected[c] >= 2;
        public string NeighbourName(int c)
        {
            switch (Protected[c])
            {
                case 2: return "Пальмовая поляна";
                case 3: return "Каменный перевал";
                case 4: return "Снежная долина";
                default: return "";
            }
        }
        float[] headlandResidual;
        int[] initialLevels;
        public readonly byte[] Protected;
        public readonly int[] Heights;   // level per cell (the rules use this)
        public readonly float[] CurY;    // drawn height per cell, eases toward TgtY (Float32Array in the prototype)
        public readonly float[] TgtY;
        public readonly byte[] Rock;
        public readonly byte[] Region;
        public readonly byte[] Path;     // 1 on a laid path or shore deck (pathM); empty in a new game
        public readonly byte[] Lane;     // step U857: what a laid path is of (Core/Lanes), 0: flagstones; only where Path is not 0
        public int LaneVersion;          // goes up when that changes
        public readonly byte[] Turned;   // step U862: how the player has turned the decoration of a cell, 1 to 4 quarter turns; 0: as the cell has it (Decor.QuarterTurns), and wherever there is none
        public readonly byte[] Dye;      // step U867: the colour the player has given the decoration of a cell (Core/Dyes); 0: the one it came with
        public double DecorTurn(int c) => Turned[c] > 0 && Obj[c] >= 10 ? Turned[c] - 1 : Statues.Is(Obj[c]) || Souvenirs.Is(Obj[c]) ? 0 : Decor.Quarter(this, c, Obj[c]);      // a statue shows its face
        public readonly byte[] Secret;   // 1 where a buried cache lies (secret); the ground above it looks dug
        public readonly byte[] Obj;      // what stands on the cell (obj): Flora.T_TREE, T_BOULDER, T_BUSH... 0 when free
        public readonly byte[] Bld;      // building number + 1 on the cells a building covers (bld), 0 when free
        byte[] climate; public byte[] Climate => ArtRevision < 455 ? null : climate ??= Climates();      // step U942: what each cell is of: 1 sands, 2 jungle, 3 rocks, 4 snow, 0 meadow; null in the world of the page's tests
        // step U952: on the page snow, sands and jungle were other looks of the whole valley, here they are places of one map. What loves the warmth keeps off the snow, what is of the woods and meadows out of the sands
        public bool Cold(int c) => Climate != null && climate[c] == 4;
        public bool Cold(int i, int j) => Inb(i, j) && Cold(Idx(i, j));
        public bool Hot(int c) => Climate != null && climate[c] == 1;
        public bool Warm(int c) => Climate != null && climate[c] is 1 or 2;
        byte[] Climates() { var c = new byte[N]; for (int k = 0; k < N; k++) c[k] = (byte)ArchipelagoMap.Biome(k % W, k / W, ArtRevision); return c; }
        public int ObjVersion;           // goes up when a tree, bush or boulder is removed, so the view redraws them
        // step U938: how many of those were only something that grows by itself: a tree felled or come up, a bush picked or ripe again. That happens every second somewhere, and whoever draws the decorations need not lay
        // them out anew for it: they watch SetVersion, which stays the same then
        public int WildVersion; public int SetVersion => ObjVersion - WildVersion; public void Wilder() { ObjVersion++; WildVersion++; }
        public int GrowVersion;          // step U832: goes up when saplings have only grown: nothing but their size has changed
        // bridges (step U32, indexBridges): the cells over the water (bridgeAt) with the deck's level (bridgeLvl),
        // and the shore cells at both ends (bridgeEnd)
        public readonly List<Bridge> Bridges = new List<Bridge>();
        public readonly byte[] BridgeAt, BridgeEnd;
        public readonly double[] BridgeLvl;
        public int BridgeVersion;        // goes up when a bridge is added, so the view rebuilds them
        // stairs (step U33, indexStairs): the pairs of cells a stair joins (stairSet) and the cells it stands on (stairCell)
        public readonly List<Stair> Stairs = new List<Stair>();
        public readonly byte[] StairCell;
        readonly HashSet<long> stairSet = new HashSet<long>();
        public int StairVersion;         // goes up when a stair is added, so the view rebuilds them

        public LandShape(int w, int h)
        {
            W = w; H = h; N = w * h; Protected = new byte[N];
            Heights = new int[N]; CurY = new float[N]; TgtY = new float[N]; Rock = new byte[N]; Region = new byte[N]; Path = new byte[N]; Lane = new byte[N]; Turned = new byte[N]; Dye = new byte[N]; Secret = new byte[N]; Obj = new byte[N]; Bld = new byte[N];
            BridgeAt = new byte[N]; BridgeEnd = new byte[N]; BridgeLvl = new double[N];
            StairCell = new byte[N];
        }

        // indexStairs()
        public void IndexStairs()
        {
            stairSet.Clear(); Array.Clear(StairCell, 0, N);
            foreach (var t in Stairs) { stairSet.Add(SKey(t.A, t.B)); StairCell[t.A] = 1; StairCell[t.B] = 1; }
            StairVersion++;
        }

        long SKey(int a, int b) => a < b ? (long)a * N + b : (long)b * N + a;

        // stairSet.has(skey(a, b)): a stair joins these two cells
        public bool StairJoins(int a, int b) => stairSet.Contains(SKey(a, b));

        // indexBridges(): bridgeLvl goes from the start's level to the end's in n + 1 steps
        public void IndexBridges()
        {
            Array.Clear(BridgeAt, 0, N); Array.Clear(BridgeEnd, 0, N);
            foreach (var b in Bridges)
            {
                int n = b.N;
                for (int k = 1; k <= n; k++)
                {
                    int c = Idx(b.Ai + b.Di * k, b.Aj + b.Dj * k);
                    BridgeAt[c] = 1; BridgeLvl[c] = b.Ha + (b.Hb - b.Ha) * (double)k / (n + 1);
                }
                BridgeEnd[Idx(b.Ai, b.Aj)] = 1; BridgeEnd[Idx(b.Ai + b.Di * (n + 1), b.Aj + b.Dj * (n + 1))] = 1;
            }
            BridgeVersion++;
        }

        // lvl(c, realH): a bridge cell stands at its deck's level
        public double Lvl(int c) => BridgeAt[c] != 0 ? BridgeLvl[c] : Heights[c];

        public static LandShape FromWorld(WorldData d)
        {
            var s = new LandShape(d.w, d.h) { ArtRevision = d.artRevision, PreviousCells=d.previousCells??Array.Empty<int>(), CoastObjects=d.coastObjects??Array.Empty<int>(), Neighbours = d.neighbourSites ?? Array.Empty<NeighbourSite>() };
            if (d.artRevision >= 448 && d.headlandResidual?.Length == 101*117 && d.baseH?.Length == s.N)
            { s.headlandResidual=d.headlandResidual; s.initialLevels=d.baseH; }
            for (int c = 0; c < s.N; c++)
            {
                s.Heights[c] = d.heights[c];
                s.Protected[c] = (byte)(d.protectedCells != null && c < d.protectedCells.Length ? d.protectedCells[c] : 0); if (d.artRevision >= 455 && s.Protected[c] >= 2) s.Bld[c] = THEIRS; if (d.artRevision >= 455 && s.Protected[c] >= 2) s.Bld[c] = THEIRS;
                s.CurY[c] = s.TgtY[c] = (float)LevelY(d.heights[c]);
                s.Rock[c] = (byte)(d.rock != null && c < d.rock.Length ? d.rock[c] : 0);
                s.Region[c] = (byte)(d.region != null && c < d.region.Length ? d.region[c] : 0);
            }
            Pairs(d.path, s.Path); Pairs(d.secret, s.Secret); Pairs(d.obj, s.Obj); Pairs(d.bld, s.Bld);
            return s;
        }

        // cell, value pairs (the export lists only the cells that are set)
        static void Pairs(int[] src, byte[] dst)
        {
            if (src == null) return;
            for (int k = 0; k + 1 < src.Length; k += 2) if (src[k] >= 0 && src[k] < dst.Length) dst[src[k]] = (byte)src[k + 1];
        }

        public static double LevelY(int level) => level * STEP;
        public int Idx(int i, int j) => j * W + i;
        public bool Inb(int i, int j) => i >= 0 && j >= 0 && i < W && j < H;

        // Two beds within a playable level. Their top and foot meet adjacent cells at exactly
        // the old level endpoints, so building pads and terrain-tool targets keep their heights.
        public static double Terrace121(double phase, double strength)
        {
            double ledge = .39 * SStep(.135, .315, phase) + .61 * SStep(.605, .79, phase);
            return Lerp(phase, ledge, strength);
        }

        public static double ShoreLevel119(double y)
        {
            if (y >= WATER) return y;
            double depth = WATER - y;
            return WATER - depth * (.88 + .56 * depth / (WATER - DEEP_Y));
        }

        // Step U897: the bottom of the sea was laid in steps like the land. Two steps at once stood under the water as a wall, and where it fell away from the camera its edge was a line in the sea. From Glory's
        // island on (ArtRevision 455) a cell under the water lies as deep as the sea around it does, SOUND cells to each side; the shallows at the shore (level 1) and the land stay as they are.
        public const int SOUND = 3; float[] bed; static readonly double[] AROUND = Bell();
        static double[] Bell() { var r = new double[2 * SOUND + 1]; for (int k = -SOUND; k <= SOUND; k++) r[k + SOUND] = Math.Exp(-k * k / (2 * 1.5 * 1.5)); return r; }

        // the bottom anew for the cells i0…i1, j0…j1, after CurY has changed at most SOUND cells from there; true: it lies otherwise than before (LandSurface.Rebuild)
        public bool Sound(int i0, int i1, int j0, int j1)
        {
            if (ArtRevision < 455) return false; bool other = false; if (bed == null) { bed = (float[])CurY.Clone(); other = true; i0 = j0 = 0; i1 = W - 1; j1 = H - 1; } double shallow = LevelY(1);
            for (int j = Math.Max(0, j0); j <= Math.Min(H - 1, j1); j++) for (int i = Math.Max(0, i0); i <= Math.Min(W - 1, i1); i++)
                {
                    int c = j * W + i; double y = CurY[c], under = Math.Min(1, (shallow - y) / STEP);
                    if (under > 0)
                    {
                        double sum = 0, all = 0; for (int v = -SOUND; v <= SOUND; v++) { int row = Clamp(j + v, 0, H - 1) * W; for (int u = -SOUND; u <= SOUND; u++) { double much = AROUND[u + SOUND] * AROUND[v + SOUND]; sum += much * Math.Min(shallow, CurY[row + Clamp(i + u, 0, W - 1)]); all += much; } }
                        y = Lerp(y, sum / all, under);
                    }
                    if (Math.Abs(bed[c] - y) > 1e-4) { bed[c] = (float)y; other = true; }
                }
            return other;
        }

        double SmoothBed121(double x, double z) => Spline(CurY, x, z);
        double Spline(float[] CurY, double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            double fx = x - i, fz = z - j;
            int x0 = Clamp(i - 1, 0, W - 1), x1 = Clamp(i, 0, W - 1), x2 = Clamp(i + 1, 0, W - 1);
            double l = .5 * (1 - fx) * (1 - fx), r = .5 * fx * fx, m = 1 - l - r;
            double t = .5 * (1 - fz) * (1 - fz), b = .5 * fz * fz;
            double Row(int k) { int c = Clamp(k, 0, H - 1) * W; return l * CurY[c + x0] + m * CurY[c + x1] + r * CurY[c + x2]; }
            return t * Row(j - 1) + (1 - t - b) * Row(j) + b * Row(j + 1);
        }

        // Use the same B-spline footprint as the height field when releasing the sculpted startup detail.
        double SmoothChange452(double x, double z)
        {
            int i=(int)Math.Floor(x),j=(int)Math.Floor(z);
            double fx=x-i,fz=z-j;
            double l=.5*(1-fx)*(1-fx),r=.5*fx*fx,t=.5*(1-fz)*(1-fz),b=.5*fz*fz;
            double Change(int ix,int iz) { int c=Clamp(iz,0,H-1)*W+Clamp(ix,0,W-1); return Math.Abs(CurY[c]/STEP-initialLevels[c]); }
            double Row(int iz) => l*Change(i-1,iz)+(1-l-r)*Change(i,iz)+r*Change(i+1,iz);
            return t*Row(j-1)+(1-t-b)*Row(j)+b*Row(j+1);
        }

        public double SampleY(double x, double z) => SampleY(x, z, out _);

        public Pads Pads;                              // step U918: the level ground under the decorations, or null
        public double SampleY(double x, double z, out double layer) { double y = Natural(x, z, out layer); return Pads == null ? y : Pads.Level(x, z, y, ref layer); }

        // function sampleY(x,z,reading): layer is the height in levels used for the contour lines.
        double Natural(double x, double z, out double layer)
        {
            double u = x - .5, v = z - .5;
            int iu = (int)Math.Floor(u), jv = (int)Math.Floor(v);
            double tx = u - iu, tz = v - jv;
            int i0 = Clamp(iu, 0, W - 1), j0 = Clamp(jv, 0, H - 1), i1 = Clamp(iu + 1, 0, W - 1), j1 = Clamp(jv + 1, 0, H - 1);
            double a = CurY[j0 * W + i0], b = CurY[j0 * W + i1], c = CurY[j1 * W + i0], d = CurY[j1 * W + i1];
            double rk = Lerp(Lerp(Rock[j0 * W + i0], Rock[j0 * W + i1], tx), Lerp(Rock[j1 * W + i0], Rock[j1 * W + i1], tx), tz);
            double exposed = ArtRevision >= 445 ? rk * (.025 + .012 * Math.Sin(x * .7 + z * .5)) : rk > .01 ? rk * (.060 + .043 * Math.Sin(x * 2.43 + z * .72) + .028 * Math.Cos(z * 2.14 - x * .79)) : 0;
            double raw = Lerp(Lerp(a, b, tx), Lerp(c, d, tx), tz);
            bool flat = a == b && a == c && a == d;
            if (ArtRevision < 445 && flat && (raw >= WATER + .12 || raw <= DEEP_Y + .005))
            {
                layer = raw / STEP;
                return ShoreLevel119(raw) + exposed;
            }
            // Round the bends of offshore shelves; interpolate back to the editable inland grid.
            double marine = 1 - SStep(WATER - .18, WATER + .12, raw);
            double q = (raw + (marine != 0 ? Clamp(SmoothBed121(x, z) - raw, -.18, .18) * marine * .75 : 0)) / STEP;
            // U445 uses a quadratic B-spline height field before terracing.
            // Its continuous derivatives remove the diamond-shaped creases of bilinear grid cells.
            if (ArtRevision >= 445) q = SmoothBed121(x, z) / STEP;
            double natural = 0;
            if (headlandResidual != null && x>=0 && x<25 && z>=0 && z<29)
            {
                double sx=x*4, sz=z*4; int col=(int)sx, row=(int)sz;
                int off=row*101+col;
                double residual=Lerp(Lerp(headlandResidual[off],headlandResidual[off+1],sx-col),
                    Lerp(headlandResidual[off+101],headlandResidual[off+102],sx-col),sz-row);
                // Editing progressively releases the original natural contour around a stroke.
                double changed=Lerp(Lerp(Math.Abs(a/STEP-initialLevels[j0*W+i0]),Math.Abs(b/STEP-initialLevels[j0*W+i1]),tx),
                    Lerp(Math.Abs(c/STEP-initialLevels[j1*W+i0]),Math.Abs(d/STEP-initialLevels[j1*W+i1]),tx),tz);
                if (ArtRevision >= 452) changed=SmoothChange452(x,z);
                double border = ArtRevision >= 452 ? (1-SStep(23,25,x))*(1-SStep(27,29,z)) : 1;
                natural=residual*(1-SStep(.02,.65,changed))*border; q+=natural;
            }
            if (bed != null && q * STEP < .9) q = Lerp(Math.Min(Spline(bed, x, z) / STEP + natural, Math.Max(1, q)), q, SStep(.33, .9, q * STEP));      // step U897; the line of the shore (WATER = .93) stays where it is
            double whole = Math.Floor(q), f = q - whole;
            double variation = (ArtRevision >= 445 ? .012 : .045) * Math.Sin(x * .48 + z * .27) + .024 * Math.Sin(z * .76 - x * .22);
            if (ArtRevision >= 452) variation=0; // Continuous slope at whole-layer boundaries.
            double phase = f + 4 * f * (1 - f) * variation;
            layer = whole + phase;
            double grade = Math.Max(Math.Max(a, b), Math.Max(c, d)) - Math.Min(Math.Min(a, b), Math.Min(c, d));
            if (ArtRevision >= 445)
            {
                double shelf = ArtRevision >= 448 ? SStep(.38,.62,phase) : ArtRevision >= 447 ? SStep(.33, .67, phase) : SStep(.24, .76, phase);
                if (ArtRevision >= 451 && x < 26 && z < 30)
                {
                    // A terrace face needs several terrain samples across its bevel.
                    // Keep the landing flat and ease back to the original profile along the border.
                    double headland = (1-SStep(23,26,x)) * (1-SStep(27,30,z));
                    double halfWidth = .21 + .10 * SStep(.6,1.8,grade);
                    shelf = Lerp(shelf, SStep(.5-halfWidth,.5+halfWidth,phase), headland);
                }
                if (ArtRevision >= 452)
                {
                    // A shared bevel on all islands, widened on taller cuts to avoid single-triangle cliffs.
                    double halfWidth = .21 + .10 * SStep(.6, 1.8, grade);
                    shelf = SStep(.5 - halfWidth, .5 + halfWidth, phase);
                }
                double profile = Lerp(phase, shelf, .94 - marine * .42 - (bed != null ? .40 * (1 - SStep(-.6, .9, q)) : 0));
                return ShoreLevel119((whole + profile) * STEP) + exposed;
            }
            return ShoreLevel119((whole + Terrace121(phase, .97 - .13 * SStep(1.2, 2.85, grade) - .47 * marine)) * STEP) + exposed;
        }

        // standY(x, z): on a bridge, its deck (bridgeLvl × STEP + .09) when that is above the ground
        public double StandY(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (Inb(i, j) && BridgeAt[Idx(i, j)] != 0) return Math.Max(SampleY(x, z), BridgeLvl[Idx(i, j)] * STEP + .09);
            return SampleY(x, z);
        }

        // Step U1107: on Glory's island the coast is smooth, and here and there the corner of a cell of land lies under the sea as it is drawn: people talked, chopped wood and caught tadpoles there up to the
        // waist in the water. Drowned: the ground of a place is more than a hand under the water. Brink: how far one who faces the water (a) from x, z can go, s at the most, with the feet no deeper than deep.
        public const double WADE = .08;
        public bool Drowned(double x, double z) => ArtRevision >= 455 && Coast((int)Math.Floor(x), (int)Math.Floor(z)) && StandY(x, z) < WATER - WADE;
        // step U1165: is there water in the cell or beside it? Asked first, for the height of a point takes long
        bool Coast(int i, int j)
        {
            if (i < 1 || j < 1 || i >= W - 1 || j >= H - 1) return true;
            for (int c = (j - 1) * W + i - 1, n = 0; n < 3; n++, c += W) if (Heights[c] < 2 || Heights[c + 1] < 2 || Heights[c + 2] < 2) return true;
            return false;
        }
        public bool Drowned(int c) => Drowned(c % W + .5, c / W + .5) || Planked(c);
        // step U1174: the cells under the neighbours' quay and its huts, which are on no list of the map (Earthworks.VillageCell); null, as on the page: nobody asks. Fish soup was cooked under the boards, a boat stood through them
        public Func<int, bool> Planks; public bool Planked(int c) => Planks != null && Planks(c);
        // step U1165: nobody gets wet on the straight way from x0, z0 to x1, z1 (in the page nobody asks)
        public bool DryWay(double x0, double z0, double x1, double z1)
        {
            if (ArtRevision < 455) return true; int n = 1 + (int)(Math.Sqrt((x1 - x0) * (x1 - x0) + (z1 - z0) * (z1 - z0)) / .15); for (int k = 1; k <= n; k++) if (Drowned(x0 + (x1 - x0) * k / n, z0 + (z1 - z0) * k / n)) return false; return true;
        }
        public double Brink(double x, double z, double a, double s, double deep = WADE)
        {
            if (ArtRevision < 455) return s; double sa = Math.Sin(a), ca = Math.Cos(a); for (double e = s; e > s - .8; e -= .04) if (StandY(x + sa * e, z + ca * e) >= WATER - deep) return e; return s;
        }

        // Step U760: the height of the ground under a point of the picture. The drawn ground is moved sideways by up to a quarter of a cell (TerraMath.Wdx, Wdz); the scenes of the southern lands and a
        // few others keep the places of their animals as they are drawn and asked for the height the ground has beside them, so that in the page they hang over slopes, sink into them or walk on the
        // water. Underfoot is StandY and Below is SampleY there; before Glory's island (ArtRevision 455) both stay as in the page.
        public double Underfoot(double x, double z) { if (ArtRevision >= 455) TerraMath.Unwarp(x, z, out x, out z); return StandY(x, z); }
        public double Below(double x, double z) { if (ArtRevision >= 455) TerraMath.Unwarp(x, z, out x, out z); return SampleY(x, z); }

        // Step U770: the top of the tree in cell c, whose size is sc (how grown it is included), and the height of a perch on its crown at x, z: up above the leaves there. The page has every tree 1.31
        // high, and y at that perch; the game asks the crowns that it draws (Core/Canopy).
        public Boles Boles;                            // step U1009: the trunks as they are drawn; null without the scene
        public Canopy Canopy;

        // Step U917: the height of the feet at a point of the map: StandY, and on a bed of flowers its earth (Core/Kerbs); without the scene nothing is higher than the ground
        public Kerbs Kerbs;
        public double Tread(double x, double z) => StandY(x, z) + Kerb(x, z);
        public bool Burns(int c) => Kerbs != null && c == Kerbs.Fire || Lava != null && Lava.Key(c) != 0;
        public BrookBed.Wets Lava;                     // step U972: where the lava of the volcano lies (Core/Volcano, Core/FieryBrook): nothing grows there and nobody goes there; null without it

        // Step U970: what grows beside a building leaves room for its walls (Core/Elbowroom)
        public bool Roomy;
        public double StandX(int i, int j, double chance) => Roomy ? i + .5 + Elbowroom.X(this, i, j, (chance - .5) * .36) : i + .5 + (chance - .5) * .36;      // where a tree, a bush or a stone stands in its cell
        public double StandZ(int i, int j, double chance) => Roomy ? j + .5 + Elbowroom.Z(this, i, j, (chance - .5) * .36) : j + .5 + (chance - .5) * .36;
        public Undergrowth Under;                      // step U956: the plants of the jungle and the sands; without the scene there are none
        public bool[] Garden;                          // step U970: the cells under the stones, bushes and trees of the headland garden, which are on no list of the map (Wayfinder.Solid); null without the scene
        public bool[] Yards;                           // step U987: the cells under the things in the neighbours' yards (Core/Homesteads); null before the garden is laid out
        public bool Yard(int c) => Yards != null && Yards[c];
        // such a cell or one beside it
        public bool ByYard(int c)
        {
            if (Yards == null) return false; int i = c % W, j = c / W;
            for (int b = Math.Max(0, j - 1); b <= Math.Min(H - 1, j + 1); b++) for (int a = Math.Max(0, i - 1); a <= Math.Min(W - 1, i + 1); a++) if (Yards[b * W + a]) return true;
            return false;
        }
        public bool Thorny(int c) => Yard(c) || Under != null && Under.Thorny(c) || Garden != null && Garden[c] || Lava != null && Lava.Key(c) != 0;      // nobody goes in there
        public bool Planted(int c) => Kerbs != null && (Obj[c] == Core.Kerbs.BED || c == Kerbs.Fire) || Thorny(c);      // a place nobody stands on for pleasure
        public int Tries(int page) => Kerbs != null ? page + Core.Kerbs.MORE : page;                // how often an animal looks for a place: so much oftener than on the page it is choosy
        public double Kerb(double x, double z) { double up = Kerbs != null ? Kerbs.Up(x, z) : 0; return Scree != null ? Math.Max(up, Scree.Up(x, z)) : up; }
        public Scree Scree;                            // step U970: the large stones, for whoever goes over them; null without the scene
        public readonly HashSet<int> Small = new HashSet<int>();       // the cells before the old places of the archipelago (step U841)
        public double Young(int c) => ArtRevision >= 455 && Obj[c] != Flora.T_ORCHARD ? Small.Contains(c) ? Monuments.SAPLING : Monuments.Young(c % W, c / W) : 1;      // the trees before a monument are smaller (step U790)
        public double Treetop(int c, double sc) { if (Canopy != null) { double y = Canopy.Top(c, sc); if (!double.IsNaN(y)) { int i = c % W, j = c / W; double x = StandX(i, j, TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5)), z = StandZ(i, j, TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1)); return Canopy.Highest(c, x + TerraMath.Wdx(x, z), z + TerraMath.Wdz(x, z), y) - .02 * sc; } } return CurY[c] + 1.31 * sc; }
        public double Perch(int c, double sc, double x, double z, double up, double y) { if (Canopy == null) return y; double h = Canopy.Over(c, sc, x, z); return double.IsNaN(h) ? y : Canopy.Highest(c, x, z, h) + up; }

        // a conifer, whose boughs hide the trunk: no place for a nest box, a hollow or a woodpecker (in the page every trunk is bare)
        public bool Needles(int c) { if (Canopy == null) return false; string kind = Flora.TreeZone(c, W, ArtRevision); return kind == "fir" || kind == "rock" || kind == "snow"; }

        // Where the drawn ground of a cell should go (setTarget in the prototype); the rules keep using Heights.
        public void SetTarget(int c, int level) => TgtY[c] = (float)LevelY(level);

        // Change one cell's level; the drawn height then eases toward it (see LandSurface.Step).
        public void SetLevel(int c, int level)
        {
            level = Clamp(level, MINL, MAXL);
            Heights[c] = level;
            TgtY[c] = (float)LevelY(level);
        }
    }
}
