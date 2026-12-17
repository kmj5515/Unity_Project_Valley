using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MyGift.EditorTools
{
    /// <summary>
    /// Creates Assets/Scenes/Game.unity (one GameRoot object) if missing, puts it first in
    /// Build Settings, and makes the Play button always start from it.
    /// </summary>
    [InitializeOnLoad]
    static class GameSceneSetup
    {
        const string ScenePath = "Assets/Scenes/Game.unity";

        static GameSceneSetup()
        {
            EditorApplication.delayCall += Ensure;
        }

        [MenuItem("MyGift/Setup Game Scene")]
        static void EnsureFromMenu() => Ensure();

        [MenuItem("MyGift/Reset Progress (Stage 1)")]
        static void ResetProgress()
        {
            PlayerPrefs.DeleteKey("MyGift.LevelIndex");
            PlayerPrefs.DeleteKey("MyGift.MaxLevel");
            PlayerPrefs.DeleteKey("MyGift.Completed");
            Debug.Log("[MyGift] Progress reset to stage 1.");
        }

        static void Ensure()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;

            if (!File.Exists(ScenePath)) CreateScene();

            var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            if (sceneAsset == null) return;

            var scenes = EditorBuildSettings.scenes.ToList();
            if (scenes.Count == 0 || scenes[0].path != ScenePath)
            {
                scenes.RemoveAll(s => s.path == ScenePath);
                scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = scenes.ToArray();
            }

            if (EditorSceneManager.playModeStartScene != sceneAsset)
                EditorSceneManager.playModeStartScene = sceneAsset;
        }

        static void CreateScene()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            var go = new GameObject("GameRoot");
            go.AddComponent<GameRoot>();
            SceneManager.MoveGameObjectToScene(go, scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorSceneManager.CloseScene(scene, true);
            AssetDatabase.Refresh();
            Debug.Log($"[MyGift] Created {ScenePath}");
        }
    }
}
