#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using LegendsOfHeroes.UI;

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
    }
}
#endif
