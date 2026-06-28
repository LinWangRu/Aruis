using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 室外：把门触发器挪到主路一侧，并关闭整栋屋顶碰撞体（否则玩家无法靠近门按 F）。
/// </summary>
public static class OutdoorSceneAccessFix
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AfterSceneLoad()
    {
        var scene = SceneManager.GetActiveScene();
        if (!scene.name.Contains("Outdoor"))
            return;

        DisableHouseShellBlockers();
        FixOutdoorDoors();
    }

    static void DisableHouseShellBlockers()
    {
        foreach (var houseName in new[] { "House_BottomLeft", "House_BottomRight", "House_TopRight" })
        {
            var house = GameObject.Find(houseName);
            if (house == null)
                continue;

            var box = house.GetComponent<BoxCollider2D>();
            if (box != null)
                box.enabled = false;
        }
    }

    static void FixOutdoorDoors()
    {
        var outdoor = GameObject.Find("XupingPark_Outdoor");
        if (outdoor == null)
            return;

        var doors = outdoor.transform.Find("Doors");
        if (doors == null)
            return;

        ConfigureDoor(doors, "door_house_bl", XupingParkEntryPoints.OutdoorDoorBLInteract);
        ConfigureDoor(doors, "door_house_br", XupingParkEntryPoints.OutdoorDoorBRInteract);
        ConfigureDoor(doors, "door_house_tr", XupingParkEntryPoints.OutdoorDoorTRInteract);
        ConfigureDoor(doors, "door_guard", XupingParkEntryPoints.OutdoorDoorGuardInteract);
    }

    static void ConfigureDoor(Transform doorsRoot, string doorId, Vector2 interactPos)
    {
        var door = doorsRoot.Find(doorId);
        if (door == null)
            return;

        door.position = new Vector3(interactPos.x, interactPos.y, 0f);

        var col = door.GetComponent<BoxCollider2D>();
        if (col == null)
            col = door.gameObject.AddComponent<BoxCollider2D>();

        col.isTrigger = true;
        col.size = new Vector2(4f, 3.5f);
    }
}
