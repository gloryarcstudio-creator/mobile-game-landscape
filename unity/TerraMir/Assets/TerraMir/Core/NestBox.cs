// A nest box and its starlings (step U653), the prototype's updateNestbox164 (NB, nbPick, nbWork; SL, slStart, slBird): by day (eve under .45), not in
// rain over .2, the camera within 44, up to four boxes. A resident takes a box to a grown tree near the view, by a house and with its trunk in
// sight if there is one, holds it to the trunk on the camera's side and nails it on with five knocks, 4.6 s. The boxes stay until the game is closed
// and go with their trees. By day a pair of starlings comes to the box nearest the view (within 9): each pecks on the grass, flies up to the perch,
// sings with quivering wings, slips into the hole, comes out and goes back down, one at a time at the box; after 60–90 s both fly off. On the page the
// box is hung in spring and the starlings leave at midsummer; this valley has summer all the year, so they come in the summer. The first box and the
// first song go in the chronicle, with messages. Looks and sound only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class NestBox : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "hang" }, BIRD = { "gone", "wait", "fly", "ground", "perch", "enter", "inside", "exit", "perch2" };
        const int MOST = 4; const double SIZE = 1.15;  // SL_S
        protected override string Hook => "nbox164";
        protected override double Patience => 70;
        public Func<int, bool> TreeTaken;              // another scene or a bird has the tree (null: none)

        public sealed class Box { public int C; public double Tx, Tz, X, Y, Z, Ry, Hy; }
        public sealed class Bird { public string St = "gone", Then; public double X, Y, Z, Yaw, Pitch, Sc = 1, T, Peck, Hop, At, Sing, Fx, Fy, Fz, Ex, Ey, Ez, U, Dur, Arc; public bool Leaves; }
        public readonly List<Box> Boxes = new List<Box>();
        public readonly Bird[] Birds = { new Bird(), new Bird() };
        public readonly Part Nest, Hammer, Body2, Wings;
        public double E, Life, Away = 15; public int Knock, Songs, Visits, Inside; public Box Home;   // SL.life, SL.cool, SL.songs …; Home: SL.b while the birds are here
        double tx, tz, ry, hy, bx, bz, gx, gz; bool heard;

        public NestBox(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 164) : base(land, lands, sites, folk, seed)
        {
            Cool = 30; Nest = NewPart("rs_nb_box", 5, true); Hammer = NewPart("rs_nb_ham", 1, false); Body2 = NewPart("rs_sl_body", 2, true); Wings = NewPart("rs_sl_wing", 2, false);
        }

        public bool Ok() => EveNow < .45 && !(Wet > .2) && CamDist() < 44 && Boxes.Count < MOST;   // nbOk
        bool Want() => EveNow < .55 && !(Wet > .3) && CamDist() < 40;                               // slWant
        public bool Has(int c) => St != "off" && C == c || Boxes.Exists(b => b.C == c);              // squirrels and woodpeckers keep off

        int Pick()                                     // nbPick
        {
            var u = ToCam(); double x = CamX(), z = CamZ(); int best = -1; double bk = 1e9; var H = sites.List.FindAll(b => b.T == "house" && b.Done);
            foreach (int c in GrownTrees((int)Math.Floor(x), (int)Math.Floor(z), 7))
            {
                if ((folk.GrowS[c] != 0 ? folk.GrowS[c] : 1) <= .9 || Held(c) || Boxes.Exists(b => b.C == c) || TreeTaken != null && TreeTaken(c)) continue;
                int i = c % land.W, j = c / land.W;
                double k = Hyp(i + .5 - x, j + .5 - z) + (H.Exists(b => Math.Abs(i - b.I) <= 4 && Math.Abs(j - b.J) <= 4) ? 0 : 3) + (Seen(c, u[0], u[1]) ? 0 : 6) + TerraMath.Hash(i + 5, j + 9) * 2; if (land.Needles(c)) k += 15; if (k < bk && Hid(c)) k += 12; if (k < bk) { bk = k; best = c; }
            }
            return best;
        }
        bool Start()
        {
            int c = Pick(); if (c < 0) return false;
            var f = Nearest(c % land.W + .5, c / land.W + .5); if (f == null) return false;
            var way = WayTo(f, c); if (way == null) return false;
            E = 0; Knock = 0; X = c % land.W + .5; Z = c / land.W + .5; Call(f, way, c); return true;
        }
        void Finish() { Free(.6, 1); F = null; St = "off"; Hammer.N = 0; }

        // nbWork
        void Work(double dt)
        {
            var f = F; W += dt;
            if (Gone || W > Patience || St == "go" && !Arr && f.Next != Hook || St == "hang" && f.State != "idle" || land.Obj[C] != Flora.T_TREE || lands.Hidden(C)) { Finish(); return; }
            Folk.Drawn(f, out double px, out double py, out double pz);
            if (St == "go")
            {
                if (!Arr) { Nest.Put(M4.T(px, py, pz), M4.RY(f.Rot), M4.T(0, .2, .15)); return; }
                var trunk = TrunkAt(C); double sc = trunk[2]; tx = trunk[0] + TerraMath.Wdx(trunk[0], trunk[1]); tz = trunk[1] + TerraMath.Wdz(trunk[0], trunk[1]); var u = ToCam(); ry = Math.Atan2(u[0], u[1]) + (TerraMath.Hash(C, 7) - .5) * 1.1;
                double sn = Math.Sin(ry), cs = Math.Cos(ry), off = .1 * sc + .062, side = TerraMath.Hash(C, 3) < .5 ? 1 : -1, dx = sn * .6 + cs * side * .8, dz = cs * .6 - sn * side * .8, l = Hyp(dx, dz); if (l == 0) l = 1;
                St = "hang"; E = 0; Knock = 0; hy = .28 * sc; bx = tx + sn * off; bz = tz + cs * off; land.Boles?.Cling(C, sc, hy, (.1 - .06 * .28) * .93 * sc, tx, tz, ref bx, ref bz); gx = tx + dx / l * .32; gz = tz + dz / l * .32; Sx = f.X; Sz = f.Z;
            }
            double e = E += dt, sk = SStep(0, 1, e / .45); f.X = Sx + (gx - Sx) * sk; f.Z = Sz + (gz - Sz) * sk; double face = Math.Atan2(bx - gx, bz - gz), by = land.CurY[C] + hy; f.Rot = face; f.Wait = 99;
            double cx = px + Math.Sin(face) * .15, cz = pz + Math.Cos(face) * .15, cy = py + .2, k = e < .45 ? 0 : SStep(0, 1, (e - .45) / .65);
            Nest.Put(M4.T(cx + (bx - cx) * k, cy + (by - cy) * k, cz + (bz - cz) * k), M4.RY(face + Wrap(ry - face) * k)); Hammer.N = 0;
            if (e > 1.1 && e < 3.9)
            {
                double q = (e - 1.1) / .55, v = q - Math.Floor(q), a = v < .65 ? -.9 * v / .65 : -.9 + 1.15 * ((v - .65) / .35) * ((v - .65) / .35);
                if (Math.Floor(q) > Knock) { Knock = (int)Math.Floor(q); if (NearCam(C)) Beep(760 + Rand() * 80, .05, .02, "square", 430); }
                Hammer.Put(M4.T(px, py, pz), M4.RY(face), M4.T(.12, .27, .05), M4.RX(a));
            }
            if (e > 4.6)
            {
                Boxes.Add(new Box { C = C, Tx = tx, Tz = tz, X = bx, Y = by, Z = bz, Ry = ry, Hy = hy }); bool near = NearCam(C);
                if (near && (ChronOnce == null || ChronOnce("nbox1"))) Say("Житель повесил на дерево скворечник: ждём скворцов");   // «Житель прибил к дереву первый скворечник»
                Finish(); Cool = 150 + Rand() * 90; Away = Math.Min(Away, 8 + Rand() * 6);
            }
        }

        // slPt: a point of the box's own frame
        static double[] On(Box b, double x, double y, double z) { double c = Math.Cos(b.Ry), s = Math.Sin(b.Ry); return new[] { b.X + x * c + z * s, b.Y + y, b.Z - x * s + z * c }; }
        bool Bare(int c) => land.Heights[c] >= 2 && !sites.WaterAt(c) && land.Bld[c] == 0 && land.Rock[c] == 0;
        double[] Spot(Box b)                           // slSpot: a place on the grass by the tree
        {
            for (int k = 0; k < 10; k++)
            {
                double a = b.Ry + (Rand() - .5) * 2.6, d = .45 + Rand() * .75, x = b.Tx + Math.Sin(a) * d, z = b.Tz + Math.Cos(a) * d; int c = CellAt(x, z);
                if (Bare(c) && (land.Obj[c] == 0 || c == b.C) && !lands.Hidden(c)) return new[] { x, land.StandY(x, z) + .058, z };
            }
            double x1 = b.Tx + Math.Sin(b.Ry) * .6, z1 = b.Tz + Math.Cos(b.Ry) * .6; return new[] { x1, land.StandY(x1, z1) + .058, z1 };
        }
        double[] Off(Box b) { double a = Rand() * 6.28; return new[] { b.X + Math.Sin(a) * 7, b.Y + 2.4, b.Z + Math.Cos(a) * 7 }; }   // slFar
        static void Fly(Bird q, double[] p, double dur, double arc, string then) { q.St = "fly"; q.Fx = q.X; q.Fy = q.Y; q.Fz = q.Z; q.Ex = p[0]; q.Ey = p[1]; q.Ez = p[2]; q.U = 0; q.Dur = dur; q.Arc = arc; q.Then = then; }

        bool Come()                                    // slStart
        {
            Box best = null; double bd = 9; foreach (var b in Boxes) { if (lands.Hidden(b.C)) continue; double d = Hyp(b.X - CamX(), b.Z - CamZ()); if (d < bd) { bd = d; best = b; } }
            if (best == null) return false;
            Home = best; Life = 60 + Rand() * 30; Visits++;
            for (int i = 0; i < 2; i++) { var q = Birds[i]; var p = Off(best); q.X = p[0]; q.Y = p[1]; q.Z = p[2]; q.Yaw = q.Pitch = q.Peck = q.Hop = 0; q.Sc = 1; q.Leaves = false; q.St = "wait"; q.T = i * 1.3; }
            return true;
        }
        void Song(Box b)
        {
            Songs++; if (Hyp(b.X - CamX(), b.Z - CamZ()) > 12 || CamDist() > 34) return; double r = Rand();
            if (r < .45) { double from = 2400 + Rand() * 1400; Beep(from, .11, .0045, "sine", 3600 + Rand() * 1200); }
            else if (r < .75) for (int k = 0; k < 3; k++) Beep(1300 + Rand() * 300, .025, .0025, "square", 900, k * .045);
            else Beep(4200, .16, .004, "sine", 2200);
            if (!heard) { heard = true; if (ChronOnce == null || ChronOnce("starling1")) Say("В скворечник прилетели скворцы: поют и ныряют в леток"); }   // «В скворечнике поселились скворцы»
        }
        static bool AtBox(Bird r) => r.St == "perch" || r.St == "enter" || r.St == "inside" || r.St == "exit" || r.St == "perch2" || r.St == "fly" && r.Then == "perch";

        void Live(Bird q, double o, double dt, double t)   // slBird
        {
            var b = Home; double wing = 0; double[] perch() => On(b, 0, -.025, .088);
            if (q.St == "gone") return;
            if (q.St == "wait") { if ((q.T -= dt) > 0) return; if (q.Leaves) { q.St = "gone"; return; } Fly(q, Spot(b), 2.4, .6, "ground"); }
            if (q.St == "fly")
            {
                q.U += dt / q.Dur; double e = Math.Min(1, q.U), k = e * e * (3 - 2 * e); q.X = q.Fx + (q.Ex - q.Fx) * k; q.Y = q.Fy + (q.Ey - q.Fy) * k + Math.Sin(Math.PI * e) * q.Arc; q.Z = q.Fz + (q.Ez - q.Fz) * k;
                double vx = q.Ex - q.Fx, vz = q.Ez - q.Fz; if (Hyp(vx, vz) > .01) q.Yaw = Math.Atan2(vx, vz); q.Pitch = e < .85 ? .05 : -.35; q.Sc = 1; wing = .35 + .65 * Math.Abs(Math.Sin(t * 24 + o));
                if (e >= 1) { q.St = q.Then; if (q.St == "gone") return; wing = 0; q.T = q.St == "ground" ? 2.5 + Rand() * 3 : 1.4 + Rand() * 1.1; q.At = .3; q.Sing = .1; q.Peck = q.Hop = 0; if (q.St == "perch") q.Yaw = b.Ry; }
            }
            else if (q.St == "ground")
            {
                if ((q.At -= dt) <= 0)
                {
                    if (Rand() < .55) q.Peck = .25;
                    else { if (Hyp(q.X - b.Tx, q.Z - b.Tz) > 1.3) q.Yaw = Math.Atan2(b.Tx - q.X, b.Tz - q.Z) + (Rand() - .5); else q.Yaw += (Rand() - .5) * 1.4; q.Hop = .16; }
                    q.At = .45 + Rand() * .5;
                }
                q.Pitch = 0; if (q.Peck > 0) { q.Peck -= dt; q.Pitch = .8 * Math.Sin(Math.Min(1, Math.Max(0, (.25 - q.Peck) / .25)) * Math.PI); }
                double hop = 0;
                if (q.Hop > 0) { double s = Math.Min(q.Hop, dt); q.Hop -= dt; double nx = q.X + Math.Sin(q.Yaw) * .5 * s, nz = q.Z + Math.Cos(q.Yaw) * .5 * s; if (Bare(CellAt(nx, nz))) { q.X = nx; q.Z = nz; } hop = Math.Sin(Math.Max(0, q.Hop) / .16 * Math.PI) * .025; }
                q.Y = land.StandY(q.X, q.Z) + .058 + hop;
                if (q.Leaves) Fly(q, Off(b), 2.2, .4, "gone");
                else if ((q.T -= dt) <= 0) { if (Array.Exists(Birds, r => r != q && AtBox(r))) q.T = .8; else { var p = perch(); p[1] += .058; Fly(q, p, 1.1, .25, "perch"); } }
            }
            else if (q.St == "perch" || q.St == "perch2")
            {
                bool sings = q.St == "perch"; var p = perch(); q.X = p[0]; q.Y = p[1] + .058; q.Z = p[2]; q.Yaw = b.Ry; q.Sc = 1; q.Pitch = -.45 + (sings ? Math.Sin(t * 9 + o) * .06 : 0);
                if (sings) { wing = .3 + .22 * Math.Abs(Math.Sin(t * 31 + o)); if ((q.Sing -= dt) <= 0) { q.Sing = .26 + Rand() * .2; Song(b); } }
                if (q.Leaves || (q.T -= dt) <= 0) { if (q.Leaves) Fly(q, Off(b), 2.2, .4, "gone"); else if (sings) { q.St = "enter"; q.U = 0; } else Fly(q, Spot(b), .9, .2, "ground"); }
            }
            else if (q.St == "enter" || q.St == "exit")
            {
                bool goes = q.St == "enter"; q.U += dt / .45; double e = Math.Min(1, q.U), k = goes ? e : 1 - e; var p = perch(); var h = On(b, 0, .025, .03);
                q.X = p[0] + (h[0] - p[0]) * k; q.Y = p[1] + .058 + (h[1] - p[1] - .058) * k; q.Z = p[2] + (h[2] - p[2]) * k; q.Yaw = b.Ry + (goes ? Math.PI : 0); q.Pitch = -.1; q.Sc = Math.Max(.05, 1 - Math.Max(0, k - .35) / .65 * .95);
                if (e >= 1) { if (goes) { q.St = "inside"; q.T = 2 + Rand() * 2; Inside++; return; } q.St = "perch2"; q.T = .6 + Rand() * .4; }
            }
            else if (q.St == "inside") { if (q.Leaves) q.T = Math.Min(q.T, .2); if ((q.T -= dt) <= 0) { q.St = "exit"; q.U = 0; } return; }
            Body2.Add(M4.Yxz(q.X, q.Y, q.Z, q.Pitch, q.Yaw, 0, SIZE * q.Sc));
            if (wing > 0) Wings.Put(M4.T(q.X, q.Y, q.Z), M4.RY(q.Yaw), M4.RX(q.Pitch), M4.S(SIZE * q.Sc * wing, SIZE * q.Sc, SIZE * q.Sc));
        }

        public override void Update(double dt, double t)
        {
            Boxes.RemoveAll(b => land.Obj[b.C] != Flora.T_TREE); Nest.N = Body2.N = Wings.N = 0;
            foreach (var b in Boxes) { b.Y = land.CurY[b.C] + b.Hy; if (!lands.Hidden(b.C)) Nest.Put(M4.T(b.X, b.Y, b.Z), M4.RY(b.Ry)); }
            if (St == "off") { Hammer.N = 0; if (Ok() && (Cool -= dt) <= 0) Cool = Start() ? 150 + Rand() * 90 : 20; } else Work(dt);
            if (Home == null) { if (Boxes.Count > 0 && Want() && (Away -= dt) <= 0) Away = Come() ? 0 : 10; return; }
            if (!Boxes.Contains(Home) || lands.Hidden(Home.C)) foreach (var q in Birds) { q.Leaves = true; if (q.St == "inside" || q.St == "wait") q.St = "gone"; }
            if ((Life -= dt) <= 0 || !Want()) foreach (var q in Birds) q.Leaves = true;
            for (int k = 0; k < 2; k++) Live(Birds[k], k * 2.1, dt, t);
            if (Array.TrueForAll(Birds, q => q.St == "gone")) { Home = null; Away = 25 + Rand() * 25; }
        }
    }
}
