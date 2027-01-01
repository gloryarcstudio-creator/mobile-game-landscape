// Step U1259: the part of the trip under sail (Core/Freesail) that is spent on the shore: the boat goes to the beach before a cross of the chart (Core/Hoards), the neighbours jump ashore, one of them digs, the chest comes up, the player opens
// it, and a carved figure rises from it and flies to the bow of the boat (Core/Figureheads, Core/Ownboat). Then they get aboard again and the boat puts out.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Freesail
    {
        public const int NEED = 6; public const double STROKE = 1.35, LEAP = .48;      // so many strokes of the spade; how long one takes by itself; a jump ashore
        public Hoards Hoards = new Hoards(); public Hoards.Hoard Hoard { get; private set; } public string Ph { get; private set; } = ""; public double PhT { get; private set; } public int Dug { get; private set; }      // Ph: moor out dig rise lid open figure show fly back leave
        public bool Ashores => Ph != ""; Hoards.Hoard bound; Part chest, chestlid, pit, heap, mark, figure, spade, lump; Light shine, fore; Points motes; double stroke, rest, gazes, raises, lay, ground, leanX, leanZ; int quick; bool bows; readonly string[] gs = new string[SEATS]; readonly double[] gt = new double[SEATS]; readonly double[][] stands = new double[SEATS][];
        readonly double[] from = new double[3], to = new double[3], lens = new double[8]; readonly float[] stern = new float[8]; bool lensed; static readonly double[] DECK = { 0, .278, .700 };

        void Ware()
        {
            chest = NewPart("own_hd_chest", 1, true); chestlid = NewPart("own_hd_lid", 1, true); pit = NewPart("own_hd_pit", 1, false); heap = NewPart("own_hd_heap", 1, false); mark = NewPart("own_hd_mark", Figureheads.Count, true); figure = NewPart(Figureheads.Model(0), 1, true); spade = NewPart("rs_vk_spade", 1, true); lump = NewPart("rs_vk_clod", 1, false); shine = NewLight(0xffd488, false); shine.Far = 2.6; fore = NewLight(0xffd9a0, false); fore.Far = 2.4; motes = NewPoints(40, .060);
        }
        protected override void Dark() { base.Dark(); if (shine != null) shine.On = fore.On = false; }
        void Settle() { if (Ph != "") land.Kept = null; Ph = ""; Hoard = bound = null; lay = 0; lensed = false; motes.N = 0; }

        // ---- to the shore
        // a cross near enough to land at; null: none
        public Hoards.Hoard Beach => On && Ph == "" && Hoards.Before(Me.Helm.X, Me.Helm.Z) is Hoards.Hoard h && Slides(h) ? h : null;
        bool Slides(Hoards.Hoard h) { double x = Me.Helm.X, z = Me.Helm.Z, l = Hyp(h.Bx - x, h.Bz - z); if (l > Hoards.NEAR) return false; for (double s = 0; s < l; s += .25) if (!Watery(x + (h.Bx - x) * s / l, z + (h.Bz - z) * s / l)) return false; return true; }
        // by itself to the cross and ashore there; false: no way leads there
        public bool Seeks(Hoards.Hoard h) { if (!On || Ph != "") return false; if (Slides(h)) return Lands(h); if (!Sails(h.Bx, h.Bz)) return false; bound = h; return true; }
        public bool Lands(Hoards.Hoard h)
        {
            if (!On || Ph != "" || h == null || !h.Lies || h.Found || Guests.Count == 0) return false; Hoard = h; bound = null; Way = null; Now = null; Halts = held = false; Dug = quick = 0; stroke = 0; rest = .5; var m = Me.Helm; m.Goal = double.NaN; from[0] = m.X; from[1] = m.Z; from[2] = m.Yaw; to[0] = h.Bx; to[1] = h.Bz; to[2] = m.Yaw + Wrap(h.Yaw - m.Yaw);
            ground = land.StandY(h.X, h.Z); leanX = (land.StandY(h.X + .3, h.Z) - land.StandY(h.X - .3, h.Z)) / .6; leanZ = (land.StandY(h.X, h.Z + .3) - land.StandY(h.X, h.Z - .3)) / .6; for (int k = 0; k < SEATS; k++) { gs[k] = "aboard"; gt[k] = 0; } Look(h); land.Kept = new[] { h.X, h.Z, 4.5 }; Turn("moor"); Heard?.Invoke("land"); return true;
        }
        void Turn(string ph) { Ph = ph; PhT = 0; }
        // from where one sees the chest, those who dig and the boat behind them
        void Look(Hoards.Hoard h)
        {
            var p = Drawn(h.X, h.Z); double sea = Math.Atan2(h.Ux, h.Uz), best = 1e9; gazes = sea; raises = 1.1; for (int k = -8; k <= 8; k++) foreach (double up in new[] { .40, .52, .66, .84, 1.05 })
            {
                double yaw = sea + k * .22, cost = Math.Abs(k) * .16 + up * 1.7; if (cost >= best || !Sees(p[0], ground + .25, p[1], yaw, up, 4.6)) continue; double r = .47, x = -Math.Cos(yaw) * r, z = Math.Sin(yaw) * r; foreach (int s in new[] { -1, 1 }) { double high = land.StandY(h.X + x * s, h.Z + z * s) - ground; if (land.Drowned(h.X + x * s, h.Z + z * s)) cost += 1; if (Math.Abs(high) > .12) cost += Math.Abs(high) * 2; } if (!Sees(p[0] + x * .9, ground + .25, p[1] + z * .9, yaw, up, 4.6)) cost += .35; if (!Sees(p[0] - x * .9, ground + .25, p[1] - z * .9, yaw, up, 4.6)) cost += .35; if (cost < best) { best = cost; gazes = yaw; raises = up; }
            }
            double fx = Math.Sin(gazes), fz = Math.Cos(gazes), rx = -fz, rz = fx; void Spot(int k, double right, double on) => stands[k] = new[] { h.X + rx * right + fx * on, h.Z + rz * right + fz * on }; Spot(0, .44, .02); Spot(1, -.50, .06); Spot(2, -.22, .52);
        }

        // ---- the player
        // the chest opens when it is touched; while one digs a touch makes them dig faster
        public void Touch() { if (Ph == "dig" && quick < 2) quick++; else if (Ph == "lid") { Turn("open"); Beep(210, .42, .016, "sawtooth", 330); Heard?.Invoke("open"); } }
        // bows: the figure goes to the bow at once; else one can put it there later («Ваша лодка»)
        public void Choose(bool on) { if (Ph != "show") return; bows = on; Turn("fly"); Hiss(700, 1500, .5, .012, 1.2); }

        void Unearths(double dt, double t)
        {
            var h = Hoard; var m = Me.Helm; PhT += dt; m.V = m.Heel = 0; if (h == null || !h.Lies) { Settle(); return; } double glow = 0; switch (Ph)
            {
                case "moor": case "leave":
                {
                    double l = Hyp(to[0] - from[0], to[1] - from[1]), time = Math.Max(1.6, l * .95 + Math.Abs(to[2] - from[2]) * .9), k = SStep(0, 1, PhT / time), r = SStep(0, .85, PhT / time); m.X = from[0] + (to[0] - from[0]) * k; m.Z = from[1] + (to[1] - from[1]) * k; m.Yaw = Wrap(from[2] + (to[2] - from[2]) * r); m.V = l / time * .8 * Math.Sin(Math.PI * Math.Min(1, PhT / time)); if (PhT < time) break; m.V = 0;
                    if (Ph == "moor") { Hiss(600, 200, .5, .020, .8); Turn("out"); } else { var done = Hoard; Settle(); lay = 1; Halts = true; since = 1; Heard?.Invoke("off"); } break;
                }
                case "out": { bool all = true; for (int k = 0; k < Guests.Count; k++) all &= gs[k] == "there"; if (all) { Turn("dig"); Heard?.Invoke("dig"); } break; }
                case "dig": if (Dug >= NEED) { Turn("rise"); Beep(150, .16, .030, "triangle", 84); Beep(120, .20, .022, "triangle", 70, .18); Heard?.Invoke("thud"); } break;
                case "rise": if (PhT > 2.0) Turn("lid"); break;
                case "lid": if (PhT > 9) Touch(); break;
                case "open": glow = SStep(.25, 1, PhT); if (PhT > 1.0) { h.Found = true; Turn("figure"); Heard?.Invoke("figure"); } break;
                case "figure": glow = 1; if (PhT > 1.5) Turn("show"); break;
                case "show": glow = 1; if (PhT > 40) Choose(false); break;
                case "fly": glow = 1 - SStep(0, 1, PhT); if (PhT > 1.5) { if (bows && Me.Craft != null) { Me.Craft.Prow = h.Land; Me.Craft.Own = true; } Turn("back"); Heard?.Invoke(bows ? "bow" : "kept"); } break;
                case "back": { bool all = true; for (int k = 0; k < Guests.Count; k++) all &= gs[k] == "aboard"; if (all && PhT > 1) { Away(h); Turn("leave"); Hiss(300, 700, .6, .016, .8); } break; }
            }
            if (Ph == "") return; Afloat(Me, t); for (int k = 0; k < Guests.Count; k++) Goes(k, dt, t); Shows(Me, true, t); if (Ph is "moor" or "leave") Wakes(dt); Things(h, glow, t);
        }
        // stern first into open water
        void Away(Hoards.Hoard h)
        {
            from[0] = Me.Helm.X; from[1] = Me.Helm.Z; from[2] = Me.Helm.Yaw; double s = .6; while (s < 4.5 && !Free(h.Bx + h.Ux * s, h.Bz + h.Uz * s)) s += .2; if (s >= 4.5) { s = Hyp(h.Bx - h.Lx, h.Bz - h.Lz); s = 1.4; } to[0] = h.Bx + h.Ux * s; to[1] = h.Bz + h.Uz * s; to[2] = from[2] + .9 * (Rand() < .5 ? -1 : 1);
        }

        // ---- the neighbours, one after the other: up from the bench, over the bow, a jump, a few steps; and back
        static void Put(Folk.Person f, double[] p, double yaw, LandShape land) { f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Set = true; f.SetX = f.SetZ = 0; f.DX = f.DZ = f.DY = 0; f.X = p[0]; f.Z = p[2]; f.SitY = p[1] - land.StandY(f.X, f.Z); f.Y = p[1]; f.Rot = yaw; f.RotX = f.RotZ = 0; }
        double[] Ground(double x, double z) { var p = Drawn(x, z); return new[] { p[0], land.StandY(x, z), p[1] }; }
        static double[] Mix(double[] a, double[] b, double k) => new[] { a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k };
        double[] Foot(int k) { var h = Hoard; double side = (k - 1) * .20, x = h.Lx - h.Uz * side, z = h.Lz + h.Ux * side; return land.Drowned(x, z) ? new[] { h.Lx, h.Lz } : new[] { x, z }; }
        void Goes(int k, double dt, double t)
        {
            var f = Guests[k]; var h = Hoard; gt[k] += dt; double[] seat = SEAT[k], floor = { seat[0] * 1.05, .062, seat[2] + .06 }, foot = Foot(k), to = stands[k]; double[] On(double[] q) => At(Me.M, q[0], q[1], q[2]); double yaw = Me.Helm.Yaw; void Now(string s) { gs[k] = s; gt[k] = 0; } switch (gs[k])
            {
                case "aboard": if (Ph == "out" && gt[k] > .25 + k * .85 && PhT > .25 + k * .85) { Now("up"); goto case "up"; } Sits(f, Me, seat, turns[k] *= Math.Exp(-2 * dt)); break;
                case "up": case "sit":
                {
                    bool up = gs[k] == "up"; double u = Math.Min(1, gt[k] / 1.15), q = up ? u : 1 - u, a = SStep(0, .25, q), b = SStep(.25, 1, q), hop = Math.Abs(Math.Sin(b * Math.PI * 3)) * .022; var p = On(Mix(Mix(seat, floor, a), DECK, b)); p[1] += hop + .05 * Math.Sin(Math.PI * b); Put(f, p, up || q < .2 ? yaw : yaw + Math.PI, land); if (u >= 1) Now(up ? "leap" : "aboard"); break;
                }
                case "leap": case "board":
                {
                    bool off = gs[k] == "leap"; double u = Math.Min(1, gt[k] / LEAP), q = off ? u : 1 - u; var p = Mix(On(DECK), Ground(foot[0], foot[1]), q); p[1] += .15 * Math.Sin(Math.PI * u); Put(f, p, off ? yaw : yaw + Math.PI, land); if (u >= 1) { if (off) Hiss(1400, 500, .16, .010, 1.5); Now(off ? "walk" : "sit"); } break;
                }
                case "walk": case "come":
                {
                    bool off = gs[k] == "walk"; double dx = to[0] - foot[0], dz = to[1] - foot[1], l = Math.Max(.01, Hyp(dx, dz)), q = Math.Min(1, gt[k] * .78 / l), s = off ? q : 1 - q; Put(f, Ground(foot[0] + dx * s, foot[1] + dz * s), Math.Atan2(off ? dx : -dx, off ? dz : -dz), land); if (q >= 1) Now(off ? "there" : "board"); break;
                }
                case "there":
                {
                    var p = Ground(to[0], to[1]); double want = Math.Atan2(h.X - to[0], h.Z - to[1]); if (Ph is "figure" or "show" or "fly" || Ph == "back") { want = Ph is "fly" or "back" ? Math.Atan2(Me.Bx - p[0], Me.Bz - p[2]) : want + .25 * Math.Sin(t * .9 + k); p[1] += Reduced ? 0 : .050 * Math.Max(0, Math.Sin(t * 7 + k * 1.3)); }
                    double rot = f.Rot + Wrap(want - f.Rot) * Math.Min(1, dt * 7); Put(f, p, rot, land); if (k == 0) Digs(f, dt); if (Ph == "back" && PhT > 1.5 + (Guests.Count - 1 - k) * .8) Now("come"); break;
                }
            }
        }
        // the spade goes in, lifts a lump, turns it over; of itself not in a hurry, with the player's touch at once
        void Digs(Folk.Person f, double dt)
        {
            if (Ph != "dig") return; double tip = .06, tilt = -.27, roll = 0, lean = 0, ahead = 0; bool load = false; if (rest > 0) { rest -= dt * (quick > 0 ? 4 : 1); if (rest <= 0) stroke = 0; }
            else
            {
                double was = stroke; stroke += dt * (quick > 0 ? 2.1 : 1) / STROKE; double u = Math.Min(1, stroke); if (u < .35) { double k = u / .35; tip = .06 - .1 * k; lean = .06 + .08 * k; } else if (u < .65) { double k = (u - .35) / .3; tip = -.04 + .14 * k; tilt = -.27 - .35 * k; lean = .14 + .06 * k; load = true; } else if (u < .85) { double k = (u - .65) / .2; tip = .1 - .04 * k; tilt = -.62 + .3 * k; roll = 1.6 * k; ahead = .05 * k; lean = .2 - .08 * k; load = k < .5; } else { double k = (u - .85) / .15; tilt = -.32 + .05 * k; roll = 1.6 * (1 - k); ahead = .05 * (1 - k); lean = .12 * (1 - k); }
                if (was < .30 && stroke >= .30) Hiss(1500, 420, .22, .026, .9);
                if (was < .74 && stroke >= .74) { Dug++; var p = Ground(Hoard.X, Hoard.Z); for (int q = 0; q < 7; q++) { double a = Rand() * 6.28, v = .10 + Rand() * .22; Clod?.Invoke(p[0], p[1] + .10, p[2], Math.Cos(a) * v, .5 + Rand() * .5, Math.Sin(a) * v, .5 + Rand() * .2, .10 + Rand() * .10, 0xe0bd7e); } Hiss(700, 260, .20, .016, .8); Heard?.Invoke("stroke"); }
                if (stroke >= 1) { rest = quick > 0 ? .05 : .55; if (quick > 0) quick--; }
            }
            f.RotX = Reduced ? 0 : lean; var m = M4.Mul(M4.T(f.X, f.Y, f.Z), M4.RY(f.Rot), M4.T(-.08, tip, .17 + ahead), M4.RX(tilt), M4.RY(roll)); spade.Add(m); if (load) lump.Put(m, M4.T(0, .04, .03));
        }

        // ---- the mark, the hole and the heap, the chest, what comes out of it
        void Marks()
        {
            foreach (var h in Hoards.List) if (h.Lies && h.Crossed && !h.Found && (h != Hoard || Ph is "moor" or "out" || Ph == "dig" && Dug == 0)) { var p = Ground(h.X, h.Z); double yaw = h == Hoard ? gazes + Math.PI : Math.Atan2(h.Ux, h.Uz); M4.Yxz(p[0], p[1] - .030, p[2], -.10, yaw + .2, 0, 1, mark.Next()); }
        }
        void Things(Hoards.Hoard h, double glow, double t)
        {
            Marks(); var p = Ground(h.X, h.Z); double yaw = gazes + Math.PI, dug = Ph is "moor" or "out" ? 0 : Ph == "dig" ? (Dug + SStep(.70, .9, stroke) * 0) / (double)NEED : 1, fx = Math.Sin(gazes), fz = Math.Cos(gazes), rx = -fz, rz = fx;
            if (dug > 0) { double s = .45 + .55 * Math.Sqrt(dug); pit.Add(M4.Mul(M4.T(p[0], p[1] + .004, p[2]), M4.RX(-Math.Atan(leanZ)), M4.RZ(Math.Atan(leanX)), M4.RY(yaw), M4.S(s, .6 + .4 * dug, s))); var q = Ground(h.X + rx * .36 + fx * .50, h.Z + rz * .36 + fz * .50); double b = Math.Pow(dug, .45); heap.Add(M4.Mul(M4.T(q[0], q[1] - .012, q[2]), M4.RY(yaw + .5), M4.S(b, b * .95, b))); }
            if (Ph is "moor" or "out" or "dig") return; double up = Ph == "rise" ? SStep(.25, 1.7, PhT) : 1, shake = Ph == "rise" && !Reduced ? Math.Sin(PhT * 31) * .035 * (1 - up) : 0, open = Ph is "rise" or "lid" ? Ph == "lid" && !Reduced ? .035 * Math.Max(0, Math.Sin(PhT * 5)) * Math.Max(0, Math.Sin(PhT * 1.3)) : 0 : Ph == "open" ? SStep(0, .8, PhT) : 1; var body = M4.Mul(M4.T(p[0], p[1] - .300 * (1 - up) + .012, p[2]), M4.RY(yaw), M4.RZ(shake)); chest.Add(body); chestlid.Put(body, M4.T(0, Herds.HOARDH, -Herds.HOARDD), M4.RX(-1.95 * open));
            shine.On = glow > .01; shine.X = p[0]; shine.Y = p[1] + .30; shine.Z = p[2]; shine.Size = 1.1; shine.Alpha = .50 * glow; shine.Power = 1.3 * glow; double dusk = Math.Max(0, EveNow - .2) * 1.25 * Math.Max(glow, Ph is "lid" or "rise" ? .5 : 0); fore.On = dusk > .01; fore.X = p[0] - fx * .55 + rx * .25; fore.Y = p[1] + .75; fore.Z = p[2] - fz * .55 + rz * .25; fore.Size = .1; fore.Alpha = 0; fore.Power = 1.7 * dusk; var F = Figureheads.FOOT; figure.Mesh = Figureheads.Model(h.Land); double high = p[1] + .33;
            if (Ph is "figure" or "show") { double k = SStep(0, 1.2, Ph == "show" ? 9 : PhT), s = .25 + .95 * k, turn = Ph == "show" ? PhT * .55 : 0; figure.Add(M4.Mul(M4.T(p[0], p[1] + .12 + .21 * k + (Reduced ? 0 : .012 * Math.Sin(t * 2.2)), p[2]), M4.RY(yaw + .65 + turn), M4.S(s, s, s), M4.T(-F[0], -F[1] + .04, -F[2]))); }
            else if (Ph == "fly")
            {
                double k = SStep(0, 1.35, PhT); var end = bows ? At(Me.M, F[0], F[1], F[2]) : At(Me.M, 0, .14, -.20); double s = 1.2 + ((bows ? 1 : .30) - 1.2) * k, from = yaw + .65, rot = from + Wrap(Me.Helm.Yaw - from) * k + 2 * Math.PI * k; figure.Add(M4.Mul(M4.T(p[0] + (end[0] - p[0]) * k, high + (end[1] - high) * k + .55 * Math.Sin(Math.PI * k), p[2] + (end[2] - p[2]) * k), M4.RY(rot), M4.S(s, s, s), M4.T(-F[0], -F[1], -F[2])));
            }
            motes.N = 0; if (glow > .01 && !Reduced) for (int k = 0; k < 30; k++) { double life = (t * (.30 + .17 * (k % 5) / 5) + k * .37) % 1, a = k * 2.4 + t * .8, r = .05 + .22 * life, a1 = glow * Math.Sin(Math.PI * life); motes.Add(p[0] + Math.Cos(a) * r, p[1] + .16 + .62 * life, p[2] + Math.Sin(a) * r, 1.0 * a1, .70 * a1, .26 * a1, .5 + .5 * ((k * 7) % 4) / 3.0); }
        }

        // ---- the look at all this: from the land towards the sea, nearer as it gets more interesting; it leaves the stern and comes back to it softly
        bool Sees(double tx, double ty, double tz, double yaw, double pitch, double far) { double c = Math.Cos(pitch), s = Math.Sin(pitch); for (double d = .5; d <= far; d += .3) { double x = tx - Math.Sin(yaw) * c * d, z = tz - Math.Cos(yaw) * c * d, y = ty + s * d; int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (i < 0 || j < 0 || i >= land.W || j >= land.H) continue; int q = land.Idx(i, j); if (sites.Navigable(q)) continue; if (land.Underfoot(x, z) + (land.Bld[q] != 0 ? 1.9 : land.Obj[q] != 0 ? 1.35 : d < 1 ? .12 : .42) > y) return false; } return true; }
        void Beholds(double dt, float[] g)
        {
            var h = Hoard; if (h != null)
            {
                var p = Ground(h.X, h.Z); double bx = Me.Bx, bz = Me.Bz, x, y, z, far; switch (Ph == "back" && PhT < 1.7 ? "fly" : Ph) { case "moor": case "out": case "back": case "leave": x = p[0] + (bx - p[0]) * .42; z = p[2] + (bz - p[2]) * .42; y = ground + .30; far = 4.3; break; case "dig": x = p[0] + (bx - p[0]) * .10; z = p[2] + (bz - p[2]) * .10; y = ground + .24; far = 2.9; break; case "fly": { double k = Ph == "back" ? 1 : SStep(.1, 1.2, PhT); var q = At(Me.M, 0, .42, .95); x = p[0] + (q[0] - p[0]) * k; z = p[2] + (q[2] - p[2]) * k; y = ground + .40 + (q[1] - ground - .40) * k; far = bows ? 2.1 : 3.1; break; } case "figure": case "show": x = p[0]; z = p[2]; y = ground + .40; far = 1.85; break; default: x = p[0]; z = p[2]; y = ground + .20; far = 2.3; break; }
                // the card lies over the foot of the picture
                double down = far * .07; double[] want = { x, y - down, z, far, raises, gazes, WIDE, 0 }; if (!lensed) { lensed = true; want.CopyTo(lens, 0); } double e = 1 - Math.Exp(-dt * (Ph is "figure" or "open" or "fly" ? 2.8 : 2.0)); for (int k = 0; k < 7; k++) lens[k] += (k == 5 ? Wrap(want[k] - lens[k]) : want[k] - lens[k]) * e; lens[7] = lens[3] - .25;
            }
            lay = Math.Max(0, Math.Min(1, lay + (h != null && Ph != "leave" ? dt / 1.7 : -dt / 1.9))); double w = lay * lay * (3 - 2 * lay); if (w <= 0) { lensed = false; return; } double near = g[3] - g[7]; for (int k = 0; k < 7; k++) g[k] = (float)(g[k] + (k == 5 ? Wrap(lens[k] - g[k]) : lens[k] - g[k]) * w); g[7] = (float)(g[3] - (near + (.25 - near) * Math.Min(1, w * 3)));
        }
    }
}
