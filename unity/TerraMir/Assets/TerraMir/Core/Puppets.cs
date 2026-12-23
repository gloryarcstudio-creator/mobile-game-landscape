// The puppet theatre (step U64), the prototype's pupGet, pupMaster, pupFolk and updatePuppets without their sound; the
// children who come to watch come with the children. The first resident to come hides in the booth and plays (28..38 s,
// not late in the evening; the rain comes with the weather); up to two neighbours watch before it (12..18 s) and laugh
// at the jokes. Petrushka and the bear rise over the booth's screen and play scene after scene of 2.8 s: the opening
// chatter, Petrushka's stick on the bear, the bear hiding and Petrushka hunting for him, a dance together. The first
// show is told (chronOnce pup1), later ones near the camera now and then. The places are in Core/Folk.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Puppets : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const string TOAST = "В кукольном театре представление: Петрушка и мишка";
        public const double BEAT = 2.8;
        static readonly int[] DANCE = { 523, 587, 659, 698, 784, 698, 659, 587 };

        // pupS: how far the puppets are up, the show's time, the scene and its kind, the laughter, whether a joke is played
        public sealed class Show { public double Up, T, Laugh; public int Beat = -1, Kind; public bool On, Hit; public double Sq; }   // Sq: till the next squeak

        public readonly Dictionary<int, Show> PupS = new Dictionary<int, Show>();
        public int Shows, Beats, Laughs;
        public Func<int, bool> NearCam;                  // nearCam(c)
        public event Action<string, float> Toast;
        readonly Folk folk; readonly Lands lands; readonly Random rnd;

        public Puppets(Folk folk, Lands lands, int seed = 41)
        {
            this.folk = folk; this.lands = lands; rnd = new Random(seed);
            folk.PupFolk = PupFolk;
        }

        double R() => rnd.NextDouble();

        // pupGet(c)
        public Show Get(int c)
        {
            if (!PupS.TryGetValue(c, out var S)) { S = new Show(); PupS[c] = S; }
            return S;
        }

        // pupMaster(c): who plays in the booth
        public Folk.Person Master(int c) => folk.People.Find(f => f.Rest && f.Pup == 1 && f.RestC == c);

        // pupFolk(f, dt, t)
        public void PupFolk(Folk.Person f, double dt, double t)
        {
            int c = f.RestC; double r = folk.DecRot(c); var S = Get(c);
            if (f.Pup == 1)
            {
                S.On = true; folk.BanLocal(c, 0, -.15, out f.X, out f.Z); f.Rot = r; f.SitY = 0; f.RotX = 0;
                if (!folk.PupOk()) f.Wait = Math.Min(f.Wait, 1);
                return;
            }
            if (Master(c) == null) { f.Wait = Math.Min(f.Wait, .5); return; }
            f.Rot = r + Math.PI + (f.Pus == 1 ? .25 : -.25);
            f.SitY = S.Laugh > 0 ? Math.Abs(Math.Sin(t * 11 + f.Ph)) * .035 : 0; f.RotX = S.Laugh > 0 ? -.08 : .04;
        }

        // updatePuppets: the puppets rise while someone plays (and sink after), scene follows scene, the jokes make the
        // watchers laugh
        public void Update(double dt)
        {
            foreach (int c in folk.CellsOf(Folk.T_PUPPETS))
            {
                if (lands.Hidden(c)) continue;
                var S = Get(c); bool on = S.On; S.On = false;
                S.Up = Math.Max(0, Math.Min(1, S.Up + (on ? dt * 1.6 : -dt * 2))); S.Laugh = Math.Max(0, S.Laugh - dt);
                if (on)
                {
                    S.T += dt; int b = (int)Math.Floor(S.T / BEAT);
                    if (b != S.Beat)
                    {
                        S.Beat = b; S.Kind = b == 0 ? 0 : (int)Math.Floor(R() * 4); S.Hit = false; Beats++;
                        if (b == 0) { Shows++; if (folk.ChronOnce("pup1") || NearCam != null && NearCam(c) && R() < .3) Toast?.Invoke(TOAST, 3.2f); }
                    }
                }
                else if (S.Up <= 0) { S.T = 0; S.Beat = -1; }
                if (S.Up <= .001) continue;
                double u = S.T % BEAT; bool near = Tone != null && NearCam != null && NearCam(c);
                if (near && S.Kind == 0 && (S.Sq -= dt) <= 0)   // Petrushka's squeaking and the bear's growling
                {
                    S.Sq = .16 + Voice.Luck() * .12;
                    if ((int)Math.Floor(u / .7) % 2 == 0) this.Beep(1250 + Voice.Luck() * 500, .07, .006, "square", 1500 + Voice.Luck() * 400); else this.Beep(260 + Voice.Luck() * 80, .1, .008, "sawtooth", 200);
                }
                else if (near && S.Kind == 3 && (S.Sq -= dt) <= 0) { S.Sq = .4; this.Beep(DANCE[(int)Math.Floor(u / .4) % 8], .3, .007, "triangle"); }
                if (near && !S.Hit && S.Kind == 1 && u >= 1.05) { this.Beep(700, .06, .03, "square", 300); this.Beep(1500, .12, .008, "square", 1900, .08); }
                if (near && !S.Hit && S.Kind == 2 && u >= 1.6) this.Beep(1800, .1, .01, "square", 2400);
                if (S.Kind == 1 && u >= 1.05 && !S.Hit) { S.Hit = true; S.Laugh = 1.6; Laughs++; }        // the stick on the bear
                else if (S.Kind == 2 && u >= 1.6 && !S.Hit) { S.Hit = true; S.Laugh = 1.3; Laughs++; }    // the bear found
            }
        }

        static double Clamp01(double x) => Math.Max(0, Math.Min(1, x));

        // where the puppets are (updatePuppets): Petrushka (a) and the bear (b) across the screen, up, turned, nodding; and
        // how far both have risen over it
        public static void Pose(Show S, double t, out double xa, out double ya, out double ra, out double pa,
                                out double xb, out double yb, out double rb, out double pb, out double lift)
        {
            double u = S.T % BEAT; int k = S.Kind;
            ya = 0; yb = 0; ra = .45; rb = -.45; pa = 0; pb = 0; xa = -.13; xb = .13;
            if (k == 0)   // the chatter: each in turn
            {
                int sp = (int)Math.Floor(u / .7) % 2;
                if (sp == 0) { ya = Math.Abs(Math.Sin(t * 14)) * .025; pa = Math.Sin(t * 9) * .15; }
                else { yb = Math.Abs(Math.Sin(t * 12)) * .025; pb = Math.Sin(t * 8) * .12; }
            }
            else if (k == 1)   // Petrushka's stick: a lunge, the bear knocked back
            {
                double e = u < .8 ? 0 : u < 1.05 ? (u - .8) / .25 : u < 1.3 ? 1 - (u - 1.05) / .25 : 0;
                xa = -.13 + e * .09; pa = e * .6; ra = .45 + e * .9;
                if (u > 1.05) { double q = Clamp01((u - 1.05) / .3) * (1 - Clamp01((u - 1.9) / .5)); pb = -q * 1.1; yb = -q * .05; }
            }
            else if (k == 2)   // the bear hides, Petrushka looks round for him, the bear pops up
            {
                double d = u < .3 ? u / .3 : u < 1.5 ? 1 : u < 1.7 ? 1 - (u - 1.5) / .2 : 0;
                yb = -d * .17; ra = u > .4 && u < 1.6 ? .45 + Math.Sin((u - .4) * 5) * 1.2 : .45;
                if (u > 1.6 && u < 2) ya = Math.Sin((u - 1.6) / .4 * Math.PI) * .07;
            }
            else          // the dance
            {
                double w = Math.Sin(u * Math.PI * 2.5);
                ya = Math.Abs(w) * .03; yb = Math.Abs(Math.Sin(u * Math.PI * 2.5 + 1.6)) * .03; ra = .45 + w * .5; rb = -.45 + w * .5; xa = -.13 + w * .02; xb = .13 + w * .02;
            }
            double s = S.Up; lift = .28 + .22 * s * s * (3 - 2 * s);
        }
    }
}
