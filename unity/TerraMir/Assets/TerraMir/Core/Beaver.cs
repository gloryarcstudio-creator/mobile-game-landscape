// The beaver (step U174), the prototype's updateBeaver78 in summer: at an enclosed pond (a dug one; the sea will not do) its
// lodge of sticks stands in the water by the bank with the most trees round it (bvPick, picked again when the world changes or
// every 5 s when the place no longer suits). From time to time (4 s at first, then 6 to 14 s after each trip; 8 s on when
// there is nowhere to go) the beaver swims out (.45 a second) to a shore with a tree by it within 5 cells, slapping its tail
// halfway now and then (a splash), climbs out, gnaws the trunk for 6 to 9 s with chips flying, comes down with a branch,
// swims home (.4 a second) and dives in with it, leaving ripples as it goes. The first time the chronicle notes it, with a
// message. Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Beaver : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public const double SCALE = 1.5;
        public const string CHRON = "bv1";        // «У воды поселились бобры: из веток стоит их хатка»
        public const string SWIM = "Бобр поплыл за веткой для своей хатки";
        public const int CHIPS = 6;
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };   // DIRS
        public Func<double> Rand;                 // Math.random
        public Func<int> WorldV;                  // wv: goes up when the world changes (earth, buildings, bridges)
        public Action<double, double> Ripple;     // ripple(x, z)
        public Action<double, double> Splash;     // dlpSplash(x, z)
        public bool ReducedMotion;                // reducedMotion: no bob, no gnawing nod, no chips
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // BV
        public string St = "in";
        public double T = 5, X, Z, Ry, Lx, Lz, Ex, Ez, Gx, Gz, Fx, Fz, U, Rip;
        public int Lc = -1, Bank = -1; double tk;
        public Func<int, bool> NearCam;             // nearCam(c)
        bool Close => NearCam != null && NearCam(Lc);
        public bool Slap, ForceSlap, Said;
        public double Chk;                        // bvChk
        public int Sticks, Slaps;                 // bvSticks, bvSlaps
        // this frame: the lodge (x, y, z, turn), the beaver (x, y, z, pitch, turn), the branch in its teeth, the chips (x, y, z,
        // and the Euler x, y, z, size)
        public bool LodgeShown, Shown, Carry;
        public readonly double[] LodgeAt = new double[4], At = new double[5];
        public int Chips;
        public readonly double[][] ChipAt = new double[CHIPS][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Decor decor; readonly Lilies lilies;
        int v = int.MinValue;

        public Beaver(LandShape land, Lands lands, Construction sites, Decor decor, Lilies lilies, int seed = 174)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.decor = decor; this.lilies = lilies;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < CHIPS; k++) ChipAt[k] = new double[7];
        }

        // trunkAt(c): the trunk's x, z
        double[] TrunkAt(int c)
        {
            int i = c % land.W, j = c / land.W;
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1);
            return new[] { i + .5 + (r1 - .5) * .36, j + .5 + (r2 - .5) * .36 };
        }

        bool Tree(int c) => land.Obj[c] == Flora.T_TREE && !lands.Hidden(c);

        // bvTrees(i, j, r): trees out of the fog in the square round i, j
        public int Trees(int i, int j, int r)
        {
            int n = 0;
            for (int b = -r; b <= r; b++)
                for (int a = -r; a <= r; a++)
                {
                    int x = i + a, y = j + b;
                    if (land.Inb(x, y) && Tree(land.Idx(x, y))) n++;
                }
            return n;
        }

        // bvBank(c): of the four cells round c, the low shore with the most trees within 2
        int BankOf(int c, out int bn)
        {
            int i = c % land.W, j = c / land.W, best = -1; bn = 0;
            for (int d = 0; d < 4; d++)
            {
                int x = i + DX[d], y = j + DZ[d];
                if (!land.Inb(x, y)) continue;
                int b = land.Idx(x, y);
                if (!decor.LowShore(b) || land.Bld[b] != 0 || lands.Hidden(b)) continue;
                int n = Trees(x, y, 2);
                if (n > bn) { bn = n; best = b; }
            }
            return best;
        }

        // bvPick(): the pond cell with the best bank (two trees or more; a closed pond counts more), none by a building or bridge
        public void Pick()
        {
            lilies.Ponds();
            int best = -1, bb = -1; double bs = -1;
            for (int c = 0; c < land.N; c++)
            {
                if (!sites.Navigable(c) || !lilies.Enclosed(c)) continue;
                int i = c % land.W, j = c / land.W;
                if (i < 2 || j < 2 || i > land.W - 3 || j > land.H - 3) continue;
                bool near = false;
                for (int b = -1; b <= 1 && !near; b++)
                    for (int a = -1; a <= 1; a++)
                    {
                        int q = land.Idx(i + a, j + b);
                        if (land.Bld[q] != 0 || land.BridgeAt[q] != 0) { near = true; break; }
                    }
                if (near) continue;
                int bank = BankOf(c, out int n);
                if (bank < 0 || n < 2) continue;
                double sc = n * 2 + (sites.OpenWater(c) ? 0 : 4) + TerraMath.Hash(i * .7 + 3, j * 1.3 + 1);
                if (sc > bs) { bs = sc; best = c; bb = bank; }
            }
            Lc = best; Bank = bb; St = "in"; T = 4; Slap = false;
            if (best >= 0)
            {
                int i = best % land.W, j = best / land.W, bi = bb % land.W, bj = bb / land.W;
                Lx = i + .5 + (bi - i) * .4; Lz = j + .5 + (bj - j) * .4;
            }
        }

        // bvWaterLine: every quarter cell on the way is water a boat could float on
        bool WaterLine(double x0, double z0, double x1, double z1)
        {
            double L = Math.Sqrt((x1 - x0) * (x1 - x0) + (z1 - z0) * (z1 - z0));
            int n = (int)Math.Ceiling(L / .25);
            for (int k = 1; k < n; k++)
                if (!sites.Navigable(Guide.CellAt(land, x0 + (x1 - x0) * k / n, z0 + (z1 - z0) * k / n))) return false;
            return true;
        }

        // bvSpot(): a shore cell within 5 of the lodge with a tree on it or beside it, reached straight over water; shores whose
        // tree stands back from the water first, so the beaver is not under a crown
        public bool Spot()
        {
            int i0 = Lc % land.W, j0 = Lc / land.W;
            var L = new List<double[]>(); var L2 = new List<double[]>();
            for (int j = j0 - 5; j <= j0 + 5; j++)
                for (int i = i0 - 5; i <= i0 + 5; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int s = land.Idx(i, j);
                    if (!decor.LowShore(s) || land.Bld[s] != 0 || lands.Hidden(s)) continue;
                    int tr = land.Obj[s] == Flora.T_TREE ? s : -1;
                    if (tr < 0)
                        for (int d = 0; d < 4; d++)
                        {
                            int x = i + DX[d], y = j + DZ[d];
                            if (land.Inb(x, y) && Tree(land.Idx(x, y))) { tr = land.Idx(x, y); break; }
                        }
                    if (tr < 0) continue;
                    for (int d = 0; d < 4; d++)
                    {
                        int x = i + DX[d], y = j + DZ[d];
                        if (!land.Inb(x, y)) continue;
                        int e = land.Idx(x, y);
                        if (!sites.Navigable(e)) continue;
                        double ex = x + .5 + (i - x) * .4, ez = y + .5 + (j - y) * .4;
                        if (Math.Sqrt((ex - Lx) * (ex - Lx) + (ez - Lz) * (ez - Lz)) < 1.2 || !WaterLine(Lx, Lz, ex, ez)) continue;
                        (tr == s ? L2 : L).Add(new double[] { s, tr, ex, ez });
                        break;
                    }
                }
            if (L.Count == 0) L = L2;
            if (L.Count == 0) return false;
            var p = L[(int)Math.Floor(Rand() * L.Count)];
            int sc = (int)p[0], tc = (int)p[1], si = sc % land.W, sj = sc / land.W;
            var T0 = TrunkAt(tc);
            Ex = p[2]; Ez = p[3]; Fx = T0[0]; Fz = T0[1];
            if (tc == sc)
            {
                double dx = Ex - T0[0], dz = Ez - T0[1], dd = Math.Sqrt(dx * dx + dz * dz);
                if (dd == 0) dd = 1;
                Gx = T0[0] + dx / dd * .17; Gz = T0[1] + dz / dd * .17;
            }
            else { Gx = si + .5 + (T0[0] - si - .5) * .2; Gz = sj + .5 + (T0[1] - sj - .5) * .2; }
            return true;
        }

        // bvSwim(dt, tx, tz, sp): on toward the point, turning, a ripple every .9 s; true once there
        bool Swim(double dt, double tx, double tz, double sp)
        {
            double dx = tx - X, dz = tz - Z, d = Math.Sqrt(dx * dx + dz * dz);
            if (d < .05) return true;
            double st = Math.Min(d, sp * dt);
            X += dx / d * st; Z += dz / d * st;
            double da = Math.Atan2(dx, dz) - Ry; da = Math.Atan2(Math.Sin(da), Math.Cos(da)); Ry += da * Math.Min(1, dt * 5);
            if ((Rip -= dt) <= 0) { Rip = .9; Ripple?.Invoke(X, Z); }
            return d - st < .05;
        }

        // updateBeaver78(dt, t) with the water's level now (water.position.y), in the green valley in summer
        public void Update(double dt, double t, double wl)
        {
            int wv = WorldV != null ? WorldV() : 0;
            if (wv != v) { v = wv; Pick(); }
            if ((Chk -= dt) <= 0) { Chk = 5; if (Lc < 0 || !sites.Navigable(Lc) || !decor.LowShore(Bank) || Trees(Bank % land.W, Bank / land.W, 2) < 1) Pick(); }
            Shown = Carry = false; Chips = 0;
            if (Lc < 0) { LodgeShown = false; return; }
            LodgeShown = true;
            LodgeAt[0] = Lx + TerraMath.Wdx(Lx, Lz); LodgeAt[1] = wl - .04; LodgeAt[2] = Lz + TerraMath.Wdz(Lx, Lz); LodgeAt[3] = TerraMath.Hash(Lc, 7) * 6.28;
            double y = wl - .07 + (ReducedMotion ? 0 : Math.Sin(t * 2.6) * .008), pitch = 0; bool chips = false;
            if (St == "in")
            {
                if ((T -= dt) <= 0)
                {
                    if (Spot())
                    {
                        St = "swim"; X = Lx; Z = Lz; Ry = Math.Atan2(Ex - X, Ez - Z); Slap = ForceSlap || Rand() < .3; ForceSlap = false; U = 0; Ripple?.Invoke(X, Z);
                        if (!Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SWIM, 3.4f); }
                    }
                    else T = 8;
                }
            }
            else if (St == "swim")
            {
                double half = Math.Sqrt((Ex - Lx) * (Ex - Lx) + (Ez - Lz) * (Ez - Lz)) * .5;
                if (Slap && Math.Sqrt((X - Lx) * (X - Lx) + (Z - Lz) * (Z - Lz)) >= half)
                {
                    Slap = false; St = "slap"; T = 1.1; Slaps++;
                    Splash?.Invoke(X - Math.Sin(Ry) * .18, Z - Math.Cos(Ry) * .18); if (Close) { this.Beep(170, .25, .03, "sine", 60); this.Beep(700, .08, .01, "square", 200); }
                }
                else if (Swim(dt, Ex, Ez, .45)) { St = "up"; U = 0; }
            }
            else if (St == "slap") { y -= .03; if ((T -= dt) <= 0) St = "swim"; }
            else if (St == "up" || St == "down")
            {
                bool up = St == "up";
                U = Math.Min(1, U + dt / .8);
                double u = up ? U : 1 - U, gy = land.StandY(Gx, Gz);
                X = Ex + (Gx - Ex) * u; Z = Ez + (Gz - Ez) * u; y = y + (gy - y) * u; pitch = up ? -.3 : .3;
                Ry = up ? Math.Atan2(Gx - Ex, Gz - Ez) : Math.Atan2(Ex - Gx, Ez - Gz);
                if (U >= 1)
                {
                    if (up) { St = "gnaw"; T = 6 + Rand() * 3; }
                    else { St = "back"; Ripple?.Invoke(X, Z); }
                }
            }
            else if (St == "gnaw")
            {
                y = land.StandY(Gx, Gz); Ry = Math.Atan2(Fx - Gx, Fz - Gz); pitch = ReducedMotion ? 0 : Math.Sin(t * 14) * .1 - .05; chips = true;
                if (Close && (tk -= dt) <= 0) { tk = .6; this.Beep(1500, .03, .004, "square"); }
                if ((T -= dt) <= 0) { St = "down"; U = 0; }
            }
            else if (St == "back") { if (Swim(dt, Lx, Lz, .4)) { St = "dive"; U = 0; } }
            else if (St == "dive")
            {
                U = Math.Min(1, U + dt / .6); y -= U * .25; pitch = .5 * U;
                if (U >= 1) { St = "in"; T = 6 + Rand() * 8; Sticks++; Ripple?.Invoke(Lx, Lz); if (Close) this.Beep(300, .15, .01, "sine", 120); }
            }
            if (St == "in") return;
            Shown = true;
            At[0] = X + TerraMath.Wdx(X, Z); At[1] = y; At[2] = Z + TerraMath.Wdz(X, Z); At[3] = pitch; At[4] = Ry;
            Carry = St == "down" || St == "back" || St == "dive" && U < .6;
            if (chips && !ReducedMotion)
            {
                double by = land.StandY(Fx, Fz) + .08, ax = Gx + (Fx - Gx) * .6, az = Gz + (Fz - Gz) * .6;
                for (int k = 0; k < CHIPS; k++)
                {
                    double p = (t * 1.7 + k / 6.0) % 1, a = k * 1.9 + Math.Floor(t * 1.7 + k / 6.0) * 2.3, r = p * .28;
                    var C = ChipAt[Chips++];
                    C[0] = ax + Math.Sin(a) * r + TerraMath.Wdx(ax, az); C[1] = by + p * .22 - p * p * .3; C[2] = az + Math.Cos(a) * r + TerraMath.Wdz(ax, az);
                    C[3] = p * 6; C[4] = a; C[5] = p * 4; C[6] = 1 - p * .6;
                }
            }
        }
    }
}
