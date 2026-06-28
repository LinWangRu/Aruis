using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 已停用：不在运行时自动改场景物体。保留空壳以免旧引用报错。
/// </summary>
public static class SceneInteractableBootstrap
{
    public static void EnsureForActiveScene()
    {
    }

    public static Transform GetPropRoot(Transform node) => node;
}
