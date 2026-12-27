// Haymaking (step U606), the prototype's seekHay, hayFolk and updateHay: on a summer day (eve up to .5), not in rain over .3, an idle resident who would
// wander goes, one time in ten, to an open meadow cell 2..14 steps away with three more such cells beside it, two at a time at most, while fewer than
// 28 cells are mown. It stays 11..16 s, walks slowly along the cell and swings the scythe; behind it three windrows grow in 11 s. Once nobody mows
// there they dry from green to gold in 50 s and are gone after 150 s, or at once when something is put on the cell. The first time goes in the
// chronicle, with no message. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Haymaking : OutingScene
    {
        protected override string Hook => "hay";
        public sealed class Hay { public int C; public double P, Age, R; }   // how much is mown, how long it lies, which way
        public readonly List<Hay> Hays = new List<Hay>();
        static readonly double[] GREEN = Evening.Lin(0x9ab858), GOLD = Evening.Lin(0xd8c070);
        public readonly Part Scythe, Row;
        readonly List<double[]> bodies = new List<double[]>();

        public Haymaking(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 56) : base(land, lands, sites, folk, seed)
        {
            Scythe = NewPart("rs_hay_scythe", 12, true); Row = NewTinted("rs_hay_row", 90, true);
        }

        bool Meadow(int c) => land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.Path[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && !lands.Hidden(c) && !Held(c)
                               && !Hays.Exists(h => h.C == c) && Empty(c) && land.Green(c);   // hayOk
        bool Open(int c)
        {
            if (!Meadow(c)) return false; int i = c % land.W, j = c / land.W, g = 0;
            foreach (var d in DIRS) if (land.Inb(i + d[0], j + d[1]) && Meadow(land.Idx(i + d[0], j + d[1]))) g++;
            return g >= 3;
        }

        public override bool Wander(Folk.Person f)   // seekHay
        {
            if (EveNow > .5 || Wet > .3 || Rand() >= .1 || Goers.Count >= 2 || Hays.Count >= 28) return false;
            var p = folk.BfsPath(folk.CellOf(f), Open, folk.Steps(14)); if (p == null || p.Count < 2 || p.Count > 14) return false;
            SetOut(new Goer(), f, p); return true;
        }

        protected override bool Settle(Goer g)
        {
            if (land.Obj[g.C] != 0 || land.Bld[g.C] != 0) return false;
            if (!Hays.Exists(h => h.C == g.C)) Hays.Add(new Hay { C = g.C, R = Math.Floor(TerraMath.Hash(g.C % land.W, 7) * 2 + .5) * Math.PI / 2 });
            g.F.SitY = 0; g.Stay = 11 + Rand() * 5; return true;
        }

        void Mow(Goer g, double dt, double t)   // hayFolk
        {
            var h = Hays.Find(o => o.C == g.C); if (h == null) { g.Stay = Math.Min(g.Stay, .2); return; }
            h.P = Math.Min(1, h.P + dt / 11); double e = h.P - .5, s = Math.Sin(h.R), c = Math.Cos(h.R); var f = g.F;
            f.X = g.C % land.W + .5 + s * e * .6 + c * .2; f.Z = g.C / land.W + .5 + c * e * .6 - s * .2; f.Rot = h.R + (Reduced ? 0 : Math.Sin(t * 2.2 + f.Ph) * .45); f.RotX = .12;
            if (h.P > .3 && !Said) { Said = true; ChronOnce?.Invoke("hay1"); }   // «Летом жители впервые косили траву на лугу»
        }

        public override void Update(double dt, double t)
        {
            bodies.Clear(); foreach (var f in folk.People) bodies.Add(Of(f) != null ? Body(f, true) : null);   // where the last frame has drawn them
            Keep(dt, true); Row.N = Scythe.N = 0;
            foreach (var g in Goers) if (g.There) Mow(g, dt, t);
            for (int k = Hays.Count - 1; k >= 0; k--)
            {
                var h = Hays[k]; if (h.P >= 1 || !Goers.Exists(g => g.There && g.C == h.C)) h.Age += dt;
                if (h.Age > 150 || land.Obj[h.C] != 0 || land.Bld[h.C] != 0) Hays.RemoveAt(k);
            }
            foreach (var h in Hays) if (!lands.Hidden(h.C)) Lay(h);
            for (int k = 0; k < folk.People.Count; k++) { var g = Of(folk.People[k]); if (g != null && g.There && bodies[k] != null) Scythe.Put(bodies[k], M4.T(.08, .22, .04), M4.RX(.6)); }
            St = Goers.Count > 0 || Hays.Count > 0 ? "on" : "off";
        }

        void Lay(Hay h)
        {
            double cx = h.C % land.W + .5, cz = h.C / land.W + .5, fade = Math.Min(1, (150 - h.Age) / 8), dry = Math.Max(0, Math.Min(1, h.Age / 50)); int rows = Math.Min(3, (int)Math.Ceiling(h.P * 3));
            var tint = new double[3]; for (int q = 0; q < 3; q++) tint[q] = GREEN[q] + (GOLD[q] - GREEN[q]) * dry;
            for (int k = 0; k < rows && Row.N < 90; k++)
            {
                double part = Math.Min(1, h.P * 3 - k), o = (k - 1) * .26, x = cx + Math.Cos(h.R) * o, z = cz - Math.Sin(h.R) * o;
                Row.In(tint).Put(M4.T(x + TerraMath.Wdx(x, z), land.StandY(x, z) + .01, z + TerraMath.Wdz(x, z)), M4.RY(h.R + Math.PI / 2), M4.S(part * fade, fade, fade));
            }
        }
    }
}
