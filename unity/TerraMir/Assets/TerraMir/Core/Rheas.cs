// A rhea father with chicks on a meadow of the Far land (step U259), the prototype's updateRha390, looks and sound only: shown like
// the bustards (U258): the Far land open, eve under .75, no rain or storm over .3, the camera within 38, the place within 14 of the
// view; they grow in and fade over a second. The place (sought every 3 s while there is none, or the view is 14 away and they have
// faded): a meadow cell within 12 of the view with 14 or more of the 5 × 5 round it meadow at its height, 3.5 or more from the
// bustards' place, on the screen if it can. The male walks (.18 a second) to points within 2.2 of it along straight lines of such
// cells and grazes 2 to 4 s; every 20 to 30 s (the first after 8) he takes fright: looks up .6 s, then runs up to 3 zig-zag legs of
// 1 to 1.6 (first toward the place when 1.1 or more from it, turning ± .8 each, within 2.4 of it) at 1.1 a second, legs swinging,
// calls, and stands looking 1.5 s. 8 striped chicks keep places .35 to .85 behind him (± .45 to the side, changed every 3 to 5 s),
// moving up to .32 a second (1.5 while he runs) and only onto such cells; they peck when slow and peep while running. The chronicle
// and a message on the first run near the view. Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Rheas : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U635
        public const string CHRON = "rha390";       // «По лугу Дальней земли пробежал нанду с птенцами»
        public const string SEEN_T = "Нанду с выводком бежит зигзагами по лугу";
        public const int N = 8;                     // RHA_N
        public const int GRAZE = 0, WALK = 1, ALERT = 2, RUN = 3, LOOK = 4;
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Male { public double X, Z, Ry, T, Dur, Fx, Fz, Tx, Tz, Next, Ph; public int St, Said; public readonly List<double[]> Legs = new List<double[]>(); }
        public sealed class Chick { public int N; public double Lat, Back, J, X, Z, Ry, Ph, Sp; }

        // RHA
        public double K, Chk, MaxLag;
        public bool Has; public double Cx, Cz; public int Ch;   // RHA.C
        public int Sites, Runs, Bad, Tones;
        public bool Said;
        public string Why = "";
        public Male M;
        public readonly List<Chick> C = new List<Chick>();
        // drawn while Shown: the male at MaleAt [x, y, z (warped), turn about y, pitch about x (YXZ), size], his legs on him at
        // (∓ .05, .24, 0) turned about x by Swing and -Swing; chick n at ChickAt[n], the same as the male
        public bool Shown;
        public double Swing;
        public readonly double[] MaleAt = new double[6];
        public readonly double[][] ChickAt = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Bustards drf;

        public Rheas(LandShape land, Lands lands, Bustards bustards, int seed = 390)
        {
            this.land = land; this.lands = lands; drf = bustards;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) ChickAt[k] = new double[6];
        }

        bool Cell(double x, double z, int h) => drf.Cell((int)Math.Floor(x), (int)Math.Floor(z), h);

        // rhaOk()
        bool Ok() => lands.LandOpen(5) && (Eve != null ? Eve() : 0) < .75 && !((WetK != null ? WetK() : 0) > .3) && CamDist() < 38;

        // rhaSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            if (!drf.Search(CamX(), CamZ(), Project, 14, 390, drf.Has, drf.Cx, drf.Cz, out double bx, out double bz, out int bh)) { Why = "nomeadow"; return false; }
            if (!Has || TerraMath.JsHypot(bx - Cx, bz - Cz) > .01)
            {
                Has = true; Cx = bx; Cz = bz; Ch = bh; K = 0; Sites++;
                M = new Male { X = bx, Z = bz, Ry = Rand() * 6.283, St = GRAZE, T = 0, Dur = 2, Next = 8 };
                C.Clear();
                for (int n = 0; n < N; n++)
                {
                    var q = new Chick { N = n, Lat = (Rand() - .5) * .9 };
                    q.Back = .35 + Rand() * .5; q.J = Rand() * 4; q.X = bx; q.Z = bz; q.Ry = M.Ry; q.Ph = Rand() * 6.283; q.Sp = 0;
                    double a = Rand() * 6.283, r = .2 + Rand() * .5, x = bx + Math.Sin(a) * r, z = bz + Math.Cos(a) * r;
                    if (Cell(x, z, bh)) { q.X = x; q.Z = z; }
                    C.Add(q);
                }
            }
            return true;
        }

        // rhaPick(x0, z0, R)
        bool Pick(double x0, double z0, double rr, out double px, out double pz)
        {
            for (int k = 0; k < 14; k++)
            {
                double a = Rand() * 6.283, r = Rand() * rr, x = Cx + Math.Sin(a) * r, z = Cz + Math.Cos(a) * r;
                if (Cell(x, z, Ch) && drf.Line(x0, z0, x, z, Ch)) { px = x; pz = z; return true; }
            }
            px = pz = 0; return false;
        }

        // rhaRun(): he takes fright now
        public bool Run()
        {
            var q = M;
            if (q == null || !Has) return false;
            q.Legs.Clear();
            double x = q.X, z = q.Z, a = TerraMath.JsHypot(Cx - x, Cz - z) > 1.1 ? Math.Atan2(Cx - x, Cz - z) : q.Ry + (Rand() < .5 ? 1 : -1) * 1.2;
            for (int l = 0; l < 3; l++)
            {
                bool ok = false; double ox = 0, oz = 0, oa = 0;
                for (int k = 0; k < 16 && !ok; k++)
                {
                    double aa = a + (l % 2 != 0 ? .8 : -.8) * (k % 2 != 0 ? -1 : 1) + (Rand() - .5) * (k < 8 ? .6 : 2), r = 1 + Rand() * .6, nx = x + Math.Sin(aa) * r, nz = z + Math.Cos(aa) * r;
                    if (TerraMath.JsHypot(nx - Cx, nz - Cz) <= 2.4 && Cell(nx, nz, Ch) && drf.Line(x, z, nx, nz, Ch)) { ok = true; ox = nx; oz = nz; oa = aa; }
                }
                if (!ok) break;
                q.Legs.Add(new[] { ox, oz }); x = ox; z = oz; a = oa;
            }
            if (q.Legs.Count == 0) return false;
            q.St = ALERT; q.T = 0; q.Dur = .6; Runs++;
            return true;
        }

        // rhaLeg(q)
        void Leg(Male q)
        {
            var p = q.Legs[0]; q.Legs.RemoveAt(0);
            q.T = 0; q.Fx = q.X; q.Fz = q.Z; q.Tx = p[0]; q.Tz = p[1]; q.Dur = Math.Max(.3, TerraMath.JsHypot(p[0] - q.X, p[1] - q.Z) / 1.1); q.Ry = Math.Atan2(p[0] - q.X, p[1] - q.Z);
        }

        // rhaNext(q)
        void Next(Male q)
        {
            if (q.St == ALERT) { q.St = RUN; Leg(q); return; }
            if (q.St == RUN) { if (q.Legs.Count > 0) { Leg(q); return; } q.St = LOOK; q.T = 0; q.Dur = 1.5; return; }
            if (q.St == WALK || q.St == LOOK) { q.St = GRAZE; q.T = 0; q.Dur = 2 + Rand() * 2; return; }
            if (!Pick(q.X, q.Z, 2.2, out double px, out double pz)) { q.St = GRAZE; q.T = 0; q.Dur = 1.5; return; }
            q.St = WALK; q.T = 0; q.Fx = q.X; q.Fz = q.Z; q.Tx = px; q.Tz = pz; q.Dur = Math.Max(.5, TerraMath.JsHypot(px - q.X, pz - q.Z) / .18); q.Ry = Math.Atan2(px - q.X, pz - q.Z);
        }

        // updateRha390(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt), cx = CamX(), cz = CamZ();
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok())
                {
                    bool far = !Has || TerraMath.JsHypot(cx - Cx, cz - Cz) > 14;
                    if (far && K < .01) Site();
                }
            }
            bool show = Ok() && Has && TerraMath.JsHypot(cx - Cx, cz - Cz) < 14 && Cell(Cx, Cz, Ch);
            K = !Has ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0)) { Shown = false; return; }
            double m = ReducedMotion ? 0 : 1;
            bool near = CamDist() < 30 && TerraMath.JsHypot(cx - Cx, cz - Cz) < 12;
            int h = Ch;
            var q = M;
            q.T += d;
            if ((q.St == GRAZE || q.St == WALK) && (q.Next -= d) <= 0) { q.Next = 20 + Rand() * 10; Run(); }
            double pitch = 0, bob = 0, sw = 0;
            if (q.St == WALK || q.St == RUN)
            {
                double k = Math.Min(1, q.T / q.Dur);
                q.X = q.Fx + (q.Tx - q.Fx) * k; q.Z = q.Fz + (q.Tz - q.Fz) * k;
                bool fast = q.St == RUN;
                q.Ph += d * (fast ? 13 : 6);
                sw = (fast ? .75 : .35) * Math.Sin(q.Ph) * m; bob = Math.Abs(Math.Sin(q.Ph)) * (fast ? .03 : .01) * m; pitch = fast ? .18 : .04 * Math.Sin(q.Ph) * m;
            }
            else if (q.St == GRAZE) pitch = .35 + .2 * Math.Max(0, Math.Sin(q.T * 2.6)) * m;
            else pitch = -.12;
            if (q.St == RUN && near && q.Said < Runs)
            {
                q.Said = Runs; Tones += 2; this.Beep(115, .35, .012, "sine", 85); this.Beep(95, .4, .01, "sine", 70, .45);
                if (!Said)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.4f);
                }
            }
            if (q.T >= q.Dur) Next(q);
            if (!Cell(q.X, q.Z, h)) Bad++;
            MaleAt[0] = q.X + TerraMath.Wdx(q.X, q.Z); MaleAt[1] = land.StandY(q.X, q.Z) + bob; MaleAt[2] = q.Z + TerraMath.Wdz(q.X, q.Z); MaleAt[3] = q.Ry; MaleAt[4] = pitch * .4; MaleAt[5] = 1.4 * K;
            Swing = sw;
            // the chicks
            bool run = q.St == RUN;
            double ca = Math.Sin(q.Ry), cb = Math.Cos(q.Ry), lag = 0;
            foreach (var c in C)
            {
                if ((c.J -= d) <= 0) { c.J = 3 + Rand() * 2; c.Lat = (Rand() - .5) * .9; c.Back = .35 + Rand() * .5; }
                double tx = q.X - ca * c.Back + cb * c.Lat, tz = q.Z - cb * c.Back - ca * c.Lat, dx = tx - c.X, dz = tz - c.Z, dl = TerraMath.JsHypot(dx, dz), v = Math.Min(dl, (run ? 1.5 : .32) * d);
                if (dl > .04)
                {
                    double nx = c.X + dx / dl * v, nz = c.Z + dz / dl * v;
                    if (Cell(nx, nz, h)) { c.X = nx; c.Z = nz; }
                    c.Ry += ((Math.Atan2(dx, dz) - c.Ry + 9.425) % 6.283 - 3.1416) * Math.Min(1, d * 6);
                }
                c.Sp = v / Math.Max(d, 1e-6); lag = Math.Max(lag, TerraMath.JsHypot(c.X - q.X, c.Z - q.Z));
                if (!Cell(c.X, c.Z, h)) Bad++;
                bool slow = c.Sp < .1;
                double cp = slow ? .3 + .3 * Math.Max(0, Math.Sin(t * 3.4 + c.Ph)) * m : .05, cbob = slow ? 0 : Math.Abs(Math.Sin(t * 16 + c.Ph)) * .012 * m;
                if (run && near && Rand() < d * .6) { this.Beep(2500 + Rand() * 500, .06, .004, "sine", 2100); Tones++; }
                var o = ChickAt[c.N];
                o[0] = c.X + TerraMath.Wdx(c.X, c.Z); o[1] = land.StandY(c.X, c.Z) + cbob; o[2] = c.Z + TerraMath.Wdz(c.X, c.Z); o[3] = c.Ry; o[4] = cp; o[5] = 1.1 * K;
            }
            MaxLag = Math.Max(MaxLag, lag);
            Shown = true;
        }
    }
}
