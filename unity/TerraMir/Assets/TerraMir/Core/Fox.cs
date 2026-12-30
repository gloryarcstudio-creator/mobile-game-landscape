// The fox mousing on the summer meadows (step U163), the prototype's updateFox in summer (v336): while the evening is short of
// .8, every 45..90 s a fox comes out on open meadow within 16 × 12 of where the camera looks (not within 5 of a resident). It
// trots about, now and then swerving, then stops and listens with its head on one side, leaps in an arc and dives nose first
// into the grass (bits of grass fly up), digs a moment and, about one time in two (.45), comes up with a mouse in its teeth
// and trots off with it. After 30..45 s, when a resident comes within 2.4, or when the evening is past .8, it trots off,
// fading. The first summer hunt and the first catch go into the chronicle, each with a message when the camera is near.
// Winter's fox on the snow with its prints the port has not (it is always summer). Looks only: nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class Fox
    {
        public const double SCALE = 1.35, CATCH = .45;
        public double Grown = SCALE;               // step U1119 (Core/Stature): how large it is drawn
        public const string CHRON_HUNT = "fox2", CHRON_CATCH = "fox3";   // «Летом в траве на лугу мышковала лиса», «Лиса поймала в траве мышь»
        public const string HUNT = "Лиса мышкует: прыгает и ныряет носом в траву", CAUGHT = "Лиса поймала мышь и уносит её в зубах";
        public Func<double> Rand;                // Math.random
        public Func<double> Eve;                 // eve
        public Func<double> CamX, CamZ, CamDist; // cam.tx, cam.tz, cam.dist
        public Action<double, double, double> Grass;   // foxGrass336
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public bool On;
        public double X, Z, Rot, T, G, Life, Tx, Tz, Px, Pz;
        public string St = "trot";               // trot, listen, pounce, dig, prey
        public bool Out;
        public int Ms;                           // 0, 1 (it will come up with a mouse), 2 (a mouse in its teeth)
        public double FoxT = 12;                 // foxT
        public int Pounces;                      // foxPounce
        public bool Shown;                       // foxMesh.count
        public double Pitch, Roll, Lift;         // this frame's rotation (x, then z, in YXZ order) and lift
        readonly LandShape land; readonly Folk folk; readonly Hares hares;

        public Fox(LandShape land, Folk folk, Hares hares, int seed = 163)
        {
            this.land = land; this.folk = folk; this.hares = hares;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // foxOk(c): open meadow (hareOk with nothing on it)
        public bool Ok(int c) => c >= 0 && hares.Ok(c) && land.Obj[c] == 0 && land.Green(c);      // step U1081: on grass, not on the sand beside the fishers' quay

        public bool MouseShown => Shown && Ms == 2;   // foxMs336.count
        public double Size => Math.Max(.001, G) * Grown;

        bool Near(double x, double z, double cx, double cz, double dist) => Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz)) < 13 && dist < 45 && dist < 40;

        // updateFox(dt, t): seasonNow is summer here (and the land not snow)
        public void Update(double dt, double t)
        {
            double cx = CamX != null ? CamX() : 0, cz = CamZ != null ? CamZ() : 0, dist = CamDist != null ? CamDist() : 99;
            bool want = (Eve != null ? Eve() : 0) < .8;
            if (!On && want && (FoxT -= dt) <= 0)
            {
                FoxT = 45 + Rand() * 45;
                int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz);
                for (int k = 0; k < 40; k++)
                {
                    int i = ci + (int)Math.Floor((Rand() - .5) * 16), j = cj + (int)Math.Floor((Rand() - .5) * 12);
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Ok(c) || land.Drowned(c) || folk.People.Exists(f => Math.Abs(f.X - i - .5) + Math.Abs(f.Z - j - .5) < 5)) continue;
                    On = true; X = i + .5; Z = j + .5; Rot = Rand() * 6.283; St = "trot"; T = 3 + Rand() * 3; G = 0; Life = 30 + Rand() * 15; Out = false; Ms = 0;
                    Tx = X + Math.Sin(Rot) * 6; Tz = Z + Math.Cos(Rot) * 6;
                    break;
                }
            }
            Shown = false;
            if (!On) return;
            Life -= dt;
            if (Life < 0 || !want) Out = true;
            if (folk.People.Exists(f => Math.Abs(f.X - X) + Math.Abs(f.Z - Z) < 2.4)) Out = true;
            G = Out ? G - dt * .8 : Math.Min(1, G + dt * 1.2);
            if (G <= 0 && Out) { On = false; return; }
            double pitch = 0, roll = 0, lift = 0;
            if (St == "trot")
            {
                double a = Math.Atan2(Tx - X, Tz - Z) + Math.Sin(t * .7 + Life) * .25, sp = (Out ? 1.8 : .8) * dt, nx = X + Math.Sin(a) * sp, nz = Z + Math.Cos(a) * sp;
                if ((Ok(Guide.CellAt(land, nx, nz)) || Out) && !land.Drowned(nx, nz)) { X = nx; Z = nz; Rot = a; }
                else { Rot += Math.PI * (.5 + Rand()); Tx = X + Math.Sin(Rot) * 6; Tz = Z + Math.Cos(Rot) * 6; }
                double dx = Tx - X, dz = Tz - Z;
                if (Math.Sqrt(dx * dx + dz * dz) < .4) { Rot += Rand() * 2 - 1; Tx = X + Math.Sin(Rot) * 6; Tz = Z + Math.Cos(Rot) * 6; }
                lift = Math.Abs(Math.Sin(t * 9 + Life)) * .02;
                if (!Out && (T -= dt) <= 0) { St = "listen"; T = 1.2; }
            }
            else if (St == "listen")
            {
                roll = Math.Sin(t * 3) * .25; pitch = .15;
                if ((T -= dt) <= 0) { St = "pounce"; T = 0; Px = X; Pz = Z; }
            }
            else if (St == "pounce")
            {
                T += dt;
                double e = Math.Min(1, T / .7), nx = Px + Math.Sin(Rot) * .8 * e, nz = Pz + Math.Cos(Rot) * .8 * e;
                if (Ok(Guide.CellAt(land, nx, nz)) && !land.Drowned(nx, nz)) { X = nx; Z = nz; }
                lift = Math.Sin(Math.PI * e) * .35; pitch = -.6 + 1.6 * e;
                if (e >= 1)
                {
                    St = "dig"; T = .9; Pounces++;
                    double bx = X + TerraMath.Wdx(X, Z) + Math.Sin(Rot) * .15, bz = Z + TerraMath.Wdz(X, Z) + Math.Cos(Rot) * .15;
                    bool near = Near(X, Z, cx, cz, dist);
                    Grass?.Invoke(bx, land.StandY(X, Z) + .04, bz);
                    Ms = Rand() < CATCH ? 1 : 0;
                    if (ChronOnce != null && ChronOnce(CHRON_HUNT) && near) Toast?.Invoke(HUNT, 3.2f);
                }
            }
            else if (St == "dig")
            {
                pitch = .9; lift = -.02;
                if ((T -= dt) <= 0)
                {
                    if (Ms == 1)
                    {
                        St = "prey"; T = 1.6; Ms = 2;
                        if (Near(X, Z, cx, cz, dist) && ChronOnce != null && ChronOnce(CHRON_CATCH)) Toast?.Invoke(CAUGHT, 3.2f);
                    }
                    else { St = "trot"; T = 4 + Rand() * 4; }
                }
            }
            else if (St == "prey")
            {
                double e = 1 - Math.Max(0, T) / 1.6;
                pitch = -.3 * Math.Sin(Math.PI * Math.Min(1, e * 1.6)); roll = Math.Sin(e * 14) * .06 * (1 - e);
                if ((T -= dt) <= 0) { St = "trot"; T = 99; Life = Math.Min(Life, 7); }
            }
            Pitch = pitch; Roll = roll; Lift = lift; Shown = true;
        }
    }
}
