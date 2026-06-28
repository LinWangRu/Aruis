using UnityEngine;

/// <summary>
/// 2D 俯视相机跟随 Player 标签对象。
/// </summary>
public class CameraFollow2D : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Vector3 offset = new Vector3(0f, 0f, -10f);
    [SerializeField] float smooth = 12f;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        SnapToTarget();
    }

    public void SnapToTarget()
    {
        if (IsTargetAlive(target))
            transform.position = target.position + offset;
    }

    void Awake()
    {
        if (!IsTargetAlive(target))
            target = null;

        BindPlayerTarget();
    }

    void LateUpdate()
    {
        if (!IsTargetAlive(target))
            BindPlayerTarget();

        if (!IsTargetAlive(target))
            return;

        var desired = target.position + offset;
        if (smooth <= 0f)
            transform.position = desired;
        else
            transform.position = Vector3.Lerp(transform.position, desired, smooth * Time.deltaTime);
    }

    void BindPlayerTarget()
    {
        var player = PlayerPlayBootstrap.FindPlayer();
        if (player == null)
            return;

        target = player.transform;
        SnapToTarget();
    }

    static bool IsTargetAlive(Transform value)
    {
        return value != null;
    }
}
