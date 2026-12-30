// Starfish in the southern shallows (step U255), the prototype's updateMzv371, looks only: while the Far land or the Bird Island is
// open, the view south of row PH2 + 1, the camera zoomed in (under 26), before the night (eve under .9), no storm over .3. A spot
// within 7 of the view (on the screen if it can) in water .04 to .32 deep, land within .9 and at least 8 of 12 points .45 round it as
// shallow; it is sought every 2 s while there is none, or once the old one has faded with the view 9 away. On it 6 starfish (their
// own colours, turning very slowly, kept .16 apart), 3 sea anemones (swaying) and a crab that scuttles sideways .12 a second to a new
// shallow point within .5 every 3 to 6 s. All lie on the bottom; they grow in over 1.2 s while the view is within 10, and shrink
// away otherwise. The chronicle and a message when first seen close (the camera under 16, the view within 6). Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Starfish
    {
        public const string CHRON = "mzv371";       // «На мелководье у южных берегов лежат морские звёзды»
        public const string SEEN_T = "На мелководье лежат морские звёзды, колышутся актинии и бегает крабик";
        public const int NS = 6, NA = 3;            // MZV_NS, MZV_NA
        public static readonly int[] COLORS = { 0xe8742c, 0x9a4fa8, 0xd24a3c, 0xe0a050, 0xc8562e, 0x7d4a9a };   // MZV_COL: the starfish
        public static readonly int[] ACOLORS = { 0x6fb06a, 0xe58aa8, 0xe8a060 };   // MZV_ACOL: the anemones
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> StormK;                 // weather.k while it storms, else 0
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<int, bool> Salt;                // whether a cell is the sea (step U1139, Core/Brine); null: any water, as on the page
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Star { public double X, Z, A, W, S, Rx; }
        public sealed class Anemone { public double X, Z, Ph, S; }
        public sealed class Crab { public double X, Z, Tx, Tz, A, T, Hop; }

        // MZV
        public bool Has; public double Px, Pz;      // MZV.P
        public double K, Chk;
        public int Sites, Steps;
        public bool Said;
        public string Why = "";
        public readonly List<Star> St = new List<Star>();
        public readonly List<Anemone> An = new List<Anemone>();
        public Crab Cr;
        // drawn while Shown: starfish k at StarAt[k] [x, y, z (warped), turn about y, tilt about x (YXZ), size], in COLORS[k]; anemone k
        // at AnAt[k] [x, y, z (warped), sway about z, then about x, size], in ACOLORS[k]; the crab at CrabAt [x, y, z (warped), turn, size]
        public bool Shown;
        public readonly double[][] StarAt = new double[NS][], AnAt = new double[NA][];
        public readonly double[] CrabAt = new double[5];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Starfish(LandShape land, Lands lands, Construction sites, int seed = 371)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NS; k++) StarAt[k] = new double[6];
            for (int k = 0; k < NA; k++) AnAt[k] = new double[6];
        }

        // mzvOkCell(x, z): water out of the fog, no bridge, .04 to .32 deep
        bool OkCell(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            if (!sites.WaterAt(c) || lands.Hidden(c) || land.BridgeAt[c] != 0 || Salt != null && !Salt(c)) return false;
            double d = WaterY() - land.SampleY(x, z);
            return d > .04 && d < .32;
        }

        // mzvWant()
        bool Want() => (lands.LandOpen(5) || lands.LandOpen(6)) && CamZ() > Albatross.PH2 + 1 && CamDist() < 26 && (Eve != null ? Eve() : 0) < .9 && !((StormK != null ? StormK() : 0) > .3);

        // mzvSpot(): a shallow spot by the shore, on the screen if it can
        bool Spot(out double px, out double pz)
        {
            bool fb = false; px = pz = 0;
            for (int q = 0; q < 140; q++)
            {
                double a = Rand() * 6.283, r = Rand() * 7, x = CamX() + Math.Sin(a) * r, z = CamZ() + Math.Cos(a) * r;
                if (!OkCell(x, z)) continue;
                int dry = 0, ok = 0;
                for (int k = 0; k < 8; k++)
                {
                    int i = (int)Math.Floor(x + Math.Sin(k * .785) * .9), j = (int)Math.Floor(z + Math.Cos(k * .785) * .9);
                    if (land.Inb(i, j) && !sites.WaterAt(land.Idx(i, j))) dry++;
                }
                for (int k = 0; k < 12; k++) if (OkCell(x + Math.Sin(k * .5236) * .45, z + Math.Cos(k * .5236) * .45)) ok++;
                if (dry == 0 || ok < 8) continue;
                if (Project != null)
                {
                    var v = Project(x, WaterY(), z);
                    if (v[2] < 1 && Math.Abs(v[0]) < .6 && Math.Abs(v[1]) < .5) { px = x; pz = z; return true; }
                }
                if (!fb) { fb = true; px = x; pz = z; }
            }
            return fb;
        }

        // mzvPick(P, r, used)
        void Pick(double r, List<double[]> used, out double px, out double pz)
        {
            bool fb = false; double fx = 0, fz = 0;
            for (int q = 0; q < 30; q++)
            {
                double a = Rand() * 6.283, d = Math.Sqrt(Rand()) * r, x = Px + Math.Sin(a) * d, z = Pz + Math.Cos(a) * d;
                if (!OkCell(x, z)) continue;
                if (!fb) { fb = true; fx = x; fz = z; }
                if (used == null || used.TrueForAll(u => TerraMath.JsHypot(u[0] - x, u[1] - z) > .16)) { px = x; pz = z; return; }
            }
            if (fb) { px = fx; pz = fz; } else { px = Px; pz = Pz; }
        }

        // mzvSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5) && !lands.LandOpen(6)) { Why = "closed"; return false; }
            if (!Spot(out double sx, out double sz)) { Why = "noshallow"; return false; }
            Has = true; Px = sx; Pz = sz; K = 0; Sites++;
            var used = new List<double[]>();
            St.Clear(); An.Clear();
            for (int k = 0; k < NS; k++)
            {
                Pick(.65, used, out double x, out double z);
                var q = new Star { X = x, Z = z, A = Rand() * 6.283 };
                q.W = (Rand() - .5) * .06; q.S = 1.3 + Rand() * .7; q.Rx = (Rand() - .5) * .15;
                used.Add(new[] { x, z }); St.Add(q);
            }
            for (int k = 0; k < NA; k++)
            {
                Pick(.6, used, out double x, out double z);
                var q = new Anemone { X = x, Z = z, Ph = Rand() * 6.283 };
                q.S = 1.8 + Rand() * .6;
                used.Add(new[] { x, z }); An.Add(q);
            }
            Pick(.4, null, out double cx, out double cz);
            Cr = new Crab { X = cx, Z = cz, Tx = cx, Tz = cz, A = Rand() * 6.283 };
            Cr.T = 1 + Rand() * 2; Cr.Hop = 0;
            return true;
        }

        // updateMzv371(dt, t)
        public void Update(double dt, double t)
        {
            bool want = Want();
            double m = ReducedMotion ? 0 : 1;
            if (Has)
            {
                double dv = TerraMath.JsHypot(Px - CamX(), Pz - CamZ());
                bool on = want && dv < 10;
                K = Math.Max(0, Math.Min(1, K + (on ? dt : -dt) / 1.2));
                if (K <= 0)
                {
                    Shown = false;
                    if (want && dv > 9 && (Chk -= dt) <= 0) { Chk = 2; Site(); }
                    return;
                }
            }
            else
            {
                Shown = false;
                if (want && (Chk -= dt) <= 0) { Chk = 2; Site(); }
                return;
            }
            double kk = K;
            for (int k = 0; k < St.Count; k++)
            {
                var q = St[k];
                q.A += q.W * dt;
                var o = StarAt[k];
                o[0] = q.X + TerraMath.Wdx(q.X, q.Z); o[1] = land.SampleY(q.X, q.Z) + .002; o[2] = q.Z + TerraMath.Wdz(q.X, q.Z); o[3] = q.A; o[4] = q.Rx; o[5] = q.S * kk;
            }
            for (int k = 0; k < An.Count; k++)
            {
                var q = An[k];
                var o = AnAt[k];
                o[0] = q.X + TerraMath.Wdx(q.X, q.Z); o[1] = land.SampleY(q.X, q.Z); o[2] = q.Z + TerraMath.Wdz(q.X, q.Z);
                o[3] = .12 * Math.Sin(t * 1.3 + q.Ph) * m; o[4] = .1 * Math.Sin(t * 1.1 + q.Ph * 2) * m; o[5] = q.S * kk;
            }
            var c = Cr;
            double dx = c.Tx - c.X, dz = c.Tz - c.Z, d = TerraMath.JsHypot(dx, dz);
            if (d > .01)
            {
                double st = Math.Min(d, .12 * dt), nx = c.X + dx / d * st, nz = c.Z + dz / d * st;
                if (OkCell(nx, nz)) { c.X = nx; c.Z = nz; c.Hop += st * 60; } else { c.Tx = c.X; c.Tz = c.Z; }
                double da = Math.Atan2(dx, dz) + Math.PI / 2 - c.A;
                da = Math.Atan2(Math.Sin(da), Math.Cos(da));
                c.A += da * Math.Min(1, dt * 4);
            }
            else if ((c.T -= dt) <= 0)
            {
                c.T = 3 + Rand() * 3;
                Pick(.5, null, out double tx, out double tz);
                c.Tx = tx; c.Tz = tz; Steps++;
            }
            CrabAt[0] = c.X + TerraMath.Wdx(c.X, c.Z); CrabAt[1] = land.SampleY(c.X, c.Z) + (d > .01 ? Math.Abs(Math.Sin(c.Hop)) * .004 * m : 0); CrabAt[2] = c.Z + TerraMath.Wdz(c.X, c.Z);
            CrabAt[3] = c.A; CrabAt[4] = 1.3 * kk;
            Shown = true;
            if (!Said && kk > .9 && CamDist() < 16 && TerraMath.JsHypot(Px - CamX(), Pz - CamZ()) < 6)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
        }
    }
}
