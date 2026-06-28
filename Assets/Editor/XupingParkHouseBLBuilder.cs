using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 左下屋室内 — 按设计图布局；谜题：搜索箱子获斧头 → F 破坏倒塌储物柜。
/// </summary>
public static class XupingParkHouseBLBuilder
{
    const string ScenePath = "Assets/Scenes/XupingPark_HouseBL.scene";
    const float Tile = 2.56f;

    static readonly Color ColdTint = new Color(0.78f, 0.76f, 0.88f, 1f);

    static readonly string FloorPrefab = "Assets/pinzhuang/5_dibiao/dibiao_common/changjing_dibiao_mudiban.prefab";
    static readonly string WallH = "Assets/pinzhuang/1_high/zhuanshu/jianzhu_qiang_cuzhuang.prefab";
    static readonly string WallV = "Assets/pinzhuang/1_high/zhuanshu/jianzhu_qiang_cuzhuang_shu.prefab";
    static readonly string DoorPrefab = "Assets/pinzhuang/3_zhuanshu/junshiyingdi/jianzhu_dianzimen_posun_1.prefab";

    static readonly string CollapsedCabinetPrefab = "Assets/pinzhuang/4_jiaju/huojia_daoxia/guizi_down/guizi_down.prefab";
    static readonly string LootBoxPrefab = "Assets/pinzhuang/4_jiaju/baifang_zhuangbeixiang.prefab";
    static readonly string StovePrefab = "Assets/pinzhuang/4_jiaju/chaixie/jiaju_chufang_meiqilu.prefab";
    static readonly string SinkPrefab = "Assets/pinzhuang/4_jiaju/chaixie/jiaju_chufang_xiwanpen.prefab";
    static readonly string KitchenCounterPrefab = "Assets/pinzhuang/4_jiaju/baifang_chufangzhanban.prefab";
    static readonly string TablePrefab = "Assets/pinzhuang/4_jiaju/jiaju_jianlou/jiaju_jianlou_canzhuo.prefab";
    static readonly string ChairPrefab = "Assets/pinzhuang/4_jiaju/jiaju_jianlou/jiaju_jianlou_canyi.prefab";
    static readonly string BedPrefab = "Assets/pinzhuang/4_jiaju/chaixie/jiaju_chuang_pojiu_1.prefab";
    static readonly string WardrobePrefab = "Assets/pinzhuang/4_jiaju/jiaju_jianlou/jiaju_jianlou_yigui.prefab";
    static readonly string DeskPrefab = "Assets/pinzhuang/4_jiaju/jiaju_bangongzhuo_muwen.prefab";
    static readonly string OfficeChairPrefab = "Assets/pinzhuang/4_jiaju/jiaju_jingchaju_bangongyi.prefab";
    static readonly string ShowerPrefab = "Assets/pinzhuang/4_jiaju/chaixie/jiaju_cesuo_yugang.prefab";
    static readonly string ToiletPrefab = "Assets/pinzhuang/4_jiaju/chaixie/jiaju_cesuo_matong.prefab";
    static readonly string BathCabinetPrefab = "Assets/pinzhuang/4_jiaju/chaixie/jiaju_cesuo_xilianpen.prefab";
    static readonly string SofaPrefab = "Assets/pinzhuang/4_jiaju/jiaju_jianlou/jiaju_jianlou_danrenshafa.prefab";

    public static void BuildHouseBLInterior()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        scene.name = "XupingPark_HouseBL";

        var root = new GameObject("XupingPark_HouseBL");
        var floorRoot = CreateChild(root.transform, "Floor");
        var wallsRoot = CreateChild(root.transform, "Walls");
        var furnitureRoot = CreateChild(root.transform, "Furniture");
        var puzzleRoot = CreateChild(root.transform, "Puzzle");
        var doorsRoot = CreateChild(root.transform, "Doors");
        var playerRoot = CreateChild(root.transform, "Player");
        var labelsRoot = CreateChild(root.transform, "RoomLabels");

        // 整体室内 footprint 约 18×14
        FillFloor(floorRoot.transform, new Rect(-9f, -7f, 18f, 14f));
        BuildPerimeterWalls(wallsRoot.transform, -9f, 9f, -7f, 7f);
        BuildInteriorWalls(wallsRoot.transform);

