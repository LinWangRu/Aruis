using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 警备室 — 开口向右的长通道；两排储物箱（每排2个），按顺序获得银币/扳手/铁皮弓/铁羽毛箭。
/// </summary>
public static class XupingParkGuardRoomBuilder
{
    const string ScenePath = "Assets/Scenes/XupingPark_GuardRoom.scene";
    const int FloorCols = 8;
    const int FloorRows = 2;
    const float WallOutOffset = 0.35f;
    const float PerimeterWallHSpacing = 2.25f;
    const float PerimeterWallVSpacing = 2.2f;
    const float DoorY = 0f;
    const float DoorHalfHeight = 1.6f;

    static readonly Color ColdTint = new Color(0.78f, 0.76f, 0.88f, 1f);

    static readonly string FloorPrefab = "Assets/pinzhuang/5_dibiao/dibiao_common/changjing_dibiao_mudiban.prefab";
    static readonly string WallH = "Assets/pinzhuang/1_high/zhuanshu/jianzhu_qiang_cuzhuang.prefab";
    static readonly string WallV = "Assets/pinzhuang/1_high/zhuanshu/jianzhu_qiang_cuzhuang_shu.prefab";
    static readonly string DoorPrefab = "Assets/pinzhuang/3_zhuanshu/junshiyingdi/jianzhu_dianzimen_posun_1.prefab";
    static readonly string LootBoxPrefab = "Assets/pinzhuang/4_jiaju/baifang_zhuangbeixiang.prefab";

    struct RoomFootprint
    {
        public Rect Interior;
        public Vector2 FloorTile;
    }

    struct ChestLoot
    {
        public string name;
        public int order;
        public GuardLootKind kind;
        public string itemId;
        public int amount;
        public string prompt;
    }

    static readonly ChestLoot[] ChestLoots =
    {
        new ChestLoot { name = "Chest_1_Silver", order = 0, kind = GuardLootKind.Silver, amount = 20, prompt = "搜索物资箱（银币）" },
        new ChestLoot { name = "Chest_2_Wrench", order = 1, kind = GuardLootKind.Item, itemId = XupingParkItems.Wrench, amount = 1, prompt = "搜索物资箱（扳手）" },
        new ChestLoot { name = "Chest_3_Bow", order = 2, kind = GuardLootKind.Item, itemId = XupingParkItems.GuardWeapon, amount = 1, prompt = "搜索物资箱（铁皮弓）" },
        new ChestLoot { name = "Chest_4_Arrows", order = 3, kind = GuardLootKind.Stack, itemId = XupingParkItems.IronFeatherArrow, amount = 100, prompt = "搜索物资箱（铁羽毛箭）" }
    };

    public static void BuildGuardRoomInterior()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        scene.name = "XupingPark_GuardRoom";

        var root = new GameObject("XupingPark_GuardRoom");
        var floorRoot = CreateChild(root.transform, "Floor");
        var wallsRoot = CreateChild(root.transform, "Walls");
        var lootRoot = CreateChild(root.transform, "Loot");
        var doorsRoot = CreateChild(root.transform, "Doors");
        var playerRoot = CreateChild(root.transform, "Player");
        var labelsRoot = CreateChild(root.transform, "Labels");

        var resetGo = CreateChild(root.transform, "Systems");
        resetGo.AddComponent<GuardRoomLootReset>();

        var footprint = ComputeFootprint();

        FillFloorGrid(floorRoot.transform, footprint, ColdTint);
        BuildPerimeterWalls(wallsRoot.transform, footprint);
        BuildLootChests(lootRoot.transform, footprint);

        PlaceRoomLabel(labelsRoot.transform, "警备室", new Vector3(0f, 2.2f, 0f));

        var exitX = footprint.Interior.xMax + WallOutOffset;
        PlacePrefabSafe(doorsRoot.transform, DoorPrefab, new Vector3(exitX - 0.95f, DoorY, 0f), "ExitDoorVisual");
        CreateExitDoor(doorsRoot.transform, new Vector2(exitX - 1.45f, DoorY));

        SetupCamera(new Vector3(0f, 0f, -10f), 9f);
        CreatePlayer(playerRoot.transform, new Vector3(
            footprint.Interior.xMax - XupingParkEntryPoints.GuardSpawnInsetFromRight, DoorY, 0f));
        CreateInteractionUI();

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddSceneToBuildSettings(ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log($"警备室场景已生成: {ScenePath}");
    }

