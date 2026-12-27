// The skylark (step U182), the prototype's updateLark113 in summer: in the first half of the summer, by day and not in rain,
// a lark rises from the meadow on the camera's side of the view (20 s in, then 70 to 130 s after each flight; 15 s when there
// is no free grass): in a widening spiral it climbs 2.6 to 3.4 over 13 s, singing once it is 1.5 s up, hangs high in the
// wind for 9 s singing, then drops into the grass (2.4 s, wings folded until the very end). The first time it lands the
// chronicle notes it, and near the view a message says it sang. Looks only: the song's sound is not ported (its notes still
// draw the page's Math.random, so that the rest stays in step), nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Lark : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const string CHRON = "lark1";        // «Над лугом впервые запел жаворонок»
        public const string SANG_T = "Над лугом пел жаворонок";
        public const double SCALE = 2.1;
        public Func<double> Rand;                   // Math.random
        public Func<double> Phase;                  // summerPhase325(): seasonPos() is 1 + it in summer
        public Func<double> Eve;                    // eve
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Wind Wind;                           // wind.a: it hangs facing into the wind
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // LK
        public bool On;
        public string St = "off";                   // off, up, hang, down
        public int C = -1;
        public double Cool = 20, U, X, Y, Z, Gx, Gy, Gz, A, Top = 4, Sing, Hx, Hz, Dx, Dy, Dz;
        public int Songs, Flights;
        // drawn: lkD (YXZ: pitch, then the turn) at 2.1; the wings' scale x is 2.1 × wing while they beat
        public bool Shown, Flap;
        public double Pitch, Rot, Wing;
        readonly LandShape land; readonly Lands lands; readonly Folk folk;

        public Lark(LandShape land, Lands lands, Folk folk, int seed = 182)
        {
            this.land = land; this.lands = lands; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // lkWant(): in summer the first half of it, by day, not in rain
        bool Want()
        {
            double sp = (1 + (Phase != null ? Phase() : 0)) % 1;
            return sp < .5 && (Eve != null ? Eve() : 0) < .32 && !((RainK != null ? RainK() : 0) > .25);
        }

        // freeGround58(c) && !pathM[c] && !waterAt(c)
        bool Grass(int c) => land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0
                             && land.Rock[c] == 0 && !lands.Hidden(c) && land.Path[c] == 0 && land.Green(c);

        // lkStart(): a free cell of grass 4 from the view toward the camera, within 6, with no resident near
        bool Start()
        {
            double tx = CamX(), tz = CamZ(), dx = CamPX() - tx, dz = CamPZ() - tz, dd = TerraMath.JsHypot(dx, dz);
            if (dd == 0) dd = 1;
            int ci = (int)Math.Floor(tx + dx / dd * 4), cj = (int)Math.Floor(tz + dz / dd * 4);
            var L = new List<int>();
            for (int j = cj - 6; j <= cj + 6; j++)
                for (int i = ci - 6; i <= ci + 6; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (Grass(c) && !folk.People.Exists(f => Math.Abs(f.X - i - .5) + Math.Abs(f.Z - j - .5) < 2)) L.Add(c);
                }
            if (L.Count == 0) return false;
            int cc = L[(int)Math.Floor(Rand() * L.Count)];
            double x = cc % land.W + .5, z = cc / land.W + .5;
            On = true; St = "up"; C = cc; U = 0; Gx = x; Gz = z; Gy = land.Underfoot(x, z); X = x; Z = z; Y = land.Underfoot(x, z);
            A = Rand() * 6.28; Top = 2.6 + Rand() * .8; Sing = 0;
            Flights++;
            return true;
        }

        // lkSong(dt): a phrase of two to four notes every .22 to .34 s, heard within 16 of the view
        void Song(double dt)
        {
            if ((Sing -= dt) > 0) return;
            Sing = .22 + Rand() * .12;
            if (TerraMath.JsHypot(X - CamX(), Z - CamZ()) > 16 || CamDist() > 40) return;
            Songs++;
            int n = 2 + (int)Math.Floor(Rand() * 3);
            double f0 = 2300 + Rand() * 1300;           // the phrase's pitch
            for (int k = 0; k < n; k++) { double f = f0 * (1 + (Rand() - .4) * .25); this.Beep(f, .05, .0055, "sine", f * (Rand() < .5 ? 1.18 : .86), k * .055); }
        }

        // updateLark113(dt, t)
        public void Update(double dt, double t)
        {
            bool want = Want();
            if (!On)
            {
                Shown = Flap = false;
                if (!want || (Cool -= dt) > 0) return;
                Cool = 70 + Rand() * 60;
                if (!Start()) Cool = 15;
                return;
            }
            bool flap = true; double pitch = 0, rot = 0;
            U += dt;
            if (St == "up")
            {
                double e = Math.Min(1, U / 13), r = .35 + .5 * e;
                A += dt * .9; X = Gx + Math.Cos(A) * r; Z = Gz + Math.Sin(A) * r; Y = Gy + .1 + Top * (1 - Math.Pow(1 - e, 1.6));
                rot = Math.Atan2(-Math.Sin(A), Math.Cos(A)); pitch = -.5;
                if (U > 1.5) Song(dt);
                if (e >= 1) { St = "hang"; U = 0; Hx = X; Hz = Z; }
            }
            else if (St == "hang")
            {
                double w = Math.Sin(U * .7);
                X = Hx + w * .25; Z = Hz + Math.Sin(U * .5) * .15; Y = Gy + .1 + Top + Math.Sin(U * 1.9) * .12;
                rot = (Wind != null ? Wind.A : 0) + Math.PI; pitch = -.35;
                Song(dt);
                if (U > 9 || !want) { St = "down"; U = 0; Dy = Y; Dx = X; Dz = Z; }
            }
            else if (St == "down")
            {
                double e = Math.Min(1, U / 2.4), k = e * e;
                X = Dx + (Gx - Dx) * e; Z = Dz + (Gz - Dz) * e; Y = Dy + (Gy - Dy) * k;
                flap = e > .85; pitch = e > .85 ? -.3 : 1.1; rot = A;
                if (e >= 1)
                {
                    On = false; St = "off"; Shown = Flap = false;
                    if (ChronOnce != null && ChronOnce(CHRON) && TerraMath.JsHypot(Gx - CamX(), Gz - CamZ()) < 16) Toast?.Invoke(SANG_T, 3f);
                    return;
                }
            }
            Pitch = pitch; Rot = rot; Shown = true; Flap = flap;
            Wing = flap ? .25 + .75 * Math.Abs(Math.Sin(t * (St == "hang" ? 22 : 16))) : 0;
        }
    }
}
