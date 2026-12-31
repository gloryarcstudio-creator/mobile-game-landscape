// Step U1209 «Новоселье»: a touch on the message of a housewarming (Core/Housewarming) takes the player there: the camera stands low before the new house while the ribbon is cut, the presents are given and the ring
// goes round, and comes back when they part. A touch comes back at once. The words are those of the landing (Runtime/LandingPanel).
// Step U1213: the same for a birthday (Core/BirthdayFeast): the words of the song stand below while they sing, the camera comes nearer when the candles are blown out, and at the end a button leads to the
// page of the one it was all about.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        const float FEASTNAME = 4.2f, STAYS = 3, ASKS = 9; bool feastOn; float feastFrom, feastLeft; Gathering feastOf; Company feastSeat; Vector4 feastHome; GUIStyle songWords; string sungWords = ""; float sungAt;

        bool ShowFeast(Gathering feast)
        {
            if (feast == null || feast.St == "off" || feast.St == "after" && feast is BirthdayFeast || Shown || Rig.Walk != null || View.Photo || Reading || earthMode || clearMode || buildMode || pathMode || bridgeMode || stairMode || Works.Op != null || Placing) return false;
            Rig.Here(); feastHome = new Vector4(Rig.tx, Rig.tz, Rig.dist, Rig.yaw); feastOn = true; feastOf = feast; feastFrom = Time.unscaledTime; feastLeft = -1; sungWords = ""; HushStroll(); feastSeat = new Company { Tower = true, Perched = true, Aside = .34, Closes = true };
            Rig.WalkWith(p => { feast.Middle(out double x, out double y, out double z, out double turn); feastSeat.Set(x, y, z, feast.Broad, y - .4, turn, 0, Time.deltaTime); p[0] = feastSeat.X; p[1] = feastSeat.Y; p[2] = feastSeat.Z; p[3] = turn; }, View.Open, feastSeat); return true;
        }
        void FeastTurn()
        {
            if (!feastOn) return; if (Rig.Walk == null) { feastOn = false; feastSeat = null; return; } if (feastOf.St != "off" && feastOf.St != "after") { feastLeft = -1; return; }
            if (feastLeft < 0) feastLeft = Time.unscaledTime; if (Time.unscaledTime - feastLeft > (Asks != "" ? ASKS : STAYS) || feastOf.St == "off") EndFeast();
        }
        // step U1210: when they part the door stands open: a look at what was given; step U1213: or the page of the one whose day it is; empty: there is nothing to go to
        string Asks => feastOf.St != "after" ? "" : feastOf is BirthdayFeast b ? View.Lives != null && StarThere(b) ? "Рассказ о жителе" : "" : sites != null && feastOf.House is Building house && sites.CanLook(house) ? "Заглянуть в дом" : "";
        bool StarThere(BirthdayFeast b) => b.StarKid ? View.Kids.List.Exists(h => h.K == b.StarK && h.B != null) : b.StarK >= 0 && b.StarK < View.Folk.People.Count;
        void FeastGo() { var of = feastOf; if (of is BirthdayFeast b) { EndFeast(); if (b.StarKid) OpenLife(-1, View.Kids.List.Find(h => h.K == b.StarK)); else OpenLife(b.StarK, null); return; } feastOn = false; feastSeat = null; LookIn(of.House); }
        void EndFeast() { if (!feastOn) return; feastOn = false; feastSeat = null; if (Rig.Walk != null) Rig.WalkEnd(feastHome); }

        void DrawFeast(float u, float left, float right, float top, float bottom)
        {
            string asks = feastLeft >= 0 ? Asks : ""; if (asks != "") { float wide = Mathf.Max(200 * u, W(asks)); if (Button(new Rect((left + right - wide) / 2, bottom - 92 * u, wide, 46 * u), asks)) { FeastGo(); return; } }
            if (feastOf is BirthdayFeast party && party.Greets) { float wide = Mathf.Max(200 * u, W("Поздравить")); if (Button(new Rect((left + right - wide) / 2, bottom - 92 * u, wide, 46 * u), "Поздравить", true)) { party.Greet(); return; } }      // step U1214
            if (Event.current.type != EventType.Repaint) return; float now = Time.unscaledTime - feastFrom; var was = GUI.color; ShownStyles(u); float name = Mathf.Clamp01((now - 1.2f) / .8f) * Mathf.Clamp01((1.2f + FEASTNAME - now) / .8f);
            if (feastOf.Words != sungWords) { sungWords = feastOf.Words; sungAt = Time.unscaledTime; } if (sungWords != "" && now > 1)
            {
                if (songWords == null || songWords.fontSize != Mathf.RoundToInt(25 * u)) songWords = new GUIStyle(landTitle) { fontSize = Mathf.RoundToInt(25 * u) }; Written(new Rect(left, bottom - 84 * u, right - left, 40 * u), sungWords, songWords, Mathf.Clamp01((Time.unscaledTime - sungAt) / .35f), 1.7f * u);
            }
            if (name > 0) Named(feastOf.Title, feastOf.Whose, left, right, top + (bottom - top) * .03f, name, u); if (asks != "") Written(new Rect(left, bottom - 34 * u, right - left, 26 * u), "Коснитесь, чтобы вернуться", landWords, .9f, 1.4f * u); else Skippable(left, right, bottom, Mathf.Clamp01((now - FEASTNAME) / .6f), u); GUI.color = was;
        }
    }
}
