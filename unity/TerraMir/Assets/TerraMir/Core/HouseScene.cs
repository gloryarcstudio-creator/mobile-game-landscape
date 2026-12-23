// The resident scenes on a cell round a house (step U571): what phtStart, rzbStart and ntsStart share. A free open cell of the ring round a
// finished house within 12 of the view and on screen, not before its door, not within 3.2 of a hall. Scored by the distance to the camera
// (×.3) and to the view (×.6), +6 when something tall hides it, +1.5 a resident within 1.2, +2 for each place of the props that is not
// level, +3 a tree around, +8 a building and +4 anything else toward the camera. The frame: the cell's centre, z toward the camera. The
// scene ends with "left": the resident is free, what was made stays 150 s or until the view is over 25 away, then shrinks in .8 s.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public abstract class HouseScene : ResidentScene
    {
        public double Age, G = 1;                      // of what is left behind: its time and its size
        protected double Grown = 1;                    // the props' size this frame

        protected HouseScene(LandShape land, Lands lands, Construction sites, Folk folk, int seed) : base(land, lands, sites, folk, seed) { }

        public sealed class Site { public int C, Mx = 1; public double K, Ox; }
        public abstract bool Ok();
        protected abstract double[][] Props { get; }   // the places that should be level
        protected virtual bool Fits(Site s, Func<double, double, double> off) => true;   // off: how far a point of the frame is from the cell's height
        protected virtual bool Shut => false;          // a building or a tree right before the cell rules it out
        protected virtual void Taken(Site s) { }
        protected virtual double Called => 300;        // the pause once a resident is called
        protected abstract double Pause { get; }       // … and after the scene, plus up to 120

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var u = ToCam(); double px = CamPX(), pz = CamPZ(), tx = CamX(), tz = CamZ(), ry = Math.Atan2(u[0], u[1]), sn = Math.Sin(ry), cs = Math.Cos(ry); var L = new List<Site>();
            var halls = sites.List.FindAll(b => (b.T == "hall" || b.T == "nhall") && b.Done);
            foreach (var b in sites.List)
            {
                if (b.T != "house" || !b.Done || b.Ruin || lands.Hidden(land.Idx(b.I, b.J)) || !(Hyp(b.I + 1 - tx, b.J + 1 - tz) < 12)) continue;
                if (!any && !OnView(b.I + 1, land.StandY(b.I + 1, b.J + 1), b.J + 1, .85, .85)) continue;
                for (int j = b.J - 1; j <= b.J + 2; j++)
                    for (int i = b.I - 1; i <= b.I + 2; i++)
                    {
                        if (!land.Inb(i, j)) continue;
                        int c = land.Idx(i, j); if (!sites.InRing(c, b) || j == b.J + 2 && (i == b.I || i == b.I + 1) || !PlCell(c) || L.Exists(q => q.C == c)) continue;
                        double cx = i + .5, cz = j + .5; if (halls.Exists(h => { int g = Construction.Big(h.T) ? 2 : 1; return Hyp(cx - h.I - g, cz - h.J - g) < 3.2; })) continue;
                        double y0 = land.StandY(cx, cz); double Off(double lx, double lz) => Math.Abs(land.StandY(cx + lx * cs + lz * sn, cz - lx * sn + lz * cs) - y0);
                        var S = new Site { C = c }; if (!Fits(S, Off)) continue;
                        double k = Hyp(cx - px, cz - pz) * .3 + Hyp(cx - tx, cz - tz) * .6 + (Seen(c, u[0], u[1]) ? 0 : 6) + Crowd(cx, cz, 1.2) * 1.5;
                        foreach (var p in Props) if (Off(p[0] * S.Mx + S.Ox, p[1]) > .03) k += 2;
                        k += Math.Abs(S.Ox) * 5;
                        for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) if (land.Inb(i + di, j + dj) && land.Obj[land.Idx(i + di, j + dj)] == Flora.T_TREE) k += 3;
                        k += Bonus(i, j);
                        if (Shut) { if (!Before(cx, cz, u, ref k)) continue; }
                        else for (double st = .7; st <= 3.2; st += .5) { int q = CellAt(cx + u[0] * st, cz + u[1] * st); if (land.Bld[q] != 0) k += 8; else if (land.Obj[q] != 0) k += 4; }
                        S.K = k; L.Add(S);
                    }
            }
            Sort(L, (a, b) => a.K - b.K);
            for (int s = 0; s < Math.Min(5, L.Count); s++)
            {
                var S = L[s]; double cx = S.C % land.W + .5, cz = S.C / land.W + .5; var f = Nearest(cx, cz); if (f == null) return false;
                var way = WayTo(f, S.C); if (way == null) continue;
                X = cx; Z = cz; Gy = land.StandY(cx, cz); Ry = ry; Age = 0; G = 1; Taken(S); Call(f, way, S.C); return true;
            }
            return false;
        }
        protected virtual double Bonus(int i, int j) => 0;

        protected void Release() { Free(.6, 1); F = null; }
        protected virtual void End() { Release(); St = "off"; Cool = Pause + Rand() * 120; Hide(); }
        protected void Leave() { Release(); Next("left", 1); Age = 0; G = 1; }

        // what each frame starts with: true when there is nothing more to do in it; after the walk comes "set", .8 s
        protected bool Waiting(double dt)
        {
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 25; if (Ok() && Start(false)) Cool = Called; } return true; }
            bool gone = lands.Hidden(C) || land.Bld[C] != 0 || land.Obj[C] != 0;
            if (St == "left") { Age += dt; if (Age > 150 || Hyp(CamX() - X, CamZ() - Z) > 25 || gone) G -= dt * 1.25; if (G <= 0) { End(); return true; } }
            else if (St == "go") { if (Lost(dt)) { End(); return true; } if (!Arr) return true; W = 0; Sx = F.X; Sz = F.Z; Next("set", .8); }
            else if (Gone || F.State != "idle" || gone) { End(); return true; }
            if (F != null) F.Wait = 99;
            U += dt; return false;
        }
        // to a point of the frame from where it came
        protected void Step(double[] p, double k) { F.X = Sx + (p[0] - Sx) * k; F.Z = Sz + (p[1] - Sz) * k; }
        protected void Stand(double[] p) { F.X = p[0]; F.Z = p[1]; }
        // the resident faces a way, sits so high and leans; not once it is let go
        protected void Bend(Folk.Person f, double? face, double sit, double tilt, double dt)
        {
            if (f == null || face == null || St == "go" || St == "left") return;
            f.Rot += Wrap(face.Value - f.Rot) * Math.Min(1, dt * 8); f.SitY = sit; f.RotX += (tilt - f.RotX) * Math.Min(1, dt * 10);
        }
        // a prop at a point of the frame, turned (rx, r, rz) in it; its height above the ground grows with it
        protected double[] Set(double lx, double ly, double lz, double rx, double r, double rz, double sc)
        {
            var w = Pt(lx, lz); return M4.Yxz(w[0] + TerraMath.Wdx(w[0], w[1]), Gy + ly * Grown, w[1] + TerraMath.Wdz(w[0], w[1]), rx, Ry + r, rz, Math.Max(.001, sc * Grown));
        }
    }
}
