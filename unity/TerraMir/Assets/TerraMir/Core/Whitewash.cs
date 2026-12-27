// Whitewashing trunks (step U663), the prototype's updateLime124 (WT, wtPick, wtGoTo, wtBands): by day (eve under .4) in the first half of the summer, not in
// rain over .2, the camera within 40 (on the page in spring, which this game does not have). A tree within 6 of the view that is not marked for clearing
// or taken by a lumberjack, nearest to the view (an orchard or fruit tree 2.5 sooner), gets the nearest free resident within 30 with a way of at most 40
// steps. It carries a bucket of lime to the tree, stands beside the trunk so that the camera sees both, and brushes up and down for 6.5 s while the white
// band grows; 7.6 s at a tree, two or three trees one after another, each next one within 4. The bands stay as long as their trees stand; the page takes
// them away in winter, here the oldest gives way when there are 40. The first time goes in the chronicle, with a message. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Whitewash : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "paint" };
        const int MOST = 40;                           // WT_MAX
        protected override string Hook => "lime";
        public sealed class Band { public int C; public double K; }   // a tree and how high its band is, 0..1
        public readonly List<Band> Bands = new List<Band>();   // WT.done
        public Func<int, bool> Suits;                  // a tree whose trunk can wear the band (null: any)
        public double E; public int Left, Strokes;     // the time at this tree; trees to go; WT.strokes
        double ux, uz; int beat = -1;                  // which side of the trunk it stands on; the stroke last heard
        public readonly Part White, Bucket, Brush;
        // step U1009: the lime lies on the trunk as it is drawn, bent and with its roots (Core/Boles); while it is being painted it grows by stages
        public static readonly string[] TREES = { "meadow", "blossom" }; public const int STAGES = 5; public const double HIGH = .26; public static readonly double[] LIME = Evening.Lin(0xf0ece0);
        public static string Coat(string kind, int stage) => "own_lime_" + kind + stage; readonly Part[,] coats;

        public Whitewash(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 124) : base(land, lands, sites, folk, seed)
        {
            if (land.ArtRevision >= 455) { coats = new Part[TREES.Length, STAGES]; for (int k = 0; k < TREES.Length; k++) for (int q = 0; q < STAGES; q++) coats[k, q] = NewPart(Coat(TREES[k], q), q == STAGES - 1 ? MOST : 2, false); }
            Cool = 60; White = NewPart("rs_lw_band", MOST, false); Bucket = NewPart("rs_lw_bucket", 1, false); Brush = NewPart("rs_lw_brush", 1, false);
        }

        public bool Ok() => Summer < .6 && EveNow < .4 && !(Wet > .2);
        static bool Wood(int o) => o == Flora.T_TREE || o == Flora.T_ORCHARD || o == Flora.T_FRUIT;
        bool Tree(int c) => Wood(land.Obj[c]) && !lands.Hidden(c) && folk.Mark[c] == 0 && !folk.Reserved.Contains(c);   // wtTree
        bool Has(int c) => Bands.Exists(b => b.C == c);
        double[] Trunk(int c) { var t = TrunkAt(c); if (land.Obj[c] != Flora.T_TREE) t[2] = (.85 + TerraMath.Hash(c % land.W + 13, c / land.W + 29) * .4) * 1.05; return t; }   // wtTop

        int Pick(double x, double z, int R, bool any)   // wtPick
        {
            int best = -1, ci = (int)Math.Floor(x), cj = (int)Math.Floor(z); double least = 1e9;
            for (int j = cj - R; j <= cj + R; j++)
                for (int i = ci - R; i <= ci + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j); if (!Tree(c) || Has(c) || Suits != null && !Suits(c) || Held(c)) continue;
                    double k = Hyp(i + .5 - x, j + .5 - z) + (land.Obj[c] == Flora.T_TREE ? 2.5 : 0) + (any ? 0 : Hyp(i + .5 - CamX(), j + .5 - CamZ()) * .3); if (k < least && Hid(c)) k += 12; if (k < least) { least = k; best = c; }
                }
            return best;
        }

        bool GoTo(Folk.Person f, int c)                // wtGoTo
        {
            var way = WayTo(f, c); if (way == null) return false;
            St = "go"; F = f; Arr = false; C = c; W = 0; folk.Send(f, way, Hook); return true;
        }

        public bool Start(bool any)
        {
            if (St != "off" || !any && CamDist() > 40) return false;
            int c = Pick(CamX(), CamZ(), any ? 10 : 6, false); if (c < 0) return false;
            var f = Nearest(c % land.W + .5, c / land.W + .5, 30); if (f == null) return false;
            Left = 2 + (int)Math.Floor(Rand() * 2); if (!GoTo(f, c)) return false;
            Said = false; K++; return true;
        }

        void End() { Free(.6, 1); F = null; St = "off"; Bucket.N = Brush.N = 0; }

        void Draw()                                    // wtBands
        {
            for (int k = 0; k < Bands.Count; k++)
            {
                var b = Bands[k]; if (!Wood(land.Obj[b.C])) { Bands.RemoveAt(k--); continue; }
                if (lands.Hidden(b.C) || b.K <= .01) continue;
                if (land.Boles != null && Array.IndexOf(TREES, Boles.Kind(land, b.C)) is int kind && kind >= 0 && land.Boles.Knows(TREES[kind]))
                {
                    int stage = Math.Min(STAGES - 1, (int)(b.K * STAGES)); var p = Flora.Place(land, b.C, 1); double s = Trunk(b.C)[2] * land.Young(b.C); coats[kind, stage].Put(M4.T(p.X, p.Y, p.Z), M4.RY(p.Rot), M4.S(s, s * Math.Min(1, b.K * STAGES / (stage + 1)), s)); continue;
                }
                var t = Trunk(b.C); var w = Wl(t[0], t[1]); double wide = t[2] * (land.Obj[b.C] == Flora.T_TREE ? 1 : .8); White.Put(M4.T(w[0], land.CurY[b.C], w[1]), M4.S(wide, t[2] * b.K, wide));
            }
        }

        public override void Update(double dt, double t)
        {
            Hide(); Draw();
            if (St == "off") { if (Ok() && (Cool -= dt) <= 0) Cool = Start(false) ? 150 + Rand() * 90 : 25; return; }
            W += dt; bool own = !Gone && Tree(C); var band = Bands.Find(b => b.C == C);
            if (Gone || W > 60 || (St == "go" ? !Arr && F.Next != Hook || !own : F.State != "idle" || !own && band == null)) { End(); return; }
            Folk.Drawn(F, out double fx, out double fy, out double fz); var tree = Trunk(C); var at = Wl(tree[0], tree[1]);
            if (St == "go")
            {
                if (!Arr) { Bucket.Add(M4.Yxz(fx - Math.Cos(F.Rot) * .15, fy + .06, fz + Math.Sin(F.Rot) * .15, 0, F.Rot, 0)); return; }
                Arr = false; St = "paint"; E = 0; Sx = F.X; Sz = F.Z; if (Bands.Count >= MOST) Bands.RemoveAt(0); Bands.Add(band = new Band { C = C });
                double dx = CamPX() - at[0], dz = CamPZ() - at[1], l = Hyp(dx, dz); if (l == 0) l = 1; int side = TerraMath.Hash(C, 3) < .5 ? 1 : -1;
                ux = -dz / l * side * .8 + dx / l * .6; uz = dx / l * side * .8 + dz / l * .6; l = Hyp(ux, uz); if (l == 0) l = 1; ux /= l; uz /= l;
            }
            Paint(F, band, tree, at, fx, fy, fz, dt);
        }

        void Paint(Folk.Person f, Band band, double[] tree, double[] at, double fx, double fy, double fz, double dt)
        {
            double e = E += dt, sc = tree[2], gx = at[0] + ux * (.2 + .1 * sc), gz = at[1] + uz * (.2 + .1 * sc), k = Math.Min(1, e / .4), s = k * k * (3 - 2 * k), face = Math.Atan2(at[0] - gx, at[1] - gz), sn = Math.Sin(face), cs = Math.Cos(face);
            f.X = Sx + (gx - Sx) * s; f.Z = Sz + (gz - Sz) * s; f.Rot = face;
            double work = Math.Max(0, e - .6), up = work * 2.2; band.K = Math.Min(1, work / 6.5); int stroke = (int)Math.Floor(up); up = .5 - .5 * Math.Cos(up * Math.PI * 2);
            double hand = .08 + (.06 + .15 * band.K) * up; bool busy = e > .5 && e < 7.2, near = NearCam(C); f.RotX = busy ? band.K < .5 ? .35 - .15 * up : .15 : 0;
            if (stroke != beat && e > .6 && e < 7.1) { beat = stroke; Strokes++; if (near) { double tone = 1800 + Rand() * 400; Beep(tone, .09, .0015, "sawtooth", 900); } }
            if (busy)
            {
                var from = new[] { fx + sn * .1, fy + .2, fz + cs * .1 }; var to = new[] { at[0] - sn * (.1 * sc), land.StandY(at[0], at[1]) + hand * sc, at[1] - cs * (.1 * sc) };
                land.Boles?.Cling(C, sc, hand * sc, .1 * sc, at[0], at[1], ref to[0], ref to[2]); Brush.Put(M4.Look(from, to), M4.RY(Math.PI));
            }
            double bx = gx + cs * .16, bz = gz - sn * .16; Bucket.Add(M4.Yxz(bx, land.StandY(bx, bz), bz, 0, face, 0));
            if (!Said && e > 2 && near) { Said = true; Tell("lime1", "Житель белит стволы деревьев"); }   // «Жители впервые побелили стволы деревьев»
            if (e <= 7.6) return;
            f.RotX = 0; band.K = 1; Left--; Brush.N = 0; int next = Left > 0 ? Pick(tree[0], tree[1], 4, true) : -1; if (next < 0 || !GoTo(f, next)) End();
        }
    }
}
