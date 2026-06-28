using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// 只刷新谜题道具与室外门规则，不改动 Floor / Walls / Furniture。
/// </summary>
public static class XupingParkPuzzleUpdater
{
    public static void UpdateAll()
    {
        XupingParkHouseBLBuilder.UpdatePuzzlesOnly();
        XupingParkHouseBRBuilder.UpdatePuzzlesOnly();
        XupingParkGuardRoomBuilder.UpdatePuzzlesOnly();
        XupingParkHouseTRBuilder.UpdatePuzzlesOnly();
        XupingParkOutdoorBuilder.UpdateOutdoorDoorsOnly();
        Debug.Log("需平园区：谜题道具与室外门规则已刷新（未改动地板/外墙/家具）。");
    }
}
