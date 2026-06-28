using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class XupingParkOutdoorBuilder
{
    const string OutdoorScenePath = "Assets/Scenes/XupingPark_Outdoor.scene";
    const float Tile = 5.12f;

    static readonly string GroundPrefab = "Assets/pinzhuang/5_dibiao/dibiao_common/changjing_dibiao_wuzi.prefab";
    static readonly string RoadPrefab = "Assets/pinzhuang/5_dibiao/dibiao_common/changjing_dibiao_malu.prefab";
    static readonly string SidewalkPrefab = "Assets/pinzhuang/5_dibiao/dibiao_common/changjing_dibiao_fangkuaizhuan.prefab";
    static readonly string PassageGroundPrefab = "Assets/pinzhuang/5_dibiao/dibiao_common/changjing_dibiao_mudiban.prefab";
    static readonly string CrackPrefab = "Assets/pinzhuang/5_dibiao/dibiao_common/changjing_dibiao_lieheng.prefab";
    static readonly string RoofDing1Prefab = "Assets/pinzhuang/1_high/zhuanshu/changjing_ding_wuzi1.prefab";
    static readonly string RoofDing2Prefab = "Assets/pinzhuang/1_high/zhuanshu/changjing_ding_wuzi2.prefab";
    static readonly string RoofCorrugatedPrefab = "Assets/pinzhuang/1_high/zhuanshu/jianzhu_wuding_tiepeng.prefab";
    static readonly string RoofCorrugatedPatchPrefab = "Assets/pinzhuang/1_high/zhuanshu/jianzhu_wuding_tiepeng_buding.prefab";
    static readonly string DoorCanopyPrefab = "Assets/pinzhuang/1_high/zhuanshu/jianzhu_wuding_chuang_dingpeng.prefab";
    static readonly string WallH = "Assets/pinzhuang/1_high/zhuanshu/jianzhu_qiang_cuzhuang.prefab";
    static readonly string WallV = "Assets/pinzhuang/1_high/zhuanshu/jianzhu_qiang_cuzhuang_shu.prefab";
    static readonly string DoorPrefab = "Assets/pinzhuang/3_zhuanshu/junshiyingdi/jianzhu_dianzimen_posun_1.prefab";
    static readonly string GatePrefab = "Assets/pinzhuang/1_high/common/yingdi_weilan_muzhuang_heng.prefab";
    static readonly string FencePrefab = "Assets/pinzhuang/2_zawu/zawu_common/baifang_caizhulan.prefab";
    static readonly string CarBodyPrefab = "Assets/pinzhuang/3_zhuanshu/junshiyingdi/baifang_pokache_cheshen_po.prefab";
    static readonly string CarHoodPrefab = "Assets/pinzhuang/3_zhuanshu/junshiyingdi/baifang_pokache_chetou.prefab";
    static readonly string CarWheelPrefab = "Assets/pinzhuang/3_zhuanshu/junshiyingdi/baifang_pokache_lunzi.prefab";
    static readonly string DebrisPrefab = "Assets/pinzhuang/2_zawu/zawu_common/zhawu_shizuan.prefab";
    static readonly string VinePrefab1 = "Assets/pinzhuang/1_high/zhuanshu/zhiwu_pashanhu_1.prefab";
    static readonly string VinePrefab2 = "Assets/pinzhuang/1_high/zhuanshu/zhiwu_pashanhu_2.prefab";
    static readonly string VineTengPrefab = "Assets/pinzhuang/1_high/zhuanshu/zhiwu_teng.prefab";

    static readonly Color ColdTint = new Color(0.78f, 0.76f, 0.88f, 1f);

    static readonly string[] TopLeftPlantPrefabs =
    {
        "Assets/pinzhuang/2_zawu/changjing_zhongzhi/zhongzhi_zuhe_caoyao_chengshu.prefab",
        "Assets/pinzhuang/2_zawu/changjing_zhongzhi/zhongzhi_zuhe_zhuma_chengshu.prefab",
        "Assets/pinzhuang/2_zawu/changjing_zhongzhi/zhongzhi_zuhe_yumi_chengshu.prefab",
        "Assets/pinzhuang/5_dibiao/dibiao_common/zhiwu_guanmucong_hui.prefab",
        "Assets/pinzhuang/1_high/zhuanshu/zhiwu_pashanhu_1.prefab"
    };

    static readonly string[] CourtyardPlantPrefabs =
    {
        "Assets/pinzhuang/5_dibiao/dibiao_common/changjing_dibiao_huacong.prefab",
        "Assets/pinzhuang/2_zawu/changjing_zhongzhi/zhongzhi_mantuoluo_chengshu.prefab",
        "Assets/pinzhuang/5_dibiao/dibiao_common/zhiwu_shu_shuzhuang.prefab",
        "Assets/pinzhuang/5_dibiao/dibiao_common/zhiwu_guanmucong_bai.prefab",
        "Assets/pinzhuang/2_zawu/changjing_zhongzhi/zhongzhi_zuhe_caoyao_chengshu.prefab"
    };

    static readonly (string id, string scene, string prompt, Vector2 pos, bool needsKey, string keyId, bool needsItem, string itemId, string blockedPrompt)[] Doors =
    {
        ("door_house_bl", "XupingPark_HouseBL", "进入左下屋", XupingParkEntryPoints.OutdoorDoorBL, false, "", false, "", ""),
        ("door_house_br", "XupingPark_HouseBR", "进入右下屋", XupingParkEntryPoints.OutdoorDoorBR, false, "", false, "", ""),
        ("door_house_tr", "XupingPark_HouseTR", "进入右上屋", XupingParkEntryPoints.OutdoorDoorTR, false, "", true, XupingParkItems.GuardWeapon, "需要武器"),
        ("door_guard", "XupingPark_GuardRoom", "进入警备室", XupingParkEntryPoints.OutdoorDoorGuard, true, XupingParkItems.GuardRoomKey, false, "", "需要警备室钥匙"),
        ("door_gate", "", "离开园区（需园区钥匙）", new Vector2(0f, 24f), true, XupingParkItems.ParkGateKey, false, "", "需要园区钥匙")
    };

    public static void RebuildAllScenes()
    {
        if (!EditorUtility.DisplayDialog(
                "重建全部需平园区场景",
                "此操作会覆盖 Floor / Walls / Furniture，你在编辑器里手动对齐的地板与外墙将全部丢失。\n\n" +
                "若只想更新箱子、钥匙、怪物等谜题，请改用各场景的「Update Puzzles Only」菜单。\n\n确定要继续全量重建吗？",
                "继续全量重建",
                "取消"))
            return;

        XupingParkOutdoorBuilder.BuildOutdoorScene();
        XupingParkHouseBLBuilder.BuildHouseBLInterior();
        XupingParkHouseBRBuilder.BuildHouseBRInterior();
        XupingParkGuardRoomBuilder.BuildGuardRoomInterior();
        XupingParkHouseTRBuilder.BuildHouseTRInterior();
        Debug.Log("需平园区全部场景已重建。");
    }

    public static void BuildOutdoorScene()
    {
        EnsurePlaceholderScenes();

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        scene.name = "XupingPark_Outdoor";

        var root = new GameObject("XupingPark_Outdoor");
        var groundRoot = CreateChild(root.transform, "Ground");
        var roadRoot = CreateChild(root.transform, "MainRoad");
        var housesRoot = CreateChild(root.transform, "Houses");
        var guardRoot = CreateChild(root.transform, "GuardRoom");
        var courtyardRoot = CreateChild(root.transform, "RightCourtyard");
        var plantsRoot = CreateChild(root.transform, "TopLeft_Plants");
        var propsRoot = CreateChild(root.transform, "Props");
        var doorsRoot = CreateChild(root.transform, "Doors");
        var playerRoot = CreateChild(root.transform, "Player");

        TileRect(groundRoot.transform, GroundPrefab, -6, -6, 6, 6);
        TileRect(roadRoot.transform, RoadPrefab, -1, -5, 1, 5);
        TileRect(roadRoot.transform, SidewalkPrefab, -2, -5, -2, 5);
        TileRect(roadRoot.transform, SidewalkPrefab, 2, -5, 2, 5);

        // 平头实心屋顶：俯视只见顶面，不见室内
        BuildOutdoorFlatHouse(housesRoot.transform, "House_BottomLeft", new Vector2(-22f, -16f), new Vector2(16f, 12f), DoorSide.Right);
        BuildOutdoorFlatHouse(housesRoot.transform, "House_BottomRight", new Vector2(22f, -17f), new Vector2(14f, 11f), DoorSide.Left);
        BuildOutdoorFlatHouse(housesRoot.transform, "House_TopRight", new Vector2(22f, 17f), new Vector2(14f, 11f), DoorSide.Left);
        BuildOpenGuardPassage(guardRoot.transform);

        var courtyardCenter = new Vector2(22f, 0f);
        var courtyardSize = new Vector2(12f, 20f);
        BuildRightCourtyard(courtyardRoot.transform, courtyardCenter, courtyardSize);
        ScatterPlants(plantsRoot.transform, new Rect(-36f, 4f, 18f, 20f), TopLeftPlantPrefabs, 24, 20260615);

        PlaceAbandonedCarOnMainRoadRight(propsRoot.transform, 0f);
        PlaceGate(propsRoot.transform, new Vector3(0f, 26f, 0f));

        foreach (var door in Doors)
            CreateDoorTrigger(doorsRoot.transform, door);

        SetupCamera(new Vector3(0f, 0f, -10f), 18f);
        CreatePlayer(playerRoot.transform, new Vector3(0f, -22f, 0f));
        CreateInteractionUI();

        EditorSceneManager.SaveScene(scene, OutdoorScenePath);
        AddScenesToBuildSettings();
        AssetDatabase.SaveAssets();
        Debug.Log("需平园区室外场景已重建: " + OutdoorScenePath);
    }

    public static void UpdateOutdoorDoorsOnly()
    {
        var scene = EditorSceneManager.OpenScene(OutdoorScenePath, OpenSceneMode.Single);
        var outdoorRoot = GameObject.Find("XupingPark_Outdoor");
        if (outdoorRoot == null)
        {
            Debug.LogError("未找到 XupingPark_Outdoor。");
            return;
        }

        var doorsRoot = outdoorRoot.transform.Find("Doors");
        if (doorsRoot == null)
        {
            Debug.LogError("未找到室外 Doors 节点。");
            return;
        }

        foreach (var door in Doors)
        {
            var go = doorsRoot.transform.Find(door.id);
            if (go == null)
            {
                Debug.LogWarning("缺少门触发器: " + door.id);
                continue;
            }

            go.position = new Vector3(door.pos.x, door.pos.y, 0f);

            var interactable = go.GetComponent<SceneDoorInteractable>();
            if (interactable == null)
                interactable = go.gameObject.AddComponent<SceneDoorInteractable>();

            var so = new SerializedObject(interactable);
            so.FindProperty("prompt").stringValue = door.prompt;
            so.FindProperty("targetSceneName").stringValue = door.scene;
            so.FindProperty("requiresKey").boolValue = door.needsKey;
            so.FindProperty("requiredKeyId").stringValue = string.IsNullOrEmpty(door.keyId) ? XupingParkItems.ParkGateKey : door.keyId;
            so.FindProperty("needKeyPrompt").stringValue = string.IsNullOrEmpty(door.blockedPrompt) ? "需要钥匙" : door.blockedPrompt;
            so.FindProperty("requiresItem").boolValue = door.needsItem;
            so.FindProperty("requiredItemId").stringValue = door.itemId;
            so.FindProperty("needItemPrompt").stringValue = string.IsNullOrEmpty(door.blockedPrompt) ? "需要武器" : door.blockedPrompt;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("室外门规则已刷新（位置未改动）。");
    }

    public static void EnsurePlaceholderScenesMenu()
    {
        EnsurePlaceholderScenes();
        AddScenesToBuildSettings();
        Debug.Log("室内占位场景已创建。");
    }

    static void EnsurePlaceholderScenes()
    {
        CreatePlaceholderScene("Assets/Scenes/XupingPark_HouseBL.scene", "左下屋（占位）");
        CreatePlaceholderScene("Assets/Scenes/XupingPark_HouseBR.scene", "右下屋（占位）");
        CreatePlaceholderScene("Assets/Scenes/XupingPark_HouseTR.scene", "右上屋（占位）");
        CreatePlaceholderScene("Assets/Scenes/XupingPark_GuardRoom.scene", "警备室（占位）");
    }

    static void CreatePlaceholderScene(string path, string label)
    {
        if (File.Exists(path))
            return;

        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var marker = new GameObject(label);
        var text = marker.AddComponent<TextMeshPro>();
        text.text = label + "\n（待设计）";
        text.fontSize = 6;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        SetupCamera(new Vector3(0f, 0f, -10f), 8f);
        EditorSceneManager.SaveScene(scene, path);
    }

    static void AddScenesToBuildSettings()
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        var paths = new[]
        {
            OutdoorScenePath,
            "Assets/Scenes/XupingPark_HouseBL.scene",
            "Assets/Scenes/XupingPark_HouseBR.scene",
            "Assets/Scenes/XupingPark_HouseTR.scene",
            "Assets/Scenes/XupingPark_GuardRoom.scene"
        };

        foreach (var path in paths)
        {
            if (!File.Exists(path))
                continue;
            if (scenes.Exists(s => s.path == path))
                continue;
            scenes.Add(new EditorBuildSettingsScene(path, true));
        }

        EditorBuildSettings.scenes = scenes.ToArray();
    }

    enum DoorSide { Left, Right }

    /// <summary>
    /// 室外平头建筑：内部铺满屋顶贴图，外圈墙体，俯视不见室内。
    /// </summary>
    static void BuildOutdoorFlatHouse(Transform parent, string name, Vector2 center, Vector2 size, DoorSide doorSide)
    {
        var shell = CreateChild(parent, name);
        shell.transform.position = Vector3.zero;

        var halfW = size.x * 0.5f;
        var halfH = size.y * 0.5f;
        var left = center.x - halfW;
        var right = center.x + halfW;
        var bottom = center.y - halfH;
        var top = center.y + halfH;

        var roofRoot = CreateChild(shell.transform, "RoofFill");
        FillSolidRoof(roofRoot.transform, new Rect(left, bottom, size.x, size.y));

        var wallRoot = CreateChild(shell.transform, "OuterWalls");
        const float doorGap = 3.2f;
        PlacePerimeterWalls(wallRoot.transform, left, right, bottom, top, doorSide, center, doorGap);

        var doorPos = new Vector2(doorSide == DoorSide.Left ? left - 0.25f : right + 0.25f, center.y);
        PlacePrefabSafe(shell.transform, DoorPrefab, new Vector3(doorPos.x, doorPos.y, 0f), "DoorVisual");
        PlaceStreetDoorway(shell.transform, doorPos, doorSide);
        ScatterBuildingAtmosphere(shell.transform, new Rect(left, bottom, size.x, size.y), doorSide);
        ApplyColdTint(shell);

        var blocker = shell.AddComponent<BoxCollider2D>();
        blocker.size = size;
        blocker.offset = center;
    }

    /// <summary>
    /// 横向露天警备室通道：无屋顶，门口朝主街（东侧）。
    /// </summary>
    static void BuildOpenGuardPassage(Transform parent)
    {
        var center = new Vector2(-24f, 0f);
        var size = new Vector2(20f, 5.5f);
        var root = CreateChild(parent, "GuardPassage_Open");
        var halfW = size.x * 0.5f;
        var halfH = size.y * 0.5f;
        var left = center.x - halfW;
        var right = center.x + halfW;
        var bottom = center.y - halfH;
        var top = center.y + halfH;

        TileRectArea(root.transform, PassageGroundPrefab, new Rect(left, bottom, size.x, size.y), 2.4f, "PassageGround");

        var wallRoot = CreateChild(root.transform, "SideWalls");
        PlaceWallLine(wallRoot.transform, WallH, new Vector2(left, top), new Vector2(right, top), 4.6f);
        PlaceWallLine(wallRoot.transform, WallH, new Vector2(left, bottom), new Vector2(right, bottom), 4.6f);
        PlaceWallLine(wallRoot.transform, WallV, new Vector2(left, bottom), new Vector2(left, top), 2.2f);

        const float doorGap = 3.2f;
        PlaceWallLine(wallRoot.transform, WallV, new Vector2(right, bottom), new Vector2(right, center.y - doorGap * 0.5f), 2.2f);
        PlaceWallLine(wallRoot.transform, WallV, new Vector2(right, center.y + doorGap * 0.5f), new Vector2(right, top), 2.2f);

        var doorPos = new Vector2(right + 0.25f, center.y);
        PlacePrefabSafe(root.transform, DoorPrefab, new Vector3(doorPos.x, doorPos.y, 0f), "DoorVisual");
        PlaceStreetDoorway(root.transform, doorPos, DoorSide.Right);
        ScatterBuildingAtmosphere(root.transform, new Rect(left, bottom, size.x, size.y), DoorSide.Right);
        ApplyColdTint(root);
    }

    static void FillSolidRoof(Transform parent, Rect area)
    {
        var alt = false;
        const float dingStepX = 2.8f;
        const float dingStepY = 1.45f;
        for (var y = area.yMin; y < area.yMax; y += dingStepY)
        for (var x = area.xMin; x < area.xMax; x += dingStepX)
        {
            var prefab = alt ? RoofDing2Prefab : RoofDing1Prefab;
            alt = !alt;
            PlacePrefabSafe(parent, prefab, new Vector3(x + dingStepX * 0.5f, y + dingStepY * 0.5f, 0f), "RoofBase");
        }

        const float stepX = 1.22f;
        const float stepY = 1.35f;
        for (var y = area.yMin + 0.2f; y < area.yMax; y += stepY)
        for (var x = area.xMin + 0.2f; x < area.xMax; x += stepX)
        {
            var patch = ((int)(x * 10) + (int)(y * 10)) % 5 == 0
                ? RoofCorrugatedPatchPrefab
                : RoofCorrugatedPrefab;
            PlacePrefabSafe(parent, patch, new Vector3(x, y, 0f), "RoofCorrugated");
        }
    }

    static void PlaceStreetDoorway(Transform parent, Vector2 doorPos, DoorSide doorSide)
    {
        var towardRoad = doorSide == DoorSide.Right ? 1f : -1f;
        var canopyPos = doorPos + new Vector2(towardRoad * 1.15f, 0.35f);
        var canopy = PlacePrefabSafe(parent, DoorCanopyPrefab, new Vector3(canopyPos.x, canopyPos.y, 0f), "DoorCanopy");
        if (canopy != null)
        {
            var scale = canopy.transform.localScale;
            scale.x = towardRoad > 0 ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
            canopy.transform.localScale = scale;
        }

        PlacePrefabSafe(parent, VinePrefab1, new Vector3(canopyPos.x - towardRoad * 0.55f, canopyPos.y + 0.75f, 0f), "CanopyVine_A");
        PlacePrefabSafe(parent, VinePrefab2, new Vector3(canopyPos.x + towardRoad * 0.35f, canopyPos.y - 0.35f, 0f), "CanopyVine_B");
        PlacePrefabSafe(parent, VineTengPrefab, new Vector3(doorPos.x + towardRoad * 0.15f, doorPos.y - 0.85f, 0f), "WallVine");
        PlacePrefabSafe(parent, VinePrefab1, new Vector3(doorPos.x - towardRoad * 0.4f, doorPos.y + 0.5f, 0f), "WallVine_B");
    }

    static void ScatterBuildingAtmosphere(Transform parent, Rect area, DoorSide doorSide)
    {
        var rng = new System.Random(20260616 + (int)area.x);
        for (var i = 0; i < 5; i++)
        {
            var x = area.xMin + (float)rng.NextDouble() * area.width;
            var y = area.yMin + (float)rng.NextDouble() * area.height;
            PlacePrefabSafe(parent, DebrisPrefab, new Vector3(x, y, 0f), "Debris_" + i);
        }

        for (var i = 0; i < 3; i++)
        {
            var edgeX = doorSide == DoorSide.Right ? area.xMax - 0.6f : area.xMin + 0.6f;
            var y = area.yMin + (float)rng.NextDouble() * area.height;
            PlacePrefabSafe(parent, VinePrefab2, new Vector3(edgeX, y, 0f), "EdgeVine_" + i);
        }

        PlacePrefabSafe(parent, CrackPrefab, new Vector3(area.center.x, area.yMin + 0.4f, 0f), "GroundCrack");
    }

    static void ApplyColdTint(GameObject root)
    {
        foreach (var sr in root.GetComponentsInChildren<SpriteRenderer>(true))
            sr.color = new Color(ColdTint.r, ColdTint.g, ColdTint.b, sr.color.a);
    }

    static void PlacePerimeterWalls(
        Transform parent,
        float left,
        float right,
        float bottom,
        float top,
        DoorSide doorSide,
        Vector2 center,
        float doorGap)
    {
        var outOffset = 0.35f;
        PlaceWallLine(parent, WallH, new Vector2(left, top + outOffset), new Vector2(right, top + outOffset), 4.6f);
        PlaceWallLine(parent, WallH, new Vector2(left, bottom - outOffset), new Vector2(right, bottom - outOffset), 4.6f);

        if (doorSide == DoorSide.Left)
        {
            PlaceWallLine(parent, WallV, new Vector2(left - outOffset, bottom), new Vector2(left - outOffset, center.y - doorGap * 0.5f), 2.2f);
            PlaceWallLine(parent, WallV, new Vector2(left - outOffset, center.y + doorGap * 0.5f), new Vector2(left - outOffset, top), 2.2f);
            PlaceWallLine(parent, WallV, new Vector2(right + outOffset, bottom), new Vector2(right + outOffset, top), 2.2f);
        }
        else
        {
            PlaceWallLine(parent, WallV, new Vector2(left - outOffset, bottom), new Vector2(left - outOffset, top), 2.2f);
            PlaceWallLine(parent, WallV, new Vector2(right + outOffset, bottom), new Vector2(right + outOffset, center.y - doorGap * 0.5f), 2.2f);
            PlaceWallLine(parent, WallV, new Vector2(right + outOffset, center.y + doorGap * 0.5f), new Vector2(right + outOffset, top), 2.2f);
        }
    }

    /// <summary>
    /// 右下与右上屋之间的庭院：篱笆围合，内部花草树木；汽车在篱笆外靠主路。
    /// </summary>
    static void BuildRightCourtyard(Transform parent, Vector2 center, Vector2 size)
    {
        var root = CreateChild(parent, "Courtyard");
        var halfW = size.x * 0.5f;
        var halfH = size.y * 0.5f;
        var left = center.x - halfW;
        var right = center.x + halfW;
        var bottom = center.y - halfH;
        var top = center.y + halfH;

        var fenceRoot = CreateChild(root.transform, "Fence");
        const float fenceStep = 1.15f;
        PlaceWallLine(fenceRoot.transform, FencePrefab, new Vector2(left, bottom), new Vector2(right, bottom), fenceStep);
        PlaceWallLine(fenceRoot.transform, FencePrefab, new Vector2(left, top), new Vector2(right, top), fenceStep);
        PlaceWallLine(fenceRoot.transform, FencePrefab, new Vector2(right, bottom), new Vector2(right, top), fenceStep);
        // 西侧（靠主路）留缺口，汽车停在篱笆外
        PlaceWallLine(fenceRoot.transform, FencePrefab, new Vector2(left, bottom), new Vector2(left, center.y - 2.5f), fenceStep);
        PlaceWallLine(fenceRoot.transform, FencePrefab, new Vector2(left, center.y + 2.5f), new Vector2(left, top), fenceStep);

        var inner = new Rect(left + 1.2f, bottom + 1.2f, size.x - 2.4f, size.y - 2.4f);
        TileRectArea(root.transform, GroundPrefab, inner, 2.8f, "CourtyardGround");
        ScatterPlants(root.transform, inner, CourtyardPlantPrefabs, 16, 20260616);
    }

    static void TileRectArea(Transform parent, string prefabPath, Rect area, float spacing, string prefix)
    {
        for (var y = area.yMin; y < area.yMax; y += spacing)
        for (var x = area.xMin; x < area.xMax; x += spacing)
            PlacePrefabSafe(parent, prefabPath, new Vector3(x + spacing * 0.5f, y + spacing * 0.5f, 0f), prefix);
    }

    /// <summary>
    /// 主路 malu 瓦片 x=-1~1，中心间距 Tile(5.12)。最右侧瓦片中心 x=5.12，右缘约 7.68。
    /// </summary>
    static float MainRoadRightX => 1f * Tile + Tile * 0.42f;

    public static void MoveCarToMainRoadRight()
    {
        var car = GameObject.Find("AbandonedCar");
        if (car == null)
        {
            Debug.LogWarning("场景中未找到 AbandonedCar。");
            return;
        }

        PlaceAbandonedCarParts(car.transform, 90f, new Vector3(MainRoadRightX, car.transform.position.y, 0f));
        EditorSceneManager.MarkSceneDirty(car.scene);
        Debug.Log($"已将废弃汽车移至主路最右侧 x={MainRoadRightX:F2}");
    }

    static void PlaceAbandonedCarOnMainRoadRight(Transform parent, float y)
    {
        PlaceAbandonedCar(parent, new Vector3(MainRoadRightX, y, 0f), 90f);
    }

    static void PlaceAbandonedCar(Transform parent, Vector3 worldPos, float rotationZ = 90f)
    {
        var carRoot = CreateChild(parent, "AbandonedCar");
        PlaceAbandonedCarParts(carRoot.transform, rotationZ, worldPos);
        ApplyColdTint(carRoot);
    }

    static void PlaceAbandonedCarParts(Transform carRoot, float rotationZ, Vector3? worldPos = null)
    {
        if (worldPos.HasValue)
        {
            carRoot.position = worldPos.Value;
            carRoot.rotation = Quaternion.Euler(0f, 0f, rotationZ);
        }

        EnsureCarPart(carRoot, "CarBody", CarBodyPrefab, Vector3.zero);
        EnsureCarPart(carRoot, "CarHood", CarHoodPrefab, new Vector3(-2.4f, 1.1f, 0f));
        EnsureCarPart(carRoot, "Wheel_L", CarWheelPrefab, new Vector3(-1.6f, -1.3f, 0f));
        EnsureCarPart(carRoot, "Wheel_R", CarWheelPrefab, new Vector3(1.8f, -1.1f, 0f));
    }

    static void EnsureCarPart(Transform carRoot, string partName, string prefabPath, Vector3 localPos)
    {
        var existing = carRoot.Find(partName);
        if (existing != null)
        {
            existing.localPosition = localPos;
            existing.localRotation = Quaternion.identity;
            return;
        }

        PlacePrefabLocal(carRoot, prefabPath, localPos, partName);
    }

    static void PlaceGate(Transform parent, Vector3 pos)
    {
        PlacePrefabSafe(parent, GatePrefab, pos, "ParkGate");
        PlacePrefabSafe(parent, GatePrefab, pos + new Vector3(-4f, 0f, 0f), "ParkGate_L");
        PlacePrefabSafe(parent, GatePrefab, pos + new Vector3(4f, 0f, 0f), "ParkGate_R");
    }

    static void ScatterPlants(Transform parent, Rect area, string[] prefabs, int count, int seed)
    {
        var rng = new System.Random(seed);
        for (var i = 0; i < count; i++)
        {
            var prefab = prefabs[rng.Next(prefabs.Length)];
            var x = area.xMin + (float)rng.NextDouble() * area.width;
            var y = area.yMin + (float)rng.NextDouble() * area.height;
            var rot = (float)(rng.NextDouble() * 360.0);
            var go = PlacePrefabSafe(parent, prefab, new Vector3(x, y, 0f), "Plant_" + i);
            if (go != null)
                go.transform.rotation = Quaternion.Euler(0f, 0f, rot);
        }
    }

    static void TileRect(Transform parent, string prefabPath, int xMin, int yMin, int xMax, int yMax)
    {
        for (var x = xMin; x <= xMax; x++)
        for (var y = yMin; y <= yMax; y++)
            PlacePrefabSafe(parent, prefabPath, new Vector3(x * Tile, y * Tile, 0f), $"Tile_{x}_{y}");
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
            PlacePrefabSafe(parent, prefabPath, new Vector3(pos.x, pos.y, 0f), "Wall");
        }
    }

    static void CreateDoorTrigger(
        Transform parent,
        (string id, string scene, string prompt, Vector2 pos, bool needsKey, string keyId, bool needsItem, string itemId, string blockedPrompt) door)
    {
        var go = new GameObject(door.id);
        go.transform.SetParent(parent);
        go.transform.position = new Vector3(door.pos.x, door.pos.y, 0f);

        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(2.5f, 2.5f);

        var interactable = go.AddComponent<SceneDoorInteractable>();
        var so = new SerializedObject(interactable);
        so.FindProperty("prompt").stringValue = door.prompt;
        so.FindProperty("targetSceneName").stringValue = door.scene;
        so.FindProperty("requiresKey").boolValue = door.needsKey;
        so.FindProperty("requiredKeyId").stringValue = string.IsNullOrEmpty(door.keyId) ? XupingParkItems.ParkGateKey : door.keyId;
        so.FindProperty("needKeyPrompt").stringValue = string.IsNullOrEmpty(door.blockedPrompt) ? "需要钥匙" : door.blockedPrompt;
        so.FindProperty("requiresItem").boolValue = door.needsItem;
        so.FindProperty("requiredItemId").stringValue = door.itemId;
        so.FindProperty("needItemPrompt").stringValue = string.IsNullOrEmpty(door.blockedPrompt) ? "需要武器" : door.blockedPrompt;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void CreatePlayer(Transform parent, Vector3 pos)
    {
        var go = new GameObject("Player");
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.tag = "Player";
        go.transform.localScale = new Vector3(0.55f, 0.55f, 1f);

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        sr.color = new Color(0.38f, 0.52f, 0.72f, 0.82f);
        sr.sortingOrder = 50;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        var col = go.AddComponent<CircleCollider2D>();
        col.radius = 0.22f;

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
        var playerController = Object.FindObjectOfType<PlayerInteractionController>();
        if (playerController != null)
            so.FindProperty("player").objectReferenceValue = playerController;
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

        if (cam.GetComponent<CameraFollow2D>() == null)
            cam.gameObject.AddComponent<CameraFollow2D>();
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

    static GameObject PlacePrefabLocal(Transform parent, string prefabPath, Vector3 localPos, string instanceName)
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
        instance.transform.SetParent(parent, false);
        instance.transform.localPosition = localPos;
        instance.transform.localRotation = Quaternion.identity;
        return instance;
    }
}
