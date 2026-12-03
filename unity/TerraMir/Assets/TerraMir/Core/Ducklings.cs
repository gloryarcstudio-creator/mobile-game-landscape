// The ducklings (step U171), the prototype's updateDucklings in summer: in the first half of summer (seasonPos() % 1, the
// summer phase, under .5) three ducklings swim in a line behind the first duck while she is on the water, each keeping .26
// (the first) or .2 behind the one ahead and turning after it, bobbing; they grow in and fade out over a second or so, and
// if she is more than 2 away (she came out somewhere else) they line up behind her at once. The first time they are all
// there the chronicle notes them. Looks only: nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class Duckling
    {
        public double X, Z, Rot;
    }

    public sealed class Ducklings
    {
        public const int N = 3;                  // DL_N
        public const string CHRON = "duck1";     // «У уток появились утята»
        public Func<double> Phase;               // seasonPos() % 1 in summer: summerPhase325
        public Func<string, bool> ChronOnce;
        public double K;                         // dlK
        public int Shown;                        // dlMesh.count
        public readonly Duckling[] List = new Duckling[N];   // dls
        public readonly double[][] At = new double[N][];     // this frame's ducklings: where (x, y, z), the turn about y; sized K
        readonly Ducks ducks;

        public Ducklings(Ducks ducks)
        {
            this.ducks = ducks;
            for (int k = 0; k < N; k++) { List[k] = new Duckling(); At[k] = new double[4]; }
        }

        // updateDucklings(dt, t)
        public void Update(double dt, double t)
        {
            var L = ducks.List[0];
            bool on = (Phase != null ? Phase() : 0) < .5 && L.Ok;
            K += ((on ? 1 : 0) - K) * Math.Min(1, dt * .8);
            if (K < .02 || !L.Ok) { Shown = 0; return; }
            if (Math.Sqrt((List[0].X - L.X) * (List[0].X - L.X) + (List[0].Z - L.Z) * (List[0].Z - L.Z)) > 2)
                for (int k = 0; k < N; k++) { var b = List[k]; b.X = L.X - Math.Sin(L.Rot) * .24 * (k + 1); b.Z = L.Z - Math.Cos(L.Rot) * .24 * (k + 1); b.Rot = L.Rot; }
            for (int k = 0; k < N; k++)
            {
                var d = List[k];
                double ax = k > 0 ? List[k - 1].X : L.X, az = k > 0 ? List[k - 1].Z : L.Z, dx = ax - d.X, dz = az - d.Z, dd = Math.Sqrt(dx * dx + dz * dz), gap = k > 0 ? .2 : .26;
                if (dd > gap)
                {
                    double m = Math.Min(dd - gap, .6 * dt * 3);
                    d.X += dx / dd * m; d.Z += dz / dd * m;
                    double da = Math.Atan2(dx, dz) - d.Rot;
                    while (da > Math.PI) da -= 2 * Math.PI;
                    while (da < -Math.PI) da += 2 * Math.PI;
                    d.Rot += da * Math.Min(1, dt * 5);
                }
                var A = At[k];
                A[0] = d.X + TerraMath.Wdx(d.X, d.Z); A[1] = LandShape.WATER + .01 + Math.Sin(t * 3.1 + k * 1.3) * .01; A[2] = d.Z + TerraMath.Wdz(d.X, d.Z); A[3] = d.Rot;
            }
            Shown = N;
            if (K > .9) ChronOnce?.Invoke(CHRON);
        }
    }
}
