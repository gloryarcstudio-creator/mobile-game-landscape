// The wedding (step U603), the prototype's wedding of version 92 (WD, wdTry, wdStart, wdParty, wdEnd, updateWedding92): once a year of the valley, in
// the middle of the summer, by day (eve up to .3), the weather at most at .3, with the hall near the view. Four or more free residents within 30 of
// the hall: the nearest becomes the bride (white, with a veil and a wreath), the next the groom (dark, with a hat); they walk to two cells next to
// each other in front of the hall, up to six neighbours come after them. When both have come the party lasts 16 s: petals fall, the couple turn to
// and fro, the guests hop. An arch of flowers grows over the place meanwhile. Not both there in 70 s: no wedding this year. The first one goes in
// the chronicle twice, with a message each. The bells are not ported. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Wedding : CompanyScene
    {
        public static readonly string[] STATES = { "off", "go", "party" };   // the page's first state is "walk"
        const int PETALS = 90, WHITE = 0xf6f3ec, DARK = 0x343a4c;
        static readonly double[][] COL = { Evening.Lin(0xf4a6b8), Evening.Lin(0xffffff), Evening.Lin(0xf7d4dd), Evening.Lin(0xf2c84b), Evening.Lin(0xe86a8a) };
        protected override string Hook => "wed92";
        public Func<double> SkyK, PlayT;               // weather.k, whatever the weather (null: rain and storm only); the time played
        public double T, Toss, Up, Mx, Mz, My; public bool BrideIn, GroomIn; public int LastYear = -1;   // WD.t, .pt, .arch, .mid, .at[1], .bIn, .gIn, .yr
        int brideCol, groomCol; bool placed;
        readonly HashSet<Folk.Person> came = new HashSet<Folk.Person>();     // the guests who are there (f.wd)
        sealed class Petal { public double X, Y, Z, Ph, R, T; public int C; }
        readonly List<Petal> petals = new List<Petal>(); public int Flying => petals.Count;
        public readonly Part Bits, Veil, Hat, Arch;

        public Wedding(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 92) : base(land, lands, sites, folk, seed)
        {
            Cool = 6; Bits = NewTinted("rs_wd_petal", PETALS, false); Veil = NewPart("rs_wd_veil", 1, false); Hat = NewPart("rs_wd_hat", 1, false); Arch = NewPart("rs_wd_arch", 1, true);
        }

        int Year() => (int)Math.Floor(Math.Max(0, PlayT != null ? PlayT() : 0) / (Comet.SEASON_LEN * 4));   // wdYear
        public override bool Ok()
        {
            double s = Phase != null ? Phase() : .5; var h = sites.Hall;
            return h != null && h.Done && !h.Ruin && !(s < .1 || s > .9) && !(EveNow > .3) && !((SkyK != null ? SkyK() : Wet) > .3) && LastYear != Year() && NearCam(land.Idx(h.I, h.J));
        }
        static bool Blocked(LandShape land, int x) => land.Obj[x] != 0 && land.Obj[x] != 10 || land.Bld[x] != 0;   // pathBlocked92

        public override bool Start(bool any)
        {
            var hb = sites.Hall; if (hb == null || !hb.Done || St != "off") return false;
            double hx = hb.I + 1, hz = hb.J + 1; var L = new List<Folk.Person>(); foreach (var f in folk.People) if (Hyp(f.X - hx, f.Z - hz) < 30 && folk.SceneFree(f)) L.Add(f);
            Sort(L, (a, c) => Hyp(a.X - hx, a.Z - hz) - Hyp(c.X - hx, c.Z - hz)); if (L.Count < 4) return false;
            // in front of the town hall, as on the page, or anywhere round it. Step U979: on a lawn and not in the flower beds, if need be some cells further; in beds only when there is no lawn
            bool before = true, clear = folk.Zones && land.Kerbs != null, wide = false;
            bool Near(int x, bool front) => !wide ? Folk.FestNear(land, hb, x, front) : land.Bld[x] == 0 && Math.Abs(x % land.W - hb.I - .5) < WIDE && Math.Abs(x / land.W - hb.J - .5) < WIDE;
            bool Front(int x) => Near(x, before) && !land.Taken(x) && land.Heights[x] >= 2 && !Blocked(land, x) && !(clear && land.Planted(x));
            // The page sends the bride to the nearest free cell and then asks everybody to come and stand beside her. In a town that has grown up to
            // its hall there may be no two free cells side by side: no wedding ever, and every six seconds forty residents looked for a way that is
            // not there. In the game she goes only where there is room for two, on one level, if need be at the side of the hall or behind it (U698)
            bool Beside(int x, int y) => Front(y) && land.Heights[x] == land.Heights[y] && folk.Reaches(x, y);
            bool Pair(int x) { if (!Front(x)) return false; int i = x % land.W, j = x / land.W; return i > 0 && Beside(x, x - 1) || i < land.W - 1 && Beside(x, x + 1) || j > 0 && Beside(x, x - land.W) || j < land.H - 1 && Beside(x, x + land.W); }
            Func<int, bool> stand = Front;
            if (folk.Zones)
            {
                bool Room() { int r = wide ? (int)WIDE : 4; for (int j = hb.J - r; j <= hb.J + 1 + r; j++) for (int i = hb.I - r; i <= hb.I + 1 + r; i++) if (land.Inb(i, j) && Pair(land.Idx(i, j))) return true; return false; }
                stand = Pair; if (!Room()) { before = false; if (!Room()) { if (!clear) return false; wide = true; if (!Room()) { wide = clear = false; before = true; if (!Room()) { before = false; if (!Room()) return false; } } } }
            }
            List<int> Way(Folk.Person f, Func<int, bool> goal) { var p = folk.Search(folk.CellOf(f), goal, land.Idx(hb.I, hb.J), 5, folk.Steps(34)); return p == null || p.Count > 34 ? null : p; }
            int Goal(Folk.Person f, List<int> p) => p.Count > 0 ? p[p.Count - 1] : folk.CellOf(f);
            Folk.Person bride = null, groom = null; List<int> pb = null, pg = null;
            foreach (var f in L) { pb = Way(f, stand); if (pb != null) { bride = f; break; } } if (bride == null) return false;
            int cb = Goal(bride, pb), ci = cb % land.W, cj = cb / land.W; bool Next2(int x) => x != cb && Math.Abs(x % land.W - ci) + Math.Abs(x / land.W - cj) == 1 && Front(x) && (!folk.Zones || Beside(cb, x));
            foreach (var f in L) { if (f == bride) continue; pg = Way(f, Next2); if (pg != null) { groom = f; break; } } if (groom == null) return false;
            int cg = Goal(groom, pg), gi = cg % land.W, gj = cg / land.W; var taken = new HashSet<int> { cb, cg }; var paths = new List<List<int>> { pb, pg };
            Band.Clear(); came.Clear(); Band.Add(bride); Band.Add(groom);
            foreach (var f in L)
            {
                if (Band.Count >= 8) break; if (f == bride || f == groom) continue;
                var p = Way(f, x => !taken.Contains(x) && Front(x)) ?? (clear ? Way(f, x => !taken.Contains(x) && Near(x, false) && land.Heights[x] >= 2 && !Blocked(land, x) && !land.Planted(x)) : null) ?? Way(f, x => !taken.Contains(x) && Folk.FestNear(land, hb, x, false) && land.Heights[x] >= 2 && !Blocked(land, x)); if (p == null) continue;
                taken.Add(Goal(f, p)); Band.Add(f); paths.Add(p);
            }
            T = 70; BrideIn = GroomIn = false; brideCol = bride.Col; groomCol = groom.Col; bride.Col = WHITE; groom.Col = DARK; LastYear = Year(); placed = true;
            X = Mx = (ci + gi) / 2.0 + .5; Z = Mz = (cj + gj) / 2.0 + .5; Lanes(ci, cj, gi, gj); X = Mx; Z = Mz; Ry = Math.Atan2(-(double)(gj - cj), gi - ci); Up = 0; My = LandShape.LevelY(land.Heights[cb]) + .6; C = CellAt(Mx, Mz);
            SetOff(paths); Tell("wed0", wide ? "Свадьба! Молодые идут на лужайку, соседи собираются поздравить" : "Свадьба! Молодые идут к ратуше, соседи собираются поздравить"); lawn = wide; return true;   // «В деревне собрались играть свадьбу»
        }

        // step U979: where the two could only be asked into flower beds they stand in the lane beside them, on the side that is open, and the arch with them
        const double WIDE = 7; double sx, sz; bool lawn;
        void Lanes(int ci, int cj, int gi, int gj)
        {
            sx = sz = 0; var k = land.Kerbs; if (!folk.Zones || k == null || land.Obj[land.Idx(ci, cj)] != Kerbs.BED && land.Obj[land.Idx(gi, gj)] != Kerbs.BED) return;
            int dx = ci == gi ? 1 : 0, dz = 1 - dx; 
            int Free(int s) { int n = 0; for (int q = 0; q < 2; q++) { int i = q == 0 ? ci : gi, j = q == 0 ? cj : gj; if (k.Open(i, j, dx * s, dz * s)) n += 3; for (int m = 1; m < 3; m++) if (land.Inb(i + dx * s * m, j + dz * s * m) && land.Bld[land.Idx(i + dx * s * m, j + dz * s * m)] == 0) n++; } return n; }      // the more open side: not under an awning
            double off = (Free(1) >= Free(-1) ? 1 : -1) * Kerbs.LANE; sx = dx * off; sz = dz * off; Mx += sx; Mz += sz;
        }

        // the last steps out of a bed: the two to their places, the guests to the side they came to
        void Aside(double dt)
        {
            for (int k = 0; k < Band.Count; k++)
            {
                var f = Band[k]; if (f.State != "idle" || !(k == 0 ? BrideIn : k == 1 ? GroomIn : came.Contains(f))) continue; int c = folk.CellOf(f); double tx = c % land.W + .5 + sx, tz = c / land.W + .5 + sz;
                if (k > 1) { double d = Hyp(Mx - f.X, Mz - f.Z) + 1e-6; if (!land.Kerbs.Out(f.X + (Mx - f.X) / d * .03, f.Z + (Mz - f.Z) / d * .03, out tx, out tz)) continue; } else if (sx == 0 && sz == 0) continue;
                double x = tx - f.X, z = tz - f.Z, l = Hyp(x, z), s = Math.Min(1, dt * .6 / Math.Max(1e-6, l)); if (l < .04) continue; f.X += x * s; f.Z += z * s;
            }
        }

        public override bool Arrive(Folk.Person f)
        {
            if (f.Next != Hook) return false;
            f.State = "idle"; f.Next = "idle"; int k = Band.IndexOf(f); if (k < 0) return true;
            if (k < 2)
            {
                f.Wait = 99; if (k == 0) BrideIn = true; else GroomIn = true;
                if (BrideIn && GroomIn && St == "go") Party(); return true;
            }
            came.Add(f); f.Wd = St == "party"; f.Wait = St == "party" ? Math.Max(5, T) : 40; f.Rot = Math.Atan2(Mx - f.X, Mz - f.Z) + (Rand() - .5) * .4; return true;
        }

        static readonly int[] BELLS = { 1047, 1175, 1047, 1319 }, TUNE = { 523, 659, 784, 659, 880, 784, 659, 587, 523 };
        void Party()   // wdParty
        {
            St = "party"; T = 16; Toss = 0; Folk.Person b = Band[0], g = Band[1]; b.Rot = Math.Atan2(g.X - b.X, g.Z - b.Z); g.Rot = Math.Atan2(b.X - g.X, b.Z - g.Z); b.Wait = g.Wait = 99;
            foreach (var f in folk.People) if (came.Contains(f) && f.State == "idle") { f.Wait = 14 + Rand() * 3; f.Wd = true; }
            if (NearCam(land.Idx((int)Math.Floor(Mx), (int)Math.Floor(Mz)))) { for (int k = 0; k < 4; k++) Beep(BELLS[k], .9, .022, "sine", 0, k * .32); for (int k = 0; k < 9; k++) Beep(TUNE[k], .26, .03, "triangle", 0, 1.4 + k * .2); }
            Tell("wed1", lawn ? "Свадьба: соседи поздравляют молодых на лужайке" : "Свадьба: соседи поздравляют молодых у ратуши");   // «В деревне сыграли первую свадьбу»
        }

        protected override void End()   // wdEnd
        {
            for (int k = 0; k < 2; k++) { var f = Band[k]; f.Col = k == 0 ? brideCol : groomCol; f.Wait = Math.Min(f.Wait, .5 + Rand()); if (f.Next == Hook && f.State == "walk") f.Next = "idle"; }
            foreach (var f in folk.People)
            {
                if (f.Next == Hook && f.State == "walk") f.Next = "idle";
                if (came.Contains(f)) { f.Wd = false; if (f.State == "idle") f.Wait = Math.Min(f.Wait, .3 + Rand()); }
            }
            Band.Clear(); came.Clear(); St = "off"; BrideIn = GroomIn = false;
        }

        public override void Update(double dt, double t)
        {
            if (St == "off" && (Cool -= dt) <= 0) { Cool = 6; if (Ok()) Start(false); }
            if (St != "off")
            {
                for (int k = Band.Count - 1; k >= 2; k--) if (came.Contains(Band[k]) ? Band[k].State != "idle" : Band[k].Next != Hook) { came.Remove(Band[k]); Band[k].Wd = false; Band.RemoveAt(k); }   // a guest who has waited long enough goes
                T -= dt; if (!folk.People.Contains(Band[0]) || !folk.People.Contains(Band[1]) || T <= 0) End();
            }
            if (St != "off" && folk.Zones && land.Kerbs != null) Aside(dt);
            bool party = St == "party"; if (party && (Toss -= dt) <= 0 && T > 2.5) { Toss = .12; for (int k = 0; k < 2; k++) Throw(); }
            Fall(dt, t); Veil.N = Hat.N = Arch.N = 0;
            if (St != "off")
            {
                Folk.Person b = Band[0], g = Band[1];
                if (party && BrideIn && GroomIn) { double sw = Reduced ? 0 : Math.Sin(t * 2.2) * .25; b.Rot = Math.Atan2(g.X - b.X, g.Z - b.Z) + sw; g.Rot = Math.Atan2(b.X - g.X, b.Z - g.Z) - sw; }
                Veil.Add(Body(b, true)); Hat.Add(Body(g, true));
            }
            Up = Math.Max(0, Math.Min(1, Up + (St != "off" ? dt * 1.6 : -dt * 1.2)));
            if (Up > 0 && placed) { double e = Up < 1 ? 1 - Math.Pow(1 - Up, 3) : 1; Arch.Add(M4.Yxz(Mx, land.StandY(Mx, Mz), Mz, 0, Ry, 0, e)); }
        }

        void Throw()
        {
            double a = Rand() * 6.283, r = Rand() * .75; if (petals.Count >= PETALS) petals.RemoveAt(0);
            double y = Rand(), ph = Rand(), turn = Rand(), c = Rand(); petals.Add(new Petal { X = Mx + Math.Sin(a) * r, Z = Mz + Math.Cos(a) * r, Y = My + .8 + y * .45, Ph = ph * 6.28, R = turn * 6.28, C = (int)Math.Floor(c * 5), T = 9 });
        }

        void Fall(double dt, double t)
        {
            Bits.N = 0;
            foreach (var p in petals)
            {
                if (p.T <= 0) continue;
                p.T -= dt; double gy = land.StandY(p.X, p.Z) + .012;
                if (p.Y > gy) { p.Y = Math.Max(gy, p.Y - dt * .32); if (!Reduced) { p.X += Math.Sin(t * 2.1 + p.Ph) * dt * .22; p.Z += Math.Cos(t * 1.7 + p.Ph) * dt * .22; } p.R += dt * 2.4; }
                double s = Math.Min(1, p.T);
                Bits.Add(p.Y > gy ? M4.Xyz(p.X, p.Y, p.Z, Math.Sin(p.R) * 1.2, p.R, Math.Cos(p.R * .8) * .9, s) : M4.Xyz(p.X, p.Y, p.Z, -Math.PI / 2, 0, p.Ph, s), COL[p.C]);
            }
            while (petals.Count > 0 && petals[0].T <= 0) petals.RemoveAt(0);
        }
    }
}
