// The lynx (step U245), the prototype's updateLynx151 in summer, looks and sound only: at dusk (eve .25 to .75), the camera within
// 45. After its wait (45 s at first, a try every 20 s, 120 to 200 s after a visit) it takes a forest-edge region as the bear does
// (brSpot), not within 8 of the bear, big enough to walk 2 cells; it comes out of the next tree cell to the region's cell with the
// most trees, looks round (its head swaying; the chronicle and a message near the view), walks two or three times to region cells
// 1.5 to 3.5 away, and once crouches and pounces .6 into the region (a puff of grass), digs, and at last walks back and into the
// trees. A resident within 2.5 makes it flee home at 1.1 a second. Body T·Ry·Rx·S(2) with the feet at the origin; four legs hung at
// the hips, swinging as it walks. (Its prints are left on snow only, so not in summer.)
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Lynx : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U635
        public const string CHRON = "lynx1";        // «У опушки впервые показалась рысь»
        public const string SEEN_T = "У опушки рысь: видны кисточки на ушах";
        public const double SC = 2;                 // LX_SC
        public static readonly double[][] HIP = { new[] { .022, .075, .055, 0 }, new[] { -.022, .075, .055, Math.PI }, new[] { .022, .075, -.05, Math.PI }, new[] { -.022, .075, -.05, 0 } };   // LX_HIP
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };   // DIRS
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // summer, not the jungle or sand look
        public Func<double> Eve;                    // eve
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public bool ReducedMotion;
        public Action<double, double, double> Grass;   // foxGrass336
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // LX: St off, in, look, walk, crouch, pounce, dig, flee, out
        public bool On, Home, Pounced, Said;
        public string St = "off", Why = "";
        public double Cool = 45, U, Dur = 1, X, Z, Yaw, Ph, Dist, Hx, Hz, Tx, Tz, Py;
        public int Cur = -1, C0 = -1, Legs, Pounces, N, Tones;
        public List<int> SetList; public HashSet<int> Set;   // the region, and its cells in the order they were found
        public List<int> Path;
        // drawn while Shown: the body at BodyAt [x, y, z (warped), turn, pitch], size SC; each leg k at its hip on it, swung LegA[k]
        // about x and LegY tall
        public bool Shown;
        public double LegY = 1;
        public readonly double[] BodyAt = new double[5], LegA = new double[4];
        readonly LandShape land; readonly Folk folk; readonly Bear bear;

        public Lynx(LandShape land, Folk folk, Bear bear, int seed = 151)
        {
            this.land = land; this.folk = folk; this.bear = bear;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // lxWant()
        bool Want()
        {
            double eve = Eve != null ? Eve() : 0;
            return Season() && eve > .25 && eve < .75 && CamDist() < 45;
        }

        // lxCellXZ(c): its own spot in the cell
        double[] CellXZ(int c)
        {
            int i = c % land.W, j = c / land.W;
            return new[] { i + .5 + (TerraMath.Hash(i, j) - .5) * .3, j + .5 + (TerraMath.Hash(j + 3, i) - .5) * .3 };
        }

        // lxTreeDir(c): the way to the first tree next to the cell
        int[] TreeDir(int c)
        {
            int i = c % land.W, j = c / land.W;
            for (int d = 0; d < 4; d++)
            {
                int x = i + DX[d], y = j + DZ[d];
                if (land.Inb(x, y) && land.Obj[land.Idx(x, y)] == Flora.T_TREE) return new[] { DX[d], DZ[d] };
            }
            return new[] { 0, 0 };
        }

        // lxStart()
        public bool Start()
        {
            Why = "";
            int s0 = bear.Spot(Rand, out var region);
            if (s0 < 0) { Why = "nospot"; return false; }
            int c0 = s0, bn = -1;
            foreach (int c in region) { int n = bear.TreeN(c); if (n > bn) { bn = n; c0 = c; } }
            if (bear.St != "off" && TerraMath.JsHypot(bear.X - c0 % land.W - .5, bear.Z - c0 / land.W - .5) < 8) { Why = "bear"; return false; }   // no winter den here
            if (!region.Any(c => TerraMath.JsHypot(c % land.W - c0 % land.W, c / land.W - c0 / land.W) >= 2)) { Why = "small"; return false; }
            var td = TreeDir(c0); var p0 = CellXZ(c0);
            On = true; St = "in"; U = 0; SetList = region; Set = new HashSet<int>(region); C0 = c0; Cur = c0;
            Hx = p0[0] + td[0] * .7; Hz = p0[1] + td[1] * .7; Tx = p0[0]; Tz = p0[1]; Legs = 2 + (Rand() < .5 ? 1 : 0); Dist = 0; Said = false; Pounced = false; Home = false; Path = null;
            X = Hx; Z = Hz; Yaw = Math.Atan2(Tx - X, Tz - Z); Dur = Math.Max(.5, TerraMath.JsHypot(Tx - X, Tz - Z) / .35); N++;
            return true;
        }

        // lxGone()
        void Gone() { On = false; St = "off"; SetList = null; Set = null; Path = null; Shown = false; }

        // lxGoTo(c, st)
        void GoTo(int c, string st = "walk") { Path = bear.Way(Cur, c, Set) ?? new List<int>(); St = st; U = 0; }

        // lxOut(fast): back into the trees
        void Out(bool fast)
        {
            var td = TreeDir(C0);
            St = "out"; U = 0; Hx = X; Hz = Z; Tx = X + td[0] * .75; Tz = Z + td[1] * .75; Yaw = Math.Atan2(td[0], td[1]);
            Dur = Math.Max(.3, TerraMath.JsHypot(Tx - Hx, Tz - Hz) / (fast ? 1.1 : .35));
        }

        // lxNext(): another walk, or home
        void Next()
        {
            if (Legs > 0)
            {
                Legs--;
                int ci = Cur % land.W, cj = Cur / land.W;
                var L = SetList.Where(c => { double d = TerraMath.JsHypot(c % land.W - ci, c / land.W - cj); return d >= 1.5 && d <= 3.5; }).ToList();
                if (L.Count > 0) { GoTo(L[(int)Math.Floor(Rand() * L.Count)]); return; }
            }
            Home = true; GoTo(C0);
        }

        // lxAim(): a way to pounce .6 into the region
        bool Aim()
        {
            for (int k = 0; k < 12; k++)
            {
                double a = Yaw + (k % 2 != 0 ? 1 : -1) * Math.Ceiling(k / 2.0) * .52;
                int c = Guide.CellAt(land, X + Math.Sin(a) * .6, Z + Math.Cos(a) * .6), c2 = Guide.CellAt(land, X + Math.Sin(a) * .3, Z + Math.Cos(a) * .3);
                if (Set.Contains(c) && (Set.Contains(c2) || c2 == Cur)) { Py = a; return true; }
            }
            return false;
        }

        // lxWalk(dt, sp): on along the way; true when there
        bool Walk(double dt, double sp)
        {
            if (Path == null || Path.Count == 0) return true;
            int c = Path[0];
            var p = CellXZ(c);
            double dx = p[0] - X, dz = p[1] - Z, d = TerraMath.JsHypot(dx, dz);
            if (d < .04) { Cur = c; Path.RemoveAt(0); return Path.Count == 0; }
            double st = Math.Min(d, sp * dt);
            X += dx / d * st; Z += dz / d * st; Dist += st;
            double da = Math.Atan2(dx, dz) - Yaw;
            da = Math.Atan2(Math.Sin(da), Math.Cos(da)); Yaw += da * Math.Min(1, dt * 6);
            return false;
        }

        // updateLynx151(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                Shown = false;
                if (Want() && (Cool -= dt) <= 0) Cool = Start() ? 120 + Rand() * 80 : 20;
                return;
            }
            if (!(Season() && (Eve != null ? Eve() : 0) < .8)) { Gone(); return; }
            if (St != "flee" && St != "out" && folk.People.Exists(f => TerraMath.JsHypot(f.X - X, f.Z - Z) < 2.5)) { Home = true; GoTo(C0, "flee"); }
            U += dt;
            double lift = 0, pitch = 0, yo = 0, swing = 0, ly = 1, sp = 0;
            bool moving = false;
            if (St == "in" || St == "out")
            {
                double e = Math.Min(1, U / Dur), nx = Hx + (Tx - Hx) * e, nz = Hz + (Tz - Hz) * e;
                Dist += TerraMath.JsHypot(nx - X, nz - Z); X = nx; Z = nz; moving = true; sp = TerraMath.JsHypot(Tx - Hx, Tz - Hz) / Dur;
                if (e >= 1)
                {
                    if (St == "in") { St = "look"; U = 0; Dur = 2.5 + Rand() * 1.5; }
                    else { Gone(); return; }
                }
            }
            else if (St == "walk" || St == "flee")
            {
                sp = St == "flee" ? 1.1 : .35; moving = true;
                if (Walk(dt, sp))
                {
                    if (Home) Out(St == "flee");
                    else if (!Pounced && Aim()) { St = "crouch"; U = 0; }
                    else { St = "look"; U = 0; Dur = 2 + Rand() * 1.5; }
                }
            }
            else if (St == "look")
            {
                yo = Math.Sin(U * 1.6) * .6 * Math.Max(0, Math.Min(Math.Min(1, U / .5), (Dur - U) / .5));
                if (!Said && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14 && CamDist() < 40)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                }
                if (U >= Dur) Next();
            }
            else if (St == "crouch")
            {
                double k = Math.Min(1, U / .6);
                lift = -.044 * k; ly = 1 - .35 * k; pitch = .12 * k;
                double da = Py - Yaw;
                da = Math.Atan2(Math.Sin(da), Math.Cos(da)); Yaw += da * Math.Min(1, dt * 5);
                if (U >= 1.1) { Pounced = true; Yaw = Py; St = "pounce"; U = 0; Hx = X; Hz = Z; Tx = X + Math.Sin(Py) * .6; Tz = Z + Math.Cos(Py) * .6; }
            }
            else if (St == "pounce")
            {
                double e = Math.Min(1, U / .5);
                X = Hx + (Tx - Hx) * e; Z = Hz + (Tz - Hz) * e; lift = Math.Sin(Math.PI * e) * .2; pitch = -.5 + 1.1 * e; swing = .9 * Math.Cos(Math.PI * e);
                if (e >= 1)
                {
                    St = "dig"; U = 0; Pounces++; Cur = Guide.CellAt(land, X, Z);
                    double gx = X + Math.Sin(Yaw) * .12, gz = Z + Math.Cos(Yaw) * .12;
                    if (!ReducedMotion) Grass?.Invoke(gx + TerraMath.Wdx(gx, gz), land.StandY(gx, gz) + .04, gz + TerraMath.Wdz(gx, gz));
                    if (TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 12 && CamDist() < 40) { Tones++; this.Beep(180, .12, .012, "triangle", 120); }   // the landing thud
                }
            }
            else if (St == "dig")
            {
                pitch = .35 * Math.Min(1, U / .3);
                if (U >= 1.3) Next();
            }
            BodyAt[0] = X + TerraMath.Wdx(X, Z); BodyAt[1] = land.StandY(X, Z) + lift; BodyAt[2] = Z + TerraMath.Wdz(X, Z); BodyAt[3] = Yaw + yo; BodyAt[4] = pitch;
            Shown = true;
            if (moving)
            {
                Ph += dt * sp * 30 * (ReducedMotion ? .3 : 1);
                while (Dist >= .16) Dist -= .16;   // a print every .16 walked, on snow only
            }
            for (int k = 0; k < 4; k++) LegA[k] = moving ? Math.Sin(Ph + HIP[k][3]) * .55 : swing * (k < 2 ? -1 : 1);
            LegY = ly;
        }
    }
}
