// Flower wreaths (step U593), the prototype's updateWreath175 (WR, wrStart, wrDraw, wrRelease): by day (eve under .5), dry (rain under .15), the
// camera within 40. The place: open level ground within 7.5 of the view, off the shore, nothing tall toward the camera, best away from trees and
// buildings. Fourteen field flowers grow there and two residents come (CompanyScene): go → place 1 s (.2 aside of the middle, across the view) →
// pick (each bends to its five flowers, the blossoms fly to the chest) → weave 6 s (ten blossoms on a green ring) → crown 1.4 s (each puts the
// wreath on the other's head) → joy 1.6 s (two hops) → left: they go about with the wreaths on for 90 s, the other flowers stay 60 s → off. The
// first wreaths near the view go in the chronicle, with a message, later ones have a message at most every 150 s. The sounds are not ported,
// their random is kept. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class WreathMakers : CompanyScene
    {
        public static readonly string[] STATES = { "off", "go", "place", "pick", "weave", "crown", "joy", "left" };
        public const int NF = 14, EACH = 5;
        protected override string Hook => "wreath175";
        static readonly double[][] COL = { Evening.Lin(0xf6f4ec), Evening.Lin(0xf2c81e), Evening.Lin(0x5a7ae0), Evening.Lin(0xe88aa8) };   // daisies, dandelions, cornflowers, pinks
        public sealed class Flower { public double X, Z, Wx, Wz, Y, Ry, T; public int Col, St, Who = -1; }   // St: 0 it grows, 1 its blossom flies to the hands of Who, 2 picked
        public readonly List<Flower> Flowers = new List<Flower>();
        public readonly int[] Picked = new int[2], Now = { -1, -1 }; public readonly double[] Pu = new double[2], Sx2 = new double[2], Sz2 = new double[2];   // each: flowers picked, the one it bends to, its clock, its place
        public int Woven; public double Left;          // blossoms on the rings; since they were let go
        sealed class Wreath { public Folk.Person F; public int By; public double Until; }
        readonly List<Wreath> worn = new List<Wreath>(); public int Worn => worn.Count;
        readonly Dictionary<Folk.Person, double[]> body = new Dictionary<Folk.Person, double[]>();   // how each stands as the frame begins
        double vx, vz = 1, toldAt = -1e9;
        public readonly Part Stem, Ring, Bloom;

        public WreathMakers(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 175) : base(land, lands, sites, folk, seed)
        {
            Cool = 70; Stem = NewPart("rs_wr_stem", 16, false); Ring = NewPart("rs_wr_ring", 2, true); Bloom = NewTinted("rs_wr_bloom", 40, false);
        }

        protected override bool Grassy => true;
        public override bool Ok() => EveNow < .5 && !(Wet > .15) && CamDist() < 40;   // wrOk

        public override bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var u = ToCam(); double tx = CamX(), tz = CamZ(); var L = new List<double[]>();   // score, cell
            for (int j = (int)Math.Floor(tz) - 8; j <= (int)Math.Floor(tz) + 8; j++)
                for (int i = (int)Math.Floor(tx) - 8; i <= (int)Math.Floor(tx) + 8; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j); double k = Hyp(i + .5 - tx, j + .5 - tz); if (k > 7.5 || !PlCell(c) || folk.IsShore(c) || SceneNear != null && SceneNear(i + .5, j + .5, 2)) continue;
                    if (Array.Exists(DIRS, q => !land.Inb(i + q[0], j + q[1]) || land.Heights[land.Idx(i + q[0], j + q[1])] != land.Heights[c]) || !Seen(c, u[0], u[1])) continue;
                    for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) { if (!land.Inb(i + di, j + dj)) continue; int n = land.Idx(i + di, j + dj); if (land.Obj[n] == Flora.T_TREE || land.Bld[n] != 0) k += 3; }
                    k -= 5 * Glades.Rich(land, c, out _);      // step U984: best among the poppies and cornflowers
                    L.Add(new[] { k, c });
                }
            Sort(L, (a, b) => a[0] - b[0]); SeenFirst(L, 6, s => (int)s[1]);
            for (int s = 0; s < L.Count && s < 6; s++)
            {
                int c = (int)L[s][1]; double cx = c % land.W + .5, cz = c / land.W + .5; close.Clear(); foreach (var f in folk.People) if (Hyp(f.X - cx, f.Z - cz) < 25 && Comes(f, cx, cz) && folk.SceneFree(f)) close.Add(f);
                Sort(close, (a, b) => Hyp(a.X - cx, a.Z - cz) - Hyp(b.X - cx, b.Z - cz)); Band.Clear(); var paths = new List<List<int>>();
                for (int k = 0; k < close.Count && k < 8 && Band.Count < 2; k++) { var way = folk.PathTo(folk.CellOf(close[k]), c, 40); if (way != null && way.Count >= 1 && way.Count <= 40) { Band.Add(close[k]); paths.Add(way); } }
                if (Band.Count < 2) { Band.Clear(); continue; }
                C = c; X = cx; Z = cz; vx = u[0]; vz = u[1]; Woven = 0; Left = 0; worn.Clear();
                for (int k = 0; k < 2; k++) { double side = k == 0 ? -.2 : .2; Sx2[k] = cx + vz * side; Sz2[k] = cz - vx * side; Picked[k] = 0; Now[k] = -1; Pu[k] = k == 0 ? 0 : -.4; }
                Flowers.Clear();
                for (int n = 0; Flowers.Count < NF && n < 400; n++)
                {
                    double a = Rand() * 6.283, r = Math.Sqrt(Rand()) * .44, x = cx + Math.Cos(a) * r, z = cz + Math.Sin(a) * r;
                    if (Math.Min(Hyp(x - Sx2[0], z - Sz2[0]), Hyp(x - Sx2[1], z - Sz2[1])) < .13 || Flowers.Exists(o => Hyp(o.X - x, o.Z - z) < .08)) continue;
                    Flowers.Add(new Flower { X = x, Z = z, Wx = x + TerraMath.Wdx(x, z), Wz = z + TerraMath.Wdz(x, z), Y = land.StandY(x, z), Col = Flowers.Count % 4, Ry = Rand() * 6.28 });
                }
                for (int k = 0; k < 2; k++)
                {
                    var near = Flowers.FindAll(o => o.Who < 0); double hx = Sx2[k], hz = Sz2[k]; Sort(near, (a, b) => Hyp(a.X - hx, a.Z - hz) - Hyp(b.X - hx, b.Z - hz));
                    for (int e = 0; e < near.Count && e < EACH; e++) near[e].Who = k;
                }
                SetOff(paths); return true;
            }
            return false;
        }

        void Release(bool crowned, double t)           // wrRelease
        {
            for (int k = 0; k < Band.Count; k++) { var f = Band[k]; if (!folk.People.Contains(f)) continue; Free(f, .5, 1); if (crowned) worn.Add(new Wreath { F = f, By = 1 - k, Until = t + 90 }); }
            Band.Clear(); Here = new bool[0]; St = "left"; Left = 0; foreach (var o in Flowers) if (o.St == 1) o.St = 2;
        }
        protected override void End() => Release(false, 0);

        void Face(Folk.Person f, double x, double z, double dt) => f.Rot += Wrap(Math.Atan2(x - f.X, z - f.Z) - f.Rot) * Math.Min(1, dt * 6);   // wrFace
        double[] Chest(Folk.Person f) { var b = body[f]; return new[] { b[12] + Math.Sin(f.Rot) * .15, b[13] + .19, b[14] + Math.Cos(f.Rot) * .15 }; }   // wrChest
        double[] Head(Folk.Person f) => M4.Mul(body[f], M4.T(0, .425, 0), M4.RX(.1));   // wrHead
        void Put(double[] m, int blooms, int first, double spin)   // wrWreath
        {
            Ring.Add(m); for (int k = 0; k < blooms; k++) { double a = k * .6283 + spin; Bloom.In(COL[(k + first) % 4]).Put(m, M4.T(Math.Cos(a) * .063, .009, Math.Sin(a) * .063)); }
        }
        void Draw(double t)                            // wrDraw
        {
            Hide();
            foreach (var o in Flowers)
            {
                if (o.St == 0) { var r = M4.RY(o.Ry); Stem.Put(M4.T(o.Wx, o.Y, o.Wz), r); Bloom.In(COL[o.Col]).Put(M4.T(o.Wx, o.Y + .078, o.Wz), r); }
                else if (o.St == 1)
                {
                    if (o.Who >= Band.Count) { o.St = 2; continue; }
                    var h = Chest(Band[o.Who]); double k = Math.Min(1, o.T); Bloom.In(COL[o.Col]).Put(M4.T(o.Wx + (h[0] - o.Wx) * k, o.Y + .078 + (h[1] - o.Y - .078) * k + Math.Sin(Math.PI * k) * .08, o.Wz + (h[2] - o.Wz) * k), M4.RY(o.Ry));
                }
            }
            if (St == "weave" || St == "crown" || St == "joy")
                for (int k = 0; k < 2; k++)
                {
                    Folk.Person f = Band[k], g = Band[1 - k]; var h = Chest(f); double spin = t * .8 + k * 1.7; if (St == "weave") { Put(M4.Yxz(h[0], h[1], h[2], -.6, f.Rot, 0), Woven, k * 2, spin); continue; }
                    double e = St == "joy" ? 1 : Math.Min(1, U / 1.4), q = e * e * (3 - 2 * e); var m = Head(g); if (e >= 1) { Put(m, 10, k * 2, 0); continue; }
                    Put(M4.Yxz(h[0] + (m[12] - h[0]) * q, h[1] + (m[13] - h[1]) * q + Math.Sin(Math.PI * q) * .14, h[2] + (m[14] - h[2]) * q, -.6 + .7 * q, f.Rot + Wrap(g.Rot - f.Rot) * q, 0), 10, k * 2, spin * (1 - q));
                }
            foreach (var w in worn) Put(Head(w.F), 10, w.By * 2, 0);
        }

        public override void Update(double dt, double t)
        {
            worn.RemoveAll(w => !folk.People.Contains(w.F) || t > w.Until);
            if (St == "off") { Hide(); if ((Cool -= dt) <= 0) Cool = Start(false) ? 200 + Rand() * 120 : 25; return; }
            bool gone = land.Bld[C] != 0 || land.Obj[C] != 0 || lands.Hidden(C) || sites.WaterAt(C), lost = false; body.Clear();
            foreach (var w in worn) body[w.F] = Body(w.F, true);
            if (St == "left") { Left += dt; if (gone || Left > 60) Flowers.Clear(); if (Flowers.Count == 0 && worn.Count == 0) { St = "off"; Hide(); } else Draw(t); return; }
            for (int k = 0; k < Band.Count; k++) { var f = Band[k]; if (!folk.People.Contains(f) || (Here[k] ? f.State != "idle" : St != "go" || f.Next != Hook)) lost = true; else body[f] = Body(f, true); }
            if (gone || lost || St == "go" && (W += dt) > 60) { Release(false, t); Draw(t); return; }
            U += dt;
            if (St == "go") { if (Here[0] && Here[1]) { St = "place"; U = 0; Ax = new[] { Band[0].X, Band[1].X }; Az = new[] { Band[0].Z, Band[1].Z }; } }
            else if (St == "place")
            {
                double q = Math.Min(1, U); for (int k = 0; k < 2; k++) { var f = Band[k]; f.X = Ax[k] + (Sx2[k] - Ax[k]) * q; f.Z = Az[k] + (Sz2[k] - Az[k]) * q; Face(f, Sx2[1 - k], Sz2[1 - k], dt); }
                if (q >= 1) { St = "pick"; U = 0; }
            }
            else if (St == "pick") { int done = 0; for (int k = 0; k < 2; k++) if (Pick(k, dt)) done++; if (done == 2) { St = "weave"; U = 0; Woven = 0; } }
            else if (St == "weave")
            {
                Woven = Math.Min(10, (int)Math.Floor(U / 5.5 * 10)); for (int k = 0; k < 2; k++) { var f = Band[k]; Face(f, Band[1 - k].X + vx * .35, Band[1 - k].Z + vz * .35, dt); f.RotX = .12 + Math.Sin(t * 3 + k) * .03; }
                if (U >= 6) { St = "crown"; U = 0; Woven = 10; }
            }
            else if (St == "crown")
            {
                double e = Math.Min(1, U / 1.4); foreach (var f in Band) f.RotX = .22 * Math.Sin(Math.PI * e);
                if (U >= 1.4)
                {
                    St = "joy"; U = 0; if (NearCam(C) && CamDist() < 34) { Beep(784, .12, .018, "triangle"); Beep(988, .12, .018, "triangle", 0, .14); Beep(1175, .22, .018, "triangle", 0, .28); }
                    if (NearCam(C) && CamDist() < 34 && (ChronOnce == null || ChronOnce("wreath1") || t - toldAt > 150)) { toldAt = t; Say("Жители сплели венки и надели их друг другу"); }   // «Летом жители впервые сплели венки из полевых цветов»
                }
            }
            else
            {
                for (int k = 0; k < 2; k++) { var f = Band[k]; f.RotX *= 1 - Math.Min(1, dt * 6); f.SitY = .07 * Math.Abs(Math.Sin((U + k * .1) * Math.PI / .4)); }
                if (U >= 1.6) Release(true, t);
            }
            Draw(t);
        }

        // one picks its flowers; true when it has all of them
        bool Pick(int k, double dt)
        {
            var f = Band[k];
            if (Now[k] < 0)
            {
                if (Picked[k] >= EACH) { f.RotX *= 1 - Math.Min(1, dt * 6); Face(f, Sx2[1 - k], Sz2[1 - k], dt); return true; }
                double bd = 1e9; for (int n = 0; n < Flowers.Count; n++) { var a = Flowers[n]; if (a.Who != k || a.St != 0) continue; double d = Hyp(a.X - f.X, a.Z - f.Z); if (d < bd) { bd = d; Now[k] = n; } }
                if (Now[k] < 0) { Picked[k] = EACH; return false; }
                Pu[k] = Math.Min(Pu[k], 0);
            }
            var o = Flowers[Now[k]]; Pu[k] += dt; double u = Pu[k]; if (u < 0) return false;
            Face(f, o.X, o.Z, dt); f.RotX = .5 * (u < .55 ? Math.Sin(Math.Min(1, u / .45) * Math.PI / 2) : Math.Max(0, 1 - (u - .55) / .45));
            if (u >= .5 && o.St == 0) { o.St = 1; o.T = 0; if (NearCam(C) && CamDist() < 30) Beep(1800 + Rand() * 300, .04, .006, "sine", 1400); }
            if (o.St == 1) { o.T += dt / .35; if (o.T >= 1) o.St = 2; }
            if (u >= 1.15) { Picked[k]++; Now[k] = -1; Pu[k] = -Rand() * .2; if (o.St == 1) o.St = 2; }
            return false;
        }
    }
}
