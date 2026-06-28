using UnityEngine;

/// <summary>
/// 给挡路物体挂上斧头可破坏交互（实心碰撞 + 触发器 + DestroyableObstacleInteractable）。
/// </summary>
public static class DestroyableObstacleSetup
{
    public static void Ensure(
        Transform root,
        string prompt = "破坏挡路的障碍物",
        string needItemPrompt = "需要斧头",
        string requiredItemId = XupingParkItems.Axe,
        string[] requiredDefeatedMonsterIds = null)
    {
        if (root == null || !root.gameObject.activeInHierarchy)
            return;

        if (IsLootChestRoot(root))
            return;

        var existing = root.GetComponentInChildren<DestroyableObstacleInteractable>(true);
        if (existing != null)
            return;

        var solid = FindSolidCollider(root);
        if (solid == null)
            return;

        var host = solid.transform == root ? root.gameObject : CreateInteractHost(root, solid.transform);
        EnsureHostCollider(host, solid);

        var interact = host.GetComponent<DestroyableObstacleInteractable>();
        if (interact == null)
            interact = host.AddComponent<DestroyableObstacleInteractable>();

        if (interact == null)
            return;

        interact.ApplyConfiguration(
            root,
            solid,
            prompt,
            needItemPrompt,
            requiredItemId,
            requiredDefeatedMonsterIds);
    }

    static GameObject CreateInteractHost(Transform root, Transform near)
    {
        var hostGo = new GameObject("AxeClearInteract");
        hostGo.transform.SetParent(root, false);
        hostGo.transform.position = near.position;
        return hostGo;
    }

    static void EnsureHostCollider(GameObject host, Collider2D solid)
    {
        if (host.GetComponent<Collider2D>() != null)
            return;

        var box = host.AddComponent<BoxCollider2D>();
        box.isTrigger = true;

        if (solid == null)
        {
            box.size = new Vector2(2f, 2f);
            return;
        }

        var bounds = solid.bounds;
        box.offset = host.transform.InverseTransformPoint(bounds.center);
        box.size = new Vector2(
            Mathf.Max(bounds.size.x + 0.5f, 1f),
            Mathf.Max(bounds.size.y + 0.5f, 1f));
    }

    public static Collider2D FindSolidCollider(Transform root)
    {
        Collider2D best = null;
        var bestArea = 0f;

        foreach (var col in root.GetComponentsInChildren<Collider2D>(true))
        {
            if (col == null || !col.enabled || col.isTrigger)
                continue;

            var area = col.bounds.size.x * col.bounds.size.y;
            if (area > bestArea)
            {
                bestArea = area;
                best = col;
            }
        }

        return best;
    }

    static bool IsLootChestRoot(Transform root)
    {
        if (root.name.Contains("Loot") || root.name.Contains("Chest"))
            return true;

        return root.GetComponentInChildren<LootChestInteractable>(true) != null;
    }
}
