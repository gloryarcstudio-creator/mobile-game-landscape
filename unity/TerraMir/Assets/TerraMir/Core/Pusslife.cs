// Step U1275: one of the village's cats sits on a little mat and lets itself be stroked (rules: Core/Purring, models: Core/Pussware, hair: Core/Pussfur, Runtime/PussView). Its head goes into the hand, its eyes shut, its tail says what it thinks, and when it is content it treads.
// The cat's own frame: its seat in the origin, its nose toward +z, 1 = one unit of the model; the finger is looked for on it with a ray against the same fields of flesh of which the cat is shaped.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Pusslife : Gathering
    {
        public const double SIZE = 1.06, AHEAD = 1.50; const int FAR = 14; const double WAKE = .34;
        public Purring Play { get; private set; } public int Cat => Play == null ? -1 : Play.Cat; public Catbook Book = new Catbook(); public bool Watched; public Action<double, double, double, double, double, double, bool> Flat; public Action<Purring> Finished, Learnt; public Action Minded; public Func<int, Building> Home1;      // Home1: whose cat it is, null: that cat does not live here yet
        readonly Part mat, collar, lamp, flame; readonly Part[] face = new Part[Purring.CATS], eye = new Part[Purring.CATS], charm = new Part[Catbook.CHARMS]; readonly Part pupil, glint; readonly Light glow, halo;
        readonly double[] home = new double[16], body = new double[16], head = new double[16]; readonly double[][] leg = { new double[16], new double[16] }, ear = { new double[16], new double[16] }, lid = { new double[16], new double[16], new double[16], new double[16] }; double clock1, dt1;
        public double[] Home => home; public double[] Body => body; public double[] Head => head; public double[] Leg(int k) => leg[k]; public double[] Ear(int k) => ear[k]; public double[] Lid(int k) => lid[k]; public double[][] Tail { get; private set; } = Herds.PussCurl(0);      // where each piece is; the legs and ears: 0 on the side of +x; the lids: the two upper ones, then the lower ones
        static readonly Func<double, double, double, double> TRUNK = Herds.PussTrunk(), FORE = Herds.PussFore(), SKULL = Herds.PussSkull();

        protected override string Hook => "puss"; public override string Title => "Погладить кошку";
        public Pusslife(LandShape land, Lands lands, Construction sites, Folk folk) : base(land, lands, sites, folk, 1275)
        {
            mat = NewPart("own_ps_mat", 1, true); for (int k = 0; k < Purring.CATS; k++) { face[k] = NewPart("own_ps_face" + k, 1, false); eye[k] = NewPart("own_ps_eye" + k, 2, false); }
            pupil = NewPart("own_ps_pupil", 2, false); glint = NewPart("own_ps_glint", 2, false); collar = NewTinted("own_ps_collar", 1, false); for (int k = 0; k < Catbook.CHARMS; k++) charm[k] = NewTinted("own_ps_charm" + k, 1, false); lamp = NewPart("own_stl_lamp", 1, true); flame = NewPart("rs_wm_core", 1, false, 0xffd27a); glow = NewLight(0xffb45a, false); glow.Far = 2.4; glow.Walks = true; halo = NewLight(0xffb45a, false); halo.Far = 1.6;
        }
        public bool On => St == "on"; public double Turn => dir; public override bool Takes(int c) => On && c >= 0 && (c == C || c == left); public int CellI { get; private set; } public int CellJ { get; private set; }

        // ---- where: beside its house or before it, else on the nearest free lawn
        public bool Lives(int cat) => Home1?.Invoke(cat) != null; public int Lodgers { get { int n = 0; for (int k = 0; k < Purring.CATS; k++) if (Lives(k)) n++; return n; } }
        public Func<double, double, double, double, double, double, double, double> Sees; bool quick;
        protected override double Blind(int i, int j, int side, int high)
        {
            if (Sees == null || quick || On) return 0; Settle(i, j, side, high, false, 0); Look(out double x, out double y, out double z, out _); double free = double.NegativeInfinity; double up = Tilt(0), far = .80; foreach (double a in new[] { 0, .25, -.25 }) free = Math.Max(free, Sees(x, y + .10, z, Math.Sin(dir + a) * Math.Cos(up), Math.Sin(up), Math.Cos(dir + a) * Math.Cos(up), far) / far); C = left = -1; X = Z = -1e3; return free > .97 ? 0 : 8 + 24 * (1 - Math.Max(0, free));
        }
        bool Place1(Building b, out int i, out int j, out int side)
        {
            i = b.I; j = b.J; side = Flank(b, out double worse); if (side >= 0 && worse < 8) return true; int front = base.Side(b, true); if (front == 0 && Blind(b.I, b.J, 0, land.Heights[land.Idx(b.I, b.J)]) < 8) { side = 0; return true; } if (!Clearing(b.I + 1, b.J + 2, FAR, out i, out j)) return false; side = 0; return true;
        }
        // cat: this one; −1: whoever is not a friend yet, else the next one
        int Whom(int cat) { if (cat >= 0) return Lives(cat) ? cat : -1; int from = On ? Cat + 1 : 0; for (int turn = 0; turn < 2; turn++) for (int k = 0; k < Purring.CATS; k++) { int q = (from + k) % Purring.CATS; if (Lives(q) && (!On || q != Cat) && (turn == 1 || Book.Of[q].Hearts == 0)) return q; } return On ? Cat : -1; }
        public bool Start(int cat)
        {
            cat = Whom(cat); if (cat < 0) return false; var b = Home1(cat); if (On) Stop(); if (!Place1(b, out int i, out int j, out int side)) return false; CellI = i; CellJ = j; Settle(i, j, side, land.Heights[side == 0 ? land.Idx(i, j + 2) : land.Idx(i, j)], false, 0); St = "on"; land.Kept = new[] { X, Z, 3.4 }; Aside(0, AHEAD, 1.7); Out(0, AHEAD + .4, out double ax, out double az); land.Alone = new[] { ax, az, 1.5 };
            Play = new Purring(cat, Book.Of[cat].Known) { Knows = () => { Trill(.9); }, Found = () => { Book.Of[Cat].Known = true; Learnt?.Invoke(Play); }, Minds = () => { Beep(300, .12, .010, "triangle", 190); Minded?.Invoke(); }, Done = () => { Trill(1.1); Finished?.Invoke(Play); } }; yaw = pitch = roll = ox = oy = oz = gx = gy = back = push = 0; shut = .1; wide = .6; held = false; hand = wake = 0; flick = 3; blink = 2; ears[0] = ears[1] = 0; Made(0); return true;
        }
        void Trill(double high) => Voices?.Invoke(high); public Action<double> Voices;      // it says something short
        public void Stop() { if (!On) return; land.Kept = land.Alone = null; St = "off"; C = left = -1; X = Z = -1e3; Play = null; held = false; Hide(); glow.On = halo.On = false; }

        public override void Update(double dt, double t)
        {
            Hide(); clock += dt; clock1 += dt; dt1 = dt; glow.On = halo.On = false; if (St == "off") return; Play.Update(dt); if (!On) return; Moves(dt); Made(t); Draws1(t); Flat?.Invoke(X0, Z0, Math.Cos(dir), Math.Sin(dir), .34, .34, true);
        }
        double X0 { get { Out(0, AHEAD, out double x, out _); return x; } } double Z0 { get { Out(0, AHEAD, out _, out double z); return z; } }

        // ---- how it holds itself
        double yaw, pitch, roll, ox, oy, oz, gx, gy, shut, wide, back, push, lick, flick, blink, blinks, stray, strayX, strayY, tread; readonly double[] ears = new double[2];      // the head: turned, nodded, leant over, out of its place; where the eyes look; how far they are shut, how wide the pupils are; the ears laid back; the body leaning into the hand
        readonly Furhand palm = new Furhand(); public Furhand Palm => palm; double[] at => palm.At; double[] way => palm.Way; double[] wakeAt => palm.WakeAt; double[] wakeWay => palm.WakeWay; double hand { get => palm.Hand; set => palm.Hand = value; } double wake { get => palm.Wake; set => palm.Wake = value; } bool held; readonly double[] tip = { 0, .15, .3 };      // the finger: whether it is down, how hard it lies, where and which way it goes; where it was; the place before the cat under it
        public bool Held1 => held;
        static double Lean(double now, double to, double by) => now + (to - now) * Math.Min(1, by); static double Cl(double x, double a, double b) => Math.Max(a, Math.Min(b, x));
        void Moves(double dt)
        {
            var p = Play; double s = at[0] >= 0 ? 1 : -1, y1 = 0, p1 = 0, r1 = 0, x1 = 0, h1 = 0, z1 = 0, b1 = 0, k1 = 0, e0 = 0, e1 = 0, like = .45 + .55 * p.Warm; bool on = held && p.Spot >= 0;
            double lookX = strayX, lookY = strayY; if ((stray -= dt) < 0) { stray = 1.6 + 2.6 * Rand(); strayX = Rand() < .45 ? 0 : (Rand() - .5) * 1.1; strayY = (Rand() - .45) * .35; }
            if (held) { double dx = tip[0], dy = tip[1] - Herds.PUSSNECK[1] - .035, dz = Math.Max(.05, tip[2] - .05); lookX = Cl(Math.Atan2(dx, dz), -.9, .9); lookY = Cl(Math.Atan2(dy, Math.Sqrt(dx * dx + dz * dz)), -.5, .5); }
            if (p.St == "smell")
            {
                y1 = lookX * .55; p1 = -lookY * .5; if (held) { double near = Cl((tip[2] + .30) / .5, 0, 1); x1 = Cl(tip[0] * .22, -.014, .014) * near; h1 = Cl((tip[1] - .17) * .22, -.012, .010) * near; z1 = .010 * near; } if (p.Smelt > 0 && on) { z1 = .014; if (!Reduced) p1 += .035 * Math.Sin(clock1 * 19) * (.5 + .5 * Math.Sin(clock1 * 5)); }
            }
            else if (p.Cross > .1) { y1 = -s * .30; z1 = -.012; h1 = -.006; b1 = 1; e0 = e1 = .2; }
            else if (on)
            {
                lookX *= .4; lookY *= .4; switch (p.Spot)
                {
                    case Purring.BROW: p1 = .20 * like; h1 = .007 * like; z1 = .004; r1 = -s * .06 * like; e0 = e1 = .35; break;
                    case Purring.EAR: r1 = -s * .30 * like; y1 = s * .16 * like; x1 = s * .007 * like; p1 = .05; if (s > 0) e0 = .8; else e1 = .8; break;
                    case Purring.CHEEK: r1 = s * .20 * like; y1 = -s * .26 * like; x1 = s * .009 * like; p1 = -.07 * like; e0 = e1 = .25; break;
                    case Purring.CHIN: p1 = -.46 * like; h1 = .004; z1 = .006 * like; r1 = s * .07 * like; e0 = e1 = .4; break;
                    case Purring.CHEST: p1 = -.24 * like; y1 = s * .10; k1 = -.25 * s * like; break;
                    case Purring.BACK: y1 = s * .34 * like; p1 = -.10 * like; k1 = s * like; e0 = e1 = .2; break;
                    case Purring.NOSE: p1 = -.05; break;
                }
            }
            else { y1 = lookX * .5; p1 = -lookY * .4; if (p.St == "done") { p1 += .05 * Math.Sin(clock1 * 1.1); r1 = .07 * Math.Sin(clock1 * .6); } }
            double q = dt * 5.5; yaw = Lean(yaw, y1, q); pitch = Lean(pitch, p1, q); roll = Lean(roll, r1, q); ox = Lean(ox, x1, q); oy = Lean(oy, h1, q); oz = Lean(oz, z1, q); back = Lean(back, b1, dt * 9); push = Lean(push, k1, dt * 4); gx = Lean(gx, Cl(lookX - yaw * .8, -.55, .55), dt * 9); gy = Lean(gy, Cl(lookY + pitch * .5, -.30, .30), dt * 9); ears[0] = Lean(ears[0], e0, dt * 7); ears[1] = Lean(ears[1], e1, dt * 7);
            shut = Lean(shut, on && p.Spot == Purring.BROW && p.St != "smell" ? Math.Max(.70, p.Shut) : p.Shut, dt * 4); wide = Lean(wide, p.Cross > .1 ? .95 : p.St == "smell" ? .80 : Math.Max(.34, .62 - .30 * p.Mood) + .35 * EveNow, dt * 3); if ((blink -= dt) < 0) { blink = 2.4 + 3.5 * Rand(); blinks = .34; } blinks = Math.Max(0, blinks - dt);
            if ((flick -= dt) < 0) { flick = 2.5 + 4 * Rand(); lick = (Rand() < .5 ? 1 : -1) * .30; } lick = Math.Abs(lick) < .001 ? 0 : -Math.Sign(lick) * Math.Max(0, Math.Abs(lick) - dt * .9); tread = Lean(tread, p.St == "done" && p.T > .8 && !Reduced ? 1 : 0, dt * 2); hand = Lean(hand, on ? 1 : 0, dt * (on ? 12 : 5)); wake = Math.Max(0, wake - dt / WAKE * .5);
        }

        // ---- where each piece is
        readonly double[] m1 = new double[16]; double breath;
        void Made(double t)
        {
            M4.Yxz(X0, y0, Z0, 0, dir, 0, SIZE, home); breath = Reduced ? 0 : Math.Sin(clock1 * 1.9); double lean = push * .055; M4.Into(body, home, M4.RZ(-lean), M4.S(1 + .006 * breath, 1 + .004 * breath, 1 + .010 * breath)); double[] n = Herds.PUSSNECK, g = Herds.PUSSARM, e = Herds.PUSSEAR;
            M4.Into(head, home, M4.T(n[0] + ox + lean * n[1], n[1] + oy + .0008 * breath, n[2] + oz), M4.RY(yaw), M4.RX(pitch), M4.RZ(roll)); for (int k = 0; k < 2; k++)
            {
                int s = k == 0 ? 1 : -1; double step = tread * Math.Max(0, Math.Sin(clock1 * 3.6 + k * Math.PI)); M4.Into(leg[k], home, M4.T(g[0] * s + lean * g[1] * .8, g[1] + .017 * step, g[2] + .006 * step), M4.RX(-.34 * step), M4.RY(.05 * s * step));
                double turn = ears[k] + (k == 0 == lick > 0 ? Math.Abs(lick) : 0); M4.Into(ear[k], head, M4.T(e[0] * s, e[1] - .004 * back, e[2] - .002 * back), M4.RZ(-s * (.10 * turn + .55 * back)), M4.RX(-.30 * turn - .55 * back), M4.RY(s * (.55 * turn + .5 * back)));
            }
            var p = Play; double cross = p?.Cross ?? 0, sway = .45 + .45 * Math.Sin(clock1 * (1.0 + 1.5 * (p?.Warm ?? 0))) + cross * .5 * Math.Sin(clock1 * 15), lift = .006 + .010 * (p?.Mood ?? 0) + .020 * Math.Max(0, Math.Sin(clock1 * .73)) * (.3 + .7 * (p?.Mood ?? 0)) + cross * .020 * (1 + Math.Sin(clock1 * 13)); if (Reduced) { sway = .4; lift = .01; } Tail = Herds.PussCurl(sway, lift);
        }
        void Draws1(double t)
        {
            int c = Cat; mat.Put(home, M4.S(1, 1, 1)); face[c].Put(head, M4.S(1, 1, 1)); double close = Math.Max(shut, blinks > 0 ? 1 - Math.Abs(blinks - .17) / .17 : 0), up = 1.20 * (1 - close) - .34 * close, low = .98 - .78 * Math.Max(close, .45 * Play.Mood); double[] e = Herds.PUSSEYE; foreach (int s in new[] { -1, 1 })
            {
                var place = M4.Mul(head, M4.T(e[0] * s, e[1], e[2]), M4.RY(.3456 * s), M4.RX(-.047)); int q = s > 0 ? 0 : 1; double kind = s * .19; M4.Into(lid[q], place, M4.RZ(-kind), M4.RX(-up)); M4.Into(lid[q + 2], place, M4.RZ(-kind * (.4 + .6 * close)), M4.RX(low)); var ball = M4.Mul(place, M4.RY(gx * .55), M4.RX(-gy * .55)); eye[c].Put(ball, M4.S(1, 1, 1)); pupil.Put(ball, M4.S(.20 + .80 * wide, .72 + .28 * wide, 1)); if (up > .18) glint.Put(place, M4.RY(gx * .2), M4.RX(Math.Max(0, .62 - up)), M4.S(1, 1, 1));
            }
            var f = Book.Of[c]; if (f.Dye >= 0) { var dye = Evening.Lin(Catbook.DYE[f.Dye]); collar.In(dye).Put(body, M4.S(1, 1, 1)); charm[f.Charm].In(f.Charm is 1 or 3 ? dye : WHITE1).Put(body, M4.T(0, Herds.CHARMAT[1], Herds.CHARMAT[2]), M4.RX(-.12 + (Reduced ? 0 : .10 * Math.Sin(clock1 * 2.3) * Cl(Math.Abs(pitch) * 4, .2, 1)))); }
            double eve = EveNow; if (eve <= .25) return; double e1 = Math.Min(1, (eve - .25) / .35); const double LU = -.38; double lv = AHEAD + .05; lamp.Put(M4.Mul(M4.T(0, 0, 0), Placed(LU, .17 * .8, lv)), M4.S(.8, .8, .8)); flame.Put(M4.Mul(M4.T(0, 0, 0), Placed(LU, .17 * .8, lv)), M4.S(.8, .8, .8)); Out(LU * .5, AHEAD + .55, out double gx1, out double gz1); glow.On = true; glow.Meant = Watched; glow.X = gx1; glow.Y = y0 + .55; glow.Z = gz1; glow.Alpha = 0; glow.Power = 1.5 * e1; Out(LU, lv, out double hx, out double hz); halo.On = true; halo.X = hx; halo.Y = y0 + .10; halo.Z = hz; halo.Size = .45; halo.Alpha = .38 * e1; halo.Power = .8 * e1;
        }
        static readonly double[] WHITE1 = { 1, 1, 1 }; double[] Placed(double u, double y, double v) { Out(u, v, out double x, out double z); return M4.Mul(M4.T(x, y0 + y, z), M4.RY(dir)); }

        // ---- the finger on the cat
        static void In(double[] m, double x, double y, double z, double size, double[] r) { double a = x - m[12], b = y - m[13], c = z - m[14], k = 1 / (size * size); r[0] = (a * m[0] + b * m[1] + c * m[2]) * k; r[1] = (a * m[4] + b * m[5] + c * m[6]) * k; r[2] = (a * m[8] + b * m[9] + c * m[10]) * k; }
        static void Along1(double[] m, double x, double y, double z, double size, double[] r) { double k = 1 / (size * size); double a = (x * m[0] + y * m[1] + z * m[2]) * k, b = (x * m[4] + y * m[5] + z * m[6]) * k, c = (x * m[8] + y * m[9] + z * m[10]) * k; r[0] = a; r[1] = b; r[2] = c; }
        readonly double[] q1 = new double[3], o1 = new double[3], d1 = new double[3], was = new double[6]; bool had;
        // how far it is from this place of the cat's frame (before it leans) to the cat, and to which piece: 0 trunk, 1 and 2 forelegs, 3 head, 4 and 5 ears, 6 tail
        double Near1(double x, double y, double z, out int piece)
        {
            double wx = home[0] * x + home[4] * y + home[8] * z + home[12], wy = home[1] * x + home[5] * y + home[9] * z + home[13], wz = home[2] * x + home[6] * y + home[10] * z + home[14], best, d; In(body, wx, wy, wz, SIZE, q1); best = TRUNK(q1[0], q1[1], q1[2]) - .004; piece = 0; for (int k = 0; k < 2; k++) { In(leg[k], wx, wy, wz, SIZE, q1); if ((d = FORE(q1[0], q1[1], q1[2]) - .003) < best) { best = d; piece = 1 + k; } }
            In(head, wx, wy, wz, SIZE, q1); if ((d = SKULL(q1[0], q1[1], q1[2]) - .003) < best) { best = d; piece = 3; } for (int k = 0; k < 2; k++) { In(ear[k], wx, wy, wz, SIZE, q1); double s = k == 0 ? 1 : -1, h = Cl((q1[0] * .34 * s + q1[1]) / 1.1156, 0, .038), ex = q1[0] - .34 * s * h * .947, ey = q1[1] - h * .947, r = .019 * (1 - h / .050); if ((d = Math.Sqrt(ex * ex + ey * ey + q1[2] * q1[2] * 2.2) - r) < best) { best = d; piece = 4 + k; } }
            for (int k = 1; k < Tail.Length; k++) { var a = Tail[k]; d = Hyp3(x - a[0], y - a[1], z - a[2]) - .014; if (d < best) { best = d; piece = 6; } } return best;
        }
        static double Hyp3(double a, double b, double c) => Math.Sqrt(a * a + b * b + c * c);
        // which place of the cat that is: for the rules
        int Spotted(int piece, double x, double y, double z)
        {
            if (piece == 6) return Purring.TAIL; double wx = home[0] * x + home[4] * y + home[8] * z + home[12], wy = home[1] * x + home[5] * y + home[9] * z + home[13], wz = home[2] * x + home[6] * y + home[10] * z + home[14]; if (piece >= 4) return Purring.EAR; if (piece is 1 or 2) return y < .036 ? Purring.PAWS : Purring.CHEST;
            if (piece == 3) { In(head, wx, wy, wz, SIZE, q1); double ax = Math.Abs(q1[0]), h = q1[1], f = q1[2]; if (Hyp3(ax, h - .021, f - .068) < .0150) return Purring.NOSE; if (h < .0105 && f > .016) return Purring.CHIN; if (ax > .017 && h > .047 && f < .030 || ax > .034 && h > .040) return Purring.EAR; if (ax > .0135 && h < .036) return Purring.CHEEK; if (h < .002) return Purring.CHEST; return Purring.BROW; }
            if (y < .036 && z > .018) return Purring.PAWS; if (z > .028 && Math.Abs(x) < .036 || z > .040) return Purring.CHEST; return y > .118 && z > .010 && Math.Abs(x) < .030 ? Purring.CHIN : Purring.BACK;
        }
        // a ray from the eye through the finger (the world's own coordinates), so long after the one before. True: it is on the cat
        public bool Touch(double ax, double ay, double az, double dx, double dy, double dz, double dt, bool first)
        {
            if (!On) return false; In(home, ax, ay, az, SIZE, o1); Along1(home, dx, dy, dz, SIZE, d1); double l = Hyp3(d1[0], d1[1], d1[2]); for (int k = 0; k < 3; k++) d1[k] /= l; if (first) { had = false; } double far = Math.Max(0, -(o1[0] * d1[0] + (o1[1] - .12) * d1[1] + o1[2] * d1[2]) - .30), d = 1; int piece = -1; for (int k = 0; k < 70 && far < 6; k++) { d = Near1(o1[0] + d1[0] * far, o1[1] + d1[1] * far, o1[2] + d1[2] * far, out piece); if (d < .0010) break; far += Math.Max(.0012, d * .85); if (o1[1] + d1[1] * far < -.02 || far > 6) { d = 1; break; } }
            bool hit = d < .0030; if (first && !hit) return false; held = true; double reach = hit ? far : Cl((.075 - o1[2]) / Math.Min(-.05, d1[2]), .05, 5), x = o1[0] + d1[0] * reach, y = o1[1] + d1[1] * reach, z = o1[2] + d1[2] * reach; tip[0] = x; tip[1] = y; tip[2] = z + (hit ? .05 : .08);
            double gone = 0; if (had) { double lx = was[0] + was[3] * reach, ly = was[1] + was[4] * reach, lz = was[2] + was[5] * reach; double vx = x - lx, vy = y - ly, vz = z - lz; gone = Hyp3(vx, vy, vz); if (gone > 1e-5 && hit) { double k = Math.Min(1, gone * 90); way[0] += (vx / gone - way[0]) * k; way[1] += (vy / gone - way[1]) * k; way[2] += (vz / gone - way[2]) * k; } } for (int k = 0; k < 3; k++) { was[k] = o1[k]; was[3 + k] = d1[k]; } had = true;
            if (!hit) { Play.Stroke(-1, 0, dt); return true; } if (hand > .2) { double wx = x - wakeAt[0], wy = y - wakeAt[1], wz = z - wakeAt[2]; if (Hyp3(wx, wy, wz) > .026) { double k = .5; for (int q = 0; q < 3; q++) { wakeAt[q] += (at[q] - wakeAt[q]) * k; wakeWay[q] = way[q]; } wake = Math.Min(.8, wake + .3); } } else { wake = 0; for (int q = 0; q < 3; q++) wakeAt[q] = q == 0 ? x : q == 1 ? y : z; } at[0] = x; at[1] = y; at[2] = z;
            Play.Stroke(Spotted(piece, x, y, z), gone, dt); return true;
        }
        public void Lift1() { held = had = false; Play?.Lift(); }
        // the place of a spot, in the world, for the hint and for a test
        public void Spot(int spot, out double x, out double y, out double z)
        {
            double[] p = spot switch { Purring.NOSE => new[] { 0, .021, .071 }, Purring.BROW => new[] { 0, .068, .046 }, Purring.EAR => new[] { .031, .055, .020 }, Purring.CHEEK => new[] { .036, .020, .046 }, Purring.CHIN => new[] { 0, .001, .062 }, _ => null }; double[] m = head; if (p == null) { m = home; p = spot switch { Purring.CHEST => new[] { 0, .098, .066 }, Purring.BACK => new[] { .062, .078, -.008 }, Purring.PAWS => new[] { .022, .008, .078 }, _ => Tail[19] }; }
            x = m[0] * p[0] + m[4] * p[1] + m[8] * p[2] + m[12]; y = m[1] * p[0] + m[5] * p[1] + m[9] * p[2] + m[13]; z = m[2] * p[0] + m[6] * p[1] + m[10] * p[2] + m[14];
        }

        // ---- for the camera
        public void Look(out double x, out double y, out double z, out double turn) { Out(0, AHEAD + .03, out x, out z); y = y0 + .040; turn = dir; }
        public double Tilt(int k) => .16; public double Lean1(int k) => .30;
    }
}
