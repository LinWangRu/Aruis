using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 右上屋室内 — 需持警备室武器进入；击倒蜘蛛怪后用左下屋斧头破柜；书房获园区地图。
/// </summary>
public static class XupingParkHouseTRBuilder
{
    const string ScenePath = "Assets/Scenes/XupingPark_HouseTR.scene";
    const int FloorCols = 6;
    const int FloorRows = 5;
    const float WallOutOffset = 0.35f;
    const float PerimeterWallHSpacing = 2.25f;
    const float PerimeterWallVSpacing = 2.2f;
    const float InteriorWallHSpacing = 4.5f;

    const float UpperDividerY = 2f;
    const float LowerDividerY = -2f;
    const float CenterDividerX = 0f;
    const float ColBedClosetX = -3.3f;
    const float ColClosetStorageX = 3.3f;
    const float DoorY = 0f;
    const float DoorHalfHeight = 1.6f;
    const float RoomDoorHalfWidth = 1.6f;

    const string MonsterBedroomId = "tr_spider_bedroom";
    const string MonsterStorageId = "tr_spider_storage";

    static readonly Color ColdTint = new Color(0.78f, 0.76f, 0.88f, 1f);
    static readonly Color LivingFloorTint = new Color(0.92f, 0.90f, 0.86f, 1f);

    static readonly string FloorPrefab = "Assets/pinzhuang/5_dibiao/dibiao_common/changjing_dibiao_mudiban.prefab";
    static readonly string WallH = "Assets/pinzhuang/1_high/zhuanshu/jianzhu_qiang_cuzhuang.prefab";
    static readonly string WallV = "Assets/pinzhuang/1_high/zhuanshu/jianzhu_qiang_cuzhuang_shu.prefab";
    static readonly string DoorPrefab = "Assets/pinzhuang/3_zhuanshu/junshiyingdi/jianzhu_dianzimen_posun_1.prefab";
    static readonly string CollapsedCabinetPrefab = "Assets/pinzhuang/4_jiaju/huojia_daoxia/guizi_down/guizi_down.prefab";
    static readonly string MonsterPrefab = "Assets/pinzhuang/3_zhuanshu/ganran/ganran_shitouguai/shitouguai/shitouguai Variant.prefab";
    static readonly string LootBoxPrefab = "Assets/pinzhuang/4_jiaju/baifang_zhuangbeixiang.prefab";
    static readonly string MapPrefab = "Assets/pinzhuang/2_zawu/zawu_common/baifang_ditu.prefab";

    static readonly string StovePrefab = "Assets/pinzhuang/4_jiaju/chaixie/jiaju_chufang_meiqilu.prefab";
    static readonly string SinkPrefab = "Assets/pinzhuang/4_jiaju/chaixie/jiaju_chufang_xiwanpen.prefab";
    static readonly string KitchenCounterPrefab = "Assets/pinzhuang/4_jiaju/baifang_chufangzhanban.prefab";
    static readonly string SofaPrefab = "Assets/pinzhuang/4_jiaju/jiaju_jianlou/jiaju_jianlou_danrenshafa.prefab";
    static readonly string DiningTablePrefab = "Assets/pinzhuang/4_jiaju/zuhe/canzhuo_1.prefab";
    static readonly string BedPrefab = "Assets/pinzhuang/4_jiaju/chaixie/jiaju_chuang_pojiu_1.prefab";
    static readonly string WardrobePrefab = "Assets/pinzhuang/4_jiaju/jiaju_jianlou/jiaju_jianlou_yigui.prefab";
    static readonly string BookshelfPrefab = "Assets/pinzhuang/3_zhuanshu/chaoshi/baifang_chaoshi_huojia.prefab";
    static readonly string DeskPrefab = "Assets/pinzhuang/4_jiaju/jiaju_bangongzhuo_muwen.prefab";
    static readonly string OfficeChairPrefab = "Assets/pinzhuang/4_jiaju/jiaju_jingchaju_bangongyi.prefab";
    static readonly string GlobePrefab = "Assets/pinzhuang/2_zawu/zawu_common/baifang_diqiuyi.prefab";
    static readonly string ClothesPrefab = "Assets/pinzhuang/1_high/common/baifang_yifu.prefab";
    static readonly string ShoesPrefab = "Assets/pinzhuang/5_dibiao/dibiao_common/changjing_diaoluoxiezi.prefab";
    static readonly string StorageShelfPrefab = "Assets/pinzhuang/3_zhuanshu/chaoshi/zuhe_huojia_hao.prefab";