        BuildKitchen(furnitureRoot.transform);
        BuildLivingRoom(furnitureRoot.transform);
        BuildBathroom(furnitureRoot.transform);
        BuildBedroom(furnitureRoot.transform);
        BuildLootChest(puzzleRoot.transform);
        BuildCollapsedCabinet(puzzleRoot.transform);

        PlaceRoomLabel(labelsRoot.transform, "厨房", new Vector3(-5.5f, 5f, 0f));
        PlaceRoomLabel(labelsRoot.transform, "客厅", new Vector3(2.5f, 2.5f, 0f));
        PlaceRoomLabel(labelsRoot.transform, "浴室", new Vector3(6.5f, 5.5f, 0f));
        PlaceRoomLabel(labelsRoot.transform, "卧室", new Vector3(0f, -4f, 0f));

        // 出口/入口：右侧门（见 左下角房间入口.png）
        PlacePrefabSafe(doorsRoot.transform, DoorPrefab, XupingParkEntryPoints.HouseBLExitVisual, "ExitDoorVisual");
        CreateExitDoor(doorsRoot.transform, XupingParkEntryPoints.HouseBLExitTrigger);

        SetupCamera(new Vector3(0f, 0f, -10f), 10f);
        CreatePlayer(playerRoot.transform, XupingParkEntryPoints.HouseBLSpawn);
        CreateInteractionUI();

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddSceneToBuildSettings(ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("左下屋室内场景已生成: " + ScenePath);
    }

    public static void UpdatePuzzlesOnly()
    {
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var root = GameObject.Find("XupingPark_HouseBL");
        if (root == null)
        {
            Debug.LogError("未找到 XupingPark_HouseBL，请先打开或生成左下屋场景。");
            return;
        }

        DestroyChild(root.transform, "Puzzle");
        var puzzleRoot = CreateChild(root.transform, "Puzzle");
        BuildLootChest(puzzleRoot.transform);
        BuildCollapsedCabinet(puzzleRoot.transform);

        Debug.LogWarning(
            "左下屋谜题已重建：会按 EntryPoints 重置储物柜位置。若你在场景里手动摆过，请改完后再保存场景。");

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Debug.Log("左下屋谜题已刷新：进门箱子(斧头) + 倒塌储物柜。");
    }

    static void DestroyChild(Transform parent, string childName)
    {
        var child = parent.Find(childName);
        if (child != null)
            Object.DestroyImmediate(child.gameObject);
    }

    static void BuildKitchen(Transform root)
    {
        var zone = CreateChild(root, "Kitchen");
        PlacePrefabSafe(zone.transform, StovePrefab, new Vector3(-6.5f, 5.5f, 0f), "Stove");
        PlacePrefabSafe(zone.transform, SinkPrefab, new Vector3(-7.5f, 3.5f, 0f), "Sink");
        PlacePrefabSafe(zone.transform, KitchenCounterPrefab, new Vector3(-6f, 4.2f, 0f), "Counter_A");
        PlacePrefabSafe(zone.transform, KitchenCounterPrefab, new Vector3(-7.2f, 5f, 0f), "Counter_B");

        // 厨房仅保留横向长桌（竖向长桌已移至卧室床右侧，避免卡 y=0.8 墙）
        PlacePrefabSafe(zone.transform, TablePrefab, new Vector3(-5f, 2.5f, 0f), "DiningTable_H");
        PlacePrefabSafe(zone.transform, ChairPrefab, new Vector3(-4.2f, 2.5f, 0f), "Bench_H");
        ApplyColdTint(zone);
    }

    static void BuildLivingRoom(Transform root)
    {
        var zone = CreateChild(root, "LivingRoom");
        PlacePrefabSafe(zone.transform, SofaPrefab, new Vector3(2f, 2f, 0f), "Sofa");
        ApplyColdTint(zone);
    }

    static void BuildBathroom(Transform root)
    {
        var zone = CreateChild(root, "Bathroom");
        // 右上角：淋浴间 / 厕所 / 浴室柜
        PlacePrefabSafe(zone.transform, ShowerPrefab, new Vector3(6.8f, 6f, 0f), "Shower");
        PlacePrefabSafe(zone.transform, ToiletPrefab, new Vector3(5.5f, 6.2f, 0f), "Toilet");
        PlacePrefabSafe(zone.transform, BathCabinetPrefab, new Vector3(7.2f, 4.8f, 0f), "BathCabinet");
        ApplyColdTint(zone);
    }

