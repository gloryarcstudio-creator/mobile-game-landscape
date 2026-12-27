// The sparrows' dust bath (step U194), the prototype's updateSparrow183 in summer: by day, in clear weather, with the camera
// within 40, five sparrows come (40 s in, then 80 to 140 s after each visit; 15 s when there is no place) to a bare cell within
// 8 of the view (roadside cells first: not a path but beside one, nothing built in its 3×3; free ground, not water or the shore,
// nothing tall toward the camera, no resident within 3) that shows on the screen. They fly in from one side, staggered, and
// each then hops, pecks, bathes in the dust (at most two at a time: down in it, tilted, wings a blur, a dust puff every .12 s)
// and shakes itself. A dusty patch grows under them while they bathe and fades 25 s after they leave. After 40 to 60 s, when a
// resident comes within .8 of a bird or the conditions end, they all burst away. The first time near the view the chronicle
// notes it, with a message (again at most every 240 s). Looks only: their chirps are not ported (the chance of one still
// draws the page's Math.random), nothing is saved. Positions are on the grid; the drawing adds the ground's warp.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Sparrows : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const string CHRON = "sparrow1";     // «На пыльную дорожку впервые слетелись купаться воробьи»
        public const string BATH_T = "Воробьи купаются в пыли";
        public const double SCALE = 1.4;
        public const int COUNT = 5, PUFFS = 30;     // VB_N, the puffs' mesh

        // a sparrow: its state (gone, in, hop, peck, bath, shake, out), place, heading, clock, its flight's or hop's ends, the
        // next puff's clock; drawn: vbD (YXZ: pitch, the turn, roll) at the warped place, 1.4; the wings on the same place and
        // turn, 1.4 × WingX wide, while it flies or bathes
        public sealed class Bird
        {
            public string St = "gone";
            public double X, Z, Y, Rot, U, Dur = 1, Sx, Sy, Sz, Tx, Ty, Tz, Pt;
            public bool Shown, Wing;
            public double Dx, Dz;                // step U889: how far beside its place it is drawn
            public double Pitch, Roll, WingX;
        }

        // a dust puff: where it is, how it drifts, its age and size; drawn at the warped place, .1 × √age up, turned size × 5
        // about y, scaled
        public sealed class Puff { public double X, Z, Y, Vx, Vz, T, S; }

        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> DampK;                  // weather.k in rain, a storm or fog, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;                  // reducedMotion: no bounding, still wings, still puffs' size
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // VB
        public bool On, Said;
        public int C = -1, N, Baths;
        public double Cool = 40, T, Life = 50, Cx, Cz, Cy, ToastT, Az, Pz, Pk;
        public readonly Bird[] List = new Bird[COUNT];
        public readonly List<Puff> Puffs = new List<Puff>();   // vbP
        // drawn: the dusty patch (vbPatch) at the warped centre, .012 up, turned Az about y, .24 × PatchK wide
        public bool Patch;
        public double PatchK;
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public Sparrows(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 194)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < COUNT; k++) List[k] = new Bird();
        }

        // vbWant(): by day, in clear weather, the camera within 40
        bool Want() => (Eve != null ? Eve() : 0) < .6 && !((DampK != null ? DampK() : 0) > .15) && CamDist() < 40;

        // freeGround58(c)
        bool Free(int c) => !land.Cold(c) && !land.Thorny(c) && land.Heights[c] >= 2 && land.Obj[c] == 0 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0
                            && land.Rock[c] == 0 && !lands.Hidden(c);

        // vbOk(x, z): free ground, not water or the shore, level with the centre and within .45 of it
        bool Ok(double x, double z)
        {
            int c = Guide.CellAt(land, x, z);
            return Free(c) && !sites.WaterAt(c) && !folk.IsShore(c) && Math.Abs(land.StandY(x, z) - Cy) < .04 && TerraMath.JsHypot(x - Cx, z - Cz) < .45;
        }

        // vkSeen(c, ux, uz): nothing tall between the cell and the camera (ux, uz: from the view centre toward the camera)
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

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        bool Taken(Bird b, double x, double z)
        {
            foreach (var o in List) if (o != b && o.St != "gone" && TerraMath.JsHypot(o.Tx - x, o.Tz - z) < .1) return true;
            return false;
        }

        // vbStart()
        bool Start()
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            double tx = CamX(), tz = CamZ(), px = CamPX(), pz = CamPZ(), vl = TerraMath.JsHypot(px - tx, pz - tz);
            if (vl == 0) vl = 1;
            double vx = (px - tx) / vl, vz = (pz - tz) / vl;
            var L = new List<int>(); var R = new List<int>();
            for (int j = cj - 8; j <= cj + 8; j++)
                for (int i = ci - 8; i <= ci + 8; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Path[c] != 0 || !Free(c) || sites.WaterAt(c) || folk.IsShore(c) || !Seen(c, vx, vz)
                        || folk.People.Exists(f => Math.Abs(f.X - i - .5) + Math.Abs(f.Z - j - .5) < 3)) continue;
                    bool road = false, bad = false;
                    for (int jj = j - 1; jj <= j + 1; jj++)
                        for (int ii = i - 1; ii <= i + 1; ii++)
                        {
                            if (!land.Inb(ii, jj)) continue;
                            int cq = land.Idx(ii, jj);
                            if (land.Bld[cq] != 0) bad = true;
                            if (land.Path[cq] != 0 && (ii == i || jj == j)) road = true;
                        }
                    if (!bad) (road ? R : L).Add(c);
                }
            if (R.Count > 0) L = R;
            for (int q = 0; q < 20 && L.Count > 0; q++)
            {
                int pick = (int)Math.Floor(Rand() * L.Count), c = L[pick];
                L.RemoveAt(pick);
                double cx = c % land.W + .5, cz = c / land.W + .5;
                var v = Screen(cx + TerraMath.Wdx(cx, cz), land.StandY(cx, cz), cz + TerraMath.Wdz(cx, cz));
                if (v[2] >= 1 || Math.Abs(v[0]) > .75 || Math.Abs(v[1]) > .7) continue;
                On = true; T = 0; Life = 40 + Rand() * 20; Cx = cx; Cz = cz; Cy = land.StandY(cx, cz); C = c; Said = false; Az = Rand() * 6.283; Pz = .25; Pk = 0;
                int m = 0;
                for (int k = 0; k < COUNT; k++)
                {
                    var b = List[k];
                    b.St = "gone";
                    for (int e = 0; e < 12; e++)
                    {
                        double a = Rand() * 6.283, r = Rand() * .35, x = cx + Math.Sin(a) * r, z = cz + Math.Cos(a) * r;
                        if (Ok(x, z) && !Taken(b, x, z))
                        {
                            double a2 = Az + (Rand() - .5) * .8;
                            b.St = "in"; b.U = -k * .4; b.Dur = 2; b.Tx = x; b.Tz = z; b.Ty = land.StandY(x, z);
                            b.Sx = x + Math.Sin(a2) * 5; b.Sz = z + Math.Cos(a2) * 5; b.Sy = land.StandY(x, z) + 1.6; b.Rot = Math.Atan2(-Math.Sin(a2), -Math.Cos(a2));
                            b.X = b.Sx; b.Y = b.Sy; b.Z = b.Sz;
                            m++;
                            break;
                        }
                    }
                }
                if (m < 3) { On = false; foreach (var b in List) b.St = "gone"; continue; }
                N++;
                return true;
            }
            return false;
        }

        // vbNext(b): 30% a dust bath (at most two at a time), 30% a hop of .1 to .18 (six tries), else a peck
        void Next(Bird b)
        {
            double r = Rand();
            int bathing = 0;
            foreach (var o in List) if (o.St == "bath") bathing++;
            if (r < .3 && bathing < 2) { b.St = "bath"; b.U = 0; b.Dur = 2 + Rand(); b.Pt = 0; Baths++; return; }
            if (r < .6)
            {
                for (int q = 0; q < 6; q++)
                {
                    double a = Rand() * 6.283, d = .1 + Rand() * .08, nx = b.X + Math.Sin(a) * d, nz = b.Z + Math.Cos(a) * d;
                    if (Ok(nx, nz)) { b.St = "hop"; b.U = 0; b.Dur = .22; b.Sx = b.X; b.Sz = b.Z; b.Tx = nx; b.Tz = nz; b.Rot = a; return; }
                }
            }
            b.St = "peck"; b.U = 0; b.Dur = .35;
        }

        // vbOut(): all burst away, staggered .15 s; those not yet arrived turn back unseen
        void Out()
        {
            for (int k = 0; k < COUNT; k++)
            {
                var b = List[k];
                if (b.St == "gone" || b.St == "out") continue;
                if (b.St == "in" && b.U < 0) { b.St = "gone"; continue; }
                double a = Az + Math.PI + (Rand() - .5) * 1.2;
                b.St = "out"; b.U = -k * .15; b.Dur = 1.8; b.Sx = b.X; b.Sy = b.Y; b.Sz = b.Z; b.Tx = b.X + Math.Sin(a) * 6; b.Tz = b.Z + Math.Cos(a) * 6; b.Ty = b.Y + 2; b.Rot = a;
            }
            if (TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 12 && CamDist() < 38) { this.Beep(2900, .04, .007, "square", 2300); this.Beep(3100, .04, .006, "square", 2400, .07); this.Beep(2800, .05, .006, "square", 2200, .15); }
        }

        static bool Settled(Bird b) => b.St != "gone" && b.St != "out" && b.St != "in";

        bool Scared()
        {
            foreach (var b in List)
                if (b.St != "gone" && b.St != "out" && folk.People.Exists(f => TerraMath.JsHypot(f.X - b.X, f.Z - b.Z) < .8)) return true;
            return false;
        }

        void Hide() { foreach (var b in List) b.Shown = b.Wing = false; }

        // vbPatchDraw(k)
        void PatchAt(double k) { Patch = k > .01; PatchK = k; }

        Berths room;                             // step U889
        // updateSparrow183(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                Hide(); Puffs.Clear();
                if (Pk > 0) { Pk -= dt; PatchAt(Math.Min(1, Pk / 6) * Pz); }
                else Patch = false;
                if (!Want() || (Cool -= dt) > 0) return;
                Cool = Start() ? 80 + Rand() * 60 : 15;
                return;
            }
            T += dt;
            bool near = TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 12 && CamDist() < 36;
            double m = ReducedMotion ? 0 : 1;
            if (Array.Exists(List, Settled) && (T > Life || !Want() || lands.Hidden(C) || Scared())) Out();
            if (near && Array.Exists(List, Settled) && Rand() < dt * 1.4) this.Beep(2700 + Rand() * 900, .035, .005, "square", 2200 + Rand() * 500);   // a chirp
            room ??= new Berths(land, COUNT, .19, .085);
            foreach (var b in List)
            {
                b.Shown = b.Wing = false;
                if (b.St == "gone") continue;
                b.U += dt;
                if (b.U < 0 && b.St != "out") continue;
                double e = Math.Min(1, Math.Max(0, b.U) / b.Dur), pitch = 0, roll = 0, lift = 0, ws = 1;
                bool wing = false;
                if (b.St == "in" || b.St == "out")
                {
                    double s3 = e * e * (3 - 2 * e);
                    b.X = b.Sx + (b.Tx - b.Sx) * s3; b.Z = b.Sz + (b.Tz - b.Sz) * s3;
                    b.Y = b.Sy + (b.Ty - b.Sy) * s3 + (b.St == "in" ? 1 - e : e) * .08 * Math.Sin(e * Math.PI * 5) * m;
                    wing = b.St == "out" || e < .92; pitch = b.St == "in" && e > .85 ? -.3 : .05;
                    if (e >= 1)
                    {
                        if (b.St == "in")
                        {
                            b.Y = b.Ty; Next(b);
                            if (near && !Said)
                            {
                                Said = true;
                                if ((ChronOnce != null && ChronOnce(CHRON)) || ToastT == 0 || t - ToastT > 240) { ToastT = t; Toast?.Invoke(BATH_T, 3f); }
                            }
                        }
                        else { b.St = "gone"; continue; }
                    }
                }
                else if (b.St == "hop")
                {
                    b.X = b.Sx + (b.Tx - b.Sx) * e; b.Z = b.Sz + (b.Tz - b.Sz) * e; lift = Math.Sin(Math.PI * e) * .035 * (m != 0 ? m : .4); pitch = -.1;
                    if (e >= 1) Next(b);
                }
                else if (b.St == "peck")
                {
                    pitch = .6 * Math.Sin(Math.PI * e);
                    if (e >= 1) Next(b);
                }
                else if (b.St == "bath")
                {
                    lift = -.012; pitch = .25 + .08 * Math.Sin(t * 23) * m; roll = .18 * Math.Sin(t * 9 + b.Rot) * m; wing = true; ws = .75;
                    if ((b.Pt -= dt) <= 0 && Puffs.Count < PUFFS)
                    {
                        b.Pt = .12;
                        double a = Rand() * 6.283;
                        Puffs.Add(new Puff { X = b.X + Math.Sin(a) * .04, Z = b.Z + Math.Cos(a) * .04, Y = Cy + .01, Vx = Math.Sin(a) * .12, Vz = Math.Cos(a) * .12, T = 0, S = .6 + Rand() * .6 });
                    }
                    if (e >= 1) { b.St = "shake"; b.U = 0; b.Dur = .35; }
                }
                else if (b.St == "shake")
                {
                    roll = .45 * Math.Sin(e * Math.PI * 6) * m; lift = .01;
                    if (e >= 1) Next(b);
                }
                if (b.St != "in" && b.St != "out" && b.St != "gone") b.Y = land.StandY(b.X, b.Z) + lift;
                b.Shown = true; b.Pitch = pitch; b.Roll = roll; b.Wing = wing; double sx = b.X, sz = b.Z; b.Y += room.At(Array.IndexOf(List, b), ref sx, ref sz, b.Rot, b.St != "in" && b.St != "out", b.St == "hop"); b.Dx = sx - b.X; b.Dz = sz - b.Z;
                if (wing) b.WingX = ws * (.3 + .7 * Math.Abs(Math.Sin(t * (b.St == "bath" ? 30 : 17) + b.Rot)));
            }
            room.Part(dt);
            for (int k = Puffs.Count - 1; k >= 0; k--) if ((Puffs[k].T += dt) > .8) Puffs.RemoveAt(k);
            foreach (var p in Puffs) { p.X += p.Vx * dt; p.Z += p.Vz * dt; }
            Pz = Math.Min(1, Pz + dt * (Array.Exists(List, o => o.St == "bath") ? .12 : 0));
            PatchAt(Pz);
            if (Array.TrueForAll(List, o => o.St == "gone")) { On = false; Pk = 25; Hide(); }
        }

        // a puff's place (warped), its turn about y and its scale, as the page draws it
        public double[] PuffAt(Puff p)
        {
            double k = p.T / .8;
            return new[] { p.X + TerraMath.Wdx(p.X, p.Z), p.Y + .1 * Math.Sqrt(k), p.Z + TerraMath.Wdz(p.X, p.Z), p.S * 5, Math.Max(.01, p.S * (.6 + 1.4 * k) * (1 - k * k)) };
        }
    }
}
