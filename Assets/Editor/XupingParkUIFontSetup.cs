using TMPro;
using UnityEditor;
using UnityEngine;

public static class XupingParkUIFontSetup
{
    public static void ApplyFontToText(TMP_Text text, TMP_FontAsset fontAsset)
    {
        if (text == null || fontAsset == null)
            return;

        text.font = fontAsset;
        EditorUtility.SetDirty(text);
    }

    public static void ApplyFontToAllScenes(TMP_FontAsset fontAsset)
    {
        if (fontAsset == null)
            return;

        var scenePaths = new[]
        {
            "Assets/Scenes/XupingPark_Outdoor.scene",
            "Assets/Scenes/XupingPark_HouseBL.scene",
            "Assets/Scenes/XupingPark_HouseBR.scene",
            "Assets/Scenes/XupingPark_HouseTR.scene",
            "Assets/Scenes/XupingPark_GuardRoom.scene"
        };

        foreach (var path in scenePaths)
        {
            if (!System.IO.File.Exists(path))
                continue;

            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path, UnityEditor.SceneManagement.OpenSceneMode.Single);
            foreach (var text in Object.FindObjectsOfType<TextMeshProUGUI>(true))
                ApplyFontToText(text, fontAsset);
            foreach (var text in Object.FindObjectsOfType<TextMeshPro>(true))
                ApplyFontToText(text, fontAsset);

            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
        }
    }
}
