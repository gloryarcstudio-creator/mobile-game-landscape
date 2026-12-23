// The resident scenes that need a level yard (step U561): what polStart, kraStart and slcStart share. A cell of land within 7 of the view
// (10 when forced) and on screen, not within 3.2 of a hall or 3 of another scene at work; the frame turned Ry about y, across the view
// up to half the jitter aside, x to the screen's left, +z away from the camera; every point of the patch on free cells of the same height
// (a path is fine). Scored by distance to the view (×.6), +8 a building, +3 a tree within 3 toward the camera, and what the scene adds.
// The best four are tried: the nearest of six free residents within 25 with a way of at most 40 steps to the place where it starts.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public abstract class YardScene : ResidentScene
    {
        public Func<bool> YardFree;                    // none of the scenes it waits for is at work (null: it waits for none)
        public Func<double, double, bool> BeastNear;   // the bear or a wild horse too near a point (null: none)
        public Func<double, double, double, bool> BearNear;      // the bear within a distance of a point (step U583; null: none)
        protected readonly List<Folk.Person> close = new List<Folk.Person>();

        protected YardScene(LandShape land, Lands lands, Construction sites, Folk folk, int seed) : base(land, lands, sites, folk, seed) { }

        protected override double Patience => 70;
        public virtual bool Ok() => EveNow < .7 && !(Wet > .15) && CamDist() < 44 && (YardFree == null || YardFree());   // orkOk, and for three of them (polOk, kraOk, slcOk) none of the other two

        // knW: a point of the frame, x across, z away from the camera
        protected static double[] KnW(double lx, double lz, double cx, double cz, double ry) { double c = Math.Cos(ry), s = Math.Sin(ry); return new[] { cx + lx * c + lz * s, cz - lx * s + lz * c }; }
        protected double[] In(double lx, double lz) => KnW(lx, lz, X, Z, Ry);

        protected sealed class Site { public int C; public double K, X, Z, Ry; }

        // the places where the patch xs × zs is free, the best first
        protected List<Site> Patches(bool any, double[] xs, double[] zs, double jitter)
        {
            double tx = CamX(), tz = CamZ(), px = CamPX(), pz = CamPZ(); int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz), R = any ? 10 : 7; var L = new List<Site>();
            var halls = sites.List.FindAll(b => (b.T == "hall" || b.T == "nhall") && b.Done);
            for (int j = cj - R; j <= cj + R; j++)
                for (int i = ci - R; i <= ci + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j), h = land.Heights[c]; double cx = i + .5, cz = j + .5; if (h < 2 || !Yard(c, h) || Hyp(cx - tx, cz - tz) > R) continue;
                    if (Choosy && halls.Exists(b => { int g = Construction.Big(b.T) ? 2 : 1; return Hyp(cx - b.I - g, cz - b.J - g) < 3.2; })) continue;
                    if (SceneNear != null && SceneNear(cx, cz, 3) || BeastNear != null && BeastNear(cx, cz)) continue;
                    if (Choosy && !any && !OnView(cx, land.StandY(cx, cz) + LookY, cz, .8, .8)) continue;
                    double ry = Heading(cx, cz) + (Rand() - .5) * jitter; bool ok = true;
                    foreach (double lx in xs) { foreach (double lz in zs) { var p = KnW(lx, lz, cx, cz, ry); if (!Yard(CellAt(p[0], p[1]), h)) { ok = false; break; } } if (!ok) break; }
                    if (!ok) continue;
                    double k = Hyp(cx - tx, cz - tz) * .6, l = Hyp(px - cx, pz - cz); if (l == 0) l = 1;
                    for (int st = 1; st <= 3; st++) { int q = CellAt(cx + (px - cx) / l * st, cz + (pz - cz) / l * st); if (land.Bld[q] != 0) k += 8; else if (land.Obj[q] == Flora.T_TREE) k += 3; }
                    L.Add(new Site { C = c, K = k + Worse(cx, cz), X = cx, Z = cz, Ry = ry });
                }
            Sort(L, (a, b) => a.K - b.K); SeenFirst(L, 4, s => s.C); return L;
        }

        // the patch xs × zs must be free; the resident starts at (sx, sz)
        protected bool Seek(bool any, double[] xs, double[] zs, double sx, double sz, double jitter = .3)
        {
            var L = Patches(any, xs, zs, jitter);
            for (int s = 0; s < Math.Min(4, L.Count); s++)
            {
                var S = L[s]; var p = KnW(sx, sz, S.X, S.Z, S.Ry); int goal = CellAt(p[0], p[1]), tried = 0;
                close.Clear(); foreach (var f in folk.People) if (Hyp(f.X - S.X, f.Z - S.Z) < 25 && Comes(f, S.X, S.Z) && folk.SceneFree(f)) close.Add(f);
                Sort(close, (a, b) => Hyp(a.X - S.X, a.Z - S.Z) - Hyp(b.X - S.X, b.Z - S.Z));
                foreach (var f in close)
                {
                    var way = folk.PathTo(folk.CellOf(f), goal, 40); if (way == null && !(folk.Zones && folk.Reaches(folk.CellOf(f), goal))) continue;   // cut off: does not count among the six
                    if (way != null && way.Count <= 40) { X = S.X; Z = S.Z; Ry = S.Ry; Gy = land.StandY(X, Z); Call(f, way, S.C); return true; }
                    if (++tried == Tries) break;
                }
            }
            return false;
        }
        protected virtual double Worse(double cx, double cz) => 0;
        protected virtual bool Choosy => true;         // on screen and not by a hall (step U569)
        protected virtual double LookY => .25;         // the height of the point that must be on screen
        // the way the frame's +z points for a place: away from the camera, the same all over the view (step U575)
        protected virtual double Heading(double cx, double cz) => Math.Atan2(-(CamZ() - CamPZ()), CamX() - CamPX()) + Math.PI / 2;
        protected virtual int Tries => 6;              // how many of the nearest residents are asked
        protected virtual double Again => 30;          // to the next try after a failed one

        // what each frame of such a scene starts with: true when there is nothing more to do in it; first: the state after the walk
        protected bool Walking(double dt, string first, double dur)
        {
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = Again; if (Ok() && Start(false)) Cool = 300; } return true; }
            if (St == "go") { if (Lost(dt)) { End(); return true; } Hide(); if (!Arr) return true; Sx = F.X; Sz = F.Z; Next(first, dur); }
            return false;
        }
        public abstract bool Start(bool any);
        protected virtual void End() { Free(.5, .8); F = null; Arr = false; St = "off"; Cool = 420 + Rand() * 240; Hide(); }
    }
}
