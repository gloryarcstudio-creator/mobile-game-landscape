// Marine iguanas on the Bird Island beach (step U265), the prototype's updateIgu383 (IGU, iguLand, iguEdge, iguSite, iguSneeze,
// iguSwim, iguMove): while the Bird Island is open, before evening (eve < .8), without rain over .3 and the camera under 34. The place
// (looked for every 3 s when there is none or the view is 14 away and they have faded): a land cell of the island within 12 of the
// view with 6+ land cells in its 3 × 3 and the water within 2.5 in one of 16 directions, on screen preferred. E: the last land point
// before that water; W: 1.35 further out, if all of that is water (else they never swim). Five bask round the place, heads up,
// bobbing. Every 6–12 s one sneezes: its head jerks and 8 salt drops fly from its nose. Every 20–35 s one walks .25 a second to E, swims
// .2 a second out to W and back (at the water line, its tail swaying) and walks home. Drawn twice their size, fading in and out. The
// chronicle and a message on the first sneeze near the view. Looks and sound only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Iguanas
    {
        public const string CHRON = "igu383";       // «На Птичьем острове морская игуана чихнула солью»
        public const string SEEN_T = "Морская игуана чихнула солёными брызгами";
        public const int N = 5, ND = 24;
        public const int BASK = 0, TO_E = 1, OUT = 2, IN = 3, HOME = 4;
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<double> WaterY = () => LandShape.WATER;      // water.position.y
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Igu { public double Hx, Hz, Hy, X, Z, Yaw, T, Ph, Jerk, Sw, Leg; public int St; }
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz; }

        // IGU
        public double K, Chk, Snz = 5, SwT = 12, MaxY;
        public double[] S, E, W, Dir;               // the place, the shore point, the turning point out at sea (or null), the way to the sea
        public int Sites, Sneezes, Swims;
        public string Why = "";
        public bool Said;
        public readonly List<Igu> B = new List<Igu>();
        public readonly List<Drop> D = new List<Drop>();
        // drawn while Shown: NB iguanas at At [x, y, z, turn about y, then pitch about x (YXZ), size]; ND drops at DropAt [x, y, z, size]
        public bool Shown;
        public int NB, NDrop;
        public readonly double[][] At = new double[N][], DropAt = new double[ND][];
        readonly LandShape land; readonly Lands lands;

        public Iguanas(LandShape land, Lands lands, int seed = 383)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) At[k] = new double[6];
            for (int k = 0; k < ND; k++) DropAt[k] = new double[4];
        }

        public bool Ok() => lands.LandOpen(6) && Eve() < .8 && !(WetK() > .3) && CamDist() < 34;   // iguOk

        bool Water(int c) => land.Heights[c] <= 1 && land.BridgeAt[c] == 0 && land.Bld[c] == 0;   // waterAt

        // iguLand(x, z)
        public bool Land(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            return !land.Thorny(c) && land.Region[c] == 6 && !Water(c) && !lands.Hidden(c) && land.Bld[c] == 0 && land.Obj[c] != Flora.T_TREE;
        }

        // lifeGround68(c, 6) with no object
        bool Ground(int c) => land.Region[c] == 6 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0
            && land.Path[c] == 0 && land.Obj[c] == 0 && !lands.Hidden(c);

        // iguEdge(x, z): the nearest water in 16 directions (steps of .2, up to 2.5), r, the last land point before it, the direction
        public bool Edge(double x, double z, out double br, out double ex, out double ez, out double ux0, out double uz0)
        {
            bool found = false; br = ex = ez = ux0 = uz0 = 0;
            for (int k = 0; k < 16; k++)
            {
                double a = k * Math.PI / 8, ux = Math.Sin(a), uz = Math.Cos(a);
                bool has = false; double lx = 0, lz = 0;
                for (double r = .2; r <= 2.5 + 1e-6; r += .2)
                {
                    double px = x + ux * r, pz = z + uz * r;
                    int i = (int)Math.Floor(px), j = (int)Math.Floor(pz);
                    if (!land.Inb(i, j)) break;
                    int c = land.Idx(i, j);
                    if (Water(c)) { if (has && (!found || r < br)) { found = true; br = r; ex = lx; ez = lz; ux0 = ux; uz0 = uz; } break; }
                    if (!Land(px, pz)) break;
                    has = true; lx = px - ux * .15; lz = pz - uz * .15;
                }
            }
            return found;
        }

        // iguSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(6)) { Why = "closed"; return false; }
            bool found = false; double bs = -1e9, bx = 0, bz = 0, er = 0, ex = 0, ez = 0, dx = 0, dz = 0;
            double cx = CamX(), cz = CamZ();
            int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz);
            for (int j = cj - 12; j <= cj + 12; j++)
                for (int i = ci - 12; i <= ci + 12; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Ground(c)) continue;
                    double d = TerraMath.JsHypot(i + .5 - cx, j + .5 - cz);
                    if (d > 12) continue;
                    int o = 0;
                    for (int b = j - 1; b <= j + 1; b++)
                        for (int a = i - 1; a <= i + 1; a++)
                            if (Land(a + .5, b + .5)) o++;
                    if (o < 6) continue;
                    if (!Edge(i + .5, j + .5, out double r, out double lx, out double lz, out double ux, out double uz)) continue;
                    bool onScr = false;
                    if (Project != null)
                    {
                        var v = Project(i + .5, land.SampleY(i + .5, j + .5), j + .5);
                        onScr = v[2] < 1 && Math.Abs(v[0]) < .8 && Math.Abs(v[1]) < .75;
                    }
                    double sc = -d + (onScr ? 8 : 0) - r * .5 + TerraMath.Hash(i + 383, j) * .3;
                    if (sc > bs) { bs = sc; found = true; bx = i + .5; bz = j + .5; er = r; ex = lx; ez = lz; dx = ux; dz = uz; }
                }
            if (!found) { Why = "noshore"; return false; }
            if (S == null || TerraMath.JsHypot(bx - S[0], bz - S[1]) > .01)
            {
                S = new[] { bx, bz }; K = 0; Sites++; E = new[] { ex, ez }; Dir = new[] { dx, dz }; D.Clear();
                var w = new[] { ex + dx * 1.35, ez + dz * 1.35 };
                bool ok = true;
                for (double r = .35; r <= 1.35 + 1e-6; r += .2)
                {
                    int i = (int)Math.Floor(ex + dx * r), j = (int)Math.Floor(ez + dz * r);
                    if (!land.Inb(i, j) || !Water(land.Idx(i, j))) ok = false;
                }
                W = ok ? w : null;
                B.Clear();
                for (int n = 0; n < N; n++)
                {
                    double hx = bx, hz = bz;
                    for (int q = 0; q < 20; q++)
                    {
                        double a = Rand() * 6.283, r = .12 + Rand() * .33, x = bx + Math.Sin(a) * r, z = bz + Math.Cos(a) * r;
                        if (Land(x, z) && B.TrueForAll(g => TerraMath.JsHypot(g.Hx - x, g.Hz - z) > .16)) { hx = x; hz = z; break; }
                    }
                    var b = new Igu { Hx = hx, Hz = hz, Hy = Rand() * 6.283, X = hx, Z = hz };
                    b.Yaw = Rand() * 6.283; b.St = BASK; b.Ph = Rand() * 6;
                    B.Add(b);
                }
            }
            return true;
        }

        // iguSneeze()
        public bool Sneeze()
        {
            var l = B.FindAll(g => g.St == BASK);
            if (l.Count == 0) return false;
            var q = l[(int)Math.Floor(Rand() * l.Count)];
            double s = 2 * K;
            q.Jerk = 1; Sneezes++;
            int own = B.IndexOf(q); double hx = q.X + (room?.DX[own] ?? 0) + Math.Sin(q.Yaw) * .095 * s, hz = q.Z + (room?.DZ[own] ?? 0) + Math.Cos(q.Yaw) * .095 * s, hy = land.SampleY(q.X, q.Z) + .045 * s;
            for (int n = 0; n < 8; n++)
            {
                if (D.Count >= ND) D.RemoveAt(0);
                double a = q.Yaw + (Rand() - .5) * .8, v = .35 + Rand() * .35;
                D.Add(new Drop { X = hx, Y = hy, Z = hz, Vx = Math.Sin(a) * v, Vz = Math.Cos(a) * v, Vy = .5 + Rand() * .4 });
            }
            bool near = CamDist() < 24 && TerraMath.JsHypot(CamX() - q.X, CamZ() - q.Z) < 10;
            if (near)
            {
                Tone?.Invoke(1500, .05, .006, "square", 900, 0); Tone?.Invoke(1100, .05, .005, "square", 700, .06);
                if (!Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3f); }
            }
            return true;
        }

        // iguSwim()
        public bool Swim()
        {
            if (W == null) return false;
            var l = B.FindAll(g => g.St == BASK);
            if (l.Count < B.Count) return false;
            var q = l[(int)Math.Floor(Rand() * l.Count)];
            q.St = TO_E; q.T = 0; Swims++;
            return true;
        }

        // iguMove(q, tx, tz, sp, d): true when there
        static bool Move(Igu q, double tx, double tz, double sp, double d)
        {
            double dx = tx - q.X, dz = tz - q.Z, l = TerraMath.JsHypot(dx, dz);
            if (l < .02) return true;
            double st = Math.Min(l, sp * d);
            q.X += dx / l * st; q.Z += dz / l * st;
            double da = Math.Atan2(dx, dz) - q.Yaw;
            da = Math.Atan2(Math.Sin(da), Math.Cos(da));
            q.Yaw += da * Math.Min(1, d * 4); q.Leg += st * 40;
            return false;
        }

        Berths room;                                // step U981: they bask beside each other

        // updateIgu383(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok())
                {
                    bool far = S == null || TerraMath.JsHypot(CamX() - S[0], CamZ() - S[1]) > 14;
                    if (far && K < .01) Site();
                }
            }
            bool show = Ok() && S != null && TerraMath.JsHypot(CamX() - S[0], CamZ() - S[1]) < 14 && Land(S[0], S[1]);
            K = S == null ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0)) { Shown = false; NB = NDrop = 0; return; }
            double k = K, sz = 2 * k, m = ReducedMotion ? 0 : 1, wl = WaterY();
            if (k > .9)
            {
                if ((Snz -= d) <= 0) { Snz = 6 + Rand() * 6; Sneeze(); }
                if ((SwT -= d) <= 0) { SwT = 20 + Rand() * 15; Swim(); }
            }
            int n = 0; room ??= new Berths(land, N, .62, .22);
            foreach (var q in B)
            {
                q.T += d; q.Jerk = Math.Max(0, q.Jerk - d * 3);
                double pitch = -.12 - .06 * Math.Max(0, Math.Sin(t * .9 + q.Ph)) * m - .25 * q.Jerk;
                if (q.St == BASK) { double da = q.Hy - q.Yaw; da = Math.Atan2(Math.Sin(da), Math.Cos(da)); q.Yaw += da * Math.Min(1, d * 2); }
                else if (q.St == TO_E) { pitch = -.05; if (Move(q, E[0], E[1], .25, d)) { q.St = OUT; q.T = 0; } }
                else if (q.St == OUT) { pitch = 0; q.Sw += d * 6 * m; if (Move(q, W[0], W[1], .2, d)) { q.St = IN; q.T = 0; } }
                else if (q.St == IN) { pitch = 0; q.Sw += d * 6 * m; if (Move(q, E[0], E[1], .2, d)) { q.St = HOME; q.T = 0; } }
                else if (q.St == HOME) { pitch = -.05; if (Move(q, q.Hx, q.Hz, .25, d)) { q.St = BASK; q.T = 0; } }
                bool wet = q.St == OUT || q.St == IN;
                double g = land.SampleY(q.X, q.Z), y = Math.Max(g, wl - .012 * sz);
                double yw = q.Yaw + (wet ? .25 * Math.Sin(q.Sw) : q.St == TO_E || q.St == HOME ? .08 * Math.Sin(q.Leg * .25) : 0);
                MaxY = Math.Max(MaxY, y - g);
                double gx = q.X, gz = q.Z; y += room.At(n, ref gx, ref gz, yw, !wet, q.St == TO_E || q.St == HOME);
                var o = At[n++]; o[0] = gx + TerraMath.Wdx(gx, gz); o[1] = y; o[2] = gz + TerraMath.Wdz(gx, gz); o[3] = yw; o[4] = pitch; o[5] = sz;
            }
            NB = n; Shown = true; room.Part(d);
            for (int q = D.Count - 1; q >= 0; q--)
            {
                var p = D[q];
                p.Vy -= 3 * d; p.X += p.Vx * d; p.Z += p.Vz * d; p.Y += p.Vy * d;
                if (p.Vy < 0 && p.Y < land.SampleY(p.X, p.Z)) D.RemoveAt(q);
            }
            n = 0;
            foreach (var p in D) { var o = DropAt[n++]; o[0] = p.X + TerraMath.Wdx(p.X, p.Z); o[1] = p.Y; o[2] = p.Z + TerraMath.Wdz(p.X, p.Z); o[3] = sz * .9; }
            NDrop = n;
        }
    }
}
