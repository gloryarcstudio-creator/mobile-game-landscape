// Goldfinches on thistles (step U246), the prototype's updateGoldfinch247, looks and sound only: in late summer (the summer phase
// .5 on; the page's autumn has no season here). A thistle clump (3 plants, 3 heads each, size 1.2) grows (.4 a second) on a free
// meadow cell within 6.5 of the view, when the flock first needs it (its cool-down under 20): no object, building, rock, path, water,
// shore, stairs or bridge, not hidden, no building beside it, on the screen, the best score from the distance, +6 if something tall
// stands toward the camera, +9 if a child plays there, and a random share. It stays while the season lasts and the cell stays free,
// else it withers (.5 a second) and goes once the flock is off. The flock may come by day (eve under .6), with no rain or storm
// over .3 and the camera within 40, every 150 to 250 s (40 s in; 12 after a failed try): 4 to 6 birds fly in (2 to 2.8 s arcs from
// 4 away, 1.5 up), each to its own head (the heads shuffled as the browser sorts with a coin), peck (a bob every .5 to 1 s; half the pecks
// loose one or two bits of down that drift with the wind for 4 s), flutter to a free head every 4 to 8 s and twitter; after 40 to 60
// s, or when the weather or the hour turns, they fly off away from the view. Near the view: the chronicle and a message the first
// time they sit. Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Goldfinch : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U635
        public const string CHRON = "gold1";        // «Стайка щеглов впервые клевала семена чертополоха»
        public const string SEEN_T = "Щеглы на чертополохе: клюют семена, летит пух";
        public const double SC = 1.5, TH_SC = 1.2;  // GF_SC, TH_SC
        public const int DOWN_N = 30;               // GFD_N
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };   // DIRS
        static readonly double[][] HEADS = { new[] { 0, .37, 0 }, new[] { .03, .355, .015 }, new[] { -.025, .31, -.015 } };
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // gfSeason: late summer, not the snow, sand or jungle look
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> WindA = () => 0, WindS = () => .5;   // wind.a, wind.s
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<int, bool> KidPlays = c => false;            // kids.some(h => h.play === c)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Head { public double X, Z, Y; public bool Seed; public int B = -1; }
        public sealed class Bird { public string St = "in"; public int H; public double T, Dur, Sx, Sy, Sz, Fx, Fy, Fz, Pk = .3, Nh, Ph, X, Y, Z, Ry; }
        public sealed class Down { public double X, Y, Z, Vx, Vz, T; }

        // TH: the thistle's cell, growth, plants (x, z, turn) and heads
        public int C = -1;
        public double G;
        public readonly List<double[]> Pl = new List<double[]>();
        public readonly List<Head> Heads = new List<Head>();
        // GF
        public string St = "off";
        public double Cool = 40, Life, Ct;
        public int N, Calls, Pecks, Tones;
        public bool Said;
        public readonly List<Bird> Birds = new List<Bird>();
        public readonly List<Down> Downs = new List<Down>();   // gfDown
        // drawn: NPlant plants at PlantAt [x, y, z (warped), turn, sway about z (YXZ), growth] sized (TH_SC, TH_SC·growth, TH_SC); NHead
        // heads at HeadAt and NSeed seed heads at SeedAt [x, y, z, size]; NBird birds at BirdAt [x, y, z, tilt about x, turn (YXZ)],
        // size SC; NWing pairs of wings at WingAt [x, y, z, turn, flap about z: the left +, the right -], size SC; NDown bits of down at
        // DownAt [x, y, z, size]
        public int NPlant, NHead, NSeed, NBird, NWing, NDown;
        public readonly double[][] PlantAt = new double[3][], HeadAt = new double[9][], SeedAt = new double[9][], BirdAt = new double[6][], WingAt = new double[6][], DownAt = new double[DOWN_N][];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public Goldfinch(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 247)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 3; k++) PlantAt[k] = new double[6];
            for (int k = 0; k < 9; k++) { HeadAt[k] = new double[4]; SeedAt[k] = new double[4]; }
            for (int k = 0; k < 6; k++) { BirdAt[k] = new double[5]; WingAt[k] = new double[5]; }
            for (int k = 0; k < DOWN_N; k++) DownAt[k] = new double[4];
        }

        // gfOk()
        bool Ok() => Season() && (Eve != null ? Eve() : 0) < .6 && !((WetK != null ? WetK() : 0) > .3) && CamDist() < 40;

        // nearCam(c)
        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        // thFree(c) (the page's decoration cell aside: none here yet)
        public bool Free(int c)
        {
            if (c < 0 || land.Taken(c) || land.Heights[c] < 2 || land.Obj[c] != 0 || land.Bld[c] != 0 || land.Rock[c] != 0 || land.Path[c] != 0 || sites.WaterAt(c) || folk.IsShore(c)
                || land.StairCell[c] != 0 || land.BridgeAt[c] != 0 || lands.Hidden(c) || !land.Green(c)) return false;
            int i = c % land.W, j = c / land.W;
            for (int d = 0; d < 4; d++) if (!land.Inb(i + DX[d], j + DZ[d]) || land.Bld[land.Idx(i + DX[d], j + DZ[d])] != 0) return false;
            return true;
        }

        // vkSeen(c, ux, uz): nothing tall between the cell and the camera
        bool Seen(int c, double ux, double uz)
        {
            int i = c % land.W, j = c / land.W;
            for (double st = .7; st <= 3.2; st += .5)
            {
                int q = Guide.CellAt(land, i + .5 + ux * st, j + .5 + uz * st);
                if (land.Bld[q] != 0 || land.Obj[q] == Flora.T_TREE) return false;
            }
            return true;
        }

        // thPick(): the lowest score (the first of equals, as the page's stable sort)
        int Pick()
        {
            double cx = CamX(), cz = CamZ(), dx = CamPX() - cx, dz = CamPZ() - cz, l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l, bk = 0;
            int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz), best = -1;
            for (int j = cj - 6; j <= cj + 6; j++)
                for (int i = ci - 6; i <= ci + 6; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Free(c)) continue;
                    double d = TerraMath.JsHypot(i + .5 - cx, j + .5 - cz);
                    if (d > 6.5) continue;
                    var v = Project(i + .5 + TerraMath.Wdx(i + .5, j + .5), land.StandY(i + .5, j + .5) + .3, j + .5 + TerraMath.Wdz(i + .5, j + .5));
                    if (v[2] >= 1 || Math.Abs(v[0]) > .7 || Math.Abs(v[1]) > .65) continue;
                    double k = d + (Seen(c, u0, u1) ? 0 : 6) + (KidPlays(c) ? 9 : 0) + Rand();
                    if (best < 0 || k < bk) { best = c; bk = k; }
                }
            return best;
        }

        // thMake(c)
        void Make(int c)
        {
            C = c; G = 0; Pl.Clear(); Heads.Clear();
            int i = c % land.W, j = c / land.W;
            for (int k = 0; k < 3; k++)
            {
                double a = TerraMath.Hash(i + k * 3.1, j + 1.7) * 6.283, r = .12 + .14 * TerraMath.Hash(j + k, i + 2.3), x = i + .5 + Math.Cos(a) * r, z = j + .5 + Math.Sin(a) * r, ry = TerraMath.Hash(i * 1.3 + k, j) * 6.283;
                Pl.Add(new[] { x, z, ry });
                foreach (var h in HEADS)
                {
                    double ox = (Math.Cos(ry) * h[0] + Math.Sin(ry) * h[2]) * TH_SC, oz = (-Math.Sin(ry) * h[0] + Math.Cos(ry) * h[2]) * TH_SC;
                    Heads.Add(new Head { X = x + ox, Z = z + oz, Y = h[1] * TH_SC, Seed = TerraMath.Hash(k + h[0] * 30, i + j) < .3 });
                }
            }
        }

        // gfHead(H): where a head is, warped as the clump's cell
        double[] HeadPos(Head H)
        {
            double cx = C % land.W + .5, cz = C / land.W + .5;
            return new[] { H.X + TerraMath.Wdx(cx, cz), land.StandY(Pl[0][0], Pl[0][1]) + H.Y, H.Z + TerraMath.Wdz(cx, cz) };
        }

        const double APART = .16;                    // step U889: two of them sit no nearer to each other
        static double Off(Head a, Head b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y) + (a.Z - b.Z) * (a.Z - b.Z));

        // gfStart(any)
        public bool Start(bool any)
        {
            if (C < 0 || !Free(C) || !NearCam(C))
            {
                int c = Pick();
                if (c < 0) return false;
                Make(c);
            }
            if (G < 1 && !any) return false;
            int n = 4 + (int)Math.Floor(Rand() * 3);
            var free = new List<int>();
            for (int k = 0; k < Heads.Count; k++) free.Add(k);
            TerraMath.CoinSort(free, Rand);
            Birds.Clear();
            foreach (var H in Heads) H.B = -1;
            if (land.ArtRevision >= 455) { var apart = new List<int>(); foreach (int h in free) if (apart.TrueForAll(o => Off(Heads[h], Heads[o]) >= APART)) apart.Add(h); free = apart; }   // step U889: as many as have room
            for (int q = 0; q < n && q < free.Count; q++)
            {
                int h = free[q]; var P = HeadPos(Heads[h]); double a = Rand() * 6.283;
                Heads[h].B = q;
                var B = new Bird { H = h, St = "in", T = 0 };
                B.Dur = 2 + Rand() * .8; B.Sx = P[0] + Math.Cos(a) * 4; B.Sy = P[1] + 1.5; B.Sz = P[2] + Math.Sin(a) * 4; B.Pk = .3; B.Nh = 4 + Rand() * 4; B.Ph = Rand() * 6.283;
                B.X = P[0]; B.Y = P[1]; B.Z = P[2]; B.Ry = 0;
                Birds.Add(B);
            }
            St = "on"; Life = 40 + Rand() * 20; N++; Ct = 1;
            return true;
        }

        // gfCall(near): a twitter (two short notes near the view)
        void Call(bool near)
        {
            Calls++;
            if (near && !ReducedMotion) { double f = 2400 + Rand() * 700; Tones += 2; this.Beep(f, .04, .003, "sine", f * 1.25); this.Beep(f * 1.1, .05, .003, "sine", f * .9, .07); }
        }

        // updateGoldfinch247(dt, t)
        public void Update(double dt, double t)
        {
            bool seas = Season();
            if (C >= 0)
            {
                if (!seas || !Free(C)) G = Math.Max(0, G - dt * .5); else G = Math.Min(1, G + dt * .4);
                if (G <= 0 && (!seas || !Free(C)) && St == "off") C = -1;
            }
            else if (seas && St == "off" && Cool < 20 && Ok()) { int c = Pick(); if (c >= 0) Make(c); }
            NPlant = NHead = NSeed = 0;
            if (C >= 0 && G > 0)
            {
                double cx = C % land.W + .5, cz = C / land.W + .5, ox = TerraMath.Wdx(cx, cz), oz = TerraMath.Wdz(cx, cz), gy = land.StandY(Pl[0][0], Pl[0][1]), w = ReducedMotion ? 0 : 1;
                foreach (var p in Pl)
                {
                    var a = PlantAt[NPlant++];
                    a[0] = p[0] + ox; a[1] = gy; a[2] = p[1] + oz; a[3] = p[2]; a[4] = .03 * Math.Sin(t * 1.3 + p[2]) * w * WindS(); a[5] = G;
                }
                foreach (var H in Heads)
                {
                    var a = H.Seed ? SeedAt[NSeed++] : HeadAt[NHead++];
                    a[0] = H.X + ox; a[1] = gy + H.Y * G; a[2] = H.Z + oz; a[3] = TH_SC * G;
                }
            }
            NDown = 0;
            for (int k = Downs.Count - 1; k >= 0; k--)
            {
                var d = Downs[k]; d.T += dt;
                if (d.T > 4) { Downs.RemoveAt(k); continue; }
                double wa = WindA(), ws = WindS();
                d.X += (Math.Sin(wa) * ws * .35 + d.Vx) * dt; d.Z += (Math.Cos(wa) * ws * .35 + d.Vz) * dt; d.Y += (.06 + .05 * Math.Sin(d.T * 3 + k)) * dt;
                if (NDown < DOWN_N) { var a = DownAt[NDown++]; a[0] = d.X; a[1] = d.Y; a[2] = d.Z; a[3] = Math.Min(1, (4 - d.T) * 1.5); }
            }
            if (St == "off")
            {
                NBird = NWing = 0;
                if (!Ok() || (Cool -= dt) > 0) return;
                Cool = Start(false) ? 150 + Rand() * 100 : 12;
                return;
            }
            if (C < 0) { St = "off"; NBird = NWing = 0; return; }
            bool near = NearCam(C) && CamDist() < 36;
            double m = ReducedMotion ? .3 : 1;
            Life -= dt;
            if (St == "on" && (Life <= 0 || !Ok()))
            {
                St = "out";
                foreach (var B in Birds)
                {
                    double a = Rand() * .8 + Math.Atan2(CamZ() - B.Z, CamX() - B.X) + 2.5;
                    B.St = "out"; B.T = 0; B.Dur = 2.4; B.Sx = B.X; B.Sy = B.Y; B.Sz = B.Z; B.Fx = B.X + Math.Cos(a) * 5; B.Fy = B.Y + 2; B.Fz = B.Z + Math.Sin(a) * 5;
                }
                Call(near);
            }
            if (St == "on" && (Ct -= dt) <= 0) { Ct = .6 + Rand() * 1.4; if (Rand() < .6) Call(near); }
            int n = 0, wn = 0; bool allOut = true;
            for (int bi = 0; bi < Birds.Count; bi++)
            {
                var B = Birds[bi];
                B.T += dt;
                var P = HeadPos(Heads[B.H]);
                double x = B.X, y = B.Y, z = B.Z, ry = B.Ry, tilt = 0; bool fl = false;
                if (B.St == "in" || B.St == "hop")
                {
                    double k = Math.Min(1, B.T / B.Dur), e = TerraMath.SStep(0, 1, k);
                    x = B.Sx + (P[0] - B.Sx) * e; z = B.Sz + (P[2] - B.Sz) * e; y = B.Sy + (P[1] - B.Sy) * e + Math.Sin(Math.PI * k) * (B.St == "hop" ? .12 : .4);
                    ry = Math.Atan2(P[0] - B.Sx, P[2] - B.Sz); fl = k < .92;
                    if (k >= 1) { B.St = "sit"; B.T = 0; B.Pk = .3; }
                }
                else if (B.St == "sit")
                {
                    x = P[0]; y = P[1] + .028 * TH_SC; z = P[2]; ry = B.Ph + Math.Sin(t * .6 + B.Ph) * .8 * m;
                    B.Pk -= dt;
                    double pv = B.Pk < .18 && B.Pk > 0 ? Math.Sin(Math.PI * B.Pk / .18) : 0;
                    tilt = .7 * pv * m;
                    if (B.Pk <= 0)
                    {
                        B.Pk = .5 + Rand() * .5; Pecks++;
                        if (Rand() < .5 && Downs.Count < DOWN_N)
                            for (int q = 0; q < 1 + (Rand() < .4 ? 1 : 0); q++)   // the page draws the coin again at each test
                            {
                                var d = new Down { X = P[0], Y = P[1] + .03, Z = P[2] };
                                d.Vx = (Rand() - .5) * .08; d.Vz = (Rand() - .5) * .08;
                                Downs.Add(d);
                            }
                    }
                    if ((B.Nh -= dt) <= 0)
                    {
                        B.Nh = 4 + Rand() * 4;
                        var fr = new List<int>();
                        for (int k = 0; k < Heads.Count; k++) if (Heads[k].B < 0 && (land.ArtRevision < 455 || !Heads.Exists(o => o.B >= 0 && o.B != bi && Off(o, Heads[k]) < APART))) fr.Add(k);
                        if (fr.Count > 0)
                        {
                            int nh2 = fr[(int)Math.Floor(Rand() * fr.Count)];
                            Heads[B.H].B = -1; Heads[nh2].B = bi;
                            B.St = "hop"; B.T = 0; B.Dur = .8; B.Sx = x; B.Sy = y; B.Sz = z; B.H = nh2;
                            if (Rand() < .5) Call(near);
                        }
                    }
                    if (!Said && near)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.4f);
                    }
                }
                else
                {
                    double k = Math.Min(1, B.T / B.Dur), e = k * k;
                    x = B.Sx + (B.Fx - B.Sx) * e; y = B.Sy + (B.Fy - B.Sy) * e; z = B.Sz + (B.Fz - B.Sz) * e; ry = Math.Atan2(B.Fx - B.Sx, B.Fz - B.Sz); fl = true;
                    if (k >= 1) continue;
                }
                if (B.St != "out" || B.T < B.Dur) allOut = false;
                B.X = x; B.Y = y; B.Z = z; B.Ry = ry;
                var ba = BirdAt[n++]; ba[0] = x; ba[1] = y; ba[2] = z; ba[3] = tilt; ba[4] = ry;
                if (fl) { var wa = WingAt[wn++]; wa[0] = x; wa[1] = y + .035 * SC; wa[2] = z; wa[3] = ry; wa[4] = Math.Sin(t * 26 + B.Ph) * .8 * m; }
            }
            NBird = n; NWing = wn;
            if (St == "out" && (allOut || n == 0)) { St = "off"; foreach (var H in Heads) H.B = -1; NBird = NWing = 0; }
        }
    }
}
