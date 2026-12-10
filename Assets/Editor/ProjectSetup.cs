using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace PortfolioSetup
{
    [InitializeOnLoad]
    internal static class ProjectSetup
    {
        static ProjectSetup() => EditorApplication.delayCall += Configure;

        private static void Configure()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            PlayerSettings.productName = "Rootbound Defense";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.shabydev.rootbounddefense");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        }
    }
}
