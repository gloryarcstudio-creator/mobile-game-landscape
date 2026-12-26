// Reaping (step U900, not on the page): when the rye on the ploughed field (Core/Ploughing, Core/Sower, Core/Tilth) is ripe, by day (eve under .6), not in rain or a storm over .2, the camera within 44 and the field
// within 26 of the view, two of the nearest free residents come. One goes along the rows with a scythe, a swing in 1.25 s, .2 a second; behind the blade only stubble is left. The other follows on every second row,
// bends down at each place for 2.6 s, binds a sheaf and sets up a stook; if only one can come, that one does the one and then the other. When all is reaped both go. The stooks dry for 75 s, then they go one by one, the soil sinks in 14 s and grass grows there again; the field is free
// (Ploughing.Leave). When the residents are called away the rest is reaped later. Looks only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Reaping : CompanyScene
    {
        public const int STOOKS = 12, STRAWS = 40; public const double SWING = 1.25, PACE = .2, BIND = 2.6, DRY = 75, SINK = 14, AHEAD = .30;     // AHEAD: how far before the reaper the blade cuts
        public static readonly string[] STATES = { "off", "go", "reap" }, MADE = { "rs_rp_sheaf", "rs_rp_stook", "rs_rp_straw" };   // its models (Core/Provisions)
        protected override string Hook => "reap900";
        public sealed class Stook { public double X, Z, Ry, Size; public int Row; }
        public readonly List<Stook> Stooks = new List<Stook>();
        public double Dried; public int Row, Knot;    // how long the stooks have stood; the row that is reaped; how many places the binder has done
        public readonly Part Blade, Sheaf, Stand, Straw;
        readonly Ploughing field; double cross, bind, swung; bool done;
        bool Mown => field.Furrows.Exists(q => q.Sown) && NextRow(0) >= field.Furrows.Count;
        public sealed class Bit { public double X, Y, Z, Vx, Vy, Vz, L, R; }
        public readonly List<Bit> Bits = new List<Bit>();

        public Reaping(LandShape land, Lands lands, Construction sites, Folk folk, Ploughing field, int seed = 900) : base(land, lands, sites, folk, seed)
        {
            this.field = field; Cool = 20; var was = field.Taken; field.Taken = () => was != null && was() || St != "off" || Stooks.Count > 0;
            Blade = NewPart("rs_hay_scythe", 1, true); Sheaf = NewPart("rs_rp_sheaf", 1, true); Stand = NewPart("rs_rp_stook", STOOKS, true); Straw = NewPart("rs_rp_straw", STRAWS, false);
        }

        // the rows that have rye on them, all of it ripe and some of it still there
        public bool Ready(double t)
        {
            bool any = false; foreach (var q in field.Furrows) { if (!q.Sown) continue; double long_ = Math.Abs(q.S1 - q.S0); if (!Tilth.Ripe(t - q.Ts, long_)) return false; any |= q.Cut < long_ - .01; }
            return any && field.Idle;
        }
        double now;
        public override bool Ok() => field.Tilled && EveNow < .6 && !(Wet > .2) && CamDist() < 44 && field.Idle && Hyp(Mid[0] - CamX(), Mid[1] - CamZ()) < 26 && Ready(now);
        double[] Mid => field.On(field.L / 2.0, 1);
        public override bool Takes(int c) => false;    // the field is held by the ploughing
        protected override double Again => 6;
        protected override double Called() => 40;

        double Long(int k) => Math.Abs(field.Furrows[k].S1 - field.Furrows[k].S0);
        double[] Along(int k, double s, double aside = 0) { double from = field.From(k), way = Math.Sign(field.To(k) - from); return field.On(from + way * s, Ploughing.Across(k) + aside); }
        double Way(int k) { double way = Math.Sign(field.To(k) - field.From(k)); return Math.Atan2(field.Ax * way, field.Az * way); }
        int NextRow(int k) { while (k < field.Furrows.Count && (!field.Furrows[k].Sown || field.Furrows[k].Cut >= Long(k) - .01)) k++; return k; }

        public override bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false; int k = NextRow(0); if (k >= field.Furrows.Count) return false;
            var a = Along(k, 0); var b = Along(k, Math.Min(.8, Long(k))); var m = Mid; if (!Gather(m[0], m[1], new[] { a, b }, 1, 12)) return false;
            Row = k; C = CellAt(m[0], m[1]); X = m[0]; Z = m[1]; Gy = field.Gy; cross = 0; bind = -1; swung = 0; done = false; Dried = 0; if (Stooks.Count == 0) Knot = 0; return true;
        }
        protected override void End() { Dismiss(.6, 1); St = "off"; Cool = 12; }

        // where the binder sets up stooks: on every second row, each a good step from the next
        List<double[]> Places()
        {
            var l = new List<double[]>(); for (int k = 0; k < field.Furrows.Count; k += 2) { if (!field.Furrows[k].Sown) continue; double long_ = Long(k); int n = Math.Max(1, (int)Math.Round(long_ / 1.15)); for (int i = 0; i < n; i++) l.Add(new[] { k, long_ * (i + (k % 4 == 0 ? .42 : .62)) / n }); }
            if (l.Count > STOOKS) l.RemoveRange(STOOKS, l.Count - STOOKS); return l;
        }

        public override void Update(double dt, double t)
        {
            now = t; Hide(); Fly(dt); if (field.Furrows.Count == 0) { Stooks.Clear(); if (St != "off") End(); }
            Standing(dt); if (!field.Tilled || Meeting(dt, "reap", 1)) return; if (field.Furrows.Count == 0 || Broken) { End(); return; }
            foreach (var f in Band) f.Wait = 99; U += dt; if (Band.Count > 1 || !done) Reap(Band[0], dt, t); if (Band.Count > 1 || done) Bind(Band[Band.Count - 1], dt); if (done && bind < -1.5) { End(); Cool = 30; }
        }

        void Reap(Folk.Person f, double dt, double t)
        {
            bool near = Hyp(f.X - CamX(), f.Z - CamZ()) < 13 && CamDist() < 40; double x, z, face, tilt = .12;
            if (Row >= field.Furrows.Count) { done = true; x = f.X; z = f.Z; face = f.Rot; tilt = 0; }
            else
            {
                var q = field.Furrows[Row]; double long_ = Long(Row); face = Way(Row);
                if (cross > 0) { cross = Math.Max(0, cross - dt); var p = Along(Row, -AHEAD); x = p[0]; z = p[1]; }          // to the beginning of the next row
                else
                {
                    swung += dt; double w = swung / SWING, part = w - Math.Floor(w), slow = Reduced ? .7 : 1; q.Cut = Math.Min(long_, q.Cut + dt * PACE * slow * (part < .55 ? 1.5 : .39)); face += Reduced ? 0 : .5 * Math.Cos(part * 2 * Math.PI);
                    if (part >= .1 && part - dt / SWING < .1 && near) Hiss(1500, 760, .36, .035, 1.5);
                    if (!Reduced && part < .55 && Rand() < dt * 34 && Bits.Count < STRAWS) { var c = Along(Row, q.Cut, (Rand() - .5) * .3); var s = Wl(c[0], c[1]); double a = Rand() * 6.28, v = .15 + Rand() * .35; Bits.Add(new Bit { X = s[0], Y = Gy + .08 + Rand() * .12, Z = s[1], Vx = Math.Cos(a) * v, Vy = .5 + Rand() * .5, Vz = Math.Sin(a) * v, R = Rand() * 6 }); }
                    if (!Said && near && U > 3) { Said = true; Tell("reap1", "Рожь поспела: житель косит, а сосед вяжет снопы"); }
                    var p = Along(Row, q.Cut - AHEAD); x = p[0]; z = p[1]; if (q.Cut >= long_ - 1e-9) { Row = NextRow(Row + 1); cross = 1.6; }
                }
            }
            double go = Math.Min(1, dt * 5); f.X += (x - f.X) * go; f.Z += (z - f.Z) * go; Lean(f, face, tilt, dt, 9); if (!done) Blade.Add(M4.Mul(Body(f, false), M4.T(.08, .22, .04), M4.RX(.6)));
        }

        // bind: under 0 the binder walks to the next place, from 0 on it works there; -2: there is none left
        void Bind(Folk.Person f, double dt)
        {
            var l = Places(); if (Knot >= l.Count) { bind = -2; Lean(f, null, 0, dt); return; } int k = (int)l[Knot][0]; double s = l[Knot][1]; bool mown = field.Furrows[k].Cut > Math.Min(Long(k) - .01, s + 1.0);
            var at = Along(k, s); double way = Way(k); var by = Along(k, s - .26);
            if (bind < 0)
            {
                bind = -1; if (!mown) { Lean(f, null, 0, dt); f.SitY = 0; if (done) Knot++; return; } double dx = by[0] - f.X, dz = by[1] - f.Z, d = Hyp(dx, dz), step = .42 * dt; if (d <= step) { f.X = by[0]; f.Z = by[1]; bind = 0; return; }
                f.X += dx / d * step; f.Z += dz / d * step; Lean(f, Math.Atan2(dx, dz), 0, dt); f.SitY = Reduced ? 0 : Math.Abs(Math.Sin(U * 8)) * .025; return;
            }
            bind += dt; double e = Math.Min(1, bind / BIND), bent = SStep(0, .2, e) * (1 - SStep(.78, .96, e)); f.SitY = 0; Lean(f, way, .62 * bent + (Reduced ? 0 : .07 * bent * Math.Sin(bind * 9)), dt); var w = Wl(at[0], at[1]);
            if (e < .82) { double g = SStep(.12, .6, e); if (g > 0) Sheaf.Add(M4.Mul(M4.T(w[0], Gy + .035, w[1]), M4.RY(way + Math.PI / 2), M4.S(.4 + 1.2 * g, .3 + 1.2 * g, 1.1))); }
            else if (Stooks.Count <= Knot) Stooks.Add(new Stook { X = w[0], Z = w[1], Ry = way + Rand() * .6 - .3, Row = k });
            if (e >= 1) { Knot++; bind = -1; }
        }

        // the stooks: they come up when they are set, dry, and go one by one with the soil
        void Standing(double dt)
        {
            bool over = St == "off" && field.Tilled && Mown; if (over) Dried += dt; double gone = Dried - DRY; int n = Stooks.Count;
            for (int k = 0; k < n; k++) { var s = Stooks[k]; s.Size = gone > k * .8 ? Math.Max(0, s.Size - dt / .7) : Math.Min(1, s.Size + dt / .4); double g = SStep(0, 1, s.Size); if (g > .01) Stand.Add(M4.Mul(M4.T(s.X, Gy + .004, s.Z), M4.RY(s.Ry), M4.S(.6 + .4 * g, g, .6 + .4 * g))); }
            if (!over) return; field.Fallow = Math.Max(0, Math.Min(1, (gone - n * .8) / SINK)); if (field.Fallow >= 1) { Stooks.Clear(); Dried = 0; Knot = 0; field.Leave(); }
        }

        void Fly(double dt)
        {
            for (int k = Bits.Count - 1; k >= 0; k--) { var b = Bits[k]; b.L += dt; b.Vy -= 3 * dt; b.X += b.Vx * dt; b.Y += b.Vy * dt; b.Z += b.Vz * dt; if (b.Y < Gy + .03 || b.L > 1.6) Bits.RemoveAt(k); }
            foreach (var b in Bits) Straw.Add(M4.Yxz(b.X, b.Y, b.Z, b.L * 7, b.R + b.L * 5, 0));
        }
    }
}
