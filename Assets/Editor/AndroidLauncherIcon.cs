#if UNITY_ANDROID
using System.IO;
using UnityEditor.Android;
using UnityEditor.Build;

namespace CartoonInsectJigsaw.Editor
{
    // Reuse the artwork generated for the legacy launcher icon.
    internal sealed class AndroidLauncherIcon : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 0;

        public void OnPostGenerateGradleAndroidProject(string unityLibraryPath)
        {
            string launcherResources = Path.GetFullPath(Path.Combine(
                unityLibraryPath, "..", "launcher", "src", "main", "res"));
            string adaptiveDirectory = Path.Combine(launcherResources, "mipmap-anydpi-v26");
            string adaptiveIcon = Path.Combine(adaptiveDirectory, "app_icon.xml");
            // Preserve adaptive layers assigned in Player Settings.
            if (File.Exists(adaptiveIcon) && !File.ReadAllText(adaptiveIcon).Contains("@drawable/jigsaw_icon_art"))
                return;

            string legacyArtwork = Path.Combine(launcherResources, "mipmap-xxxhdpi", "app_icon.png");
            if (!File.Exists(legacyArtwork))
                throw new BuildFailedException("The Android launcher icon is missing its Unity artwork.");

            string foregroundDirectory = Path.Combine(launcherResources, "drawable-nodpi");
            Directory.CreateDirectory(foregroundDirectory);
            File.Copy(legacyArtwork, Path.Combine(foregroundDirectory, "jigsaw_icon_art.png"), true);

            string drawableDirectory = Path.Combine(launcherResources, "drawable");
            Directory.CreateDirectory(drawableDirectory);
            File.WriteAllText(Path.Combine(drawableDirectory, "jigsaw_icon_green.xml"),
                @"<shape xmlns:android=""http://schemas.android.com/apk/res/android"">
    <solid android:color=""#2F8814"" />
</shape>");

            Directory.CreateDirectory(adaptiveDirectory);
            File.WriteAllText(adaptiveIcon,
                @"<adaptive-icon xmlns:android=""http://schemas.android.com/apk/res/android"">
    <background android:drawable=""@drawable/jigsaw_icon_green"" />
    <foreground>
        <inset android:drawable=""@drawable/jigsaw_icon_art"" android:inset=""20%"" />
    </foreground>
</adaptive-icon>");
        }
    }
}
#endif
