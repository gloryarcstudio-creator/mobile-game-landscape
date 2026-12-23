// The scenes at a house's front (step U649): what hrStart, wnStart and rfStart share. A finished house within `Reach` of the view, not on stilts
// (those turn to the shore), whose place of work faces the camera and is on screen; the resident comes to the free cell of the row before it
// under that place, or one aside, at most one level off. hkDim gives a house's measures by its style and level.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public abstract class FrontScene : ResidentScene
    {
        // hkDim: the walls' foot and height, width and depth, the front's z, the roof's rise, half size and base
        public sealed class Dim
        {
            public readonly double Y = .09, H, W, D, Z, Rise, Hx, Hz, Base; public readonly int L;
            public Dim(string style, int lvl)
            {
                bool stone = style == "stone", forest = style == "forest"; L = Math.Max(1, Math.Min(3, lvl)); H = L > 1 ? 1.1 : .71; W = stone ? 1.42 : forest ? 1.13 : 1.3; D = forest ? 1.34 : 1.09;
                Z = D / 2 + .02; Rise = forest ? .86 : stone ? .48 : .63; Hx = (W + .32) / 2; Hz = (D + .28) / 2; Base = Y + H - .018;
            }
            // csRoofY: the roof of a gable house over a point; its slopes face ±x
            public double RoofY(double x, double z) => Base + Rise * Math.Max(0, 1 - Math.Abs(x) / Hx);
        }

        protected FrontScene(LandShape land, Lands lands, Construction sites, Folk folk, int seed) : base(land, lands, sites, folk, seed) { }

        public Func<Building, bool> Plain;             // a house that looks as hkDim measures it (null: any)
        public Func<Building, OwnHouse> Own;           // step U680: a house with a model of its own, whose windows and porch are known; null: the page's houses
        public Building B; public int Fc = -1;         // the house at work and the cell before it
        public double[] M;                             // where its mesh stands
        protected double[] G = new double[3];          // where the resident was drawn as the frame began (f.g.position)

        protected sealed class Front { public Building B; public Dim D; public double[] M; public int Fc; public double K; public OwnHouse Own; public double[] P; }
        // the places of work at a house with a model of its own: x, y, z from its origin, the way out of the wall (x, z), then what the scene likes
        protected virtual IEnumerable<double[]> Places(OwnHouse h) { yield break; }
        // where the resident stands at such a place, from the house's origin
        protected virtual double[] Before(double[] p) => new[] { p[0] + p[3] * Off, p[2] + p[4] * Off };
        protected abstract double Reach { get; }
        protected abstract double[] Aim(Dim d);        // the place of work from the house's origin
        protected abstract double Under(Dim d);        // x of where the resident stands at it, from the house's origin
        protected abstract double Off { get; }         // … and how far it stands before the front
        protected virtual bool Wary => false;          // +4 when something tall hides the cell before the house

        // the sum of the bends of the ground undone: from the world to the grid
        public static double[] Solve(double X, double Z) { double x = X, z = Z; for (int q = 0; q < 3; q++) { x = X - TerraMath.Wdx(x, z); z = Z - TerraMath.Wdz(x, z); } return new[] { x, z }; }

        protected List<Front> Fronts()
        {
            var L = new List<Front>(); double tx = CamX(), tz = CamZ(), px = CamPX(), pz = CamPZ(); var u = ToCam();
            foreach (var b in sites.List)
            {
                if (b.T != "house" || Construction.Stilt(b) || !b.Done || b.Ruin || lands.Hidden(land.Idx(b.I, b.J)) || Own == null && Plain != null && !Plain(b)) continue;
                double d = Hyp(b.I + 1 - tx, b.J + 1 - tz); if (d > Reach) continue;
                if (Own != null) { OwnFronts(b, d, L); continue; }
                var D = new Dim(b.Style, b.Lvl); var m = Evening.Origin(land, b.I, b.J); var a = Aim(D); double x = m[0] + a[0], y = m[1] + a[1], z = m[2] + a[2];
                double dx = px - x, dy = CamPY() - y, dz = pz - z; if (dz / Math.Sqrt(dx * dx + dy * dy + dz * dz) < .3) continue;
                if (Project != null) { var v = Project(x, y, z); if (v[2] >= 1 || Math.Abs(v[0]) > .85 || Math.Abs(v[1]) > .85) continue; }
                int fi = (int)Math.Floor(Solve(m[0] + Under(D), z + Off)[0]), fj = b.J + 2, h0 = land.Heights[land.Idx(b.I, b.J)], fc = -1;
                foreach (int di in ASIDE)
                {
                    if (!land.Inb(fi + di, fj)) continue;
                    int c = land.Idx(fi + di, fj); if (land.Bld[c] == 0 && !sites.WaterAt(c) && !lands.Hidden(c) && Math.Abs(land.Heights[c] - h0) <= 1) { fc = c; break; }
                }
                if (fc >= 0) L.Add(new Front { B = b, D = D, M = m, Fc = fc, K = d + (Wary && !Seen(fc, u[0], u[1]) ? 4 : 0) });
            }
            Sort(L, (p, q) => p.K - q.K); SeenFirst(L, 3, s => s.Fc); if (L.Count > 3) L.RemoveRange(3, L.Count - 3); return L;
        }
        static readonly int[] ASIDE = { 0, -1, 1 };

        // the same at a house with a model of its own: every place that the camera sees past the house itself, and the cell beyond the wall it is on
        void OwnFronts(Building b, double d, List<Front> L)
        {
            var h = Own(b); if (h == null) return; var m = Evening.Origin(land, b.I, b.J); var u = ToCam(); int h0 = land.Heights[land.Idx(b.I, b.J)];
            foreach (var p in Places(h))
            {
                double x = m[0] + p[0], y = m[1] + p[1], z = m[2] + p[2], dx = CamPX() - x, dy = CamPY() - y, dz = CamPZ() - z, look = (dx * p[3] + dz * p[4]) / Math.Sqrt(dx * dx + dy * dy + dz * dz); if (look < .25) continue;
                if (Project != null) { var v = Project(x, y, z); if (v[2] >= 1 || Math.Abs(v[0]) > .85 || Math.Abs(v[1]) > .85) continue; }
                if (h.Hides(p[0] + p[3] * .05, p[1], p[2] + p[4] * .05, CamPX() - m[0], CamPY() - m[1], CamPZ() - m[2])) continue;
                var s = Before(p); s = Solve(m[0] + s[0], m[2] + s[1]); bool front = Math.Abs(p[4]) >= Math.Abs(p[3]);
                int ci = front ? (int)Math.Floor(s[0]) : p[3] > 0 ? b.I + 2 : b.I - 1, cj = front ? p[4] > 0 ? b.J + 2 : b.J - 1 : (int)Math.Floor(s[1]);
                foreach (int o in ASIDE)
                {
                    int i = front ? ci + o : ci, j = front ? cj : cj + o; if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j); if (land.Bld[c] != 0 || sites.WaterAt(c) || lands.Hidden(c) || Math.Abs(land.Heights[c] - h0) > 1) continue;
                    L.Add(new Front { B = b, M = m, Fc = c, Own = h, P = p, K = d + (1 - look) * 3 + (Wary && !Seen(c, u[0], u[1]) ? 4 : 0) }); break;
                }
            }
        }

        // the three free residents nearest to a point, not on the cell itself, within 30
        protected List<Folk.Person> Near(double x, double z, int not)
        {
            if (not >= 0 && !InView(not % land.W + .5, not / land.W + .5)) return new List<Folk.Person>();   // step U683: the cell before the wall is asked, the wall itself is in the house
            var L = folk.People.FindAll(f => folk.SceneFree(f) && folk.CellOf(f) != not && Hyp(f.X - x, f.Z - z) < 30 && Comes(f, x, z, false));
            Sort(L, (p, q) => Hyp(p.X - x, p.Z - z) - Hyp(q.X - x, q.Z - z)); if (L.Count > 3) L.RemoveRange(3, L.Count - 3); return L;
        }

        // the house is gone or another stands there
        protected bool NoHouse => B == null || !sites.List.Contains(B) || !B.Done;
        public override bool Takes(int c) => c == C || St != "off" && c == Fc;

        protected void Begin() { if (F != null) Folk.Drawn(F, out G[0], out G[1], out G[2]); }
        // hvMat: something held at a point of the resident's frame
        protected double[] Held(double x, double y, double z) => M4.Mul(M4.T(G[0], G[1], G[2]), M4.RY(F.Rot), M4.RX(F.RotX), M4.T(x, y, z));
        // the sleeve from the shoulder nearer to what the hand is at
        protected double[] Arm(double x, double y, double z)
        {
            double side = (x - G[0]) * Math.Cos(F.Rot) - (z - G[2]) * Math.Sin(F.Rot) > 0 ? .075 : -.075; var h = Held(side, .27, .02);
            var a = new[] { h[12], h[13], h[14] }; double dx = x - a[0], dy = y - a[1], dz = z - a[2], l = Math.Sqrt(dx * dx + dy * dy + dz * dz);
            var m = M4.Stick(a, new[] { x, y, z }); if (l < .02) for (int i = 4; i < 7; i++) m[i] *= .02 / l;
            return m;
        }
        protected static double Ease(double u) => u * u * (3 - 2 * u);
    }
}
