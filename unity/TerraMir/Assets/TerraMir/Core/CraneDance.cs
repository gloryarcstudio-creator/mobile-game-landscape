// The cranes of the Big island (step U640), the prototype's updateCranes71: while the island is open, by day (eve under .7), not in rain over .5, with the view
// within 16 of the island's lake and the camera within 40, a pair stands on the bank. They peck and look about, and every 9 to 21 s they dance for 6.5 s: they
// bow, call, leap with open wings and turn round each other. The first dance is told. Looks and sound only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class CraneDance : WildScene
    {
        const double LAKE_X = 50.5, LAKE_Z = 52.6;
        public sealed class Crane { public double X, Z, A, Nk = .15, Up, W, Ph, T; }   // Nk: the neck; Up: how high it leaps; W: how far the wings are open
        public readonly List<Crane> Pair = new List<Crane>();
        public double DanceIn = 8, Dance, Call;        // crnT, crnDance, crnCall
        public int Dances;                             // crnDances
        public readonly Part Bodies, Necks, Lefts, Rights;

        public CraneDance(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 72) : base(land, lands, sites, folk, seed, 4)
        {
            Bodies = NewPart("rs_crn_body", 2, true); Necks = NewPart("rs_crn_neck", 2, true); Lefts = NewPart("rs_crn_wing_l", 2, true); Rights = NewPart("rs_crn_wing_r", 2, true);
        }

        bool Water(int x, int y) => land.Inb(x, y) && land.Heights[land.Idx(x, y)] <= 1 && land.BridgeAt[land.Idx(x, y)] == 0;

        // crnSpot71: a cell by the lake, best of all a bare one right at the water
        int Bank()
        {
            var shore = new List<int>(); var all = new List<int>();
            for (int j = 47; j <= 58; j++)
                for (int i = 44; i <= 57; i++)
                {
                    double r = Hyp(i + .5 - LAKE_X, j + .5 - LAKE_Z); if (r > 5.2) continue;
                    int c = land.Idx(i, j); if (!Life(c)) continue;
                    all.Add(c); if (r > 4.2) continue;
                    bool near = false; for (int y = j - 2; y <= j + 2 && !near; y++) for (int x = i - 2; x <= i + 2 && !near; x++) near = Water(x, y) && Hyp(x + .5 - LAKE_X, y + .5 - LAKE_Z) < 3.4;
                    if (near) shore.Add(c);
                }
            var bare = shore.FindAll(c => land.Obj[c] == 0); var edge = bare.FindAll(c => Array.Exists(DIRS, d => Water(c % land.W + d[0], c / land.W + d[1])));
            var best = edge.Count > 0 ? edge : bare.Count > 0 ? bare : shore.Count > 0 ? shore : all; return best.Count > 0 ? best[(int)(Rand() * best.Count)] : -1;
        }

        public override void Update(double dt, double t)
        {
            Hide(); bool on = lands.LandOpen(Isle) && EveNow < .7 && Wet <= .5 && CamDist() < 40 && Hyp(CamX() - LAKE_X, CamZ() - LAKE_Z) < 16;
            Fade += ((on ? 1 : 0) - Fade) * Math.Min(1, dt * .6);
            if (Fade < .02) { if (!on) Pair.Clear(); return; }
            if (Pair.Count > 0 && !Life(CellAt(Pair[0].X, Pair[0].Z))) { Pair.Clear(); Fade = 0; }
            if (Pair.Count == 0)
            {
                int c = Bank(); if (c < 0) return;
                double x = c % land.W + .5, z = c / land.W + .5, a = Rand() * 6.283;
                for (int k = 0; k < 2; k++) { double side = k == 1 ? .4 : -.4; Pair.Add(new Crane { X = x + Math.Sin(a) * side, Z = z + Math.Cos(a) * side, A = a + (k == 1 ? -Math.PI / 2 : Math.PI / 2), Ph = k * 1.3, T = 1 + Rand() * 3 }); }
                Dance = 0; DanceIn = 3 + Rand() * 4;
            }
            if (Dance > 0) Dance = Math.Max(0, Dance - dt); else if ((DanceIn -= dt) <= 0) { DanceIn = 9 + Rand() * 12; Dance = 6.5; Dances++; Call = .4; }
            if (Call > 0 && (Call -= dt) <= 0 && Fade > .7 && NearBy(Pair[0].X, Pair[0].Z, 12))
            {
                Beep(620, .32, .01, "triangle", 560); Beep(560, .36, .009, "triangle", 500, .34); Beep(600, .3, .008, "triangle", 540, .7);
            }
            for (int k = 0; k < 2; k++)
            {
                Crane b = Pair[k], o = Pair[1 - k]; double neck, open = 0; b.Up = 0;
                if (Dance > 0)
                {
                    double u = 6.5 - Dance + k * .4, s = Math.Sin(u * 2.2); neck = s < -.35 ? 1.05 : -.12; b.Up = u > 1.2 && u < 5.6 ? Math.Max(0, Math.Sin(u * 3.4)) * .2 : 0; open = b.Up > .02 || s > .3 ? 1 : 0;
                    b.A += Swing(Math.Atan2(o.X - b.X, o.Z - b.Z) + (Math.Sin(u * .9) > .6 ? Math.PI : 0) - b.A) * Math.Min(1, dt * 3);
                }
                else { if ((b.T -= dt) <= 0) b.T = 1.5 + Rand() * 4; neck = b.T < .8 ? 1.15 : .15; b.A += Math.Sin(t * .3 + b.Ph) * dt * .15; }
                b.Nk += (neck - b.Nk) * Math.Min(1, dt * 5); b.W += (open - b.W) * Math.Min(1, dt * 6);
                var body = Stand(b.X, b.Z, b.Up, b.A, 0, 0, Fade); Bodies.Add(body); Necks.Add(Joint(body, 0, .4, .09, b.Nk));
                if (b.W <= .02) continue;
                double flap = b.W * (.55 + Math.Sin(t * (Reduced ? 4 : 9) + b.Ph) * .45); var wide = M4.S(b.W, 1, 1);
                Lefts.Add(M4.Mul(Joint(body, -.04, .4, .02, 0, -flap), wide)); Rights.Add(M4.Mul(Joint(body, .04, .4, .02, 0, flap), wide));
            }
            if (Fade > .7 && Dance > 0) Tell("crane71", "У озера на Большом острове танцуют журавли");
        }
    }
}
