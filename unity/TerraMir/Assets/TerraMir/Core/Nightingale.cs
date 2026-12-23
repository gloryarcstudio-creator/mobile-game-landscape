// The nightingale (step U184), the prototype's updateNight117 in summer: early in the summer (its first .3), in the evening
// (past .3) and not in rain, with the camera within 45, a nightingale flies in (20 s in, then 60 to 100 s after each visit;
// 15 s when there is no bush) to the top of one of the four bushes nearest a point 3 from the view toward the camera (a bush
// with a tree or an orchard beside it counts 3 farther). It sings for 35 to 50 s, phrase after phrase, its throat puffing
// out, turning on its perch, then flies off; when its bush is cut it flies off at once. After its third phrase near the view
// the chronicle notes it, with a message. Looks only: the song's sound is not ported (its notes still draw the page's
// Math.random), nothing is saved.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Nightingale : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const string CHRON = "night1";       // «Вечером на кусте впервые запел соловей»
        public const string SING_T = "На кусте поёт соловей";
        public const double SCALE = 2;
        public Func<double> Rand;                   // Math.random
        public Func<double> Phase;                  // summerPhase325(): seasonPos() is 1 + it in summer
        public Func<double> Eve;                    // eve
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public bool ReducedMotion;                  // reducedMotion: the throat half out, still
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // NGL
        public bool On, Said;
        public string St = "off";                   // off, in, sing, out
        public int C = -1, Sing, Visits;
        public double Cool = 20, U, X, Y, Z, Bx, By, Bz, Sx, Sy, Sz, A, Life, Pk, Phr;
        // drawn: ngD (YXZ: pitch, then the turn) at 2; the throat .024 up and .08 ahead at 2 × (.8 + .7 × throat); the wings
        // (turned only) at 2 × wing across while it flies
        public bool Shown, Fly;
        public double Pitch, Rot, Throat, Wing;
        readonly LandShape land; readonly Lands lands; readonly Folk folk;
        static readonly int[][] AROUND = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 }, new[] { 1, 1 }, new[] { 1, -1 }, new[] { -1, 1 }, new[] { -1, -1 } };

        public Nightingale(LandShape land, Lands lands, Folk folk, int seed = 184)
        {
            this.land = land; this.lands = lands; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // ngWant(): in summer the first .3 of it, in the evening, not in rain
        bool Want()
        {
            double sp = (1 + (Phase != null ? Phase() : 0)) % 1;
            return sp < .3 && (Eve != null ? Eve() : 0) > .3 && !((RainK != null ? RainK() : 0) > .25);
        }

        bool Bush(int c) => land.Obj[c] == Flora.T_BUSH || land.Obj[c] == Flora.T_BUSH_EMPTY;

        // ngTop(c): the top of the bush in cell c (with the wind's sway)
        double[] Top(int c)
        {
            int i = c % land.W, j = c / land.W;
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
            double x = i + .5 + (r1 - .5) * .36, z = j + .5 + (r2 - .5) * .36;
            return new[] { x + TerraMath.Wdx(x, z), land.CurY[c] + .3 * (.85 + r3 * .4) * 1.15, z + TerraMath.Wdz(x, z) };
        }

        // ngStart()
        bool Start()
        {
            double tx = CamX(), tz = CamZ(), dx = CamPX() - tx, dz = CamPZ() - tz, dd = TerraMath.JsHypot(dx, dz);
            if (dd == 0) dd = 1;
            double px = tx + dx / dd * 3, pz = tz + dz / dd * 3;
            var L = new List<KeyValuePair<double, int>>();
            for (int j = (int)Math.Floor(pz) - 8; j <= (int)Math.Floor(pz) + 8; j++)
                for (int i = (int)Math.Floor(px) - 8; i <= (int)Math.Floor(px) + 8; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Bush(c) || lands.Hidden(c) || folk.Mark[c] != 0 || folk.Reserved.Contains(c)) continue;
                    int tr = 0;
                    foreach (var s in AROUND)
                        if (land.Inb(i + s[0], j + s[1]))
                        {
                            int k = land.Obj[land.Idx(i + s[0], j + s[1])];
                            if (k == Flora.T_TREE || k == Flora.T_ORCHARD) tr = 3;
                        }
                    L.Add(new KeyValuePair<double, int>(TerraMath.JsHypot(i + .5 - px, j + .5 - pz) + tr, c));
                }
            if (L.Count == 0) return false;
            L = L.OrderBy(e => e.Key).ToList();   // a stable sort, as the page's
            int cc = L[(int)Math.Floor(Rand() * Math.Min(4, L.Count))].Value;
            var p = Top(cc); double a = Rand() * 6.28;
            On = true; St = "in"; C = cc; U = 0; A = a; Bx = p[0]; By = p[1] + .05; Bz = p[2];
            Sx = p[0] + Math.Sin(a) * 4; Sy = p[1] + 1.4; Sz = p[2] + Math.Cos(a) * 4;
            Life = 35 + Rand() * 15; Phr = 1.2; Pk = 0; Sing = 0;
            Visits++;
            return true;
        }

        // ngOut(): off the other way, 4 away and 1.4 up
        void Out()
        {
            St = "out"; U = 0;
            double a = A + Math.PI + (Rand() - .5);
            Sx = Bx + Math.Sin(a) * 4; Sz = Bz + Math.Cos(a) * 4; Sy = By + 1.4;
        }

        // ngPhrase(): one of four phrases (trill, chatter, whistles, call); how long it lasts
        double Phrase()
        {
            bool near = TerraMath.JsHypot(Bx - CamX(), Bz - CamZ()) < 14 && CamDist() < 40;
            int k = (int)Math.Floor(Rand() * 4);
            double d;
            if (near)
            {
                if (k == 0) { double f = 2300 + Rand() * 700; int n = 10 + (int)Math.Floor(Rand() * 7); for (int q = 0; q < n; q++) this.Beep(f, .03, .006, "sine", f * 1.12, q * .038); d = n * .038; }
                else if (k == 1) { for (int q = 0; q < 7; q++) this.Beep(1300 + Rand() * 200, .02, .007, "triangle", 900, q * .09); d = .65; }
                else if (k == 2) { for (int q = 0; q < 4; q++) this.Beep(1500 + q * 90, .22, .006, "sine", 1900 + q * 120, q * .26); d = 1.05; }
                else
                {
                    this.Beep(3200, .08, .006, "sine", 2100); this.Beep(3000, .08, .006, "sine", 2000, .12);
                    for (int q = 0; q < 6; q++) this.Beep(2600, .025, .006, "sine", 2900, .28 + q * .045);
                    d = .6;
                }
            }
            else d = .8;
            Sing++;
            return Math.Max(.5, d);
        }

        // updateNight117(dt, t)
        public void Update(double dt, double t)
        {
            bool want = Want();
            if (!On)
            {
                Shown = Fly = false;
                if (!want || CamDist() > 45 || (Cool -= dt) > 0) return;
                Cool = 60 + Rand() * 40;
                if (!Start()) Cool = 15;
                return;
            }
            if (!Bush(C) && St != "out")
            {
                if (St == "in") { St = "out"; U = 1 - Math.Min(1, U / 1.8); U *= 1.8; }
                else Out();
            }
            double x = Bx, y = By, z = Bz, pitch = 0, rot = A + Math.PI, th = 0; bool fly = false;
            if (St == "in" || St == "out")
            {
                U += dt;
                double e = Math.Min(1, U / 1.8), s3 = e * e * (3 - 2 * e), k = St == "in" ? s3 : 1 - s3;
                x = Sx + (Bx - Sx) * k; z = Sz + (Bz - Sz) * k; y = Sy + (By - Sy) * k + Math.Sin(Math.PI * k) * .2;
                fly = e < .97 || St == "out";
                rot = Math.Atan2(Bx - Sx, Bz - Sz) + (St == "out" ? Math.PI : 0);
                if (e >= 1)
                {
                    if (St == "in") { St = "sing"; U = 0; }
                    else { On = false; St = "off"; Shown = Fly = false; return; }
                }
            }
            else
            {
                U += dt; Life -= dt;
                if (Life < 0 || !want) Out();
                else
                {
                    rot += Math.Sin(t * .4 + A) * .6;
                    if ((Phr -= dt) <= 0) { double d = Phrase(); Pk = d; Phr = d + .9 + Rand() * 1.8; }
                    if (Pk > 0) { Pk -= dt; th = ReducedMotion ? .5 : .6 + .4 * Math.Abs(Math.Sin(t * 28)); pitch = -.35; }
                    else pitch = -.1 + Math.Sin(t * 1.7) * .05;
                    if (!Said && Sing >= 3 && TerraMath.JsHypot(Bx - CamX(), Bz - CamZ()) < 14)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SING_T, 3.2f);
                    }
                }
            }
            X = x; Y = y; Z = z;
            Shown = true; Fly = fly; Pitch = fly ? 0 : pitch; Rot = rot; Throat = th;
            Wing = fly ? .3 + .7 * Math.Abs(Math.Sin(t * 18)) : 0;
        }
    }
}
