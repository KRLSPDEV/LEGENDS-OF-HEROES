#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using LegendsOfHeroes.UI;
using LegendsOfHeroes.Arena;
using LegendsOfHeroes.Heroes;

namespace LegendsOfHeroes.EditorTools
{
    public static class ProjectSetup
    {
        [MenuItem("Legends of Heroes/Create Lobby Scene")]
        public static void CreateLobbyScene()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
                AssetDatabase.CreateFolder("Assets", "Scenes");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject hub = new GameObject("LEGENDS Hub");
            hub.AddComponent<HubMenuUI>();

            const string path = "Assets/Scenes/Lobby.unity";
            EditorSceneManager.SaveScene(scene, path);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(path, true)
            };

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.companyName = "KRLSPDEV";
            PlayerSettings.productName = "LEGENDS OF HEROES";
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("LEGENDS OF HEROES", "Lobby scene created. Open Assets/Scenes/Lobby.unity and press Play.", "OK");
        }

        [MenuItem("Legends of Heroes/Create Practice Arena Scene")]
        public static void CreatePracticeArenaScene()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
                AssetDatabase.CreateFolder("Assets", "Scenes");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Arena Ground";
            ground.transform.localScale = new Vector3(30f, 1f, 30f);
            ground.transform.position = Vector3.zero;
            ground.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Standard"))
            {
                name = "Arena Ground Material",
                color = new Color(0.16f, 0.22f, 0.19f)
            };

            GameObject lightObject = new GameObject("Arena Key Light");
            Light keyLight = lightObject.AddComponent<Light>();
            keyLight.type = LightType.Directional;
            keyLight.intensity = 1.15f;
            lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
            RenderSettings.ambientLight = new Color(0.48f, 0.52f, 0.6f);

            GameObject cameraObject = new GameObject("Practice Camera");
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 58f;
            cameraObject.AddComponent<AudioListener>();
            cameraObject.transform.position = new Vector3(0f, 4f, -6f);
            cameraObject.transform.rotation = Quaternion.Euler(18f, 0f, 0f);

            GameObject spawn = new GameObject("Hero Spawn Point");
            spawn.transform.position = new Vector3(0f, 0.2f, 0f);
            GameObject rosterObject = new GameObject("Hero Roster");
            rosterObject.AddComponent<HeroRoster>();
            GameObject bootstrap = new GameObject("Practice Arena Bootstrap");
            PracticeArenaBootstrap spawner = bootstrap.AddComponent<PracticeArenaBootstrap>();
            bootstrap.AddComponent<PracticeTouchControls>();
            var spawnField = typeof(PracticeArenaBootstrap).GetField("spawnPoint",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            spawnField?.SetValue(spawner, spawn.transform);

            const string path = "Assets/Scenes/PracticeArena.unity";
            EditorSceneManager.SaveScene(scene, path);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/Lobby.unity", true),
                new EditorBuildSettingsScene(path, true)
            };
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("LEGENDS OF HEROES",
                "Practice Arena scene created. Add your authored hero prefabs to HeroRoster before running it. The scene intentionally does not spawn primitive character placeholders.",
                "OK");
        }
    }
}
#endif
