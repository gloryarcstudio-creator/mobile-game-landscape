// The scenes a resident goes to by itself (step U605): what seekKup, seekHay and their like in the prototype share. An idle resident who would wander
// asks the scenes first (Folk.SceneWander, the place of these calls in the prototype's wander); the one that takes it finds a cell and sends it there;
// it stays a while, then gets up and is free again. Each has its own cell (the prototype's resting), and each comes and goes on its own.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public abstract class OutingScene : CompanyScene
    {
        public class Goer { public Folk.Person F; public int C; public bool There; public double Stay, T; }   // its cell, whether it has come, how long it stays, since when
        public readonly List<Goer> Goers = new List<Goer>();

        protected OutingScene(LandShape land, Lands lands, Construction sites, Folk folk, int seed) : base(land, lands, sites, folk, seed) { X = Z = -1e3; }   // it holds no place of its own

        public abstract bool Wander(Folk.Person f);    // the resident is about to wander: true when it goes here instead
        protected abstract bool Settle(Goer g);        // it has come: false when there is nothing to do here any more
        public override bool Start(bool any) => false;
        public override bool Takes(int c) => Goers.Exists(g => g.C == c);
        protected Goer Of(Folk.Person f) { foreach (var g in Goers) if (g.F == f) return g; return null; }
        // nobody rests on the cell or goes to it
        protected bool Empty(int c) => !Takes(c) && !(folk.Resting.TryGetValue(c, out int n) && n > 0);

        protected void SetOut(Goer g, Folk.Person f, List<int> way)
        {
            g.F = f; g.C = way.Count > 0 ? way[way.Count - 1] : folk.CellOf(f); Goers.Add(g); Band.Add(f); K++; folk.Send(f, way, Hook);
        }
        public override bool Arrive(Folk.Person f)
        {
            if (f.Next != Hook) return false;
            f.State = "idle"; f.Next = "idle"; var g = Of(f); f.Wait = 99; if (g == null) f.Wait = .3; else if (Settle(g)) g.There = true; else { f.Wait = .3; Drop(g); }
            return true;
        }
        protected void Drop(Goer g) { Goers.Remove(g); Band.Remove(g.F); }
        // endRest: gets up and looks for something else to do
        protected void Rise(Goer g) { g.F.RotX = 0; g.F.RotZ = 0; g.F.SitY = 0; g.F.Wait = 0; Drop(g); }

        // what each frame starts with; on: those on the way may still come
        protected void Keep(double dt, bool on)
        {
            for (int k = Goers.Count - 1; k >= 0; k--)
            {
                var g = Goers[k]; var f = g.F;
                if (!folk.People.Contains(f)) Drop(g);
                else if (!g.There) { if (on && f.Next == Hook && f.State == "walk") continue; if (f.Next == Hook) f.Next = "idle"; Drop(g); }
                else if (f.State != "idle") { f.RotX = 0; f.SitY = 0; Drop(g); }
                else if ((g.Stay -= dt) <= 0) Rise(g);
            }
        }
    }
}
