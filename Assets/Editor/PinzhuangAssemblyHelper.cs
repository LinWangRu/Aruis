using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public static class PinzhuangAssemblyHelper
{
    const string PinzhuangRoot = "Assets/pinzhuang";
    static readonly HashSet<string> GuidIndex = new HashSet<string>();
    static bool guidIndexBuilt;

    [MenuItem("Tools/Pinzhuang/Rebuild GUID Index")]
    public static void RebuildGuidIndex()
    {
        guidIndexBuilt = false;
        BuildGuidIndex();
        Debug.Log("Pinzhuang GUID index: " + GuidIndex.Count + " entries.");
    }

    static void BuildGuidIndex()
    {
        if (guidIndexBuilt) return;
        GuidIndex.Clear();
        if (!AssetDatabase.IsValidFolder(PinzhuangRoot))
        {
            guidIndexBuilt = true;
            return;
        }
        foreach (var metaPath in Directory.GetFiles(PinzhuangRoot, "*.meta", SearchOption.AllDirectories))
        {
            var lines = File.ReadAllLines(metaPath);
            if (lines.Length < 2) continue;
            var line = lines[1];
            if (!line.StartsWith("guid: ")) continue;
            GuidIndex.Add(line.Substring(6).Trim());
        }
        guidIndexBuilt = true;
    }

    public static bool HasMissingNestedPrefab(string prefabAssetPath)
    {
        BuildGuidIndex();
        var text = File.ReadAllText(prefabAssetPath);
        foreach (Match m in Regex.Matches(text, @"m_SourcePrefab: \{fileID: 100100000, guid: ([0-9a-f]{32})"))
        {
            if (!GuidIndex.Contains(m.Groups[1].Value)) return true;
        }
        return false;
    }

    public static IEnumerable<string> FindPlaceablePrefabs(string keyword)
    {
        BuildGuidIndex();
        foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { PinzhuangRoot }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var name = Path.GetFileNameWithoutExtension(path);
            if (!string.IsNullOrEmpty(keyword) && name.IndexOf(keyword, System.StringComparison.OrdinalIgnoreCase) < 0)
                continue;
            if (HasMissingNestedPrefab(path)) continue;
            yield return path;
        }
    }

    public static GameObject PlacePrefab(string prefabAssetPath, Vector3 worldPos)
    {
        if (HasMissingNestedPrefab(prefabAssetPath))
        {
            Debug.LogWarning("Skip broken nested prefab: " + prefabAssetPath);
            return null;
        }
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabAssetPath);
        if (prefab == null) return null;
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.transform.position = worldPos;
        Undo.RegisterCreatedObjectUndo(instance, "Place Pinzhuang Prefab");
        return instance;
    }
}
