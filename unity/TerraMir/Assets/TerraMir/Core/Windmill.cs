// The windmill (step U89), the prototype's B.windmill and version 69's updateWindmill without its creak: a big building
// (4×4) after a farm and 16 residents; when it is finished every delivery of food from the farms brings 1 more (Folk's
// deposit), and on top of its tower the cap turns slowly to face the wind (toward wind.a + π, a quarter of the gap a
// second; the first time at once) while the sails spin faster in a stronger wind and higher up: (.3 + 1.7·s)·(1 + .12·
// max(0, level − 2)) radians a second. The cap stands at (−.3, 2.1, −.4) from the building's origin, the sails .66 in
// front of it and .22 higher. They are not drawn while its land is under the clouds. A strong wind (s > .75) goes into
// the chronicle once (windmill69).
using System;

namespace TerraMir.Core
{
    public sealed class Windmill : IHeard
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public Func<double, double, double> Far { get; set; }
        public Func<double> Zoom { get; set; }
        public const double CAP_X = -.3, CAP_Y = 2.1, CAP_Z = -.4, SAIL_OUT = .66, SAIL_UP = .22;
        public const string READY = "Ветряная мельница готова: она поворачивает крылья к ветру, а каждая доставка еды с ферм теперь даёт на 1 больше";

        public double Yaw = double.NaN;   // wmYaw: null until the first frame it is seen
        public double Spin;               // wmSpin: the sails' turn
        public Wind Wind = new Wind();
        public Func<string, bool> ChronOnce;
        public double Faces = double.NaN; // step U1216: while the mill is looked into the cap turns so that the sails are seen behind it (Runtime/MillSection); NaN: into the wind
        double creak;                     // wmCreak
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Windmill(LandShape land, Lands lands, Construction sites) { this.land = land; this.lands = lands; this.sites = sites; }

        // buildings.findIndex(b => b.t === 'windmill' && b.done && !b.ruin), and its mesh visible
        public Building Seen()
        {
            var b = sites.List.Find(x => x.T == "windmill" && x.Done && !x.Ruin);
            if (b == null) return null;
            int k = land.Region[land.Idx(b.I, b.J)];
            return k != 0 && !lands.LandOpen(k) ? null : b;
        }

        // updateWindmill(dt): the cap toward the wind, the sails round; the windmill drawn this frame, or null
        public Building Update(double dt)
        {
            var b = Seen();
            if (b == null) return null;
            double want = double.IsNaN(Faces) ? Wind.A + Math.PI : Faces;
            if (double.IsNaN(Yaw)) Yaw = want;
            double da = want - Yaw;
            while (da > Math.PI) da -= 6.283;
            while (da < -Math.PI) da += 6.283;
            Yaw += da * Math.Min(1, dt * (double.IsNaN(Faces) ? .25 : 1.1));
            Spin += (.3 + 1.7 * Wind.S) * (1 + .12 * Math.Max(0, land.Heights[land.Idx(b.I, b.J)] - 2)) * dt;
            if (Wind.S > .75) ChronOnce?.Invoke("windmill69");
            if (Tone != null && (creak -= dt) <= 0) { creak = 7 + Voice.Luck() * 9; if (Wind.S > .3 && this.By(b.I + 1 + CAP_X, b.J + 1 + CAP_Z, 12, 45)) this.Beep(95, .35, .006, "sawtooth", 80); }
            return b;
        }

        // where the cap and the sails' hub stand, in prototype coordinates, from the building's origin (bldWorld)
        public void Cap(double[] o, out double x, out double y, out double z) { x = o[0] + CAP_X; y = o[1] + CAP_Y; z = o[2] + CAP_Z; }
        public void Hub(double[] o, out double x, out double y, out double z)
        {
            Cap(o, out double ax, out double ay, out double az);
            x = ax + Math.Sin(Yaw) * SAIL_OUT; y = ay + SAIL_UP; z = az + Math.Cos(Yaw) * SAIL_OUT;
        }
    }
}
