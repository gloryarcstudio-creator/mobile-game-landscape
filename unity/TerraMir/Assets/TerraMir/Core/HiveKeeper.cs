// The keeper of the beehives (step U608), the prototype's seekBee, beeFolk and updateBeekeeper: on a summer day (eve up to .5), not in rain over .3, once
// in 60..100 s an idle resident who would wander goes, one time in four, to a free cell by a beehive within 30 steps, one at a time. It wears a veiled
// hat, calms the bees with a smoker for 3 s (a puff every .35 s), bends over the hive, takes a honeycomb out after 8 s, holds it up and then carries it
// about for a while. The first comb goes in the chronicle; near the view now and then a message. The sound is not ported. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class HiveKeeper : OutingScene
    {
        public sealed class Keeper : Goer { public int Hive; public double PuffT; public bool Taken; }   // beH, bePf, beHon
        protected override string Hook => "bee54";
        public Func<List<int>> Hives = () => null;     // hiveCells: the beehives out of the fog
        public Action<double, double, double, double> Puff;   // smokeAt: x, y, z, how long
        public double Next = 8;                        // beeNext
        public int Visits, Combs, Puffs;               // beeVisits, beeHoney, beePuffs
        readonly Dictionary<Folk.Person, double> carried = new Dictionary<Folk.Person, double>();   // honT: who carries a comb, until when
        readonly List<double[]> bodies = new List<double[]>();
        public readonly Part Hat, Smoker, Frame;

        public HiveKeeper(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 54) : base(land, lands, sites, folk, seed)
        {
            Hat = NewPart("rs_roj_hat", 12, false); Smoker = NewPart("rs_bee_smoker", 12, false); Frame = NewPart("rs_bee_frame", 12, false);
        }

        int HiveBy(int c, bool seen)   // the beehive next to the cell, level with it
        {
            int i = c % land.W, j = c / land.W;
            foreach (var d in DIRS)
            {
                if (!land.Inb(i + d[0], j + d[1])) continue;
                int h = land.Idx(i + d[0], j + d[1]); if (land.Obj[h] == Bees.HIVE && land.Heights[h] == land.Heights[c] && !(seen && lands.Hidden(h))) return h;
            }
            return -1;
        }
        bool Place(int c) => land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.Heights[c] >= 2 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && !lands.Hidden(c) && Empty(c) && HiveBy(c, true) >= 0;

        public double Been(Folk.Person f) => Of(f)?.T ?? 0;   // f.beT (step U645)
        public override bool Wander(Folk.Person f)   // seekBee
        {
            var h = Hives(); if (h == null || h.Count == 0 || Next > 0 || Rand() >= .25 || EveNow > .5 || Wet > .3 || Goers.Count > 0) return false;
            var way = folk.BfsPath(folk.CellOf(f), Place, folk.Steps(30)); if (way == null || way.Count > 30) return false;
            int hive = HiveBy(way.Count > 0 ? way[way.Count - 1] : folk.CellOf(f), false); if (hive < 0) return false;
            Next = 60 + Rand() * 40; SetOut(new Keeper { Hive = hive }, f, way); return true;
        }

        protected override bool Settle(Goer g)
        {
            var k = (Keeper)g; if (land.Obj[k.Hive] != Bees.HIVE || lands.Hidden(k.Hive) || land.Obj[g.C] != 0) return false;
            int i = g.C % land.W, j = g.C / land.W, dx = k.Hive % land.W - i, dz = k.Hive / land.W - j; var f = g.F;
            f.X = i + .5 + dx * .4; f.Z = j + .5 + dz * .4; f.Rot = Math.Atan2(dx, dz); f.SitY = 0; g.T = 0; g.Stay = 12 + Rand() * 4; Visits++; return true;
        }

        void Work(Keeper k, double[] body, double dt, double t)   // beeFolk
        {
            var f = k.F; double v = k.T += dt; f.RotX = v > 3 && v < 8 ? .32 : 0; f.RotZ = v < 3 && !Reduced ? Math.Sin(t * 5 + f.Ph) * .05 : 0;
            if (v < 3 && (k.PuffT -= dt) <= 0) { k.PuffT = .35; Puffs++; if (NearCam(k.Hive) && body != null) { var m = M4.Mul(body, M4.T(.1, .31, .15)); Puff?.Invoke(m[12], m[13], m[14], 1.4); } }
            if (v >= 8 && !k.Taken)
            {
                k.Taken = true; Combs++; if (NearCam(k.Hive)) Beep(700, .18, .01, "triangle", 900); carried[f] = t + Math.Max(1, k.Stay) + 10;
                if (ChronOnce == null || ChronOnce("bee1") || NearCam(k.Hive) && Rand() < .5) Say("Пасечник достал из улья соты с мёдом");   // «Пасечник впервые достал из улья соты с мёдом»
            }
        }

        public override void Update(double dt, double t)
        {
            bodies.Clear(); foreach (var f in folk.People) bodies.Add(Of(f) != null || carried.ContainsKey(f) ? Body(f, true) : null);   // where the last frame has drawn them
            Keep(dt, true); foreach (var p in Parts) p.N = 0;
            foreach (var g in Goers) if (g.There) { int n = folk.People.IndexOf(g.F); Work((Keeper)g, n >= 0 ? bodies[n] : null, dt, t); }
            if (Next > 0) Next -= dt;
            for (int n = 0; n < folk.People.Count && Hat.N < 12; n++)
            {
                var f = folk.People[n]; var g = Of(f); if (bodies[n] == null) continue;
                bool there = g != null && g.There, carries = g == null && carried.TryGetValue(f, out double until) && until > t;
                if (g == null && !carries) { carried.Remove(f); continue; }
                Hat.Add(bodies[n]);
                if (there && g.T < 8.5) Smoker.Put(bodies[n], M4.T(.11, .2, .12));
                if (carries || there && g.T > 3.5) { bool high = there && g.T >= 8 && g.T < 11; Frame.Put(bodies[n], M4.T(0, high ? .46 : there ? .24 : .22, high ? .12 : .15)); }
            }
            St = Goers.Count > 0 || carried.Count > 0 ? "on" : "off";
        }
    }
}
