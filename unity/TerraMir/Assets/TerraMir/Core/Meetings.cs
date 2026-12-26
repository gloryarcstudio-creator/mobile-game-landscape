// Step U694: a free resident who has nothing to do walks up to another who stands near by, and the two stay together for a while: Core/Manners
// turns them to each other. On the page everybody steps from cell to cell alone. The game turns it on (Folk.Strolls, Folk.Meet); it draws no
// chances of the folk's own.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Meetings
    {
        public const string NEXT = "meet";
        public const int FAR = 7, MOST = 3;            // how many cells away one is noticed; how many stand together
        public const double STAY = 8, MORE = 8;        // seconds they stay: from STAY to STAY + MORE
        public Func<bool> Rain = () => false, Work = () => false;   // while something waits to be built or cleared they stay half as long
        public int Met;                                // how many talks have begun

        readonly Folk folk; readonly Random rnd; readonly Dictionary<Folk.Person, double> next = new Dictionary<Folk.Person, double>(); double clock, free;
        public Meetings(Folk folk, int seed = 694) { this.folk = folk; rnd = new Random(seed); }
        public void Update(double dt) => clock += dt;

        bool Near(Folk.Person a, Folk.Person b) => TerraMath.JsHypot(a.X - b.X, a.Z - b.Z) < Manners.NEAR && Math.Abs(a.Y - b.Y) < .3;
        int Round(Folk.Person f) { int n = 0; foreach (var o in folk.People) if (o != f && o.State == "idle" && Near(f, o)) n++; return n; }

        // a resident with nothing to do: true when it goes to somebody, or stays with the one beside it
        public bool Come(Folk.Person f)
        {
            if (!next.TryGetValue(f, out double at)) { next[f] = clock + rnd.NextDouble() * 20; return false; }
            if (clock < at || clock < free || Rain()) return false; free = clock + .3; if (folk.InFlowers(f)) return false;      // step U917: nobody stops in the flowers for a talk
            Folk.Person to = null; double best = FAR + 1; foreach (var o in folk.People)
            {
                double dx = o.X - f.X, dz = o.Z - f.Z; if (o == f || dx > FAR || dx < -FAR || dz > FAR || dz < -FAR || o.Cheer || !folk.SceneFree(o) || folk.InFlowers(o)) continue;
                double d = TerraMath.JsHypot(dx, dz); if (d < best && (Folk.Many ? Math.Max(Round(o) + 1, folk.Standing(folk.CellOf(o))) < MOST : Round(o) < MOST)) { best = d; to = o; }      // step U861: those on their way there count too
            }
            next[f] = clock + (to != null ? 25 : 5) + rnd.NextDouble() * (to != null ? 35 : 5); if (to == null) return false;
            int a = folk.CellOf(f), b = folk.CellOf(to); double stay = Long();
            if (a == b) { f.Wait = stay; to.Wait = Math.Max(to.Wait, stay); Met++; return true; }
            if (!folk.Reaches(a, b)) return false; var way = folk.PathTo(a, b, FAR * 2); if (way == null || way.Count == 0 || way.Count > FAR * 2) return false;
            to.Wait = Math.Max(to.Wait, way.Count * .9 + STAY); f.Stroll = "идёт поболтать с соседом"; folk.Send(f, way, NEXT); return true;
        }

        // it has come: how long it stays; a moment when the other has left
        public double Stay(Folk.Person f) { if (Round(f) == 0) return 1; Met++; return Long(); }
        double Long() => (STAY + rnd.NextDouble() * MORE) * (Work() ? .5 : 1);
    }
}
