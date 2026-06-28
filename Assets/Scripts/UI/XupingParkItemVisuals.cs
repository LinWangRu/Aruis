using System.Collections.Generic;
using TMPro;
using UnityEngine;

public static class XupingParkItemVisuals
{
    static readonly HashSet<string> PopupItemIds = new HashSet<string>
    {
        XupingParkItems.Axe,
        XupingParkItems.GuardRoomKey,
        XupingParkItems.ParkGateKey
    };

    static readonly Dictionary<string, string> ResourceIconPaths = new Dictionary<string, string>
    {
        { XupingParkItems.Axe, "UI/Icons/house_bl_axe" },
        { XupingParkItems.GuardRoomKey, "UI/Icons/xuping_guard_room_key" },
        { XupingParkItems.ParkGateKey, "UI/Icons/xuping_park_key" }
    };

    static readonly Dictionary<string, Sprite> CachedIcons = new Dictionary<string, Sprite>();

    public static bool ShouldShowPopup(string itemId) => PopupItemIds.Contains(itemId);

    public static Sprite GetIcon(string itemId)
    {
        if (string.IsNullOrEmpty(itemId))
            return null;

        if (CachedIcons.TryGetValue(itemId, out var cached) && cached != null)
            return cached;

        if (itemId == XupingParkItems.Axe)
        {
            var config = XupingParkUIConfig.Instance;
            if (config != null && config.axeIcon != null)
            {
                CachedIcons[itemId] = config.axeIcon;
                return config.axeIcon;
            }
        }

        if (itemId == XupingParkItems.GuardRoomKey)
        {
            var config = XupingParkUIConfig.Instance;
            if (config != null && config.guardRoomKeyIcon != null)
            {
                CachedIcons[itemId] = config.guardRoomKeyIcon;
                return config.guardRoomKeyIcon;
            }
        }

        if (!ResourceIconPaths.TryGetValue(itemId, out var resourcePath))
            return null;

        var sprite = Resources.Load<Sprite>(resourcePath);
        if (sprite != null)
        {
            CachedIcons[itemId] = sprite;
            return sprite;
        }

        var texture = Resources.Load<Texture2D>(resourcePath);
        if (texture == null)
            return null;

        sprite = Sprite.Create(
            texture,
            new Rect(0f, 0f, texture.width, texture.height),
            new Vector2(0.5f, 0.5f),
            100f);
        CachedIcons[itemId] = sprite;
        return sprite;
    }
}
