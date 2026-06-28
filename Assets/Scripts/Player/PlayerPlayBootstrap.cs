using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 每次加载场景：使用场景内 Player 标记作为出生点，配置蓝点与相机。
/// </summary>
public static class PlayerPlayBootstrap
{
    static Sprite dotSprite;
    static GameObject activePlayer;
    static bool subscribed;
    static string lastBootstrappedScene;
    static int lastBootstrappedFrame = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetState()
    {
        if (subscribed)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            subscribed = false;
        }

        activePlayer = null;
        dotSprite = null;
        lastBootstrappedScene = null;
        lastBootstrappedFrame = -1;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void RegisterSceneHook()
    {
        EnsureSceneHook();

        var scene = SceneManager.GetActiveScene();
        if (scene.IsValid() && scene.isLoaded)
            OnSceneLoaded(scene, LoadSceneMode.Single);
    }

    static void EnsureSceneHook()
    {
        if (subscribed)
            return;

        SceneManager.sceneLoaded += OnSceneLoaded;
        subscribed = true;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!scene.IsValid() || !scene.isLoaded)
            return;

        if (lastBootstrappedScene == scene.name && lastBootstrappedFrame == Time.frameCount)
            return;

        lastBootstrappedScene = scene.name;
        lastBootstrappedFrame = Time.frameCount;

        var sceneMarker = FindSceneLocalPlayer(scene);
        PurgeStrayPlayers(sceneMarker);

        var usedOutdoorReturn = false;
        var spawn = ResolveSpawnPosition(scene, sceneMarker, out usedOutdoorReturn);
        var player = sceneMarker ?? CreatePlayerInScene(scene, spawn);

        ApplyToPlayer(player);
        ApplySpawn(player, spawn);

        if (usedOutdoorReturn)
            EnsureSpawnLatch(player, spawn);

        activePlayer = player;

        var isOutdoor = scene.name.Contains("Outdoor");
        var isOutdoorReturn = isOutdoor && SceneTransitionContext.IsPendingOutdoorReturn;

        SetupCamera(player.transform, ResolveVisualMode(isOutdoor, isOutdoorReturn));
        SetupInteractionUI(player.GetComponent<PlayerInteractionController>());
        ChineseUIFontBootstrap.ApplyToAllTexts();

        if (usedOutdoorReturn)
            SceneTransitionContext.ConsumeOutdoorReturn();

        if (isOutdoor)
            SceneTransitionContext.ConsumeReturningToOutdoor();

        if (scene.name.Contains("HouseBL"))
            HouseBLPathBlockerFix.Apply(scene);

