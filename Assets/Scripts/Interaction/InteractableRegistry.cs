using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 当前场景所有 IInteractable 的缓存列表，供靠近检测使用（不依赖 PhysicsScene）。
/// </summary>
public static class InteractableRegistry
{
    static readonly List<IInteractable> Items = new List<IInteractable>(128);

    public static IReadOnlyList<IInteractable> All => Items;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset()
    {
        Items.Clear();
    }

    public static void Rebuild(Scene scene)
    {
        Items.Clear();
        if (!scene.isLoaded)
            return;

        foreach (var root in scene.GetRootGameObjects())
            CollectFromHierarchy(root.transform);

        Items.Sort(CompareByInstanceId);
    }

    static void CollectFromHierarchy(Transform node)
    {
        if (node == null)
            return;

        foreach (var behaviour in node.GetComponents<MonoBehaviour>())
        {
            if (behaviour is IInteractable interactable)
                Items.Add(interactable);
        }

        for (var i = 0; i < node.childCount; i++)
            CollectFromHierarchy(node.GetChild(i));
    }

    static int CompareByInstanceId(IInteractable a, IInteractable b)
    {
        var ma = a as MonoBehaviour;
        var mb = b as MonoBehaviour;
        if (ma == null || mb == null)
            return 0;
        return ma.GetInstanceID().CompareTo(mb.GetInstanceID());
    }

    public static float GetClosestDistance(IInteractable interactable, Vector2 pos)
    {
        var behaviour = interactable as MonoBehaviour;
        if (behaviour == null)
            return float.MaxValue;

        var root = behaviour.transform;
        var best = float.MaxValue;

        foreach (var col in root.GetComponentsInChildren<Collider2D>(true))
        {
            if (col == null || !col.enabled)
                continue;

            var closest = col.ClosestPoint(pos);
            var dist = Vector2.Distance(closest, pos);
            if (dist < best)
                best = dist;
        }

        if (best < float.MaxValue)
            return best;

        var bounds = InteractablePhysicsSetup.CalculateVisualBounds(root);
        if (bounds.size.sqrMagnitude > 0.0001f)
            return Vector2.Distance(bounds.ClosestPoint(pos), pos);

        return Vector2.Distance(root.position, pos);
    }
}
