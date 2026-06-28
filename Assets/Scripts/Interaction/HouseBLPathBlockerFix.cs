using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 左下屋：保证倒塌储物柜可见、可交互，并清除走廊自动脚本生成的幽灵触发器。
/// </summary>
public static class HouseBLPathBlockerFix
{
    public static void Apply(Scene scene)
    {
        if (!scene.name.Contains("HouseBL"))
            return;

        RemovePhantomCorridorObstacles(scene);
        RemovePhantomDestroyables();

        var cabinet = FindCollapsedCabinet(scene);
        if (cabinet == null)
            return;

        EnsureCabinetVisible(cabinet);
        EnsureCabinetInteractable(cabinet);
    }

    static void RemovePhantomCorridorObstacles(Scene scene)
    {
        foreach (var root in scene.GetRootGameObjects())
            RemovePhantomRecursive(root.transform);
    }

    static void RemovePhantomRecursive(Transform node)
    {
        for (var i = node.childCount - 1; i >= 0; i--)
        {
            var child = node.GetChild(i);
            if (child.name == "AxeClearInteract" && !IsUnderCollapsedCabinet(child))
                Object.Destroy(child.gameObject);
            else
                RemovePhantomRecursive(child);
        }

        if (node.name == "AxeClearInteract" && !IsUnderCollapsedCabinet(node))
            Object.Destroy(node.gameObject);
    }

    static void RemovePhantomDestroyables()
    {
        var destroyables = Object.FindObjectsOfType<DestroyableObstacleInteractable>();
        foreach (var destroyable in destroyables)
        {
            if (destroyable == null || IsUnderCollapsedCabinet(destroyable.transform))
                continue;

            var host = destroyable.gameObject;
            Object.Destroy(destroyable);
            if (host.name == "AxeClearInteract")
                Object.Destroy(host);
        }
    }

    static void EnsureCabinetVisible(Transform cabinet)
    {
        cabinet.gameObject.SetActive(true);
        foreach (var sr in cabinet.GetComponentsInChildren<SpriteRenderer>(true))
            sr.enabled = true;

        foreach (var col in cabinet.GetComponentsInChildren<Collider2D>(true))
            col.enabled = true;

        var destroyable = cabinet.GetComponentInChildren<DestroyableObstacleInteractable>(true);
        if (destroyable != null)
            destroyable.enabled = true;
    }

    static void EnsureCabinetInteractable(Transform cabinet)
    {
        if (cabinet.GetComponentInChildren<DestroyableObstacleInteractable>(true) != null)
            return;

        DestroyableObstacleSetup.Ensure(
            cabinet,
            "破坏倒塌的储物柜",
            "需要斧头（先搜索进门处的箱子）");
    }

    static bool IsUnderCollapsedCabinet(Transform t)
    {
        for (var node = t; node != null; node = node.parent)
        {
            if (node.name == "CollapsedCabinet")
                return true;
        }

        return false;
    }

    static Transform FindCollapsedCabinet(Scene scene)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            var found = FindRecursive(root.transform, "CollapsedCabinet");
            if (found != null)
                return found;
        }

        return null;
    }

    static Transform FindRecursive(Transform node, string objectName)
    {
        if (node.name == objectName)
            return node;

        for (var i = 0; i < node.childCount; i++)
        {
            var found = FindRecursive(node.GetChild(i), objectName);
            if (found != null)
                return found;
        }

        return null;
    }
}
