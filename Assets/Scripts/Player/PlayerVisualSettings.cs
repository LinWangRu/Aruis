using UnityEngine;

/// <summary>
/// 玩家蓝点外观常量（bootstrap 与 PlayerAvatar 共用，避免改一处另一处仍用旧值）。
/// </summary>
public static class PlayerVisualSettings
{
    public const float DotScale = 0.625f;
    public const float DotSpritePixelsPerUnit = 32f;
    public const float InteriorOrthoSize = 10f;
    public const float OutdoorOrthoSize = 12f;
    public const float DotColliderRadius = 0.2f;
    public const float MoveSpeed = 6f;
    public const int DotSortingOrder = 50;
    public static readonly Color DotColor = new Color(0.38f, 0.52f, 0.72f, 0.92f);
}
