// The golden oriole (step U190), the prototype's updateOriole172 in summer: by day (eve under .4), not in rain or a storm, a
// golden oriole comes (40 s in, then 60 to 110 s after each visit; 15 s when there is no tree) to the top of one of the five
// grown trees nearest the view (within 9; not the owl's, the cuckoo's, the woodpecker's or a squirrel's tree, not one marked
// for felling or reserved). It flies in from 7 away (2.4 s), sits, sings two or three flute phrases (bobbing, its beak open),
// then hops in a dipping flight to another tree 2 to 7 away, three or four trees in all, then flies off. When its tree is
// felled or marked it moves on. Near the view its song goes into the chronicle, and at most every 90 s a message says so.
// Looks only: the song's sound is not ported, nothing is saved.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Oriole : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const string CHRON = "oriole1";      // «Летом в кронах впервые запела иволга»
        public const string SONG_T = "Иволга поёт, как флейта: «фиу-лиу»";
        public const double SCALE = 1.6;
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k in rain or a storm, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => 0;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // IV
        public bool On;
        public string St = "off";                   // off, in, sit, sing, hop, out
        public int C = -1, Trees, Songs, Phr, Visits;
        public double Cool = 40, U, Tm, A, Dur = 2.4, X, Y, Z, Bx, By, Bz, Sx, Sy, Sz, ToastT;
        public readonly List<int> Seen = new List<int>();
        // drawn: ivD (YXZ: pitch, the turn) at 1.6, 1.6 × stretch, 1.6, casting shadows; the wings while it flies, flick wide
        public bool Shown, Fly;
        public double Pitch, Rot, Stretch = 1, Flick;
        readonly LandShape land; readonly Lands lands; readonly Folk folk;
        readonly Squirrels sqs; readonly Owl owl; readonly Woodpecker wp; readonly Cuckoo ck;

        public Oriole(LandShape land, Lands lands, Folk folk, Squirrels sqs, Owl owl, Woodpecker wp, Cuckoo ck, int seed = 190)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sqs = sqs; this.owl = owl; this.wp = wp; this.ck = ck;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // ivWant(): by day, not in rain or a storm
        bool Want() => (Eve != null ? Eve() : 0) < .4 && !((WetK != null ? WetK() : 0) > .2);

        // ivPick(fx, fz, dmin, dmax): one of the five free grown trees nearest the view (-1 when none); with fx, only those
        // dmin to dmax from (fx, fz)
        int Pick(double fx = double.NaN, double fz = 0, double dmin = 0, double dmax = 0)
        {
            double cx = CamX(), cz = CamZ();
            var L = sqs.Trees((int)Math.Floor(cx), (int)Math.Floor(cz), 9).FindAll(c => c != owl.C && c != ck.C && folk.Mark[c] == 0 && !folk.Reserved.Contains(c)
                && !(wp.On && wp.C == c) && !sqs.List.Exists(o => o.On && o.C == c) && c != C && !Seen.Contains(c)
                && TerraMath.JsHypot(c % land.W + .5 - cx, c / land.W + .5 - cz) <= 9
                && (double.IsNaN(fx) || InRange(TerraMath.JsHypot(c % land.W + .5 - fx, c / land.W + .5 - fz), dmin, dmax)));
            if (L.Count == 0) return -1;
            L = L.OrderBy(c => TerraMath.JsHypot(c % land.W + .5 - cx, c / land.W + .5 - cz)).ToList();   // a stable sort, as the page's
            return L[(int)Math.Floor(Rand() * Math.Min(5, L.Count))];
        }

        static bool InRange(double d, double lo, double hi) => d >= lo && d <= hi;

        // ivStart()
        bool Start()
        {
            int c = Pick();
            if (c < 0) return false;
            var p = owl.TreeTop(c); double a = CamYaw() + (Rand() - .5) * 2;
            On = true; St = "in"; C = c; U = 0; Tm = 0; A = a; Dur = 2.4; Trees = 3 + (Rand() < .5 ? 1 : 0);
            Seen.Clear(); Seen.Add(c);
            Bx = p[0]; By = p[1] + owl.Upon(c, .09); Bz = p[2]; Sx = p[0] + Math.Sin(a) * 7; Sy = p[1] + 2; Sz = p[2] + Math.Cos(a) * 7;
            Visits++;
            return true;
        }

        // ivOut(): off the other way, 7 away and 2 up
        void Out()
        {
            St = "out"; U = 0; Dur = 2.4;
            double a = A + Math.PI + (Rand() - .5) * 1.2;
            Sx = Bx; Sy = By; Sz = Bz; Bx = Sx + Math.Sin(a) * 7; Bz = Sz + Math.Cos(a) * 7; By = Sy + 2;
        }

        // ivHop(): on to another tree 2 to 7 away while it has trees left, else off
        void Hop()
        {
            double cx = C % land.W + .5, cz = C / land.W + .5;
            int c = Trees > 1 ? Pick(cx, cz, 2, 7) : -1;
            Trees--;
            if (c < 0) { Out(); return; }
            var p = owl.TreeTop(c);
            Sx = Bx; Sy = By; Sz = Bz; C = c; Seen.Add(c); Bx = p[0]; By = p[1] + owl.Upon(c, .09); Bz = p[2];
            St = "hop"; U = 0; Dur = Math.Max(.9, TerraMath.JsHypot(Bx - Sx, Bz - Sz) / 4.2); A = Math.Atan2(Bx - Sx, Bz - Sz);
        }

        // ivSong(t)
        void Song(double t)
        {
            Songs++;
            if (TerraMath.JsHypot(Bx - CamX(), Bz - CamZ()) < 14 && CamDist() < 34)
            {
                this.Beep(1050, .13, .022, "sine", 1350); this.Beep(1350, .14, .02, "sine", 1150, .15); this.Beep(1150, .2, .022, "sine", 1520, .31);
                ChronOnce?.Invoke(CHRON);
                if (ToastT == 0 || t - ToastT > 90) { ToastT = t; Toast?.Invoke(SONG_T, 3f); }
            }
        }

        // updateOriole172(dt, t)
        public void Update(double dt, double t)
        {
            bool want = Want();
            if (!On)
            {
                Shown = Fly = false;
                if (!want || (Cool -= dt) > 0) return;
                Cool = Start() ? 60 + Rand() * 50 : 15;
                return;
            }
            if (lands.Hidden(C) && St != "out") { On = false; St = "off"; Shown = Fly = false; return; }
            if ((land.Obj[C] != Flora.T_TREE || folk.Mark[C] != 0) && (St == "sit" || St == "sing")) Hop();
            double x = Bx, y = By, z = Bz, pitch = -.2, rot = A + Math.PI, stretch = 1, flap = 1; bool fly = false;
            if (St == "in" || St == "out" || St == "hop")
            {
                U += dt / Dur;
                double e = Math.Min(1, U), k = St == "hop" ? e : e * e * (3 - 2 * e);
                x = Sx + (Bx - Sx) * k; z = Sz + (Bz - Sz) * k; y = Sy + (By - Sy) * k + Math.Sin(Math.PI * k) * (St == "hop" ? .35 : .25);
                double burst = Math.Sin(U * Dur * 7.5);
                if (St != "in" || e < .8) { y -= Math.Max(0, -burst) * .12 * Math.Sin(Math.PI * k); flap = burst > 0 ? 1 : .25; }
                fly = e < .97 || St == "out"; pitch = fly ? .08 : -.2; rot = Math.Atan2(Bx - Sx, Bz - Sz);
                if (e >= 1)
                {
                    if (St == "out") { On = false; St = "off"; Shown = Fly = false; return; }
                    St = "sit"; Tm = .8 + Rand() * 1.2; Phr = 2 + (Rand() < .5 ? 1 : 0); A = rot;
                }
            }
            else
            {
                if (!want) Out();
                else if (St == "sit")
                {
                    rot = A + Math.Sin(t * 1.7 + A) * .7;
                    if ((Tm -= dt) <= 0)
                    {
                        if (Phr > 0) { St = "sing"; Tm = .7; Phr--; Song(t); }
                        else Hop();
                    }
                }
                else if (St == "sing")
                {
                    Tm -= dt;
                    double ph = 1 - Math.Max(0, Tm) / .7;
                    rot = A + Math.Sin(t * 1.7 + A) * .7; pitch = -.2 - .3 * Math.Sin(Math.PI * Math.Min(1, ph * 1.4)); stretch = 1 + .07 * Math.Max(0, Math.Sin(ph * Math.PI * 3));
                    if (Tm <= 0) { St = "sit"; Tm = 1.2 + Rand() * 1.3; }
                }
            }
            X = x; Y = y; Z = z;
            Shown = true; Fly = fly; Pitch = pitch; Rot = rot; Stretch = stretch;
            Flick = fly ? (.3 + .7 * Math.Abs(Math.Sin(t * 15))) * flap + .3 * (1 - flap) : 0;
        }
    }
}
