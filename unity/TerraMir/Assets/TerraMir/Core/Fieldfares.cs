// Fieldfares in late autumn (step U533), the prototype's updateFieldfare126: in late autumn (no seasons in the game: any time), by day
// (the evening under .55), not in rain, with the camera within 45, a flock of six to eight lands on up to three trees near the view
// (rowans first, then fruit trees, then grown trees; 45 s in, then 90 to 150 s after each visit, 20 s when there is none): it sits by
// the berries and pecks, swaps seats, drops to the ground for windfalls and chatters, for 35 to 50 s. A resident within 1.1 of a
// sitting bird flushes the flock. The first flock near the view goes into the chronicle, with a message. Looks only: the chatter is
// not ported (its random draws are), nothing is saved. Everything is given as three.js matrices (16 numbers, column by column,
// prototype coordinates).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Fieldfare
    {
        public int C, Q;
        public string St = "wait", Next;
        public double X, Y, Z, Ry, P, Ph, Wait, Fx, Fy, Fz, Tx, Ty, Tz, D, U;
    }

    public sealed class Fieldfares : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const int N = 8;                     // FF_N
        public const int T_ROWAN = 52;
        public const string CHRON = "ff1";          // «Поздней осенью прилетели дрозды-рябинники клевать ягоды»
        public const string SAY = "Прилетели дрозды-рябинники";
        static readonly double[][] ROW_SPOTS = { new[] { .22, .8, .18 }, new[] { -.22, .88, .12 }, new[] { .04, .86, -.28 }, new[] { .25, .97, -.1 }, new[] { -.12, 1.1, .17 }, new[] { .13, 1.07, .2 }, new[] { -.24, 1, -.14 } };
        static readonly double[][] FR = { new[] { .3, .75, .25 }, new[] { -.28, .66, .26 }, new[] { .05, .95, .36 }, new[] { .34, 1.05, -.05 }, new[] { -.2, 1.0, -.2 }, new[] { -.36, .8, -.1 }, new[] { .1, .6, .4 }, new[] { .2, 1.25, .12 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<bool> Season;                   // late autumn, not the sand, jungle or snow look (null: yes)
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<int, bool> Taken;               // a tree the owl, a woodpecker, the cuckoo, a squirrel or the rooks use
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // FF
        public string St = "off", Why = "";
        public double Cool = 45, Life, Sw = 4;
        public int Visits, Swaps, Ground, Scared, Flocks;
        public bool Said;
        public readonly List<Fieldfare> Birds = new List<Fieldfare>();
        public readonly List<int> Trees = new List<int>();
        // drawn: Count birds, bird n's body BodyM[n], its wings WingM[n] while WingOn[n]
        public int Count;
        public readonly double[][] BodyM = new double[N][], WingM = new double[N][];
        public readonly bool[] WingOn = new bool[N];
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Folk folk;

        public Fieldfares(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 126)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { BodyM[k] = new double[16]; WingM[k] = new double[16]; }
        }

        // ffOk()
        public bool Ok() => (Season == null || Season()) && (Eve != null ? Eve() : 0) < .55 && !((RainK != null ? RainK() : 0) > .3);

        double Grown(int c) => folk.GrowS != null && folk.GrowS[c] != 0 ? folk.GrowS[c] : 1;   // growS[c] || 1

        // ffKind(c): 0 a rowan, 1 a fruit tree, 2 a grown tree, -1 none
        public int Kind(int c)
        {
            int o = land.Obj[c];
            return o == T_ROWAN ? 0 : o == Flora.T_FRUIT ? 1 : o == Flora.T_TREE && Grown(c) > .85 ? 2 : -1;
        }

        // ffSeat(c, k): x, y, z and the turn of seat k in tree c
        public double[] Seat(int c, int k)
        {
            int i = c % land.W, j = c / land.W, K = Kind(c);
            if (K == 0)
            {
                var p = ROW_SPOTS[(k * 3 + c % 5) % ROW_SPOTS.Length];
                double r = folk.DecRot(c), cs = Math.Cos(r), sn = Math.Sin(r), x = i + .5 + TerraMath.Wdx(i + .5, j + .5), z = j + .5 + TerraMath.Wdz(i + .5, j + .5);
                double ox = p[0] * cs + p[2] * sn, oz = -p[0] * sn + p[2] * cs, l = TerraMath.JsHypot(ox, oz);
                if (l == 0) l = 1;
                return new[] { x + ox + ox / l * .05, land.CurY[c] + p[1] + .02, z + oz + oz / l * .05, Math.Atan2(-ox, -oz) };
            }
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
            double x0 = land.StandX(i, j, r1), z0 = land.StandZ(i, j, r2);
            if (K == 1)
            {
                double sc = (.85 + r3 * .4) * 1.05, th = r3 * 6.28;
                var p = FR[(k * 3 + c % 3) % FR.Length];
                double ox = (p[0] * Math.Cos(th) + p[2] * Math.Sin(th)) * sc, oz = (-p[0] * Math.Sin(th) + p[2] * Math.Cos(th)) * sc, l = TerraMath.JsHypot(ox, oz);
                if (l == 0) l = 1;
                return new[] { x0 + TerraMath.Wdx(x0, z0) + ox + ox / l * .06, land.CurY[c] + p[1] * sc + .02, z0 + TerraMath.Wdz(x0, z0) + oz + oz / l * .06, Math.Atan2(-ox, -oz) };
            }
            double s = (.85 + r3 * .4) * Grown(c), a = k * 2.4 + c * .7;   // trunkAt(c)[2]; treeTop(c) below
            double px = x0 + TerraMath.Wdx(x0, z0), py = land.Treetop(c, s), pz = z0 + TerraMath.Wdz(x0, z0);
            double qx = px + Math.Cos(a) * .3 * s, qz = pz + Math.Sin(a) * .3 * s; return new[] { qx, land.Perch(c, s, qx, qz, 0, py - .13 * s), qz, Math.Atan2(-Math.Cos(a), -Math.Sin(a)) };
        }

        // ffFly(r, x, y, z, d, next)
        static void Fly(Fieldfare r, double x, double y, double z, double d, string next)
        {
            r.Fx = r.X; r.Fy = r.Y; r.Fz = r.Z; r.Tx = x; r.Ty = y; r.Tz = z; r.D = d; r.U = 0; r.St = "fly"; r.Next = next;
        }

        bool FolkWithin(double x, double z, double r)
        {
            foreach (var f in folk.People) if (TerraMath.JsHypot(f.X - x, f.Z - z) < r) return true;
            return false;
        }

        // freeGround58(c)
        bool Free(int c) => land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0
                            && land.Rock[c] == 0 && !lands.Hidden(c);

        // ffPick(R)
        List<int> Pick(int R)
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            var L = new List<KeyValuePair<double, int>>();
            for (int j = cj - R; j <= cj + R; j++)
                for (int i = ci - R; i <= ci + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j), K = Kind(c);
                    if (K < 0 || lands.Hidden(c) || folk.Mark[c] != 0 || folk.Reserved.Contains(c)) continue;
                    if (K == 2 && Taken != null && Taken(c)) continue;
                    if (FolkWithin(i + .5, j + .5, 1.6)) continue;
                    L.Add(new KeyValuePair<double, int>(K * 6 + TerraMath.JsHypot(i + .5 - CamX(), j + .5 - CamZ()), c));
                }
            var T = new List<int>();
            if (L.Count == 0) return T;
            // a stable sort, as the page's Array.sort
            var order = new int[L.Count];
            for (int k = 0; k < order.Length; k++) order[k] = k;
            Array.Sort(order, (p, q) => { int s = L[p].Key.CompareTo(L[q].Key); return s != 0 ? s : p.CompareTo(q); });
            int c0 = L[order[0]].Value;
            T.Add(c0);
            foreach (int o in order)
            {
                if (T.Count >= 3) break;
                int c = L[o].Value;
                if (c != c0 && Math.Max(Math.Abs(c % land.W - c0 % land.W), Math.Abs(c / land.W - c0 / land.W)) <= 4) T.Add(c);
            }
            return T;
        }

        // ffStart(false)
        bool Start()
        {
            if (St != "off") return false;
            var T = Pick(8);
            if (T.Count == 0) { Why = "no tree"; return false; }
            Why = "";
            int n = Math.Min(N, Math.Min(T.Count * 3, 6 + (int)Math.Floor(Rand() * 3)));
            double a = Rand() * 6.28, ox = CamX() + Math.Sin(a) * 13, oz = CamZ() + Math.Cos(a) * 13;
            Trees.Clear(); Trees.AddRange(T); Birds.Clear();
            for (int k = 0; k < n; k++)
            {
                int c = T[k % T.Count], q = k / T.Count;
                var S = Seat(c, q);
                var r = new Fieldfare { C = c, Q = q };
                r.X = ox + (Rand() - .5) * 2; r.Y = S[1] + 3.5 + Rand(); r.Z = oz + (Rand() - .5) * 2; r.Ph = Rand() * 6; r.Wait = k * .22;
                Fly(r, S[0], S[1], S[2], 2.8 + Rand() * .8, "sit");
                r.St = "wait";
                Birds.Add(r);
            }
            St = "on"; Life = 35 + Rand() * 15; Sw = 3; Flocks++; Visits++;
            return true;
        }

        // ffChak(x, z, k): the chatter's pitch is drawn near the view
        void Chak(double x, double z)
        {
            if (TerraMath.JsHypot(x - CamX(), z - CamZ()) > 14 || CamDist() > 45) return;
            double f = 1900 + Rand() * 350; for (int q = 0; q < 3; q++) this.Beep(f * (1 - q * .03), .035, .005, "square", f * .8, q * .08);
        }

        // ffOut(scare)
        void Out(bool scare)
        {
            St = "out";
            double a = Rand() * 6.28;
            foreach (var r in Birds)
            {
                if (r.St == "gone") continue;
                double x = CamX() + Math.Sin(a) * 14 + (Rand() - .5) * 3, y = r.Y + 3.5, z = CamZ() + Math.Cos(a) * 14 + (Rand() - .5) * 3, d = (scare ? 2.4 : 3.2) + Rand();
                Fly(r, x, y, z, d, "gone");
                r.Wait = scare ? 0 : Rand() * 1.5; r.St = "wait";
            }
            if (scare) { Scared++; if (Birds.Count > 0) Chak(Birds[0].X, Birds[0].Z); }
        }

        // ffFree(c, q, me)
        bool SeatFree(int c, int q, Fieldfare me) => !Birds.Exists(o => o != me && o.St != "gone" && o.C == c && o.Q == q);

        // three.js compose with the Euler (pitch, yaw, 0) in the order YXZ and the scale (sx, sy, sz)
        static void Compose(double[] m, double x, double y, double z, double yaw, double pitch, double sx, double sy, double sz)
        {
            double a = Math.Cos(pitch), b = Math.Sin(pitch), c = Math.Cos(yaw), d = Math.Sin(yaw);
            m[0] = c * sx; m[1] = 0; m[2] = -d * sx; m[3] = 0;
            m[4] = d * b * sy; m[5] = a * sy; m[6] = c * b * sy; m[7] = 0;
            m[8] = a * d * sz; m[9] = -b * sz; m[10] = a * c * sz; m[11] = 0;
            m[12] = x; m[13] = y; m[14] = z; m[15] = 1;
        }

        // updateFieldfare126(dt, t)
        public void Update(double dt, double t)
        {
            bool ok = Ok();
            if (St == "off")
            {
                Count = 0;
                if (!ok || CamDist() > 45 || (Cool -= dt) > 0) return;
                Cool = Start() ? 90 + Rand() * 60 : 20;
                return;
            }
            if (St == "on")
            {
                Life -= dt;
                if (Life < 0 || !ok || Trees.Exists(c => Kind(c) < 0 || lands.Hidden(c))) Out(false);
                else if (Birds.Exists(r => (r.St == "sit" || r.St == "peck") && FolkWithin(r.X, r.Z, 1.1))) Out(true);
                else if ((Sw -= dt) <= 0)
                {
                    Sw = 2.5 + Rand() * 2.5;
                    var S = Birds.FindAll(r => r.St == "sit");
                    if (S.Count > 0)
                    {
                        var r = S[(int)Math.Floor(Rand() * S.Count)];
                        if (Rand() < .4)
                        {
                            int c = r.C, i0 = c % land.W, j0 = c / land.W;
                            for (int k = 0; k < 6; k++)
                            {
                                int i = i0 + (int)Math.Floor((Rand() - .5) * 2 + .5), j = j0 + (int)Math.Floor((Rand() - .5) * 2 + .5);
                                if (!land.Inb(i, j)) continue;
                                int g = land.Idx(i, j);
                                if (!Free(g) || sites.WaterAt(g)) continue;
                                double x = i + .3 + Rand() * .4, z = j + .3 + Rand() * .4;
                                Fly(r, x, land.StandY(x, z), z, 1.1, "peck"); Ground++;
                                break;
                            }
                        }
                        else
                        {
                            for (int k = 0; k < 6; k++)
                            {
                                int c = Trees[(int)Math.Floor(Rand() * Trees.Count)], q = (int)Math.Floor(Rand() * 4);
                                if (SeatFree(c, q, r))
                                {
                                    var P = Seat(c, q);
                                    double d = c == r.C ? .7 : 1.1;
                                    r.C = c; r.Q = q; Fly(r, P[0], P[1], P[2], d, "sit"); Swaps++;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            int n = 0, live = 0;
            foreach (var r in Birds)
            {
                if (r.St == "gone") continue;
                live++;
                if (r.St == "wait")
                {
                    if ((r.Wait -= dt) > 0) { if (St == "on") continue; }
                    else r.St = "fly";
                }
                if (r.St == "fly")
                {
                    r.U += dt;
                    double e = Math.Min(1, r.U / r.D), s3 = e * e * (3 - 2 * e), dd = TerraMath.JsHypot(r.Tx - r.Fx, r.Tz - r.Fz);
                    r.X = r.Fx + (r.Tx - r.Fx) * s3; r.Z = r.Fz + (r.Tz - r.Fz) * s3; r.Y = r.Fy + (r.Ty - r.Fy) * s3 + Math.Sin(Math.PI * e) * Math.Min(.7, .12 + dd * .08);
                    if (dd > .01) r.Ry = Math.Atan2(r.Tx - r.Fx, r.Tz - r.Fz);
                    r.P = 0;
                    if (e >= 1)
                    {
                        r.St = r.Next; r.U = 0;
                        if (r.St == "gone") { live--; continue; }
                        if (r.St == "sit" && Rand() < .5) Chak(r.X, r.Z);
                    }
                }
                else if (r.St == "sit")
                {
                    var S = Seat(r.C, r.Q);
                    r.X = S[0]; r.Y = S[1]; r.Z = S[2]; r.Ry = S[3] + Math.Sin(t * .7 + r.Ph) * .5;
                    double pk = Math.Sin(t * 1.7 + r.Ph * 2);
                    r.P = pk > .3 ? Math.Max(0, Math.Sin(t * 11 + r.Ph)) * .55 : pk < -.85 ? -.3 : 0;
                    if (Rand() < dt * .05) Chak(r.X, r.Z);
                }
                else if (r.St == "peck")
                {
                    r.U += dt; r.P = Math.Max(0, Math.Sin(r.U * 10)) * .6;
                    if (r.U > 1.6)
                    {
                        int q = r.Q;
                        for (int k = 0; k < 4 && !SeatFree(r.C, q, r); k++) q = (q + 1) % 4;
                        r.Q = q;
                        var S = Seat(r.C, q);
                        Fly(r, S[0], S[1], S[2], 1, "sit");
                    }
                }
                bool flying = r.St == "fly";
                const double sc = 1.3;
                Compose(BodyM[n], r.X, r.Y, r.Z, r.Ry, flying ? 0 : r.P, sc, sc, sc);
                WingOn[n] = flying;
                if (flying) Compose(WingM[n], r.X, r.Y, r.Z, r.Ry, 0, sc * (.3 + .7 * Math.Abs(Math.Sin(t * 14 + r.Ph))), sc, sc);
                n++;
            }
            Count = n;
            if (St == "on" && !Said && Birds.Exists(r => r.St == "sit" && TerraMath.JsHypot(r.X - CamX(), r.Z - CamZ()) < 14))
            {
                Said = true;
                if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f);
            }
            if (St == "out" && live == 0) { St = "off"; Birds.Clear(); Trees.Clear(); Count = 0; }
        }
    }
}
