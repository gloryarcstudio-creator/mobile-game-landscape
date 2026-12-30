// A wolf howling on a far hill (step U535), the prototype's updateWolf86 (WF, wfOk, wfSpot): on a winter evening (eve over .55) or
// a summer night (eve over .65; no seasons in the game: summer), in the meadow, rock or snow look, a wolf comes up to a free
// hilltop 8 to 20 cells from the view (no cell around it higher, no building or path within 4, on screen; the highest wins, a
// little for the distance and a random part), walks the last 1.4 cells up away from the camera (in), turns side-on to the camera
// (turn, 1.2 s), howls two or three times with its head raised (howl), then trots on and fades (out); 60 to 120 s later the next
// one, 10 s when there is no hilltop. In summer another wolf answers from far off 1.7 to 2.5 s after each howl. The first howl goes
// into the chronicle, with a message. Looks only: the howls are a hook (no random draws, as in the prototype with no sound), nothing
// is saved. The body and the head are given as three.js matrices (16 numbers, column by column, prototype coordinates).
using System;

namespace TerraMir.Core
{
    public sealed class HillWolf
    {
        public const string CHRON_W = "wolf1";      // «Зимним вечером на дальнем холме выл волк»
        public const string CHRON_S = "wolf2";      // «Летней ночью на дальнем холме выл волк, и ему отвечал другой»
        public const string SAY_W = "Вдали на холме воет волк";
        public const string SAY_S = "Вдали на холме воет волк, издалека ему отвечает другой";
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WinterK;                // seasonK.winter (null: 0)
        public Func<bool> Summer;                   // seasonNow === 1 (null: yes)
        public Func<bool> Look;                     // the meadow, rock or snow look (null: yes)
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamPX = () => 0, CamPZ = () => 0;
        public Func<double, double, double, double[]> Project;   // a point to the screen
        public Action<double> Howl;                 // wfHowl(v): a howl at this loudness
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // WF
        public string St = "off";
        public double T = 20, X, Z, Ry, X0, Z0, X1, Z1, U, Vis, Hp, Ans, Av;
        public int N, C = -1, Count, Howls, Answers;
        public bool Said;
        public bool On;                             // drawn this frame (BodyM, HeadM)
        public readonly double[] BodyM = new double[16], HeadM = new double[16];
        readonly LandShape land; readonly Lands lands;

        public HillWolf(LandShape land, Lands lands, int seed = 86)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        double Winter() => WinterK != null ? WinterK() : 0;

        // wfOk()
        public bool Ok()
        {
            if (Look != null && !Look()) return false;
            double eve = Eve != null ? Eve() : 0;
            return Winter() > .5 && eve > .55 || (Summer == null || Summer()) && eve > .65;
        }

        // brNearB(c): a building or a path within 4
        bool NearB(int c)
        {
            int i = c % land.W, j = c / land.W;
            for (int y = j - 4; y <= j + 4; y++)
                for (int x = i - 4; x <= i + 4; x++)
                {
                    if (!land.Inb(x, y)) continue;
                    int q = land.Idx(x, y);
                    if (land.Bld[q] != 0 || land.Path[q] != 0) return true;
                }
            return false;
        }

        // wfSpot()
        public int Spot()
        {
            int best = -1; double bs = -1e9, cx = CamX(), cz = CamZ();
            for (int j = (int)Math.Floor(cz) - 20; j <= cz + 20; j++)
                for (int i = (int)Math.Floor(cx) - 20; i <= cx + 20; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    double d = TerraMath.JsHypot(i + .5 - cx, j + .5 - cz);
                    if (d < 8 || d > 20) continue;
                    int c = land.Idx(i, j), h = land.Heights[c];
                    if (h < 2 || land.Obj[c] != 0 || land.Bld[c] != 0 || land.Path[c] != 0 || land.StairCell[c] != 0 || land.BridgeAt[c] != 0 || lands.Hidden(c)) continue;
                    bool top = true;
                    for (int y = j - 1; y <= j + 1 && top; y++)
                        for (int x = i - 1; x <= i + 1; x++)
                            if (land.Inb(x, y) && land.Heights[land.Idx(x, y)] > h) { top = false; break; }
                    if (!top) continue;
                    if (NearB(c) || land.ArtRevision >= 455 && !Hill(i, j)) continue;
                    if (Project != null)
                    {
                        var v = Project(i + .5, LandShape.LevelY(h) + .3, j + .5);
                        if (v[2] >= 1 || Math.Abs(v[0]) > .8 || v[1] < -.6 || v[1] > .75) continue;
                    }
                    double sc = h * 2 + d * .15 + Rand() * 2;
                    if (sc > bs) { bs = sc; best = c; }
                }
            return best;
        }

        // step U1169: on Glory's island the lowest land has no neighbour higher than itself on a spit of sand either, and the wolf howled there up to its belly in the sea: a hill has a step under it and is dry all round
        public bool Hill(int i, int j)
        {
            if (land.Heights[land.Idx(i, j)] < 3) return false; for (int k = 0; k < 8; k++) if (!land.DryWay(i + .5, j + .5, i + .5 + .9 * Math.Sin(k * Math.PI / 4), j + .5 + .9 * Math.Cos(k * Math.PI / 4))) return false; return true;
        }

        // step U977: how far it can go from its hilltop, up to `most`, before the ground falls away under it: it came up out of the sea and went off through the air over a ledge
        double Way(double x, double z, double dx, double dz, double most)
        {
            if (land.ArtRevision < 455) return most; double y = land.Underfoot(x, z), last = y; for (double s = .1; s <= most + 1e-9; s += .1) { double px = x + dx * s, pz = z + dz * s; int i = (int)Math.Floor(px), j = (int)Math.Floor(pz); if (!land.Inb(i, j) || land.Heights[land.Idx(i, j)] < 2 || !land.DryWay(px, pz, px + dx * .3, pz + dz * .3)) return Math.Max(.1, s - .25); double h = land.Underfoot(px, pz); if (Math.Abs(h - last) > .20 || Math.Abs(h - y) > .75) return Math.Max(.1, s - .25); last = h; }
            return most;
        }

