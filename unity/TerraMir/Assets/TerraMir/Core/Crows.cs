// The crows on the farm fields (step U177), the prototype's updateCrow87 in summer by day out of the rain: now and then (45 s
// after the start, then 50 to 100 s after they leave; 15 s on when there is no farm, 20 s when it has no room) five to seven
// crows fly in from about 10 cells away to the finished farm nearest the view's centre (within 22 cells, out of the fog), each
// to its own free cell round it, and peck, hop and caw for 15 to 25 s. A scarecrow (obj 23) within 3 cells of the farm keeps
// them up: they circle over the field for 6 s and leave (the chronicle and a message note it the first time). A resident
// walking by (within a cell of one) startles them off; so do the evening, rain, or the farm going. The first time they land
// near the view, the chronicle notes it, with a message. Looks only. (Their caws are not ported; the draws from Math.random
// for them are kept.)
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Crow
    {
        public string St = "wait";              // wait, fly, ground, circ, gone
        public double D, X, Y, Z, Ry, U, Dur = 4.5, Pk, Hop, P, Ph, Tx, Tz, Ang;
        public double[] F0, F1, H0, H1;         // the flight's start and end; the hop's
    }

    public sealed class Crows : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const int N = 7;                 // CW_N
        public const int SCARECROW = 23;        // the scarecrow decoration's obj
        public const string CHRON = "crow1", SCARED = "crow2";
        public const string LAND_T = "Вороны клюют урожай у фермы: поставьте рядом пугало", SCARED_T = "Пугало отпугнуло ворон: они покружили и улетели";
        public Func<double> Rand;               // Math.random
        public Func<double> Eve;                // eve
        public Func<double> RainK;              // weather.k while it rains, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public bool ReducedMotion;              // reducedMotion: set wings in flight
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // CW
        public string St = "off";               // off, in, ground, circle, out
        public double T = 45, Dir, T2, Fx, Fz, Fy, Gt, Sk;
        public int B = -1;                      // the farm: its place in the buildings' list
        public bool Scare, Said;
        public readonly List<Crow> List = new List<Crow>();
        public int Visits, Scared, Startles;    // cwN, cwScared, cwStartles
        // drawn: x, y, z, turn, pitch (0 in the air), in the air (1) or not, the wings' flap
        public int Shown;
        public readonly double[][] At = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Folk folk;

        public Crows(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 177)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) At[k] = new double[7];
        }

        static double Sq(double v) => v * v;

        // cwOk(): summer (the port's season), by day, not in rain
        bool Ok() => (Eve != null ? Eve() : 0) < .5 && !((RainK != null ? RainK() : 0) > .2);

        // cwFarm(): the finished farm nearest the view's centre within 22
        int Farm()
        {
            int best = -1; double bd = 22;
            for (int k = 0; k < sites.List.Count; k++)
            {
                var b = sites.List[k];
                if (b.T != "farm" || !b.Done || b.Ruin || lands.Hidden(land.Idx(b.I, b.J))) continue;
                double d = Math.Sqrt(Sq(b.I + 1 - CamX()) + Sq(b.J + 1 - CamZ()));
                if (d < bd) { bd = d; best = k; }
            }
            return best;
        }

        // cwCaw(x, z): only near the view, two draws
        void Caw(double x, double z)
        {
            if (Math.Sqrt(Sq(x - CamX()) + Sq(z - CamZ())) > 14 || CamDist() > 45) return;
            double f = 560 + Rand() * 80; this.Beep(f, .13, .022, "sawtooth", f * .72);
            if (Rand() < .5) this.Beep(f * .95, .12, .018, "sawtooth", f * .7, .2);
        }

        static void Fly(Crow c, double x1, double y1, double z1, double dur)
        {
            c.F0 = new[] { c.X, c.Y, c.Z }; c.F1 = new[] { x1, y1, z1 }; c.U = 0; c.Dur = dur;
        }

        // cwLeave(): all off together, the way they came from, more or less
        void Leave()
        {
            St = "out"; double a = Dir + (Rand() - .5);
            for (int k = 0; k < List.Count; k++)
            {
                var c = List[k];
                if (c.St == "wait") { c.St = "gone"; continue; }
                c.St = "fly"; c.D = k * .12;
                Fly(c, c.X + Math.Sin(a) * 11 + (Rand() - .5) * 2, c.Y + 5 + Rand() * 1.5, c.Z + Math.Cos(a) * 11 + (Rand() - .5) * 2, 4.5 + Rand());
            }
        }

        // the flock comes in to farm k, or false and a wait
        void Come(int k)
        {
            var b = sites.List[k];
            var cells = new List<int>();
            for (int j = b.J - 2; j <= b.J + 3; j++)
                for (int i = b.I - 2; i <= b.I + 3; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Bld[c] != 0 || land.Obj[c] != 0 || land.Path[c] != 0 || land.StairCell[c] != 0 || land.BridgeAt[c] != 0 || land.Heights[c] < 2 || lands.Hidden(c)) continue;
                    cells.Add(c);
                }
            if (cells.Count < 3) { T = 20; return; }
            bool sc = false;
            for (int j = b.J - 3; j <= b.J + 4 && !sc; j++)
                for (int i = b.I - 3; i <= b.I + 4; i++)
                    if (land.Inb(i, j) && land.Obj[land.Idx(i, j)] == SCARECROW) { sc = true; break; }
            B = k; Scare = sc; Dir = Rand() * 6.283; Fx = b.I + 1; Fz = b.J + 1; Fy = land.Underfoot(Fx, Fz);
            int n = 5 + (int)Math.Floor(Rand() * 3); double a0 = Dir + Math.PI;
            List.Clear(); Visits++;
            for (int q = 0; q < n; q++)
            {
                int c = cells[(int)Math.Floor(Rand() * cells.Count)], i = c % land.W, j = c / land.W;
                double tx = i + .2 + Rand() * .6, tz = j + .2 + Rand() * .6;
                var o = new Crow { Tx = tx, Tz = tz };
                o.D = q * .35 + Rand() * .3; o.X = Fx + Math.Sin(a0) * 10 + (Rand() - .5) * 3; o.Y = Fy + 5 + Rand() * 2; o.Z = Fz + Math.Cos(a0) * 10 + (Rand() - .5) * 3;
                o.Pk = Rand() * 2; o.Hop = 1 + Rand() * 3; o.Ph = Rand() * 6;
                if (sc) Fly(o, Fx + Math.Sin(q * .9) * 1.3, Fy + 1.6 + (q % 3) * .2, Fz + Math.Cos(q * .9) * 1.3, 4.5);
                else Fly(o, tx, land.Underfoot(tx, tz), tz, 4.5 + Rand() * .8);
                List.Add(o);
            }
            St = "in"; T2 = sc ? 6 : 15 + Rand() * 10;
        }

        // updateCrow87(dt, t)
        public void Update(double dt, double t)
        {
            bool ok = Ok();
            if (St == "off")
            {
                Shown = 0;
                if (!ok || (T -= dt) > 0) return;
                int k = Farm();
                if (k < 0) { T = 15; return; }
                Come(k);
                if (St == "off") return;
            }
            if ((!ok || B < 0 || B >= sites.List.Count || !sites.List[B].Done) && St != "out") Leave();
            if (St == "ground" || St == "circle")
            {
                T2 -= dt;
                if (T2 <= 0)
                {
                    Leave();
                    if (Scare && ChronOnce != null && ChronOnce(SCARED)) Toast?.Invoke(SCARED_T, 3.4f);
                }
            }
            if (St == "ground") Gt += dt;
            if (St == "ground" && Gt > 4 && (Sk -= dt) <= 0)
            {
                Sk = .3; bool hit = false;
                foreach (var f in folk.People)
                {
                    if (f.State != "walk") continue;
                    foreach (var c in List)
                        if (c.St == "ground" && Math.Abs(f.X - c.X) < 1 && Math.Abs(f.Z - c.Z) < 1 && Math.Sqrt(Sq(f.X - c.X) + Sq(f.Z - c.Z)) < 1) { hit = true; break; }
                    if (hit) break;
                }
                if (hit) { Startles++; Caw(Fx, Fz); Leave(); }
            }
            int n = 0, alive = 0;
            for (int k = 0; k < List.Count; k++)
            {
                var c = List[k];
                if (c.St == "gone") continue;
                alive++;
                if (c.St == "wait") { if ((c.D -= dt) <= 0) c.St = "fly"; else continue; }
                if (c.St == "fly")
                {
                    if (c.D > 0) c.D -= dt;
                    else
                    {
                        c.U = Math.Min(1, c.U + dt / c.Dur);
                        double u = c.U; bool outward = St == "out";
                        double e = outward ? u * u : 1 - (1 - u) * (1 - u);
                        c.X = c.F0[0] + (c.F1[0] - c.F0[0]) * u; c.Z = c.F0[2] + (c.F1[2] - c.F0[2]) * u; c.Y = c.F0[1] + (c.F1[1] - c.F0[1]) * e; c.Ry = Math.Atan2(c.F1[0] - c.F0[0], c.F1[2] - c.F0[2]);
                        if (u >= 1)
                        {
                            if (outward) { c.St = "gone"; continue; }
                            if (Scare) { c.St = "circ"; c.Ang = Math.Atan2(c.X - Fx, c.Z - Fz); }
                            else { c.St = "ground"; c.Y = land.Underfoot(c.X, c.Z); if (Rand() < .4) Caw(c.X, c.Z); }
                        }
                    }
                }
                if (c.St == "circ")
                {
                    c.Ang += dt * .9; c.X = Fx + Math.Sin(c.Ang) * 1.3; c.Z = Fz + Math.Cos(c.Ang) * 1.3; c.Ry = c.Ang + Math.PI / 2;
                    if (Rand() < dt * .15) Caw(c.X, c.Z);
                }
                if (c.St == "ground")
                {
                    c.Pk -= dt; c.Hop -= dt; double p = 0, hy = 0;
                    if (c.Pk < 0) { p = .55; if (c.Pk < -.25) c.Pk = .6 + Rand() * 1.6; }
                    if (c.Hop < 0)
                    {
                        double hu = Math.Min(1, -c.Hop / .35);
                        if (c.H0 == null)
                        {
                            double a = Rand() * 6.283, nx = c.X + Math.Sin(a) * .18, nz = c.Z + Math.Cos(a) * .18;
                            int ci = (int)Math.Floor(nx), cj = (int)Math.Floor(nz), cc = land.Inb(ci, cj) ? land.Idx(ci, cj) : -1;
                            c.H0 = new[] { c.X, c.Z };
                            c.H1 = cc >= 0 && land.Bld[cc] == 0 && land.Obj[cc] == 0 && land.Heights[cc] >= 2 ? new[] { nx, nz } : new[] { c.X, c.Z };
                            c.Ry = Math.Atan2(c.H1[0] - c.X, c.H1[1] - c.Z);
                        }
                        c.X = c.H0[0] + (c.H1[0] - c.H0[0]) * hu; c.Z = c.H0[1] + (c.H1[1] - c.H0[1]) * hu; hy = Math.Sin(hu * Math.PI) * .07;
                        if (hu >= 1) { c.Hop = 1.5 + Rand() * 3; c.H0 = null; }
                    }
                    if (Rand() < dt * .08) Caw(c.X, c.Z);
                    c.P += (p - c.P) * Math.Min(1, dt * 14); c.Y = land.Underfoot(c.X, c.Z) + hy;
                }
                bool flying = c.St == "fly" || c.St == "circ";
                var A = At[n++];
                A[0] = c.X; A[1] = c.Y; A[2] = c.Z; A[3] = c.Ry; A[4] = flying ? 0 : c.P; A[5] = flying ? 1 : 0;
                A[6] = flying ? (ReducedMotion ? .3 : Math.Sin(t * 14 + c.Ph) * .7) : 0;
            }
            Shown = n;
            if (St == "in" && alive > 0 && List.TrueForAll(c => c.St != "wait" && c.St != "fly"))
            {
                St = Scare ? "circle" : "ground"; Gt = 0;
                if (Scare) Scared++;
                else if (!Said && Math.Sqrt(Sq(Fx - CamX()) + Sq(Fz - CamZ())) < 16)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(LAND_T, 3.8f);
                }
            }
            if (alive == 0 && St != "in") { St = "off"; T = 50 + Rand() * 50; Shown = 0; }
        }
    }
}
