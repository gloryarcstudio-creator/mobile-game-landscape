// The otter (step U185), the prototype's updateOtter118 in summer: until late in the evening and not in a storm, with the
// camera within 45, an otter comes (30 s in, then 90 to 150 s after each visit; 20 s when there is no bank) to a low free
// bank (wsBank: land by the water less than .5 above it) near a point 2 from the view toward the camera, one of the three
// best (the deeper the water off it, the better). It floats on its back drifting in (10 s), dives, comes up with a fish,
// swims to the bank, climbs out and eats it (10 s, chewing), slides back in and swims away, and dives for good. Rings spread
// where it floats, dives and comes up. When the bank changes (something is put on it, or the water goes) it slips away at
// once. The first time it eats near the view the chronicle notes it, with a message. Looks only: its sounds are not ported
// (the chewing's pitch still draws the page's Math.random), nothing is saved.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Otter : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const string CHRON = "otter1";       // «У берега впервые показалась выдра»
        public const string EAT_T = "У берега выдра ест рыбу";
        public const double SCALE = 1.6;
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> StormK;                 // weather.k in a storm, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Action<double, double> Ripple;       // ripple(x, z)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // OTR
        public bool On, Said;
        public string St = "off";                   // off, float, dive, under, up, climb, eat, slide, away, gone
        public int S = -1, W = -1, Visits, Eats;
        public double Cool = 30, U, X, Y, Z, A, Fish, Rip, Chew;
        public double[] P0 = new double[2], P1 = new double[2], Pe = new double[2], P2 = new double[2];
        // drawn: otD (YXZ: pitch, yaw, roll) at 1.6; the fish -.012 down and .15 ahead (× 1.6), turned across, at 1.6 × fish
        public bool Shown;
        public double Pitch, Yaw, Roll;
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };

        public Otter(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 185)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // otWant(): until late in the evening, not in a storm
        bool Want() => (Eve != null ? Eve() : 0) < .8 && !((StormK != null ? StormK() : 0) > .3);

        // wsBank(c): free land by the water, less than .5 above it
        bool Bank(int c, double wy)
        {
            if (land.Obj[c] != 0 || land.Bld[c] != 0 || land.StairCell[c] != 0 || land.BridgeAt[c] != 0 || lands.Hidden(c) || !folk.IsShore(c)) return false;
            return land.Underfoot(c % land.W + .5, c / land.W + .5) - wy < .5;
        }

        static double Sm(double k) { k = Math.Max(0, Math.Min(1, k)); return k * k * (3 - 2 * k); }

        void Rings(double x, double z) => Ripple?.Invoke(x, z);

        // otStart(): one of the three best banks within 8 of a point 2 from the view toward the camera
        bool Start(double wy)
        {
            const int R = 8;
            double tx = CamX(), tz = CamZ(), dx = CamPX() - tx, dz = CamPZ() - tz, dd = TerraMath.JsHypot(dx, dz);
            if (dd == 0) dd = 1;
            double px = tx + dx / dd * 2, pz = tz + dz / dd * 2;
            var L = new List<double[]>();   // score, bank, water, direction, depth
            for (int j = (int)Math.Floor(pz) - R; j <= (int)Math.Floor(pz) + R; j++)
                for (int i = (int)Math.Floor(px) - R; i <= (int)Math.Floor(px) + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Bank(c, wy)) continue;
                    for (int d = 0; d < 4; d++)
                    {
                        int qi = DIRS[d][0], qj = DIRS[d][1], wi = i + qi, wj = j + qj;
                        if (!land.Inb(wi, wj) || !sites.WaterAt(land.Idx(wi, wj))) continue;
                        int n = 1;
                        while (n < 3 && land.Inb(wi + qi * n, wj + qj * n) && sites.WaterAt(land.Idx(wi + qi * n, wj + qj * n))) n++;
                        L.Add(new double[] { TerraMath.JsHypot(i + .5 - px, j + .5 - pz) - n, c, land.Idx(wi, wj), d, n });
                    }
                }
            if (L.Count == 0) return false;
            L = L.OrderBy(e => e[0]).ToList();   // a stable sort, as the page's
            var b = L[(int)Math.Floor(Rand() * Math.Min(3, L.Count))];
            int s = (int)b[1], w = (int)b[2], qx = DIRS[(int)b[3]][0], qz = DIRS[(int)b[3]][1], nn = (int)b[4];
            int si = s % land.W, sj = s / land.W, ui = w % land.W, uj = w / land.W;
            double sd = (Rand() - .5) * .5;
            On = true; St = "float"; S = s; W = w; U = 0;
            P0 = new[] { ui + .5 + qx * (nn - 1) + sd * qz, uj + .5 + qz * (nn - 1) + sd * qx };
            P1 = new[] { ui + .5 + qx * .1, uj + .5 + qz * .1 };
            Pe = new[] { si + .5 + qx * .62, sj + .5 + qz * .62 };
            P2 = new[] { si + .5 + qx * .2 - sd * qz * .4, sj + .5 + qz * .2 - sd * qx * .4 };
            A = Rand() * 6.28; Fish = 0; Rip = 0;
            Visits++; Rings(P0[0], P0[1]);
            return true;
        }

        void Gone() { On = false; St = "off"; Shown = false; }

        // updateOtter118(dt, t) with the water's height wy
        public void Update(double dt, double t, double wy)
        {
            if (!On)
            {
                Shown = false;
                if (!Want() || CamDist() > 45 || (Cool -= dt) > 0) return;
                Cool = 90 + Rand() * 60;
                if (!Start(wy)) Cool = 20;
                return;
            }
            if (!sites.WaterAt(W) || !(Bank(S, wy) || St == "eat" && land.Obj[S] == 0 && land.Bld[S] == 0)) { Rings(X, Z); Gone(); return; }
            U += dt;
            double u = U;
            bool near = TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14 && CamDist() < 40;
            double x = X, z = Z, y = wy, pitch = 0, roll = 0, yaw = A, fish = 0; bool show = true, rip = false;
            if (St == "float")
            {
                double k = Sm(u / 10);
                x = P0[0] + (P1[0] - P0[0]) * k; z = P0[1] + (P1[1] - P0[1]) * k; A += dt * .35; yaw = A; roll = Math.PI; pitch = -.3;
                y = wy + .035 + Math.Sin(t * 2.2) * .008; rip = true;
                if (u > 10) { St = "dive"; U = 0; Rings(x, z); if (near) this.Beep(240, .14, .008, "sine", 110); }
            }
            else if (St == "dive")
            {
                roll = Math.PI * (1 - Sm(u / .4)); pitch = -.3 + 1.5 * Sm((u - .3) / .7); y = wy + .035 - .2 * Sm((u - .4) / .6);
                if (u > 1) { St = "under"; U = 0; Rings(x, z); }
            }
            else if (St == "under")
            {
                show = false;
                if (u > 2.4) { St = "up"; U = 0; Fish = 1; x = P1[0]; z = P1[1]; Rings(x, z); if (near) this.Beep(330, .08, .006, "sine", 200); }
            }
            else if (St == "up")
            {
                double k = Sm(u / 2);
                x = P1[0] + (Pe[0] - P1[0]) * k; z = P1[1] + (Pe[1] - P1[1]) * k; yaw = Math.Atan2(Pe[0] - P1[0], Pe[1] - P1[1]);
                y = wy - .006 + Math.Sin(t * 5) * .004; pitch = -.12; fish = 1; rip = true;
                if (u > 2) { St = "climb"; U = 0; }
            }
            else if (St == "climb")
            {
                double k = Sm(u / .8), gy = land.Underfoot(P2[0], P2[1]);
                x = Pe[0] + (P2[0] - Pe[0]) * k; z = Pe[1] + (P2[1] - Pe[1]) * k; y = wy + (gy + .04 - wy) * k + Math.Sin(Math.PI * k) * .06;
                yaw = Math.Atan2(P2[0] - Pe[0], P2[1] - Pe[1]); pitch = -.45 * Math.Sin(Math.PI * k); fish = 1;
                if (u > .8) { St = "eat"; U = 0; Eats++; }
            }
            else if (St == "eat")
            {
                double gy = land.Underfoot(P2[0], P2[1]), turn = Sm(u / .8);
                x = P2[0]; z = P2[1]; yaw = Math.Atan2(P2[0] - Pe[0], P2[1] - Pe[1]) + Math.PI * turn;
                pitch = -1.1 * Sm(u / .6) + (u > .8 && u < 9.4 ? Math.Sin(t * 9) * .07 : 0); y = gy + .04 + .05 * Sm(u / .6);
                fish = Math.Max(.25, 1 - .75 * Math.Max(0, u - .8) / 8.6);
                if (u > .8 && u < 9.4 && (Chew -= dt) <= 0) { Chew = .45 + Rand() * .2; if (near) this.Beep(900 + Rand() * 300, .02, .004, "triangle", 700); }
                if (!Said && u > 2 && near)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(EAT_T, 3.2f);
                }
                if (u > 9.4) fish = 0;
                if (u > 10.2) { St = "slide"; U = 0; }
            }
            else if (St == "slide")
            {
                double k = Sm(u / .9), gy = land.Underfoot(P2[0], P2[1]);
                x = P2[0] + (Pe[0] - P2[0]) * k; z = P2[1] + (Pe[1] - P2[1]) * k; y = gy + .04 + (wy - .006 - gy - .04) * k;
                yaw = Math.Atan2(Pe[0] - P2[0], Pe[1] - P2[1]); pitch = .5 * Math.Sin(Math.PI * k);
                if (u > .9) { St = "away"; U = 0; Rings(x, z); if (near) this.Beep(200, .16, .01, "sine", 90); }
            }
            else if (St == "away")
            {
                double k = Sm(u / 5);
                x = Pe[0] + (P0[0] - Pe[0]) * k; z = Pe[1] + (P0[1] - Pe[1]) * k; yaw = Math.Atan2(P0[0] - Pe[0], P0[1] - Pe[1]);
                y = wy - .006 + Math.Sin(t * 5) * .004; pitch = -.12; rip = true;
                if (u > 5) { St = "gone"; U = 0; Rings(x, z); }
            }
            else
            {
                pitch = 1.3 * Sm(u / .6); y = wy - .006 - .2 * Sm(u / .6);
                if (u > .6) { Gone(); return; }
            }
            if (rip && (Rip -= dt) <= 0) { Rip = 1.1; Rings(x, z); }
            X = x; Y = y; Z = z; Fish = fish;
            Shown = show; Pitch = pitch; Yaw = yaw; Roll = roll;
        }
    }
}
