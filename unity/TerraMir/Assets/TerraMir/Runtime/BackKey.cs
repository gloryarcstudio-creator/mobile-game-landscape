// Android's «Back» (step U647; Escape on a computer): it closes the sheet on top, then drops what waits for «Готово», then leaves the tool,
// then closes the panel; with nothing left to close a second press within 2.5 s saves the valley and leaves the game.
using UnityEngine;
using TerraMir.Core;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        const string LEAVE = "Нажмите «Назад» ещё раз, чтобы выйти из игры. Долина сохранится";
        float leaveUntil = -1;

        void BackKey()
        {
            if (!Input.GetKeyDown(KeyCode.Escape)) return;
            if (Back()) { leaveUntil = -1; SoundView.Now?.Sounds.Tap(); return; }
            if (Application.platform != RuntimePlatform.Android) return;
            if (Time.unscaledTime < leaveUntil) { View.SaveNow(); Application.Quit(); return; }
            leaveUntil = Time.unscaledTime + 2.5f; Toast(LEAVE, false, 2.5f);
        }

        // true: something was closed
        bool Back()
        {
            if (snapsOpen && (View.Photo && !snapOpen || journalOpen && chronOpen)) { if (snapsBig != null) { snapsBig = null; snapsSure = false; } else ShutSnaps(); return true; }      // step U1219
            if (View.Photo) { if (snapOpen) DropPrint(); else SetPhoto(false); return true; }
            if (landing > 0) { EndLanding(); return true; }      // step U1203
            if (shoreK > 0) { EndShore(); return true; }      // step U1205
            if (seekOn) { EndSeek(); return true; }      // step U1278
            if (feastOn) { EndFeast(); return true; }      // step U1209
            if (Rig.Walk != null) { EndStroll(); return true; }      // step U875
            if (finaleOpen) { if (!finaleShown) return true; if (finaleWhole) finaleWhole = false; else if (finaleNaming) finaleNaming = false; else CloseFinale(); return true; }
            if (dayShow) { DayClose(); return true; }      // step U1279
            if (artOn) return ArtBack();      // step U1283
            if (helloOpen) { helloOpen = false; return true; }
            if (stageOpen) { stageOpen = false; return true; }
            if (remindOpen) { Answer(false); return true; }
            if (campaignOpen) { campaignOpen = false; return true; }
            if (shopOpen) { shopOpen = false; return true; }
            if (petOpen) { ClosePet(); return true; }
            if (dressOpen) { CloseWardrobe(); return true; }
            if (lifeOpen) { CloseLife(); return true; }      // step U1212
            if (howOpen || moveOpen) { howOpen = moveOpen = false; return true; }
            if (stocksOpen || settingsOpen) { stocksOpen = settingsOpen = false; resetArm = -1; return true; }
            if (journalOpen)
            {
                if (naming) naming = false; else if (chronOpen && histBig != null) histBig = null; else if (chronOpen) ShutHistory(); else if (bookOpen && albumBig >= 0) albumBig = -1; else if (bookOpen && bookGroup >= 0 && View.Land.ArtRevision >= 455) bookGroup = -1; else if (bookOpen) CloseAlbum(); else journalOpen = false;
                return true;
            }
            if (welcomeOpen) { welcomeOpen = false; return true; }
            if (tradeOpen) { tradeOpen = false; return true; }
            if (shipOpen) { shipOpen = false; return true; }
            if (decorOpen) { decorOpen = false; return true; }
            if (demolishB != null) { demolishB = null; return true; }
            if (Works.Op != null) { fingerDown = false; Works.Rollback(); Works.Cancel(); return true; }
            if (Placing) { if (placeMove != null) StopMoving(); else CancelPlace(); return true; }
            if (brOp != null) { CancelBridge(); return true; }
            if (stOp != null) { CancelStair(); return true; }
            if (pathMode) { SetPath(false); return true; }
            if (bridgeMode) { SetBridge(false); return true; }
            if (stairMode) { SetStair(false); return true; }
            if (moveMode) { SetMove(false); return true; }
            if (decorKind != null) { decorKind = null; return true; }
            if (earthMode) { SetEarth(false); return true; }
            if (clearMode) { clearMode = false; return true; }
            if (buildMode) { SetBuild(false); return true; }
            if (painting && Painting()) { StopPainting(); return true; }      // step U856: back to the card
            if (selB != null || View.Picked != null || View.PickedKid != null) { selB = null; View.Picked = null; View.PickedKid = null; return true; }
            if (dyeing >= 0 && Dyeing(View.PickedCell)) { StopDyeing(); return true; }      // step U867
            return CloseSight();
        }
    }
}
