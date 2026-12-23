// Milking the farm's cow (step U595), the prototype's updateMilk122 (MK, mkStart, mkSpot): by day (eve under .6), not in rain or a storm over .3,
// the camera within 40; also 25..40 s after dawn, and soon after dusk begins. One of the two cows nearest to the view (within 15): the nearest
// free resident within 30 of it walks to the nearest cell of the meadow round it with room for the cow .34 beside, across the view; the cow walks
// there too, stands and turns its flank. go → milk 15 s (the resident sits on a stool, the milk squirts by turns from two teats every .32 s and
// rises in the pail) → carry: the pail goes to the farm in the hand → off. The first milking near the view goes in the chronicle, with a message.
// The squirts' sound is not ported, its random is kept. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class FarmMilking : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "milk", "carry" };
        protected override string Hook => "milk";
        public Cow Cow; public double Mx, Mz, Lvl, Dawn = -1, WasEve; public int Sq, Squirts;   // its cow; the middle of the cell; how full the pail is; to the dawn's try (−1: none); the evening last frame; the squirt it is at, all of them
        readonly Cows cows; readonly Flock flock; bool told;
        public readonly Part Pail, Milk, Stool, Stream;
        sealed class Room { public int C; public double K, Tx, Tz; }

        public FarmMilking(LandShape land, Lands lands, Construction sites, Folk folk, Cows cows, Flock flock, int seed = 122) : base(land, lands, sites, folk, seed)
        {
            this.cows = cows; this.flock = flock; Cool = 90;
            Pail = NewPart("rs_mk_pail", 1, false); Milk = NewPart("rs_mk_milk", 1, false); Stool = NewPart("rs_mk_stool", 1, false); Stream = NewPart("rs_mk_stream", 1, false, 0xfbfaf4);
        }

        bool Want() => EveNow < .6 && !(Wet > .3);     // mkWant
        bool Meadow(double x, double z, Cow h) => flock.Land(CellAt(x, z), h.B);   // sheepLand
        bool Line(Cow h, double x, double z) { for (int q = 1; q <= 6; q++) if (!Meadow(h.X + (x - h.X) * q / 6, h.Z + (z - h.Z) * q / 6, h)) return false; return true; }

        public bool Start(bool any)
        {
            if (St != "off" || !any && CamDist() > 40) return false;
            double tx = CamX(), tz = CamZ(); var herd = cows.List.FindAll(h => h.B != null && h.Ok && h.Milk == 0 && (any || Hyp(h.X - tx, h.Z - tz) < 15)); Sort(herd, (a, b) => Hyp(a.X - tx, a.Z - tz) - Hyp(b.X - tx, b.Z - tz));
            var u = ToCam(); double ux = u[1], uz = -u[0];   // across the view
            for (int n = 0; n < herd.Count && n < 2; n++)
            {
                var h = herd[n]; int ci = (int)Math.Floor(h.X), cj = (int)Math.Floor(h.Z); var rooms = new Dictionary<int, Room>();
                for (int j = cj - 4; j <= cj + 4; j++)
                    for (int i = ci - 4; i <= ci + 4; i++)
                    {
                        if (!land.Inb(i, j)) continue;
                        int c = land.Idx(i, j); if (land.Obj[c] != 0 || !flock.Land(c, h.B)) continue;
                        for (int sg = 1; sg >= -1; sg -= 2)
                        {
                            double x = i + .5 + ux * sg * .34, z = j + .5 + uz * sg * .34; if (!Meadow(x, z, h) || !Line(h, x, z)) continue;
                            rooms[c] = new Room { C = c, Tx = x, Tz = z }; break;
                        }
                    }
                if (rooms.Count == 0) continue;
                Folk.Person f = null; double fd = 30; foreach (var p in folk.People) { if (!folk.SceneFree(p)) continue; double d = Hyp(p.X - h.X, p.Z - h.Z); if (d < fd) { fd = d; f = p; } }
                if (f == null) return false;
                var way = folk.Search(folk.CellOf(f), x => rooms.ContainsKey(x), land.Idx((int)h.X, (int)h.Z), 6); if (way == null || way.Count > 40) continue;
                if (!rooms.TryGetValue(way.Count > 0 ? way[way.Count - 1] : folk.CellOf(f), out var room)) continue;
                Cow = h; Mx = room.C % land.W + .5; Mz = room.C / land.W + .5; Lvl = 0; h.Milk = 1; h.Tx = room.Tx; h.Tz = room.Tz; Call(f, way, room.C); return true;
            }
            return false;
        }

        void End()                                     // mkFinish
        {
            Free(.6, 1); if (Cow != null) Cow.Milk = 0;
            F = null; Cow = null; St = "off"; Hide();
        }

        public override void Update(double dt, double t)
        {
            double eve = EveNow; if (WasEve > .35 && eve <= .35 && eve < WasEve) Dawn = 25 + Rand() * 15;
            if (WasEve < .3 && eve >= .3 && WasEve < eve && St == "off") Cool = Math.Min(Cool, 5 + Rand() * 10);
            WasEve = eve;
            if (St == "off")
            {
                Hide(); bool ok = Want();
                if (Dawn >= 0) { Dawn -= dt; if (Dawn < 0) { Dawn = -1; if (ok && Start(false)) Cool = 200 + Rand() * 100; } return; }
                if (ok && (Cool -= dt) <= 0) Cool = Start(false) ? 200 + Rand() * 100 : 20;
                return;
            }
            var f = F; var h = Cow; W += dt;
            if (Gone || h == null || h.B == null || !h.Ok || W > 90 || (St == "go" && !Arr && f.State != "idle" || St == "carry" && !Arr) && f.Next != Hook || St == "milk" && f.State != "idle") { End(); return; }
            double r = h.Rot, sx = Math.Cos(r), sz = -Math.Sin(r), bx = h.X - Math.Sin(r) * .09, bz = h.Z - Math.Cos(r) * .09, face = r - Math.PI / 2, gy = land.StandY(h.X, h.Z);   // mkSpot: the flank
            if (St == "go")
            {
                Hide(); if (h.Milk != 2) { if (h.Milk != 1 || W > 40) End(); return; }
                double da = Wrap(Math.Atan2(-(Mz - h.Z), Mx - h.X) - h.Rot); h.Rot += da * Math.Min(1, dt * 2.5);
                if (!Arr || Math.Abs(da) > .08) return;
                Arr = false; St = "milk"; U = 0; Sx = f.X; Sz = f.Z;
            }
            if (St == "milk") { Squirt(dt, gy, bx + sx * .34, bz + sz * .34, bx + sx * .1, bz + sz * .1, face); if (St == "off") return; }
            if (St != "carry") return;
            if (Arr) { End(); return; }
            Hide(); Folk.Drawn(f, out double x, out double y, out double z); var m = M4.Mul(M4.Yxz(x, y, z, 0, f.Rot, 0), M4.T(.15, .08, 0)); Pail.Add(m); Milk.Add(M4.Mul(m, M4.T(0, .067, 0)));
        }

        // the milking: the resident sits at (ax, az), the pail stands at (qx, qz) under the udder
        void Squirt(double dt, double gy, double ax, double az, double qx, double qz, double face)
        {
            var f = F; U += dt; double e = U, k = Math.Min(1, e / .5), sk = k * k * (3 - 2 * k);
            f.X = Sx + (ax - Sx) * sk; f.Z = Sz + (az - Sz) * sk; f.Rot = face; f.SitY = -.1 * sk; f.RotX = e > .6 && e < 14.4 ? .28 : 0;
            bool legs = land.ArtRevision >= 455; double back = .07; if (legs) { f.X += Math.Sin(face) * .05 * sk; f.Z += Math.Cos(face) * .05 * sk; f.SitY = .035 * sk; back = 0; }   // step U726: people with legs sit on a low stool, a little nearer
            var seat = M4.Yxz(f.X - Math.Sin(face) * back + TerraMath.Wdx(f.X, f.Z), land.StandY(f.X, f.Z), f.Z - Math.Cos(face) * back + TerraMath.Wdz(f.X, f.Z), 0, face, 0); Hide(); Stool.Add(legs ? M4.Mul(seat, M4.S(1, .55, 1)) : seat);
            double px = qx + TerraMath.Wdx(qx, qz), pz = qz + TerraMath.Wdz(qx, qz), py = land.StandY(qx, qz); Pail.Add(M4.Yxz(px, py, pz, 0, face, 0));
            int teat = 0;
            if (e > .8 && e < 14.2)
            {
                double s = (e - .8) / .32; int q = (int)Math.Floor(s); if (q != Sq) { Sq = q; Squirts++; if (NearCam(C)) Beep(2600 + Rand() * 500, .07, .0016, "sawtooth", 1500); }
                teat = s % 1 < .6 ? 1 + Sq % 2 : 0; Lvl = Math.Min(1, (e - .8) / 13.4);
            }
            double my = py + .012 + .055 * Lvl; if (Lvl > .02) Milk.Add(M4.T(px, my, pz));
            if (teat != 0) { double top = gy + .135, ox = teat == 1 ? .018 : -.018; Stream.Add(M4.Mul(M4.T(px + Math.Cos(face) * ox, top, pz - Math.Sin(face) * ox), M4.S(1, Math.Max(.01, top - my), 1))); }
            if (!told && e > 3 && NearCam(C)) { told = true; Tell("milk1", "Житель доит корову"); }   // «На ферме впервые подоили корову»
            if (!(e > 15)) return;
            f.SitY = 0; f.RotX = 0; Stool.N = 0; Stream.N = 0; Cow.Milk = 0; var b = Cow.B;
            var way = folk.BfsPath(folk.CellOf(f), x => { int i = x % land.W, j = x / land.W; return i >= b.I - 1 && i <= b.I + 2 && j >= b.J - 1 && j <= b.J + 2 && land.Bld[x] == 0 && land.Heights[x] >= 2; });
            if (way == null || way.Count > 40) { End(); return; }
            St = "carry"; Arr = false; W = 0; folk.Send(f, way, Hook);
        }
    }
}
