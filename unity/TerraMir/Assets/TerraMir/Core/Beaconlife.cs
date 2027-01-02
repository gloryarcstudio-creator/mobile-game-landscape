// Step U1277: what is seen of an evening at the lighthouse (rules: Core/Beaconing, Runtime/BeaconPanel). The eye is behind the lamp and a little above it: below lie the lighthouse's head and the village, before it the dark sea with reefs, and out there the
// lamps of the ships that come home. The way of each ship leads over open water to a place before the shore that is seen from up there; in the end they all lie there with their lamps lit.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Beaconlife : ResidentScene
    {
        public const int SHIPS = 5, REEFS = 5; public const double LAMPUP = 1.92, BACK = 4.6, UP = 2.75, PITCH = .262, ANGLE = 46, FROM = 40, SPAN = .66, TURNED = .46, KEEPS = 3.4, LEASTSEA = 14; const double EASE = 2.2;      // the lamp over its ground; the eye behind and above it, how far it looks down; where the ships come from; how far to the sides they lie (radians); how far the eye follows the light; how far apart they lie; so much open water is needed
        public Beaconing Play { get; private set; } public Beaconbook Book = new Beaconbook(); public Building Tower { get; private set; } public bool On => St == "on"; public double Axis { get; private set; } public double LampX { get; private set; } public double LampY { get; private set; } public double LampZ { get; private set; } public readonly List<double[]> Reefs = new List<double[]>();      // Reefs: u, v, turn, size, which
        public Action<string, Beaconing.Ship> Heard; public Action Kept; public Action<double, double> Ripple; public Func<double, double, double, double, double, double, double, double> Sees;
        public void Aim(double x, double z) { if (!On) return; Frame(x, z, out double u, out double v); double r = Hyp(u, v), b = Math.Max(-SPAN - .22, Math.Min(SPAN + .22, Math.Atan2(u, v))); Play.Point(r * Math.Sin(b), r * Math.Cos(b)); }      // where the finger lies on the water
        sealed class Hulk { public Part Hull, Goods; public Shiprig Rig; public Light Pool; public readonly double[] M = new double[16]; public double Spread = 1, Heel, Rip; }
        readonly Hulk[] hulks = new Hulk[SHIPS]; readonly Part[] reefs = new Part[4]; readonly Light ray; readonly Points lamps; readonly double[] shore = new double[81]; double clock, yaw, gone; readonly double[] eye = new double[3];

        protected override string Hook => "beacon"; public override bool Takes(int c) => On && Tower != null && c == land.Idx(Tower.I, Tower.J);
        public Beaconlife(LandShape land, Lands lands, Construction sites, Folk folk) : base(land, lands, sites, folk, 1277)
        {
            for (int k = 0; k < SHIPS; k++) hulks[k] = new Hulk { Hull = NewPart(new Shipbook { Step = Shipbook.ALL }.Model, 1, false), Goods = NewPart("own_sr_0", 1, false), Rig = new Shiprig(this), Pool = NewLight(0xffb850, true) }; for (int k = 0; k < 4; k++) reefs[k] = NewPart("own_reef_" + k, REEFS, false); ray = NewLight(0xffe6b4, false); lamps = NewPoints(SHIPS * 3, 2.6); lamps.Close = true; X = Z = -1e3;
        }

        // ---- the sea before it
        public Building Lighthouse() { foreach (var b in sites.List) if (b.T == Rooms.BEACON && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J))) return b; return null; }
        bool Sea(double x, double z) { TerraMath.Unwarp(x, z, out double gx, out double gz); int i = (int)Math.Floor(gx), j = (int)Math.Floor(gz); if (!land.Inb(i, j)) return true; int c = land.Idx(i, j); return sites.Navigable(c) && !land.Planked(c) && !lands.Hidden(c); }
        // from so far out there is nothing but water that way
        double Opens(double x, double z, double a) { double last = 0; for (double r = 2; r < FROM + 3; r += .5) if (!Sea(x + r * Math.Sin(a), z + r * Math.Cos(a))) last = r + .5; return last; }
        static double Bear(int k) => (k - 40) / 40.0 * 1.2; double Shore(double b) { double q = Math.Max(0, Math.Min(79.999, (b / 1.2 + 1) * 40)); int k = (int)q; return Math.Max(shore[k], shore[k + 1]); }
        public void World(double u, double v, out double x, out double z) { double s = Math.Sin(Axis), c = Math.Cos(Axis); x = LampX + v * s - u * c; z = LampZ + v * c + u * s; }
        public void Frame(double x, double z, out double u, out double v) { double s = Math.Sin(Axis), c = Math.Cos(Axis), a = x - LampX, b = z - LampZ; v = a * s + b * c; u = b * s - a * c; }
        // which way most of the sea lies; false: there is none to be seen
        bool Looks()
        {
            const int N = 72; var all = new double[N]; for (int k = 0; k < N; k++) all[k] = Opens(LampX, LampZ, k * 2 * Math.PI / N); double best = -1; for (int k = 0; k < N; k++) { double sum = 0, n = 0; for (int q = -8; q <= 8; q++) { double w = 1 - Math.Abs(q) * .07; sum += w * Math.Max(0, FROM - 6 - all[(k + q + N) % N]); n += w; } if (sum / n > best) { best = sum / n; Axis = k * 2 * Math.PI / N; } } for (int k = 0; k < shore.Length; k++) shore[k] = Opens(LampX, LampZ, Axis - Bear(k)); return best >= LEASTSEA;
        }
        bool Seen(double u, double v) { if (Sees == null) return true; World(u, v, out double x, out double z); double[] e = { LampX - BACK * Math.Sin(Axis), LampY + UP, LampZ - BACK * Math.Cos(Axis) }; double dx = x - e[0], dy = WaterY() + .55 - e[1], dz = z - e[2], l = Math.Sqrt(dx * dx + dy * dy + dz * dz); return Sees(e[0], e[1], e[2], dx / l, dy / l, dz / l, l) > l - 1; }
        // the way of a ship that lies at last at the bearing b, r cells off
        double[][] Way(double b, double r) { double b0 = b * .86 + (Rand() - .5) * .10, bend = (Rand() - .5) * .30; const int N = 26; var way = new double[N + 1][]; for (int k = 0; k <= N; k++) { double t = k / (double)N, a = b0 + (b - b0) * t * t * (3 - 2 * t) + bend * Math.Sin(Math.PI * t) * (1 - t * .5), d = FROM + (r - FROM) * t; if (d < Shore(a) + 1.5) return null; way[k] = new[] { d * Math.Sin(a), d * Math.Cos(a) }; } return way; }
        bool Ways(List<int> kinds, List<Beaconing.Ship> to)
        {
            int n = kinds.Count; var ends = new List<double[]>(); for (int k = 0; k < n; k++)
            {
                double[][] way = null; double slot = ((k + .5) / n * 2 - 1) * SPAN; for (int q = 0; q < 90 && way == null; q++)
                {
                    double b = slot + (Rand() - .5) * (.10 + q * .016), r = Shore(b) + 2.4 + q % 9 * .9 + Rand() * .5; if (Math.Abs(b) > SPAN + .12 || r > FROM - 12) continue; double u = r * Math.Sin(b), v = r * Math.Cos(b); if (ends.Exists(e => Hyp(e[0] - u, e[1] - v) < KEEPS) || q < 75 && !Seen(u, v)) continue; way = Way(b, r); if (way != null && ends.Count > 0) foreach (var p in way) if (ends.Exists(e => Hyp(e[0] - p[0], e[1] - p[1]) < 1.9)) { way = null; break; }
                }
                if (way == null) continue; ends.Add(way[way.Length - 1]); to.Add(new Beaconing.Ship { Kind = kinds[k], Way = way });
            }
            for (int k = to.Count - 1; k > 0; k--) { int q = (int)(Rand() * (k + 1)) % (k + 1); (to[k], to[q]) = (to[q], to[k]); } return to.Count > 0;
        }
        void Rocks(List<Beaconing.Ship> ships)
        {
            Reefs.Clear(); for (int q = 0; q < 160 && Reefs.Count < REEFS; q++) { double b = (Rand() * 2 - 1) * (SPAN + .1), r = Shore(b) + 3 + Rand() * 17; if (r > 33) continue; double u = r * Math.Sin(b), v = r * Math.Cos(b), near = 9; foreach (var s in ships) foreach (var p in s.Way) near = Math.Min(near, Hyp(p[0] - u, p[1] - v)); foreach (var o in Reefs) near = Math.Min(near, Hyp(o[0] - u, o[1] - v) - 1); if (near < 2.1) continue; Reefs.Add(new[] { u, v, Rand() * 6.28, 1.5 + Rand() * .9, Reefs.Count % 4 }); }
        }
        public bool Ready1() { Tower = Lighthouse(); if (Tower == null) return false; var o = Evening.Origin(land, Tower.I, Tower.J); LampX = o[0]; LampY = o[1] + LAMPUP; LampZ = o[2]; return Looks(); }      // there is a lighthouse, and it sees the sea
        public bool Start()
        {
            if (On) Stop(); if (!Ready1()) return false; var ships = new List<Beaconing.Ship>(); if (!Ways(Book.Coming(() => Rand()), ships)) return false; Rocks(ships); Play = new Beaconing(ships, (int)(Rand() * 1e6)) { Fog = Book.Fog, Heard = Happens }; St = "on"; clock = 0; gone = 0; yaw = Axis; for (int k = 0; k < SHIPS; k++) { var h = hulks[k]; h.Spread = 1; h.Heel = 0; if (k < ships.Count) { var c = Beaconing.CRAFTS[ships[k].Kind]; h.Hull.Mesh = new Shipbook { Step = Shipbook.ALL, Side = c.Side, Band = c.Band }.Model; h.Goods.Mesh = "own_sr_" + Herds.CARGOAT[ships[k].Kind]; } } order = ships; return true;
        }
        List<Beaconing.Ship> order; public IReadOnlyList<Beaconing.Ship> Order => order;
        public void Stop() { if (!On) return; St = "off"; Play = null; order = null; Hide(); ray.On = false; lamps.N = 0; foreach (var h in hulks) h.Pool.On = false; }
        void Happens(string what, Beaconing.Ship s)
        {
            if (what == "moored") { Book.Came(s.Kind); Kept?.Invoke(); } else if (what == "over") { Book.Evenings++; Kept?.Invoke(); } Heard?.Invoke(what, s);
        }

        // ---- the eye: behind the lamp; it follows the light a little. g as CameraRig.Glass
        public void Eye(double dt, float[] g)
        {
            double to = Axis - (Play == null ? 0 : Math.Atan2(Play.U, Play.V) * TURNED); yaw += Helm.Wrap(to - yaw) * Math.Min(1, dt * EASE); double s = Math.Sin(yaw), c = Math.Cos(yaw); eye[0] = LampX - BACK * s; eye[1] = LampY + UP; eye[2] = LampZ - BACK * c; const double D = 10; double cp = Math.Cos(PITCH); g[0] = (float)(eye[0] + D * cp * s); g[1] = (float)(eye[1] - D * Math.Sin(PITCH)); g[2] = (float)(eye[2] + D * cp * c); g[3] = (float)D; g[4] = (float)PITCH; g[5] = (float)yaw; g[6] = (float)ANGLE; g[7] = (float)(D - .3);
        }
        public void Light1(out double x, out double z, out double wide, out double power) { World(Play.U, Play.V, out x, out z); wide = Beaconing.Wide(Hyp(Play.U, Play.V)); power = Play.Shutter > 0 ? 0 : 1; }
        // the lamp of a ship, on its mast
        public void Lampat(Beaconing.Ship s, out double x, out double y, out double z) { int k = order.IndexOf(s); var m = hulks[k].M; double a = 0, b = Skiffs.MASTTOP + .03, c = Skiffs.Along(Skiffs.MASTAT); x = m[0] * a + m[4] * b + m[8] * c + m[12]; y = m[1] * a + m[5] * b + m[9] * c + m[13]; z = m[2] * a + m[6] * b + m[10] * c + m[14]; }

        public override void Update(double dt, double t)
        {
            Hide(); if (!On) return; clock += dt; Play.Update(dt); lamps.N = 0; double level = WaterY(); double Swell(double a, double w, double p) => Reduced ? 0 : a * Math.Sin(clock * w + p); foreach (var h in hulks) h.Pool.On = false; for (int k = 0; k < order.Count; k++)
            {
                var s = order[k]; if (!Play.Ships.Contains(s)) continue; var h = hulks[k]; World(s.U, s.V, out double x, out double z); double turn = Axis - s.Yaw; h.Spread += ((s.St == "moored" ? 0 : 1) - h.Spread) * Math.Min(1, dt * .8); M4.Into(h.M, M4.T(x, level - Shipwrights.DRAUGHT + .40 + Swell(.030, 1.3, k * 1.9), z), M4.RY(turn), M4.RX(Swell(.030, 1.1, k)), M4.RZ(Swell(.045, .8, k * 2.1)), M4.T(0, -.40, -.70)); h.Hull.Add(h.M); h.Goods.Add(h.M); h.Rig.Crew(h.M, 1); h.Rig.Lantern(h.M, 1, false, null, null, level); h.Rig.Draw(h.M, Painted(s.Kind), 1, h.Spread, clock + k, Reduced);
                double glow = (s.Bright ? 2.4 : s.St == "moored" ? .80 : s.St is "asks" or "listens" ? .12 : .55) * (1 + s.V / 22); Lampat(s, out double lx, out double ly, out double lz); lamps.Add(lx, ly, lz, 1, .74, .36, (s.Bright ? 2.0 : .9) * (1 + .6 * Math.Min(1, s.V / FROM))); var p = lamps.P[lamps.N - 1]; p[3] *= glow; p[4] *= glow; p[5] *= glow; h.Pool.On = true; h.Pool.X = x; h.Pool.Y = level + .012; h.Pool.Z = z; h.Pool.Ry = turn; h.Pool.Wide = 1.5; h.Pool.Long = 2.3; h.Pool.Alpha = .22 * Math.Min(1.6, glow) + .05;
                if (s.Speed > .3 && (h.Rip -= dt) <= 0) { h.Rip = .35; Ripple?.Invoke(x - Math.Sin(turn) * .9, z - Math.Cos(turn) * .9); }
            }
            foreach (var r in Reefs) { World(r[0], r[1], out double x, out double z); M4.Yxz(x, level + .03 * r[3], z, 0, r[2], 0, r[3], reefs[(int)r[4]].Next()); } if (Reefs.Count > 0 && (gone -= dt) <= 0) { gone = .5; var r = Reefs[(int)(Rand() * Reefs.Count) % Reefs.Count]; World(r[0] + (Rand() - .5) * r[3], r[1] + (Rand() - .5) * r[3], out double x, out double z); Ripple?.Invoke(x, z); }
            Light1(out double bx, out double bz, out double wide, out double power); ray.On = power > 0; ray.Walks = ray.Meant = true; ray.X = bx; ray.Z = bz; ray.Y = level + 1.5; ray.Far = wide * 1.9; ray.Power = 2.4; ray.Size = 0;
        }
        static readonly Shipbook[] painted = new Shipbook[Beaconing.KINDS]; static Shipbook Painted(int kind) => painted[kind] ??= new Shipbook { Step = Shipbook.ALL, Side = Beaconing.CRAFTS[kind].Side, Band = Beaconing.CRAFTS[kind].Band };
    }
}
