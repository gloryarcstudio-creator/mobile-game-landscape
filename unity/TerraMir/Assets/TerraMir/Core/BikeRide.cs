// A bicycle ride (step U577), the prototype's updateBike168 (VL, vlStart, vlRoute): in the summer by day (eve under .55), not in rain or a
// storm over .15, the camera within 44. The nearest free resident within 20 of the view walks to a house within 10 of it (the first of the
// three nearest it can reach), takes the bicycle (mount .5 s) and rides through four or five places within 8 of the view, on paths when
// there are enough of them, each 4–10 from the last and from the farther half, then back; 5 cells/s on a path, 4 elsewhere, leaning into
// the turns; the bell at the start, in the middle and by other residents. At the end it dismounts (off2 .7 s) and the bicycle is put away.
// It is drawn from where the last frame drew the rider. The first ride near the view goes in the chronicle, with a message. The bell is not
// ported. Looks only.
// Step U1093: from revision 455 on the bicycle goes round the corners (Core/Wheeltrack), as fast as one rides through a village, starts and stops softly, and is under its rider: seen from a walk
// beside them it went a quarter of a cell behind, and their hands held the air.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BikeRide : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "mount", "ride", "off2" };
        const double VS = 1.45, SEAT = .15;            // the bicycle's size, the saddle's height
        protected override string Hook => "bike168";
        public readonly Part Frame, Wheels;
        public readonly List<int> Route = new List<int>();
        public int Leg, Rings; public double Yaw, Roll, Spin, Bell, Size, Dist; public bool Mid;   // the next cell of the route …; Bell: to the next ring

        const double LANE = 3.3, FIELD = 2.7, SOFT = 2.4, STEER = 14, SADDLE = .085, LEAN = .2, HALF = .145, GEAR = .3; readonly Wheeltrack track = new Wheeltrack(); double pace, pitch; bool Real => land.ArtRevision >= 455;      // cells a second on a path and elsewhere; how fast it comes to that; how closely it looks where it goes; how high one sits so that the feet are on the pedals and how far one leans to the handlebar; from the middle to a wheel; how far a turn of the cranks by one radian goes
        public double Crank { get; private set; } double Seat => Real ? SADDLE : SEAT;
        public readonly Part Cranks, Pedals;

        public BikeRide(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 168) : base(land, lands, sites, folk, seed)
        {
            Cool = 60; Frame = NewPart("rs_vl_frame", 1, true); Wheels = NewPart("rs_vl_wheel", 2, true); if (Real) { Cranks = NewPart("own_vl_crank", 1, true); Pedals = NewPart("own_vl_pedal", 2, false); }
        }

        public bool Ok() => EveNow < .55 && !(Wet > .15) && CamDist() < 44;   // vlOk

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            double tx = CamX(), tz = CamZ(); var f = Nearest(tx, tz, 25, false); if (f == null || !(Hyp(f.X - tx, f.Z - tz) < 20)) return false;
            var houses = sites.List.FindAll(b => b.T == "house" && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J)) && Hyp(b.I + 1 - tx, b.J + 1 - tz) < 10);
            Sort(houses, (a, b) => Hyp(a.I + 1 - tx, a.J + 1 - tz) - Hyp(b.I + 1 - tx, b.J + 1 - tz));
            for (int h = 0; h < Math.Min(3, houses.Count); h++)
            {
                var b = houses[h]; int from = folk.CellOf(f);
                var way = folk.BfsPath(from, x => sites.InRing(x, b) && land.Obj[x] == 0 && land.Bld[x] == 0 && land.Heights[x] >= 2 && !sites.WaterAt(x) && land.StairCell[x] == 0, folk.Steps(40)); if (way == null || way.Count > 40) continue;
                Route.Clear(); Leg = 0; Rings = 0; Mid = false; Size = 0; Dist = 0; Call(f, way, way.Count > 0 ? way[way.Count - 1] : from); X = C % land.W + .5; Z = C / land.W + .5; return true;
            }
            return false;
        }

        // pmCell: a cell to ride to: open land, a path or off the shore
        bool Goal(int c, bool path) => land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c) && !sites.WaterAt(c)
            && !Held(c) && (path ? land.Path[c] != 0 : !folk.IsShore(c));
        double Off(int c, double x, double z) => Hyp(c % land.W + .5 - x, c / land.W + .5 - z);

        bool Plan()
        {
            int home = folk.CellOf(F), ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ()); var all = new List<int>(); folk.BfsPath(home, x => false, 110);   // how far each cell is from home
            for (int pass = 0; pass < 2; pass++)
            {
                all.Clear();
                for (int j = cj - 8; j <= cj + 8; j++) for (int i = ci - 8; i <= ci + 8; i++) { if (!land.Inb(i, j)) continue; int c = land.Idx(i, j); if (Off(c, CamX(), CamZ()) <= 8 && folk.Far(c) <= 110 && Goal(c, pass == 0)) all.Add(c); }
                if (all.Count >= 8) break;
            }
            int cur = home, n = 4 + (Rand() < .5 ? 1 : 0); double px = home % land.W + .5, pz = home / land.W + .5; var used = new List<int>();
            for (int k = 0; k < n; k++)
            {
                var D = all.FindAll(c => { double d = Off(c, px, pz); return d >= 4 && d <= 10 && !used.Contains(c); }); if (D.Count == 0) break;
                Sort(D, (a, b) => Off(b, px, pz) - Off(a, px, pz));
                for (int tr = 0; tr < 4; tr++)
                {
                    int c = D[(int)Math.Floor(Rand() * Math.Ceiling(D.Count / 2.0))]; var p = folk.PathTo(cur, c);
                    if (p != null && p.Count > 0 && p.Count <= 24 && Route.Count + p.Count <= 70) { Route.AddRange(p); used.Add(c); cur = c; px = c % land.W + .5; pz = c / land.W + .5; break; }
                }
            }
            if (Route.Count == 0) return false;
            var back = folk.PathTo(cur, home); if (back == null) return false;
            Route.AddRange(back); Leg = 0; return true;
        }

        void End() { Free(.6, 1); F = null; St = "off"; Route.Clear(); Hide(); }

        void Ring()                                    // vlBell
        {
            Rings++; Bell = 3; if (!(Hyp(F.X - CamX(), F.Z - CamZ()) < 13 && CamDist() < 36)) return;
            Beep(2700, .12, .006, "triangle", 2650); Beep(2700, .12, .005, "triangle", 2650, .16);
        }

        // the way through the cells it goes to, for the rider's own place in a cell
        void Lay(Folk.Person f) { pace = pitch = 0; Crank = 2 * Math.PI; track.Begin(f.X, f.Z); foreach (int c in Route) track.Add(c % land.W + .5 + f.OX, c / land.W + .5 + f.OZ); }
        // the bell by whoever stands near and on half the way; the first ride near the view is told of
        void Greet(Folk.Person f, double dt)
        {
            if ((Bell -= dt) <= 0 && folk.People.Exists(o => o != f && Math.Abs(o.X - f.X) + Math.Abs(o.Z - f.Z) < .9)) Ring();
            if (!Mid && Leg > Route.Count / 2.0) { Mid = true; if (Bell <= 0) Ring(); }
            if (!Said && Hyp(f.X - CamX(), f.Z - CamZ()) < 12 && CamDist() < 36 && Dist > 2) { Said = true; Tell("bike1", "Житель катается на велосипеде и звенит звонком"); }   // «По деревне впервые проехал велосипедист»
        }

        // the rider and what is under them in this very moment: both wheels on the ground, the pedals under the feet
        void Stand(Folk.Person f, double dt)
        {
            double s = Math.Max(.01, Size) * VS, sin = Math.Sin(Yaw) * HALF, cos = Math.Cos(Yaw) * HALF, front = land.StandY(f.X + sin, f.Z + cos), rear = land.StandY(f.X - sin, f.Z - cos); pitch += (Math.Max(-.45, Math.Min(.45, Math.Atan2(rear - front, 2 * HALF))) - pitch) * Math.Min(1, dt * 12);
            f.RotX = LEAN * f.SitY / SADDLE + pitch; f.Y = Math.Max((front + rear) / 2, land.StandY(f.X, f.Z)) + f.SitY; Folk.Drawn(f, out double x, out double y, out double z);
            Hide(); var M = M4.Mul(M4.T(x, y, z), M4.RY(Yaw), M4.RX(pitch), M4.RZ(f.RotZ), M4.T(0, -f.SitY, .010 * s)); Frame.Put(M, M4.S(s, s, s)); for (int w = 0; w < 2; w++) Wheels.Put(M, M4.T(0, .06 * s, (w == 1 ? .1 : -.1) * s), M4.RX(-Spin), M4.S(s, s, s));
            if (Cranks == null) return; Cranks.Put(M, M4.T(0, Herds.CRANK_Y * s, 0), M4.RX(Crank), M4.S(s, s, s)); for (int q = -1; q <= 1; q += 2) Pedals.Put(M, M4.T(Herds.PEDAL_X * q * s, (Herds.CRANK_Y + Herds.CRANK * Math.Sin(Crank) * q) * s, -Herds.CRANK * Math.Cos(Crank) * q * s), M4.S(s * q, s, s * q));
        }

        public override void Update(double dt, double t)
        {
            if (St == "off") { Hide(); if ((Cool -= dt) <= 0) Cool = Ok() && Start(false) ? 220 + Rand() * 120 : 25; return; }
            var f = F; if (St == "go" ? Lost(dt) || !Ok() : Gone || f.State != "idle") { End(); return; }
            double gx, gy, gz, yaw = f.Rot, roll = f.RotZ, sat = f.SitY, speed = 0; Folk.Drawn(f, out gx, out gy, out gz);   // as the last frame drew the rider
            if (St == "go") { if (!Arr) return; if (!Plan()) { End(); return; } Next("mount", .5); Yaw = f.Rot; if (Real) Lay(f); }
            f.Wait = 99;
            if (St == "mount") { U += dt; Size = Math.Min(1, U / .5); f.SitY = Seat * Size; if (Real) Yaw += Wrap(Math.Atan2(Route[0] % land.W + .5 + f.OX - f.X, Route[0] / land.W + .5 + f.OZ - f.Z) - Yaw) * Math.Min(1, dt * 7); if (U >= .5) { St = "ride"; Ring(); } }
            else if (St == "ride" && Real)
            {
                pace += (Math.Min(land.Path[folk.CellOf(f)] != 0 ? LANE : FIELD, .35 + SOFT * track.Left(3)) - pace) * Math.Min(1, dt * SOFT); double wx = f.X, wz = f.Z; if (!track.Go(pace * dt)) Next("off2", .7);
                f.X = track.X; f.Z = track.Z; double dx = f.X - wx, dz = f.Z - wz, d = Hyp(dx, dz), turn = d < 1e-5 ? 0 : Wrap(Math.Atan2(dx, dz) - Yaw) * Math.Min(1, dt * STEER); Yaw += turn; Roll += (-turn / Math.Max(dt, 1e-3) * .05 - Roll) * Math.Min(1, dt * 6); Leg = Math.Min(Math.Max(0, track.Next - 1), Route.Count - 1);
                speed = d / Math.Max(dt, 1e-3); Dist += d; f.SitY = Seat; Crank += d / GEAR; Greet(f, dt);
            }
            else if (St == "ride")
            {
                int to = Route[Leg]; double tx = to % land.W + .5 + f.OX, tz = to / land.W + .5 + f.OZ, dx = tx - f.X, dz = tz - f.Z, d = Hyp(dx, dz), sp = (land.Path[folk.CellOf(f)] != 0 ? 5 : 4) * dt;
                if (d <= sp) { f.X = tx; f.Z = tz; if (++Leg >= Route.Count) Next("off2", .7); }
                else
                {
                    f.X += dx / d * sp; f.Z += dz / d * sp; double turn = Wrap(Math.Atan2(dx, dz) - Yaw) * Math.Min(1, dt * 9); Yaw += turn;
                    Roll += (-turn / Math.Max(dt, 1e-3) * .05 - Roll) * Math.Min(1, dt * 6);
                }
                speed = Math.Min(d, sp) / Math.Max(dt, 1e-3); Dist += Math.Min(d, sp); f.SitY = SEAT + Math.Abs(Math.Sin(t * 9 + f.Ph)) * .006;
                Greet(f, dt);
            }
            else
            {
                U += dt; Roll *= .8; f.SitY = Seat * Math.Max(0, 1 - U / .3); Size = Math.Max(0, 1 - Math.Max(0, U - .3) / .4);
                if (U >= .7) { End(); Cool = 220 + Rand() * 120; return; }
            }
            Roll = Math.Max(-.18, Math.Min(.18, Roll)); f.Rot = Yaw; f.RotZ = St == "ride" ? Roll : 0; Spin -= speed * dt / (.06 * VS);

            // it leans about the rider's seat, the saddle under the middle of the body
            if (Real) { Stand(f, dt); return; }
            Hide(); double s = Math.Max(.01, Size) * VS; var M = M4.Mul(M4.T(gx, land.StandY(f.X, f.Z) + sat, gz), M4.RY(yaw), M4.RZ(roll), M4.T(0, -sat, .022 * s)); Frame.Put(M, M4.S(s, s, s));
            for (int w = 0; w < 2; w++) Wheels.Put(M, M4.T(0, .06 * s, (w == 1 ? .1 : -.1) * s), M4.RX(Spin), M4.S(s, s, s));
        }
    }
}