    struct HouseFootprint
    {
        public Rect Interior;
        public Vector2 FloorTile;
    }

    public static void BuildHouseTRInterior()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        scene.name = "XupingPark_HouseTR";

        var root = new GameObject("XupingPark_HouseTR");
        var floorRoot = CreateChild(root.transform, "Floor");
        var wallsRoot = CreateChild(root.transform, "Walls");
        var furnitureRoot = CreateChild(root.transform, "Furniture");
        var doorsRoot = CreateChild(root.transform, "Doors");
        var puzzleRoot = CreateChild(root.transform, "Puzzle");
        var playerRoot = CreateChild(root.transform, "Player");
        var labelsRoot = CreateChild(root.transform, "RoomLabels");

        puzzleRoot.AddComponent<HouseTRPuzzleReset>();

        var footprint = ComputeFootprint();

        FillFloorZones(floorRoot.transform, footprint);
        BuildPerimeterWalls(wallsRoot.transform, footprint);
        BuildInteriorWalls(wallsRoot.transform, footprint);

        BuildStudy(furnitureRoot.transform);
        BuildKitchen(furnitureRoot.transform);
        BuildLivingDining(furnitureRoot.transform);
        BuildBedroom(furnitureRoot.transform);
        BuildCloset(furnitureRoot.transform);
        BuildStorage(furnitureRoot.transform);

        BuildSpiderBedroomPassage(puzzleRoot.transform);
        BuildSpiderStorage(puzzleRoot.transform);
        BuildCollapsedCabinet(puzzleRoot.transform);
        BuildParkMapLoot(puzzleRoot.transform);

        PlaceRoomLabel(labelsRoot.transform, "书房", new Vector3(-4.5f, 4.8f, 0f));
        PlaceRoomLabel(labelsRoot.transform, "厨房", new Vector3(4.5f, 4.8f, 0f));
        PlaceRoomLabel(labelsRoot.transform, "客厅", new Vector3(2.5f, 0.5f, 0f));
        PlaceRoomLabel(labelsRoot.transform, "餐厅", new Vector3(-5.5f, 0.5f, 0f));
        PlaceRoomLabel(labelsRoot.transform, "卧室", new Vector3(-6.5f, -4.2f, 0f));
        PlaceRoomLabel(labelsRoot.transform, "衣服间", new Vector3(0f, -4.2f, 0f));
        PlaceRoomLabel(labelsRoot.transform, "储物间", new Vector3(6.5f, -4.2f, 0f));

        var exitX = footprint.Interior.xMin - WallOutOffset;
        PlacePrefabSafe(doorsRoot.transform, DoorPrefab, new Vector3(exitX + 0.95f, DoorY, 0f), "ExitDoorVisual");
        CreateExitDoor(doorsRoot.transform, new Vector2(exitX + 1.45f, DoorY));

        SetupCamera(new Vector3(0f, 0f, -10f), 10f);
        CreatePlayer(playerRoot.transform, new Vector3(
            footprint.Interior.xMin + XupingParkEntryPoints.HouseTRSpawnInsetFromLeft, DoorY, 0f));
        CreateInteractionUI();

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddSceneToBuildSettings(ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log($"右上屋室内场景已生成: {ScenePath} | 地板 {FloorCols}×{FloorRows}={footprint.Interior.width:F1}×{footprint.Interior.height:F1}");
    }

    public static void UpdatePuzzlesOnly()
    {
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var root = GameObject.Find("XupingPark_HouseTR");
        if (root == null)
        {
            Debug.LogError("未找到 XupingPark_HouseTR。");
            return;
        }

        DestroyChild(root.transform, "Puzzle");
        DestroyChild(root.transform, "Systems");

        var systems = CreateChild(root.transform, "Systems");
        systems.AddComponent<HouseTRPuzzleReset>();

        var puzzleRoot = CreateChild(root.transform, "Puzzle");
        BuildSpiderBedroomPassage(puzzleRoot.transform);
        BuildSpiderStorage(puzzleRoot.transform);
        BuildCollapsedCabinet(puzzleRoot.transform);
        BuildParkMapLoot(puzzleRoot.transform);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Debug.Log("右上屋谜题已刷新：蜘蛛怪 + 倒塌储物柜 + 储物间地图。");
    }

