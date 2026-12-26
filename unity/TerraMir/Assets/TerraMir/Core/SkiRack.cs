// The ski rack (step U910), the prototype's skiRoute, skiFolk and updateSkis. On the page people ski in the winter; this game keeps the summer, but its mountains keep their snow, and there the rack is of use: a resident takes
// skis and poles, goes out along a clear line on one level and back again, 20..28 s, two at most from one rack, and the tracks stay for 70 s. By day, not in the rain. The snow lies far from the village, so now and then a free
// resident goes there on purpose (Folk.SeekSki).
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class SkiRack : ResidentScene
    {
        public const int T_SKIS = 94, FAR = 100, TRACKS = 240; public const double SNOW = 3, LONG = 3.6, LEAST = 1.6; const double LASTS = 70;
        public const string WHY = "Лыжам нужен снег: он лежит на горе Горного острова";
        protected override string Hook => "ski94";
        // f.ski: the direction, the line's two ends, where along it, which way (0: back at the rack), how long the turn still takes, the step's phase, since the last piece of track and where that ended
        public sealed class Run { public double A, Ax, Az, Bx, Bz, U, Turn, Ph, Since, Lx, Lz; public int D = 1; public bool Moves => Turn <= 0 && D != 0; }
        public struct Track { public double X, Y, Z, A, L, T; }   // as it is drawn; A: its direction, L: how long
        public readonly List<Track> Tracks = new List<Track>();
        public double Way; public int Trips;                                 // skiRun, skiTrips
        public readonly Part Red, Blue, Pole, Trail;

        public SkiRack(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 94) : base(land, lands, sites, folk, seed)
        {
            X = Z = -1e3; folk.SkiFolk = Glide; folk.SkiFine = c => EveNow < .6 && !(Wet > .3) && Snowy(land, c) && Line(c, false) != null; folk.SkiRoom = c => Math.Min(2, Enumerable.Range(0, 8).Count(k => Clear(c, k * Math.PI / 4, false) > 0)); folk.SkiWish = () => folk.CellsOf(T_SKIS).Count > 0 && EveNow < .5 && Rand() < .06; folk.SkiRun = c => { var r = Line(c, true); if (r != null) Trips++; return r; };
            Red = NewPart("rs_ski_red", 12, true); Blue = NewPart("rs_ski_blue", 12, true); Pole = NewPart("rs_ski_pole", 24, false); Trail = NewPart("rs_ski_track", TRACKS, false);
        }

        // snow lies on the mountains from the third level on, all the year round
        public static bool Snowy(LandShape land, int c) => land.Heights[c] >= SNOW && LandSurface.BayRegion(c % land.W + .5, c / land.W + .5, land.ArtRevision) == "snow";

        // how far one can go from the rack on cell c in the direction a, 0: not far enough; taken: nor where somebody is on it already
        double Clear(int c, double a, bool taken = true)
        {
            int h = land.Heights[c]; double cx = c % land.W + .5, cz = c / land.W + .5, sx = Math.Sin(a), sz = Math.Cos(a), best = 0;
            for (double l = .6; l <= LONG; l += .2) { int ii = (int)Math.Floor(cx + sx * l), jj = (int)Math.Floor(cz + sz * l); if (!land.Inb(ii, jj)) break; int e = land.Idx(ii, jj); if (e != c && (!Yard(e, h) || land.Rock[e] != 0 || !Snowy(land, e))) break; best = l; }
            return best < LEAST || taken && folk.People.Exists(o => o.Ski != null && o.RestC == c && Math.Abs(Wrap(a - o.Ski.A)) < .6) ? 0 : best;
        }

        // skiRoute: a free line on one level out from the rack, not the one somebody else is on; for: only whether there is one
        Run Line(int c, bool start)
        {
            double cx = c % land.W + .5, cz = c / land.W + .5; var ways = new List<double[]>();
            for (int k = 0; k < 8; k++)
            {
                double a = k * Math.PI / 4, way = Clear(c, a); if (way == 0) continue; if (!start) return new Run();
                double aside = a + (Rand() - .5) * .3, other = Clear(c, aside); ways.Add(other > 0 ? new[] { aside, other } : new[] { a, way });
            }
            if (ways.Count == 0) return null; var w = ways[Math.Min(ways.Count - 1, (int)(Rand() * ways.Count))]; double s = Math.Sin(w[0]), co = Math.Cos(w[0]), far = w[1] - .2;
            return new Run { A = w[0], Ax = cx + s * .35, Az = cz + co * .35, Lx = cx + s * .35, Lz = cz + co * .35, Bx = cx + s * far, Bz = cz + co * far, Ph = Rand() * 6 };
        }

        // skiFolk: out and back while there is time; never left standing out there
        public void Glide(Folk.Person f, double dt, double t)
        {
            var r = f.Ski; if (r == null) return; double l = Hyp(r.Bx - r.Ax, r.Bz - r.Az); if (l == 0) l = 1;
            if (r.U > .02 && f.Wait < .6) f.Wait = .6; if (r.D > 0 && f.Wait < 4 && r.Turn <= 0) { r.D = -1; r.Turn = .8; }
            if (r.Turn > 0) { r.Turn -= dt; double k = Math.Max(0, r.Turn / .8); f.Rot = r.D > 0 ? r.A + Math.PI * k : r.A + Math.PI * (1 - k); return; }
            if (r.D == 0) { f.RotX = f.RotZ = 0; return; }
            double go = (Reduced ? .25 : .42) * dt; r.U += r.D * go / l; if (r.U >= 1 || r.U <= 0) { r.U = Math.Max(0, Math.Min(1, r.U)); if (r.U <= 0 && f.Wait < 4) r.D = 0; else { r.D = -r.D; r.Turn = .8; } }
            f.X = r.Ax + (r.Bx - r.Ax) * r.U; f.Z = r.Az + (r.Bz - r.Az) * r.U; if (r.Turn <= 0) f.Rot = r.D > 0 ? r.A : r.A + Math.PI; r.Ph += go / .09; Way += go; f.RotX = .14; f.RotZ = Reduced ? 0 : Math.Sin(r.Ph) * .05;
            if ((r.Since += go) >= .12)
            {
                r.Since = 0; double x0 = r.Lx + TerraMath.Wdx(r.Lx, r.Lz), z0 = r.Lz + TerraMath.Wdz(r.Lx, r.Lz), x1 = f.X + TerraMath.Wdx(f.X, f.Z), z1 = f.Z + TerraMath.Wdz(f.X, f.Z), a = Math.Atan2(x1 - x0, z1 - z0), cs = Math.Cos(a), sn = Math.Sin(a), far = Hyp(x1 - x0, z1 - z0);
                foreach (double sd in new[] { -.04, .04 }) Tracks.Add(new Track { X = (x0 + x1) / 2 + cs * sd, Z = (z0 + z1) / 2 - sn * sd, Y = land.StandY((r.Lx + f.X) / 2, (r.Lz + f.Z) / 2) + .006, A = a, L = far + .012 }); r.Lx = f.X; r.Lz = f.Z; if (Tracks.Count > TRACKS) Tracks.RemoveRange(0, Tracks.Count - TRACKS);
                if (Rand() < .5 && NearCam(CellAt(f.X, f.Z))) Hiss(2600, 1500, .16, .006);
            }
            if (r.U > .3 && ChronOnce != null && ChronOnce("ski1")) Say("На снежном склоне катаются на лыжах");
        }

        public override void Update(double dt, double t)
        {
            Hide();
            foreach (var f in folk.People)
            {
                if (!f.Rest || f.Ski == null) continue; var r = f.Ski; double cs = Math.Cos(f.Rot), sn = Math.Sin(f.Rot), gy = land.StandY(f.X, f.Z), wx = TerraMath.Wdx(f.X, f.Z), wz = TerraMath.Wdz(f.X, f.Z);
                for (int k = 0; k < 2; k++)
                {
                    double sd = k == 1 ? .04 : -.04, on = r.Moves ? Math.Sin(r.Ph + k * Math.PI) : 0, fw = on * .05; ((int)(f.Ph * 10) % 2 == 0 ? Red : Blue).Add(M4.Mul(M4.T(f.X + cs * sd + sn * fw + wx, gy + .004, f.Z - sn * sd + cs * fw + wz), M4.RY(f.Rot)));
                    double ps = k == 1 ? .13 : -.13, bk = r.Moves ? -.12 + on * .08 : -.02, hx = f.X + cs * ps * .92 + sn * .075, hz = f.Z - sn * ps * .92 + cs * .075, gx = f.X + cs * ps + sn * bk, gz = f.Z - sn * ps + cs * bk; Pole.Add(M4.Stick(new[] { gx + wx, land.StandY(gx, gz), gz + wz }, new[] { hx + wx, gy + .235, hz + wz }));
                }
            }
            for (int q = Tracks.Count - 1; q >= 0; q--) { var p = Tracks[q]; p.T += dt; if (p.T > LASTS) Tracks.RemoveAt(q); else Tracks[q] = p; }
            foreach (var p in Tracks) Trail.Add(M4.Mul(M4.T(p.X, p.Y, p.Z), M4.RY(p.A), M4.S(Math.Min(1, (LASTS - p.T) / 10), 1, p.L)));
        }
    }
}
