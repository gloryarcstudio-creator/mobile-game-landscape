// The lamplighter (step U604), the prototype's lamplighter of version 93 (LM, lmStart, lmNext, lmAt, lmLight, lmFinish, lmStop, lmScale, updateLamp93): when
// the evening comes (eve over .05) and two or more lanterns stand within 14 of the view, they wait dark for the free resident nearest to one of them
// (within 25). With a long pole on the shoulder the resident goes from lantern to lantern, each time to the nearest one left, stands beside it, steps
// up, raises the pole and lights it in 1.8 s; its glow grows in about half a second. A lantern with no way of at most 30 steps lights by itself, as
// all the farther ones do, and the rest do when the round takes longer than 70 s; in the morning all is forgotten. The first round of two or more
// goes in the chronicle, with a message. The chimes are not ported. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class LampLighter : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "light" };   // the page's "walk" is "go"
        protected override string Hook => "lamp93";
        public bool Was, Lit; public double Age, T, Fx, Fz, Ex, Ez; public int Cur = -1, Asked, Lighted, Version;   // LM.was, .lit, .age, .t, .sx, .sz, .ex, .ez, .cur, .n, .done; counts the changes of the glow
        public readonly List<int> Left = new List<int>();                    // LM.q
        readonly Dictionary<int, double> glow = new Dictionary<int, double>();   // lmScale: 0 waits, up to 1 being lit
        public int Dim => glow.Count; public double Sum { get { double s = 0; foreach (var v in glow.Values) s += v; return s; } }
        public readonly Part Pole, Tip;

        public LampLighter(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 93) : base(land, lands, sites, folk, seed)
        {
            Pole = NewPart("rs_lm_pole", 1, false); Tip = NewPart("rs_lm_tip", 1, false, 0xffc861);
        }

        // how big the lantern's glow and its pool of light are (placeGlow)
        public double Glow(int c) => glow.TryGetValue(c, out double v) ? Math.Max(.0001, v) : 1;
        void Set(int c, double v) { glow[c] = v; Version++; }
        void Kindle(int c) { if (glow.TryGetValue(c, out double v) && v <= 0) Set(c, .001); }

        bool Begin()   // lmStart
        {
            var near = new List<int>(); int all = 0; double Off(int c, double x, double z) => Hyp(c % land.W + .5 - x, c / land.W + .5 - z);
            for (int c = 0; c < land.N && all < Evening.LAMP_MAX; c++) if (land.Obj[c] == Evening.T_LANTERN) { all++; if (Off(c, CamX(), CamZ()) < 14) near.Add(c); }
            if (near.Count < 2) return false;
            Folk.Person best = null; double bd = 1e9; foreach (var f in folk.People) { if (!folk.SceneFree(f)) continue; foreach (int c in near) { double d = Hyp(f.X - c % land.W - .5, f.Z - c / land.W - .5); if (d < bd) { bd = d; best = f; } } }
            if (best == null || bd > 25) return false;
            Left.Clear(); double px = best.X, pz = best.Z;
            while (near.Count > 0) { int bi = 0; double bv = 1e9; for (int k = 0; k < near.Count; k++) { double d = Off(near[k], px, pz); if (d < bv) { bv = d; bi = k; } } int c = near[bi]; near.RemoveAt(bi); Left.Add(c); px = c % land.W + .5; pz = c / land.W + .5; }
            foreach (int c in Left) Set(c, 0); F = best; Age = 0; Asked = Left.Count; Lighted = 0; K++; Go(); return true;
        }

        void Go()   // lmNext
        {
            while (Left.Count > 0)
            {
                int c = Left[0], ci = c % land.W, cj = c / land.W; Left.RemoveAt(0);
                Func<int, bool> By(bool same) => x => Math.Max(Math.Abs(x % land.W - ci), Math.Abs(x / land.W - cj)) == 1 && land.Heights[x] >= 2 && (!same || land.Heights[x] == land.Heights[c]);
                var p = folk.BfsPath(folk.CellOf(F), By(true)) ?? folk.BfsPath(folk.CellOf(F), By(false));
                if (p != null && p.Count <= 30) { Cur = c; X = ci + .5; Z = cj + .5; C = p.Count > 0 ? p[p.Count - 1] : folk.CellOf(F); St = "go"; folk.Send(F, p, Hook); return; }
                Kindle(c); Lighted++;
            }
            Finish();
        }

        public override bool Arrive(Folk.Person f)
        {
            if (!base.Arrive(f)) return false;
            if (f != F || Cur < 0) return true;
            double lx = Cur % land.W + .5, lz = Cur / land.W + .5, d = Hyp(f.X - lx, f.Z - lz); if (d == 0) d = 1;   // lmAt
            St = "light"; T = 1.8; Lit = false; Fx = f.X; Fz = f.Z; Ex = lx + (f.X - lx) / d * .55; Ez = lz + (f.Z - lz) / d * .55; f.Rot = Math.Atan2(lx - f.X, lz - f.Z); return true;
        }

        void Finish()   // lmFinish
        {
            if (F != null) { F.Wait = Math.Min(F.Wait, .5 + Rand()); if (F.Next == Hook && F.State == "walk") F.Next = "idle"; }
            foreach (int c in Left) Kindle(c); Left.Clear(); F = null; Cur = C = -1; St = "off"; if (Lighted >= 2) Tell("lamp1", "Фонарщик обошёл фонари и зажёг их");   // «Фонарщик впервые обошёл фонари и зажёг их»
        }

        public override void Update(double dt, double t)
        {
            bool ev = EveNow > .05;
            if (ev && !Was) { Was = true; Begin(); } else if (!ev && Was) { Was = false; if (F != null) Finish(); if (glow.Count > 0) { glow.Clear(); Version++; } }   // lmStop
            if (F != null && !folk.People.Contains(F)) { F = null; Finish(); }
            double gx = 0, gy = 0, gz = 0;
            if (F != null)
            {
                Folk.Drawn(F, out gx, out gy, out gz); Age += dt;   // where the last frame has drawn the resident
                if (Age > 70) Finish();
                else if (St == "light")
                {
                    T -= dt; double e = 1.8 - T; if (e < .45) { double k = Math.Min(1, e / .4); F.X = Fx + (Ex - Fx) * k; F.Z = Fz + (Ez - Fz) * k; }
                    if (!Lit && e > .9) { Lit = true; Kindle(Cur); Lighted++; if (NearCam(Cur)) Beep(1568, .18, .018, "sine"); }
                    if (T <= 0) Go();
                }
            }
            foreach (int c in new List<int>(glow.Keys)) { double v = glow[c]; if (v <= 0) continue; v = Math.Min(1, v + dt * 1.8); if (v >= 1) { glow.Remove(c); Version++; } else Set(c, v); }
            Pole.N = Tip.N = 0; if (F == null) return;
            double a = 1.8 - T, up = St == "light" ? Math.Max(0, Math.Min(1, Math.Min((a - .35) / .35, (1.8 - a) / .35))) : 0;
            var M = M4.Mul(M4.Yxz(gx, gy, gz, F.RotX, F.Rot, F.RotZ), M4.T(.085, .33, .02), M4.RX(-1.2 + 1.8 * up)); Pole.Add(M);
            if (!ev) return; var p = At(M, 0, .75, 0); double s = Reduced ? 1 : .85 + Math.Sin(t * 13) * .15; Tip.Add(M4.Mul(M4.T(p[0], p[1], p[2]), M4.S(s, s, s)));
        }
    }
}
