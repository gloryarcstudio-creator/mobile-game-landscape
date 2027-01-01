// Step U1234: in the evening a lantern hangs on the post of the potter's shelf while the player is at the wheel (Core/Pottery), or the colours of the glaze could not be told from each other. Nobody else sees it.
using System;

namespace TerraMir.Core
{
    public sealed class Potlamp : ResidentScene
    {
        static readonly double[] POST = { .2620, .5050, .2720 };      // on the wheel's ground: at the front post of the shelf, on the side of the clay
        readonly Part lamp, flame; readonly Light glow; readonly Pottery pots; readonly Decor decor; double k;
        public double Shown => k;
        protected override string Hook => "";
        public Potlamp(LandShape land, Lands lands, Construction sites, Folk folk, Decor decor, Pottery pots) : base(land, lands, sites, folk, 1234)
        {
            this.decor = decor; this.pots = pots; lamp = NewPart("own_stl_lamp", 1, true); flame = NewPart("rs_wm_core", 1, false, 0xffd27a); glow = NewLight(0xffb254, false); glow.Far = 3.2; glow.Walks = true; X = Z = -1e3; St = "off";
        }
        public override void Update(double dt, double t)
        {
            Hide(); glow.On = false; double goal = pots != null && pots.On && EveNow > .30 ? Evening.Sstep(.30, .55, EveNow) : 0; k = goal > 0 ? k + (goal - k) * Math.Min(1, dt * 4) : 0; if (k < .02) { X = Z = -1e3; C = -1; St = "off"; return; }
            St = "on"; C = pots.C; decor.Local(C, POST[0], POST[1], POST[2], out double x, out double y, out double z); decor.Pose(C, out _, out _, out _, out double rot); X = x; Z = z; double sway = .03 * Math.Sin(t * 1.3); M4.Yxz(x, y, z, 0, rot + .5, sway, 1, lamp.Next()); M4.Yxz(x, y, z, 0, rot + .5, sway, 1, flame.Next());
            decor.Local(C, POST[0] - .03, POST[1] - .05, POST[2] + .05, out x, out y, out z); glow.On = true; glow.X = x; glow.Y = y; glow.Z = z; glow.Size = .5; glow.Alpha = .40 * k; glow.Power = 1.35 * k * (1 + .03 * Math.Sin(t * 9));
        }
    }
}
