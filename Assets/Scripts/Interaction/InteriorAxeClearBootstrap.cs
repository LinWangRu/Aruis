using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 室内场景：给走廊上误挡路的家具补斧头清除（不碰 Puzzle 里已配置好的谜题物体）。
/// </summary>
public static class InteriorAxeClearBootstrap
{
    static readonly Rect[] HouseBLCorridorZones =
    {
        new Rect(-9.2f, -1.5f, 5.5f, 4.5f),
        new Rect(-7f, -3.8f, 8f, 2.8f),
        new Rect(3.2f, -0.8f, 3.8f, 2.4f)
    };

    static readonly Rect[] HouseTRCorridorZones =
    {
        new Rect(-4f, -1.5f, 5f, 4f)
    };

    public static void Apply(Scene scene)
    {
        // HouseBL 谜题物体已在场景 Puzzle 下手工配置；自动扫描会生成无模型的幽灵触发器。
        if (!scene.name.Contains("HouseTR"))
            return;

        EnsureCorridorBlockers(scene);
    }

    static void EnsureCorridorBlockers(Scene scene)
    {
        var zones = GetZones(scene);
        if (zones == null)
            return;

        foreach (var rootGo in scene.GetRootGameObjects())
            ScanTransform(rootGo.transform, zones);
    }

    static Rect[] GetZones(Scene scene)
    {
        if (scene.name.Contains("HouseBL"))
            return HouseBLCorridorZones;
        if (scene.name.Contains("HouseTR"))
            return HouseTRCorridorZones;
        return null;
    }

    static void ScanTransform(Transform node, Rect[] zones)
    {
        if (ShouldClearCorridorObstacle(node))
        {
            var bounds = CalculateBounds(node);
            if (IntersectsAnyZone(bounds, zones) && !IsExcluded(node))
            {
                if (node.GetComponentInChildren<DestroyableObstacleInteractable>(true) == null)
                    DestroyableObstacleSetup.Ensure(node, "破坏挡路的障碍物", "需要斧头");
            }
        }

        for (var i = 0; i < node.childCount; i++)
            ScanTransform(node.GetChild(i), zones);
    }

    static Bounds CalculateBounds(Transform root)
    {
        var renderers = root.GetComponentsInChildren<SpriteRenderer>(true);
        if (renderers.Length > 0)
        {
            var bounds = renderers[0].bounds;
            for (var i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);
            return bounds;
        }

        foreach (var col in root.GetComponentsInChildren<Collider2D>(true))
        {
            if (col != null && col.enabled && !col.isTrigger)
                return col.bounds;
        }

        return new Bounds(root.position, Vector3.zero);
    }

    static bool IntersectsAnyZone(Bounds bounds, Rect[] zones)
    {
        for (var i = 0; i < zones.Length; i++)
        {
            var zone = zones[i];
            if (bounds.max.x >= zone.xMin && bounds.min.x <= zone.xMax &&
                bounds.max.y >= zone.yMin && bounds.min.y <= zone.yMax)
                return true;
        }

        return false;
    }

    static bool IsExcluded(Transform root)
    {
        if (root.name.Contains("Loot") || root.name.Contains("Chest") ||
            root.name.Contains("Collapsed") || root.name.Contains("Door") ||
            root.name.Contains("Wall") || root.name.Contains("Player"))
            return true;

        if (root.GetComponentInChildren<LootChestInteractable>(true) != null)
            return true;

        return false;
    }

    static bool ShouldClearCorridorObstacle(Transform root)
    {
        if (root.name.Contains("Collapsed") || root.name.Contains("Loot") || root.name.Contains("Chest"))
            return false;

        for (var node = root; node != null; node = node.parent)
        {
            if (node.name == "Puzzle")
                return false;
        }

        if (root.name.Contains("guizi"))
            return true;

        if (DestroyableObstacleSetup.FindSolidCollider(root) == null)
            return false;

        return root.GetComponentInChildren<SpriteRenderer>(true) != null;
    }
}
