// A two-man saw (step U658), the prototype's updateSaw152 (PL, plStart, plStand, plDrawChocks): by day (eve under .5), not in rain or a storm over .3, the
// camera within 44 (on the page in autumn and early winter, which this game does not have), on a free open cell round the finished house nearest to the
// view (within 12) where nothing tall stands toward the camera. The two nearest free residents within 25 stand on both sides of a log on a sawhorse, the
// log lying along the view. go → set .8 s → for each cut: saw 3.2 s (the saw goes to and fro at 1.1 Hz and sinks, each leans on their pull, sawdust) →
// drop .5 s (the chock falls onto the pile) → slide .6 s (the log moves on) → … three times → stack 1.2 s (the rest of the log goes onto the pile) →
// left: both are free, the sawhorse and the pile stay 40 s → off. The first time goes in the chronicle
// (the page uses the see-saw's key for it), with a message near the view. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class TwoManSaw : CompanyScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "saw", "drop", "slide", "stack", "left" };
        static readonly double[][] PILE = { new[] { .3, .048, -.07 }, new[] { .3, .048, .07 }, new[] { .3, .13, 0 }, new[] { .3, .048, .2 } };   // PL_PILE
        const int DUST = 0xead6a6; const double LOG = .235;   // the log's middle above the ground
        protected override string Hook => "saw2";
        public int Cuts;
        public double From = -.4, To = .4, Till, Grit;   // PL.xl, PL.xr: the log's ends; PL.bt: how long the pile stays; PL.sd: to the next sawdust
        public Action<double, double, double, double, double, double, double, double, int> Chip;   // a bit of sawdust: x, y, z, its speed, life, size and colour (Core/Clods)
        public readonly Part Horse, Log, Chocks, Saw;

        public TwoManSaw(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 152) : base(land, lands, sites, folk, seed)
        {
            Cool = 60; Horse = NewPart("rs_pl_horse", 1, true); Log = NewPart("rs_pl_log", 1, true); Chocks = NewPart("rs_pl_chock", 4, true); Saw = NewPart("rs_pl_saw", 1, false);
        }

        public override bool Ok() => EveNow < .5 && !(Wet > .3) && CamDist() < 44;   // plOk

        // how far from the camera, +4 a tree around, +8 a building and +3 a tree toward the camera
        double Cost(int c)
        {
            int i = c % land.W, j = c / land.W; double dx = CamPX() - i - .5, dz = CamPZ() - j - .5, k = Hyp(i + .5 - CamPX(), j + .5 - CamPZ()), l = Hyp(dx, dz); if (l == 0) l = 1;
            for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) if (land.Inb(i + di, j + dj) && land.Obj[land.Idx(i + di, j + dj)] == Flora.T_TREE) k += 4;
            for (int st = 1; st <= 3; st++) { int q = CellAt(i + .5 + dx / l * st, j + .5 + dz / l * st); if (land.Bld[q] != 0) k += 8; else if (land.Obj[q] == Flora.T_TREE) k += 3; }
            return k;
        }

        public override bool Start(bool any)           // plStart
        {
            if (St != "off" || !any && !Ok()) return false;
            double tx = CamX(), tz = CamZ(); var houses = sites.List.FindAll(b => b.T == "house" && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J)) && Hyp(b.I + 1 - tx, b.J + 1 - tz) < 12);
            Sort(houses, (p, q) => Hyp(p.I + 1 - tx, p.J + 1 - tz) - Hyp(q.I + 1 - tx, q.J + 1 - tz));
            foreach (var b in houses)
            {
                var L = new List<int>(); var cost = new Dictionary<int, double>();
                for (int j = b.J - 1; j <= b.J + 2; j++)
                    for (int i = b.I - 1; i <= b.I + 2; i++) { if (!land.Inb(i, j)) continue; int c = land.Idx(i, j); if (sites.InRing(c, b) && PlCell(c)) { L.Add(c); cost[c] = Cost(c); } }
                Sort(L, (p, q) => cost[p] - cost[q]);
                foreach (int c in L)
                {
                    int i = c % land.W, j = c / land.W; var free = folk.People.FindAll(f => folk.SceneFree(f) && Hyp(f.X - i - .5, f.Z - j - .5) < 25); if (free.Count < 2) continue;
                    Sort(free, (p, q) => Hyp(p.X - i, p.Z - j) - Hyp(q.X - i, q.Z - j)); List<int> one = WayTo(free[0], c), two = WayTo(free[1], c); if (one == null || two == null) continue;
                    Band.Clear(); Band.Add(free[0]); Band.Add(free[1]); C = c; X = i + .5; Z = j + .5; Gy = land.StandY(X, Z); Ry = Math.Atan2(-(tz - CamPZ()), tx - CamPX()) + (Rand() - .5) * .5;
                    Cuts = 0; From = -.4; To = .4; Till = Grit = 0; SetOff(new List<List<int>> { one, two }); return true;
                }
            }
            return false;
        }
        protected override void End() { Dismiss(.6, 1); St = "off"; Hide(); }   // plFinish

        // a prop at a point of the frame, sx times as long (plMat)
        double[] Lay(double lx, double ly, double lz, double sx = 1) => M4.Mul(M4.T(X + TerraMath.Wdx(X, Z), Gy, Z + TerraMath.Wdz(X, Z)), M4.RY(Ry), M4.T(lx, ly, lz), M4.S(sx, 1, 1));

        void Stand(Folk.Person f, int side, double lean, double dt)   // plStand: at their side of the cut
        {
            double k = 1 - Math.Pow(.75, dt * 20); double[] p = Pt(.2, .36 * side), q = Pt(.2, 0); f.X += (p[0] - f.X) * k; f.Z += (p[1] - f.Z) * k;
            f.Rot = Math.Atan2(q[0] - f.X, q[1] - f.Z); f.RotX = Reduced ? 0 : lean; f.Wait = 99;
        }

        void Dust(double x, double y, double z)        // plDust
        {
            for (int q = 0; q < 2; q++)
            {
                double a = Rand() * 6.28, sp = .05 + Rand() * .1, up = .1 + Rand() * .2, life = .5 + Rand() * .3, size = .1 + Rand() * .08;
                Chip?.Invoke(x, y, z, Math.Cos(a) * sp, up, Math.Sin(a) * sp, life, size, DUST);
            }
        }

        bool Lose(double dt)
        {
            if (Band.Count < 2 || Band.Exists(f => !folk.People.Contains(f))) return true;
            return St == "go" ? (W += dt) > 70 || !Here[0] && Band[0].Next != Hook || !Here[1] && Band[1].Next != Hook : Broken || land.Obj[C] != 0 || land.Bld[C] != 0;
        }

        public override void Update(double dt, double t)
        {
            if (St == "off") { if (Ok() && (Cool -= dt) <= 0) Cool = Start(false) ? 120 + Rand() * 80 : 15; return; }
            if (St == "left") { if ((Till -= dt) <= 0 || land.Obj[C] != 0 || land.Bld[C] != 0) { St = "off"; Hide(); } return; }
            if (Lose(dt)) { End(); return; }
            if (St == "go") { Hide(); if (!Here[0] || !Here[1]) return; Next("set", .8); }
            U += dt; bool near = NearCam(C); double sawY = .265, sawZ = 0, la = 0, lb = 0;
            if (St == "set") { Stand(Band[0], 1, 0, dt); Stand(Band[1], -1, 0, dt); if (U >= .8) Next("saw", 3.2); }
            else if (St == "saw")
            {
                double d = Math.Min(1, U / 3.2), s = Math.Sin(U * 1.1 * 6.283); sawY = .265 - .09 * d; sawZ = s * .1; la = -.12 * s; lb = .12 * s;
                if (Math.Floor(U * 2.2) != Math.Floor((U - dt) * 2.2) && near) Beep(780, .12, .006, "sawtooth", 520);
                if ((Grit -= dt) <= 0) { Grit = .18; var p = Pt(.2, sawZ); Dust(p[0] + TerraMath.Wdx(p[0], p[1]), Gy + .17, p[1] + TerraMath.Wdz(p[0], p[1])); }
                if (U >= 3.2) { Next("drop", .5); To = .2; }
            }
            else if (St == "drop") { sawY = .3; if (U >= .5) { Cuts++; if (near) Beep(240, .1, .012, "triangle", 150); if (Cuts >= 3) Next("stack", 1.2); else Next("slide", .6); } }
            else if (St == "slide")
            {
                double k = Math.Min(1, U / .6); From = -.4 + .2 * (Cuts - 1) + .2 * k; To = .2 + .2 * k; sawY = .3; la = lb = .08 * Math.Sin(Math.PI * k);
                if (U >= .6) { From = -.4 + .2 * Cuts; To = .4; Next("saw", 3.2); }
            }
            else if (St == "stack")
            {
                la = lb = .35 * Math.Sin(Math.PI * Math.Min(1, U / 1.2)); sawY = -1;
                if (U >= 1.2)
                {
                    if ((ChronOnce == null || ChronOnce("saw152")) && near) Say("Двое жителей пилят дрова двуручной пилой");   // «Жители впервые пилили дрова двуручной пилой»
                    Dismiss(.6, 1); Next("left", 40); Till = 40; Saw.N = Log.N = 0; Cuts = 4; Pile(0, 0); return;
                }
            }
            if (St != "set") { Stand(Band[0], 1, la, dt); Stand(Band[1], -1, lb, dt); }
            Horse.N = Log.N = Saw.N = 0; Horse.Add(Lay(0, 0, 0)); double len = To - From;
            if (St != "stack" && len > .01) Log.Add(Lay((From + To) / 2, LOG, 0, len));
            if (sawY > 0) Saw.Add(Lay(.2, sawY, sawZ));
            Pile(St == "drop" ? Math.Min(1, U / .5) : 1, St == "stack" ? Math.Min(1, U / 1.2) : 0);
        }

        void Pile(double fall, double lift)            // plDrawChocks: the chocks on the pile, the one that falls, the rest of the log
        {
            Chocks.N = 0; int done = St == "drop" ? Cuts : Math.Min(3, Cuts); for (int k = 0; k < done; k++) Chocks.Add(Lay(PILE[k][0], PILE[k][1], PILE[k][2])); var p = PILE[3];
            if (St == "drop") { var q = PILE[Cuts]; Chocks.Add(Lay(.3, LOG + (q[1] - LOG) * fall * fall, q[2] * fall)); }
            if (St == "stack") Chocks.Add(Lay(.1 + (p[0] - .1) * lift, LOG + (p[1] - LOG) * lift + Math.Sin(Math.PI * lift) * .08, p[2] * lift));
            if (St == "left") Chocks.Add(Lay(p[0], p[1], p[2]));
        }
    }
}
