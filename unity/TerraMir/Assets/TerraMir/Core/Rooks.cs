// Rooks in early spring (step U534), the prototype's updateRooks115: in early spring (no seasons in the game: any time), by day (the
// evening under .5), not in rain, with the camera within 45, five to eight rooks perch on two or three grown tree tops near the view
// (trees with nests first, then the nearest, away from the woodcutters; 30 s in, then 80 to 130 s after each visit, 15 s when there is
// no tree) for 45 to 65 s: they caw, now and then one fetches a twig from the grass and adds it to a nest in its tree. The nests (up to
// six) stay while their trees stand. The first visit near the view goes into the chronicle, with a message. Looks only: the caws are
// not ported (their random draws are), nothing is saved. Everything is given as three.js matrices (16 numbers, column by column,
// prototype coordinates).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Rook
    {
        public int C, Q;
        public string St = "wait", Next;
        public bool Twig;
        public double X, Y, Z, Ry, P, Ph, Wait, Fx, Fy, Fz, Tx, Ty, Tz, D, U;
    }

    public sealed class Rooks : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const int N = 8, NESTS = 6;          // GR_N
        public const string CHRON = "rook1";        // «Ранней весной прилетели грачи и начали вить гнёзда»
        public const string SAY = "Грачи прилетели!";
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<bool> Season;                   // early spring, not the sand, jungle or snow look (null: yes)
        public Func<bool> Winter;                   // seasonK.winter > .5: nests hidden (null: no)
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<int, bool> Taken;               // a tree the owl, the woodpecker, the cuckoo or a squirrel uses
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // GR
        public string St = "off";
        public double Cool = 30, Life, Tw = 4;
        public int Visits, Trips;
        public bool Said;
        public readonly List<Rook> Birds = new List<Rook>();
        public readonly List<int> NestCells = new List<int>();               // GR.nests' keys in insertion order
        public readonly Dictionary<int, double> Nests = new Dictionary<int, double>();
        // drawn: Count birds (BodyM, wings WingM while WingOn), NTwig twigs in beaks (TwigM), NNest nests (NestM)
        public int Count, NTwig, NNest;
        public readonly double[][] BodyM = new double[N][], WingM = new double[N][], TwigM = new double[N][], NestM = new double[NESTS][];
        public readonly bool[] WingOn = new bool[N];
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Folk folk;

        public Rooks(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 115)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { BodyM[k] = new double[16]; WingM[k] = new double[16]; TwigM[k] = new double[16]; }
            for (int k = 0; k < NESTS; k++) NestM[k] = new double[16];
        }

        // grOk()
        public bool Ok() => (Season == null || Season()) && (Eve != null ? Eve() : 0) < .5 && !((RainK != null ? RainK() : 0) > .3);

        double Grown(int c) => folk.GrowS != null && folk.GrowS[c] != 0 ? folk.GrowS[c] : 1;   // growS[c] || 1

        // treeTop(c)
        double[] TreeTop(int c)
        {
            int i = c % land.W, j = c / land.W;
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
            double x = land.StandX(i, j, r1), z = land.StandZ(i, j, r2), sc = (.85 + r3 * .4) * Grown(c);
            return new[] { x + TerraMath.Wdx(x, z), land.Treetop(c, sc), z + TerraMath.Wdz(x, z) };
        }

        double Large(int c) => (.85 + TerraMath.Hash(c % land.W + 13, c / land.W + 29) * .4) * Grown(c);
        // step U889: a fir ends in a point, which stuck out through the nest: there it lies on the boughs by the trunk
        bool Fir(int c) => land.Canopy != null && Firs.Is(Flora.TreeZone(c, land.W, land.ArtRevision));

        // grSeat(c, k)
        public double[] Seat(int c, int k)
        {
            var p = TreeTop(c);
            double a = k * 2.1 + c * .7;
            double x = p[0] + Math.Cos(a) * .2, z = p[2] + Math.Sin(a) * .2; return new[] { x, land.Perch(c, (.85 + TerraMath.Hash(c % land.W + 13, c / land.W + 29) * .4) * Grown(c), x, z, -.01, p[1] - .07), z };
        }

        // grFly(r, x, y, z, d, next)
        static void Fly(Rook r, double x, double y, double z, double d, string next)
        {
            r.Fx = r.X; r.Fy = r.Y; r.Fz = r.Z; r.Tx = x; r.Ty = y; r.Tz = z; r.D = d; r.U = 0; r.St = "fly"; r.Next = next;
        }

        // freeGround58(c)
        bool Free(int c) => land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0
                            && land.Rock[c] == 0 && !lands.Hidden(c);

        void SetNest(int c, double v)
        {
            if (!Nests.ContainsKey(c)) NestCells.Add(c);
            Nests[c] = v;
            if (NestCells.Count > NESTS) { Nests.Remove(NestCells[0]); NestCells.RemoveAt(0); }
        }

        // grStart()
        bool Start()
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            const int R = 8;
            var L = new List<int>();
            for (int j = cj - R; j <= cj + R; j++)
                for (int i = ci - R; i <= ci + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Obj[c] == Flora.T_TREE && Grown(c) > .85 && !lands.Hidden(c) && !(Taken != null && Taken(c)) && folk.Mark[c] == 0 && !folk.Reserved.Contains(c) && !land.Cold(c) && !land.Warm(c)) L.Add(c);      // step U999: not in the snow, the sands and the jungle
                }
            if (L.Count == 0) return false;
            var lj = sites.List.FindAll(b => b.T == "lumber" && b.Done);
            var L2 = L.FindAll(c => !lj.Exists(b => Math.Max(Math.Abs(c % land.W - b.I), Math.Abs(c / land.W - b.J)) <= 11));
            if (L2.Count > 0) L = L2;   // away from the woodcutters' felling
            // trees with nests first, then the nearest: a stable sort, as the page's Array.sort
            double cx = CamX(), cz = CamZ();
            var order = new int[L.Count];
            for (int k = 0; k < order.Length; k++) order[k] = k;
            Array.Sort(order, (p, q) =>
            {
                int a = L[p], b = L[q], s = (Nests.ContainsKey(b) ? 1 : 0) - (Nests.ContainsKey(a) ? 1 : 0);
                if (s != 0) return s;
                double d = TerraMath.JsHypot(a % land.W - cx, a / land.W - cz) - TerraMath.JsHypot(b % land.W - cx, b / land.W - cz);
                return d < 0 ? -1 : d > 0 ? 1 : p.CompareTo(q);
            });
            var trees = new List<int>();
            for (int k = 0; k < Math.Min(3, order.Length); k++) trees.Add(L[order[k]]);
            int n = Math.Min(N, Math.Min(trees.Count * 3, 5 + (int)Math.Floor(Rand() * 4)));
            double an = Rand() * 6.28, ox = cx + Math.Sin(an) * 13, oz = cz + Math.Cos(an) * 13;
            Birds.Clear();
            for (int k = 0; k < n; k++)
            {
                int c = trees[k % trees.Count], q = k / trees.Count;
                var s = Seat(c, q);
                var r = new Rook { C = c, Q = q };
                r.X = ox + (Rand() - .5) * 2; r.Y = s[1] + 4 + Rand(); r.Z = oz + (Rand() - .5) * 2; r.Ph = Rand() * 6; r.Wait = k * .35;
                Fly(r, s[0], s[1], s[2], 3.2 + Rand() * .8, "sit");
                r.St = "wait";
                Birds.Add(r);
            }
            St = "on"; Life = 45 + Rand() * 20; Tw = 3; Visits++;
            return true;
        }

        // grOut()
        void Out()
        {
            St = "out";
            double a = Rand() * 6.28;
            foreach (var r in Birds)
            {
                if (r.St == "gone") continue;
                double x = CamX() + Math.Sin(a) * 14 + (Rand() - .5) * 3, y = r.Y + 4, z = CamZ() + Math.Cos(a) * 14 + (Rand() - .5) * 3, d = 3.4 + Rand();
                Fly(r, x, y, z, d, "gone");
                r.Twig = false;
            }
        }

        // cwCaw(x, z): the caw's pitch and the second caw are drawn near the view
        void Caw(double x, double z)
        {
            if (TerraMath.JsHypot(x - CamX(), z - CamZ()) > 14 || CamDist() > 45) return;
            double f = 560 + Rand() * 80; this.Beep(f, .13, .022, "sawtooth", f * .72);
            if (Rand() < .5) this.Beep(f * .95, .12, .018, "sawtooth", f * .7, .2);
        }

        // three.js compose with the Euler (pitch, yaw, 0) in the order YXZ and the scale (sx, sy, sz)
        static void Compose(double[] m, double x, double y, double z, double yaw, double pitch, double sx, double sy, double sz)
        {
            double a = Math.Cos(pitch), b = Math.Sin(pitch), c = Math.Cos(yaw), d = Math.Sin(yaw);
            m[0] = c * sx; m[1] = 0; m[2] = -d * sx; m[3] = 0;
            m[4] = d * b * sy; m[5] = a * sy; m[6] = c * b * sy; m[7] = 0;
            m[8] = a * d * sz; m[9] = -b * sz; m[10] = a * c * sz; m[11] = 0;
            m[12] = x; m[13] = y; m[14] = z; m[15] = 1;
        }

        // updateRooks115(dt, t)
        public void Update(double dt, double t)
        {
            bool ok = Ok();
            int nn = 0;
            foreach (int c in NestCells.ToArray())
            {
                if (land.Obj[c] != Flora.T_TREE) { Nests.Remove(c); NestCells.Remove(c); continue; }
                if (lands.Hidden(c) || nn >= NESTS || Winter != null && Winter()) continue;
                var p = TreeTop(c);
                double s = .75 + .8 * Nests[c];
                double nx = p[0] + .06, ny = p[1] - .03, nz = p[2] - .04; if (Fir(c)) { nx = p[0] + Math.Cos(c * 2.4) * .17; nz = p[2] + Math.Sin(c * 2.4) * .17; ny = land.Perch(c, Large(c), nx, nz, .005, p[1] - .4); }
                Compose(NestM[nn++], nx, ny, nz, c * .9, 0, s, s, s);
            }
            NNest = nn;
            if (St == "off")
            {
                Count = NTwig = 0;
                if (!ok || CamDist() > 45 || (Cool -= dt) > 0) return;
                Cool = Start() ? 80 + Rand() * 50 : 15;
                return;
            }
            if (St == "on")
            {
                Life -= dt;
                if (Life < 0 || !ok) Out();
                else if ((Tw -= dt) <= 0)
                {
                    Tw = 3.5 + Rand() * 3;
                    var S = Birds.FindAll(r => r.St == "sit");
                    if (S.Count > 0)
                    {
                        var r = S[(int)Math.Floor(Rand() * S.Count)];
                        int i0 = r.C % land.W, j0 = r.C / land.W;
                        for (int k = 0; k < 8; k++)
                        {
                            int i = i0 + (int)Math.Floor((Rand() - .5) * 6 + .5), j = j0 + (int)Math.Floor((Rand() - .5) * 6 + .5);
                            if (!land.Inb(i, j)) continue;
                            int c = land.Idx(i, j);
                            if (!Free(c) || sites.WaterAt(c)) continue;
                            double x = i + .3 + Rand() * .4, z = j + .3 + Rand() * .4;
                            Fly(r, x, land.StandY(x, z), z, 1.6, "peck"); Trips++;
                            break;
                        }
                    }
                }
            }
            int n = 0, live = 0, nt = 0;
            foreach (var r in Birds)
            {
                if (r.St == "gone") continue;
                live++;
                if (r.St == "wait")
                {
                    if ((r.Wait -= dt) > 0) continue;
                    r.St = "fly";
                }
                if (r.St == "fly")
                {
                    r.U += dt;
                    double e = Math.Min(1, r.U / r.D), s3 = e * e * (3 - 2 * e), dd = TerraMath.JsHypot(r.Tx - r.Fx, r.Tz - r.Fz);
                    r.X = r.Fx + (r.Tx - r.Fx) * s3; r.Z = r.Fz + (r.Tz - r.Fz) * s3; r.Y = r.Fy + (r.Ty - r.Fy) * s3 + Math.Sin(Math.PI * e) * Math.Min(.8, .1 + dd * .08);
                    if (dd > .01) r.Ry = Math.Atan2(r.Tx - r.Fx, r.Tz - r.Fz);
                    r.P = 0;
                    if (e >= 1)
                    {
                        r.St = r.Next; r.U = 0;
                        if (r.St == "sit" && r.Twig) { r.Twig = false; SetNest(r.C, Math.Min(1, (Nests.TryGetValue(r.C, out double v) ? v : 0) + .2)); }
                        if (r.St == "gone") { live--; continue; }
                    }
                }
                else if (r.St == "sit")
                {
                    if (land.Obj[r.C] != Flora.T_TREE) { Fly(r, r.X + 5, r.Y + 3, r.Z + 5, 3, "gone"); continue; }
                    var s = Seat(r.C, r.Q);
                    r.X = s[0]; r.Y = s[1]; r.Z = s[2]; r.Ry += Math.Sin(t * .6 + r.Ph) * dt * .8;
                    bool caw = Math.Sin(t * 2.3 + r.Ph * 3) > .93;
                    r.P = caw ? -.35 : 0;
                    if (Rand() < dt * .07) Caw(r.X, r.Z);
                }
                else if (r.St == "peck")
                {
                    r.U += dt; r.P = Math.Max(0, Math.Sin(r.U * 9)) * .5;
                    if (r.U > 1.3) { r.Twig = true; var s = Seat(r.C, r.Q); Fly(r, s[0], s[1], s[2], 1.8, "sit"); }
                }
                bool flying = r.St == "fly";
                Compose(BodyM[n], r.X, r.Y, r.Z, r.Ry, flying ? 0 : r.P, 1.6, 1.6, 1.6);
                if (r.Twig) Array.Copy(BodyM[n], TwigM[nt++], 16);
                WingOn[n] = flying;
                if (flying) Compose(WingM[n], r.X, r.Y, r.Z, r.Ry, 0, 1.6 * (.3 + .7 * Math.Abs(Math.Sin(t * 12 + r.Ph))), 1.6, 1.6);
                n++;
            }
            Count = n; NTwig = nt;
            if (St == "on" && !Said && Birds.Exists(r => r.St == "sit") && TerraMath.JsHypot(Birds[0].X - CamX(), Birds[0].Z - CamZ()) < 14)
            {
                Said = true;
                if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f);
            }
            if (St == "out" && live == 0) { St = "off"; Birds.Clear(); Count = NTwig = 0; }
        }
    }
}
