// Feeding the ducks from the bank (step U588), the prototype's updateDuckfeed180 (DK, dkStart, dkThrow, dkDrawC): with eve under .6, not in
// rain or a storm over .3, the camera within 40, the lead duck within 12 of the view and one more on the water. The nearest free resident goes
// to a low bank cell within 3.5 of the lead duck: go → step (to the water) → throw (a crumb every 1.3 s, six in all, each in an arc from the
// bread in the hand) → watch (till all are eaten, or 14 s) → off. A crumb on the water calls the nearest free duck with clear water to it: the
// duck swims there, eats it and dips its head for .6 s (Dab, HenView draws it); one that no duck reaches sinks after 10 s. The first time near
// the view goes in the chronicle, with a message, a later one has a message at most every 240 s. The sounds are not ported. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class DuckFeeder : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "step", "throw", "watch" };
        public const int NC = 6;                       // DK_N
        protected override string Hook => "duckfeed";
        public double A, Nt; public int Thrown, Eaten; // the turn to the water, when the next crumb goes
        public sealed class Crumb { public int St, Duck = -1; public double T, X, Z, Hx, Hy, Hz, Fl; }   // St: 0 in the air, 1 on the water, 2 sinks, 3 gone; the hand it left; how long it floats
        public readonly List<Crumb> Crumbs = new List<Crumb>(); public readonly List<double[]> Rings = new List<double[]>();   // x, z, age
        public readonly double[] Dab = new double[Ducks.N]; public readonly int[] After = { -1, -1, -1, -1 };   // how long each duck still dips; the crumb it is after
        readonly Ducks ducks; double sx, sz, ax, az, gx, gy, gz, toldAt = -1e9;
        public readonly Part Bread, Bits, Ripples;

        public DuckFeeder(LandShape land, Lands lands, Construction sites, Folk folk, Ducks ducks, int seed = 180) : base(land, lands, sites, folk, seed)
        {
            this.ducks = ducks; Cool = 80; Bread = NewPart("rs_dk_bread", 1, true); Bits = NewPart("rs_dk_crumb", NC, false); Ripples = NewPart("rs_dk_ring", NC * 2, false, 0xeef6f8, .75);
        }

        public bool Ok() => EveNow < .6 && !(Wet > .3) && CamDist() < 40;   // dkOk
        // the head-down pitch of a duck that eats, 0: none
        public double Dip(int k) => Dab[k] <= 0 || Reduced ? 0 : .75 * Math.Sin(Math.PI * (1 - Dab[k] / .6));

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var L = ducks.List[0]; if (!L.Ok || ducks.List.FindAll(d => d.Ok).Count < 2 || Hyp(L.X - CamX(), L.Z - CamZ()) > (any ? 40 : 12)) return false;
            var B = new List<double[]>();
            for (int j = (int)Math.Floor(L.Z) - 4; j <= L.Z + 4; j++) for (int i = (int)Math.Floor(L.X) - 4; i <= L.X + 4; i++) { if (!land.Inb(i, j)) continue; int c = land.Idx(i, j); double d = Hyp(i + .5 - L.X, j + .5 - L.Z); if (d < 3.5 && Bank(c)) B.Add(new[] { d, c }); }
            for (int a = 1; a < B.Count; a++) { var v = B[a]; int p = a - 1; while (p >= 0 && B[p][0] > v[0]) { B[p + 1] = B[p]; p--; } B[p + 1] = v; }   // the nearest first, equals as they came
            for (int k = 0; k < B.Count && k < 6; k++)
            {
                int c = (int)B[k][1]; double a = Sandpipers.WaterRot(land, sites, c), cx = c % land.W + .5, cz = c / land.W + .5; if (!ducks.Water(CellAt(cx + Math.Sin(a) * .9, cz + Math.Cos(a) * .9))) continue;
                var f = Nearest(cx, cz, 30); if (f == null) { if (folk.Zones) continue; return false; }
                var way = WayTo(f, c); if (way == null) continue;
                A = a; X = cx; Z = cz; sx = cx + Math.Sin(a) * .22; sz = cz + Math.Cos(a) * .22; Thrown = Eaten = 0; Nt = .6; Crumbs.Clear(); Call(f, way, c); return true;
            }
            return false;
        }
        void Finish() { Free(.8, 1); F = null; St = "off"; Bread.N = 0; for (int k = 0; k < After.Length; k++) After[k] = -1; }

        double[] Hand(Folk.Person f) => M4.Mul(M4.Yxz(gx, gy, gz, f.RotX, f.Rot, 0), M4.T(.06, .2, .12));   // dkHand
        void Throw(Folk.Person f)                      // dkThrow: eight tries at a place on the water ahead
        {
            for (int n = 0; n < 8; n++)
            {
                double d = .6 + Rand() * .7, s = (Rand() - .5) * .9, x = sx + Math.Sin(A) * d + Math.Cos(A) * s, z = sz + Math.Cos(A) * d - Math.Sin(A) * s; if (!ducks.Water(CellAt(x, z))) continue;
                var h = Hand(f); Crumbs.Add(new Crumb { X = x, Z = z, Hx = h[12], Hy = h[13], Hz = h[14] }); break;
            }
            Thrown++;
        }

        public override void Update(double dt, double t)
        {
            if (St == "off") { if (Crumbs.Count > 0 || Rings.Count > 0 || Dab[0] + Dab[1] + Dab[2] + Dab[3] > 0) Float(dt, t); if ((Cool -= dt) <= 0) Cool = Start(false) ? 150 + Rand() * 90 : 20; return; }
            var f = F; if (St == "go" ? Lost(dt) : Gone || f.State != "idle") { Finish(); Cool = 40; return; }
            Folk.Drawn(f, out gx, out gy, out gz);
            if (St == "go") { if (!Arr) return; St = "step"; U = 0; ax = f.X; az = f.Z; }
            if (St == "step") { U += dt; double k = Math.Min(1, U / .5); f.X = ax + (sx - ax) * k; f.Z = az + (sz - az) * k; f.Rot = A; if (k >= 1) { St = "throw"; U = 0; } }
            else if (St == "throw")
            {
                U += dt; f.Rot = A; double ph = U % 1.3; f.RotX = !Reduced && ph > .7 && ph < 1.15 ? .16 * Math.Sin(Math.PI * (ph - .7) / .45) : 0;
                if (U >= Nt)
                {
                    Nt += 1.3; Throw(f); if (NearCam(C)) Beep(900, .05, .004, "triangle", 600);
                    if (!Said && NearCam(C)) { Said = true; if (ChronOnce == null || ChronOnce("duckfeed1") || t - toldAt > 240) { toldAt = t; Say("Житель кормит уток хлебом"); } }   // «Житель впервые покормил уток хлебом с берега»
                    if (Thrown >= NC) { St = "watch"; U = 0; }
                }
            }
            else if (St == "watch") { U += dt; f.Rot = A; f.RotX = 0; if (U > 14 || !Crumbs.Exists(o => o.St < 3)) { Finish(); Cool = 150 + Rand() * 90; Float(dt, t); return; } }
            Bread.N = 0; Bread.Add(Hand(f)); Float(dt, t);
        }

        void Float(double dt, double t)                // dkDrawC: the crumbs, the ducks after them, the rings on the water
        {
            for (int k = 0; k < After.Length; k++) if (After[k] >= 0 && (After[k] >= Crumbs.Count || Crumbs[After[k]].St != 1)) After[k] = -1;
            for (int i = 0; i < Crumbs.Count; i++)
            {
                var o = Crumbs[i];
                if (o.St == 0) { o.T += dt; if (o.T >= .55) { o.St = 1; o.T = 0; if (Rings.Count < NC * 2) Rings.Add(new[] { o.X, o.Z, 0 }); } }
                else if (o.St == 1)
                {
                    o.Fl += dt;
                    if (o.Duck < 0)
                    {
                        int bk = -1; double bd = 1e9;
                        for (int k = 0; k < ducks.List.Count; k++) { var d = ducks.List[k]; if (!d.Ok || After[k] >= 0) continue; double g = Hyp(d.X - o.X, d.Z - o.Z); if (g < bd && g < 6 && ducks.Clear(d.X, d.Z, o.X, o.Z)) { bd = g; bk = k; } }
                        if (bk >= 0) { o.Duck = bk; After[bk] = i; }
                    }
                    if (o.Duck >= 0)
                    {
                        var d = ducks.List[o.Duck];
                        if (!d.Ok) { After[o.Duck] = -1; o.Duck = -1; }
                        else { d.Tx = o.X; d.Tz = o.Z; d.Wait = 2; if (Hyp(d.X - o.X, d.Z - o.Z) < .1) { o.St = 3; After[o.Duck] = -1; Dab[o.Duck] = .6; Eaten++; if (NearCam(C)) { Beep(430, .07, .014, "square", 300); Beep(400, .08, .012, "square", 280, .12); } if (Rings.Count < NC * 2) Rings.Add(new[] { o.X, o.Z, .2 }); } }
                    }
                    if (o.Fl > 10 && o.St == 1) { o.St = 2; o.T = 0; if (o.Duck >= 0) { After[o.Duck] = -1; o.Duck = -1; } }
                }
                else if (o.St == 2) { o.T += dt; if (o.T > 1) o.St = 3; }
            }
            if (St == "off" && Crumbs.Count > 0 && Crumbs.TrueForAll(o => o.St == 3)) Crumbs.Clear();
            Bits.N = 0;
            foreach (var o in Crumbs)
            {
                if (o.St == 3) continue;
                double x = o.X + TerraMath.Wdx(o.X, o.Z), z = o.Z + TerraMath.Wdz(o.X, o.Z), y, sc = 1;
                if (o.St == 0) { double e = Math.Min(1, o.T / .55); x = o.Hx + (x - o.Hx) * e; z = o.Hz + (z - o.Hz) * e; y = o.Hy + (LandShape.WATER + .012 - o.Hy) * e + Math.Sin(Math.PI * e) * .3; }
                else { y = LandShape.WATER + .012 + Math.Sin(t * 2.6 + o.X * 7) * .006; if (o.St == 2) { sc = Math.Max(.01, 1 - o.T); y -= .02 * o.T; } }
                Bits.Add(M4.Mul(M4.T(x, y, z), M4.RY(o.X * 13), M4.S(sc, sc, sc)));
            }
            Ripples.N = 0; for (int k = Rings.Count - 1; k >= 0; k--) if ((Rings[k][2] += dt) > .9) Rings.RemoveAt(k);
            foreach (var r in Rings) { double sc = .03 + r[2] * .2; Ripples.Add(M4.Mul(M4.T(r[0] + TerraMath.Wdx(r[0], r[1]), LandShape.WATER + .006, r[1] + TerraMath.Wdz(r[0], r[1])), M4.S(sc, 1, sc))); }
            for (int k = 0; k < Dab.Length; k++) if (Dab[k] > 0) Dab[k] = Math.Max(0, Dab[k] - dt);
        }
    }
}
