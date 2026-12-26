// The sower (step U666), the prototype's updateSow160 (SV, svOk, svStart, svThrow): 15 to 30 s after a field is ploughed (Core/Ploughing) one of the four
// nearest free residents comes with a basket of grain, if it is day (eve under .55), not raining over .2 and the camera is within 44; else another try
// in 10 s, six in all. The sower walks the five furrows one after another, .3 a second, crossing to the next in 1.2 s, and every .75 s sways and throws
// seven grains in a fan, which fall .2 to .6 ahead; three rooks follow. On what is sown two rows of shoots grow from 8 to 48 s after the furrow was begun;
// they go with the field. The first time goes in the chronicle, with a message. Looks only.
// Step U900: on a field of ArtRevision 455 (Ploughing.Tilled) rye comes up instead (Core/Tilth).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Sower : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "sow", "cross" };
        const int GRAINS = 60, SHOOTS = 200, TRIES = 6;   // svP, SV_SPR
        protected override string Hook => "sow160";
        protected override double Patience => 70;
        readonly Ploughing field;
        public sealed class Grain { public double X, Y, Z, Vx, Vy, Vz, L; }
        public readonly List<Grain> Grains = new List<Grain>();
        public double T, A, Px, Pz, Yaw, Throw; public int Tries, Pass;   // SV.t: until it comes; how far along, where it is, its heading, until the next throw
        public readonly Part Seed, Shoot, Basket;

        public Sower(LandShape land, Lands lands, Construction sites, Folk folk, Ploughing field, int seed = 160) : base(land, lands, sites, folk, seed)
        {
            this.field = field; field.Done = () => { T = 15 + Rand() * 15; Tries = 0; }; field.Sowing = () => St == "sow"; field.Taken = () => St != "off";
            Seed = NewPart("rs_sv_seed", GRAINS, false); Shoot = NewPart("rs_sv_shoot", SHOOTS, false); Basket = NewPart("rs_sv_basket", 1, false);
        }

        public bool Ok() => EveNow < .55 && !(Wet > .2) && CamDist() < 44;   // svOk
        public override bool Takes(int c) => false;    // the field is held by the ploughing

        public bool Start(bool any)
        {
            if (St != "off" || !field.Idle || field.Furrows.Count < 1 || !any && !Ok()) return false;
            var p = field.On(field.From(0), Ploughing.Across(0)); int c = CellAt(p[0], p[1]); if (!field.Caller(p, c, out var f, out var way)) return false;
            Pass = 0; A = field.From(0); Throw = .3; Px = X = p[0]; Pz = Z = p[1]; Gy = field.Gy; Yaw = Math.Atan2(field.Ax, field.Az); T = 0; Call(f, way, c); return true;
        }
        void End() { Free(.6, 1); F = null; St = "off"; field.Scare(); }

        void Cast()                                    // svThrow
        {
            double hx = Math.Sin(Yaw), hz = Math.Cos(Yaw), d = Pass % 2 != 0 ? -1 : 1, o = Ploughing.Across(Pass);
            for (int q = 0; q < 7; q++)
            {
                if (Grains.Count >= GRAINS) Grains.RemoveAt(0);
                double ahead = .2 + Rand() * .4, across = (Rand() - .5) * .36; var to = field.On(A + d * ahead, o + across); double x = Px - hz * .07 + hx * .04, z = Pz + hx * .07 + hz * .04, y = field.Gy + .3, s = .45 + Rand() * .15;
                Grains.Add(new Grain { X = x, Y = y, Z = z, Vx = (to[0] - x) / s, Vz = (to[1] - z) / s, Vy = (field.Gy - y) / s + 2.2 * s });
            }
        }

        void Fall(double dt)
        {
            for (int n = Grains.Count - 1; n >= 0; n--) { var q = Grains[n]; q.L += dt; q.Vy -= 4.4 * dt; q.X += q.Vx * dt; q.Y += q.Vy * dt; q.Z += q.Vz * dt; if (q.Y <= field.Gy + .008 || q.L > 2) Grains.RemoveAt(n); }
            foreach (var q in Grains) { var w = Wl(q.X, q.Z); Seed.Add(M4.Yxz(w[0], q.Y, w[1], q.L * 9, q.L * 7, 0)); }
        }

        void Grow(double t)
        {
            if (field.Tilled) return;
            foreach (var q in field.Furrows)
            {
                double g = q.Sown ? Math.Max(0, Math.Min(1, (t - q.Ts - 8) / 40)) : 0, end = Math.Max(q.S0, q.S1); if (g <= 0) continue;
                for (double a = Math.Min(q.S0, q.S1) + .08; a < end && Shoot.N < SHOOTS - 1; a += .2)
                    for (int side = -1; side <= 1; side += 2)
                    {
                        var p = field.On(a, q.O + side * .09); var w = Wl(p[0], p[1]); double j = TerraMath.Hash(a * 7.1 + q.O * 3, side * .09 * 5 + 1); Shoot.Add(M4.Mul(M4.T(w[0], field.Gy + .004, w[1]), M4.RY(j * 6.28), M4.S(.8 + j * .4, g * (.7 + j * .5), .8 + j * .4)));
                    }
            }
        }

        void Begin(double t) { if (Pass >= field.Furrows.Count) return; var q = field.Furrows[Pass]; if (!q.Sown) { q.Sown = true; q.S0 = q.S1 = A; q.Ts = t; } }

        public override void Update(double dt, double t)
        {
            Hide(); Fall(dt); Grow(t);
            if (St == "off") { if (T > 0 && field.Idle && field.Furrows.Count > 0 && (T -= dt) <= 0 && !Start(false) && ++Tries < TRIES) T = 10; return; }
            if (field.Furrows.Count == 0 || (St == "go" ? Lost(dt) : Gone || F.State != "idle")) { End(); return; }
            if (St == "go") { if (!Arr) return; Next("sow", 1); Begin(t); field.Px = Px; field.Pz = Pz; field.Yaw = Yaw; field.Flock(.5); }
            Work(F, dt, t);
        }

        void Work(Folk.Person f, double dt, double t)
        {
            Folk.Drawn(f, out double fx, out double fy, out double fz); U += dt; double go; bool near = Hyp(Px - CamX(), Pz - CamZ()) < 13 && CamDist() < 40;
            if (St == "sow")
            {
                double to = field.To(Pass), d = Math.Sign(to - field.From(Pass)), sp = .3 * (Reduced ? .7 : 1); A += d * sp * dt; go = sp * dt; Yaw = Math.Atan2(field.Ax * d, field.Az * d); Begin(t);
                if (Pass < field.Furrows.Count) field.Furrows[Pass].S1 = d > 0 ? Math.Min(A, to) : Math.Max(A, to);
                if ((Throw -= dt) <= 0) { Throw = .75; Cast(); if (near) Beep(2400, .12, .0025, "triangle", 1500); }
                if (!Said && near && U > 2.5) { Said = true; Tell("sow1", "Сеятель разбрасывает зерно по бороздам"); }   // «На вспаханной полосе впервые посеяли зерно»
                if ((A - to) * d >= 0) { A = to; if (Pass >= Math.Min(Ploughing.PASSES, field.Furrows.Count) - 1) { End(); return; } Next("cross", 1.2); }
            }
            else
            {
                double e = Math.Min(1, U / 1.2); go = dt * .3; Yaw = Math.Atan2(field.Cx, field.Cz); var p = field.On(A, Ploughing.Across(Pass) + .35 * e); Px = p[0]; Pz = p[1];
                if (e >= 1) { Pass++; Next("sow", 1); Begin(t); }
            }
            if (St == "sow") { var p = field.On(A, Ploughing.Across(Pass)); Px = p[0]; Pz = p[1]; }
            field.Px = Px; field.Pz = Pz; field.Yaw = Yaw;   // the rooks follow
            double k = Math.Min(1, dt * 8), sway = St == "sow" && !Reduced ? Math.Sin((.75 - Throw) / .75 * Math.PI * 2) * .3 : 0; f.X += (Px - f.X) * k; f.Z += (Pz - f.Z) * k; f.Rot = Yaw + sway; f.SitY = go > 0 && !Reduced ? Math.Abs(Math.Sin(t * 9)) * .025 : 0;
            Basket.Add(M4.Mul(M4.T(fx, fy, fz), M4.RY(f.Rot), M4.T(-.075, .17, .02)));
        }
    }
}
