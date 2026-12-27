// Bathing the horse (step U601), the prototype's updateHorseBath187 (BH, bhStart, bhSpray): by day (eve under .5), not in rain or a storm over .2,
// the camera within 40. The place: a low bank within 10 of the view with 1.5 of water before it and 2.4 of level land behind, seen from the camera.
// A lad comes riding: in .8 s → walk to the bank → wade .85 out, up to the belly → bathe 13 s: every 1.2..2 s he splashes water over the horse, or
// it paws the water, drinks or shakes itself; at 7 s it turns round → out, dripping → back → fade .8 s → off. No resident is called: rider and
// horse are of the scene. The first bath near the view goes in the chronicle, with a message, later ones have a message at most every 240 s. The
// sounds are not ported, their random is kept. In the page the first leg stays lifted while nothing goes on (its lift of -1 is taken for a paw):
// put right here. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class HorseBath : ResidentScene
    {
        public static readonly string[] STATES = { "off", "in", "walk", "wade", "bathe", "out", "back", "fade" };
        internal static readonly double[][] HIP = { new[] { -.045, .12 }, new[] { .045, .12 }, new[] { -.045, -.12 }, new[] { .045, -.12 } };   // HORSE_HIP
        const int DROPS = 40;
        protected override string Hook => "horsebath187";
        public Action<double, double> Ripple;          // a ring on the water
        public double Hx, Hy, Hz, Yaw, Pitch, Roll, Ph, Seen01, Nt, Rt, Et, Drip, A; public int Splashes, Kicks;   // the horse: place, turn, nod, sway, its step, how much of it is there; to the next act, hoof beat and ring; how long it drips; the way to the water
        double bx, bz, sx, sz, tx, tz, toldAt = double.NaN; bool turned;
        sealed class Turn { public string K; public double U, Y0; }
        readonly List<Turn> acts = new List<Turn>(); public int Acts => acts.Count;
        sealed class Bit { public double X, Y, Z, Vx, Vy, Vz, T; }
        readonly List<Bit> drops = new List<Bit>(); public int Drops => drops.Count;
        public readonly Part Horse, Leg, Drop;

        public HorseBath(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 187) : base(land, lands, sites, folk, seed)
        {
            Cool = 70; Horse = NewPart("rs_bh_horse", 1, true); Leg = NewPart("rs_bh_leg", 4, true); Drop = NewPart("rs_bh_drop", DROPS, false, 0xe2f4ff, .85);
        }

        bool Ok() => EveNow < .5 && !(Wet > .2) && CamDist() < 40;   // bhOk
        bool Water(double x, double z) => sites.WaterAt(CellAt(x, z));
        bool Run(int c, int h) => land.Heights[c] == h && land.Bld[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !sites.WaterAt(c) && !lands.Hidden(c) && !Held(c) && (land.Obj[c] == 0 && !land.Thorny(c) || land.Obj[c] == 10);   // bhLand

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var u = ToCam(); double cx = CamX(), cz = CamZ(), best = 1e9; int bc = -1;
            for (int j = (int)Math.Floor(cz) - 10; j <= cz + 10; j++)
                for (int i = (int)Math.Floor(cx) - 10; i <= cx + 10; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j); double x = i + .5, z = j + .5, d = Hyp(x - cx, z - cz); if (d > 10 || !Bank(c) || !InSight(x, z, u[0], u[1], 3.01) || BankTaken != null && BankTaken(x, z)) continue;
                    double a = Sandpipers.WaterRot(land, sites, c), wx = Math.Sin(a), wz = Math.Cos(a); if (!Water(x + wx * .85, z + wz * .85) || !Water(x + wx * 1.5, z + wz * 1.5) || !InSight(x + wx * .85, z + wz * .85, u[0], u[1], 3.01)) continue;
                    bool ok = true; for (double s = .25; s <= 2.45 && ok; s += .25) if (!Run(CellAt(x - wx * s, z - wz * s), land.Heights[c])) ok = false;
                    double k = d + (land.Path[c] != 0 ? 1 : 0); if (ok && k < best) { best = k; bc = c; A = a; }
                }
            if (bc < 0) return false;
            C = bc; X = bx = bc % land.W + .5; Z = bz = bc / land.W + .5; double qx = Math.Sin(A), qz = Math.Cos(A); Hx = sx = bx - qx * 2.4; Hz = sz = bz - qz * 2.4; tx = bx + qx * .85; tz = bz + qz * .85;
            Yaw = A; Pitch = Roll = Seen01 = Et = Rt = 0; Nt = 1; turned = false; Said = false; acts.Clear(); Hy = land.StandY(Hx, Hz); Next("in", .8); K++; return true;
        }

        void Spray(double[] p, int n, double sp, double up, double dx = 0, double dz = 0)   // bhSpray
        {
            for (int k = 0; k < n; k++)
            {
                if (drops.Count >= DROPS) drops.RemoveAt(0);
                double a = Rand() * 6.283, vx = Math.Cos(a) * sp * Rand() + dx, vz = Math.Sin(a) * sp * Rand() + dz; drops.Add(new Bit { X = p[0], Y = p[1], Z = p[2], Vx = vx, Vz = vz, Vy = up * (.6 + Rand() * .6) });
            }
        }
        double[] Of(double lx, double ly, double lz) { double c = Math.Cos(Yaw), s = Math.Sin(Yaw); return new[] { Hx + lx * c + lz * s, Hy + ly, Hz - lx * s + lz * c }; }   // bhW

        double moved, gx, gz;                          // how far it went this frame, and where to
        bool Move(double x, double z, double sp, double dt)
        {
            double dx = x - Hx, dz = z - Hz, d = Hyp(dx, dz), st = Math.Min(d, sp * dt); if (d > 1e-4) { Hx += dx / d * st; Hz += dz / d * st; }
            moved = st; gx = x; gz = z; return d - st < .01;
        }
        void Hoof(bool near, double dt) { if (near && (Rt -= dt) <= 0) { Rt = .21; Beep(360 + Rand() * 60, .03, .004, "triangle", 300); } }

        public override void Update(double dt, double t)
        {
            double wl = WaterY(); Drop.N = 0;
            for (int k = drops.Count - 1; k >= 0; k--)
            {
                var d = drops[k]; d.T += dt; d.Vy -= 2.4 * dt; d.X += d.Vx * dt; d.Y += d.Vy * dt; d.Z += d.Vz * dt; int c = CellAt(d.X, d.Z);
                if (d.Y < (sites.WaterAt(c) ? wl : land.StandY(d.X, d.Z)) || d.T > 1.6) drops.RemoveAt(k);
            }
            foreach (var d in drops) Drop.Add(M4.T(d.X + TerraMath.Wdx(d.X, d.Z), d.Y, d.Z + TerraMath.Wdz(d.X, d.Z)));
            if (St == "off") { if ((Cool -= dt) <= 0) Cool = Start(false) ? 200 + Rand() * 120 : 25; return; }
            U += dt; bool near = NearCam(C) && CamDist() < 36; double deep = wl - .27; moved = 0; gx = gz = 0;
            if (St == "in") { Seen01 = Math.Min(1, U / .8); Hy = land.StandY(Hx, Hz); if (U >= .8) Next("walk", 1); }
            else if (St == "walk") { bool there = Move(bx, bz, .55, dt); Hy = land.StandY(Hx, Hz); Hoof(near, dt); if (there) { Next("wade", 1); Et = 0; } }
            else if (St == "wade" || St == "out") Ford(dt, near, wl, deep);
            else if (St == "bathe") Bathe(dt, t, near, deep);
            else if (St == "back") { bool there = Move(sx, sz, .55, dt); Hy = land.StandY(Hx, Hz); Hoof(near, dt); if (there) Next("fade", .8); }
            else { Seen01 = Math.Max(0, 1 - U / .8); Hy = land.StandY(Hx, Hz); if (U >= .8) { St = "off"; Horse.N = Leg.N = 0; return; } }
            if (moved > 0 && Hyp(gx - Hx, gz - Hz) > .08) Yaw += Wrap(Math.Atan2(gx - Hx, gz - Hz) - Yaw) * Math.Min(1, dt * 5);
            double pitch = 0, roll = 0, step = moved, lift = -1; if (acts.Count > 0) Play(acts[0], dt, wl, ref pitch, ref roll, ref step, ref lift);
            if (Drip > 0 && (St == "back" || St == "out")) { Drip -= dt; if (Rand() < dt * 8) { double lx = (Rand() - .5) * .12, lz = (Rand() - .5) * .3; Spray(Of(lx, .26, lz), 1, .02, 0); } }
            Pitch += (pitch - Pitch) * Math.Min(1, dt * 6); Roll += (roll - Roll) * Math.Min(1, dt * 10); Ph += step / .06 * (Reduced ? .5 : 1); Horse.N = Leg.N = 0;
            var M = M4.Yxz(Hx + TerraMath.Wdx(Hx, Hz), Hy, Hz + TerraMath.Wdz(Hx, Hz), Pitch, Yaw, Roll, Math.Max(.001, Seen01)); Horse.Add(M);
            for (int l = 0; l < 4; l++) { double sw = l == 0 && lift < 0 && lift > -1 ? lift : step > 0 ? Math.Sin(Ph + (l == 0 || l == 3 ? 0 : Math.PI)) * .5 : 0; Leg.Put(M, M4.T(HIP[l][0], .245, HIP[l][1]), M4.RX(sw)); }
        }

        void Ford(double dt, bool near, double wl, double deep)   // into the water, or out of it
        {
            bool into = St == "wade", there = Move(into ? tx : bx, into ? tz : bz, .28, dt); double k = Math.Max(0, Math.Min(1, Hyp(Hx - bx, Hz - bz) / .85)), g = land.StandY(bx, bz); Hy = g + (deep - g) * (k * k * (3 - 2 * k));
            if ((Et -= dt) <= 0) { Et = .35; if (k > .3) { var p = Of(0, 0, .2); Ripple?.Invoke(p[0], p[2]); p[1] = wl + .02; if (near) Beep(240, .12, .005, "sawtooth", 120); Spray(p, 3, .25, .6); } }
            if (!into) Drip = 4;
            if (there) { if (into) { Next("bathe", 13); Nt = .8; if (near) { Beep(760, .25, .008, "sawtooth", 980); Beep(980, .35, .007, "sawtooth", 520, .22); } } else Next("back", 1); }
        }

        void Bathe(double dt, double t, bool near, double deep)
        {
            Hy = deep + .012 * Math.Sin(t * 1.7);
            if (!Said && near && U > 1) { Said = true; if (ChronOnce == null || ChronOnce("horsebath1") || double.IsNaN(toldAt) || t - toldAt > 240) { toldAt = t; Say("Купают коня: брызги летят во все стороны!"); } }   // «Летом впервые купали коня в реке»
            if (U >= 7 && !turned) { turned = true; acts.Add(new Turn { K = "turn", Y0 = Yaw }); }
            if ((Nt -= dt) <= 0 && acts.Count == 0) { Nt = 1.2 + Rand() * .8; double r = Rand(); acts.Add(new Turn { K = r < .3 ? "splash" : r < .6 ? "paw" : r < .8 ? "drink" : "shake" }); }
            if (U >= 13 && acts.Count == 0) { Next("out", 1); Et = 0; }
        }

        // the act that is on
        void Play(Turn a, double dt, double wl, ref double pitch, ref double roll, ref double step, ref double lift)
        {
            a.U += dt; double e = a.U; bool At(double s) => e - dt < s && e >= s; bool near = NearCam(C) && CamDist() < 36; double last = 1;
            if (a.K == "splash") { if (At(.15)) { for (int sd = -1; sd <= 1; sd += 2) Spray(Of(sd * .1, .5, .05), 5, .12, .9); Splashes++; if (near) Beep(300, .2, .007, "sawtooth", 110); } roll = .03 * Math.Sin(e * 12); last = .9; }
            else if (a.K == "paw")
            {
                lift = -.95 * Math.Max(0, Math.Sin(Math.PI * Math.Min(1, e / .5))); last = 1.1;
                if (At(.42)) { var p = Of(-.045, 0, .3); Ripple?.Invoke(p[0], p[2]); p[1] = wl + .03; Spray(p, 9, .35, 1.4, Math.Sin(Yaw) * .3, Math.Cos(Yaw) * .3); Kicks++; if (near) Beep(220, .22, .009, "sawtooth", 80); }
            }
            else if (a.K == "drink") { pitch = .2 * Math.Sin(Math.PI * Math.Min(1, e / 1.8)); last = 1.8; if (near && e > last) Beep(150, .32, .009, "sawtooth", 95); if (At(.7)) { var p = Of(0, 0, .42); Ripple?.Invoke(p[0], p[2]); } }
            else if (a.K == "shake")
            {
                if (near && At(.2)) Beep(180, .3, .007, "sawtooth", 120);
                roll = (Reduced ? .04 : .12) * Math.Sin(e * 28) * Math.Max(0, 1 - e); if (At(.2)) for (int sd = -1; sd <= 1; sd += 2) Spray(Of(sd * .08, .32, 0), 5, .2, .7, Math.Cos(Yaw) * sd * .5, -Math.Sin(Yaw) * sd * .5);
            }
            else { double k = Math.Min(1, e / 2.4); Yaw = a.Y0 + Math.PI * k * k * (3 - 2 * k); step = dt * .25; last = 2.4; if (e > last) Yaw = a.Y0 + Math.PI; }
            if (e > last) acts.RemoveAt(0);
        }
    }
}
