// Step U942: the reindeer of the snowy valley, the page's updateReindeer (v63) that never came to this game, for its valley is never under snow; Glory's map has a snowy land of its own (Core/Dweller). A bull
// with great antlers, three cows with small ones and a calf without any go about together: they look round, graze under the snow with their heads down, one digs for the moss with a hoof and the snow flies,
// and every half a minute the herd moves on a little, each on its own path. The calf keeps to its mother. Now and then one grunts. The models are this game's own.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Reindeer : Dweller
    {
        public static readonly string[] MADE = { "own_rdr_body", "own_rdr_bull", "own_rdr_cow", "own_rdr_calf", "own_rdr_fore", "own_rdr_hind" };
        public const int N = 5, CALF = 4; const double SIZE = 1.25, LEG = .30, ROUND = 6.5;
        public static readonly double[] NECK = { 0, .400, .150 };                                       // where the head turns on the body
        static readonly double[][] HIP = { new[] { -.052, .300, .118 }, new[] { .052, .300, .118 }, new[] { -.054, .305, -.122 }, new[] { .054, .305, -.122 } };
        static readonly double[][] COLS = { new[] { .84, .80, .76 }, new[] { 1, .98, .95 }, new[] { 1.18, 1.14, 1.08 }, new[] { .92, .93, .95 }, new[] { 1.02, .92, .82 } };
        static readonly double[] LARGE = { 1.12, 1, .97, 1.02, .66 };
        public enum Does { Stands, Grazes, Digs }
        public sealed class Deer : Walker { public Does Does; public double Nod, Kick; }
        public readonly List<Deer> Herd = new List<Deer>(); double moveIn, grunt = 8; Berths room;
        public readonly Part Bodies, Bull, Cows, Calf, Fore, Hind, Snow; public readonly List<Stable.Puff> Flakes = new List<Stable.Puff>(); public int Digs;

        public Reindeer(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 942) : base(land, lands, sites, folk, seed, SNOW, 5, 13)
        {
            Bodies = NewTinted(MADE[0], N, true); Bull = NewTinted(MADE[1], 1, true); Cows = NewTinted(MADE[2], N, true); Calf = NewTinted(MADE[3], 1, true); Fore = NewTinted(MADE[4], 2 * N, true); Hind = NewTinted(MADE[5], 2 * N, true);
            Snow = NewPart("own_snow_puff", 24, false, 0xf4f7fc, .38);
        }
        protected override void Gone() { Herd.Clear(); Flakes.Clear(); }

        // nobody stands or is on the way to so near a place
        bool Room(Deer me, double x, double z) => Herd.TrueForAll(o => o == me || Hyp(o.X - x, o.Z - z) > .85 && Hyp(o.Tx - x, o.Tz - z) > .85);
        // nor on the straight way there
        bool Free(Deer me, double x, double z)
        {
            double dx = x - me.X, dz = z - me.Z, l = dx * dx + dz * dz; if (l < 1e-6) return true;
            foreach (var o in Herd) { if (o == me || o.Walks) continue; double q = Math.Max(0, Math.Min(1, ((o.X - me.X) * dx + (o.Z - me.Z) * dz) / l)); if (q > 0 && Hyp(me.X + dx * q - o.X, me.Z + dz * q - o.Z) < .42) return false; }
            return true;
        }
        void Gather()
        {
            Mx = Hx; Mz = Hz; moveIn = 14 + Rand() * 12;
            for (int k = 0; k < N; k++)
            {
                double x, z; if (k == CALF) { if (Herd.Count < CALF) return; var mom = Herd[1]; if (!Place(mom.X, mom.Z, .45, .8, ROUND, (a, b) => Hyp(a - mom.X, b - mom.Z) > .4, out x, out z)) return; } else if (!Place(Mx, Mz, .2, 2.1, ROUND, (a, b) => Room(null, a, b), out x, out z)) continue;
                Herd.Add(new Deer { X = x, Z = z, Tx = x, Tz = z, A = Rand() * 2 * Math.PI, T = Rand() * 4, Ph = Rand() * 2 * Math.PI, Size = LARGE[k] });
            }
        }

        public override void Update(double dt, double t)
        {
            Hide(); bool on = Here(dt, 24, 46, .85); Fade += ((on ? 1 : 0) - Fade) * Math.Min(1, dt * .7); if (Fade < .02) { if (!on && Herd.Count > 0) Gone(); return; }
            if (Herd.Exists(d => !Life(CellAt(d.X, d.Z)))) Gone();        // somebody has built there
            if (Herd.Count == 0 && on) Gather(); if (Herd.Count < 2) { Herd.Clear(); return; }
            if ((moveIn -= dt) <= 0) On();
            room ??= new Berths(land, N, .62, .26);
            for (int k = 0; k < Herd.Count; k++)
            {
                var d = Herd[k]; bool calf = k == CALF; if (d.T > 0 || !d.Walks) d.T -= dt; bool goes = March(d, dt, d.Walks && d.T > 0 ? 0 : calf ? .42 : .34, LEG * SIZE);
                if (!goes && d.T <= 0) Choose(d, calf);
                bool still = !d.Walks || d.T > 0; double want = still && d.Does == Does.Grazes ? 1.56 + Math.Sin(t * 2.1 + d.Ph) * .07 : still && d.Does == Does.Digs ? 1.05 : .10 + Math.Sin(t * .5 + d.Ph) * .12; d.Nod += (want - d.Nod) * Math.Min(1, dt * 1.9);
                double pit = .07 * Math.Max(0, Math.Min(1, d.Nod)); if (still && d.Does == Does.Digs) Dig(d, dt); else d.Kick += (0 - d.Kick) * Math.Min(1, dt * 6);
                double gx = d.X, gz = d.Z; room.At(k, ref gx, ref gz, d.A, true, goes, d.Size); double size = SIZE * d.Size * Fade, look = d.Does == Does.Stands ? Math.Sin(t * .33 + d.Ph * 2) * .45 : 0; var col = COLS[k];
                var body = Stand(gx, gz, Fell(d) + Math.Abs(Math.Sin(d.Turn)) * .010 * d.Go, d.A, pit, 0, size); Bodies.Add(body, col);
                (k == 0 ? Bull : calf ? Calf : Cows).In(col).Put(body, M4.T(NECK[0], NECK[1], NECK[2]), M4.RY(look), M4.RX(d.Nod));
                for (int l = 0; l < 4; l++) { double sw = Leg(d, l); if (l == 1) sw -= d.Kick; (l < 2 ? Fore : Hind).In(col).Put(body, M4.T(HIP[l][0], HIP[l][1], HIP[l][2]), M4.RX(sw - pit)); }
            }
            room.Part(dt); Fly(dt);
            if (Fade < .7) return; Tell("reindeer1", "По снежной долине бродят северные олени");
            if ((grunt -= dt) <= 0) { grunt = 10 + Rand() * 14; var d = Herd[(int)(Rand() * Herd.Count)]; if (NearBy(d.X, d.Z, 13)) Beep(130, .25, .012, "sawtooth", 105); }
        }

        // the herd goes on: each to a place of its own round the new middle, one after another
        void On()
        {
            moveIn = 20 + Rand() * 16; if (!Place(Mx, Mz, 1.8, 3.8, ROUND - 1.5, null, out double x, out double z)) return; Mx = x; Mz = z;
            for (int k = 0; k < Herd.Count; k++) { var d = Herd[k]; if (Near(d, k == CALF, out double px, out double pz)) { d.To(px, pz); d.Does = Does.Stands; d.T = .1 + Rand() * 2; } }
        }
        bool Near(Deer d, bool calf, out double px, out double pz)
        {
            double cx = calf ? Herd[1].Tx : Mx, cz = calf ? Herd[1].Tz : Mz, r = calf ? .75 : 2.1;
            for (int q = 0; q < 12; q++) { double a = Rand() * 2 * Math.PI, l = Math.Sqrt(Rand()) * r + (calf ? .3 : 0); px = cx + Math.Sin(a) * l; pz = cz + Math.Cos(a) * l; if (land.Inb((int)Math.Floor(px), (int)Math.Floor(pz)) && (calf ? Hyp(px - cx, pz - cz) > .45 : Room(d, px, pz)) && Free(d, px, pz) && Straight(d.X, d.Z, px, pz)) return true; }
            px = d.X; pz = d.Z; return false;
        }
        void Choose(Deer d, bool calf)
        {
            double r = Rand(); if (calf && Hyp(d.X - Herd[1].X, d.Z - Herd[1].Z) > 1.1 && Near(d, true, out double mx, out double mz)) { d.To(mx, mz); d.Does = Does.Stands; return; }
            if (r < .50) { d.Does = Does.Grazes; d.T = 4 + Rand() * 6; } else if (r < .66 && !calf) { d.Does = Does.Digs; d.T = 2.4 + Rand() * 1.2; Digs++; } else if (r < .84 && Near(d, calf, out double px, out double pz)) { d.To(px, pz); d.Does = Does.Stands; } else { d.Does = Does.Stands; d.T = 1.5 + Rand() * 3; }
        }

        // a fore hoof strikes back through the snow, two and a half times a second
        void Dig(Deer d, double dt)
        {
            double was = d.Ph; d.Ph += dt * 15; d.Kick = .55 * Math.Max(0, Math.Sin(d.Ph)) + .1; if (Math.Floor(was / (2 * Math.PI)) == Math.Floor(d.Ph / (2 * Math.PI)) || !NearBy(d.X, d.Z, 16)) return;
            for (int q = 0; q < 2; q++)
            {
                if (Flakes.Count >= 24) Flakes.RemoveAt(0); double s = .15 * SIZE * d.Size, x = d.X + Math.Sin(d.A) * s + Math.Cos(d.A) * .06, z = d.Z + Math.Cos(d.A) * s - Math.Sin(d.A) * .06, a = d.A + Math.PI + (Rand() - .5) * 1.1;
                Flakes.Add(new Stable.Puff { X = x + TerraMath.Wdx(x, z), Y = land.StandY(x, z) + .04, Z = z + TerraMath.Wdz(x, z), Vx = Math.Sin(a) * .45, Vz = Math.Cos(a) * .45, S = .035 + Rand() * .03 });
            }
        }
        void Fly(double dt)
        {
            for (int k = Flakes.Count - 1; k >= 0; k--) { var f = Flakes[k]; f.T += dt * 1.6; if (f.T > 1.3) { Flakes.RemoveAt(k); continue; } f.X += f.Vx * dt; f.Z += f.Vz * dt; f.Vx *= 1 - Math.Min(1, dt * 2); f.Vz *= 1 - Math.Min(1, dt * 2); f.Y += (.32 - f.T * .55) * dt; }
            foreach (var f in Flakes) Snow.Put(M4.T(f.X, f.Y, f.Z), M4.S(Stable.PuffSize(f), Stable.PuffSize(f), Stable.PuffSize(f)));
        }
    }

    public static partial class Herds
    {
        static readonly double[] RDRBROWN = { .205, .140, .088 }, RDRDARK = { .088, .058, .038 }, RDRMANE = { .66, .61, .53 }, RDRPALE = { .55, .49, .41 }, RDRVELVET = { .185, .120, .070 }, RDRHOOF = { .030, .024, .020 };

        static void ReindeerBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.184, .376, .018, .022, .028 }, { -.166, .374, .053, .054, .060 }, { -.122, .368, .074, .068, .074 }, { -.050, .360, .082, .068, .084 }, { .030, .358, .083, .070, .088 }, { .085, .364, .077, .080, .088 }, { .128, .376, .064, .078, .080 }, { .156, .388, .046, .056, .058 }, { .172, .394, .024, .028, .032 } });
            double[] Paint(double u, double w) { double s = Math.Sin(w); var c = Mix(RDRBROWN, RDRDARK, .7 * Ease(.35, .9, s) * Ease(1, 2.5, u)); c = Mix(c, RDRPALE, .75 * Ease(.55, .95, -s)); c = Mix(c, RDRPALE, .55 * Math.Exp(-Math.Pow((s + .28) / .16, 2)) * Ease(1.6, 2.6, u) * Ease(6, 5, u)); c = Mix(c, RDRMANE, .92 * Ease(4.2, 6.2, u)); return Mix(c, RDRMANE, Ease(1.0, .3, u) * Ease(.75, .3, s)); }
            h.Draw(m, 20, 3, Paint);
            // the coat hangs a little under the breast, the mane under the throat; a short white tail
            Fur(m, h, 4.4, 7.4, -1.9, -1.2, 26, .050, .0085, (u, w) => Mix(RDRPALE, RDRMANE, Ease(5, 7, u)), 9420, .3); Fur(m, h, 5.2, 7.4, -.5, .9, 22, .040, .0085, (u, w) => RDRMANE, 9430, .5); Fur(m, h, 5.2, 7.4, Math.PI - .9, Math.PI + .5, 22, .040, .0085, (u, w) => RDRMANE, 9440, .5);
            m.Stick(new[] { C(0, .408, -.170), C(0, .398, -.196), C(0, .366, -.204) }, new[] { .015, .015, .006 }, RDRMANE, t => 1.05, 7);
        }
        // neck, head and antlers, turning about the breast: the neck goes forward and only a little up, as a reindeer carries it
        static void ReindeerHead(Sculpt m, double antlers, bool calf)
        {
            var neck = new Hide(new[,] { { -.050, -.020, .046, .056, .068 }, { -.010, .000, .054, .060, .078 }, { .050, .034, .048, .052, .070 }, { .110, .072, .038, .042, .054 }, { .150, .098, .031, .034, .042 }, { .172, .110, .022, .024, .030 } });
            neck.Draw(m, 16, 3, (u, w) => Mix(Mix(RDRBROWN, RDRMANE, .92), RDRBROWN, Ease(.3, .95, Math.Sin(w)) * .6 * Ease(.3, 2.2, u) + .75 * Ease(3.6, 4.8, u)));
            for (int k = 0; k < 40; k++) { double u = .8 + 3.6 * k / 39, w = -Math.PI / 2 + (Sculpt.Dice(k, 9451) - .5) * 1.5; double[] p = neck.At(u, w), g = neck.Out(u, w); Lock(m, p, Sculpt.Unit(C(g[0] * .25, -1, -.30)), g, (calf ? .030 : .052) * (.7 + .6 * Sculpt.Dice(k, 9452)), .0085, RDRMANE, .84 + .4 * Sculpt.Dice(k, 9453), .05, true); }
            var head = new Hide(new[,] { { .118, .120, .020, .022, .026 }, { .138, .122, .034, .032, .042 }, { .172, .113, .0375, .032, .044 }, { .208, .094, .0310, .0265, .036 }, { .246, .071, .0255, .0235, .029 }, { .278, .052, .0260, .0245, .027 }, { .300, .040, .0220, .0200, .021 }, { .310, .034, .0125, .0110, .012 } });
            head.Draw(m, 18, 3, (u, w) => { double s = Math.Sin(w); var c = Mix(RDRBROWN, RDRDARK, .65 * Ease(1.6, 3, u)); c = Mix(c, RDRPALE, .8 * Ease(.45, .85, -s) * Ease(4.6, 3.6, u)); return Mix(c, C(.60, .56, .50), Ease(5.0, 5.6, u) * Ease(.65, .2, s)); });
            foreach (int s in new[] { -1, 1 }) Ball(m, .0135 * s, .0465, .3035, .0055, .0065, .0050, C(.012, .010, .009)); Eyes(m, .0345, .1235, .1800, .0080); Ears(m, C(.030, .143, .134), C(1, .28, -.42), C(.25, .1, 1), .056, .0165, RDRBROWN, C(.52, .45, .38));
            if (antlers <= 0) { foreach (int s in new[] { -1, 1 }) Ball(m, .0165 * s, .1540, .1440, .0075, .0100, .0075, RDRVELVET); return; }
            foreach (int s in new[] { -1, 1 })
            {
                double q = antlers; double[] V(double x, double y, double z) => C(.0165 * s + x * s * q, .148 + y * q, .142 + z * q);
                void Tine(double r, params double[][] at) { var wide = new double[at.Length]; for (int k = 0; k < wide.Length; k++) wide[k] = q * r * (1 - .45 * k / (wide.Length - 1)); m.Stick(at, wide, RDRVELVET, t => .85 + .5 * t, 7); }
                // the beam sweeps back and out, then up and forward; above it opens into a small palm of tines
                Tine(.0125, V(0, 0, 0), V(.022, .040, -.030), V(.062, .098, -.078), V(.098, .170, -.096), V(.112, .245, -.072), V(.104, .305, -.018), V(.088, .345, .040));
                Tine(.0085, V(.112, .245, -.072), V(.132, .285, -.090), V(.138, .330, -.092)); Tine(.0080, V(.108, .290, -.034), V(.126, .330, -.030), V(.128, .372, -.014)); Tine(.0075, V(.092, .335, .024), V(.100, .372, .034), V(.096, .402, .052)); Tine(.0070, V(.094, .160, -.096), V(.106, .172, -.126), V(.108, .196, -.146));
                // over the brow one goes forward: broad as a shovel on one side
                Tine(.0095, V(.010, .016, -.010), V(.016, .040, .030), V(.010, .060, .078), V(.004, .078, .112)); if (s > 0 || q < .7) Tine(.0070, V(.014, .044, .044), V(.012, .078, .070), V(.006, .104, .090)); Tine(.0080, V(.040, .066, -.052), V(.054, .092, -.008), V(.052, .112, .038), V(.046, .138, .062)); Tine(.0060, V(.053, .100, .012), V(.068, .118, .036), V(.070, .142, .050));
            }
        }
        static void ReindeerBull(Sculpt m) => ReindeerHead(m, 1.0, false);
        static void ReindeerCow(Sculpt m) => ReindeerHead(m, .52, false);
        static void ReindeerCalf(Sculpt m) => ReindeerHead(m, 0, true);
        // the legs hang from their hips; dark, with a white ring over a broad hoof
        static double[] ReindeerShin(double y) => Mix(Mix(RDRDARK, RDRBROWN, Ease(-.13, .0, y)), RDRMANE, Ease(-.274, -.262, y) * Ease(-.238, -.250, y));
        static void ReindeerFore(Sculpt m) => Leg(m, 0, 0, new[,] { { .046, 0, .008 }, { .034, .000, .030 }, { -.018, .000, .0320 }, { -.075, .001, .0225 }, { -.128, .003, .0180 }, { -.150, .004, .0190 }, { -.180, .000, .0140 }, { -.236, .000, .0130 }, { -.258, .002, .0165 }, { -.274, .006, .0165 }, { -.300, .012, .0250 } }, ReindeerShin, RDRHOOF);
        static void ReindeerHind(Sculpt m) => Leg(m, 0, 0, new[,] { { .046, .010, .010 }, { .034, .010, .040 }, { -.022, .012, .0430 }, { -.075, .010, .0310 }, { -.118, -.008, .0205 }, { -.146, -.020, .0195 }, { -.176, -.016, .0148 }, { -.236, -.004, .0134 }, { -.260, .000, .0165 }, { -.278, .005, .0165 }, { -.305, .011, .0250 } }, ReindeerShin, RDRHOOF);
    }
}
