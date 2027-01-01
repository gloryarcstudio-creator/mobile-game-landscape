// Step U1230: through the explorers' telescope: the lands of the archipelago seen from the camp (Runtime/LongviewPanel). The lens looks at a place of a land from the side of the camp, low over it, as steeply as it has to so that
// no hill, house or tree stands before it. A finger moves it over the land, but not away from it; it can keep an animal in the middle, and then draws it nearer.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Longview
    {
        public const double FAR = 22, WIDE = 17, NEAR = 7.5, LEAST = .20, MOST = .60, STEEP = 1.1, LOW = .10, FORE = 9, EDGE = 1.5, SHUT = .34, OPEN = .60, WAIT = 1.3;      // how far the lens stands from what it looks at; its angle, in degrees, and the smallest one; how steeply it looks, how steeply and how low at somebody who stands among bushes or under trees; what is farther than this before the place is not seen, for the lens is set to the distance; how far beyond the land's ends it goes; seconds until it is dark between two lands, and until it is clear again; for so long at most it waits in the dark until somebody has been found there
        readonly LandShape land; readonly double[][] ends = new double[Voyage.LANDS.Length][]; double wantX, wantZ, wantY, wantYaw, wide = WIDE, turned, waits, look; int next; double slow = 3;
        public readonly double FromX, FromZ;
        public readonly List<int> Shores = new List<int>();      // the lands in the order in which the tube passes them, turned to the right
        public int K { get; private set; }                       // the land it looks at
        public double X { get; private set; } public double Y { get; private set; } public double Z { get; private set; }
        public double Yaw { get; private set; } public double Pitch { get; private set; } = .3; public double Angle { get; private set; } = WIDE;
        public double Dark { get; private set; } = 1;            // 1: nothing is seen, the tube is being turned
        public bool Kept { get; private set; }                   // something is kept in the middle
        public Func<double, double, double, double, double, double, double, double> Open;      // from a place in a direction: how far, up to so much, nothing stands in the way

        // open: the lands that have been found; next: the one that is looked for, of which only the clouds are seen, 0: none
        readonly Func<int, bool> open;
        public Longview(LandShape land, double fromX, double fromZ, Func<int, bool> open = null, int next = 0)
        {
            this.land = land; this.open = open ?? (k => true); FromX = fromX; FromZ = fromZ; for (int k = 1; k < ends.Length; k++) ends[k] = new[] { 1e9, 1e9, -1e9, -1e9 };
            for (int c = 0; c < land.N; c++) { int k = land.Region[c]; if (k < 1 || k >= ends.Length || land.Heights[c] < 2) continue; var e = ends[k]; int i = c % land.W, j = c / land.W; e[0] = Math.Min(e[0], i); e[1] = Math.Min(e[1], j); e[2] = Math.Max(e[2], i + 1); e[3] = Math.Max(e[3], j + 1); }
            for (int k = 1; k < ends.Length; k++) if (ends[k][0] < 1e8 && (this.open(k) || k == next)) Shores.Add(k); Shores.Sort((a, b) => Way(b).CompareTo(Way(a)));
        }
        public bool Within(double x, double z) { var e = ends[K]; return x > e[0] - EDGE - 1 && x < e[2] + EDGE + 1 && z > e[1] - EDGE - 1 && z < e[3] + EDGE + 1; }
        double Way(int k) { var l = Voyage.LANDS[k]; return Math.Atan2(l.Cx - FromX, l.Cz - FromZ); }
        public double[] Ends(int k) => ends[k];
        double Ground(double x, double z) { TerraMath.Unwarp(x, z, out double gx, out double gz); return land.Inb((int)Math.Floor(gx), (int)Math.Floor(gz)) ? Math.Max(LandShape.WATER, land.SampleY(gx, gz)) : LandShape.WATER; }

        double Floor(double x, double z) => Clouded ? BANK : Ground(x, z) + .3;
        // the first land, at once; then another one: the tube is turned, and for a moment nothing is seen
        public void Begin(int k) { K = next = k; Settle(); Dark = 1; turned = SHUT; }
        public bool Waits => waits > 0; public void Ready() => waits = 0;      // somebody has been found, or nobody is there
        public bool Turn(int k) { if (k == next || !Shores.Contains(k)) return false; if (turned >= SHUT) turned = Math.Min(SHUT * .999, SHUT * Dark); next = k; Kept = false; return true; }
        public int After(int by = 1) { int n = Shores.IndexOf(next); return n < 0 ? 0 : Shores[((n + by) % Shores.Count + Shores.Count) % Shores.Count]; }
        public bool Clouded => !open(K); const double OVER = .24, BANK = 3.5; public double Fore => Clouded ? FAR - .5 : FORE;      // of a land under the clouds mostly those are seen: they lie so high; below them there is a glimpse of its shore
        public bool Turning => turned < SHUT;
        void Settle() { var l = Voyage.LANDS[K]; X = wantX = l.Cx; Z = wantZ = l.Cz; Y = wantY = Floor(X, Z); Yaw = Way(K); wide = Angle = WIDE; wantYaw = Yaw; Pitch = Clear(X, Y, Z, Yaw); Kept = Behind = false; waits = Clouded ? 0 : WAIT; }

        // half of what is seen from above to below, in cells
        public double Reach => FAR * Math.Tan(Angle * Math.PI / 360);
        // a finger drawn over the glass, in parts of its half height: to the right, up
        public void Drag(double dx, double dy)
        {
            if (Turning) return; Kept = Behind = false; wide = WIDE; slow = 12; double r = Reach, s = Math.Sin(Yaw), c = Math.Cos(Yaw), far = -dy * r / Math.Max(.34, Math.Sin(Pitch)), side = dx * r;      // the view goes against the finger; ahead is (s, c), to the right (−c, s)
            var e = ends[K]; wantX = Math.Max(e[0] - EDGE, Math.Min(e[2] + EDGE, wantX + s * far + c * side)); wantZ = Math.Max(e[1] - EDGE, Math.Min(e[3] + EDGE, wantZ + c * far - s * side)); wantY = Floor(wantX, wantZ);
        }
        // to keep something in the middle: where it is and how large
        public void Keep(double x, double y, double z, double size) { if (Turning || Clouded) return; if (!Kept) { slow = 2.2; look = 0; } Kept = true; wantX = x; wantY = y; wantZ = z; wide = Math.Max(NEAR, Math.Min(WIDE, 2 * Math.Atan(Math.Max(.45, size) * 2.3 / FAR) * 180 / Math.PI)); if (look <= 0) { look = 1.5; wantYaw = Side(x, y, z); }
            if (waits > 0) { waits = 0; X = x; Y = y; Z = z; Yaw = wantYaw; Angle = wide; Pitch = Clear(x, y, z, Yaw); }      // it is still dark
        }
        // from which side one sees it best: from the camp, or where something stands before it, a little from the left or the right
        public bool Behind { get; private set; }      // something stands before it from every side
        double Side(double x, double y, double z) { double own = Way(K), best = own; Clear(x, y, z, own, out double least); double bare = least; foreach (double off in new[] { .3, -.3, .6, -.6, .9, -.9 }) { Clear(x, y, z, own + off, out double p); double raw = p; p += .12 * Math.Abs(off) + (Math.Abs(own + off - wantYaw) < .01 ? -.05 : 0); if (p < least) { least = p; bare = raw; best = own + off; } } Behind = bare >= .5; return best; }
        public void Free() { Kept = Behind = false; wide = WIDE; }

        // how steeply it has to look so that nothing stands before a place; at an animal it looks along under the trees as well, and where there is no clear view, there where most of the way is free
        public double Clear(double x, double y, double z, double yaw) => Clear(x, y, z, yaw, out _);
        double Clear(double x, double y, double z, double yaw, out double cost)
        {
            cost = 0; if (Clouded) return OVER; double s = Math.Sin(yaw), c = Math.Cos(yaw), best = MOST; if (Open == null) { double p = LEAST; for (double d = 1.4; d < FORE; d += .4) p = Math.Max(p, Math.Atan((Ground(x - s * d, z - c * d) + .12 - y) / d)); cost = p; return Math.Min(MOST, p); }
            cost = 1e9; for (double p = Kept ? LOW : LEAST; p < (Kept ? STEEP : MOST) + .001; p += .05) { double free = Open(x, y + .12, z, -s * Math.Cos(p), Math.Sin(p), -c * Math.Cos(p), FORE), k = Math.Abs(p - LEAST) + (free > FORE - .3 ? 0 : .5 + 1.4 * (1 - free / FORE)); if (k < cost - 1e-9) { cost = k; best = p; } if (free > FORE - .3 && p >= LEAST) break; } return best;
        }
        public void Update(double dt)
        {
            if (turned < SHUT) { turned += dt; Dark = Math.Min(1, turned / SHUT); if (turned >= SHUT) { K = next; Settle(); Dark = 1; } return; }
            if (waits > 0) { waits -= dt; return; } look -= dt; Dark = Math.Max(0, Dark - dt / OPEN); if (Kept) slow = Math.Min(7, slow + dt * 2.5); double k = 1 - Math.Exp(-slow * dt), soft = 1 - Math.Exp(-2.4 * dt); X += (wantX - X) * k; Z += (wantZ - Z) * k; Y += (wantY - Y) * Math.Min(1, k); Angle += (wide - Angle) * soft; Yaw += (wantYaw - Yaw) * (1 - Math.Exp(-2 * dt)); Pitch += (Clear(X, Y, Z, Yaw) - Pitch) * (1 - Math.Exp(-4 * dt));
        }
        // the eye of the lens
        public void Eye(out double x, out double y, out double z) { double c = Math.Cos(Pitch) * FAR; x = X - Math.Sin(Yaw) * c; y = Y + Math.Sin(Pitch) * FAR; z = Z - Math.Cos(Yaw) * c; }

        // ---- what lies behind the tube: an old sea chart in brown ink, north to the left, with the coasts of the lands that have been found
        public const int CHARTW = 1280, CHARTH = 600;
        public static byte[] Chart(LandShape land, Func<int, bool> found)
        {
            const int W = CHARTW, H = CHARTH; var px = new byte[W * H * 4]; double cell = W / 176.0; int w = land.W, h = land.H; var high = new double[w * h]; for (int c = 0; c < w * h; c++) { int k = land.Region[c]; high[c] = land.Heights[c] >= 2 && (k == 0 || found(k)) ? 1 : 0; }
            for (int q = 0; q < 2; q++) { var was = q == 0 ? high : (double[])high.Clone(); var now = new double[w * h]; for (int j = 1; j < h - 1; j++) for (int i = 1; i < w - 1; i++) { int c = j * w + i, d = q == 0 ? 1 : w; now[c] = (was[c - d] + 2 * was[c] + was[c + d]) / 4; } high = now; }
            double At(int i, int j) => i < 0 || j < 0 || i >= w || j >= h ? 0 : high[j * w + i]; double Field(double x, double z) { x -= .5; z -= .5; int i = (int)Math.Floor(x), j = (int)Math.Floor(z); double u = x - i, v = z - j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v); return (At(i, j) * (1 - u) + At(i + 1, j) * u) * (1 - v) + (At(i, j + 1) * (1 - u) + At(i + 1, j + 1) * u) * v; }
            double[] roseX = { 36, 143 }, roseZ = { 53, 12 };      // where the lines of the winds start
            for (int q = 0; q < H; q++) for (int p = 0; p < W; p++)
                {
                    double z = (p + .5) / cell - 3, x = (q + .5) / cell - (H / cell - w) / 2, f = Field(x, z), gx = (Field(x + .3, z) - Field(x - .3, z)) / .6, gz = (Field(x, z + .3) - Field(x, z - .3)) / .6, steep = Math.Sqrt(gx * gx + gz * gz), line = steep > .05 ? 1 - Step(.9, 1.9, Math.Abs(f - .5) / steep * cell) : 0, fill = Step(.42, .58, f);
                    double winds = 0; for (int n = 0; n < 2; n++) { double dx = x - roseX[n], dz = z - roseZ[n], r = Math.Sqrt(dx * dx + dz * dz), a = Math.Atan2(dz, dx), step = Math.PI / 8, off = Math.Abs(a / step - Math.Round(a / step)) * step * r * cell; winds = Math.Max(winds, (1 - Step(.4, 1.2, off)) * .34 * Step(2, 5, r)); double rim = Math.Min(Math.Abs(r - 5.2), Math.Abs(r - 4.6)) * cell, star = Math.Abs(Math.Abs(a / (Math.PI / 4) - Math.Round(a / (Math.PI / 4))) * 2); winds = Math.Max(winds, (1 - Step(.5, 1.3, rim)) * .55); if (r < 4.4) winds = Math.Max(winds, r < 4.3 * Math.Pow(1 - star, 1.6) + .35 ? .50 : 0); }
                    double frame = Math.Min(Math.Min(p, W - 1 - p), Math.Min(q, H - 1 - q)), edge = Math.Abs(frame - 9) < 1.1 || Math.Abs(frame - 15) < .8 ? .5 : 0, grain = .5 + .25 * Math.Sin(p * .071 + 3 * Math.Sin(q * .023)) + .25 * Math.Sin(q * .093 + 2 * Math.Sin(p * .031)), worn = Step(.35, 1.05, Math.Sqrt(Math.Pow(2.0 * p / W - 1, 2) + Math.Pow(2.0 * q / H - 1, 2)) / 1.2), ink = Math.Max(Math.Max(line * .95, winds * (1 - fill)), edge); int o = (q * W + p) * 4;
                    for (int k = 0; k < 3; k++) { double paper = LEATHER[k] * (1.05 + .10 * grain + .30 * fill) * (1 - .34 * worn), brown = new[] { .56, .385, .205 }[k]; px[o + k] = (byte)Math.Round(255 * Math.Max(0, Math.Min(1, paper + (brown - paper) * ink * .62))); } px[o + 3] = 255;
                }
            return px;
        }

        // ---- what is seen round it: the brass ring and its shadow on the chart, the glass a little darker at its edge; SEEN: the radius of the free glass, half the picture's side is 1
        public const int RING = 1024; public const double SEEN = .905; public static readonly double[] LEATHER = { .165, .098, .062 };
        static double Step(double a, double b, double x) { double t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }
        // sRGB and alpha, rows from below
        public static byte[] Ring()
        {
            const int n = RING; var px = new byte[n * n * 4]; void Put(int k, double r, double g, double b, double a) { byte B(double v) => (byte)Math.Round(255 * Math.Max(0, Math.Min(1, v))); px[k * 4] = B(r); px[k * 4 + 1] = B(g); px[k * 4 + 2] = B(b); px[k * 4 + 3] = B(a); }
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
                {
                    double x = (i + .5) * 2 / n - 1, y = (j + .5) * 2 / n - 1, r = Math.Sqrt(x * x + y * y), soft = 1.4 * 2 / n; if (r < SEEN)
                    {
                        // the shadow of the ring on the glass, and two faint gleams
                        double dim = .46 * Math.Pow(Step(.66, SEEN, r), 2.2), near = Step(SEEN - .016, SEEN, r) * .9, dark = Math.Max(dim, near), up = (-x + y) / 1.41422 / Math.Max(.01, r), shine = .16 * Math.Exp(-Math.Pow((r - .835) / .022, 2)) * Math.Pow(Math.Max(0, up), 14) + .07 * Math.Exp(-Math.Pow((r - .835) / .022, 2)) * Math.Pow(Math.Max(0, -up), 22); double a = dark + shine * (1 - dark), w = a > 1e-6 ? shine * (1 - dark) / a : 0; Put(j * n + i, .10 * (1 - w) + w, .06 * (1 - w) + w, .035 * (1 - w) + .94 * w, a); continue;
                    }
                    // brass: a rounded inner lip, a groove, a flat band with a milled edge
                    double t = (r - SEEN) / (.985 - SEEN), light = .5 + .5 * ((-x + y) / 1.41422 / r), ang = Math.Atan2(y, x), lip = Math.Sin(Math.PI * Math.Max(0, Math.Min(1, t / .34))), band = Math.Max(0, Math.Min(1, (t - .40) / .60)), tone;
                    if (t < .34) tone = .42 + .46 * lip * light + .30 * Math.Pow(lip, 6) * Math.Pow(light, 3); else if (t < .42) tone = .24; else { double mill = .5 + .5 * Math.Cos(ang * 120); tone = .46 + .32 * light * (.6 + .4 * Math.Sin(Math.PI * band)) - (band > .52 && band < .90 ? .20 * Math.Pow(mill, 3) : 0) + .22 * Math.Exp(-Math.Pow((band - .24) / .10, 2)) * Math.Pow(light, 4); }
                    double gold = 1 - Step(.985 - soft, .985 + soft, r); double under = .62 * Math.Pow(1 - Step(.985, 1.16, r), 1.4), all = gold + under * (1 - gold); double Mix(double g, int q) => all < 1e-6 ? 0 : (g * gold + LEATHER[q] * .3 * under * (1 - gold)) / all; Put(j * n + i, Mix(tone * 1.12, 0), Mix(tone * .83, 1), Mix(tone * .40, 2), all);
                }
            return px;
        }
    }
}
