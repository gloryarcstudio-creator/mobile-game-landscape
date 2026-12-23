// Picking wild strawberries (step U587), the prototype's updateBerry179 (BY, byStart, byNext, byDraw): in the summer by day (eve under .5), not
// in rain or a storm over .3, the camera within 44. The place: a cell at the edge of the forest (the bear's Spot), with a house within 25;
// five patches of four berries grow round it, away from the trees. The nearest free resident comes with a basket: go → pick (the nearest patch
// each time: a step to it, down on its knees, the berries hop into the basket one by one, up) → eat 1.4 s (one goes to the mouth) → home (to
// the house) → put .9 s (the basket goes on the ground by the wall) → left 20 s → off. The first basket near the view goes in the chronicle,
// with a message, a later one has a message at most every 240 s. The sounds are not ported, their random is kept. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BerryPicker : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "pick", "eat", "home", "put", "left" }, SUBS = { "", "to", "crouch", "up" };
        public const int NP = 5, NB = 4;
        protected override string Hook => "berry";
        public Func<Func<double>, int> Edge;           // brSpot with the random: a cell at the edge of the forest, −1: none
        public string Sub = "";
        public double Px, Pz, Pk, Left, Bx, Bz, Ba;    // the middle of the patches; to the next berry, till the basket goes; the basket on the ground
        public int Now = -1, Got; public double Fill;  // the patch, the berries in the basket
        double ax, az, bx, bz, gx, gy, gz, toldAt = -1e9; Building house;
        public sealed class Patch { public double X, Z, Ry; public bool Done; }
        public sealed class Berry { public int P, St; public double X, Y, Z, T; }   // St: 0 it grows, 1 it flies, 2 in the basket
        public readonly List<Patch> Patches = new List<Patch>(); public readonly List<Berry> Berries = new List<Berry>();
        public readonly Part Leaf, Fruit, Basket, Heap;

        public BerryPicker(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 179) : base(land, lands, sites, folk, seed)
        {
            Cool = 70; Leaf = NewPart("rs_by_leaf", NP, true); Fruit = NewPart("rs_by_berry", NP * NB + 1, true); Basket = NewPart("rs_by_basket", 1, true); Heap = NewPart("rs_by_fill", 1, false);
        }

        public bool Ok() => EveNow < .5 && !(Wet > .3) && CamDist() < 44;   // byOk

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            int c = Edge != null ? Edge(Rand) : -1; if (c < 0 || Held(c)) return false;
            int ci = c % land.W, cj = c / land.W; Building hb = null; double hd = 1e9;
            foreach (var b in sites.List) { if (b.T != "house" || !b.Done || lands.Hidden(land.Idx(b.I, b.J))) continue; double d = Hyp(b.I + 1 - ci, b.J + 1 - cj); if (d < hd && d < 25) { hd = d; hb = b; } }
            if (hb == null) return false;
            var f = Nearest(ci + .5, cj + .5, 30); if (f == null) return false;
            var way = folk.BfsPath(folk.CellOf(f), x => x == c); if (way == null || way.Count > 45) return false;
            double tx = 0, tz = 0; for (int j = cj - 1; j <= cj + 1; j++) for (int i = ci - 1; i <= ci + 1; i++) if (land.Inb(i, j) && land.Obj[land.Idx(i, j)] == Flora.T_TREE) { tx += i - ci; tz += j - cj; }
            double l = Hyp(tx, tz); if (l == 0) l = 1;
            house = hb; Px = ci + .5 - tx / l * .06; Pz = cj + .5 - tz / l * .06; X = ci + .5; Z = cj + .5; Sub = ""; Now = -1; Got = 0; Fill = 0; Left = 0; Patches.Clear(); Berries.Clear(); double a0 = Rand() * 6.283;
            for (int k = 0; k < NP; k++)
            {
                double a = a0 + k * 1.257 + (Rand() - .5) * .4, r = .2 + Rand() * .14; var p = new Patch { X = Px + Math.Sin(a) * r, Z = Pz + Math.Cos(a) * r, Ry = Rand() * 6.28 }; Patches.Add(p);
                for (int e = 0; e < NB; e++) { double b = e * 1.571 + Rand() * .6, q = .024 + Rand() * .012; Berries.Add(new Berry { P = k, X = p.X + Math.Cos(b) * q, Z = p.Z + Math.Sin(b) * q, Y = .024 + Rand() * .012 }); }
            }
            Call(f, way, c); return true;
        }
        void Release() { Free(.6, 1); F = null; }
        void Finish() { Release(); St = "off"; Sub = ""; Now = -1; Patches.Clear(); Berries.Clear(); Hide(); }

        // byNext: to the nearest patch with berries, .15 short of it; none left: one for the road
        void Go(Folk.Person f)
        {
            int k = -1; double kd = 1e9; for (int i = 0; i < Patches.Count; i++) { if (Patches[i].Done) continue; double g = Hyp(Patches[i].X - f.X, Patches[i].Z - f.Z); if (g < kd) { kd = g; k = i; } }
            Now = k; if (k < 0) { St = "eat"; Sub = ""; U = 0; return; }
            var q = Patches[k]; double dx = f.X - q.X, dz = f.Z - q.Z, d = Hyp(dx, dz); if (d < .01) { dx = 0; dz = 1; d = 1; }
            Sub = "to"; ax = f.X; az = f.Z; bx = q.X + dx / d * .15; bz = q.Z + dz / d * .15; Dur = Math.Max(.3, Hyp(bx - f.X, bz - f.Z) / .5); U = 0;
        }
        void Put(Folk.Person f)                        // byPut: turns to the house
        {
            double ry = house != null && sites.List.Contains(house) ? Math.Atan2(house.I + 1 - f.X, house.J + 1 - f.Z) : f.Rot; St = "put"; U = 0; Ba = ry; Bx = f.X + Math.Sin(ry) * .2; Bz = f.Z + Math.Cos(ry) * .2;
        }

        double[] OnGround(double x, double z, double ry) => M4.Mul(M4.T(x + TerraMath.Wdx(x, z), land.StandY(x, z), z + TerraMath.Wdz(x, z)), M4.RY(ry));   // hvGround
        double[] InHand(Folk.Person f) => M4.Mul(M4.Yxz(gx, gy, gz, f.RotX, f.Rot, 0), M4.T(.12, .09, .03));   // byHand
        void Draw(Folk.Person f)                       // byDraw
        {
            Hide(); foreach (var q in Patches) Leaf.Add(OnGround(q.X, q.Z, q.Ry));
            var B = St == "left" ? OnGround(Bx, Bz, Ba) : St == "put" ? M4.Blend(InHand(f), OnGround(Bx, Bz, Ba), Math.Min(1, Math.Max(0, (U / .9 - .3) / .45))) : InHand(f);
            Basket.Add(B); if (Fill > .01) Heap.Add(M4.Mul(B, M4.T(0, .012 + .046 * Math.Min(1, Fill), 0)));
            foreach (var o in Berries)
            {
                if (o.St == 2) continue;
                double x = o.X + TerraMath.Wdx(o.X, o.Z), y = land.StandY(o.X, o.Z) + o.Y, z = o.Z + TerraMath.Wdz(o.X, o.Z), e = o.St == 0 ? 0 : Math.Min(1, o.T / .3);
                Fruit.Add(e > 0 ? M4.T(x + (B[12] - x) * e, y + (B[13] + .06 - y) * e + Math.Sin(Math.PI * e) * .12, z + (B[14] - z) * e) : M4.T(x, y, z));
            }
            if (f == null || St != "eat" || !(U > .3 && U < 1.1)) return;
            double k = Math.Min(1, (U - .3) / .55), sc = 1 - .5 * Math.Max(0, k - .8) / .2; var M = At(M4.Mul(M4.T(gx, gy, gz), M4.RY(f.Rot)), 0, .36, .075);   // the mouth
            Fruit.Add(M4.Mul(M4.T(B[12] + (M[0] - B[12]) * k, B[13] + .06 + (M[1] - B[13] - .06) * k + Math.Sin(Math.PI * k) * .06, B[14] + (M[2] - B[14]) * k), M4.S(sc, sc, sc)));
        }

        public override void Update(double dt, double t)
        {
            if (St == "off") { if (Ok() && (Cool -= dt) <= 0) Cool = Start(false) ? 120 + Rand() * 80 : 15; return; }
            bool shut = land.Bld[C] != 0 || lands.Hidden(C); if (St == "left") { if ((Left -= dt) <= 0 || shut) Finish(); else Draw(null); return; }
            var f = F; bool walking = St == "go" || St == "home"; if (Gone || shut || walking && Lost(dt) || !walking && f.State != "idle") { Finish(); return; }
            Folk.Drawn(f, out gx, out gy, out gz); bool near = NearCam(CellAt(f.X, f.Z));
            if (walking && Arr) { Arr = false; W = 0; U = 0; if (St == "go") { St = "pick"; Go(f); } else Put(f); }
            foreach (var o in Berries)
            {
                if (o.St != 1) continue;
                o.T += dt; if (!(o.T >= .3)) continue;
                o.St = 2; Got++; Fill = Got / (double)(NP * NB); if (!near) continue;
                Beep(880 + Rand() * 220, .05, .005, "sine"); if (Said) continue;
                Said = true; if (ChronOnce == null || ChronOnce("berry1") || t - toldAt > 240) { toldAt = t; Say("Житель собирает землянику на опушке"); }   // «Летом житель впервые набрал на опушке лукошко земляники»
            }
            if (St == "pick")
            {
                var q = Now >= 0 ? Patches[Now] : null;
                if (q == null) Go(f);
                else if (Sub == "to")
                {
                    f.RotX = 0; U += dt; double k = Math.Min(1, U / Dur), dx = bx - ax, dz = bz - az; f.X = ax + dx * k; f.Z = az + dz * k; if (Hyp(dx, dz) > .02) f.Rot = Math.Atan2(dx, dz);
                    if (k >= 1) { Sub = "crouch"; U = 0; Pk = 0; }
                }
                else if (Sub == "crouch")
                {
                    U += dt; f.Rot = Math.Atan2(q.X - f.X, q.Z - f.Z); f.RotX = Reduced ? 0 : .55 * Math.Min(1, U / .35) + (U > .35 ? .04 * Math.Sin((U - .35) * 9) : 0);
                    if (U > .4 && (Pk -= dt) <= 0) { var b = Berries.Find(o => o.P == Now && o.St == 0); if (b != null) { b.St = 1; b.T = 0; Pk = .32; } }
                    if (U > .6 && !Berries.Exists(o => o.P == Now && o.St < 2)) { q.Done = true; Sub = "up"; U = 0; }
                }
                else if (Sub == "up") { U += dt; f.RotX = Reduced ? 0 : .55 * Math.Max(0, 1 - U / .3); if (U >= .3) { f.RotX = 0; Go(f); } }
            }
            else if (St == "eat")
            {
                U += dt; f.RotX = 0; if (near && Due(1.15, dt)) Beep(1320, .12, .006, "sine", 1760);
                if (U >= 1.4)
                {
                    var way = house != null && sites.List.Contains(house) ? folk.BfsPath(folk.CellOf(f), x => sites.InRing(x, house) && land.Bld[x] == 0 && land.Obj[x] == 0) : null;
                    if (way != null && way.Count > 1 && way.Count <= 50) { St = "home"; W = 0; Arr = false; folk.Send(f, way, Hook); } else Put(f);
                }
            }
            else if (St == "put")
            {
                U += dt; double k = Math.Min(1, U / .9); f.Rot = Ba; f.RotX = Reduced ? 0 : .4 * Math.Sin(Math.PI * k);
                if (k >= 1) { if (near) Beep(420, .1, .008, "triangle", 300); Release(); St = "left"; Left = 20; Draw(null); return; }
            }
            Draw(f);
        }
    }
}
