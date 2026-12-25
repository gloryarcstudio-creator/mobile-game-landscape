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
#else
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
