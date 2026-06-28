using UnityEditor;

[InitializeOnLoad]
static class XupingParkEditorInit
{
    static XupingParkEditorInit()
    {
        EnsurePlayerTag();
    }

    static void EnsurePlayerTag()
    {
        var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (assets == null || assets.Length == 0)
            return;

        var so = new SerializedObject(assets[0]);
        var tags = so.FindProperty("tags");
        if (tags == null)
            return;

        for (var i = 0; i < tags.arraySize; i++)
        {
            if (tags.GetArrayElementAtIndex(i).stringValue == "Player")
                return;
        }

        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = "Player";
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
