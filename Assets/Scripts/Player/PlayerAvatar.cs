using UnityEngine;

/// <summary>
/// 挂在 Player 上，确保蓝点尺寸与碰撞体在场景加载后始终正确（不依赖静态 bootstrap 时序）。
/// </summary>
[DefaultExecutionOrder(-1000)]
[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerAvatar : MonoBehaviour
{
    int enforceFrames;

    void Awake()
    {
        PlayerPlayBootstrap.ApplyToPlayer(gameObject);
    }

    void OnEnable()
    {
        enforceFrames = 0;
        PlayerPlayBootstrap.ApplyToPlayer(gameObject);
    }

    void LateUpdate()
    {
        if (enforceFrames >= 5)
            return;

        PlayerPlayBootstrap.ApplyToPlayer(gameObject);
        enforceFrames++;
    }
}
