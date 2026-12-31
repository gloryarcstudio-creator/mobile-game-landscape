// Step U1228: the tea house as a place to visit (Runtime/YardPanel): its three tables and the samovar on the counter, while the tea is served (Core/Tealife).
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Teaview : Yardview
    {
        public const int URN = Teahouse.TABLES; readonly Tealife tea;
        public Teaview(LandView view, Building b)
        {
            At = b; tea = view.Tealife; Hint = "Коснитесь столика или самовара, чтобы подойти ближе"; Times = "TerraMir.Teatimes"; Names = new[] { "Столик под зонтом", "Дальний столик", "Столик у цветов", "Самовар" }; Goes = new[] { "К столику", "К дальнему", "К цветам", "К самовару" }; All = "Вся чайная"; Sides = new[] { .24, .10, .74, -.30, -.50 }; Tilts = new[] { .33, .33, .33, .33, .33 };
        }
        public override double[] Seen(int k) => k < 0 ? new[] { .06, .40, .30 } : k == URN ? new[] { Teahouse.URNAT[0], .33, .330 } : new[] { Teahouse.TABLE[k][0], .33, Teahouse.TABLE[k][1] };
        public override float Wide(int k, bool upright) => k < 0 ? upright ? .95f : .68f : .27f;
        public override string Says(int k) => tea.Told(k);
        public override IEnumerable<Folk.Person> People(int k) { foreach (var a in tea.Actors) if (a.St != "way" && (k < 0 || (k == URN ? a.Keeps : a.Seat >= 0 && Teahouse.TableOf(a.Seat) == k))) yield return a.F; }
        public override void Watched(bool on) { tea.Watched = on; if (on && !tea.On) tea.Start(); }
    }
}
