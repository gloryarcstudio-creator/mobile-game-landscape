// Feeding the hens (step U591), the prototype's updateHenfeed185 (KU, kuStart, kuThrow, kuHensFree): by day (eve under .5), not in rain or a storm
// over .3, the camera within 40. The farm: finished, within 12 of the view and on screen, with two hens or more and no hawk over it. The
// place: a free cell level with the farm, .6 to 3.2 from the middle of the hens (1.3 is best, better where nothing hides it), from which grain
// thrown .7 toward them lands where two hens can come straight. One of the three nearest free residents takes a bowl there: go → call 1.4 s →
// throw (five handfuls, one every 1.3 s) → watch (till the grain is gone, or 16 s) → off. The hens run to the nearest handful with grains left and
// eat one every .35 s; before the first they wait before the feeder. The first time near the view goes in the chronicle, with a message, a later
// one has a message at most every 240 s. The sounds are not ported, their random is kept. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class HenFeeder : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "call", "throw", "watch" };
        public const int NH = 5, NG = 7;               // handfuls, grains in each
        protected override string Hook => "henfeed";
        public Func<Building, bool> Alarm;             // the hawk over this farm (null: none)
        public double A, Px, Pz, Nt; public int Thrown, Eaten;   // the way to the hens and the point before them; when the next handful goes
        public sealed class Handful { public double X, Z; public int Left = NG; public bool Land; }
        public sealed class Grain { public int Of, St; public double X, Z, Hx, Hy, Hz, T; }   // St: 0 in the air, 1 on the ground, 2 eaten; the hand it left
        public readonly List<Handful> Handfuls = new List<Handful>(); public readonly List<Grain> Grains = new List<Grain>();
        readonly Hens hens; readonly bool[] fed = new bool[Hens.N], can = new bool[Hens.N]; readonly double[] next = new double[Hens.N];   // each hen: it is fed, it can come, to its next grain
        Building farm; double gx, gy, gz, toldAt = -1e9;
        public readonly Part Bowl, Bits;

        public HenFeeder(LandShape land, Lands lands, Construction sites, Folk folk, Hens hens, int seed = 185) : base(land, lands, sites, folk, seed)
        {
            this.hens = hens; Cool = 90; Bowl = NewPart("rs_ku_bowl", 1, true); Bits = NewPart("rs_ku_grain", NH * NG, false);
        }

        public bool Ok() => EveNow < .5 && !(Wet > .3) && CamDist() < 40;   // kuOk
        bool Ground(double x, double z, Building b) => hens.Land(hens.CellAt(x, z), b);
        bool Straight(double x0, double z0, double x1, double z1, Building b)   // kuLine
        {
            int n = (int)Math.Ceiling(Hyp(x1 - x0, z1 - z0) / .25); for (int k = 1; k <= n; k++) if (!Ground(x0 + (x1 - x0) * k / n, z0 + (z1 - z0) * k / n, b)) return false;
            return true;
        }

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            double tx = CamX(), tz = CamZ(); double Far(Building b) => Hyp(b.I + 1 - tx, b.J + 1 - tz); var u = ToCam(); var F = new List<Building>();
            foreach (var b in sites.List)
            {
                if (b.T != "farm" || !b.Done || lands.Hidden(land.Idx(b.I, b.J)) || !(Far(b) < 12) || hens.List.FindAll(h => h.B == b && h.Ok).Count < 2 || Alarm != null && Alarm(b)) continue;
                int p = F.Count; while (p > 0 && Far(F[p - 1]) > Far(b)) p--; F.Insert(p, b);
            }
            foreach (var b in F)
            {
                double bx = b.I + 1, bz = b.J + 1; if (!OnView(bx, land.StandY(bx, bz), bz, .85, .85)) continue;
                var HH = hens.List.FindAll(h => h.B == b && h.Ok); double hx = 0, hz = 0; foreach (var h in HH) { hx += h.X; hz += h.Z; } hx /= HH.Count; hz /= HH.Count;
                int h0 = land.Heights[land.Idx(b.I, b.J)]; var L = new List<double[]>();   // score, cell, the point before the hens
                for (int j = b.J - 3; j <= b.J + 5; j++)
                    for (int i = b.I - 3; i <= b.I + 5; i++)
                    {
                        if (!land.Inb(i, j)) continue;
                        int c = land.Idx(i, j); if (land.Heights[c] != h0 || land.Bld[c] != 0 || land.Obj[c] != 0 || sites.WaterAt(c) || lands.Hidden(c) || Held(c)) continue;
                        double x = i + .5, z = j + .5, d = Hyp(hx - x, hz - z); if (d < .6 || d > 3.2) continue;
                        double px = x + (hx - x) / d * .7, pz = z + (hz - z) / d * .7; if (!Ground(px, pz, b) || HH.FindAll(h => Straight(h.X, h.Z, px, pz, b)).Count < 2) continue;
                        L.Add(new[] { Math.Abs(d - 1.3) * .5 + (Seen(c, u[0], u[1]) ? 0 : 1.5), c, px, pz });
                    }
                if (L.Count == 0) continue;
                var men = folk.People.FindAll(q => folk.SceneFree(q) && Hyp(q.X - hx, q.Z - hz) < 30); if (men.Count == 0) return false;
                for (int a = 1; a < men.Count; a++) { var v = men[a]; int p = a - 1; while (p >= 0 && Hyp(men[p].X - hx, men[p].Z - hz) > Hyp(v.X - hx, v.Z - hz)) { men[p + 1] = men[p]; p--; } men[p + 1] = v; }   // the nearest first
                foreach (double top in new[] { 1, 2.5, 99 })
                    for (int m = 0; m < men.Count && m < 3; m++)
                    {
                        var f = men[m]; if (!L.Exists(q => q[0] < top)) continue;
                        var way = folk.BfsPath(folk.CellOf(f), x => L.Exists(q => q[0] < top && (int)q[1] == x), folk.Steps(40)); if (way == null || way.Count > 40) continue;
                        int c = way.Count > 0 ? way[way.Count - 1] : folk.CellOf(f); var S = L.Find(q => q[0] < top && (int)q[1] == c); if (S == null) continue;
                        X = c % land.W + .5; Z = c / land.W + .5; Px = S[2]; Pz = S[3]; A = Math.Atan2(Px - X, Pz - Z); farm = b; Thrown = Eaten = 0; Nt = 1.4; Grains.Clear(); Handfuls.Clear();
                        for (int k = 0; k < hens.List.Count; k++) { var h = hens.List[k]; can[k] = h.B == b && h.Ok && Straight(h.X, h.Z, Px, Pz, b); }
                        Call(f, way, c); return true;
                    }
            }
            return false;
        }
        void Finish()                                  // kuFinish: the hens go about their farm again
        {
            Free(.8, 1); F = null;
            for (int k = 0; k < fed.Length; k++)
            {
                var h = hens.List[k]; if (!fed[k] || h.B != farm) continue;
                fed[k] = false; if (Alarm != null && Alarm(farm)) continue;
                if (hens.Spot(farm, out double x, out double z) && Ground(h.X, h.Z, farm)) { h.Tx = x; h.Tz = z; } else { h.Tx = h.X; h.Tz = h.Z; }
                h.Out = 0; h.Wait = 1 + Rand() * 2;
            }
            St = "off"; Grains.Clear(); Handfuls.Clear(); Hide();
        }

        double[] Hand(Folk.Person f) => M4.Mul(M4.Yxz(gx, gy, gz, f.RotX, f.Rot, 0), M4.T(0, .17, .13));   // kuHand
        void Throw(Folk.Person f)                      // kuThrow: eight tries at a place on the farm's ground ahead
        {
            for (int n = 0; n < 8; n++)
            {
                double d = .45 + Rand() * .4, s = (Rand() - .5) * .7, x = X + Math.Sin(A) * d + Math.Cos(A) * s, z = Z + Math.Cos(A) * d - Math.Sin(A) * s; if (!Ground(x, z, farm) || land.Obj[hens.CellAt(x, z)] != 0) continue;
                double ci = Math.Floor(x), cj = Math.Floor(z); x = TerraMath.Clamp(x, ci + .18, ci + .82); z = TerraMath.Clamp(z, cj + .18, cj + .82); var h = Hand(f); Handfuls.Add(new Handful { X = x, Z = z });
                for (int e = 0; e < NG; e++) { double a = Rand() * 6.283, r = Math.Sqrt(Rand()) * .09; Grains.Add(new Grain { Of = Handfuls.Count - 1, X = x + Math.Cos(a) * r, Z = z + Math.Sin(a) * r, Hx = h[12], Hy = h[13], Hz = h[14], T = -e * .02 }); }
                break;
            }
            Thrown++;
        }

        public override void Update(double dt, double t)
        {
            if (St == "off") { if ((Cool -= dt) <= 0) Cool = Start(false) ? 150 + Rand() * 90 : 20; return; }
            var f = F; if (Gone || farm == null || !sites.List.Contains(farm) || !farm.Done || (St == "go" ? Lost(dt) : f.State != "idle")) { Finish(); Cool = 40; return; }
            Folk.Drawn(f, out gx, out gy, out gz); bool near = NearCam(C);
            if (St == "go") { if (!Arr) return; St = "call"; U = 0; }
            U += dt; f.Rot = A;
            if (St == "call") { if (near && (Due(.2, dt) || Due(.55, dt))) { Beep(1500, .06, .008, "sine", 1700); Beep(1500, .06, .008, "sine", 1700, .12); } f.RotX = Reduced ? 0 : .08 * Math.Sin(Math.Min(1, U / 1.4) * Math.PI * 2); if (U >= 1.4) { St = "throw"; U = 0; Nt = 0; } }
            else if (St == "throw")
            {
                double ph = U % 1.3; f.RotX = !Reduced && ph < .45 ? .15 * Math.Sin(Math.PI * ph / .45) : 0;
                if (U >= Nt)
                {
                    Nt += 1.3; Throw(f); if (near) Beep(2400, .08, .003, "sawtooth", 1600);
                    if (!Said && near) { Said = true; if (ChronOnce == null || ChronOnce("henfeed1") || t - toldAt > 240) { toldAt = t; Say("Житель кормит кур: цып-цып-цып!"); } }   // «Житель впервые покормил кур зерном»
                    if (Thrown >= NH) { St = "watch"; U = 0; }
                }
            }
            else { f.RotX = 0; if (U > 16 || Grains.TrueForAll(g => g.St == 2)) { Finish(); Cool = 150 + Rand() * 90; return; } }
            Hide(); Bowl.Add(Hand(f));
            foreach (var g in Grains) if (g.St == 0 && (g.T += dt) >= .5) { g.St = 1; Handfuls[g.Of].Land = true; }
            if (Alarm == null || !Alarm(farm)) Hunt(dt, near);
            foreach (var g in Grains)
            {
                if (g.St == 2 || g.T < 0) continue;
                double x = g.X + TerraMath.Wdx(g.X, g.Z), z = g.Z + TerraMath.Wdz(g.X, g.Z), y = land.StandY(g.X, g.Z) + .005;
                if (g.St == 0) { double e = Math.Min(1, g.T / .5); x = g.Hx + (x - g.Hx) * e; z = g.Hz + (z - g.Hz) * e; y = g.Hy + (y - g.Hy) * e + Math.Sin(Math.PI * e) * .18; }
                Bits.Add(M4.Mul(M4.T(x, y, z), M4.RY(g.X * 17)));
            }
        }

        void Hunt(double dt, bool near)                // the hens after the grain
        {
            int k = -1;                                // the number of the hen among those that can come
            for (int i = 0; i < hens.List.Count; i++)
            {
                var h = hens.List[i]; if (h.B != farm || !h.Ok || !can[i]) continue;
                k++; Handful best = null; double bd = 1e9; foreach (var s in Handfuls) { if (!s.Land || s.Left <= 0) continue; double d = Hyp(s.X - h.X, s.Z - h.Z); if (d < bd) { bd = d; best = s; } }
                if (best == null)
                {
                    if (St != "watch") { fed[i] = true; h.Tx = Px + Math.Cos(k * 2.1) * .15; h.Tz = Pz + Math.Sin(k * 2.1) * .15; if (!Ground(h.Tx, h.Tz, farm)) { h.Tx = h.X; h.Tz = h.Z; } h.Out = 1; h.Wait = 2; }
                    else if (fed[i]) { fed[i] = false; h.Out = 0; h.Tx = h.X; h.Tz = h.Z; h.Wait = 1; }
                    continue;
                }
                fed[i] = true; h.Tx = best.X + Math.Cos(k * 2.4 + h.Ph) * .06; h.Tz = best.Z + Math.Sin(k * 2.4 + h.Ph) * .06; h.Out = 1; h.Wait = 2;
                if (!(Hyp(h.X - h.Tx, h.Z - h.Tz) < .12) || (next[i] -= dt) > 0) continue;
                next[i] = .35; var g = Grains.Find(q => q.St == 1 && Handfuls[q.Of] == best); if (g == null) continue;
                g.St = 2; best.Left--; Eaten++; if (near && Rand() < .4) Beep(560 + Rand() * 80, .05, .006, "square", 460);   // a soft cluck
            }
        }
    }
}
