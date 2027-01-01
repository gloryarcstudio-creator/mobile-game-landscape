// Step U1238: in the evening a lantern hangs from a hook at the corner of the flower bed the player stands at (Core/Ownbed), or the flowers could not be told from each other. Nobody else sees it (as Core/Potlamp at the wheel).
using System;

namespace TerraMir.Core
{
    public sealed class Bedlamp : ResidentScene
    {
        const double CORNER = .262, HIGH = .300, REACH = .066;      // where the hook is stuck into the earth, how high and how far out the lantern hangs
        readonly Part lamp, flame, hook; readonly Light glow; readonly Func<Bedplay> bed; readonly Decor decor; double k;
        public double Shown => k;
        protected override string Hook => "";
        public Bedlamp(LandShape land, Lands lands, Construction sites, Folk folk, Decor decor, Func<Bedplay> bed) : base(land, lands, sites, folk, 1238)
        {
            this.decor = decor; this.bed = bed; hook = NewPart("own_ob_hook", 1, true); lamp = NewPart("own_stl_lamp", 1, true); flame = NewPart("rs_wm_core", 1, false, 0xffd27a); glow = NewLight(0xffb254, false); glow.Far = 3.6; glow.Walks = true; X = Z = -1e3; St = "off";
        }
        public override void Update(double dt, double t)
        {
            Hide(); glow.On = false; var p = bed(); double goal = p != null && EveNow > .30 ? Evening.Sstep(.30, .55, EveNow) : 0; k = goal > 0 ? k + (goal - k) * Math.Min(1, dt * 4) : 0; if (k < .02) { X = Z = -1e3; C = -1; St = "off"; return; }
            St = "on"; C = p.C; decor.Pose(C, out double ox, out double oy, out double oz, out _); double s = Math.Sin(p.Side), c = Math.Cos(p.Side); void At(double lx, double lz, out double x, out double z) { x = ox + lx * c + lz * s; z = oz - lx * s + lz * c; }
            At(-CORNER, -CORNER, out double fx, out double fz); double foot = oy + Herds.Obearth(CORNER, CORNER) - .01; M4.Yxz(fx, foot, fz, 0, p.Side, 0, 1, hook.Next()); double sway = .03 * Math.Sin(t * 1.3); At(-CORNER + REACH, -CORNER, out double x0, out double z0); double up = foot + HIGH; X = x0; Z = z0; M4.Yxz(x0, up, z0, 0, p.Side + .5, sway, 1, lamp.Next()); M4.Yxz(x0, up, z0, 0, p.Side + .5, sway, 1, flame.Next());
            At(-CORNER + REACH + .07, -CORNER + .10, out double lx1, out double lz1); glow.On = true; glow.X = lx1; glow.Y = up + .06; glow.Z = lz1; glow.Size = .6; glow.Alpha = .40 * k; glow.Power = 1.7 * k * (1 + .03 * Math.Sin(t * 9));
        }
    }
}
