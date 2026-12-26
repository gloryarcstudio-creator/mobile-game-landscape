// Jackdaws on a chimney (step U539), the prototype's updateJackdaw241 (GAL, galOk, galPick): in winter (no seasons in the game: any
// time), before late evening (eve under .7), not in a storm over .3, the camera within 40, two or three jackdaws come to the chimney
// of a finished house (not a stilt house) or the bakery near the view and on screen, one of the three nearest (the bakery only half
// the time). They fly in (2 s and more on an arc from 2.5 away), sit on the rim facing out, puffed, now and then one hops along the
// rim to a free place (.9 from the others), every 8 to 14 s one flies a loop round the chimney and lands back; «чак-чак» calls.
// After 70 to 100 s they all fly off and the chimney is free; the next ones 120 to 200 s later, 15 s when there is no chimney.
// The first time they sit near the view goes into the chronicle, with a message. Looks only: the calls are not ported (their random
// draws are), nothing is saved. Bodies and open wings are given as three.js matrices (16 numbers, column by column, prototype
// coordinates).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Jackdaw
    {
        public string St = "in";
        public double A, T, Dur, Fx, Fy, Fz, Hop, A0, A1, Ph, X, Y, Z, Ry, La, Sx, Sy, Sz;
        public int Dir;
    }

    public sealed class Jackdaws : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const double SC = 1.25;               // GAL_SC
        public const int N = 3;
        public const string CHRON = "jackdaw1";      // «Зимой галки впервые грелись на печной трубе»
        public const string SAY = "Галки греются на тёплой трубе";
        public Func<double> Rand;                    // Math.random
        public Func<bool> Season;                    // winter (null: yes)
        public Func<double> Eve, StormK;             // eve; weather.k in a storm, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double, double, double, double[]> Project;   // a point to the screen
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // GAL
        public string St = "off";
        public double Cool = 60, Cx, Cy, Cz, Hw = .075, Life, Ct;
        public int K = -1, Visits, Calls;
        public bool Said;
        public readonly List<Jackdaw> Birds = new List<Jackdaw>();
        // drawn: NB bodies (BodyM), NW open wing pairs (LeftM, RightM)
        public int NB, NW;
        public readonly double[][] BodyM = new double[N][], LeftM = new double[N][], RightM = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Chimneys chim;

        public Jackdaws(LandShape land, Lands lands, Construction sites, Chimneys chim, int seed = 241)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.chim = chim;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { BodyM[k] = new double[16]; LeftM[k] = new double[16]; RightM[k] = new double[16]; }
        }

        static double Hyp(double a, double b) => TerraMath.JsHypot(a, b);
        static double Sstep(double a, double b, double v) { double k = Math.Max(0, Math.Min(1, (v - a) / (b - a))); return k * k * (3 - 2 * k); }
        bool NearCam(int c) => Hyp(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        // galOk()
        public bool Ok() => (Season == null || Season()) && (Eve != null ? Eve() : 0) < .7 && !((StormK != null ? StormK() : 0) > .3) && CamDist() < 40;

        // hkAxis(b) for a house, b.t for the rest
        static string Key(Building b) => b.T == "house" ? (b.Style == "stilt" ? "" : Evening.Key(b)) : b.T;

        // GAL_HW[key] || .075
        static double HalfWidth(string key) => key.StartsWith("h_") ? .105 : key == "bakery" ? .08 : .075;

        sealed class Pick { public int K; public double X, Y, Z, Hw, D; }

        // galPick(any)
        Pick PickOne(bool any)
        {
            var L = new List<Pick>();
            for (int k = 0; k < sites.List.Count; k++)
            {
                var b = sites.List[k];
                if (!b.Done || b.Ruin) continue;
                string key = Key(b); var O = chim != null && key != "" ? chim.Offset(b) : null;
                if (O == null || key == "bakery" && !any && Rand() < .5) continue;
                int c = land.Idx(b.I, b.J);
                if (lands.Hidden(c) || !any && !NearCam(c)) continue;
                var m = Evening.Origin(land, b, out double _);
                double x = m[0] + O[0], y = m[1] + O[1], z = m[2] + O[2];
                if (Project != null)
                {
                    var v = Project(x, y, z);
                    if (v[2] >= 1 || Math.Abs(v[0]) > .75 || Math.Abs(v[1]) > .7) continue;
                }
                L.Add(new Pick { K = k, X = x, Y = y - .03, Z = z, Hw = HalfWidth(key), D = Hyp(x - CamX(), z - CamZ()) });
            }
            if (L.Count == 0) return null;
            var idx = new int[L.Count];
            for (int i = 0; i < idx.Length; i++) idx[i] = i;
            Array.Sort(idx, (p, q) => L[p].D != L[q].D ? L[p].D.CompareTo(L[q].D) : p.CompareTo(q));   // a stable sort, as JS's
            return L[idx[(int)Math.Floor(Rand() * Math.Min(3, L.Count))]];
        }

        // galFree(B, a)
        bool Free(Jackdaw B, double a)
        {
            foreach (var o in Birds)
                if (o != B && (o.St != "fly" || land.ArtRevision >= 455) && !(Math.Abs(Math.Atan2(Math.Sin(o.A - a), Math.Cos(o.A - a))) > (land.ArtRevision >= 455 ? 1.8 : .9))) return false;   // step U889: nobody takes the seat of one that is only on a round flight
            return true;
        }

        // galStart(any)
        public bool Start(bool any)
        {
            var C = PickOne(any);
            if (C == null) return false;
            St = "on"; K = C.K; Cx = C.X; Cy = C.Y; Cz = C.Z; Hw = C.Hw; Life = 70 + Rand() * 30; Birds.Clear(); Ct = 7; Visits++;
            int n = 2 + (Rand() < .5 ? 1 : 0); double a0 = Rand() * 6.283;
            for (int q = 0; q < n; q++)
            {
                double a = a0 + q * 2.094 + (Rand() - .5) * .3, fa = Rand() * 6.283;
                var B = new Jackdaw { A = a, St = "in", T = 0, Dur = 2 + q * .5, Fx = C.X + Math.Cos(fa) * 2.5, Fy = C.Y + 1, Fz = C.Z + Math.Sin(fa) * 2.5, A0 = a, A1 = a };
                B.Hop = 3 + Rand() * 3; B.Ph = Rand() * 6.283;
                Birds.Add(B);
            }
            return true;
        }

        // galCall(): the call's two random pitches are drawn when it is heard
        void Call()
        {
            Calls++;
            if (Hyp(Cx - CamX(), Cz - CamZ()) < 12 && CamDist() < 36) { this.Beep(880 + Rand() * 80, .05, .004, "square", 700); this.Beep(960 + Rand() * 80, .05, .004, "square", 760, .13); }
        }

        // where one that sits there looks: out over the roofs; step U889: along the chimney's edge, or their tails lie in each other over the flue
        double Seated(double a) => land.ArtRevision >= 455 ? Math.Atan2(-Math.Sin(a), Math.Cos(a)) : Math.Atan2(Math.Cos(a), Math.Sin(a));

        double[] Seat(double a)
        {
            double r = Hw / Math.Max(Math.Abs(Math.Cos(a)), Math.Abs(Math.Sin(a)));
            return new[] { Cx + Math.Cos(a) * r, Cy, Cz + Math.Sin(a) * r };
        }

        // position, rotation (0, ry, rz) in YXZ order, scale (sx, sy, sz)
        static void Compose(double[] m, double x, double y, double z, double ry, double rz, double sx, double sy, double sz)
        {
            double c = Math.Cos(ry), d = Math.Sin(ry), e = Math.Cos(rz), f = Math.Sin(rz);
            m[0] = c * e * sx; m[1] = f * sx; m[2] = -d * e * sx; m[3] = 0;
            m[4] = -c * f * sy; m[5] = e * sy; m[6] = d * f * sy; m[7] = 0;
            m[8] = d * sz; m[9] = 0; m[10] = c * sz; m[11] = 0;
            m[12] = x; m[13] = y; m[14] = z; m[15] = 1;
        }

        // updateJackdaw241(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                NB = NW = 0;
                if (!Ok() || (Cool -= dt) > 0) return;
                Cool = Start(false) ? 120 + Rand() * 80 : 15;
                return;
            }
            var b = K >= 0 && K < sites.List.Count ? sites.List[K] : null;
            if (b == null || !b.Done || b.Ruin || lands.Hidden(land.Idx(b.I, b.J))) { St = "off"; NB = NW = 0; return; }
            Life -= dt;
            if (St == "on" && (Life <= 0 || !Ok()))
            {
                St = "out";
                foreach (var B in Birds)
                {
                    double fa = Rand() * 6.283;
                    B.St = "out"; B.T = 0; B.Dur = 2; B.Sx = B.X; B.Sy = B.Y; B.Sz = B.Z; B.Fx = Cx + Math.Cos(fa) * 4; B.Fy = Cy + 1.6; B.Fz = Cz + Math.Sin(fa) * 4;
                }
                Call();
            }
            if (St == "on" && (Ct -= dt) <= 0)
            {
                Ct = 8 + Rand() * 6;
                var S = Birds.FindAll(o => o.St == "sit");
                if (S.Count > 1)
                {
                    var B = S[(int)Math.Floor(Rand() * S.Count)];
                    B.St = "fly"; B.T = 0; B.Dur = 4.5; B.La = B.A; B.Dir = Rand() < .5 ? 1 : -1;
                    Call();
                }
            }
            double R = Hw; int n = 0, w = 0; bool outAll = true;
            foreach (var B in Birds)
            {
                B.T += dt;
                double x, y, z, ry, puff = 1.08 + .04 * Math.Sin(t * 1.3 + B.Ph), tilt = 0; bool fl = false;
                if (B.St == "in")
                {
                    double k = Math.Min(1, B.T / B.Dur), e = Sstep(0, 1, k); var S = Seat(B.A);
                    x = B.Fx + (S[0] - B.Fx) * e; y = B.Fy + (S[1] - B.Fy) * e + Math.Sin(Math.PI * k) * .3; z = B.Fz + (S[2] - B.Fz) * e; ry = Math.Atan2(S[0] - B.Fx, S[2] - B.Fz);
                    fl = k < .9; puff = 1;
                    if (k >= 1) { B.St = "sit"; B.T = 0; if (Rand() < .5) Call(); }
                }
                else if (B.St == "sit")
                {
                    var S = Seat(B.A); x = S[0]; y = S[1]; z = S[2]; ry = Seated(B.A) + Math.Sin(t * .7 + B.Ph) * (land.ArtRevision >= 455 ? .2 : .5);
                    if ((B.Hop -= dt) <= 0)
                    {
                        B.Hop = 3 + Rand() * 3;
                        double sg = Rand() < .5 ? 1 : -1, na = B.A + sg * (.8 + Rand() * .8);
                        if (Free(B, na)) { B.St = "hop"; B.T = 0; B.A0 = B.A; B.A1 = na; if (Rand() < .4) Call(); }
                    }
                }
                else if (B.St == "hop")
                {
                    double k = Math.Min(1, B.T / .4), a = B.A0 + (B.A1 - B.A0) * k; var S = Seat(a);
                    x = S[0]; y = S[1] + Math.Sin(Math.PI * k) * .05; z = S[2]; ry = Seated(a);
                    if (k >= 1) { B.St = "sit"; B.A = B.A1; }
                }
                else if (B.St == "fly")
                {
                    double k = Math.Min(1, B.T / B.Dur), ang = B.La + B.Dir * k * 6.283, r = Math.Sin(Math.PI * k) * 1 + R;
                    x = Cx + Math.Cos(ang) * r; z = Cz + Math.Sin(ang) * r; y = Cy + Math.Sin(Math.PI * k) * .5;
                    ry = Math.Atan2(-Math.Sin(ang) * B.Dir, Math.Cos(ang) * B.Dir); fl = true; puff = 1; tilt = -.25 * B.Dir * Math.Sin(Math.PI * k);
                    if (k >= 1) { B.St = "sit"; B.A = B.La; B.Hop = 3 + Rand() * 3; }
                }
                else
                {
                    double k = Math.Min(1, B.T / B.Dur), e = k * k;
                    x = B.Sx + (B.Fx - B.Sx) * e; y = B.Sy + (B.Fy - B.Sy) * e; z = B.Sz + (B.Fz - B.Sz) * e; ry = Math.Atan2(B.Fx - B.Sx, B.Fz - B.Sz); fl = true; puff = 1;
                    if (k < 1) outAll = false; else continue;
                }
                if (B.St != "out") outAll = false;
                B.X = x; B.Y = y; B.Z = z; B.Ry = ry;
                Compose(BodyM[n++], x, y, z, ry, tilt, SC * puff, SC * puff, SC);
                if (fl)
                {
                    double f = Math.Sin(t * 22 + B.Ph) * .7;
                    Compose(LeftM[w], x, y + .05 * SC, z, ry, tilt + f, SC, SC, SC);
                    Compose(RightM[w++], x, y + .05 * SC, z, ry, tilt - f, SC, SC, SC);
                }
            }
            NB = n; NW = w;
            if (St == "out" && outAll) { St = "off"; NB = NW = 0; return; }
            if (!Said && St == "on" && Birds.Exists(o => o.St == "sit") && NearCam(land.Idx(b.I, b.J)) && CamDist() < 36)
            {
                Said = true;
                if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f);
            }
        }
    }
}
