using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Digital Prototype Sprint 1: the Sprint-1 scene, a copy of Build-9 with the Sprint 1 backlog items switched on
// (QuakerPlay.sprint1). Build-9 itself stays as it was tagged.
public static class Sprint1Setup
{
    public const string Build9ScenePath = "Assets/Scenes/Build-9.unity";
    public const string Sprint1ScenePath = "Assets/Scenes/Sprint-1.unity";
    public const string MenuScenePath = "Assets/Scenes/Menu.unity";
    public const string Sprint1RulesPath = "Assets/Art/Rules_Sprint1.txt";

    [MenuItem("QUAKER/Sprint 1/Create Sprint-1 Scene")]
    public static void CreateSprint1Scene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!File.Exists(Sprint1ScenePath)) AssetDatabase.CopyAsset(Build9ScenePath, Sprint1ScenePath);

        EditorSceneManager.OpenScene(Sprint1ScenePath, OpenSceneMode.Single);
        TextAsset rules = AssetDatabase.LoadAssetAtPath<TextAsset>(Sprint1RulesPath);
        foreach (QuakerPlay q in Object.FindObjectsByType<QuakerPlay>(FindObjectsSortMode.None))
        {
            q.sprint1 = true;
            if (rules != null) q.rulesText = rules;   // the Sprint 1 rules: dead cards skip, and a Ties heading
            EditorUtility.SetDirty(q);
        }
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());

        // Menu: Play opens Sprint-1
        if (File.Exists(MenuScenePath))
        {
            EditorSceneManager.OpenScene(MenuScenePath, OpenSceneMode.Single);
            foreach (QuakerPlay q in Object.FindObjectsByType<QuakerPlay>(FindObjectsSortMode.None))
            {
                q.gameSceneName = "Sprint-1";
                EditorUtility.SetDirty(q);
            }
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        }

        // Build Settings: Menu, Sprint-1, then the rest as they were (on or off)
        var scenes = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(MenuScenePath, true), new EditorBuildSettingsScene(Sprint1ScenePath, true) };
        foreach (var s in EditorBuildSettings.scenes)
            if (s.path != MenuScenePath && s.path != Sprint1ScenePath) scenes.Add(s);
        EditorBuildSettings.scenes = scenes.ToArray();

        EditorSceneManager.OpenScene(Sprint1ScenePath, OpenSceneMode.Single);
        Debug.Log("[Quaker] Sprint-1 scene ready: a copy of Build-9 with the Sprint 1 backlog items on; the Menu's Play opens Sprint-1.");
    }
}
