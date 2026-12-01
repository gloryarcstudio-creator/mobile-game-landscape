// The residents' umbrellas (step U80), as the prototype's updateUmbrellas has them: in the rain (k > .3) each resident
// opens its umbrella (1.8 a second) and folds it again (2.2 a second) when the rain stops or it sits in the gazebo; the
// umbrella is in one of seven colours by the resident's place in the list, opening out wide and up (scale u, .4 + .6 u,
// u); 120 at most are drawn. The first time goes into the chronicle (umb1).
namespace TerraMir.Core
{
    public sealed class Umbrellas
    {
        public static readonly int[] UMB_COL = { 0xd9453c, 0x4f86c6, 0xffd166, 0x6fae4f, 0xf28ab0, 0xb58be0, 0x5fc7b5 };
        public const int MAX = 120;

        public int Shown;   // umbMesh.count
        readonly Folk folk;

        public Umbrellas(Folk folk) { this.folk = folk; }

        // updateUmbrellas(dt): on is the rain (weather.cur === 'rain' && weather.k > .3, not in winter)
        public void Update(double dt, bool on)
        {
            int n = 0;
            for (int k = 0; k < folk.People.Count && n < MAX; k++)
            {
                var f = folk.People[k];
                f.Umb = TerraMath.Clamp(f.Umb + (on && !(f.Rest && f.Gz) ? dt * 1.8 : -dt * 2.2), 0, 1);
                if (f.Umb <= .01) continue;
                n++;
            }
            Shown = n;
            if (n > 0 && on) folk.ChronOnce("umb1");
        }

        public static double Rise(double u) => .4 + .6 * u;   // the umbrella's height as it opens (scale y)
    }
}
