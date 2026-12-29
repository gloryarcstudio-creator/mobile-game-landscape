// Laundry on a line (step U584), the prototype's updateLaundry128 (LD, ldStart, ldItems): in the summer by day (eve under .45), dry, the camera
// within 40. The place: the cell of the ring round a finished house within 11 of the view that is nearest to it (+3 on a path), not
// before the door; the line runs along the wall. The nearest free resident brings a basket: go → hang (a piece every 1.4 s, five of them, walking
// along the line on the camera's side) → leave (home, with the basket) → dry 70–110 s, the pieces flap in the wind → back (whoever is free
// comes) → take (a piece every 1.1 s, from the other end) → home → off. When rain starts someone comes at once; when nobody can for 200 s it is
// gone. The first laundry goes in the chronicle, with a message, later ones have a message now and then; so does laundry saved from the
// rain. The sounds are not ported. Looks only.
// Step U1094: from revision 455 on it is a rope with a sheet, a shirt, trousers, a dress and a towel (Core/Washday).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Laundry : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "hang", "leave", "dry", "back", "take", "home" };
        static readonly double[][] COL = Array.ConvertAll(new[] { 0xf3f1ea, 0x5b8fd0, 0xd8473c, 0xf1d36a, 0xe9e6dc }, Evening.Lin);
        static readonly double[][] SIZE = { new[] { 1.6, 1.25 }, new[] { 1, 1.0 }, new[] { .85, 1.1 }, new[] { .8, .75 }, new[] { 1.1, .9 } };
        static readonly double[] AT = { -.27, -.1, .04, .17, .3 };
        protected override string Hook => "laundry";
        protected override double Patience => 70;
        public readonly double[] Hung = new double[5];   // how much of each piece hangs
        public double Side = 1, Left, Since, Retry; public bool Rain;   // the side they work from; to the next visit, since it hangs, to the next try
        Building home;
        public readonly Part Line, Piece, Basket; public readonly Part[] Wash;

        public Laundry(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 128) : base(land, lands, sites, folk, seed)
        {
            Cool = 70; Line = NewPart("rs_ld_line", 1, true); Piece = NewTinted("rs_ld_item", 5, true); Basket = NewPart("rs_ld_basket", 1, false); if (land.ArtRevision >= 455) Wash = Array.ConvertAll(Herds.WASHING, n => NewPart(n, 1, true));
        }

        public bool Ok() => EveNow < .45 && !(Wet > .05);   // ldOk

        public bool Start(bool any)
        {
            if (St != "off" || !any && CamDist() > 40) return false;
            double tx = CamX(), tz = CamZ(), bd = 1e9; Building best = null; int c = -1;
            foreach (var b in sites.List)
            {
                if (b.T != "house" || !b.Done || lands.Hidden(land.Idx(b.I, b.J))) continue;
                double dh = Hyp(b.I + 1 - tx, b.J + 1 - tz); if (dh > (any ? 16 : 11)) continue;
                for (int j = b.J - 1; j <= b.J + 2; j++)
                    for (int i = b.I - 1; i <= b.I + 2; i++)
                    {
                        if (!land.Inb(i, j)) continue;
                        int x = land.Idx(i, j); if (!sites.InRing(x, b) || j == b.J + 2 && (i == b.I || i == b.I + 1)) continue;
                        if (land.Heights[x] < 2 || land.Obj[x] != 0 || land.Bld[x] != 0 || land.StairCell[x] != 0 || land.BridgeAt[x] != 0 || lands.Hidden(x) || land.Rock[x] != 0 || Held(x)) continue;
                        double d = dh + (land.Path[x] != 0 ? 3 : 0) + Hyp(i + .5 - tx, j + .5 - tz) * .3; if (d < bd && Hid(x)) d += 20; if (d < bd) { bd = d; best = b; c = x; }
                    }
            }
            if (best == null) return false;
            double cx = c % land.W + .5, cz = c / land.W + .5; var f = Nearest(cx, cz, 30); if (f == null) return false;
            var way = WayTo(f, c); if (way == null) return false;
            home = best; X = cx; Z = cz; Gy = land.StandY(cx, cz); Ry = Math.Abs(cx - (best.I + 1)) > Math.Abs(cz - (best.J + 1)) ? Math.PI / 2 : 0;
            Left = Since = Retry = 0; Rain = false; Array.Clear(Hung, 0, 5); Side = (CamPX() - X) * Math.Sin(Ry) + (CamPZ() - Z) * Math.Cos(Ry) >= 0 ? 1 : -1; Call(f, way, c); return true;
        }

        bool Hangs => Array.Exists(Hung, q => q > 0);
        // ldFinish: the resident is let go; what hangs stays for the next one, unless all is over
        void Finish(bool all)
        {
            if (F != null) Free(.6, 1);
            F = null; Basket.N = 0;
            if (all || !Hangs) { St = "off"; C = -1; home = null; Array.Clear(Hung, 0, 5); Hide(); } else { St = "dry"; Left = Math.Min(Left, 6); Retry = 0; }
        }
        void Drying() { F = null; St = "dry"; Left = 70 + Rand() * 40; Since = 0; }
        void Walk(string st, List<int> way) { St = st; Arr = false; W = 0; folk.Send(F, way, Hook); }
        bool Home(string st)                           // ldWalkHome: to another cell by the house
        {
            var way = folk.BfsPath(folk.CellOf(F), x => sites.InRing(x, home) && x != C && land.Obj[x] == 0 && land.Heights[x] >= 2, folk.Steps(40)); if (way == null || way.Count > 40) return false;
            Walk(st, way); return true;
        }
        bool Back()                                    // ldBack: somebody comes for the laundry
        {
            var f = Nearest(X, Z, 30); if (f == null) return false;
            var way = WayTo(f, C); if (way == null) return false;
            F = f; Walk("back", way); return true;
        }

        void Draw(double t)                            // ldItems
        {
            Line.Add(M4.Xyz(X + TerraMath.Wdx(X, Z), Gy, Z + TerraMath.Wdz(X, Z), 0, Ry, 0));
            if (Wash != null) land.Around.Tell(null, X + TerraMath.Wdx(X, Z), Gy, Z + TerraMath.Wdz(X, Z), Math.Cos(Ry), -Math.Sin(Ry), Herds.ROPE_END, .07);      // step U1100: nobody stands in the line, and whoever comes along goes round its posts
            double c = Math.Cos(Ry), s = Math.Sin(Ry), wind = Math.Min(1.2, Wind), along = Math.Sin(WindA()) * s + Math.Cos(WindA()) * c, wx = TerraMath.Wdx(X, Z), wz = TerraMath.Wdz(X, Z);
            for (int k = 0; k < 5; k++)
            {
                double q = Hung[k]; if (q <= .01) continue;
                double turn = -(along * wind * .6 + Math.Sin(t * (3 + k * .4) + k * 1.7) * (.06 + .22 * wind) * (Reduced ? .3 : 1)) * q;
                if (Wash != null)
                {
                    double low = (Herds.Rope(AT[k] + .02) - Herds.Rope(AT[k] - .02)) / .04, twist = .16 * wind * Math.Sin(t * 1.9 + k * 2.3) * (Reduced ? .3 : 1) * q;
                    Wash[k].Put(M4.T(X + c * AT[k] + wx, Gy + Herds.Rope(AT[k]), Z + -s * AT[k] + wz), M4.RY(Ry), M4.RZ(Math.Atan(low)), M4.RX(turn), M4.RY(twist), M4.S(.55 + .45 * q, q, .55 + .45 * q)); continue;
                }
                Piece.In(COL[k]).Put(M4.Yxz(X + c * AT[k] + wx, Gy + .47 + (1 - q) * .06, Z + -s * AT[k] + wz, turn, Ry, 0), M4.S(SIZE[k][0] * q, SIZE[k][1] * q, 1));
            }
        }

        public override void Update(double dt, double t)
        {
            Hide(); if (St == "off") { if (Ok() && (Cool -= dt) <= 0) Cool = Start(false) ? 140 + Rand() * 80 : 25; return; }
            bool rain = Wet > .12; if (home == null || !home.Done || land.Obj[C] != 0 || land.Bld[C] != 0 || lands.Hidden(C)) { Finish(true); return; }
            Draw(t);
            if (St == "dry")
            {
                Left -= dt; Since += dt; if (rain && !Rain) { Rain = true; Left = 0; Retry = 0; }
                if (Left <= 0 && (Retry -= dt) <= 0) { Retry = 3; if (!Back() && Since > 200) Finish(true); }
                return;
            }
            var f = F; bool walking = St == "go" || St == "leave" || St == "back" || St == "home"; if (walking) W += dt;
            if (Gone || W > Patience || walking && !Arr && f.Next != Hook || !walking && f.State != "idle" || St == "go" && rain) { Finish(false); return; }
            if (rain && !Rain && Hangs) Rain = true;
            if (walking && Arr)
            {
                Arr = false; W = 0; U = 0;
                if (St == "go") { St = "hang"; f.Wait = 99; }
                else if (St == "back") { St = "take"; f.Wait = 99; }
                else if (St == "leave") { Free(.6, 1); Drying(); Retry = 0; return; }
                else { if (Rain) Tell("laundry2", "Житель снял бельё до дождя"); Finish(true); return; }   // «Житель успел снять бельё до дождя»
            }
            double c = Math.Cos(Ry), s = Math.Sin(Ry);
            if (St == "hang" || St == "take")
            {
                bool hang = St == "hang"; U += dt; double each = hang ? 1.4 : 1.1; int k0 = (int)Math.Min(4, Math.Max(0, Math.Floor((U - .3) / each))), k = hang ? k0 : 4 - k0; double p = Math.Min(1, Math.Max(0, (U - .3 - k0 * each) / each));
                double gx = X + c * AT[k] + s * Side * .21, gz = Z + -s * AT[k] + c * Side * .21, mv = Math.Min(1, dt * 6); f.X += (gx - f.X) * mv; f.Z += (gz - f.Z) * mv; f.Rot = Math.Atan2(-s * Side, -c * Side); f.RotX = p > .25 && p < .8 ? -.14 : 0;
                if (p > .7 && p - dt / each <= .7 && NearCam(C)) Beep(hang ? 1500 : 1250, .03, .003, "square");
                double q = Math.Min(1, Math.Max(0, (p - .35) / .4)); Hung[k] = hang ? Math.Max(Hung[k], q) : Math.Min(Hung[k], 1 - q);
                double bs = hang ? -.44 : .44; Basket.Add(M4.Xyz(X + c * bs + s * Side * .26 + TerraMath.Wdx(X, Z), Wash != null ? land.StandY(X + c * bs + s * Side * .26, Z - s * bs + c * Side * .26) : Gy, Z + -s * bs + c * Side * .26 + TerraMath.Wdz(X, Z), 0, Ry, 0));
                if (!(U > .3 + 5 * each + .2)) return;
                f.RotX = 0; bool near = NearCam(C);
                if (hang)
                {
                    for (int n = 0; n < 5; n++) Hung[n] = 1;
                    if (ChronOnce == null || ChronOnce("laundry1") || near && Rand() < .3) Say("Житель развешивает бельё");   // «Жители впервые развесили бельё сушиться на верёвке»
                    if (!Home("leave")) { f.Wait = Math.Min(f.Wait, 1); Drying(); }
                }
                else { Array.Clear(Hung, 0, 5); Piece.N = 0; if (!Home("home")) Finish(true); }
                return;
            }
            Folk.Drawn(f, out double x, out double y, out double z); Basket.Put(M4.T(x, y, z), M4.RY(f.Rot), M4.T(0, .16, .13));   // in its hands
        }
    }
}
