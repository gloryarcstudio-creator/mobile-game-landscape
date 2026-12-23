// Threshing (step U617), the prototype's updateThresh213 (THR, thrStart, thrHit, thrFlail): late in the summer (its phase over .65) by day (eve under .55),
// not in rain over .2, the camera within 44, the two nearest free residents go to a free cell by a farm within 14 of the view. Five sheaves are laid out on
// a canvas (1.4 s); the two stand on either side and beat them with flails for 16 s, half a beat apart: at each blow chaff flies, the sheaves flatten and
// the heap of grain grows. Then the straw goes to a heap at the side (2.4 s). The canvas, the grain and the straw stay 200 s or until the view is over 25
// away. The first time near the view goes in the chronicle, with a message. The sounds are not ported, their random is drawn. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Threshing : CompanyScene
    {
        public const int CHAFF = 48;
        public static readonly string[] STATES = { "off", "go", "set", "thresh", "done" };
        protected override string Hook => "thresh213";
        public sealed class Bit { public double A = 9, L = 1, X, Y, Z, Vx, Vy, Vz, R; }
        public readonly double[] Flat = new double[5];   // how flat each sheaf is
        public double Lay, Grain, Straw, Age, G;       // how far the sheaves are laid out; the grain; the straw; the time and the size of what lies there
        public bool On;                                // something lies there
        public int Hits;
        public Func<int, Building, bool> Meadow = (c, b) => false;   // sheepLand
        public Func<int, bool> Mud;                    // the pigs' puddle (null: none)
        public Func<Building, double, double, int> Beasts;   // the farm's sheep, cows and hens within 1 of a point (null: none)
        public readonly double[] Beat = { -1, -1 };     // where in its swing each flail is
        readonly Bit[] bits = new Bit[CHAFF]; int last;
        public readonly Part Canvas, Sheaves, Handles, Beaters, Chaff, Heap, Hay;

        public Threshing(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 213) : base(land, lands, sites, folk, seed)
        {
            Cool = 80; for (int k = 0; k < CHAFF; k++) bits[k] = new Bit();
            Canvas = NewPart("rs_thr_canvas", 1, false); Sheaves = NewTinted("rs_thr_sheaf", 5, true); Handles = NewPart("rs_thr_handle", 2, false); Beaters = NewPart("rs_thr_beater", 2, false);
            Chaff = NewPart("rs_thr_chaff", CHAFF, false); Heap = NewPart("rs_thr_grain", 1, true); Hay = NewPart("rs_thr_straw", 1, true);
        }

        public override bool Ok() => Summer > .65 && EveNow < .55 && !(Wet > .2) && CamDist() < 44;   // thrOk

        sealed class Spot { public int C; public double K; }

        List<Spot> Spots(bool any)
        {
            var L = new List<Spot>(); var u = ToCam(); double tx = CamX(), tz = CamZ();
            var farms = sites.List.FindAll(b => b.T == "farm" && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J)) && Hyp(b.I + 1 - tx, b.J + 1 - tz) < 14);
            Sort(farms, (p, q) => Hyp(p.I + 1 - tx, p.J + 1 - tz) - Hyp(q.I + 1 - tx, q.J + 1 - tz));
            var halls = sites.List.FindAll(b => (b.T == "hall" || b.T == "nhall") && b.Done);
            foreach (var b in farms)
            {
                if (!any && !OnView(b.I + 1, land.StandY(b.I + 1, b.J + 1), b.J + 1, .85, .85)) continue;
                for (int j = b.J - 3; j <= b.J + 4; j++)
                    for (int i = b.I - 3; i <= b.I + 4; i++)
                    {
                        if (!land.Inb(i, j)) continue;
                        int c = land.Idx(i, j); double x = i + .5, z = j + .5; if (!Meadow(c, b) || land.Obj[c] != 0 || Mud != null && Mud(c) || land.Path[c] != 0 || folk.IsShore(c)) continue;
                        if (halls.Exists(h => { int g = Construction.Big(h.T) ? 2 : 1; return Hyp(x - h.I - g, z - h.J - g) < 3.2; }) || !Seen(c, u[0], u[1])) continue;
                        double k = Hyp(x - b.I - 1, z - b.J - 1); foreach (var d in DIRS) if (!land.Inb(i + d[0], j + d[1]) || land.Heights[land.Idx(i + d[0], j + d[1])] != land.Heights[c] || sites.WaterAt(land.Idx(i + d[0], j + d[1]))) k += 1;
                        if (Math.Abs(x - b.I - 1) > 2.6 || Math.Abs(z - b.J - 1) > 2.6) k += 3;
                        if (Beasts != null) k += Beasts(b, x, z);
                        if (sites.List.Exists(o => o != b && o.T != "farm" && o.T != "weaver" && sites.InRing(c, o))) k += 3;
                        L.Add(new Spot { C = c, K = k + Crowd(x, z, 1.2) * 1.5 });
                    }
            }
            Sort(L, (p, q) => p.K - q.K); SeenFirst(L, 6, s => s.C); return L;
        }

        public override bool Start(bool any)   // thrStart
        {
            if (St != "off" || !any && !Ok()) return false;
            var L = Spots(any); var u = ToCam();
            for (int s = 0; s < Math.Min(6, L.Count); s++)
            {
                int c = L[s].C; double x = c % land.W + .5, z = c / land.W + .5; var free = folk.People.FindAll(f => Hyp(f.X - x, f.Z - z) < 25 && Comes(f, x, z) && folk.SceneFree(f)); Sort(free, (p, q) => Hyp(p.X - x, p.Z - z) - Hyp(q.X - x, q.Z - z));
                if (free.Count < 2) return false;
                List<int> a = WayTo(free[0], c), b = WayTo(free[1], c); if (a == null || b == null) continue;
                Band.Clear(); Band.Add(free[0]); Band.Add(free[1]); C = c; X = x; Z = z; Gy = land.StandY(x, z); Ry = Math.Atan2(u[0], u[1]);
                Array.Clear(Flat, 0, 5); Lay = Grain = Straw = Age = 0; G = 1; On = true; Beat[0] = Beat[1] = -1; SetOff(new List<List<int>> { a, b }); return true;
            }
            return false;
        }
        protected override void End() { Dismiss(.6, 1); St = "off"; Cool = 220 + Rand() * 120; if (Grain < .05) On = false; }   // thrFinish

        void Hit(int i)   // thrHit
        {
            Hits++; double lx = i != 0 ? -.04 : .04; for (int k = 0; k < 5; k++) { double x = (k - 2) * .06; if (i != 0 ? x <= .045 : x >= -.045) Flat[k] = Math.Min(1, Flat[k] + .05); }
            Grain = Math.Min(1, Grain + .018); if (NearCam(C) && CamDist() < 38) { Beep(92 + Rand() * 20, .09, .016, "square", 60); Beep(380 + Rand() * 60, .03, .004, "sawtooth", 200); }
            if (Reduced) return;
            for (int q = 0; q < 5; q++)
            {
                last = (last + 1) % CHAFF; var p = bits[last]; double a = Rand() * 6.283, sp = .08 + Rand() * .2, ox = lx + (Rand() - .5) * .08, oz = (Rand() - .5) * .2; var at = Pt(ox, oz);
                p.A = 0; p.L = 1.2 + Rand() * .8; p.X = at[0] + TerraMath.Wdx(at[0], at[1]); p.Y = land.StandY(X, Z) + .05; p.Z = at[1] + TerraMath.Wdz(at[0], at[1]);
                p.Vx = Math.Sin(a) * sp; p.Vz = Math.Cos(a) * sp; p.Vy = .35 + Rand() * .35; p.R = Rand() * 6.283;
            }
        }

        double Swing(Folk.Person f, double ph)   // thrFlail: draws the flail at a phase 0..1; how far the resident bends with the stroke
        {
            double ry = Math.Atan2(X - f.X, Z - f.Z), dx = Math.Sin(ry), dz = Math.Cos(ry), phi, psi, k = 0;   // the handle's and the beater's angles from the vertical
            if (ph < .55) { double e = ph / .55, s = e * e * (3 - 2 * e); phi = 2.35 + (-.3 - 2.35) * s; psi = phi - .9; }
            else if (ph < .8) { double e = (ph - .55) / .25, s = e * e; phi = -.3 + 2.65 * s; psi = phi - 1.2 + .415 * s; k = s; }
            else { phi = 2.35; psi = Math.PI / 2; k = 1 - (ph - .8) / .2; }
            double[] h = { f.X + TerraMath.Wdx(f.X, f.Z) + dx * .06, land.StandY(f.X, f.Z) + .24, f.Z + TerraMath.Wdz(f.X, f.Z) + dz * .06 }, e2 = { h[0] + dx * Math.Sin(phi) * .28, h[1] + Math.Cos(phi) * .28, h[2] + dz * Math.Sin(phi) * .28 };
            Handles.Add(M4.Look(h, e2)); Beaters.Add(M4.Look(e2, new[] { e2[0] + dx * Math.Sin(psi), e2[1] + Math.Cos(psi), e2[2] + dz * Math.Sin(psi) })); return k;
        }

        bool Lose(double dt)
        {
            if (Band.Count < 2 || Band.Exists(f => !folk.People.Contains(f))) return true;
            if (St != "go") return Broken || land.Obj[C] != 0 || land.Bld[C] != 0;
            return (W += dt) > 60 || !Here[0] && Band[0].Next != Hook || !Here[1] && Band[1].Next != Hook;
        }

        void Work(double dt)
        {
            if (St == "go") { if (!Here[0] || !Here[1]) return; Next("set", 1.4); Ax = new[] { Band[0].X, Band[1].X }; Az = new[] { Band[0].Z, Band[1].Z }; }
            U += dt; double e = Math.Min(1, U / Dur), sk = e * e * (3 - 2 * e); bool m = !Reduced; string st = St;
            for (int i = 0; i < 2; i++)
            {
                var f = Band[i]; double sd = i != 0 ? 1 : -1; var p = st == "done" ? Pt(sd * .42, -.12) : Pt(sd * .3, 0);
                if (st == "set") { f.X = Ax[i] + (p[0] - Ax[i]) * sk; f.Z = Az[i] + (p[1] - Az[i]) * sk; }
                else { double k = Math.Min(1, dt * (st == "done" ? 3 : 8)); f.X += (p[0] - f.X) * k; f.Z += (p[1] - f.Z) * k; }
                f.Rot = Math.Atan2(X - f.X, Z - f.Z);
            }
            if (st == "set") { Lay = sk; foreach (var f in Band) f.RotX += ((m ? .3 : .18) - f.RotX) * Math.Min(1, dt * 6); if (e >= 1) { Next("thresh", 16); Beat[0] = Beat[1] = -1; } }
            else if (st == "thresh")
            {
                for (int i = 0; i < 2; i++)
                {
                    double ph = (U / 1.1 + (i != 0 ? .5 : 0)) % 1, was = Beat[i]; Beat[i] = ph; if (was >= 0 && was < .8 && ph >= .8) Hit(i);
                    double k = Swing(Band[i], ph); Band[i].RotX += ((m ? .08 + .25 * k : .12) - Band[i].RotX) * Math.Min(1, dt * 10);
                }
                if (!Said && NearCam(C) && CamDist() < 38 && Hits >= 4) { Said = true; Tell("thresh1", "Двое жителей молотят снопы цепами"); }   // «Жители впервые молотили снопы цепами»
                if (e >= 1) { Next("done", 2.4); Straw = 0; for (int k = 0; k < 5; k++) Flat[k] = Math.Max(Flat[k], .85); }
            }
            else { Straw = sk; foreach (var f in Band) f.RotX += ((m ? .35 * Math.Abs(Math.Sin(U * 3)) : .2) - f.RotX) * Math.Min(1, dt * 6); if (e >= 1) { Straw = 1; End(); } }
        }

        public override void Update(double dt, double t)
        {
            Hide();
            if (St == "off")
            {
                if (On) { Age += dt; if (Age > 200 || lands.Hidden(C) || land.Obj[C] != 0 || land.Bld[C] != 0 || Hyp(X - CamX(), Z - CamZ()) > 25) { G -= dt / .8; if (G <= 0) { On = false; G = 0; } } }
                if (!On && (Cool -= dt) <= 0) { Cool = 20; if (Ok() && Start(false)) Cool = 200; }
            }
            else if (Lose(dt)) End(); else Work(dt);
            double wx = Math.Sin(WindA()) * Wind * .18, wz = Math.Cos(WindA()) * Wind * .18;
            foreach (var p in bits)
            {
                if (p.A >= p.L) continue;
                p.A += dt; p.Vy -= .9 * dt; p.X += (p.Vx + wx) * dt; p.Z += (p.Vz + wz) * dt; p.Y += p.Vy * dt; p.Vx *= 1 - dt * 1.5; p.Vz *= 1 - dt * 1.5; p.R += dt * 6;
                Chaff.Add(M4.Xyz(p.X, p.Y, p.Z, p.R, p.R * .7, 0, Math.Max(.01, Math.Min(1, (p.L - p.A) * 3))));
            }
            if (On) Lying();
        }

        void Lying()   // the canvas, the sheaves, the grain and the straw
        {
            double g = Math.Max(.01, G), y0 = land.StandY(X, Z), lay = St == "go" ? 0 : Lay, gone = St == "off" ? 1 : Straw; var w = Wl(X, Z); var turn = M4.RY(Ry);
            Canvas.Add(M4.Mul(M4.T(w[0], y0 + .003, w[1]), turn, M4.S(g, 1, g))); var mid = M4.Mul(M4.T(w[0], y0 + .008, w[1]), turn);
            if (lay > 0 && gone < 1)
                for (int k = 0; k < 5; k++)
                {
                    double q = Flat[k], sl = Math.Max(.01, lay * (1 - gone)), sy = Math.Max(.05, 1 - .62 * q) * (1 - gone);
                    Sheaves.Add(M4.Mul(mid, M4.T((k - 2) * .06 - gone * .12, 0, gone * (-.3 + .05 * k)), M4.RY(k % 2 != 0 ? .08 : -.06), M4.S(sl, sy, sl)), new[] { 1 + .12 * q, 1 + .1 * q, 1 + .02 * q });
                }
            if (Grain > 0) { double k = Math.Sqrt(Grain) * g; Heap.Add(M4.Mul(mid, M4.T(0, 0, .05), M4.S(k, k, k))); }
            double sw = (St == "off" ? 1 : St == "done" ? Straw : 0) * g; if (sw <= .01) return;
            var p = Pt(-.15, -.36); var at = Wl(p[0], p[1]); Hay.Add(M4.Mul(M4.T(at[0], land.StandY(at[0], at[1]), at[1]), turn, M4.S(sw, sw, sw)));
        }
    }
}
