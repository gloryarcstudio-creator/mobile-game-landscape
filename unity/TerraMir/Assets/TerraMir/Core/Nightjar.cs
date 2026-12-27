// The nightjar (step U231), the prototype's updateNightjar257, looks only: in summer, in the evening (eve .4 to .95), no rain or
// storm over .3, not the sand, jungle or snow look, the camera within 34: 25 s in (counted only while it may; 80 to 150 s after a
// visit, 14 after a failed try) a free cell within 7 of the view (open level ground, no path, water or shore, nobody within 2.5),
// on the screen, next to a tree of the same height (the far side scores best); houses, trees, objects and horses toward the camera
// score badly, the nearest with a little chance wins. The bird lies flat on the ground side-on to the camera. In (2 s: glides in
// from 3 away across the screen and 1.3 up, wings raised, lands), churr (3 to 4 s: the white throat puffs and the purring trill;
// the chronicle and a message the first time near the view), hunt (3.6 s: a loop across the screen rising to .7 where the pale moth
// flutters, two claps of the wings over the back, a glide with wings in a V, it snaps the moth and lands back), churr again (2.5 to
// 3.5 s), out (2 s, away from the camera). Leaving the evening mood, 60 s on the ground or a resident within 1.6 sends it out at
// once. Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Nightjar : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const string CHRON = "nightjar1";    // «У опушки впервые замурлыкал козодой»
        public const string CHURR_T = "Козодой мурлычет трелью у опушки";
        public const double SC = 2.5;               // KZD_SC
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // late spring and summer, no winter, not the sand, jungle or snow look
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<List<double[]>> Horses;         // the horses' x, z (hrs)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // KZD
        public bool On, Said;
        public string St = "off";
        public double Cool = 25, U, Dur = 1, X, Y, Z, Gx, Gy, Gz, Sx, Sy, Sz, Tx, Ty, Tz, Px = 1, Pz, Ux, Uz = 1, Rot, Side = 1, Life;
        public int N, K, Churrs, Claps, Hunts, Moth = 1, Ph;
        // drawn: the bird while Shown at BodyAt [x, y, z (warped), pitch, turn, roll (YXZ), size]; the puffed throat while ThroatOn
        // (Throat 0..1); the wings while WingOn, turned WingA about z; the moth while MothOn at MothAt [x, y, z (warped), turn, width]
        public bool Shown, ThroatOn, WingOn, MothOn;
        public double Throat, WingA;
        public readonly double[] BodyAt = new double[7], MothAt = new double[5];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public Nightjar(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 257)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // kzOk()
        bool Ok() { double eve = Eve != null ? Eve() : 0; return Season() && eve > .4 && eve < .95 && !((WetK != null ? WetK() : 0) > .3) && CamDist() < 34; }

        // kzCell(c): freeGround58, no path, water or shore
        bool Cell(int c) => land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0
                            && !lands.Hidden(c) && land.Path[c] == 0 && !sites.WaterAt(c) && !folk.IsShore(c);

        // kzStart(false)
        bool Start()
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l, bs = 0, bx = 0, bz = 0;
            bool found = false;
            var hrs = Horses != null ? Horses() : null;
            for (int j = cj - 7; j <= cj + 7; j++)
                for (int i = ci - 7; i <= ci + 7; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Cell(c) || folk.People.Exists(f => Math.Abs(f.X - i - .5) + Math.Abs(f.Z - j - .5) < 2.5)) continue;
                    double cx = i + .5, cz = j + .5;
                    var v = Project(cx + TerraMath.Wdx(cx, cz), land.StandY(cx, cz), cz + TerraMath.Wdz(cx, cz));
                    if (v[2] >= 1 || Math.Abs(v[0]) > .55 || Math.Abs(v[1]) > .5) continue;
                    bool has = false; double bk = 0;
                    for (int dj = -1; dj <= 1; dj++)
                        for (int di = -1; di <= 1; di++)
                        {
                            if (di == 0 && dj == 0 || !land.Inb(i + di, j + dj)) continue;
                            int t = land.Idx(i + di, j + dj);
                            if (land.Obj[t] != Flora.T_TREE || land.Heights[t] != land.Heights[c] || lands.Hidden(t)) continue;
                            double k = (di * u0 + dj * u1) / TerraMath.JsHypot(di, dj);
                            if (!has || k < bk) { has = true; bk = k; }
                        }
                    if (!has) continue;
                    double sc = bk * 2 + TerraMath.JsHypot(cx - CamX(), cz - CamZ()) * .3 + Rand() * 1.5;
                    for (double st = .6; st <= 2.6; st += .5)
                    {
                        int q = Guide.CellAt(land, cx + u0 * st, cz + u1 * st);
                        if (land.Bld[q] != 0) sc += 6; else if (land.Obj[q] == Flora.T_TREE) sc += 2.5; else if (land.Obj[q] != 0) sc += 1.5;
                    }
                    if (hrs != null)
                        foreach (var h in hrs)
                            for (double st = 0; st <= 2.6; st += .45)
                                if (TerraMath.JsHypot(h[0] - cx - u0 * st, h[1] - cz - u1 * st) < .8) { sc += 8; break; }
                    if (!found || sc < bs) { found = true; bs = sc; bx = cx; bz = cz; }
                }
            if (!found) return false;
            double gy = land.StandY(bx, bz), side = Rand() < .5 ? 1 : -1, px = -u1 * side, pz = u0 * side;
            On = true; St = "in"; U = 0; Dur = 2; Gx = bx; Gy = gy; Gz = bz; Px = px; Pz = pz; Ux = u0; Uz = u1; Side = side;
            Sx = bx - px * 3 - u0 * .6; Sy = gy + 1.3; Sz = bz - pz * 3 - u1 * .6; Tx = bx; Ty = gy; Tz = bz;
            Churrs = Claps = Hunts = 0; Moth = 1; Life = 0; Said = false; Ph = 0; K = 0;
            X = Sx; Y = Sy; Z = Sz; Rot = Math.Atan2(px, pz); N++;
            return true;
        }

        // kzOut()
        void Out()
        {
            double a = Math.Atan2(-Ux, -Uz) + (Rand() - .5) * .8;
            St = "out"; U = 0; Dur = 2; Sx = X; Sy = Y; Sz = Z; Tx = X + Math.Sin(a) * 6; Ty = Y + 1.8; Tz = Z + Math.Cos(a) * 6;
        }

        // kzLoop(th): the hunting loop across the screen
        double[] Loop(double th)
        {
            double s = Math.Sin(th), c = Math.Cos(th);
            return new[] { Gx + Px * s * .8 + Ux * (1 - c) * .175, Gy + .04 + .66 * Math.Sin(th / 2), Gz + Pz * s * .8 + Uz * (1 - c) * .175 };
        }

        void Hide() { Shown = ThroatOn = WingOn = MothOn = false; }

        // updateNightjar257(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                if (Shown) Hide();
                if (!Ok() || (Cool -= dt) > 0) return;
                Cool = Start() ? 80 + Rand() * 70 : 14;
                return;
            }
            bool near = TerraMath.JsHypot(Gx - CamX(), Gz - CamZ()) < 10 && CamDist() < 30;
            double m = ReducedMotion ? 0 : 1;
            Life += dt;
            if (St != "in" && St != "out" && (!Ok() || Life > 60 || folk.People.Exists(f => Math.Abs(f.X - X) + Math.Abs(f.Z - Z) < 1.6))) Out();
            U += dt;
            double e = Math.Min(1, U / Dur), pitch = 0, roll = 0, throat = 0, sc = 1, wing = 0; bool wingOn = false;
            var top = Loop(Math.PI);
            double[] mothAt = Moth != 0 ? new[] { top[0] + Math.Sin(t * 3.1) * .12, top[1] + .06 + Math.Sin(t * 4.3) * .05, top[2] + Math.Cos(t * 2.7) * .1 } : null;
            if (St == "in")
            {
                double k = TerraMath.SStep(0, 1, e);
                X = Sx + (Tx - Sx) * k; Z = Sz + (Tz - Sz) * k; Y = Sy + (Ty - Sy) * Math.Pow(k, .8);
                double fa = Math.Atan2(Tx - Sx, Tz - Sz), f = TerraMath.SStep(.8, 1, e), ta = Math.Atan2(Px, Pz);
                Rot = fa + (((ta - fa + Math.PI) % (2 * Math.PI) + 2 * Math.PI) % (2 * Math.PI) - Math.PI) * f;
                if (e < .96) { wingOn = true; wing = e < .75 ? .45 + .08 * Math.Sin(U * 6) * m : (m != 0 ? Math.Sin(U * 22) * .7 + .2 : .4); }
                pitch = e < .9 ? .1 : 0; sc = TerraMath.SStep(0, .15, e);
                if (e >= 1) { X = Gx; Y = Gy; Z = Gz; St = "churr"; U = 0; Dur = 3 + Rand(); Ph = 0; }
            }
            else if (St == "churr")
            {
                X = Gx; Y = Gy; Z = Gz; Rot = Math.Atan2(Px, Pz);
                bool on = e > .1 && e < .92;
                throat = on ? .5 + .5 * Math.Abs(Math.Sin(U * 44)) * m : 0; pitch = on ? -.05 + .02 * Math.Sin(U * 44) * m : 0;
                if (Ph == 0 && e > .1)
                {
                    Ph = 1; Churrs++;
                    if (near) { int n = (int)Math.Floor(Dur * .8 * 14); for (int q = 0; q < n; q++) this.Beep(q % 28 < 14 ? 1180 : 1060, .05, .0055, "square", 0, q / 14.0); }   // kzChurr
                    if (near && !Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(CHURR_T, 3.2f); }
                }
                if (e >= 1) { if (Moth != 0 && K < 1) { K++; St = "hunt"; U = 0; Dur = 3.6; Ph = 0; Hunts++; } else Out(); }
            }
            else if (St == "hunt")
            {
                double th = TerraMath.SStep(0, 1, e) * Math.PI * 2; var p = Loop(th); var p2 = Loop(th + .05);
                X = p[0]; Y = p[1]; Z = p[2]; Rot = Math.Atan2(p2[0] - p[0], p2[2] - p[2]);
                pitch = -Math.Atan2(p2[1] - p[1], TerraMath.JsHypot(p2[0] - p[0], p2[2] - p[2])) * .6; roll = -.35 * Math.Cos(th) * Side;
                bool clap = e > .42 && e < .5, glide = e >= .5 && e < .62;
                wingOn = true; wing = clap ? (m != 0 ? 1.45 * Math.Abs(Math.Sin((e - .42) / .08 * Math.PI * 2)) : 1.2) : glide ? .6 : (m != 0 ? Math.Sin(U * 24) * .75 + .2 : .4);
                if (clap && Ph < 1) { Ph = 1; Claps += 2; if (near) { this.Beep(140, .02, .02, "square", 90); this.Beep(140, .02, .02, "square", 90, .12); } }
                if (e >= .5 && Moth != 0) { Moth = 0; if (near) this.Beep(1600, .02, .005, "square", 1200); }
                if (e > .94) wingOn = false;
                if (e >= 1) { X = Gx; Y = Gy; Z = Gz; St = "churr"; U = 0; Dur = 2.5 + Rand(); Ph = 0; }
            }
            else if (St == "out")
            {
                double k = TerraMath.SStep(0, 1, e);
                X = Sx + (Tx - Sx) * k; Z = Sz + (Tz - Sz) * k; Y = Sy + (Ty - Sy) * k; Rot = Math.Atan2(Tx - Sx, Tz - Sz);
                wingOn = true; wing = m != 0 ? Math.Sin(U * 22) * .7 + .2 : .4; pitch = -.15; sc = 1 - TerraMath.SStep(.85, 1, e);
                if (e >= 1) { On = false; St = "off"; Hide(); return; }
            }
            // draw
            Shown = sc > .01;
            BodyAt[0] = X + TerraMath.Wdx(X, Z); BodyAt[1] = Y; BodyAt[2] = Z + TerraMath.Wdz(X, Z); BodyAt[3] = pitch; BodyAt[4] = Rot; BodyAt[5] = roll; BodyAt[6] = SC * sc;
            ThroatOn = throat > 0 && sc > .01; Throat = throat;
            WingOn = wingOn && sc > .01; WingA = wing;
            MothOn = mothAt != null && St != "out";
            if (MothOn)
            {
                double fl = m != 0 ? Math.Sin(t * 30) : 0;
                MothAt[0] = mothAt[0] + TerraMath.Wdx(mothAt[0], mothAt[2]); MothAt[1] = mothAt[1]; MothAt[2] = mothAt[2] + TerraMath.Wdz(mothAt[0], mothAt[2]);
                MothAt[3] = t * .8; MothAt[4] = 2.6 * (.55 + .45 * Math.Abs(fl));
            }
        }
    }
}
