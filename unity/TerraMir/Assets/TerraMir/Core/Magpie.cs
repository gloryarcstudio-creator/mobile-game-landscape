// The magpie (step U183), the prototype's updateMagpie120: by day and not in rain or storm, with the camera within 45, a
// magpie comes (60 s in, then 120 to 200 s after each visit; 25 s when there is no ground) to open free ground near the view
// on the camera's side (one of the five cells nearest a point 2 from the view toward the camera, with three free sides, no
// resident within 1.2). A coin lies glinting in the grass beside it. It lands (1.8 s), hops about pecking (3 to 5 hops),
// then hops to the coin, picks it up and carries it to the nearest tree top (within 7, more than 1.2 away), sits there 5 s
// and flies away; with no tree it flies away at once, and when its tree is felled it leaves. If the coin's cell is built on,
// the coin is gone and the magpie leaves after a while. It chatters near the view (the sound is not ported, but its draws
// of Math.random are kept). The first time it carries the coin off near the view the chronicle notes it, with a message.
// Looks only: nothing is saved.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Magpie : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const string CHRON = "magpie1";      // «Сорока впервые утащила блестящую находку»
        public const string SHINY_T = "Сорока утащила что-то блестящее";
        public const double SCALE = 1.4;
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<double> StormK;                 // weather.k in a storm, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public bool ReducedMotion;                  // reducedMotion: no glint
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // MAG
        public bool On, Said;
        public string St = "off";                   // off, in, ground, hop, pick, out, perch, away
        public double Cool = 60, U, X, Y, Z, A, Sx, Sy, Sz, Tx, Tz, Cx, Cz, Hx, Hz, Ty, Hw, Chat;
        public int Tree = -1, Hops, Coin, Visits, Picks;   // coin: 0 none, 1 on the ground, 2 in its beak
        // drawn: mpD (YXZ: pitch, then yaw) at 1.4; the wings' scale x 1.4 × wing while it flies; the coin on the ground (cx,
        // coinY, cz at 1.3) or in its beak; the glint (cx, sparkY, cz) at sparkS, turned sparkRz about the view's axis
        public bool Shown, Fly, Spark;
        public double Pitch, Yaw, Wing, CoinY, SparkY, SparkS, SparkRz;
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Owl owl;
        static readonly int[][] SIDES = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };

        public Magpie(LandShape land, Lands lands, Folk folk, Owl owl, int seed = 183)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.owl = owl;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // mpWant(): by day, not in rain or storm
        bool Want() => (Eve != null ? Eve() : 0) < .3 && !((RainK != null ? RainK() : 0) > .3) && !((StormK != null ? StormK() : 0) > .2);

        // freeGround58(c)
        bool Free(int c) => land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0
                            && land.Rock[c] == 0 && !lands.Hidden(c);

        bool FreeAt(double x, double z) => Free(Guide.CellAt(land, x, z));

        // mpChat(n): near the view, n notes (each a draw of Math.random)
        void Chatter(int n)
        {
            if (!(TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14 && CamDist() < 40)) return;
            for (int q = 0; q < n; q++) this.Beep(1650 + Rand() * 250, .035, .004, "square", 1350, q * .075);
        }

        static double Sm(double k) { k = Math.Max(0, Math.Min(1, k)); return k * k * (3 - 2 * k); }

        // mpStart(): open ground near the view, the coin beside it
        bool Start()
        {
            const int R = 6;
            double tx = CamX(), tz = CamZ(), dx = CamPX() - tx, dz = CamPZ() - tz, dd = TerraMath.JsHypot(dx, dz);
            if (dd == 0) dd = 1;
            double px = tx + dx / dd * 2, pz = tz + dz / dd * 2;
            var L = new List<KeyValuePair<double, int>>();
            for (int j = (int)Math.Floor(pz) - R; j <= (int)Math.Floor(pz) + R; j++)
                for (int i = (int)Math.Floor(px) - R; i <= (int)Math.Floor(px) + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Free(c) || folk.Mark[c] != 0 || folk.Reserved.Contains(c) || folk.People.Exists(f => TerraMath.JsHypot(f.X - i - .5, f.Z - j - .5) < 1.2)) continue;
                    int open = 0;
                    foreach (var s in SIDES) if (land.Inb(i + s[0], j + s[1]) && Free(land.Idx(i + s[0], j + s[1]))) open++;
                    if (open < 3) continue;
                    L.Add(new KeyValuePair<double, int>(TerraMath.JsHypot(i + .5 - px, j + .5 - pz), c));
                }
            if (L.Count == 0) return false;
            L = L.OrderBy(e => e.Key).ToList();   // a stable sort, as the page's
            int cc = L[(int)Math.Floor(Rand() * Math.Min(5, L.Count))].Value, ci = cc % land.W, cj = cc / land.W;
            double cx = ci + .5, cz = cj + .5;
            for (int k = 0; k < 10; k++)
            {
                double b = Rand() * 6.28, r = .6 + Rand() * .5, x = ci + .5 + Math.Sin(b) * r, z = cj + .5 + Math.Cos(b) * r;
                if (FreeAt(x, z)) { cx = x; cz = z; break; }
            }
            double a = Rand() * 6.28, gx = ci + .5 + (Rand() - .5) * .3, gz = cj + .5 + (Rand() - .5) * .3;
            On = true; St = "in"; U = 0; X = gx; Z = gz; Tx = gx; Tz = gz; Cx = cx; Cz = cz;
            Sx = gx + Math.Sin(a) * 4; Sz = gz + Math.Cos(a) * 4; Sy = land.Underfoot(gx, gz) + 1.6; A = a + Math.PI;
            Hops = 3 + (int)Math.Floor(Rand() * 3); Hw = .6; Chat = 1 + Rand() * 2; Coin = 1; Tree = -1;
            Visits++;
            return true;
        }

        void Gone() { On = false; St = "off"; Shown = Fly = Spark = false; }

        // updateMagpie120(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                Shown = Fly = Spark = false;
                if (!Want() || CamDist() > 45 || (Cool -= dt) > 0) return;
                Cool = 120 + Rand() * 80;
                if (!Start()) Cool = 25;
                return;
            }
            U += dt;
            double u = U, x = X, z = Z, y = 0, pitch = 0, yaw = A; bool fly = false;
            if (Coin == 1 && !FreeAt(Cx, Cz) && St != "in") Coin = 0;
            if (St == "in")
            {
                double k = Sm(u / 1.8), gy = land.Underfoot(Tx, Tz) + .091;
                x = Sx + (Tx - Sx) * k; z = Sz + (Tz - Sz) * k; y = Sy + (gy - Sy) * k + Math.Sin(Math.PI * k) * .15;
                yaw = Math.Atan2(Tx - Sx, Tz - Sz); fly = k < .97;
                if (u > 1.8) { St = "ground"; U = 0; A = yaw; Hx = Tx; Hz = Tz; Chatter(5); }
            }
            else if (St == "ground" || St == "hop")
            {
                if (St == "ground")
                {
                    y = land.Underfoot(x, z) + .091; Hw -= dt;
                    bool peck = Hw > .15 && Hw < .35 && Hops % 2 == 0;
                    pitch = peck ? .6 : Math.Sin(t * 3) * .04;
                    if ((Chat -= dt) <= 0) { Chat = 2.5 + Rand() * 3; Chatter(4 + (int)Math.Floor(Rand() * 4)); }
                    if (Hw <= 0)
                    {
                        double nx = 0, nz = 0;
                        if (Hops > 0 || Coin != 1)
                        {
                            bool ok = false;
                            for (int k = 0; k < 8 && !ok; k++)
                            {
                                double b = A + (Rand() - .5) * 2.6, r = .22 + Rand() * .15;
                                nx = x + Math.Sin(b) * r; nz = z + Math.Cos(b) * r; ok = FreeAt(nx, nz);
                            }
                            if (!ok) { nx = x; nz = z; }
                            Hops--;
                        }
                        else
                        {
                            double dx = Cx - x, dz = Cz - z, d = TerraMath.JsHypot(dx, dz);
                            if (d < .09) { St = "pick"; U = 0; double at = Math.Atan2(dx, dz); if (at != 0) A = at; }
                            else { double r = Math.Min(.32, d - .06); nx = x + dx / d * r; nz = z + dz / d * r; }
                        }
                        if (St == "ground")
                        {
                            if (Hops < -8 && Coin != 1) { St = "pick"; U = 0; }
                            else
                            {
                                Hx = x; Hz = z; Tx = nx; Tz = nz;
                                if (TerraMath.JsHypot(nx - x, nz - z) > .01) A = Math.Atan2(nx - x, nz - z);
                                St = "hop"; U = 0;
                            }
                        }
                    }
                }
                else
                {
                    double k = Math.Min(1, u / .3);
                    x = Hx + (Tx - Hx) * k; z = Hz + (Tz - Hz) * k; y = land.Underfoot(x, z) + .091 + Math.Sin(Math.PI * k) * .06; pitch = -.15 * Math.Sin(Math.PI * k);
                    if (u >= .3) { St = "ground"; U = 0; Hw = .3 + Rand() * .6; }
                }
                yaw = A;
            }
            else if (St == "pick")
            {
                y = land.Underfoot(x, z) + .091; pitch = u < .6 ? .7 * Math.Sin(Math.PI * Math.Min(1, u / .6)) : 0;
                if (u > .35 && Coin == 1) { Coin = 2; Picks++; }
                if (u > .7 && !Said && TerraMath.JsHypot(x - CamX(), z - CamZ()) < 14 && Coin == 2)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SHINY_T, 3.2f);
                }
                if (u > .7 && u - dt <= .7) Chatter(6);
                if (u > 1.4)
                {
                    int best = -1; double bd = 1e9; int ci = (int)Math.Floor(x), cj = (int)Math.Floor(z);
                    for (int j = cj - 7; j <= cj + 7; j++)
                        for (int i = ci - 7; i <= ci + 7; i++)
                        {
                            if (!land.Inb(i, j)) continue;
                            int c = land.Idx(i, j);
                            if (land.Obj[c] != Flora.T_TREE || lands.Hidden(c) || folk.Mark[c] != 0 || folk.Reserved.Contains(c)) continue;
                            double d = TerraMath.JsHypot(i + .5 - x, j + .5 - z);
                            if (d < bd && d > 1.2) { bd = d; best = c; }
                        }
                    Sx = x; Sy = y; Sz = z; U = 0;
                    if (best >= 0) { var p = owl.TreeTop(best); Tree = best; Tx = p[0]; Ty = p[1] + owl.Upon(best, .06); Tz = p[2]; St = "out"; }
                    else { St = "away"; A = Rand() * 6.28; }
                }
            }
            else if (St == "out")
            {
                double k = Sm(u / 2.2);
                x = Sx + (Tx - Sx) * k; z = Sz + (Tz - Sz) * k; y = Sy + (Ty - Sy) * k + Math.Sin(Math.PI * k) * .3;
                yaw = Math.Atan2(Tx - Sx, Tz - Sz); fly = k < .97;
                if (land.Obj[Tree] != Flora.T_TREE) { St = "away"; U = 0; Sx = x; Sy = y; Sz = z; A = yaw; }
                else if (u > 2.2) { St = "perch"; U = 0; A = yaw; }
            }
            else if (St == "perch")
            {
                x = Tx; z = Tz; y = Ty; A += Math.Sin(t * .7) * dt * .4; yaw = A; pitch = Math.Sin(t * 2.5) * .05;
                if (u > .3 && u - dt <= .3) Chatter(5);
                if (u > 5 || land.Obj[Tree] != Flora.T_TREE) { St = "away"; U = 0; Sx = x; Sy = y; Sz = z; }
            }
            else
            {
                double k = Sm(u / 3);
                if (u < dt * 1.5) A += (Rand() - .5) * 1.5;
                x = Sx + Math.Sin(A) * 8 * k; z = Sz + Math.Cos(A) * 8 * k; y = Sy + 3 * k; yaw = A; fly = true;
                if (u > 3) { Gone(); return; }
            }
            X = x; Y = y; Z = z;
            Shown = true; Fly = fly; Pitch = fly ? -.1 : pitch; Yaw = yaw;
            Wing = fly ? .3 + .7 * Math.Abs(Math.Sin(t * 16)) : 0;
            CoinY = Coin == 1 ? land.Underfoot(Cx, Cz) + .006 : 0;
            double tw = Coin == 1 ? Math.Max(0, Math.Sin(t * 3.1) * Math.Sin(t * 1.7 + 1)) : 0;
            Spark = tw > .15 && !ReducedMotion;
            if (Spark) { SparkY = land.Underfoot(Cx, Cz) + .05; SparkS = .4 + 1.1 * tw; SparkRz = t * .8; }
        }
    }
}
