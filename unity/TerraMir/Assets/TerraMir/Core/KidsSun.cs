// Step U132: «Солнечный зайчик» (zayOk, zayFree, zayRoom, kidZay, zayPick, zayPose, updateZay242; the prototype's v242): in
// the day without rain or fog, on a lawn cell with level free ground round a point .12 toward the camera, the first child
// (the lowest slot) stands .38 behind the cell's middle facing the camera and catches the sun in a pocket mirror; the spot
// wanders round that point (within .4, only on free level ground), trembles with the hand, and every 1.6-3 s, or when a
// chaser comes within .2, darts (3 a second) to the far side. Up to two more children chase it (.85 a second) and stamp
// (.35 s) when within .1; a stamp on the spot counts as a catch, and it slips away at once. The first stamp seen near the
// camera goes into the chronicle (zay1) and is told. Kept per frame of dt, as the prototype does; ZayView draws the spot
// (a soft warm glow on the grass) and the mirror in the holder's hand.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Kids
    {
        public const int PK_ZAY = 1030;                  // h.pk 'zay': «Солнечный зайчик» (step U132)
        public const string ZAY_CHRON = "zay1";          // «Дети впервые ловили солнечного зайчика»
        public const string ZAY_TOAST = "Дети ловят солнечного зайчика";

        public Func<double, bool> Murk;                  // (weather.cur rain, storm or fog) && weather.k > over

        // ZAY: the sunbeam on its cell: the way to the camera when it began, the point it wanders round (Ox, Oz), where it is
        // and where it goes (X, Z, Tx, Tz), how fast (Sp), the time to the next dart (Dt), held (On), darts, stamps, catches,
        // told; and as updateZay242 last placed them (Drawn): the spot (Jx, Jy, Jz; turned Ry, its flicker Fl) and the mirror
        // (Mx, My, Mz; turned Mrx, Mry, Mrz as YXZ; its size Ms), all without the cell's warp
        public sealed class ZayGame
        {
            public double Ux, Uz, Ox, Oz, X, Z, Tx, Tz, Sp = .5, Dt = 2;
            public bool On, Said, Drawn;
            public int Darts, Stomps, Catches;
            public double Jx, Jy, Jz, Ry, Fl, Mx, My, Mz, Mrx, Mry, Mrz, Ms;
        }

        public readonly Dictionary<int, ZayGame> ZAY = new Dictionary<int, ZayGame>();
        public int ZayN;                                 // zayN: darts all told
        public bool PlayZay;                             // «Солнечный зайчик» is on (the view's children)

        // zayOk(): play weather, daytime, no rain, storm or fog
        public bool ZayOk() => HoopOk() && EveNow() < .45 && !(Murk != null && Murk(.1));

        // zayFree(c, x, z): the point is on the cell itself, or on level free ground beside it (the prototype's seasonal piece
        // by the hall, decC, is not in the port)
        public bool ZayFree(int c, double x, double z)
        {
            int q = CellAt(x, z);
            if (q < 0) return false;
            if (q == c) return true;
            return Hgt(q) == Hgt(c) && land.Obj[q] == 0 && land.Bld[q] == 0 && land.Rock[q] == 0 && !sites.WaterAt(q) && land.StairCell[q] == 0
                && land.BridgeAt[q] == 0 && !lands.Hidden(q) && !folk.IsShore(q);
        }

        // zayRoom(c): free ground all round the point the spot wanders round, and where the holder stands
        public bool ZayRoom(int c, double ux, double uz)
        {
            int i = c % land.W, j = c / land.W; double ox = i + .5 + ux * .12, oz = j + .5 + uz * .12;
            for (double a = 0; a < 6.28; a += .785) if (!ZayFree(c, ox + Math.Cos(a) * .45, oz + Math.Sin(a) * .45)) return false;
            return ZayFree(c, i + .5 - ux * .45, j + .5 - uz * .45);
        }

        // kidZay(h): join the sunbeam with one or two on it, else start the one on a lawn cell with room
        public bool Zay(Kid h)
        {
            if (!ZayOk()) return false;
            bool Join(int x)
            {
                if (!ZAY.ContainsKey(x)) return false;
                int n = At(x, h);
                return n >= 1 && n <= 2 && List.Exists(o => o != h && o.Pk == PK_ZAY && o.Play == x);
            }
            NbU(out double ux, out double uz);
            if (!Go(h, Join, "play", 16) && (ZAY.Count >= 1 || !Go(h, x => !ZAY.ContainsKey(x) && HpCell(x, h) && ZayRoom(x, ux, uz), "play", 14))) return false;
            int c = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z);
            h.Play = c; h.Pk = PK_ZAY; h.Zh = -9;
            if (!ZAY.ContainsKey(c))
            {
                int i = c % land.W, j = c / land.W; double ox = i + .5 + ux * .12, oz = j + .5 + uz * .12;
                ZAY[c] = new ZayGame { Ux = ux, Uz = uz, Ox = ox, Oz = oz, X = ox, Z = oz, Tx = ox, Tz = oz };
            }
            return true;
        }

        // zayPick(c, S, far): a new place for the spot round its point (on the far side from a chaser when far is given), on
        // free ground, else the point itself
        void ZayPick(int c, ZayGame S, double? far)
        {
            for (int k = 0; k < 12; k++)
            {
                double a = Mr() * 6.283, r = .12 + Mr() * .28;
                if (far != null) { a = far.Value + (Mr() - .5) * 1.4; r = .3 + Mr() * .12; }
                double x = S.Ox + Math.Cos(a) * r, z = S.Oz + Math.Sin(a) * r;
                if (ZayFree(c, x, z)) { S.Tx = x; S.Tz = z; return; }
            }
            S.Tx = S.Ox; S.Tz = S.Oz;
        }

        // the holder: the first child (by the lowest slot) at play there with a home
        Kid ZayHold(int c)
        {
            Kid hold = null;
            foreach (var o in List)
                if (o.Pk == PK_ZAY && o.St == "play" && o.Play == c && o.B != null && o.Ok && (hold == null || o.Slot < hold.Slot)) hold = o;
            return hold;
        }

        // zayPose: the holder stands behind the cell facing the camera, turned a little toward the spot; the others run at the
        // spot (not into the holder, only on free ground) and stamp on it
        void ZayPose(Kid h, double t, double dt, int c, double cx, double cz, out double lift, out double hop)
        {
            lift = double.NaN; hop = 0;
            if (!ZAY.TryGetValue(c, out var S)) { h.X = cx; h.Z = cz; return; }
            var hold = ZayHold(c);
            if (h == hold)
            {
                h.X = cx - S.Ux * .38; h.Z = cz - S.Uz * .38; h.Rot = Math.Atan2(S.X - h.X, S.Z - h.Z) * .4 + Math.Atan2(S.Ux, S.Uz) * .6; h.Tilt = .06; S.On = true;
                return;
            }
            if (double.IsNaN(h.Zx) || h.Zc != c) { h.Zx = h.X; h.Zz = h.Z; h.Zc = c; }
            double dx = S.X - h.Zx, dz = S.Z - h.Zz, d = Math.Sqrt(dx * dx + dz * dz); if (d == 0) d = 1;
            double sp = Math.Min(d, (d > .1 ? .85 : .2) * dt), nx = h.Zx + dx / d * sp, nz = h.Zz + dz / d * sp;
            if (hold != null && Math.Sqrt((nx - hold.X) * (nx - hold.X) + (nz - hold.Z) * (nz - hold.Z)) < .16) { nx = h.Zx; nz = h.Zz; }
            if (ZayFree(c, nx, nz)) { h.Zx = nx; h.Zz = nz; }
            h.X = h.Zx; h.Z = h.Zz; h.Rot = Math.Atan2(dx, dz);
            double u = t - (h.Zh != 0 ? h.Zh : -9);
            if (S.On && d < .1 && u > .6)
            {
                h.Zh = t; S.Stomps++;
                bool hit = Math.Sqrt((S.X - h.X) * (S.X - h.X) + (S.Z - h.Z) * (S.Z - h.Z)) < .06;
                if (hit) S.Catches++;
                ZayPick(c, S, Math.Atan2(S.Z - h.Z, S.X - h.X)); S.Sp = 3; S.Dt = 1.6 + Mr() * 1.4; S.Darts++;
                bool near = NearCam != null && NearCam(c);
                if (near && CamDist() < 38 && !hit) Mr();   // the stamp's pitch drawn (no sounds in the port yet)
                if (!S.Said && near) { S.Said = true; if (folk.ChronOnce(ZAY_CHRON)) Toast?.Invoke(ZAY_TOAST, 3.2f); }
            }
            double v = t - (h.Zh != 0 ? h.Zh : -9);
            hop = v < .35 ? 4 * (v / .35) * (1 - v / .35) * .1 : d > .1 ? Math.Abs(Math.Sin(t * 12 + h.Ph)) * .035 : 0;
            h.Tilt = v < .35 ? -.12 : d > .1 ? .12 : 0;
        }

        // updateZay242(dt, t): a sunbeam no one plays or goes to is dropped; with no holder it rests; else it darts when its
        // time is up or (now and then) when a chaser is close, and moves toward where it goes, then wanders on; the spot and
        // the mirror placed for ZayView
        public void UpdateZay(double dt, double t)
        {
            List<int> gone = null;
            foreach (var kv in ZAY)
            {
                int c = kv.Key; var S = kv.Value; S.Drawn = false;
                if (!List.Exists(o => o.Pk == PK_ZAY && o.Play == c && (o.St == "play" || o.St == "walk" && o.Next == "play"))) { (gone ??= new List<int>()).Add(c); continue; }
                var hold = ZayHold(c);
                if (hold == null) { S.On = false; continue; }
                S.On = true; S.Dt -= dt;
                Kid near = null; double nd = 9;
                foreach (var o in List)
                {
                    if (o == hold || o.Pk != PK_ZAY || o.Play != c || o.St != "play" || double.IsNaN(o.Zx)) continue;
                    double d = Math.Sqrt((o.Zx - S.X) * (o.Zx - S.X) + (o.Zz - S.Z) * (o.Zz - S.Z));
                    if (d < nd) { nd = d; near = o; }
                }
                if (S.Dt <= 0 || near != null && nd < .2 && S.Sp < 1 && Mr() < dt * 3)
                {
                    ZayPick(c, S, near != null ? Math.Atan2(S.Z - near.Zz, S.X - near.Zx) : (double?)null);
                    S.Sp = near != null ? 3 : 1.6; S.Dt = 1.6 + Mr() * 1.4; S.Darts++; ZayN++;
                }
                double dx = S.Tx - S.X, dz = S.Tz - S.Z, dd = Math.Sqrt(dx * dx + dz * dz);
                if (dd < .03) { if (S.Sp > 1) S.Sp = .5; else if (Mr() < dt * 1.5) ZayPick(c, S, null); }
                else { double st = Math.Min(dd, S.Sp * dt); S.X += dx / dd * st; S.Z += dz / dd * st; }
                S.Jx = S.X + .012 * Math.Sin(t * 7.3 + c); S.Jz = S.Z + .012 * Math.Sin(t * 6.1 + c * .7); S.Jy = land.StandY(S.Jx, S.Jz) + .012;
                S.Ry = Math.Atan2(S.X - hold.X, S.Z - hold.Z); S.Fl = .9 + .1 * Math.Sin(t * 23 + c);
                double g = hold.Grow, rx = Math.Cos(hold.Rot), rz = -Math.Sin(hold.Rot), fx = Math.Sin(hold.Rot), fz = Math.Cos(hold.Rot);
                S.Mx = hold.X + rx * .05 * g + fx * .05 * g; S.Mz = hold.Z + rz * .05 * g + fz * .05 * g; S.My = land.StandY(hold.X, hold.Z) + .15 * g;
                S.Mrx = -.7 + .15 * Math.Sin(t * 3.1 + c); S.Mry = hold.Rot; S.Mrz = .2 * Math.Sin(t * 2.3); S.Ms = Math.Max(.6, g); S.Drawn = true;
            }
            if (gone != null) foreach (var c in gone) ZAY.Remove(c);
        }
    }
}