    static void BuildBedroom(Transform root)
    {
        var zone = CreateChild(root, "Bedroom");
        // 床架（床头朝右）、储物柜、桌子 + 两把椅子
        var bed = PlacePrefabSafe(zone.transform, BedPrefab, new Vector3(2f, -4.5f, 0f), "Bed");
        if (bed != null)
            bed.transform.rotation = Quaternion.Euler(0f, 0f, 90f);

        // 卧室固定储物柜（与设计图一致，不是通道谜题柜）
        PlacePrefabSafe(zone.transform, WardrobePrefab, new Vector3(-6.5f, -4f, 0f), "StorageCabinet");
        PlacePrefabSafe(zone.transform, DeskPrefab, new Vector3(-2f, -5.5f, 0f), "Desk");
        PlacePrefabSafe(zone.transform, OfficeChairPrefab, new Vector3(-2.8f, -5.2f, 0f), "Chair_A");
        PlacePrefabSafe(zone.transform, OfficeChairPrefab, new Vector3(-1.2f, -5.2f, 0f), "Chair_B");
        // 自厨房移出的竖向长桌 + 长椅（床右侧空地）
        PlacePrefabSafe(zone.transform, TablePrefab, new Vector3(5.5f, -4.2f, 0f), "DiningTable_V");
        PlacePrefabSafe(zone.transform, ChairPrefab, new Vector3(5.5f, -5f, 0f), "Bench_V");
        ApplyColdTint(zone);
    }

