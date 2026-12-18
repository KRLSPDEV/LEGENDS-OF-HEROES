using UnityEngine;
using UnityEngine.SceneManagement;
using LegendsOfHeroes.Heroes;

namespace LegendsOfHeroes.Arena
{
    /// <summary>Compact touch-friendly match HUD for the offline 5v5 prototype.</summary>
    public sealed class MatchHUD : MonoBehaviour
    {
        private float matchStartedAt;
        private bool finished;
        private int masteryReward;
        private string result = "";
        private Combatant blueCore;
        private Combatant redCore;
        private GUIStyle panel, heading, small, button;
        private Texture2D mapPixel;
        private PracticeArenaController playerController;
        private void Start()
        {
            matchStartedAt = Time.time;
            FindCores();
            playerController = FindObjectOfType<PracticeArenaController>();
            mapPixel = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            mapPixel.SetPixel(0, 0, Color.white); mapPixel.Apply();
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
            if (finished) return;
            finished = true;
            result = message;
            HeroCombat hero = playerController != null ? playerController.GetComponent<HeroCombat>() : null;
            HeroProgression progression = playerController != null ? playerController.GetComponent<HeroProgression>() : null;
            if (hero != null)
            {
                bool won = message.StartsWith("BLUE");
                int playerLevel = progression != null ? progression.Level : 1;
                masteryReward = HeroMasterySystem.AwardMatch(hero.HeroId, won, Time.time - matchStartedAt, playerLevel);
                Debug.Log("Hero mastery +" + masteryReward + " XP for " + hero.HeroId);
            }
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
            DrawMinimap();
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
            GUI.Label(new Rect(0, Screen.height * .33f + 88f * scale, Screen.width, 30f * scale), "HERO MASTERY  +" + masteryReward + " XP", small);
            float bw = 190f * scale, bh = 48f * scale;
            if (GUI.Button(new Rect((Screen.width - bw) * .5f, Screen.height * .52f, bw, bh), "PLAY AGAIN", button))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }

        private void DrawMinimap()
        {
            if (mapPixel == null) return;
            if (playerController == null) playerController = FindObjectOfType<PracticeArenaController>();
            float scale = Mathf.Clamp(Screen.width / 900f, .72f, 1.15f);
            float size = 166f * scale;
            Rect map = new Rect(Screen.width - size - 12f, 12f, size, size);
            Color previous = GUI.color;
            GUI.color = new Color(.025f,.04f,.075f,.88f);
            GUI.Box(map, GUIContent.none);
            Rect inner = new Rect(map.x + 7f*scale, map.y + 7f*scale, map.width - 14f*scale, map.height - 14f*scale);
            GUI.color = new Color(.12f,.19f,.17f,1f);
            GUI.DrawTexture(inner, mapPixel);
            GUI.color = new Color(.27f,.34f,.29f,1f);
            DrawLane(inner, new Vector3(0,0,-43), new Vector3(-2,0,-25), new Vector3(0,0,0), new Vector3(2,0,25), new Vector3(0,0,43));
            DrawLane(inner, new Vector3(-43,0,-35), new Vector3(-30,0,-30), new Vector3(-18,0,-18), new Vector3(-10,0,0), new Vector3(0,0,10), new Vector3(18,0,18), new Vector3(30,0,30), new Vector3(43,0,35));
            DrawLane(inner, new Vector3(-43,0,35), new Vector3(-30,0,30), new Vector3(-18,0,18), new Vector3(-10,0,0), new Vector3(0,0,-10), new Vector3(18,0,-18), new Vector3(30,0,-30), new Vector3(43,0,-35));
            GUI.color = new Color(.2f,.48f,.75f,.55f);
            Rect river = new Rect(inner.center.x - 2f*scale, inner.y + inner.height*.18f, 4f*scale, inner.height*.64f);
            GUI.DrawTexture(river, mapPixel);

            Combatant[] units = FindObjectsOfType<Combatant>();
            foreach (Combatant unit in units)
            {
                if (unit == null || !unit.IsAlive) continue;
                Color marker;
                float markerSize = 4.5f*scale;
                if (unit.GetComponent<MOBAStructure>() != null)
                {
                    marker = unit.Team == CombatTeam.Blue ? new Color(.2f,.65f,1f) : new Color(1f,.28f,.25f);
                    markerSize = unit.name.Contains("Core") ? 8f*scale : 6f*scale;
                }
                else if (unit.GetComponent<HeroCombat>() != null)
                {
                    marker = unit.Team == CombatTeam.Blue ? Color.cyan : new Color(1f,.35f,.32f);
                    markerSize = 6f*scale;
                }
                else if (unit.GetComponent<MOBAMinion>() != null)
                {
                    marker = unit.Team == CombatTeam.Blue ? new Color(.35f,.72f,1f) : new Color(1f,.55f,.35f);
                    markerSize = 3.5f*scale;
                }
                else if (unit.Team == CombatTeam.Neutral)
                {
                    marker = new Color(.95f,.8f,.28f);
                    markerSize = 5f*scale;
                }
                else continue;
                DrawMapMarker(inner, unit.transform.position, marker, markerSize);
            }

            if (playerController != null)
                DrawMapMarker(inner, playerController.transform.position, Color.white, 8f*scale);

            GUI.color = Color.white;
            GUI.Label(new Rect(map.x + 4f*scale, map.y + map.height - 18f*scale, map.width - 8f*scale, 15f*scale),
                "MAP  •  BLUE / RED / OBJECTIVES", small);
            GUI.color = previous;
        }

        private void DrawLane(Rect map, params Vector3[] points)
        {
            for (int i = 0; i < points.Length - 1; i++)
            {
                Vector2 a = MapPoint(map, points[i]);
                Vector2 b = MapPoint(map, points[i + 1]);
                DrawMapLine(a, b, 3f, new Color(.56f,.58f,.48f,1f));
            }
        }

        private Vector2 MapPoint(Rect map, Vector3 world)
        {
            float x = Mathf.InverseLerp(-50f, 50f, world.x);
            float y = Mathf.InverseLerp(50f, -50f, world.z);
            return new Vector2(map.x + x*map.width, map.y + y*map.height);
        }

        private void DrawMapMarker(Rect map, Vector3 world, Color color, float size)
        {
            Vector2 point = MapPoint(map, world);
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(new Rect(point.x-size*.5f, point.y-size*.5f, size, size), mapPixel);
            GUI.color = previous;
        }

        private void DrawMapLine(Vector2 a, Vector2 b, float thickness, Color color)
        {
            Vector2 delta = b-a;
            float angle = Mathf.Atan2(delta.y, delta.x)*Mathf.Rad2Deg;
            Matrix4x4 previous = GUI.matrix;
            GUIUtility.RotateAroundPivot(angle, a);
            Color old = GUI.color; GUI.color = color;
            GUI.DrawTexture(new Rect(a.x, a.y-thickness*.5f, delta.magnitude, thickness), mapPixel);
            GUI.color = old; GUI.matrix = previous;
        }

        private static string FormatTime(float seconds)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
        }
    }
}