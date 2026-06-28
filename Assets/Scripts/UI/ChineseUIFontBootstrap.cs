using TMPro;
using UnityEngine;

public static class ChineseUIFontBootstrap
{
    static TMP_FontAsset cachedFont;

    static readonly string[] TmpFontResourcePaths =
    {
        "Fonts & Materials/MSYH SDF",
        "Fonts/MSYH SDF"
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AfterSceneLoad()
    {
        ApplyToAllTexts();
    }

    public static TMP_FontAsset GetFont()
    {
        if (cachedFont != null)
            return cachedFont;

        var config = XupingParkUIConfig.Instance;
        if (config != null && config.chineseFont != null)
        {
            cachedFont = config.chineseFont;
            return cachedFont;
        }

        foreach (var path in TmpFontResourcePaths)
        {
            var asset = Resources.Load<TMP_FontAsset>(path);
            if (asset != null)
            {
                cachedFont = asset;
                return cachedFont;
            }
        }

        var source = Resources.Load<Font>("Fonts/MSYH");
        if (source == null)
            return null;

        cachedFont = TMP_FontAsset.CreateFontAsset(source);
        return cachedFont;
    }

    public static void ApplyToAllTexts()
    {
        var font = GetFont();
        if (font == null)
            return;

        foreach (var text in Object.FindObjectsOfType<TextMeshProUGUI>(true))
            text.font = font;

        foreach (var text in Object.FindObjectsOfType<TextMeshPro>(true))
            text.font = font;
    }
}
