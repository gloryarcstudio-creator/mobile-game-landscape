// Step U1258: what the race (Core/Regatta) and the free trip (Core/Freesail) have in common: boats of the kind of the player's own (Core/Ownboat) that are steered over open water (Core/Helm, Core/Seaway), who sits in them, the lantern in
// the evening, and the look over the stern.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public abstract class Undersail : ResidentScene
    {
        public class Vessel { public Helm Helm = new Helm(); public Ownboat Craft; public bool Mine; public double Bx, By, Bz, Phase; public Part Hull, Sail, Man, Prow; internal Light Pool; public readonly double[] M = new double[16]; }      // Bx …: where it is drawn
        public Func<List<double[]>> Posts; public Func<double, double, bool> Before; public Action<double, double> Ripple; public Action<string> Heard;      // what lies at anchor; what sails there just now; rings on the water; what happens
        public Building Quay { get; protected set; } public bool Auto;      // from where one has set sail; Auto: the boat finds its way by itself, for the rehearsal
        protected readonly List<Vessel> Fleet = new List<Vessel>(); protected Seaway sea; readonly List<double[]> moors = new List<double[]>(); readonly Part lamps, flames; readonly Light glow; double rip;
        protected static readonly double[] STERN = { 0, .075, -.420 }, BENCH = { .060, .075, .150 };      // at the helm, and the player's companion

        protected Undersail(LandShape land, Lands lands, Construction sites, Folk folk, int seed, int boats) : base(land, lands, sites, folk, seed)
        {
            lamps = NewPart("own_stl_lamp", boats, true); flames = NewPart("rs_wm_core", boats, false, 0xffd27a); glow = NewLight(0xffa840, false); glow.Far = 3.6; glow.Walks = true; X = Z = -1e3;
        }
        protected T Launch<T>(bool mine) where T : Vessel, new() { var v = new T { Mine = mine, Phase = Fleet.Count * 1.7, Hull = NewPart("own_boat_hull0", 1, true), Sail = NewPart(Ownboat.BOOM, 1, true), Man = NewPart("own_ferry_man", 1, true), Prow = NewPart(Figureheads.Model(0), 1, true), Pool = NewLight(0xffb850, true) }; Fleet.Add(v); return v; }
        public override bool Takes(int c) => false;

        // ---- the water
        protected bool Open(int c)
        {
            if (!sites.Navigable(c) || land.Obj[c] != 0 || land.Planked(c) || lands.Hidden(c)) return false; double x = c % land.W + .5, z = c / land.W + .5; foreach (var q in moors) if (Hyp(x - q[0], z - q[1]) < q[2]) return false; return true;
        }
        protected void Survey()
        {
            moors.Clear(); foreach (var b in sites.List) if (b.T == "pier") { int q = sites.PierBerth(b.I, b.J, out _); if (q >= 0) moors.Add(new[] { q % land.W + .5, q / land.W + .5, 1.7 }); } sea = new Seaway(land, Open, Posts?.Invoke());
        }
        protected bool Watery(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); return land.Inb(i, j) && sites.Navigable(land.Idx(i, j)); }
        public bool Free(double x, double z) => sea != null && sea.Free(x, z) && !(Before != null && Before(x, z));
        protected static double[] Drawn(double x, double z) => new[] { x + TerraMath.Wdx(x, z), z + TerraMath.Wdz(x, z) };
        // the course from a boat to a point of the picture of the water; null or right beneath it: straight on
        protected static void To(Vessel v, double? x, double? z) => v.Helm.Goal = x == null || z == null || Hyp(x.Value - v.Bx, z.Value - v.Bz) < .3 ? double.NaN : Math.Atan2(x.Value - v.Bx, z.Value - v.Bz);

        // ---- who sails
        // those who are nearest and have time
        protected List<Folk.Person> Call(double x, double z, int most)
        {
            var free = new List<(double d, Folk.Person f)>(); foreach (var f in folk.People) { double d = Hyp(f.X - x, f.Z - z); if (d < Cruise.AROUND && Comes(f, x, z, false) && folk.SceneFree(f)) free.Add((d, f)); } free.Sort((p, q) => p.d != q.d ? p.d.CompareTo(q.d) : folk.People.IndexOf(p.f).CompareTo(folk.People.IndexOf(q.f)));
            var who = new List<Folk.Person>(); for (int k = 0; k < free.Count && k < most; k++) { var f = free[k].f; f.Path = null; f.State = "idle"; f.Next = "idle"; f.Wait = 99; who.Add(f); } return who;
        }
        protected void Sits(Folk.Person f, Vessel v, double[] s, double turn = 0)
        {
            var p = At(v.M, s[0], s[1], s[2]); f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Set = true; f.SetX = f.SetZ = 0; f.DX = f.DZ = f.DY = 0; f.X = p[0]; f.Z = p[2]; f.SitY = p[1] - land.StandY(f.X, f.Z); f.Y = p[1]; f.Rot = v.Helm.Yaw + turn; f.RotX = 0; f.RotZ = v.Helm.Heel;
        }
        // they stand by the pier or the station again
        protected void Ashore(IReadOnlyList<Folk.Person> who)
        {
            var b = Quay; int c = -1; if (b != null && sites.List.Contains(b)) { double r = Rowing.Rot0(b); c = Spot(b, -1.4 * Math.Sin(r), -1.4 * Math.Cos(r)); if (c < 0) c = Spot(b, 1.4 * Math.Cos(r), -1.4 * Math.Sin(r)); }
            for (int n = 0; n < who.Count; n++) { var f = who[n]; if (c >= 0) { f.X = c % land.W + .5 + (n % 2 == 0 ? -.2 : .2); f.Z = c / land.W + .5 + (n - 1) * .22; } else { folk.HallSpot(folk.People.IndexOf(f) * 3 + 1, out double x, out double z); f.X = x; f.Z = z; } f.SitY = 0; f.Set = false; f.RotZ = 0; f.State = "idle"; f.Next = "idle"; f.Wait = .4 + .5 * n; }
        }

        // ---- what is drawn
        protected void Afloat(Vessel v, double t)
        {
            var h = v.Helm; var p = Drawn(h.X, h.Z); v.Bx = p[0]; v.Bz = p[1]; v.By = WaterY() - .035 + (Reduced ? 0 : Math.Sin(t * 1.7 + v.Phase) * .014); M4.Yxz(v.Bx, v.By, v.Bz, (Reduced ? 0 : Math.Sin(t * 1.3 + v.Phase) * .018) - .035 * Math.Min(1, h.V / Helm.FULL) - (h.Boost > 0 ? .03 : 0), h.Yaw, h.Heel, 1, v.M);
        }
        // man: the boatman is at the helm
        protected void Shows(Vessel v, bool man, double t)
        {
            v.Hull.Mesh = v.Craft.Hullmodel; v.Hull.Add(v.M); if (v.Craft.Prow >= 0) { v.Prow.Mesh = Figureheads.Model(v.Craft.Prow); v.Prow.Add(v.M); } v.Sail.Put(v.M, M4.T(0, 0, Skiffs.FERRYMAST - .008), M4.RY(v.Helm.Boom + (Reduced ? 0 : Math.Sin(t * 2.3) * .02))); if (man) v.Man.Put(v.M, M4.T(Skiffs.FERRYMANS[0], Skiffs.FERRYMANS[1], Skiffs.FERRYMANS[2]));
            double lx = Skiffs.FERRYLAMP[0], lz = Skiffs.FERRYLAMP[2]; var at = At(v.M, lx, Skiffs.FERRYLAMP[1], lz); int n = lamps.N; M4.Yxz(at[0], at[1], at[2], 0, v.Helm.Yaw, Reduced ? 0 : Math.Sin(t * 2.6 + v.Phase) * .10, 1.15, lamps.Next()); if (EveNow <= .30) return; flames.Add(lamps.M[n]); double e = Evening.Sstep(.30, .55, EveNow); var over = At(v.M, lx, 0, lz - .20); var p = v.Pool; p.On = true; p.X = over[0]; p.Y = WaterY() + .012; p.Z = over[2]; p.Ry = v.Helm.Yaw; p.Wide = .8; p.Long = 1.5; p.Alpha = .32 * e;
            if (v.Mine) { glow.On = true; glow.X = at[0]; glow.Y = at[1] - .06; glow.Z = at[2]; glow.Size = .85; glow.Alpha = .45 * e; glow.Power = 1.5 * e; }
        }
        protected virtual void Dark() { glow.On = false; foreach (var v in Fleet) v.Pool.On = false; }
        protected void Wakes(double dt) { if ((rip -= dt) > 0) return; rip = .30; foreach (var v in Fleet) if (v.Helm.V > .2) Ripple?.Invoke(v.Bx - Math.Sin(v.Helm.Yaw) * .7, v.Bz - Math.Cos(v.Helm.Yaw) * .7); }

        // ---- from where one looks: over the stern, a little towards where the course goes on; higher where something on the shore would stand before the boat (CameraRig.Glass)
        public const double BACK = 4.3, WIDE = 50; static readonly double[] TILTS = { .36, .48, .62, .78, .96, 1.18 }, LOW = { .24, .36, .48, .62, .78, .96, 1.18 }; double gaze, tilt, seek, aside, rise; protected bool looks;
        // besides: so much farther round, where the player looks about or somebody shows something; on: how far the course turns away from the bow; bows: round to them, to see who sits in the boat, which lies in the left half of the picture then
        protected void Stern(Vessel v, double on, bool bows, double dt, float[] g, double besides = 0)
        {
            var h = v.Helm; double want = Wrap(h.Yaw + (bows ? 2.55 : Math.Abs(on) < 1.4 ? .30 * on : 0) + besides); bool fresh = !looks; looks = true; if (fresh) { gaze = want; seek = 0; } gaze = Wrap(gaze + Wrap(want - gaze) * (1 - Math.Exp(-1.7 * dt))); if (bows) aside += (1 - aside) * (1 - Math.Exp(-1.3 * dt)); else aside = 0;
            double ahead = 1.15 * (1 - aside), right = 1.25 * aside, tx = v.Bx + Math.Sin(gaze) * ahead - Math.Cos(gaze) * right, tz = v.Bz + Math.Cos(gaze) * ahead + Math.Sin(gaze) * right, ty = WaterY() + .62 - .08 * aside, far = BACK - .75 * aside;
            if ((seek -= dt) <= 0) { seek = .2; rise = TILTS[TILTS.Length - 1]; foreach (double a in bows ? LOW : TILTS) if (Clear(tx, ty, tz, gaze, a)) { rise = a; break; } } tilt = fresh ? rise : tilt + (rise - tilt) * (1 - Math.Exp(-(rise > tilt ? 3.2 : 1.1) * dt)); g[0] = (float)tx; g[1] = (float)ty; g[2] = (float)tz; g[3] = (float)far; g[4] = (float)tilt; g[5] = (float)gaze; g[6] = (float)WIDE; g[7] = (float)far - .55f;
        }
        bool Clear(double tx, double ty, double tz, double yaw, double pitch)
        {
            double c = Math.Cos(pitch), s = Math.Sin(pitch); for (double d = 1.2; d <= BACK + .3; d += .35) { double x = tx - Math.Sin(yaw) * c * d, z = tz - Math.Cos(yaw) * c * d, y = ty + s * d; int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (i < 0 || j < 0 || i >= land.W || j >= land.H) continue; int q = land.Idx(i, j); if (sites.Navigable(q)) continue; if (land.StandY(x, z) + (land.Bld[q] != 0 ? 1.9 : land.Obj[q] != 0 ? 1.5 : .25) > y) return false; } return true;
        }
    }
}
