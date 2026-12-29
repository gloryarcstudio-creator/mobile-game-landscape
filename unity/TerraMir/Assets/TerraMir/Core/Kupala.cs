// Ivan Kupala (step U605), the prototype's seekKup, kupFolk, kupLaunch and updateKupala: on a summer evening (eve over .3), not in rain over .3, once the
// settlement is on its feet (fairWill: the hall stands and three goals are reached), an idle resident goes every other time to a free low bank within 30
// steps, six at most, with a flower wreath on the head. At the water's edge it bends down, takes the wreath off and lets it go with a burning candle,
// then stays 11..17 s in all and looks after it. The wreaths, 14 at most, drift off with the wind and go round the banks for 80..110 s. The first ones
// of an evening have a message when near the view, the very first go in the chronicle. The song is not ported. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Kupala : OutingScene
    {
        protected override string Hook => "kupala";
        public Func<bool> Will;                        // fairWill (null: yes)
        public Action<double, double> Ripple;          // a ring on the water
        public sealed class Wreath { public double X, Z, A0, Vx, Vz, A, T, L, Ph; }
        public readonly List<Wreath> Wreaths = new List<Wreath>(); public int Let;   // kupW, kupN
        public bool Told;                              // kupSaid
        sealed class Girl : Goer { public double A; public bool Gone; public Wreath W; }   // f.kA, .kL, .kW
        const int MAX = 14;
        public readonly Part Ring, Head, Flame;
        readonly List<double[]> bodies = new List<double[]>();

        public Kupala(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 61) : base(land, lands, sites, folk, seed)
        {
            Ring = NewPart("rs_kup_wreath", 16, false); Head = NewPart("rs_kup_head", 24, false); Flame = NewPart("rs_kup_flame", 16, false, 0xffc35a); for (int k = 0; k < MAX; k++) NewLight(0xffce89, false);   // (1, .62, .25) in linear light
        }

        public bool On() => EveNow > .3 && !(Wet > .3) && (Will == null || Will());   // kupOn
        bool Shore(int c) => Sandpipers.LowShore(land, lands, sites, c) && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.StairCell[c] == 0 && !lands.Hidden(c) && !land.Drowned(c);

        public override bool Wander(Folk.Person f)   // seekKup
        {
            if (!On() || Rand() >= .5 || Goers.Count >= 6) return false;
            var p = folk.BfsPath(folk.CellOf(f), x => Shore(x) && Empty(x), folk.Steps(30)); if (p == null || p.Count > 30) return false;
            SetOut(new Girl(), f, p); return true;
        }

        protected override bool Settle(Goer g)
        {
            if (land.Obj[g.C] != 0 || !On() || !Sandpipers.LowShore(land, lands, sites, g.C)) return false;
            var f = g.F; double a = Sandpipers.WaterRot(land, sites, g.C), e = land.Brink(g.C % land.W + .5, g.C / land.W + .5, a, .3); f.X = g.C % land.W + .5 + Math.Sin(a) * e; f.Z = g.C / land.W + .5 + Math.Cos(a) * e; f.Rot = a; f.SitY = 0;
            ((Girl)g).A = a; g.T = 0; g.Stay = 11 + Rand() * 6; return true;
        }

        void Launch(Girl g)   // kupLaunch
        {
            double s = Math.Sin(g.A), c = Math.Cos(g.A), x = g.F.X + s * .42, z = g.F.Z + c * .42; for (double q = .54; q < 1.2 && land.ArtRevision >= 455 && !sites.WaterAt(CellAt(x, z)); q += .12) { x = g.F.X + s * q; z = g.F.Z + c * q; } if (!sites.WaterAt(CellAt(x, z))) return;
            if (Wreaths.Count >= MAX) Wreaths.RemoveAt(0);
            double a0 = g.A + (Rand() - .5) * .6, a = Rand() * 6.283, l = 80 + Rand() * 30, ph = Rand() * 6; g.W = new Wreath { X = x, Z = z, A0 = a0, Vx = s * .08, Vz = c * .08, A = a, L = l, Ph = ph };
            Wreaths.Add(g.W); Let++; Ripple?.Invoke(x, z); if (Told) return;
            Told = true; if (ChronOnce == null || ChronOnce("kup1") || NearCam(CellAt(x, z))) Say("Иван Купала: жители пускают по воде венки со свечками");   // «Летним вечером на Ивана Купалу жители впервые пустили по воде венки со свечками»
        }

        void Act(Girl g, double dt, bool on)   // kupFolk
        {
            var f = g.F; double v = g.T += dt;
            if (v < 1.1) { double e = Math.Min(1, v / .6); f.SitY = -.07 * e; f.RotX = .45 * e; return; }
            if (!g.Gone) { g.Gone = true; Launch(g); }
            if (v < 1.9) { double e = (v - 1.1) / .8; f.SitY = -.07 * (1 - e); f.RotX = .45 * (1 - e); return; }
            f.SitY = 0; f.RotX = 0; if (!on) g.Stay = Math.Min(g.Stay, 1.5);
            if (g.W != null && Wreaths.Contains(g.W)) f.Rot += Wrap(Math.Atan2(g.W.X - f.X, g.W.Z - f.Z) - f.Rot) * Math.Min(1, dt * 2);
        }

        static readonly int[] TUNE = { 330, 392, 440, 392, 330, 294, 330, 0, 392, 440, 494, 440, 392, 330, 392, 0 }; double rest; int note;   // KUP_TUNE (step U629)

        public override void Update(double dt, double t)
        {
            bool on = Goers.Count > 0 && On(); if (!on && Told && !On()) Told = false;
            bodies.Clear(); foreach (var f in folk.People) bodies.Add(Of(f) != null ? Body(f, true) : null);   // where the last frame has drawn them
            Keep(dt, on); Head.N = 0; int sing = 0; double sx = 0, sz = 0;
            for (int k = 0; k < folk.People.Count; k++)
            {
                var g = (Girl)Of(folk.People[k]); if (g == null) continue; double y = .418, z = 0;
                if (g.There) { Act(g, dt, on); sing++; sx = g.F.X; sz = g.F.Z; if (g.Gone) continue; double e = Math.Min(1, Math.Max(0, (g.T - .25) / .7)); y = .418 - .3 * e; z = .26 * e; }
                Head.Put(bodies[k], M4.T(0, y, z));
            }
            if (sing >= 2 && Hyp(sx - CamX(), sz - CamZ()) < 12 && CamDist() < 45 && (rest -= dt) <= 0)   // two or more sing
            {
                rest = .42; int high = TUNE[note++ % TUNE.Length]; if (high > 0) { Beep(high, .4, .008, "sine"); Beep(high * .75, .4, .005, "sine"); }
            }
            Float(dt, t); St = Goers.Count > 0 || Wreaths.Count > 0 ? "on" : "off";
        }

        void Float(double dt, double t)
        {
            for (int q = Wreaths.Count - 1; q >= 0; q--) if ((Wreaths[q].T += dt) >= Wreaths[q].L) Wreaths.RemoveAt(q);
            Ring.N = Flame.N = 0; foreach (var l in Lights) l.On = false; if (Wreaths.Count == 0) return;
            double lit = .35 + .65 * Math.Max(EveNow, .2), fl = Reduced ? .2 : 1, wy = WaterY(), ws = WindS != null ? WindS() : 0, wa = WindA(), u = Reduced ? 0 : t; int n = 0;
            foreach (var w in Wreaths)
            {
                double k0 = Math.Max(0, 1 - w.T / 14), tx = Math.Sin(w.A0) * .07 * k0 + Math.Sin(wa) * ws * .04, tz = Math.Cos(w.A0) * .07 * k0 + Math.Cos(wa) * ws * .04, e = Math.Min(1, dt * .6); w.Vx += (tx - w.Vx) * e; w.Vz += (tz - w.Vz) * e;
                double nx = w.X + w.Vx * dt, nz = w.Z + w.Vz * dt; if (sites.WaterAt(CellAt(nx, nz))) { w.X = nx; w.Z = nz; } else { w.Vx *= .4; w.Vz *= .4; } w.A += dt * .12;
                double k = Math.Max(.001, Math.Min(1, Math.Min(w.T / .5, (w.L - w.T) / 3))), x = w.X + TerraMath.Wdx(w.X, w.Z), z = w.Z + TerraMath.Wdz(w.X, w.Z), y = wy + .002 + Math.Sin(u * 2.1 + w.Ph) * .004, burn = Math.Min(1, (w.L - w.T) / 8);
                var M = M4.Xyz(x, y, z, Math.Sin(u * 1.7 + w.Ph) * .06, w.A, Math.Sin(u * 1.3 + w.Ph) * .05, k * 1.4); Ring.Add(M);
                Flame.Put(M, M4.T(0, .06, 0), M4.S(1, Math.Max(.01, burn * (.8 + .35 * Math.Abs(Math.Sin(t * 13 + w.Ph)) * fl)), 1));
                var l = Lights[n++]; l.On = true; l.X = x; l.Y = y + .1; l.Z = z; l.Size = 1.25; l.Alpha = lit * k * burn * (.95 + .15 * Math.Sin(t * 11 + w.Ph) * fl);
            }
        }
    }
}
