// Gathering brushwood (step U667), the prototype's updateBrush147 (HV, hvOk, hvStart, hvNext, hvStep): by day (eve under .5), not in rain or a storm over
// .2, the camera within 44 (on the page in autumn, which this game does not have). A cell at the edge of the forest as the bear finds it, the nearest house
// within 25 and the nearest free resident within 30 with a way of at most 45 steps; five sticks lie round the middle. go → pick (to each stick, the
// nearest first: bends and lifts it, 1.1 s, steps back and lays it on the pile, .8 s) → tie 2.6 s (bent over the pile; half-way the sticks are a bundle)
// → lift .7 s (onto the back) → haul (to the ring of the house) → drop 1.2 s (by the wall) → left: the bundle lies there 25 s → off. The first time goes
// in the chronicle, with a message. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Brushwood : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "pick", "tie", "lift", "haul", "drop", "left" }, SUBS = { "", "to", "bend", "back", "put" };
        const int STICKS = 5;                          // HV_S
        protected override string Hook => St == "haul" ? "brushhome" : "brush";
        public Func<Func<double>, int> Edge;           // brSpot with the random: a cell at the edge of the forest, −1: none
        public sealed class Stick { public double X, Z, Y = .013, Ry, Tx, Tz, Ty, Tr; public int St; }   // where it lies, where it goes on the pile; St: 0 on the ground, 1 in the hands, 2 on the pile, 3 in the bundle
        public readonly List<Stick> Sticks = new List<Stick>();
        public string Sub = "";
        public double Px, Pz, Pa, Left; public int Now = -1, Got;   // the pile and how it lies; until the bundle goes; the stick, how many are on the pile
        double ax, az, bx, bz, gx, gy, gz; Building house; double[] laid;
        public readonly Part Wood, Bundle;

        public Brushwood(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 147) : base(land, lands, sites, folk, seed)
        {
            Cool = 50; Wood = NewPart("rs_hv_stick", STICKS, true); Bundle = NewPart("rs_hv_bundle", 1, true);
        }

        public bool Ok() => EveNow < .5 && !(Wet > .2) && CamDist() < 44;   // hvOk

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
            house = hb; X = ci + .5; Z = cj + .5; Px = X - tx / l * .08; Pz = Z - tz / l * .08; Pa = Rand() * 3.14; Sub = ""; Now = -1; Got = 0; Left = 0; Sticks.Clear(); double a0 = Rand() * 6.283;
            for (int k = 0; k < STICKS; k++) { double a = a0 + k * 1.257 + (Rand() - .5) * .5, r = .24 + Rand() * .15; Sticks.Add(new Stick { X = Px + Math.Sin(a) * r, Z = Pz + Math.Cos(a) * r, Ry = Rand() * 3.14 }); }
            Call(f, way, c); return true;
        }
        void Release() { Free(.6, 1); F = null; }
        void Finish() { Release(); St = "off"; Sub = ""; Now = -1; Sticks.Clear(); }

        void Walk(Folk.Person f, double x, double z) { ax = f.X; az = f.Z; bx = x; bz = z; Dur = Math.Max(.3, Hyp(x - f.X, z - f.Z) / .5); U = 0; }   // hvWalkTo
        bool Step(Folk.Person f, double dt)            // hvStep: true when it is there
        {
            U += dt; double k = Math.Min(1, U / Dur), dx = bx - ax, dz = bz - az; f.X = ax + dx * k; f.Z = az + dz * k; if (Hyp(dx, dz) > .02) f.Rot = Math.Atan2(dx, dz); return k >= 1;
        }
        void Go(Folk.Person f)                         // hvNext: to the nearest stick on the ground, .15 short of it
        {
            int k = -1; double kd = 1e9; for (int i = 0; i < Sticks.Count; i++) { if (Sticks[i].St != 0) continue; double g = Hyp(Sticks[i].X - f.X, Sticks[i].Z - f.Z); if (g < kd) { kd = g; k = i; } }
            Now = k; if (k < 0) { St = "tie"; Sub = ""; U = 0; return; }
            var q = Sticks[k]; double dx = Px - q.X, dz = Pz - q.Z, d = Hyp(dx, dz); if (d == 0) d = 1;
            Sub = "to"; Walk(f, q.X + dx / d * .15, q.Z + dz / d * .15);
        }

        double[] Lying(double x, double z, double ry, double up) => M4.Mul(M4.T(x + TerraMath.Wdx(x, z), land.StandY(x, z) + up, z + TerraMath.Wdz(x, z)), M4.RY(ry));   // hvGround
        double[] InHands(Folk.Person f) => M4.Mul(M4.Yxz(gx, gy, gz, f.RotX, f.Rot, 0), M4.T(0, .19, .13));                       // hvHand
        double[] OnBack(Folk.Person f, double sway) => M4.Mul(M4.Yxz(gx, gy, gz, f.RotX, f.Rot, 0), M4.T(0, .29, -.1), M4.RZ(.6 + sway));   // hvBack
        static double Part01(double u, double from, double span) => Math.Min(1, Math.Max(0, (u - from) / span));

        public override void Update(double dt, double t)
        {
            Hide(); if (St == "off") { if (Ok() && (Cool -= dt) <= 0) Cool = Start(false) ? 100 + Rand() * 60 : 12; return; }
            if (St == "left") { if ((Left -= dt) <= 0) St = "off"; else Bundle.Add(laid); return; }
            var f = F; bool walking = St == "go" || St == "haul"; if (Gone || (walking ? Lost(dt) : f.State != "idle")) { Finish(); return; }
            Folk.Drawn(f, out gx, out gy, out gz); bool near = NearCam(CellAt(f.X, f.Z));
            if (walking && Arr) { Arr = false; W = 0; U = 0; if (St == "go") { St = "pick"; Go(f); } else St = "drop"; }
            if (St == "pick") Pick(f, dt, near);
            else if (St == "tie")
            {
                double e = U += dt; f.Rot = Math.Atan2(Px - f.X, Pz - f.Z); f.RotX = Reduced ? 0 : .5 * Math.Min(Math.Min(1, e / .4), (2.6 - e) / .4);
                if (near && Math.Floor(e / .5) != Math.Floor((e - dt) / .5) && e < 2.2) Beep(2400, .05, .003, "sawtooth", 1600);
                if (e >= 1.3) foreach (var q in Sticks) q.St = 3; if (e >= 2.6) { St = "lift"; U = 0; }
            }
            else if (St == "lift")
            {
                U += dt; f.Rot = Math.Atan2(Px - f.X, Pz - f.Z); f.RotX = Reduced ? 0 : .3 * Math.Max(0, 1 - U / .7);
                if (U >= .7)
                {
                    f.RotX = 0; var way = house != null && sites.List.Contains(house) ? folk.BfsPath(folk.CellOf(f), x => sites.InRing(x, house) && land.Bld[x] == 0) : null;
                    if (way != null && way.Count > 1 && way.Count <= 50) { St = "haul"; W = 0; Arr = false; folk.Send(f, way, Hook); } else { St = "drop"; U = 0; }
                }
            }
            else if (St == "drop")
            {
                U += dt; double k = Math.Min(1, U / 1.2); if (house != null) f.Rot = Math.Atan2(house.I + 1 - f.X, house.J + 1 - f.Z); f.RotX = Reduced ? 0 : .45 * Math.Sin(Math.PI * k);
                if (k >= 1)
                {
                    laid = Lying(f.X + Math.Sin(f.Rot) * .28, f.Z + Math.Cos(f.Rot) * .28, f.Rot, .04); Bundle.Add(laid); if (near) Beep(300, .12, .01, "triangle", 180);
                    Tell("brush1", "Житель несёт домой вязанку хвороста"); Release(); St = "left"; Left = 25; Now = -1; return;   // «Житель впервые принёс домой вязанку хвороста с опушки»
                }
            }
            Draw(f, t);
        }

        void Pick(Folk.Person f, double dt, bool near)
        {
            var q = Now >= 0 ? Sticks[Now] : null;
            if (q == null) Go(f);
            else if (Sub == "to") { if (Step(f, dt)) { Sub = "bend"; U = 0; } }
            else if (Sub == "bend")
            {
                U += dt; double k = Math.Min(1, U / 1.1); f.Rot = Math.Atan2(q.X - f.X, q.Z - f.Z); f.RotX = Reduced ? 0 : .5 * Math.Sin(Math.PI * k); if (k > .45 && q.St == 0) { q.St = 1; if (near) Beep(1500, .05, .006, "square", 700); }
                if (k >= 1) { double dx = f.X - Px, dz = f.Z - Pz, d = Hyp(dx, dz); if (d == 0) d = 1; Sub = "back"; Walk(f, Px + dx / d * .18, Pz + dz / d * .18); }
            }
            else if (Sub == "back")
            {
                f.RotX = 0; if (!Step(f, dt)) return;
                Sub = "put"; U = 0; q.Tx = Px + (Rand() - .5) * .05; q.Tz = Pz + (Rand() - .5) * .05; q.Ty = .013 + Got * .013; q.Tr = Pa + (Got % 2 != 0 ? .38 : -.32) + (Rand() - .5) * .2;
            }
            else
            {
                U += dt; double k = Math.Min(1, U / .8); f.Rot = Math.Atan2(Px - f.X, Pz - f.Z); f.RotX = Reduced ? 0 : .42 * Math.Sin(Math.PI * k);
                if (k >= 1) { q.St = 2; q.X = q.Tx; q.Z = q.Tz; q.Y = q.Ty; q.Ry = q.Tr; Got++; if (near) Beep(700, .06, .006, "triangle", 420); Go(f); }
            }
        }

        void Draw(Folk.Person f, double t)
        {
            for (int k = 0; k < Sticks.Count; k++)
            {
                var q = Sticks[k]; if (q.St == 3) continue;
                Wood.Add(q.St != 1 ? Lying(q.X, q.Z, q.Ry, q.Y) : k == Now && Sub == "bend" ? M4.Blend(Lying(q.X, q.Z, q.Ry, q.Y), InHands(f), Part01(Math.Min(1, U / 1.1), .45, .25))
                    : k == Now && Sub == "put" ? M4.Blend(InHands(f), Lying(q.Tx, q.Tz, q.Tr, q.Ty), Part01(Math.Min(1, U / .8), .3, .4)) : InHands(f));
            }
            if (St == "tie") { if (U >= 1.3) Bundle.Add(Lying(Px, Pz, Pa, .04)); }
            else if (St == "lift") Bundle.Add(M4.Blend(Lying(Px, Pz, Pa, .04), OnBack(f, 0), Math.Min(1, U / .7)));
            else if (St == "haul") Bundle.Add(OnBack(f, Reduced ? 0 : Math.Sin(t * 7.5) * .05));
            else if (St == "drop") Bundle.Add(M4.Blend(OnBack(f, 0), Lying(f.X + Math.Sin(f.Rot) * .28, f.Z + Math.Cos(f.Rot) * .28, f.Rot, .04), Part01(Math.Min(1, U / 1.2), .3, .45)));
        }
    }
}
