// The checkers table and the samovar table (step U52), the prototype's chkNew, chkAt, chkStep, chkFolk, updateCheckers,
// teaMet, teaFolk and updateTea without their sound. At a checkers table two neighbours play on a 6x6 board: white
// first, a capture when there is one, else any move, chosen at random; a move takes .55 s and the next comes 1.8..4.4 s
// later; the side that cannot move loses and 44 moves make a draw. The first game is told once (chronOnce chk1) and
// near the camera every other one is told. At the samovar two drink tea and sip now and then; while someone drinks the
// samovar heats up, and near the camera steam puffs curl up from it and drift with the wind (the wind keeps the angle it
// starts with and a middling strength until the weather comes). The residents' places are in Core/Folk.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Tables : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const string TEA_TOAST = "Соседи пьют чай из самовара", WIN_TOAST = " выиграл партию в шашки", DRAW_TOAST = "Партия в шашки закончилась вничью";
        public const int MAX_PIECES = 360, MAX_PUFFS = 60;

        public sealed class Piece { public int I, J; public bool W, On = true; }
        public sealed class Move { public Piece P; public int Fi, Fj, Ti, Tj; public Piece Cap; public double E; }
        public sealed class Game { public List<Piece> P; public int Turn, N, Win = -1; public double Mt = 2, End; public Move Mv; }
        public sealed class Pot { public double H, E; }                     // teaS: how hot, and the time to the next puff
        public sealed class Puff { public double X, Y, Z, T, L, Ph; }

        public readonly Dictionary<int, Game> Chk = new Dictionary<int, Game>();   // chkS: each table's game
        public readonly Dictionary<int, Pot> TeaS = new Dictionary<int, Pot>();
        public readonly List<Puff> Puffs = new List<Puff>();                       // teaPuffs
        public int ChkGames, ChkMoves, TeaN;
        public Wind Wind = new Wind();                   // wind.a, wind.s (Core/Wind, step U53)
        public double CamX, CamZ, CamDist = 99;          // cam.tx, cam.tz, cam.dist, set each frame by the view
        public double CamYaw;                            // cam.yaw (step U120)
        public double CamPitch = .72;                    // cam.pitch (step U257)
        public event Action<string, float> Toast;        // the message and how long it shows

        readonly Folk folk; readonly LandShape land; readonly Lands lands; readonly Decor decor; readonly Random rnd;

        public Tables(Folk folk, LandShape land, Lands lands, Decor decor, int seed = 5)
        {
            this.folk = folk; this.land = land; this.lands = lands; this.decor = decor; rnd = new Random(seed);
            Wind.A = rnd.NextDouble() * 6.283;
            folk.ChkLean = ChkFolk; folk.TeaMet = Met;
        }

        double R() => rnd.NextDouble();

        // nearCam(c): the cell within 12 of the camera's target and the camera nearer than 40
        public bool NearCam(int c) => Math.Sqrt(Sq(c % land.W + .5 - CamX) + Sq(c / land.W + .5 - CamZ)) < 12 && CamDist < 40;
        // nearBy58(x, z, r)
        public bool NearBy(double x, double z, double r) => Math.Sqrt(Sq(x - CamX) + Sq(z - CamZ)) < r && CamDist < 45;
        static double Sq(double v) => v * v;

        // decW55 / decW58: a point given on a decoration (across, up, along it, as it is turned) in prototype coordinates
        public void Local(int c, double lx, double ly, double lz, out double x, out double y, out double z) => decor.Local(c, lx, ly, lz, out x, out y, out z);

        // ---------- checkers ----------

        // chkNew(): six white on the dark squares of the first two rows, six dark on the last two
        public static Game NewGame()
        {
            var P = new List<Piece>();
            for (int j = 0; j < 6; j++)
                for (int i = 0; i < 6; i++)
                    if ((i + j) % 2 == 1 && (j < 2 || j > 3)) P.Add(new Piece { I = i, J = j, W = j < 2 });
            return new Game { P = P };
        }

        // chkAt(S, i, j)
        public static Piece At(Game S, int i, int j)
        {
            foreach (var p in S.P) if (p.On && p.I == i && p.J == j) return p;
            return null;
        }

        // chkStep(S): the side to move (white forward along j, dark back) picks a capture if it has one, else a move;
        // false when it has none
        public bool Step(Game S)
        {
            bool w = S.Turn == 0; int d = w ? 1 : -1;
            var caps = new List<Move>(); var moves = new List<Move>();
            foreach (var p in S.P)
            {
                if (!p.On || p.W != w) continue;
                for (int di = -1; di <= 1; di += 2)
                {
                    int i = p.I + di, j = p.J + d;
                    if (i < 0 || i > 5 || j < 0 || j > 5) continue;
                    var q = At(S, i, j);
                    if (q == null) moves.Add(new Move { P = p, Fi = p.I, Fj = p.J, Ti = i, Tj = j });
                    else if (q.W != w)
                    {
                        int i2 = i + di, j2 = j + d;
                        if (i2 >= 0 && i2 <= 5 && j2 >= 0 && j2 <= 5 && At(S, i2, j2) == null)
                            caps.Add(new Move { P = p, Fi = p.I, Fj = p.J, Ti = i2, Tj = j2, Cap = q });
                    }
                }
            }
            var L = caps.Count > 0 ? caps : moves;
            if (L.Count == 0) return false;
            S.Mv = L[(int)Math.Floor(R() * L.Count)];
            return true;
        }

        // chkFolk(f): leaning over the board a little; the one whose turn it is leans in (more while moving a piece);
        // after the game the winner leans back and laughs
        public double ChkFolk(Folk.Person f, double t)
        {
            double a = .06 + Math.Sin(t * .8 + f.Ph) * .03;
            if (Chk.TryGetValue(f.RestC, out var S))
            {
                if (S.End > 0 && S.Win == f.Chs) a = -.06 - Math.Abs(Math.Sin(t * 7 + f.Ph)) * .08;
                else if (S.End <= 0 && S.Turn == f.Chs) a = S.Mv != null ? .24 : .14 + Math.Sin(t * 1.6 + f.Ph) * .04;
            }
            return a;
        }

        // updateCheckers: each table not under the clouds has its game; it goes on only while both players sit there
        public void UpdateCheckers(double dt)
        {
            foreach (int c in folk.CellsOf(Folk.T_CHECKERS))
            {
                if (lands.Hidden(c)) continue;
                if (!Chk.TryGetValue(c, out var S)) { S = NewGame(); Chk[c] = S; }
                int pl = 0; Folk.Person A = null, B = null;
                foreach (var f in folk.People)
                    if (f.Rest && f.Chk && f.RestC == c) { pl++; if (f.Chs == 0) A = f; else B = f; }
                if (pl < 2) continue;
                if (S.End > 0)
                {
                    if ((S.End -= dt) <= 0) { S.P = NewGame().P; S.Turn = 0; S.N = 0; S.Mv = null; S.Mt = 2.5; S.Win = -1; }
                }
                else if (S.Mv != null)
                {
                    var m = S.Mv; m.E += dt / .55;
                    if (m.Cap != null && m.E > .55) m.Cap.On = false;
                    if (m.E >= 1) { m.P.I = m.Ti; m.P.J = m.Tj; S.Mv = null; S.Turn ^= 1; S.N++; ChkMoves++; S.Mt = 1.8 + R() * 2.6; if (NearCam(c)) this.Beep(m.Cap != null ? 520 : 430, .05, .016, "triangle"); }
                }
                else if ((S.Mt -= dt) <= 0)
                {
                    if (S.N >= 44 || !Step(S))
                    {
                        S.Win = S.N >= 44 ? -2 : S.Turn ^ 1; S.End = 4.5; ChkGames++;
                        folk.ChronOnce("chk1");
                        if (NearCam(c) && R() < .5)
                        {
                            var won = S.Win == 0 ? A : S.Win == 1 ? B : null;
                            Toast?.Invoke(won != null ? Folk.Name(folk.People.IndexOf(won)) + WIN_TOAST : DRAW_TOAST, 3f);
                        }
                    }
                }
            }
        }

        // step U1035: the piece that side moves now, on the decoration; false: it moves none
        public bool Moves(int c, int side, out double x, out double y, out double z)
        {
            x = y = z = 0; if (!Chk.TryGetValue(c, out var S) || S.Mv == null || S.Turn != side) return false; On(S, S.Mv.P, out x, out y, out z); return true;
        }
        // where a piece stands, in prototype coordinates: rows across the table .042 apart, .2535 up, hopping as it moves
        public void PieceAt(int c, Game S, Piece p, out double x, out double y, out double z)
        {
            On(S, p, out double lx, out double ly, out double lz); Local(c, lx, ly, lz, out x, out y, out z);
        }
        static void On(Game S, Piece p, out double lx, out double ly, out double lz)
        {
            lx = (p.J - 2.5) * .042; lz = (p.I - 2.5) * .042; ly = .2535; var m = S.Mv;
            if (m != null && m.P == p)
            {
                double e = Math.Min(1, m.E);
                lx = (m.Fj + (m.Tj - m.Fj) * e - 2.5) * .042; lz = (m.Fi + (m.Ti - m.Fi) * e - 2.5) * .042; ly += Math.Sin(Math.PI * e) * .04;
            }
        }

        // ---------- the samovar ----------

        // teaMet(c): told the first time, and now and then near the camera
        void Met(int c)
        {
            TeaN++;
            if (folk.ChronOnce("tea1") || NearCam(c) && R() < .35) Toast?.Invoke(TEA_TOAST, 3.2f);
        }

        // teaFolk(f): a sip now and then, leaning back with the cup
        public static double TeaLean(double t, double ph)
        {
            double p = t * .16 + ph * .3; p -= Math.Floor(p);
            return p > .82 && p < .95 ? -.16 : .04;
        }

        // updateTea: the samovar heats up in 6 s while someone drinks and cools in 40 s; once warm it puffs every .32/heat
        // seconds near the camera, from its chimney; each puff rises, drifts with the wind and is gone in 1.6..2.4 s
        public void UpdateTea(double dt)
        {
            foreach (int c in folk.CellsOf(Folk.T_SAMOVAR))
            {
                if (lands.Hidden(c)) continue;
                if (!TeaS.TryGetValue(c, out var S)) { S = new Pot(); TeaS[c] = S; }
                int n = 0;
                foreach (var f in folk.People) if (f.Rest && f.Tea && f.RestC == c) n++;
                S.H = Math.Max(0, Math.Min(1, S.H + (n > 0 ? dt / 6 : -dt / 40)));
                if (S.H > .15 && (S.E -= dt) <= 0 && NearBy(c % land.W + .5, c / land.W + .5, 18))
                {
                    S.E = .32 / S.H;
                    Local(c, 0, .56, -.05, out double x, out double y, out double z);
                    if (Puffs.Count >= MAX_PUFFS) Puffs.RemoveAt(0);
                    Puffs.Add(new Puff { X = x, Y = y, Z = z, L = 1.6 + R() * .8, Ph = R() * 6 });
                }
            }
            double s = .04 + Wind.S * .1, wx = Math.Sin(Wind.A) * s, wz = Math.Cos(Wind.A) * s;
            for (int q = Puffs.Count - 1; q >= 0; q--)
            {
                var p = Puffs[q]; p.T += dt;
                if (p.T >= p.L) { Puffs.RemoveAt(q); continue; }
                p.Y += dt * .16; p.X += wx * dt; p.Z += wz * dt;
            }
        }

        // a puff as drawn: wobbling a little across, growing and then fading out (its scale)
        public static double PuffX(Puff p) => p.X + Math.Sin(p.T * 3 + p.Ph) * .02;
        public static double PuffScale(Puff p)
        {
            double e = p.T / p.L;
            return Math.Max(.001, (.5 + e * 1.6) * Math.Sin(Math.PI * Math.Min(1, e * 1.25)));
        }
    }
}
