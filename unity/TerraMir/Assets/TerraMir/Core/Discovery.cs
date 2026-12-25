// Opening the island behind the clouds (step U24), the prototype's afterChange() after the land is changed or a
// building site is laid: once the residents can walk from the hall onto the island with the old garden (regionB),
// over a filled strait or along the shore, the clouds part (found), the settlement gets 10 wood and 10 stone, and a
// toast says so. Later, when the land on the east (regionC) can be walked onto and no house of explorers stands,
// a toast says once a game that its clouds do not part by themselves (hintC). The clouds' parting is CloudView's.
// Step U838: from the watchtower, once it works again, the residents see the far islet with the old observatory (regionD, foundD).
using System;

namespace TerraMir.Core
{
    public sealed class Discovery
    {
        public const string FoundText = "Облака расходятся: вы открыли остров со старым садом. Награда: 10 дерева и 10 камня";
        public const string HintCText = "Облака над восточной землёй сами не расходятся: постройте дом исследователей";

        public const string IsleText = "С башни заметили дальний островок на юге: туман над ним рассеялся. Там стоит старая обсерватория, до неё можно дойти по мосту";
        public const double ISLE = 5;          // so long after the tower is finished

        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Stock stock;
        public bool HintC;                     // not saved: load() starts it false again
        public event Action<string> Toast;

        public Discovery(LandShape land, Lands lands, Construction sites, Stock stock) { this.land = land; this.lands = lands; this.sites = sites; this.stock = stock; }

        // revealIsle(): counted in whole seconds, a game that was saved with its tower standing included
        double second; int seen;
        public void Update(double dt)
        {
            if (lands.FoundD || (second += dt) < 1) return; second = 0;
            if (!sites.WorksAs("tower") || !sites.List.Exists(b => b.T == "obs")) { seen = 0; return; }
            if (++seen < ISLE) return;
            lands.FoundD = true; sites.Folk?.StartFest(10); Toast?.Invoke(IsleText);
        }

        // afterChange(): reachNow = reach(realH), then the island, or the hint about the east
        public void AfterChange()
        {
            var r = sites.Reach();
            if (!lands.Found)
            {
                for (int c = 0; c < land.N; c++)
                    if (lands.RegionB[c] != 0 && r[c] != 0)
                    {
                        lands.Found = true; stock.Wood += 10; stock.Stone += 10;
                        sites.Folk?.StartFest(12);   // step U28
                        Toast?.Invoke(FoundText);
                        break;
                    }
            }
            else if (!lands.FoundC && !HintC && !sites.List.Exists(b => b.T == "explorer"))
            {
                for (int c = 0; c < land.N; c++)
                    if (lands.RegionC[c] != 0 && land.Heights[c] >= 2 && r[c] != 0)
                    {
                        HintC = true;
                        Toast?.Invoke(HintCText);
                        break;
                    }
            }
        }
    }
}
