using UnityEngine;

/// <summary>
/// 跨场景切换时暂存玩家室外落点与「从室内回室外」标记（纯 static，不依赖场景对象生命周期）。
/// </summary>
public static class SceneTransitionContext
{
    static bool hasOutdoorReturn;
    static Vector3 outdoorReturnPosition;
    static bool returningToOutdoor;
    static string lastIndoorSceneName;

    public static bool HasOutdoorReturn => hasOutdoorReturn;
    public static bool IsPendingOutdoorReturn => returningToOutdoor;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        hasOutdoorReturn = false;
        outdoorReturnPosition = default;
        returningToOutdoor = false;
        lastIndoorSceneName = null;
    }

    public static void RememberOutdoorPosition(Vector3 worldPosition)
    {
        hasOutdoorReturn = true;
        outdoorReturnPosition = new Vector3(worldPosition.x, worldPosition.y, 0f);
    }

    public static void PrepareOutdoorReturn(string indoorSceneName, Vector2 explicitOutdoorPosition)
    {
        returningToOutdoor = true;
        lastIndoorSceneName = indoorSceneName;

        if (explicitOutdoorPosition != Vector2.zero)
            RememberOutdoorPosition(explicitOutdoorPosition);
        else if (XupingParkEntryPoints.TryGetOutdoorReturnForIndoorScene(indoorSceneName, out var doorPos))
            RememberOutdoorPosition(doorPos);
    }

    public static bool TryPeekOutdoorReturn(out Vector3 worldPosition)
    {
        if (!hasOutdoorReturn)
        {
            worldPosition = default;
            return false;
        }

        worldPosition = outdoorReturnPosition;
        return true;
    }

    public static void ConsumeOutdoorReturn()
    {
        hasOutdoorReturn = false;
        outdoorReturnPosition = default;
    }

    public static bool ConsumeReturningToOutdoor()
    {
        if (!returningToOutdoor)
            return false;

        returningToOutdoor = false;
        return true;
    }

    public static bool TryResolveOutdoorSpawn(out Vector3 worldPosition)
    {
        if (TryPeekOutdoorReturn(out worldPosition))
            return true;

        if (!returningToOutdoor)
            return false;

        if (XupingParkEntryPoints.TryGetOutdoorReturnForIndoorScene(lastIndoorSceneName, out worldPosition))
            return true;

        worldPosition = default;
        return false;
    }
}
