using UnityEngine;

internal static class MobileSettings
{
    private const string FrameRateKey = "mobile.frameRate";
    private static bool visible;
    private static GUIStyle label;

    public static void Apply()
    {
        int saved = PlayerPrefs.GetInt(FrameRateKey, 30);
        Application.targetFrameRate = saved == 60 ? 60 : 30;
    }

    public static bool Draw()
    {
        if (GUI.Button(new Rect(780, 15, 190, 55), "Settings")) visible = !visible;
        if (!visible) return false;
        GUI.Box(new Rect(15, 85, 970, 500), "");
        if (label == null) label = new GUIStyle(GUI.skin.label) { fontSize = 24, wordWrap = true };
        GUI.Label(new Rect(45, 120, 890, 80), "Frame rate affects battery use and animation smoothness.", label);
        GUI.Label(new Rect(45, 220, 890, 60), "Current target " + Application.targetFrameRate + " fps", label);
        if (GUI.Button(new Rect(45, 320, 380, 85), "Battery saver / 30 fps")) Save(30);
        if (GUI.Button(new Rect(470, 320, 380, 85), "Smooth / 60 fps")) Save(60);
        if (GUI.Button(new Rect(45, 450, 380, 70), "Back")) visible = false;
        return true;
    }

    public static bool Visible => visible;

    private static void Save(int frameRate)
    {
        PlayerPrefs.SetInt(FrameRateKey, frameRate);
        PlayerPrefs.Save();
        Apply();
    }
}
