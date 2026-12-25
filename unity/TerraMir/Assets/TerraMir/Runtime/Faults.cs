// Step U840: what went wrong while the game ran, and the few lines for a report (the page's «Скопировать сведения для отзыва»): the version, the phone, the pace, the state of the settlement.
// Nothing is sent anywhere: the player copies the text and pastes it where they write. The settlement's name is not in it.
using System.Collections.Generic;
using System.Text;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public static class Faults
    {
        const int KEPT = 6; static readonly List<(string What, int Times)> all = new List<(string, int)>(); static int more; static bool heard;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Hear() { if (heard) return; heard = true; Application.logMessageReceived += Note; }

        public static void Note(string what, string where, LogType kind)
        {
            if (kind != LogType.Exception && kind != LogType.Error && kind != LogType.Assert) return; int end = where != null ? where.IndexOf('\n') : -1; string line = Cut(what, 160) + (string.IsNullOrEmpty(where) ? "" : " · " + Cut(end > 0 ? where.Substring(0, end) : where, 140));
            for (int k = 0; k < all.Count; k++) if (all[k].What == line) { all[k] = (line, all[k].Times + 1); return; } if (all.Count < KEPT) all.Add((line, 1)); else more++;
        }
        static string Cut(string s, int most) { s = (s ?? "").Replace('\n', ' ').Trim(); return s.Length > most ? s.Substring(0, most) + "…" : s; }

        public static string Report(LandView view)
        {
            var s = new StringBuilder(); var town = view.Sites; int homes = town.HouseN();
            s.Append("Синий пролив, версия ").Append(EarthTool.Cycle).Append("\nТелефон: ").Append(SystemInfo.deviceModel).Append(", ").Append(SystemInfo.operatingSystem).Append(", память ").Append(SystemInfo.systemMemorySize).Append(" МБ, ядер ").Append(SystemInfo.processorCount);
            s.Append("\nГрафика: ").Append(SystemInfo.graphicsDeviceName).Append(", ").Append(SystemInfo.graphicsDeviceVersion).Append("\nЭкран ").Append(Screen.width).Append("×").Append(Screen.height).Append(", качество: ").Append(IslandQuality.Label);
            if (IslandQuality.Auto && IslandQuality.Keeper.Taken != Easing.None) s.Append(" (").Append(IslandQuality.Keeper.Taken).Append(")"); s.Append(", чёткость ").Append(Mathf.RoundToInt(IslandQuality.Sharpness * 100)).Append("%");
            s.Append("\nКадров в секунду: ").Append(PaceView.PerSecond).Append(", в худшие две секунды ").Append(PaceView.Slowest);
            s.Append("\nМир: ").Append(town.Campaign.Active ? "этап " + town.Campaign.Stage + ", " : "").Append("домов ").Append(homes).Append(", зданий ").Append(town.List.Count).Append(", жителей ").Append(view.Folk.People.Count).Append(", в игре ").Append(Journal.PlayText(view.Folk.Journal.PlayT));
            s.Append("\nОшибок: ").Append(all.Count == 0 ? "нет" : ""); foreach (var (what, times) in all) s.Append("\n• ").Append(times > 1 ? times + " раз: " : "").Append(what); if (more > 0) s.Append("\n• и ещё ").Append(more); return s.ToString();
        }
    }
}
