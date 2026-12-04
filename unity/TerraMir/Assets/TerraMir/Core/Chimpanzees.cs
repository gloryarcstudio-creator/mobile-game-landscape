// A chimpanzee family on a warm-land crown (step U370), the prototype's updateCmp493 (CMP, cmpSite, cmpRing, cmpHome, cmpOk,
// cmpPlay): every 8 s, until found or when its tree went, a grown warm-land tree is looked for (as the lovebirds', not the
// lovebirds' tree) whose top is away from the other scenes (as the turacos') and 3.5 from the turacos', the colobus's, the
// vultures' and the lovebirds' middles; the lowest hash first. The mother (a dark coat, a pale face and ears) sits on the crown
// top (the turacos' crown spot, raised .1) with the baby (.45 the size) on her back; the youngster (.7) sits beside her (the crown
// spot .27 out, raised .1). By day every 7–11 s (or on Play()) the youngster plays: it runs round her (2.5 s) and turns a
// somersault (.8 s), or every third time picks a fig and eats it (2 s). At dusk (eve .3 or more) the mother bends twigs into a
// leafy nest round them (2.5 s) and they all lie down; when the day comes the nest falls apart (1.5 s) and they sit up. Shown while
// land 7 is open, the view under 30 and the tree within 14 of it; it fades in and out. The chronicle and a message on the first
// somersault seen near. Looks and sound.
using System;

