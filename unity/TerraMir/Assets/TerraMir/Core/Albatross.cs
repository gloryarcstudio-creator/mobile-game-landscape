// An albatross over the southern sea (step U251), the prototype's updateAlb375, looks only: while the Far land or the Bird Island is
// open, the view south of row PH2 + 1, before the evening (eve under .85), no rain or storm over .3, the camera within 50. Every 40 to
// 70 s (the first after 20; another try 8 s after a failed one) it takes a sea point within 8 of the view (it and the eight cells
// round it open water) and a heading across the view (± 1 rad, either way); the path runs 14 back and 14 on along it, weaving 2.2 to
// the side over 7, and every point .5 apart on it (and 2.4 to each side of its base line) must be open water. It flies 1.6 a second,
// 17.5 s, fading in and out over 1 s, .15 to 1.05 over the water (high where it weaves to one side, low on the other), banked with
// the weave (to ± 1 rad) and lifted so its lower wingtip stays .05 over the water. Slow flaps over the first 3.2 s only where the
// wings have room, then a stiff glide. Drawn twice its size: a white body and head, dark wings with a white underside, a pink bill.
// It leaves when the lands close, the camera goes past 70 or the view 30 from its sea point. The chronicle and a message when it
// passes within 10 of the view (the camera under 44). Nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class Albatross
    {
        public const string CHRON = "alb375";       // «Над южным морем пролетел альбатрос, почти касаясь крылом волн»
        public const string SEEN_T = "Альбатрос скользит над самыми волнами, почти не взмахивая крыльями";
        public const double V = 1.6, WL = 7, HS = .36, LEN = 28;   // ALB_V, ALB_WL (the weave's length), ALB_HS (half the wingspan), ALB.len
        public const int PH2 = 74;                  // the map's rows before version 411's growth: the southern sea lies past PH2 + 1
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => 0;
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // ALB
        public string St = "off", Why = "";
        public double Cool = 20, T, Px, Pz, Ax, Az, H, Dx, Dz, Ph, MinClr = 9, MaxY = -9, MinY = 9, MaxRoll;
        public int N, Dry;
        public bool Hold, Said;
        public double[] Pos;                        // ALB.pos: [x, y, z, turn, bank] while it flies, else null
        // drawn while Shown: the body at At [x, y, z (warped), turn about y, pitch about x, bank about z (YXZ), size]; each wing on it
        // at (± .028, .012, .01), turned half round for the left, then about z by .07 + Flap, at the body's size
        public bool Shown;
        public readonly double[] At = new double[7];
        public double Flap;
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Albatross(LandShape land, Lands lands, Construction sites, int seed = 375)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        bool Open() => lands.LandOpen(5) || lands.LandOpen(6);

        // albOk()
        bool Ok() => Open() && CamZ() > PH2 + 1 && (Eve != null ? Eve() : 0) < .85 && !((WetK != null ? WetK() : 0) > .3) && CamDist() < 50;

        // dlpWet(x, z): the cell and the eight round it are water out of the fog, away from the map's edge
        bool Wet(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (i < 1 || j < 1 || i > land.W - 2 || j > land.H - 2) return false;
            for (int b = -1; b <= 1; b++)
                for (int a = -1; a <= 1; a++)
                {
                    int c = land.Idx(i + a, j + b);
                    if (!sites.WaterAt(c) || lands.Hidden(c)) return false;
                }
            return true;
        }

        static readonly double[] SIDES = { -2.4, 0, 2.4 };
        static readonly double[] TURNS = { 0, .4, -.4, .8, -.8, 1, -1 };

        // albTry(x, z, dx, dz)
        bool Try(double x, double z, double dx, double dz)
        {
            for (double s = 0; s <= LEN; s += .5)
            {
                double bx = x + dx * s, bz = z + dz * s;
                foreach (double o in SIDES)
                {
                    double px = bx + dz * o, pz = bz - dx * o;
                    int i = (int)Math.Floor(px), j = (int)Math.Floor(pz);
                    if (!land.Inb(i, j)) return false;
                    int c = land.Idx(i, j);
                    if (!sites.WaterAt(c) || lands.Hidden(c)) return false;
                }
            }
            return true;
        }

        // albStart()
        public bool Start()
        {
            Why = "";
            if (St != "off") { Why = "busy"; return false; }
            if (!Open()) { Why = "closed"; return false; }
            for (int q = 0; q < 60; q++)
            {
                double a = Rand() * 6.283, d = Rand() * 8, x = CamX() + Math.Sin(a) * d, z = CamZ() + Math.Cos(a) * d;
                if (!Wet(x, z)) continue;
                int sg0 = Rand() < .5 ? 1 : -1;
                foreach (double da in TURNS)
                    for (int k = 0; k < 2; k++)
                    {
                        int sg = k == 0 ? sg0 : -sg0;
                        double h = CamYaw() + sg * Math.PI / 2 + da, dx = Math.Sin(h), dz = Math.Cos(h), ax = x - dx * LEN / 2, az = z - dz * LEN / 2;
                        if (!Try(ax, az, dx, dz)) continue;
                        St = "on"; T = 0; Px = x; Pz = z; Ax = ax; Az = az; H = h; Dx = dx; Dz = dz; Said = false;
                        MinClr = 9; MaxY = -9; MinY = 9; MaxRoll = 0; Dry = 0; Ph = Rand() * 6.283;
                        N++;
                        return true;
                    }
            }
            Why = "nosea";
            return false;
        }

        // albEnd()
        void End()
        {
            St = "off"; Cool = 40 + Rand() * 30; Hold = false; Pos = null; Shown = false;
        }

        // albPos(s): [x, y, z, turn, bank]
        public double[] PosAt(double s)
        {
            double w = 2 * Math.PI / WL, o = 2.2 * Math.Sin(w * s), o1 = 2.2 * w * Math.Cos(w * s), o2 = -2.2 * w * w * Math.Sin(w * s), wl = WaterY();
            double x = Ax + Dx * s + Dz * o, z = Az + Dz * s - Dx * o, roll = Math.Max(-1, Math.Min(1, -o2 * .55)), yaw = H - Math.Atan(o1);
            double y = wl + .15 + .9 * (.5 + .5 * Math.Sin(w * s));
            const double S = 2;
            double low = wl + .05 + Math.Abs(Math.Sin(roll)) * HS * S;
            if (y < low) y = low;
            return new[] { x, y, z, yaw, roll };
        }

        // updateAlb375(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                Shown = false;
                if ((Cool -= Math.Max(0, dt)) <= 0) { Cool = 8; if (Ok() && Start()) Cool = 0; }
                return;
            }
            if (!Open() || CamDist() > 70 || TerraMath.JsHypot(CamX() - Px, CamZ() - Pz) > 30) { End(); return; }
            double h = Hold ? 0 : Math.Max(0, dt);
            T += h;
            double s = T * V, m = ReducedMotion ? 0 : 1, wl = WaterY();
            if (s >= LEN) { End(); return; }
            double[] p = PosAt(s), q = PosAt(s + .1);
            double pitch = -Math.Atan2(q[1] - p[1], .1) * .7, fade = Math.Min(1, Math.Min(T / 1, (LEN - s) / V / 1)), size = 2 * Math.Max(.001, fade);
            Pos = p;
            int i = (int)Math.Floor(p[0]), j = (int)Math.Floor(p[2]);
            if (!land.Inb(i, j) || !sites.WaterAt(land.Idx(i, j))) Dry++;
            double tip = p[1] - Math.Abs(Math.Sin(p[4])) * HS * 2;
            if (fade >= 1)
            {
                MinClr = Math.Min(MinClr, tip - wl); MaxY = Math.Max(MaxY, p[1] - wl); MinY = Math.Min(MinY, p[1] - wl); MaxRoll = Math.Max(MaxRoll, Math.Abs(p[4]));
            }
            At[0] = p[0] + TerraMath.Wdx(p[0], p[2]); At[1] = p[1]; At[2] = p[2] + TerraMath.Wdz(p[0], p[2]); At[3] = p[3]; At[4] = pitch; At[5] = p[4]; At[6] = size;
            double room = (p[1] - wl) - (.05 + Math.Sin(Math.Min(1.5, Math.Abs(p[4]) + .45)) * HS * 2), fa = T < 3.2 ? .5 * Math.Max(0, Math.Min(1, room / .15)) : 0;
            Flap = (fa * Math.Sin(T * Math.PI * 2 / 1.05) + .02 * Math.Sin(t * 1.3)) * m;
            Shown = true;
            if (!Said && CamDist() < 44 && TerraMath.JsHypot(CamX() - p[0], CamZ() - p[2]) < 10 && fade >= 1)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.4f);
            }
        }
    }
}
