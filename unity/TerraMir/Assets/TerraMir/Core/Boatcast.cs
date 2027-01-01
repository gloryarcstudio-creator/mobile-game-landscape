// Step U1262: fishing from the player's own boat on a free trip (Core/Freesail): while it lies still one of the neighbours aboard takes the cane (Core/Angling). By the far lands live fish of their own (Core/Catch), most of them where the
// water seethes with fish (Core/Fishgrounds).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Boatcast : Angling
    {
        const double FLOOR = .066, SITS = .6; readonly Freesail trip; bool away; Folk.Person stood; double sits;      // the boat's floor; stood: who has just laid the cane down and sits down again
        protected override string Hook => "boatcast";
        public Boatcast(LandShape land, Lands lands, Construction sites, Folk folk, Freesail trip) : base(land, lands, sites, folk, 1262) { this.trip = trip; trip.Rod = this; Tackle(); X = Z = -1e3; }
        public override bool Holds(Folk.Person f) => false; public override bool Takes(int c) => false;      // they belong to the trip

        double Yaw => trip.Me.Helm.Yaw; int Edge => Math.Sin(side - Yaw) > 0 ? 1 : -1; bool Inside(double x, double z, out int c) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); c = land.Inb(i, j) ? land.Idx(i, j) : -1; return c >= 0; }
        public override bool Crewed => trip.On && !trip.Ashores && trip.Guests.Count > 0; protected override string Called => "Рыбалка с лодки"; protected override double[] Base => new[] { trip.Me.Helm.X, trip.Me.Helm.Z }; protected override double[] Seat => new[] { trip.Me.Bx, trip.Me.Bz }; protected override bool Still => trip.Me.Helm.V < .14;
        protected override double[] Sides() { double to = (trip.Me.Helm.Boom > 0 ? 1 : -1) * Math.PI / 2; return new[] { Yaw + to, Yaw - to }; } protected override Folk.Person Whom(double yaw) => Guests[Math.Min(Edge < 0 ? 0 : 1, Guests.Count - 1)];
        protected override bool Wets(double x, double z) => Inside(x, z, out int c) && sites.Navigable(c); protected override bool Opens(double x, double z) => trip.Free(x, z); protected override int Near => trip.Offshore;
        protected override double Dislike(double yaw) => -.45 * Math.Cos(yaw - Yaw); protected override IEnumerable<double[]> Heads() { var man = At(trip.Me.M, Skiffs.FERRYMANS[0], 0, Skiffs.FERRYMANS[2]); yield return new[] { man[0], man[2] }; foreach (var f in trip.Guests) yield return new[] { f.X, f.Z }; }
        protected override void Begun() { away = false; trip.Halts = true; } protected override void Laid() { stood = Angler; sits = SITS; if (away) trip.Halts = away = false; }
        // where the water seethes nearly every other one is the fish of that land
        protected override double Lives(int land1) { var q = trip.Ground(land1); return q != null && Hyp(q.X - trip.Me.Helm.X, q.Z - trip.Me.Helm.Z) < Freesail.ANGLES ? 7 : base.Lives(land1); }

        // somebody takes the cane; false: nobody is there, or it is too shallow
        public bool Takes1() { if (!Crewed || Fishing != Bout.None) return false; Guests.Clear(); Guests.AddRange(trip.Guests); stood = null; return Angle(); }
        // the cane is laid down, and they sail on
        public void Away() { away = true; if (Fishing == Bout.None) { trip.Halts = away = false; } else Lay(); }
        public void Stop() { away = false; Stow(); stood = null; Guests.Clear(); Hide(); }

        double[] Standing(double[] s, double up) => At(trip.Me.M, s[0] + (Edge * .105 - s[0]) * up, s[1] + (FLOOR - s[1]) * up, s[2] + (.022 - s[2]) * up);
        protected override void Stands(Folk.Person f, double dt)
        {
            var p = Standing(Freesail.SEAT[Guests.IndexOf(f)], Fishing == Bout.Rise ? Ease01(Bouts / .55) : 1); double turn = Wrap(Aims(p[0], p[2]) - f.Rot); f.X = p[0]; f.Z = p[2]; f.Y = p[1]; f.SitY = p[1] - land.StandY(f.X, f.Z); f.Rot = Wrap(f.Rot + turn * Math.Min(1, dt * 5)); f.RotX = Leans; f.RotZ = 0;
        }
        public override void Update(double dt, double t)
        {
            Hide(); if (!trip.On || trip.Ashores) { if (Fishing != Bout.None) Stop(); return; } Guests.RemoveAll(f => !trip.Guests.Contains(f)); if (Fishing != Bout.None) trip.Halts = true; Angles(dt, t); if (Angler != null && Fishing != Bout.None) Stands(Angler, dt);
            else if (stood != null && (sits -= dt) > 0 && Guests.Contains(stood)) { var p = Standing(Freesail.SEAT[Guests.IndexOf(stood)], Ease01(sits / SITS)); stood.X = p[0]; stood.Z = p[2]; stood.Y = p[1]; stood.SitY = p[1] - land.StandY(p[0], p[2]); } Rigs(t); Spray(dt);
        }
        public bool Poses(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) => Angled(f, ref stance, ref hands);
    }
}
