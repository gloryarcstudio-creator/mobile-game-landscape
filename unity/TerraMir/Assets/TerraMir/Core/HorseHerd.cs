// The wild horses of the Southern land (step U637), the prototype's updateHorses (v68) with the roll of v334 (hrlPose, hrlPut, updateHrl334): while the land
// is open, by day (eve under .8), not in rain over .5, with the view near it and the camera within 48, five horses graze on the best meadow near the view,
// the last one a foal that keeps to the leader. Each lowers and lifts its head and strolls within 2.6 of the leader; every 35 to 75 s the herd gallops off to
// another meadow five to ten steps away, round the trees and the rocks. Every 45 to 95 s one that stands idle lies down and rolls on its back for 9 s, the
// dust flying. Hoofbeats and a neigh are heard near by. The first sight of the herd and the first roll are told. Looks and sound only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class HorseHerd : WildScene
    {
        public const int N = 5;                        // HRS_N
        public static readonly int[] COLS = { 0x9a6038, 0x6e4428, 0xd2cbbf, 0x3a3230, 0xb88a58 };   // HRS_COL
        public sealed class Horse { public double X, Z, A, Tx, Tz, Sp, Hd, T, Ph, Sc, Rl; public bool Gz; public int Rs; public List<int> Path; }
        public readonly List<Horse> Herd = new List<Horse>();
        public readonly List<Stable.Puff> Dust = new List<Stable.Puff>();   // HRL.pf
        public double Gallop, GallopIn = 25, Neigh = 10, Hoofs, HoofIn, RollIn = 30;   // hrsGal, hrsGalT, hrsNeigh, hrsHoof, hrsHoofT, hrlT
        public int Runs, Rolls;                        // hrsRuns, HRL.n
        public readonly Part Bodies, Heads, Puffs;
        readonly double[][] cols;

        public HorseHerd(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 68) : base(land, lands, sites, folk, seed, 1)
        {
            Bodies = NewTinted("rs_hrs_body", N, true); Heads = NewTinted("rs_hrs_head", N, true); Puffs = NewPart("rs_pol_puff", 20, false, Stable.PUFF_COL, Stable.PUFF_A);
            cols = Array.ConvertAll(COLS, Evening.Lin);
        }

        public override void Update(double dt, double t) { Hide(); Graze(dt, t); Blow(dt); }

        // the herd on the meadow near the view
        bool Gather()
        {
            int c0 = Spot(2, 1.5, 7); if (c0 < 0) return false;
            double x0 = c0 % land.W + .5, z0 = c0 / land.W + .5;
            for (int k = 0; k < N; k++)
            {
                double x = x0, z = z0;
                for (int q = 0; q < 12; q++) { double a = Rand() * 6.283, r = .5 + Rand() * 1.4, xx = x0 + Math.Cos(a) * r, zz = z0 + Math.Sin(a) * r; if (Walk(x0, z0, xx, zz)) { x = xx; z = zz; break; } }
                var h = new Horse { X = x, Z = z, Tx = x, Tz = z }; h.A = Rand() * 6.283; h.Hd = Rand(); h.Gz = Rand() < .6; h.T = Rand() * 4; h.Ph = Rand() * 6.283; h.Sc = k == N - 1 ? .62 : 1 + k % 3 * .04;
                Herd.Add(h);
            }
            Gallop = 0; return true;
        }

        // off to another meadow: the leader to a cell five steps away or more, each of the others to the nearest free one to it that it can reach
        void SetOff()
        {
            var ld = Herd[0]; GallopIn = 35 + Rand() * 40;
            var far = Around(CellAt(ld.X, ld.Z), 10).FindAll(c => Steps(c) >= 5); if (far.Count == 0) return;
            int g = far[(int)(Rand() * far.Count)]; double gx = g % land.W + .5, gz = g / land.W + .5; var used = new HashSet<int> { g }; ld.Path = Way(g); int most = ld.Path.Count;
            foreach (var h in Herd)
            {
                h.Gz = false; h.Tx = h.X; h.Tz = h.Z; if (h == ld) continue;
                int b = -1; double bd = 1e9;
                foreach (int c in Around(CellAt(h.X, h.Z), 16)) { if (used.Contains(c)) continue; double dd = Hyp(c % land.W + .5 - gx, c / land.W + .5 - gz); if (dd < bd) { bd = dd; b = c; } }
                h.Path = b >= 0 && bd < 3.5 ? Way(b) : new List<int>(); if (b >= 0) used.Add(b); most = Math.Max(most, h.Path.Count);
            }
            Gallop = most / 2.1 + 1.5; Runs++; if (NearBy(ld.X, ld.Z, 16)) Hoofs = Gallop;
        }

        static bool Going(Horse h) => h.Path != null && h.Path.Count > 0;

        void Graze(double dt, double t)
        {
            bool on = lands.LandOpen(Isle) && EveNow < .8 && Wet <= .5 && CamDist() < 48 && NearIsle(1.5);
            Fade += ((on ? 1 : 0) - Fade) * Math.Min(1, dt * .6);
            if (Fade < .02) { if (!on) Herd.Clear(); return; }
            if (Herd.Count > 0 && !Life(CellAt(Herd[0].X, Herd[0].Z))) Herd.Clear();
            if (Herd.Count == 0 && !Gather()) return;
            var ld = Herd[0];
            if (Gallop > 0) { Gallop -= dt; if (Gallop <= 0) foreach (var h in Herd) { h.Path = null; h.Tx = h.X; h.Tz = h.Z; h.Gz = true; h.T = 2 + Rand() * 3; } }
            else if ((GallopIn -= dt) <= 0) SetOff();
            bool gal = Gallop > 0;
            if (!gal && Fade > .7 && (RollIn -= dt) <= 0)
            {
                RollIn = 45 + Rand() * 50; var idle = Herd.FindAll(h => h.Sc > .8 && h.Rl == 0 && Hyp(h.Tx - h.X, h.Tz - h.Z) <= .04 && !Going(h));
                if (idle.Count > 0) { var h = idle[(int)(Rand() * idle.Count)]; h.Rl = .001; h.Rs = Rand() < .5 ? 1 : -1; }
            }
            for (int k = 0; k < Herd.Count; k++) { var h = Herd[k]; Move(h, ld, gal, dt); Draw(h, k, gal, dt, t); }
            room.Part(dt);
            if (Fade > .7) Tell("horse68", "На лугах Южной земли пасётся табун диких лошадей");
            if (Hoofs > 0) { Hoofs -= dt; if ((HoofIn -= dt) <= 0) { HoofIn = .1 + Rand() * .05; Beep(80 + Rand() * 40, .05, .012, "triangle", 55); } }
            if (Fade > .7 && (Neigh -= dt) <= 0)
            {
                Neigh = 16 + Rand() * 20; var h = Herd[(int)(Rand() * Herd.Count)];
                if (NearBy(h.X, h.Z, 13)) { Beep(820, .18, .007, "sawtooth", 1000); Beep(980, .4, .006, "sawtooth", 600, .16); }
            }
        }

        void Move(Horse h, Horse ld, bool gal, double dt)
        {
            if (h.Rl > 0) { h.Rl += dt; h.Path = null; h.Tx = h.X; h.Tz = h.Z; h.Sp = 0; if (h.Rl > 9) h.Rl = 0; }
            if (Going(h) && Hyp(h.Tx - h.X, h.Tz - h.Z) < .12)
            {
                int c = h.Path[0]; h.Path.RemoveAt(0); bool last = h.Path.Count == 0;
                h.Tx = c % land.W + .5 + (last ? (Rand() - .5) * .4 : 0); h.Tz = c / land.W + .5 + (last ? (Rand() - .5) * .4 : 0);
            }
            double dx = h.Tx - h.X, dz = h.Tz - h.Z, d = Hyp(dx, dz);
            if (d > .04)
            {
                h.Sp += ((gal ? 2.1 : .32) - h.Sp) * Math.Min(1, dt * (gal ? 2.5 : 3)); double st = Math.Min(d, h.Sp * dt), nx = h.X + dx / d * st, nz = h.Z + dz / d * st; int c = CellAt(nx, nz), cc = CellAt(h.X, h.Z);
                if ((c == cc || Life(c)) && Step(c, cc)) { h.X = nx; h.Z = nz; }
                else if (Going(h)) { h.Path.Insert(0, CellAt(h.Tx, h.Tz)); h.Tx = Math.Floor(h.X) + .5; h.Tz = Math.Floor(h.Z) + .5; }
                else { h.Tx = h.X; h.Tz = h.Z; }
                h.A += Swing(Math.Atan2(dx, dz) - h.A) * Math.Min(1, dt * (gal ? 5 : 2.5)); h.Gz = false;
            }
            else
            {
                h.Sp = Math.Max(0, h.Sp - dt * 3);
                if ((h.T -= dt) <= 0)
                {
                    if (Rand() < .55) { h.Gz = !h.Gz; h.T = 2 + Rand() * 5; }
                    else
                    {
                        for (int q = 0; q < 8; q++)
                        {
                            double a = h.A + (Rand() - .5) * 2.4, r = .4 + Rand(), x = h.X + Math.Sin(a) * r, z = h.Z + Math.Cos(a) * r;
                            if (h != ld && Hyp(x - ld.X, z - ld.Z) > 2.6) continue;
                            if (Walk(h.X, h.Z, x, z)) { h.Tx = x; h.Tz = z; break; }
                        }
                        h.T = 1 + Rand() * 3;
                    }
                }
            }
            if (h.Sc < .8 && !gal && d <= .04 && Hyp(ld.X - h.X, ld.Z - h.Z) > 1.1)   // the foal back to the leader
            {
                double x = ld.X - Math.Sin(ld.A) * .45, z = ld.Z - Math.Cos(ld.A) * .45; if (Walk(h.X, h.Z, x, z)) { h.Tx = x; h.Tz = z; }
            }
            h.Hd += ((h.Gz && d <= .04 ? 1.05 : gal ? -.15 : .1) - h.Hd) * Math.Min(1, dt * 2.2);
        }

        Berths room;
        void Draw(Horse h, int k, bool gal, double dt, double t)
        {
            double size = 1.25 * h.Sc * Fade; double[] body, col = cols[k]; double hx = h.X, hz = h.Z; room ??= new Berths(land, N, .64, .20); room.At(k, ref hx, ref hz, h.A, true, h.Sp > .1, h.Sc);   // step U889
            if (h.Rl > 0)
            {
                // it turns about its feet: moved so that the middle of the body (.36 up) stays over the spot
                var p = Stable.Pose(h.Rl, h.Rs != 0 ? h.Rs : 1, Reduced); double ox = .36 * Math.Sin(p[1]) * size, oy = (p[0] - .36 * Math.Cos(p[1])) * size, x = hx + TerraMath.Wdx(hx, hz), y = land.StandY(hx, hz), z = hz + TerraMath.Wdz(hx, hz);
                body = M4.Yxz(x + ox * Math.Cos(h.A), y + oy, z - ox * Math.Sin(h.A), p[2], h.A, p[1], size); Rolling(h, x, y, z, size, dt);
                Bodies.Add(body, col); Heads.Add(Joint(body, 0, .42, .17, h.Hd), col); return;
            }
            bool run = h.Sp > 1; double bob = run ? Math.Abs(Math.Sin(t * 9 + h.Ph)) * .05 : h.Sp > .1 ? Math.Abs(Math.Sin(t * 5 + h.Ph)) * .012 : 0;
            body = Stand(hx, hz, bob * h.Sc, h.A, run ? Math.Sin(t * 9 + h.Ph) * .06 : 0, 0, size);
            Bodies.Add(body, col); Heads.Add(Joint(body, 0, .42, .17, h.Hd + (run ? Math.Sin(t * 9 + h.Ph + 1) * .08 : 0)), col);
        }

        // hrlPut: a thump as it lies down, dust while it wriggles and shakes, a snort
        void Rolling(Horse h, double x, double y, double z, double size, double dt)
        {
            double r = h.Rl, r0 = r - dt; if (dt <= 0) return;
            bool near = NearBy(x, z, 13); if (r0 < 1.9 && r >= 1.9 && near) Beep(70, .16, .03, "triangle", 48); if (r0 < 7.35 && r >= 7.35 && near) Hiss(1300, 600, .45, .03, .6);
            double dusty = r > 2.6 && r < 5.4 ? .28 : r > 7.3 && r < 8.2 ? .12 : 0;
            if (dusty > 0 && Math.Floor(r / dusty) != Math.Floor(r0 / dusty))
                for (int k = 0; k < (r > 7 ? 3 : 2); k++)
                {
                    if (Dust.Count >= 20) Dust.RemoveAt(0);
                    double a = Rand() * 6.283, d = (.1 + Rand() * .25) * size; var f = new Stable.Puff { X = x + Math.Sin(a) * d, Y = y + .05 * size + (r > 7 ? .25 * size * Rand() : 0), Z = z + Math.Cos(a) * d };
                    f.Vx = Math.Sin(a) * .12 + Math.Sin(WindA()) * Wind * .1; f.Vz = Math.Cos(a) * .12 + Math.Cos(WindA()) * Wind * .1; f.S = (.05 + Rand() * .04) * size; Dust.Add(f);
                }
            if (r0 < 3 && r >= 3 && near && CamDist() < 40 && !Said) { Said = true; Rolls++; Tell("hrl1", Stable.ROLL); }
        }

        // updateHrl334: the dust drifts up with the wind and is gone in 1.3 s
        void Blow(double dt)
        {
            for (int k = Dust.Count - 1; k >= 0; k--) { var f = Dust[k]; f.T += dt; if (f.T > 1.3) { Dust.RemoveAt(k); continue; } f.X += f.Vx * dt; f.Z += f.Vz * dt; f.Y += .07 * dt; }
            foreach (var f in Dust) Puffs.Add(M4.Xyz(f.X, f.Y, f.Z, 0, 0, 0, Stable.PuffSize(f)));
            if (!Herd.Exists(h => h.Rl > 0)) Said = false;
        }
    }
}
