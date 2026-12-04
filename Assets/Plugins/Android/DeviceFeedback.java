package com.storybook.game;

import android.content.Context;
import android.os.Build;
import android.os.VibrationEffect;
import android.os.Vibrator;
import android.speech.tts.TextToSpeech;
import com.unity3d.player.UnityPlayer;
import java.util.Locale;

public final class DeviceFeedback {
    private static TextToSpeech tts;
    private static String pendingText;
    private static boolean ready;

    private DeviceFeedback() { }

    public static synchronized void speak(String text) {
        if (tts == null) {
            Context context = UnityPlayer.currentActivity.getApplicationContext();
            tts = new TextToSpeech(context, status -> {
                synchronized (DeviceFeedback.class) {
                    ready = status == TextToSpeech.SUCCESS;
                    if (ready) {
                        tts.setLanguage(Locale.getDefault());
                        if (pendingText != null) {
                            tts.speak(pendingText, TextToSpeech.QUEUE_FLUSH, null, "storybook-narration");
                            pendingText = null;
                        }
                    }
                }
            });
        }
        if (!ready) { pendingText = text; return; }
        tts.speak(text, TextToSpeech.QUEUE_FLUSH, null, "storybook-narration");
    }

    public static synchronized void stopSpeech() {
        pendingText = null;
        if (tts != null) tts.stop();
    }

    public static void vibrate() {
        Context context = UnityPlayer.currentActivity;
        Vibrator vibrator = (Vibrator) context.getSystemService(Context.VIBRATOR_SERVICE);
        if (vibrator == null || !vibrator.hasVibrator()) return;
        if (Build.VERSION.SDK_INT >= 26)
            vibrator.vibrate(VibrationEffect.createOneShot(24, 70));
        else
            vibrator.vibrate(24);
    }
}
