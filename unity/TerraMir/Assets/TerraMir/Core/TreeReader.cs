// A reader asleep under a tree (step U558), the prototype's updateKng311 (KNG, kngStart, kngOk): in the summer by day (eve under .55), not
// in rain or a storm over .15, the camera within 44, a free resident sits down with the back to a grown tree within 12 of the view and on
// screen, facing the camera or half a radian aside, on level open ground with nothing tall within 4 in front. The way there ends in the
// cell of the seat, which may be the tree's own. States: go → sit 1.4 s (to the seat, down by .1; the book opens) → read 6.4 s (three pages
// turn) → nod 2.6 s (the head drops, the book sinks to the lap) → sleep 4.4 s (the book over the face) → leaf 1.8 s (a leaf spirals down
// from the crown onto the book) → wake 1 s (the leaf slides off) → close .8 s → stand 1 s → home (the resident is free and carries the
// closed book until there is work to do or 8 s pass). The book's frame: the spine along z, the pages up; each half reaches +x from the
// spine and is turned about z, the left one after half a turn about y. Two poses are blended as three.js does (M4.Blend). The first nap
// near the view goes in the chronicle, with a message. The sounds are not ported. Looks only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class TreeReader : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "sit", "read", "nod", "sleep", "leaf", "wake", "close", "stand", "home" };
        protected override string Hook => "kng311";
        public Func<int, bool> TreeTaken;              // a tree another scene holds: the hammock, the squirrels' tag (null: none)
        public int Sc = -1;                            // the cell of the seat; C is the tree's
        public double Dx, Dz = 1, Tsc = 1, Age, G = 1;
        public readonly Part Book, Page, Leaf;

        public TreeReader(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 311) : base(land, lands, sites, folk, seed)
        {
            Cool = 260;
            Book = NewPart("rs_kng_half", 2, true); Page = NewPart("rs_kng_page", 1, false); Leaf = NewPart("rs_kng_leaf", 1, false);
        }

        public bool Holds(int c) => St != "off" && C == c;
        public bool Ok() => EveNow < .55 && !(Wet > .15) && CamDist() < 44;   // kngOk

        // kngSeen: nothing tall within 4 in front of the seat, the tree's own cell aside
        bool Open(double x, double z, double ux, double uz, int c)
        {
            for (double st = .6; st <= 4.01; st += .5)
            {
                int i = (int)Math.Floor(x + ux * st), j = (int)Math.Floor(z + uz * st); if (!land.Inb(i, j)) continue;
                int q = land.Idx(i, j); if (q == c) continue;
                int o = land.Obj[q]; if (land.Bld[q] != 0 || o == Flora.T_TREE || Array.IndexOf(TALL, o) >= 0) return false;
            }
            return true;
        }

        // open ground without a path level with the tree's foot; the tree's own cell counts as open
        bool Ground(double x, double z, double y0, int c)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return false;
            int q = land.Idx(i, j);
            return land.Heights[q] >= 2 && !sites.WaterAt(q) && land.Bld[q] == 0 && (land.Obj[q] == 0 || q == c) && land.Rock[q] == 0 && land.StairCell[q] == 0 && land.BridgeAt[q] == 0
                && land.Path[q] == 0 && !lands.Hidden(q) && Math.Abs(land.StandY(x, z) - y0) <= .05;
        }

        sealed class Site { public int C; public double K, Sx, Sz, Dx, Dz, Y0, Tsc; }
        static readonly double[] SIDES = { 0, .5, -.5 };

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var u = ToCam(); var L = new List<Site>();
            foreach (int c in GrownTrees((int)Math.Floor(CamX()), (int)Math.Floor(CamZ()), any ? 16 : 12))
            {
                var T = TrunkAt(c); double y0 = land.StandY(T[0], T[1]);
                if (!any && !OnView(T[0], y0, T[1], .8, .8)) continue;
                if (TreeTaken != null && TreeTaken(c)) continue;
                foreach (double sg in SIDES)
                {
                    double ca = Math.Cos(sg), sa = Math.Sin(sg), dx = u[0] * ca - u[1] * sa, dz = u[0] * sa + u[1] * ca, r = .07 * T[2] + .085, sx = T[0] + dx * r, sz = T[1] + dz * r;
                    if (!Ground(sx, sz, y0, c) || !Ground(sx + dx * .3, sz + dz * .3, y0, c) || !Ground(sx + dz * .22, sz - dx * .22, y0, c) || !Ground(sx - dz * .22, sz + dx * .22, y0, c)
                        || !Open(sx, sz, u[0], u[1], c)) continue;
                    double k = Hyp(sx - CamX(), sz - CamZ()) * .6 + Math.Abs(sg) * 1.5 + Crowd(sx, sz, 1.5) * 2.5 + (KidsNear != null ? KidsNear(sx, sz, 2) : 0) * 2 + (DogsNear != null ? DogsNear(sx, sz, 2) : 0) * 3;
                    L.Add(new Site { C = c, K = k, Sx = sx, Sz = sz, Dx = dx, Dz = dz, Y0 = y0, Tsc = T[2] });
                }
            }
            Sort(L, (a, b) => a.K - b.K); SeenFirst(L, 5, s => s.C);
            for (int s = 0; s < Math.Min(5, L.Count); s++)
            {
                var S = L[s]; int sc = CellAt(S.Sx, S.Sz);
                var f = Nearest(S.Sx, S.Sz); if (f == null) { if (folk.Zones) continue; return false; }
                var way = WayTo(f, sc); if (way == null) continue;
                Sc = sc; X = S.Sx; Z = S.Sz; Gy = S.Y0; Dx = S.Dx; Dz = S.Dz; Tsc = S.Tsc; Age = 0; G = 1;
                Call(f, way, S.C); return true;
            }
            return false;
        }

        void End() { if (St != "home") Free(.4, .5); F = null; St = "off"; Cool = 380 + Rand() * 140; Hide(); }

        // the book in the resident's frame: 0 reading, 1 on the lap, 2 over the face, 3 closed in the hands
        static double[] Pose(double[] hf, int n) =>
            n == 0 ? M4.Mul(hf, M4.T(0, .22, .13), M4.RX(-1.1)) : n == 1 ? M4.Mul(hf, M4.T(0, .12, .13), M4.RX(-.35))
            : n == 2 ? M4.Mul(hf, M4.T(0, .375, .1), M4.RX(-Math.PI / 2)) : M4.Mul(hf, M4.T(0, .17, .12), M4.RX(-.5));

        public override void Update(double dt, double t)
        {
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 25; if (Ok() && Start(false)) Cool = 300; } return; }
            var f = F; double m = Reduced ? .4 : 1; bool near = NearCam(C) && CamDist() < 38;
            if (St == "home")
            {
                Age += dt; if (Gone || f.Rest || f.JobKind != null || f.CarryR != null || f.Load || f.State == "work" || Age > 8) G -= dt * 2;
                if (G <= 0) { End(); return; }
            }
            else if (St == "go") { if (Lost(dt)) { End(); return; } if (Arr) { W = 0; Sx = f.X; Sz = f.Z; Next("sit", 1.4); } }
            else if (Gone || f.State != "idle" || lands.Hidden(C) || land.Obj[C] != Flora.T_TREE || land.Bld[Sc] != 0) { End(); return; }
            else f.Wait = 99;
            U += dt;
            double e = Math.Min(1, U / Dur), tilt = 0, sit = 0, pk = 0, aR = .25, aL = .25, bg = 1, page = -1; int pa = -1, pb = -1, leaf = 0; string st = St;
            if (st == "go") bg = 0;
            else if (st == "sit")
            {
                double k = SStep(0, .5, e); f.X = Sx + (X - Sx) * k; f.Z = Sz + (Z - Sz) * k; sit = SStep(.45, 1, e); tilt = -.2 * SStep(.5, 1, e);
                pa = 3; pb = 0; pk = SStep(.7, 1, e); aR = .25 + (Math.PI - .25) * (1 - pk); aL = .25 * pk; bg = SStep(.55, .75, e);
                if (e >= 1) Next("read", 6.4);
            }
            else if (st == "read")
            {
                sit = 1; tilt = -.2 + .02 * Math.Sin(U * 1.3) * m; pa = 0;
                foreach (double at in PAGES) { double v = (U - at) / .55; if (v >= 0 && v <= 1) page = .25 + (Math.PI - .5) * SStep(0, 1, v); if (near && Due(at, dt)) Hiss(3200, 1900, .28, .014, 1.2); }
                if (e >= 1) Next("nod", 2.6);
            }
            else if (st == "nod")
            {
                sit = 1; tilt = -.2 + .16 * Math.Max(0, Math.Sin(e * Math.PI * 2.5)) * m * (1 - SStep(.8, 1, e)) - .08 * SStep(.8, 1, e);
                pa = 0; pb = 1; pk = SStep(.3, 1, e); aR = aL = .25 - .1 * pk;
                if (e >= 1) Next("sleep", 4.4);
            }
            else if (st == "sleep")
            {
                sit = 1; tilt = -.28 - .015 * Math.Sin(U * 1.9) * m; pa = 1; pb = 2; pk = SStep(0, .35, e); aR = aL = .15 + .4 * pk; if (near && (Due(.6, dt) || Due(1.6, dt) || Due(3.2, dt))) Hiss(170, 120, .7, .025, 2);   // it snores
                if (!Said && e > .3 && NearCam(C)) { Said = true; Tell("kng1", "Житель задремал под деревом: книга на лице"); }   // «Житель впервые задремал под деревом с книгой на лице»
                if (e >= 1) Next("leaf", 1.8);
            }
            else if (st == "leaf") { sit = 1; tilt = -.28 - .015 * Math.Sin(U * 1.9) * m; pa = 2; aR = aL = .55; leaf = 1; if (e >= 1) Next("wake", 1); }
            else if (st == "wake")
            {
                sit = 1; tilt = -.28 + .36 * SStep(0, .25, e) - .1 * SStep(.4, 1, e); pa = 2; pb = 0; pk = SStep(.1, .6, e); aR = aL = .55 - .3 * pk; leaf = 2; if (near && Due(.05 * Dur, dt)) Beep(520, .12, .02, "triangle", 760);
                if (e >= 1) Next("close", .8);
            }
            else if (st == "close")
            {
                sit = 1; tilt = -.02; pa = 0; pb = 3; pk = SStep(.2, 1, e); aR = .25 + (Math.PI - .25) * SStep(0, .5, e); aL = .25 * (1 - SStep(0, .5, e)); leaf = 3; if (near && Due(.45 * Dur, dt)) Beep(170, .08, .04, "sine", 120);
                if (e >= 1) Next("stand", 1);
            }
            else if (st == "stand") { sit = 1 - SStep(0, .8, e); pa = 3; aR = Math.PI; aL = 0; leaf = 3; }
            if (st == "home") { pa = 3; aR = Math.PI; aL = 0; leaf = 3; }
            if (f != null && st != "go" && st != "home") { Lean(f, Math.Atan2(Dx, Dz), tilt, dt); f.SitY = -.1 * sit; }
            if (st == "stand" && e >= 1) { Free(.4, .5); St = "home"; Age = 0; G = 1; }
            Hide(); if (f == null || st == "go") return;

            double g = Math.Max(.001, St == "home" ? G : 1) * Math.Max(.001, bg), x, y, z;
            if (St == "home") Folk.Drawn(f, out x, out y, out z); else { x = f.X + TerraMath.Wdx(f.X, f.Z); y = land.StandY(f.X, f.Z) + f.SitY; z = f.Z + TerraMath.Wdz(f.X, f.Z); }
            var hf = M4.Yxz(x, y, z, f.RotX, f.Rot, 0); var B = Pose(hf, pa);
            if (pb >= 0 && pk > 0) B = M4.Blend(B, Pose(hf, pb), pk);
            if (g < .999) B = M4.Mul(B, M4.S(g, g, g));
            Book.Add(M4.Mul(B, M4.T(0, .014 * SStep(2.6, Math.PI, aR), 0), M4.RZ(aR))); Book.Add(M4.Mul(B, M4.RY(Math.PI), M4.RZ(aL)));
            if (page >= 0) Page.Add(M4.Mul(B, M4.RZ(page)));
            if (leaf != 0) Leaf.Add(LeafAt(leaf, e, B));
        }
        static readonly double[] PAGES = { 1.4, 3.4, 5.2 };

        // the leaf: 1 spirals down onto the book B, 2 slides off it, 3 lies by the seat
        double[] LeafAt(int leaf, double e, double[] B)
        {
            double vx = B[4] * -.012 + B[8] * .012 + B[12], vy = B[5] * -.012 + B[9] * .012 + B[13], vz = B[6] * -.012 + B[10] * .012 + B[14], rx = 0, ry = 0;
            double gx = X + Dx * .3 + Dz * .12, gz = Z + Dz * .3 - Dx * .12, px = gx + TerraMath.Wdx(gx, gz), py = land.StandY(gx, gz) + .003, pz = gz + TerraMath.Wdz(gx, gz);
            if (leaf == 1)
            {
                double k = SStep(0, .88, e), top = Gy + .55 * Tsc, sw = (1 - k) * .1;
                if (e < .88)
                {
                    double ax = X + Dx * .65 + Dz * .25 + TerraMath.Wdx(X, Z) + Math.Sin(e * 9) * sw, az = Z + Dz * .65 - Dx * .25 + TerraMath.Wdz(X, Z) + Math.Cos(e * 7) * sw;
                    vx = ax + (vx - ax) * k; vy = top + (vy - top) * k; vz = az + (vz - az) * k; rx = .9 + .3 * Math.Sin(e * 11); ry = Math.Atan2(Dx, Dz) + .6 * Math.Sin(e * 7);
                }
            }
            else if (leaf == 2) { double k = SStep(.1, .7, e); vx += (px - vx) * k; vy += (py - vy) * k; vz += (pz - vz) * k; vy += .06 * Math.Sin(Math.PI * k); rx = k * 2; ry = k * 3; }
            else { vx = px; vy = py; vz = pz; ry = 3; }
            return M4.Yxz(vx, vy, vz, rx, ry, 0, St == "home" ? Math.Max(.001, G) : 1);
        }
    }
}
