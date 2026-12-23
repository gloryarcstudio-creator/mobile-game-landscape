// Step U735: the game's own icon, the picture at its start and the sign of its messages, instead of Unity's. The pictures lie in Assets/TerraMir/Brand and are drawn by
// unity/tools/icon. TerraMirSetup calls Apply when it prepares the project, in the editor and in the build on GitHub. A picture that is missing leaves what is there.
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace TerraMir.Setup
{
    static class Brand
    {
        internal const string Dir = "Assets/TerraMir/Brand/";
        static readonly Color SEA = new Color32(0x0A, 0xA6, 0xDC, 255);          // of the picture at the start; Android shows it before the picture is there

        static T Load<T>(string name) where T : Object
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(Dir + name + ".png"); if (a == null) Debug.LogWarning("TerraMir: " + Dir + name + ".png is missing"); return a;
        }

        internal static void Apply()
        {
            Texture2D whole = Load<Texture2D>("icon"), round = Load<Texture2D>("icon-round"), back = Load<Texture2D>("icon-back"), fore = Load<Texture2D>("icon-fore"), sign = Load<Texture2D>("sign");
            var said = new List<string>();
            if (whole != null) { PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { whole }, IconKind.Any); said.Add("icon"); }
            if (whole != null && round != null && back != null && fore != null)
                foreach (var kind in PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.Android))
                {
                    var icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind); if (icons == null || icons.Length == 0) continue;
                    foreach (var i in icons) if (i.maxLayerCount >= 2) i.SetTextures(back, fore); else i.SetTextures(kind.ToString().Contains("ound") ? round : whole);
                    PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons); said.Add(kind + " x" + icons.Length);
                }

            var start = Load<Sprite>("start");
            if (start != null)
            {
                PlayerSettings.SplashScreen.show = true; PlayerSettings.SplashScreen.showUnityLogo = false; PlayerSettings.SplashScreen.animationMode = PlayerSettings.SplashScreen.AnimationMode.Static;
                PlayerSettings.SplashScreen.background = start; PlayerSettings.SplashScreen.backgroundPortrait = null; PlayerSettings.SplashScreen.backgroundColor = SEA; PlayerSettings.SplashScreen.blurBackgroundImage = false; PlayerSettings.SplashScreen.overlayOpacity = 0;
                PlayerSettings.SplashScreen.logos = new[] { PlayerSettings.SplashScreenLogo.Create(2f, null) };       // no logo: the picture alone, two seconds at least
                said.Add("start");
            }
#if UNITY_ANDROID
            if (sign != null && round != null)
            {
                Unity.Notifications.NotificationSettings.AndroidSettings.ClearDrawableResources();
                Unity.Notifications.NotificationSettings.AndroidSettings.AddDrawableResource("icon_small", sign, Unity.Notifications.NotificationIconType.Small);
                Unity.Notifications.NotificationSettings.AndroidSettings.AddDrawableResource("icon_large", round, Unity.Notifications.NotificationIconType.Large);
                said.Add("messages");
            }
#endif
            AssetDatabase.SaveAssets(); Debug.Log("TerraMir brand: " + string.Join(", ", said));
        }
    }
}
