using UnityEngine;

/// <summary>
/// 普通家具：靠近显示提示，默认不可 F 操作（仅占位交互反馈）。
/// </summary>
public class FurnitureInspectInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] string prompt = "查看";

    public string Prompt => prompt;
    public bool CanInteract => false;

    public void Interact(PlayerInteractionController player)
    {
    }

    public void Configure(string promptText)
    {
        if (!string.IsNullOrEmpty(promptText))
            prompt = promptText;
    }

    public static string BuildPromptFromName(string objectName)
    {
        if (string.IsNullOrEmpty(objectName))
            return "查看";

        switch (objectName)
        {
            case "Bed":
                return "查看床";
            case "Desk":
                return "查看桌子";
            case "Sofa":
                return "查看沙发";
            case "StorageCabinet":
                return "查看储物柜";
            case "Shower":
                return "查看淋浴间";
            case "Toilet":
                return "查看马桶";
            case "Stove":
                return "查看灶台";
            case "Sink":
                return "查看水槽";
            case "DiningTable_H":
            case "DiningTable_V":
                return "查看餐桌";
            case "Wall":
            case "WallCap":
                return "墙壁";
            case "CollapsedCabinet":
                return "倒塌的储物柜";
            default:
                if (objectName.Contains("Chair") || objectName.Contains("Bench"))
                    return "查看椅子";
                if (objectName.Contains("Counter"))
                    return "查看橱柜";
                if (objectName.Contains("Chest") || objectName.Contains("Loot"))
                    return "查看箱子";
                if (objectName.Contains("guizi") || objectName.Contains("muban"))
                    return "挡路的障碍物";
                return string.IsNullOrEmpty(objectName) ? "查看" : objectName;
        }
    }
}
