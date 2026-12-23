// The stage (step U62), the prototype's balFolk, danceFolk and updateStages without the tune. A resident plays the
// balalaika on the stool (22..32 s), swaying to it; up to two neighbours dance before the stage (9..16 s), in turns
// stamping (turning this way and that), spinning round and squatting, and hop while they dance. A dancer with no music
// stops soon. The first dance is told (chronOnce bal1), and later ones near the camera now and then (every 80 s at most).
// The balalaika lies on the stool when no one plays. The places are in Core/Folk.
using System;

namespace TerraMir.Core
{
    public sealed class Stage : IHeard
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public Func<double, double, double> Far { get; set; }
        public Func<double> Zoom { get; set; }
        public const string TOAST = "Житель играет на балалайке, а соседи пляшут";

        public double BalDance, BalSay;                  // balDance: seconds danced in all; balSay: till the next toast may come
        public Func<int, bool> NearCam;                  // nearCam(c)
        public event Action<string, float> Toast;
        static readonly int[] BAL_TUNE = { 440, 440, 494, 523, 587, 523, 494, 440, 392, 440, 494, 440, 392, 349, 330, 0, 330, 392, 440, 494, 523, 494, 440, 392, 349, 392, 440, 392, 349, 330, 294, 0 };
        int note; double noteT;                          // balNote, balNT: the balalaika's tune
        readonly Folk folk; readonly Lands lands;

        public Stage(Folk folk, Lands lands)
        {
            this.folk = folk; this.lands = lands;
            folk.BalFolk = BalFolk; folk.DanceFolk = DanceFolk;
        }

        // the resident playing on the stage of cell c, if any
        public Folk.Person Player(int c) => folk.People.Find(o => o.Rest && o.Bal && o.RestC == c);

        // balFolk(f, dt, t)
        public void BalFolk(Folk.Person f, double dt, double t)
        {
            f.RotZ = Math.Sin(t * 2.4 + f.Ph) * .06; f.RotX = .06;
        }

        // danceFolk(f, dt, t)
        public void DanceFolk(Folk.Person f, double dt, double t)
        {
            int c = f.RestC;
            f.RotX = 0; f.SitY = 0; f.RotZ = 0;
            if (Player(c) == null) { f.Dance = false; f.Rot = f.BBase; f.Wait = Math.Min(f.Wait, 1.5); return; }
            double u = t * .45 + f.Ph * .3; int ph = (int)Math.Floor(u % 3); BalDance += dt;
            if (ph == 0) { f.Dance = true; f.Rot = f.BBase + Math.Sin(t * 3 + f.Ph) * .35; }
            else if (ph == 1) { f.Dance = true; f.Rot = f.BBase + (u % 1) * 12.566; }
            else { f.Dance = false; f.SitY = -.05 + Math.Abs(Math.Sin(t * 8 + f.Ph)) * .05; f.RotX = Math.Sin(t * 8 + f.Ph) * .14; f.Rot = f.BBase; }
        }

        // updateStages: music with dancers is told
        public void Update(double dt)
        {
            foreach (int c in folk.CellsOf(Folk.T_STAGE))
            {
                if (lands.Hidden(c) || Player(c) == null) continue;
                if (!folk.People.Exists(o => o.Rest && o.BDn && o.RestC == c)) continue;
                bool first = folk.ChronOnce("bal1");
                if (first || NearCam != null && NearCam(c) && BalSay <= 0) { BalSay = 80; Toast?.Invoke(TOAST, 3.4f); }
            }
            if (BalSay > 0) BalSay -= dt;
            if (Tone == null || !folk.People.Exists(o => o.Rest && o.Bal && this.By(o.X, o.Z, 12, 40)) || (noteT -= dt) > 0) return;
            noteT = .2; int fq = BAL_TUNE[note++ % BAL_TUNE.Length];
            if (fq != 0) { this.Beep(fq, .11, .011, "triangle"); this.Beep(fq, .08, .007, "triangle", fq, .08); }
            if (note % 4 == 1) this.Beep(fq != 0 ? fq / 2.0 : 220, .2, .007, "triangle");
        }
    }
}