    public static void UpdatePuzzlesOnly()
    {
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var root = GameObject.Find("XupingPark_GuardRoom");
        if (root == null)
        {
            Debug.LogError("未找到 XupingPark_GuardRoom。");
            return;
        }

        DestroyChild(root.transform, "Loot");
        DestroyChild(root.transform, "Systems");

        var systems = CreateChild(root.transform, "Systems");
        systems.AddComponent<GuardRoomLootReset>();

        var lootRoot = CreateChild(root.transform, "Loot");
        BuildLootChests(lootRoot.transform, ComputeFootprint());

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Debug.Log("警备室谜题已刷新：4 个顺序物资箱。");
    }

    static void DestroyChild(Transform parent, string childName)
    {
        var child = parent.Find(childName);
        if (child != null)
            Object.DestroyImmediate(child.gameObject);
    }

    static RoomFootprint ComputeFootprint()
    {
        var floorTile = GetPrefabDisplaySize(FloorPrefab);
        var w = FloorCols * floorTile.x;
        var h = FloorRows * floorTile.y;
        return new RoomFootprint
        {
            Interior = new Rect(-w * 0.5f, -h * 0.5f, w, h),
            FloorTile = floorTile
        };
    }

    static Vector2 GetPrefabDisplaySize(string prefabPath)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null)
            return Vector2.one;

        var sr = prefab.GetComponent<SpriteRenderer>();
        if (sr == null)
            return Vector2.one;

        if (sr.drawMode != SpriteDrawMode.Simple)
            return sr.size;

        return sr.sprite != null ? sr.sprite.bounds.size : sr.size;
    }

    static void BuildLootChests(Transform root, RoomFootprint footprint)
    {
        var interior = footprint.Interior;
        var rightColX = interior.xMax - 2.6f;
        var leftColX = interior.xMin + 2.6f;
        var upperY = 0.85f;
        var lowerY = -0.85f;

        var positions = new[]
        {
            new Vector3(rightColX, lowerY, 0f),
            new Vector3(rightColX, upperY, 0f),
            new Vector3(leftColX, lowerY, 0f),
            new Vector3(leftColX, upperY, 0f)
        };

        for (var i = 0; i < ChestLoots.Length; i++)
        {
            var loot = ChestLoots[i];
            PlaceLootChest(root, loot, positions[i]);
        }
    }

    static void PlaceLootChest(Transform root, ChestLoot loot, Vector3 pos)
    {
        var go = PlacePrefabSafe(root, LootBoxPrefab, pos, loot.name);
        if (go == null)
            return;

        ApplyColdTint(go);

        var trigger = go.GetComponent<BoxCollider2D>();
        if (trigger == null)
            trigger = go.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(2f, 1.8f);

        var interactable = go.AddComponent<GuardRoomLootChestInteractable>();
        var so = new SerializedObject(interactable);
        so.FindProperty("orderIndex").intValue = loot.order;
        so.FindProperty("lootKind").enumValueIndex = (int)loot.kind;
        so.FindProperty("itemId").stringValue = loot.itemId ?? "";
        so.FindProperty("amount").intValue = loot.amount;
        so.FindProperty("prompt").stringValue = loot.prompt;
        so.FindProperty("emptyPrompt").stringValue = "物资箱是空的";
        so.FindProperty("lockedPrompt").stringValue = "请先搜索前一个物资箱";
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void BuildPerimeterWalls(Transform root, RoomFootprint footprint)
    {
        var f = footprint.Interior;
        var o = WallOutOffset;
        var top = f.yMax + o;
        var bottom = f.yMin - o;
        var left = f.xMin - o;
        var right = f.xMax + o;

        PlaceWallLine(root, WallH, new Vector2(f.xMin, top), new Vector2(f.xMax, top), PerimeterWallHSpacing);
        PlaceWallLine(root, WallH, new Vector2(f.xMin, bottom), new Vector2(f.xMax, bottom), PerimeterWallHSpacing);
        PlaceWallLine(root, WallV, new Vector2(left, f.yMin), new Vector2(left, f.yMax), PerimeterWallVSpacing);
        PlaceWallLine(root, WallV, new Vector2(right, f.yMin), new Vector2(right, DoorY - DoorHalfHeight), PerimeterWallVSpacing);
        PlaceWallLine(root, WallV, new Vector2(right, DoorY + DoorHalfHeight), new Vector2(right, f.yMax), PerimeterWallVSpacing);
    }

    static void FillFloorGrid(Transform parent, RoomFootprint footprint, Color tint)
    {
        var interior = footprint.Interior;
        var tile = footprint.FloorTile;
        for (var row = 0; row < FloorRows; row++)
        for (var col = 0; col < FloorCols; col++)
        {
            var x = interior.xMin + (col + 0.5f) * tile.x;
            var y = interior.yMin + (row + 0.5f) * tile.y;
            var floor = PlacePrefabSafe(parent, FloorPrefab, new Vector3(x, y, 0f), "Floor");
            if (floor == null)
                continue;
            foreach (var sr in floor.GetComponentsInChildren<SpriteRenderer>(true))
                sr.color = new Color(tint.r, tint.g, tint.b, sr.color.a);
        }
    }

    static void PlaceWallLine(Transform parent, string prefabPath, Vector2 from, Vector2 to, float spacing)
    {
        var dir = to - from;
        var len = dir.magnitude;
        if (len < 0.01f)
            return;

        dir /= len;
        var steps = Mathf.Max(1, Mathf.CeilToInt(len / spacing));
        for (var i = 0; i <= steps; i++)
        {
            var t = i / (float)steps;
            var pos = Vector2.Lerp(from, to, t);
            var wall = PlacePrefabSafe(parent, prefabPath, new Vector3(pos.x, pos.y, 0f), "Wall");
            if (wall == null)
                continue;

            var col = wall.GetComponent<BoxCollider2D>();
            if (col == null)
                col = wall.AddComponent<BoxCollider2D>();
            col.isTrigger = false;
        }
    }

    static void CreateExitDoor(Transform parent, Vector2 pos)
    {
        var go = new GameObject("door_exit_outdoor");
        go.transform.SetParent(parent);
        go.transform.position = new Vector3(pos.x, pos.y, 0f);

        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(2f, 2.5f);

        var door = go.AddComponent<SceneDoorInteractable>();
        var so = new SerializedObject(door);
        so.FindProperty("prompt").stringValue = "离开警备室";
        so.FindProperty("targetSceneName").stringValue = "XupingPark_Outdoor";
        so.FindProperty("outdoorReturnPosition").vector2Value = XupingParkEntryPoints.OutdoorDoorGuardInteract;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void PlaceRoomLabel(Transform parent, string label, Vector3 pos)
    {
        var go = new GameObject("Label_" + label);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        var tmp = go.AddComponent<TextMeshPro>();
        tmp.text = label;
        tmp.fontSize = 3.5f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(1f, 1f, 1f, 0.35f);
    }

    static void ApplyColdTint(GameObject root)
    {
        foreach (var sr in root.GetComponentsInChildren<SpriteRenderer>(true))
            sr.color = new Color(ColdTint.r, ColdTint.g, ColdTint.b, sr.color.a);
    }

    static void CreatePlayer(Transform parent, Vector3 pos)
    {
        var go = new GameObject("Player");
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.tag = "Player";

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        sr.color = new Color(0.35f, 0.55f, 0.85f, 1f);
        sr.sortingOrder = 200;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        var col = go.AddComponent<CircleCollider2D>();
        col.radius = 0.45f;

        go.AddComponent<SimpleTopDownMovement>();
        go.AddComponent<PlayerInteractionController>();
    }

    static void CreateInteractionUI()
    {
        if (Object.FindObjectOfType<InteractionPromptUI>() != null)
            return;

        var canvasGo = new GameObject("InteractionUI");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>();
        canvasGo.AddComponent<GraphicRaycaster>();

        var textGo = new GameObject("Prompt");
        textGo.transform.SetParent(canvasGo.transform, false);
        var text = textGo.AddComponent<TextMeshProUGUI>();
        text.fontSize = 28;
        text.alignment = TextAlignmentOptions.Bottom;
        text.color = Color.white;

        var rect = text.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0f);
        rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.anchoredPosition = new Vector2(0f, 40f);
        rect.sizeDelta = new Vector2(600f, 60f);

        var ui = canvasGo.AddComponent<InteractionPromptUI>();
        var so = new SerializedObject(ui);
        so.FindProperty("promptText").objectReferenceValue = text;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void SetupCamera(Vector3 pos, float orthoSize)
    {
        var cam = Camera.main;
        if (cam == null)
            return;
        cam.transform.position = pos;
        cam.orthographic = true;
        cam.orthographicSize = orthoSize;
        cam.backgroundColor = new Color(0.1f, 0.09f, 0.13f, 1f);
    }

    static GameObject CreateChild(Transform parent, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        return go;
    }

    static GameObject PlacePrefabSafe(Transform parent, string prefabPath, Vector3 worldPos, string instanceName)
    {
        if (PinzhuangAssemblyHelper.HasMissingNestedPrefab(prefabPath))
        {
            Debug.LogWarning("Skip broken prefab: " + prefabPath);
            return null;
        }

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null)
        {
            Debug.LogWarning("Missing prefab: " + prefabPath);
            return null;
        }

        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.name = instanceName;
        instance.transform.SetParent(parent);
        instance.transform.position = worldPos;
        return instance;
    }

    static void AddSceneToBuildSettings(string path)
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (scenes.Exists(s => s.path == path))
            return;
        scenes.Add(new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
