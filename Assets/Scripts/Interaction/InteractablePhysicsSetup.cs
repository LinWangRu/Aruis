using UnityEngine;

/// <summary>
/// 根据贴图 bounds 补实心/触发碰撞体，避免家具只有 trigger 或完全没有碰撞。
/// </summary>
public static class InteractablePhysicsSetup
{
    const float MinSolidSize = 0.35f;

    public static void EnsureSolidCollider(Transform root)
    {
        if (root == null)
            return;

        if (FindSolidCollider(root) != null)
            return;

        var solidBox = root.gameObject.AddComponent<BoxCollider2D>();
        solidBox.isTrigger = false;
        FitBoxToVisual(root, solidBox, 0.05f);
    }

    public static void EnsureChestColliders(Transform root)
    {
        if (root == null)
            return;

        EnsureSolidCollider(root);
        EnsureInteractTrigger(root, 0.25f);
    }

    public static void EnsureInteractTrigger(Transform root, float padding = 0.2f)
    {
        if (root == null)
            return;

        var trigger = FindTriggerCollider(root);
        if (trigger == null)
        {
            trigger = root.gameObject.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
        }

        FitBoxToVisual(root, trigger, padding);
    }

    public static Collider2D FindSolidCollider(Transform root)
    {
        foreach (var col in root.GetComponents<Collider2D>())
        {
            if (col != null && col.enabled && !col.isTrigger)
                return col;
        }

        return null;
    }

    static BoxCollider2D FindTriggerCollider(Transform root)
    {
        foreach (var col in root.GetComponents<BoxCollider2D>())
        {
            if (col != null && col.enabled && col.isTrigger)
                return col;
        }

        return null;
    }

    public static void FitBoxToVisual(Transform root, BoxCollider2D box, float padding)
    {
        if (root == null || box == null)
            return;

        var bounds = CalculateVisualBounds(root);
        if (bounds.size.sqrMagnitude <= 0.0001f)
            return;

        var localCenter = root.InverseTransformPoint(bounds.center);
        box.offset = new Vector2(localCenter.x, localCenter.y);
        box.size = new Vector2(
            Mathf.Max(bounds.size.x + padding, MinSolidSize),
            Mathf.Max(bounds.size.y + padding, MinSolidSize));
    }

    public static Bounds CalculateVisualBounds(Transform root)
    {
        var renderers = root.GetComponentsInChildren<SpriteRenderer>(true);
        if (renderers.Length == 0)
            return new Bounds(root.position, Vector3.zero);

        var bounds = renderers[0].bounds;
        for (var i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        return bounds;
    }
}
