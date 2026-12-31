// The school at work (step U648), the prototype's updateSchool, kidSchool, schPose and schStay: 150 s of school in every 240 s of daylight, lessons of
// 34 s and breaks of 16 s (in a good rain the break is spent indoors). A child who looks for a game mostly goes to the school instead: from its cell at
// the edge of the yard it crosses the sand to the steps and goes in, and is not seen while the lesson lasts; at the bell all run out and round the tree.
// The bell under the gable swings and rings for each change (SiteView draws it and the birch's crown since step U90).
// The prototype keeps school in spring, autumn and winter; this valley has summer all year, so its school is open in summer as well.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class School : ResidentScene
    {
        public const double DAY = 240, ON = 150, P = 50, LES = 34;   // SCH_DAY, SCH_ON, SCH_P, SCH_LES
        protected override string Hook => "sch69";
        public double Now;                             // time: the children set it, they come before this in the frame
        public int Bells, Recess, Les = -1;            // schBells, schRecessN (children outside at a break), schLes (-1: no school yet)
        public double RingK;                           // schRingK: how long the bell swings on
        public double[] At;                            // schP: where the building's mesh stands
        public double Swing;                           // how far the bell is swung (its rotation.x)
        readonly Kids kids;

        public School(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids, int seed = 69) : base(land, lands, sites, folk, seed) { this.kids = kids; X = Z = -1e3; }

        public Building House() { var b = sites.List.Find(q => q.T == "school" && q.Done && !q.Ruin); return b != null && !lands.Hidden(land.Idx(b.I, b.J)) ? b : null; }   // schB
        public bool Held;                              // step U1190: the player looks into the class: the lesson goes on
        public bool Time => EveNow < .45 && (Now % DAY < ON || Held);                    // schTime
        public bool Lesson => Now % P < LES || Wet > .35 || Held;                      // schLesson
        public bool Going => House() != null && Time;                          // schOk

        // kidSchool: the cells at the yard's edge where a child may come in
        public HashSet<int> Gates(Building S)
        {
            int h0 = land.Heights[land.Idx(S.I, S.J)];
            return new HashSet<int>(sites.SchYardUse(S.I, S.J, x => land.Bld[x] == 0 && land.Heights[x] >= 2 && land.Obj[x] == 0 && land.BridgeAt[x] == 0 && land.StairCell[x] == 0 && !lands.Hidden(x) && Math.Abs(land.Heights[x] - h0) <= 1));
        }

        // schSurf: the height of the steps, the porch or the sand under a child; NaN: the ground's own
        double Surf(Kids.Kid h)
        {
            if (At == null) return double.NaN; double lx = h.X + TerraMath.Wdx(h.X, h.Z) - At[0], lz = h.Z + TerraMath.Wdz(h.X, h.Z) - At[2], ax = Math.Abs(lx);
            double s = ax < .43 && lz > -.21 && lz < .35 ? .16 : ax < .3 && lz >= .35 && lz < .55 ? .075 : ax < 1.8 && lz > -.17 && lz < 1.93 ? .026 : -1;
            return s < 0 ? double.NaN : Math.Max(land.StandY(h.X, h.Z), At[1] + s);
        }

        // schStay: a child stays in the school's care after the day ends until it is back on its cell at the edge, so it never jumps out of the building
        public bool Stay(Kids.Kid h, double dt)
        {
            if (Going) { h.SchOut = 0; return true; }
            if (House() == null || At == null || h.Play < 0) return false; h.SchOut += dt;
            return h.SchOut < 6 && Hyp(h.X - (h.Play % land.W + .5), h.Z - (h.Play / land.W + .5)) > .05;
        }

        double[] Un(double x, double z) { TerraMath.Unwarp(x, z, out double ux, out double uz); return new[] { ux, uz }; }

        // schPose: from the cell straight into the yard (E), across it to the steps, then to the door; the way out is the reverse
        public void Pose(Kids.Kid h, double t, double dt, out double lift, out double hop)
        {
            lift = double.NaN; hop = 0; var S = House(); if (S == null || At == null) return;
            bool on = Time, les = on && Lesson, run = false; double lx = h.X + TerraMath.Wdx(h.X, h.Z) - At[0], lz = h.Z + TerraMath.Wdz(h.X, h.Z) - At[2], sp = 1.3;
            double px = h.Play % land.W + .5, pz = h.Play / land.W + .5; var E = new[] { Math.Max(S.I - .8, Math.Min(S.I + 2.8, px)), Math.Min(pz, S.J + 2.8) }; bool atE = Hyp(E[0] - h.X, E[1] - h.Z) < .05; double[] T;
            if (les)
            {
                h.SchX = false; if (atE) h.SchE = true; if (h.Pt < 3.5) h.Pt = 3.5;
                T = !h.SchE ? E : Math.Abs(lx) > .28 ? Un(At[0], At[2] + 1) : Un(At[0] + (h.K % 3 - 1) * .06, At[2] + .12);
            }
            else if (h.Pt < 5 || !on)
            {
                if (lz < .95 && Math.Abs(lx) < .45) T = Un(At[0], At[2] + 1);
                else if (!h.SchX) { T = E; if (atE) { h.SchX = true; h.SchE = false; } }
                else T = new[] { px, pz };
            }
            else
            {
                h.SchX = false; if (atE) h.SchE = true;
                if (!h.SchE) T = E;
                else { double a = t * (1.5 + h.K % 3 * .12) + h.K * .785; T = Un(At[0] - .15 + Math.Sin(a) * (.62 + h.K % 2 * .2), At[2] + 1.42 + Math.Cos(a) * .3); run = true; sp = 1.8; }
            }
            double dx = T[0] - h.X, dz = T[1] - h.Z, d = Hyp(dx, dz); h.SchIn = les && Math.Abs(lx) <= .28 && d < .1;
            if (d > .02)
            {
                double st = Math.Min(d, sp * dt); h.X += dx / d * st; h.Z += dz / d * st; h.Rot = Math.Atan2(dx, dz);
                hop = (Reduced ? .3 : 1) * Math.Abs(Math.Sin(t * (run ? 13 : 11) + h.Ph)) * (run ? .07 : .05);
            }
            lift = Surf(h);
        }

        public override void Update(double dt, double t)
        {
            Swing = 0;
            var S = House(); if (S == null) { At = null; Les = -1; Recess = 0; St = "off"; return; }
            double wx = S.I + 1, wz = S.J + 1; At = new[] { wx + TerraMath.Wdx(wx, wz), LandShape.LevelY(land.Heights[land.Idx(S.I, S.J)]), wz + TerraMath.Wdz(wx, wz) }; St = "on";
            int les = Lesson ? 1 : 0; var at = kids.List.FindAll(h => h.St == "play" && h.Pk == Kids.PK_SCHOOL);
            if (Time && Les >= 0 && les != Les && at.Count > 0)
            {
                RingK = 1.6; Bells++;
                if (Hyp(S.I + 1 - CamX(), S.J + 1 - CamZ()) < 16 && CamDist() < 45) for (int q = 0; q < 5; q++) Beep(1480 + q % 2 * 120, .22, .012, "triangle", 1400, q * .17);
            }
            Les = les; RingK = Math.Max(0, RingK - dt);
            Recess = les == 1 || !Time ? 0 : at.FindAll(h => !h.SchIn && h.Grow > .5).Count; if (Recess >= 2) ChronOnce?.Invoke("school69");   // «В школе прозвенел звонок на перемену, и дети выбежали во двор»
            Swing = RingK > 0 && !Reduced ? Math.Sin(t * 14) * .6 * Math.Min(1, RingK) : 0;
        }
    }
}