        if (scene.name.Contains("HouseTR"))
            InteriorAxeClearBootstrap.Apply(scene);
    }

    public static void ApplyToPlayer(GameObject player)
    {
        if (player == null)
            return;

        if (!player.activeSelf)
            player.SetActive(true);

        player.tag = "Player";
        player.transform.SetParent(null, false);
        player.transform.localScale = new Vector3(PlayerVisualSettings.DotScale, PlayerVisualSettings.DotScale, 1f);

        var sr = player.GetComponent<SpriteRenderer>();
        if (sr == null)
            sr = player.AddComponent<SpriteRenderer>();

        sr.enabled = true;
        sr.drawMode = SpriteDrawMode.Simple;
        sr.sprite = GetDotSprite();
        sr.color = PlayerVisualSettings.DotColor;
        sr.sortingOrder = PlayerVisualSettings.DotSortingOrder;

        var rb = player.GetComponent<Rigidbody2D>();
        if (rb == null)
            rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.simulated = true;

        var col = player.GetComponent<CircleCollider2D>();
        if (col == null)
            col = player.AddComponent<CircleCollider2D>();
        col.radius = PlayerVisualSettings.DotColliderRadius;
        col.isTrigger = false;
        col.enabled = true;

        if (player.GetComponent<SimpleTopDownMovement>() == null)
            player.AddComponent<SimpleTopDownMovement>();

        if (player.GetComponent<PlayerInteractionController>() == null)
            player.AddComponent<PlayerInteractionController>();

        if (player.GetComponent<PlayerAvatar>() == null)
            player.AddComponent<PlayerAvatar>();
    }

    static Vector3 ResolveSpawnPosition(Scene scene, GameObject sceneMarker, out bool usedOutdoorReturn)
    {
        usedOutdoorReturn = false;

        if (scene.name.Contains("Outdoor") && SceneTransitionContext.TryResolveOutdoorSpawn(out var outdoorPos))
        {
            usedOutdoorReturn = true;
            return outdoorPos;
        }

        if (sceneMarker != null)
            return sceneMarker.transform.position;

        if (XupingParkEntryPoints.TryGetIndoorSpawn(scene.name, out var indoorPos))
            return indoorPos;

        return GetDefaultSpawnPosition(scene.name);
    }

    static void PurgeStrayPlayers(GameObject keep)
    {
        foreach (var movement in Object.FindObjectsOfType<SimpleTopDownMovement>(true))
        {
            if (keep != null && movement.gameObject == keep)
                continue;

            Object.Destroy(movement.gameObject);
        }
    }

    static PlayerVisualMode ResolveVisualMode(bool isOutdoor, bool isOutdoorReturn)
    {
        if (!isOutdoor)
            return PlayerVisualMode.Interior;

        return isOutdoorReturn ? PlayerVisualMode.OutdoorReturn : PlayerVisualMode.OutdoorInitial;
    }

    public static GameObject FindPlayer()
    {
        if (activePlayer != null)
            return activePlayer;

        return FindSceneLocalPlayer(SceneManager.GetActiveScene());
    }

    static GameObject FindSceneLocalPlayer(Scene scene)
    {
        if (!scene.IsValid() || !scene.isLoaded)
            return null;

        foreach (var root in scene.GetRootGameObjects())
        {
            var found = FindPlayerInHierarchy(root.transform, scene);
            if (found != null)
                return found;
        }

        return null;
    }

    static GameObject FindPlayerInHierarchy(Transform node, Scene scene)
    {
        if (node == null || node.gameObject.scene != scene)
            return null;

        if (node.CompareTag("Player") && node.GetComponent<Rigidbody2D>() != null)
            return node.gameObject;

        for (var i = 0; i < node.childCount; i++)
        {
            var found = FindPlayerInHierarchy(node.GetChild(i), scene);
            if (found != null)
                return found;
        }

        return null;
    }

    static GameObject CreatePlayerInScene(Scene scene, Vector3 position)
    {
        var go = new GameObject("Player");
        go.tag = "Player";
        go.transform.position = position;
        SceneManager.MoveGameObjectToScene(go, scene);
        return go;
    }

    static void ApplySpawn(GameObject player, Vector3 spawn)
    {
        if (player == null)
            return;

        player.transform.SetParent(null, false);

        var rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.position = spawn;
        }
        else
        {
            player.transform.position = spawn;
        }

        Physics2D.SyncTransforms();
    }

    static void EnsureSpawnLatch(GameObject player, Vector3 spawn)
    {
        var latch = player.GetComponent<PlayerSpawnLatch>();
        if (latch == null)
            latch = player.AddComponent<PlayerSpawnLatch>();

        latch.Enforce(spawn, 6);
    }

    static Vector3 GetDefaultSpawnPosition(string sceneName)
    {
        if (sceneName.Contains("Outdoor"))
            return new Vector3(0f, -22f, 0f);

        return Vector3.zero;
    }

    static float GetOrthoSize(PlayerVisualMode mode)
    {
        switch (mode)
        {
            case PlayerVisualMode.Interior:
                return PlayerVisualSettings.InteriorOrthoSize;
            case PlayerVisualMode.OutdoorInitial:
            case PlayerVisualMode.OutdoorReturn:
                return PlayerVisualSettings.OutdoorOrthoSize;
            default:
                return PlayerVisualSettings.OutdoorOrthoSize;
        }
    }

    static void SetupCamera(Transform player, PlayerVisualMode mode)
    {
        var cam = GetGameplayCamera();
        if (cam == null)
            return;

        cam.orthographic = true;
        cam.orthographicSize = GetOrthoSize(mode);

        var follow = cam.GetComponent<CameraFollow2D>();
        if (follow == null)
            follow = cam.gameObject.AddComponent<CameraFollow2D>();

        follow.SetTarget(player);
    }

    static Camera GetGameplayCamera()
    {
        var main = Camera.main;
        if (main != null)
            return main;

        foreach (var cam in Object.FindObjectsOfType<Camera>())
        {
            if (cam.CompareTag("MainCamera"))
                return cam;
        }

        return Object.FindObjectOfType<Camera>();
    }

    static void SetupInteractionUI(PlayerInteractionController playerController)
    {
        InteractionPromptUI.EnsureInstance(playerController);
    }

    static Sprite GetDotSprite()
    {
        if (dotSprite != null)
            return dotSprite;

        const int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        var center = (size - 1) * 0.5f;
        var radius = size * 0.42f;

        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                tex.SetPixel(x, y, dist <= radius ? Color.white : Color.clear);
            }
        }

        tex.Apply();
        dotSprite = Sprite.Create(
            tex,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            PlayerVisualSettings.DotSpritePixelsPerUnit);
        return dotSprite;
    }
}
