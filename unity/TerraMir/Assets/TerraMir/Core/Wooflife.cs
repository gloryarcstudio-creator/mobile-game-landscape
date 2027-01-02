// Step U1276: on a lawn by its doghouse a dog of the village plays with the player (rules: Core/Woofing, models: Core/Woofware, how it holds itself: Core/Woofpose, Runtime/WoofView). It comes running, sits down before one, looks at the finger; one takes the stick and throws it, the dog
// runs after it, catches it in the air if it is there in time, and brings it back. Said so, it gives its paw, lies down, barks, goes round, sits up or rolls over, as far as it has understood.
// The frame: u to the right as the player sees it, v toward the player; the dog's seat is the origin, the meadow lies behind it (v < 0).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Wooflife : Gathering
    {
        public const double SIZE = 1.22, LEAST = 2.2, MOST = 4.8, STICKU = .25, STICKV = .24; const int FAR = 20; const double OFF = .11; const double QUICK = 2.9;
        public Woofing Play { get; private set; } public int Dog => Play == null ? -1 : Play.Dog; public Woofbook Book = new Woofbook(); public bool Watched; public Action<double, double, double, double, double, double, bool> Flat; public Action<Woofing> Praised; public Action Kept; public Action<bool> Brought; public Action<double> Voices; public Func<int, int> Home1;      // Home1: the cell of this dog's house, -1: no such dog yet. Brought: it has brought the stick; true: it caught it in the air
        public Func<double, double, double, double, double, double, double, double> Sees; readonly Part stick, lamp, flame, glint, tongue; readonly Part[] face = new Part[Woofing.DOGS], eye = new Part[Woofing.DOGS]; readonly Light glow, halo;

        protected override string Hook => "woof"; public override string Title => "Поиграть с собакой";
        public Wooflife(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids = null) : base(land, lands, sites, folk, 1276)
        {
            Ring1(kids);      // step U1288: a show for the children
            stick = NewPart("own_dg_stick", 1, true); for (int k = 0; k < Woofing.DOGS; k++) { face[k] = NewPart("own_dg_face" + k, 1, false); eye[k] = NewPart("own_dg_eye" + k, 2, false); } glint = NewPart("own_dg_glint", 2, false); tongue = NewPart("own_dg_tongue", 1, false); lamp = NewPart("own_stl_lamp", 1, true); flame = NewPart("rs_wm_core", 1, false, 0xffd27a); glow = NewLight(0xffb45a, false); glow.Far = 2.4; glow.Walks = true; halo = NewLight(0xffb45a, false); halo.Far = 1.6;
        }
        public bool On => St == "on"; public double Turn => dir; public override bool Takes(int c) => On && c >= 0 && (c == C || c == left); public double Room { get; private set; } public int CellI => C < 0 ? 0 : C % land.W; public int CellJ => C < 0 ? 0 : C / land.W;
        public bool Lives(int dog) => Home1 != null && dog >= 0 && dog < Woofing.DOGS && Home1(dog) >= 0; public int Lodgers { get { int n = 0; for (int k = 0; k < Woofing.DOGS; k++) if (Lives(k)) n++; return n; } }

        // ---- where: a lawn near its house with a free run before it, and a place for the one who looks
        static void Real(double x, double z, out double wx, out double wz) { wx = x + TerraMath.Wdx(x, z); wz = z + TerraMath.Wdz(x, z); }
        bool Clear1(double x, double z, int high) { if (!Free((int)Math.Floor(x), (int)Math.Floor(z), high)) return false; Real(x, z, out double wx, out double wz); return !Stone(wx, wz); }
        bool Place1(int home, out double bx, out double bz, out double yaw, out double run, bool wide = false)
        {
            bx = bz = yaw = run = 0; double best = -9; int hi = home % land.W, hj = home / land.W; for (int dj = -FAR; dj <= FAR; dj++) for (int di = -FAR; di <= FAR; di++)
            {
                int i = hi + di, j = hj + dj; double off = Math.Sqrt(di * di + dj * dj); if (off > FAR || !land.Inb(i, j)) continue; int high = land.Heights[land.Idx(i, j)]; if (high < 2 || !Free(i, j, high) || (wide ? 7.8 : 5.8) - OFF * off <= best) continue; for (int w = 0; w < 8; w++)
                {
                    double a = w * Math.PI / 4, sx = Math.Sin(a), sz = Math.Cos(a), x = i + .5, z = j + .5, far = .5; for (; far <= MOST; far += .5) { double px = x + sx * far, pz = z + sz * far; if (!Clear1(px + sz * .30, pz - sx * .30, high) || !Clear1(px - sz * .30, pz + sx * .30, high)) break; } far -= .5; double worth = Math.Min(far, 4) - OFF * off + (land.Green(land.Idx(i, j)) ? 1.2 : 0) + (land.Green(land.Idx((int)(x + sx * 1.5), (int)(z + sz * 1.5))) ? .6 : 0); if (wide) { int seats = far < 2.6 ? 0 : Seats(x, z, high, sx, sz); if (seats < 3 || !Flat1(x, z, high)) continue; worth += .5 * Math.Min(4, seats - 2); } if (far < LEAST || worth <= best) continue;
                    Real(x, z, out double wx, out double wz); Real(x + sx, z + sz, out double tx, out double tz); double real = Math.Atan2(tx - wx, tz - wz); if (Sees != null) { double y = high * LandShape.STEP + .30, up = .34; double open = Sees(wx, y, wz, -Math.Sin(real) * Math.Cos(up), Math.Sin(up), -Math.Cos(real) * Math.Cos(up), 1.7); if (open < 1.45) worth -= 1 + 3 * (1.45 - open); } if (worth <= best) continue; foreach (double near in new[] { .2, .45, .7, .95 }) foreach (double side in new[] { -.25, 0, .25 }) { Real(x - sx * near + sz * side, z - sz * near - sx * side, out double nx, out double nz); if (Stone(nx, nz)) worth -= .5; else if (near < .8 && !Free((int)Math.Floor(x - sx * near + sz * side), (int)Math.Floor(z - sz * near - sx * side), high)) worth -= .6; } foreach (var f in folk.People) { if (f.Away || !f.Hw && f.Builds == 0 && (f.State == "idle" || f.State == "walk")) continue; double a1 = f.X - x, b1 = f.Z - z, on = a1 * sx + b1 * sz, off1 = a1 * sz - b1 * sx; if (on > -1.3 && on < far + .3 && Math.Abs(off1) < .7) worth -= 2; } if (worth <= best) continue; best = worth; bx = x; bz = z; yaw = real; run = far;
                }
            }
            return best > -3;
        }
        int Whom(int dog) { if (dog >= 0) return Lives(dog) ? dog : -1; int from = On ? Dog + 1 : 0; for (int turn = 0; turn < 2; turn++) for (int k = 0; k < Woofing.DOGS; k++) { int q = (from + k) % Woofing.DOGS; if (Lives(q) && (!On || q != Dog) && (turn == 1 || !Book.Of[q].Met)) return q; } return On ? Dog : -1; }
        public bool Start(int dog, bool wide = false)
        {
            dog = Whom(dog); if (dog < 0) return false; int house = Home1(dog); if (On) Stop(); if (!Place1(house, out double bx, out double bz, out double yaw, out double run, wide)) return false; int i = (int)bx, j = (int)bz; C = left = land.Idx(i, j); X = bx; Z = bz; Real(bx, bz, out cx, out cz); y0 = land.Heights[C] * LandShape.STEP; Gy = y0; dir = Wrap(yaw + Math.PI); steps = false; deck = 0; Room = run; St = "on"; Out(0, .7 - run * .5, out double mx, out double mz); land.Kept = new[] { mx, mz, run * .5 + 1.2 }; Aside(0, .6, 1.5); for (double v = -1.3; v > -run - .3; v -= 1.1) Aside(0, v, 1.3); Out(0, .9, out double ax, out double az); land.Alone = new[] { ax, az, 1.7 };
            var p = Play = new Woofing(dog, Book.Of[dog]) { Praised = () => { joyful = 1.4; Bark(1.15); Praised?.Invoke(Play); Kept?.Invoke(); } }; p.Begun = () => { barked = false; spun = 0; }; go = "come"; goT = 0; du = .25; dv = -Math.Min(run, 3.6); dyaw = 0; lift = 0; pace = QUICK; phase = 0; carry = held = false; joyful = 0; hand.Hand = hand.Wake = 0; su = STICKU; sv = STICKV; sh = 0; syaw = .35; pose.Toward(Woofpose.Gallop(0), 1); blink = 2; shut = .1; Made(); return true;
        }
        public void Stop() { if (!On) return; Ends(); land.Kept = land.Alone = null; St = "off"; C = left = -1; X = Z = -1e3; Play = null; held = carry = false; Hide(); glow.On = halo.On = false; }
        void Bark(double high) { Voices?.Invoke(high); jaw = 1; barkT = .22; }

        // ---- what it does: come, wait, hold (the stick is in the player's hand), chase, pick, back, drop; the tricks are the rules' own
        string go = ""; double goT, du, dv, dyaw, lift, pace, phase, joyful, jaw, barkT, spun, clock1, blink, blinks, shut, flap, flapV, wagT, stray, strayX, strayY, tilt1; bool carry, held, barked, caught; public string Doing => go;
        double su, sv, sh, syaw, sroll, fu, fv, fh, flyT, flyL, tu, tv, hu, hh, hvu, hvh; readonly Furhand hand = new Furhand(); public Furhand Palm => hand; readonly Woofpose pose = new Woofpose(), want = new Woofpose(); readonly Woofbones bones = new Woofbones(); public Woofbones Bones => bones; readonly double[] home = new double[16]; public double[] Home => home;
        static double Cl(double x, double a, double b) => Math.Max(a, Math.Min(b, x)); static double Near(double now, double to, double by) => now + (to - now) * Math.Min(1, by); public bool Ready => On && go == "wait" && Play.St == "wait"; public bool Held1 => held;
        const double FALL = 5.2;
        // the run of a throw: where it comes down, as far as the lawn goes
        void Aimed(double turn, double far) { for (far = Cl(far, 1.1, Room - .25); ; far -= .2) { tu = far * Math.Sin(turn); tv = -far * Math.Cos(turn); Out(tu, tv, out double x, out double z); TerraMath.Unwarp(x, z, out double gx, out double gz); if (far <= 1.0 || Free((int)Math.Floor(gx), (int)Math.Floor(gz), land.Heights[C])) break; if (Math.Abs(turn) > .05) turn *= .85; } }
        public bool Throw(double turn, double far)
        {
            if (!On || go != "hold" && go != "wait" || Play.St != "wait") return false; held = false; Aimed(Cl(turn, -.55, .55), far); fu = su; fv = sv; fh = Math.Max(.10, sh); flyT = 0; double l = Math.Sqrt((tu - fu) * (tu - fu) + (tv - fv) * (tv - fv)); flyL = .62 + .20 * l; go = "chase"; goT = 0; caught = false; Play.Idle = 0; Play.Hope = 0; Hiss(900, 300, .25, .010, 1.2); return true;
        }
        double High(double t) => fh * (1 - t / flyL) + .5 * FALL * t * (flyL - t) + .02;
        // it runs toward a place of the lawn; true: it is there
        bool Runs(double u, double v, double quick, double dt, double near = .06)
        {
            double a = u - du, b = v - dv, l = Math.Sqrt(a * a + b * b); if (l < near) return true; double to = Math.Atan2(a, b), off = Wrap(to - dyaw); dyaw = Wrap(dyaw + Cl(off, -dt * 7.5, dt * 7.5)); double free = Cl(1.25 - Math.Abs(off) * .8, .12, 1), fast = Math.Min(quick, .55 + l * 3.4) * free; pace = Near(pace, fast, dt * 7); double s = Math.Min(l, pace * dt); du += Math.Sin(dyaw) * s * .6 + a / l * s * .4; dv += Math.Cos(dyaw) * s * .6 + b / l * s * .4; phase += pace * dt / (pace > 1.5 ? .46 : .30); return false;
        }
        bool Turns(double yaw, double dt, double quick = 6) { double off = Wrap(yaw - dyaw); dyaw = Wrap(dyaw + Cl(off, -dt * quick, dt * quick)); if (Math.Abs(off) > .05) phase += dt * 1.9; return Math.Abs(off) < .05; }

        public override void Update(double dt, double t)
        {
            Hide(); clock += dt; clock1 += dt; glow.On = halo.On = false; if (St == "off") return; Play.Update(dt); if (!On) return; Acts(dt); Leaps(dt); Ring2(dt); Moves(dt); Made(); Draws1(); Ring3(); double flat = Shows ? 1.12 : 1; Flat?.Invoke(cx, cz, Math.Cos(dir), Math.Sin(dir), .50 * flat, .46 * flat, true);
        }
        void Acts(double dt)
        {
            goT += dt; switch (go)
            {
                case "come": if (Runs(0, 0, QUICK, dt)) { if (Turns(0, dt)) Next("wait"); } else if (!barked && goT > .5) { barked = true; Bark(1); } break;
                case "wait": case "hold": du = Near(du, 0, dt * 3); dv = Near(dv, 0, dt * 3); if (Play.St != "trick") Turns(0, dt); else if (Play.Does == Woofing.SPIN) { double w = Cl((Play.T - .35) / 1.55, 0, 1), to = 2 * Math.PI * (w * w * (3 - 2 * w)); dyaw = Wrap(dyaw + to - spun); if (to > spun) phase += (to - spun) * .55; spun = to; } else if (Play.Does == Woofing.SPEAK && Play.T > .45 && barkT <= 0 && Play.T < 1.5) Bark(1); break;
                case "chase":
                {
                    flyT += dt; bool falls = flyT < flyL; double k = Math.Min(1, flyT / flyL); if (falls) { su = fu + (tu - fu) * k; sv = fv + (tv - fv) * k; sh = High(flyT); sroll += dt * 13; syaw += dt * 2.2; } else if (!caught) { if (goT - dt < flyL) Hiss(300, 120, .10, .016, 1.1); double b = (flyT - flyL) / .24; sh = b < 1 ? .06 * 4 * b * (1 - b) : 0; sroll = Near(sroll, Math.Round(sroll / Math.PI) * Math.PI, dt * 9); su = tu; sv = tv; }
                    if (goT < .16) break; double left1 = flyL - flyT, l = Math.Sqrt((tu - du) * (tu - du) + (tv - dv) * (tv - dv)), run = MeetsAt(out double mu, out double mv); if (run >= 0 && !caught) { bool there = Runs(mu, mv, QUICK, dt, .05); double a = su - du, b = sv - dv; if (falls && a * a + b * b < .30 * .30 && sh < .44 && left1 < flyL * .5) { caught = carry = true; lift0 = .001; Hiss(500, 200, .08, .012, 1); Press(Sound.Feel.Tap); Play.Mine.Catches++; } } else if (!caught && Runs(tu - Math.Sin(dyaw) * .17, tv - Math.Cos(dyaw) * .17, QUICK, dt, .05) && !falls) Next("pick");
                    if (caught) { phase += dt * 1.5; du += Math.Sin(dyaw) * pace * dt * .7; dv += Math.Cos(dyaw) * pace * dt * .7; pace = Near(pace, .6, dt * 3); if (lift0 <= 0) Next("back"); } break;
                }
                case "pick": if (goT > .28) carry = true; if (goT > .52) Next("back"); break;
                case "back": { double quick = dv < -.7 ? QUICK * .82 : 1.2; if (Runs(STICKU * .35, .02, quick, dt) && Turns(.12, dt)) Next("drop"); break; }
                case "drop": if (goT > .34 && carry) { carry = false; su = STICKU; sv = STICKV; sh = 0; syaw = .35 + .5 * (Rand() - .5); sroll = 0; Hiss(300, 120, .08, .010, 1.1); Play.Mine.Throws++; Play.Joy = Math.Min(1, Play.Joy + .25); Brought?.Invoke(caught); Kept?.Invoke(); } if (goT > .62) Next("wait"); break;
            }
            if (lift0 > 0) { lift0 += dt; lift = .17 * Math.Sin(Math.PI * Math.Min(1, lift0 / .46)); if (lift0 > .46) { lift0 = 0; lift = 0; } } else lift = 0; if (go == "wait" && held) go = "hold"; else if (go == "hold" && !held) go = "wait";
        }
        double lift0; void Next(string s) { go = s; goT = 0; }
        // where it can be while the stick is still in the air, low enough for a leap; −1: it does not get there
        double MeetsAt(out double u, out double v) { u = tu; v = tv; for (double t = Math.Max(flyT, flyL * .55); t < flyL; t += .03) { if (High(t) > .42) continue; double k = t / flyL; u = fu + (tu - fu) * k; v = fv + (tv - fv) * k; double l = Math.Sqrt((u - du) * (u - du) + (v - dv) * (v - dv)); if (l / QUICK < t - flyT + .12) return t; return -1; } return -1; }

        // ---- how it holds itself
        void Moves(double dt)
        {
            var p = Play; Woofpose shown = null; bool runs = go is "come" or "chase" or "back" or "aside" or "charge" or "past" or "home" && !(go == "come" && dv > -.05); double q = dt * 9, lookX = strayX, lookY = strayY; barkT = Math.Max(0, barkT - dt); jaw = Near(jaw, barkT > 0 ? 1 : 0, dt * 22); joyful = Math.Max(0, joyful - dt); if ((stray -= dt) < 0) { stray = 1.4 + 2.8 * Rand(); strayX = Rand() < .55 ? 0 : (Rand() - .5) * 1.3; strayY = (Rand() - .35) * .35; tilt1 = Rand() < .3 ? (Rand() < .5 ? -.30 : .30) : 0; }
            Woofpose to; double wag = .25 + .55 * p.Joy, quickWag = 9, ears = 0, mouth = tilt1 != 0 ? .05 : .55 + .2 * p.Joy, lids = .06 + .35 * p.Joy * hand.Hand; bool stroked = hand.Hand > .3;
            if (Shows && (shown = Artist(ref q, ref wag, ref mouth)) != null) { to = shown; q *= dt; lookX = lookY = 0; stroked = false; }
            else if (go == "come" && Math.Abs(dv) < .06 && Math.Abs(du) < .06) to = Woofpose.Stand();
            else if (go is "come" or "back" || go == "chase" && goT >= .16 && !caught) { to = pace > 1.5 ? Woofpose.Gallop(phase) : Woofpose.Trot(phase, Math.Min(1, pace / .5)); q = dt * 24; ears = .5 * Cl(pace / QUICK, 0, 1); mouth = carry ? .32 : .7; lookX = lookY = 0; if (go == "chase") { double a = su - du, b = sv - dv; lookX = Cl(Wrap(Math.Atan2(a, b) - dyaw), -.7, .7); lookY = Cl(Math.Atan2(sh - .3, Math.Sqrt(a * a + b * b)), -.2, .6); } wag = .5; }
            else if (caught && go == "chase") { to = Woofpose.Leap(); q = dt * 16; mouth = .5; lookX = lookY = 0; lookY = .3; }
            else if (go is "pick" or "drop") { to = goT < .42 ? Woofpose.Nose() : Woofpose.Stand(); q = dt * 12; lookX = lookY = 0; mouth = .45; wag = .7; }
            else if (go == "chase" || go == "hold") { to = Woofpose.Bow(); if (go == "hold" && hh > .30) { to = Woofpose.Stand(); to[Woofpose.NECK] = 1.25; } q = dt * 8; double a = su - du, b = Math.Max(.1, sv - dv); lookX = Cl(Math.Atan2(a, b), -.9, .9); lookY = Cl(Math.Atan2(sh + .02 - .30, Math.Sqrt(a * a + b * b)), -.5, .7); wag = 1; mouth = .55; quickWag = 13; }
            else if (p.St == "trick" && p.T > .30) switch (p.Does)
            {
                case Woofing.PAW: to = Woofpose.Give(0); lookX = .05; lookY = .12; break;
                case Woofing.LIE: to = Woofpose.Lie(); lookX = 0; lookY = .22; break;
                case Woofing.SPEAK: to = Woofpose.Sit(); if (barkT > 0) { to[Woofpose.RISE] -= .05; to[Woofpose.NECK] += .15; } lookX = 0; lookY = .25 + .15 * jaw; break;
                case Woofing.SPIN: to = p.T < 1.95 ? Woofpose.Trot(phase) : Woofpose.Sit(); q = dt * 18; if (p.T < 1.95) { to[Woofpose.ASIDE] = .35; to[Woofpose.TURN] = .7; lookX = .7; lookY = 0; } break;
                case Woofing.BEG: to = Woofpose.Beg(); lookX = 0; lookY = .05; to[Woofpose.ROLL] = Reduced ? 0 : .03 * Math.Sin(clock1 * 5); break;
                case Woofing.ROLL: to = p.T < .75 || p.T > 2.25 ? Woofpose.Lie() : Woofpose.Back(); q = dt * 11; lookX = 0; lookY = .1; break;
                default: to = Woofpose.Sit(); lookX = 0; lookY = .10; tilt1 = p.T % 1.4 < .7 ? .42 : -.42; mouth = 0; wag = .12; break;
            }
            else { to = Woofpose.Sit(); if (joyful > 0 && !stroked) { to = Woofpose.Stand(); to[Woofpose.Y] += Reduced ? 0 : .016 * Math.Abs(Math.Sin(clock1 * 9)); wag = 1; quickWag = 15; mouth = .8; } if (p.Hope > 0) { lookX = 0; lookY = .22; wag = .8; } if (p.St == "trick") { lookX = 0; lookY = .2; } }
            if (stroked) { double s = hand.At[0] >= 0 ? 1 : -1; lookX = s * .12; lookY = .24; tilt1 = s * .22; wag = Math.Max(wag, .8); mouth = .5; ears = .7; lids = .75; }
            bool tilts = go == "wait" && p.T > .3; to[Woofpose.TILT] += tilts ? tilt1 : 0; double face1 = go is "pick" or "drop" ? to[Woofpose.NOD] : lookY; to[Woofpose.TURN] += lookX; to[Woofpose.NOD] = face1; to[Woofpose.NECKTURN] += lookX * .45; to[Woofpose.NECK] += lookY * .25; to[Woofpose.MOUTH] = Math.Max(mouth * (carry || mouth < .2 ? 1 : .75 + .25 * Math.Sin(clock1 * 15)), jaw); to[Woofpose.EARS] = ears; to[Woofpose.WAG] = wag;
            if (!Reduced) { double breath = Math.Sin(clock1 * (mouth > .4 ? 9 : 2.2)) * (mouth > .4 ? .0010 : .0014); to[Woofpose.Y] += breath; } double nod = pose[Woofpose.NOD], high = pose[Woofpose.Y]; pose.Toward(to, Math.Min(1, q)); double move = (pose[Woofpose.Y] - high) * 60 + (pose[Woofpose.NOD] - nod) * 4; flapV += (-flap * 120 - flapV * 9 - move * 14) * dt; flap = Cl(flap + flapV * dt, -.25, .9); wagT += dt * quickWag;
            hand.Update(held1, dt); shut = Near(shut, lids, dt * 6); if ((blink -= dt) < 0) { blink = 2.2 + 3.2 * Rand(); blinks = .28; } blinks = Math.Max(0, blinks - dt);
        }

        // ---- where each piece is
        double rolled; static readonly double[] WHITE1 = { 1, 1, 1 };
        void Made()
        {
            bones.Set(pose, Reduced ? 0 : Math.Sin(wagT), flap); Out(du, dv, out double x, out double z); rolled = 0; double side = 0, up = 0; if (On && Play.St == "trick" && Play.Does == Woofing.ROLL) { double w = Cl((Play.T - .62) / 1.45, 0, 1); w = w * w * (3 - 2 * w); rolled = 2 * Math.PI * w; side = -.10 * Math.Sin(Math.PI * w) * 1; up = .055 * (1 - Math.Cos(rolled)) * .5 * 1.3; }
            double mid = .060; M4.Into(home, M4.T(x, y0 + lift, z), M4.RY(dir + dyaw), M4.S(SIZE, SIZE, SIZE), M4.T(side, mid + up, 0), M4.RZ(rolled), M4.T(0, -mid, 0));
        }
        public double Close => Math.Max(shut, blinks > 0 ? 1 - Math.Abs(blinks - .14) / .14 : 0); readonly double[][] lid = { new double[16], new double[16], new double[16], new double[16] }; public double[] Lid(int k) => lid[k]; readonly double[] m1 = new double[16], m2 = new double[16]; public double[] Rolled(double[] m) { M4.Into(m2, home, m); return m2; }
        void Draws1()
        {
            int c = Dog; M4.Into(m1, home, bones.Head); face[c].Put(m1, M4.S(1, 1, 1)); double close = Close, up = 1.26 * (1 - close) - .30 * close, low = .98 - .72 * close; double[] e = Herds.WOOFEYE; double gx = Cl(pose[Woofpose.TURN] * .2, -.2, .2); foreach (int s in new[] { -1, 1 })
            {
                var place = M4.Mul(m1, M4.T(e[0] * s, e[1], e[2]), M4.RY(.3805 * s), M4.RX(-.056)); int q = s > 0 ? 0 : 1; double kind = -s * .05; M4.Into(lid[q], place, M4.RZ(-kind), M4.RX(-up)); M4.Into(lid[q + 2], place, M4.RZ(-kind * .4), M4.RX(low)); eye[c].Put(place, M4.RY(-.3805 * s * .7 + gx)); if (up > .16) glint.Put(place, M4.RX(Math.Max(0, .60 - up)), M4.S(1, 1, 1));
            }
            if (pose[Woofpose.MOUTH] > .22) tongue.Put(M4.Mul(home, bones.Jaw), M4.S(1, 1, 1));
            if (Shows) { } else if (carry) { stick.Put(M4.Mul(m1, M4.T(0, -.0035, .0590)), M4.S(1, 1, 1)); } else { Out(su, sv, out double sx, out double sz); double yaw = go == "chase" ? syaw : held ? .2 + hvu * .1 : syaw; stick.Put(M4.Mul(M4.T(sx, y0 + sh + .009 * SIZE, sz), M4.RY(dir + yaw), M4.RZ(go == "chase" ? sroll : held ? .25 : 0)), M4.S(SIZE, SIZE, SIZE)); }
            double eve = EveNow; if (eve <= .25) return; double e1 = Math.Min(1, (eve - .25) / .35); const double LU = -.46, LV = .05; double[] at = Placed(LU, .17 * .9, LV); lamp.Put(at, M4.S(.9, .9, .9)); flame.Put(at, M4.S(.9, .9, .9)); Out(LU * .4, .62, out double gx1, out double gz1); glow.On = true; glow.Meant = Watched; glow.X = gx1; glow.Y = y0 + .62; glow.Z = gz1; glow.Alpha = 0; glow.Power = 1.5 * e1; Out(LU, LV, out double hx, out double hz); halo.On = true; halo.X = hx; halo.Y = y0 + .12; halo.Z = hz; halo.Size = .5; halo.Alpha = .38 * e1; halo.Power = .8 * e1;
        }
        double[] Placed(double u, double y, double v) { Out(u, v, out double x, out double z); return M4.Mul(M4.T(x, y0 + y, z), M4.RY(dir)); }

        // ---- the finger: on the stick, on the dog
        bool held1, had; readonly double[] o1 = new double[3], d1 = new double[3], was = new double[6];
        static void In(double[] m, double x, double y, double z, double size, double[] r) { double a = x - m[12], b = y - m[13], c = z - m[14], k = 1 / (size * size); r[0] = (a * m[0] + b * m[1] + c * m[2]) * k; r[1] = (a * m[4] + b * m[5] + c * m[6]) * k; r[2] = (a * m[8] + b * m[9] + c * m[10]) * k; }
        static void Along1(double[] m, double x, double y, double z, double size, double[] r) { double k = 1 / (size * size); r[0] = (x * m[0] + y * m[1] + z * m[2]) * k; r[1] = (x * m[4] + y * m[5] + z * m[6]) * k; r[2] = (x * m[8] + y * m[9] + z * m[10]) * k; }
        // in the frame of the player's lawn: u, height, v
        void Mine(double x, double y, double z, double[] r) { double co = Math.Cos(dir), si = Math.Sin(dir), a = x - cx, b = z - cz; r[0] = a * co - b * si; r[1] = y - y0; r[2] = a * si + b * co; }
        readonly double[] q0 = new double[3], q1 = new double[3];
        void Ray(double ax, double ay, double az, double dx, double dy, double dz, double v, out double u, out double h) { Mine(ax, ay, az, q0); Mine(ax + dx, ay + dy, az + dz, q1); double k = (v - q0[2]) / Math.Min(-1e-4, q1[2] - q0[2]); u = q0[0] + (q1[0] - q0[0]) * k; h = q0[1] + (q1[1] - q0[1]) * k; }
        // 0 nothing, 1 the dog, 2 the stick
        public int Touch(double ax, double ay, double az, double dx, double dy, double dz, double dt, bool first)
        {
            if (!On) return 0; if (first) { had = held1 = false; if (Ready && !carry && !Shows) { Ray(ax, ay, az, dx, dy, dz, sv, out double u, out double h); if (Math.Abs(u - su) < .19 && h > -.10 && h < .14) { held = true; hu = su; hh = .03; hvu = hvh = 0; took = clock1; Ray(ax, ay, az, dx, dy, dz, STICKV, out lastU, out lastH); return 2; } } }
            if (held) { Ray(ax, ay, az, dx, dy, dz, STICKV, out double u, out double h); double g = Math.Max(.004, dt), k = Math.Min(1, g * 18); hvu += ((u - lastU) / g - hvu) * k; hvh += ((h - lastH) / g - hvh) * k; lastU = u; lastH = h; hu = Cl(u, -.55, .55); hh = Cl(h, .03, .62); su = Near(su, hu, dt * 22); sh = Near(sh, hh, dt * 22); sv = STICKV; return 2; }
            In(home, ax, ay, az, SIZE, o1); Along1(home, dx, dy, dz, SIZE, d1); double l = Math.Sqrt(d1[0] * d1[0] + d1[1] * d1[1] + d1[2] * d1[2]); for (int k = 0; k < 3; k++) d1[k] /= l; double far = Math.Max(0, -(o1[0] * d1[0] + (o1[1] - .15) * d1[1] + o1[2] * d1[2]) - .40), d = 1; for (int k = 0; k < 60 && far < 6; k++) { d = Flesh1(o1[0] + d1[0] * far, o1[1] + d1[1] * far, o1[2] + d1[2] * far); if (d < .0015) break; far += Math.Max(.0015, d * .9); }
            bool hit = d < .0040; if (first && !hit) return 0; if (!hit) { held1 = false; had = false; return 1; } held1 = true; double x = o1[0] + d1[0] * far, y = o1[1] + d1[1] * far, z = o1[2] + d1[2] * far; if (had) hand.Go(x, y, z, x - (was[0] + was[3] * far), y - (was[1] + was[4] * far), z - (was[2] + was[5] * far)); else hand.Go(x, y, z, 0, 0, 0); for (int k = 0; k < 3; k++) { was[k] = o1[k]; was[3 + k] = d1[k]; } had = true; if (go == "wait" && Play.St == "wait") Play.Stroke(dt); return 1;
        }
        double lastU, lastH, took;
        // the finger is taken away: with a swing the stick flies
        public void Lift1()
        {
            held1 = had = false; if (!held) return; double quick = Math.Sqrt(hvu * hvu + hvh * hvh); held = false; if (clock1 - took < .30 && sh < .12 && quick < .5) { go = "hold"; Throw((Rand() - .5) * .5, 1.9 + .8 * Rand()); return; } if (hvh > .45) { go = "hold"; Throw(Math.Atan2(hvu, Math.Max(.5, hvh)) * .8, .9 + hvh * 1.05); return; } go = "wait"; sh = 0; su = STICKU; sv = STICKV; syaw = .35; Hiss(300, 120, .08, .010, 1.1);
        }
        // how far it is from this place to the dog, as it holds itself
        double Flesh1(double x, double y, double z) { double d = 9; foreach (var c in CAPS) { var m = c.B < 0 ? bones.Head : bones.At[c.B]; double ax = m[0] * c.P[0] + m[4] * c.P[1] + m[8] * c.P[2] + m[12], ay = m[1] * c.P[0] + m[5] * c.P[1] + m[9] * c.P[2] + m[13], az = m[2] * c.P[0] + m[6] * c.P[1] + m[10] * c.P[2] + m[14], bx = m[0] * c.Q[0] + m[4] * c.Q[1] + m[8] * c.Q[2] + m[12] - ax, by = m[1] * c.Q[0] + m[5] * c.Q[1] + m[9] * c.Q[2] + m[13] - ay, bz = m[2] * c.Q[0] + m[6] * c.Q[1] + m[10] * c.Q[2] + m[14] - az, px = x - ax, py = y - ay, pz = z - az, l = bx * bx + by * by + bz * bz, k = l < 1e-9 ? 0 : Cl((px * bx + py * by + pz * bz) / l, 0, 1), ex = px - bx * k, ey = py - by * k, ez = pz - bz * k; d = Math.Min(d, Math.Sqrt(ex * ex + ey * ey + ez * ez) - (c.R + (c.S - c.R) * k)); } return d - .005; }
        struct Cap { public int B; public double[] P, Q; public double R, S; } static readonly Cap[] CAPS = Caps();
        static Cap[] Caps() { var l = new List<Cap>(); void Add(int b, double x, double y, double z, double r, double u, double v, double w, double s) => l.Add(new Cap { B = b, P = new[] { x, y, z }, Q = new[] { u, v, w }, R = r, S = s }); Add(0, 0, .164, -.082, .044, 0, .165, -.036, .044); Add(1, 0, .165, -.012, .047, 0, .166, .060, .050); Add(2, 0, .195, .080, .039, 0, .238, .106, .035); Add(-1, 0, .038, -.006, .044, 0, .034, .016, .043); Add(-1, 0, .019, .040, .024, 0, .013, .074, .018); for (int leg = 0; leg < 4; leg++) { int s = leg % 2 == 0 ? 1 : -1; var j = leg < 2 ? Herds.WOOFFORE : Herds.WOOFHIND; double[] r = leg < 2 ? new[] { .028, .019, .015, .015 } : new[] { .037, .024, .013, .015 }; for (int k = 0; k < 3; k++) Add(3 + leg * 4 + k, j[k][0] * s, j[k][1], j[k][2], r[k], j[k + 1][0] * s, j[k + 1][1], j[k + 1][2], r[k + 1]); } return l.ToArray(); }

        // what stands on the card
        public string Tells1(string name) => Shows ? ShowSays(name) : go == "come" ? name + " бежит к вам" : go == "hold" ? "Взмахните вверх и отпустите" : go == "chase" ? caught ? "Поймал на лету!" : name + " бежит за палочкой" : go == "pick" ? "Нашёл!" : go is "back" or "drop" ? name + " несёт палочку" : Play.St == "wait" && Play.Hope <= 0 && Play.Joy > .15 && Play.Idle < .5 ? name + " виляет хвостом" : Play.Tells(name, Play.Mine.Throws > 0);

        // ---- for the camera, for hints and tests: the world's place of the stick, of the dog's brow
        public void Look(out double x, out double y, out double z, out double turn) { Out(.02, .02, out x, out z); y = y0 + .085; turn = dir; }
        public void Stickpoint(out double x, out double y, out double z) { Out(su, sv, out x, out z); y = y0 + sh + .01; }
        public void Brow(out double x, out double y, out double z) { var m = M4.Mul(home, bones.Head); double a = 0, b = .0820, c = .0150; x = m[0] * a + m[4] * b + m[8] * c + m[12]; y = m[1] * a + m[5] * b + m[9] * c + m[13]; z = m[2] * a + m[6] * b + m[10] * c + m[14]; }
        public void Dogat(out double u, out double v) { u = du; v = dv; }
        public double Tilt(int k) => .24; public double Lean1(int k) => .16;
    }
}
