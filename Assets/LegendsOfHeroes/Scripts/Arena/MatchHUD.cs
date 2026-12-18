using UnityEngine;
using UnityEngine.SceneManagement;

namespace LegendsOfHeroes.Arena
{
    /// <summary>Compact touch-friendly match HUD for the offline 5v5 prototype.</summary>
    public sealed class MatchHUD : MonoBehaviour
    {
        private float matchStartedAt;
        private bool finished;
        private string result = "";
        private Combatant blueCore;
        private Combatant redCore;
        private GUIStyle panel, heading, small, button;
        private void Start()
        {
            matchStartedAt = Time.time;
            FindCores();
            BuildStyles();
        }
        private void Update()
        {
            if (finished) return;
            if (blueCore == null || redCore == null) FindCores();
            if (blueCore != null && !blueCore.IsAlive) Finish("RED TEAM VICTORY");
            else if (redCore != null && !redCore.IsAlive) Finish("BLUE TEAM VICTORY");
        }
        private void FindCores()
        {
            foreach (Combatant c in FindObjectsOfType<Combatant>())
            {
                if (!c.name.Contains("Core")) continue;
                if (c.Team == CombatTeam.Blue) blueCore = c;
                else if (c.Team == CombatTeam.Red) redCore = c;
            }
        }
        private void Finish(string message)
        {
            finished = true;
            result = message;
        }
        private void BuildStyles()
        {
            panel = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = 15, fontStyle = FontStyle.Bold };
            heading = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 25, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            small = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 13, normal = { textColor = Color.white } };
            button = new GUIStyle(GUI.skin.button) { fontSize = 16, fontStyle = FontStyle.Bold };
        }
        private void OnGUI()
        {
            if (panel == null) BuildStyles();
            float scale = Mathf.Clamp(Screen.width / 900f, .72f, 1.25f);
            float width = 430f * scale;
            float height = 62f * scale;
            Rect top = new Rect((Screen.width - width) * .5f, 8f, width, height);
            GUI.Box(top, GUIContent.none);
            string timer = FormatTime(Time.time - matchStartedAt);
            GUI.Label(new Rect(top.x + 5, top.y + 3, width - 10, 24f * scale), timer + "   •   5v5 PRACTICE", panel);
            float blue = blueCore != null ? blueCore.Health / Mathf.Max(1f, blueCore.MaxHealth) : 0f;
            float red = redCore != null ? redCore.Health / Mathf.Max(1f, redCore.MaxHealth) : 0f;
            GUI.Label(new Rect(top.x + 8, top.y + 29f * scale, width * .48f, 22f * scale), "BLUE CORE  " + Mathf.CeilToInt(blue * 100f) + "%", small);
            GUI.Label(new Rect(top.x + width * .51f, top.y + 29f * scale, width * .46f, 22f * scale), "RED CORE  " + Mathf.CeilToInt(red * 100f) + "%", small);

            MatchEquipmentSystem wallet = FindObjectOfType<MatchEquipmentSystem>();
            if (wallet != null)
                GUI.Box(new Rect(12f, 12f, 126f * scale, 35f * scale), "GOLD  " + wallet.Gold);

            HeroProgression progression = FindObjectOfType<HeroProgression>();
            if (progression != null)
            {
                float x = 12f, y = 55f * scale, w = 176f * scale, h = 48f * scale;
                GUI.Box(new Rect(x, y, w, h), GUIContent.none);
                GUI.Label(new Rect(x + 5f, y + 2f, w - 10f, 19f * scale),
                    "LEVEL " + progression.Level + (progression.Level >= HeroProgression.MaxLevel ? "  MAX" : "  XP " + progression.Experience + "/" + progression.ExperienceToNext), small);
                if (progression.ExperienceToNext > 0)
                {
                    Rect track = new Rect(x + 9f, y + 26f * scale, w - 18f, 9f * scale);
                    GUI.Box(track, GUIContent.none);
                    float fill = Mathf.Clamp01((float)progression.Experience / progression.ExperienceToNext);
                    GUI.DrawTexture(new Rect(track.x + 1f, track.y + 1f, (track.width - 2f) * fill, track.height - 2f), Texture2D.whiteTexture);
                }
            }

            if (!finished) return;
            GUI.Box(new Rect(0, Screen.height * .27f, Screen.width, Screen.height * .42f), GUIContent.none);
            GUI.Label(new Rect(0, Screen.height * .33f, Screen.width, 55f * scale), result, heading);
            GUI.Label(new Rect(0, Screen.height * .33f + 55f * scale, Screen.width, 35f * scale), "Match complete", small);
            float bw = 190f * scale, bh = 48f * scale;
            if (GUI.Button(new Rect((Screen.width - bw) * .5f, Screen.height * .52f, bw, bh), "PLAY AGAIN", button))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
        private static string FormatTime(float seconds)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
        }
    }
}