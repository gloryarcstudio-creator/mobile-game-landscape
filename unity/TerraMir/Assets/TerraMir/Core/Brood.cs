// The brood hen with her chicks (step U441), the prototype's updateBrood153, in early summer (the page's spring past .45 or
// summer before .45; the Unity world is always summer, so summer before .45), by day (eve under .62). Every 2 s it checks:
// out of season it goes; else, when it is off, its farm is gone, under the clouds or 16 or more from the view, it moves to
// the finished farm nearest the view within 16 (a hen spot there, Core/Hens). The hen walks between hen spots within 1.6
// (.28 a second) and pecks; each of the seven chicks keeps a place behind her (an angle and a distance, drawn again every
// 2 to 6 s), runs there with quick hops and pecks. She sits (clucking near the view) in the rain, when a resident comes
// within 1.3 and she has not sat for 12 s, or when her rest clock runs out (25 to 50 s): lower and fluffed, the chicks run
// under her and shrink away, the first two at her sides with their heads out; after 5 s (9 while the resident stays, or
// when the rain stops) they come out again. The hawk's alarm (v174, not ported) never sits her. A soft peep now and then
// near the view; the first time near a close view the chronicle notes it, with a message. Looks and sound only: not saved.
// Positions are on the grid; the drawing adds the ground's warp. Drawn: the hen and the chicks at their three.js matrices.
using System;

namespace TerraMir.Core
{
    public sealed class Chick
    {
        public double X, Z, Rot, A, R, Re, Ph, Hid;
        public int Peek;                           // the two at her sides while she sits: 1, -1; the rest 0
    }

    public sealed class Brood
    {
        public const string CHRON = "brood1";      // «У фермы наседка вывела цыплят»
        public const string SEEN_T = "У фермы наседка водит цыплят";
        public const int N = 7;                    // NH_N
        public enum Doing { Walk, Sit }
        public Func<double> Rand;                  // Math.random
        public Func<double> Eve;                   // eve
        public Func<double> Phase;                 // seasonPos() % 1 in summer (summerPhase325)
        public Func<bool> Rain;                    // rain or storm over .25
        public Func<Building, bool> Alarm;         // HK.alarm at that farm (the hawk of v174: not ported, null)
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;   // tone(f, dur, vol, type, end f, delay)

        // NH
        public bool On, Force;
        public Building B;
        public double X, Z, Tx, Tz, Rot, U, Wait, Sit, Chk, Cool = 10, Rest = 30;
        public Doing St = Doing.Walk;
        public int Sits;
        public string Why = "";
        public readonly Chick[] Chicks = new Chick[N];   // nhCh
        // drawn while On: the hen (dummy: Euler XYZ (peck, turn, 0), fluffed while she sits) and NC chicks, as three.js matrices
        public int NC;
        public readonly double[] HenM = new double[16];
        public readonly double[][] ChickM = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Hens hens; readonly Folk folk; Berths room, own;

