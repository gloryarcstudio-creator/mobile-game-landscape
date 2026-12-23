// The stable's paddock horse (step U94), the prototype's version 70 with the roll of version 334: pdk and stbNeigh, the
// paddock part of updateStable70, hrlPose, hrlPut and updateHrl334. In the fenced paddock on the left of the barn a
// horse wanders at .28 a second to a new spot now and then, grazes with its head down or looks up (3..8 s each), and
// at 7 % of its idle decisions it rolls: lies down, onto its side and its back with its legs up, wriggles, gets up
// and shakes off the dust (9 s, puffs of dust while it wriggles and shakes; told in the chronicle the first time it is
// seen up close). It neighs every 20..44 s (no sound here yet). The cart (crt, step U95) is in Core/Cart and runs
// after the paddock, with the same random numbers.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Stable : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public Action<double, double, double, double, double> Rustle { get; set; }
        public sealed class Horse
        {
            public double X = -.9, Z = .8, A = .6, Tx = -.9, Tz = .8, T = 2, Hd = .4, Rl;   // in the stable's frame; rl: the roll's clock
            public bool Gz = true;                                                          // grazing (head down)
            public int Rs;                                                                  // the side it rolls to, ±1
        }

        public sealed class Puff { public double X, Y, Z, T, Vx, Vz, S; }   // a dust puff (HRL.pf)

        public const double SCALE = 1.2;                                  // the paddock horse's size
        public static readonly double[] HEAD = { 0, .42, .17 };           // HRS_PV: where the head turns on the body
        public const double BLOB_X = 1.3, BLOB_Z = 2.3;                    // its shadow
        public const int PUFF_COL = 0xd6c7a6; public const double PUFF_A = .45;
        public const string ROLL = "Лошадь валяется на спине ногами кверху";

        public readonly Horse H = new Horse();                 // pdk
        public readonly List<Puff> Puffs = new List<Puff>();   // HRL.pf
        public double Neigh = 14;                              // stbNeigh
        public bool Said;                                      // HRL.said: told while it rolls
        public int Rolls;                                      // HRL.n: rolls seen
        public bool Reduced;                                   // reducedMotion
        public Func<double> Rand;                              // Math.random; a seeded one by default
        public Func<double, double, double, bool> NearBy;      // nearBy58(x, z, r)
        public Func<double> CamDist;                           // cam.dist
        public Func<string, bool> ChronOnce;
        public Func<double> Eve;                               // eve: the cart stays home late in the evening
        public Func<bool> Rain;                                // weather.cur === 'rain' && weather.k > .5: and in heavy rain
        public readonly Cart Cart;                             // crt (step U95)
        public Wind Wind = new Wind();
        public event Action<string, float> Toast;
        readonly LandShape land; readonly Lands lands; readonly Construction sites;
        readonly Random rnd = new Random(94);

        public Stable(LandShape land, Lands lands, Construction sites) { this.land = land; this.lands = lands; this.sites = sites; Cart = new Cart(land, lands, sites, this); }

        double R() => Rand != null ? Rand() : rnd.NextDouble();
        internal double Rnd() => R();
        static double SS(double a, double b, double x) => TerraMath.SStep(a, b, x);
        static double Wrap(double a) { while (a > Math.PI) a -= 6.283; while (a < -Math.PI) a += 6.283; return a; }

        // bOf70('stable'): the finished stable, not under the clouds
        public Building B()
        {
            var b = sites.List.Find(x => x.T == "stable" && x.Done && !x.Ruin);
            return b != null && !lands.Hidden(land.Idx(b.I, b.J)) ? b : null;
        }

        // hrlPose(r, s): the body's centre height, its roll (z) and its pitch (x) at r seconds into the roll
        public static double[] Pose(double r, int s, bool reduced = false)
        {
            double m = reduced ? .4 : 1, down = SS(0, 1.6, r) * (1 - SS(6.3, 7.3, r));
            double rz = s * (1.45 * SS(1.2, 2, r) * (1 - SS(6.3, 7.2, r)) + 1.6 * SS(2, 2.6, r) * (1 - SS(5.4, 6.2, r)));
            rz += s * .3 * Math.Sin((r - 2.6) * 6.5) * SS(2.6, 3, r) * (1 - SS(5, 5.4, r)) * m + .14 * Math.Sin((r - 7.3) * 32) * (r > 7.3 ? 1 - SS(7.3, 8.3, r) : 0) * m;
            double rx = r < 1.2 ? .18 * Math.Sin(Math.PI * r / 1.2) : r > 6.3 && r < 7.3 ? -.25 * Math.Sin(Math.PI * (r - 6.3)) : 0;
            return new[] { .36 - .25 * down, rz, rx };
        }

        // where the horse's origin goes and how it tilts (put68 / hrlPut): over its spot in the paddock, and while it rolls
        // moved so that the body's centre (y .36 on the model) stays over the spot, since the model turns about its feet
        public void Frame(double[] p, out double x, out double y, out double z, out double rx, out double rz)
        {
            double gx = p[0] + H.X, gy = p[1] + .012, gz = p[2] + H.Z;
            x = gx; y = gy; z = gz; rx = rz = 0;
            if (H.Rl <= 0) return;
            var q = Pose(H.Rl, H.Rs != 0 ? H.Rs : 1, Reduced);
            double ox = .36 * Math.Sin(q[1]) * SCALE, oy = (q[0] - .36 * Math.Cos(q[1])) * SCALE;
            x = gx + ox * Math.Cos(H.A); y = gy + oy; z = gz - ox * Math.Sin(H.A); rx = q[2]; rz = q[1];
        }

        // hrlPut's side effects: dust while it wriggles (every .28 s) and shakes (every .12 s), and the toast once it is on its back
        void Rolling(double x, double gy, double z, double dt)
        {
            double r = H.Rl, r0 = r - dt;
            if (dt <= 0) return;
            bool near = NearBy != null && NearBy(x, z, 13);
            if (near && r0 < 1.9 && r >= 1.9) this.Beep(70, .16, .03, "triangle", 48);
            if (near && r0 < 7.35 && r >= 7.35) this.Hiss(1300, 600, .45, .03, .6);
            double dusty = r > 2.6 && r < 5.4 ? .28 : r > 7.3 && r < 8.2 ? .12 : 0;
            if (dusty > 0 && Math.Floor(r / dusty) != Math.Floor(r0 / dusty))
                for (int k = 0; k < (r > 7 ? 3 : 2); k++)
                {
                    if (Puffs.Count >= 20) Puffs.RemoveAt(0);
                    double a = R() * 6.283, d = (.1 + R() * .25) * SCALE;
                    var f = new Puff { X = x + Math.Sin(a) * d, Y = gy + .05 * SCALE + (r > 7 ? .25 * SCALE * R() : 0), Z = z + Math.Cos(a) * d };
                    f.Vx = Math.Sin(a) * .12 + Math.Sin(Wind.A) * Wind.S * .1; f.Vz = Math.Cos(a) * .12 + Math.Cos(Wind.A) * Wind.S * .1;
                    f.S = (.05 + R() * .04) * SCALE;
                    Puffs.Add(f);
                }
            if (r0 < 3 && r >= 3 && near && (CamDist != null ? CamDist() : 0) < 40 && !Said)
            {
                Said = true; Rolls++;
                if (ChronOnce == null || ChronOnce("hrl1")) Toast?.Invoke(ROLL, 3.2f);
            }
        }

        // updateStable70's paddock and updateHrl334: returns the stable when there is one to draw
        public Building Update(double dt)
        {
            var s = B();
            if (s != null)
            {
                var p = Evening.Origin(land, s.I, s.J);
                var h = H;
                double dx = h.Tx - h.X, dz = h.Tz - h.Z, d = Math.Sqrt(dx * dx + dz * dz);
                if (h.Rl > 0) { h.Rl += dt; h.Tx = h.X; h.Tz = h.Z; h.Gz = true; if (h.Rl > 9) { h.Rl = 0; h.T = 2; } }
                else if (d > .03)
                {
                    double st = Math.Min(d, .28 * dt);
                    h.X += dx / d * st; h.Z += dz / d * st; h.A += Wrap(Math.Atan2(dx, dz) - h.A) * Math.Min(1, dt * 2.5); h.Gz = false;
                }
                else if ((h.T -= dt) <= 0)
                {
                    if (R() < .07) { h.Rl = .001; h.Rs = R() < .5 ? 1 : -1; h.T = 1; }
                    else if (R() < .5) { h.Gz = !h.Gz; h.T = 3 + R() * 5; }
                    else { h.Tx = -1.38 + R() * .76; h.Tz = .15 + R() * 1.25; h.T = 1 + R() * 2; }
                }
                h.Hd += ((h.Gz && d <= .03 ? 1.05 : .12) - h.Hd) * Math.Min(1, dt * 2);
                if (h.Rl > 0) Rolling(p[0] + h.X, p[1] + .012, p[2] + h.Z, dt);
                if ((Neigh -= dt) <= 0)   // the neigh
                {
                    Neigh = 20 + R() * 24;
                    if (NearBy != null && NearBy(s.I + 1, s.J + 1, 12)) { this.Beep(760, .18, .006, "sawtooth", 940); this.Beep(900, .4, .005, "sawtooth", 560, .16); }
                }
                Cart.Update(dt, s, p, sites.List.IndexOf(s) + 1);
            }
            else Cart.Reset();
            // the dust drifts up with the wind and is gone in 1.3 s
            for (int k = Puffs.Count - 1; k >= 0; k--)
            {
                var f = Puffs[k];
                f.T += dt;
                if (f.T > 1.3) { Puffs.RemoveAt(k); continue; }
                f.X += f.Vx * dt; f.Z += f.Vz * dt; f.Y += .07 * dt;
            }
            if (!(H.Rl > 0)) Said = false;
            return s;
        }

        // a puff's size: it grows to three times and fades out over its last 40 %
        public static double PuffSize(Puff f)
        {
            double e = f.T / 1.3;
            return Math.Max(.001, f.S * (1 + 2 * e) * (1 - SS(.6, 1, e)));
        }
    }
}
