// Rinsing the laundry at a low bank (step U590), the prototype's updateWash116 (WS, wsStart): by day (eve under .5), not in rain over .3, the camera
// within 40; one of the eight low bank cells nearest to the view, within 12. The nearest free resident comes: go → wash 17.2 s: down on its
// knees by the water (.6 s), rinses a cloth from side to side (rings on the water), beats it with a paddle on a flat stone, rinses and beats
// again, up → off. The first wash goes in the chronicle, with a message. The sounds are not ported. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class ClothRinser : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "wash" };
        protected override string Hook => "wash";
        public Action<double, double> Ripple;          // a ring on the water
        public double A; public int Beats, Rinses;     // the turn to the water
        double ax, az; int beat = -1, ring = -1, rinse = -1;
        public readonly Part Cloth, Paddle, Stone, Basket;

        public ClothRinser(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 116) : base(land, lands, sites, folk, seed)
        {
            Cool = 50; Cloth = NewPart("rs_ws_cloth", 1, false); Paddle = NewPart("rs_ws_paddle", 1, false); Stone = NewPart("rs_ws_stone", 1, false); Basket = NewPart("rs_ws_basket", 1, false);
        }

        public bool Ok() => EveNow < .5 && !(Wet > .3);

        public bool Start(bool any)
        {
            if (St != "off" || !any && CamDist() > 40) return false;
            var L = new List<double[]>();
            for (int c = 0; c < land.Obj.Length; c++) { double d = Hyp(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()); if (d < (any ? 30 : 12) && Bank(c)) L.Add(new[] { d, c }); }
            for (int a = 1; a < L.Count; a++) { var v = L[a]; int p = a - 1; while (p >= 0 && L[p][0] > v[0]) { L[p + 1] = L[p]; p--; } L[p + 1] = v; }   // the nearest first, equals as they came
            SeenFirst(L, 8, s => (int)s[1]);
            for (int k = 0; k < L.Count && k < 8; k++)
            {
                int c = (int)L[k][1]; var f = Nearest(c % land.W + .5, c / land.W + .5, 30); if (f == null) return false;
                var way = WayTo(f, c); if (way == null) continue;
                X = c % land.W + .5; Z = c / land.W + .5; A = Sandpipers.WaterRot(land, sites, c); beat = ring = rinse = -1; Call(f, way, c); return true;
            }
            return false;
        }
        void Finish(bool ok)                           // wsFinish
        {
            Free(.6, 1); if (ok) Tell("wash1", "Житель полощет бельё у воды");   // «Житель впервые полоскал бельё у воды и выбивал его вальком»
            F = null; St = "off"; Hide();
        }

        public override void Update(double dt, double t)
        {
            if (St == "off") { if (Ok() && (Cool -= dt) <= 0) Cool = Start(false) ? 80 + Rand() * 60 : 12; return; }
            var f = F; if (St == "go" ? Lost(dt) || !Bank(C) : Gone || f.State != "idle") { Finish(false); return; }
            if (St == "go") { if (!Arr) return; Arr = false; St = "wash"; U = 0; ax = f.X; az = f.Z; }
            Hide(); U += dt; double e = U, sx = Math.Sin(A), sz = Math.Cos(A), k0 = Math.Min(1, e / .6), wy = WaterY(), rx = -sz, rz = sx;
            f.X = ax + (X + sx * .12 - ax) * k0; f.Z = az + (Z + sz * .12 - az) * k0; f.SitY = -.07 * k0; f.Rot = A;
            bool beats = e >= 6.6 && e < 9.4 || e >= 13.8 && e < 16.6, rinses = !beats && e >= .6 && e < 16.6;
            double tx = X + sx * .42 + rx * .17, tz = Z + sz * .42 + rz * .17, ty = Math.Max(land.StandY(tx, tz), wy) + .02, wx = tx + TerraMath.Wdx(tx, tz), wz = tz + TerraMath.Wdz(tx, tz); Stone.Add(M4.Mul(M4.T(wx, ty, wz), M4.RY(A)));
            double bx = X - rx * .26 - sx * .1, bz = Z - rz * .26 - sz * .1; Basket.Add(M4.Mul(M4.T(bx + TerraMath.Wdx(bx, bz), land.StandY(bx, bz), bz + TerraMath.Wdz(bx, bz)), M4.RY(A + .4)));
            if (rinses)
            {
                double q = e < 6.6 ? (e - .6) / 2 : (e - 9.4) / 2.2; int n = (int)Math.Floor(q); double u = q - n, side = Math.Sin(u * Math.PI * 2) * .14, dip = Math.Sin(u * Math.PI); f.RotX = Reduced ? .4 : .4 + .12 * dip;
                double cx = X + sx * .62 + rx * side, cz = Z + sz * .62 + rz * side; Cloth.Add(M4.Mul(M4.T(cx + TerraMath.Wdx(cx, cz), wy + .012 + (1 - dip) * .04, cz + TerraMath.Wdz(cx, cz)), M4.RY(A + side * 1.5)));
                int key = (int)Math.Floor(e / .55); if (key != ring) { ring = key; Ripple?.Invoke(cx, cz); if (n != rinse) { rinse = n; Rinses++; if (NearCam(C)) Beep(520, .22, .005, "sine", 300); } }
            }
            else if (beats)
            {
                double q = (e < 9.4 ? e - 6.6 : e - 13.8) / .7, u = q - Math.Floor(q), up = u < .6 ? Math.Sin(u / .6 * Math.PI / 2) : 1 - (u - .6) / .4; f.RotX = Reduced ? .35 : .3 + .1 * (1 - up); Cloth.Add(M4.Mul(M4.T(wx, ty + .035, wz), M4.RY(A + .3)));
                double hx = f.X + sx * .1 + rx * .08, hz = f.Z + sz * .1 + rz * .08;   // the hands; the paddle swings from up there down on the cloth
                Paddle.Add(M4.Mul(M4.Look(new[] { hx + TerraMath.Wdx(hx, hz), land.StandY(f.X, f.Z) + f.SitY + .2, hz + TerraMath.Wdz(hx, hz) }, new[] { wx, ty + .06 + up * .42, wz }), M4.RY(Math.PI)));
                int key = (int)Math.Floor((e < 9.4 ? 0 : 100) + q); if (u >= .6 && key != beat) { beat = key; Beats++; if (NearCam(C)) Beep(150, .09, .03, "sine", 95); if (!Reduced && Beats % 2 == 0) Ripple?.Invoke(tx, tz); }
            }
            else f.RotX = .25;
            if (e > 17.2) Finish(true);
        }
    }
}
