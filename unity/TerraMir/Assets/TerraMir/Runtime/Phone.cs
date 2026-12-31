// Step U720: the phone's own messages, through Unity's package Mobile Notifications. Everything of the package is used in this file only, and only in the
// build for Android. The times are not exact to the minute, which needs no further permission; the messages are gone after the phone is restarted.
using System;
using System.Collections;
using System.Collections.Generic;
using TerraMir.Core;
#if UNITY_ANDROID && !UNITY_EDITOR && !TERRAMIR_STAND
using Unity.Notifications.Android;
#endif

namespace TerraMir
{
    public static class Phone
    {
#if UNITY_ANDROID && !UNITY_EDITOR && !TERRAMIR_STAND
        const string CHANNEL = "ready"; static bool begun;
        public static bool Tells => true;

        static void Begin()
        {
            if (begun) return; begun = true;
            AndroidNotificationCenter.RegisterNotificationChannel(new AndroidNotificationChannel { Id = CHANNEL, Name = "Экспедиции и стройки", Importance = Importance.Default, Description = "Когда закончится то, что идёт по часам" });
        }

        public static void Plan(string title, List<Reminder> all)
        {
            Clear(); if (all.Count == 0) return; Begin();
            foreach (var r in all) AndroidNotificationCenter.SendNotification(new AndroidNotification { Title = title, Text = r.Text, FireTime = DateTimeOffset.FromUnixTimeSeconds(r.At).LocalDateTime, ShouldAutoCancel = true, SmallIcon = "icon_small", LargeIcon = "icon_large", Color = new UnityEngine.Color(.04f, .56f, .75f) }, CHANNEL);   // the pictures: Editor/Brand.cs
        }

        // what was planned and what is shown already
        public static void Clear() => AndroidNotificationCenter.CancelAllNotifications();

        // Android 13 asks the player; before it they are allowed from the start
        public static IEnumerator Ask(Action<bool> told)
        {
            Begin(); var ask = new PermissionRequest(); while (ask.Status == PermissionStatus.RequestPending) yield return null; told(ask.Status == PermissionStatus.Allowed);
        }
        // the phone's page of this game's messages, for one who has refused them
        public static void Settings() => AndroidNotificationCenter.OpenNotificationSettings();

        // step U840: the phone's own list of where a text can be sent
        public static bool Shares => true;
        public static bool Share(string title, string text)
        {
            try
            {
                using (var intent = new UnityEngine.AndroidJavaObject("android.content.Intent", "android.intent.action.SEND")) using (var kinds = new UnityEngine.AndroidJavaClass("android.content.Intent")) using (var unity = new UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    intent.Call<UnityEngine.AndroidJavaObject>("setType", "text/plain"); intent.Call<UnityEngine.AndroidJavaObject>("putExtra", "android.intent.extra.SUBJECT", title); intent.Call<UnityEngine.AndroidJavaObject>("putExtra", "android.intent.extra.TEXT", text);
                    using (var choose = kinds.CallStatic<UnityEngine.AndroidJavaObject>("createChooser", intent, title)) using (var game = unity.GetStatic<UnityEngine.AndroidJavaObject>("currentActivity")) game.Call("startActivity", choose);
                }
                return true;
            }
            catch (Exception e) { UnityEngine.Debug.LogWarning("TerraMir: " + e.Message); return false; }      // then the text is copied instead
        }