    static void DestroyChild(Transform parent, string childName)
    {
        var child = parent.Find(childName);
        if (child != null)
            Object.DestroyImmediate(child.gameObject);
    }

    static HouseFootprint ComputeFootprint()
    {
        var floorTile = GetPrefabDisplaySize(FloorPrefab);
        var w = FloorCols * floorTile.x;
        var h = FloorRows * floorTile.y;
        return new HouseFootprint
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

    static void FillFloorZones(Transform parent, HouseFootprint footprint)
    {
        var living = new Rect(footprint.Interior.xMin, LowerDividerY, footprint.Interior.width, UpperDividerY - LowerDividerY);
        FillFloorGrid(parent, footprint, ColdTint);
        TintFloorRect(parent, living, LivingFloorTint);
    }

    static void BuildStudy(Transform root)
    {
        var zone = CreateChild(root, "Study");
        PlacePrefabSafe(zone.transform, BookshelfPrefab, new Vector3(-7f, 5.5f, 0f), "Bookshelf_A");
        PlacePrefabSafe(zone.transform, BookshelfPrefab, new Vector3(-7f, 3.8f, 0f), "Bookshelf_B");
        PlacePrefabSafe(zone.transform, DeskPrefab, new Vector3(-4.5f, 4.5f, 0f), "Desk");
        PlacePrefabSafe(zone.transform, OfficeChairPrefab, new Vector3(-5.2f, 4.2f, 0f), "Chair");
        PlacePrefabSafe(zone.transform, GlobePrefab, new Vector3(-6.2f, 4.8f, 0f), "Globe");
        ApplyColdTint(zone);
    }

    static void BuildKitchen(Transform root)
    {
        var zone = CreateChild(root, "Kitchen");
        PlacePrefabSafe(zone.transform, KitchenCounterPrefab, new Vector3(6.5f, 5.8f, 0f), "Counter_Top");
        PlacePrefabSafe(zone.transform, KitchenCounterPrefab, new Vector3(7.2f, 4.5f, 0f), "Counter_Right");
        PlacePrefabSafe(zone.transform, KitchenCounterPrefab, new Vector3(5.5f, 3.2f, 0f), "Counter_Bottom");
        PlacePrefabSafe(zone.transform, StovePrefab, new Vector3(1.8f, 5.2f, 0f), "Stove");
        PlacePrefabSafe(zone.transform, SinkPrefab, new Vector3(6.8f, 3.8f, 0f), "Sink");
        ApplyColdTint(zone);
    }

    static void BuildLivingDining(Transform root)
    {
        var zone = CreateChild(root, "LivingDining");
        PlacePrefabSafe(zone.transform, SofaPrefab, new Vector3(2.5f, -0.6f, 0f), "Sofa");
        PlacePrefabSafe(zone.transform, DiningTablePrefab, new Vector3(-6.2f, 0.8f, 0f), "DiningTable");
        ApplyTint(zone, LivingFloorTint);
    }

    static void BuildBedroom(Transform root)
    {
        var zone = CreateChild(root, "Bedroom");
        var bed = PlacePrefabSafe(zone.transform, BedPrefab, new Vector3(-6.5f, -4.8f, 0f), "Bed");
        if (bed != null)
            bed.transform.rotation = Quaternion.Euler(0f, 0f, 180f);

        PlacePrefabSafe(zone.transform, WardrobePrefab, new Vector3(-7.8f, -5.5f, 0f), "Wardrobe");
        PlacePrefabSafe(zone.transform, ShoesPrefab, new Vector3(-6.5f, -3.4f, 0f), "Shoes");
        ApplyColdTint(zone);
    }

    static void BuildCloset(Transform root)
    {
        var zone = CreateChild(root, "Closet");
        PlacePrefabSafe(zone.transform, ClothesPrefab, new Vector3(-0.8f, -4.5f, 0f), "Clothes_A");
        PlacePrefabSafe(zone.transform, ClothesPrefab, new Vector3(0.8f, -4.8f, 0f), "Clothes_B");
        PlacePrefabSafe(zone.transform, WardrobePrefab, new Vector3(0f, -5.8f, 0f), "ClosetRack");
        ApplyColdTint(zone);
    }

    static void BuildStorage(Transform root)
    {
        var zone = CreateChild(root, "Storage");
        PlacePrefabSafe(zone.transform, StorageShelfPrefab, new Vector3(7.2f, -4.5f, 0f), "Shelf_Right");
        PlacePrefabSafe(zone.transform, StorageShelfPrefab, new Vector3(5.8f, -5.5f, 0f), "Shelf_Left");
        ApplyColdTint(zone);
    }

    static void BuildParkMapLoot(Transform root)
    {
        var pos = new Vector3(6.2f, -4.5f, 0f);
        PlacePrefabSafe(root, MapPrefab, pos + new Vector3(0.5f, 0.4f, 0f), "ParkMapOnShelf");

        var go = PlacePrefabSafe(root, LootBoxPrefab, pos, "ParkMapChest");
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
        so.FindProperty("itemId").stringValue = XupingParkItems.ParkMap;
        so.FindProperty("prompt").stringValue = "搜索储物间物资";
        so.FindProperty("emptyPrompt").stringValue = "已经拿过了";
        so.FindProperty("needClearPrompt").stringValue = "需要先击倒蜘蛛怪";
        so.FindProperty("requiredDefeatedMonsterIds").arraySize = 2;
        so.FindProperty("requiredDefeatedMonsterIds").GetArrayElementAtIndex(0).stringValue = MonsterBedroomId;
        so.FindProperty("requiredDefeatedMonsterIds").GetArrayElementAtIndex(1).stringValue = MonsterStorageId;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void BuildSpiderBedroomPassage(Transform root)
    {
        BuildMonster(
            root,
            "Spider_BedroomPassage",
            new Vector3(-4.5f, -1.6f, 0f),
            MonsterBedroomId,
            "攻击蜘蛛怪（堵在卧室与客厅之间）");
    }

    static void BuildSpiderStorage(Transform root)
    {
        BuildMonster(
            root,
            "Spider_StoragePath",
            new Vector3(5.8f, -3.8f, 0f),
            MonsterStorageId,
            "攻击蜘蛛怪（通往储物间）");
    }

    static void BuildMonster(Transform root, string name, Vector3 pos, string monsterId, string prompt)
    {
        var monster = PlacePrefabSafe(root, MonsterPrefab, pos, name);
        if (monster == null)
            return;

        ApplyColdTint(monster);

        var col = monster.GetComponent<BoxCollider2D>();
        if (col == null)
            col = monster.AddComponent<BoxCollider2D>();
        col.isTrigger = false;
        col.size = new Vector2(2.2f, 2.2f);

        var triggerGo = new GameObject("InteractTrigger");
        triggerGo.transform.SetParent(monster.transform, false);
        triggerGo.transform.localPosition = Vector3.zero;
        var trigger = triggerGo.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(2.8f, 2.8f);

        var interactable = triggerGo.AddComponent<MonsterInteractable>();
        var so = new SerializedObject(interactable);
        so.FindProperty("requiredWeaponId").stringValue = XupingParkItems.GuardWeapon;
        so.FindProperty("monsterId").stringValue = monsterId;
        so.FindProperty("prompt").stringValue = prompt;
        so.FindProperty("visualTarget").objectReferenceValue = monster.transform;
        so.FindProperty("blocker").objectReferenceValue = col;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void BuildCollapsedCabinet(Transform root)
    {
        var go = PlacePrefabSafe(root, CollapsedCabinetPrefab, new Vector3(-2f, 0.4f, 0f), "CollapsedCabinet_LivingDining");
        if (go == null)
            return;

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
        so.FindProperty("prompt").stringValue = "用斧头破坏倒塌的储物柜";
        so.FindProperty("needItemPrompt").stringValue = "需要斧头（左下屋）";
        so.FindProperty("needMonsterPrompt").stringValue = "需要先击倒蜘蛛怪";
        so.FindProperty("visualTarget").objectReferenceValue = go.transform;
        so.FindProperty("blocker").objectReferenceValue = col;
        so.FindProperty("requiredDefeatedMonsterIds").arraySize = 2;
        so.FindProperty("requiredDefeatedMonsterIds").GetArrayElementAtIndex(0).stringValue = MonsterBedroomId;
        so.FindProperty("requiredDefeatedMonsterIds").GetArrayElementAtIndex(1).stringValue = MonsterStorageId;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void BuildInteriorWalls(Transform root, HouseFootprint footprint)
    {
        var interior = footprint.Interior;

        PlaceHorizontalDividerMulti(root, footprint, UpperDividerY, -4f, 4f);
        PlaceHorizontalDividerMulti(root, footprint, LowerDividerY, -6.5f, 0f, 6.5f);

        PlaceWallLine(root, WallV, new Vector2(CenterDividerX, UpperDividerY + RoomDoorHalfWidth + 0.2f),
            new Vector2(CenterDividerX, interior.yMax - 0.5f), PerimeterWallVSpacing);

        PlaceWallLine(root, WallV, new Vector2(ColBedClosetX, interior.yMin + 0.5f),
            new Vector2(ColBedClosetX, LowerDividerY - RoomDoorHalfWidth - 0.2f), PerimeterWallVSpacing);
        PlaceWallLine(root, WallV, new Vector2(ColClosetStorageX, interior.yMin + 0.5f),
            new Vector2(ColClosetStorageX, LowerDividerY - RoomDoorHalfWidth - 0.2f), PerimeterWallVSpacing);
    }

    static void PlaceHorizontalDividerMulti(Transform root, HouseFootprint footprint, float y, params float[] doorCenters)
    {
        const float inset = 0.35f;
        var xMin = footprint.Interior.xMin + 0.5f;
        var xMax = footprint.Interior.xMax - 0.5f;

        var gaps = new List<(float min, float max)>();
        foreach (var center in doorCenters)
            gaps.Add((center - RoomDoorHalfWidth, center + RoomDoorHalfWidth));
        gaps.Sort((a, b) => a.min.CompareTo(b.min));

        var cursor = xMin;
        foreach (var gap in gaps)
        {
            if (gap.min - inset > cursor)
                PlaceWallLine(root, WallH, new Vector2(cursor, y), new Vector2(gap.min - inset, y), InteriorWallHSpacing);
            cursor = gap.max + inset;
        }

        if (cursor < xMax)
            PlaceWallLine(root, WallH, new Vector2(cursor, y), new Vector2(xMax, y), InteriorWallHSpacing);
    }

    static void BuildPerimeterWalls(Transform root, HouseFootprint footprint)
    {
        var f = footprint.Interior;
        var o = WallOutOffset;
        var top = f.yMax + o;
        var bottom = f.yMin - o;
        var left = f.xMin - o;
        var right = f.xMax + o;

        PlaceWallLine(root, WallH, new Vector2(f.xMin, top), new Vector2(f.xMax, top), PerimeterWallHSpacing);
        PlaceWallLine(root, WallH, new Vector2(f.xMin, bottom), new Vector2(f.xMax, bottom), PerimeterWallHSpacing);
        PlaceWallLine(root, WallV, new Vector2(left, DoorY - DoorHalfHeight), new Vector2(left, f.yMin), PerimeterWallVSpacing);
        PlaceWallLine(root, WallV, new Vector2(left, DoorY + DoorHalfHeight), new Vector2(left, f.yMax), PerimeterWallVSpacing);
        PlaceWallLine(root, WallV, new Vector2(right, f.yMin), new Vector2(right, f.yMax), PerimeterWallVSpacing);
    }

    static void FillFloorGrid(Transform parent, HouseFootprint footprint, Color tint)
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

    static void TintFloorRect(Transform parent, Rect area, Color tint)
    {
        foreach (var sr in parent.GetComponentsInChildren<SpriteRenderer>(true))
        {
            var p = sr.transform.position;
            if (p.x < area.xMin || p.x >= area.xMax || p.y < area.yMin || p.y >= area.yMax)
                continue;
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
        so.FindProperty("prompt").stringValue = "离开右上屋";
        so.FindProperty("targetSceneName").stringValue = "XupingPark_Outdoor";
        so.FindProperty("outdoorReturnPosition").vector2Value = XupingParkEntryPoints.OutdoorDoorTRInteract;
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

    static void ApplyColdTint(GameObject root) => ApplyTint(root, ColdTint);

    static void ApplyTint(GameObject root, Color tint)
    {
        foreach (var sr in root.GetComponentsInChildren<SpriteRenderer>(true))
            sr.color = new Color(tint.r, tint.g, tint.b, sr.color.a);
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
