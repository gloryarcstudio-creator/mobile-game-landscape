// Shearing a sheep (step U655), the prototype's updateShear100 (SH, shStart, shPick, shTuft): in the first part of the summer (on the page late in the
// spring, which this game does not have) by day (eve under .3), not in rain or a storm over .2, the camera within 40: the nearest sheep within 12 of the
// view that is grown and has its wool, and the nearest free resident within 30 of it. go (the sheep stands and waits) → kneel .6 s at its right side →
// shear 8.4 s (a snip every .42 s: a tuft of wool flies over the sheep onto a white heap at its other side, which grows) → done .6 s (stands up, five
// more tufts fall round the sheep) → off. The shorn sheep, thin and pinkish (HenView draws it while Shorn is over 0), goes on grazing and its wool grows
// back in four minutes; the heap fades in a minute and a half. The first shearing goes in the chronicle, with a message; a bleat near the view.
using System;

namespace TerraMir.Core
{
    public sealed class SheepShearing : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "kneel", "shear", "done" };
        const int TUFTS = 18;                          // SH_TN
        protected override string Hook => "shear";
        public sealed class Tuft { public double A = 9, L = 1, X, Y, Z, Vx, Vy, Vz, Y0; }   // its age and life; Y0: the ground under it
        public Sheep Ewe; public double Px, Pz, Py, Pile;   // its sheep; the heap of wool: where, how large
        public int Snips, Beat = -1;                   // SH.snips, SH.tq
        public readonly Tuft[] Tufts = new Tuft[TUFTS];
        int next; double gx, gy, gz;
        readonly Flock flock;
        public readonly Part Shears, Heap, Wool;

        public SheepShearing(LandShape land, Lands lands, Construction sites, Folk folk, Flock flock, int seed = 100) : base(land, lands, sites, folk, seed)
        {
            this.flock = flock; Cool = 40; for (int k = 0; k < TUFTS; k++) Tufts[k] = new Tuft();
            Shears = NewPart("rs_sh_shears", 1, false); Heap = NewPart("rs_sh_pile", 1, false); Wool = NewPart("rs_sh_tuft", TUFTS, false);
        }

        bool Ok() => Summer < .55 && EveNow < .3 && !(Wet > .2);

        public bool Start(bool any)
        {
            if (St != "off" || !any && CamDist() > 40) return false;
            Sheep h = null; double bd = 1e9;           // shPick
            foreach (var q in flock.List)
            {
                if (q.B == null || !q.Ok || q.Shorn > 0 || q.Grow < 1 || lands.Hidden(CellAt(q.X, q.Z))) continue;
                double d = Hyp(q.X - CamX(), q.Z - CamZ()); if (!any && d > 12) continue; if (land.Planted(CellAt(q.X, q.Z))) d += 12;      // rather one that is not between the flower beds (step U979)
                if (d < bd) { bd = d; h = q; }
            }
            if (h == null) return false;
            var f = Nearest(h.X, h.Z, 30); if (f == null) return false;
            int c = CellAt(h.X, h.Z); var way = WayTo(f, c); if (way == null) return false;
            Ewe = h; Snips = 0; Beat = -1; h.Tx = h.X; h.Tz = h.Z; X = h.X; Z = h.Z; Call(f, way, c); return true;
        }

        void Finish(bool ok)                           // shFinish
        {
            Free(.6, 1); var h = Ewe;
            if (h != null)
            {
                h.Wait = 0;
                if (ok)
                {
                    h.Shorn = 1; Tell("shear1", "Овцу остригли — шерсть пойдёт на пряжу");   // «Жители впервые остригли овцу, шерсть пойдёт на пряжу»
                    if (Hyp(h.X - CamX(), h.Z - CamZ()) < 14 && CamDist() < 45) { Beep(390, .32, .009, "sawtooth", 350); Beep(370, .42, .008, "sawtooth", 330, .38); }
                }
            }
            F = null; Ewe = null; Arr = false; St = "off"; U = 0; Shears.N = 0;
        }

        void Fly(double x, double y, double z, double tx, double tz, double ground)   // shTuft: over to (tx, tz) in .9 s
        {
            var p = Tufts[next = (next + 1) % TUFTS]; p.A = 0; p.L = .9; p.X = x; p.Y = y; p.Z = z; p.Vx = (tx - x) / .9; p.Vz = (tz - z) / .9; p.Vy = 1.6; p.Y0 = ground;
        }

        public override void Update(double dt, double t)
        {
            foreach (var q in flock.List) if (q.Shorn > 0) q.Shorn = Math.Max(0, q.Shorn - dt / 240);
            if (St == "off" && Ok() && (Cool -= dt) <= 0) Cool = Start(false) ? 150 + Rand() * 90 : 10;
            Shears.N = 0;
            if (F != null) Work(dt);

            // the heap grows with each snip, then fades
            Heap.N = 0;
            if (Pile > 0)
            {
                if (F == null) Pile -= dt / 90;
                if (Pile <= 0 || land.Heights[CellAt(Px, Pz)] < 2) Pile = 0;
                else { double k = Math.Min(1, Pile) * (F != null ? 1 : Math.Min(1, Pile * 5)), w = .4 + .6 * k; Heap.Put(M4.T(Px, Py, Pz), M4.RY(K * 1.3), M4.S(w, .3 + .7 * k, w)); }
            }
            // the tufts fall onto it
            Wool.N = 0; if (!Array.Exists(Tufts, p => p.A < p.L)) return;
            foreach (var p in Tufts)
            {
                double size = 0;
                if (p.A < p.L) { p.A += dt; p.Vy -= 4 * dt; p.X += p.Vx * dt; p.Z += p.Vz * dt; p.Y = Math.Max(p.Y0 + .03, p.Y + p.Vy * dt); size = Math.Min(1, (p.L - p.A) * 6); }
                Wool.Add(M4.Xyz(p.X, p.Y, p.Z, p.A * 5, p.A * 3, 0, Math.Max(size, .0001)));
            }
        }

        void Work(double dt)
        {
            var f = F; var h = Ewe; if (St == "go" && Arr) { St = "kneel"; U = 0; Sx = f.X; Sz = f.Z; }
            if (Gone || h == null || h.B == null || !h.Ok || (St == "go" ? Lost(dt) : f.State != "idle")) { Finish(false); return; }
            Folk.Drawn(f, out gx, out gy, out gz);
            h.Tx = h.X; h.Tz = h.Z; h.Wait = Math.Max(h.Wait, 2); if (St == "go") return;   // the sheep waits
            U += dt; double e = U, sx = Math.Cos(h.Rot), sz = -Math.Sin(h.Rot), ground = land.StandY(h.X, h.Z), kx = h.X + sx * .3, kz = h.Z + sz * .3;   // sx, sz: the sheep's right side
            Px = h.X - sx * .3 + Math.Sin(h.Rot) * -.05; Pz = h.Z - sz * .3 + Math.Cos(h.Rot) * -.05; Py = land.StandY(Px, Pz); f.Rot = Math.Atan2(-sx, -sz);
            if (e < .6) { double k = e / .6; f.X = Sx + (kx - Sx) * k; f.Z = Sz + (kz - Sz) * k; f.SitY = -.07 * k; f.RotX = .3 * k; }
            else if (e < 9)
            {
                St = "shear"; f.X = kx; f.Z = kz; f.SitY = -.07; int n = (int)Math.Floor((e - .6) / .42); f.RotX = .3 + (Reduced ? 0 : Math.Sin(e * 2.1) * .06);
                if (n != Beat)
                {
                    Beat = n; Snips++; Pile = Math.Min(1, Pile + .06);
                    if (!Reduced) { double a = Rand() * 6.283, y = ground + .18 + Rand() * .08, tx = Px + (Rand() - .5) * .1, tz = Pz + (Rand() - .5) * .1; Fly(h.X + Math.Sin(a) * .08, y, h.Z + Math.Cos(a) * .12, tx, tz, Py); }
                    if (NearCam(CellAt(h.X, h.Z))) Beep(2600, .035, .004, "square", 2200);
                }
                Shears.Put(M4.Yxz(gx, gy, gz, f.RotX, f.Rot, f.RotZ), M4.T(.06, .2, .16), M4.RY(Reduced ? 0 : Math.Sin(e * 14) * .25));
            }
            else if (e < 9.6)
            {
                double k = (e - 9) / .6; f.SitY = -.07 * (1 - k); f.RotX = .3 * (1 - k); if (St == "done") return;
                St = "done"; Pile = 1; h.Shorn = 1; if (Reduced) return;
                for (int n = 0; n < 5; n++) { double a = Rand() * 6.283; Fly(h.X, ground + .2, h.Z, h.X + Math.Sin(a) * .3, h.Z + Math.Cos(a) * .3, ground); }
            }
            else Finish(true);
        }
    }
}
