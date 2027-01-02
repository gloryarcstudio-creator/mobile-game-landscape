// What the prototype's resident scenes share (step U556): one free resident is called to a cell near the view, does something there and is
// let go. A scene keeps its state in St ("off" while it waits), its clock in U of Dur, its resident in F; it moves the resident itself and
// gives its props as Parts, three.js matrices (16 numbers, column by column, prototype coordinates) by mesh name, which HenView draws all
// alike. LandView wires the hooks of every scene in one place. The scenes of steps U552–U555 came before this and stand on their own.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public abstract class ResidentScene
    {
        // one instanced mesh: N of M drawn; Unlit: a plain colour (0xRRGGBB) at Alpha, −1: the mesh's own colours, lit
        public sealed class Part
        {
            public string Mesh; public double[][] M; public int N, Unlit = -1; public double Alpha = 1; public bool Shadow; public bool Sandy, Wet;      /* step U1285: of wet sand (Shaders/Sand); water or foam (Shaders/Moat) */
            public void Add(double[] m) { if (N < M.Length) M[N++] = m; }
            double[][] own;                            // matrices of its own, written again each frame: for a part with many things (step U669)
            public double[] Next() { own ??= new double[M.Length + 1][]; int k = N; var m = own[k] ??= new double[16]; if (k < M.Length) M[N++] = m; return m; }
            // step U937: one more, the product of these, in such a matrix of its own: Add(M4.Mul(…)) left a new one behind for every thing in every frame
            public void Put(in M4.Turn a, in M4.Turn b) { if (N < M.Length) M4.Into(Next(), a, b); }
            public void Put(in M4.Turn a, in M4.Turn b, in M4.Turn c) { if (N < M.Length) M4.Into(Next(), a, b, c); }
            public void Put(in M4.Turn a, in M4.Turn b, in M4.Turn c, in M4.Turn d) { if (N < M.Length) M4.Into(Next(), a, b, c, d); }
            public void Put(in M4.Turn a, in M4.Turn b, in M4.Turn c, in M4.Turn d, in M4.Turn e) { if (N < M.Length) M4.Into(Next(), a, b, c, d, e); }
            public void Put(in M4.Turn a, in M4.Turn b, in M4.Turn c, in M4.Turn d, in M4.Turn e, in M4.Turn f) { if (N < M.Length) M4.Into(Next(), a, b, c, d, e, f); }
            public double[] Next2(double[] colour) { if (N < M.Length) Tint[N] = colour; return Next(); }      // step U1268: such a matrix of its own, in this colour
            public Part In(double[] colour) { if (N < M.Length) Tint[N] = colour; return this; }      // the colour of the next one
            public double[] Clear;                     // a picture in its own colours over all that is there, each one so clear, 0..1 (step U582; null: none)
            public void Show(double[] m, double a) { if (N < M.Length) { Clear[N] = a; M[N++] = m; } }
            public bool Sheet;                         // a flat sheet seen from both sides, each in its own colour, without light (step U566)
            public double[][] Tint;                    // each one's own linear colour over the white mesh (step U562; null: none)
            public void Add(double[] m, double[] c) { if (N < M.Length) { Tint[N] = c; M[N++] = m; } }
            public void Set(int k, double[] m) { M[k] = m; if (N < k + 1) N = k + 1; }   // the k-th; those before it stay as they were
        }
        public readonly List<Part> Parts = new List<Part>();
        protected Part NewPart(string mesh, int max, bool shadow, int unlit = -1, double alpha = 1)
        {
            var p = new Part { Mesh = mesh, M = new double[max][], Shadow = shadow, Unlit = unlit, Alpha = alpha }; Parts.Add(p); return p;
        }
        // a part with a colour for each instance; alpha under 1: drawn see-through, without light
        protected Part NewTinted(string mesh, int max, bool shadow, double alpha = 1) { var p = NewPart(mesh, max, shadow, -1, alpha); p.Tint = new double[max][]; return p; }
        // one of something, for what several scenes draw alike (step U1261: Core/Shiprig)
        internal Part Extra(string mesh, bool shadow, bool tinted = false, int unlit = -1) => tinted ? NewTinted(mesh, 1, shadow) : NewPart(mesh, 1, shadow, unlit);
        protected Part NewPicture(string mesh, int max) { var p = NewPart(mesh, max, false); p.Clear = new double[max]; return p; }
        protected Part NewSheet(string mesh, int max) { var p = NewTinted(mesh, max, false); p.Sheet = true; return p; }
        // a soft glow (glowTex, added to what is behind): facing the camera, Size as the three.js point's; or flat on the water, Wide by Long,
        // turned Ry (step U565). Far, Power: it lights what stands round it, too (step U792, Core/Lamplight), or with Far 0 only the water shows it; Walks: somebody carries it; Own: its path on the sea has its colour (step U935)
        public sealed class Light { public int Colour; public bool Flat, On; public double X, Y, Z, Size, Ry, Wide, Long, Alpha; public double Far, Power; public bool Walks, Own; public double Nx, Nz; public bool Meant; }      // Meant (step U1263): of all that are carried about this one lights what the player is looking at
        public readonly List<Light> Lights = new List<Light>();
        protected Light NewLight(int colour, bool flat) { var l = new Light { Colour = colour, Flat = flat }; Lights.Add(l); return l; }
        // many soft lights at once (step U627), added to what is behind: each x, y, z and its linear colour, times Alpha; Size as the three.js points', or
        // so many of the prototype's pixels at any distance
        public sealed class Points
        {
            public double[][] P; public int N; public double Size, Alpha = 1; public bool Pixels, Off, Close;      // Off: a view draws something else in their place (step U919); Close: they are seen right before the lens too, where other glows fade (step U969)
            public void Add(double x, double y, double z, double r, double g, double b, double scale = 1) { if (N >= P.Length) return; var p = P[N++] ??= new double[7]; p[0] = x; p[1] = y; p[2] = z; p[3] = r; p[4] = g; p[5] = b; p[6] = scale; }      // scale: so much of Size
        }
        public readonly List<Points> Clouds = new List<Points>();
        protected Points NewPoints(int max, double size) { var p = new Points { P = new double[max][], Size = size }; Clouds.Add(p); return p; }
        protected void Hide() { foreach (var p in Parts) p.N = 0; }

        // the game's hooks
        public Func<double> Rand;                      // Math.random
        public Func<double> Phase;                     // how far the summer is, 0..1 (null: .5); the game keeps the summer all year
        public Func<double> Eve, WetK, WindS;          // eve; weather.k in rain or a storm, else 0; wind.s
        public Func<double> WindA = () => 0;           // wind.a (step U561)
        public Func<double> WaterY = () => LandShape.WATER;      // water.position.y (step U565)
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 35, CamPX = () => 0, CamPZ = () => 30;
        public Func<double> CamPY = () => 24;          // camera.position.y (step U649)
        public Func<double, double, double, double[]> Project;   // a point to the screen
        public Func<double[]> CamQ = () => new double[] { 0, 0, 0, 1 };   // camera.quaternion x, y, z, w, as three.js has it (step U566)
        public Func<int, bool> Busy;                   // a cell another scene or the building being placed holds (null: none)
        public Func<double, double, double, int> KidsNear;       // children within a distance of a point (null: none)
        public Func<int, int> KidAt;                   // children on a cell or on the way to it (step U578; null: none)
        public Func<double, double, double, int> DogsNear;       // dogs, likewise (step U558)
        public Func<double, double, bool> BankTaken;   // the otter, the raccoon or the swimming dog near a point (step U565; null: none)
        public Func<double, double, double, bool> SceneNear;     // another scene at work within a distance (step U559)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public bool Reduced;                           // reducedMotion
        // the page's tone(from, seconds, loudness, wave, to, delay) and scyNoise(from, to, seconds, loudness, q) (step U629; null: silence)
        public Action<double, double, double, string, double, double> Tone;
        public Action<double, double, double, double, double> Rustle; public Action<Sound.Feel> Pressed;      // Pressed (step U1282): what the player's own finger feels of it
        protected void Press(Sound.Feel f) => Pressed?.Invoke(f);
        protected void Beep(double f, double dur, double vol, string wave, double to = 0, double delay = 0) => Tone?.Invoke(f, dur, vol, wave, to, delay);
        protected void Hiss(double f, double to, double dur, double vol, double q = 3) => Rustle?.Invoke(f, to, dur, vol, q);
        // a clod of earth, a chip of wood (step U664): x, y, z, its speed, how long it flies, its size and colour (Core/Clods)
        public Action<double, double, double, double, double, double, double, double, int> Clod;
        const int SOIL = 0x6b4a30;
        // soilPuff and vkPuff: n clods of earth from a point; each pair: at least, and up to so much more
        protected void Soil(double x, double y, double z, int n, double sp, double spMore, double up, double upMore, double life, double lifeMore, double size, double sizeMore)
        {
            for (int q = 0; q < n; q++)
            {
                double a = Rand() * 6.28, v = sp + Rand() * spMore, vy = up + Rand() * upMore, l = life + Rand() * lifeMore, s = size + Rand() * sizeMore; Clod?.Invoke(x, y, z, Math.Cos(a) * v, vy, Math.Sin(a) * v, l, s, SOIL);
            }
        }
        protected bool Due(double at, double dt) => U > at - 1e-9 && U - dt <= at - 1e-9;   // the stage's clock has just come to a time

        // the scene
        public string St = "off", Why = "";
        public double Cool, U, Dur = 1, W, Sx, Sz, X, Z, Gy;     // Sx, Sz: where the resident arrived; X, Z, Gy: the site and its ground
        public int C = -1, K;
        public bool Arr, Said;
        public Folk.Person F;

        protected readonly LandShape land; protected readonly Lands lands; protected readonly Construction sites; protected readonly Folk folk;
        protected ResidentScene(LandShape land, Lands lands, Construction sites, Folk folk, int seed)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        protected abstract string Hook { get; }        // f.next while walking there
        public abstract void Update(double dt, double t);

        protected static double SStep(double a, double b, double v) { double k = Math.Max(0, Math.Min(1, (v - a) / (b - a))); return k * k * (3 - 2 * k); }
        protected static double Hyp(double a, double b) => TerraMath.JsHypot(a, b);
        protected static double Wrap(double d) => Math.Atan2(Math.Sin(d), Math.Cos(d));
        protected bool NearCam(int c) => Hyp(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;
        protected int CellAt(double x, double z) => Guide.CellAt(land, x, z);
        protected double EveNow => Eve != null ? Eve() : 0;
        protected double Wet => WetK != null ? WetK() : 0;
        protected double Wind => WindS != null ? WindS() : 0;
        protected double Summer => Phase != null ? Phase() : .5;
        protected bool Held(int c) => Busy != null && Busy(c) || land.Taken(c);
        protected void Next(string st, double dur) { St = st; U = 0; Dur = dur; }
        protected void Tell(string chron, string say) { if (ChronOnce == null || ChronOnce(chron)) Say(say); }
        protected void Say(string say) => Toast?.Invoke(say, 3.2f);

        // nbU: from the view toward the camera
        protected double[] ToCam()
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = Hyp(dx, dz); if (l == 0) l = 1;
            return new[] { dx / l, dz / l };
        }

        // step U1227: the cell by a building from which one gets straight to a point beside it (from its origin): as high as it, not through the house nor another one; a flower bed is only better than nothing. step 1 (step U1249): in a crowded village also one a step higher or lower, or with somebody's plants on it, where there is no other. −1: none
        protected int Spot(Building b, double x, double z, int step = 0)
        {
            int best = -1, high = land.Heights[land.Idx(b.I, b.J)]; double least = 1e9; for (int dj = -2; dj < 4; dj++) for (int di = -2; di < 4; di++)
            {
                int i = b.I + di, j = b.J + dj; if (!land.Inb(i, j) || di >= 0 && di < 2 && dj >= 0 && dj < 2) continue; int c = land.Idx(i, j), o = land.Obj[c]; if (land.Bld[c] != 0 || o != 0 && o < 10 || Math.Abs(land.Heights[c] - high) > step || lands.Hidden(c) || (step > 0 ? land.Taken(c) : Held(c)) || sites.WaterAt(c) || !folk.Walkable(c)) continue;
                double cx = di - .5, cz = dj - .5, l = Hyp(cx - x, cz - z), cost = l + (o != 0 ? 1.5 : 0) + 1.2 * Math.Abs(land.Heights[c] - high) + (step > 0 && Held(c) ? 2.5 : 0); if (cost >= least) continue; bool open = true;
                for (double t = 0; open && t < 1; t += .1 / Math.Max(.1, l)) { double u = cx + (x - cx) * t, w = cz + (z - cz) * t; int q = land.Idx(b.I + 1 + (int)Math.Floor(u), b.J + 1 + (int)Math.Floor(w)); bool own = u >= -1 && u < 1 && w >= -1 && w < 1; open = own ? Math.Max(Math.Abs(u), Math.Abs(w)) > .70 : land.Bld[q] == 0 && Math.Abs(land.Heights[q] - high) <= step; }
                if (open) { least = cost; best = c; }
            }
            return best;
        }
        // plCell: open dry ground
        protected bool PlCell(int c) => land.Heights[c] >= 2 && land.Bld[c] == 0 && land.Obj[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0 && land.StairCell[c] == 0
            && land.BridgeAt[c] == 0 && !sites.WaterAt(c) && !lands.Hidden(c) && !Held(c) && (!Grassy || land.Green(c)) && !land.Drowned(c);
        protected virtual bool Grassy => false;        // step U682: the scene needs grass (LandShape.Green), not any open ground

        // knCell: free ground at height h, a path too
        protected bool Yard(int c, int h) => land.Heights[c] == h && land.Obj[c] == 0 && land.Bld[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !sites.WaterAt(c) && !lands.Hidden(c) && !Held(c) && !land.Drowned(c);

        // hpCell: free land off the shore, its four neighbours on the map, as high, without a building or water; no child on any (step U578)
        protected bool Lawn(int c)
        {
            if (land.Heights[c] < 2 || land.Obj[c] != 0 || land.Bld[c] != 0 || land.StairCell[c] != 0 || land.BridgeAt[c] != 0 || land.Rock[c] != 0 || Held(c) || lands.Hidden(c) || folk.IsShore(c) || KidAt != null && KidAt(c) > 0) return false;
            foreach (var d in DIRS)
            {
                int i = c % land.W + d[0], j = c / land.W + d[1]; if (!land.Inb(i, j)) return false;
                int n = land.Idx(i, j); if (land.Bld[n] != 0 || sites.WaterAt(n) || land.Heights[n] != land.Heights[c] || KidAt != null && KidAt(n) > 0) return false;
            }
            return !land.Drowned(c);
        }

        // wsBank: free land by the water, less than .5 above it (step U565)
        protected bool Bank(int c) => land.Obj[c] == 0 && land.Bld[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c) && !Held(c) && folk.IsShore(c)
            && land.StandY(c % land.W + .5, c / land.W + .5) - WaterY() < .5 && !land.Drowned(c);
        protected static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };

        // vkSeen: nothing tall between the cell and the camera
        protected bool Seen(int c, double ux, double uz)
        {
            int i = c % land.W, j = c / land.W;
            for (double st = .7; st <= 3.2; st += .5) { int q = CellAt(i + .5 + ux * st, j + .5 + uz * st); if (land.Bld[q] != 0 || land.Obj[q] == Flora.T_TREE) return false; }
            return true;
        }

        // gagSeen: nothing tall within 5 of a point toward the camera
        protected bool InSight(double x, double z, double ux, double uz, double far = 5.01)
        {
            for (double st = .5; st <= far; st += .5) { int q = CellAt(x + ux * st, z + uz * st); if (q < 0) continue; int o = land.Obj[q]; if (land.Bld[q] != 0 || o == Flora.T_TREE || Array.IndexOf(TALL, o) >= 0) return false; }
            return true;
        }
        // entLand: free dry land within .35 of y0
        protected bool Dry(double x, double z, double y0)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            return land.Heights[c] >= 2 && !sites.WaterAt(c) && land.Bld[c] == 0 && land.Rock[c] == 0 && land.Obj[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c)
                && Math.Abs(land.StandY(x, z) - y0) < .35 && !land.Drowned(x, z) && !land.Planked(c);
        }

        // open dry land, a path too, level with y0
        protected bool Level(double x, double z, double y0, double tol = .05)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return false;
            int q = land.Idx(i, j);
            return land.Heights[q] >= 2 && !sites.WaterAt(q) && land.Bld[q] == 0 && land.Obj[q] == 0 && land.Rock[q] == 0 && land.StairCell[q] == 0 && land.BridgeAt[q] == 0 && !lands.Hidden(q)
                && Math.Abs(land.StandY(x, z) - y0) <= tol && !land.Drowned(x, z) && !land.Planked(q);
        }

        // open dry grass level with y0
        protected bool Open(double x, double z, double y0)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return false;
            return PlCell(land.Idx(i, j)) && Math.Abs(land.StandY(x, z) - y0) <= .05;
        }

        // what stands toward the camera: false right before the cell, else +8 a building, +4 an object
        protected bool Before(double cx, double cz, double[] u, ref double k)
        {
            bool open = true;
            for (double st = .7; st <= 3.2; st += .5)
            {
                int q = CellAt(cx + u[0] * st, cz + u[1] * st);
                if (land.Bld[q] != 0 && st < 2.8 || land.Obj[q] == Flora.T_TREE && st < 1.8) open = false; else if (land.Bld[q] != 0) k += 8; else if (land.Obj[q] != 0) k += 4;
            }
            return open;
        }
        // k and what stands toward the camera: +8 a building, +4 an object
        protected double Toward(double cx, double cz, double[] u, double k)
        {
            for (double st = .7; st <= 3.2; st += .5) { int q = CellAt(cx + u[0] * st, cz + u[1] * st); if (land.Bld[q] != 0) k += 8; else if (land.Obj[q] != 0) k += 4; }
            return k;
        }

        // How far from a house's walls "by the house" goes: 1, its ring, as on the page. The game's land goes in steps, and once a village stands hardly a
        // cell of a ring is level; so there the scenes look further (step U670), the ring first.
        public int HomeReach = 1;
        protected bool ByHouse(int c, Building b) { int o = FromHouse(c, b); return o == 0 ? sites.InRing(c, b) : o > 0 && o < HomeReach; }
        // 0 in the ring of a house of two by two cells, 1 in the next … −1 in the house
        protected int FromHouse(int c, Building b) { int i = c % land.W, j = c / land.W; return Math.Max(Math.Max(b.I - i, i - b.I - 1), Math.Max(b.J - j, j - b.J - 1)) - 1; }

        // the free open cells of the rings round the finished houses within `reach` of the view and on screen, in order, not before a door, not
        // within 3.2 of a hall (step U582)
        protected List<int> RingCells(bool any, double reach)
        {
            var L = new List<int>(); double tx = CamX(), tz = CamZ(); var halls = sites.List.FindAll(b => (b.T == "hall" || b.T == "nhall") && b.Done);
            foreach (var b in sites.List)
            {
                if (b.T != "house" || !b.Done || b.Ruin || lands.Hidden(land.Idx(b.I, b.J)) || !(Hyp(b.I + 1 - tx, b.J + 1 - tz) < reach)) continue;
                if (!any && !OnView(b.I + 1, land.StandY(b.I + 1, b.J + 1), b.J + 1, .85, .85)) continue;
                for (int j = b.J - HomeReach; j <= b.J + 1 + HomeReach; j++)
                    for (int i = b.I - HomeReach; i <= b.I + 1 + HomeReach; i++)
                    {
                        if (!land.Inb(i, j)) continue;
                        int c = land.Idx(i, j); if (!ByHouse(c, b) || j == b.J + 2 && (i == b.I || i == b.I + 1) || !PlCell(c) || L.Contains(c)) continue;
                        double cx = i + .5, cz = j + .5; if (halls.Exists(h => { int g = Construction.Big(h.T) ? 2 : 1; return Hyp(cx - h.I - g, cz - h.J - g) < 3.2; })) continue;
                        L.Add(c);
                    }
            }
            return L;
        }

        // the frame most scenes use: a point lx across, lz toward the camera when Ry is the way to it
        public double Ry;
        protected double[] Pt(double lx, double lz) { double s = Math.Sin(Ry), c = Math.Cos(Ry); return new[] { X + lx * c + lz * s, Z - lx * s + lz * c }; }
        protected static double[] Wl(double x, double z) => new[] { x + TerraMath.Wdx(x, z), z + TerraMath.Wdz(x, z) };
        // a prop at a local point, ly over the site's ground, turned Ry + r about y
        protected double[] Put(double lx, double ly, double lz, double r, double sc)
        {
            var w = Pt(lx, lz); var q = Wl(w[0], w[1]); return M4.Xyz(q[0], Gy + ly, q[1], 0, Ry + r, 0, Math.Max(.001, sc));
        }

        // the resident's own frame, as three.js draws it: moving (walking there, or let go) or where the scene has put it
        protected double[] Body(Folk.Person f, bool walks)
        {
            double x, y, z; if (walks) Folk.Drawn(f, out x, out y, out z); else { x = f.X + (f.Set ? f.SetX : TerraMath.Wdx(f.X, f.Z)); y = land.StandY(f.X, f.Z) + f.SitY; z = f.Z + (f.Set ? f.SetZ : TerraMath.Wdz(f.X, f.Z)); }
            return M4.Yxz(x, y, z, f.RotX, f.Rot, f.RotZ);
        }
        // a point (x, y, z) of a frame
        protected static double[] At(double[] m, double x, double y, double z) =>
            new[] { m[0] * x + m[4] * y + m[8] * z + m[12], m[1] * x + m[5] * y + m[9] * z + m[13], m[2] * x + m[6] * y + m[10] * z + m[14] };
        protected static double[] Lerp(double[] a, double[] b, double k) => new[] { a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k };
        protected static double Turn(double a, double b, double k) => a + Wrap(b - a) * k;
        protected double[] Ground(double[] p) => new[] { p[0] + TerraMath.Wdx(p[0], p[1]), land.StandY(p[0], p[1]), p[1] + TerraMath.Wdz(p[0], p[1]) };

        protected bool OnView(double x, double y, double z, double mx, double my)
        {
            if (Project == null) return true;
            var v = Project(x + TerraMath.Wdx(x, z), y, z + TerraMath.Wdz(x, z));
            return !(v[2] >= 1 || Math.Abs(v[0]) > mx || Math.Abs(v[1]) > my);
        }

        // trunkAt: a tree's trunk x, z and its size (step U558)
        protected double[] TrunkAt(int c)
        {
            int i = c % land.W, j = c / land.W; double g = folk.GrowS[c] != 0 ? folk.GrowS[c] : 1;
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
            return new[] { land.StandX(i, j, r1), land.StandZ(i, j, r2), (.85 + r3 * .4) * g };
        }
        // sqTrees: the grown trees out of the fog in the square round ci, cj
        protected List<int> GrownTrees(int ci, int cj, int R)
        {
            var L = new List<int>();
            for (int j = cj - R; j <= cj + R; j++)
                for (int i = ci - R; i <= ci + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j); if (land.Obj[c] == Flora.T_TREE && (folk.GrowS[c] != 0 ? folk.GrowS[c] : 1) > .85 && !lands.Hidden(c)) L.Add(c);
                }
            return L;
        }

        protected int Crowd(double x, double z, double r) { int n = 0; foreach (var f in folk.People) if (Hyp(f.X - x, f.Z - z) < r) n++; return n; }

        // crpClear: nothing tall within 4 on the camera's side (step U562)
        protected bool Clear(double x, double z)
        {
            var u = ToCam(); int i0 = (int)Math.Floor(x), j0 = (int)Math.Floor(z);
            for (int j = j0 - 4; j <= j0 + 4; j++)
                for (int i = i0 - 4; i <= i0 + 4; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j), o = land.Obj[c]; if (land.Bld[c] == 0 && o != Flora.T_TREE && Array.IndexOf(TALL, o) < 0) continue;
                    double ex = i + .5 - x, ez = j + .5 - z, d = Hyp(ex, ez); if (d > 4.2 || d < .01) continue;
                    if ((ex * u[0] + ez * u[1]) / d > .35) return false;
                }
            return true;
        }
        protected static readonly int[] TALL = { Flora.T_BOULDER, Flora.T_ORCHARD, Flora.T_FRUIT, Flora.T_ARCH };

        // stable, as JS sort
        protected static void Sort<T>(List<T> L, Func<T, T, double> cmp)
        {
            for (int a = 1; a < L.Count; a++) { var v = L[a]; int p = a - 1; while (p >= 0 && cmp(L[p], v) > 0) { L[p + 1] = L[p]; p--; } L[p + 1] = v; }
        }

        // whether a resident can walk to the cell of a point: those on another piece of land are not asked at all (step U676; Folk.Zones, off as on the page:
        // there the nearest was asked and the scene did not come about)
        protected bool Comes(Folk.Person f, double x, double z, bool look = true) { int c = CellAt(x, z); return (c < 0 || !folk.CutOff(folk.CellOf(f), c)) && (!look || InView(x, z)); }

        // Step U683: whether the camera sees someone at a place, so high above the ground (Core/ViewLine.cs); null, as on the page: not asked
        public Func<double, double, double, bool> Shown; public Func<double> Clock;
        protected virtual double Eyes => .3;
        const double PATIENCE = 300;                   // after so long in vain a hidden place will do: some scenes have only one, and the view can be turned
        double askedAt = -1, askedX, askedZ, blind, refused = -1e9; bool shown;
        protected bool InView(double x, double z)
        {
            if (Shown == null) return true;
            double now = Clock != null ? Clock() : 0;
            if (now != askedAt || x != askedX || z != askedZ) { askedAt = now; askedX = x; askedZ = z; shown = Shown(x, z, Eyes); }
            if (shown) return true;
            if (now - refused > PATIENCE) blind = now; refused = now;
            return now - blind > PATIENCE;
        }
        protected bool Hid(int c) => Shown != null && !Shown(c % land.W + .5, c / land.W + .5, Eyes);
        // of the places in their order the first so many that the camera sees come before the hidden ones
        protected void SeenFirst<T>(List<T> L, int most, Func<T, int> cell)
        {
            if (Shown == null) return;
            for (int k = 0, found = 0; k < L.Count && k < 60 && found < most; k++)
            {
                if (Hid(cell(L[k]))) continue;
                if (k > found) { var v = L[k]; L.RemoveAt(k); L.Insert(found, v); }
                found++;
            }
        }
        // the free resident nearest to a point (within 25), the first of equals as the stable sort gives; null: none
        protected Folk.Person Nearest(double x, double z, double within = 25, bool look = true)
        {
            Folk.Person w = null; double least = 0;
            foreach (var f in folk.People) { double d = Hyp(f.X - x, f.Z - z); if (d < within && (w == null || d - least < 0) && Comes(f, x, z, look) && folk.SceneFree(f)) { w = f; least = d; } }
            return w;
        }
        // step U1249: the player waits for somebody: when nobody has time, whoever can leave their work for a while
        // (goal: the cell to which there must be a way: in a big settlement whoever is nearest may stand behind a cliff, step U1250)
        protected Folk.Person Summon(double x, double z, double within, int goal)
        {
            const int MOST = 120, TRIES = 8; bool Gets(Folk.Person f) => folk.CellOf(f) == goal || folk.PathTo(folk.CellOf(f), goal, MOST) != null; for (int round = 0; round < 2; round++)
            {
                var near = new List<(double d, Folk.Person f)>(); foreach (var f in folk.People) { double d = Hyp(f.X - x, f.Z - z); if (d < within && Comes(f, x, z, false) && (round == 0 ? folk.SceneFree(f) : f.Role != null && folk.Spares(f))) near.Add((d, f)); }
                near.Sort((p, q) => p.d.CompareTo(q.d)); for (int k = 0; k < near.Count && k < TRIES; k++) if (Gets(near[k].f) && (round == 0 || folk.Leaves(near[k].f))) return near[k].f;
            }
            for (int k = 0; k < TRIES; k++) { var f = folk.Yields?.Invoke(); if (f == null || Gets(f)) return f; } return null;      // or whoever only looks on somewhere (step U1250)
        }
        // its way to a cell, null when it is longer than 40 steps
        protected List<int> WayTo(Folk.Person f, int goal) { var p = folk.PathTo(folk.CellOf(f), goal, 40); return p == null || p.Count > 40 ? null : p; }

        // what every start sets, then the resident is sent off
        protected void Call(Folk.Person f, List<int> path, int c)
        {
            St = "go"; F = f; Arr = false; C = c; U = 0; Dur = 1; W = 0; Said = false; K++; refused = -1e9;
            folk.Send(f, path, Hook);
        }

        // the folk's arrival (Folk.SceneArrive): true when it was ours
        public virtual bool Arrive(Folk.Person f)
        {
            if (f.Next != Hook) return false;
            f.State = "idle"; f.Next = "idle"; f.Wait = 99; if (f == F) Arr = true;
            return true;
        }

        // the scene has this cell (step U585)
        public virtual bool Takes(int c) => c == C;
        // the scene has this resident (Folk.SceneHolds)
        public virtual bool Holds(Folk.Person f) => f != null && f == F;

        // the resident stands up and goes on in a moment (a, a + b); it stays in F until the scene ends
        protected void Free(double a, double b) => Free(F, a, b);
        protected void Free(Folk.Person f, double a, double b)
        {
            if (f == null || !folk.People.Contains(f)) return;
            f.RotX = 0; f.RotZ = 0; f.SitY = 0; f.Wait = Math.Min(f.Wait, a + Rand() * b);
            if (f.Next == Hook && f.State == "walk") f.Next = "idle";
        }

        protected bool Gone => F == null || !folk.People.Contains(F);
        // walking there: true when the scene must give up (the resident is lost, or it takes longer than Patience)
        protected virtual double Patience => 60;
        protected bool Lost(double dt) => Gone || (W += dt) > Patience || !Arr && F.Next != Hook;
        protected void Lean(Folk.Person f, double? face, double tilt, double dt, double turn = 8, double bend = 10)
        {
            if (face != null) f.Rot += Wrap(face.Value - f.Rot) * Math.Min(1, dt * turn);
            f.RotX += (tilt - f.RotX) * Math.Min(1, dt * bend); f.RotZ += (0 - f.RotZ) * Math.Min(1, dt * bend);
        }
    }
}
