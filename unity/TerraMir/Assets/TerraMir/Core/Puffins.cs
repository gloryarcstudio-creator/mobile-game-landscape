// The puffins (step U237), the prototype's updatePuffin267, looks only: from late spring through summer on the meadow, by day (eve
// under .7), no storm, no rain over .3, the camera within 38: 50 s in (counted only while they may; 240 to 360 s after a visit, 25
// after a failed try) a free grass cell within 8 of the view at level 3 or more with a flat top (3 or more of its 8 neighbours as
// high, its middle within .1 of the level), nobody within 1.5, on the screen, the sea (open water, not hidden) within 1.9 in one of
// 8 ways with nothing as high between; there the top starts to fall (.2 to .5 out: the take-off edge), five homes and three burrows
// fit on the flat top, and a flight ring (2.2, 1.8 or 1.5 across, both ways round) goes out over the water. Nothing high or a tree
// or house toward the camera; scored by distance and height (with a little chance). Each of the five birds runs a chain of actions:
// first a wait (.5 + 1.3 s each), then fly (.38: walk to the edge, a lap of the ring 6.5 to 7.5 s, dropping to the sea, a touch of
// the water with a ripple, fish in the beak after it; back, into its burrow, 3 s inside, out, home) / bill (.2, with a neighbour
// waiting within .6: both nod 1.8 s) / burrow (.17) / shuffle (.13) / wait, each ending with a wait of 2 to 5 s facing the camera or
// the sea. After 85 s (at once when the time ends) each goes into a burrow and stays; the scene ends when all are in, after 140 s
// (1.5 s fade), when the bank changes or the view moves 16 away. The first fish brought near the view: the chronicle and a message.
// The growls and splashes are not ported (they draw no chance). Nothing is saved. Positions are on the grid; the drawing adds the
// ground's warp.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Puffins : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const string CHRON = "puffin1";      // «Тупики впервые принесли рыбу к норам»
        public const string FISH_T = "Тупики возвращаются с моря с рыбками поперёк клюва";
        public const double SC = 2.5;               // PFN_SC
        public const int N_BIRDS = 5;               // PFN_N
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // seasonPos .55 to 1.85, the meadow look, no winter
        public Func<double> Eve;                    // eve
        public Func<bool> Storm;                    // a storm
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<List<double[]>> Horses;         // the horses' x, z (hrs)
        public Action<double, double> Ripple;       // ripple(x, z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // one action of a bird: its kind, how long, where a walk goes (b) and starts (a), with a fish (f), the other bird of a bill (o)
        public sealed class Seg
        {
            public string K; public double D; public double[] B, A; public bool F; public int O;
        }

        // one of PFN.b
        public sealed class Bird
        {
            public double X, Z, Y, Rot, Ty, U;
            public readonly double[] Home = new double[2];
            public int Hole, Si, Sg, Fl, Rp = -1;
            public bool Gone, Said;
            public List<Seg> Seq = new List<Seg>();
        }

        // PFN
        public bool On, Said;
        public string Why = "";
        public double Cool = 50, T, Cx, Cz, Y0, Dx, Dz, PX, PZ, Ex, Ez, R = 2, G = 1;
        public int N, C = -1, Fish;
        public readonly List<double[]> Holes = new List<double[]>();
        public readonly List<Bird> B = new List<Bird>();
        // drawn: NBodies birds at BodyAt [x, y, z (warped), pitch, turn, roll (YXZ), size]; NWings pairs of wings on the bodies
        // WingOf at (0, .072, 0), the second mirrored, turned WingA about y; NFish fish in the beaks of the bodies FishOf; NHoles
        // burrows at HoleAt [x, y, z (warped), size]
        public int NBodies, NWings, NFish, NHoles;
        public readonly double[][] BodyAt = new double[N_BIRDS][], HoleAt = new double[3][];
        public readonly int[] WingOf = new int[N_BIRDS], FishOf = new int[N_BIRDS];
        public readonly double[] WingA = new double[N_BIRDS];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public Puffins(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 267)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N_BIRDS; k++) BodyAt[k] = new double[7];
            for (int k = 0; k < 3; k++) HoleAt[k] = new double[4];
        }

        // pfnOk()
        bool Ok() => Season() && (Eve != null ? Eve() : 0) < .7 && !(Storm != null && Storm()) && !((RainK != null ? RainK() : 0) > .3) && CamDist() < 38;

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);

        bool Free(int c) => land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && !lands.Hidden(c);

        void NbU(out double ux, out double uz)
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            ux = dx / l; uz = dz / l;
        }

        // pfnRing(s, sg): the point s round the ring (x, z) and the way it flies there
        double[] Ring(double s, int sg)
        {
            double th = s * Math.PI * 2, cx = Ex + Dx * R, cz = Ez + Dz * R, px = PX * sg, pz = PZ * sg, co = Math.Cos(th), si = Math.Sin(th);
            return new[] { cx - Dx * R * co + px * R * si, cz - Dz * R * co + pz * R * si, Math.Atan2(Dx * si + px * co, Dz * si + pz * co) };
        }

        // pfnRingOk(c, hc)
        bool RingOk(int c, int hc)
        {
            foreach (int sg in new[] { 1, -1 })
            {
                int wn = 0;
                for (int m = 1; m < 12; m++)
                {
                    var p = Ring(m / 12.0, sg); int q = CellAt(p[0], p[1]);
                    if (lands.Hidden(q)) return false;
                    if (sites.WaterAt(q)) { wn++; continue; }
                    if (m == 6 || land.BridgeAt[q] != 0 || q != c && (land.Heights[q] >= hc || m >= 2 && m <= 10 && land.Heights[q] > 2 || land.Obj[q] != 0 || land.Bld[q] != 0)) return false;
                }
                if (wn < 5) return false;
            }
            return true;
        }

        // pfnSpots(...): five homes across the bank and three burrows on its land side, all on the flat top
        bool Spots(int c, int hc, double cx, double cz, double dx, double dz, double yc, List<double[]> homes, List<double[]> holes)
        {
            double[][] sets = { new[] { .17, .06, .3, .24 }, new[] { .12, .02, .22, .17 }, new[] { .09, 0, .16, .13 } };
            foreach (var s in sets)
            {
                double o = s[0], f = s[1], hb = s[2], hl = s[3];
                homes.Clear(); holes.Clear();
                for (int k = 0; k < N_BIRDS; k++) { double oo = (k - 2) * o, ff = f + .1 * (k % 2); homes.Add(new[] { cx + dz * oo + dx * ff, cz - dx * oo + dz * ff }); }
                for (int k = -1; k <= 1; k++) holes.Add(new[] { cx - dx * hb + dz * k * hl, cz - dz * hb - dx * k * hl });
                bool all = true;
                foreach (var p in homes) if (!Flat(c, hc, yc, p[0], p[1])) { all = false; break; }
                if (all) foreach (var p in holes) if (!Flat(c, hc, yc, p[0], p[1])) { all = false; break; }
                if (all) return true;
            }
            return false;
        }

        bool Flat(int c, int hc, double yc, double x, double z)
        {
            int q = CellAt(x, z);
            return (q == c || land.Heights[q] >= hc && Free(q)) && land.StandY(x, z) >= yc - .12;
        }

        sealed class Site { public int C, Hc; public double Cx, Cz, Sc, Dx, Dz, R, Sea, Ed; public List<double[]> Homes, Holes; }

        // pfnStart(false)
        bool Start()
        {
            Why = "";
            if (On) { Why = "busy"; return false; }
            NbU(out double u0, out double u1);
            int ci0 = (int)Math.Floor(CamX()), cj0 = (int)Math.Floor(CamZ());
            var hrs = Horses != null ? Horses() : null;
            Site S = null;
            for (int j = cj0 - 8; j <= cj0 + 8; j++)
                for (int i = ci0 - 8; i <= ci0 + 8; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j), hc = land.Heights[c];
                    if (hc < 3 || !Free(c)) continue;
                    double cx = i + .5, cz = j + .5;
                    if (folk.People.Exists(f => Math.Abs(f.X - cx) + Math.Abs(f.Z - cz) < 1.5) || hrs != null && hrs.Exists(h => Math.Abs(h[0] - cx) + Math.Abs(h[1] - cz) < 1.5)) continue;
                    var v = Project(cx + TerraMath.Wdx(cx, cz), land.CurY[c], cz + TerraMath.Wdz(cx, cz));
                    if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .6) continue;
                    double yc = land.StandY(cx, cz);
                    if (yc < land.CurY[c] - .1) continue;
                    int nh = 0;
                    for (int dj = -1; dj <= 1; dj++)
                        for (int di = -1; di <= 1; di++)
                            if ((di != 0 || dj != 0) && land.Inb(i + di, j + dj) && land.Heights[land.Idx(i + di, j + dj)] >= hc) nh++;
                    if (nh < 3) continue;
                    bool found = false; double bdx = 0, bdz = 0, bR = 0, bsea = 0, bed = 0; List<double[]> bhomes = null, bholes = null;
                    for (int k = 0; k < 8; k++)
                    {
                        double a = k * Math.PI / 4, dx = Math.Sin(a), dz = Math.Cos(a), sea = -1, ed = 0;
                        for (double st = .3; st <= 1.9; st += .1)
                        {
                            int q = CellAt(cx + dx * st, cz + dz * st);
                            if (sites.WaterAt(q)) { if (!lands.Hidden(q)) sea = st; break; }
                            if (q != c && land.Heights[q] >= hc) break;
                        }
                        if (sea < 0) continue;
                        for (double st = .05; st <= .5; st += .05) { if (land.StandY(cx + dx * st, cz + dz * st) >= yc - .1) ed = st; else break; }
                        if (ed < .2) continue;
                        var homes = new List<double[]>(); var holes = new List<double[]>();
                        if (!Spots(c, hc, cx, cz, dx, dz, yc, homes, holes)) continue;
                        foreach (double rr in new[] { 2.2, 1.8, 1.5 })
                        {
                            Ex = cx + dx * ed; Ez = cz + dz * ed; Dx = dx; Dz = dz; PX = dz; PZ = -dx; R = rr;
                            if (RingOk(c, hc))
                            {
                                if (!found || rr > bR) { found = true; bdx = dx; bdz = dz; bR = rr; bsea = sea; bed = ed; bhomes = homes; bholes = holes; }
                                break;
                            }
                        }
                    }
                    if (!found) continue;
                    double blk = 0;
                    for (double st = .6; st <= 2.6; st += .5)
                    {
                        int q = CellAt(cx + u0 * st, cz + u1 * st);
                        if (land.Bld[q] != 0) blk += 6; else if (land.Obj[q] == Flora.T_TREE) blk += 3; else if (land.Obj[q] != 0) blk += 1.5; else if (land.Heights[q] > hc + 1) blk += 4;
                    }
                    if (blk >= 3) continue;
                    double sc = TerraMath.JsHypot(cx - CamX(), cz - CamZ()) * .3 - (hc - 3) * .5 + bsea * .5 + blk + Rand();
                    if (S == null || sc < S.Sc) S = new Site { C = c, Hc = hc, Cx = cx, Cz = cz, Sc = sc, Dx = bdx, Dz = bdz, R = bR, Sea = bsea, Ed = bed, Homes = bhomes, Holes = bholes };
                }
            if (S == null) { Why = "nosite"; return false; }
            On = true; T = 0; C = S.C; Cx = S.Cx; Cz = S.Cz; Y0 = land.StandY(S.Cx, S.Cz); Dx = S.Dx; Dz = S.Dz; PX = S.Dz; PZ = -S.Dx;
            Ex = S.Cx + S.Dx * S.Ed; Ez = S.Cz + S.Dz * S.Ed; R = S.R; G = 1; Fish = 0; Said = false;
            Holes.Clear(); Holes.AddRange(S.Holes); B.Clear();
            double seaA = Math.Atan2(S.Dx, S.Dz);
            for (int k = 0; k < N_BIRDS; k++)
            {
                double hx = S.Homes[k][0], hz = S.Homes[k][1];
                var b = new Bird { X = hx, Z = hz, Y = land.StandY(hx, hz), Rot = seaA + (Rand() - .5) * 1.4, Ty = seaA, Hole = k % 3, Sg = k % 2 != 0 ? 1 : -1 };
                b.Home[0] = hx; b.Home[1] = hz;
                b.Seq.Add(new Seg { K = "wait", D = .5 + 1.3 * k });
                B.Add(b);
            }
            N++;
            return true;
        }

        // pfnEnd()
        void End() { On = false; Cool = 240 + Rand() * 120; Hide(); }

        void Hide() { NBodies = NWings = NFish = NHoles = 0; }

        Seg Wait() => new Seg { K = "wait", D = 2 + Rand() * 3 };

        // pfnHoleSeq(B, stay)
        List<Seg> HoleSeq(Bird b, bool stay)
        {
            var H = Holes[b.Hole];
            if (stay) return new List<Seg> { new Seg { K = "walk", B = H }, new Seg { K = "in", D = .6 }, new Seg { K = "gone", D = double.PositiveInfinity } };
            return new List<Seg> { new Seg { K = "walk", B = H }, new Seg { K = "in", D = .6 }, new Seg { K = "inside", D = 3 + Rand() * 2 }, new Seg { K = "out", D = .6 }, new Seg { K = "walk", B = b.Home } };
        }

        // pfnFlySeq(B)
        List<Seg> FlySeq(Bird b)
        {
            var H = Holes[b.Hole];
            b.Sg = Rand() < .5 ? 1 : -1;
            return new List<Seg> { new Seg { K = "walk", B = new[] { Ex, Ez } }, new Seg { K = "fly", D = 6.5 + Rand() }, new Seg { K = "walk", B = H, F = true },
                                   new Seg { K = "in", D = .6, F = true }, new Seg { K = "inside", D = 3 }, new Seg { K = "out", D = .6 }, new Seg { K = "walk", B = b.Home } };
        }

        // pfnNext(B, i)
        void Next(Bird b, int i)
        {
            if (T >= 85) { b.Seq = HoleSeq(b, true); return; }
            double r = Rand();
            if (r < .38) b.Seq = FlySeq(b);
            else if (r < .58)
            {
                int j = -1;
                for (int q = 0; q < B.Count; q++)
                {
                    var D = B[q]; var S = D.Si < D.Seq.Count ? D.Seq[D.Si] : null;
                    if (q != i && !D.Gone && S != null && S.K == "wait" && TerraMath.JsHypot(D.X - b.X, D.Z - b.Z) < .6) { j = q; break; }
                }
                if (j >= 0)
                {
                    var D = B[j];
                    b.Seq = new List<Seg> { new Seg { K = "bill", D = 1.8, O = j } };
                    var bill = new Seg { K = "bill", D = 1.8, O = i };
                    D.Seq = new List<Seg> { bill, Wait() }; D.Si = 0; D.U = 0; Enter(D, D.Seq[0], j);
                }
                else b.Seq = new List<Seg>();
            }
            else if (r < .75) b.Seq = HoleSeq(b, false);
            else if (r < .88)
            {
                double a = Rand() * 6.28;
                var Tg = new[] { b.Home[0] + Math.Sin(a) * .14, b.Home[1] + Math.Cos(a) * .14 };
                b.Seq = new List<Seg> { new Seg { K = "walk", B = Tg }, new Seg { K = "wait", D = .6 }, new Seg { K = "walk", B = b.Home } };
            }
            else b.Seq = new List<Seg>();
            b.Seq.Add(Wait());
        }

        // pfnEnter(B, S, i)
        void Enter(Bird b, Seg s, int i)
        {
            if (s.K == "walk") { s.A = new[] { b.X, b.Z }; s.D = Math.Max(.4, TerraMath.JsHypot(s.B[0] - b.X, s.B[1] - b.Z) / .3); if (s.F && !b.Said) b.Said = true; }
            else if (s.K == "wait")
            {
                NbU(out double u0, out double u1);
                b.Ty = Rand() < .5 ? Math.Atan2(u0, u1) + (Rand() - .5) * 1.2 : Math.Atan2(Dx, Dz) + (Rand() - .5) * 1.6;
            }
            else if (s.K == "gone") b.Gone = true;
            else if (s.K == "fly") b.Fl++;
            else if (s.K == "bill" && i < s.O && TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 11 && CamDist() < 38) this.Beep(150, .32, .005, "sawtooth", 105);
        }

        static void Turn(Bird b, double a, double k) { double d = a - b.Rot; d = Math.Atan2(Math.Sin(d), Math.Cos(d)); b.Rot += d * Math.Min(1, k); }

        // what pfnStepB gives for the drawing
        struct Pose { public double Pitch, Roll, Sc, Wing; public bool HasWing, Fish; }

        // pfnStepB(B, i, dt, near)
        Pose Step(Bird b, int i, double dt, bool near)
        {
            b.U += dt;
            var S = b.Si < b.Seq.Count ? b.Seq[b.Si] : null;
            while (S != null && b.U >= S.D)
            {
                b.U -= S.D;
                if (S.K == "fly")
                {
                    b.X = Ex; b.Z = Ez; Fish++;
                    if (near && !Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(FISH_T, 3.4f); }
                }
                if (S.K == "walk") { b.X = S.B[0]; b.Z = S.B[1]; }
                b.Si++; S = b.Si < b.Seq.Count ? b.Seq[b.Si] : null;
                if (S != null) Enter(b, S, i);
            }
            if (S == null) { Next(b, i); b.Si = 0; b.U = 0; S = b.Seq[0]; Enter(b, S, i); }
            double e = Math.Min(1, b.U / S.D), mo = ReducedMotion ? 0 : 1;
            var P = new Pose { Sc = 1, Fish = S.F };
            if (S.K == "walk")
            {
                b.X = S.A[0] + (S.B[0] - S.A[0]) * e; b.Z = S.A[1] + (S.B[1] - S.A[1]) * e;
                if (TerraMath.JsHypot(S.B[0] - S.A[0], S.B[1] - S.A[1]) > .02) Turn(b, Math.Atan2(S.B[0] - S.A[0], S.B[1] - S.A[1]), dt * 10);
                b.Y = land.StandY(b.X, b.Z); P.Roll = Math.Sin(b.U * 14) * .14 * mo; P.Pitch = .1;
            }
            else if (S.K == "wait")
            {
                Turn(b, b.Ty + Math.Sin(b.U * 1.3 + i) * .5 * mo, dt * 3); b.Y = land.StandY(b.X, b.Z); P.Pitch = Math.Max(0, Math.Sin(b.U * 2.2 + i * 1.7)) * .12 * mo;
            }
            else if (S.K == "bill")
            {
                var D = B[S.O]; Turn(b, Math.Atan2(D.X - b.X, D.Z - b.Z), dt * 8); b.Y = land.StandY(b.X, b.Z);
                P.Pitch = .15 + .22 * Math.Sin(b.U * 17 + (i < S.O ? 0 : Math.PI)) * mo;
            }
            else if (S.K == "in" || S.K == "out")
            {
                var H = Holes[b.Hole]; double k = S.K == "in" ? e : 1 - e;
                b.X += (H[0] - b.X) * Math.Min(1, dt * 6); b.Z += (H[1] - b.Z) * Math.Min(1, dt * 6); b.Y = land.StandY(b.X, b.Z) - .045 * SC * TerraMath.SStep(0, 1, k);
                P.Sc = 1 - TerraMath.SStep(.35, 1, k); P.Pitch = .5 * TerraMath.SStep(0, .4, k);
            }
            else if (S.K == "inside" || S.K == "gone") P.Sc = 0;
            else if (S.K == "fly")
            {
                var p = Ring(e, b.Sg); double WL = WaterY(), th = e * Math.PI * 2, k = TerraMath.SStep(0, .15, e) * (1 - TerraMath.SStep(.85, 1, e)), y0 = land.StandY(Ex, Ez), dip = Math.Max(0, 1 - Math.Abs(e - .47) / .05);
                b.X = p[0]; b.Z = p[1]; Turn(b, p[2], dt * 12);
                b.Y = Math.Max(y0 * (1 - k) + (WL + .32 + .08 * Math.Sin(th * 2) - .27 * dip) * k, k > .5 ? land.StandY(b.X, b.Z) + .25 : 0);
                if (dip > .8 && b.Rp != b.Fl) { b.Rp = b.Fl; Ripple?.Invoke(b.X, b.Z); if (near) this.Beep(900, .05, .003, "sine", 500); }
                P.Pitch = 1.35 * TerraMath.SStep(0, .05, e) * (1 - TerraMath.SStep(.95, 1, e)); P.Roll = .3 * b.Sg * k; P.HasWing = true; P.Wing = mo != 0 ? Math.Sin(b.U * 48) * .8 : .3; P.Fish = e > .5;
            }
            return P;
        }

        // updatePuffin267(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                if (NBodies != 0 || NHoles != 0) Hide();
                if (!Ok() || (Cool -= dt) > 0) return;
                Cool = Start() ? 240 + Rand() * 120 : 25;
                return;
            }
            int c = C;
            if (land.Obj[c] != 0 || land.Bld[c] != 0 || lands.Hidden(c) || land.Heights[c] < 3 || TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) > 16) { End(); return; }
            T += dt;
            if (dt != 0 && !Ok() && T < 85) T = 85;
            bool near = TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 11 && CamDist() < 38;
            if (B.TrueForAll(b => b.Gone)) { End(); return; }
            if (T > 140) { G -= dt / 1.5; if (G <= 0) { End(); return; } }
            double g = Math.Max(0, G); int n = 0, nw = 0, nf = 0;
            for (int i = 0; i < B.Count; i++)
            {
                var b = B[i]; var P = Step(b, i, dt, near);
                if (P.Sc * g <= .002) continue;
                var o = BodyAt[n];
                o[0] = b.X + TerraMath.Wdx(b.X, b.Z); o[1] = b.Y; o[2] = b.Z + TerraMath.Wdz(b.X, b.Z); o[3] = P.Pitch; o[4] = b.Rot; o[5] = P.Roll; o[6] = Math.Max(.001, SC * P.Sc * g);
                if (P.HasWing) { WingOf[nw] = n; WingA[nw] = P.Wing; nw++; }
                if (P.Fish) FishOf[nf++] = n;
                n++;
            }
            NBodies = n; NWings = nw; NFish = nf;
            for (int k = 0; k < Holes.Count; k++)
            {
                var H = Holes[k]; var o = HoleAt[k];
                o[0] = H[0] + TerraMath.Wdx(H[0], H[1]); o[1] = land.StandY(H[0], H[1]); o[2] = H[1] + TerraMath.Wdz(H[0], H[1]); o[3] = Math.Max(.001, SC * g);
            }
            NHoles = Holes.Count;
        }
    }
}
