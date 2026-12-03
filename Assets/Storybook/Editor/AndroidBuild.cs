using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace CartoonInsectJigsaw.Editor
{
    internal static class AndroidBuild
    {
        public static void Build()
        {
            string[] arguments = Environment.GetCommandLineArgs();
            int outputIndex = Array.IndexOf(arguments, "-buildOutput");
            if (outputIndex < 0 || outputIndex + 1 >= arguments.Length)
                throw new ArgumentException("Pass --output with an APK destination.");

            string output = Path.GetFullPath(arguments[outputIndex + 1]);
            if (!string.Equals(Path.GetExtension(output), ".apk", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("The Android test build must have an .apk extension.");

            string[] scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
            if (scenes.Length == 0) throw new InvalidOperationException("No enabled scene is available for Android.");
            Directory.CreateDirectory(Path.GetDirectoryName(output));

            var previousCompiler = PlayerSettings.GetIl2CppCompilerConfiguration(NamedBuildTarget.Android);
            var previousGeneration = PlayerSettings.GetIl2CppCodeGeneration(NamedBuildTarget.Android);
            bool wasBundle = EditorUserBuildSettings.buildAppBundle;
            bool wasCustomKeystore = PlayerSettings.Android.useCustomKeystore;
            try
            {
                PlayerSettings.SetIl2CppCompilerConfiguration(NamedBuildTarget.Android, Il2CppCompilerConfiguration.Debug);
                PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.Android, Il2CppCodeGeneration.OptimizeSize);
                EditorUserBuildSettings.buildAppBundle = false;
                PlayerSettings.Android.useCustomKeystore = false;
                var result = BuildPipeline.BuildPlayer(scenes, output, BuildTarget.Android, BuildOptions.None);
                if (result.summary.result != BuildResult.Succeeded)
                    throw new InvalidOperationException($"Android build {result.summary.result} with {result.summary.totalErrors} errors.");
                Debug.Log($"Android test APK written to {output}");
            }
            finally
            {
                PlayerSettings.SetIl2CppCompilerConfiguration(NamedBuildTarget.Android, previousCompiler);
                PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.Android, previousGeneration);
                EditorUserBuildSettings.buildAppBundle = wasBundle;
                PlayerSettings.Android.useCustomKeystore = wasCustomKeystore;
            }
        }
    }
}
