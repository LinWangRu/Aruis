using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// 仅更新室内外入口出生点与出口门，不改动地板/墙体/家具。
/// </summary>
public static class XupingParkEntryPointUpdater
{
    const string FloorPrefab = "Assets/pinzhuang/5_dibiao/dibiao_common/changjing_dibiao_mudiban.prefab";

    public static void UpdateAllEntryPoints()
    {
        UpdateHouseBL();
        UpdateHouseBR();
        UpdateHouseTR();
        UpdateGuardRoom();
        UpdateOutdoorDoorPositions();
        Debug.Log("需平园区：入口出生点与门触发器已按标注图更新（未改动地板/外墙/家具）。");
    }

    static void UpdateHouseBL()
    {
        if (!OpenScene("Assets/Scenes/XupingPark_HouseBL.scene"))
            return;

        var root = GameObject.Find("XupingPark_HouseBL");
        if (root == null)
            return;

        SetPlayerPosition(root.transform, XupingParkEntryPoints.HouseBLSpawn);
        SetExitDoor(root.transform, XupingParkEntryPoints.HouseBLExitTrigger, XupingParkEntryPoints.HouseBLExitVisual);
        SaveActiveScene();
    }

    static void UpdateHouseBR()
    {
        if (!OpenScene("Assets/Scenes/XupingPark_HouseBR.scene"))
            return;

        var root = GameObject.Find("XupingPark_HouseBR");
        if (root == null)
            return;

        var footprint = ComputeFootprint(6, 5);
        var spawnX = footprint.xMin + XupingParkEntryPoints.HouseBRSpawnInsetFromLeft;
        var exitX = footprint.xMin - 0.35f;

        SetPlayerPosition(root.transform, new Vector3(spawnX, 0f, 0f));
        SetExitDoor(root.transform, new Vector2(exitX + 1.45f, 0f), new Vector3(exitX + 0.95f, 0f, 0f));
        SaveActiveScene();
    }

    static void UpdateHouseTR()
    {
        if (!OpenScene("Assets/Scenes/XupingPark_HouseTR.scene"))
            return;

        var root = GameObject.Find("XupingPark_HouseTR");
        if (root == null)
            return;

        var footprint = ComputeFootprint(6, 5);
        var spawnX = footprint.xMin + XupingParkEntryPoints.HouseTRSpawnInsetFromLeft;
        var exitX = footprint.xMin - 0.35f;

        SetPlayerPosition(root.transform, new Vector3(spawnX, 0f, 0f));
        SetExitDoor(root.transform, new Vector2(exitX + 1.45f, 0f), new Vector3(exitX + 0.95f, 0f, 0f));
        SaveActiveScene();
    }

    static void UpdateGuardRoom()
    {
        if (!OpenScene("Assets/Scenes/XupingPark_GuardRoom.scene"))
            return;

        var root = GameObject.Find("XupingPark_GuardRoom");
        if (root == null)
            return;

        var footprint = ComputeFootprint(8, 2);
        var spawnX = footprint.xMax - XupingParkEntryPoints.GuardSpawnInsetFromRight;
        var exitX = footprint.xMax + 0.35f;

        SetPlayerPosition(root.transform, new Vector3(spawnX, 0f, 0f));
        SetExitDoor(root.transform, new Vector2(exitX - 1.45f, 0f), new Vector3(exitX - 0.95f, 0f, 0f));
        SaveActiveScene();
    }

    static void UpdateOutdoorDoorPositions()
    {
        if (!OpenScene("Assets/Scenes/XupingPark_Outdoor.scene"))
            return;

        var outdoor = GameObject.Find("XupingPark_Outdoor");
        if (outdoor == null)
            return;

        var doors = outdoor.transform.Find("Doors");
        if (doors == null)
            return;

        SetDoorTriggerPosition(doors, "door_house_bl", XupingParkEntryPoints.OutdoorDoorBLInteract);
        SetDoorTriggerPosition(doors, "door_house_br", XupingParkEntryPoints.OutdoorDoorBRInteract);
        SetDoorTriggerPosition(doors, "door_house_tr", XupingParkEntryPoints.OutdoorDoorTRInteract);
        SetDoorTriggerPosition(doors, "door_guard", XupingParkEntryPoints.OutdoorDoorGuardInteract);
        SaveActiveScene();
    }

    static bool OpenScene(string path)
    {
        if (!System.IO.File.Exists(path))
        {
            Debug.LogWarning("场景不存在: " + path);
            return false;
        }

        EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        return true;
    }

    static void SaveActiveScene()
    {
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
    }

    static Rect ComputeFootprint(int cols, int rows)
    {
        var floorTile = GetFloorTileSize();
        var w = cols * floorTile.x;
        var h = rows * floorTile.y;
        return new Rect(-w * 0.5f, -h * 0.5f, w, h);
    }

    static Vector2 GetFloorTileSize()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(FloorPrefab);
        if (prefab == null)
            return new Vector2(3.3f, 3.3f);

        var sr = prefab.GetComponent<SpriteRenderer>();
        if (sr == null)
            return new Vector2(3.3f, 3.3f);

        if (sr.drawMode != SpriteDrawMode.Simple)
            return sr.size;

        return sr.sprite != null ? sr.sprite.bounds.size : sr.size;
    }

    static void SetPlayerPosition(Transform root, Vector3 worldPos)
    {
        var player = FindPlayer(root);
        if (player != null)
            player.position = worldPos;
        else
            Debug.LogWarning($"未找到 Player: {root.name}");
    }

    static Transform FindPlayer(Transform root)
    {
        var playerRoot = root.Find("Player");
        if (playerRoot != null && playerRoot.childCount > 0)
            return playerRoot.GetChild(0);

        var tagged = GameObject.FindGameObjectWithTag("Player");
        return tagged != null ? tagged.transform : null;
    }

    static void SetExitDoor(Transform root, Vector2 triggerPos, Vector3 visualPos)
    {
        Transform exit = null;
        Transform visual = null;

        foreach (var t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "door_exit_outdoor")
                exit = t;
            else if (t.name == "ExitDoorVisual")
                visual = t;
        }

        if (exit != null)
            exit.position = new Vector3(triggerPos.x, triggerPos.y, 0f);
        if (visual != null)
            visual.position = visualPos;
    }

    static void SetDoorTriggerPosition(Transform doorsRoot, string doorId, Vector2 pos)
    {
        var door = doorsRoot.Find(doorId);
        if (door == null)
        {
            Debug.LogWarning("未找到室外门: " + doorId);
            return;
        }

        door.position = new Vector3(pos.x, pos.y, 0f);
    }
}
