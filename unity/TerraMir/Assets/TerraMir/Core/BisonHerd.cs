// The bison of the Big island (step U639), the prototype's updateBison71: while the island is open, with the view near it, the camera within 52, the evening
// under .85 and no rain over .6, a bull, three cows and a calf graze on a wide meadow near the view. Every 25 to 55 s the bull walks 2 to 4.5 on, round the
// trees if there is no straight way, and the others come after him, each to a free place near him (the calf near the first cow); one cut off from him by the
// land for long is let go, and the herd gathers anew. A low grunt is heard near by. The first sight of them is told. Looks and sound only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BisonHerd : WildScene
    {
        public const int N = 5;                        // BIS_N: the bull, three cows, the calf
        public static readonly double[][] COLS = { new[] { .78, .76, .74 }, new double[] { 1, 1, 1 }, new[] { .94, .9, .86 }, new[] { 1, .97, .93 }, new[] { 1, .92, .82 } };   // BIS_COL, linear
        public sealed class Bison { public double X, Z, A, Tx, Tz, Hd = .6, T, Ph, Sc; public bool Gz = true, Stop; public int Stuck; public List<int> Path; }   // Stop, Stuck: blk, stk
        public readonly List<Bison> Herd = new List<Bison>();
        public double MoveIn = 20, Off, FarT, Grunt = 12;   // bisMoveT, bisOff, bisFarT, bisGrunt
        public int Moves;                              // bisMoves
        public readonly Part Bodies, Heads;

        public BisonHerd(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 71) : base(land, lands, sites, folk, seed, 4)
        {
            Bodies = NewTinted("rs_bis_body", N, true); Heads = NewTinted("rs_bis_head", N, true);
        }

        static bool Going(Bison m) => m.Path != null && m.Path.Count > 0;
        static int End(Bison m) => Going(m) ? m.Path[m.Path.Count - 1] : -1;   // bisEnd71
        bool Clear(int k, double x, double z)   // bisClear71: nobody else stands there, is going there or will end there
        {
            for (int q = 0; q < Herd.Count; q++)
            {
                if (q == k) continue;
                var o = Herd[q]; int g = End(o); double r = k == N - 1 || q == N - 1 ? .42 : .55;
                if (Hyp(o.X - x, o.Z - z) < r || Hyp(o.Tx - x, o.Tz - z) < r || g >= 0 && Hyp(g % land.W + .5 - x, g / land.W + .5 - z) < r + .2) return false;
            }
            return true;
        }
        bool Holds(Bison o, int c) => CellAt(o.X, o.Z) == c || CellAt(o.Tx, o.Tz) == c || End(o) == c;
        void Go(Bison m, int c, bool last) { m.Tx = c % land.W + .5 + (last ? (Rand() - .5) * .4 : 0); m.Tz = c / land.W + .5 + (last ? (Rand() - .5) * .4 : 0); }
        static int Shift(List<int> p) { int c = p[0]; p.RemoveAt(0); return c; }

        bool Gather()
        {
            int c0 = -1; for (int q = 0; q < 6; q++) { int c = Spot(3, 1.5, 7); if (c >= 0 && Around(c, 4).Count >= 12) { c0 = c; break; } }
            if (c0 < 0) { Off = 1; return false; }
            double x0 = c0 % land.W + .5, z0 = c0 / land.W + .5;
            for (int k = 0; k < N; k++)
            {
                double x = x0, z = z0; bool got = false;
                for (int q = 0; q < 24; q++)
                {
                    double a = Rand() * 6.283, r = .5 + Rand() * 1.3, xx = x0 + Math.Cos(a) * r, zz = z0 + Math.Sin(a) * r; if (!Straight(x0, z0, xx, zz)) continue;
                    if (!got) { x = xx; z = zz; got = true; }
                    if (Clear(k, xx, zz)) { x = xx; z = zz; break; }
                }
                var m = new Bison { X = x, Z = z, Tx = x, Tz = z }; m.A = Rand() * 6.283; m.T = 1 + Rand() * 4; m.Ph = Rand() * 6.283; m.Sc = k == N - 1 ? .58 : k == 0 ? 1.12 : 1; Herd.Add(m);
            }
            MoveIn = 15 + Rand() * 15; return true;
        }

        // one that finds itself off the wild ground steps aside; if it can't, or if it is the bull, the herd is let go
        void Aside()
        {
            for (int k = 0; k < Herd.Count; k++)
            {
                var m = Herd[k]; int c = CellAt(m.X, m.Z); if (Life(c)) continue;
                bool found = false;
                if (k > 0)
                    foreach (var d in DIRS)
                    {
                        int i = c % land.W + d[0], j = c / land.W + d[1]; if (!land.Inb(i, j) || !Life(land.Idx(i, j)) || !Step(land.Idx(i, j), c)) continue;
                        m.Tx = i + .5; m.Tz = j + .5; m.Path = null; found = true; break;
                    }
                if (!found) { Herd.Clear(); Fade = 0; return; }
            }
        }

        // the bull moves on
        void Lead(Bison ld)
        {
            MoveIn = 25 + Rand() * 30;
            for (int q = 0; q < 10; q++)
            {
                double a = Rand() * 6.283, r = 2 + Rand() * 2.5, x = ld.X + Math.Sin(a) * r, z = ld.Z + Math.Cos(a) * r; if (!Clear(0, x, z) || !Straight(ld.X, ld.Z, x, z)) continue;
                ld.Tx = x; ld.Tz = z; ld.Path = null; ld.Gz = false; ld.T = 2; Moves++; return;
            }
            var near = Around(CellAt(ld.X, ld.Z), 4).FindAll(c => Steps(c) >= 2 && !Herd.Exists(o => o != ld && Holds(o, c))); if (near.Count == 0) return;
            ld.Path = Way(near[(int)(Rand() * near.Count)]); Go(ld, Shift(ld.Path), false); ld.Gz = false; ld.T = 2; Moves++;
        }

        Berths room;
        public override void Update(double dt, double t)
        {
            Hide(); bool on = lands.LandOpen(Isle) && EveNow < .85 && Wet <= .6 && CamDist() < 52 && NearIsle(1.35) && (Off -= dt) <= 0;
            Fade += ((on ? 1 : 0) - Fade) * Math.Min(1, dt * .5);
            if (Fade < .02) { if (!on) Herd.Clear(); return; }
            Aside();
            if (Herd.Count == 0 && (!on || !Gather())) return;
            var ld = Herd[0]; bool far = Herd.Exists(m => m != ld && Hyp(m.X - ld.X, m.Z - ld.Z) > 3); FarT = far ? FarT + dt : 0; if (FarT > 90 && !(Off > 0)) { Off = 10; FarT = 0; }
            if (!far && (MoveIn -= dt) <= 0) Lead(ld);
            room ??= new Berths(land, N, .54, .27);
            for (int k = 0; k < Herd.Count; k++)
            {
                var m = Herd[k]; if (Going(m) && Hyp(m.Tx - m.X, m.Tz - m.Z) < .12) { int c = Shift(m.Path); Go(m, c, m.Path.Count == 0); }
                double dx = m.Tx - m.X, dz = m.Tz - m.Z, d = Hyp(dx, dz);
                if (d > .03)
                {
                    double st = Math.Min(d, (k == N - 1 ? .3 : .24) * dt), nx = m.X + dx / d * st, nz = m.Z + dz / d * st; int c = CellAt(nx, nz), cc = CellAt(m.X, m.Z);
                    if ((c == cc || Life(c)) && Step(c, cc)) { m.X = nx; m.Z = nz; } else { m.Tx = m.X; m.Tz = m.Z; m.Path = null; m.Stop = true; }
                    m.A += Swing(Math.Atan2(dx, dz) - m.A) * Math.Min(1, dt * 1.6); m.Gz = false;
                }
                else if ((m.T -= dt) <= 0) Choose(m, k, ld, far);
                double hd = m.Gz && d <= .03 ? .95 + Math.Sin(t * 1.7 + m.Ph) * .06 : .2; m.Hd += (hd - m.Hd) * Math.Min(1, dt * 1.5);
                double gx = m.X, gz = m.Z; room.At(k, ref gx, ref gz, m.A, true, d > .03, m.Sc);   // step U889
                var body = Stand(gx, gz, d > .03 ? Math.Abs(Math.Sin(t * 3.6 + m.Ph)) * .012 : 0, m.A, 0, 0, .95 * m.Sc * Fade); Bodies.Add(body, COLS[k]); Heads.Add(Joint(body, 0, .38, .25, m.Hd), COLS[k]);
            }
            room.Part(dt);
            if (Fade > .7) Tell("bison71", "На лугах Большого острова пасутся зубры");
            if (Fade > .7 && (Grunt -= dt) <= 0) { Grunt = 14 + Rand() * 20; if (NearBy(ld.X, ld.Z, 13)) { Beep(95, .5, .012, "sawtooth", 70); Beep(80, .4, .008, "sawtooth", 60, .45); } }
        }

        void Choose(Bison m, int k, Bison bull, bool far)
        {
            m.T = 3 + Rand() * 6; bool calf = k == N - 1; var lead = calf ? Herd[1] : bull;
            if (k > 0 && Hyp(lead.X - m.X, lead.Z - m.Z) > (calf ? .8 : 1.9)) { Follow(m, k, lead, calf, far); m.T = 1; return; }
            if (Rand() < .6) { m.Gz = Rand() < .8; return; }
            for (int q = 0; q < 8; q++)
            {
                double a = m.A + (Rand() - .5) * 2.6, r = .4 + Rand() * .9, x = m.X + Math.Sin(a) * r, z = m.Z + Math.Cos(a) * r; if (k > 0 && Hyp(x - bull.X, z - bull.Z) > 2.2) continue;
                if (Clear(k, x, z) && Straight(m.X, m.Z, x, z)) { m.Tx = x; m.Tz = z; break; }
            }
        }

        // after the one it keeps to: straight to a free place beside it, or by the cells
        void Follow(Bison m, int k, Bison lead, bool calf, bool far)
        {
            double x = 0, z = 0; bool ok = false;
            for (int q = 0; q < 6 && !ok; q++)
            {
                double a = Rand() * 6.283, r = calf ? .5 + Rand() * .15 : .7 + Rand() * .8, xx = lead.X + Math.Sin(a) * r, zz = lead.Z + Math.Cos(a) * r; if (q == 0) { x = xx; z = zz; }
                if (!m.Stop && Clear(k, xx, zz) && Straight(m.X, m.Z, xx, zz)) { x = xx; z = zz; ok = true; }
            }
            if (ok) { m.Tx = x; m.Tz = z; m.Path = null; m.Stuck = 0; return; }
            m.Stop = false; int c0 = CellAt(m.X, m.Z), lc = CellAt(lead.X, lead.Z), b = -1; var all = Around(c0, 16); bool cut = Back(lc) == -2; double most = far && !cut ? Steps(lc) : 99, bd = 1e9;
            bool Taken(int c) => Herd.Exists(o => o != m && Holds(o, c));
            foreach (int c in all)
            {
                if (c != c0 && (c == lc || Steps(c) > most || Taken(c))) continue;
                double e = Hyp(c % land.W + .5 - x, c / land.W + .5 - z) + Steps(c) * .35; if (e < bd) { bd = e; b = c; }
            }
            if (far && cut) b = -1;
            else if (far && b == c0 && Back(lc) >= 0) { int g = Back(lc); while (g >= 0 && g != c0 && Taken(g)) g = Back(g); b = g >= 0 ? g : c0; }
            if (b >= 0 && b != c0) { m.Path = Way(b); int c = Shift(m.Path); Go(m, c, m.Path.Count == 0); m.Stuck = 0; }
            else if (!far || !cut) m.Stuck = 0;
            else if (++m.Stuck >= 3 && !(Off > 0)) { Off = 10; m.Stuck = 0; }
        }
    }
}
