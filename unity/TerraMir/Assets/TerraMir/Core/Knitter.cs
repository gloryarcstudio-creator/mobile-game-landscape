// Knitting by the house while the cat plays with the ball of yarn (step U592), the prototype's updateKnit171 (VZ, vzStart, vzBat, ctYarn): by day
// (eve under .55), dry (rain under .15), the camera within 40. The house: the nearest to the view, within 10, whose own cat is at home; the seat: a
// free cell right before it, best with most of the cat's ground around. The nearest resident with a way there comes: go → sit .6 s (on a stool,
// facing away from the house) → knit (the needles go, the scarf grows; after 3–5 s the cat comes: it creeps up to the ball, crouches, bats it
// away, runs after it, two or three times, sits down 2.5 s; the ball is wound back; the cat leaves and the knitting goes on 4 s) → up .6 s → off.
// Cats asks Play for the cat's pose while it plays. The first game near the view goes in the chronicle, with a message. The sounds are not
// ported. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Knitter : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "sit", "knit", "up" }, PLAY = { "", "go", "eye", "bat", "chase", "sit", "watch" };
        protected override string Hook => "knit171";
        public string Game = "";                       // the cat's game, "": it does not play
        public double Bx, Bz, Vx, Vz, Turned, Ax = 1, Az, Scarf, Sc, Cu, CatAt, After; public int Bats, MaxB;   // the ball, its speed, how far it has rolled about its axis; the scarf; the props' size; the cat's clock
        public bool Wind;                              // the ball is wound back
        double hx, hz, eye, gx, gy, gz; bool hit, enough; Building house; Cat cat; readonly Cats cats;
        public readonly Part Stool, Needles, Knit, Ball, Thread;

        public Knitter(LandShape land, Lands lands, Construction sites, Folk folk, Cats cats, int seed = 171) : base(land, lands, sites, folk, seed)
        {
            this.cats = cats; Cool = 70; Stool = NewPart("rs_vz_stool", 1, true); Needles = NewPart("rs_vz_knit", 1, false); Knit = NewPart("rs_vz_scarf", 1, true); Ball = NewPart("rs_vz_ball", 1, true); Thread = NewPart("rs_vz_thread", 1, false);
        }

        public bool Ok() => EveNow < .55 && !(Wet > .15) && CamDist() < 40;   // vzOk
        bool Clear(int c, Building b) => cats.Land(c, b) && land.Obj[c] == 0 && !sites.WaterAt(c);   // vzCell

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            double tx = CamX(), tz = CamZ(); double Far(Building b) => Hyp(b.I + 1 - tx, b.J + 1 - tz); var H = new List<Building>();
            foreach (var b in sites.List)
            {
                if (b.T != "house" || !b.Done || b.Ruin || lands.Hidden(land.Idx(b.I, b.J)) || !(Far(b) < 10)) continue;
                int p = H.Count; while (p > 0 && Far(H[p - 1]) > Far(b)) p--; H.Insert(p, b);
            }
            foreach (var b in H)
            {
                var own = cats.List.Find(q => q.B == b && q.Ok && q.Grow > .9 && q.Hunt == null && !q.Yarn); int j = b.J + 2; if (own == null || !land.Inb(b.I, j)) continue;
                var L = new List<double[]>();          // score, cell
                for (int i = b.I - 1; i <= b.I + 2; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j), room = 0; if (!Clear(c, b) || Held(c)) continue;
                    for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) if (land.Inb(i + di, j + dj) && cats.Land(land.Idx(i + di, j + dj), b)) room++;
                    var v = new[] { Math.Abs(i - b.I - .5) * .5 + (Clear(land.Idx(Math.Min(land.W - 1, i + 1), j), b) ? 0 : 2) - room * .6, c }; int p = L.Count; while (p > 0 && L[p - 1][0] > v[0]) p--; L.Insert(p, v);
                }
                foreach (var S in L)
                {
                    int c = (int)S[1], ci = c % land.W, cj = c / land.W; if (!InView(ci + .5, cj + .5)) continue; var men = new List<Folk.Person>();   // the nearest to the cell's corner first
                    foreach (var q in folk.People) { if (!folk.SceneFree(q) || !(Hyp(q.X - ci - .5, q.Z - cj - .5) < 25)) continue; int p = men.Count; while (p > 0 && Hyp(men[p - 1].X - ci, men[p - 1].Z - cj) > Hyp(q.X - ci, q.Z - cj)) p--; men.Insert(p, q); }
                    for (int m = 0; m < men.Count && m < 3; m++)
                    {
                        var way = WayTo(men[m], c); if (way == null) continue;
                        X = ci + .5; Z = cj + .5; Gy = land.StandY(X, Z); house = b; cat = own; Bx = hx = X + .24; Bz = hz = Z + .12; Vx = Vz = Turned = Scarf = Sc = Cu = After = 0; Bats = 0; Game = ""; Wind = enough = false;
                        MaxB = 2 + (Rand() < .5 ? 1 : 0); CatAt = 3 + Rand() * 2; Call(men[m], way, c); return true;
                    }
                }
            }
            return false;
        }
        void Go() { if (cat != null) cat.Yarn = false; Game = ""; }   // the cat is let go
        void Finish()                                  // vzFinish
        {
            Free(.6, 1); if (cat != null) { Go(); cat.Tx = cat.X; cat.Tz = cat.Z; cat.Wait = 2 + Rand() * 3; }
            F = null; cat = null; house = null; St = "off"; Hide();
        }

        bool Room(double a, double far)                // vzRoom: the ball can roll so far that way
        {
            for (double q = .15; q <= far + .01; q += .15) { double x = Bx + Math.Sin(a) * q, z = Bz + Math.Cos(a) * q, d = Hyp(x - X, z - Z); if (!cats.Land(CellAt(x, z), house) || d > 1.6 || d < .2) return false; }
            return true;
        }
        static readonly double[] FAR = { .6, .42, .3 }, SIDE = { 0, .45, -.45, .9, -.9, 1.35, -1.35 };
        void Bat(Cat h)                                // vzBat
        {
            double dx = Bx - h.X, dz = Bz - h.Z, d = Hyp(dx, dz); if (d == 0) d = 1;
            double a0 = Math.Atan2(dx / d, dz / d) + (Rand() - .5) * .6, a = a0, far = .6; bool found = false;
            foreach (double l in FAR) { foreach (double s in SIDE) if (Room(a0 + s, l)) { a = a0 + s; far = l; found = true; break; } if (found) break; }
            double sp = far * 2.2 * (.95 + Rand() * .15); Vx = Math.Sin(a) * sp; Vz = Math.Cos(a) * sp; Bats++; if (NearCam(C) && CamDist() < 36) Beep(900, .04, .004, "triangle", 600);
        }
        double click;                                  // VZ.ck: the needles

        // ctYarn: the cat's frame, called by Cats: lift, pitch, height, tail x, tail y, turn (null: it does not play)
        public double[] Play(Cat h, double dt, double t)
        {
            if (h != cat || Game == "" || house == null) { h.Yarn = false; return null; }
            Cu += dt; double dx = Bx - h.X, dz = Bz - h.Z, d = Hyp(dx, dz); if (d == 0) d = 1;
            if (Game == "go" || Game == "chase")
            {
                if (Game == "chase" && Hyp(Vx, Vz) > .05) { Cats.TurnTo(h, dx, dz, dt * 6); return new[] { 0, 0, 1, .7, Math.Sin(t * 9) * .3, 0 }; }
                double ex = Bx - dx / d * .17 - h.X, ez = Bz - dz / d * .17 - h.Z, e = Hyp(ex, ez), sp = Math.Min(e, (Game == "chase" ? .8 : .55) * dt);
                if (e > .02 && cats.Land(CellAt(h.X + ex / e * sp, h.Z + ez / e * sp), h.B)) { h.X += ex / e * sp; h.Z += ez / e * sp; }
                h.Tx = h.X; h.Tz = h.Z; Cats.TurnTo(h, dx, dz, dt * 7); if (e <= .03 || Cu > 8) { Game = "eye"; Cu = 0; eye = 1 + Rand() * .4; }
                return new[] { Math.Abs(Math.Sin(t * 10 + h.Ph)) * .008, 0, 1, 1.05, Math.Sin(t * 4 + h.Ph) * .15, 0 };
            }
            if (Game == "eye")
            {
                Cats.TurnTo(h, dx, dz, dt * 6); double k = Math.Min(1, Cu / .3), wig = Cu > eye - .5 && !Reduced ? Math.Sin(t * 26) * .12 : 0; if (Cu >= eye) { Game = "bat"; Cu = 0; hit = false; }
                return new[] { -.012 * k, .08 * k, 1 - .2 * k, .25, Math.Sin(t * 14) * .35 * k, wig };
            }
            if (Game == "bat")
            {
                double k = Math.Min(1, Cu / .35), fw = Math.Min(.1, d * .6) * dt / .35, x = h.X + Math.Sin(h.Rot) * fw, z = h.Z + Math.Cos(h.Rot) * fw; if (cats.Land(CellAt(x, z), h.B)) { h.X = x; h.Z = z; }
                h.Tx = h.X; h.Tz = h.Z; if (!hit && Cu >= .15) { hit = true; Bat(h); }
                if (Cu >= .35)
                {
                    Game = Bats >= MaxB ? "sit" : "chase"; Cu = 0;
                    if (Game == "sit" && NearCam(C) && CamDist() < 36) { Beep(620, .08, .004, "triangle", 820); Beep(820, .22, .004, "triangle", 560, .08); }
                }
                return new[] { Math.Sin(Math.PI * k) * .07, -.25 * Math.Sin(Math.PI * k), 1, 1.1, 0, 0 };
            }
            if (Game == "sit") { Cats.TurnTo(h, dx, dz, dt * 4); if (Cu >= 2.5 && St == "knit") enough = true; return new[] { -.01, -.08, .9, -.35, .7 + Math.Sin(t * 2.2) * .5, 0 }; }
            Cats.TurnTo(h, dx, dz, dt * 5); return new[] { 0, -.05, 1, .2, Math.Sin(t * 3) * .4, 0 };   // watches the ball wound back
        }

        public override void Update(double dt, double t)
        {
            if (St == "off") { if ((Cool -= dt) <= 0) Cool = Start(false) ? 180 + Rand() * 120 : 25; return; }
            var f = F; if (St == "go" ? Lost(dt) || !Ok() : Gone || f.State != "idle") { Finish(); return; }
            if (!sites.List.Contains(house)) { Finish(); return; }
            if (St == "go") { if (!Arr) return; St = "sit"; U = 0; }
            Folk.Drawn(f, out gx, out gy, out gz); U += dt; f.X += (X - f.X) * .3; f.Z += (Z - f.Z) * .3; f.Rot = 0; var h = cat;
            if (St == "sit") { Sc = Math.Min(1, U / .6); f.SitY = .09 * Sc; if (U >= .6) { St = "knit"; U = 0; } }
            else if (St == "knit")
            {
                f.SitY = .09; Scarf = Math.Min(.16, Scarf + dt * .004); if ((click -= dt) <= 0) { click = .32; if (NearCam(C) && CamDist() < 36) Beep(3400, .012, .0015, "square", 3000); }
                if (h != null && Game == "" && Bats == 0 && U >= CatAt) { if (h.Ok && h.B == house && h.Hunt == null) { h.Yarn = true; Game = "go"; Cu = 0; } else { cat = null; After = 10; } }
                if (h != null && Game != "")
                {
                    if (enough && Game == "sit") { Game = "watch"; Wind = true; }
                    if (!Said && Bats >= 1 && NearCam(C) && CamDist() < 36) { Said = true; Tell("knit1", "Кошка гоняет клубок, пока житель вяжет шарф у дома"); }   // «У дома впервые вязали шарф, а кошка играла с клубком»
                }
                if (Wind)
                {
                    double ex = hx - Bx, ez = hz - Bz, e = Hyp(ex, ez), s = Math.Min(e, .45 * dt);
                    if (e > .005) { Bx += ex / e * s; Bz += ez / e * s; Ax = ez / e; Az = -ex / e; Turned -= s / .036; }
                    else { Wind = false; if (h != null) { Go(); h.Wait = 2 + Rand() * 3; } cat = null; After = 4; }
                }
                if (cat == null && !Wind && U >= CatAt && (After -= dt) <= 0 && U > CatAt + .1) { St = "up"; U = 0; }
                if (U > 60 && h != null && Game != "") { Go(); cat = null; Wind = false; After = 1; }
            }
            else { f.SitY = .09 * Math.Max(0, 1 - U / .4); Sc = Math.Max(0, 1 - U / .6); if (U >= .6) { Finish(); Cool = 180 + Rand() * 120; return; } }
            double v = Hyp(Vx, Vz);
            if (v > .001)                              // the ball rolls and slows down
            {
                double x = Bx + Vx * dt, z = Bz + Vz * dt; if (cats.Land(CellAt(x, z), house) && Hyp(x - X, z - Z) < 1.6) { Bx = x; Bz = z; Ax = Vz / v; Az = -Vx / v; Turned += v * dt / .036; } else { Vx *= -.3; Vz *= -.3; }
                double k = Math.Max(0, 1 - 2.2 * dt); Vx *= k; Vz *= k; if (v < .04) Vx = Vz = 0;
            }
            double sc = Math.Max(.01, Sc), tick = St == "knit" && !Reduced ? Math.Sin(U * 9.8) : 0; Hide();
            Stool.Add(M4.Mul(M4.T(X + TerraMath.Wdx(X, Z), Gy, Z + TerraMath.Wdz(X, Z)), M4.S(sc, sc, sc)));
            Needles.Add(M4.Xyz(gx, gy + .215, gz + .105, -.35, 0, tick * .12, sc));
            Knit.Add(M4.Mul(M4.T(gx, gy + .212, gz + .1), M4.RZ(tick * .04), M4.S(sc, Math.Max(.01, (.02 + Scarf) * sc), sc)));
            var b = new[] { Bx + TerraMath.Wdx(Bx, Bz), land.StandY(Bx, Bz) + .036 * sc, Bz + TerraMath.Wdz(Bx, Bz) }; var a = new[] { gx + .03, gy + .2, gz + .11 };
            Ball.Add(M4.Mul(M4.T(b[0], b[1], b[2]), M4.Roll(Ax, Az, Turned), M4.S(sc, sc, sc)));
            double far = Hyp(Hyp(b[0] - a[0], b[1] - a[1]), b[2] - a[2]); if (far > .03 && Sc > .5) Thread.Add(M4.Mul(M4.Look(a, b), M4.S(1, 1, far)));
        }
    }
}
