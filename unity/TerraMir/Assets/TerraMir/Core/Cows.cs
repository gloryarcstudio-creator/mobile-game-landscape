// The cows at the farms (step U180), the prototype's updateCow106: a cow at each of the first four finished farms (looked for
// every 2 s, in the buildings' order), grazing with the sheep on the farm's meadow (sheepSpot/sheepLand: free level ground in
// the 6 × 6 cells round the farm). It stands, its head down while the slow wave is up, and now and then ambles (.22 a second)
// to a spot within 2. Every 25 to 60 s it moos (not in the evening, and only within 15 of the view): it stops, raises its
// head for 1.6 s, and the first time it is heard the chronicle notes it, with a message. Its tail swishes. The milking
// (v122) is step U595, the calves (v219) step U417; the mooing sound is not ported. Mood only: not saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Cow
    {
        public Building B;
        public double X, Z, Tx, Tz, Wait, Rot, Ph, Tl, Moo, Next;   // tl: the head's tilt (rotation.x); moo: seconds of mooing left
        public bool Ok;
        public int Milk;                      // h.milk (step U595): 1 it walks to be milked, 2 it stands there
    }

    public sealed class Cows : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const int N = 4;               // COW_N
        public const string CHRON = "cow1";
        public const string MOO_T = "Му-у! У фермы пасётся корова";
        public readonly List<Cow> List = new List<Cow>();
        public Func<double> Rand;             // Math.random
        public Func<double> Eve;              // eve
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public bool ReducedMotion;            // reducedMotion: the tail hangs still
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public double CowT;                   // cowT: seconds to the next look for farms
        public int Moos;                      // cowMoos
        // drawn: x, y, z, turn, head tilt, the tail's swish
        public const double BODY = .3;        // step U1133: how far it reaches from its middle (Grazing)
        public int Shown; public readonly Cow[] Shows = new Cow[N];      // step U1182: whose place At holds
        public readonly double[][] At = { new double[6], new double[6], new double[6], new double[6] };
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Flock flock;

        public Cows(LandShape land, Lands lands, Construction sites, Flock flock, int seed = 180)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.flock = flock;
            var r = new Random(seed); Rand = r.NextDouble;
            Init();
        }

        // the cows as the page makes them: turned k × 1.9, phase k × 2.7, the first moo 20 + 9k to 40 + 9k s off
        public void Init()
        {
            List.Clear();
            for (int k = 0; k < N; k++) List.Add(new Cow { Rot = k * 1.9, Ph = k * 2.7, Next = 20 + k * 9 + Rand() * 20 });
            CowT = 0; Moos = 0;
        }

        // sheepSpot(b) with the cows' draws
        bool Spot(Building b, out double px, out double pz)
        {
            if (flock.Meadow != null) return flock.Meadow.Spot(b, Rand, .25, out px, out pz, BODY); int tries = land.Tries(12); for (int n = 0; n < tries; n++)
            {
                double x = b.I - 2 + Rand() * 6, z = b.J - 2 + Rand() * 6;
                int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
                if (!land.Inb(i, j) || !flock.Land(land.Idx(i, j), b)) continue; if (n < tries - Kerbs.LAST && land.Planted(land.Idx(i, j))) continue;
                px = TerraMath.Clamp(x, i + .2, i + .8); pz = TerraMath.Clamp(z, j + .2, j + .8);
                return true;
            }
            px = pz = 0;
            return false;
        }

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);

        static void TurnTo(Cow h, double dx, double dz, double k)
        {
            double da = Math.Atan2(dx, dz) - h.Rot;
            while (da > Math.PI) da -= 2 * Math.PI;
            while (da < -Math.PI) da += 2 * Math.PI;
            h.Rot += da * Math.Min(1, k);
        }

        // cowMoo(h)
        void Low(Cow h)
        {
            h.Moo = 1.6; Moos++;
            if (!(TerraMath.JsHypot(h.X - CamX(), h.Z - CamZ()) < 15 && CamDist() < 45)) return;
            this.Beep(150, .3, .013, "sawtooth", 180); this.Beep(180, 1.05, .015, "sawtooth", 118, .26); this.Beep(90, 1.2, .012, "triangle", 62, .2);
            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(MOO_T, 3f);
        }

        // updateCow106(dt, t)
        public void Update(double dt, double t)
        {
            if ((CowT -= dt) <= 0)
            {
                CowT = 2;
                var farms = sites.List.FindAll(b => b.T == "farm" && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J)));
                for (int k = 0; k < N; k++)
                {
                    var b = k < farms.Count ? farms[k] : null;
                    if (List[k].B != b) { List[k].B = b; List[k].Ok = false; }
                }
            }
            int n = 0;
            foreach (var h in List)
            {
                if (h.B == null) continue;
                if (!h.Ok || !flock.Land(CellAt(h.X, h.Z), h.B))
                {
                    if (!Spot(h.B, out double px, out double pz)) { h.Ok = false; continue; }
                    h.X = h.Tx = px; h.Z = h.Tz = pz; h.Ok = true; h.Wait = Rand() * 5;
                }
                double dx = h.Tx - h.X, dz = h.Tz - h.Z, d = TerraMath.JsHypot(dx, dz), graze = 0, bob = 0;
                if (h.Moo > 0 || h.Milk == 2) { if (h.Moo > 0) h.Moo -= dt; h.Tx = h.X; h.Tz = h.Z; }
                else if (d < .03)
                {
                    if (h.Milk != 0) h.Milk = 2;
                    else if ((h.Wait -= dt) <= 0)
                    {
                        double qx, qz; if (flock.Meadow != null ? flock.Meadow.Next(h.B, Rand, .25, h.X, h.Z, 2, out qx, out qz, BODY) : Spot(h.B, out qx, out qz) && TerraMath.JsHypot(qx - h.X, qz - h.Z) < 2
                            && flock.Land(CellAt((h.X + qx) / 2, (h.Z + qz) / 2), h.B)) { h.Tx = qx; h.Tz = qz; }
                        h.Wait = 5 + Rand() * 8;
                    }
                    else graze = Math.Sin(t * .45 + h.Ph) > -.3 ? 1 : 0;
                }
                else
                {
                    double sp = Math.Min(d, .22 * dt);
                    h.X += dx / d * sp; h.Z += dz / d * sp; TurnTo(h, dx, dz, dt * 2);
                    bob = Math.Abs(Math.Sin(t * 6 + h.Ph)) * .01;
                }
                if ((h.Next -= dt) <= 0)
                {
                    h.Next = 25 + Rand() * 35;
                    if ((Eve != null ? Eve() : 0) < .75 && h.Milk != 1 && TerraMath.JsHypot(h.X - CamX(), h.Z - CamZ()) < 15) Low(h);
                }
                h.Tl += ((h.Moo > 0 ? -.16 : graze * .14) - h.Tl) * Math.Min(1, dt * 3);
                Shows[n] = h; var A = At[n++];
                A[0] = h.X + TerraMath.Wdx(h.X, h.Z); A[1] = land.Tread(h.X, h.Z) + bob; A[2] = h.Z + TerraMath.Wdz(h.X, h.Z); A[3] = h.Rot; A[4] = h.Tl;
                A[5] = ReducedMotion ? 0 : Math.Sin(t * (graze != 0 ? 2.2 : 1.4) + h.Ph) * .35 * (.5 + .5 * Math.Max(0, Math.Sin(t * .37 + h.Ph * 2)));
            }
            Shown = n;
        }
    }
}
