// The preview is editor-only and does not write unlocked regions to a save.
using UnityEditor;
using UnityEngine;
namespace TerraMir.Setup
{
    [InitializeOnLoad]
    public static class ArtReview445
    {
        static ArtReview445() { EditorApplication.playModeStateChanged += Changed; }
        [MenuItem("TerraMir/Играть в U455", false, 1)]
        static void Play() { SessionState.SetBool("TerraMir.District447", false); SessionState.SetBool("TerraMir.ArtReview445",false); ShowGame(); if(!EditorApplication.isPlaying) EditorApplication.isPlaying=true; }
        [MenuItem("TerraMir/Осмотр всей карты — без сохранения", false, 2)]
        static void Inspect()
        {
            StartPreview(-1);
        }

        static void StartPreview(int place)
        {
            SessionState.SetInt("TerraMir.PreviewPlace",place);
            SessionState.SetBool("TerraMir.ArtReview445",true);
            ShowGame();
            if(!EditorApplication.isPlaying) EditorApplication.isPlaying=true;
            else Reveal();
        }
        [MenuItem("TerraMir/Показать готовый квартал", false, 2)]
        static void District()
        {
            SessionState.SetBool("TerraMir.ArtReview445", false);
            SessionState.SetBool("TerraMir.District447", true);
            ShowGame();
            EditorApplication.isPlaying = true;
        }

        [MenuItem("TerraMir/Показать готовый квартал", true)]
        static bool CanShowDistrict() => !EditorApplication.isPlayingOrWillChangePlaymode;

        static void Changed(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredEditMode)
            {
                SessionState.SetBool("TerraMir.District447", false);
                SessionState.SetBool("TerraMir.ArtReview445", false);
            }
            if(state!=PlayModeStateChange.EnteredPlayMode) return;
            EditorApplication.delayCall += () =>
            {
                ShowGame();
                if (SessionState.GetBool("TerraMir.ArtReview445",false)) Reveal();
                else if (SessionState.GetBool("TerraMir.District447",false))
                {
                    var rig = Object.FindFirstObjectByType<CameraRig>();
                    if (rig == null) return;
                    rig.tx = 13.09f;
                    rig.tz = 14.41f;
                    rig.yaw = .90f;
                    rig.pitch = .70f;
                    rig.dist = 23.86f;
                    rig.Apply();
                }
            };
        }
        static void ShowGame() { EditorApplication.ExecuteMenuItem("Window/General/Game"); }
        static void Reveal()
        {
            var view=Object.FindFirstObjectByType<LandView>();
            if(view==null || view.Lands==null) return;
            if (!view.IsArtPreview) view.SaveNow();
            view.EnterArtPreview();
            var rig=Object.FindFirstObjectByType<CameraRig>();
            if (rig!=null)
            {
                switch (SessionState.GetInt("TerraMir.PreviewPlace",-1))
                {
                    case 0: rig.FlyTo(15,86,17); break;
                    case 1: rig.FlyTo(42,57,15.5f); break;
                    case 2: rig.FlyTo(19,55,17); break;
                    default: rig.FlyTo(35,145,78); break;
                }
            }
            Debug.Log("U455: осмотр без сохранения. Все регионы открыты только на этот запуск. Для обычной игры остановите Play и выберите TerraMir → Играть в U455.");
        }
        [MenuItem("TerraMir/Биомы/Пальмовая поляна")]
        static void PalmClearing() => StartPreview(0);
        [MenuItem("TerraMir/Биомы/Каменный перевал")]
        static void RockyPass() => StartPreview(1);
        [MenuItem("TerraMir/Биомы/Снежная долина")]
        static void SnowValley() => StartPreview(2);

        const string CompareMenu = "TerraMir/Сравнить графику _F8";

        [MenuItem(CompareMenu, false, 6)]
        static void CompareLook()
        {
            var look = Object.FindFirstObjectByType<IslandLook>();
            if (look != null) look.Toggle();
        }

        [MenuItem(CompareMenu, true)]
        static bool CanCompareLook()
        {
            if (!EditorApplication.isPlaying) return false;
            var look = Object.FindFirstObjectByType<IslandLook>();
            return look != null && look.Available;
        }

        [MenuItem("TerraMir/Осмотр — Синий пролив", false, 3)]
        static void Home() { var r=Object.FindFirstObjectByType<CameraRig>(); if(r!=null) r.FlyTo(12f,16.5f,29.5f); }
        [MenuItem("TerraMir/Осмотр — снежные берега", false, 4)]
        static void Snow() { var r=Object.FindFirstObjectByType<CameraRig>(); if(r!=null) r.FlyTo(24,56,48); }
        [MenuItem("TerraMir/Осмотр — вулкан", false, 5)]
        static void Volcano() { var r=Object.FindFirstObjectByType<CameraRig>(); if(r!=null) r.FlyTo(44,115,38); }
    }
}
