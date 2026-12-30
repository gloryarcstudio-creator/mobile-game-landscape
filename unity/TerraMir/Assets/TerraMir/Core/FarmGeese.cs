// The farm's geese (step U613), the prototype's updateGeese108 (GS, gsStart, gsHonk): five geese graze round the first finished farm like the hens. Now
// and then by day (eve under .6), with the view within 16 of the farm and nearer than 45, when there is an enclosed pond no more than 14 steps away,
// they go to it in single file after the leader, each on the leader's trail, wait on the bank until the line has closed up, paddle about for 25 s and
// come back the same way. The first time goes in the chronicle, with a message. The honking is not ported (its random is drawn). Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class FarmGeese : ResidentScene
    {
        public const int N = 5;                        // GS_N
        public const double BODY = .16;                // step U1133: how far one reaches from its middle (Grazing)
        public static readonly string[] DOING = { "home", "walk", "swim", "back" };
        protected override string Hook => "geese108";
        public sealed class Goose { public double X, Z, Tx, Tz, Wait, Rot, Ph, Sw, Px, Pz; public bool Ok; }   // Sw: how much it swims; Px, Pz: where it is drawn (step U978)
        public readonly List<Goose> List = new List<Goose>();
        public Func<int, bool> Pond = c => false;      // enclosedWater120
        public string Now = "home";                    // GS.st
        public Building Farm; public double T, Lx, Lz, Honk; public int Trips, Pi;   // GS.b, t, lx, lz, honk, n, pi
        public Goose Bully;                            // the one the bully gander's scene has taken over (step U614)
        double sx, sz; List<int> path = new List<int>(); readonly List<int> water = new List<int>(); readonly List<double[]> trail = new List<double[]>();
        readonly Hens hens; public readonly Part Geese; Berths room, swims;

        public FarmGeese(LandShape land, Lands lands, Construction sites, Folk folk, Hens hens, int seed = 108) : base(land, lands, sites, folk, seed)
        {
            this.hens = hens; X = Z = -1e3; Cool = 60; for (int k = 0; k < N; k++) List.Add(new Goose { Rot = k * 1.2, Ph = k * 1.9 }); Geese = NewPart("rs_gs_goose", N, false);
        }

        public bool Home => Now == "home" && Farm != null && Farm.Done && !Farm.Ruin;
        public bool Good(double x, double z) => Farm != null && hens.Land(CellAt(x, z), Farm);   // henLand
        public void Honks(double x, double z, int n, Func<double> rand)   // gsHonk
        {
            if (!(Hyp(x - CamX(), z - CamZ()) < 15 && CamDist() < 46)) return;
            double p = 1 + rand() * .15; Beep(430 * p, .11, .011, "square", 380 * p); Beep(400 * p, .15, .011, "square", 300 * p, .14); if (n > 1) Beep(450 * p, .12, .009, "square", 390 * p, .34);
        }
        static void Look(Goose g, double dx, double dz, double k)   // turnTo
        {
            double da = Math.Atan2(dx, dz) - g.Rot; while (da > Math.PI) da -= 2 * Math.PI; while (da < -Math.PI) da += 2 * Math.PI;
            g.Rot += da * Math.Min(1, k);
        }

        // the pond's cells within two of a cell
        List<int> Near(int c)
        {
            var L = new List<int>(); int ci = c % land.W, cj = c / land.W;
            for (int j = cj - 2; j <= cj + 2; j++) for (int i = ci - 2; i <= ci + 2; i++) if (land.Inb(i, j) && Pond(land.Idx(i, j))) L.Add(land.Idx(i, j));
            return L;
        }
        bool AtPond(int c)
        {
            if (!folk.IsShore(c) || land.Bld[c] != 0) return false; int i = c % land.W, j = c / land.W;
            foreach (var d in DIRS) if (land.Inb(i + d[0], j + d[1]) && Pond(land.Idx(i + d[0], j + d[1]))) return Near(c).Count >= 5;
            return false;
        }

        public bool Start(bool any)   // gsStart
        {
            if (Now != "home" || Farm == null || Bully != null) return false; var b = Farm; if (!any && (Hyp(b.I + 1 - CamX(), b.J + 1 - CamZ()) > 16 || CamDist() > 45)) return false;
            int from = -1;
            for (int r = 0; r < 3 && from < 0; r++)
                for (int j = b.J - r; j <= b.J + 1 + r && from < 0; j++)
                    for (int i = b.I - r; i <= b.I + 1 + r; i++) if (land.Inb(i, j) && land.Bld[land.Idx(i, j)] == 0 && hens.Land(land.Idx(i, j), b)) { from = land.Idx(i, j); break; }
            if (from < 0) return false;
            var p = folk.BfsPath(from, AtPond, folk.Steps(14)); if (p == null || p.Count > 14) return false;
            var w = Near(p.Count > 0 ? p[p.Count - 1] : from); if (w.Count == 0) return false;
            path = new List<int> { from }; path.AddRange(p); Pi = 0; Lx = from % land.W + .5; Lz = from / land.W + .5; Trail(); water.Clear(); water.AddRange(w); Now = "walk"; T = 0; Trips++; Honk = .3;
            for (int k = 0; k < N; k++) { List[k].X = Lx - k * .05; List[k].Z = Lz; }
            return true;
        }
        public int Line => trail.Count;                // how many points the leader's trail has
        void Trail() { trail.Clear(); trail.Add(new[] { Lx, Lz }); }

        bool Step(double dt)   // walkStep: the leader along the path; true when it has come
        {
            if (Pi >= path.Count) return true;
            int c = path[Pi]; double tx = c % land.W + .5, tz = c / land.W + .5, dx = tx - Lx, dz = tz - Lz, d = Hyp(dx, dz), sp = .42 * dt; if (d <= sp) { Lx = tx; Lz = tz; Pi++; } else { Lx += dx / d * sp; Lz += dz / d * sp; }
            var l = trail[trail.Count - 1]; if (Hyp(Lx - l[0], Lz - l[1]) >= .07) trail.Add(new[] { Lx, Lz });
            return false;
        }
        int Gap => land.ArtRevision >= 455 ? 6 : 4;      // how many points of the trail from one to the next: on the page each has its bill in the tail of the one before it (step U978)
        double[] Behind(int k) { int n = trail.Count - 1 - k * Gap; return n >= 0 ? trail[n] : trail[0]; }   // gsTrailPos
        void Aim(Goose g, int c) { g.Tx = c % land.W + .2 + Rand() * .6; g.Tz = c / land.W + .2 + Rand() * .6; }

        void March(double dt)
        {
            bool come = Step(dt); T += dt;
            for (int k = 0; k < N; k++) { var g = List[k]; var p = k > 0 ? Behind(k) : new[] { Lx, Lz }; double dx = p[0] - g.X, dz = p[1] - g.Z; if (Hyp(dx, dz) > .002) Look(g, dx, dz, dt * 8); g.X = p[0]; g.Z = p[1]; g.Sw = 0; }
            if ((Honk -= dt) <= 0) { Honk = 2 + Rand() * 3; int n = 1 + (int)Math.Floor(Rand() * 2); Honks(Lx, Lz, n, Rand); }
            if (!come) return;
            if (trail.Count <= N * Gap + 1 && T <= 40) { if (Now == "walk") trail.Add(new[] { Lx + 1e-4 * (trail.Count % 2), Lz }); return; }   // the leader waits while the line closes up
            if (Now == "walk")
            {
                Now = "swim"; T = 0; sx = Lx; sz = Lz; for (int k = 0; k < N; k++) { Aim(List[k], water[(k * 7 + Trips) % water.Count]); List[k].Wait = 0; }
                Tell("geese1", "Гуси гуськом пошли к воде"); return;   // «Гуси с фермы гуськом сходили к воде поплавать»
            }
            Now = "home"; Cool = Math.Max(Cool, 70 + Rand() * 60); foreach (var g in List) { g.Tx = g.X; g.Tz = g.Z; g.Ok = Good(g.X, g.Z); g.Wait = Rand() * 2; }
        }

        void Swim(double dt)
        {
            T += dt; bool leave = T > 25 || !water.Exists(c => Pond(c));
            foreach (var g in List)
            {
                double dx = (leave ? sx : g.Tx) - g.X, dz = (leave ? sz : g.Tz) - g.Z, d = Hyp(dx, dz), sp = (leave ? .3 : .16) * dt;
                if (d > .02) { double m = Math.Min(d, sp); g.X += dx / d * m; g.Z += dz / d * m; Look(g, dx, dz, dt * 3); }
                else if (!leave && (g.Wait -= dt) <= 0) { Aim(g, water[(int)Math.Floor(Rand() * water.Count)]); g.Wait = 2 + Rand() * 4; }
                g.Sw = Pond(CellAt(g.X, g.Z)) ? 1 : Math.Max(0, g.Sw - dt * 3);
            }
            if (Rand() < dt * .25) Honks(sx, sz, 1, Rand);
            if (leave && List.TrueForAll(g => Hyp(g.X - sx, g.Z - sz) < .06)) { Now = "back"; T = 0; path.Reverse(); Pi = 0; Lx = sx; Lz = sz; Trail(); Honk = .2; }
        }

        void Graze(double dt)
        {
            foreach (var g in List)
            {
                if (g == Bully) continue; double x, z;
                if (!g.Ok || !Good(g.X, g.Z)) { if (!hens.Spot(Farm, Rand, out x, out z, BODY)) { g.Ok = false; continue; } g.X = g.Tx = x; g.Z = g.Tz = z; g.Ok = true; g.Wait = Rand() * 3; }
                double dx = g.Tx - g.X, dz = g.Tz - g.Z, d = Hyp(dx, dz); g.Sw = 0;
                if (d >= .03) { double sp = Math.Min(d, .35 * dt); g.X += dx / d * sp; g.Z += dz / d * sp; Look(g, dx, dz, dt * 5); }
                else if ((g.Wait -= dt) <= 0) { if (hens.Next(Farm, Rand, g.X, g.Z, out x, out z, BODY)) { g.Tx = x; g.Tz = z; } g.Wait = 2 + Rand() * 5; }
            }
        }

        public override void Update(double dt, double t)
        {
            Hide();
            if ((Cool -= dt) <= 0 && Now == "home")
            {
                var farm = sites.List.Find(b => b.T == "farm" && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J))); if (farm != Farm) { Farm = farm; foreach (var g in List) g.Ok = false; }
                Cool = EveNow < .6 && Farm != null && Start(false) ? 80 + Rand() * 60 : 6;
            }
            if (Farm == null || !Farm.Done || Farm.Ruin) { Now = "home"; return; }
            if (Now == "walk" || Now == "back") March(dt); else if (Now == "swim") Swim(dt); else Graze(dt);
            room ??= new Berths(land, N, .35, .18) { Beds = true }; swims ??= new Berths(land, N, .35, .19, true);      // step U978: they give way to each other, to the hens and to the cow
            for (int k = 0; k < N; k++)
            {
                var g = List[k]; if (Now == "home" && !g.Ok || g == Bully) continue; bool walks = (Now == "walk" || Now == "back" || Now == "home" && Hyp(g.Tx - g.X, g.Tz - g.Z) > .03) && !Reduced;
                double x = g.X, z = g.Z; bool wet = g.Sw > .5; (wet ? swims : room).At(k, ref x, ref z, g.Rot, true, walks); g.Px = x; g.Pz = z;
                double y = wet ? WaterY() - .075 + (Reduced ? 0 : Math.Sin(t * 2 + g.Ph) * .006) : land.Tread(x, z) + (walks ? Math.Abs(Math.Sin(t * 10 + g.Ph)) * .012 : 0);
                Geese.Add(M4.Yxz(x + TerraMath.Wdx(x, z), y, z + TerraMath.Wdz(x, z), 0, g.Rot, walks ? Math.Sin(t * 10 + g.Ph) * .08 : 0));
            }
            room.Part(dt); swims.Part(dt);
        }
    }
}