    static void BuildLootChest(Transform root)
    {
        // 客厅进门处箱子 — 搜索获得斧头（教程道具）
        var go = PlacePrefabSafe(root, LootBoxPrefab, new Vector3(4.8f, 0.2f, 0f), "AxeLootChest");
        if (go == null)
            return;

        ApplyColdTint(go);

        var trigger = go.GetComponent<BoxCollider2D>();
        if (trigger == null)
            trigger = go.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(2f, 1.8f);

        var loot = go.AddComponent<LootChestInteractable>();
        var so = new SerializedObject(loot);
        so.FindProperty("itemId").stringValue = XupingParkItems.Axe;
        so.FindProperty("prompt").stringValue = "搜索进门处的箱子";
        so.FindProperty("emptyPrompt").stringValue = "箱子是空的";
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void BuildCollapsedCabinet(Transform root)
    {
        // 倒塌储物柜：挡左侧走廊，位置以场景/EntryPoints 为准，运行时不再强制挪动
        var go = PlacePrefabSafe(
            root,
            CollapsedCabinetPrefab,
            XupingParkEntryPoints.HouseBLCollapsedCabinetPos,
            "CollapsedCabinet");
        if (go == null)
            return;

        go.transform.rotation = Quaternion.Euler(0f, 0f, XupingParkEntryPoints.HouseBLCollapsedCabinetRotationZ);
        ApplyColdTint(go);

        var col = go.GetComponent<BoxCollider2D>();
        if (col == null)
            col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = false;
        col.size = new Vector2(2.8f, 1.6f);

        var triggerGo = new GameObject("InteractTrigger");
        triggerGo.transform.SetParent(go.transform, false);
        triggerGo.transform.localPosition = Vector3.zero;
        var trigger = triggerGo.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(3.2f, 2f);

        var destroyable = triggerGo.AddComponent<DestroyableObstacleInteractable>();
        var so = new SerializedObject(destroyable);
        so.FindProperty("requiredItemId").stringValue = XupingParkItems.Axe;
        so.FindProperty("prompt").stringValue = "破坏倒塌的储物柜";
        so.FindProperty("needItemPrompt").stringValue = "需要斧头";
        so.FindProperty("visualTarget").objectReferenceValue = go.transform;
        so.FindProperty("blocker").objectReferenceValue = col;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void BuildInteriorWalls(Transform root)
    {
        // 卧室 | 上层 分隔：左侧通道已封闭，右侧留客厅门洞
        PlaceWallLine(root, WallH, new Vector2(-8.5f, 0.8f), new Vector2(4.5f, 0.8f), 4.5f);
        PlaceWallLine(root, WallH, new Vector2(5.5f, 0.8f), new Vector2(8.5f, 0.8f), 4.5f);

        // 厨房 | 客厅 分隔
        PlaceWallLine(root, WallV, new Vector2(-0.2f, 0.8f), new Vector2(-0.2f, 2.5f), 2.2f);
        PlaceWallLine(root, WallV, new Vector2(-0.2f, 5.5f), new Vector2(-0.2f, 7f), 2.2f);

        // 客厅 | 浴室 分隔
        PlaceWallLine(root, WallV, new Vector2(4.2f, 3.8f), new Vector2(4.2f, 7f), 2.2f);
        PlaceWallLine(root, WallH, new Vector2(4.2f, 3.8f), new Vector2(8.5f, 3.8f), 4.5f);

        // T 形结点补段，消除墙缝
        PlaceWallCap(root, WallH, new Vector2(-0.2f, 0.8f));
        PlaceWallCap(root, WallV, new Vector2(-0.2f, 0.8f));
        PlaceWallCap(root, WallH, new Vector2(4.2f, 3.8f));
        PlaceWallCap(root, WallV, new Vector2(4.2f, 3.8f));
    }

    static void BuildPerimeterWalls(Transform root, float left, float right, float bottom, float top)
    {
        const float offset = 0.35f;
        const float horizSpacing = 2.25f;
        var outerLeft = left - offset;
        var outerRight = right + offset;
        var outerBottom = bottom - offset;
        var outerTop = top + offset;

        // 顶/底外墙加密铺砖，消除段间缝隙
        PlaceWallLine(root, WallH, new Vector2(outerLeft, outerTop), new Vector2(outerRight, outerTop), horizSpacing);
        PlaceWallLine(root, WallH, new Vector2(outerLeft, outerBottom), new Vector2(outerRight, outerBottom), horizSpacing);
        PlaceWallLine(root, WallV, new Vector2(outerLeft, outerBottom), new Vector2(outerLeft, outerTop), 2.2f);
        // 右侧留门洞
        PlaceWallLine(root, WallV, new Vector2(outerRight, outerBottom), new Vector2(outerRight, 0f), 2.2f);
        PlaceWallLine(root, WallV, new Vector2(outerRight, 1.8f), new Vector2(outerRight, outerTop), 2.2f);

        // 四角补段，外墙转角衔接
        PlaceWallCap(root, WallH, new Vector2(outerLeft, outerTop));
        PlaceWallCap(root, WallH, new Vector2(outerRight, outerTop));
        PlaceWallCap(root, WallH, new Vector2(outerLeft, outerBottom));
        PlaceWallCap(root, WallH, new Vector2(outerRight, outerBottom));
    }

    static void PlaceWallCap(Transform parent, string prefabPath, Vector2 pos)
    {
        var wall = PlacePrefabSafe(parent, prefabPath, new Vector3(pos.x, pos.y, 0f), "WallCap");
        if (wall == null)
            return;

        var col = wall.GetComponent<BoxCollider2D>();
        if (col == null)
            col = wall.AddComponent<BoxCollider2D>();
        col.isTrigger = false;
    }

    static void FillFloor(Transform parent, Rect area)
    {
        for (var y = area.yMin; y < area.yMax; y += Tile)
        for (var x = area.xMin; x < area.xMax; x += Tile)
            PlacePrefabSafe(parent, FloorPrefab, new Vector3(x + Tile * 0.5f, y + Tile * 0.5f, 0f), "Floor");
    }

    static void PlaceWallLine(Transform parent, string prefabPath, Vector2 from, Vector2 to, float spacing)
    {
        var dir = to - from;
        var len = dir.magnitude;
        if (len < 0.01f)
            return;

        dir /= len;
        var steps = Mathf.Max(1, Mathf.RoundToInt(len / spacing));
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
        so.FindProperty("prompt").stringValue = "离开左下屋";
        so.FindProperty("targetSceneName").stringValue = "XupingPark_Outdoor";
        so.FindProperty("outdoorReturnPosition").vector2Value = XupingParkEntryPoints.OutdoorDoorBLInteract;
        so.FindProperty("requiresKey").boolValue = false;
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
