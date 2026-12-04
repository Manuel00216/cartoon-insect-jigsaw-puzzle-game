using System;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;

namespace CartoonInsectJigsaw
{
    internal sealed class StorybookNarration
    {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        private object windowsVoice;
        private Type windowsVoiceType;
#endif

        internal void Speak(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var bridge = new AndroidJavaClass("com.storybook.game.DeviceFeedback");
                bridge.CallStatic("speak", text);
            }
            catch (Exception exception) { Debug.LogWarning("Narration is unavailable: " + exception.Message); }
#elif UNITY_IOS && !UNITY_EDITOR
            SpeakIos(text);
#elif UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            try
            {
                windowsVoiceType ??= Type.GetTypeFromProgID("SAPI.SpVoice");
                if (windowsVoiceType == null) return;
                windowsVoice ??= Activator.CreateInstance(windowsVoiceType);
                windowsVoiceType.InvokeMember("Speak", BindingFlags.InvokeMethod, null, windowsVoice,
                    new object[] { text, 1 });
            }
            catch (Exception exception) { Debug.LogWarning("Narration is unavailable: " + exception.Message); }
#endif
        }

        internal void Stop()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var bridge = new AndroidJavaClass("com.storybook.game.DeviceFeedback");
                bridge.CallStatic("stopSpeech");
            }
            catch (Exception) { }
#elif UNITY_IOS && !UNITY_EDITOR
            StopIosSpeech();
#elif UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            try
            {
                if (windowsVoiceType != null && windowsVoice != null)
                    windowsVoiceType.InvokeMember("Speak", BindingFlags.InvokeMethod, null, windowsVoice,
                        new object[] { string.Empty, 3 });
            }
            catch (Exception) { }
#endif
        }

        internal void Dispose()
        {
            Stop();
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            if (windowsVoice != null && Marshal.IsComObject(windowsVoice)) Marshal.ReleaseComObject(windowsVoice);
            windowsVoice = null;
            windowsVoiceType = null;
#endif
        }

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal", EntryPoint = "StorybookSpeak")]
        private static extern void SpeakIos([MarshalAs(UnmanagedType.LPUTF8Str)] string text);

        [DllImport("__Internal", EntryPoint = "StorybookStopSpeech")]
        private static extern void StopIosSpeech();
#endif
    }

    internal static class StorybookDeviceFeedback
    {
        internal static void Vibrate()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var bridge = new AndroidJavaClass("com.storybook.game.DeviceFeedback");
                bridge.CallStatic("vibrate");
            }
            catch (Exception) { }
#elif UNITY_IOS && !UNITY_EDITOR
            VibrateIos();
#endif
        }

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal", EntryPoint = "StorybookVibrate")]
        private static extern void VibrateIos();
#endif
    }
}
