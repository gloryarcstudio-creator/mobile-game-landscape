// Step U691: residents who have come to one place stand beside each other and not in each other, and two who meet pass with a step aside. It only
// moves where they are drawn (Folk.Person.DX, DZ, DY, which Folk.Drawn adds): where they are, for the scenes, the ways and the page's tests, stays.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Elbows
    {
        public const double APART = .2, MOST = .22;      // as far apart as two of them are wide; no further than this from their own place
        const double PACE = .9;                          // cells a second
        readonly LandShape land; double[] px = new double[0], pz = new double[0]; bool[] plant = new bool[0];
        public Elbows(LandShape land) { this.land = land; }

        // step U1100: whoever walks looks where it goes. A step aside that began when two touched was over after they had gone through each other: people walk two or three cells a second. Now one who is in the
        // way of a walk, a resident, a sheep or a cow, is gone round from half a second before; two who come towards each other both keep to the right, and what lies before a walker (Bystanders.Body.Ahead) is
        // left by the animals in time: hens run from a bicycle
        public const double SOON = .5, FAR = 1.4, WIDE = .32, WALKS = .5, QUICK = 1.3; double[] lx = new double[0], lz = new double[0], vx = new double[0], vz = new double[0]; bool[] seen = new bool[0], goes = new bool[0], past = new bool[0];
        void Moves(double dt, List<Folk.Person> L)
        {
            int n = L.Count; if (seen.Length < n) { Array.Resize(ref lx, n + 16); Array.Resize(ref lz, n + 16); Array.Resize(ref vx, n + 16); Array.Resize(ref vz, n + 16); Array.Resize(ref seen, n + 16); } if (dt <= 0) return;
            for (int k = 0; k < n; k++)
            {
                double ux = (L[k].X - lx[k]) / dt, uz = (L[k].Z - lz[k]) / dt, soft = Math.Min(1, dt * 12); if (!seen[k] || ux * ux + uz * uz > 36) vx[k] = vz[k] = 0; else { vx[k] += (ux - vx[k]) * soft; vz[k] += (uz - vz[k]) * soft; }
                lx[k] = L[k].X; lz[k] = L[k].Z; seen[k] = true;
            }
            for (int k = n; k < seen.Length; k++) seen[k] = false;
        }
        public double Speed(int k) => k < vx.Length ? Math.Sqrt(vx[k] * vx[k] + vz[k] * vz[k]) : 0;

        // how far one who walks along hx, hz has to go to the right (or, below 0, to the left) so as to pass a body at cx, cz from it: a bar half as long as half, lying along sin, cos; room: between its middle
        // line and the walker's. begins: how far off that body begins. 0: it is not in the way
        public static double Pass(double hx, double hz, double far, double cx, double cz, double sin, double cos, double half, double room, out double begins)
        {
            double a = cx * hx + cz * hz, l = cz * hx - cx * hz, da = half * Math.Abs(sin * hx + cos * hz), dl = half * Math.Abs(cos * hx - sin * hz); begins = a - da - room; if (begins > far || a + da < 0) return 0;
            double right = l + dl + room, left = dl + room - l; if (right <= 0 || left <= 0) return 0; return right <= left + .06 ? right : -left;
        }

        // the first thing in the way of the k-th, if it walks
        void Round(int k, List<Folk.Person> L)
        {
            double v = Speed(k); if (v < WALKS) return; double hx = vx[k] / v, hz = vz[k] / v, far = Math.Min(FAR, v * SOON), first = 1e9, aside = 0; var f = L[k]; Folk.Drawn(f, out double x, out double y, out double z); var round = land.Around;
            for (int b = 0; b < L.Count; b++)
            {
                if (b == k) continue; double cx = L[b].X - f.X, cz = L[b].Z - f.Z; if (cx > 3 || cx < -3 || cz > 3 || cz < -3 || Math.Abs(L[b].Y - f.Y) > .3) continue; double with = vx[b] * hx + vz[b] * hz; if (with > v * .6) continue;      // one who goes the same way
                double s = Pass(hx, hz, with < -WALKS ? far * 1.6 : far, cx + L[b].DX - f.DX, cz + L[b].DZ - f.DZ, 0, 1, 0, APART, out double at); if (s != 0 && at < first) { first = at; aside = s; }
            }
            for (int o = 0; o < round.Count; o++)
            {
                ref readonly var b = ref round[o]; if (b.Person || Math.Abs(b.Y - y) > Bystanders.HIGH) continue; double cx = b.X - x, cz = b.Z - z; if (cx > 3 || cx < -3 || cz > 3 || cz < -3) continue;
                double s = Pass(hx, hz, far, cx, cz, b.Sin, b.Cos, b.Half, (APART * .8 + b.Thick) / 2 + .025, out double at); if (s != 0 && at < first) { first = at; aside = s; }
            }
            if (Past(f.X, f.Z, Goal(f.Path), x, y, z, hx, hz, far, first, out double by)) { aside = by; past[k] = true; }
            if (aside == 0) return; goes[k] = true; px[k] = -hz * aside; pz[k] = hx * aside;
        }

        // step U1281: who is on the way to a scene is steered by nobody yet: it goes round what stands there, though not round people
        void Called(int k, Folk.Person f)
        {
            double v = Speed(k); if (v < WALKS) return; double hx = vx[k] / v, hz = vz[k] / v; Folk.Drawn(f, out double x, out double y, out double z); if (!Past(f.X, f.Z, Goal(f.Path), x, y, z, hx, hz, Math.Min(FAR, v * SOON), 1e9, out double by)) return; past[k] = true; if (by == 0) return; goes[k] = true; px[k] = -hz * by; pz[k] = hx * by;
        }

        // step U1185: a way that leads through a cell with a tree or a bush went through the trunk and the leaves. Whoever walks there passes beside it, on the side that is nearer and more level, and comes back behind it;
        // whose way ends there stops beside it. first: how far off begins what lies in the way before it. True: beside one now, aside: how far to go to the right (or, below 0, to the left)
        public const double BY = .07, ROUNDABOUT = .64, SLOPE = .34;
        static int Goal(List<int> way) => way != null && way.Count > 0 ? way[way.Count - 1] : -1;
        bool Past(double fx, double fz, int goal, double x, double y, double z, double hx, double hz, double far, double first, out double aside)
        {
            int ci = (int)Math.Floor(fx), cj = (int)Math.Floor(fz); bool by = false; aside = 0;
            for (int j = cj - 2; j <= cj + 2; j++) for (int i = ci - 2; i <= ci + 2; i++)
            {
                if (!land.Inb(i, j)) continue; int c = land.Idx(i, j); if (land.Obj[c] == 0 || !Stem(c, out double sx, out double sz, out double wide, out bool made) || Math.Abs(land.CurY[c] - y) > .7 || made && goal == c) continue;      /* who comes to a bench comes to it */
                double cx = sx - x, cz = sz - z, room = wide + BY, a = cx * hx + cz * hz, l = cz * hx - cx * hz, begins = a - room; if (begins > far || begins >= first || a < -.8 * room) continue;
                if (Math.Abs(l) >= room) { if (Math.Abs(l) < room + .1 && begins < 0) { by = true; aside = 0; first = begins; } continue; }
                double best = 9, way = 0; for (int side = -1; side <= 1; side += 2) { double s = l + side * room, up = Rise(c, x + hx * Math.Max(0, a), z + hz * Math.Max(0, a), -hz * s, hx * s), cost = Math.Abs(s) + 1.5 * up; if (Math.Abs(s) <= ROUNDABOUT && up <= SLOPE && cost < best) { best = cost; way = s; } }
                if (way == 0) continue; first = begins; by = true; aside = way;
            }
            return by;
        }
        // how much higher or lower the ground is beside a plant of the cell c, a step u, v from the place x, z of the drawn map; 9 where something stands
        double Rise(int c, double x, double z, double u, double v)
        {
            TerraMath.Unwarp(x, z, out double gx, out double gz); TerraMath.Unwarp(x + u, z + v, out double a, out double b); int i = (int)Math.Floor(a), j = (int)Math.Floor(b); if (!land.Inb(i, j) || !land.Inb((int)Math.Floor(gx), (int)Math.Floor(gz))) return 9; int q = land.Idx(i, j);
            return q == c || land.Bld[q] == 0 && Between(q, a, b) ? Math.Abs(land.StandY(a, b) - land.StandY(gx, gz)) : 9;
        }
        // a step aside of a walker goes into no house, no tree and nobody's bed of flowers, and over no bank, here and a little further on its way
        const double ON = .3;
        bool Room(int k, Folk.Person f, double x, double z)
        {
            if (!Open(f.X, f.Z, x, z)) return false; double v = Speed(k); if (v < WALKS) return true; double ax = f.X + vx[k] / v * ON, az = f.Z + vz[k] / v * ON; return !land.Inb((int)Math.Floor(ax), (int)Math.Floor(az)) || Open(ax, az, x, z) && Math.Abs(land.StandY(ax + x, az + z) - land.StandY(ax, az)) <= (past[k] ? SLOPE : .09);
        }
        bool Open(double ax, double az, double x, double z)
        {
            int i = (int)Math.Floor(ax + x), j = (int)Math.Floor(az + z), i0 = (int)Math.Floor(ax), j0 = (int)Math.Floor(az); if (i == i0 && j == j0) return true; if (!land.Inb(i, j) || !land.Inb(i0, j0)) return false; int c = land.Idx(i, j);
            return land.Bld[c] == 0 && Between(c, ax + x, az + z);
        }
        // whether nothing stands at the place x, z of the map in its cell c, or (step U1185) only a tree or a bush whose trunk or leaves do not reach so far
        bool Between(int c, double x, double z)
        {
            if (land.Obj[c] == 0) return true; if (!Stem(c, out double sx, out double sz, out double r, out _)) return false; double dx = x + TerraMath.Wdx(x, z) - sx, dz = z + TerraMath.Wdz(x, z) - sz; r += BY / 2; return dx * dx + dz * dz > r * r;
        }
        // step U1281: a child on its way goes round them too. Kid.DX, DZ: how far beside its way it is drawn (Kids.Sidestep)
        const double CHILD = 1.9; public void Child(Kids.Kid h, double dt)
        {
            double vx = dt > 0 ? (h.X - h.LX) / dt : 0, vz = dt > 0 ? (h.Z - h.LZ) / dt : 0, v = Math.Sqrt(vx * vx + vz * vz), px = 0, pz = 0; h.LX = h.X; h.LZ = h.Z; if (h.St != "walk" && h.DX == 0 && h.DZ == 0) return; double y = land.StandY(h.X, h.Z); bool by = false;
            if (h.St == "walk" && v > WALKS && v < 6) { vx /= v; vz /= v; by = Past(h.X, h.Z, Goal(h.Path), h.X + TerraMath.Wdx(h.X, h.Z) + h.DX, y, h.Z + TerraMath.Wdz(h.X, h.Z) + h.DZ, vx, vz, Math.Min(FAR, v * SOON), 1e9, out double aside); px = -vz * aside; pz = vx * aside; }
            double go = Math.Min(.5, dt * 12), sx = px * go, sz = pz * go, s = Math.Sqrt(sx * sx + sz * sz), back = by ? 1 : Math.Max(0, 1 - dt * (h.St == "walk" ? 1.2 : 5)); if (s > CHILD * dt) { sx *= CHILD * dt / s; sz *= CHILD * dt / s; } double x = (h.DX + sx) * back, z = (h.DZ + sz) * back, l = Math.Sqrt(x * x + z * z); if (l > ROUNDABOUT) { x *= ROUNDABOUT / l; z *= ROUNDABOUT / l; } else if (l < 2e-3) x = z = 0;
            if ((x != 0 || z != 0) && (!Open(h.X, h.Z, x, z) || Math.Abs(land.StandY(h.X + x, h.Z + z) - y) > SLOPE)) { double q = Math.Max(0, 1 - dt * 12); x = h.DX * q; z = h.DZ * q; } h.DX = x; h.DZ = z;
        }

        // where the middle of what stands in a cell is drawn and how wide it is: a trunk, a bush or (step U1281, made) a decoration. False: there is nothing one has to go round
        bool Stem(int c, out double x, out double z, out double wide, out bool made)
        {
            int o = land.Obj[c]; made = false; x = z = 0; if (Plant(o, out wide)) { var at = Flora.Place(land, c, 1); x = at.X; z = at.Z; wide *= at.Scale; return true; } wide = land.ArtRevision >= 455 ? Footprints.Of(o) : 0; if (wide <= 0) return false; made = true; double u = c % land.W + .5, v = c / land.W + .5; x = u + TerraMath.Wdx(u, v); z = v + TerraMath.Wdz(u, v); return true;
        }
        static bool Plant(int o, out double wide) { bool bush = o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY; wide = bush ? BUSH : TRUNK; return bush || o == Flora.T_TREE || Orchard.Old(o); }

        // step U973: a walk that ended under a tree or by a bush ended in its trunk, or among its leaves: whoever stands there takes a step or two out of it, to where the ground is as high. x, z: a place of the drawn
        // map, y: how high they stand; nx, nz: how far they have to go, nothing just outside, where they may stay. False: there is no plant, or no way out
        public const double OUT = .5, TRUNK = .27, BUSH = .43, EDGE = .04, BANK = .45;
        static readonly double[] ROUND = { 0, .8, -.8, 1.6, -1.6, 2.4, -2.4, Math.PI };
        public bool Among(double x, double y, double z, out double nx, out double nz) => Among(x, y, z, x, z, out nx, out nz);
        // fx, fz: where they stood before their first step (step U1185). The side is chosen from there: chosen anew after every step, it was now the one and now the other, and they stayed in the bush, trembling
        bool Among(double x, double y, double z, double fx, double fz, out double nx, out double nz)
        {
            nx = nz = 0; TerraMath.Unwarp(x, z, out double gx, out double gz); int ci = (int)Math.Floor(gx), cj = (int)Math.Floor(gz); double deep = -EDGE, px = 0, pz = 0, way = 0, r = 0;
            for (int j = cj - 1; j <= cj + 1; j++) for (int i = ci - 1; i <= ci + 1; i++)
            {
                if (!land.Inb(i, j)) continue; int c = land.Idx(i, j), o = land.Obj[c]; if (o == 0 || o == Kerbs.BED || !Stem(c, out double sx, out double sz, out double far, out _)) continue;      /* out of a bed of flowers: Beside */
                double dx = x - sx, dz = z - sz, d = Math.Sqrt(dx * dx + dz * dz); if (far - d <= deep) continue;
                deep = far - d; px = sx; pz = sz; r = far; dx = fx - px; dz = fz - pz; way = dx * dx + dz * dz < 1e-4 ? c : Math.Atan2(dx, dz);
            }
            if (r == 0) return false; if (deep <= 0) return true;
            double least = BANK; bool found = false;      // the most level way out, straight away from the plant if it can be
            foreach (double turn in ROUND)
            {
                double u = px + Math.Sin(way + turn) * r, v = pz + Math.Cos(way + turn) * r; TerraMath.Unwarp(u, v, out double a, out double b); int i = (int)Math.Floor(a), j = (int)Math.Floor(b); if (!land.Inb(i, j) || land.Bld[land.Idx(i, j)] != 0) continue;
                double up = Math.Abs(land.StandY(a, b) - y); up = up < .08 ? Math.Abs(turn) * .001 : up + Math.Abs(turn) * .02; if (up >= least) continue; least = up; nx = u - x; nz = v - z; found = true;
            }
            return found;
        }

        // step U1107: whoever has stopped in the sea, for the ground of the cell is drawn under the water there, goes ashore. x, z: the place on the map, ux, uz: how far from it they stand by now
        static readonly double[] FAR_OUT = { .15, .3, .45 };
        public bool Ashore(double x, double z, double ux, double uz, out double nx, out double nz)
        {
            nx = nz = 0; if (!land.Drowned(x, z)) return false; if (!land.Drowned(x + ux, z + uz)) return true;
            foreach (double r in FAR_OUT)
            {
                double best = 9; for (int q = 0; q < 12; q++)
                {
                    double u = Math.Sin(q * Math.PI / 6) * r, v = Math.Cos(q * Math.PI / 6) * r; if (land.Drowned(x + u, z + v) || !Open(x, z, u, v)) continue;
                    double d = Math.Sqrt((u - ux) * (u - ux) + (v - uz) * (v - uz)); if (d < best) { best = d; nx = u - ux; nz = v - uz; }
                }
                if (best < 9) return true;
            }
            return false;
        }

        // step U979: and whoever has stopped in a bed of flowers steps out of it into the lane beside it
        bool Beside(double x, double z, out double nx, out double nz)
        {
            nx = nz = 0; if (land.Kerbs == null) return false; TerraMath.Unwarp(x, z, out double gx, out double gz); if (!land.Kerbs.Out(gx, gz, out double u, out double v)) return false;
            nx = u + TerraMath.Wdx(u, v) - x; nz = v + TerraMath.Wdz(u, v) - z; return true;
        }

        // step U917: who is on their feet steps onto a bed of flowers and not into its boards
        double Kerb(Folk.Person f) => f.SitY != 0 || f.Y > land.StandY(f.X, f.Z) + .06 ? 0 : land.Kerb(f.X + f.DX, f.Z + f.DZ);

        // still: the k-th keeps its place (at work, on a seat, in a scene): the others go round it
        public void Update(double dt, List<Folk.Person> L, Func<int, bool> still)
        {
            int n = L.Count; if (px.Length < n) { px = new double[n + 16]; pz = new double[n + 16]; plant = new bool[n + 16]; goes = new bool[n + 16]; past = new bool[n + 16]; } Array.Clear(goes, 0, goes.Length); Array.Clear(past, 0, past.Length); Array.Clear(plant, 0, n); Array.Clear(px, 0, n); Array.Clear(pz, 0, n);
            bool look = land.ArtRevision >= 455; if (look) Moves(dt, L);
            for (int a = 0; a < n; a++) for (int b = a + 1; b < n; b++)
            {
                double x = L[a].X - L[b].X, z = L[a].Z - L[b].Z; if (x > 1 || x < -1 || z > 1 || z < -1) continue; x += L[a].DX - L[b].DX; z += L[a].DZ - L[b].DZ;
                double d = Math.Sqrt(x * x + z * z); if (d >= APART || Math.Abs(L[a].Y - L[b].Y) > .3) continue; bool sa = still(a), sb = still(b); if (sa && sb) continue;
                if (d < 1e-4) { x = Math.Sin(a * 2.4 + b); z = Math.Cos(a * 2.4 + b); } else { x /= d; z /= d; }
                double push = APART - d; if (!sa) { px[a] += x * push * (sb ? 1 : .5); pz[a] += z * push * (sb ? 1 : .5); } if (!sb) { px[b] -= x * push * (sa ? 1 : .5); pz[b] -= z * push * (sa ? 1 : .5); }
            }
            var round = land.Around; if (round.Count > 0) for (int k = 0; k < n; k++)      // step U890: nobody stands in a cow or a cat either
            {
                if (still(k)) continue; var f = L[k]; Folk.Drawn(f, out double x, out double y, out double z);
                for (int o = 0; o < round.Count; o++) { if (round[o].Person) continue; double deep = round.In(o, this, x, y, z, 0, 1, 0, APART * .8, out double nx, out double nz, out double share); px[k] += nx * deep * share; pz[k] += nz * deep * share; }
            }
            if (look) for (int k = 0; k < n; k++) if (L[k].State == "walk" && L[k].Builds == 0 && !L[k].Swim) { if (!still(k)) Round(k, L); else if (L[k].Path != null && L[k].Path.Count > 0 && L[k].SitY == 0 && !L[k].Set) Called(k, L[k]); }
            if (look) for (int k = 0; k < n; k++) if (L[k].State == "idle" && L[k].Builds == 0 && !L[k].Swim && !still(k)) { var f = L[k]; Folk.Drawn(f, out double x, out _, out double z); if (Among(x, land.StandY(f.X, f.Z), z, f.X + (f.Set ? f.SetX : TerraMath.Wdx(f.X, f.Z)), f.Z + (f.Set ? f.SetZ : TerraMath.Wdz(f.X, f.Z)), out double nx, out double nz) || Beside(x, z, out nx, out nz) || Ashore(f.X, f.Z, f.DX, f.DZ, out nx, out nz)) { px[k] += nx; pz[k] += nz; plant[k] = true; } }
            for (int k = 0; k < n; k++)
            {
                var f = L[k]; if (f.Builds != 0) continue; if (f.DX == 0 && f.DZ == 0 && px[k] == 0 && pz[k] == 0) { f.DY = Kerb(f); continue; } double go = Math.Min(.5, dt * (goes[k] ? 11 : 7)), back = Math.Max(0, 1 - dt * (still(k) && !past[k] ? 5 : plant[k] || past[k] || px[k] != 0 || pz[k] != 0 ? 0 : .5));
                double x = (f.DX + px[k] * go) * back, z = (f.DZ + pz[k] * go) * back, sx = x - f.DX, sz = z - f.DZ, l0 = Math.Sqrt(f.DX * f.DX + f.DZ * f.DZ), s = Math.Sqrt(sx * sx + sz * sz), l; double pace = (goes[k] ? QUICK : PACE) * dt; if (s > pace) { x = f.DX + sx * pace / s; z = f.DZ + sz * pace / s; } l = Math.Sqrt(x * x + z * z); double most = plant[k] ? OUT : Math.Max(past[k] ? ROUNDABOUT : goes[k] ? WIDE : MOST, l0); if (l > most) { x *= most / l; z *= most / l; } else if (l < 1e-3) x = z = 0;
                double y = land.StandY(f.X + x, f.Z + z) - land.StandY(f.X, f.Z); if (Math.Abs(y) > (plant[k] ? BANK : past[k] ? SLOPE : .09)) { double q = Math.Max(0, 1 - dt * 6); x = f.DX * q; z = f.DZ * q; y = land.StandY(f.X + x, f.Z + z) - land.StandY(f.X, f.Z); }   // no step off a bank
                if (look && f.State == "walk" && !Room(k, f, x, z)) { double q = Math.Max(0, 1 - dt * 12); x = f.DX * q; z = f.DZ * q; y = land.StandY(f.X + x, f.Z + z) - land.StandY(f.X, f.Z); }
                f.DX = x; f.DZ = z; f.DY = y + Kerb(f);
            }
            if (look) for (int k = 0; k < n; k++)
            {
                Folk.Drawn(L[k], out double x, out double y, out double z); double v = L[k].Swim ? 0 : Speed(k); bool on = v > WALKS; round.Tell(still(k) ? null : this, x, y, z, on ? vx[k] / v : 0, on ? vz[k] / v : 1, 0, APART * .8, true, on ? Math.Min(FAR, v * SOON) : 0);
            }
        }
    }
}
