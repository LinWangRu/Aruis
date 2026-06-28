using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class PlayerInteractionController : MonoBehaviour
{
    const float InteractionReach = 2f;

    readonly Collider2D[] overlapBuffer = new Collider2D[16];
    IInteractable current;

    public IInteractable Current => current;

    void Update()
    {
        RefreshCurrent();
        if (current != null && current.CanInteract && Input.GetKeyDown(KeyCode.F))
            current.Interact(this);
    }

    void RefreshCurrent()
    {
        Physics2D.SyncTransforms();

        var body = GetComponent<Rigidbody2D>();
        var pos = body != null ? body.position : (Vector2)transform.position;
        var radius = GetDetectionRadius();

        IInteractable nearestActive = null;
        IInteractable nearestBlocked = null;
        var nearestActiveDist = float.MaxValue;
        var nearestBlockedDist = float.MaxValue;

        ConsiderOverlaps(pos, radius, ref nearestActive, ref nearestBlocked, ref nearestActiveDist, ref nearestBlockedDist);

        current = nearestActive ?? nearestBlocked;
    }

    void ConsiderInteractable(
        IInteractable interactable,
        float distSqr,
        ref IInteractable nearestActive,
        ref IInteractable nearestBlocked,
        ref float nearestActiveDist,
        ref float nearestBlockedDist)
    {
        if (interactable.CanInteract)
        {
            var score = Score(interactable, distSqr);
            if (score < nearestActiveDist)
            {
                nearestActiveDist = score;
                nearestActive = interactable;
            }
        }
        else if (!string.IsNullOrEmpty(interactable.Prompt))
        {
            var score = Score(interactable, distSqr);
            if (score < nearestBlockedDist)
            {
                nearestBlockedDist = score;
                nearestBlocked = interactable;
            }
        }
    }

    static float Score(IInteractable interactable, float distSqr)
    {
        if (interactable is LootChestInteractable)
            return distSqr - 4f;

        if (interactable is DestroyableObstacleInteractable)
            return distSqr + 2f;

        return distSqr;
    }

    void ConsiderOverlaps(
        Vector2 pos,
        float radius,
        ref IInteractable nearestActive,
        ref IInteractable nearestBlocked,
        ref float nearestActiveDist,
        ref float nearestBlockedDist)
    {
        var filter = new ContactFilter2D
        {
            useTriggers = true,
            useLayerMask = true,
            layerMask = ~0
        };

        var activeScene = SceneManager.GetActiveScene();
        var count = activeScene.GetPhysicsScene2D().OverlapCircle(pos, radius, filter, overlapBuffer);
        if (count == 0)
            count = Physics2D.OverlapCircle(pos, radius, filter, overlapBuffer);

        for (var i = 0; i < count; i++)
            ConsiderCollider(overlapBuffer[i], pos, ref nearestActive, ref nearestBlocked, ref nearestActiveDist, ref nearestBlockedDist);
    }

    void ConsiderCollider(
        Collider2D hit,
        Vector2 pos,
        ref IInteractable nearestActive,
        ref IInteractable nearestBlocked,
        ref float nearestActiveDist,
        ref float nearestBlockedDist)
    {
        if (hit == null || hit.transform.IsChildOf(transform))
            return;

        if (hit.gameObject.scene != SceneManager.GetActiveScene())
            return;

        var interactable = GetInteractable(hit);
        if (interactable == null)
            return;

        var closest = hit.ClosestPoint(pos);
        var dist = Vector2.SqrMagnitude(closest - pos);
        ConsiderInteractable(interactable, dist, ref nearestActive, ref nearestBlocked, ref nearestActiveDist, ref nearestBlockedDist);
    }

    static IInteractable GetInteractable(Collider2D hit)
    {
        foreach (var behaviour in hit.GetComponents<MonoBehaviour>())
        {
            if (behaviour is LootChestInteractable loot)
                return loot;
        }

        foreach (var behaviour in hit.GetComponents<MonoBehaviour>())
        {
            if (behaviour is IInteractable interactable)
                return interactable;
        }

        foreach (var behaviour in hit.GetComponentsInParent<MonoBehaviour>())
        {
            if (behaviour is IInteractable interactable)
                return interactable;
        }

        foreach (var behaviour in hit.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (behaviour is IInteractable interactable)
                return interactable;
        }

        return null;
    }

    float GetDetectionRadius()
    {
        // 交互半径与视觉缩放解耦，避免蓝点变小时够不到门触发器。
        return InteractionReach;
    }
}
