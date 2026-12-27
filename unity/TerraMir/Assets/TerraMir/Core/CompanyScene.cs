// The yard scenes with several residents (step U566): what orkStart, fksStart and vdrStart share. Each spot of the frame is given to the
// nearest free resident with a way of at most 40 steps (within 25 of the middle, no farther than 200 by the search from it, and only the
// `ask` nearest are asked); with fewer than `least` of them the next place is tried. They all walk there, and the scene begins when the
// last one has come; it ends when one is lost or when the walk takes longer than 70 s.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public abstract class CompanyScene : YardScene
    {
        public readonly List<Folk.Person> Band = new List<Folk.Person>();   // the first spot's first
        protected bool[] Here = new bool[0]; protected double[] Ax = new double[0], Az = new double[0];   // who has come, and where each stood then
        readonly List<List<int>> ways = new List<List<int>>();

        protected CompanyScene(LandShape land, Lands lands, Construction sites, Folk folk, int seed) : base(land, lands, sites, folk, seed) { }

        public override bool Holds(Folk.Person f) => Band.Contains(f);
        public override bool Arrive(Folk.Person f)
        {
            if (f.Next != Hook) return false;
            f.State = "idle"; f.Next = "idle"; f.Wait = 99; int k = Band.IndexOf(f); if (k >= 0) Here[k] = true;
            return true;
        }

        // calls the residents to the spots (x, z on the map); mx, mz: the middle
        protected bool Gather(double mx, double mz, double[][] spots, int least, int ask)
        {
            bool Ours(Folk.Person f) => Hyp(f.X - mx, f.Z - mz) < 25 && folk.SceneFree(f);
            folk.Measure(CellAt(mx, mz), Ours, 200); close.Clear();
            foreach (var f in folk.People) if (Ours(f) && folk.Far(folk.CellOf(f)) <= 200) close.Add(f);
            Sort(close, (a, b) => Hyp(a.X - mx, a.Z - mz) - Hyp(b.X - mx, b.Z - mz)); if (close.Count > ask) close.RemoveRange(ask, close.Count - ask);
            if (close.Count < least) return false;
            Band.Clear(); ways.Clear();
            foreach (var p in spots)
            {
                int goal = CellAt(p[0], p[1]); Folk.Person got = null;
                foreach (var f in close)
                {
                    if (Band.Contains(f) || Moved && folk.CellOf(f) == goal) continue;
                    var way = folk.PathTo(folk.CellOf(f), goal, 40); if (way != null && way.Count <= 40) { got = f; ways.Add(way); break; }
                }
                if (got == null) break; Band.Add(got);
            }
            if (Band.Count < least) { Band.Clear(); return false; }
            SetOff(ways); return true;
        }
        // the residents of Band set off, each its way
        protected void SetOff(List<List<int>> paths)
        {
            Here = new bool[Band.Count]; St = "go"; F = null; Arr = false; U = 0; Dur = 1; W = 0; Said = false; K++;
            for (int k = 0; k < Band.Count; k++) folk.Send(Band[k], paths[k], Hook);
        }
        protected virtual bool Moved => false;         // a resident who already stands on the spot is passed over (step U576)
        // on a level patch xs × zs: the spots lie at sx, sz of its frame
        protected bool Muster(bool any, double[] xs, double[] zs, double[] sx, double[] sz, int least, int ask, double jitter = .3)
        {
            var L = Patches(any, xs, zs, jitter); for (int s = 0; s < Math.Min(4, L.Count); s++) if (Take(L[s], sx, sz, least, ask)) return true;
            return false;
        }
        protected bool Take(Site S, double[] sx, double[] sz, int least, int ask)
        {
            var spots = new double[sx.Length][]; for (int k = 0; k < sx.Length; k++) spots[k] = KnW(sx[k], sz[k], S.X, S.Z, S.Ry);
            if (!Gather(S.X, S.Z, spots, least, ask)) return false;
            C = S.C; X = S.X; Z = S.Z; Ry = S.Ry; Gy = land.StandY(X, Z); return true;
        }

        protected bool Broken => Band.Exists(f => !folk.People.Contains(f) || f.State != "idle");
        // what each frame starts with: true when there is nothing more to do in it; first: the state after the walk
        protected bool Meeting(double dt, string first, double dur)
        {
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = Again; if (Ok() && Start(false)) Cool = Called(); } return true; }
            if (St == "go")
            {
                bool lost = Band.Exists(f => !folk.People.Contains(f)) || (W += dt) > Patience; for (int k = 0; k < Band.Count; k++) if (!Here[k] && Band[k].Next != Hook) lost = true;
                if (lost) { End(); return true; }
                Hide(); if (Array.IndexOf(Here, false) >= 0) return true;
                Ax = new double[Band.Count]; Az = new double[Band.Count]; for (int k = 0; k < Band.Count; k++) { Ax[k] = Band[k].X; Az[k] = Band[k].Z; }
                Next(first, dur);
            }
            return false;
        }
        protected virtual double Called() => 300;      // the pause set once they are called; a scene that ends well sets its own
        // lets all go
        protected void Dismiss(double a, double b) { foreach (var f in Band) Free(f, a, b); Band.Clear(); Here = new bool[0]; }
    }
}
