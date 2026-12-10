using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace RootboundDefense
{
    public static class AndroidBuild
    {
        [MenuItem("Rootbound Defense/Build Android test APK")]
        public static void BuildApk()
        {
            PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity;
            EditorUserBuildSettings.buildAppBundle = false;
            System.IO.Directory.CreateDirectory("Builds");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = "Builds/RootboundDefense.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException("Android build failed. Review the Unity build log.");
        }
    }
}
