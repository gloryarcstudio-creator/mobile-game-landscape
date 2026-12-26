// The dogs at the doghouses (step U164), the prototype's updateDogs: every 2.5 s each doghouse (decoration 38, the first sixty
// in cell order, not the one being moved) gets a dog of its own, six at most, each in its own coat; a dog whose doghouse is
// gone leaves. A dog comes out at its door and grows in; it sits wagging and turning, now and then (every 3..9 s) trots to a
// spot within 2.5 on its own level or, more than half the time, runs to play round a child near it (within 6 on its level)
// for 10..20 s, until the child goes in or away. Late in the evening (past .72) or in heavy rain it goes to its door and lies
// down to sleep, its tail still. The first dog settling in goes into the chronicle, with a message. Looks only: nothing is
// saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Dog
    {
        public int C = -1, K;                    // its doghouse; its place among the dogs (its coat, DOG_COL[k])
        public double X, Z, Y, Tx, Tz, Wait, Rot, Trn, Ph, Grow, Pt, Lie;
        public bool Ok;
        public string St = "home";               // home, play, sleep
        public Kids.Kid Kid;                     // the child it plays with
    }

    public sealed class Dogs
    {
        public const int N = 6, HOUSE = 38;      // DOG_N, the doghouse's decor
        public const string CHRON = "dog1";      // «В поселении завёлся первый пёс»
        public const string SETTLED = "В будке поселился пёс. Днём он бегает по округе и играет с детьми, а вечером спит у будки";
        public static readonly string[] NAMES = { "Дружок", "Шарик", "Жучка", "Полкан", "Тузик", "Бим" };
        public static readonly int[] COL = { 0xc8925a, 0x3b3735, 0xf3efe6, 0x9a8f86, 0xa9784f, 0xe0c08a };
        public readonly List<Dog> List = new List<Dog>();
        public Func<double> Rand;                // Math.random
        public Func<double> Eve;                 // eve
        public Func<double> RainK;               // weather.k while it rains, else 0
        public Func<int, bool> Busy;             // the cell is being dug (op.cells)
        public Func<int> Lifted;                 // the decoration being moved (dragD.c), -1 when none
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public double DogT;                      // dogT
        public int Shown;                        // dogMesh.count
        // this frame's dogs in draw order: where (x, y, z), the turn about y, the size (x and z, then y as it lies down), the tail's
        // turn about x and about y; and each one's coat (its place among the dogs)
        public readonly double[][] At = new double[N][];
        public readonly int[] Col = new int[N];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Kids kids;
        readonly List<int> cells = new List<int>();

        public Dogs(LandShape land, Lands lands, Folk folk, Kids kids, int seed = 164)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.kids = kids;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { List.Add(new Dog { K = k, Ph = k * 2.3 }); At[k] = new double[8]; }
        }

        int Lift() => Lifted != null ? Lifted() : -1;

        // dogCells: the doghouses in cell order (refreshObjects keeps the first 60, not the one being moved)
        public List<int> Cells()
        {
            cells.Clear();
            int lifted = Lift();
            for (int c = 0; c < land.N && cells.Count < 60; c++) if (land.Obj[c] == HOUSE && c != lifted) cells.Add(c);
            return cells;
        }

        // dogLand(c, d): ground the dog may run on, on its doghouse's level (decC, the seasonal piece by the hall, is not ported)
        public bool Land(int c, Dog d)
        {
            int k = land.Obj[c];
            return land.Heights[c] >= 2 && land.Heights[c] == land.Heights[d.C] && land.Bld[c] == 0 && !lands.Hidden(c) && land.BridgeAt[c] == 0
                   && land.StairCell[c] == 0 && (k == 0 || k == 10) && !(Busy != null && Busy(c));
        }

        // dogDoor(d): in front of its doghouse
        public void Door(Dog d, out double x, out double z)
        {
            double r = folk.DecRot(d.C);
            x = d.C % land.W + .5 + Math.Sin(r) * .42; z = d.C / land.W + .5 + Math.Cos(r) * .42;
        }

        // dogSpot(d): somewhere within 2.5 of its doghouse it may run to
        bool Spot(Dog d, out double x, out double z)
        {
            int i0 = d.C % land.W, j0 = d.C / land.W;
            int tries = land.Tries(12); for (int n = 0; n < tries; n++)
            {
                x = i0 + .5 + (Rand() - .5) * 5; z = j0 + .5 + (Rand() - .5) * 5;
                if (!land.Inb((int)Math.Floor(x), (int)Math.Floor(z))) continue; if (n < tries - Kerbs.LAST && land.Planted(Guide.CellAt(land, x, z))) continue;
                if (Land(Guide.CellAt(land, x, z), d)) return true;
            }
            x = z = 0; return false;
        }

        static void TurnTo(Dog h, double dx, double dz, double k)
        {
            double da = Math.Atan2(dx, dz) - h.Rot;
            while (da > Math.PI) da -= 2 * Math.PI;
            while (da < -Math.PI) da += 2 * Math.PI;
            h.Rot += da * Math.Min(1, k);
        }

        static double Hyp(double x, double z) => Math.Sqrt(x * x + z * z);

        // updateDogs(dt, t)
        public void Update(double dt, double t)
        {
            if ((DogT -= dt) <= 0)
            {
                DogT = 2.5;
                foreach (var d in List) if (d.C >= 0 && land.Obj[d.C] != HOUSE) { d.C = -1; d.Ok = false; d.Kid = null; }
                foreach (int c in Cells())
                {
                    if (List.Exists(o => o.C == c)) continue;
                    var d = List.Find(o => o.C < 0);
                    if (d == null) break;
                    d.C = c; d.Ok = false;
                }
                if (List.Exists(o => o.C >= 0 && o.Ok) && ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SETTLED, 5.6f);
            }
            bool sleepy = (Eve != null ? Eve() : 0) > .72 || (RainK != null ? RainK() : 0) > .5;
            int n = 0;
            foreach (var d in List)
            {
                if (d.C < 0 || lands.Hidden(d.C)) continue;
                double px, pz;
                if (!d.Ok)
                {
                    Door(d, out px, out pz);
                    d.X = d.Tx = px; d.Z = d.Tz = pz; d.Ok = true; d.Grow = 0; d.St = "home"; d.Kid = null; d.Wait = 1 + Rand() * 3; d.Rot = folk.DecRot(d.C);
                }
                double speed = .8, bob = 0, wag = .4, lie = 0;
                if (sleepy && d.St != "sleep") { d.St = "sleep"; d.Kid = null; Door(d, out px, out pz); d.Tx = px; d.Tz = pz; }
                else if (!sleepy && d.St == "sleep") { d.St = "home"; d.Wait = 1 + Rand() * 2; }
                if (d.St == "play")
                {
                    var h = d.Kid; d.Pt -= dt;
                    if (h == null || h.B == null || !h.Ok || h.Grow < .5 || h.St == "in" || d.Pt <= 0 || Hyp(h.X - d.X, h.Z - d.Z) > 7)
                    {
                        d.St = "home"; d.Kid = null; d.Wait = 1 + Rand() * 2;
                        if (Spot(d, out px, out pz)) { d.Tx = px; d.Tz = pz; }
                    }
                    else { double a = t * 1.6 + d.Ph; d.Tx = h.X + Math.Sin(a) * .42; d.Tz = h.Z + Math.Cos(a) * .42; speed = 1.9; wag = 1; }
                }
                double dx = d.Tx - d.X, dz = d.Tz - d.Z, dist = Hyp(dx, dz);
                bool walk = dist >= .04;
                if (walk)
                {
                    double sp = Math.Min(dist, speed * dt), nx = d.X + dx / dist * sp, nz = d.Z + dz / dist * sp;
                    int nc = land.Inb((int)Math.Floor(nx), (int)Math.Floor(nz)) ? Guide.CellAt(land, nx, nz) : -1, cur = Guide.CellAt(land, d.X, d.Z);
                    if (nc >= 0 && (nc == cur || nc == d.C || Land(nc, d)))
                    {
                        d.X = nx; d.Z = nz; TurnTo(d, dx, dz, dt * 8);
                        bob = Math.Abs(Math.Sin(t * (speed > 1 ? 14 : 10) + d.Ph)) * (speed > 1 ? .03 : .012);
                    }
                    else
                    {
                        d.Tx = d.X; d.Tz = d.Z;
                        if (d.St == "play") { d.St = "home"; d.Kid = null; d.Wait = 2; }
                    }
                }
                else if (d.St == "sleep")
                {
                    lie = 1; wag = 0;
                    double r = folk.DecRot(d.C);
                    TurnTo(d, Math.Sin(r), Math.Cos(r), dt * 3);
                }
                else if (d.St == "home")
                {
                    if ((d.Wait -= dt) <= 0)
                    {
                        d.Wait = 3 + Rand() * 6;
                        Kids.Kid kid = null;
                        if (Rand() < .55)
                            kid = kids.List.Find(h => h.B != null && h.Ok && h.Grow > .5 && (h.St == "play" || h.St == "home") && Hyp(h.X - d.X, h.Z - d.Z) < 6
                                                      && land.Heights[Guide.CellAt(land, h.X, h.Z)] == land.Heights[d.C] && !List.Exists(o => o != d && o.Kid == h));
                        if (kid != null) { d.St = "play"; d.Kid = kid; d.Pt = 10 + Rand() * 10; }
                        else if (Rand() < .7 && Spot(d, out px, out pz)) { d.Tx = px; d.Tz = pz; }
                        else d.Trn = (Rand() - .5) * 2;
                    }
                    if (d.Trn != 0)
                    {
                        double st = Math.Sign(d.Trn) * Math.Min(Math.Abs(d.Trn), dt * 1.8);
                        d.Rot += st; d.Trn -= st;
                    }
                }
                if (d.St == "play" && !walk) bob = Math.Abs(Math.Sin(t * 9 + d.Ph)) * .05;
                d.Lie += (lie - d.Lie) * Math.Min(1, dt * 3); d.Grow = Math.Min(1, d.Grow + dt * 1.5);
                double gy = land.Tread(d.X, d.Z), g = Math.Max(.01, d.Grow) * .85; d.Y = gy;
                var A = At[n]; Col[n] = d.K; n++;
                A[0] = d.X + TerraMath.Wdx(d.X, d.Z); A[1] = gy + bob - d.Lie * .03; A[2] = d.Z + TerraMath.Wdz(d.X, d.Z); A[3] = d.Rot;
                A[4] = g; A[5] = g * (1 - .25 * d.Lie);
                A[6] = .8 - d.Lie * .7; A[7] = Math.Sin(t * (wag > .5 ? 18 : 8) + d.Ph) * (.2 + .35 * wag) * (1 - d.Lie);
            }
            Shown = n;
        }
    }
}
