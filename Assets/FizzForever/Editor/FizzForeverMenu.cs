using FizzForever.Core;
using FizzForever.Progression;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FizzForever.EditorTools
{
    /// <summary>Small helpers to work with the project from the Unity menu.</summary>
    public static class FizzForeverMenu
    {
        private const string MainScenePath = "Assets/Scenes/Main.unity";

        [MenuItem("FizzForever/Open Main Scene")]
        public static void OpenMainScene()
        {
            EditorSceneManager.OpenScene(MainScenePath);
        }

        [MenuItem("FizzForever/Add Bootstrap To Scene")]
        public static void AddBootstrapToScene()
        {
            if (UnityEngine.Object.FindFirstObjectByType<GameBootstrap>() != null)
            {
                Debug.Log("FizzForever: the scene already contains a bootstrap object.");
                return;
            }

            GameObject go = new GameObject("FizzForever");
            go.AddComponent<GameBootstrap>();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("FizzForever: bootstrap added to " + EditorSceneManager.GetActiveScene().name);
        }

        [MenuItem("FizzForever/Print Upgrade Library")]
        public static void PrintUpgradeLibrary()
        {
            foreach (UpgradeDefinition upgrade in UpgradeLibrary.All)
            {
                Debug.Log(upgrade.Rarity + " | " + upgrade.Name + " | " + upgrade.Description);
            }
        }
    }
}
