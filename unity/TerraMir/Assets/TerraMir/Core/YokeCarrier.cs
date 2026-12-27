// Water on a yoke (step U589), the prototype's updateYoke114 (YK, ykSrc, ykStart): by day (eve under .5), not in rain over .3, the camera within
// 40. The source: the nearest well within 14 of the view (it counts 6 nearer) or a free cell of the shore, with a house within 16. The nearest
// free resident takes a yoke with two buckets: go → fill 2.6 s (bends to the water, the buckets fill at 1.2 s) → carry (to the house, the
// buckets swing) → pour 1.6 s → off. The first trip goes in the chronicle, with a message. The sounds are not ported. Looks only.
using System;

namespace TerraMir.Core
{
    public sealed class YokeCarrier : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "fill", "carry", "pour" };
        const int WELL = 13;                           // the decor
        protected override string Hook => "yoke";
        protected override double Patience => 70;
        public double Wx, Wz; public bool Well, Full;  // the water; the buckets are full
        Building house; double gx, gy, gz;
        public readonly Part Yoke, Water;

        public YokeCarrier(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 114) : base(land, lands, sites, folk, seed)
        {
            Cool = 45; Yoke = NewPart("rs_yk_yoke", 1, false); Water = NewPart("rs_yk_water", 1, false);
        }

        public bool Ok() => EveNow < .5 && !(Wet > .3);

        public bool Start(bool any)
        {
            if (St != "off" || !any && CamDist() > 40) return false;
            int src = -1; double bd = 1e9; bool well = false;   // ykSrc
            for (int c = 0; c < land.Obj.Length; c++)
            {
                if (Hyp(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) >= 20) continue;   // the far ones first: whether a cell is free costs more (step U955)
                bool o = land.Obj[c] == WELL, sh = !o && folk.IsShore(c); if (!o && !sh || lands.Hidden(c) || Held(c) || sh && (land.Bld[c] != 0 || land.Obj[c] != 0 || land.StairCell[c] != 0 || land.BridgeAt[c] != 0)) continue;
                double d = Hyp(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) - (o ? 6 : 0); if (d < bd && d < 14 && Hid(c)) d += 8; if (d < bd && d < 14) { bd = d; src = c; well = o; }
            }
            if (src < 0) return false;
            int si = src % land.W, sj = src / land.W; Building hb = null; double hd = 1e9;
            foreach (var b in sites.List) { if (b.T != "house" || !b.Done || lands.Hidden(land.Idx(b.I, b.J))) continue; double d = Hyp(b.I + 1 - si, b.J + 1 - sj); if (d < hd && d < 16) { hd = d; hb = b; } }
            if (hb == null) return false;
            var f = Nearest(si + .5, sj + .5, 30); if (f == null) return false;
            var way = folk.BfsPath(folk.CellOf(f), x => well ? Math.Abs(x % land.W - si) + Math.Abs(x / land.W - sj) == 1 && land.Obj[x] == 0 && land.Bld[x] == 0 && land.Heights[x] >= 2 : x == src, folk.Steps(40)); if (way == null || way.Count > 40) return false;
            house = hb; Well = well; Full = false; X = Wx = si + .5; Z = Wz = sj + .5;
            if (!well)
            {
                double wx = 0, wz = 0; int n = 0; foreach (var q in DIRS) { int i = si + q[0], j = sj + q[1]; if (land.Inb(i, j) && sites.WaterAt(land.Idx(i, j))) { wx += q[0]; wz += q[1]; n++; } }
                if (n > 0) { Wx = si + .5 + wx / n * .8; Wz = sj + .5 + wz / n * .8; }
            }
            Call(f, way, src); return true;
        }
        void Finish(bool ok)                           // ykFinish
        {
            Free(.6, 1); if (ok) Tell("yoke1", "Житель несёт воду на коромысле");   // «Житель впервые принёс воду в вёдрах на коромысле»
            F = null; house = null; St = "off"; Full = false; Hide();
        }

        public override void Update(double dt, double t)
        {
            if (St == "off") { if (Ok() && (Cool -= dt) <= 0) Cool = Start(false) ? 70 + Rand() * 50 : 12; return; }
            var f = F; bool walking = St == "go" || St == "carry"; if (Gone || house == null || !house.Done || !sites.List.Contains(house) || walking && Lost(dt) || !walking && f.State != "idle") { Finish(false); return; }
            Folk.Drawn(f, out gx, out gy, out gz);
            if (walking && Arr) { Arr = false; W = 0; U = 0; St = St == "go" ? "fill" : "pour"; }
            else if (!walking)
            {
                bool fill = St == "fill"; U += dt; f.Rot = Math.Atan2((fill ? Wx : house.I + 1) - f.X, (fill ? Wz : house.J + 1) - f.Z); f.RotX = Reduced ? 0 : .28 * Math.Sin(Math.Min(1, U / (fill ? 2.6 : 1.6)) * Math.PI);
                if (fill)
                {
                    if (U > 1.2 && !Full) { Full = true; if (NearCam(CellAt(f.X, f.Z))) { Beep(420, .25, .012, "sine", 260); Beep(520, .2, .008, "sine", 330, .15); } }
                    if (U > 2.6)
                    {
                        f.RotX = 0; var b = house; var way = folk.BfsPath(folk.CellOf(f), x => { int i = x % land.W, j = x / land.W; return i >= b.I - 1 && i <= b.I + 2 && j >= b.J - 1 && j <= b.J + 2 && land.Bld[x] == 0 && land.Heights[x] >= 2; });
                        if (way == null || way.Count > 40) { Finish(false); return; }
                        St = "carry"; W = 0; folk.Send(f, way, Hook);
                    }
                }
                else { if (U > .8 && Full) { Full = false; if (NearCam(CellAt(f.X, f.Z))) Beep(300, .35, .01, "triangle", 180); } if (U > 1.6) { Finish(true); return; } }
            }
            var m = M4.Yxz(gx, gy, gz, f.RotX * .6, f.Rot, walking && !Reduced ? Math.Sin(t * 7.5 + f.Ph) * .07 : 0);   // on the shoulders
            Hide(); Yoke.Add(m); if (Full) Water.Add(m);
        }
    }
}
