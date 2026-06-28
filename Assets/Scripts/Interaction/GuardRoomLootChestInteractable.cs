using UnityEngine;

public enum GuardLootKind
{
    Silver,
    Item,
    Stack
}

[RequireComponent(typeof(Collider2D))]
public class GuardRoomLootChestInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] int orderIndex;
    [SerializeField] GuardLootKind lootKind = GuardLootKind.Item;
    [SerializeField] string itemId;
    [SerializeField] int amount = 1;
    [SerializeField] string prompt = "搜索物资箱";
    [SerializeField] string emptyPrompt = "物资箱是空的";
    [SerializeField] string lockedPrompt = "请先搜索前一个物资箱";

    bool looted;

    bool CanOpenNow => GuardRoomLootTracker.OpenedCount == orderIndex;

    public string Prompt
    {
        get
        {
            if (looted)
                return emptyPrompt;
            if (!CanOpenNow)
                return lockedPrompt;
            return prompt;
        }
    }

    public bool CanInteract => !looted && CanOpenNow;

    void Awake()
    {
        InteractablePhysicsSetup.EnsureChestColliders(transform);
    }

    void OnEnable()
    {
        InteractablePhysicsSetup.EnsureChestColliders(transform);
    }

    public void Interact(PlayerInteractionController player)
    {
        if (looted || !CanOpenNow)
            return;

        looted = true;
        switch (lootKind)
        {
            case GuardLootKind.Silver:
                PlayerInventory.AddSilver(amount);
                break;
            case GuardLootKind.Item:
                PlayerInventory.AddItem(itemId);
                break;
            case GuardLootKind.Stack:
                PlayerInventory.AddStack(itemId, amount);
                break;
        }

        GuardRoomLootTracker.RegisterOpened();
    }
}