        static double Clamp(double v, double a, double b) => v < a ? a : v > b ? b : v;

        // updateWolf86(dt, t)
        public void Update(double dt, double t)
        {
            bool ok = Ok();
            if (St == "off")
            {
                On = false;
                if (!ok || (T -= dt) > 0) return;
                int c = Spot();
                if (c < 0) { T = 10; return; }
                int i = c % land.W, j = c / land.W;
                double ax = i + .5 - CamPX(), az = j + .5 - CamPZ(), L = TerraMath.JsHypot(ax, az);
                if (L == 0) L = 1;
                C = c; X1 = i + .5; Z1 = j + .5; double far = Way(X1, Z1, ax / L, az / L, 1.4); X0 = X1 + ax / L * far; Z0 = Z1 + az / L * far;
                X = X0; Z = Z0; U = 0; St = "in"; Vis = 0; Hp = 0; N = 2 + (Rand() < .5 ? 1 : 0); Count++;
            }
            if (!ok && St != "out") { St = "out"; U = 0; }
            if (C >= 0 && (land.Obj[C] != 0 || land.Bld[C] != 0) && St != "out") { St = "out"; U = 0; }
            double hpT = 0, side = Math.Atan2(X1 - CamPX(), Z1 - CamPZ()) + Math.PI / 2;
            if (St == "in")
            {
                U = Math.Min(1, U + dt * .35); X = X0 + (X1 - X0) * U; Z = Z0 + (Z1 - Z0) * U; Ry = Math.Atan2(X1 - X0, Z1 - Z0); Vis = Math.Min(1, Vis + dt * .8);
                if (U >= 1) { St = "turn"; T = 1.2; }
            }
            else if (St == "turn")
            {
                double da = side - Ry; da = Math.Atan2(Math.Sin(da), Math.Cos(da)); Ry += da * Math.Min(1, dt * 3);
                if ((T -= dt) <= 0) { St = "howl"; T = .6; U = 0; }
            }
            else if (St == "howl")
            {
                T -= dt; hpT = T < .4 && T > -2.5 ? .95 : .15;
                if (T <= -3.3) { N--; if (N <= 0) { St = "out"; U = 0; } else T = .9 + Rand() * .6; }
                if (T <= 0 && T + dt > 0)
                {
                    Howls++;
                    double d = TerraMath.JsHypot(X - CamX(), Z - CamZ());
                    if (d < 26 && CamDist() < 55) Howl?.Invoke(.05 * Clamp(1.4 - d / 26, .3, 1));
                    if (Winter() < .5 && d < 26 && CamDist() < 55) { Ans = 1.7 + Rand() * .8; Av = .018 * Clamp(1.4 - d / 26, .3, 1); }
                    if (!Said)
                    {
                        Said = true; bool w = Winter() > .5;
                        if (ChronOnce == null || ChronOnce(w ? CHRON_W : CHRON_S)) Toast?.Invoke(w ? SAY_W : SAY_S, 3.4f);
                    }
                }
            }
            else if (St == "out")
            {
                if (U == 0) { double far = Way(X, Z, Math.Sin(Ry), Math.Cos(Ry), 1.6); X0 = X; Z0 = Z; X1 = X + Math.Sin(Ry) * far; Z1 = Z + Math.Cos(Ry) * far; }
                U = Math.Min(1, U + dt * .45); X = X0 + (X1 - X0) * U; Z = Z0 + (Z1 - Z0) * U; Vis = Math.Max(0, Vis - dt * .6);
                if (Vis <= 0 || U >= 1) { St = "off"; T = 60 + Rand() * 60; On = false; return; }
            }
            if (Ans > 0 && (Ans -= dt) <= 0) { Ans = 0; Howl?.Invoke(Av != 0 ? Av : .015); Answers++; }
            Hp += (hpT - Hp) * Math.Min(1, dt * 3);
            bool mv = St == "in" || St == "out";
            double bob = mv ? Math.Abs(Math.Sin(t * 10)) * .012 : 0, sc = 1.2 * Math.Max(.01, Vis);
            // dummy: position, rotation (0, ry, 0), scale; the head: dummy × translate(0, .26, .17) × rotateX(-hp)
            double c0 = Math.Cos(Ry), s0 = Math.Sin(Ry), y = land.Underfoot(X, Z) + bob;
            var m = BodyM;
            m[0] = c0 * sc; m[1] = 0; m[2] = -s0 * sc; m[3] = 0;
            m[4] = 0; m[5] = sc; m[6] = 0; m[7] = 0;
            m[8] = s0 * sc; m[9] = 0; m[10] = c0 * sc; m[11] = 0;
            m[12] = X; m[13] = y; m[14] = Z; m[15] = 1;
            double ca = Math.Cos(-Hp), sa = Math.Sin(-Hp);
            var h = HeadM;
            h[0] = m[0]; h[1] = m[1]; h[2] = m[2]; h[3] = 0;
            for (int k = 0; k < 3; k++)
            {
                h[4 + k] = m[4 + k] * ca + m[8 + k] * sa;
                h[8 + k] = -m[4 + k] * sa + m[8 + k] * ca;
                h[12 + k] = m[4 + k] * .26 + m[8 + k] * .17 + m[12 + k];
            }
            h[7] = 0; h[11] = 0; h[15] = 1;
            On = true;
        }
    }
}
