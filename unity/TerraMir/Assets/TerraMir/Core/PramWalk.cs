// A walk with a pram (step U598), the prototype's updatePram166 (PM, pmStart, pmLeg): by day (eve under .5), not in rain or a storm over .2, the
// camera within 44. The nearest free resident within 25 of the view goes round three places within 7 of it (paths where there are six such
// cells, else dry ground off the shore), each 2.5..7 from the last: go → stop 2.5..3.5 s, rocking the pram → go …, then to the nearest house
// within 12 of the last place → park: the pram is taken in → off. The pram rolls .22 ahead of the resident. The first walk near the view goes in
// the chronicle, with a message. The squeak is not ported. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class PramWalk : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "stop", "park" };
        protected override string Hook => "pram166";
        public readonly List<int> Places = new List<int>(); public int I; public double Rock, Size = 1;   // where it goes, and which of them is next; how far the pram is pushed; its size
        Building home, door; bool last;                // the house to go to at the end; the one it goes to now
        public readonly Part Pram;

        public PramWalk(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 166) : base(land, lands, sites, folk, seed) { Cool = 45; Pram = NewPart("rs_pm_pram", 1, true); }

        bool Ok() => EveNow < .5 && !(Wet > .2) && CamDist() < 44;   // pmOk
        bool Fits(int c, bool path) => land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c) && !sites.WaterAt(c) && !Held(c)
            && (path ? land.Path[c] != 0 : !folk.IsShore(c));   // pmCell

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            double tx = CamX(), tz = CamZ(); int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz); var L = new List<int>();
            for (int way = 1; way >= 0 && L.Count < 6; way--)
            {
                L.Clear();
                for (int j = cj - 7; j <= cj + 7; j++) for (int i = ci - 7; i <= ci + 7; i++) if (land.Inb(i, j) && Hyp(i + .5 - tx, j + .5 - tz) <= 7 && Fits(land.Idx(i, j), way == 1)) L.Add(land.Idx(i, j));
            }
            if (Shown != null && L.FindAll(c => !Hid(c)) is var open && open.Count >= 6) L = open;   // step U683
            if (L.Count < 3) return false;
            var f = Nearest(tx, tz, 25, false); if (f == null) return false;
            Places.Clear(); double x = f.X, z = f.Z;
            for (int k = 0; k < 3; k++)
            {
                var D = L.FindAll(q => { double d = Hyp(q % land.W + .5 - x, q / land.W + .5 - z); return d >= 2.5 && d <= 7 && !Places.Contains(q); }); if (D.Count == 0) D = L.FindAll(q => !Places.Contains(q));
                if (D.Count == 0) break;
                int c = D[(int)Math.Floor(Rand() * D.Count)]; Places.Add(c); x = c % land.W + .5; z = c / land.W + .5;
            }
            home = null; double hd = 12; foreach (var b in sites.List) if (b.T == "house" && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J)) && Hyp(b.I + 1 - x, b.J + 1 - z) < hd) { hd = Hyp(b.I + 1 - x, b.J + 1 - z); home = b; }
            F = f; I = 0; U = 0; Rock = 0; Size = 1; Said = false; last = false; if (!Leg()) { F = null; St = "off"; return false; }
            K++; return true;
        }

        bool Leg()                                     // pmLeg: off to the next place, or home; false: there is no way
        {
            for (; I < Places.Count; I++) if (Go(WayTo(F, Places[I]))) return true;
            if (home == null) return false;
            var b = home; home = null; if (!Go(folk.BfsPath(folk.CellOf(F), x => sites.InRing(x, b) && land.Obj[x] == 0 && land.Bld[x] == 0 && land.Heights[x] >= 2 && !sites.WaterAt(x)))) return false;
            last = true; door = b; return true;
        }
        bool Go(List<int> way)
        {
            if (way == null || way.Count > 40) return false;
            C = way.Count > 0 ? way[way.Count - 1] : folk.CellOf(F); St = "go"; Arr = false; W = 0; folk.Send(F, way, Hook); return true;
        }
        void End() { Free(.6, 1); F = null; St = "off"; Places.Clear(); last = false; door = null; Hide(); }   // pmFinish

        public override void Update(double dt, double t)
        {
            if (St == "off") { Hide(); if ((Cool -= dt) <= 0) Cool = Start(false) ? 200 + Rand() * 120 : 25; return; }
            var f = F; if (Gone || St == "go" && ((W += dt) > 60 || !Arr && f.Next != Hook) || St != "go" && f.State != "idle" || !Ok() && St != "park") { End(); return; }
            Folk.Drawn(f, out double bx, out _, out double bz);
            if (St == "go" && Arr) { U = 0; if (last) St = "park"; else { St = "stop"; Dur = 2.5 + Rand(); } }
            if (St == "stop")
            {
                U += dt; Rock = Math.Sin(U * 5) * .025 * Math.Min(1, U * 3) * (Reduced ? .4 : 1);
                if (Math.Floor(U / 1.1) != Math.Floor((U - dt) / 1.1) && Hyp(f.X - CamX(), f.Z - CamZ()) < 12 && CamDist() < 36) { Beep(1900, .03, .003, "triangle", 1700); Beep(2300, .03, .0025, "triangle", 2100, .08); }
                if (!Said && U > 1 && Hyp(f.X - CamX(), f.Z - CamZ()) < 12 && CamDist() < 36) { Said = true; Tell("pram1", "Житель катает по дорожкам детскую коляску"); }   // «По деревне впервые прогулялись с детской коляской»
                if (U >= Dur) { Rock = 0; I++; if (!Leg()) { St = "park"; U = 0; } }
            }
            else if (St == "park")
            {
                U += dt; if (door != null) f.Rot = Math.Atan2(door.I + 1 - f.X, door.J + 1 - f.Z);
                Size = Math.Max(0, 1 - Math.Max(0, U - .6) / .5); if (Size <= 0) { End(); Cool = 200 + Rand() * 120; return; }
            }
            double ahead = .22 + Rock, x = bx + Math.Sin(f.Rot) * ahead, z = bz + Math.Cos(f.Rot) * ahead; Hide(); Pram.Add(M4.Yxz(x, land.Underfoot(x, z), z, 0, f.Rot, 0, Math.Max(.01, Size)));
        }
    }
}
