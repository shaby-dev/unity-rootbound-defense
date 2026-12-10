using UnityEngine;

namespace RootboundDefense
{
    public sealed class DefenseGame : MonoBehaviour
    {
        private Defense game;
        private bool paused;
        private bool saved;
        private GUIStyle label;

        [RuntimeInitializeOnLoadMethod]
        private static void Launch()
        {
            new GameObject("Rootbound Defense").AddComponent<DefenseGame>();
        }

        private void Awake()
        {
            Application.targetFrameRate = 30;
            var camera = gameObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.04f, .12f, .09f);
        }

        private void OnApplicationPause(bool backgrounded)
        {
            if (backgrounded && game != null) paused = true;
        }

        private void OnGUI()
        {
            if (label == null) label = new GUIStyle(GUI.skin.label) { fontSize = 24, wordWrap = true };
            GUI.skin.button.fontSize = 22;
            Rect safe = Screen.safeArea;
            float scale = Mathf.Min(safe.width / 1000f, safe.height / 600f);
            GUI.matrix = Matrix4x4.TRS(new Vector3(safe.center.x - 500 * scale,
                Screen.height - safe.center.y - 300 * scale, 0), Quaternion.identity, new Vector3(scale, scale, 1));
            GUI.Label(new Rect(30, 20, 950, 55), "ROOTBOUND DEFENSE", label);
            if (game == null)
            {
                GUI.Label(new Rect(30, 100, 920, 180), "Protect the greenhouse for eight rounds. Plant roots for two nutrients. Each plot supports two upgrades. Roots defeat passing threats and return nutrients. Tap Advance round when ready.", label);
                GUI.Label(new Rect(30, 300, 900, 55), "Best score " + PlayerPrefs.GetInt("rootbound.best"), label);
                if (GUI.Button(new Rect(30, 400, 300, 80), "Start game")) Restart();
                return;
            }
            GUI.Label(new Rect(30, 85, 950, 55), $"Round {game.Round}/8    Health {game.Health}    Nutrients {game.Nutrients}", label);
            if (game.Won || game.Lost)
            {
                int score = game.Won ? game.Health * 200 + game.Nutrients * 25 : 0;
                if (!saved)
                {
                    PlayerPrefs.SetInt("rootbound.best", Mathf.Max(score, PlayerPrefs.GetInt("rootbound.best")));
                    PlayerPrefs.Save();
                    saved = true;
                }
                GUI.Label(new Rect(30, 200, 900, 70), game.Won ? "Greenhouse protected! Score " + score : "Greenhouse lost", label);
                if (GUI.Button(new Rect(30, 350, 300, 80), "Retry")) Restart();
                if (GUI.Button(new Rect(360, 350, 300, 80), "Main menu")) game = null;
                return;
            }
            if (paused)
            {
                if (GUI.Button(new Rect(30, 220, 300, 80), "Resume")) paused = false;
                if (GUI.Button(new Rect(360, 220, 300, 80), "Main menu")) game = null;
                return;
            }
            for (int plot = 0; plot < 5; plot++)
            {
                GUI.Label(new Rect(30 + plot * 190, 180, 180, 90), $"Plot {plot + 1}\nThreats {game.ThreatsAt(plot)}", label);
                GUI.enabled = game.Nutrients >= 2 && game.RootsAt(plot) < 2;
                if (GUI.Button(new Rect(30 + plot * 190, 290, 175, 80), "Roots " + game.RootsAt(plot) + "/2\nPlant / upgrade")) game.Plant(plot);
                GUI.enabled = true;
            }
            if (GUI.Button(new Rect(30, 440, 350, 80), "Advance round")) game.Advance();
            if (GUI.Button(new Rect(650, 440, 300, 80), "Pause")) paused = true;
        }

        private void Restart()
        {
            game = new Defense();
            paused = false;
            saved = false;
        }
    }
}
