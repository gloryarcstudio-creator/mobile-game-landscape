// The pottery wheel and the spinning wheel (step U54), the prototype's potFolk, updatePottery, spinFolk and updateSpin
// without their sound. At the pottery wheel a resident sits on the stool (one at a time, 14..22 s) and bends over the
// turning disc; the clay rises into a jug over 30 s of work, kept from one visit to the next, and each finished jug goes
// on the shelf (four at most, glazed in turn). The first jug is told once (chronOnce pot1), and half the time near the
// camera. At the spinning wheel (one at a time, 18..28 s; the rain comes with the weather) the wheel speeds up while
// someone spins and slows down after; a skein of yarn grows on the spindle in 16 s and, left alone, shrinks away in
// 90 s. The first skein is told once (chronOnce spin1), and now and then near the camera. The places are in Core/Folk.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Crafts
    {
        public const string POT_TOAST = "Гончар вылепил новый кувшин и поставил на полку", SPIN_TOAST = "На прялке спряли моток пряжи";
        public static readonly int[] GLAZE = { 0xb5653a, 0x6f8fb0, 0xd9b07a, 0x7aa06a, 0xa8553a, 0xe0d6c2 };   // POT_GLAZE
        public static readonly int[] YARN = { 0xf0ece0, 0xb8a898, 0xd8a0a8, 0xa8b8d8 };                       // YARN_COL
        public static readonly double[][] POT_SLOT = { new[] { .33, .21, -.02 }, new[] { .33, .21, .15 }, new[] { .33, .41, -.02 }, new[] { .33, .41, .15 } };

        public sealed class Pot { public double P; public int N, K; }     // potS: the jug's progress, jugs on the shelf, jugs made
        public sealed class Wheel { public double A, V, Yarn; }           // spinS: the wheel's turn and speed, the skein

        public readonly Dictionary<int, Pot> PotS = new Dictionary<int, Pot>();
        public readonly Dictionary<int, Wheel> SpinS = new Dictionary<int, Wheel>();
        public int PotN, SpinN;                          // jugs made, skeins spun
        public Func<int, bool> NearCam;                  // nearCam(c)
        public event Action<string, float> Toast;
        readonly Folk folk; readonly Lands lands; readonly Random rnd;

        public Crafts(Folk folk, Lands lands, int seed = 13)
        {
            this.folk = folk; this.lands = lands; rnd = new Random(seed);
            folk.PotSat = PotSat; folk.PotFolk = PotFolk; folk.SpinSat = SpinSat; folk.SpinFolk = SpinFolk;
        }

        bool Near(int c) => NearCam != null && NearCam(c);

        // ---------- the pottery wheel ----------

        void PotSat(int c) { if (!PotS.ContainsKey(c)) PotS[c] = new Pot(); }

        // potFolk(f): bent over the wheel, rocking a little; a jug every 30 s of work
        public Pottery Lesson;      // step U1234: at this wheel the player shapes a pot; null: nowhere
        public bool Lent(int c) => Lesson != null && Lesson.On && Lesson.C == c;
        public void PotFolk(Folk.Person f, double dt, double t)
        {
            if (Lent(f.RestC)) { f.RotX = .13 + Math.Sin(t * 1.6 + f.Ph) * .02; return; }
            if (!PotS.TryGetValue(f.RestC, out var q)) return;
            f.RotX = .15 + Math.Sin(t * 1.6 + f.Ph) * .04; q.P += dt / 30;
            if (q.P >= 1)
            {
                q.P = 0; q.N = Math.Min(4, q.N + 1); q.K++; PotN++;
                if (folk.ChronOnce("pot1") || Near(f.RestC) && rnd.NextDouble() < .5) Toast?.Invoke(POT_TOAST, 3.2f);
            }
        }

        public bool PotBusy(int c) => Lent(c) || folk.People.Exists(f => f.Rest && f.Potter && f.RestC == c);

        // updatePottery: the disc turns (7 a second) while someone works at it
        public static double DiscTurn(bool busy, double t) => busy ? t * 7 : 0;
        // the clay on the disc: from a quarter of the jug's height to all of it, a little ahead of the work
        public static double ClayG(double p) => .25 + .75 * Math.Min(1, p * 1.15);
        // the glaze of the k-th jug on the shelf (an index into GLAZE)
        public static int GlazeOf(Pot q, int k, int c) => (k + q.K + c) % GLAZE.Length;

        // ---------- the spinning wheel ----------

        // sit(f) at the spinning wheel: a new skein each time
        void SpinSat(int c)
        {
            if (!SpinS.TryGetValue(c, out var S)) { S = new Wheel(); SpinS[c] = S; }
            S.Yarn = 0;
        }

        // spinFolk(f): the skein grows in 16 s; the first one told when the resident gets up
        public void SpinFolk(Folk.Person f, double dt, double t)
        {
            int c = f.RestC;
            if (!SpinS.TryGetValue(c, out var S)) { f.Wait = Math.Min(f.Wait, .2); return; }
            S.Yarn = Math.Min(1, S.Yarn + dt / 16); f.RotX = .08 + Math.Sin(t * 3 + f.Ph) * .02;
            if (f.Wait < 1.2 && !f.YarnDone)
            {
                f.YarnDone = true; SpinN++;
                if (folk.ChronOnce("spin1") || Near(c) && rnd.NextDouble() < .3) Toast?.Invoke(SPIN_TOAST, 3.2f);
            }
        }

        public bool SpinBusy(int c) => folk.People.Exists(f => f.Rest && f.Spin && f.RestC == c);

        // updateSpin: each wheel not under the clouds eases to 4.2 a second while someone spins (1.5 a second) and to rest
        // after (.6 a second); a skein left alone shrinks away in 90 s
        public void UpdateSpin(double dt)
        {
            foreach (int c in folk.CellsOf(Folk.T_SPIN))
            {
                if (lands.Hidden(c)) continue;
                if (!SpinS.TryGetValue(c, out var S)) { S = new Wheel(); SpinS[c] = S; }
                bool busy = SpinBusy(c);
                S.V += ((busy ? 4.2 : 0) - S.V) * Math.Min(1, dt * (busy ? 1.5 : .6)); S.A += S.V * dt;
                if (!busy && S.Yarn > 0) S.Yarn = Math.Max(0, S.Yarn - dt / 90);
            }
        }

        // the skein's size, and its colour by the cell (an index into YARN)
        public static double YarnK(double yarn) => .4 + .6 * yarn;
        public static int YarnOf(int i, int j) => (int)(TerraMath.Hash(i, j) * 4) % 4;
    }
}
