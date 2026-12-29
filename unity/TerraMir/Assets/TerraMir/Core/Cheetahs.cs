// Cheetahs on the Smoky Hill (step U362), the prototype's updateCht485 (CHT, chtSite, chtOk, chtRing, chtPlay): every 8 s until
// found, the place is looked for: warm-land cells on good ground (as the agamas'), 4–9.5 from the crater, flat on their step
// (agmLvl), away from the other warm-land scenes (as the hyraxes') and 3 from the hyraxes and the klipspringers, with all 8 points
// .6 out on good ground and at least 6 of them within .5 in height; nearest 6.5 from the crater. A big flat boulder (top .38) stands
// on the lowest ground under it. The mother (golden, black spots and tear lines, long legs and tail) sits upright on top facing
// away from the crater, turning her head slowly, and lies down 6–10 s every 12–18 s. Two cubs (smaller, a grey mantle on the back)
// rest by the boulder 2–4 s, then (or on Play()) chase each other round it (.6 out, 1.6 a second, 4–6 s), one pounces (.4 s) and
// they tumble (1.2 s); every third round one cub scrambles up beside the mother (.5 s), sits 3–5 s and jumps down. Shown while
// land 7 is open, the view under 30 and the place within 14 of it; it fades in and out. The chronicle and a message on the first
// tumble seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Cheetahs
    {
        public const string CHRON = "cht485";       // «На склоне Дымной горы мама-гепард сидела на большом камне, а двое пушистых гепардят носились вокруг, прыгали друг на друга и кувыркались в траве»
        public const string SEEN_T = "Гепардята играют у камня";
        public const double SIZE = 1.4;             // CHT_S
        public double Grown = SIZE;                // step U1119 (Core/Stature): how large it is drawn
        public const int PH3 = 100;                 // the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.chtHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Rest, Chase, Pounce, Tumble, Climb }
        public enum CubDoing { Rest, Run, Up, SitTop, Down }
        public sealed class Mother { public bool Lie; public double T = 14, H, Th; }
        public sealed class Cub { public int Q; public CubDoing St; public double A, X, Y, Z, H, P, Rl, U; public double[] Fr, To; }

        // CHT
        public double K, Chk, X, Z, Y, Top, Dc, T = 3, U, A, Laps, MaxGap, MaxOff, Tt;
        public int Lv, Round, Sites, Plays, Pounces, Tumbles, Climbs;
        public bool Init, Said;
        public Doing St;
        public Mother M = new Mother();
        public List<Cub> C = new List<Cub>();
        public readonly int[] Why = new int[6];     // CHT.why: warm land, good, 4–9.5 from the crater, flat, far, the circle
        // drawn while Shown: the boulder at RockAt [x, y, z, size]; the mother at MomAt [x, y, z, turn about y, about z, size] (Euler
        // YZX); NCub cubs at CubAt [x, y, z, turn about y, about z, about x, size] (Euler YZX), each with its mantle
        public bool Shown;
        public int NCub;
        public readonly double[] RockAt = new double[4], MomAt = new double[6];
        public readonly double[][] CubAt = { new double[7], new double[7] };
        readonly LandShape land; readonly Lands lands; readonly Agamas agm; readonly Hyraxes dmn; readonly Klipspringers klp;

        public Cheetahs(LandShape land, Lands lands, Agamas agm, Hyraxes dmn, Klipspringers klp, int seed = 485)
        {
            this.land = land; this.lands = lands; this.agm = agm; this.dmn = dmn; this.klp = klp;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // chtSite()
        public bool Site()
        {
            Sites++;
            double bs = 1e9; double[] best = null;
            Array.Clear(Why, 0, Why.Length);
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7) continue;
                    Why[0]++;
                    double x = i + .5, z = j + .5;
                    if (!agm.Good(x, z)) continue;
                    Why[1]++;
                    double dc = TerraMath.JsHypot(x - SmokingHill.X, z - SmokingHill.Z);
                    if (dc < 4 || dc > 9.5) continue;
                    Why[2]++;
                    int lv = land.Heights[c];
                    if (!agm.Lvl(x, z, lv)) continue;
                    Why[3]++;
                    if (!dmn.Far(x, z) || dmn.Init && TerraMath.JsHypot(x - dmn.X, z - dmn.Z) < 3 || klp.Init && TerraMath.JsHypot(x - klp.X, z - klp.Z) < 3) continue;
                    Why[4]++;
                    double yc = land.Underfoot(x, z); int ok = 0; bool bad = false;
                    for (int q = 0; q < 8; q++)
                    {
                        double t = q * .785, px = x + Math.Cos(t) * .6, pz = z + Math.Sin(t) * .6;
                        if (!agm.Good(px, pz)) { bad = true; break; }
                        if (Math.Abs(land.Underfoot(px, pz) - yc) < .5) ok++;
                    }
                    if (bad || ok < 6) continue;
                    Why[5]++;
                    double sc = Math.Abs(dc - 6.5) + .01 * TerraMath.Hash(i * 2.9, j * 1.3);
                    if (sc < bs) { bs = sc; best = new[] { x, z, dc, lv }; }
                }
            if (best == null) { Init = false; return false; }   // «Нет места для гепардов»
            X = best[0]; Z = best[1]; Dc = best[2]; Lv = (int)best[3];
            Y = Math.Min(land.Underfoot(X, Z), Math.Min(land.Underfoot(X + .3, Z), Math.Min(land.Underfoot(X - .3, Z), Math.Min(land.Underfoot(X, Z + .3), land.Underfoot(X, Z - .3))))) - .04;
            Top = Y + .38;
            double outA = Math.Atan2(Z - SmokingHill.Z, X - SmokingHill.X);
            M = new Mother { Lie = false, T = 14, H = outA, Th = outA };
            C = new List<Cub>();
            for (int q = 0; q < 2; q++)
            {
                double a = outA + (q != 0 ? .5 : -.5);
                var cb = new Cub { Q = q, St = CubDoing.Rest, A = a, X = X + Math.Cos(a) * .6, Z = Z + Math.Sin(a) * .6, H = a + 1.571 };
                C.Add(cb);
            }
            foreach (var cb in C) cb.Y = land.Underfoot(cb.X, cb.Z);
            St = Doing.Rest; T = 3; Round = 0; Init = true;
            return true;
        }

        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // chtOk

        // chtRing(a): the point .6 out at angle a [x, standing y, z]
        public double[] Ring(double a)
        {
            double x = X + Math.Cos(a) * .6, z = Z + Math.Sin(a) * .6;
            return new[] { x, land.Underfoot(x, z), z };
        }

        // chtPlay() (G.chtPlay): false with no cheetahs («Нет гепардов») or the cubs already playing («Гепарды уже играют»)
        public bool Play()
        {
            if (!Init || St != Doing.Rest) return false;
            Round++; Plays++;
            if (Round % 3 == 0)
            {
                St = Doing.Climb; U = 0; var cb = C[Round % 2]; cb.St = CubDoing.Up; cb.U = 0; cb.Fr = new[] { cb.X, cb.Y, cb.Z }; T = 4 + Rand();
            }
            else
            {
                St = Doing.Chase; T = 4 + Rand() * 2; A = Math.Atan2(C[0].Z - Z, C[0].X - X);
                foreach (var cb in C) cb.St = CubDoing.Run;
            }
            return true;
        }

        void Hide() { Shown = false; NCub = 0; }

        // updateCht485(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = Grown * K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d; double tt = Tt;
                if ((M.T -= d) <= 0) { if (!M.Lie) { M.Lie = true; M.T = 6 + Rand() * 4; } else { M.Lie = false; M.T = 12 + Rand() * 6; } }
                if (Rand() < d * .4) M.Th = Math.Atan2(Z - SmokingHill.Z, X - SmokingHill.X) + (Rand() - .5) * 2;
                double dh = M.Th - M.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); M.H += dh * Math.Min(1, d * 1.5);
                if (St == Doing.Rest)
                {
                    foreach (var cb in C) { cb.P = .45; cb.Rl = 0; }
                    if ((T -= d) <= 0) Play();
                }
                else if (St == Doing.Chase)
                {
                    A += 1.6 * d; Laps += 1.6 * d / 6.283;
                    for (int q = 0; q < 2; q++)
                    {
                        var cb = C[q]; double a = q == 0 ? A : A - .7; var p = Ring(a);
                        cb.X = p[0]; cb.Z = p[2]; cb.Y = p[1] + .02 * Math.Abs(Math.Sin(tt * 16 + cb.Q)); cb.H = a + 1.571; cb.P = 0; cb.Rl = -.15;
                        MaxGap = Math.Max(MaxGap, Math.Abs(cb.Y - land.Underfoot(cb.X, cb.Z)));
                    }
                    if ((T -= d) <= 0) { St = Doing.Pounce; U = 0; var B = C[1]; B.Fr = new[] { B.X, B.Y, B.Z }; Pounces++; }
                }
                else if (St == Doing.Pounce)
                {
                    U = Math.Min(1, U + d / .4); var Aa = C[0]; var B = C[1]; double g = U;
                    B.X = B.Fr[0] + (Aa.X - B.Fr[0]) * g * .85; B.Z = B.Fr[2] + (Aa.Z - B.Fr[2]) * g * .85; B.Y = B.Fr[1] + (Aa.Y - B.Fr[1]) * g + .2 * 4 * g * (1 - g); B.P = .3 * (1 - g) - .3 * g;
                    if (U >= 1)
                    {
                        St = Doing.Tumble; U = 0; Tumbles++;
                        if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                }
                else if (St == Doing.Tumble)
                {
                    U += d; var Aa = C[0]; var B = C[1]; double s2 = Math.Sin(U * 8);
                    Aa.Rl = U * 6; B.Rl = -U * 6 + 1; Aa.Y = land.Underfoot(Aa.X, Aa.Z) + .03 + .03 * Math.Abs(s2); B.Y = Aa.Y + .02; Aa.P = B.P = 0;
                    if (U >= 1.2)
                    {
                        St = Doing.Rest; T = 2 + Rand() * 2;
                        foreach (var cb in C)
                        {
                            cb.Rl = 0; double bx = cb.X - X, bz = cb.Z - Z;
                            double a = Math.Atan2(bz, bx) + (cb.Q != 0 ? .25 : -.25); var p = Ring(a);
                            cb.X = p[0]; cb.Z = p[2]; cb.Y = p[1]; cb.H = a + 3.14;
                        }
                    }
                }
                else if (St == Doing.Climb)
                {
                    var cb = C[Round % 2]; double sx = X + Math.Cos(M.H + 1.571) * .2, sy = Top, sz = Z + Math.Sin(M.H + 1.571) * .2;
                    if (cb.St == CubDoing.Up)
                    {
                        cb.U = Math.Min(1, cb.U + d / .5); double g = cb.U; var F = cb.Fr;
                        cb.X = F[0] + (sx - F[0]) * g; cb.Z = F[2] + (sz - F[2]) * g; cb.Y = F[1] + (sy - F[1]) * g + .25 * 4 * g * (1 - g);
                        cb.H = Math.Atan2(sz - F[2], sx - F[0]); cb.P = .4 * (1 - g);
                        if (g >= 1) { cb.St = CubDoing.SitTop; Climbs++; }
                    }
                    else if (cb.St == CubDoing.SitTop)
                    {
                        cb.X = sx; cb.Z = sz; cb.Y = sy; cb.P = .45;
                        double dh2 = M.H - cb.H; dh2 = Math.Atan2(Math.Sin(dh2), Math.Cos(dh2)); cb.H += dh2 * Math.Min(1, d * 2);
                        if ((T -= d) <= 0) { cb.St = CubDoing.Down; cb.U = 0; cb.Fr = new[] { cb.X, cb.Y, cb.Z }; double a = Math.Atan2(cb.Z - Z, cb.X - X) + .4; cb.To = Ring(a); }
                    }
                    else if (cb.St == CubDoing.Down)
                    {
                        cb.U = Math.Min(1, cb.U + d / .5); double g = cb.U; var F = cb.Fr; var Tg = cb.To;
                        cb.X = F[0] + (Tg[0] - F[0]) * g; cb.Z = F[2] + (Tg[2] - F[2]) * g; cb.Y = F[1] + (Tg[1] - F[1]) * g + .15 * 4 * g * (1 - g);
                        cb.H = Math.Atan2(Tg[2] - F[2], Tg[0] - F[0]); cb.P = -.3 * g;
                        if (g >= 1) { cb.St = CubDoing.Rest; St = Doing.Rest; T = 2 + Rand() * 2; }
                    }
                }
                foreach (var cb in C) MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(cb.X - X, cb.Z - Z));
            }
            Shown = true;
            RockAt[0] = X; RockAt[1] = Y; RockAt[2] = Z; RockAt[3] = K * .85;
            double my = Top - (M.Lie ? .13 * S : 0);
            MomAt[0] = X - Math.Cos(M.H) * .05; MomAt[1] = my; MomAt[2] = Z - Math.Sin(M.H) * .05; MomAt[3] = -M.H; MomAt[4] = M.Lie ? 0 : .5; MomAt[5] = S;
            int n = 0;
            foreach (var cb in C) { var o = CubAt[n++]; o[0] = cb.X; o[1] = cb.Y; o[2] = cb.Z; o[3] = -cb.H; o[4] = cb.P; o[5] = cb.Rl; o[6] = S * .55; }
            NCub = n;
        }
    }
}
