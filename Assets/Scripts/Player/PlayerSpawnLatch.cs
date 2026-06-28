using UnityEngine;

/// <summary>
/// 场景加载后短时间内强制保持出生点，避免物理/父节点改动把玩家拉回场景标记点。
/// </summary>
[DisallowMultipleComponent]
public class PlayerSpawnLatch : MonoBehaviour
{
    Vector2 spawn;
    int framesLeft;

    public void Enforce(Vector2 worldPosition, int frames = 4)
    {
        spawn = worldPosition;
        framesLeft = frames;
        ApplyNow();
    }

    void LateUpdate()
    {
        if (framesLeft <= 0)
            return;

        ApplyNow();
        framesLeft--;
    }

    void ApplyNow()
    {
        var rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.position = spawn;
        }
        else
            transform.position = spawn;

        Physics2D.SyncTransforms();
    }
}
