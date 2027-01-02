// Step U1232 «Рыбалка с лодки»: while the boat of the trip (Core/Cruise) lies still, one of the guests stands up, takes a cane and casts to the side where the sail is not. Step U1233: or somebody on the shore (Core/Shorecast). The float bobs, is nibbled at, then goes under: who
// strikes in time pulls out a fish (Core/Catch), holds it up on the line and lets it go again. The cane is six pieces along a curve, so that it bends under the fish.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public abstract class Angling : ResidentScene
    {
        protected Angling(LandShape land, Lands lands, Construction sites, Folk folk, int seed) : base(land, lands, sites, folk, seed) { }
        // ---- where it is: the point round which the float is cast, not warped and as it is drawn; to which sides one may cast, the better one first; water there; an eye may be there; who stands where; how far the shore is
        public readonly List<Folk.Person> Guests = new List<Folk.Person>();
        protected abstract double[] Base { get; } protected abstract double[] Seat { get; } protected abstract double[] Sides(); protected abstract bool Wets(double x, double z); protected abstract bool Opens(double x, double z); protected abstract void Stands(Folk.Person f, double dt); protected abstract int Near { get; }
        protected virtual bool Still => true; protected virtual double Dislike(double yaw) => 0; protected virtual IEnumerable<double[]> Heads() { foreach (var f in Guests) yield return new[] { f.X, f.Z }; } protected virtual void Laid() { }
        public abstract bool Crewed { get; } protected abstract Folk.Person Whom(double yaw); protected abstract string Called { get; }

        public enum Bout { None, Rise, Swing, Wait, Bite, Pull, Show, Miss, Rest, Toss }
        public Bout Fishing { get; private set; } public double Bouts { get; private set; }      // and how long already
        public Folk.Person Angler { get; private set; } public int Fish { get; private set; } = -1; public int Cm { get; private set; } public bool Early { get; private set; } public bool Fresh { get; private set; } public int Was { get; private set; } public int Casts { get; private set; } public int Caught { get; private set; }
        public Catch Log = new Catch(); public Action<double, double> Ripple; public double Eye;      // from which side one looks, radians: the fish turns its side there
        public const double RISE = .9, SWING = 1.15, PULL = 1.25, MISS = 1.5, TOSS = .95;      // seconds
        const double CANE = .80, HANG = .36, BACK = .33, FLY = .52, COMES = 1.7, FIRST = 2.6; const int JOINTS = 6, TWINE = 7, DROPS = 22;      // the cane's length; the boat's floor; so long the line with the fish on it is; when the cane is farthest back and when the float leaves; so long before the bite the fish comes; the first one holds the bait longer
        static readonly double[] BUTT = { -.030, .165, .075 }; static readonly double TAPER = Math.Pow(.24, 1.0 / JOINTS);

        Part[] fishes; Part cane, grip, twine, cork, drop; readonly List<double[]> spray = new List<double[]>(); int lured = -1; protected double side;      // to which side: as Sides gave it
         double castX, castZ, bites, nib, nibs, lean, bend, sway, tipX, tipY, tipZ, corkX, corkY, corkZ; bool again;
        protected void Tackle()
        {
            cane = NewPart("own_fsh_cane", JOINTS, true); grip = NewPart("own_fsh_grip", 1, true); twine = NewPart("own_fsh_line", TWINE, false); cork = NewPart("own_fsh_cork", 1, true); drop = NewPart("own_fsh_drop", DROPS, false); fishes = new Part[Catch.KINDS.Length]; for (int k = 0; k < fishes.Length; k++) fishes[k] = NewPart("own_fsh_" + k, 1, true);
        }

        // ---- what the player does
        // somebody takes the cane; false: nobody is there, or there is no water to cast into
        public bool Angle()
        {
            if (!Crewed || Fishing != Bout.None || !Cast()) return false; Angler = Whom(side); Begun(); Fish = -1; lean = 1.0; bend = .02; Go(Bout.Rise); return true;
        }
        // where the float shall lie: on that side of the boat, over open water
        bool Cast() { foreach (double yaw in Sides()) if (Cast(yaw)) return true; return false; }
        protected virtual void Begun() { }
        bool Round(double x, double z) => Wets(x + .2, z) && Wets(x - .2, z) && Wets(x, z + .2) && Wets(x, z - .2);
        bool Cast(double yaw)
        {
            var p = Base; for (int k = 0; k < 15; k++) { double a = yaw + (k % 5 - 2) * (k % 2 == 0 ? .16 : -.16), d = 1.30 - .15 * (k / 5) - .1 * Rand(), x = p[0] + Math.Sin(a) * d, z = p[1] + Math.Cos(a) * d; if (!Round(x, z) || !Wets(p[0] + Math.Sin(a) * d * .8, p[1] + Math.Cos(a) * d * .8)) continue; var q = new[] { x + TerraMath.Wdx(x, z), z + TerraMath.Wdz(x, z) }; side = yaw; castX = q[0]; castZ = q[1]; return true; } return false;
        }
        // the strike: in time a fish comes up, before that it is frightened off
        public void Strike()
        {
            if (Fishing == Bout.Bite) { Cm = Catch.Long(Fish, Rand()); Log.Note(Fish, Cm, out bool fresh, out int was); Fresh = fresh; Was = was; Caught++; Go(Bout.Pull); Press(Sound.Feel.Tap); Splash(corkX, corkZ, 14); Hiss(700, 1500, .35, .05, .8); } else if (Fishing == Bout.Wait && Bouts > .4) { Early = true; Go(Bout.Miss); Ripple?.Invoke(corkX, corkZ); Hiss(900, 500, .2, .02, .8); }
        }
        // once more: what hangs on the line goes back into the water first
        public void Again() { if (Fishing == Bout.Show) { again = true; Go(Bout.Toss); } else if (Fishing == Bout.Rest || Fishing == Bout.Miss) { if (!Cast()) { Lay(); return; } Go(Bout.Swing); } }
        // enough: the cane is laid down and everybody sits again
        public void Lay() { if (Fishing == Bout.Show || Fishing == Bout.Pull) { again = false; Go(Bout.Toss); return; } if (Fishing != Bout.Toss) Stow(); else again = false; }
        protected void Stow() { if (Fishing == Bout.None) return; Laid(); Fishing = Bout.None; Bouts = 0; Angler = null; Fish = -1; again = false; }
        void Go(Bout b) { Fishing = b; Bouts = 0; }
        // for the rehearsal and the stand: this one bites next, at once
        public void Lure(int k) { if (Fishing == Bout.Wait) { Fish = k; bites = Bouts + COMES + .1; } else lured = k; }

        // how many fish of that land's own there are (Core/Catch, step U1262): its shore is near
        protected virtual double Lives(int land1)
        {
            var p = Base; for (int j = Math.Max(0, (int)p[1] - 6); j <= Math.Min(land.H - 1, (int)p[1] + 6); j++) for (int i = Math.Max(0, (int)p[0] - 6); i <= Math.Min(land.W - 1, (int)p[0] + 6); i++) { int c = j * land.W + i; if (land.Region[c] == land1 && land.Heights[c] >= 2 && Hyp(i + .5 - p[0], j + .5 - p[1]) < 6) return 1; } return 0;
        }
        double Warmth() { double least = 99; var p = Base; for (int j = Math.Max(0, (int)p[1] - 12); j <= Math.Min(land.H - 1, (int)p[1] + 12); j++) for (int i = Math.Max(0, (int)p[0] - 12); i <= Math.Min(land.W - 1, (int)p[0] + 12); i++) { int r = land.Region[j * land.W + i]; if (r == 5 || r == 7 || r == 8) least = Math.Min(least, Hyp(i - p[0], j - p[1])); } return Math.Max(0, 1 - Math.Max(0, least - 4) / 8); }

        protected void Angles(double dt, double t)
        {
            if (Fishing == Bout.None) return; if (Angler == null || !Guests.Contains(Angler) || !Crewed) { Stow(); return; } Bouts += dt; double wl = WaterY(), bob = Reduced ? 0 : Math.Sin(t * 2.3) * .006 + Math.Sin(t * 3.9) * .003, to = .52, bow = .03, quick = 5;
            switch (Fishing)
            {
                case Bout.Rise: to = .95; if (Bouts > RISE && Still) Go(Bout.Swing); break;
                case Bout.Swing:
                    if (Bouts < BACK) { to = 2.15; quick = 9; } else if (Bouts < FLY + .12) { to = .30; bow = -.12; quick = 15; } else to = .52; if (Bouts - dt < BACK && Bouts >= BACK) Hiss(500, 1700, .28, .035, .7);
                    if (Bouts >= SWING) { Fish = lured >= 0 ? lured : Log.Who(Near, EveNow, Warmth(), Rand(), Lives); bites = lured >= 0 ? COMES + .1 : 3.2 + Rand() * 4.2; lured = -1; nib = 1.1 + Rand() * .5; nibs = 0; Casts++; Go(Bout.Wait); Ripple?.Invoke(castX, castZ); Beep(520, .10, .030, "sine", 210); }
                    break;
                case Bout.Wait:
                    if (Bouts > nib && Bouts < bites - .7) { nibs = .30; nib = Bouts + .9 + Rand() * 1.5; Ripple?.Invoke(corkX, corkZ); Press(Sound.Feel.Cell); Beep(330, .05, .016, "sine", 250); } nibs -= dt; if (nibs > 0) bob -= .016 * Math.Abs(Math.Sin(nibs * 21)); if (Bouts >= bites) { Go(Bout.Bite); Press(Sound.Feel.Firm); Ripple?.Invoke(corkX, corkZ); Beep(300, .16, .05, "sine", 110); } break;
                case Bout.Bite: to = .47; bow = .09 + .03 * Math.Sin(Bouts * 19); bob = -.062 - .020 * Math.Sin(Bouts * 17); if (Bouts % .55 < dt) Ripple?.Invoke(corkX, corkZ); if (Bouts > (Casts < 2 ? FIRST : Catch.KINDS[Fish].Patience)) { Early = false; Go(Bout.Miss); } break;
                case Bout.Pull: to = 1.30; bow = .26 * (1 - Ease01(Bouts / PULL)) + .05; quick = 4.5; if (Bouts >= PULL) Go(Bout.Show); break;
                case Bout.Show: to = 1.30; bow = .05 + (Reduced ? 0 : .008 * Math.Sin(t * 5)); break;
                case Bout.Miss: to = .95; if (Bouts >= MISS) Go(Bout.Rest); break;
                case Bout.Rest: to = .95; break;
                case Bout.Toss: to = .70; if (Bouts < .18) to = 1.45; if (Bouts - dt < TOSS * .82 && Bouts >= TOSS * .82) { var w = Fallen(1); Splash(w[0], w[2], 16); Hiss(1300, 420, .30, .045, .8); } if (Bouts >= TOSS) { Fish = -1; if (!again) { Stow(); return; } again = false; if (!Cast()) Stow(); else Go(Bout.Swing); } break;
            }
            lean += (to - lean) * Math.Min(1, dt * quick); bend += (bow - bend) * Math.Min(1, dt * 12); corkX = castX + (Fishing == Bout.Bite ? .05 * Math.Sin(Bouts * 7) : 0); corkZ = castZ + (Fishing == Bout.Bite ? .05 * Math.Cos(Bouts * 5.3) : 0); corkY = wl + bob + .004;
        }
        // drops fly up where something comes out of the water or falls into it: x, y, z, how fast, how large
        void Splash(double x, double z, int n) { Ripple?.Invoke(x, z); if (Reduced) return; for (int k = 0; k < n && spray.Count < DROPS; k++) { double a = Rand() * 2 * Math.PI, v = .10 + .34 * Rand(); spray.Add(new[] { x + .03 * Math.Sin(a), WaterY(), z + .03 * Math.Cos(a), v * Math.Sin(a), .75 + .95 * Rand(), v * Math.Cos(a), .45 + .75 * Rand() * Rand() }); } }
        protected void Spray(double dt)
        {
            for (int k = spray.Count - 1; k >= 0; k--) { var q = spray[k]; q[0] += q[3] * dt; q[1] += q[4] * dt; q[2] += q[5] * dt; q[4] -= 3.6 * dt; if (q[1] < WaterY() - .01) { spray.RemoveAt(k); continue; } M4.Yxz(q[0], q[1], q[2], 0, 0, 0, q[6], drop.Next()); }
        }
        // where the float is, for one who stands at x, z; how far back they lean
        protected double Aims(double x, double z) => Math.Atan2(castX - x, castZ - z); protected double Leans => Fishing == Bout.Pull ? -.10 : Fishing == Bout.Swing && Bouts < BACK ? -.06 : 0;
        protected static double Ease01(double t) { t = Math.Max(0, Math.Min(1, t)); return t * t * (3 - 2 * t); }

        // ---- the cane, the line, the float and the fish
        double[] frame;      // the frame of the one who holds it
        double[] Cane(double u) { double y = -bend * Math.Pow(u, 2.2), z = CANE * u * (1 - .35 * bend * bend * u), s = Math.Sin(lean), c = Math.Cos(lean); return At(frame, BUTT[0] + sway * u, BUTT[1] + y * c + z * s, BUTT[2] - y * s + z * c); }
        static void Joint(double[] a, double[] b, double thick, double[] m)
        {
            double x = b[0] - a[0], y = b[1] - a[1], z = b[2] - a[2], l = Math.Max(1e-5, Math.Sqrt(x * x + y * y + z * z)); double rx = z, rz = -x, r = Math.Sqrt(rx * rx + rz * rz); if (r < 1e-6) { rx = 1; rz = 0; r = 1; } rx /= r; rz /= r; double ux = y / l * rz, uy = (z * rx - x * rz) / l, uz = -y / l * rx;
            m[0] = rx * thick; m[1] = 0; m[2] = rz * thick; m[3] = 0; m[4] = ux * thick; m[5] = uy * thick; m[6] = uz * thick; m[7] = 0; m[8] = x; m[9] = y; m[10] = z; m[11] = 0; m[12] = a[0]; m[13] = a[1]; m[14] = a[2]; m[15] = 1;
        }
        double[] Hung() => new[] { tipX, tipY - HANG, tipZ };
        // where what is let go is, k: 0 on the line … 1 in the water
        double[] Fallen(double k) { var a = Hung(); double wl = WaterY(), out1 = .42; var o = Seat; double dx = castX - o[0], dz = castZ - o[1], l = Math.Max(.1, Hyp(dx, dz)); return new[] { a[0] + dx / l * out1 * k, a[1] + .16 * Math.Sin(Math.PI * Math.Min(1, k)) * (1 - k * .3) + (wl - .06 - a[1]) * k * k, a[2] + dz / l * out1 * k }; }

        protected void Rigs(double t)
        {
            if (Fishing == Bout.None || Angler == null) return; if (Fishing == Bout.Rise && Bouts < .35) return; frame = M4.Yxz(Angler.X, Angler.Y, Angler.Z, Angler.RotX, Angler.Rot, Angler.RotZ); var a = Cane(0); for (int k = 0; k < JOINTS; k++) { var b = Cane((k + 1.0) / JOINTS); Joint(a, b, Math.Pow(TAPER, k), cane.Next()); a = b; } tipX = a[0]; tipY = a[1]; tipZ = a[2]; var g = grip.Next(); Joint(Cane(0), Cane(.05), 1, g); double one = 1 / Math.Sqrt(g[8] * g[8] + g[9] * g[9] + g[10] * g[10]); for (int q = 8; q < 11; q++) g[q] *= one;
            bool water = Fishing == Bout.Wait || Fishing == Bout.Bite, flies = Fishing == Bout.Swing && Bouts > FLY; double[] end, rest = { tipX, tipY - .17, tipZ };
            if (water) end = new[] { corkX, corkY, corkZ }; else if (flies) { double k = Math.Min(1, (Bouts - FLY) / (SWING - FLY)); end = new[] { rest[0] + (castX - rest[0]) * k, rest[1] + (corkY - rest[1]) * k + .34 * Math.Sin(Math.PI * k), rest[2] + (castZ - rest[2]) * k }; }
            else if (Fishing == Bout.Pull) { double k = Ease01(Bouts / (PULL * .8)); var h = Hung(); double wl = WaterY(); end = new[] { corkX + (h[0] - corkX) * k, wl - .05 + (h[1] - wl + .05) * k + .22 * Math.Sin(Math.PI * k), corkZ + (h[2] - corkZ) * k }; }
            else if (Fishing == Bout.Show || Fishing == Bout.Toss && Bouts < .12) end = Hung(); else { double k = Fishing == Bout.Swing ? 0 : .012 * Math.Sin(t * 2.1); end = new[] { rest[0] + k, rest[1], rest[2] + k }; if (Fishing == Bout.Swing && Bouts < BACK + .1) end[1] += .05; }
            double slack = water ? Fishing == Bout.Bite ? .01 : .07 : flies ? .03 : 0; var p = new[] { tipX, tipY, tipZ }; for (int k = 1; k <= TWINE; k++) { double u = k / (double)TWINE; var q = new[] { tipX + (end[0] - tipX) * u, tipY + (end[1] - tipY) * u - slack * 4 * u * (1 - u), tipZ + (end[2] - tipZ) * u }; Joint(p, q, 1, twine.Next()); p = q; }
            if (water) M4.Yxz(end[0], end[1], end[2], Fishing == Bout.Bite ? .5 : .10 * Math.Sin(t * 1.9), t * .2, .08 * Math.Sin(t * 2.6), 1, cork.Next()); else if (Fishing != Bout.Pull && Fishing != Bout.Show && Fishing != Bout.Toss) M4.Yxz(end[0], end[1], end[2], 0, 0, 0, 1, cork.Next());
            if (Fish < 0) return; var kind = Catch.KINDS[Fish]; double size = Catch.Size(Fish, Cm > 0 && !water ? Cm : (kind.Least + kind.Most) / 2);
            // below the float: it comes from out at sea and takes the bait
            if (water)
            {
                double left = Fishing == Bout.Bite ? 0 : Math.Max(0, bites - Bouts) / COMES; if (left > 1 || Fish == Catch.BOOT) return; var o = Seat; double dx = castX - o[0], dz = castZ - o[1], l = Math.Max(.1, Hyp(dx, dz)), far = .95 * left + .02, side = .30 * Math.Sin(left * 3) * left, yaw = Math.Atan2(-dx, -dz) + .5 * Math.Sin(t * 9) * (Fishing == Bout.Bite ? .5 : .16); double x = corkX + dx / l * far + dz / l * side, z = corkZ + dz / l * far - dx / l * side; if (!Wets(x, z)) return;
                double deep = .105 + .05 * left; fishes[Fish].Add(M4.Yxz(x - Math.Sin(yaw) * kind.Snout * size, WaterY() - deep, z - Math.Cos(yaw) * kind.Snout * size, Fishing == Bout.Bite ? -.25 : 0, yaw, 0, size)); return;
            }
            if (Fishing != Bout.Pull && Fishing != Bout.Show && Fishing != Bout.Toss) return; double calm = Fishing == Bout.Show ? Math.Exp(-Bouts * 1.1) : 1, flap = Reduced ? 0 : (.05 + .30 * calm) * Math.Sin(t * 21) * (Fishing == Bout.Show && Math.Sin(t * .9) < .2 ? calm : 1), spin = Eye + (Reduced ? 0 : .30 * Math.Sin(t * .8)), sink = 0; if (Fishing == Bout.Toss && Bouts >= .12) { double k = Math.Min(1, (Bouts - .12) / (TOSS * .82 - .12)); end = Fallen(k); sink = Ease01(k * 1.3) * 2.6; if (Bouts > TOSS * .86) return; }
            fishes[Fish].Add(Hanging(end, spin, flap, sink, size, Fish == Catch.BOOT, kind.Snout));
        }
        // a fish on its line: the snout up at that point, its side to where one looks from, swung by flap about the line's end; sink: turned over so far, the snout goes down. The boot hangs by its top
        static double[] Hanging(double[] at, double face, double flap, double sink, double size, bool boot, double snout)
        {
            double sf = Math.Sin(face), cf = Math.Cos(face); double[] x = { sf, 0, cf }, over = { cf, 0, -sf }, up = { 0, 1, 0 }; double a = flap * .5 + (boot ? .35 + sink * .3 : sink), c = Math.Cos(a), s = Math.Sin(a); double[] z = boot ? new[] { -over[0] * c, -s, -over[2] * c } : new[] { up[0] * c + over[0] * s, up[1] * c + over[1] * s, up[2] * c + over[2] * s }, y = Rounding.Cross(z, x); double oy = boot ? .100 : 0, oz = boot ? -.046 : snout;
            var m = new double[16]; for (int k = 0; k < 3; k++) { m[k] = x[k] * size; m[4 + k] = y[k] * size; m[8 + k] = z[k] * size; m[12 + k] = at[k] - (y[k] * oy + z[k] * oz) * size; } m[15] = 1; return m;
        }

        // ---- for the picture: what to look at while somebody fishes: x, y, z, how wide
        public void Aimed(out double x, out double y, out double z, out double wide)
        {
            bool up = Fishing == Bout.Show || Fishing == Bout.Toss || Fishing == Bout.Pull && Bouts > PULL * .35; double k = .60; var o = Seat; x = o[0] + (castX - o[0]) * k; z = o[1] + (castZ - o[1]) * k; double over = Angler != null ? Math.Max(0, Angler.Y - WaterY()) : 0; y = WaterY() + .17 + over * .4; wide = .50 + over * .2; if (up && Angler != null) { x = Angler.X + (tipX - Angler.X) * .72; z = Angler.Z + (tipZ - Angler.Z) * .72; y = WaterY() + over + .33; wide = .27; }
        }
        // from which side: between the angler's face and the float, where there is open water under the eye
        public double Watches(double now)
        {
            double a = Facing, best = a, least = 1e9; var p = Base; var o = Seat; double x = p[0] + (castX - o[0]) * .6, z = p[1] + (castZ - o[1]) * .6; bool up = Fishing == Bout.Show || Fishing == Bout.Toss || Fishing == Bout.Pull && Bouts > PULL * .35; Aimed(out double tx, out _, out double tz, out _); foreach (int s in new[] { -1, 1 }) for (int k = -2; k <= 5; k++)
            {
                double yaw = a + s * (.62 + .14 * k), cost = .14 * Math.Abs(k) + Dislike(yaw) + (!double.IsNaN(now) && Math.Abs(Wrap(yaw - now)) < .1 ? -.14 : 0); foreach (double d in LENS) if (!Opens(x + Math.Sin(yaw) * d, z + Math.Cos(yaw) * d)) cost += .6; if (up) cost += Behind(tx + Math.Sin(yaw) * 1.28, tz + Math.Cos(yaw) * 1.28); if (cost < least - 1e-9) { least = cost; best = yaw; }
            }
            return Wrap(best);
        }
        // how many heads stand before or behind what hangs on the line, seen from there
        double Behind(double ex, double ez)
        {
            double n = 0, a = Math.Atan2(tipX - ex, tipZ - ez); double One(double x, double z) { double d = Math.Max(.3, Hyp(x - ex, z - ez)), gap = Math.Abs(Wrap(Math.Atan2(x - ex, z - ez) - a)) * d; return gap < .15 ? .9 * (1 - gap / .15) + .25 : 0; } foreach (var q in Heads()) n += One(q[0], q[1]); return n;
        }
        static readonly double[] LENS = { .7, 1.1, 1.6, 2.1 };
        public double Facing { get { var o = Seat; return Math.Atan2(castX - o[0], castZ - o[1]); } }
        protected bool Angled(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands)
        {
            if (Fishing == Bout.None) return false; if (f == Angler) { stance = Fishing == Bout.Rise && Bouts < .2 ? Figure.Stance.Sit : Figure.Stance.Stand; hands = Figure.Hands.Hold; return true; } stance = Figure.Stance.Sit; hands = Fishing == Bout.Show && Bouts < 2.2 ? Figure.Hands.Up : Figure.Hands.Knees; return true;
        }
        // where the hands are on the cane, in the frame of whoever holds it
        public void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left)
        {
            right = left = null; if (f != Angler || Fishing == Bout.None || Fishing == Bout.Rise && Bouts < .35) return; double s = Math.Sin(lean), c = Math.Cos(lean); Grips.At Along(double d) => new Grips.At(BUTT[0], BUTT[1] + d * s, BUTT[2] + d * c); right = Along(.030); left = Along(.115);
        }
        // what is said of it
        public string Tells() => Fishing == Bout.Rise || Fishing == Bout.Swing ? "Закидывает удочку" : Fishing == Bout.Wait ? "Тише… Смотрите на поплавок" : Fishing == Bout.Bite ? "Клюёт! Подсекайте!" : Fishing == Bout.Pull ? "Есть! Тянем!" : Fishing == Bout.Show ? Catch.Words(Fish, Cm, Fresh, Was) : Fishing == Bout.Miss || Fishing == Bout.Rest ? Early ? "Рано! Подождите, пока поплавок нырнёт" : "Сорвалась… Ничего, клюнет другая" : "Плыви, подрасти ещё!";
        public string Headline() => Fishing == Bout.Show ? (Fresh && Fish != Catch.BOOT ? "Новая рыба: " : "") + Catch.Title(Fish, Cm) : Called;
    }
}