        public Brood(LandShape land, Lands lands, Construction sites, Hens hens, Folk folk, int seed = 153)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.hens = hens; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { Chicks[k] = new Chick { Ph = k * 1.7, Peek = k < 2 ? (k != 0 ? -1 : 1) : 0 }; ChickM[k] = new double[16]; }
        }

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);
        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), Math.Floor((double)c / land.W) + .5 - CamZ()) < 12 && CamDist() < 40;
        bool Alarmed() => Alarm != null && Alarm(B);

        // nhWant()
        public bool Want() => (Phase != null ? Phase() : 0) < .45 && (Eve != null ? Eve() : 0) < .62;

        // henSpot(b), drawn from this scene's generator
        bool Spot(Building b, out double x, out double z)
        {
            if (land.ArtRevision >= 455) return hens.Spot(b, Rand, out x, out z); int tries = land.Tries(10); for (int n = 0; n < tries; n++)
            {
                double px = b.I - 1 + Rand() * 4, pz = b.J - 1 + Rand() * 4;
                int i = (int)Math.Floor(px), j = (int)Math.Floor(pz);
                if (!land.Inb(i, j) || !hens.Land(land.Idx(i, j), b)) continue; if (n < tries - Kerbs.LAST && land.Planted(land.Idx(i, j))) continue;
                x = TerraMath.Clamp(px, i + .15, i + .85); z = TerraMath.Clamp(pz, j + .15, j + .85);
                return true;
            }
            x = z = 0;
            return false;
        }

        // nhSlot(c)
        void Slot(Chick c) { c.A = Math.PI + (Rand() - .5) * 2.6; c.R = .16 + Rand() * .26; c.Re = 2 + Rand() * 4; }

        // nhFarm(): the finished farm nearest the view within 16 (the first of equals)
        Building Farm()
        {
            Building best = null; double bd = 0;
            foreach (var b in sites.List)
            {
                if (b.T != "farm" || !b.Done || lands.Hidden(land.Idx(b.I, b.J))) continue;
                double d = TerraMath.JsHypot(b.I + 1 - CamX(), b.J + 1 - CamZ());
                if (d < 16 && (best == null || d < bd)) { best = b; bd = d; }
            }
            return best;
        }

        // nhPlace(b)
        bool Place(Building b)
        {
            if (!Spot(b, out double px, out double pz)) return false;
            On = true; B = b; X = Tx = px; Z = Tz = pz; Rot = Rand() * 6.28; St = Doing.Walk; Wait = 1; Sit = 0; U = 0;
            foreach (var c in Chicks)
            {
                Slot(c); c.X = X + Math.Sin(Rot + c.A) * c.R * .5; c.Z = Z + Math.Cos(Rot + c.A) * c.R * .5; c.Rot = Rot; c.Hid = 0;
            }
            return true;
        }

        // nhOff()
        void Off() { On = false; NC = 0; }

        // the new world's reset: off, not forced, checked at the next frame
        public void Reset() { On = false; B = null; Force = false; Chk = 0; NC = 0; }

        // broodNow(): forced to the nearest farm whatever the season; "1" when it is there, else why not
        public string Now()
        {
            Force = true; Chk = 2;
            var b = Farm();
            if (b == null) { Why = "nofarm"; return Why; }
            if (!Place(b)) { Why = "nospot"; return Why; }
            Why = ""; return "1";
        }

        // broodSit(): she sits at the next frame
        public bool SitNow() { if (!On) return false; Rest = 0; Cool = 0; return true; }

        static void Turn(ref double rot, double dx, double dz, double k)
        {
            double da = Math.Atan2(dx, dz) - rot;
            while (da > Math.PI) da -= 2 * Math.PI;
            while (da < -Math.PI) da += 2 * Math.PI;
            rot += da * Math.Min(1, k);
        }

        // compose(position, the quaternion of Euler (ex, ey, 0, 'XYZ'), scale)
        static void Compose(double[] e, double px, double py, double pz, double ex, double ey, double sx, double sy, double sz)
        {
            double c1 = Math.Cos(ex / 2), s1 = Math.Sin(ex / 2), c2 = Math.Cos(ey / 2), s2 = Math.Sin(ey / 2);
            double qx = s1 * c2, qy = c1 * s2, qz = s1 * s2, qw = c1 * c2;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            e[0] = (1 - (yy + zz)) * sx; e[1] = (xy + wz) * sx; e[2] = (xz - wy) * sx; e[3] = 0;
            e[4] = (xy - wz) * sy; e[5] = (1 - (xx + zz)) * sy; e[6] = (yz + wx) * sy; e[7] = 0;
            e[8] = (xz + wy) * sz; e[9] = (yz - wx) * sz; e[10] = (1 - (xx + yy)) * sz; e[11] = 0;
            e[12] = px; e[13] = py; e[14] = pz; e[15] = 1;
        }

        // updateBrood153(dt, t)
        public void Update(double dt, double t)
        {
            if ((Chk -= dt) <= 0)
            {
                Chk = 2; bool want = Force || Want();
                if (!want) { if (On) Off(); Why = "season"; }
                else if (!On || !sites.List.Contains(B) || lands.Hidden(land.Idx(B.I, B.J)) || TerraMath.JsHypot(B.I + 1 - CamX(), B.J + 1 - CamZ()) >= 16 && !Force)
                {
                    var b = Farm();
                    if (b == null) { if (On) Off(); Why = "nofarm"; }
                    else if (!Place(b)) { Off(); Why = "nospot"; }
                    else Why = "";
                }
            }
            if (!On) return;
            if (!hens.Land(CellAt(X, Z), B) && !Place(B)) { Off(); return; }
            bool rain = Rain != null && Rain(), near = NearCam(CellAt(X, Z)), fnear = false;
            foreach (var f in folk.People)
                if (Math.Abs(f.X - X) < 1.3 && Math.Abs(f.Z - Z) < 1.3 && TerraMath.JsHypot(f.X - X, f.Z - Z) < 1.3) { fnear = true; break; }
            Cool -= dt; double peck = 0, hop = 0;
            if (St == Doing.Walk)
            {
                Sit = Math.Max(0, Sit - dt * 2); Rest -= dt;
                double dx = Tx - X, dz = Tz - Z, d = TerraMath.JsHypot(dx, dz);
                if (d < .03)
                {
                    if ((Wait -= dt) <= 0)
                    {
                        double px, pz; if (land.ArtRevision >= 455 ? hens.Next(B, Rand, X, Z, out px, out pz) : Spot(B, out px, out pz) && TerraMath.JsHypot(px - X, pz - Z) < 1.6 && hens.Land(CellAt((X + px) / 2, (Z + pz) / 2), B)) { Tx = px; Tz = pz; }
                        Wait = 2 + Rand() * 4;
                    }
                    else peck = Math.Max(0, Math.Sin(t * 4.5)) * Math.Max(0, Math.Sin(t * .8 + 1));
                }
                else
                {
                    double sp = Math.Min(d, .28 * dt); X += dx / d * sp; Z += dz / d * sp; Turn(ref Rot, dx, dz, dt * 5);
                    hop = Math.Abs(Math.Sin(t * 10)) * .015;
                }
                if (rain || fnear && Cool <= 0 || Rest <= 0 || Alarmed())
                {
                    St = Doing.Sit; U = 0; Sits++;
                    if (near) { Tone?.Invoke(430, .09, .01, "square", 330, 0); Tone?.Invoke(400, .09, .008, "square", 300, .16); }
                }
            }
            else
            {
                U += dt; Sit = Math.Min(1, Sit + dt * 2);
                if (U > 5 && !rain && !(fnear && U < 9) && !Alarmed())
                {
                    St = Doing.Walk; Rest = 25 + Rand() * 25; Cool = 12;
                    foreach (var c in Chicks) Slot(c);
                }
            }
            if (near && !ReducedMotion && Rand() < dt * .6 && St == Doing.Walk)
            {
                double f = 2500 + Rand() * 500;   // drawn whether or not a sound is wired
                Tone?.Invoke(f, .05, .003, "sine", 3100, 0);
            }
            if (near && CamDist() < 30 && ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            double s = Sit, hx = X, hz = Z; own ??= new Berths(land, 1, .30, .17); own.At(0, ref hx, ref hz, Rot, true, St == Doing.Walk && TerraMath.JsHypot(Tx - X, Tz - Z) > .03); own.Part(dt);      // step U978: she goes round the others of the farm, her chicks with her
            Compose(HenM, hx + TerraMath.Wdx(hx, hz), land.Tread(hx, hz) + hop - .05 * s, hz + TerraMath.Wdz(hx, hz), peck * .6, Rot, 1 + .22 * s, 1 - .08 * s, 1 + .12 * s);
            int n = 0; bool sitting = St == Doing.Sit; room ??= new Berths(land, N, .12, .085, false, .20);      // step U978: a chick beside the others and beside its mother
            for (int k = 0; k < N; k++)
            {
                var c = Chicks[k];
                double tx, tz;
                if (sitting)
                {
                    if (c.Peek != 0) { double a = Rot + c.Peek * 1.25; tx = hx + Math.Sin(a) * .1; tz = hz + Math.Cos(a) * .1; }
                    else { tx = hx; tz = hz; }
                }
                else
                {
                    if ((c.Re -= dt) <= 0) Slot(c);
                    tx = hx + Math.Sin(Rot + c.A) * c.R; tz = hz + Math.Cos(Rot + c.A) * c.R;
                    for (int q = 1; q < 6 && land.ArtRevision >= 455 && !hens.Land(CellAt(tx, tz), B); q++) { double a = Rot + c.A + q * Math.PI / 3; tx = hx + Math.Sin(a) * c.R; tz = hz + Math.Cos(a) * c.R; }      // to another side of her, not into her
                    if (!hens.Land(CellAt(tx, tz), B)) { tx = hx; tz = hz; }
                }
                double dx = tx - c.X, dz = tz - c.Z, d = TerraMath.JsHypot(dx, dz), cp = 0, ch = 0;
                if (d > .025)
                {
                    double sp = Math.Min(d, (d > .2 || sitting ? 1.1 : .5) * dt); c.X += dx / d * sp; c.Z += dz / d * sp; Turn(ref c.Rot, dx, dz, dt * 10);
                    ch = Math.Abs(Math.Sin(t * 20 + c.Ph)) * .014;
                }
                else if (sitting && c.Peek != 0) Turn(ref c.Rot, c.X - hx, c.Z - hz, dt * 6);
                else if (!sitting) cp = Math.Max(0, Math.Sin(t * 7 + c.Ph)) * Math.Max(0, Math.Sin(t * 1.4 + c.Ph * 2));
                if (sitting && c.Peek == 0 && TerraMath.JsHypot(c.X - hx, c.Z - hz) < .08) c.Hid = Math.Min(1, c.Hid + dt * 5);
                else if (!sitting) c.Hid = Math.Max(0, c.Hid - dt * 3);
                double sc = 1 - c.Hid;
                if (sc < .03) continue;
                double x = c.X, z = c.Z; room.At(k, ref x, ref z, c.Rot, !sitting, d > .025);
                Compose(ChickM[n++], x + TerraMath.Wdx(x, z), land.Tread(x, z) + ch, z + TerraMath.Wdz(x, z), cp * .9, c.Rot, sc, sc, sc);
            }
            room.Part(dt);
            NC = n;
        }
    }
}
