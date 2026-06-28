using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
/// <summary>
/// 修复室外/室内可玩性：相机跟随、玩家可见性、脚本组件。
/// </summary>
public static class XupingParkGameplayFixer
{
    const string OutdoorPath = "Assets/Scenes/XupingPark_Outdoor.scene";

    public static void FixAllScenes()
    {
        FixScene(OutdoorPath, "XupingPark_Outdoor");
        FixScene("Assets/Scenes/XupingPark_HouseBL.scene", "XupingPark_HouseBL");
        FixScene("Assets/Scenes/XupingPark_HouseBR.scene", "XupingPark_HouseBR");
        FixScene("Assets/Scenes/XupingPark_HouseTR.scene", "XupingPark_HouseTR");
        FixScene("Assets/Scenes/XupingPark_GuardRoom.scene", "XupingPark_GuardRoom");
        Debug.Log("Gameplay 修复完成：相机跟随、玩家可见性、中文字体。");
    }

    static void FixScene(string scenePath, string rootName)
    {
        if (!System.IO.File.Exists(scenePath))
            return;

        EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        var player = FindPlayerTransform(rootName);
        if (player == null)
        {
            Debug.LogWarning("未找到 Player: " + scenePath);
            return;
        }

        EnsurePlayerComponents(player);
        player.localScale = new Vector3(PlayerVisualSettings.DotScale, PlayerVisualSettings.DotScale, 1f);

        var cam = Camera.main;
        if (cam != null)
        {
            cam.orthographic = true;
            if (cam.orthographicSize < 8f)
                cam.orthographicSize = 10f;

            var follow = cam.GetComponent<CameraFollow2D>();
            if (follow == null)
                follow = cam.gameObject.AddComponent<CameraFollow2D>();

            var so = new SerializedObject(follow);
            so.FindProperty("target").objectReferenceValue = player;
            so.FindProperty("offset").vector3Value = new Vector3(0f, 0f, -10f);
            so.FindProperty("smooth").floatValue = 0f;
            so.ApplyModifiedPropertiesWithoutUndo();

            cam.transform.position = player.position + new Vector3(0f, 0f, -10f);
        }

        EnsureInteractionUI(player);
        ApplyChineseFontToScene();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
    }

    static Transform FindPlayerTransform(string rootName)
    {
        var root = GameObject.Find(rootName);
        if (root != null)
        {
            var playerRoot = root.transform.Find("Player");
            if (playerRoot != null && playerRoot.childCount > 0)
                return playerRoot.GetChild(0);

            var nested = playerRoot != null ? playerRoot.Find("Player") : null;
            if (nested != null)
                return nested;
        }

        var tagged = GameObject.FindGameObjectWithTag("Player");
        return tagged != null ? tagged.transform : null;
    }

    static void EnsurePlayerComponents(Transform player)
    {
        GameObjectUtility.RemoveMonoBehavioursWithMissingScript(player.gameObject);

        if (!player.CompareTag("Player"))
            player.gameObject.tag = "Player";

        var sr = player.GetComponent<SpriteRenderer>();
        if (sr == null)
            sr = player.gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        sr.color = new Color(0.38f, 0.52f, 0.72f, 0.82f);
        sr.sortingOrder = 50;

        var rb = player.GetComponent<Rigidbody2D>();
        if (rb == null)
            rb = player.gameObject.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.bodyType = RigidbodyType2D.Dynamic;

        var col = player.GetComponent<CircleCollider2D>();
        if (col == null)
            col = player.gameObject.AddComponent<CircleCollider2D>();
        col.radius = PlayerVisualSettings.DotColliderRadius;

        if (player.GetComponent<SimpleTopDownMovement>() == null)
            player.gameObject.AddComponent<SimpleTopDownMovement>();

        if (player.GetComponent<PlayerInteractionController>() == null)
            player.gameObject.AddComponent<PlayerInteractionController>();
    }

    static void EnsureInteractionUI(Transform player)
    {
        var ui = Object.FindObjectOfType<InteractionPromptUI>();
        if (ui == null)
            return;

        var so = new SerializedObject(ui);
        var playerProp = so.FindProperty("player");
        if (playerProp != null && playerProp.objectReferenceValue == null)
        {
            playerProp.objectReferenceValue = player.GetComponent<PlayerInteractionController>();
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    static void ApplyChineseFontToScene()
    {
        var fontAsset = XupingParkUIAssetsSetup.GetOrCreateChineseFontAsset();
        if (fontAsset == null)
            return;

        foreach (var text in Object.FindObjectsOfType<TextMeshProUGUI>(true))
            XupingParkUIFontSetup.ApplyFontToText(text, fontAsset);
        foreach (var text in Object.FindObjectsOfType<TextMeshPro>(true))
            XupingParkUIFontSetup.ApplyFontToText(text, fontAsset);
    }
}