namespace TerraMir.Core
{
    public sealed class Chimpanzees
    {
        public const string CHRON = "cmp493";       // «На верхушке дерева на тёплой земле сидела мама-шимпанзе с малышом на спине, а детёныш постарше бегал вокруг неё и кувыркался через голову»
        public const string SEEN_T = "Шимпанзёнок кувыркается на дереве";
        public const double SIZE = 2;               // CMP_S
        public const int PH3 = 100;                 // the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0;          // eve
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.cmpHold)
        public Func<string, bool> ChronOnce;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, slide, delay)
        public event Action<string, float> Toast;

        public enum Doing { Sit, Run, Flip, Fig, Build, Sleep, Wake }

        // CMP
        public double K, Chk, H, Hy, T = 6, U, Nest, Lie, Jx, Jz, Jy, Jh, Jr, FigK, MaxOff, Tt;
        public int Sites, C = -1, Round, Plays, Flips, Figs, Nests, Wakes;
        public bool Init, Said;
        public Doing St;
        public double[] Top = { 0, 0, 0 };
        public readonly int[] Why = new int[3];     // CMP.why: trees, ok, far
        // drawn while Shown: the mother, the baby and the youngster at BodyAt [x, y, z, turn about y, about z, about x, size] (Euler
        // YZX); NNest nests at NestAt (the same layout); NFig figs at FigAt [x, y, z, size]
        public bool Shown;
        public int NBody, NNest, NFig;
        public readonly double[][] BodyAt = new double[3][];
        public readonly double[] NestAt = new double[7], FigAt = new double[4];
        readonly LandShape land; readonly Lands lands; readonly FishEagle orl; readonly Turacos trk; readonly Colobus klb; readonly Vultures gyp; readonly Lovebirds lvb;

        public Chimpanzees(LandShape land, Lands lands, FishEagle orl, Turacos trk, Colobus klb, Vultures gyp, Lovebirds lvb, int seed = 493)
        {
            this.land = land; this.lands = lands; this.orl = orl; this.trk = trk; this.klb = klb; this.gyp = gyp; this.lvb = lvb;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 3; k++) BodyAt[k] = new double[7];
        }

        // cmpSite()
        public bool Site()
        {
            Sites++;
            int best = -1; double bs = 1e9;
            Array.Clear(Why, 0, Why.Length);
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7 || land.Obj[c] != Flora.T_TREE) continue;
                    Why[0]++;
                    if (!lvb.TreeOk(c) || lvb.Init && lvb.C == c) continue;
                    Why[1]++;
                    var p = orl.TreeTop(c);
                    if (!trk.Far(p[0], p[2]) || trk.Init && TerraMath.JsHypot(p[0] - trk.Cx, p[2] - trk.Cz) < 3.5 || klb.Init && TerraMath.JsHypot(p[0] - klb.Cx, p[2] - klb.Cz) < 3.5
                        || gyp.Init && TerraMath.JsHypot(p[0] - gyp.Mx, p[2] - gyp.Mz) < 3.5 || lvb.Init && TerraMath.JsHypot(p[0] - lvb.Top[0], p[2] - lvb.Top[2]) < 3.5) continue;
                    Why[2]++;
                    double sc = TerraMath.Hash(i * 2.7, j * 1.1);
                    if (sc < bs) { bs = sc; best = c; }
                }
            if (best < 0) { Init = false; return false; }   // «Нет дерева для шимпанзе»
            C = best; var q = trk.Spot(best, 0, 0); Top = new[] { q[0], q[1] + .1, q[2] }; H = TerraMath.Hash(q[0], q[2]) * 6.283;
            St = Doing.Sit; T = 6; Nest = 0; Lie = 0; Home(); Init = true;
            return true;
        }

        // cmpRing(a): the crown spot .27 out at a, raised .1
        public double[] Ring(double a) { var p = trk.Spot(C, a, .27); return new[] { p[0], p[1] + .1, p[2] }; }

        // cmpHome(): the youngster back beside its mother
        void Home() { var p = Ring(H + 1.2); Jx = p[0]; Jz = p[2]; Jy = p[1]; Hy = p[1]; Jh = H; Jr = 0; }

        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 30 && TerraMath.JsHypot(Top[0] - CamX(), Top[2] - CamZ()) < 14;   // cmpOk

        // cmpPlay() (G.cmpPlay): false with no chimpanzees («Нет шимпанзе»), at dusk («Шимпанзе спят») or with the youngster already
        // playing («Малыш уже играет»)
        public bool Play()
        {
            if (!Init || Eve() >= .3 || St != Doing.Sit) return false;
            Round++; Plays++; U = 0; St = Round % 3 == 0 ? Doing.Fig : Doing.Run;
            return true;
        }

        void Hide() { Shown = false; NBody = NNest = NFig = 0; }

        // updateCmp493(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || land.Obj[C] != Flora.T_TREE) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K; var T0 = Top;
            bool near = CamDist() < 24 && TerraMath.JsHypot(Top[0] - CamX(), Top[2] - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d; bool night = Eve() >= .3;
                if (night)
                {
                    if (St == Doing.Run || St == Doing.Flip || St == Doing.Fig) { St = Doing.Sit; Home(); }
                    if (St == Doing.Sit) { St = Doing.Build; U = 0; Nests++; }
                    if (St == Doing.Build) { U += d; Nest = Math.Min(1, U / 2.5); if (U >= 2.5) St = Doing.Sleep; }
                    if (St == Doing.Sleep || St == Doing.Build && U > 2) Lie = Math.Min(1, Lie + d * 1.2);
                }
                else
                {
                    if (St == Doing.Build || St == Doing.Sleep) { St = Doing.Wake; U = 0; Wakes++; }
                    if (St == Doing.Wake)
                    {
                        U += d; Lie = Math.Max(0, Lie - d * 1.5); Nest = Math.Max(0, 1 - U / 1.5);
                        if (U >= 1.5) { St = Doing.Sit; T = 3; Home(); }
                    }
                    else if (St == Doing.Sit) { Nest = 0; Lie = 0; if ((T -= d) <= 0) { T = 7 + Rand() * 4; Play(); } }
                    else if (St == Doing.Run)
                    {
                        U += d; double a = H + 1.2 + U / 2.5 * 6.283; var p = Ring(a);
                        Jx = p[0]; Jz = p[2]; Jy = p[1] + .02 * Math.Abs(Math.Sin(U * 12)); Hy = p[1]; Jh = a + 1.571;
                        if (U >= 2.5) { St = Doing.Flip; U = 0; }
                    }
                    else if (St == Doing.Flip)
                    {
                        U += d; double g = Math.Min(1, U / .8); Jr = -g * 6.283; Jy = Hy + .12 * 4 * g * (1 - g);
                        if (g >= 1)
                        {
                            Flips++; St = Doing.Sit; Home();
                            if (near) Tone?.Invoke(520, .06, .006, "sine", 120, 0);
                            if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                    }
                    else if (St == Doing.Fig) { U += d; FigK = U < .4 ? U / .4 : 1; if (U >= 2) { St = Doing.Sit; FigK = 0; Figs++; } }
                }
                MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(Jx - T0[0], Jz - T0[2]));
            }
            Shown = true;
            double tt = Tt, L = Lie;
            var o = BodyAt[0]; o[0] = T0[0]; o[1] = T0[1] - .06 * L * S / 2; o[2] = T0[2]; o[3] = -H; o[4] = .05 * Math.Sin(tt * .7) * (1 - L); o[5] = 1.4 * L; o[6] = S;
            double bx = T0[0] - Math.Cos(H) * .06 * S * (1 - L), bz = T0[2] - Math.Sin(H) * .06 * S * (1 - L);
            o = BodyAt[1]; o[0] = bx; o[1] = T0[1] + .14 * S * (1 - L) + .04 * S * L; o[2] = bz; o[3] = -H; o[4] = -.3 * (1 - L); o[5] = 1.4 * L; o[6] = S * .45;
            double jl = St == Doing.Sleep || St == Doing.Build || St == Doing.Wake ? L : 0;
            o = BodyAt[2]; o[0] = Jx; o[1] = Jy; o[2] = Jz; o[3] = -Jh; o[4] = Jr; o[5] = 1.4 * jl; o[6] = S * .7;
            NBody = 3;
            if (Nest > 0) { double g = Nest; NestAt[0] = T0[0]; NestAt[1] = T0[1] - .03; NestAt[2] = T0[2]; NestAt[3] = H; NestAt[4] = 0; NestAt[5] = 0; NestAt[6] = S * g; NNest = 1; }
            else NNest = 0;
            if (St == Doing.Fig)
            {
                double f = S * .7, hx = Jx + Math.Cos(Jh) * .06 * f, hz = Jz + Math.Sin(Jh) * .06 * f;
                FigAt[0] = hx; FigAt[1] = Jy + (.08 + .1 * FigK) * f; FigAt[2] = hz; FigAt[3] = K * 1.4; NFig = 1;
            }
            else NFig = 0;
        }
    }
}
