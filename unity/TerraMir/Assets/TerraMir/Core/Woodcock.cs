// The woodcock's roding (step U240), the prototype's updateWoodcock162, looks and sound only: early in summer (the first quarter) at
// dusk (eve over .35), on the meadow or rock look, no rain or storm over .25, the camera within 44, and 5 grown trees within 8 of the
// view. The cool-down runs only while it may: 40 s in (then a try every 15 s; 70 to 120 s after a start). Two or three passes, each
// the other way: a straight line across the view (square to the camera line, give or take .45 rad) through a point 3 toward the
// camera from the view's centre (moved up to 1.2 along it), of 10 random lines the one over the most trees; from 9 before it to 9
// after at the highest ground of five samples + 1.85, at 1.7 with a little weave and bob; 2 to 4 s between passes. Within 16 of
// the view it croaks three times and whistles every 2.2 to 3.5 s; the chronicle and a message at the first. The wings beat fast.
using System;

namespace TerraMir.Core
{
    public sealed class Woodcock : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U635
        public const string CHRON = "woodcock1";    // «В весенних сумерках над лесом впервые потянул вальдшнеп»
        public const string ROD_T = "Тяга: над деревьями хоркает вальдшнеп";
        public const double SC = 1.9;               // VD_SC
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // late spring or the first quarter of summer, the meadow or rock look, no winter
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // VD
        public bool On, Vis, Said;
        public double Cool = 40, U, Dur = 1, Gap, X0, Z0, Dx = 1, Dz, Y, X, Z, Yaw, Call = 1;
        public int K, Passes = 3, Calls, Runs, Tones;
        public string Why = "";
        // drawn while Shown: the bird at BodyAt [x, y, z (warped), turn], tipped .1 forward, size SC; its wings beat WingA about z
        public bool Shown;
        public double WingA;
        public readonly double[] BodyAt = new double[4];
        readonly LandShape land; readonly Squirrels sqs;

        public Woodcock(LandShape land, Squirrels sqs, int seed = 162)
        {
            this.land = land; this.sqs = sqs;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // vdWant()
        bool Want()
        {
            double eve = Eve != null ? Eve() : 0;
            return Season() && eve > .35 && !((WetK != null ? WetK() : 0) > .25) && CamDist() < 44;
        }

        // vdTrees(cx, cz, dx, dz): the trees in the three cells wide strip along the line
        int Trees(double cx, double cz, double dx, double dz)
        {
            int n = 0;
            for (int q = -8; q <= 8; q++)
            {
                int i = (int)Math.Floor(cx + dx * q), j = (int)Math.Floor(cz + dz * q);
                for (int y = j - 1; y <= j + 1; y++)
                    for (int x = i - 1; x <= i + 1; x++)
                        if (land.Inb(x, y) && land.Obj[land.Idx(x, y)] == Flora.T_TREE) n++;
            }
            return n;
        }

        // vdPass()
        void Pass()
        {
            double px = CamPX(), pz = CamPZ(), tx = CamX(), tz = CamZ(), l = TerraMath.JsHypot(px - tx, pz - tz);
            if (l == 0) l = 1;
            double ux = (px - tx) / l, uz = (pz - tz) / l, sg = K % 2 != 0 ? -1 : 1, a0 = Math.Atan2(-uz, ux);
            bool has = false; double bn = 0, bx = 0, bz = 0, ba = 0;
            for (int q = 0; q < 10; q++)
            {
                double sh = (Rand() - .5) * 2.4, cx = tx + ux * (3 + sh), cz = tz + uz * (3 + sh), a = a0 + (Rand() - .5) * .9, n = Trees(cx, cz, Math.Cos(a), Math.Sin(a)) + Rand();
                if (!has || n > bn) { has = true; bn = n; bx = cx; bz = cz; ba = a; }
            }
            double dx = Math.Cos(ba) * sg, dz = Math.Sin(ba) * sg, gy = -9;
            for (int q = -2; q <= 2; q++) gy = Math.Max(gy, land.CurY[Guide.CellAt(land, bx + dx * q * 4, bz + dz * q * 4)]);
            X0 = bx - dx * 9; Z0 = bz - dz * 9; Dx = dx; Dz = dz; Y = gy + 1.85; U = 0; Dur = 18 / 1.7; Yaw = Math.Atan2(dx, dz); Vis = true; Call = .8 + Rand();
        }

        // vdStart(any)
        public bool Start(bool any)
        {
            Why = "";
            if (On) { Why = "busy"; return false; }
            if (!any && !Want()) return false;
            if (sqs.Trees((int)Math.Floor(CamX()), (int)Math.Floor(CamZ()), 8).Count < 5) { Why = "notrees"; return false; }
            On = true; K = 0; Passes = 2 + (Rand() < .5 ? 1 : 0); Said = false; Runs++;
            Pass();
            return true;
        }

        // updateWoodcock162(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                Shown = false;
                if (Want() && (Cool -= dt) <= 0) Cool = Start(false) ? 70 + Rand() * 50 : 15;
                return;
            }
            if (!Vis)
            {
                if ((Gap -= dt) <= 0)
                {
                    if (!Want()) { On = false; return; }
                    Pass();
                }
                Shown = false;
                return;
            }
            U += dt * (ReducedMotion ? .7 : 1);
            double e = U / Dur, d = e * 18, w = Math.Sin(U * 1.3) * .25, nx = -Dz, nz = Dx;
            X = X0 + Dx * d + nx * w; Z = Z0 + Dz * d + nz * w;
            double y = Y + Math.Sin(U * 2) * .08, yaw = Yaw - Math.Cos(U * 1.3) * .25 * 1.3 / 1.7 * .6;
            if (e >= 1)
            {
                Vis = false; K++;
                if (K >= Passes) On = false; else Gap = 2 + Rand() * 2;
                Shown = false;
                return;
            }
            bool near = TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 16 && CamDist() < 40;
            if (near && (Call -= dt) <= 0)
            {
                Call = 2.2 + Rand() * 1.3; Calls++; Tones += 4;   // three low croaks, then a high whistle
                for (int q = 0; q < 3; q++) this.Beep(190 - q * 6, .1, .012, "sawtooth", 150, q * .18);
                this.Beep(3400, .07, .006, "sine", 4600, .62);
                if (!Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(ROD_T, 3.2f); }
            }
            WingA = ReducedMotion ? .3 : .2 + Math.Sin(t * 24) * .6;
            BodyAt[0] = X + TerraMath.Wdx(X, Z); BodyAt[1] = y; BodyAt[2] = Z + TerraMath.Wdz(X, Z); BodyAt[3] = yaw;
            Shown = true;
        }
    }
}
