using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;

public static class XupingParkUIAssetsSetup
{
    // 与 TextMesh Pro 目录结构一致（用户可在 TextMesh Pro/Fonts 里看到字体文件）
    const string FontSourcePath = "Assets/TextMesh Pro/Fonts/MSYH.ttc";
    const string FontAssetPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/MSYH SDF.asset";
    const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";

    const string AxeIconPath = "Assets/Resources/UI/Icons/house_bl_axe.png";
    const string AxeIconSourcePath = "Assets/pinzhuang/2_zawu/zawu_common/zhawu_muzhuang_futou.png";
    const string ConfigPath = "Assets/Resources/XupingParkUIConfig.asset";

    static readonly string[] WindowsFontCandidates =
    {
        @"C:\Windows\Fonts\msyh.ttc",
        @"C:\Windows\Fonts\msyhbd.ttc",
        @"C:\Windows\Fonts\simhei.ttf",
        @"C:\Windows\Fonts\simsun.ttc"
    };

    static readonly string[] OsFontNames =
    {
        "Microsoft YaHei",
        "SimHei",
        "SimSun",
        "Arial Unicode MS"
    };

    public static bool SetupAllUiAssets()
    {
        EnsureFontFile();
        EnsureAxeIconFile();
        AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);

        var fontAsset = GetOrCreateChineseFontAsset();
        if (fontAsset == null)
        {
            Debug.LogError(
                "中文字体 TMP 资源生成失败。\n" +
                "请确认文件存在: " + FontSourcePath + "\n" +
                "或系统已安装微软雅黑 (C:\\Windows\\Fonts\\msyh.ttc)");
            return false;
        }

        SetTmpDefaultFont(fontAsset);

        var axeIcon = LoadAxeIconSprite();
        if (axeIcon == null)
            Debug.LogWarning("斧头图标未加载: " + AxeIconPath);

        var config = AssetDatabase.LoadAssetAtPath<XupingParkUIConfig>(ConfigPath);
        if (config == null)
        {
            config = ScriptableObject.CreateInstance<XupingParkUIConfig>();
            AssetDatabase.CreateAsset(config, ConfigPath);
        }

        config.chineseFont = fontAsset;
        config.axeIcon = axeIcon;
        EditorUtility.SetDirty(config);

        AssetDatabase.SaveAssets();
        XupingParkUIFontSetup.ApplyFontToAllScenes(fontAsset);
        Debug.Log("UI 资源已就绪。\n字体: " + FontAssetPath + "\n图标: " + AxeIconPath);
        return true;
    }

    static string ToFullPath(string assetPath)
    {
        if (!assetPath.StartsWith("Assets/"))
            return assetPath;

        var relative = assetPath.Substring("Assets/".Length).Replace('/', Path.DirectorySeparatorChar);
        return Path.Combine(Application.dataPath, relative);
    }

    public static void EnsureFontFile()
    {
        if (IsValidFile(FontSourcePath))
            return;

        Directory.CreateDirectory(Path.GetDirectoryName(ToFullPath(FontSourcePath)) ?? ToFullPath("Assets/TextMesh Pro/Fonts"));

        foreach (var candidate in WindowsFontCandidates)
        {
            if (!File.Exists(candidate))
                continue;

            File.Copy(candidate, ToFullPath(FontSourcePath), true);
            AssetDatabase.ImportAsset(FontSourcePath, ImportAssetOptions.ForceUpdate);
            Debug.Log("已从系统复制中文字体到 TextMesh Pro/Fonts: " + candidate);
            return;
        }

        Debug.LogWarning("未在 Windows/Fonts 找到微软雅黑，将尝试 OS 动态字体。");
    }

    public static void EnsureAxeIconFile()
    {
        if (IsValidFile(AxeIconPath))
            return;

        var sourceFull = ToFullPath(AxeIconSourcePath);
        if (!File.Exists(sourceFull))
        {
            Debug.LogError("未找到斧头图标源: " + AxeIconSourcePath);
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(ToFullPath(AxeIconPath)) ?? ToFullPath("Assets/Resources/UI/Icons"));
        File.Copy(sourceFull, ToFullPath(AxeIconPath), true);
        AssetDatabase.ImportAsset(AxeIconPath, ImportAssetOptions.ForceUpdate);
    }

    static bool IsValidFile(string assetPath)
    {
        var fullPath = ToFullPath(assetPath);
        return File.Exists(fullPath) && new FileInfo(fullPath).Length > 256;
    }

    static Sprite LoadAxeIconSprite()
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(AxeIconPath);
        if (sprite != null)
            return sprite;

        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(AxeIconPath))
        {
            if (asset is Sprite s)
                return s;
        }

        return null;
    }

    static Font LoadChineseSourceFont()
    {
        var source = AssetDatabase.LoadAssetAtPath<Font>(FontSourcePath);
        if (source != null)
            return source;

        var osFont = Font.CreateDynamicFontFromOSFont(OsFontNames, 36);
        if (osFont != null)
        {
            Debug.Log("使用系统 OS 字体: " + osFont.name);
            return osFont;
        }

        return null;
    }

    public static TMP_FontAsset GetOrCreateChineseFontAsset()
    {
        var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
        if (existing != null)
            return existing;

        var source = LoadChineseSourceFont();
        if (source == null)
            return null;

        Directory.CreateDirectory(Path.GetDirectoryName(ToFullPath(FontAssetPath)) ?? Application.dataPath);

        var fontAsset = TMP_FontAsset.CreateFontAsset(source);
        if (fontAsset == null)
            return null;

        fontAsset.name = "MSYH SDF";
        AssetDatabase.CreateAsset(fontAsset, FontAssetPath);
        if (fontAsset.material != null)
            AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
        AssetDatabase.SaveAssets();
        return fontAsset;
    }

    static void SetTmpDefaultFont(TMP_FontAsset fontAsset)
    {
        var settings = AssetDatabase.LoadAllAssetsAtPath(TmpSettingsPath);
        if (settings == null || settings.Length == 0)
            return;

        var so = new SerializedObject(settings[0]);
        so.FindProperty("m_defaultFontAsset").objectReferenceValue = fontAsset;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(settings[0]);
    }

    [InitializeOnLoadMethod]
    static void AutoEnsureResourceFiles()
    {
        EditorApplication.delayCall += () =>
        {
            if (!IsValidFile(FontSourcePath))
                EnsureFontFile();
            if (!IsValidFile(AxeIconPath))
                EnsureAxeIconFile();
        };
    }
}
