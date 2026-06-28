using UnityEngine;

/// <summary>
/// 各场景从主街道进入时的出生点与出口（对照用户标注截图）。
/// </summary>
public static class XupingParkEntryPoints
{
    // 左下屋 — 右侧门进入（左下角房间入口.png）
    public const float HouseBLDoorY = -0.5f;
    public static readonly Vector3 HouseBLSpawn = new Vector3(6.8f, HouseBLDoorY, 0f);
    public static readonly Vector3 HouseBRSpawn = new Vector3(-8.1f, 0f, 0f);
    public static readonly Vector3 HouseTRSpawn = new Vector3(-8.4f, 0f, 0f);
    public static readonly Vector3 GuardRoomSpawn = new Vector3(11.7f, 0f, 0f);

    public static bool TryGetIndoorSpawn(string sceneName, out Vector3 spawn)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            spawn = default;
            return false;
        }

        if (sceneName.Contains("HouseBL"))
        {
            spawn = HouseBLSpawn;
            return true;
        }

        if (sceneName.Contains("HouseBR"))
        {
            spawn = HouseBRSpawn;
            return true;
        }

        if (sceneName.Contains("HouseTR"))
        {
            spawn = HouseTRSpawn;
            return true;
        }

        if (sceneName.Contains("GuardRoom"))
        {
            spawn = GuardRoomSpawn;
            return true;
        }

        spawn = default;
        return false;
    }
    public static readonly Vector2 HouseBLExitTrigger = new Vector2(7.2f, HouseBLDoorY);
    public static readonly Vector3 HouseBLExitVisual = new Vector3(8.2f, HouseBLDoorY, 0f);

    // 左下屋 — 倒塌储物柜挡左侧走廊（横放，需斧头破坏；见场景 Puzzle/CollapsedCabinet）
    public static readonly Vector3 HouseBLCollapsedCabinetPos = new Vector3(-5.05f, 0.35f, 0f);
    public const float HouseBLCollapsedCabinetRotationZ = 0f;

    // 右下屋 — 左侧门进入客厅走廊（右下角房间入口.png）
    public const float HouseBRSpawnInsetFromLeft = 1.8f;

    // 右上屋 — 左侧门进入餐厅/客厅走廊（右上角房间入口.png）
    public const float HouseTRSpawnInsetFromLeft = 1.5f;

    // 警备室 — 右侧开口进入（警备室入口.png）
    public const float GuardSpawnInsetFromRight = 1.5f;

    // 室外门触发器（与建筑门洞对齐）
    public static readonly Vector2 OutdoorDoorBL = new Vector2(-14f, -16f);
    public static readonly Vector2 OutdoorDoorBR = new Vector2(15f, -17f);
    public static readonly Vector2 OutdoorDoorTR = new Vector2(15f, 17f);
    public static readonly Vector2 OutdoorDoorGuard = new Vector2(-11f, 0f);

    // 主路一侧可交互位置（触发器略偏离屋顶碰撞体，便于按 F）
    public static readonly Vector2 OutdoorDoorBLInteract = new Vector2(-12.8f, -16f);
    public static readonly Vector2 OutdoorDoorBRInteract = new Vector2(13.5f, -17f);
    public static readonly Vector2 OutdoorDoorTRInteract = new Vector2(13.5f, 17f);
    public static readonly Vector2 OutdoorDoorGuardInteract = new Vector2(-9.5f, 0f);

    /// <summary>从室内场景回到室外时，落在对应门外主路一侧。</summary>
    public static bool TryGetOutdoorReturnForIndoorScene(string sceneName, out Vector3 worldPosition)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            worldPosition = default;
            return false;
        }

        if (sceneName.Contains("HouseBL"))
        {
            worldPosition = new Vector3(OutdoorDoorBLInteract.x, OutdoorDoorBLInteract.y, 0f);
            return true;
        }

        if (sceneName.Contains("HouseBR"))
        {
            worldPosition = new Vector3(OutdoorDoorBRInteract.x, OutdoorDoorBRInteract.y, 0f);
            return true;
        }

        if (sceneName.Contains("HouseTR"))
        {
            worldPosition = new Vector3(OutdoorDoorTRInteract.x, OutdoorDoorTRInteract.y, 0f);
            return true;
        }

        if (sceneName.Contains("GuardRoom"))
        {
            worldPosition = new Vector3(OutdoorDoorGuardInteract.x, OutdoorDoorGuardInteract.y, 0f);
            return true;
        }

        worldPosition = default;
        return false;
    }
}
