// The moose of the Forest island (step U638), the prototype's updateMoose (v68): while the island is open, with the view near it, the camera within 48 and the
// evening under .85, a bull with broad antlers, a cow and her calf wander slowly through the wood. Every 3 to 9 s each browses the twigs of a tree beside it,
// its head up, or nibbles the grass, or walks .5 to 1.7 on; the calf keeps within 1.2 of its mother, the cow within 4 of the bull. The bull's autumn call is
// not here: this game keeps the summer. The first sight of them is told. Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class MooseFamily : WildScene
    {
        public const int N = 3;                        // ELK_N: the bull, the cow, the calf
        public static readonly double[][] COLS = { new[] { .72, .7, .68 }, new[] { .86, .84, .8 }, new[] { 1, .93, .84 } };   // ELK_COL, linear
        public sealed class Moose { public double X, Z, A, Tx, Tz, Hd = .3, T, Ph, Sc; public int Br; }   // Br: 0 on its way, 1 at the twigs, 2 at the grass
        public readonly List<Moose> Family = new List<Moose>();
        public readonly Part Bodies, Heads, Antlers;

        public MooseFamily(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 69) : base(land, lands, sites, folk, seed, 3)
        {
            Bodies = NewTinted("rs_elk_body", N, true); Heads = NewTinted("rs_elk_head", N, true); Antlers = NewPart("rs_elk_ant", 1, true);
        }

        bool Gather()
        {
            int c0 = Spot(1.5, 1.5, 5); if (c0 < 0) return false;
            double x0 = c0 % land.W + .5, z0 = c0 / land.W + .5;
            for (int k = 0; k < N; k++)
            {
                double x = x0, z = z0;
                for (int q = 0; q < 14; q++) { double a = Rand() * 6.283, r = (k == 0 ? 1.4 : .5) + Rand() * .8, xx = x0 + Math.Cos(a) * r, zz = z0 + Math.Sin(a) * r; if (Walk(x0, z0, xx, zz, true)) { x = xx; z = zz; break; } }
                var m = new Moose { X = x, Z = z, Tx = x, Tz = z }; m.A = Rand() * 6.283; m.T = 1 + Rand() * 4; m.Ph = Rand() * 6.283; m.Sc = k == 2 ? .6 : k == 0 ? 1.08 : 1; Family.Add(m);
            }
            return true;
        }

        int TreeBy(int c)   // treeBy68
        {
            foreach (var d in DIRS) { int x = c % land.W + d[0], y = c / land.W + d[1]; if (land.Inb(x, y) && land.Obj[land.Idx(x, y)] == Flora.T_TREE) return land.Idx(x, y); }
            return -1;
        }

        public override void Update(double dt, double t)
        {
            Hide(); bool on = lands.LandOpen(Isle) && EveNow < .85 && CamDist() < 48 && NearIsle(1.7);
            Fade += ((on ? 1 : 0) - Fade) * Math.Min(1, dt * .5);
            if (Fade < .02) { if (!on) Family.Clear(); return; }
            if (Family.Count > 0 && !Life(CellAt(Family[1].X, Family[1].Z), true)) Family.Clear();
            if (Family.Count == 0 && !Gather()) return;
            for (int k = 0; k < Family.Count; k++)
            {
                var m = Family[k]; double dx = m.Tx - m.X, dz = m.Tz - m.Z, d = Hyp(dx, dz);
                if (d > .03)
                {
                    double st = Math.Min(d, (k == 2 ? .3 : .22) * dt), nx = m.X + dx / d * st, nz = m.Z + dz / d * st; int c = CellAt(nx, nz), cc = CellAt(m.X, m.Z);
                    if ((c == cc || Life(c, true)) && Step(c, cc)) { m.X = nx; m.Z = nz; } else { m.Tx = m.X; m.Tz = m.Z; }
                    m.A += Swing(Math.Atan2(dx, dz) - m.A) * Math.Min(1, dt * 1.8); m.Br = 0;
                }
                else if ((m.T -= dt) <= 0) Choose(m, k);
                double hd = m.Br == 1 ? -.45 + Math.Sin(t * 2.2 + m.Ph) * .08 : m.Br == 2 ? .95 : .25; m.Hd += (hd - m.Hd) * Math.Min(1, dt * 1.6);
                var body = Stand(m.X, m.Z, d > .03 ? Math.Abs(Math.Sin(t * 4 + m.Ph)) * .01 : 0, m.A, 0, 0, 1.3 * m.Sc * Fade); var head = Joint(body, 0, .53, .2, m.Hd);
                Bodies.Add(body, COLS[k]); Heads.Add(head, COLS[k]); if (k == 0) Antlers.Add(head);
            }
            if (Fade > .7) Tell("moose68", "По Лесному острову бродят лоси: лось, лосиха и лосёнок");
        }

        void Choose(Moose m, int k)
        {
            m.T = 3 + Rand() * 6; Moose mom = Family[1], bull = Family[0];
            if (k == 2 && Hyp(mom.X - m.X, mom.Z - m.Z) > .9)
            {
                double x = mom.X - Math.Sin(mom.A) * .5, z = mom.Z - Math.Cos(mom.A) * .5; if (Walk(m.X, m.Z, x, z, true)) { m.Tx = x; m.Tz = z; }
                m.T = 1; return;
            }
            if (Rand() < .45) { int tc = TreeBy(CellAt(m.X, m.Z)); m.Br = tc >= 0 ? 1 : 2; if (tc >= 0) m.A = Math.Atan2(tc % land.W + .5 - m.X, tc / land.W + .5 - m.Z); return; }
            for (int q = 0; q < 8; q++)
            {
                double a = m.A + (Rand() - .5) * 2.6, r = .5 + Rand() * 1.2, x = m.X + Math.Sin(a) * r, z = m.Z + Math.Cos(a) * r;
                if (k == 2 && Hyp(x - mom.X, z - mom.Z) > 1.2 || k != 0 && Hyp(x - bull.X, z - bull.Z) > 4) continue;
                if (Walk(m.X, m.Z, x, z, true)) { m.Tx = x; m.Tz = z; m.Br = 0; break; }
            }
        }
    }
}
