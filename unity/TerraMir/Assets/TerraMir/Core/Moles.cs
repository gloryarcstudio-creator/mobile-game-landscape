// Molehills and the mole (step U664), the prototype's updateMoles: in the first half of the summer (on the page in spring, which this game does not have) a
// new heap of earth comes up on the grass near the view every 6 to 11 s, ten at most, two cells from any building, growing in 3 s, earth flying. Every 5 to
// 11 s the mole looks out of the newest heap, turning its head, for 2.6 s, unless a resident is near. In the second half of the summer the heaps sink in
// 25 s. A heap goes when something is built or laid on its cell. The second look of the mole goes in the chronicle. No resident is called. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Moles : ResidentScene
    {
        const int MOST = 10;
        protected override string Hook => "mole";
        public sealed class Heap { public int C; public double X, Z, S, R; }   // where, how high, how it is turned
        public readonly List<Heap> Heaps = new List<Heap>();
        public Func<int, bool> Meadow;                 // ground a mole digs in (null: any)
        public double Wait = 4, Look = 5, T; public int Looks; public Heap Out;   // to the next heap, to the next look; how long it has been out, how often; the heap it is in
        public readonly Part Hill, Mole;

        public Moles(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 55) : base(land, lands, sites, folk, seed)
        {
            X = Z = -1e3; Hill = NewPart("rs_ml_hill", MOST, true); Mole = NewPart("rs_ml_mole", 1, true);
        }

        bool Digs => Summer < .5;
        bool Grass(int c)                              // hareOk without anything on it, and hareFar
        {
            if (land.Heights[c] < 2 || land.Rock[c] != 0 || land.Bld[c] != 0 || land.Path[c] != 0 || land.BridgeAt[c] != 0 || land.Obj[c] != 0 || lands.Hidden(c) || Held(c) || Meadow != null && !Meadow(c) || !land.Green(c)) return false;
            int i = c % land.W, j = c / land.W;
            for (int y = j - 2; y <= j + 2; y++) for (int x = i - 2; x <= i + 2; x++) if (land.Inb(x, y) && land.Bld[land.Idx(x, y)] != 0) return false;
            return true;
        }

        void Dig()
        {
            for (int q = 0; q < 30; q++)
            {
                int i = (int)Math.Floor(CamX() + (Rand() - .5) * 20), j = (int)Math.Floor(CamZ() + (Rand() - .5) * 14); if (!land.Inb(i, j)) continue;
                int c = land.Idx(i, j); if (!Grass(c) || Heaps.Exists(o => o.C == c)) continue;
                double x = i + .25 + Rand() * .5, z = j + .25 + Rand() * .5; Heaps.Add(new Heap { C = c, X = x, Z = z, R = Rand() * 6.28 }); if (Reduced) return;
                var w = Ground(new[] { x, z }); Soil(w[0], w[1] + .05, w[2], 5, .25, .35, .8, .7, .4, .2, .3, .3); return;   // soilPuff
            }
        }

        public override void Update(double dt, double t)
        {
            Hide(); bool on = Digs; if (on && (Wait -= dt) <= 0) { Wait = 6 + Rand() * 5; if (Heaps.Count < MOST) Dig(); }
            for (int k = Heaps.Count - 1; k >= 0; k--)
            {
                var o = Heaps[k]; o.S = on ? Math.Min(1, o.S + dt / 3) : o.S - dt / 25;
                if (o.S <= 0 || land.Obj[o.C] != 0 || land.Bld[o.C] != 0 || land.Path[o.C] != 0 || lands.Hidden(o.C)) Heaps.RemoveAt(k);
            }
            if (Out == null && on && (Look -= dt) <= 0)
            {
                Look = 5 + Rand() * 6; var L = Heaps.FindAll(o => o.S > .9);
                if (L.Count > 0 && !folk.People.Exists(f => Math.Abs(f.X - L[0].X) + Math.Abs(f.Z - L[0].Z) < 1.5)) { Out = L[L.Count - 1]; T = 0; if (++Looks > 1) ChronOnce?.Invoke("mole1"); }   // «На лугах появились кротовины и выглянул крот»
            }
            foreach (var o in Heaps) { var w = Ground(new[] { o.X, o.Z }); Hill.Add(M4.Yxz(w[0], w[1], w[2], 0, o.R, 0, Math.Max(.001, o.S))); }
            if (Out == null) return;
            double e = (T += dt) / 2.6, h = e < .25 ? e / .25 : e > .75 ? (1 - e) / .25 : 1; if (e >= 1 || !Heaps.Contains(Out)) { Out = null; return; }
            var at = Ground(new[] { Out.X, Out.Z }); Mole.Add(M4.Yxz(at[0], at[1] + .02 + h * .05, at[2], 0, Out.R + Math.Sin(t * 3) * .4, 0, Math.Max(.001, h) * 1.3));
        }
    }
}
