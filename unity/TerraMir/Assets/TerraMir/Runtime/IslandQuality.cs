using TerraMir.Core;
using UnityEngine;
namespace TerraMir
{
    public static class IslandQuality
    {
        const string Key="TerraMir.VisualQuality.U443", EASED="TerraMir.Easing", EASED_BY="TerraMir.Easing.Version";
        const int ECONOMY=0, HIGH=1, AUTO=2;                                    // step U736: on a phone the game finds out by itself what it can afford (Core/Smoothness, PaceView)
        static int Level => PlayerPrefs.GetInt(Key, Application.isMobilePlatform ? AUTO : HIGH);
        public static bool High => Level==HIGH;
        public static bool Auto => Level==AUTO;
        public static event System.Action<bool> Changed;
        public static string Label => High ? "высокая" : Auto ? "авто" : "экономная";
        public static void Choose(int k) { PlayerPrefs.SetInt(Key, k == 0 ? ECONOMY : k == 1 ? AUTO : HIGH); PlayerPrefs.Save(); Apply(); }      // step U840: 0 economical, 1 by itself, 2 high
        public static void Toggle() { PlayerPrefs.SetInt(Key,High?ECONOMY:Auto||!Application.isMobilePlatform?HIGH:AUTO); PlayerPrefs.Save(); Apply(); }

        // what the phone has been found to need; a new version of the game is measured anew
        public static Smoothness Keeper = new Smoothness(PlayerPrefs.GetString(EASED_BY,"")==EarthTool.Cycle ? (Easing)PlayerPrefs.GetInt(EASED,0) : Easing.None);
        public static void Keep() { PlayerPrefs.SetInt(EASED,(int)Keeper.Taken); PlayerPrefs.SetString(EASED_BY,EarthTool.Cycle); PlayerPrefs.Save(); Apply(); }
        static bool Eased(Easing e) => Auto && (Keeper.Taken & e) != 0;
        public static bool Plain => Eased(Easing.Plain);                       // no colour pass over the picture (IslandLook)

        static Vector2Int whole;                                                // the screen's own size, before the picture was made smaller
        public static float Sharpness { get; private set; } = 1;
        static void Size(float s)
        {
            if (!Application.isMobilePlatform || s == Sharpness) return; if (whole.x == 0) whole = new Vector2Int(Screen.width, Screen.height);
            Sharpness = s; Screen.SetResolution(Mathf.RoundToInt(whole.x*s), Mathf.RoundToInt(whole.y*s), true);
        }
        // the part of the screen without the camera's notch, in the same measure as Screen.width, also on a phone that goes on telling it in its own
        public static Rect Safe
        {
            get { var a = Screen.safeArea; if (Sharpness < 1 && (a.xMax > Screen.width*1.02f || a.yMax > Screen.height*1.02f)) { float k = (float)Screen.width/whole.x; a = new Rect(a.x*k, a.y*k, a.width*k, a.height*k); } return a; }
        }

        // step U869: shadows as far as the camera sees the ground and no farther (Core/ShadowReach): before, on a phone they ended 45 units away, in the middle of the usual picture, and from higher up there were none
        static float most=90, reach; public static bool Shades => !Eased(Easing.Shadows);
        public static void Reach(float dist, float pitch, float angle, float aspect)
        {
            float far=(float)ShadowReach.For(dist, pitch, angle, aspect, most); if(far==reach) return; reach=far; QualitySettings.shadowDistance=far;
        }

        // step U879: how often the picture is drawn: half as often while nobody touches the game (Core/Idle, PaceView), except when the player chose the high quality
        public static bool Saving => Level==ECONOMY || (Auto && SystemInfo.batteryStatus==BatteryStatus.Discharging && SystemInfo.batteryLevel is >= 0 and < .2f);
        static bool resting; public static void Rest(bool rests) { resting=rests; Beat(); }
        static void Beat() => Application.targetFrameRate=Eased(Easing.Calm)||(resting&&!High)?30:60;

        public static bool Fine { get; private set; }      // the ground, the walls and the flowers are drawn finer on a walk
        public static void Apply()
        {
            bool high=High, low=Eased(Easing.Shadows);
            QualitySettings.antiAliasing=high?4:2;
            QualitySettings.anisotropicFiltering=AnisotropicFiltering.Enable;
            QualitySettings.shadows=ShadowQuality.All; most=high?150:low?45:110; reach=0; QualitySettings.shadowDistance=Mathf.Min(most,90);
            QualitySettings.shadowCascades=high?2:0; QualitySettings.shadowCascade2Split=.55f;      // the camera looks down: nothing stands in the nearest third
            QualitySettings.shadowResolution=high?ShadowResolution.High:low?ShadowResolution.Low:ShadowResolution.Medium;
            Beat();
            Fine = !(Level==ECONOMY||Eased(Easing.Sharp)); Shader.SetGlobalFloat("_GroundFine", Fine?1:0);      // step U881: grass, sand and rock drawn finer on a walk
            Size(Auto?(float)Keeper.Scale:1);
            Coarse.Cube=high?Coarse.POINTS:Coarse.Sized(Application.isMobilePlatform?Screen.dpi*Sharpness:0, Level==ECONOMY||Eased(Easing.Lean));      // step U1071
            Changed?.Invoke(high);
        }
    }
}
