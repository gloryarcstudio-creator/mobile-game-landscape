// Two trees to hang something between (step U553), the prototype's trpPair: the hammock (GMK) and the tightrope (TRP) use it.
// Among the grown free trees within 7 cells of the view it takes every ordered pair on one level 1.8–2.8 apart, the line at an angle
// to the view (|d·u| ≤ .8), level free ground under it (no building, object, rock, water, stairs, bridge, off level by .04 at most),
// a free cell cn next to tree 1, at least .8 of rope, no tree or building in front of it within 2.8 toward the camera, its middle well
// on screen. Scored by distance to the view (×.6) and the camera (×.3), the angle (×5 off .6), +6 when something tall stands before it,
// +1.5 a resident within 1.2, +8 a building, +4 an object on the line toward the camera; the best comes first.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class TreePairs
    {
        public sealed class Pair
        {
            public int C1, C2, Cn;                     // the trees' cells, the free cell by tree 1
            public double K, Ax, Az, Bx, Bz;           // the score, the trunks
            public double Dx, Dz, Y0, R1, R2;          // from tree 1 to tree 2, the ground, the trunks' radii at the rope
        }

        const double TRP_H = .24;
        public Func<int, bool> TreeOk;                 // nbTree: no other scene uses the tree (null: any grown one)
        public Func<int, bool> Busy;                   // a cell another scene or the building being placed holds (null: none)
        public Func<double> CamX = () => 0, CamZ = () => 0, CamPX = () => 0, CamPZ = () => 30;
        public Func<double, double, double, double[]> Project;

        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Folk folk; readonly Squirrels sqs;

        public TreePairs(LandShape land, Lands lands, Construction sites, Folk folk, Squirrels sqs)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.folk = folk; this.sqs = sqs;
        }

        static double Hyp(double a, double b) => TerraMath.JsHypot(a, b);
        static double Rad(double s) => (.15 - .075 * (TRP_H / s + .025) / 1.05) * s;   // trpR
        public int CellAt(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); return land.Inb(i, j) ? land.Idx(i, j) : -1; }
        bool Held(int c) => Busy != null && Busy(c);

        // nbU: from the view toward the camera
        public double[] U()
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = Hyp(dx, dz); if (l == 0) l = 1;
            return new[] { dx / l, dz / l };
        }

        // nbTree
        bool Tree(int c)
        {
            double g = folk.GrowS[c]; if (g == 0) g = 1;
            return land.Obj[c] == Flora.T_TREE && !lands.Hidden(c) && folk.Mark[c] == 0 && !folk.Reserved.Contains(c) && g > .9 && (TreeOk == null || TreeOk(c));
        }

        // lvFree
        bool Free(int c, int h) => c >= 0 && land.Heights[c] == h && land.Bld[c] == 0 && land.Obj[c] == 0 && !land.Thorny(c) && land.Rock[c] == 0 && !sites.WaterAt(c) && !lands.Hidden(c)
            && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && !Held(c);

        // vkSeen
        bool Seen(int c, double ux, double uz)
        {
            int i = c % land.W, j = c / land.W;
            for (double st = .7; st <= 3.2; st += .5) { int q = CellAt(i + .5 + ux * st, j + .5 + uz * st); if (q >= 0 && (land.Bld[q] != 0 || land.Obj[q] == Flora.T_TREE)) return false; }
            return true;
        }

        public List<Pair> Find(bool any)
        {
            var u = U(); double px = CamPX(), pz = CamPZ(); var L = new List<Pair>();
            var T = sqs.Trees((int)Math.Floor(CamX()), (int)Math.Floor(CamZ()), 7).FindAll(Tree);
            foreach (int c1 in T)
                foreach (int c2 in T)
                {
                    if (c1 == c2 || land.Heights[c1] != land.Heights[c2]) continue;
                    double[] A = sqs.TrunkAt(c1), B = sqs.TrunkAt(c2); double D = Hyp(B[0] - A[0], B[1] - A[1]);
                    if (D < 1.8 || D > 2.8) continue;
                    double dx = (B[0] - A[0]) / D, dz = (B[1] - A[1]) / D, al = Math.Abs(dx * u[0] + dz * u[1]);
                    if (al > .8) continue;
                    double y0 = land.CurY[c1], r1 = Rad(A[2]), r2 = Rad(B[2]); bool ok = true; int cn = -1;
                    for (double q = r1; q <= D - r2; q += .1)
                    {
                        double x = A[0] + dx * q, z = A[1] + dz * q; int c = CellAt(x, z);
                        if (c < 0) { ok = false; break; }
                        if (c == c1 || c == c2) continue;
                        if (cn < 0) cn = c;
                        if (land.Bld[c] != 0 || land.Obj[c] != 0 || land.Rock[c] != 0 || sites.WaterAt(c) || lands.Hidden(c) || land.StairCell[c] != 0 || land.BridgeAt[c] != 0
                            || land.Heights[c] != land.Heights[c1] || Held(c) || Math.Abs(land.StandY(x, z) - y0) > .04) { ok = false; break; }
                    }
                    if (!ok || cn < 0 || !Free(cn, land.Heights[c1])) continue;
                    if (D - r1 - r2 - .24 < .8) continue;
                    double mx = (A[0] + B[0]) / 2, mz = (A[1] + B[1]) / 2; int mc = CellAt(mx, mz); bool front = false;
                    for (double st = .6; st <= 2.8 && !front; st += .4)
                        for (int lo = -1; lo <= 1; lo++)
                        {
                            int q = CellAt(mx + u[0] * st - dz * (lo * .7), mz + u[1] * st + dx * (lo * .7));
                            if (q >= 0 && q != c1 && q != c2 && (land.Obj[q] == Flora.T_TREE || land.Bld[q] != 0)) { front = true; break; }
                        }
                    if (front) continue;
                    if (!any)
                    {
                        var v = Project != null ? Project(mx + TerraMath.Wdx(mx, mz), y0 + .35, mz + TerraMath.Wdz(mx, mz)) : new double[] { 0, 0, 0 };
                        if (v[2] >= 1 || Math.Abs(v[0]) > .75 || Math.Abs(v[1]) > .7) continue;
                    }
                    int crowd = 0; foreach (var f in folk.People) if (Hyp(f.X - mx, f.Z - mz) < 1.2) crowd++;
                    double k = Hyp(mx - CamX(), mz - CamZ()) * .6 + Hyp(mx - px, mz - pz) * .3 + Math.Abs(al - .6) * 5 + (Seen(mc, u[0], u[1]) ? 0 : 6) + crowd * 1.5;
                    for (double st = .7; st <= 3.2; st += .5)
                    {
                        int q = CellAt(mx + u[0] * st, mz + u[1] * st);
                        if (q >= 0 && land.Bld[q] != 0) k += 8; else if (q >= 0 && land.Obj[q] != 0 && q != c1 && q != c2) k += 4;
                    }
                    L.Add(new Pair { C1 = c1, C2 = c2, Cn = cn, K = k, Ax = A[0], Az = A[1], Bx = B[0], Bz = B[1], Dx = dx, Dz = dz, Y0 = y0, R1 = r1, R2 = r2 });
                }
            for (int a = 1; a < L.Count; a++) { var v = L[a]; int p = a - 1; while (p >= 0 && L[p].K - v.K > 0) { L[p + 1] = L[p]; p--; } L[p + 1] = v; }   // stable, as JS sort
            return L;
        }
    }
}
