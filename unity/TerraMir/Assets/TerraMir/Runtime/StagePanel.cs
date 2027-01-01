// Step U713: the sheet of a new stage of the campaign, and of the feast at its end: the reward, what has been opened, each with its picture and a button that leads
// to it, and paper confetti over the map. Before, one message of a few seconds told it all. It waits until nothing is being placed or dug.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        bool stageOpen; int stageNew, stageShown; float stageAt, stageFrom; Vector2 stageScroll; System.Collections.Generic.List<Milestone> stageRows;

        void StageTurn()
        {
            if (!stageOpen) foundK = 0; if (stageNew == 0 || foundK > 0 || !Greets || Rig.Walk != null || Time.unscaledTime < stageAt || Placing || fingerDown || Works.Op != null || brOp != null || stOp != null || View.Photo || helloOpen || welcomeOpen || journalOpen || tradeOpen || shipOpen || decorOpen || shopOpen || finaleOpen || howOpen || moveOpen) return;
            stageShown = stageNew; stageNew = 0; stageRows = Milestones.Of(View.Sites, stageShown); stageOpen = true; stageScroll = Vector2.zero; stageFrom = Time.unscaledTime; campaignOpen = stocksOpen = settingsOpen = false; SoundView.Now?.Sounds.Hello(); View.SaveNow();
        }

        void DrawStage(float u, float left, float right, float top, float bottom)
        {
            bool prize = stageShown < Milestones.FEAST; float step = 56 * u, total = (stageRows.Count + (prize ? 1 : 0)) * step + 4 * u;
            if (!(SheetOf(prize ? "Новый этап" : "Праздник архипелага", 600 * u, total, left, right, top, bottom, u, ref stageOpen, prize ? IslandCampaign.Chapters[stageShown] : "Впереди свободная игра") is Rect view)) return; float wide = Inner(view, total, u), y = 0; Draw(view, ref stageScroll, 0, total); stageScroll = GUI.BeginScrollView(view, stageScroll, new Rect(0, 0, wide, total));
            if (prize) { SheetRow(new Rect(0, y, wide, 50 * u), IslandUI.Coin(), "Награда", "+" + stageShown * 4 + " " + IslandCampaign.CoinWord(stageShown * 4) + " и +" + AmberShop.StageAmber + " янтаря", -1, "", true, true, u); y += step; }
            foreach (var m in stageRows)
            {
                string act = m.To == Milestone.Go.Build ? "Построить" : m.To == Milestone.Go.Leisure ? "Выбрать" : m.To == Milestone.Go.Map ? "На карту" : m.To == Milestone.Go.Ground ? "Попробовать" : m.To == Milestone.Go.Aims ? "Цели" : m.To == Milestone.Go.Notebook ? "Открыть" : "";
                bool hit = SheetRow(new Rect(0, y, wide, 50 * u), AnyPicture(m.Picture), m.Name, m.Note, -1, act, true, false, u); y += step; if (!hit) continue; stageOpen = false; SetEarth(false); clearMode = false; selB = null;
                if (m.To == Milestone.Go.Build) GoalPlace(m.Kind); else if (m.To == Milestone.Go.Ground) SetEarth(true); else if (m.To == Milestone.Go.Notebook) OpenBook();
                else OpenCampaign(m.To == Milestone.Go.Leisure ? 1 : m.To == Milestone.Go.Map ? 2 : 0); break;
            }
            GUI.EndScrollView(); Confetti(Time.unscaledTime - stageFrom, u);
        }

        static readonly Color[] PAPER = { new Color(.93f, .36f, .28f), new Color(1f, .80f, .30f), new Color(.16f, .55f, .58f), new Color(.98f, .96f, .88f), new Color(.45f, .72f, .33f) };
        // slips of paper that fall and turn over for five seconds
        void Confetti(float t, float u)
        {
            if (t > 5.5f || Event.current.type != EventType.Repaint) return; var was = GUI.color; float w = Screen.width, h = Screen.height;
            for (int k = 0; k < 64; k++)
            {
                float a = Mathf.Repeat(k * .6180340f, 1), b = Mathf.Repeat(k * .7548777f, 1), y = (t - b * 1.6f) * (.26f + .16f * a); if (y < 0 || y > 1.05f) continue; float turn = Mathf.Sin(t * (3 + 3 * a) + k), sway = Mathf.Sin(t * (1.1f + b) + k * 2) * 18 * u, size = (7 + 5 * b) * u;
                var c = PAPER[k % PAPER.Length]; if (turn < 0) c *= .82f; c.a = Mathf.Clamp01((5.5f - t) * 1.2f); GUI.color = c; GUI.DrawTexture(new Rect(a * w + sway - size * .5f, y * h - size, size, Mathf.Max(1.5f * u, size * 1.4f * Mathf.Abs(turn))), Texture2D.whiteTexture);
            }
            GUI.color = was;
        }
    }
}
