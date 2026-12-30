// The cuckoo (step U181), the prototype's updateCuckoo110 in summer: early in the summer (the first .35 of it), by day and not
// in heavy rain, a cuckoo comes 25 s in, then 55 to 100 s after each visit (12 s when there is no tree), to the top of one of
// the five grown trees nearest the view (within 8, not the owl's, the woodpecker's or a squirrel's tree, not one marked for
// felling or reserved, away from the woodcutters' when it can). It flies in from 7 away (2.6 s), sits looking about, then
// calls «ку-ку» 3 to 12 times, bowing with its tail up, once or twice; then it flies off. When its tree is felled or marked
// it flies off at once. Near the view the first calls go into the chronicle, and at most every 90 s a message tells how many
// times it called. Looks only: the call's sound is not ported, nothing is saved.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Cuckoo : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const string CHRON = "cuckoo1";      // «Весной на верхушке дерева впервые закуковала кукушка»
        public const double SCALE = 1.8;
        public Func<double> Rand;                   // Math.random
        public Func<double> Phase;                  // summerPhase325(): seasonPos() is 1 + it in summer
        public Func<double> Eve;                    // eve
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => 0;
        public bool ReducedMotion;                  // reducedMotion: a still bow
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // CK
        public bool On;
        public string St = "off";                   // off, in, sit, call, out
        public int C = -1;
        public double Cool = 25, U, T, A, Bx, By, Bz, Sx, Sy, Sz, ToastT;
        public int N, Left, Rounds, Calls, Visits;
        public double X, Y, Z;
        // drawn: ckD (YXZ: pitch, then the turn) at 1.8, 1.8 × stretch, 1.8; the wings' scale x is 1.8 × wing while it flies
        public bool Shown, Fly;
        public double Pitch, Rot, Stretch = 1, Wing;
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;
        readonly Squirrels sqs; readonly Owl owl; readonly Woodpecker wp;

        public Cuckoo(LandShape land, Lands lands, Folk folk, Construction sites, Squirrels sqs, Owl owl, Woodpecker wp, int seed = 181)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites; this.sqs = sqs; this.owl = owl; this.wp = wp;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // ckWant(): in summer the first .35 of it, by day, not in heavy rain
        bool Want()
        {
            double sp = (1 + (Phase != null ? Phase() : 0)) % 1;
            return sp < .35 && (Eve != null ? Eve() : 0) < .38 && !((RainK != null ? RainK() : 0) > .3);
        }

        // ckPick(): one of the five free grown trees nearest the view (-1 when none)
        int Pick()
        {
            double cx = CamX(), cz = CamZ();
            var L = sqs.Trees((int)Math.Floor(cx), (int)Math.Floor(cz), 8).FindAll(c => c != owl.C && folk.Mark[c] == 0 && !folk.Reserved.Contains(c)
                && !(wp.On && wp.C == c) && !sqs.List.Exists(o => o.On && o.C == c));
            if (L.Count == 0) return -1;
            var lj = sites.List.FindAll(b => b.T == "lumber" && b.Done);
            var L2 = L.FindAll(c => !lj.Exists(b => Math.Max(Math.Abs(c % land.W - b.I), Math.Abs(c / land.W - b.J)) <= 11));
            if (L2.Count > 0) L = L2;   // away from the woodcutters' felling
            L = L.OrderBy(c => TerraMath.JsHypot(c % land.W + .5 - cx, c / land.W + .5 - cz)).ToList();   // a stable sort, as the page's
            return L[(int)Math.Floor(Rand() * Math.Min(5, L.Count))];
        }

        // ckStart()
        bool Start()
        {
            int c = Pick();
            if (c < 0) return false;
            var p = owl.TreeTop(c); double a = CamYaw() + (Rand() - .5) * 2;
            On = true; St = "in"; C = c; U = 0; T = 0; A = a; N = 0; Rounds = 1 + (Rand() < .45 ? 1 : 0);
            Bx = p[0]; By = p[1] + owl.Upon(c, .1); Bz = p[2]; Sx = p[0] + Math.Sin(a) * 7; Sy = p[1] + 2.2; Sz = p[2] + Math.Cos(a) * 7;
            Visits++;
            return true;
        }

        // ckOut(): off the other way, 7 away and 2.2 up
        void Out()
        {
            St = "out"; U = 0;
            double a = A + Math.PI + (Rand() - .5) * 1.2;
            Sx = Bx + Math.Sin(a) * 7; Sz = Bz + Math.Cos(a) * 7; Sy = By + 2.2;
        }

        // «3 раза», «5 раз», «12 раз»
        public static string Times(int n)
        {
            int d = n % 10, dd = n % 100;
            return d >= 2 && d <= 4 && !(dd >= 12 && dd <= 14) ? "раза" : "раз";
        }

        // updateCuckoo110(dt, t)
        public void Update(double dt, double t)
        {
            bool want = Want();
            if (!On)
            {
                Shown = Fly = false;
                if (!want || (Cool -= dt) > 0) return;
                Cool = want ? 55 + Rand() * 45 : 20;
                if (!Start()) Cool = 12;
                return;
            }
            if (lands.Hidden(C)) { On = false; St = "off"; Shown = Fly = false; return; }
            if ((land.Obj[C] != Flora.T_TREE || folk.Mark[C] != 0) && St != "out")
            {
                if (St == "in") { St = "out"; U = 1 - Math.Min(1, U); }
                else Out();
            }
            double x = Bx, y = By, z = Bz, pitch = -.3, rot = A + Math.PI, sy = 1; bool fly = false;
            if (St == "in" || St == "out")
            {
                U += dt / 2.6;
                double e = Math.Min(1, U), s3 = e * e * (3 - 2 * e), k = St == "in" ? s3 : 1 - s3;
                x = Sx + (Bx - Sx) * k; z = Sz + (Bz - Sz) * k; y = Sy + (By - Sy) * k + Math.Sin(Math.PI * k) * .25;
                fly = St == "out" || e < .97; pitch = fly ? .08 : -.3;
                rot = Math.Atan2(Bx - Sx, Bz - Sz) + (St == "out" ? Math.PI : 0);
                if (e >= 1)
                {
                    if (St == "in") { St = "sit"; T = 1.2 + Rand(); }
                    else { On = false; St = "off"; Shown = Fly = false; return; }
                }
            }
            else
            {
                if (!want && St != "call") Out();
                else if (St == "sit")
                {
                    rot += Math.Sin(t * 1.3 + A) * .5;
                    if ((T -= dt) <= 0) { St = "call"; T = 0; N = 0; Left = 3 + (int)Math.Floor(Rand() * 10); }
                }
                else if (St == "call")
                {
                    T -= dt;
                    double ph = 1 - Math.Max(0, T) / .95;
                    if (T <= 0)
                    {
                        if (Left <= 0 || !want)
                        {
                            Rounds--;
                            bool near = TerraMath.JsHypot(Bx - CamX(), Bz - CamZ()) < 14 && CamDist() < 34;
                            if (near && N > 0)
                            {
                                ChronOnce?.Invoke(CHRON);
                                if (t - ToastT > 90 || ToastT == 0) { ToastT = t; Toast?.Invoke("Кукушка прокуковала " + N + " " + Times(N), 2.3f); }
                            }
                            if (Rounds > 0 && want) { St = "sit"; T = 3 + Rand() * 3; }
                            else Out();
                        }
                        else
                        {
                            T = .95; Left--; N++; Calls++;
                            if (TerraMath.JsHypot(Bx - CamX(), Bz - CamZ()) < 14 && CamDist() < 34) { this.Beep(705, .2, .034, "sine", 660); this.Beep(580, .34, .03, "sine", 550, .3); }
                        }
                    }
                    else
                    {
                        double bow = ReducedMotion ? .4 : Math.Sin(Math.Min(1, ph / .75) * Math.PI);
                        pitch = -.3 + .55 * bow; sy = 1 + .08 * Math.Max(0, Math.Sin(ph * Math.PI * 2.6));
                    }
                }
            }
            X = x; Y = y; Z = z; Pitch = pitch; Rot = rot; Stretch = sy; Fly = fly; Shown = true;
            Wing = fly ? .35 + .65 * Math.Abs(Math.Sin(t * 13)) : 0;
        }
    }
}