        // step U842: a photograph for the phone's gallery. From Android 10 on a game may put a picture of its own there without asking; on an older phone the player makes the picture of the screen
        public static bool Keeps => Gallery; static int sdk;
        public static bool Gallery { get { if (sdk == 0) using (var v = new UnityEngine.AndroidJavaClass("android.os.Build$VERSION")) sdk = v.GetStatic<int>("SDK_INT"); return sdk >= 29; } }
        // where it lies now (a content address), or an exception
        public static string Keep(byte[] jpg, string name)
        {
            using (var unity = new UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer")) using (var game = unity.GetStatic<UnityEngine.AndroidJavaObject>("currentActivity")) using (var files = game.Call<UnityEngine.AndroidJavaObject>("getContentResolver"))
            using (var media = new UnityEngine.AndroidJavaClass("android.provider.MediaStore$Images$Media")) using (var shelf = media.GetStatic<UnityEngine.AndroidJavaObject>("EXTERNAL_CONTENT_URI")) using (var about = new UnityEngine.AndroidJavaObject("android.content.ContentValues"))
            {
                about.Call("put", "_display_name", name); about.Call("put", "mime_type", "image/jpeg"); about.Call("put", "relative_path", "Pictures/Синий пролив");
                using (var at = files.Call<UnityEngine.AndroidJavaObject>("insert", shelf, about)) using (var to = files.Call<UnityEngine.AndroidJavaObject>("openOutputStream", at)) { to.Call("write", (sbyte[])(Array)jpg); to.Call("close"); return at.Call<string>("toString"); }
            }
        }
        // step U1219: whether the gallery still has it: the player may have deleted it there
        public static bool There(string place)
        {
            try { using (var uris = new UnityEngine.AndroidJavaClass("android.net.Uri")) using (var at = uris.CallStatic<UnityEngine.AndroidJavaObject>("parse", place)) using (var unity = new UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer")) using (var game = unity.GetStatic<UnityEngine.AndroidJavaObject>("currentActivity")) using (var files = game.Call<UnityEngine.AndroidJavaObject>("getContentResolver")) using (var from = files.Call<UnityEngine.AndroidJavaObject>("openInputStream", at)) { if (from == null) return false; from.Call("close"); return true; } }
            catch (Exception) { return false; }
        }
        public static bool Send(string place, string title)
        {
            try
            {
                using (var intent = new UnityEngine.AndroidJavaObject("android.content.Intent", "android.intent.action.SEND")) using (var kinds = new UnityEngine.AndroidJavaClass("android.content.Intent")) using (var uris = new UnityEngine.AndroidJavaClass("android.net.Uri")) using (var unity = new UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var at = uris.CallStatic<UnityEngine.AndroidJavaObject>("parse", place))
                {
                    intent.Call<UnityEngine.AndroidJavaObject>("setType", "image/jpeg"); intent.Call<UnityEngine.AndroidJavaObject>("putExtra", "android.intent.extra.STREAM", at); intent.Call<UnityEngine.AndroidJavaObject>("addFlags", 1);      // 1: who gets it may read it
                    using (var choose = kinds.CallStatic<UnityEngine.AndroidJavaObject>("createChooser", intent, title)) using (var game = unity.GetStatic<UnityEngine.AndroidJavaObject>("currentActivity")) game.Call("startActivity", choose);
                }
                return true;
            }
            catch (Exception e) { UnityEngine.Debug.LogWarning("TerraMir: " + e.Message); return false; }
        }
        // step U844: a small push under the finger. The phone's own effects are used, which need no permission and stay away where the player has switched them off for the whole phone
        public static bool Feels => !numb; static bool numb; static int[] pushes;
        public static void Push(Sound.Feel f)
        {
            if (numb) return;
            try
            {
                if (pushes == null) { bool keeps = Gallery; using (var all = new UnityEngine.AndroidJavaClass("android.view.HapticFeedbackConstants")) pushes = new[] { all.GetStatic<int>("CLOCK_TICK"), all.GetStatic<int>("KEYBOARD_TAP"), all.GetStatic<int>(sdk >= 30 ? "CONFIRM" : "VIRTUAL_KEY"), all.GetStatic<int>(sdk >= 30 ? "REJECT" : "LONG_PRESS") }; }
                int what = pushes[(int)f]; using (var unity = new UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer")) using (var game = unity.GetStatic<UnityEngine.AndroidJavaObject>("currentActivity")) game.Call("runOnUiThread", new UnityEngine.AndroidJavaRunnable(() => Shake(what)));
            }
            catch (Exception e) { UnityEngine.Debug.LogWarning("TerraMir: " + e.Message); numb = true; }
        }
        static void Shake(int what)      // on the thread of the phone's own views
        {
            try { using (var unity = new UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer")) using (var game = unity.GetStatic<UnityEngine.AndroidJavaObject>("currentActivity")) using (var window = game.Call<UnityEngine.AndroidJavaObject>("getWindow")) using (var view = window.Call<UnityEngine.AndroidJavaObject>("getDecorView")) view.Call<bool>("performHapticFeedback", what); }
            catch (Exception) { numb = true; }
        }
#else
        public static bool Feels; public static Action<Sound.Feel> Pushed; public static void Push(Sound.Feel f) => Pushed?.Invoke(f);      // the stand counts them
        public static bool Keeps, Gallery = true; public static bool There(string place) => true; public static bool Send(string place, string title) => true;
        public static string Keep(byte[] jpg, string name) { string folder = System.IO.Path.Combine(UnityEngine.Application.persistentDataPath, "photos"); System.IO.Directory.CreateDirectory(folder); string to = System.IO.Path.Combine(folder, name); System.IO.File.WriteAllBytes(to, jpg); return to; }
        public static bool Shares; public static bool Share(string title, string text) => false;
        public static bool Tells;                              // the headless stand sets it to see the sheet and what would be planned
        public static List<Reminder> Planned = new List<Reminder>();
        public static void Plan(string title, List<Reminder> all) => Planned = all;
        public static void Clear() => Planned = new List<Reminder>();
        public static IEnumerator Ask(Action<bool> told) { told(true); yield break; }
        public static void Settings() { }
#endif
    }
}
